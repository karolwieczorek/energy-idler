# Recompiles through the open Editor (Unity CLI + com.unity.pipeline), stops on
# compile errors, runs the EditMode or PlayMode tests and prints totals and
# failures. Exits 1 on compile errors, failing tests or a failed CLI call.
# Usage: Tools/run-unity-tests.ps1 [-Mode EditMode|PlayMode] [-Filter <full name>]
#   e.g. Tools/run-unity-tests.ps1 -Filter FattestInc.Tests.BuyMultipleTests
# PlayMode runs enter play mode; save open scenes first so nothing is lost.
param([ValidateSet("EditMode", "PlayMode")][string]$Mode = "EditMode", [string]$Filter = "")
$u = Join-Path $env:LOCALAPPDATA "Unity\bin\unity.exe"
$env:UNITY_NO_BANNER = "1"

# Runs `unity command <args> --json` and returns data.result. Retries while the
# Editor is compiling or reloading and the Pipeline server is not reachable.
# Group and command must be separate arguments ("script", "recompile").
function Invoke-Unity([string[]]$UnityArgs) {
    for ($i = 0; $i -lt 60; $i++) {
        # stdout holds the JSON; stderr (kept apart) may carry hints or the "no Editor" message.
        $err = ""
        $out = & $u command @UnityArgs --json 2>&1 | ForEach-Object {
            if ($_ -is [System.Management.Automation.ErrorRecord]) { $err += "$_`n" } else { $_ }
        } | Out-String
        if ("$out$err" -notmatch "No Unity Editor instances found") { break }
        Start-Sleep 3
    }
    try { $json = $out | ConvertFrom-Json } catch { $json = $null }
    if (-not $json -or -not $json.success) {
        # Write-Host: function output would end up in the caller's pipeline.
        Write-Host "unity command $($UnityArgs -join ' ') failed:"
        if ($json) { $json.errors | ForEach-Object { Write-Host ("  " + $_.message) } } else { Write-Host "$out$err" }
        exit 1
    }
    return $json.data.result
}

Invoke-Unity @("script", "recompile") | Out-Null
for ($i = 0; $i -lt 120; $i++) {
    $s = Invoke-Unity @("script", "recompile_status")
    if ($s.status -in "completed", "up_to_date", "idle") { break }
    Start-Sleep 2
}
$status = Invoke-Unity @("console", "status")
if ($status.groundTruth.compilationFailed) {
    "COMPILATION FAILED"
    $errs = Invoke-Unity @("console", "get", "--level", "error", "--tail", "30")
    $errs.entries | ForEach-Object { ($_.message -split "`n")[0] } | Select-Object -Unique
    exit 1
}

$runArgs = @("test", "run", "--mode", $Mode, "--timeout", "600")
if ($Filter) { $runArgs += @("--filter", $Filter) }
if ($Mode -eq "PlayMode") {
    # PlayMode runs asynchronously; poll `test status` until it completes.
    Invoke-Unity ($runArgs + @("--async_tests", "true")) | Out-Null
    for ($i = 0; $i -lt 120; $i++) {
        Start-Sleep 3
        $res = Invoke-Unity @("test", "status")
        if ($res.status -eq "completed") { break }
    }
} else {
    $res = Invoke-Unity $runArgs
}
# The CLI has used both PascalCase (EditMode) and camelCase (PlayMode) keys.
$summary = if ($res.Summary) { $res.Summary } else { $res.summary }
$results = if ($res.Results) { $res.Results } else { $res.results }
"Total {0} Passed {1} Failed {2} Skipped {3}" -f $summary.Total, $summary.Passed, $summary.Failed, $summary.Skipped
$results | Where-Object { $_.Status -notin "Passed", "Skipped" } | ForEach-Object { "FAIL " + $_.FullName; "  " + $_.Message }
if ($summary.Failed -gt 0) { exit 1 }
