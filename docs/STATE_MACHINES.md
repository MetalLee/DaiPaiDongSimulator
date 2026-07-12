# 状态机

## 日流程

`Preparation → Purchasing → MenuSelection → StaffSetup → Open → LastOrders → Closing → Settlement → Growth → Saving → NextDay`。22:00 关闭新客；22:30 禁止新订单；剩余客人离场才结算。暂停只冻结 GameClock，不改业务状态。

## 顾客与餐桌

- 顾客：`Arriving → Queueing → Seating → Browsing → Ordering → Waiting → Eating → Paying → Leaving → Completed`；耐心耗尽可由允许状态转为取消/离场。
- 餐桌：`Available → Reserved → Occupied → AwaitingPayment → Dirty → Cleaning → Available`。每次转换校验 group/table owner ID。

## 订单与订单项

订单：`Created → Reserved → InProgress → ReadyToServe → Serving → Completed`，任一未终态可进入 `Cancelling → Cancelled` 或 `Failed`。订单项独立推进，订单仅在所有项满足条件时汇总。取消动作幂等释放食材、工位、任务和菜品所有权。

## 工位与员工

工位：`Idle/Reserved/InUse/Processing/Ready/Blocked/NeedsAttention/Dirty/Disabled`。员工：`OffShift/Idle/EvaluatingTask/Moving/Fetching/Preparing/Cooking/Plating/Carrying/Serving/Billing/Cleaning/Resting/Exhausted`。TaskBoard 以 compare-and-claim 令牌原子领取，超时或 owner 离场可回收。

## 保护条件

所有转换显式返回成功/失败原因；终态不可回退；重复命令幂等；动画缺失不阻止逻辑超时；每个持有资源都有释放路径和诊断 owner。
