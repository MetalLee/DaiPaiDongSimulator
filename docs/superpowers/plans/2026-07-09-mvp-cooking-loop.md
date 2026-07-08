# MVP Cooking Loop Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Replace the simplified one-ingredient cooking loop with an MVP loop using an ingredient cabinet hotbar, recipe validation, manual dish pickup, and unified station interaction.

**Architecture:** Keep station interactions under the `Station` base class and add only small helpers to `RecipeDatabase`, `Player`, `Hud`, and `CookingStation`. Ingredient definitions remain data-driven in `data/*.json`, while UI listens to player state changes through signals.

**Tech Stack:** Godot 4.6, GDScript, JSON data files, no C#, no new dependencies.

## Global Constraints

- 本项目是 Godot 4 + GDScript 横版经营模拟游戏。
- 优先保证可运行。
- 不要引入复杂依赖。
- 不要使用 C#。
- 所有新增逻辑应保持模块化。
- 数据尽量放在 `data/*.json`。
- 站点交互统一通过 `Station` 基类。
- UI 通过信号监听状态变化。
- 每次修改后检查项目结构和关键脚本是否可读。

---

### Task 1: Data and Player State

**Files:**
- Modify: `data/ingredients.json`
- Modify: `scripts/autoload/RecipeDatabase.gd`
- Modify: `scripts/actors/Player.gd`
- Test: `tests/MvpCookingLoopTests.gd`

**Interfaces:**
- Produces: `RecipeDatabase.ingredient_requires_prep(ingredient_id: String) -> bool`
- Produces: `Player.hotbar_slots: Array[String]`
- Produces: `Player.select_hotbar_slot(index: int) -> void`
- Produces: `Player.return_unprepped_ingredient() -> bool`

- [ ] Add failing tests for prep metadata, hotbar selection, and `R` returning only unprepped ingredients.
- [ ] Implement ingredient `requires_prep` data and lookup helper.
- [ ] Implement player hotbar state, changed signals, numeric selection, and return behavior.
- [ ] Run the tests and verify they pass.

### Task 2: Ingredient Cabinet UI

**Files:**
- Modify: `scripts/stations/IngredientStation.gd`
- Modify: `scripts/ui/Hud.gd`
- Modify: `scenes/ui/Hud.tscn`

**Interfaces:**
- Consumes: `Player.set_hotbar_slot(index: int, ingredient_id: String) -> void`
- Produces: `Hud.open_ingredient_cabinet() -> void`
- Produces: `Hud.close_ingredient_cabinet() -> void`

- [ ] Make `IngredientStation.interact(player)` open the cabinet UI instead of giving a direct ingredient.
- [ ] Add a cabinet panel with ingredient buttons and 8 slot buttons.
- [ ] Make slot assignment update player hotbar state and bottom HUD text.
- [ ] Keep UI updates signal-driven from player state.

### Task 3: Recipe-Gated Cooking

**Files:**
- Modify: `scripts/stations/CookingStation.gd`
- Modify: `scripts/stations/WokStation.gd`
- Modify: `scripts/stations/ClaypotStation.gd`
- Modify: `scripts/stations/PrepStation.gd`
- Test: `tests/MvpCookingLoopTests.gd`

**Interfaces:**
- Produces: `CookingStation.inserted_ingredients: Array`
- Produces: `CookingStation.clear_inserted_ingredients(player) -> void`
- Produces: `CookingStation.try_discard_from_player(player) -> bool`

- [ ] Add failing tests for complete recipe matching, wrong ingredient rejection state, and clearing inserted ingredients.
- [ ] Make `E` insert held ingredients into a cooking station.
- [ ] Start cooking only when all required recipe ingredients are present in the correct station.
- [ ] Make `F` clear the nearest cooking station's inserted ingredients.
- [ ] Make cooked dishes stay in the cookware until the player picks them up manually.

### Task 4: Unified Controls, Scenes, and Docs

**Files:**
- Modify: `project.godot`
- Modify: `scenes/stations/WokStation.tscn`
- Modify: `scenes/stations/ClaypotStation.tscn`
- Modify: `scenes/stations/PrepStation.tscn`
- Modify: `scenes/stations/ServeStation.tscn`
- Modify: `README.md`
- Modify: `design/GAME_DESIGN.md`

**Interfaces:**
- Consumes: `interact`, `hotbar_1` through `hotbar_8`, `return_ingredient`, `discard_cookware`

- [ ] Remove station shortcut descriptions and keep station labels as position identifiers.
- [ ] Add main-row number key actions for hotbar slots.
- [ ] Add `R` for returning unprepped ingredients and `F` for clearing cookware.
- [ ] Update README and design documentation with the new MVP loop.
- [ ] Verify structure and key scripts are readable.
