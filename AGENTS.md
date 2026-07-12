## Superpowers 使用策略

本项目默认采用仓库内的任务文档、测试策略和里程碑验收流程，不要求每个任务都执行完整的 Superpowers 工作流。

除非用户明确要求，否则：

- 不要为普通任务调用 brainstorming。
- 不要为普通任务生成额外的 writing-plans 文档。
- 不要为每个任务创建 Git worktree。
- 不要为 UI、场景配置、美术资源或动画绑定强制执行 TDD。
- 不要在已有任务文档之外重复生成一套任务计划。
- 不要为简单修改启动 subagent-driven-development。

仅在以下场景按需使用对应 Skill：

- 难以复现或多次修复失败的 Bug：
  systematic-debugging

- 核心领域逻辑：
  test-driven-development

- 大型跨模块重构：
  brainstorming、writing-plans、using-git-worktrees

- 里程碑或 Release 完成前：
  verification-before-completion、requesting-code-review

- 多个互不依赖的审查或实现任务：
  dispatching-parallel-agents

当仓库内现有任务规范已经覆盖某项流程时，禁止重复生成同类型文档。
优先编写和验证游戏功能，而不是扩大流程文档。