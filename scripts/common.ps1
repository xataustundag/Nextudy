# Shared helpers for the Nextudy local scripts (Windows PowerShell 5.1+ / PowerShell 7+). Dot-sourced, not executed.
$ErrorActionPreference = 'Stop'

$Script:RootDir = Split-Path -Parent $PSScriptRoot
$Script:AppDir = Join-Path $RootDir 'Nextudy'
$Script:StateDir = Join-Path $RootDir '.nextudy'
$Script:PidFile = Join-Path $StateDir 'app.pid'
$Script:PortFile = Join-Path $StateDir 'app.port'
$Script:LogFile = Join-Path $StateDir 'app.log'
$Script:ErrFile = Join-Path $StateDir 'app.err.log'
$Script:AppDll = 'bin\Debug\net10.0\Nextudy.dll'
$Script:ContainerName = 'nextudy-postgres'

function Write-Step($m) { Write-Host "==> $m" -ForegroundColor Cyan }
function Write-Ok($m) { Write-Host "  OK $m" -ForegroundColor Green }
function Write-Warn2($m) { Write-Host "  !  $m" -ForegroundColor Yellow }
function Fail($m) { Write-Host "ERROR: $m" -ForegroundColor Red; exit 1 }

function Require-Command($name, $hint) {
    if (-not (Get-Command $name -ErrorAction SilentlyContinue)) { Fail "'$name' is not installed or not on PATH. $hint" }
}

function Import-DotEnv {
    $envFile = Join-Path $RootDir '.env'
    if (-not (Test-Path $envFile)) { Fail '.env not found. Run .\setup-local.ps1 first.' }
    $values = @{}
    foreach ($line in Get-Content $envFile) {
        $t = $line.Trim()
        if ($t -eq '' -or $t.StartsWith('#') -or -not $t.Contains('=')) { continue }
        $i = $t.IndexOf('=')
        $values[$t.Substring(0, $i).Trim()] = $t.Substring($i + 1).Trim().Trim('"')
    }
    $defaults = @{ NEXTUDY_USE_DOCKER = 'true'; NEXTUDY_DB_HOST = 'localhost'; NEXTUDY_DB_PORT = '5433'; NEXTUDY_DB_NAME = 'nextudy_local';
                   NEXTUDY_DB_USER = 'nextudy_demo'; NEXTUDY_TEST_DB_NAME = 'nextudy_test'; NEXTUDY_APP_PORT = '5000' }
    foreach ($k in $defaults.Keys) { if (-not $values[$k]) { $values[$k] = $defaults[$k] } }
    if (-not $values['NEXTUDY_DB_PASSWORD']) { Fail 'NEXTUDY_DB_PASSWORD is empty in .env.' }
    $Script:Cfg = $values
    $env:ASPNETCORE_ENVIRONMENT = 'LocalDemo'
    $env:ConnectionStrings__DefaultConnection = "Host=$($values.NEXTUDY_DB_HOST);Port=$($values.NEXTUDY_DB_PORT);Database=$($values.NEXTUDY_DB_NAME);Username=$($values.NEXTUDY_DB_USER);Password=$($values.NEXTUDY_DB_PASSWORD)"
    New-Item -ItemType Directory -Force -Path $StateDir | Out-Null
}

function Use-Docker { return $Cfg.NEXTUDY_USE_DOCKER -eq 'true' }

function Invoke-Compose {
    $common = @('--project-directory', $RootDir, '-f', (Join-Path $RootDir 'compose.yaml'), '--env-file', (Join-Path $RootDir '.env'))
    docker compose version *> $null
    if ($LASTEXITCODE -eq 0) { docker compose @common @args } else { docker-compose @common @args }
}

function Test-Docker {
    Require-Command docker 'Install Docker Desktop or set NEXTUDY_USE_DOCKER=false in .env.'
    docker info *> $null
    if ($LASTEXITCODE -ne 0) { Fail 'Docker is installed but not running. Start Docker Desktop and try again.' }
}

