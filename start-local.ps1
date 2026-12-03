# Starts PostgreSQL (if needed) and the Nextudy web app on http://localhost.
# Usage: .\start-local.ps1              run in the background (logs in .nextudy\app.log)
#        .\start-local.ps1 -Foreground  run in this window (Ctrl+C to stop)
param([switch]$Foreground)
. (Join-Path $PSScriptRoot 'scripts\common.ps1')

Require-Command dotnet 'Install the .NET 10 SDK, then run .\setup-local.ps1'
Import-DotEnv

$running = Get-AppProcess
if ($running) {
    Write-Ok "Nextudy is already running (PID $($running.Id))."
    Show-DemoInfo ([int](Get-Content $PortFile -ErrorAction SilentlyContinue))
    exit 0
}

Write-Step 'Checking the database'
Confirm-Db

Write-Step 'Building'
Build-App

$port = Select-Port
if ($port -ne [int]$Cfg.NEXTUDY_APP_PORT) { Write-Warn2 "Port $($Cfg.NEXTUDY_APP_PORT) is in use. Using port $port instead." }
$env:ASPNETCORE_URLS = "http://localhost:$port"

if ($Foreground) {
    Show-DemoInfo $port
    Push-Location $AppDir
    try { dotnet $AppDll } finally { Pop-Location }
    exit 0
}

Write-Step "Starting Nextudy on http://localhost:$port"
$proc = Start-Process -FilePath 'dotnet' -ArgumentList $AppDll -WorkingDirectory $AppDir -PassThru -WindowStyle Hidden `
    -RedirectStandardOutput $LogFile -RedirectStandardError $ErrFile
Set-Content $PidFile $proc.Id
Set-Content $PortFile $port

for ($i = 0; $i -lt 60; $i++) {
    try {
        Invoke-WebRequest -UseBasicParsing -Uri "http://localhost:$port/Account/Login" -TimeoutSec 2 | Out-Null
        Write-Ok 'Nextudy is responding.'
        Show-DemoInfo $port
        exit 0
    } catch {
        if ($proc.HasExited) { Get-Content $LogFile -Tail 30; Remove-Item $PidFile -ErrorAction SilentlyContinue; Fail 'Nextudy exited during startup (log above).' }
        Start-Sleep -Seconds 1
    }
}
Get-Content $LogFile -Tail 30
Fail 'Nextudy did not respond within 60 seconds (log above).'
