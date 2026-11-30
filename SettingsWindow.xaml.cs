using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace BatteryWidget;

public partial class SettingsWindow : Window
{
    private readonly Action<int> previewOpacity;
    private readonly Action<int, Color>? previewGlass;
    private bool syncingOpacity = true;
    private bool syncingGlass = true;
    private Slider[] channels = [];
    private TextBox[] channelInputs = [];

    internal sealed class DeviceOption(string id, string name, bool visible, bool compactVisible = false)
    {
        public string Id { get; } = id;
        public string Name { get; } = name;
        public bool Visible { get; set; } = visible;
        public bool CompactVisible { get; set; } = compactVisible;
    }

    internal sealed record Changes(int Opacity, int Width, bool ResetHeight, int RefreshSeconds, bool Topmost,
        bool LockPosition, bool Startup, bool Notify, int Threshold, bool EarbudParts, DeviceOption[] Devices,
        int GlassOpacity, Color GlassColor, bool Compact, bool OnlineOnly, bool HidePhones);

    internal Changes? Result { get; private set; }

    internal SettingsWindow(WidgetSettings settings, bool startsWithWindows, DeviceOption[] devices, Action<int> preview,
        Action<int, Color>? glassPreview = null)
    {
        previewOpacity = preview;
        previewGlass = glassPreview;
        InitializeComponent();
        channels = [RedSlider, GreenSlider, BlueSlider];
        channelInputs = [RedInput, GreenInput, BlueInput];
        _ = WidgetSettings.TryGlassColor(settings.GlassColor, out var glassColor);
        GlassOpacitySlider.Value = settings.GlassOpacityPercent;
        GlassOpacityInput.Text = settings.GlassOpacityPercent.ToString(CultureInfo.InvariantCulture);
        SyncColor(glassColor, updateHex: true);
        OpacitySlider.Value = settings.OpacityPercent;
        OpacityInput.Text = settings.OpacityPercent.ToString(CultureInfo.InvariantCulture);
        WidthInput.Text = ((int)Math.Round(settings.Width)).ToString(CultureInfo.InvariantCulture);
        RefreshInput.Text = settings.RefreshSeconds.ToString(CultureInfo.InvariantCulture);
        TopmostCheck.IsChecked = settings.AlwaysOnTop;
        LockCheck.IsChecked = settings.PositionLocked;
        StartupCheck.IsChecked = startsWithWindows;
        NotifyCheck.IsChecked = settings.Notify;
        EarbudPartsCheck.IsChecked = settings.ShowEarbudParts;
        CompactCheck.IsChecked = settings.CompactMode;
        OnlineCheck.IsChecked = settings.OnlineOnly;
        PhonesCheck.IsChecked = settings.HidePhones;
        foreach (int value in WidgetSettings.ThresholdOptions)
            ThresholdInput.Items.Add(new ComboBoxItem { Content = $"{value}%", Tag = value });
        ThresholdInput.SelectedIndex = Array.IndexOf(WidgetSettings.ThresholdOptions, settings.Threshold);
        DeviceOptions.ItemsSource = devices;
        ResetHeightButton.IsEnabled = (settings.CompactMode ? settings.CompactHeight : settings.Height).HasValue;
        syncingOpacity = false;
    }

    private void SyncColor(Color color, bool updateHex)
    {
        syncingGlass = true;
        int[] rgb = [color.R, color.G, color.B];
        for (int i = 0; i < rgb.Length; i++)
        {
            channels[i].Value = rgb[i];
            channelInputs[i].Text = rgb[i].ToString(CultureInfo.InvariantCulture);
        }
        if (updateHex)
            HexInput.Text = WidgetSettings.ColorHex(color);
        GlassSwatch.Background = new SolidColorBrush(color);
        syncingGlass = false;
    }

