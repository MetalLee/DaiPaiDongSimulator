# Milestone 3：员工 AI

# M3-AI-01：统一 TaskBoard、任务优先级和原子预留
## 状态
Not Started
## 目标
所有工作以 typed task 发布，多个 worker 并发只能原子领取一次。
## 玩家价值
员工能可靠分担忙碌而不抢活卡死。
## 范围
十类 Task、优先级/期限、claim token、依赖资源预留、取消/超时/requeue。
## 非范围
员工移动与具体执行。
## 前置依赖
M2-CORE-08。
## 预计文件
`src/Gameplay/Tasks/*`、`tests/unit/TaskBoardTests.cs`。
## 接口约定
`TryClaim(taskId,workerId,version)->ClaimResult` 原子 compare-and-claim；释放幂等。
## 风险
ABA、资源预留部分成功、饿死低优先任务。
## 自动化测试
竞争领取、版本冲突、取消/超时、资源回滚、公平提升。
## 手动验收
调试面板可查看任务 owner/优先级/期限并手动触发取消恢复。
## 完成标准
- [ ] 单任务单 owner。
- [ ] 失败不泄漏关联资源。
## 完成记录
完成后填写标准记录。

# M3-AI-02：员工运行时状态、导航和 WorkerScheduler
## 状态
Not Started
## 目标
员工按角色/能力/距离选择任务并导航，失败后回到可调度状态。
## 玩家价值
员工行为可预测且看起来有目的。
## 范围
WorkerRuntimeState、角色能力、Scheduler 评分、导航/到达/超时、状态表现。
## 非范围
执行完整厨师/服务员流程。
## 前置依赖
M3-AI-01。
## 预计文件
`src/Gameplay/Workers/*`、`src/Presentation/Actors/WorkerActor.cs`、`tests/unit/WorkerSchedulerTests.cs`。
## 接口约定
评分输出含理由；移动结果 Success/Unreachable/Timeout/Cancelled。
## 风险
每帧扫描全任务、不可达反复领取、角色越权。
## 自动化测试
优先级/距离/角色/疲劳评分、不可达退避、取消。
## 手动验收
观察员工领取、移动、失败退避和重新派发。
## 完成标准
- [ ] 调度事件驱动/节流。
- [ ] 状态与 claim 生命周期一致。
## 完成记录
完成后填写标准记录。

# M3-AI-03：厨师自动取料、切配、炒制、煲制和装盘
## 状态
Not Started
## 目标
厨师能依据菜谱图独立完成一份炒菜或煲仔并送到出餐台。
## 玩家价值
厨房首次可自动化。
## 范围
Chef task executors、工位/食材 claim、技能影响、逻辑步骤与占位动画桥接。
## 非范围
服务与玩家抢占。
## 前置依赖
M3-AI-02、M2-CORE-06。
## 预计文件
`src/Gameplay/Workers/Chef/*`、`scenes/employees/chef.tscn`、`tests/integration/ChefAutomationTests.cs`。
## 接口约定
执行器按 TaskType/RecipeStepType 注册，不判断 recipe ID；输出 TaskOutcome。
## 风险
出餐台满、工位不可达、动画缺失卡逻辑。
## 自动化测试
炒菜/煲仔全流程、台面满、取消、工位失败和恢复。
## 手动验收
不操作玩家，厨师独立完成两类菜。
## 完成标准
- [ ] 动画仅反馈。
- [ ] 厨师失败后任务可恢复。
## 完成记录
完成后填写标准记录。

# M3-AI-04：服务员自动取菜、上菜、结账和清理
## 状态
Not Started
## 目标
服务员能独立完成出餐台到清桌的服务链。
## 玩家价值
餐区可自动周转。
## 范围
Waiter executors、菜品/桌原子预留、携带、Serve/Bill/Clean 导航与恢复。
## 非范围
多菜托盘升级和玩家抢占。
## 前置依赖
M3-AI-02、M2-CORE-01。
## 预计文件
`src/Gameplay/Workers/Waiter/*`、`scenes/employees/waiter.tscn`、`tests/integration/WaiterAutomationTests.cs`。
## 接口约定
Dish claim 与 holder 转移同一服务提交；任务引用稳定 table/order ID。
## 风险
拿错桌、客人离场仍携菜、重复收款。
## 自动化测试
正确/错误目标、取消、离场、支付幂等和清桌。
## 手动验收
不操作玩家，观察取菜到桌位再次 Available。
## 完成标准
- [ ] 菜不丢失/重复。
- [ ] 服务失败可重新派发。
## 完成记录
完成后填写标准记录。

