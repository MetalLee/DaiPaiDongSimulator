[CmdletBinding()]
param(
    [string]$GodotBin = $env:GODOT_BIN
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$runChecks = Join-Path $PSScriptRoot 'run_checks.ps1'
$probeDirectory = 'artifacts/validation/M0-FND-05/failure-probe'
$probePath = Join-Path $root $probeDirectory
if ([string]::IsNullOrWhiteSpace($GodotBin)) {
    throw 'Set GODOT_BIN or pass -GodotBin before testing the harness.'
}

New-Item -ItemType Directory -Force -Path $probePath | Out-Null

function Invoke-HarnessChild {
    param(
        [Parameter(Mandatory)][string]$Name,
        [Parameter(Mandatory)][string]$ChildArguments,
        [int]$OuterTimeoutSeconds = 120
    )

    $stdout = Join-Path $probePath "$Name-stdout.log"
    $stderr = Join-Path $probePath "$Name-stderr.log"
    Remove-Item -LiteralPath $stdout, $stderr -Force -ErrorAction SilentlyContinue
    $process = Start-Process -FilePath 'powershell.exe' -ArgumentList $ChildArguments -PassThru -NoNewWindow `
        -RedirectStandardOutput $stdout -RedirectStandardError $stderr
    $completed = $process.WaitForExit($OuterTimeoutSeconds * 1000)
    if (-not $completed) {
        & taskkill.exe /PID $process.Id /T /F 2>&1 | Out-Null
        $process.WaitForExit()
    }
    $output = (Get-Content -LiteralPath $stdout, $stderr -Raw -ErrorAction SilentlyContinue) -join "`n"
    return [pscustomobject]@{
        ExitCode = if ($completed) { $process.ExitCode } else { -1 }
        Output = $output
        ExceededOuterTimeout = -not $completed
    }
}

$arguments = "-NoProfile -ExecutionPolicy Bypass -File `"$runChecks`" " +
    "-GodotBin `"$GodotBin`" -ArtifactsDirectory `"$probeDirectory`" " +
    '-SceneSmokeScene "tests/scenes/harness_failure_probe.tscn"'

$probe = Invoke-HarnessChild -Name 'child' -ChildArguments $arguments

if ($probe.ExitCode -eq 0) {
    throw 'Harness failure probe was swallowed: run_checks.ps1 returned exit code 0.'
}

if ($probe.Output -notmatch '\[HARNESS_FAILURE_PROBE\]') {
    throw 'Harness did not reach the intentional scene failure; its test injection contract is missing.'
}

$summaryPath = Join-Path $probePath 'check-summary.json'
if (-not (Test-Path -LiteralPath $summaryPath -PathType Leaf)) {
    throw 'Harness did not preserve a failure summary.'
}

$summary = Get-Content -LiteralPath $summaryPath -Raw | ConvertFrom-Json
if ($summary.status -ne 'Failed') {
    throw "Expected a Failed summary, received '$($summary.status)'."
}

$invalidArguments = "-NoProfile -ExecutionPolicy Bypass -File `"$runChecks`" " +
    "-GodotBin `"$GodotBin`" -ArtifactsDirectory `"$probeDirectory`" " +
    '-SceneSmokeScene "../outside.tscn"'
$invalid = Invoke-HarnessChild -Name 'invalid-scene' -ChildArguments $invalidArguments
if ($invalid.ExitCode -eq 0 -or $invalid.Output -notmatch "without '\.\.'") {
    throw 'Harness did not reject an unsafe scene path with a nonzero exit code.'
}

$missingGodotArguments = "-NoProfile -ExecutionPolicy Bypass -File `"$runChecks`" " +
    '-GodotBin "Z:\missing\godot.exe" -ArtifactsDirectory "artifacts/validation/M0-FND-05/missing-runtime"'
$missingGodot = Invoke-HarnessChild -Name 'missing-runtime' -ChildArguments $missingGodotArguments
if ($missingGodot.ExitCode -eq 0 -or $missingGodot.Output -notmatch 'does not point to a file') {
    throw 'Harness did not reject a missing Godot executable with a nonzero exit code.'
}

$hangDirectory = 'artifacts/validation/M0-FND-05/hang-probe'
$hangPath = Join-Path $root $hangDirectory
New-Item -ItemType Directory -Force -Path $hangPath | Out-Null
Remove-Item -LiteralPath (Join-Path $hangPath 'check-summary.json') -Force -ErrorAction SilentlyContinue
$hangArguments = "-NoProfile -ExecutionPolicy Bypass -File `"$runChecks`" " +
    "-GodotBin `"$GodotBin`" -ArtifactsDirectory `"$hangDirectory`" " +
    '-SceneSmokeScene "tests/scenes/harness_hang_probe.tscn"'
$previousTimeout = $env:GODOT_TIMEOUT_SECONDS
try {
    $env:GODOT_TIMEOUT_SECONDS = '3'
    $hang = Invoke-HarnessChild -Name 'hang-scene' -ChildArguments $hangArguments -OuterTimeoutSeconds 20
}
finally {
    $env:GODOT_TIMEOUT_SECONDS = $previousTimeout
}
if ($hang.ExceededOuterTimeout) {
    throw 'Harness exceeded the external guard; run_checks.ps1 has no working Godot timeout watchdog.'
}
if ($hang.ExitCode -eq 0 -or $hang.Output -notmatch 'timed out after 3 seconds') {
    throw 'Harness did not report the non-terminating scene as a timeout failure.'
}
$hangSummaryPath = Join-Path $hangPath 'check-summary.json'
if (-not (Test-Path -LiteralPath $hangSummaryPath -PathType Leaf)) {
    throw 'Harness did not preserve a timeout failure summary.'
}
$hangSummary = Get-Content -LiteralPath $hangSummaryPath -Raw | ConvertFrom-Json
if ($hangSummary.status -ne 'Failed' -or $hangSummary.failure -notmatch 'timed out after 3 seconds') {
    throw 'Harness timeout summary does not identify the failed timeout.'
}

Write-Host '[harness-test] PASS: failure propagation, unsafe input, missing runtime, and hang timeout were rejected.'
