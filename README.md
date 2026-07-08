# DaiPaiDongSim

粤式大排档横版 2D 经营模拟游戏 MVP，使用 Godot 4 + GDScript 实现。

## 运行方式

1. 安装 Godot 4。
2. 使用 Godot 项目管理器导入本目录。
3. 打开后运行 `scenes/Main.tscn`，或直接运行项目。

## 输入操作

- `A` / `Left`：向左移动
- `D` / `Right`：向右移动
- `E`：与最近站点交互
- `Space`：炒锅烹饪时增加镬气
- `F`：炒锅快捷键占位
- `G`：砂锅快捷键占位
- `D`：切配快捷键占位
- `H`：出餐口快捷键占位
- `Tab`：员工界面占位
- `B`：背包占位
- `M`：地图占位
- `N`：食谱占位
- `P`：商店占位

## 当前 MVP 功能

- 横版大排档主场景。
- Q 版老板占位角色左右移动。
- 左侧厨房：食材柜、炒锅、砂锅、切配台、出餐口。
- 右侧用餐区：3 张桌子与顾客占位。
- 自动生成 3 个桌台订单。
- 顶部 HUD 显示订单队列、倒计时、状态、金钱与声誉。
- 简化烹饪：干炒牛河、蒜蓉炒通菜、皮蛋瘦肉粥。
- 出餐口暂存完成菜品，玩家可取餐并送到对应桌。
- 上菜成功后获得金钱和声誉经验，桌台延迟刷新新订单。
- 底部快捷栏显示等级、当前手持物和食材占位。

## 目录结构

```text
project.godot
README.md
AGENTS.md
design/GAME_DESIGN.md
scenes/
  Main.tscn
  actors/
  stations/
  ui/
scripts/
  actors/
  autoload/
  stations/
  ui/
data/
  recipes.json
  ingredients.json
assets/placeholders/
```

## 后续计划

- 增加真正的食材库存消耗和菜谱校验。
- 增加顾客入座、吃饭、离开动画。
- 增加失败惩罚、连击奖励和经营日结算。
- 替换占位色块为正式 2D 美术资源。
- 扩展员工、背包、地图、食谱和商店界面。
