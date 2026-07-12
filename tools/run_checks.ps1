[CmdletBinding()]
param(
    [string]$GodotBin = $env:GODOT_BIN,
    [string]$ArtifactsDirectory = 'artifacts/validation/M0-FND-05',
    [string]$SceneSmokeScene = 'tests/scenes/scene_smoke.tscn',
    [ValidateRange(1, 600)]
    [int]$GodotTimeoutSeconds = $(
        if ([string]::IsNullOrWhiteSpace($env:GODOT_TIMEOUT_SECONDS)) { 30 }
        else { [int]$env:GODOT_TIMEOUT_SECONDS }
    )
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Set-Location -LiteralPath $root

function Resolve-WorkspacePath {
    param(
        [Parameter(Mandatory)][string]$RelativePath,
        [Parameter(Mandatory)][string]$AllowedRoot,
        [Parameter(Mandatory)][string]$Label
    )

    if ([System.IO.Path]::IsPathRooted($RelativePath) -or $RelativePath -match '(^|[\\/])\.\.([\\/]|$)') {
        throw "$Label must be a workspace-relative path without '..': $RelativePath"
    }

    $resolved = [System.IO.Path]::GetFullPath((Join-Path $root $RelativePath))
    $allowed = [System.IO.Path]::GetFullPath($AllowedRoot).TrimEnd('\', '/') + [System.IO.Path]::DirectorySeparatorChar
    if (-not $resolved.StartsWith($allowed, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw "$Label is outside its allowed directory: $RelativePath"
    }

    return $resolved
}

function Find-Godot {
    param([string]$RequestedPath)

    if (-not [string]::IsNullOrWhiteSpace($RequestedPath)) {
        if (-not (Test-Path -LiteralPath $RequestedPath -PathType Leaf)) {
            throw "Godot executable does not point to a file: $RequestedPath"
        }
        return (Resolve-Path -LiteralPath $RequestedPath).Path
    }

    foreach ($name in @('godot', 'godot4')) {
        $command = Get-Command $name -ErrorAction SilentlyContinue
        if ($command) { return $command.Source }
    }

    throw 'Godot .NET executable not found. Install Godot 4.6.3 .NET or set GODOT_BIN.'
}

$artifactRoot = Resolve-WorkspacePath -RelativePath $ArtifactsDirectory `
    -AllowedRoot (Join-Path $root 'artifacts/validation') -Label 'ArtifactsDirectory'
$scenePath = Resolve-WorkspacePath -RelativePath $SceneSmokeScene `
    -AllowedRoot (Join-Path $root 'tests/scenes') -Label 'SceneSmokeScene'
if ([System.IO.Path]::GetExtension($scenePath) -ne '.tscn' -or -not (Test-Path -LiteralPath $scenePath -PathType Leaf)) {
    throw "SceneSmokeScene must reference an existing .tscn file: $SceneSmokeScene"
}
$godot = Find-Godot -RequestedPath $GodotBin

$logsDirectory = Join-Path $artifactRoot 'logs'
$testResultsDirectory = Join-Path $artifactRoot 'test-results'
New-Item -ItemType Directory -Force -Path $logsDirectory, $testResultsDirectory | Out-Null
$transcriptPath = Join-Path $logsDirectory 'run_checks.log'
$summaryPath = Join-Path $artifactRoot 'check-summary.json'
$script:currentStep = 'initialization'
$status = 'Failed'
$failure = $null
$startedAt = [DateTimeOffset]::UtcNow
$transcriptStarted = $false

function Invoke-ProcessWithTimeout {
    param(
        [Parameter(Mandatory)][string]$Label,
        [Parameter(Mandatory)][string]$FilePath,
        [Parameter(Mandatory)][string[]]$ArgumentList,
        [Parameter(Mandatory)][int]$TimeoutSeconds
    )

    $logName = ($Label -replace '[^A-Za-z0-9_-]', '-').Trim('-').ToLowerInvariant()
    $stdoutPath = Join-Path $logsDirectory "$logName.stdout.log"
    $stderrPath = Join-Path $logsDirectory "$logName.stderr.log"
    Remove-Item -LiteralPath $stdoutPath, $stderrPath -Force -ErrorAction SilentlyContinue

    $quotedArguments = $ArgumentList | ForEach-Object {
        '"' + $_.Replace('"', '\"') + '"'
    }
    $startInfo = [System.Diagnostics.ProcessStartInfo]::new()
    $startInfo.FileName = $FilePath
    $startInfo.Arguments = $quotedArguments -join ' '
    $startInfo.WorkingDirectory = $root
    $startInfo.UseShellExecute = $false
    $startInfo.CreateNoWindow = $true
    $startInfo.RedirectStandardOutput = $true
    $startInfo.RedirectStandardError = $true
    $process = [System.Diagnostics.Process]::new()
    $process.StartInfo = $startInfo
    if (-not $process.Start()) {
        throw "Could not start $Label."
    }
    $stdoutTask = $process.StandardOutput.ReadToEndAsync()
    $stderrTask = $process.StandardError.ReadToEndAsync()
    $completed = $process.WaitForExit($TimeoutSeconds * 1000)
    if (-not $completed) {
        & taskkill.exe /PID $process.Id /T /F 2>&1 | Out-Null
        if (-not $process.HasExited) {
            $process.Kill()
        }
        $process.WaitForExit()
    }
    else {
        $process.WaitForExit()
    }

    $stdout = $stdoutTask.GetAwaiter().GetResult()
    $stderr = $stderrTask.GetAwaiter().GetResult()
    Set-Content -LiteralPath $stdoutPath -Value $stdout -Encoding utf8
    Set-Content -LiteralPath $stderrPath -Value $stderr -Encoding utf8
    foreach ($output in @($stdout, $stderr)) {
        if (-not [string]::IsNullOrEmpty($output)) {
            Write-Host $output.TrimEnd()
        }
    }

    if (-not $completed) {
        throw "$Label timed out after $TimeoutSeconds seconds; the process tree was terminated."
    }
    if ($process.ExitCode -ne 0) {
        throw "$Label failed with exit code $($process.ExitCode)"
    }
}

function Invoke-Checked {
    param([Parameter(Mandatory)][string]$Label, [Parameter(Mandatory)][scriptblock]$Command)
    $script:currentStep = $Label
    Write-Host "[checks] $Label"
    & $Command
    $exitCode = $LASTEXITCODE
    if ($null -ne $exitCode -and $exitCode -ne 0) {
        throw "$Label failed with exit code $exitCode"
    }
}

try {
    Start-Transcript -LiteralPath $transcriptPath -Force | Out-Null
    $transcriptStarted = $true

    Invoke-Checked '1/6 dotnet build' {
        dotnet build DaiPaiDongSimulator.sln --configuration Debug --nologo
    }
    Invoke-Checked '2/6 unit tests' {
        dotnet test tests/unit/NightHongKong.Core.Tests.csproj --configuration Debug --no-build --nologo `
            --results-directory $testResultsDirectory `
            --logger 'trx;LogFileName=unit-tests.trx' `
            --logger "junit;LogFilePath=$testResultsDirectory/unit-tests.xml"
    }
    Invoke-Checked '3/6 integration tests' {
        dotnet test tests/integration/NightHongKong.Integration.Tests.csproj --configuration Debug --no-build --nologo `
            --results-directory $testResultsDirectory `
            --logger 'trx;LogFileName=integration-tests.trx' `
            --logger "junit;LogFilePath=$testResultsDirectory/integration-tests.xml"
    }
    Invoke-Checked '4/6 Godot headless startup' {
        Invoke-ProcessWithTimeout -Label 'godot-headless-startup' -FilePath $godot `
            -ArgumentList @('--headless', '--path', $root, '--quit-after', '1') `
            -TimeoutSeconds $GodotTimeoutSeconds
    }
    Invoke-Checked '5/6 content validation' {
        Invoke-ProcessWithTimeout -Label 'content-validation' -FilePath 'powershell.exe' `
            -ArgumentList @(
                '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
                "$PSScriptRoot/validate_content/validate_content.ps1", '-GodotBin', $godot
            ) -TimeoutSeconds $GodotTimeoutSeconds
    }
    Invoke-Checked '6/6 Godot scene smoke tests' {
        Invoke-ProcessWithTimeout -Label 'scene-smoke-primary' -FilePath $godot `
            -ArgumentList @('--headless', '--path', $root, $SceneSmokeScene) `
            -TimeoutSeconds $GodotTimeoutSeconds
        foreach ($scene in @(
            'tests/scenes/navigation_smoke.tscn',
            'tests/scenes/core_services_smoke.tscn',
            'tests/scenes/settings_debug_smoke.tscn'
        )) {
            $sceneLabel = "scene-smoke-$([System.IO.Path]::GetFileNameWithoutExtension($scene))"
            Invoke-ProcessWithTimeout -Label $sceneLabel -FilePath $godot `
                -ArgumentList @('--headless', '--path', $root, $scene) `
                -TimeoutSeconds $GodotTimeoutSeconds
        }
    }

    $status = 'Passed'
    $script:currentStep = 'complete'
    Write-Host '[checks] PASS'
}
catch {
    $failure = $_.Exception.Message
    Write-Host "[checks] FAIL at $script:currentStep`: $failure" -ForegroundColor Red
    throw
}
finally {
    $summary = [ordered]@{
        task = 'M0-FND-05'
        status = $status
        startedAtUtc = $startedAt.ToString('O')
        finishedAtUtc = [DateTimeOffset]::UtcNow.ToString('O')
        lastStep = $script:currentStep
        failure = $failure
        godot = $godot
        godotTimeoutSeconds = $GodotTimeoutSeconds
    }
    $summary | ConvertTo-Json | Set-Content -LiteralPath $summaryPath -Encoding utf8
    if ($transcriptStarted) {
        Stop-Transcript | Out-Null
    }
}
