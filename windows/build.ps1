$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$net="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$csc="$net\csc.exe"
$base=@('/nologo','/codepage:65001','/optimize+','/r:System.Security.dll','/r:System.Web.Extensions.dll')
$ui=@("/r:$net\WPF\WindowsBase.dll","/r:$net\WPF\PresentationFramework.dll","/r:$net\WPF\PresentationCore.dll",'/r:System.Xaml.dll','/resource:Frame.xaml,Frame.xaml')
& $csc @base /target:exe /out:ckrun.exe Shared.cs Launcher.cs
if($LASTEXITCODE){throw 'launcher'}
& $csc @base @ui /target:winexe /resource:Author.xaml,Author.xaml /resource:WeChat.jpg,WeChat.jpg /resource:ckrun.exe,ckrun.exe /out:CloudKeyDesk.exe /win32icon:key.ico Shared.cs Desk.cs Author.cs Manage.cs Transfer.cs Local.cs Sources.cs
if($LASTEXITCODE){throw 'desk'}
