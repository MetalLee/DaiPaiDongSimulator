# M0-FND-03 验证报告

日期：2026-07-12

## 范围

验证 typed EventStream、订阅生命周期、GameClock Pause/1×/2×/4×、确定性随机、稳定 ID、Core/Godot 模块边界以及 `/root/AppServices` 组合根。未实现订单、烹饪、存档、内容加载或新 UI。

## 测试先行

- 单元测试首次命令退出 1：CS0234/CS0246，缺少 Events/Time/Randomness/Identifiers，与功能未实现一致。
- CoreServices 场景测试首次 build 退出 1：缺少 AppServices，与组合根未实现一致。
- 没有删除或弱化失败断言。

## 最终结果

- `dotnet build DaiPaiDongSimulator.sln --configuration Debug`：退出 0，0 警告/0 错误。
- `dotnet test tests/unit/NightHongKong.Core.Tests.csproj`：退出 0，22 passed（本任务新增 17）。
- `tools/run_checks.ps1`：退出 0。
- `core_services_smoke.tscn`：退出 0；Pause/1×/2×/4×、取消订阅、随机与稳定 ID 通过。
- `scene_smoke.tscn`、`navigation_smoke.tscn`：退出 0；现有场景和往返流程未破坏。

## 运行态验收

Godot 日志显示 Paused→OneX→TwoX→FourX→Paused；分别跨越逻辑分钟 1、2、3。取消测试订阅后全局时钟继续发布分钟 4，而测试订阅没有再次收到事件。两个现有场景使用 OpenGL Compatibility 实际渲染为 1920×1080 并检查，无布局退化。

截图：`screenshots/main_menu00000001.png`、`screenshots/restaurant00000001.png`。完整命令输出：`logs/run_checks.log`。

## 结论

M0-FND-03 的完成标准均满足，状态为 Done。本任务没有新增需要人工确认的 UI、动画、导航或手感功能。
