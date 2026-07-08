# DaiPaiDongSim MVP Design

## 核心体验

玩家经营一家粤式大排档，在横版 2D 场景中控制老板移动，在厨房站点制作菜品，并将完成菜品送到右侧餐桌。MVP 目标是跑通经营循环，而不是追求正式美术。

## 场景布局

- 分辨率：1280x720。
- 顶部 0-90px：HUD 和订单队列。
- 左侧 0-600px：厨房店面与制作站点。
- 右侧 600-1280px：三张餐桌和顾客占位。
- 560-650px：玩家移动地面。
- 650-720px：底部快捷栏。

## 主要系统

### 玩家

`Player.gd` 使用 `CharacterBody2D`，只处理横向移动、最近站点检测、交互输入和手持物状态。玩家当前可持有一种食材或一道完成菜。

### 站点

所有站点继承 `Station.gd`，通过 `interact(player)` 实现交互。

- `IngredientStation`：给玩家一份当前订单需要的食材。
- `PrepStation`：1 秒后把手持食材标记为已切配。
- `WokStation`：制作炒锅菜，`Space` 可加速。
- `ClaypotStation`：制作砂锅菜，耗时更长。
- `ServeStation`：保存完成菜品，玩家可取餐。
- `TableStation`：验证玩家手持菜品是否匹配桌台订单，并完成订单。

### 订单

`OrderManager.gd` 是 Autoload。游戏开始为 3 张桌生成订单，订单持续倒计时。订单状态包括 `waiting`、`cooking`、`ready`、`served`、`failed`。完成或失败后，桌台在 3 秒后生成新订单。

### 经济

`GameState.gd` 管理金钱、声誉等级和声誉经验。成功上菜获得菜品基础价格，声誉经验根据剩余耐心增加。

### UI

`Hud.gd` 监听 `OrderManager` 和 `GameState` 信号，刷新顶部订单卡、金钱、声誉和底部手持物显示。

## 数据

菜谱和食材放在 JSON 文件中：

- `data/recipes.json`
- `data/ingredients.json`

后续新增菜品时优先扩展数据文件，再补充必要站点逻辑。
