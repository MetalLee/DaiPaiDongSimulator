# Milestone 1：第一条可玩纵向切片

# M1-VS-01：单餐厅场景、玩家移动、碰撞、导航和交互
## 状态
Not Started
## 目标
玩家能在分层餐厅中移动并对唯一高亮目标执行语义交互。
## 玩家价值
建立亲手经营的空间感和操作反馈。
## 范围
玩家 Actor、碰撞、NavigationRegion、InteractionSensor/Prompt、键鼠移动与阻挡。
## 非范围
顾客、工位逻辑、正式动画。
## 前置依赖
M0-FND-06。
## 预计文件
`scenes/restaurant/restaurant.tscn`、`scenes/actors/player.tscn`、`src/Presentation/Actors/PlayerController.cs`、`src/Presentation/Interaction/*`、`tests/scenes/PlayerInteractionSmoke.cs`。
## 接口约定
目标实现 `IInteractable` 适配器；命令含 actor/target/interaction ID。
## 风险
导航与碰撞不同步、多个目标争抢、720p 提示遮挡。
## 自动化测试
目标排序、距离淘汰、禁用目标、场景移动/交互 smoke。
## 手动验收
走遍可达区、撞墙、切换目标、键盘交互与提示。
## 完成标准
- [ ] 无穿墙/卡导航。
- [ ] 交互目标唯一且可读。
## 完成记录
完成后填写标准记录。

# M1-VS-02：单张餐桌、单名顾客、入座和离场
## 状态
Not Started
## 目标
一个顾客按状态机进店、入座并可沿出口离场，桌位所有权正确释放。
## 玩家价值
餐厅首次出现可服务对象。
## 范围
一桌一凳、顾客占位 Actor、Customer/Table runtime、入座/离场导航及超时。
## 非范围
排队、多人组、耐心和正式角色资源。
## 前置依赖
M1-VS-01。
## 预计文件
`src/Gameplay/Customers/*`、`src/Gameplay/Tables/*`、`scenes/customers/customer_placeholder.tscn`、`scenes/tables/table_01.tscn`、`tests/unit/TableStateTests.cs`。
## 接口约定
桌位 reserve/occupy/release 以 group ID 校验；发 CustomerStateChanged。
## 风险
顾客离场未释放桌、导航失败永久等待、重复坐席。
## 自动化测试
合法/非法桌态转换、重复释放、导航超时恢复。
## 手动验收
观察进店、坐下、起身、离店与桌位恢复。
## 完成标准
- [ ] 一桌仅一 owner。
- [ ] 离场后可再次分配。
## 完成记录
完成后填写标准记录。

# M1-VS-03：干炒牛河菜谱、初始食材和库存预留
## 状态
Not Started
## 目标
真实干炒牛河内容可校验，订单能原子预留并提交/释放食材。
## 玩家价值
制作行为开始消耗可信库存。
## 范围
牛河所需食材 `.tres`、步骤图、初始库存、reservation token 与缺料结果。
## 非范围
采购、食材腐败、其余菜品。
## 前置依赖
M0-FND-04。
## 预计文件
`data/ingredients/*.tres`、`data/recipes/dry_fried_beef_ho_fun.tres`、`src/Gameplay/Inventory/*`、`tests/unit/InventoryReservationTests.cs`。
## 接口约定
`TryReserve(requirements,owner)->Result<Reservation>`；`Commit/Release` 幂等。
## 风险
并发超额、部分预留残留、浮点数量误差。
## 自动化测试
足量/缺料、多请求竞争、提交、释放、重复调用与取消。
## 手动验收
调试库存显示预留前后可用量，取消恢复，制作后扣除。
## 完成标准
- [ ] 可用量从不为负。
- [ ] 配方通过内容校验。
## 完成记录
完成后填写标准记录。

# M1-VS-04：单菜订单状态机、订单生成和最小订单卡
## 状态
Not Started
## 目标
入座顾客生成一份单菜订单，UI 准确反映领域状态。
## 玩家价值
玩家清楚知道做什么和剩余时间。
## 范围
Order/OrderItem 稳定 ID、状态机、订单服务、最小卡片、取消释放编排。
## 非范围
多菜订单、优先级、复杂动效。
## 前置依赖
M1-VS-02、M1-VS-03。
## 预计文件
`src/Gameplay/Orders/*`、`src/UI/Orders/OrderCard.cs`、`scenes/ui/order_card.tscn`、`tests/unit/OrderStateTests.cs`。
## 接口约定
命令返回显式失败原因；UI 订阅只读 OrderViewModel。
## 风险
UI 改领域对象、非法回退、取消未释放库存。
## 自动化测试
合法/非法/重复迁移、取消、单项完成聚合、view model 映射。
## 手动验收
顾客下单后卡片出现，状态按流程变化，取消消失且库存恢复。
## 完成标准
- [ ] 状态真相只有领域订单。
- [ ] 卡片不参与业务推进。
## 完成记录
完成后填写标准记录。

