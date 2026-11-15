# 黑暗料理商 0.9.58 黑暗料理实验室开发与验收报告

日期：2026-11-15。实际基线为 0.9.57，新版本为 0.9.58。开始前核对工作区清单、已安装清单和 DLL，两者均为 0.9.57，并不是请求背景中提到的已安装 0.9.58；旧 DLL SHA256 为 FC8C6DC6C14E031F2BBDBD59A40A48859F9422F215A7E1E5162AA5E23225B4FB。0.9.57 的案件与证据引擎已实际存在，本次接入它，没有再建调查系统。

## 交付主链与依赖核对

现有工作台双击入口是 DarkCuisineKitchenOpenPatch → DarkCuisineKitchen.Open。原 Catalog 含 33 张基础卡片/36 个制作输出，原 DarkCuisineRecipes 含 30 道成品配方，其余六个输出由工作台原数据提供；三对二次做法共用卡片。本次保留这些基础数据。

新增主链：工作台“料理研发” → 稳定材料键/原有 Matches 匹配 → 共用 PlanMaterials 与 DarkCuisineTransaction → 判定成败 → 成品入原库存/提交本存档研发元数据 → 解锁正式量产条目 → 原 CraftOnce、动画与 1/5/10/最多 → 原版 FOOD 交易 → 原反馈、依赖、风险与案件 → 游戏存档。

- 材料读取沿用原工作台 Materials：主库存、自有容器；收藏、锁定、非自有物品和旧台暂存均跳过。鼠肉通过 DarkCuisineRat 的独立 ID 及旧带鼠肉标签的兼容规则识别，不按显示名字判断。
- 常规制作与研发统一用抽取后的 TryProduce；不是新增一套扣料器。预生成产物、检查真实物品 ID/未入库状态、重新核对材料保护、保留原材料对象与格形、释放本次耗尽的格子、插入全部输出、观察实际扣量、提交研发元数据，再提交物品交易。异常只撤销本次自身变更，保留原第三方冲突提示。成功后才播放原动画，动画结束或关闭不会再发物品。
- 所有新物品在原 OnModItemDirectoryInit 注册；十个定义及正式 recipe ID 在启动时预先建立，原菜谱数组不变。Catalog 根据当前存档已解锁列表追加正式条目，避免破坏原 33 卡/36 输出和原加工做法。旧/失效 UI 即使还持有隐藏条目也不能绕过解锁检查。
- 正常、黑暗和快乐分类通过独立配置对接 FOOD、顾客识别、基础价值、自动反馈、经营历史及销售统计。仍由原游戏处理预算、议价、接受与所有权转移，不固定成交价。
- 两道快乐料理以明确的 dependency 配置进入原 0～6 级 GuestDependency。原四种快乐料理、身份回访、两天缓冲、逐日下降、高依赖报价和断供后果代码保持，未新增第二套依赖。
- 食品风险和 0.9.57 案件按新料理配置读取。案件现场/采购凭据可识别对应实验料理的材料。研发本身不调用销售、投诉、案件或食品风险接口；只有既有真实成交与事实事件能形成案件依据。
- 日期使用原 StoreStation.dayCounter，保存使用原 ModHelper 存档 API 和 Unity JsonUtility。F9 新页复用同一 Run / TryProduce，不另写实验发货路径。

## 十道正式料理

所有产物均有唯一 ID、FOOD 类型、名称、独立说明、食品初始化与基础价值；研发和量产使用完全相同的 ID。以下表为开发验收信息，玩家未发现的图鉴不会显示完整组合。

| 稳定实验 ID | 料理 | 材料键 | 工艺 | 产物 ID | 价值 | 基础风险 | 依赖 |
|---|---|---|---|---|---:|---:|---|
| grey_fungus_soup | 灰菌肉汤 | rat + mushroom + bottled_water | 水煮 | dc_lab_food_grey_fungus_soup | 55 | 2 | 无 |
| cheese_rat_steak | 芝士鼠排 | rat + processed_cheese | 烘烤 | dc_lab_food_cheese_rat_steak | 68 | 2 | 无 |
| caramel_steak | 焦糖肉排 | patty + sugar | 烘烤 | dc_lab_food_caramel_steak | 85 | 0 | 无 |
| charred_sauce_rice | 焦酱烤饭 | rice + sauce | 烘烤 | dc_lab_food_charred_sauce_rice | 20 | 1 | 无 |
| mycelium_noodles | 菌丝面 | noodle + mushroom + bottled_water | 水煮 | dc_lab_food_mycelium_noodles | 39 | 1 | 无 |
| mushroom_milk_jelly | 蘑菇奶冻 | processed_milk + mushroom | 浸泡 | dc_lab_food_mushroom_milk_jelly | 45 | 1 | 无 |
| happy_research_juice | 快乐实验果饮 | processed_juice + concentrate | 浸泡 | dc_lab_food_happy_research_juice | 64 | 3 | 有 |
| mushroom_soaked_bun | 蘑菇泡胚 | bun + mushroom + bottled_water | 水煮 | dc_lab_food_mushroom_soaked_bun | 39 | 1 | 无 |
| stretchy_vegetable_pie | 拉丝蔬菜饼 | vegetable + processed_cheese | 烘烤 | dc_lab_food_stretchy_vegetable_pie | 52 | 0 | 无 |
| happy_rat_steak | 快乐鼠肉排 | rat + concentrate | 烘烤 | dc_lab_food_happy_rat_steak | 69 | 3 | 有 |

