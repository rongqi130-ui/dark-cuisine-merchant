# 0.9.73 报复可视化道具与黑暗料理食材

基于本地已发布 0.9.72，补齐举报后商贩夜间报复的"可视化道具"缺口，并让道具接入黑暗料理烹饪系统。不改风险、顾客或数值，属于纯剧情可视化 + 食谱扩展。

## 新增报复道具（5 件库存物品）

举报成功、商贩夜间报复后，对应道具会生成到店铺主库存；与现有纸条、场景文字、商贩上门共用同一 index，保证同一商贩的痕迹一致。空间不足时保留待发，随投递重试循环自动补放。

| index | 商贩 | 道具 | 食材 key |
|---|---|---|---|
| 0 | 肉铺老王 | 被转反的招牌 | wood（木料） |
| 1 | 蔬果阿菜 | 一筐烂菜叶 | rotten_veg（烂菜叶） |
| 2 | 调味料婆婆 | 撒落的香料 | spice（香料） |
| 3 | 水贩老井 | 画了笑脸的水渍板 | wood（木料） |
| 4 | 批发商老周 | 堵门的空货箱 | wood（木料） |

道具为普通可移除物品（`small_raw_meat` 占格、点采样图标），可拖动、出售或当垃圾清理；不设 FOOD 类型，不进入没收/黑暗料理分类，不产生销售记录。

## 新增黑暗料理配方（工作台直接制作）

三个新配方使用报复道具作为食材，成品归入黑暗料理分类（`dc_food_*`，进入风险/调查/停售体系）：

1. **烂菜炖肉**（`dc_food_rotten_stew`）：烂菜叶 + 生肉 + 满瓶净水 → 熬煮（归入「汤品」）
2. **加料肉串**（`dc_food_spiced_skewer`）：生肉 + 香料 → 烘烤（归入「烤物」）
3. **木屑充数面包**（`dc_food_wood_bread`）：汉堡胚 + 木料 → 烘烤（归入「汤泡面包」）

食材匹配、用料清单图标与中文名（烂菜叶/来路不明香料/木料）均已接入；顾客购买列表与调查"解释申辩/采购核对"自动遍历 recipes，新配方无需额外适配。成品图标为专属像素风 PNG（`dc_rotten_stew` / `dc_spiced_skewer` / `dc_wood_bread`）。

## 素材

5 张像素风道具 PNG 生成于 `Textures/Items/dc_betray_prop_*.png`（招牌/烂菜叶/香料/水渍板/空货箱），3 张成品料理 PNG 生成于 `Textures/Items/dc_{rotten_stew,spiced_skewer,wood_bread}.png`，均为透明背景，经过去水印、去背景与裁边处理，运行时按原版对应物品尺寸点采样适配。

## 验证

- 使用游戏 `Probably Stolen_Data/Managed` 依赖 + .NET 10 Roslyn 编译：0 错误、0 警告。
- 未运行 ModScanner；未进行游戏内测试。道具生成、库存占位、配方制作、成品图标、真实存档重载及垃圾桶清理仍需玩家游戏内验收。

## 文件清单

- 新增 `Source/DarkCuisineBetrayalProps.cs`
- 修改 `Source/DarkCuisineStoryEvents.cs`（排队 + 投递道具）
- 修改 `Source/DarkCuisineMerchant.cs`（注册道具、图标适配、3 个配方、食材匹配、名称/做法映射）
- 修改 `Source/DarkCuisineClassification.cs`（新成品归入黑暗料理）
- 修改 `Source/DarkCuisineKitchen.cs`（用料清单图标映射）
- 新增 `Textures/Items/dc_betray_prop_{sign,veg,spice,water,crate}.png`
- 新增 `Textures/Items/dc_{rotten_stew,spiced_skewer,wood_bread}.png`
- 修改 `manifest.xml`（ModVersion 0.9.72 → 0.9.73）
