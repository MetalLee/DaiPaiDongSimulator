# 决策记录

| ID | 决策 | 理由 | 状态 |
|---|---|---|---|
| ADR-001 | Godot.NET.Sdk 4.6.3、net8.0、gl_compatibility | 本机 NuGet 缓存已有 4.6.3；满足固定技术决策且不下载升级 | Accepted |
| ADR-002 | 领域层独立于 Godot | 快速测试、保存安全、减少 SceneTree 耦合 | Accepted |
| ADR-003 | Resource 定义 + 运行时实体 + Save DTO 三层分离 | 数据驱动且避免序列化 Node/Resource | Accepted |
| ADR-004 | 菜谱使用 DAG | 支持并行/多工位步骤与循环校验，避免单倒计时 | Accepted |
| ADR-005 | TaskBoard 原子 claim + owner token | 防止重复领取并支持超时回收/玩家抢占 | Accepted |
| ADR-006 | 动画不提交业务结果 | 缺帧或动画中断不能卡死经营流程 | Accepted |
| ADR-007 | 首个完整闭环早于横向内容 | M1 先证明真实可玩，再扩桌/菜/员工 | Accepted |
| ADR-008 | 参考图只用于分析并分层重建 | 避免版权风险及整图伪交互 | Accepted |
| ADR-009 | EventStream 使用同步 typed publish、订阅快照和幂等句柄 | 保证确定顺序、解除订阅和异常可见；避免反射字符串事件 | Accepted |
| ADR-010 | `/root/AppServices` Autoload 作为组合根，不提供静态服务定位器 | 跨场景保持单一服务实例，同时让依赖和生命周期可见、可测试 | Accepted |
| ADR-011 | GameClock 接收 elapsed time；随机源使用显式 seed 的固定 SplitMix64 算法 | 业务时间不依赖帧数，测试/跨平台随机序列可复现 | Accepted |
| ADR-012 | Godot Resource 适配层映射到纯 C# ContentEntry 后校验 | 保留 `.tres` 编辑体验，同时让 ID、引用和 DAG 规则可用普通 .NET 测试 | Accepted |
| ADR-013 | 内容 ID 全局唯一、Ordinal、lower_snake_case | 消除跨平台大小写差异，并让稳定引用有单一语义 | Accepted |
| ADR-014 | 设置写入使用同目录临时文件后替换；损坏/未知版本只回退不覆盖 | 取消或中断不破坏最后有效设置，问题文件可诊断 | Accepted |
| ADR-015 | DebugPanel 仅 Debug build、只读、F3/Esc 栈优先 | 提供诊断而不让调试入口成为正式经营流程依赖 | Accepted |
| ADR-016 | 本地门禁以同序 PowerShell/Bash 入口运行，并统一产出 TRX、JUnit、日志与 JSON 摘要 | 让 Windows/Unix 失败语义一致、任何步骤可追溯，并能用隔离故障场景持续验证退出码传播 | Accepted |

新决策只记录会影响多个任务或存档/内容兼容性的事项；实现细节留在任务完成记录。
