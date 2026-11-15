# 0.9.61 原版生肉与料理加工联动

基线 0.9.60，2026-11-15。

取消独立鼠肉的采购、开局包和 F9 原料产出，统一生成原版肉，使用原版贴图。支持 raw_meat、small_raw_meat、morsel、small_morsel；保留老鼠来源标签或已被原版转换的肉都能使用。采购保留小份生肉 18、小块生肉 80、肉块 35、大块生肉 90，使用实际物品图标。

工作台：原版肉 → 肉馅 → 肉饼；可继续制作汉堡、炒饭、肉串、肉酱面、肉罐头和汤品。肉馅和肉饼保留加工品图片与内部 ID，玩家界面不再称鼠肉。研发主材料改成原版肉；芝士鼠排、快乐鼠肉排更名芝士肉排、快乐肉排，原研发解锁 ID 保留。

普通熬汤、肉馅炒饭、肉串、蘑菇肉汤、组装汉堡、肉酱面、混合肉罐头及芝士肉排按正常料理分类。水煮汉堡、焦饭、特殊浸泡与快乐添加物料理维持特殊分类及反馈。生肉、旧鼠肉、肉馅、肉饼不再属于没收目标。调查测试使用真正的黑暗料理作为配料调查样品。

旧测试存档中的两个独立鼠肉 ID 仅保留兼容定义，不再提供新获取入口，显示为旧材料并使用原版肉图，可直接用于生肉配方；不直接删库存。普通原版肉不改名、不覆盖图片。

涉及 Source/DarkCuisineRat.cs、DarkCuisineMerchant.cs、DarkCuisineLedger.cs、DarkCuisineKitchen.cs、DarkCuisineExperiments.cs、DarkCuisineClassification.cs、DarkCuisineConfiscation.cs、DarkCuisineCaseInvestigation.cs、DarkCuisineEventDebug.cs、DarkCuisineCaseDialogue.cs，以及 manifest 和说明。

新增验证覆盖六种原版/旧版肉识别、老鼠标签兼容、实际扣料加工、普通菜分类、特殊料理保留和八种原料不没收。既有调查和对白夹具改用仍属黑暗料理的样品；采购夹具检查原版图片。完整验证日志 work/0961-validation.txt。游戏内操作由玩家验证；没有修改存档或启动游戏。

可恢复基线：work/baseline-0960-before-native-meat。

最终验证：实验室 438、案件 276、王尔德服务 49、采购 13、真实 Harmony 对话 56、事务 9，共 841 项断言通过。最后两项分别见 work/0961-dialogue.txt 与 work/0961-transaction.txt。生产编译通过，安全扫描 Refused=False，Methods=886，Capabilities 为空。
