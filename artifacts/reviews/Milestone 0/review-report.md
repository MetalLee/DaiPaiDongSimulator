# Milestone 0 审查报告

日期：2026-07-13

审查范围：M0-FND-01～M0-FND-06 及其代码、场景、测试、脚本和验证工件。

审查方式：玩法/状态机、测试/异常路径、Godot 场景/表现、架构/性能四个独立视角；P1-1 修复轮次仅修改 Windows 门禁和隔离测试 fixture，未修改玩法代码。

## 总体结论

**Pass**

M0 是工程基础里程碑，不是纵向切片。按任务定义，本阶段可玩的端到端流程是“主菜单 → 空餐厅 → 主菜单”，顾客、入座、下单、制作、装盘、上菜、结账和清理属于 M1，不应因其尚未实现而判 M0 失败。

本次重新执行的 Windows 正常流程全部通过：工程可构建，45 个 .NET 测试通过，生产内容无 issue，主菜单/餐厅可加载并往返，时钟、设置、DebugPanel 和失败传播 smoke 均通过。没有发现依赖调试功能才能继续、动画提交业务结果、固定业务假数据、订单/工位/人物状态不一致或当前流程永久卡死。

P1-1 已于 2026-07-13 关闭：Windows 门禁现在对 Godot 启动、内容校验和每个场景 smoke 使用可配置超时；超时会终止整个子进程树、返回非零并保留 Failed JSON 及 stdout/stderr。永不退出 fixture 在 3 秒后稳定失败，外部 20 秒保护未触发，正常六阶段门禁随后退出 0。根据项目负责人明确的环境边界，本阶段不要求 PowerShell/Bash 一致性或 Bash 实跑。

## 阻塞问题 P0

未发现 P0。

## 严重问题 P1

未发现未关闭的 P1。

已关闭：P1-1（Godot Headless 缺少超时看门狗）。实现位于 `tools/run_checks.ps1`；回归 fixture 为 `tests/scenes/harness_hang_probe.tscn`，自动验证位于 `tools/test_harness.ps1`。超时摘要证据位于 `artifacts/validation/M0-FND-05/hang-probe/check-summary.json`。

## 普通问题 P2

### P2-1：Esc 返回没有通过真实输入的导航 smoke

`tests/scenes/NavigationSmokeTests.cs:27-32` 直接发出按钮 `Pressed` 信号；没有覆盖 `src/Gameplay/Restaurant/RestaurantRoot.cs:35-45` 的 `ui_cancel`、handled 状态及重复导航边界。现有 `SettingsDebugSmokeTests` 只证明 DebugPanel 打开时 Esc 优先关闭面板。

### P2-2：设置取消测试没有到达写入后的清理路径

`tests/unit/SettingsServiceTests.cs:63-79` 在调用 `Save` 前就取消 token，只命中 `src/Core/Settings/SettingsService.cs:57`。测试名声称验证临时文件清理，但临时文件实际未创建，未覆盖写完临时文件后在 `:68-76` 取消/异常的恢复行为。

### P2-3：场景生命周期释放只有实现，没有运行态泄漏断言

`MainMenu._ExitTree` 和 `RestaurantRoot._ExitTree` 会解除事件与按钮信号，纯 Core 测试也证明 `Dispose` 幂等；但 scene/navigation smoke 没有多轮往返、退出后事件投递、订阅计数或 orphan Node 检查，尚不能证明真实场景切换不会累积订阅或 Node。

### P2-4：集成测试没有覆盖 Godot 组合根边界

`tests/integration/FoundationServicesIntegrationTests.cs:15-53` 直接组合纯 Core 类型，与部分单元测试重叠。它没有实例化 `AppServices`，没有覆盖 `user://` 设置路径、ContentCatalogLoader、Autoload 初始化/退出或设置应用事件。

### P2-5：正常 PowerShell 日志没有保留原生命令输出

`tools/run_checks.ps1` 的看门狗现已单独保留并回放每个 Godot/内容子进程的 stdout/stderr，Godot 输出可复核；但 `Start-Transcript` 仍不能完整捕获 build/test 的原生 stdout。TRX/JUnit 可以复核 .NET 测试，统一主日志仍不是所有命令输出的单一完整副本。

### P2-6：场景切换错误只记录日志，调用方忽略返回值

`SceneNavigator.ChangeTo` 返回 `Error`，但 `src/UI/MainMenu.cs:43-44` 和 `src/Gameplay/Restaurant/RestaurantRoot.cs:44-45` 均丢弃结果。当前固定路径有效，失败后仍留在原场景且可重试，不构成卡死；但导出缺场景时玩家只会看到按钮无响应。

