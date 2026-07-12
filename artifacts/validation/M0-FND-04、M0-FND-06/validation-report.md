# M0-FND-04、M0-FND-06 验证报告

日期：2026-07-12

## 范围

M0-FND-04：Resource 定义、只读 Catalog、递归加载、全局 ID/引用/菜谱 DAG 校验和 Headless 门禁。M0-FND-06：语义输入、设置读写/回退、日志级别、Debug build 只读面板与 Esc 栈。不含正式设置页、菜谱内容、玩法或 M0-FND-05。

## 测试先行

- Content/Settings 目标测试首次退出 1：Core.Content/Logging/Settings 类型缺失。
- SettingsDebug smoke 首次退出 1：映射键 4194333 不等于 `Key.F3=4194334`；修复配置后通过。
- 失败断言未删除或放宽。

## 自动化结果

- Build：退出 0，0 警告/0 错误。
- Unit：43 passed / 0 failed；本次目标测试 21 passed。
- 生产内容：2 entries / 0 issues，退出 0。
- 无效 `.tres`：报 `CONTENT_MISSING_REFERENCE`、准确文件路径与字段，退出 1（预期）。
- Content Resource smoke、SettingsDebug smoke、scene/navigation/core smoke：退出 0。
- `tools/run_checks.ps1`：退出 0。

## 运行态检查

F3 打开 DebugPanel，面板显示 MainMenu、Paused、2 entries/0 issues 和设置来源；Esc 关闭面板且不触发场景导航。主菜单开始按钮在进入和返回时均获得键盘焦点。1920×1080 与 1280×720 实际渲染无溢出、遮挡或动态文字烘焙。

截图：`screenshots/debug_1080p00000001.png`、`screenshots/debug_720p00000001.png`。日志：`logs/run_checks.log`、`logs/test-first-failures.md`。

## 结论

两任务完成标准均满足，状态为 Done；没有需要人工确认的任务内视觉项。
