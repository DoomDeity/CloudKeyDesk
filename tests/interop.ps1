$ErrorActionPreference="Stop"
$root=Split-Path $PSScriptRoot
$src=Join-Path $root "windows"
$net="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$flags=@('/nologo','/codepage:65001','/optimize+','/r:System.Security.dll','/r:System.Web.Extensions.dll',"/r:$net\WPF\WindowsBase.dll","/r:$net\WPF\PresentationFramework.dll","/r:$net\WPF\PresentationCore.dll",'/r:System.Xaml.dll')
$test=Join-Path $root ('test-output\'+[guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $test -Force|Out-Null
Push-Location $test
try{
 & "$net\csc.exe" @flags /target:exe /main:Interop /define:OFFLINE_TEST /out:interop.exe "$PSScriptRoot\interop.cs" (Get-ChildItem -LiteralPath $src -Filter '*.cs').FullName
 if($LASTEXITCODE){throw 'compile'}
 & .\interop.exe
 if($LASTEXITCODE){throw 'Windows export'}
 node.exe "$PSScriptRoot\interop.cjs" "$root\macos\app"
 if($LASTEXITCODE){throw 'JS import and export'}
 & .\interop.exe verify
 if($LASTEXITCODE){throw 'Windows import'}
}finally{Pop-Location}
