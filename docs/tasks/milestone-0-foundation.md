# Milestone 0：工程基础

# M0-FND-01：仓库审计、版本确认和现有资源分析
## 状态
Done
## 目标
形成可复核的仓库、工具链、Git 修改和概念图基线。
## 玩家价值
避免后续升级或覆盖导致返工，锁定可运行起点。
## 范围
审计 tracked/untracked 文件、Godot/.NET、概念图尺寸与构图、保留项。
## 非范围
下载引擎、制作正式资源或实现玩法。
## 前置依赖
无。
## 预计文件
`docs/IMPLEMENTATION_STATUS.md`、`docs/UI_ART_SPEC.md`、`docs/DECISIONS.md`。
## 接口约定
输入为仓库与本机环境；输出为版本和保留清单，无运行时接口。
## 风险
把 NuGet SDK 误判成引擎；覆盖用户未跟踪概念图。
## 自动化测试
`git status --short`、`dotnet --info`、概念图文件/尺寸检查。
## 手动验收
逐项核对审计记录与仓库事实，打开两张概念图确认可读。
## 完成标准
- [x] 版本、资源和修改基线已记录。
- [x] 概念图存在且仅作参考。
## 完成记录
修改文件见实施状态；审计命令退出码 0；两图已人工读取；无截图输出；已知问题：未发现 Godot 可执行文件。

# M0-FND-02：Godot C# 最小项目、主菜单和场景切换
## 状态
Done
## 目标
启动到主菜单，可进入空餐厅并用按钮/Esc 返回。
## 玩家价值
提供第一条可触达、可继续迭代的游戏入口。
## 范围
Godot/.NET 配置、16:9 缩放、主菜单、分层空餐厅、导航和退出。
## 非范围
玩家移动、顾客、订单、正式 Theme/美术。
## 前置依赖
M0-FND-01。
## 预计文件
`project.godot`、`DaiPaiDongSimulator.csproj`、`scenes/app/main_menu.tscn`、`scenes/restaurant/restaurant.tscn`、`src/App/SceneNavigator.cs`、`src/UI/MainMenu.cs`、`src/Gameplay/Restaurant/RestaurantRoot.cs`。
## 接口约定
`SceneNavigator.ChangeTo(SceneTree,string)->Error`；固定语义场景路径。
## 风险
C# assembly 未被引擎导入、锚点在 720p 溢出、场景切换后信号残留。
## 自动化测试
solution build；Headless 加载两场景；scene smoke 逐个实例化。
## 手动验收
在 1920×1080 与 1280×720 启动、键盘聚焦、进入、Esc 返回、退出。
## 完成标准
- [x] 文件与导航已实现。
- [x] Godot Headless 与双分辨率 GUI 已实跑。
## 完成记录
修改工程、场景、导航、UI 与 smoke 测试；`tools/run_checks.ps1` 退出 0；Headless 场景和按钮往返通过；720p/1080p 实际渲染截图位于 `artifacts/validation/milestone-0/screenshots/`，视觉检查无溢出；已知问题：Godot 仅用官方便携包临时验证，本机未安装/未入 PATH。

# M0-FND-03：核心目录、模块边界、事件总线和基础服务
## 状态
Done
## 目标
可运行场景通过组合根获得 GameClock、随机、事件与 ID 服务。
## 玩家价值
暂停/倍速和可恢复流程拥有可靠技术基础。
## 范围
模块引用约束、typed event stream、订阅句柄、GameClock、IRandomSource、稳定 ID、组合根演示。
## 非范围
订单、烹饪或存档业务。
## 前置依赖
M0-FND-01、M0-FND-02。
## 预计文件
`src/Core/Time/*`、`src/Core/Events/*`、`src/Core/Random/*`、`src/App/AppServices.cs`、`tests/unit/CoreServicesTests.cs`。
## 接口约定
`IGameClock` 发出逻辑分钟；`IEventStream.Publish<T>`/`Subscribe<T>`；随机源可注入 seed。
## 风险
全局静态服务、订阅泄漏、暂停仍推进业务时间。
## 自动化测试
倍速/暂停、确定性随机、发布顺序、解除订阅和重复解除。
## 手动验收
调试日志显示暂停/1×/2×/4×逻辑分钟正确。
## 完成标准
- [x] 领域层无 Godot 依赖。
- [x] 场景生命周期正确释放订阅。
## 完成记录
新增 `src/Core/Events|Time|Random|Identifiers`、`src/App/AppServices.cs`、17 项 Core 单测与 `core_services_smoke`，并增量修改 `project.godot`、两个场景脚本、场景 smoke 和统一检查脚本。测试先行命令初次退出 1（CS0234/CS0246，目标类型缺失）；实现后目标测试 17/17、全量测试 22/22、build 0 警告/0 错误、`tools/run_checks.ps1` 与 Godot smoke 均退出 0。运行态确认 Pause/1×/2×/4×、订阅取消、随机和稳定 ID；证据在 `artifacts/validation/M0-FND-03/`。已知问题：本任务不提供 UI 时钟控件，该功能属于后续任务。

