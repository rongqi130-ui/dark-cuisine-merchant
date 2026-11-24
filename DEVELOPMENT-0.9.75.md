# 0.9.75 启动修复、研发成功率、工作台自由拖拽与失败品改名

基于 0.9.74（`dll_sha256 6f4607cb…`）之上的一轮修复与体验优化。构建产物与源码哈希记录于 `BUILD-INFO.json`。

## 本轮改动

1. **启动空引用修复（PlayerStore.HasInstance）**
   定位启动早期纸条投递 / 原版买家来信的 NullReferenceException：`ModHelper.ModDataStore` 通过 `PlayerStore.Instance?.ModData()` 触发懒加载单例构造，构造中 `GameGridInventory → TreeNodeRender.Instantiate` 访问尚未就绪的 UI。原 `StoreStation.Instance == null` 防护因该单例也懒加载（永不为 null）而失效。改用游戏自身的 `PlayerStore.HasInstance`（纯字段检查，不触发构造）作为就绪哨兵。修改 `DarkCuisineStoryEvents`、`DarkCuisineOriginalEvents`、`DarkCuisineMelonDoorNote` 三处投递入口。

2. **取消 70% 研发概率与三连败保底**
   有效配方（材料与工艺匹配既有定义）100% 研发成功；无效配方仍失败；F9 强制失败保留。成功判定从 `Random.value < successRate || streak >= 3` 简化为 `definition != null && force != Force.Failure`。`SuccessRate`/`GuaranteedAfterFailures` 常量与 `streak` 字段保留以兼容旧存档。移除实验室、玩法说明、F9 面板中的 70% 与保底描述。

3. **工作台三页面位置保持**
   「常规制作」「料理研发」「研发图鉴」虽创建不同窗口对象，但在玩家操作上属同一工作台。新增共享字段 `DarkCuisineKitchen.workbenchPosition`，页面切换时在关窗前保存 `anchoredPosition`、重建后恢复；真正首次打开（双击工作台）与真正关闭后重开恢复居中。`Open(item, bool preservePosition)` 区分首次打开与页内切换。

4. **工作台自由拖拽（取消位置钳制）**
   原有两层限制：游戏原生 `UIDragHandler.ClampToWindow`（拖拽中钳到 75% 可见）与 MOD `DarkCuisineUI.Constrain`（`Tick` 每 0.25s 把窗口钳回完全可见）。拆出 `ScaleToViewport`（仅尺寸缩放，保留），`FitWindow` 增加 `allowFreeDrag` 参数，工作台两页以 `allowFreeDrag:true` 跳过位置钳制；`DarkCuisineKitchenTone.Frame` 设置 `dragHandle.ignoreClamp = true` 关闭原生钳制。报告窗口与市场窗口仍保留原钳制行为。

5. **失败实验品 → 「不可名状的料理」**
   保留无效配方产物机制，仅调整外观与经济：名称「失败实验品」→「不可名状的料理」；基础价值 1 → 8；描述改为「实验室意外产物｜无法归入任何已知菜谱的神秘料理。虽然卖相古怪，但仍可作为普通食品出售。」；顾客反应改为「这东西到底是什么做的？算了，至少还能吃。」。物品 ID `dc_lab_failed_sample` 不变，不新增黑暗料理风险，不影响销售统计与旧存档。

## 验证

- laboratory-tests：449 断言通过（含有效配方必成、F9 强制失败、自由拖拽位置保持、失败品改名/价值 8）。
- cases-0957-tests、counter-letter-tests：全部通过（RC 0）。
- 启动实机日志：`Note delivery failed`、`Original buyer letters`、`Counter letter retry`、`NullReferenceException` 均为 0。
- 生产编译通过，产物 SHA-256 见 `BUILD-INFO.json`。

## 实机验收（2026-11-24，通过）

用户已亲自进入游戏完成 0.9.75 实机验收，反馈**通过**。验收覆盖以下改动：

1. **工作台自由拖拽**：窗口可自由拖动出屏幕边缘，不自动拉回、不强制限制坐标，首开居中、真正关闭重开居中。
2. **三页面位置保持**：「常规制作」「料理研发」「研发图鉴」之间切换严格保持玩家拖动后的窗口位置。
3. **有效配方 100% 研发成功**：有效配方首次研发即成功，不再有 70% 概率或三连败保底。
4. **无效配方产出「不可名状的料理」**：基础价值 8，名称 / 描述 / 顾客反应均为新文案。
5. **PlayerStore.HasInstance 启动异常修复**：启动日志中纸条投递 / 原版买家来信空引用异常不再出现。

**通过实机验收的 DLL 完整 SHA-256**：

```
e16002eb426c334c1219a0b2b6cf8af38edcb7c37e48062805890024b8a6d0ef
```

## 待验证事项（遗留，非阻塞）

- 旧存档中**已存在**的失败实验品可能仍保留原价值（unitValue=1）与旧名称，本轮未做存档迁移。新产出的失败品显示新名称与基础价值 8。

## GitHub 同步排查记录（2026-11-24，未推送）

排查目标仓库 `git@github.com:rongqi130-ui/dark-cuisine-merchant.git` 与本地源码的差异，结论为**本轮取消上传，GitHub 远端内容未被修改**。

1. **远端 GitHub main 当前为 0.9.74**，commit `3481e92`（「发布 0.9.74 测试构建：修复报复道具投递并同步源码与 DLL」）。
2. **本地最新版本为 0.9.75**，commit `9404fad`（「Release 0.9.75 stable source and DLL snapshot」）。
3. **本地与远端 Git 历史没有共同祖先**：远端 main 是从 `816185b Initial commit` 一路演进到 `3481e92` 的完整项目历史；本地是另起炉灶的新仓库，只有孤立的 `9404fad` 一个提交。
4. **源码文件数不同**：本地 Source 为 55 个 C# 文件，远端 main 为 51 个。
5. **本地多出的 4 个新增源码文件**（远端 main 未收录）：
   - `DarkCuisineBookDropdown.cs`
   - `DarkCuisineBurgerAssembly.cs`
   - `DarkCuisineCookingScene.cs`
   - `DarkCuisineKitchenBook.cs`
6. **根目录结构不同**：远端仓库根即项目内容（`Source/`、`BUILD-INFO.json`、`DarkCuisineMerchant.dll` 等位于根目录）；本地仓库根是 `jie/`，项目内容位于其子目录 `work/dark-cuisine-0974-restart/` 下。直接 push 会产生嵌套结构冲突。
7. **本轮未执行 push / force push**，仅做了只读排查（fetch 远端分支、比对 Source 差异）。GitHub 远端 main（0.9.74）与 master（0.9.73）分支均原封未动。排查中临时添加的 `origin` 远端引用已按用户要求移除，本地提交 `9404fad` 保持不变。
8. **后续推荐做法**：基于远端 main 在独立目录同步最新项目，逐文件核对本地与远端实际差异（本地 Source 相对远端约 5270 行差异，需厘清哪些是 0.9.75 本轮修复、哪些是更早但从未推送的迭代），确认无误后再以追加提交方式推送，避免覆盖或丢失远端历史。
