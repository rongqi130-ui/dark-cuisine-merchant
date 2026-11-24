# 制作动画映射

0.9.74，第四阶段 C。清单包含工作台可制作的 33 道基础配方、6 个旧配方输出及 10 个研发解锁输出。实验室内的试制不在本表范围内。

已适配 30 个输出。分层组装 3 个，锅具动画 15 个，烤箱动画 12 个。其余 19 个沿用通用反馈，待获得相应工艺动画。素材列使用注册名，模组素材位于 `Textures/Items/<注册名>.png`。原版素材通过列出的原版物品或图集条目取得。肉类的多个原版库存变体共用已登记的生肉代表图标。研发成品沿用定义中指定的现有素材。

| 菜品 | 产物 ID | 工艺 | 食材键 → Sprite 注册名 | 成品 Sprite | 适配前 → 适配后 |
|---|---|---|---|---|---|
| 蔬菜炒饭（基础） | `dc_food_fried_rice` | 炒制 | `rice` → `dc_ing_rice`、`vegetable` → `dc_ing_vegetable` | `dc_fried_rice` | 通用反馈 → 待适配 |
| 蔬菜汤（基础） | `dc_food_vegetable_soup` | 熬煮 | `vegetable` → `dc_ing_vegetable`、`bottled_water` → `原版 bottled_water` | `dc_vegetable_soup` | 锅具动画 → 锅具动画 |
| 烤肉串（基础） | `dc_food_meat_skewer` | 烘烤 | `meat` → `原版 morsel`、`sauce` → `dc_ing_sauce` | `dc_meat_skewer` | 仅烤具与装盘 → 烤箱动画 |
| 烤蘑菇（基础） | `dc_food_baked_mushroom` | 烘烤 | `mushroom` → `dc_ing_mushroom`、`sauce` → `dc_ing_sauce` | `dc_baked_mushroom` | 烤箱动画 → 烤箱动画 |
| 肉罐头（基础） | `dc_food_meat_can` | 装罐 | `meat` → `原版 morsel`、`can` → `dc_ing_can` | `dc_meat_can` | 通用反馈 → 待适配 |
| 水果罐头（基础） | `dc_food_fruit_can` | 装罐 | `fruit` → `原版 nutrifruit`、`sugar` → `dc_ing_sugar`、`can` → `dc_ing_can` | `dc_fruit_can` | 通用反馈 → 待适配 |
| 牛奶冻（基础） | `dc_food_milk_jelly` | 凝制 | `processed_milk` → `原版 processed_milk`、`sugar` → `dc_ing_sugar` | `dc_milk_jelly` | 通用反馈 → 待适配 |
| 果味汽饮（基础） | `dc_food_fizzy_drink` | 调制 | `processed_juice` → `原版 processed_juice`、`bottled_water` → `原版 bottled_water`、`cup` → `dc_ing_cup` | `dc_fizzy_drink` | 通用反馈 → 待适配 |
| 特制炒饭（基础） | `dc_food_rat_fried_rice` | 炒制 | `rice` → `dc_ing_rice`、`rat_mince` → `dc_ing_rat_mince`、`vegetable` → `dc_ing_vegetable` | `dc_rat_fried_rice` | 通用反馈 → 待适配 |
| 特制肉串（基础） | `dc_food_rat_skewer` | 烘烤 | `rat_mince` → `dc_ing_rat_mince`、`sauce` → `dc_ing_sauce` | `dc_rat_skewer` | 仅烤具与装盘 → 烤箱动画 |
| 神秘蘑菇汤（基础） | `dc_food_mystery_soup` | 熬煮 | `mushroom` → `dc_ing_mushroom`、`rat_mince` → `dc_ing_rat_mince`、`bottled_water` → `原版 bottled_water` | `dc_mystery_soup` | 锅具动画 → 锅具动画 |
| 快乐牛奶冻（基础） | `dc_food_happy_jelly` | 凝制 | `processed_milk` → `原版 processed_milk`、`sugar` → `dc_ing_sugar`、`concentrate` → `dc_ing_concentrate` | `dc_happy_jelly` | 通用反馈 → 待适配 |
| 水煮汉堡（基础） | `dc_food_boiled_burger` | 水煮 | `food_burger` → `dc_burger`、`bottled_water` → `原版 bottled_water` | `dc_boiled_burger` | 锅具动画 → 锅具动画 |
| 肉饼水煮堡（基础） | `dc_food_boiled_rat_burger` | 水煮 | `food_special_burger` → `dc_special_burger`、`bottled_water` → `原版 bottled_water` | `dc_boiled_rat_burger` | 锅具动画 → 锅具动画 |
| 浓汤泡面包（基础） | `dc_food_soup_bread` | 水煮 | `bun` → `dc_ing_bun`、`rat_soup` → `rat_soup` | `dc_soup_bread` | 锅具动画 → 锅具动画 |
| 大杂烩罐头（基础） | `dc_food_scrap_can` | 混合装罐 | `rat_mince` → `dc_ing_rat_mince`、`vegetable` → `dc_ing_vegetable`、`can` → `dc_ing_can` | `dc_scrap_can` | 通用反馈 → 待适配 |
| 黑锅焦饭（基础） | `dc_food_burnt_rice` | 烘烤 | `rice` → `dc_ing_rice`、`rat_mince` → `dc_ing_rat_mince`、`sauce` → `dc_ing_sauce` | `dc_burnt_rice` | 仅烤具与装盘 → 烤箱动画 |
| 快乐浸泡布丁（基础） | `dc_food_soaked_pudding` | 浸泡 | `food_fruit_pudding` → `dc_fruit_pudding`、`concentrate` → `dc_ing_concentrate` | `dc_soaked_pudding` | 通用反馈 → 待适配 |
| 肉排汉堡（基础） | `dc_food_burger` | 组装 | `bun` → `dc_ing_bun`、`patty` → `dc_ing_patty`、`box` → `dc_ing_box` | `dc_burger` | 分层组装 → 分层组装 |
| 奶酪汉堡（基础） | `dc_food_cheeseburger` | 组装 | `bun` → `dc_ing_bun`、`patty` → `dc_ing_patty`、`processed_cheese` → `原版 processed_cheese`、`box` → `dc_ing_box` | `dc_cheeseburger` | 通用反馈 → 分层组装 |
| 暖心肉汤（基础） | `dc_food_meat_stew` | 熬煮 | `meat` → `原版 morsel`、`vegetable` → `dc_ing_vegetable`、`bottled_water` → `原版 bottled_water` | `dc_meat_stew` | 锅具动画 → 锅具动画 |
| 蘑菇浓汤（基础） | `dc_food_mushroom_soup` | 熬煮 | `mushroom` → `dc_ing_mushroom`、`processed_milk` → `原版 processed_milk`、`bottled_water` → `原版 bottled_water` | `dc_mushroom_soup` | 锅具动画 → 锅具动画 |
| 肉酱面（基础） | `dc_food_pasta` | 煮制 | `noodle` → `dc_ing_noodle`、`meat` → `原版 morsel`、`sauce` → `dc_ing_sauce` | `dc_pasta` | 锅具动画 → 锅具动画 |
| 芝士烤饭（基础） | `dc_food_cheese_rice` | 烘烤 | `rice` → `dc_ing_rice`、`processed_cheese` → `原版 processed_cheese`、`vegetable` → `dc_ing_vegetable` | `dc_cheese_rice` | 仅烤具与装盘 → 烤箱动画 |
| 营养果布丁（基础） | `dc_food_fruit_pudding` | 凝制 | `fruit` → `原版 nutrifruit`、`processed_milk` → `原版 processed_milk`、`sugar` → `dc_ing_sugar` | `dc_fruit_pudding` | 通用反馈 → 待适配 |
| 招牌特制汉堡（基础） | `dc_food_special_burger` | 组装 | `bun` → `dc_ing_bun`、`rat_patty` → `dc_ing_rat_patty`、`sauce` → `dc_ing_sauce`、`box` → `dc_ing_box` | `dc_special_burger` | 通用反馈 → 分层组装 |
| 招牌肉酱面（基础） | `dc_food_special_pasta` | 煮制 | `noodle` → `dc_ing_noodle`、`rat_mince` → `dc_ing_rat_mince`、`sauce` → `dc_ing_sauce` | `dc_special_pasta` | 锅具动画 → 锅具动画 |
| 混合肉罐头（基础） | `dc_food_mixed_can` | 混合装罐 | `meat` → `原版 morsel`、`rat_mince` → `dc_ing_rat_mince`、`can` → `dc_ing_can` | `dc_mixed_can` | 通用反馈 → 待适配 |
| 快乐特饮（基础） | `dc_food_happy_drink` | 调制 | `processed_juice` → `原版 processed_juice`、`concentrate` → `dc_ing_concentrate`、`cup` → `dc_ing_cup` | `dc_happy_drink` | 通用反馈 → 待适配 |
| 快乐布丁（基础） | `dc_food_happy_pudding` | 凝制 | `processed_milk` → `原版 processed_milk`、`sugar` → `dc_ing_sugar`、`concentrate` → `dc_ing_concentrate` | `dc_happy_pudding` | 通用反馈 → 待适配 |
| 烂菜炖肉（基础） | `dc_food_rotten_stew` | 熬煮 | `rotten_veg` → `dc_betray_prop_veg`、`meat` → `原版 morsel`、`bottled_water` → `原版 bottled_water` | `dc_rotten_stew` | 锅具动画 → 锅具动画 |
| 加料肉串（基础） | `dc_food_spiced_skewer` | 烘烤 | `meat` → `原版 morsel`、`spice` → `dc_betray_prop_spice` | `dc_spiced_skewer` | 仅烤具与装盘 → 烤箱动画 |
| 木屑充数面包（基础） | `dc_food_wood_bread` | 烘烤 | `bun` → `dc_ing_bun`、`wood` → `dc_betray_prop_crate` | `dc_wood_bread` | 仅烤具与装盘 → 烤箱动画 |
| 肉馅（旧配方） | `dc_ing_rat_mince` | 切碎 | `rat` → `原版 morsel` | `dc_ing_rat_mince` | 通用反馈 → 待适配 |
| 肉饼（旧配方） | `dc_ing_rat_patty` | 煎制 | `rat_mince` → `dc_ing_rat_mince` | `dc_ing_rat_patty` | 通用反馈 → 待适配 |
| 上等肉排（旧配方） | `dc_ing_patty` | 煎制 | `meat` → `原版 morsel` | `dc_ing_patty` | 通用反馈 → 待适配 |
| 特制肉汤（旧配方） | `dark_cuisine_rat_soup` | 熬煮 | `rat` → `原版 morsel`、`bottled_water` → `原版 bottled_water` | `rat_soup` | 锅具动画 → 锅具动画 |
| 奶香果饮（旧配方） | `dark_cuisine_fruit_milk` | 调制 | `processed_milk` → `原版 processed_milk`、`processed_juice` → `原版 processed_juice` | `fruit_milk` | 通用反馈 → 待适配 |
| 芝士肉汤（旧配方） | `dark_cuisine_cheese_soup` | 熬煮 | `meat` → `原版 morsel`、`processed_cheese` → `原版 processed_cheese`、`bottled_water` → `原版 bottled_water` | `原版 Items/items_food#cup_noodle` | 锅具动画 → 锅具动画 |
| 灰菌肉汤（研发解锁） | `dc_lab_food_grey_fungus_soup` | 水煮 | `rat` → `原版 morsel`、`mushroom` → `dc_ing_mushroom`、`bottled_water` → `原版 bottled_water` | `dc_mystery_soup` | 锅具动画 → 锅具动画 |
| 芝士肉排（研发解锁） | `dc_lab_food_cheese_rat_steak` | 烘烤 | `rat` → `原版 morsel`、`processed_cheese` → `原版 processed_cheese` | `dc_special_burger` | 仅烤具与装盘 → 烤箱动画 |
| 焦糖肉排（研发解锁） | `dc_lab_food_caramel_steak` | 烘烤 | `patty` → `dc_ing_patty`、`sugar` → `dc_ing_sugar` | `dc_ing_patty` | 仅烤具与装盘 → 烤箱动画 |
| 焦酱烤饭（研发解锁） | `dc_lab_food_charred_sauce_rice` | 烘烤 | `rice` → `dc_ing_rice`、`sauce` → `dc_ing_sauce` | `dc_burnt_rice` | 仅烤具与装盘 → 烤箱动画 |
| 菌丝面（研发解锁） | `dc_lab_food_mycelium_noodles` | 水煮 | `noodle` → `dc_ing_noodle`、`mushroom` → `dc_ing_mushroom`、`bottled_water` → `原版 bottled_water` | `dc_special_pasta` | 锅具动画 → 锅具动画 |
| 蘑菇奶冻（研发解锁） | `dc_lab_food_mushroom_milk_jelly` | 浸泡 | `processed_milk` → `原版 processed_milk`、`mushroom` → `dc_ing_mushroom` | `dc_milk_jelly` | 通用反馈 → 待适配 |
| 快乐实验果饮（研发解锁） | `dc_lab_food_happy_research_juice` | 浸泡 | `processed_juice` → `原版 processed_juice`、`concentrate` → `dc_ing_concentrate` | `dc_happy_drink` | 通用反馈 → 待适配 |
| 蘑菇泡胚（研发解锁） | `dc_lab_food_mushroom_soaked_bun` | 水煮 | `bun` → `dc_ing_bun`、`mushroom` → `dc_ing_mushroom`、`bottled_water` → `原版 bottled_water` | `dc_soup_bread` | 锅具动画 → 锅具动画 |
| 拉丝蔬菜饼（研发解锁） | `dc_lab_food_stretchy_vegetable_pie` | 烘烤 | `vegetable` → `dc_ing_vegetable`、`processed_cheese` → `原版 processed_cheese` | `dc_cheese_rice` | 仅烤具与装盘 → 烤箱动画 |
| 快乐肉排（研发解锁） | `dc_lab_food_happy_rat_steak` | 烘烤 | `rat` → `原版 morsel`、`concentrate` → `dc_ing_concentrate` | `dc_ing_rat_patty` | 仅烤具与装盘 → 烤箱动画 |