    private void GlassOpacitySliderChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (syncingGlass)
            return;
        syncingGlass = true;
        GlassOpacityInput.Text = ((int)e.NewValue).ToString(CultureInfo.InvariantCulture);
        syncingGlass = false;
        PreviewGlass();
    }

    private void GlassOpacityInputChanged(object sender, TextChangedEventArgs e)
    {
        if (syncingGlass || !TryNumber(GlassOpacityInput, 0, 100, out int opacity))
            return;
        syncingGlass = true;
        GlassOpacitySlider.Value = opacity;
        syncingGlass = false;
        PreviewGlass();
    }

    private void ChannelSliderChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (syncingGlass)
            return;
        int index = int.Parse((string)((Slider)sender).Tag, CultureInfo.InvariantCulture);
        channelInputs[index].Text = ((int)e.NewValue).ToString(CultureInfo.InvariantCulture);
    }

    private void ChannelInputChanged(object sender, TextChangedEventArgs e)
    {
        if (syncingGlass || !TryChannels(out var color))
            return;
        syncingGlass = true;
        channels[0].Value = color.R;
        channels[1].Value = color.G;
        channels[2].Value = color.B;
        HexInput.Text = WidgetSettings.ColorHex(color);
        GlassSwatch.Background = new SolidColorBrush(color);
        syncingGlass = false;
        PreviewGlass();
    }

    private void HexInputChanged(object sender, TextChangedEventArgs e)
    {
        if (syncingGlass || !WidgetSettings.TryGlassColor(HexInput.Text, out var color))
            return;
        SyncColor(color, updateHex: false);
        PreviewGlass();
    }

    private void ResetGlassClick(object sender, RoutedEventArgs e)
    {
        GlassOpacitySlider.Value = 100;
        GlassOpacityInput.Text = "100";
        SyncColor(Color.FromRgb(39, 49, 72), updateHex: true);
        PreviewGlass();
    }

    private void PreviewGlass()
    {
        if (TryNumber(GlassOpacityInput, 0, 100, out int opacity)
            && WidgetSettings.TryGlassColor(HexInput.Text, out var color))
            previewGlass?.Invoke(opacity, color);
    }

    private bool TryChannels(out Color color)
    {
        color = default;
        if (!TryNumber(RedInput, 0, 255, out int red) || !TryNumber(GreenInput, 0, 255, out int green)
            || !TryNumber(BlueInput, 0, 255, out int blue))
            return false;
        color = Color.FromRgb((byte)red, (byte)green, (byte)blue);
        return true;
    }

    private void DragTitle(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
            DragMove();
    }

    private void CloseClick(object sender, RoutedEventArgs e) => DialogResult = false;
    private void ResetHeightClick(object sender, RoutedEventArgs e)
    {
        ResetHeightButton.Tag = true;
        ResetHeightButton.IsEnabled = false;
    }

    private void OpacitySliderChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (syncingOpacity)
            return;
        int value = (int)Math.Round(e.NewValue);
        syncingOpacity = true;
        OpacityInput.Text = value.ToString(CultureInfo.InvariantCulture);
        syncingOpacity = false;
        previewOpacity(value);
    }

    private void OpacityInputChanged(object sender, TextChangedEventArgs e)
    {
        if (syncingOpacity || !TryNumber(OpacityInput, WidgetSettings.MinimumOpacity, WidgetSettings.MaximumOpacity, out int value))
            return;
        syncingOpacity = true;
        OpacitySlider.Value = value;
        syncingOpacity = false;
        previewOpacity(value);
    }

    private void SaveClick(object sender, RoutedEventArgs e)
    {
        if (!TryNumber(OpacityInput, WidgetSettings.MinimumOpacity, WidgetSettings.MaximumOpacity, out int opacity))
        {
            ShowError("不透明度请输入 20–100。", OpacityInput);
            return;
        }
        if (!TryNumber(WidthInput, WidgetSettings.MinimumWidth, WidgetSettings.MaximumWidth, out int width))
        {
            ShowError("卡片宽度请输入 286–720。", WidthInput);
            return;
        }
        if (!TryNumber(RefreshInput, WidgetSettings.MinimumRefresh, WidgetSettings.MaximumRefresh, out int refresh))
        {
            ShowError("刷新间隔请输入 10–3600 秒。", RefreshInput);
            return;
        }
        if (!TryNumber(GlassOpacityInput, 0, 100, out int glassOpacity))
        {
            ShowError("玻璃不透明度请输入 0–100。", GlassOpacityInput);
            return;
        }
        foreach (var channel in channelInputs)
        {
            if (!TryNumber(channel, 0, 255, out _))
            {
                ShowError("RGB 每个通道请输入 0–255。", channel);
                return;
            }
        }
        if (!WidgetSettings.TryGlassColor(HexInput.Text, out var glassColor))
        {
            ShowError("请输入六位 HEX 色值，例如 #273148。", HexInput);
            return;
        }
        int threshold = (ThresholdInput.SelectedItem as ComboBoxItem)?.Tag is int value ? value : 20;
        Result = new(opacity, width, ResetHeightButton.Tag is true, refresh, TopmostCheck.IsChecked == true,
            LockCheck.IsChecked == true, StartupCheck.IsChecked == true, NotifyCheck.IsChecked == true, threshold,
            EarbudPartsCheck.IsChecked == true, (DeviceOption[])DeviceOptions.ItemsSource, glassOpacity, glassColor,
            CompactCheck.IsChecked == true, OnlineCheck.IsChecked == true, PhonesCheck.IsChecked == true);
        DialogResult = true;
    }

    private void ShowError(string text, TextBox field)
    {
        ErrorText.Text = text;
        field.Focus();
        field.SelectAll();
    }

    private static bool TryNumber(TextBox field, int min, int max, out int value) =>
        int.TryParse(field.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) && value >= min && value <= max;
}
