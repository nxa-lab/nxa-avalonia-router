# Registers a URL scheme for the current user on Windows.
# Usage: powershell -ExecutionPolicy Bypass -File register-url-handler.ps1 [-Scheme nxa] [-Exe path\to\Playground.Xaml.exe]
param(
    [string]$Scheme = "nxa",
    [string]$Exe = (Join-Path $PSScriptRoot "..\..\..\Playground.Xaml\bin\Debug\net10.0\Playground.Xaml.exe")
)

if (-not (Test-Path $Exe)) {
    Write-Error "Executable not found: $Exe"
    exit 1
}

$base = "HKCU:\Software\Classes\$Scheme"

New-Item -Path $base -Force | Out-Null
Set-Item -Path $base -Value "URL:Nxa Router Playground"
New-ItemProperty -Path $base -Name "URL Protocol" -Value "" -PropertyType String -Force | Out-Null

New-Item -Path "$base\DefaultIcon" -Force | Out-Null
Set-Item -Path "$base\DefaultIcon" -Value "$Exe,0"

New-Item -Path "$base\shell\open\command" -Force | Out-Null
Set-Item -Path "$base\shell\open\command" -Value "`"$Exe`" `"%1`""

Write-Host "Registered $Scheme:// -> $Exe"
Write-Host "Try: Start-Process '$Scheme://home'"
