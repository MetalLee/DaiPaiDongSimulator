# Milestone 4：成长、经济和存档

# M4-PROG-01：完整经济账本和正式日结
## 状态
Not Started
## 目标
采购、销售、小费、工资等全部写账并生成可追溯正式日结。
## 玩家价值
每晚经营成果与亏盈原因清晰可信。
## 范围
typed ledger entries、分类汇总、现金守恒、日结 UI query 与跨日结转。
## 非范围
最终平衡和存档。
## 前置依赖
M2-CORE-08。
## 预计文件
`src/Gameplay/Economy/*`、`src/UI/DaySettlement/*`、`tests/unit/EconomySettlementTests.cs`。
## 接口约定
账本 append-only，entry 带稳定 source ID/游戏时间；Settlement 为纯汇总。
## 风险
重复收入、漏工资、浮点货币误差。
## 自动化测试
各类别、退款/取消、幂等 source、日结守恒和结转。
## 手动验收
完成一日，逐项对账采购/收入/小费/工资和余额。
## 完成标准
- [ ] 金额使用整数最小币值。
- [ ] UI 总数可追溯到账目。
## 完成记录
完成后填写标准记录。

# M4-PROG-02：玩家经验、等级、技能和 Modifier
## 状态
Not Started
## 目标
玩家 1～30 级，行为获经验，每 3 级选技能并由统一 Modifier 生效。
## 玩家价值
亲手经营形成长期构筑差异。
## 范围
XP 曲线、等级、技能选择、8 个指定技能、StatModifier 叠加/查询和 UI。
## 非范围
员工成长和最终平衡。
## 前置依赖
M3-AI-07、M4-PROG-01。
## 预计文件
`src/Gameplay/Progression/*`、`data/perks/player/*.tres`、`src/UI/PlayerProgression/*`、`tests/unit/PlayerProgressionTests.cs`。
## 接口约定
Modifier 按 stat/operation/source/priority 组合；业务不写 perk ID 分支。
## 风险
跨级漏技能点、叠加顺序不确定、重复发 XP。
## 自动化测试
等级边界、跨多级、每 3 级、8 技能效果、加乘/clamp/移除。
## 手动验收
升级选择技能，至少三类行为数值真实变化。
## 完成标准
- [ ] 1～30 边界正确。
- [ ] 无散落 `if perkId`。
## 完成记录
完成后填写标准记录。

# M4-PROG-03：员工经验、等级和职业技能
## 状态
Not Started
## 目标
员工 1～20 级，每 5 级获技能点，职业/通用技能真实影响工作。
## 玩家价值
长期培养厨师和服务员。
## 范围
员工 XP、等级、技能点、Chef/Waiter/通用 perk 与 Modifier 接入。
## 非范围
招聘排班。
## 前置依赖
M3-AI-07、M4-PROG-02。
## 预计文件
`src/Gameplay/Progression/WorkerProgression.cs`、`data/perks/workers/*.tres`、`tests/unit/WorkerProgressionTests.cs`。
## 接口约定
完成任务按 TaskOutcome 授 XP；perk 使用同一 Modifier 管线。
## 风险
取消任务获经验、职业技能越权、20 级溢出。
## 自动化测试
XP/等级/5级技能点、取消/失败、角色限制、modifier 生效。
## 手动验收
两职业升级并观察制作/服务效率变化。
## 完成标准
- [ ] 上限和技能点正确。
- [ ] XP 不可重复领取。
## 完成记录
完成后填写标准记录。

# M4-PROG-04：员工候选、招聘、解雇、排班、职责和工资
## 状态
Not Started
## 目标
可从候选招聘/解雇并安排一厨一侍出勤，日结支付工资。
## 玩家价值
形成成本与自动化能力的经营选择。
## 范围
候选生成、WorkerDefinition、招聘费用、Roster、排班/职责、解雇保护、工资账本。
## 非范围
员工社交和超过出勤上限。
## 前置依赖
M3-AI-07、M4-PROG-01、M4-PROG-03。
## 预计文件
`src/Gameplay/Workers/Roster/*`、`src/UI/StaffManagement/*`、`data/workers/*.tres`、`tests/integration/StaffManagementTests.cs`。
## 接口约定
出勤上限玩家+1 Chef+1 Waiter；排班引用 worker stable ID。
## 风险
当班中解雇留任务、工资重复、同员工重复排班。
## 自动化测试
招聘余额、上限、排班冲突、解雇清理、工资日结。
## 手动验收
招聘两职、排班经营、日结工资、解雇并重启界面。
## 完成标准
- [ ] roster/任务/账本一致。
- [ ] 上限强制执行。
## 完成记录
完成后填写标准记录。

