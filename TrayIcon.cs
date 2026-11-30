using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Threading;

namespace BatteryWidget;

internal sealed class TrayIcon : IDisposable
{
    private const uint Add = 0, Modify = 1, Delete = 2, SetFocus = 3, SetVersion = 4;
    private const uint MessageFlag = 1, IconFlag = 2, TipFlag = 4, InfoFlag = 0x10, ShowTipFlag = 0x80;
    private const uint Version4 = 4;
    internal const int CallbackMessage = 0x8000 + 37;
    internal const uint IconId = 1;
    private static readonly uint TaskbarCreated = RegisterWindowMessageW("TaskbarCreated");
    private readonly IntPtr window;
    private readonly Icon? icon;
    private readonly DispatcherTimer retry = new() { Interval = TimeSpan.FromSeconds(2) };
    private readonly Action activate;
    private readonly Action<Point> openMenu;
    private string text = "外设电量";
    private bool registered, version4, disposed;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct IconData
    {
        public uint Size;
        public IntPtr Window;
        public uint Id, Flags, Callback;
        public IntPtr Icon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Tip;
        public uint State, StateMask;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string Info;
        public uint VersionOrTimeout;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string InfoTitle;
        public uint InfoFlags;
        public Guid Guid;
        public IntPtr BalloonIcon;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool Shell_NotifyIconW(uint message, ref IconData data);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern uint RegisterWindowMessageW(string name);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetForegroundWindow(IntPtr handle);

    internal TrayIcon(IntPtr window, Action activate, Action<Point> openMenu)
    {
        this.window = window;
        this.activate = activate;
        this.openMenu = openMenu;
        using var stream = typeof(TrayIcon).Assembly.GetManifestResourceStream("BatteryWidget.TrayIcon.ico");
        if (stream is not null)
        {
            using var source = new Icon(stream, System.Windows.Forms.SystemInformation.SmallIconSize);
            icon = (Icon)source.Clone();
        }
        retry.Tick += (_, _) => EnsureRegistered();
    }

    internal string Text
    {
        set
        {
            if (text == value)
                return;
            text = value;
            if (registered)
                EnsureRegistered();
        }
    }

    internal bool EnsureRegistered()
    {
        if (disposed)
            return false;
        var data = Data(MessageFlag | IconFlag | TipFlag | ShowTipFlag);
        if (registered && Shell_NotifyIconW(Modify, ref data))
            return true;

        registered = Shell_NotifyIconW(Add, ref data);
        if (!registered)
        {
            version4 = false;
            retry.Start();
            return false;
        }
        retry.Stop();
        data.VersionOrTimeout = Version4;
        version4 = Shell_NotifyIconW(SetVersion, ref data);
        return true;
    }

    internal bool HandleMessage(int message, IntPtr wParam, IntPtr lParam)
    {
        if (message > 0 && (uint)message == TaskbarCreated)
        {
            registered = false;
            EnsureRegistered();
            return false;
        }
        if (message != CallbackMessage || !registered)
            return false;

        long details = lParam.ToInt64();
        int action = (int)(details & 0xffff);
        uint id = version4 ? (uint)((details >> 16) & 0xffff) : (uint)wParam.ToInt64();
        if (id != IconId)
            return false;

        const int select = 0x400, keySelect = 0x401, leftUp = 0x202, rightUp = 0x205, contextMenu = 0x7b;
        if (version4 ? action is select or keySelect : action == leftUp)
            activate();
        else if (version4 ? action == contextMenu : action == rightUp)
        {
            long coords = wParam.ToInt64();
            var point = version4
                ? new Point((short)(coords & 0xffff), (short)((coords >> 16) & 0xffff))
                : System.Windows.Forms.Cursor.Position;
            if (point.X == -1 && point.Y == -1)
                point = System.Windows.Forms.Cursor.Position;
            _ = SetForegroundWindow(window);
            openMenu(point);
        }
        return true;
    }

    internal void ReturnFocus()
    {
        var data = Data();
        _ = Shell_NotifyIconW(SetFocus, ref data);
    }

    internal bool ShowWarning(string title, string message)
    {
        if (!EnsureRegistered())
            return false;
        var data = Data(InfoFlag);
        data.Info = Limit(message, 255);
        data.InfoTitle = Limit(title, 63);
        data.InfoFlags = 2; // NIIF_WARNING
        return Shell_NotifyIconW(Modify, ref data);
    }

    private IconData Data(uint flags = 0) => new()
    {
        Size = (uint)Marshal.SizeOf<IconData>(),
        Window = window,
        Id = IconId,
        Flags = flags,
        Callback = CallbackMessage,
        Icon = (icon ?? SystemIcons.Application).Handle,
        Tip = Limit(text, 127),
        Info = "",
        InfoTitle = ""
    };

    private static string Limit(string value, int length) => value.Length <= length ? value : value[..length];

    public void Dispose()
    {
        if (disposed)
            return;
        disposed = true;
        retry.Stop();
        var data = Data();
        _ = Shell_NotifyIconW(Delete, ref data);
        icon?.Dispose();
    }
}
