# Running Nextudy on another computer

This folder contains everything needed to run Nextudy: source code, database migrations, local fonts/scripts/images,
Docker configuration, setup scripts, tests and documentation. Build output and secrets are intentionally **not** included —
they are generated on the new computer.

## 1. Install (one time, needs internet)

| Tool | Version | Download |
|---|---|---|
| .NET SDK | 10.0.x | https://dotnet.microsoft.com/download/dotnet/10.0 |
| Docker Desktop | current | https://www.docker.com/products/docker-desktop/ (Windows: enable the WSL 2 backend) |

Start Docker Desktop and wait until it shows *running*.
(No Docker? See README.md → "Without Docker" to use a locally installed PostgreSQL instead.)

## 2. Copy this folder to the new computer

Copy the whole `Nextudy` folder (or `Nextudy.zip` and unzip it). Then open a terminal **inside** that folder.

## 3. Set up and start

**macOS / Linux**
```bash
chmod +x *.sh scripts/*.sh database/init/*.sh   # only needed if permissions were lost while copying
./setup-local.sh
./start-local.sh
```

**Windows (PowerShell)**
```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\setup-local.ps1
.\start-local.ps1
```

The first setup downloads NuGet packages and the PostgreSQL image (internet needed once), creates a new `.env` with a
random local database password, creates the database, and loads the demo data. After that the app works offline.

Open the URL printed by the start script — `http://localhost:5000`, or the fallback port it shows (e.g. 5050).

## 4. Sign in

Demo students (password `Demo123!`): alex@nextudy.demo · sarah@nextudy.demo · michael@nextudy.demo · emma@nextudy.demo,
or click **Sign In as Demo Student** on the login page. You can also register new accounts.

> Accounts and data created on the original computer (e.g. a personal test account) live in that computer's database
> and are **not** transferred. Register them again on the new device if needed.

## 5. Everyday commands

| Task | macOS / Linux | Windows |
|---|---|---|
| Start | `./start-local.sh` | `.\start-local.ps1` |
| Stop | `./stop-local.sh` | `.\stop-local.ps1` |
| Fresh demo data | `./reset-demo.sh` | `.\reset-demo.ps1` |
| Run tests | `dotnet test Nextudy.sln` | `dotnet test Nextudy.sln` |

Problems? See README.md → Troubleshooting. The presentation script is in DEMO_GUIDE.md.
