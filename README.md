# 《夜香江：大排档》

Godot 4.6.3 .NET / C# / .NET 8 的 2D 单机模拟经营项目。当前处于工程初始化阶段：可从主菜单进入分层占位餐厅并返回；完整经营玩法按 `docs/tasks/` 的里程碑纵向推进。

## 快速开始

前置：.NET SDK 8.0.421，以及 Godot 4.6.3 .NET。若 Godot 不在 PATH，可设置 `GODOT_BIN` 为可执行文件绝对路径。

```powershell
dotnet build DaiPaiDongSimulator.sln
dotnet test tests/unit/NightHongKong.Core.Tests.csproj
./tools/run_checks.ps1
```

Linux/macOS 使用 `./tools/run_checks.sh`。设计分辨率为 1920×1080，最低验收分辨率为 1280×720，渲染方法为 `gl_compatibility`。

## 项目入口

- `project.godot`：Godot 工程配置。
- `scenes/app/main_menu.tscn`：主菜单。
- `scenes/restaurant/restaurant.tscn`：空餐厅 Harness。
- `docs/IMPLEMENTATION_STATUS.md`：唯一实施状态来源。
- `docs/tasks/TASK_INDEX.md`：50 个纵向任务。
- `tools/run_checks.ps1` / `.sh`：统一检查入口。

概念图仅用于构图与氛围分析，不是可发布资产，也不会作为全屏交互背景使用。

Debug 构建可按 F3 打开只读诊断面板，Esc 优先关闭面板；它不提供业务捷径，也不是正式流程依赖。
