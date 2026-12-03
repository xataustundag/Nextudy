# Prepares Nextudy for local demos on Windows. Safe to run more than once.
. (Join-Path $PSScriptRoot 'scripts\common.ps1')

Write-Step 'Checking required tools'
Require-Command dotnet 'Install the .NET 10 SDK from https://dotnet.microsoft.com/download/dotnet/10.0'
if (-not (dotnet --list-sdks | Select-String '^10\.')) { Fail '.NET 10 SDK not found.' }
Write-Ok '.NET 10 SDK found.'

$envFile = Join-Path $RootDir '.env'
if (-not (Test-Path $envFile)) {
    Write-Step 'Creating .env from .env.example'
    $bytes = New-Object byte[] 16
    [System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
    $password = 'nx_' + (($bytes | ForEach-Object { $_.ToString('x2') }) -join '')
    (Get-Content (Join-Path $RootDir '.env.example')) -replace '^NEXTUDY_DB_PASSWORD=.*', "NEXTUDY_DB_PASSWORD=$password" | Set-Content -Encoding ASCII $envFile
    Write-Ok 'Created .env with a random local-only database password.'
} else { Write-Ok '.env already exists (kept as is).' }
Import-DotEnv

if (Use-Docker) {
    Test-Docker
    if (-not (Test-DbContainerRunning) -and (Test-PortInUse ([int]$Cfg.NEXTUDY_DB_PORT))) {
        Fail "Port $($Cfg.NEXTUDY_DB_PORT) is already in use. Set NEXTUDY_DB_PORT in .env to a free port (e.g. 5434)."
    }
} else { Write-Warn2 "NEXTUDY_USE_DOCKER=false: using an existing PostgreSQL server at $($Cfg.NEXTUDY_DB_HOST):$($Cfg.NEXTUDY_DB_PORT)." }

Write-Step 'Restoring .NET packages (needs internet the first time)'
dotnet restore (Join-Path $RootDir 'Nextudy.sln') --nologo -v quiet
if ($LASTEXITCODE -ne 0) { Fail 'dotnet restore failed. Check your internet connection for the first setup.' }

Confirm-Db

Write-Step 'Building Nextudy'
Build-App

Write-Step 'Applying database migrations'
if ((Invoke-DbCommand migrate) -ne 0) { Fail 'Migrations failed. Check the database settings in .env.' }

Write-Step 'Creating demo data (idempotent)'
if ((Invoke-DbCommand seed) -ne 0) { Fail 'Seeding failed.' }

Write-Host ''
Write-Host 'Setup complete.' -ForegroundColor Green
Write-Host '  Start the app:   .\start-local.ps1'
Write-Host '  Stop it:         .\stop-local.ps1'
Write-Host '  Reset demo data: .\reset-demo.ps1'
