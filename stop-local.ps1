# Stops only what the Nextudy scripts started: the web app (from .nextudy\app.pid) and the nextudy-postgres container.
# Data in the nextudy_pgdata volume is kept.   Usage: .\stop-local.ps1 [-KeepDb]
param([switch]$KeepDb)
. (Join-Path $PSScriptRoot 'scripts\common.ps1')
New-Item -ItemType Directory -Force -Path $StateDir | Out-Null

Write-Step 'Stopping the Nextudy web app'
$proc = Get-AppProcess
if ($proc) { Stop-Process -Id $proc.Id; Write-Ok "Stopped Nextudy (PID $($proc.Id))." }
else { Write-Ok 'Nextudy web app is not running (nothing started by these scripts).' }
Remove-Item $PidFile, $PortFile -ErrorAction SilentlyContinue

if ($KeepDb) { Write-Ok 'Leaving PostgreSQL running (-KeepDb).'; exit 0 }

if (Test-Path (Join-Path $RootDir '.env')) { Import-DotEnv } else { $Script:Cfg = @{ NEXTUDY_USE_DOCKER = 'true' } }
if ((Use-Docker) -and (Get-Command docker -ErrorAction SilentlyContinue)) {
    docker info *> $null
    if ($LASTEXITCODE -eq 0 -and (Test-DbContainerRunning)) {
        Write-Step 'Stopping the Nextudy PostgreSQL container'
        Invoke-Compose stop db | Out-Null
        Write-Ok "Stopped '$ContainerName'. Data is preserved in the 'nextudy_pgdata' volume."
    } else { Write-Ok "'$ContainerName' is not running." }
} else { Write-Ok 'Not using Docker; your local PostgreSQL server was left untouched.' }
