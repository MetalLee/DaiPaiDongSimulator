# 技术架构

## 边界

```text
Content(Resource/.tres) -> Domain(Core/Gameplay pure C#) -> Application services
                                                    -> Presentation adapters -> Scene/UI
Infrastructure(save, clock, random, audio) --------^          |
Event stream <-------------------------------------------------+
```

- `src/Core`：无 Godot 依赖的稳定值对象、规则与契约，可用普通 .NET 测试。
- `src/Content`：Resource 定义、目录加载、交叉引用校验。
- `src/Gameplay`：按 Day/Economy/Inventory/Orders/Recipes/Cooking/Stations/Tasks/Tables/Customers/Workers/Progression/Satisfaction 分域。
- `src/Presentation`：Actor、动画、交互、特效、音频适配；不得拥有业务真相。
- `src/UI`：View/Presenter；只发命令、读查询模型或订阅事件。
- `src/App`：组合根、场景导航、日志、存档等生命周期。

## 关键规则

聚合以稳定 ID 关联；跨聚合操作由应用服务编排。库存、工位、任务、菜品的领取/预留必须原子化并带 owner token。取消路径幂等释放。时间和随机数可注入。事件订阅以生命周期句柄解除；高频状态采用显式脏标记/事件，不在 `_Process` 扫描全量对象。

## 场景职责

Godot Node 负责输入、表现、导航与生命周期桥接。领域对象不继承 Node。动画事件仅触发视听反馈；烹饪、进食、结账等都有逻辑计时与超时保护。

## 当前骨架

`SceneNavigator` 统一场景跳转，`AppLogger` 给出分类日志；主菜单与空餐厅可往返。

`AppServices` 是 `/root/AppServices` Autoload 组合根，持有并以接口暴露 `IEventStream`、`IGameClock`、`IRandomSource`、`IStableIdGenerator`。它是有生命周期的 Node 实例，不是静态服务定位器；场景只取得所需服务，并在 `_ExitTree` 释放订阅。

`EventStream` 同步、强类型并保持订阅顺序。发布使用订阅快照；订阅句柄可重复 Dispose；某个订阅者失败不会阻止同次发布的后续订阅者，发布结束后聚合抛出异常。

`GameClock` 默认暂停，支持 Pause/1×/2×/4×。Godot `_Process(delta)` 只把真实 elapsed time 传入纯 C# 时钟，时钟按“现实 1 秒=游戏 1 分钟”换算并发布跨越的每个整分钟，因此不依赖帧数。随机源由显式 seed 构造；稳定 ID 封装非空 Guid 并可文本往返。

内容层分为两部分：`src/Content/Definitions` 是 Godot Resource 和 `.tres` 适配层；`src/Core/Content` 是无 Godot 依赖的校验模型与规则。`ContentCatalogLoader` 以 Ordinal 路径/ID 规则递归加载，`ContentCatalog` 只读暴露类型索引，`ContentValidator` 映射后检查全局 ID、引用和菜谱 DAG。非法内容由独立 Headless runner 非零退出，运行场景不使用硬编码菜品 ID。

设置由纯 C# `SettingsService` 负责 JSON、校验、临时文件和原子替换。`AppServices.UpdateSettings` 是唯一应用命令：保存成功后才应用音量、全屏、日志级别并发布 `SettingsChanged`；损坏或未知版本保留原文件并安全回默认值。DebugPanel 是 Debug build 专用只读 Autoload，F3 打开、Esc 优先关闭，不提供业务命令。