每道正式 recipe ID 为 lab_recipe_ 加上表中稳定实验 ID。失败产物为 dc_lab_failed_sample，FOOD、基础价值 1，不具依赖，未定义组合也只产生该失败品。材料沿用真实采购：鼠肉 dc_ing_rat_morsel（旧鼠肉兼容），肉排 dc_ing_patty，米饭 dc_ing_rice，面条 dc_ing_noodle，牛奶 processed_milk，果汁 processed_juice，汉堡胚 dc_ing_bun，蔬菜 dc_ing_vegetable；辅助为 dc_ing_mushroom、processed_cheese、dc_ing_sauce、dc_ing_sugar、dc_ing_concentrate。

候选设计调整：三道水煮隐藏料理各增加一满瓶净水（bottled_water），与当前烹饪用水规则一致；其他未定义的水煮组合也明示同样投入。肉排采用项目现有“上等肉排”，没有虚构另一项普通肉排物品。初版复用已经存在且会适配大小的食品图像，只有载入且可用时才选用模组图；否则保留有效原版食品图像和形状，避免缺图。没有另画十张独立新图片。

现有供货商采购单价已核对：鼠肉碎块 18、满瓶净水 6、牛奶 18、果汁 16、奶酪 24；模组材料使用原 supplies 价格。上表十道料理单份原价成本依次为 34 / 42 / 53 / 12 / 24 / 28 / 36 / 24 / 32 / 38，成品基础价值约为材料成本的 1.60～1.82 倍（未计供货优惠）。价值以现有采购成本、加工增值和类型溢价设定，范围 20～85；这只是物品基础价值，非保证利润或固定成交额。真实交易平衡仍需在游戏中观察。

## 成败、保存与防重放

有效定义成功率统一 70%，同配方连败 3 次后下一次正常实验必成。各条目独立，普通失败耗料并出失败样品；技术失败回退材料，不增加普通失败/连败/解锁计数。未知条目与无效组合都先确认成本；无效组合不会随机变成另一道料理。重复研发仍只产一份，量产没有成功率惩罚，研发无产量收益优势。

私有键 laboratory_v1、schema 1。保存稳定实验/正式物品 ID、存档研发 epoch、提交序号、已解锁/发现日期、成功数/失败数/连续失败、尝试组合、最近结果、日汇总和诊断。缺字段的旧存档初始化空研发记录；不重置案件、库存、依赖、风险、服务或纸条。损坏/未知 schema 保留原文并停止研发，不静默覆盖。

每次请求包含本存档 epoch 与递增序号；提交过的序号即使结果已从近期历史移除也不能重发。换档事件递增会话 generation 并关闭页面；旧 UI、请求、异步展示回调不能作用到新档。重置单条研发不重置提交序号，也不删除已产出的物品。读取状态及读档不生成产物。

近期历史最多 32 条、日记录 60 个、诊断 16 条；组合键只在有限 8×5×3 空间内累加。每日汇总实验/成功/失败、新发现、无法稳定融合次数和 F9 强制次数，不向经营报告每次追加重复失败。图鉴未发现时隐藏成品名称与完整材料，失败后给线索；发现后显示日期、材料、工艺、计数、简介与特殊效果。

## 文件清单

新增生产源码：
- Source/DarkCuisineExperiments.cs
- Source/DarkCuisineExperimentState.cs
- Source/DarkCuisineKitchenProduction.cs
- Source/DarkCuisineLaboratoryUI.cs
- Source/DarkCuisineExperimentTestsUI.cs

修改生产源码：
- Source/DarkCuisineMerchant.cs
- Source/DarkCuisineKitchen.cs
- Source/DarkCuisineClassification.cs
- Source/DarkCuisineCustomerFood.cs
- Source/DarkCuisineGuestDependency.cs
- Source/DarkCuisineFoodReactions.cs
- Source/DarkCuisineHistory.cs
- Source/DarkCuisinePricing.cs
- Source/DarkCuisinePenalty.cs
- Source/DarkCuisineFoodCases.cs
- Source/DarkCuisineCaseInvestigation.cs
- Source/DarkCuisineStoryEvents.cs

同时更新 manifest.xml、COOKING-GUIDE.md、DEVELOPMENT.md；新增本报告及 INSTALL-0.9.58.txt。构建工具仍为 work/build-dark-cuisine.ps1，新增可重复验证入口 work/run-laboratory-tests.ps1。测试位于 work/laboratory-tests、work/cases-0957-tests、work/food-reaction-flow-tests，原服务和事务测试仅补实验室边界模拟。

