# 黑暗料理商 0.9.59：F9 刷取料理与事件测试

日期：2026-11-15。基于实际 0.9.58 增量修改。

## 行为

F9 原“制作料理”首页改为“刷取料理”。选择每次 1 / 5 / 10 份，筛选全部 / 正常 / 黑暗 / 快乐 / 实验后点击对应成品，直接进入店铺主库存。33 道既有成品 + 10 道实验料理 + 失败实验品，共 44 个不同正式物品 ID。实验料理即使未研发也可以领取。

仅改变开发测试入口，正常工作台仍须具备材料且隐藏配方仍须研发解锁。领取不扣材料或信用点，不解锁、不记录制作/研发，不制造销售、风险、依赖或案件；后续真实销售使用既有规则。原获取材料、库存与记录、案件及实验室测试保留。

复用 DarkCuisineKitchen.TryProduce，以空用料表完成原正式产物生成、所有权设置和整批安全入库。没有另建物品替身。允许清单限制 44 种成品、数量限制 1/5/10，阻止重入调用；空间不足、缺少注册、第二件插入失败等会整批回退，不撤销其他物品。

## 改动

- 新增 Source/DarkCuisineFoodDebug.cs：从原菜谱和实验定义建立清单、类型筛选、数量及开发领取。
- 新增 Source/DarkCuisineEventDebug.cs：人物来访、调查场景、窗口纸条三组快捷测试；显示队列和最近结果。
- 修改 Source/DarkCuisineMerchant.cs：首页直接领取料理，新增事件测试页；F9 文字自动换行，退出绘制后恢复原皮肤设置。
- 修改 Source/DarkCuisineCaseDialogue.cs：测试调查员排队结果可检查，并阻止重复入队。
- 修改 Source/DarkCuisinePortraits.cs：测试调查员使用阿岚正式画像。
- manifest.xml：0.9.58 → 0.9.59。
- COOKING-GUIDE.md、DEVELOPMENT.md：使用说明及日志。
- work/laboratory-tests/FoodDebugTests.cs：103 项新断言；原夹具增加正式源码链接和数量工具栏模拟。
- work/cases-0957-tests/EventDebugTests.cs：67 项新断言；关联真实事件测试源码。纸条回归夹具补齐实验室边界。

## 事件测试使用与边界

F9 → 事件测试。人物来访可安排老周、附近食客、原版采购员和星际食客，重复排队会提示；清理仅移除本页创建且尚未登场的对象，不删除正常顾客，也不赶走当前顾客。真实交易仍会改变实际库存、收入和相关状态，建议使用测试存档。

调查场景可一键准备提醒、配料争议、添加物调查、整改到期复查，并安排测试阿岚。预设使用既有独立 TEST 案件账本，不改变正常风险、现金、案件或游戏天数；测试现场证据不会删除真实库存。退款入口只安排已有真实投诉，不虚构欠款。

窗口纸条支持九种来信，包括感谢、质问、威胁、依赖、原版食物买家及两种西瓜彩蛋，直接调用正式台口投递及阅读关闭机制。台面已满或场景未就绪会明确报告未送达，可腾出空间后重试；不发奖、不推进故事。重复点击会生成额外测试纸条。各入口状态在切换存档后重置。

## 验证

执行 work/run-laboratory-tests.ps1：实验室及刷取 410、案件销售/依赖及事件 261、真实 Harmony 对话 56、王尔德服务 49、采购 13、真实 Harmony 事务 9，共 798 项断言通过。另执行 work/counter-letter-tests/tests.csproj，39 项纸条回归检查通过；合计 837 项。

新检查覆盖 44 种成品均无需材料领取，原保护物品和研发状态不变，5/10 份数量正确，不支持的 ID/数量拒绝，无主库存/满库存/缺失注册/批次中途失败安全取消、回调重入保护及真实 F9 绘制按钮调用。

事件检查覆盖四类顾客排队与去重、四种独立调查预设、正常状态不被预设修改、退款不虚构、九种纸条路由、投递失败、跨存档清理及真实按钮入口。生产编译最终日志 work/0959-build.txt；ModScanner Refused=False、Methods=892、Capabilities 为空（work/0959-scan.txt）。

构建路径：C:/Users/lenovo/Documents/Codex/2026-11-06/jie/outputs/DarkCuisineMerchant/DarkCuisineMerchant.dll

安装路径：F:/SteamLibrary/steamapps/common/Probably Stolen/Mods/DarkCuisineMerchant/DarkCuisineMerchant.dll

SHA256：EAC48C423A4DB226AC1AEC2F505F3772981FE463CF4B25AF2CFAA3F51A41575C

升级前稳定包：work/baseline-0.9.58-before-food-debug-20261115-151051/DarkCuisineMerchant。升级前实际安装包备份：work/installed-before-food-debug-20261115-152327/DarkCuisineMerchant。首次安装遇到 Windows 映射文件暂时占用，未强制替换或结束程序；最终安装验证见 INSTALL-0.9.59.txt。

未启动游戏，界面点击、真实格子放置及实档保存仍需玩家验收。测试物品会保留在当前存档，F9 刷取结果不等于已通过研发流程。
