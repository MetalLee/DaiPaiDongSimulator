# Milestone 2：核心经营扩展

# M2-CORE-01：5 张餐桌、顾客排队和桌位匹配
## 状态
Not Started
## 目标
5 桌可反复分配，满座顾客按队列等位且不会重复占桌。
## 玩家价值
餐厅从演示闭环变成持续翻台经营。
## 范围
5 桌布局、Queue、TableMatcher、组大小/座位约束、离队与重匹配。
## 非范围
5 类顾客和耐心差异。
## 前置依赖
M1-VS-10。
## 预计文件
`src/Gameplay/Tables/TableMatcher.cs`、`src/Gameplay/Customers/CustomerQueue.cs`、`scenes/restaurant/restaurant.tscn`、`tests/unit/TableMatcherTests.cs`。
## 接口约定
匹配以 queue ticket/table reservation token 原子提交；输出分配或原因。
## 风险
饥饿/公平性、队首阻塞、离队仍占预留。
## 自动化测试
容量/公平、离队、并发释放、10 客循环。
## 手动验收
观察 10 客等位、入座、离场、5 桌翻台。
## 完成标准
- [ ] 无双重分配。
- [ ] 空桌最终服务可匹配队列。
## 完成记录
完成后填写标准记录。

# M2-CORE-02：5 类顾客、顾客组和耐心系统
## 状态
Not Started
## 目标
5 个数据驱动 archetype 组成顾客组，耐心随状态和服务事件变化。
## 玩家价值
不同客群形成可读优先级与压力。
## 范围
archetype `.tres`、组生成、耐心时钟/阈值、离店原因与气泡反馈。
## 非范围
熟客关系和大型剧情。
## 前置依赖
M1-VS-10、M2-CORE-01。
## 预计文件
`data/customers/*.tres`、`src/Gameplay/Customers/PatienceSystem.cs`、`tests/unit/CustomerPatienceTests.cs`。
## 接口约定
耐心由 GameClock 驱动；modifier 以标签/StatModifier 应用。
## 风险
暂停仍扣耐心、组内状态分裂、离店未取消订单。
## 自动化测试
状态衰减、暂停/倍速、阈值、服务恢复和离店取消。
## 手动验收
五类顾客的耐心提示和离店可辨识。
## 完成标准
- [ ] 无逐帧全量扫描。
- [ ] 离店清理全部所有权。
## 完成记录
完成后填写标准记录。

# M2-CORE-03：多菜订单、优先级、紧急状态和取消
## 状态
Not Started
## 目标
订单含多项菜，按项推进并由等待时间计算优先级/紧急与取消。
## 玩家价值
玩家进行真实队列取舍。
## 范围
多项聚合、完成条件、优先级模型、紧急 UI、部分完成取消策略。
## 非范围
员工 TaskBoard。
## 前置依赖
M1-VS-10。
## 预计文件
`src/Gameplay/Orders/*`、`src/UI/Orders/*`、`tests/unit/MultiItemOrderTests.cs`。
## 接口约定
订单完成 iff 全部必要 item 已服务；priority 为可测试查询值。
## 风险
一项取消导致永久等待、部分上菜结算错误。
## 自动化测试
多项组合、顺序无关完成、紧急边界、取消/部分服务。
## 手动验收
同时查看多菜卡片、紧急变化和取消反馈。
## 完成标准
- [ ] 聚合条件无假完成。
- [ ] 取消释放所有未消费资源。
## 完成记录
完成后填写标准记录。

# M2-CORE-04：采购、完整库存、预留提交和缺料处理
## 状态
Not Started
## 目标
营业前采购影响资金和库存，营业中缺料不会生成不可完成死单。
## 玩家价值
采购决策与可售菜单形成经营取舍。
## 范围
采购目录/价格、购买命令、库存 UI、预留提交/释放、缺料禁售或拒单。
## 非范围
食材腐败和市场波动。
## 前置依赖
M1-VS-10。
## 预计文件
`src/Gameplay/Inventory/*`、`src/Gameplay/Economy/PurchaseService.cs`、`src/UI/IngredientPurchase/*`、`tests/integration/PurchaseInventoryTests.cs`。
## 接口约定
购买与扣款原子；库存数量使用整数最小单位。
## 风险
资金扣除但库存未加、预留竞态、UI 显示可售却下单失败。
## 自动化测试
余额/库存原子性、多订单竞争、缺料、取消和重复提交。
## 手动验收
采购后余额/库存变化，缺料菜明确不可售且可补货。
## 完成标准
- [ ] 库存不负数。
- [ ] 账本与库存变动可追踪。
## 完成记录
完成后填写标准记录。