# M3-AI-05：订单取消、任务失败、人物离场和任务恢复
## 状态
Not Started
## 目标
关键中断组合下系统最终释放或重派全部资源。
## 玩家价值
高峰期不会因一个异常毁掉整晚营业。
## 范围
取消编排器、worker 离场、超时、不可达、工位禁用、菜品孤儿回收和诊断。
## 非范围
疲劳效率。
## 前置依赖
M3-AI-01…M3-AI-04。
## 预计文件
`src/Gameplay/Tasks/Recovery/*`、`tests/integration/TaskRecoveryTests.cs`、`tests/scenes/RecoverySmoke.cs`。
## 接口约定
cleanup 幂等并输出 RecoveryReport；每个 owner 可审计。
## 风险
恢复竞态、重复补偿、先后顺序导致负库存。
## 自动化测试
在每执行阶段取消/离场/禁用，重复恢复，最终不变量。
## 手动验收
高峰期触发三类故障，营业可继续。
## 完成标准
- [ ] 无永久 task/station/dish/reservation owner。
- [ ] 诊断能定位未释放资源。
## 完成记录
完成后填写标准记录。

# M3-AI-06：疲劳、心情、休息和工作效率
## 状态
Not Started
## 目标
员工工作积累疲劳，心情/疲劳影响效率，并能自主休息恢复。
## 玩家价值
排班和工作分配产生人员管理意义。
## 范围
Stamina/Morale、效率曲线、Exhausted/RestTask、休息点与 UI 状态。
## 非范围
招聘、工资和社交关系。
## 前置依赖
M3-AI-05。
## 预计文件
`src/Gameplay/Workers/WorkerConditionSystem.cs`、`data/workers/*.tres`、`tests/unit/WorkerConditionTests.cs`。
## 接口约定
效率为 StatModifier 管线输入；疲劳由逻辑工作量/时间推进。
## 风险
疲劳死循环、休息任务饿死、倍速重复计算。
## 自动化测试
阈值、效率 clamp、休息恢复、优先级和暂停/倍速。
## 手动验收
员工疲劳后变慢、主动休息、恢复工作，状态可读。
## 完成标准
- [ ] 不会永久 Exhausted。
- [ ] 公式可配置可测试。
## 完成记录
完成后填写标准记录。

# M3-AI-07：玩家抢占任务及玩家与员工协作整合
## 状态
Not Started
## 目标
玩家可接管尚未开始的员工任务，三者协作不重复执行。
## 玩家价值
玩家能在关键时刻救火而不与 AI 打架。
## 范围
抢占规则/反馈、claim 转移、员工退让、玩家取消归还、整合压力验收与 M3 工件。
## 非范围
员工成长/招聘。
## 前置依赖
M3-AI-03…M3-AI-06。
## 预计文件
`src/Gameplay/Tasks/TaskTakeoverService.cs`、`tests/integration/PlayerWorkerCollaborationTests.cs`、`artifacts/validation/milestone-3/*`。
## 接口约定
只允许 Pending/Claimed-not-started 按版本抢占；Processing 默认拒绝。
## 风险
抢占时员工已开始、工位预留双 owner、玩家放弃不归还。
## 自动化测试
各状态抢占、竞态、放弃/重派、多人不变量。
## 手动验收
接管厨师/服务员待办并完成，员工转做其他任务。
## 完成标准
- [ ] 无双执行。
- [ ] M3 自动化与人工证据达标。
## 完成记录
完成后填写标准记录。

## 里程碑验收

厨师独立做菜、服务员独立取菜到清桌；任务唯一领取、失败恢复、玩家可接管，疲劳后降效并休息。
