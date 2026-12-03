# Clears and reseeds the LOCAL DEMO database. Requires typing RESET (or -Confirm), accepts only a loopback host
# and the database 'nextudy_local'; the app re-verifies the target before deleting anything.
# Docker containers and volumes are never removed.
param([switch]$Confirm)
. (Join-Path $PSScriptRoot 'scripts\common.ps1')

Require-Command dotnet 'Install the .NET 10 SDK.'
Import-DotEnv

if (@('localhost', '127.0.0.1', '::1') -notcontains $Cfg.NEXTUDY_DB_HOST) { Fail "Refusing to reset: database host '$($Cfg.NEXTUDY_DB_HOST)' is not local." }
if ($Cfg.NEXTUDY_DB_NAME -ne 'nextudy_local') { Fail "Refusing to reset: database '$($Cfg.NEXTUDY_DB_NAME)' is not the dedicated demo database 'nextudy_local'." }

Write-Host "This deletes ALL records in the local demo database '$($Cfg.NEXTUDY_DB_NAME)' on $($Cfg.NEXTUDY_DB_HOST):$($Cfg.NEXTUDY_DB_PORT)" -ForegroundColor Yellow
Write-Host 'and recreates the four demo accounts and sample data with dates relative to today.'
if (-not $Confirm) {
    $answer = Read-Host 'Type RESET to continue'
    if ($answer -cne 'RESET') { Fail 'Cancelled. Nothing was changed.' }
}

Confirm-Db
Build-App

Write-Step 'Verifying the target database'
if ((Invoke-DbCommand verify) -ne 0) { Fail 'Refusing to reset: the target is not verified as the dedicated local demo database.' }

Write-Step 'Resetting and reseeding'
if ((Invoke-DbCommand reset --confirm) -ne 0) { Fail 'Reset failed.' }
Write-Ok 'Demo database was reset. Signed-in browsers will need to log in again.'
