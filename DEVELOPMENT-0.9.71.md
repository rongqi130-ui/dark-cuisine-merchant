# 0.9.71 F9 与原版模组开发者模式联动

2026-11-16。0.9.70 的自定义 EnableDeveloperTools 与原版模组管理“开发者模式”独立，用户指出无论原版开关如何都能勾选。现修正为双开关：本模组实际已启用、其 TrustRecord.developerMode 为 true，且 EnableDeveloperTools 为 true 时 F9 才能使用。读取原版公开字段，不写入信任记录，不调用 SetDeveloperMode，不修改扫描及原版管理权限。

新增 DarkCuisineDeveloperConfigGate.cs，只处理 dark.cuisine.merchant 的原版配置窗口和 EnableDeveloperTools 控件。原版开发者模式关闭时禁用复选框、呈现未选中，并给出前置条件。后台每帧检查真实状态，旧版保存 true 也不能绕过；关闭任一开关收起面板，重开不自动弹出。其他模组配置不改动。原版开发者模式只对本地模组开放，工坊版测试应使用单独本地副本并避免同 ID 重复启用。

DarkCuisineDeveloperTools.cs 增加本模组模式读取和双开关判断。DarkCuisineMerchant.cs 只增加配置窗口同步，保留原 F9 内容与正常玩法。

35 项开关和控件隔离断言通过，5 项实际 DLL 调用集成检查通过，生产编译通过。扫描 Refused=False、Methods=901、Capabilities 为空。隔离测试使用游戏边界替身，不代表原版信任配置或 UI 已全部实测；后续实机情况另记。基线 932 项断言未在本轮重复执行。

源码包备份：work/baseline-0970-before-native-dev-gate。旧测试安装包保留。截图与宣传材料任务继续，避免把旧版界面当作当前版本。