### P2-7：时钟订阅者异常在应用边界仅记录，失败分钟不会重投

`GameClock` 会在发布前推进 `_publishedMinutes`；`src/App/AppServices.cs:102-116` 捕获聚合异常后只写日志。当前 M0 订阅者没有失败，但进入 M1 后，某个业务订阅者抛错可能永久错过该逻辑分钟并形成状态分歧，应在引入业务订阅前明确暂停、失败事件或恢复策略。

### P2-8：DebugPanel 不是编译期 Debug-only

`project.godot:10-12` 在所有构建中无条件注册 DebugPanel Autoload；`OS.IsDebugBuild()` 只阻止显示，节点仍初始化并订阅设置事件。当前面板只读且不参与导航，不是玩法阻塞，但与文档“仅 Debug build”表述不完全一致，并带来 Release 中不必要的常驻节点。

### P2-9：验证工件未从 Godot 的 `res://` 扫描范围隔离

`artifacts/` 下没有 `.gdignore`。本轮执行 `Godot --headless --editor --quit` 时，编辑器实际扫描并导入了验证目录中的 PNG/WAV，生成了 `.import` sidecar（审查结束前已移除本轮生成的 4 个 sidecar）。这会污染导入缓存、增加扫描时间，并在未来默认导出规则下带来验证素材进入包体的风险。

### P2-10：生产 Godot 程序集直接编译场景测试和故障 fixture

`DaiPaiDongSimulator.csproj:15` 将 `tests/scenes/**/*.cs` 编入游戏程序集，其中 `HarnessFailureProbe.cs:7` 会执行 `Quit(23)`。正常场景没有引用该 fixture，因此当前不会误退出；但测试代码、故障入口和运行时程序集/资源树未隔离，未来导出配置失误可能把测试入口带入发布包。

## 视觉待确认

- 已实际读取 1280×720 与 1920×1080 的主菜单、餐厅和 DebugPanel 渲染截图；未看到文字截断、锚点溢出、场景资源丢失或脚本引用丢失。Headless editor、scene smoke、navigation smoke 和 Debug smoke 均退出 0。
- M0 场景没有角色、Sprite、动画、碰撞、Y Sort、世界空间 UI 或导航网格；这些属于后续任务，当前不适用。
- `NEEDS_HUMAN_VISUAL_REVIEW`：本轮没有进行持续的真人键盘/鼠标 GUI 会话。现有证据是实际渲染截图加 Headless 输入测试，仍需人工在一个会话中复核窗口从 1920×1080 切换到 1280×720、Tab/方向键焦点、Esc 返回、F3/Esc 优先级以及 DebugPanel 显示时鼠标输入是否符合预期。

## 测试结果

| 命令 | 退出码 | 结果 |
|---|---:|---|
| `dotnet build DaiPaiDongSimulator.sln --configuration Debug --nologo` | 0 | 0 警告、0 错误 |
| `dotnet test DaiPaiDongSimulator.sln --configuration Debug --no-build --nologo` | 0 | Unit 43/43；Integration 2/2 |
| `tools/run_checks.ps1 -GodotBin <4.6.3 console> -ArtifactsDirectory artifacts/validation/milestone-0-review-watchdog` | 0 | 带 30 秒默认看门狗的 build、unit、integration、Godot startup、content、4 个 scene smoke 全部通过 |
| `tools/test_harness.ps1 -GodotBin <4.6.3 console>`（修复前） | 1（预期） | hang fixture 超过外部 20 秒保护，准确证明门禁缺少自身超时 |
| `tools/test_harness.ps1 -GodotBin <4.6.3 console>`（修复后） | 0 | 显式失败 23、非法路径、缺失运行时、3 秒 hang timeout 均正确非零传播并留证 |
| `Godot --headless --path . --quit-after 1` | 0 | 主场景、AppServices、2 个内容资源、MainMenu 正常启动 |
| `Godot --headless --editor --quit` | 0 | 编辑器资源扫描和 C# 类注册通过；同时暴露 artifacts 未隔离问题 |
| `Godot --headless --path . tests/scenes/scene_smoke.tscn` | 0 | 主菜单和餐厅加载/实例化通过 |
| `Godot --headless --path . tests/scenes/navigation_smoke.tscn` | 0 | M0 E2E：MainMenu → Restaurant → MainMenu 通过；使用按钮信号，未覆盖 Esc |
| 无效 content fixture | 1（预期） | 精确输出 `CONTENT_MISSING_REFERENCE`、资源路径与字段 |
| 首次以 `artifacts/reviews/...` 调用检查脚本 | 1（预期） | 工件目录越界被路径保护拒绝；改用允许目录后退出 0 |
| `tools/run_checks.sh` | 不适用 | 当前里程碑按负责人确认仅验收 Windows；不要求 Bash 实跑或脚本一致性 |

