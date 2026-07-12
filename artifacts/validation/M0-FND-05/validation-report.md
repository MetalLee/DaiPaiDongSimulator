# M0-FND-05 验证报告

日期：2026-07-13

状态：Done

## 测试先行

- 命令：`tools/test_harness.ps1 -GodotBin <Godot 4.6.3 console>`。
- 首次退出码：1。
- 首次失败：`Harness did not reach the intentional scene failure; its test injection contract is missing.`，与旧脚本缺少场景注入及失败证据契约一致。
- 实现后退出码：0；故障场景返回 23，被 `run_checks.ps1` 传播为非零并生成 `failure-probe/check-summary.json`（`status=Failed`）。非法场景路径和不存在的 Godot 路径均非零退出。
- 看门狗测试先行退出码：1；永不退出场景超过外部 20 秒保护，证明旧门禁会永久等待。实现后该场景在内部 3 秒超时终止进程树，生成 `hang-probe/check-summary.json`（`status=Failed`、failure 含 timeout），Harness 自测退出 0。

## 自动化结果

- `tools/run_checks.ps1 -GodotBin <Godot 4.6.3 console>`：退出 0。
- solution build：0 警告、0 错误。
- `tests/unit/NightHongKong.Core.Tests.csproj`：43/43 通过。
- `tests/integration/NightHongKong.Integration.Tests.csproj`：2/2 通过，覆盖跨服务正常组合及订阅取消边界。
- Godot Headless：启动、内容校验、scene/navigation/core services/settings debug smoke 全部通过。
- 证据：`logs/run_checks.log`、`check-summary.json`、`test-results/*.trx`、`test-results/*.xml`、`failure-probe/`、`hang-probe/`。
- 当前验收环境为 Windows；按项目负责人确认，不要求 Bash 实跑或 PowerShell/Bash 一致性。

## 运行态验收

- 使用 Godot 4.6.3 Movie Maker + OpenGL Compatibility 实际渲染 1920×1080 主菜单与餐厅，两个命令退出码均为 0。
- 人工读取结果：标题、按钮、焦点框、返回入口和餐厅分区均清晰，无溢出或遮挡。
- 截图：`screenshots/main_menu00000000.png`、`screenshots/restaurant00000000.png`。
- 本任务不新增 UI、动画、导航或玩法交互；既有双分辨率/F3/Esc 验收由对应 M0 任务证据覆盖。

## 完成标准

- [x] build/test/headless/content/scene smoke 全部实际通过。
- [x] TRX、JUnit、日志、JSON 摘要及故障证据完整。
- [x] M0 验证工件完整。

## 已知问题

- 本报告范围内没有未关闭的 P0/P1；剩余审查 P2 见 `artifacts/reviews/Milestone 0/review-report.md`。
