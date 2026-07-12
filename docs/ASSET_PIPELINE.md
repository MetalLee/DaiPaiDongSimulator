# 资源管线

## 来源与授权

每个正式资源记录作者/来源/许可证/修改说明。概念参考放 `references/`，不会打入发布包；项目资源放 `assets/environment|characters|food|ui|effects|audio|fonts`。禁止提交来源不明商业素材。

## 2D 约定

- 工作色彩空间 sRGB；透明 PNG/WebP，源文件保留在仓库外或 `source/`（若许可证允许）。
- 角色统一基准脚点与 2.5～3 头身；方向、帧率、动作名由导入清单规定。
- 环境按远景、建筑、招牌、结构、工位、道具拆层；不烘焙动态文字。
- 食物资源以 recipe definition ID 命名，但业务代码不引用具体纹理路径。

## 导入与替换

表现场景通过 Resource/导入清单映射语义 ID。占位资源生成器输出相同接口，正式资源替换无需修改业务代码。纹理过滤、压缩、循环和音量在 `.import`/总线配置统一检查。

## 验收

检查 1920×1080 与 1280×720、像素密度、遮挡、锚点、动画循环、透明边、音频峰值与许可证。视觉验收必须存入 `artifacts/validation/milestone-N/`；无法打开 GUI 时写 `NEEDS_HUMAN_VISUAL_REVIEW`。
