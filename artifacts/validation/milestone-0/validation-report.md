# Milestone 0 验证报告

日期：2026-07-12

状态：Done；M0-FND-01～06 全部完成。

## 自动化门禁

- `tools/run_checks.ps1 -GodotBin <Godot 4.6.3 console>`：退出 0。
- `dotnet build DaiPaiDongSimulator.sln --configuration Debug --nologo`：退出 0，0 警告、0 错误。
- 单元测试：43 passed / 0 failed / 0 skipped；集成测试：2 passed / 0 failed / 0 skipped。
- Godot 4.6.3 .NET Headless 启动、生产内容/Resource 校验、scene/navigation/core services/settings debug smoke 全部退出 0。
- `tools/test_harness.ps1`：退出 0；故障场景返回 23 后统一脚本非零退出并保留 `Failed` 摘要，非法路径及缺失运行时亦被拒绝。
- Windows 主机未安装 Bash，WSL 也无发行版；`.sh` 与 PowerShell 保持同序接口，但未将其标成已在本机执行。

## 运行态验收

- OpenGL Compatibility 实际渲染并人工读取 1920×1080 主菜单与空餐厅；标题、按钮、键盘焦点、返回入口、分区文字无溢出或遮挡。
- 既有 1280×720 与 1920×1080 主菜单、餐厅和 DebugPanel 截图仍位于本目录及各任务验证目录。
- 本任务最新截图：`../M0-FND-05/screenshots/main_menu00000000.png`、`../M0-FND-05/screenshots/restaurant00000000.png`。

## 证据

- 完整运行日志、JUnit/TRX、JSON 摘要：`../M0-FND-05/`。
- M0-FND-05 逐项报告：`../M0-FND-05/validation-report.md`。

视觉结论：M0 Foundation Harness 的占位场景与调试入口满足基础布局和可达性要求；正式玩法手感和正式 UI 属于后续里程碑。
