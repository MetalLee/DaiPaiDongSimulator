# Milestone 6：稳定性、性能和发布

# M6-REL-01：客流、难度、售价、成本和成长数值平衡
## 状态
Not Started
## 目标
难度档与三日经济/客流/成长曲线达到目标区间并可数据调整。
## 玩家价值
经营紧张但公平，升级和招聘选择有意义。
## 范围
DifficultyDefinition、客流、耐心、价格/成本、工资、XP/声誉、模拟与平衡报告。
## 非范围
新玩法内容。
## 前置依赖
M5-PRES-06。
## 预计文件
`data/difficulty/*.tres`、`data/day/*.tres`、`tools/balance_simulation/*`、`tests/integration/BalanceBoundsTests.cs`。
## 接口约定
模拟固定 seed 批量输出指标，不以单局固定假数据冒充。
## 风险
只调均值忽略方差、技能破坏经济、难度死局。
## 自动化测试
多 seed 三日仿真、资金/等待/取消/升级区间和极端参数。
## 手动验收
各难度至少完成一日，记录压力峰值和主观节奏。
## 完成标准
- [ ] 指标目标和样本数记录。
- [ ] 配置化无硬编码平衡值。
## 完成记录
完成后填写标准记录。

# M6-REL-02：对象池、任务调度、导航和 UI 更新性能优化
## 状态
Not Started
## 目标
20 活跃顾客/8 订单下帧时间与分配满足目标，无行为改变。
## 玩家价值
高峰营业保持顺滑和可操作。
## 范围
profiling 基线、角色/气泡/反馈池、调度节流、导航批次、UI 脏更新与预算。
## 非范围
无测量的全面重构。
## 前置依赖
M5-PRES-06。
## 预计文件
`src/Core/Pooling/*`、`src/Gameplay/Tasks/*`、`src/Presentation/*`、`docs/IMPLEMENTATION_STATUS.md`、`tests/scenes/PerformanceScenario.cs`。
## 接口约定
优化前后同一确定性场景/不变量；记录平均/p95 frame 与 allocation。
## 风险
池化残留状态、节流延迟、过早优化。
## 自动化测试
池 reset、调度一致性、20 客/8 单性能场景和回归阈值。
## 手动验收
Profiler 高峰观察卡顿、导航和 UI 响应。
## 完成标准
- [ ] 有优化前后证据。
- [ ] 玩法结果一致。
## 完成记录
完成后填写标准记录。

# M6-REL-03：长时间营业、异常恢复和稳定性测试
## 状态
Not Started
## 目标
长跑与故障注入后无永久卡单、锁、丢菜、超额库存或泄漏增长。
## 玩家价值
长时间经营和连续多日可靠。
## 范围
soak runner、多 seed、取消/离场/禁用/存档故障注入、不变量监控和最小复现日志。
## 非范围
隐藏失败或删除断言。
## 前置依赖
M5-PRES-06。
## 预计文件
`tests/integration/SoakTests.cs`、`tests/scenes/FaultInjectionSmoke.cs`、`tools/run_soak.ps1`、`tools/run_soak.sh`。
## 接口约定
每轮输出 seed/命令序列/state digest；失败非零并保留证据。
## 风险
非确定性难复现、日志过大、测试自己绕过真实 API。
## 自动化测试
多日多 seed、全阶段故障、内存趋势、存档中断恢复。
## 手动验收
长时运行并随机操作/切换倍速，检查诊断面板不变量。
## 完成标准
- [ ] 失败可凭 seed 复现。
- [ ] 验收不变量全程成立。
## 完成记录
完成后填写标准记录。

# M6-REL-04：设置、音量、全屏、Release 配置和 Windows 导出
## 状态
Not Started
## 目标
Windows Release 可导出启动，设置在重启后保持并有跨平台安全默认。
## 玩家价值
获得可分发、可配置的桌面游戏。
## 范围
Settings 页面、音量/显示/全屏、export preset、Release 条件、Windows 构建/启动 smoke。
## 非范围
商店上传和签名购买。
## 前置依赖
M6-REL-01、M6-REL-02、M6-REL-03。
## 预计文件
`export_presets.cfg`、`src/UI/Settings/*`、`tools/build_release.ps1`、`tests/scenes/ReleaseStartupSmoke.cs`。
## 接口约定
导出目录 `builds/windows/`（gitignored）；无 debug 依赖；失败传播退出码。
## 风险
缺 export templates、C# 依赖漏打包、设置分辨率不可恢复。
## 自动化测试
Release build/export、启动/主菜单/餐厅 smoke、设置 round-trip。
## 手动验收
干净目录启动导出包，切全屏/音量并完成营业日。
## 完成标准
- [ ] Windows Release 可启动完成一日。
- [ ] debug panel 不进入发布流程。
## 完成记录
完成后填写标准记录。

# M6-REL-05：Demo 体验打磨和 Steam 上线准备清单
## 状态
Not Started
## 目标
Demo 开始到首日结算节奏清晰，并列出可执行 Steam 上线准备项。
## 玩家价值
首次体验完整、少摩擦、结束点明确。
## 范围
首局节奏/文案/反馈修整、错误提示、退出/存档 UX、版权/商店素材/合规清单。
## 非范围
Steam SDK、成就、Workshop 和实际上架。
## 前置依赖
M6-REL-04。
## 预计文件
`docs/PROJECT_BRIEF.md`、`docs/IMPLEMENTATION_STATUS.md`、`artifacts/validation/milestone-6/demo-notes.md` 及体验缺陷文件。
## 接口约定
清单标 owner/evidence/status；不声称未执行平台验收。
## 风险
用 polish 掩盖卡死、未经授权资源、扩大到平台功能。
## 自动化测试
关键路径回归、文案键/资源授权清单、干净档 Demo smoke。
## 手动验收
新玩家式完整试玩，记录困惑点、时长与阻断问题并复验。
## 完成标准
- [ ] 无 P0/P1 Demo 阻断。
- [ ] 上线清单边界准确。
## 完成记录
完成后填写标准记录。

# M6-REL-06：最终 MVP 端到端验收和 Release 构建
## 状态
Not Started
## 目标
在 Release 包完成最终规模三日营业并形成可审计发布证据。
## 玩家价值
交付稳定完整的 MVP。
## 范围
全检查、Windows Release、3 日 E2E、5 桌/20 客/8 单/三角色/8 菜、存档恢复、工件归档。
## 非范围
上线发布、未列出的扩展功能。
## 前置依赖
M6-REL-05。
## 预计文件
`tests/scenes/FinalMvpSmoke.cs`、`artifacts/validation/milestone-6/*`、`docs/IMPLEMENTATION_STATUS.md` 及最终缺陷文件。
## 接口约定
验收 build/commit/seed/配置固定；报告逐条引用日志/截图/录像/结果。
## 风险
Debug 通过 Release 失败、人工证据缺失、压力下低概率锁死。
## 自动化测试
run_checks、soak、Release startup、最终三日/存档/不变量 E2E。
## 手动验收
在 Windows Release 包连续经营 3 日，覆盖全部菜、角色与恢复；双分辨率复核。
## 完成标准
- [ ] 5 桌、8 并发订单、20 活跃顾客、玩家+厨师+服务员。
- [ ] 8 菜、3 日、存档恢复；无永久卡单/占位/丢菜/超额库存。
- [ ] Release 与全部 M6 证据完整。
## 完成记录
完成后填写修改文件、全部命令/退出码、人工结果、截图/录像、已知问题和发布判定。

## 里程碑验收

最终规模三日稳定经营，存档恢复，Windows Release 完成整日；报告有真实自动化与 GUI 证据。
