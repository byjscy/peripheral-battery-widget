@echo off
setlocal DisableDelayedExpansion
(goto) 2>nul & set "PROJECT_UNINSTALLER=%~f0" & "%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -Command "$t=[IO.File]::ReadAllText($env:PROJECT_UNINSTALLER); $i=$t.IndexOf('# POWERSHELL BODY'+[char]10); if($i -lt 0){$t=$t.Replace(([string][char]13+[char]10),[string][char]10);$i=$t.IndexOf('# POWERSHELL BODY'+[char]10)}; if($i -lt 0){exit 1}; & ([scriptblock]::Create($t.Substring($i)))"
# POWERSHELL BODY
$ErrorActionPreference = 'Stop'
$project = 'peripheral-battery-widget'
$expectedSelf = '2aa9dca5df76b85300ad301437ddb641a3adeea370b5107eaf728dac6223728c'
$manifest = @'
[
 {
  "path": ".gitignore",
  "hashes": [
   "899245ea5345d1262b450e11bfbb09e754fbe9c7fa05e20a3b8a9b9b9d914954",
   "cbbcec674cc763b7912e452d9c8b585581faed668274a65e7ceecb595b50bf72"
  ]
 },
 {
  "path": "BatteryRing.cs",
  "hashes": [
   "109d05ed1246fc01514b4bfa74c1a21dce89cd63fb720e41b0efaffbffb7c375",
   "5fc5a9105ff6687a96c3db0de4b16e141a6e2ec9954ba64b6aa74fdc2397b22a"
  ]
 },
 {
  "path": "BatteryWidget.csproj",
  "hashes": [
   "9da69e013f1ec2cd3afa032e81da453cd87222b36e8d758551cdbbf00f898939",
   "fbb0d9601997f3cfb47d134a495cac06f477794ba6a2388ff0e890ac989cb77a"
  ]
 },
 {
  "path": "BatteryWidget.ico",
  "hashes": [
   "9e55a511b47a862b448d28374a17f607336435edbcf431bd274dca597e61100c"
  ]
 },
 {
  "path": "BluetoothReader.cs",
  "hashes": [
   "14a39e5e34f791c860b81ba2ab64f8f94870d8e33aae3fa1de2b39796d2c2f31",
   "8b911dcb32ba6a392e2b5ebcd289287f11ab3ceb2e215e3c8d0842a2e1e41129"
  ]
 },
 {
  "path": "DeviceReader.cs",
  "hashes": [
   "9bb9ffac29cc2e46838ce6b9c08d810da91f6ed0366ff15c30677400686feb3c",
   "f61f12d9825657cdceb9785640d18c0b38f494a6514b8c67f147dd91ad1cfc8a"
  ]
 },
 {
  "path": "NativeDevices.cs",
  "hashes": [
   "2c153cce7c04c9e440b4f8255cc911d3d026e21f44ba585a98e493d4d57590d0",
   "9cc0148b585a0885c8fe952d8c6e0604e0547eb4eddcafd550fd669c7de04fda"
  ]
 },
 {
  "path": "NuGet.Config",
  "hashes": [
   "5256a7e3e07d2c5c94f7a1e6c45f39aab011c659c5e2d53e452dea525ce04575",
   "652624e1ac15698be31dc7bc90a74b1fcc4314c387551013c61fb3a113843d28"
  ]
 },
 {
  "path": "Program.cs",
  "hashes": [
   "8ebcae2d1690f98d5c0ab245ff26e969e913361b1a7e3fee36ed80866a7616ff",
   "ea9045293d146efe2c2e526b9b454b78bac113c50c66c83c8b1acf7dbb45db10"
  ]
 },
 {
  "path": "README.md",
  "hashes": [
   "5eb8614e28e25ee57671ca5dc401bc2f0079be63a9bc45c1b5238bf047417d05",
   "79e58f96dded6cd61a8d9448004df1cafe94fd106e7d6cefe60f34670c1778a6",
   "86ef5b299f2b46a282b0d193e0ebdf2c7db9110fc15a987e8990018bd25fb5b0",
   "9c110d53217212d1ec86c0ab411f4e925bd9b243697e37d1fd8b1f021524f073"
  ]
 },
 {
  "path": "SettingsWindow.xaml",
  "hashes": [
   "4a51ff3f36a031d577d5a7e82a3f8d1107a16ea02e8b89dca59e551571d23cd3",
   "b5db03a8396204bb2b2990a710428e774009ebe392c2424f258f9e51cd8e25ff"
  ]
 },
 {
  "path": "SettingsWindow.xaml.cs",
  "hashes": [
   "d8a7b0dcfb6c250678309c5d6a5d3a3909713f227abc09e65d2d16860be1ab36",
   "f1f8fac8ce2dbabdd2dfa2caede9c3bf7a65c2733da97200a35e0dd775724884"
  ]
 },
 {
  "path": "TrayIcon.cs",
  "hashes": [
   "322fdb663eb8337536230131d45953cd79c758d80c8e866bf8392b0aea3f7f44",
   "f3ef4d4eb6648b3dbbb39e457f275d807e3bbae4e134c0f7cbbba74d2c305090"
  ]
 },
 {
  "path": "WidgetBackdrop.cs",
  "hashes": [
   "3bf9a18d3129d0acfb4dcc4c934152e41f776b3fb23509e02240fa84aa392cc5",
   "946a88687c6b9c4fc1636b2516ce54e6638b2b3316ee432224c9f841e3f176d9"
  ]
 },
 {
  "path": "WidgetMenus.xaml",
  "hashes": [
   "60e2b3edfcfb9c81cab7ed571a9dcd117b6ab4abfe0652158c210eb55a962ebd",
   "77672392fabcc97d39edf3d277b46be7daa510a0071c04be819802576c4b45e9"
  ]
 },
 {
  "path": "WidgetSettings.cs",
  "hashes": [
   "34f316131f66ddc75f3e468ace3667dc101beb3760650d633526e8741a9014c8",
   "ca6a8e18eae5d5167c2a859f1708785603b41959396c83c237021d1b44c6c337"
  ]
 },
 {
  "path": "WidgetWindow.xaml",
  "hashes": [
   "4f2c9763ae11334656787cb441036cdd1e86b71bb1a4ec3982eb3b15a2c7f22f",
   "dd57209d30d3941acd30725de2dc5532b4f79f2f60ebb1173c41c7c600ec2bea"
  ]
 },
 {
  "path": "WidgetWindow.xaml.cs",
  "hashes": [
   "2cc81350de5373d4e742aea6980ce41caca11b77d985b25173dd281d3421ff0d",
   "91484a62390e5a6c5feb6507e631e9f53c71a194e3d6279cddb303c0935803c3"
  ]
 },
 {
  "path": "preview.png",
  "hashes": [
   "329bb53187353a288a5edb68b0201bc98e8a82fff927bd08b8d073e68a65646c"
  ]
 },
 {
  "path": "运行版/BatteryWidget.exe",
  "hashes": [
   "600be92b8cd81acf806e5208f51dd9c3a2df4ce892ce4bd665e234f004d20a06"
  ],
  "single": "BatteryWidget.exe"
 }
]
'@ | ConvertFrom-Json
# Keep the opened file locked through verification and deletion. Deletion by
# handle avoids deleting a replacement at the same pathname after verification.
Add-Type -TypeDefinition @'
using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32.SafeHandles;
public static class ProjectFile {
    [StructLayout(LayoutKind.Sequential)]
    struct Info {
        public uint Attributes;
        public System.Runtime.InteropServices.ComTypes.FILETIME Created, Accessed, Written;
        public uint Volume, SizeHigh, SizeLow, Links, IndexHigh, IndexLow;
    }
    [DllImport("kernel32", CharSet=CharSet.Unicode, SetLastError=true)]
    static extern SafeFileHandle CreateFile(string path, uint access, uint share,
        IntPtr security, uint creation, uint flags, IntPtr template);
    [DllImport("kernel32", SetLastError=true)]
    static extern bool GetFileInformationByHandle(SafeFileHandle h, out Info info);
    [DllImport("kernel32", CharSet=CharSet.Unicode, SetLastError=true)]
    static extern uint GetFinalPathNameByHandle(SafeFileHandle h, StringBuilder path, uint len, uint flags);
    [DllImport("kernel32", SetLastError=true)]
    static extern bool SetFileInformationByHandle(SafeFileHandle h, int kind, ref byte delete, uint size);
    [DllImport("kernel32", SetLastError=true)]
    static extern bool GetFileInformationByHandleEx(SafeFileHandle h, int kind, IntPtr buf, uint size);
    static bool HasOnlyDownloadStreams(SafeFileHandle h) {
        const int size = 65536;
        IntPtr buf = Marshal.AllocHGlobal(size);
        try {
            if (!GetFileInformationByHandleEx(h, 7, buf, size)) return false;
            for (int i = 0; i <= size - 24;) {
                int next = Marshal.ReadInt32(buf, i), bytes = Marshal.ReadInt32(buf, i+4);
                if (bytes < 0 || bytes > size-i-24 || bytes%2 != 0) return false;
                string name = Marshal.PtrToStringUni(IntPtr.Add(buf, i+24), bytes/2);
                if (name != "::$DATA" && name != ":Zone.Identifier:$DATA") return false;
                if (next == 0) return true;
                if (next < 24 || next > size-i) return false;
                i += next;
            }
            return false;
        } finally { Marshal.FreeHGlobal(buf); }
    }
    public static bool Match(string path, string[] hashes, bool remove, bool self) {
        // OPEN_REPARSE_POINT; refuse link objects, aliases, and multiply linked files.
        using (var h = CreateFile(path, 0x80000000u | (remove ? 0x10000u : 0u),
                   1, IntPtr.Zero, 3, 0x00200000, IntPtr.Zero)) {
            if (h.IsInvalid) throw new Win32Exception();
            Info info;
            if (!GetFileInformationByHandle(h, out info)) throw new Win32Exception();
            if ((info.Attributes & (0x400 | 0x10)) != 0 || info.Links != 1) return false;
            if (!HasOnlyDownloadStreams(h)) return false;
            var final = new StringBuilder(32768);
            uint n = GetFinalPathNameByHandle(h, final, (uint)final.Capacity, 0);
            if (n == 0 || n >= final.Capacity ||
                !String.Equals(final.ToString(), @"\\?\" + path, StringComparison.Ordinal)) return false;
            using (var stream = new FileStream(h, FileAccess.Read))
            using (var sha = SHA256.Create()) {
                byte[] digest;
                if (self) {
                    string script = new StreamReader(stream, Encoding.UTF8).ReadToEnd().Replace("\r\n","\n");
                    string marker = "$expectedSelf = '" + hashes[0] + "'";
                    if (!script.Contains(marker)) return false;
                    digest = sha.ComputeHash(Encoding.UTF8.GetBytes(script.Replace(marker,
                        "$expectedSelf = '" + new String('0',64) + "'")));
                } else digest = sha.ComputeHash(stream);
                string hash = BitConverter.ToString(digest).Replace("-","").ToLowerInvariant();
                if (Array.IndexOf(hashes, hash) < 0) return false;
                byte yes = 1;
                if (remove && !SetFileInformationByHandle(h, 4, ref yes, 1)) throw new Win32Exception();
                return true;
            }
        }
    }
}
'@
$scriptPath = [IO.Path]::GetFullPath($env:PROJECT_UNINSTALLER)
$root = [IO.Path]::GetDirectoryName($scriptPath)
function Test-Location([string]$path) {
    if (!$path.StartsWith($root + '\', [StringComparison]::Ordinal) -or $path -notmatch '^[A-Za-z]:\\') { return $false }
    for ($dir = [IO.DirectoryInfo]::new([IO.Path]::GetDirectoryName($path)); $dir; $dir = $dir.Parent) {
        if ($dir.Attributes -band [IO.FileAttributes]::ReparsePoint) { return $false }
    }
    return $true
}
function Test-Entry($entry, [bool]$remove) {
    $path = [IO.Path]::GetFullPath([IO.Path]::Combine($root, $entry.path))
    if (!(Test-Location $path)) { return $false }
    return [ProjectFile]::Match($path, [string[]]$entry.hashes, $remove, [bool]$entry.self)
}
if ([IO.Path]::GetFileName($scriptPath) -cne "uninstall-$project.cmd" -or !(Test-Location $scriptPath)) {
    throw '卸载程序名称或所在路径不符合要求。'
}
$full = [IO.Path]::GetFileName($root) -in @($project, "$project-main", "$project-master")
$entries = @($manifest | Where-Object { $full -or $_.single })
if (!$entries.Count) { throw "请在 $project 或 $project-main 项目文件夹中运行。" }
$entries = @($entries | Where-Object { $full -or $_.single } | ForEach-Object {
    if (!$full) { $_.path = $_.single }
    $_
})
$self = [pscustomobject]@{path=[IO.Path]::GetFileName($scriptPath); hashes=@($expectedSelf); self=$true}
if (!(Test-Entry $self $false)) { throw '卸载程序校验失败。' }
if ($full) {
    $verified = $false
    foreach ($key in @($entries | Where-Object { $_.path -in @('README.md', 'BatteryRing.cs') })) {
        try { if (Test-Entry $key $false) { $verified = $true; break } } catch {}
    }
    if (!$verified) {
        $full = $false
        $entries = @($manifest | Where-Object { $_.single })
        foreach ($item in $entries) { $item.path = $item.single }
    }
}
Write-Host "项目 $project   目录 $root"
$approved = @()
$retry = $false
foreach ($entry in $entries) {
    $file = Join-Path $root $entry.path
    if (![IO.File]::Exists($file)) { continue }
    try {
        if (Test-Entry $entry $false) { $approved += $entry; Write-Host "将删除  $file" }
        else { Write-Host "保留    $file（内容或路径不匹配）" }
    } catch { $retry = $true; Write-Host "无法核对，保留  $file" }
}
if (!$approved.Count) { Write-Host '没有匹配的项目文件。'; return }
Write-Host "完成后也将删除卸载程序 $scriptPath"
if ((Read-Host "输入 $project 确认删除，直接回车取消") -cne $project) { Write-Host '已取消。'; return }
$keyNames = @('README.md', 'BatteryRing.cs')
$sequence = @($approved | Where-Object { $_.path -notin $keyNames }) + @($approved | Where-Object { $_.path -in $keyNames })
foreach ($entry in $sequence) {
    if ($retry -and $full -and $entry.path -in $keyNames) { Write-Host "保留以便重试  $($entry.path)"; continue }
    try {
        if (Test-Entry $entry $true) { Write-Host "已删除  $($entry.path)" }
        else { Write-Host "文件已变化，保留  $($entry.path)"; $retry = $true }
    } catch { $retry = $true; Write-Host "无法删除，保留  $($entry.path)" }
}
if (!$retry) {
    try { if (!(Test-Entry $self $true)) { Write-Host '卸载程序已保留。' } }
    catch { Write-Host '项目文件已处理，卸载程序可手动删除。' }
} else { Write-Host '卸载程序已保留，可关闭占用文件的程序后重试。' }
