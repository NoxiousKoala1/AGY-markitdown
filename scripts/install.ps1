#Requires -Version 5.1
$ErrorActionPreference = "Stop"

$RepoOwner = "NoxiousKoala1"
$RepoName  = "AGY-markitdown"
$PluginDir = Join-Path $env:USERPROFILE ".gemini\config\plugins\markitdown"

Write-Host "=== MarkItDown Antigravity Plugin Installer ===" -ForegroundColor Cyan

# 1. Check Python 3.10+
$pythonCmd = $null
if (Get-Command python -ErrorAction SilentlyContinue) {
    $pythonCmd = "python"
} elseif (Get-Command py -ErrorAction SilentlyContinue) {
    $pythonCmd = "py"
}

if (-not $pythonCmd) {
    Write-Error "Python 3.10+ is required but was not found in PATH. Download from https://www.python.org/downloads/"
    exit 1
}

$pyArgs = if ($pythonCmd -eq "py") { @("-3") } else { @() }
$verOut = & $pythonCmd @pyArgs -c "import sys; print(f'{sys.version_info.major}.{sys.version_info.minor}')"
Write-Host "[1/3] Detected Python $verOut" -ForegroundColor Green

# 2. Install markitdown[all] and markitdown-mcp
Write-Host "[2/3] Installing markitdown[all] and markitdown-mcp via pip..." -ForegroundColor Yellow
& $pythonCmd @pyArgs -m pip install --upgrade "markitdown[all]" markitdown-mcp
if ($LASTEXITCODE -ne 0) {
    Write-Error "pip install failed with exit code $LASTEXITCODE."
    exit $LASTEXITCODE
}

# 3. Install plugin files into ~/.gemini/config/plugins/markitdown
Write-Host "[3/3] Installing plugin files to $PluginDir ..." -ForegroundColor Yellow
$tmpZip = Join-Path $env:TEMP "$RepoName-main.zip"
$tmpDir = Join-Path $env:TEMP "$RepoName-extract"

if (Test-Path $tmpDir) { Remove-Item -Recurse -Force $tmpDir }
Invoke-WebRequest -Uri "https://github.com/$RepoOwner/$RepoName/archive/refs/heads/main.zip" -OutFile $tmpZip
Expand-Archive -Path $tmpZip -DestinationPath $tmpDir -Force

$extractedRoot = Join-Path $tmpDir "$RepoName-main"
New-Item -ItemType Directory -Force -Path $PluginDir | Out-Null

foreach ($item in @("plugin.json", "mcp_config.json", "README.md", "README_zh-CN.md", "LICENSE", "assets", "skills")) {
    $src = Join-Path $extractedRoot $item
    if (Test-Path $src) {
        Copy-Item -Path $src -Destination $PluginDir -Recurse -Force
    }
}

Remove-Item -Force $tmpZip -ErrorAction SilentlyContinue
Remove-Item -Recurse -Force $tmpDir -ErrorAction SilentlyContinue

# If markitdown-mcp is not on PATH, resolve its exact Scripts path and update local mcp_config.json
if (-not (Get-Command markitdown-mcp -ErrorAction SilentlyContinue)) {
    $scriptsDir = & $pythonCmd @pyArgs -c "import sysconfig; print(sysconfig.get_path('scripts'))"
    $exePath = Join-Path $scriptsDir "markitdown-mcp.exe"
    if (Test-Path $exePath) {
        $cfgPath = Join-Path $PluginDir "mcp_config.json"
        $cfg = @{
            mcpServers = @{
                "markitdown-mcp" = @{
                    command = $exePath
                    args    = @()
                }
            }
        } | ConvertTo-Json -Depth 4
        Set-Content -Path $cfgPath -Value $cfg -Encoding UTF8
        Write-Host "Configured absolute path for markitdown-mcp: $exePath" -ForegroundColor Cyan
    }
}

Write-Host ""
Write-Host "Installation complete! Antigravity will load the MarkItDown plugin automatically." -ForegroundColor Green
