# 实施状态

更新日期：2026-07-12。本文件是任务状态唯一汇总；任务详情中的状态随实现同步更新。

## 仓库审计

- 初始提交：`49e3b58 Initial commit`，分支 `full-dev`。
- 开始时 tracked 内容仅 README 与 `.gitignore`；用户未跟踪内容为 `AGENTS.md` 和两张概念图，均保留。
- 两张概念图存在且可读，均为 1672×941 PNG；未发现其他 Godot 工程、代码或资源。
- 安装 .NET SDK 8.0.421 与 10.0.300；工程通过 `global.json` 使用 8.0.421。
- Godot 4.6.3 .NET 位于 `D:\Godot_v4.6.3-stable_mono_win64`；NuGet 缓存与工程 SDK 同为 4.6.3。

## 当前完成

- M0-FND-01：Done（审计、版本与概念图分析已记录）。
- M0-FND-02：Done（工程、主菜单、空餐厅、往返导航、Headless 与 720p/1080p 渲染验收已完成）。
- M0-FND-03：Done（纯 Core 事件流、GameClock、确定性随机、稳定 ID、Autoload 组合根与场景订阅生命周期已完成）。
- M0-FND-04：Done（10 类 Resource、递归目录加载、只读 Catalog、引用/菜谱图校验和 Headless 非零门禁已完成）。
- M0-FND-05：Done（独立集成测试、跨平台统一检查、TRX/JUnit/日志留证、故障传播与场景 smoke 门禁已完成）。
- M0-FND-06：Done（语义 InputMap、版本化设置、日志级别、F3/Esc 只读 DebugPanel 已完成）。
- M1-VS-01～M6-REL-06：Not Started。

## 验证状态

使用本机 `D:\Godot_v4.6.3-stable_mono_win64` 验证：`tools/run_checks.ps1` 退出 0；build 为 0 警告/0 错误，43 个单元测试与 2 个集成测试通过，TRX/JUnit、完整日志和 JSON 摘要已保留。生产内容加载 2 个 `.tres`、0 issue；语义无效 fixture 精确报 `CONTENT_MISSING_REFERENCE` 并退出 1。全部既有 smoke、内容 Resource smoke、F3/Esc/焦点 smoke 通过；故障场景、非法路径、缺失运行时均确认非零传播。M0 运行态与里程碑证据位于 `artifacts/validation/M0-FND-05/` 和 `artifacts/validation/milestone-0/`。本机无 Bash 且 WSL 未安装发行版，未虚报 `.sh` 执行结果。

## 下一任务

推荐 M1-VS-01：玩家、移动和交互提示。M0-FND-01～06 已全部完成并通过 M0 里程碑门禁。
