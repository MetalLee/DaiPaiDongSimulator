# 任务索引

状态以 `docs/IMPLEMENTATION_STATUS.md` 为准。共 50 个任务；每个任务都应在一次独立 Codex 会话内交付可观察纵向结果，并更新其完成记录。

| 里程碑 | 任务 | 数量 | 门禁 |
|---|---|---:|---|
| M0 工程基础 | M0-FND-01…06 | 6 | 可启动/往返场景，build/test/headless 通过 |
| M1 第一纵向切片 | M1-VS-01…10 | 10 | 一桌一客干炒牛河完整营业闭环 |
| M2 核心扩展 | M2-CORE-01…08 | 8 | 5 桌、10 客、4 菜、4 并发订单 |
| M3 员工 AI | M3-AI-01…07 | 7 | 厨师与服务员自治且可恢复/抢占 |
| M4 成长经济存档 | M4-PROG-01…07 | 7 | 8 菜、招聘成长、连续 3 天、恢复存档 |
| M5 表现 | M5-PRES-01…06 | 6 | UI/动画/音效/引导及双分辨率可用 |
| M6 发布 | M6-REL-01…06 | 6 | 压力验收和 Windows Release |

任务详情：`milestone-0-foundation.md`、`milestone-1-vertical-slice.md`、`milestone-2-core-expansion.md`、`milestone-3-staff-ai.md`、`milestone-4-progression.md`、`milestone-5-presentation.md`、`milestone-6-release.md`。

统一约束：高耦合功能放同一任务；每项包含自动化与人工验收；非 GUI 验证不能替代试玩；完成记录必须写修改文件、命令、退出码、人工结果、证据路径和已知问题。
