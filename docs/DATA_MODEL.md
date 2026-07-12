# 数据模型

## 内容定义（Godot Resource / `.tres`）

`IngredientDefinition`、`RecipeDefinition`、`RecipeIngredientRequirement`、`RecipeStepDefinition`、`CustomerArchetypeDefinition`、`WorkerDefinition`、`PerkDefinition`、`StatModifierDefinition`、`DayDefinition`、`DifficultyDefinition`。内容对象只保存定义与引用 ID，不保存当局状态。

菜谱用有向无环步骤图：步骤具有稳定 ID、`RecipeStepType`、`StationType`、前置步骤 ID、时长和质量参数。加载时校验重复 ID、缺失引用、非法工位、不可达步骤与环。

所有根内容 ID 使用区分大小写的 `lower_snake_case` 并在全目录唯一。当前生产基础内容为 `difficulty_standard` 与引用它的 `day_01`；菜谱和食材生产数据留给 M1-VS-03，不在工程基础任务中提前实现。

## 运行时实体

- 库存：`IngredientInventoryEntry`、`IngredientReservation`；数量变化通过预留→提交/释放。
- 订单：`OrderInstance`、`OrderItemInstance`、`CookingTaskInstance`。
- 出品：`DishInstance` 包含 definition/order item/creator ID、质量、温度、新鲜度、完成时间、目标桌、烧焦标记、持有者与位置。
- 人与桌：`CustomerGroupInstance`、`WorkerRuntimeState`、`TableRuntimeState`。
- 日局：`DayRuntimeState`、`EconomyRuntimeState`。

## 枚举

`DayPhase`、`CustomerState`、`TableState`、`OrderState`、`OrderItemState`、`RecipeStepType`、`StationType`、`StationState`、`WorkerRole`、`WorkerState`、`TaskType`、`DishQualityGrade`、`SatisfactionGrade`。枚举持久化时写稳定字符串或显式数值映射，禁止依赖声明顺序。

## 存档 DTO

独立 DTO 只含可移植标量、列表与版本号：`schemaVersion`、内容版本、日/经济/成长/员工/库存状态。写入临时文件、校验后原子替换主档并维护备份。迁移链逐版本执行；绝不序列化 Node、Resource 实例或 SceneTree。
