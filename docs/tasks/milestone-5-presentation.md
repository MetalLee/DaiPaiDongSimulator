# Milestone 5：UI、美术、动画和引导

# M5-PRES-01：统一 Theme、顶部 HUD、底部 HUD 和订单 UI
## 状态
Not Started
## 目标
核心营业状态通过统一、响应式 HUD 与订单卡清晰呈现。
## 玩家价值
无需调试面板即可判断餐厅并做决策。
## 范围
Theme/组件、顶部字段、底部字段、队列、订单紧急、1280/1920 布局。
## 非范围
所有管理页面和正式插画。
## 前置依赖
M4-PROG-07。
## 预计文件
`assets/ui/theme.tres`、`src/UI/Hud/*`、`scenes/ui/main_hud.tscn`、`tests/scenes/HudLayoutSmoke.cs`。
## 接口约定
HUD 读 query model/事件；不直接改多个领域对象。
## 风险
720p 溢出、颜色为唯一信号、高频全量刷新。
## 自动化测试
view model、脏更新、两分辨率控件边界 snapshot/smoke。
## 手动验收
两分辨率、鼠标/键盘、紧急/空队列/携菜状态。
## 完成标准
- [ ] 核心状态无需 debug 可读。
- [ ] 无动态文字烘焙。
## 完成记录
完成后填写标准记录。

# M5-PRES-02：采购、菜单、员工、成长、库存、菜谱和日结页面
## 状态
Not Started
## 目标
所有管理功能经一致页面/返回栈可完成。
## 玩家价值
准备、管理和成长流程完整易用。
## 范围
DayPreparation、Purchase、Menu、Staff/Detail、Player、RecipeBook、Inventory、Settlement 可复用组件。
## 非范围
首日引导和最终可访问性审计。
## 前置依赖
M5-PRES-01。
## 预计文件
`src/UI/Screens/*`、`scenes/ui/screens/*`、`tests/scenes/ScreenNavigationSmoke.cs`。
## 接口约定
页面通过 command/query façade；Esc 由统一 ScreenStack 处理。
## 风险
状态散落、返回丢变更、焦点陷阱。
## 自动化测试
导航栈、command mapping、空/满/错误态和焦点默认。
## 手动验收
仅用鼠标与仅用键盘各完成准备和日结管理。
## 完成标准
- [ ] 全部页面有 Esc/焦点。
- [ ] 错误反馈不依赖日志。
## 完成记录
完成后填写标准记录。

# M5-PRES-03：玩家、厨师、服务员和顾客动画状态系统
## 状态
Not Started
## 目标
规定角色主要状态均映射占位/正式动画，缺动画有安全 fallback。
## 玩家价值
角色意图与餐厅忙碌程度一眼可读。
## 范围
AnimationStatePresenter、玩家完整清单、员工职责动作、顾客清单、方向/携带层。
## 非范围
动画决定业务完成。
## 前置依赖
M3-AI-07、M4-PROG-07。
## 预计文件
`src/Presentation/Animation/*`、`scenes/actors/*`、`scenes/employees/*`、`scenes/customers/*`、`tests/unit/AnimationMappingTests.cs`。
## 接口约定
领域状态→语义 animation tag；事件仅音画反馈，逻辑超时独立。
## 风险
缺动画卡状态、信号未解绑、携菜图层错。
## 自动化测试
所有 enum 映射、fallback、订阅释放、动画结束缺失不影响逻辑。
## 手动验收
逐状态触发并录制，检查转场、循环和方向。
## 完成标准
- [ ] 主要状态全覆盖。
- [ ] 动画中断不阻塞业务。
## 完成记录
完成后填写标准记录。

# M5-PRES-04：占位资源生成器、食物资源和环境分层接入
## 状态
Not Started
## 目标
脚本生成一致占位资源，8 菜与环境按规范分层且可热替换。
## 玩家价值
场景可读，正式美术可逐步替换而不破坏玩法。
## 范围
生成器、8 菜图标/世界占位、远景/建筑/霓虹/厨房/工位/桌凳层和导入清单。
## 非范围
复制概念图、品牌文字或最终全套美术。
## 前置依赖
M2-CORE-05、M4-PROG-05。
## 预计文件
`tools/generate_placeholders/*`、`assets/environment/*`、`assets/food/*`、`src/Presentation/Assets/*`、`tests/unit/AssetManifestTests.cs`。
## 接口约定
manifest 由语义 ID 映射资源；业务不持纹理路径。
## 风险
生成不可重复、引用整图、大小/锚点不一致。
## 自动化测试
确定性输出、manifest 完整、8 菜映射、禁止 references 打包检查。
## 手动验收
隐藏各层验证独立性，替换一项无需改业务代码。
## 完成标准
- [ ] 场景真实分层。
- [ ] 参考图不作为交互背景/发布资源。
## 完成记录
完成后填写标准记录。

# M5-PRES-05：AudioService、音效事件、粒子和视觉反馈
## 状态
Not Started
## 目标
关键操作有节制的音效/粒子反馈并支持总线音量。
## 玩家价值
切配、翻锅、上菜和结算更有手感。
## 范围
AudioService/总线、事件映射、池化 one-shot、切配/烹饪/服务/情绪/金钱反馈。
## 非范围
配音和完整音乐制作。
## 前置依赖
M5-PRES-01、M5-PRES-03、M5-PRES-04。
## 预计文件
`src/Presentation/Audio/*`、`src/Presentation/Effects/*`、`assets/audio/*`、`assets/effects/*`、`tests/unit/FeedbackRoutingTests.cs`。
## 接口约定
语义 FeedbackEvent→资源；静音不影响业务；限制同类并发。
## 风险
高峰音频爆炸、事件重复、粒子泄漏。
## 自动化测试
路由、冷却/并发上限、音量持久化、池归还。
## 手动验收
高峰试听无削波/轰炸，音量与静音即时生效。
## 完成标准
- [ ] 反馈不提交业务。
- [ ] 资源有授权记录。
## 完成记录
完成后填写标准记录。

# M5-PRES-06：首日引导、键盘焦点、分辨率和可访问性检查
## 状态
Not Started
## 目标
新玩家可完成/跳过首日引导，所有核心 UI 在双分辨率与键盘下可用。
## 玩家价值
无需外部说明即可完成首个营业日。
## 范围
上下文 TutorialHint、跳过/完成状态、焦点路径、Esc、文本/对比/颜色冗余、M5 工件。
## 非范围
手柄和本地化全文。
## 前置依赖
M5-PRES-02、M5-PRES-03、M5-PRES-05。
## 预计文件
`src/UI/Tutorial/*`、`scenes/ui/tutorial_hint.tscn`、`tests/scenes/FirstDayTutorialSmoke.cs`、`artifacts/validation/milestone-5/*`。
## 接口约定
引导监听公开事件、只提示/聚焦，不直接推进领域；完成状态可存档。
## 风险
提示遮挡目标、跳过后流程缺入口、焦点循环。
## 自动化测试
步骤事件、跳过/恢复、焦点连通、两分辨率边界。
## 手动验收
新档完成和跳过各一次，仅键盘完成，检查颜色/文本可读性。
## 完成标准
- [ ] 引导非业务依赖。
- [ ] 720p/1080p 核心流程可操作。
- [ ] M5 视觉证据完整。
## 完成记录
完成后填写标准记录。

## 里程碑验收

不打开 debug 即可理解/完成营业；主要角色状态有动画；资源替换不改业务；两分辨率与引导可用。