# M4-PROG-05：声誉、菜谱解锁和剩余 4 道菜
## 状态
Not Started
## 目标
声誉随满意度变化并解锁剩余 4 道完整数据驱动菜。
## 玩家价值
好服务带来可见菜单扩张。
## 范围
声誉规则、解锁条件、黑椒牛柳/啫啫鸡煲/豉汁排骨煲/菜脯煎蛋与 RecipeBook。
## 非范围
熟客剧情和更多菜。
## 前置依赖
M2-CORE-05、M4-PROG-02。
## 预计文件
`src/Gameplay/Progression/ReputationSystem.cs`、`data/recipes/*.tres`、`src/UI/RecipeBook/*`、`tests/unit/RecipeUnlockTests.cs`。
## 接口约定
unlock rule 数据化；菜单查询只返回已解锁且库存/工位可支持项。
## 风险
降声誉重新锁已买菜、缺内容引用、硬编码 ID。
## 自动化测试
声誉边界、解锁幂等、8 菜校验/制作图、菜单过滤。
## 手动验收
提升声誉依次解锁并各制作剩余菜。
## 完成标准
- [ ] 8 菜存在可解锁可制作。
- [ ] 解锁不靠业务 ID 分支。
## 完成记录
完成后填写标准记录。

# M4-PROG-06：版本化存档、原子写入、备份和迁移
## 状态
Not Started
## 目标
关键长期数据安全保存，主档损坏可回备份，旧版本可迁移。
## 玩家价值
退出重启不丢连续经营进度。
## 范围
DTO、schema version、JSON、临时写+原子替换、备份、校验、迁移链、自动保存。
## 非范围
云存档、多档 UI 和 Node 序列化。
## 前置依赖
M4-PROG-01…M4-PROG-05。
## 预计文件
`src/App/Save/*`、`tests/unit/SaveSerializationTests.cs`、`tests/fixtures/saves/*`。
## 接口约定
SaveSnapshot 由领域导出；load 先迁移/校验再应用；失败不改变当前局。
## 风险
写一半破坏主档、枚举重排、内容 ID 移除、路径跨平台。
## 自动化测试
round-trip、原子失败、备份恢复、损坏拒绝、v0→v1 迁移与未知版本。
## 手动验收
经营后退出重启；破坏主档验证备份和明确提示。
## 完成标准
- [ ] 不序列化 Node/SceneTree/Resource。
- [ ] 失败保留最后有效档。
## 完成记录
完成后填写标准记录。

# M4-PROG-07：连续三日经营和成长整合验收
## 状态
Not Started
## 目标
玩家完成连续 3 天经营、成长/招聘/解锁/存档均跨日一致。
## 玩家价值
证明 MVP 元循环可持续。
## 范围
三日端到端、自动保存/恢复、经济与成长对账、缺陷修复、M4 工件。
## 非范围
表现打磨和最终平衡。
## 前置依赖
M4-PROG-01…M4-PROG-06。
## 预计文件
`tests/integration/ThreeDayProgressionTests.cs`、`tests/scenes/ThreeDaySmoke.cs`、`artifacts/validation/milestone-4/*`。
## 接口约定
测试使用公开日流程/存档接口和固定 seed；每日产出一致性快照。
## 风险
跨日残留任务、工资/XP 重复、加载后 ID 断链。
## 自动化测试
三日含重启、成长解锁、招聘工资、库存/账本/任务不变量。
## 手动验收
真实完成三日并在第二日中途重启，核对第三日日结。
## 完成标准
- [ ] 连续 3 天可完成。
- [ ] 重启无数据丢失。
- [ ] M4 证据完整。
## 完成记录
完成后填写标准记录。

## 里程碑验收

可招聘一厨一侍；玩家/员工升级且技能生效；8 菜可解锁；连续 3 日并可退出恢复。