# M2-CORE-05：菜谱任务图、4 道首批菜品和数据校验
## 状态
Not Started
## 目标
4 道首批菜由同一 DAG 执行器完成并通过交叉引用/循环校验。
## 玩家价值
获得炒菜与煲仔的首轮内容多样性。
## 范围
干炒牛河、蒜蓉炒通菜、椒盐鲜虾、腊味煲仔饭完整数据；拓扑执行和可执行步骤查询。
## 非范围
剩余 4 菜和正式平衡。
## 前置依赖
M2-CORE-03、M2-CORE-04。
## 预计文件
`data/recipes/*.tres`、`data/ingredients/*.tres`、`src/Gameplay/Recipes/RecipeGraph.cs`、`tests/unit/RecipeGraphTests.cs`。
## 接口约定
图节点只引用 step/station enum 和前置 ID；执行器不识别 recipe ID。
## 风险
环、孤岛、缺工位、跨平台路径大小写。
## 自动化测试
4 菜加载、拓扑序、并行前置、环/缺引用/不可达。
## 手动验收
从菜谱书查看并各完成一份。
## 完成标准
- [ ] 四菜均无硬编码分支。
- [ ] 非法内容阻断加载并定位。
## 完成记录
完成后填写标准记录。

# M2-CORE-06：煲仔炉、长时间烹饪、提醒和超时
## 状态
Not Started
## 目标
煲仔步骤可离开处理，中途提醒/检查与取锅窗口影响质量。
## 玩家价值
加入与炒锅不同的并行时间管理。
## 范围
ClaypotStation、多阶段计时、提醒、加料/检查、最佳取锅、超时降质/烧焦。
## 非范围
员工自动处理和复杂 VFX。
## 前置依赖
M2-CORE-05。
## 预计文件
`src/Gameplay/Cooking/Claypot/*`、`src/UI/Minigames/ClaypotPanel.cs`、`scenes/stations/claypot_station.tscn`、`tests/unit/ClaypotCookingTests.cs`。
## 接口约定
状态由 GameClock/命令推进；通知仅表现，不是逻辑完成条件。
## 风险
离开后计时丢失、暂停错误、超时永久占炉。
## 自动化测试
提醒/检查/窗口边界、暂停/倍速、严重超时释放。
## 手动验收
离开煲炉处理另一任务后返回，观察正常/超时结果。
## 完成标准
- [ ] 离开不取消加工。
- [ ] 严重超时仍有恢复路径。
## 完成记录
完成后填写标准记录。

# M2-CORE-07：菜品质量、新鲜度、满意度、小费和连击
## 状态
Not Started
## 目标
制作、等待和服务结果统一计算质量/新鲜度/满意度/小费与连击。
## 玩家价值
操作好坏得到明确经济与情绪反馈。
## 范围
质量聚合、新鲜度曲线、温度、满意度 grade、小费公式、服务连击与 UI 反馈。
## 非范围
最终数值平衡。
## 前置依赖
M2-CORE-03、M2-CORE-05。
## 预计文件
`src/Gameplay/Satisfaction/*`、`src/Gameplay/Cooking/FreshnessSystem.cs`、`tests/unit/SatisfactionTests.cs`。
## 接口约定
纯函数输入 snapshot+definition+modifiers，输出含分项解释的 result。
## 风险
负小费、倍速双衰减、连击跨日未清。
## 自动化测试
等级边界、新鲜度、温度、烧焦、tip clamp、连击重置。
## 手动验收
热/冷、完美/失败、快/慢上菜反馈明显且账本一致。
## 完成标准
- [ ] 公式确定且可解释。
- [ ] UI 不自行计算。
## 完成记录
完成后填写标准记录。

# M2-CORE-08：多桌、多订单、多工位并发整合
## 状态
Not Started
## 目标
5 桌、10 客、4 菜、4 并发订单下连续营业无资源泄漏。
## 玩家价值
形成 MVP 核心经营压力。
## 范围
整合 M2、并发调度边界、取消恢复、压力 smoke 与 M2 验证工件。
## 非范围
员工 AI、正式成长。
## 前置依赖
M2-CORE-01…M2-CORE-07。
## 预计文件
`tests/integration/MultiOrderServiceTests.cs`、`tests/scenes/CoreExpansionSmoke.cs`、`artifacts/validation/milestone-2/*` 及缺陷文件。
## 接口约定
测试使用确定性生成器；诊断快照列出订单/库存/工位 owner。
## 风险
低概率竞态、取消锁死、台面满丢菜。
## 自动化测试
10 客/4 单压力、乱序完成、取消、缺料、工位/库存不变量。
## 手动验收
完成连续翻台并覆盖缺料、取消、煲仔超时。
## 完成标准
- [ ] 验收规模达标。
- [ ] 无永久卡单/工位/库存错误。
## 完成记录
完成后填写标准记录。

## 里程碑验收

5 桌循环、10 客连续、4 菜可制、4 单并发；取消后无永久工位/食材占用，库存不超额。