function Test-DbContainerRunning {
    $state = docker inspect -f '{{.State.Running}}' $ContainerName 2>$null
    return $state -eq 'true'
}

function Wait-DbHealthy {
    for ($i = 0; $i -lt 60; $i++) {
        $status = docker inspect -f '{{.State.Health.Status}}' $ContainerName 2>$null
        if ($status -eq 'healthy') { Write-Ok 'PostgreSQL is healthy.'; return }
        Start-Sleep -Seconds 1
    }
    Fail "PostgreSQL did not become healthy. Check: docker logs $ContainerName"
}

function Test-PortInUse([int]$port) {
    $client = New-Object System.Net.Sockets.TcpClient
    try { $client.Connect('127.0.0.1', $port); return $true } catch { return $false } finally { $client.Dispose() }
}

function Start-Db {
    Test-Docker
    if (Test-DbContainerRunning) { Write-Ok "PostgreSQL container '$ContainerName' is already running." }
    else {
        Write-Step "Starting PostgreSQL (Docker, 127.0.0.1:$($Cfg.NEXTUDY_DB_PORT))"
        Invoke-Compose up -d db | Out-Null
        if ($LASTEXITCODE -ne 0) { Fail "Could not start PostgreSQL. Is port $($Cfg.NEXTUDY_DB_PORT) in use? Change NEXTUDY_DB_PORT in .env." }
    }
    Wait-DbHealthy
}

function Confirm-Db {
    if (Use-Docker) { Start-Db }
    else {
        if (-not (Test-PortInUse ([int]$Cfg.NEXTUDY_DB_PORT))) { Fail "PostgreSQL is not reachable at $($Cfg.NEXTUDY_DB_HOST):$($Cfg.NEXTUDY_DB_PORT). Start your local PostgreSQL server." }
        Write-Ok "PostgreSQL is reachable at $($Cfg.NEXTUDY_DB_HOST):$($Cfg.NEXTUDY_DB_PORT)."
    }
}

function Select-Port {
    foreach ($p in @([int]$Cfg.NEXTUDY_APP_PORT, 5050, 5080, 5081, 5082, 5090, 5100, 5200, 5500)) {
        if (-not (Test-PortInUse $p)) { return $p }
    }
    Fail 'No free local port found. Set NEXTUDY_APP_PORT in .env.'
}

function Get-AppProcess {
    if (-not (Test-Path $PidFile)) { return $null }
    $appPid = [int](Get-Content $PidFile)
    $proc = Get-Process -Id $appPid -ErrorAction SilentlyContinue
    if ($proc -and $proc.ProcessName -eq 'dotnet') { return $proc }
    return $null
}

function Invoke-DbCommand {
    Push-Location $AppDir
    try { dotnet $AppDll db @args | Out-Host; return $LASTEXITCODE } finally { Pop-Location }
}

function Build-App {
    dotnet build (Join-Path $AppDir 'Nextudy.csproj') -c Debug --nologo -v quiet -clp:ErrorsOnly
    if ($LASTEXITCODE -ne 0) { Fail 'Build failed (see errors above).' }
}

function Show-DemoInfo([int]$port) {
    Write-Host ''
    Write-Host "Nextudy is running:  http://localhost:$port" -ForegroundColor Green
    Write-Host ''
    Write-Host 'Demo accounts (password for all: Demo123!)'
    Write-Host '  Alex Morgan    alex@nextudy.demo'
    Write-Host '  Sarah Wilson   sarah@nextudy.demo'
    Write-Host '  Michael Chen   michael@nextudy.demo'
    Write-Host '  Emma Davis     emma@nextudy.demo'
    Write-Host '  Or use the "Sign In as Demo Student" button on the login page.'
    Write-Host ''
    Write-Host "Logs:  $LogFile"
    Write-Host 'Stop:  .\stop-local.ps1'
}