# M1-VS-05：取料、切配台和切配交互
## 状态
Not Started
## 目标
玩家领取订单项，取料并完成带完美/正常/失败区的切配步骤。
## 玩家价值
第一次可操作的烹饪节奏挑战。
## 范围
IngredientStorage/PrepStation、步骤执行器、时机条、失败降质但继续、超时释放。
## 非范围
员工自动取料、洗/腌完整变体。
## 前置依赖
M1-VS-01、M1-VS-03、M1-VS-04。
## 预计文件
`src/Gameplay/Cooking/*`、`src/Gameplay/Stations/*`、`src/UI/Minigames/PrepMinigame.cs`、`scenes/stations/prep_station.tscn`、`tests/unit/PrepStepTests.cs`。
## 接口约定
站点 reserve/start/complete/cancel 使用 token；输出 StepResult 与 quality contribution。
## 风险
失败阻塞流程、离开工位锁死、输入多次结算。
## 自动化测试
区间边界、重复输入、取消/超时释放、失败仍产生下一步。
## 手动验收
分别打出完美/正常/失败并继续到下一步骤。
## 完成标准
- [ ] 工位必有释放路径。
- [ ] 结果由逻辑时间而非帧数计算。
## 完成记录
完成后填写标准记录。

# M1-VS-06：炒锅温度、翻炒、出锅和烧焦
## 状态
Not Started
## 目标
炒锅依据数据步骤展示温度/进度/窗口并产出过早至烧焦结果。
## 玩家价值
形成干炒牛河的核心手感和风险回报。
## 范围
WokStation、加热曲线、目标区、翻炒窗口、出锅判断、逻辑超时和反馈事件。
## 非范围
具体菜 ID 分支、AI 厨师、煲仔。
## 前置依赖
M1-VS-05。
## 预计文件
`src/Gameplay/Cooking/Wok/*`、`src/Gameplay/Stations/WokStation.cs`、`src/UI/Minigames/WokMinigame.cs`、`scenes/stations/wok_station.tscn`、`tests/unit/WokCookingTests.cs`。
## 接口约定
输入为 RecipeStep 参数/clock commands；输出 grade、burnt、quality contribution。
## 风险
倍速改变手感却不改逻辑、动画事件完成业务、烧焦卡单。
## 自动化测试
温区、翻炒边界、早/正常/完美/过熟/烧焦、暂停/倍速。
## 手动验收
可稳定复现每种结果，烧焦后仍可重做/继续既定恢复流程。
## 完成标准
- [ ] 无菜品硬编码。
- [ ] 动画中断不影响超时。
## 完成记录
完成后填写标准记录。

# M1-VS-07：装盘、DishInstance 和出餐台
## 状态
Not Started
## 目标
完成炒制后生成完整 DishInstance，装盘并安全进入出餐台槽位。
## 玩家价值
制作结果成为可见、可领取的实体菜品。
## 范围
Plate 步骤、DishFactory、质量汇总、PassCounter 槽位/预留、世界表现。
## 非范围
新鲜度衰减、多人并发出餐台。
## 前置依赖
M1-VS-06。
## 预计文件
`src/Gameplay/Cooking/DishInstance.cs`、`src/Gameplay/Cooking/DishFactory.cs`、`src/Gameplay/Stations/PassCounter.cs`、`scenes/stations/pass_counter.tscn`、`tests/unit/DishFactoryTests.cs`。
## 接口约定
Dish 包含需求规定全部 ID/质量/时间/目标/持有位置字段；位置转移校验 owner。
## 风险
重复生成、订单目标丢失、出餐台满时丢菜。
## 自动化测试
字段完整、质量汇总、槽位满、重复放置/领取、取消回收。
## 手动验收
装盘后出餐台显示正确菜与目标桌，不能重复生成。
## 完成标准
- [ ] 菜品稳定 ID 且唯一位置。
- [ ] 出餐台满有可恢复反馈。
## 完成记录
完成后填写标准记录。

