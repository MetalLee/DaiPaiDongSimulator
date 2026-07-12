#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
GODOT_REQUESTED="${GODOT_BIN:-}"
ARTIFACTS_DIRECTORY='artifacts/validation/M0-FND-05'
SCENE_SMOKE_SCENE='tests/scenes/scene_smoke.tscn'

while [[ $# -gt 0 ]]; do
  case "$1" in
    --godot-bin) GODOT_REQUESTED="${2:?Missing value for --godot-bin}"; shift 2 ;;
    --artifacts-dir) ARTIFACTS_DIRECTORY="${2:?Missing value for --artifacts-dir}"; shift 2 ;;
    --scene-smoke) SCENE_SMOKE_SCENE="${2:?Missing value for --scene-smoke}"; shift 2 ;;
    *) echo "Unknown argument: $1" >&2; exit 2 ;;
  esac
done

case "$ARTIFACTS_DIRECTORY" in
  artifacts/validation/*) ;;
  *) echo "Artifacts directory must be under artifacts/validation: $ARTIFACTS_DIRECTORY" >&2; exit 2 ;;
esac
case "$ARTIFACTS_DIRECTORY" in *'/../'*|../*|*/..) echo "Artifacts directory cannot contain '..'" >&2; exit 2 ;; esac
case "$SCENE_SMOKE_SCENE" in
  tests/scenes/*.tscn) ;;
  *) echo "Scene smoke must be an existing .tscn under tests/scenes: $SCENE_SMOKE_SCENE" >&2; exit 2 ;;
esac
case "$SCENE_SMOKE_SCENE" in *'/../'*|../*|*/..) echo "Scene smoke cannot contain '..'" >&2; exit 2 ;; esac
[[ -f "$ROOT/$SCENE_SMOKE_SCENE" ]] || { echo "Scene smoke does not exist: $SCENE_SMOKE_SCENE" >&2; exit 2; }

if [[ -n "$GODOT_REQUESTED" ]]; then
  [[ -f "$GODOT_REQUESTED" ]] || { echo "Godot executable does not point to a file: $GODOT_REQUESTED" >&2; exit 127; }
  GODOT="$GODOT_REQUESTED"
elif command -v godot >/dev/null 2>&1; then
  GODOT="$(command -v godot)"
elif command -v godot4 >/dev/null 2>&1; then
  GODOT="$(command -v godot4)"
else
  echo 'Godot .NET executable not found. Install Godot 4.6.3 .NET or set GODOT_BIN.' >&2
  exit 127
fi

cd "$ROOT"
ARTIFACT_ROOT="$ROOT/$ARTIFACTS_DIRECTORY"
LOGS_DIRECTORY="$ARTIFACT_ROOT/logs"
TEST_RESULTS_DIRECTORY="$ARTIFACT_ROOT/test-results"
mkdir -p "$LOGS_DIRECTORY" "$TEST_RESULTS_DIRECTORY"
exec > >(tee "$LOGS_DIRECTORY/run_checks.log") 2>&1

STATUS='Failed'
LAST_STEP='initialization'
STARTED_AT="$(date -u +'%Y-%m-%dT%H:%M:%SZ')"
write_summary() {
  local exit_code=$?
  if [[ $exit_code -eq 0 ]]; then STATUS='Passed'; LAST_STEP='complete'; fi
  printf '{\n  "task": "M0-FND-05",\n  "status": "%s",\n  "startedAtUtc": "%s",\n  "finishedAtUtc": "%s",\n  "lastStep": "%s",\n  "exitCode": %d\n}\n' \
    "$STATUS" "$STARTED_AT" "$(date -u +'%Y-%m-%dT%H:%M:%SZ')" "$LAST_STEP" "$exit_code" \
    > "$ARTIFACT_ROOT/check-summary.json"
}
trap write_summary EXIT

LAST_STEP='1/6 dotnet build'
echo "[checks] $LAST_STEP"
dotnet build DaiPaiDongSimulator.sln --configuration Debug --nologo

LAST_STEP='2/6 unit tests'
echo "[checks] $LAST_STEP"
dotnet test tests/unit/NightHongKong.Core.Tests.csproj --configuration Debug --no-build --nologo \
  --results-directory "$TEST_RESULTS_DIRECTORY" \
  --logger 'trx;LogFileName=unit-tests.trx' \
  --logger "junit;LogFilePath=$TEST_RESULTS_DIRECTORY/unit-tests.xml"

LAST_STEP='3/6 integration tests'
echo "[checks] $LAST_STEP"
dotnet test tests/integration/NightHongKong.Integration.Tests.csproj --configuration Debug --no-build --nologo \
  --results-directory "$TEST_RESULTS_DIRECTORY" \
  --logger 'trx;LogFileName=integration-tests.trx' \
  --logger "junit;LogFilePath=$TEST_RESULTS_DIRECTORY/integration-tests.xml"

LAST_STEP='4/6 Godot headless startup'
echo "[checks] $LAST_STEP"
"$GODOT" --headless --path "$ROOT" --quit-after 1

LAST_STEP='5/6 content validation'
echo "[checks] $LAST_STEP"
GODOT_BIN="$GODOT" "$ROOT/tools/validate_content/validate_content.sh"

LAST_STEP='6/6 Godot scene smoke tests'
echo "[checks] $LAST_STEP"
"$GODOT" --headless --path "$ROOT" "$SCENE_SMOKE_SCENE"
"$GODOT" --headless --path "$ROOT" tests/scenes/navigation_smoke.tscn
"$GODOT" --headless --path "$ROOT" tests/scenes/core_services_smoke.tscn
"$GODOT" --headless --path "$ROOT" tests/scenes/settings_debug_smoke.tscn

echo '[checks] PASS'
