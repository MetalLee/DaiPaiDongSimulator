# 测试策略

## 分层

- 单元：纯 .NET，覆盖状态迁移、预留、任务图、原子领取、质量/满意度、成长、日结、存档迁移。
- 集成：组合库存→订单→烹饪→出品→经济，使用假 GameClock 和确定性随机源。
- 场景烟雾：Godot Headless 加载主菜单/餐厅，再逐步覆盖顾客、订单、菜、上菜、结账、日结。
- 人工试玩：分辨率、输入、手感、动画、UI、错误态，输出截图/录像与报告。

## 统一命令

`tools/run_checks.ps1` / `.sh` 顺序执行 build、单元测试、集成测试、Godot Headless、内容校验、场景烟雾；任一步骤失败即非零退出。可用 `GODOT_BIN` 指定引擎。Windows PowerShell 对 Godot/内容子进程使用默认 30 秒看门狗，可用 `-GodotTimeoutSeconds` 或 `GODOT_TIMEOUT_SECONDS` 覆盖；超时会终止进程树并保存 Failed 摘要。PowerShell 支持 `-ArtifactsDirectory` / `-SceneSmokeScene`，Bash 对应 `--artifacts-dir` / `--scene-smoke`；覆盖路径仅允许位于工作区既定目录。测试结果同时输出 TRX 与 JUnit，运行日志及通过/失败 JSON 摘要写入任务验证目录。`tools/test_harness.ps1` 用显式失败、永不退出场景验证非零传播、超时清理、非法输入和缺失运行时。没有实际运行不得记为通过。

## 必测不变量

库存可用量不为负；预留只提交/释放一次；同一任务只有一个 owner；订单取消后无资源残留；菜谱无环且终点可达；所有订单项完成才完成订单；日结账本守恒；存档失败不破坏主档。

## 里程碑门禁

每个里程碑创建 `artifacts/validation/milestone-N/{validation-report.md,screenshots,logs,test-results}`，有条件再录 `gameplay.mp4`。编译、单测和 Headless 不能替代 GUI 试玩；无法视觉验证时明确标记 `NEEDS_HUMAN_VISUAL_REVIEW`。
