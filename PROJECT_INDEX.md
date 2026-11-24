# 黑暗料理商项目索引

基准：GitHub 下载的 0.9.74 工作副本；此索引按文件名、类型及部分调用建立，具体改动前验证调用与行号。工作副本不是带 Git 历史的克隆。

| 模块 | 主要文件及入口 | 依赖与验证线索 |
| --- | --- | --- |
| 注册、菜谱、销售、采购 | `Source/DarkCuisineMerchant.cs`：`DarkCuisineMod.OnEnable/OnLoad`、`DarkCuisineRecipes.Register`、`DarkCuisineMarket`、`DarkCuisineSalePatch` | 注册物品及菜谱，依赖其他模块；`Tests/laboratory-tests`、`Tests/cases-0957-tests`；详见 `Tests/README.md` |
| 工作台界面 | `Source/DarkCuisineKitchen.cs`：`Open`、`Build`、`Refresh`、`CraftOnce`；`DarkCuisineKitchenOpenPatch` | 依赖 `DarkCuisineKitchenTone`、`DarkCuisineCookingFeedback`、菜谱、库存与 UI；实际游戏检查分类、方法、文字、材料与按钮 |
| 制作与库存事务 | `Source/DarkCuisineKitchenProduction.cs`：`TryProduce`、`OpenProduction`；`Source/DarkCuisineTransaction.cs`；`Source/KitchenCraftSafety.cs` | 工作台和研发共用制作路径；`Tests/scoped-transaction-tests`，必要时检查锁定物品、容器、回滚及游戏库存 |
| 烹饪反馈 | `Source/DarkCuisineCookingFeedback.cs`：`Play`、`Animate` | 由工作台调用；需在游戏中检查动画及实际制作，不以编译代替验收 |
| 研发与图鉴 | `Source/DarkCuisineLaboratoryUI.cs`：`Open`、`Build`；`DarkCuisineExperiments.cs`：`Combination`、`RegisterItems`；`DarkCuisineExperimentState.cs`：`Run` | 研发调用 `TryProduce`，数据随存档；`Tests/laboratory-tests`，并验旧存档、失败与解锁 |
| 交易、反馈与依赖 | `DarkCuisineCustomerFood.cs`、`DarkCuisineFoodReactions.cs`、`DarkCuisineGuestDependency.cs`、`DarkCuisineDependentBargain.cs`、`DarkCuisinePricing.cs` | 原版交易及研发料理；`Tests/food-reaction-flow-tests`、案件及实验测试 |
| 食品案件与处罚 | `DarkCuisineFoodCases.cs`、`DarkCuisineCaseInvestigation.cs`、`DarkCuisineCaseDialogue.cs`、`DarkCuisineCasePayment.cs`、`DarkCuisinePenalty.cs`、`DarkCuisineConfiscation.cs`、`DarkCuisineInvestigatorReading.cs` | 案件、证据、对话、检查和扣款相互关联；`Tests/cases-0957-tests`、`Tests/food-reaction-flow-tests` |
| 经营报告、账目与采购界面 | `DarkCuisineHistory.cs`、`DarkCuisineLedger.cs`、`DarkCuisineMarketView.cs`、`DarkCuisineMarketStyle.cs`、`DarkCuisineSupplyDiscount.cs` | 关联销售与供应；`Tests/ledger-tests`，游戏内检查显示与结算 |
| 人物、事件与纸条 | `DarkCuisineCharacters.cs`、`DarkCuisinePortraits.cs`、`DarkCuisineDialogue.cs`、`DarkCuisineStoryEvents.cs`、`DarkCuisineOriginalEvents.cs`、`DarkCuisineCounterLetters.cs`、`DarkCuisineMelonDoorNote.cs`、`DarkCuisineMelonDoorVisual.cs`、`DarkCuisineBetrayalVisits.cs`、`DarkCuisineBetrayalProps.cs` | 事件、库存与存档；`Tests/counter-letter-tests`、事务测试，游戏内验投递 |
| 王尔德服务 | `DarkCuisineWildServices.cs`、`DarkCuisineWildBenefits.cs` | 服务与采购、经营状态关联；`Tests/0957-wild-services-tests` |
| F9 与诊断 | `DarkCuisineDeveloperTools.cs`、`DarkCuisineDeveloperConfigGate.cs`、`DarkCuisineEventDebug.cs`、`DarkCuisineFoodDebug.cs`、`DarkCuisineExperimentTestsUI.cs` | 开发开关及正式业务路径；案件/实验测试，并在游戏里确认入口和状态 |
| 食材、分类与 UI 基础 | `DarkCuisineRat.cs`、`DarkCuisineWater.cs`、`DarkCuisineWatermelon.cs`、`DarkCuisineClassification.cs`、`DarkCuisineUI.cs`、`DarkCuisineSavedSpriteRecovery.cs`、`DarkCuisineBulkSale.cs` | 依赖物品、库存、资源及原版 UI；按具体修改选择相应事务与游戏回归 |
| 构建与检查 | `Tools/build.ps1`、`Tools/verify-repairs.py`、`Tools/check-build.py`、`Tests/README.md` | 游戏 Managed 依赖；先确认本机路径，编译后验证源码与 DLL；测试替身不等于实机 |

UI 最小起点：`UI_IMPLEMENTATION_PROGRESS.md`、`UI-DESIGN-SPEC.md`，然后按任务查看工作台或实验室对应源文件；涉及实际制作时再读取事务与生产文件。原型资源清单：`docs/prototype-assets/manifest.json`。