# M0-FND-04：数据定义、内容加载和内容校验器
## 状态
Done
## 目标
至少一组真实 `.tres` 内容可加载，错误引用能给出定位明确的失败。
## 玩家价值
新增菜谱和角色无需改业务脚本。
## 范围
核心 Resource 定义、内容目录、ID 注册表、重复/缺失引用/步骤图校验、CLI/Headless validator。
## 非范围
8 道完整菜或烹饪执行器。
## 前置依赖
M0-FND-03。
## 预计文件
`src/Content/Definitions/*`、`src/Content/ContentCatalog.cs`、`src/Content/ContentValidator.cs`、`data/*`、`tests/unit/ContentValidatorTests.cs`。
## 接口约定
加载输出只读 Catalog；校验输出 `ContentIssue(code,path,message,severity)`。
## 风险
Resource 循环引用、大小写跨平台差异、编辑器可加载但导出缺资源。
## 自动化测试
合法内容、重复 ID、缺引用、错误工位、配方环与不可达终点。
## 手动验收
编辑一个无效 `.tres`，Headless 报路径和错误码；恢复后通过。
## 完成标准
- [x] validator 非零退出阻断错误内容。
- [x] 业务脚本无硬编码菜品 ID。
## 完成记录
新增 10 类 Godot Resource、纯 C# ContentEntry/Issue/Validator、递归 Loader、只读 Catalog、`difficulty_standard`/`day_01` 真实 `.tres`、生产/Resource/无效 fixture Headless 场景，并升级跨平台内容检查脚本。测试先行命令退出 1（Core.Content 类型缺失）；实现后内容模型 9 个测试用例通过，生产验证/Resource smoke 退出 0，无效 fixture 以 `CONTENT_MISSING_REFERENCE` 定位准确并退出 1。业务/表现目录的 8 个已知菜品 ID 硬编码由检查脚本阻断。证据：`artifacts/validation/M0-FND-04、M0-FND-06/`。

# M0-FND-05：测试工程、构建脚本和 Headless 场景测试
## 状态
Done
## 目标
一条跨平台命令可靠执行构建、测试、内容与场景检查并留证。
## 玩家价值
降低回归与平台构建风险。
## 范围
测试分类、统一脚本、Headless runner、TRX/JUnit 和日志输出、失败传播。
## 非范围
CI 云服务和全量玩法测试。
## 前置依赖
M0-FND-02、M0-FND-03、M0-FND-04。
## 预计文件
`tests/integration/*`、`tests/scenes/*`、`tools/run_checks.ps1`、`tools/run_checks.sh`、`artifacts/validation/milestone-0/*`。
## 接口约定
`GODOT_BIN` 可覆盖引擎路径；任一步失败脚本非零退出。
## 风险
脚本吞掉 exit code、Headless 异步退出过早、Windows-only 路径。
## 自动化测试
执行两套脚本；故意破坏场景验证失败传播后恢复。
## 手动验收
检查报告、日志、测试结果与截图目录，不以编译代替 GUI。
## 完成标准
- [x] build/test/headless/content/scene smoke 全部实际通过。
- [x] M0 验证工件完整。
## 完成记录
新增独立集成测试工程、2 个跨服务集成用例、故障/永不退出注入场景和 Harness 自测；Windows PowerShell 门禁执行 build、43 个单元测试、2 个集成测试、Godot 启动、内容校验与 4 个场景 smoke，并输出 TRX、JUnit、日志和 JSON 摘要。测试先行分别证明旧脚本缺少场景注入契约和超时看门狗；实现后故障场景返回 23 被传播为非零，永不退出场景在 3 秒后终止进程树并生成 Failed 摘要，非法路径及缺失 Godot 均被拒绝，正常全流程退出 0。OpenGL Compatibility 1920×1080 主菜单与餐厅已实际渲染并检查。当前验收环境为 Windows，不要求 PowerShell/Bash 一致性；证据位于 `artifacts/validation/M0-FND-05/` 与 `artifacts/validation/milestone-0/`。

# M0-FND-06：输入映射、设置基础、日志和调试面板
## 状态
Done
## 目标
输入、设置、分类日志与可关闭调试面板在运行场景中可用。
## 玩家价值
键鼠操作一致，问题可诊断且调试入口不参与正式流程。
## 范围
语义 InputMap、设置 DTO/本地读写、日志级别、F3 debug overlay、Esc 栈规则。
## 非范围
正式设置全页面、手柄、遥测。
## 前置依赖
M0-FND-02、M0-FND-03。
## 预计文件
`project.godot`、`src/App/SettingsService.cs`、`src/App/AppLogger.cs`、`src/Debug/DebugPanel.cs`、`scenes/debug/debug_panel.tscn`、`tests/unit/SettingsTests.cs`。
## 接口约定
UI 只调用 settings commands；日志含级别/分类；release 可禁用 debug overlay。
## 风险
输入冲突、设置损坏、调试按钮成为通关依赖。
## 自动化测试
设置默认/往返/损坏回退、输入动作存在、日志过滤。
## 手动验收
键盘焦点、Esc、F3、日志级别与重启设置恢复。
## 完成标准
- [x] 正式流程不依赖 debug panel。
- [x] 设置失败安全回默认值。
## 完成记录
新增 8 个语义输入动作、版本化 AppSettings/SettingsService、日志级别、`SettingsChanged` 应用命令以及 Debug build 专用只读 DebugPanel。测试覆盖缺失/损坏/未知版本/越界设置回退、重启往返、取消写入保留旧文件、日志过滤、F3/Esc 栈和键盘焦点。F3 初次 smoke 退出 1 并指出映射 4194333 与实际 Key.F3=4194334，修复后通过。720p/1080p 实际渲染无溢出；正式导航不依赖面板。证据：`artifacts/validation/M0-FND-04、M0-FND-06/`。

## 里程碑验收

项目启动并在主菜单/空餐厅往返；`dotnet build`、`dotnet test`、Godot Headless 和场景加载全部实际通过；验证工件完整，否则不得标记 M0 Done。