本次运行生成的隔离证据位于 `artifacts/validation/milestone-0-review/`。没有发现 skipped 测试、明显弱断言或删除失败测试的运行态证据；由于仓库大部分内容仍未跟踪，无法用历史 diff 证明过去从未删除测试。

## 建议修复顺序

1. **补充 Esc 真实输入端到端测试（P2-1）**
   - 文件范围：`tests/scenes/NavigationSmokeTests.cs` 或新增独立 cancel smoke；`tools/run_checks.ps1/.sh`。
   - 回归测试：向餐厅注入 `InputEventAction(ui_cancel)`，断言只导航一次、返回 MainMenu、StartButton 获得焦点、Clock 为 Paused。

2. **补充设置写入中断点测试（P2-2）**
   - 文件范围：`src/Core/Settings/SettingsService.cs` 的最小文件操作边界、`tests/unit/SettingsServiceTests.cs`。
   - 回归测试：临时文件写完后取消/模拟替换失败，断言旧文件不变、临时文件删除、异常类型稳定；正常保存仍原子替换。

3. **增加场景生命周期泄漏 smoke（P2-3）**
   - 文件范围：`tests/scenes/NavigationSmokeTests.cs` 或新 lifecycle smoke；如需可观察性，只在测试边界增加计数。
   - 回归测试：多轮往返后发布速度/分钟事件，退出场景不再接收；检查 orphan Node/订阅数量回到基线。

4. **增加 Godot 组合根集成 smoke（P2-4）**
   - 文件范围：新增 `tests/scenes/app_services_integration_smoke.*`；保留现有纯 .NET 集成测试。
   - 回归测试：AppServices 初始化、2 个内容条目/0 issue、设置更新事件、退出释放均通过；损坏设置安全回默认。

5. **让验证日志完整捕获 stdout/stderr（P2-5）**
   - 文件范围：`tools/run_checks.ps1`、`tools/run_checks.sh`、`tools/test_harness.ps1`。
   - 回归测试：日志必须包含 build 结果、unit/integration 计数和每个 Godot smoke 唯一 PASS 标记；注入 `SCRIPT ERROR` 时脚本非零且日志保留错误。

6. **处理导航失败与时钟订阅异常策略（P2-6/P2-7）**
   - 文件范围：`src/App/SceneNavigator.cs`、`src/UI/MainMenu.cs`、`src/Gameplay/Restaurant/RestaurantRoot.cs`、`src/App/AppServices.cs` 及对应测试。
   - 回归测试：无效场景路径保持当前场景并给出可观察错误；失败分钟不会静默丢失，策略应能暂停或进入明确失败状态。

7. **明确 Release DebugPanel 装载策略（P2-8）**
   - 文件范围：`project.godot`、`src/Debug/DebugPanel.cs`、构建/导出配置及 settings debug smoke。
   - 回归测试：Debug build 可 F3 打开；Release 中 DebugPanel 不存在或完全不处理输入/订阅，正式导航不受影响。

8. **把验证工件从 Godot 资源扫描中隔离（P2-9）**
   - 文件范围：新增 `artifacts/.gdignore`；必要时检查 `export_presets.cfg` 的资源过滤，不移动既有审查报告。
   - 回归测试：清理导入缓存后执行 Headless Editor 扫描，确认不再导入 `artifacts/` PNG/WAV；场景 smoke 和 Markdown 证据读取仍正常。

9. **隔离测试场景程序集/发布资源（P2-10）**
   - 文件范围：`DaiPaiDongSimulator.csproj`、`tests/scenes/**`、测试运行入口和未来导出配置。
   - 回归测试：Headless scene tests 仍可编译执行；发布程序集/导出包不包含 `HarnessFailureProbe` 和测试场景；故障传播自测仍能获得退出码 23。

## 是否允许进入下一 Milestone

**允许进入 M1。**

不存在 P0 或未关闭的 P1。P1-1 的 Windows 超时、进程树清理、非零传播和 Failed 摘要均已有自动化处理结果，正常门禁也已回归通过。剩余 P2 有独立修复计划，但不阻塞 M1 开始；`NEEDS_HUMAN_VISUAL_REVIEW` 项应在涉及对应 UI/输入修改时继续复核。
