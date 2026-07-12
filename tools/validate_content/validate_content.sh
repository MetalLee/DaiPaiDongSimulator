#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
required=(
  project.godot DaiPaiDongSimulator.csproj
  scenes/app/main_menu.tscn scenes/restaurant/restaurant.tscn
  docs/PROJECT_BRIEF.md docs/GAME_DESIGN.md docs/ARCHITECTURE.md
  docs/DATA_MODEL.md docs/STATE_MACHINES.md docs/UI_ART_SPEC.md
  docs/ASSET_PIPELINE.md docs/TESTING_STRATEGY.md docs/DECISIONS.md
  docs/IMPLEMENTATION_STATUS.md docs/tasks/TASK_INDEX.md docs/tasks/DEPENDENCY_GRAPH.md
)

for file in "${required[@]}"; do
  [[ -f "$ROOT/$file" ]] || { echo "Missing required file: $file" >&2; exit 1; }
done

grep -Fq 'run/main_scene="res://scenes/app/main_menu.tscn"' "$ROOT/project.godot"
grep -Fq 'renderer/rendering_method="gl_compatibility"' "$ROOT/project.godot"

task_count="$(grep -hE '^# M[0-6]-(FND|VS|CORE|AI|PROG|PRES|REL)-[0-9]{2}' "$ROOT"/docs/tasks/milestone-*.md | wc -l | tr -d ' ')"
[[ "$task_count" == 50 ]] || { echo "Expected 50 task definitions, found $task_count" >&2; exit 1; }

while IFS= read -r -d '' file; do
  grep -Fq '[resource]' "$file" || { echo "Invalid .tres without [resource]: $file" >&2; exit 1; }
done < <(find "$ROOT/data" -type f -name '*.tres' -print0 2>/dev/null || true)

recipe_ids=(
  dry_fried_beef_ho_fun garlic_water_spinach salt_and_pepper_shrimp black_pepper_beef
  claypot_rice sizzling_chicken_claypot black_bean_pork_ribs preserved_radish_omelette
)
business_dirs=()
for directory in App Gameplay Presentation UI Debug; do
  [[ -d "$ROOT/src/$directory" ]] && business_dirs+=("$ROOT/src/$directory")
done
for recipe_id in "${recipe_ids[@]}"; do
  if ((${#business_dirs[@]} > 0)) && \
      grep -RFl --include='*.cs' "$recipe_id" "${business_dirs[@]}" >/dev/null 2>&1; then
    echo "Hardcoded recipe ID '$recipe_id' found in business/presentation code." >&2
    exit 1
  fi
done

if [[ -n "${GODOT_BIN:-}" ]]; then
  GODOT="$GODOT_BIN"
elif command -v godot >/dev/null 2>&1; then
  GODOT="$(command -v godot)"
elif command -v godot4 >/dev/null 2>&1; then
  GODOT="$(command -v godot4)"
else
  echo 'Godot .NET executable not found for content validation. Set GODOT_BIN.' >&2
  exit 127
fi

"$GODOT" --headless --path "$ROOT" tests/scenes/content_validation.tscn
"$GODOT" --headless --path "$ROOT" tests/scenes/content_resource_smoke.tscn

echo "[content] PASS: harness files present, $task_count tasks and production .tres content"
