# Starts the OpenRouter image generation MCP server (C:\Projects\openrouter-image-mcp)
# for this project. .mcp.json runs it; it speaks MCP over stdio, so this script must
# not write to stdout. It hands the server this project's key and output root.
#
# The key comes from OPENROUTER_API_KEY in the project's .env file (gitignored; one key
# per project, ideally with a spending limit set on OpenRouter). See .env.example.
# Images go to Scratch/generated (gitignored, outside Assets so Unity doesn't import
# them); move the ones you keep into Assets yourself.
param(
    [string]$ServerDir = $(if ($env:IMAGE_GEN_MCP_DIR) { $env:IMAGE_GEN_MCP_DIR } else { 'C:\Projects\openrouter-image-mcp' }),
    [string]$EnvFile = (Join-Path (Split-Path -Parent $PSScriptRoot) '.env')
)

$projectRoot = Split-Path -Parent $PSScriptRoot

function Read-DotEnvValue([string]$path, [string]$name) {
    if (-not (Test-Path $path)) { return $null }
    foreach ($line in Get-Content -LiteralPath $path) {
        $trimmed = $line.Trim()
        if (-not $trimmed -or $trimmed.StartsWith('#')) { continue }
        $eq = $trimmed.IndexOf('=')
        if ($eq -lt 1) { continue }
        if ($trimmed.Substring(0, $eq).Trim() -ne $name) { continue }
        return $trimmed.Substring($eq + 1).Trim().Trim('"').Trim("'")
    }
    return $null
}

$key = Read-DotEnvValue $EnvFile 'OPENROUTER_API_KEY'
if (-not $key) {
    [Console]::Error.WriteLine("start-image-gen-mcp: OPENROUTER_API_KEY is missing from $EnvFile (copy .env.example to .env and fill it in).")
    exit 1
}
if (-not (Test-Path (Join-Path $ServerDir 'pyproject.toml'))) {
    [Console]::Error.WriteLine("start-image-gen-mcp: server not found at $ServerDir (set IMAGE_GEN_MCP_DIR).")
    exit 1
}

$env:OPENROUTER_API_KEY = $key
$env:IMAGE_GEN_OUTPUT_ROOT = $projectRoot
$env:IMAGE_GEN_DEFAULT_DIR = 'Scratch\generated'
$env:IMAGE_GEN_APP_TITLE = 'Energy Idler'
$model = Read-DotEnvValue $EnvFile 'IMAGE_GEN_DEFAULT_MODEL'
if ($model) { $env:IMAGE_GEN_DEFAULT_MODEL = $model }
$env:UV_LINK_MODE = 'copy'

# Start-Process with -NoNewWindow hands uv this process's raw stdin and stdout, which
# the MCP stdio transport needs (PowerShell's own pipeline would re-encode the stream).
$process = Start-Process -FilePath 'uv' -ArgumentList @('--directory', "`"$ServerDir`"", 'run', '--quiet', 'openrouter-image-mcp') `
    -NoNewWindow -Wait -PassThru
exit $process.ExitCode