## 实际验证与范围

执行 work/run-laboratory-tests.ps1；其中从当前主源码重新提取菜谱类和销售观察器，其他业务源码直接链接。全部通过：

| 测试 | 断言 | 范围 |
|---|---:|---|
| 实验室源码隔离 | 307 | 十个注册/显示回退、精确组合、有效成功/失败/无效确认、3 连败保底、锁定/收藏/所有权/容器、耗尽格利用、生成/放置/扣量/保存异常回退、批量第二件失败整单回退、同档/换档、防重放、32 条裁剪后重放、图鉴隐藏、日报聚合、解锁量产、真实 CraftOnce 与最多、原 36 输出、防快速重入、F9真实操作 |
| 案件销售及依赖隔离 | 194 | 原 127 项案件回归 + 十道实验料理真实成交确认/分类/风险/案件严重度、两道新依赖及原四道规则、回头客记忆与 6 级上限 |
| .NET Framework 真 Harmony 对话 | 56 | 原 36 项彩蛋/对白流程 + 十道新料理专属成交反馈和分类，接回原交易对白 |
| 王尔德服务回归 | 49 | 原注册、六服务、收费/冷却、预约退款及隔离，实验室仅为此套提供边界模拟 |
| 采购回归 | 13 | 原采购提交、堆叠、界面异常及图标映射 |
| .NET Framework 真 Harmony 事务 | 9 | 原数量/堆叠补丁、仅回退本事务写入及外部干预冲突 |

共 628 项断言。隔离测试模拟库存几何和引擎存档；真实 Harmony 测试使用游戏 0Harmony.dll，在模拟引擎对象上运行补丁。均不是在实际 Unity 游戏或真实存档里运行。

使用本机 .NET SDK 10.0.402 Roslyn，引用实际游戏 Managed 内程序集编译生产 DLL 通过。游戏 ModScanner 扫描：Refused=False，Methods=870，Capabilities 为空，无需添加额外反射/文件权限。

构建 DLL：C:/Users/lenovo/Documents/Codex/2026-11-06/jie/outputs/DarkCuisineMerchant/DarkCuisineMerchant.dll

安装目标：F:/SteamLibrary/steamapps/common/Probably Stolen/Mods/DarkCuisineMerchant/DarkCuisineMerchant.dll

新 DLL SHA256 和最终安装逐文件核对见 INSTALL-0.9.58.txt。基线可恢复包：work/baseline-0.9.57-before-lab-20261115-020901/DarkCuisineMerchant。安装前另外备份已安装包；不复制其他 MOD，不修改存档，不强制覆盖被游戏占用的程序集。

## 玩家游戏内验收步骤

1. 备份测试存档，启用 0.9.58；确认旧库存、依赖、风险、案件、王尔德服务和窗口纸条保留，新档工作台免费发放仍可用。
2. 双击原工作台，查看三入口；检查原菜谱与做法。进“料理研发”，备齐主/辅材料；水煮多一满瓶净水。核对收藏/锁定及箱子里的数量。
3. 选鼠肉+蘑菇+水煮。未知名称应隐藏，第一次点击只确认；再次确认才耗一组。观察动画、样品/成品及提示，快速重复点击不重复扣发。
4. 普通研发有随机失败；要验证保底，可在测试存档 F9 选择该条领取足量材料，强制失败三次，再回正式界面研发（正常第四次必成）。F9操作会留下强制标记。
5. 首次成功后，从“前往常规量产”进入实验料理，分别做 1/5/10/最多；核对成本、数量、同一物品可一起存放/出售。再查看研发图鉴日期/计数。
6. 用未定义组合（例如肉排+酱料+浸泡）试确认与失败样品；无确认不扣料，不能产另一道料理。满库存时观察材料耗尽后释放格子的实际几何放置；格形放不下时材料应退回。
7. 出售普通、黑暗、快乐实验料理，观察正常预算/议价、专属反馈和日结报告；两道快乐料理卖给符合原规则的可回访消费顾客，后续仍按其原身份/所求料理出现。不是每个原版 NPC 都符合依赖资格。
8. 保存退出重载、换另一个存档再切回，确认解锁/连败各自独立，读档不增物；日结报告同日只有一份研发汇总。
9. 验证不同分辨率的文字、滚动、窗口关闭、自动对白时长和其他功能模组组合。未做实机游戏测试，以上显示与真实存档交互仍待玩家验收。

## 首版限制

只实现规定的有限组合，未定义组合不是无限随机合成。复用图片可能外观相似，但名称、描述与稳定 ID 可区分。仅使用工作台原有可取料范围，不读取世界上的任意箱子。进度动画复用原烹饪效果，非新的场景演出。第三方模组若在交易回调销毁对象、占据原位、篡改原始写入或永久阻止存档写入，原事务会报告无法安全回退的冲突，需要日志排查，不能承诺任意外部干预均可恢复。尚未加入未来的催化剂、经验、成就、事故或隐藏结局。