# M1-VS-08：取菜、携带、目标校验、上菜和错误恢复
## 状态
Not Started
## 目标
玩家从出餐台取菜、携带到正确桌上菜，错误桌/取消等情况可恢复。
## 玩家价值
完成从厨房到餐桌的关键服务动作。
## 范围
单槽携带、原子 pickup/serve、目标桌校验、放回/订单取消/桌失效恢复。
## 非范围
托盘多菜、服务员 AI。
## 前置依赖
M1-VS-01、M1-VS-07。
## 预计文件
`src/Gameplay/Cooking/DishTransferService.cs`、`src/Presentation/Actors/CarryPresenter.cs`、`tests/unit/DishTransferTests.cs`、`tests/scenes/ServeSmoke.cs`。
## 接口约定
转移比较当前 holder/location；失败返回 WrongTable/NotOwner/Cancelled/Occupied。
## 风险
菜同时在手上与台面、错误桌误完成、取消后悬空。
## 自动化测试
领取、正确/错误桌、重复上菜、取消、放回和 holder 离场。
## 手动验收
错误桌明确拒绝，正确桌接收，取消时菜不丢失且流程可终止。
## 完成标准
- [ ] 任意时刻菜仅一个位置。
- [ ] 上菜状态与表现一致。
## 完成记录
完成后填写标准记录。

# M1-VS-09：顾客进食、结账、清理和最小日结
## 状态
Not Started
## 目标
上菜后顾客进食、支付，玩家清桌并看到最小日结。
## 玩家价值
获得收入反馈并完成第一次翻台闭环。
## 范围
进食逻辑计时、基础账本/支付、Bill/Clean 交互、桌态、最小 Settlement UI。
## 非范围
小费、正式经济平衡、跨日存档。
## 前置依赖
M1-VS-02、M1-VS-04、M1-VS-08。
## 预计文件
`src/Gameplay/Economy/*`、`src/Gameplay/Customers/EatingFlow.cs`、`src/Gameplay/Tables/TableCleaningService.cs`、`src/UI/DaySettlement.cs`、`tests/integration/VerticalSliceSettlementTests.cs`。
## 接口约定
账本追加不可变 entry；支付引用 order ID；清洁完成释放桌。
## 风险
动画停住导致不结账、重复收款、未清桌就翻台。
## 自动化测试
进食超时、支付幂等、账本合计、清桌转换、最小日结汇总。
## 手动验收
上菜后完整观察进食→付钱→脏桌→清洁→日结。
## 完成标准
- [ ] 收入只记一次。
- [ ] 清桌后恢复 Available。
## 完成记录
完成后填写标准记录。

# M1-VS-10：完整纵向切片整合、试玩验收和缺陷修复
## 状态
Not Started
## 目标
从启动到日结无需调试按钮完成规定的一桌一客干炒牛河闭环。
## 玩家价值
得到首个真正可玩的营业体验。
## 范围
整合 M1-01…09、错误恢复、教程级提示、端到端自动化、试玩修复与 M1 工件。
## 非范围
第二桌/菜、员工、复杂 UI/平衡。
## 前置依赖
M1-VS-01…M1-VS-09。
## 预计文件
`tests/integration/FirstServiceFlowTests.cs`、`tests/scenes/VerticalSliceSmoke.cs`、`artifacts/validation/milestone-1/*` 及缺陷涉及文件。
## 接口约定
端到端测试使用公开命令/事件，不直接篡改内部状态；证据按测试 build 标识。
## 风险
单测都过但真实场景卡住、仅靠 debug 操作、分辨率遮挡。
## 自动化测试
完整状态序列、三类失败恢复、重复命令不变量、Headless scene flow。
## 手动验收
在两分辨率用键鼠完整试玩，覆盖正常/切配失败/烧焦或取消，保存截图与录像（可用时）。
## 完成标准
- [ ] 规定 13 步完整运行。
- [ ] 无调试依赖、永久锁或丢菜。
- [ ] M1 工件与人工结论完整。
## 完成记录
完成后填写标准记录。

## 里程碑验收

必须实际完成：进入→入座→点单→预留→切配→炒制→装盘→取菜→上菜→进食→结账→清理→日结。未通过 M1-VS-10 不得开始 M2。
