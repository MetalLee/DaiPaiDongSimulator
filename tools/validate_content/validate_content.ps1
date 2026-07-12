[CmdletBinding()]
param([string]$GodotBin = $env:GODOT_BIN)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$errors = [System.Collections.Generic.List[string]]::new()

$required = @(
    'project.godot', 'DaiPaiDongSimulator.csproj',
    'scenes/app/main_menu.tscn', 'scenes/restaurant/restaurant.tscn',
    'docs/PROJECT_BRIEF.md', 'docs/GAME_DESIGN.md', 'docs/ARCHITECTURE.md',
    'docs/DATA_MODEL.md', 'docs/STATE_MACHINES.md', 'docs/UI_ART_SPEC.md',
    'docs/ASSET_PIPELINE.md', 'docs/TESTING_STRATEGY.md', 'docs/DECISIONS.md',
    'docs/IMPLEMENTATION_STATUS.md', 'docs/tasks/TASK_INDEX.md',
    'docs/tasks/DEPENDENCY_GRAPH.md'
)

foreach ($relative in $required) {
    if (-not (Test-Path -LiteralPath (Join-Path $root $relative) -PathType Leaf)) {
        $errors.Add("Missing required file: $relative")
    }
}

$project = Get-Content -LiteralPath (Join-Path $root 'project.godot') -Raw
foreach ($expected in @('run/main_scene="res://scenes/app/main_menu.tscn"', 'renderer/rendering_method="gl_compatibility"', 'window/size/viewport_width=1920', 'window/size/viewport_height=1080')) {
    if (-not $project.Contains($expected)) { $errors.Add("project.godot missing: $expected") }
}

$taskFiles = Get-ChildItem -LiteralPath (Join-Path $root 'docs/tasks') -Filter 'milestone-*.md'
$taskCount = ($taskFiles | Select-String -Pattern '^# M[0-6]-(FND|VS|CORE|AI|PROG|PRES|REL)-\d{2}').Count
if ($taskCount -ne 50) { $errors.Add("Expected 50 task definitions, found $taskCount") }

$tresFiles = Get-ChildItem -LiteralPath (Join-Path $root 'data') -Filter '*.tres' -Recurse -ErrorAction SilentlyContinue
foreach ($file in $tresFiles) {
    $text = Get-Content -LiteralPath $file.FullName -Raw
    if (-not $text.Contains('[resource]')) { $errors.Add("Invalid .tres without [resource]: $($file.FullName)") }
}

$businessRoots = @('src/App', 'src/Gameplay', 'src/Presentation', 'src/UI', 'src/Debug') |
    ForEach-Object { Join-Path $root $_ } |
    Where-Object { Test-Path -LiteralPath $_ }
$recipeIds = @(
    'dry_fried_beef_ho_fun', 'garlic_water_spinach', 'salt_and_pepper_shrimp',
    'black_pepper_beef', 'claypot_rice', 'sizzling_chicken_claypot',
    'black_bean_pork_ribs', 'preserved_radish_omelette'
)
foreach ($recipeId in $recipeIds) {
    $match = Get-ChildItem -LiteralPath $businessRoots -Filter '*.cs' -Recurse -ErrorAction SilentlyContinue |
        Select-String -SimpleMatch $recipeId
    if ($match) { $errors.Add("Hardcoded recipe ID '$recipeId' found in business/presentation code.") }
}

if ($errors.Count -gt 0) {
    $errors | ForEach-Object { Write-Error $_ }
    exit 1
}

if (-not $GodotBin) {
    foreach ($name in @('godot', 'godot4')) {
        $command = Get-Command $name -ErrorAction SilentlyContinue
        if ($command) { $GodotBin = $command.Source; break }
    }
}

if (-not $GodotBin -or -not (Test-Path -LiteralPath $GodotBin -PathType Leaf)) {
    Write-Error 'Godot .NET executable not found for content validation. Set GODOT_BIN.'
    exit 1
}

& $GodotBin --headless --path $root tests/scenes/content_validation.tscn
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

& $GodotBin --headless --path $root tests/scenes/content_resource_smoke.tscn
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

Write-Host "[content] PASS: harness files present, $taskCount tasks, $($tresFiles.Count) production .tres files checked"
exit 0
