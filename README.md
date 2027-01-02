# 黑暗料理商

《深空当铺：可能是偷的》C# 料理经营模组，包含采购、工作台、隐藏配方、顾客反馈与食品调查。

![版本](https://img.shields.io/badge/版本-0.9.75-2E7D32) ![C%23](https://img.shields.io/badge/C%23-.NET-512BD4) ![Unity](https://img.shields.io/badge/Unity-游戏模组-222222)

作者 **rongqi130-ui** · 当前主分支版本 **0.9.75**，构建记录与用户实机验收见 [0.9.75 开发记录](DEVELOPMENT-0.9.75.md)。

## 游戏玩法

- **经营与采购**：管理食材、库存及制作工作台，支持批量制作并保护收藏、锁定及非自有物品。
- **研发与图鉴**：使用两种食材和一种工艺研发十道隐藏料理。有效配方必成，无效配方产出「不可名状的料理」。
- **顾客反馈**：特定料理带来独立依赖和回头客机制，交易遵守原版预算与议价规则。
- **事件与食品调查**：调查员处理经营事件，商贩举报、来访、报复道具和相关新料理构成后续玩法。
- **存档兼容**：旧存档首次接入会补发工作台和首份食材包，已领取部分通过存档标记识别。

## 安装与更新

1. 退出游戏并备份存档。前往 [仓库](https://github.com/rongqi130-ui/dark-cuisine-merchant) 下载当前源码快照，解压。
2. 将其中的 `manifest.xml`、`DarkCuisineMerchant.dll` 和完整 `Textures/` 放入游戏的 `Mods/DarkCuisineMerchant/` 目录。
3. 启动游戏并启用模组。进入测试存档确认工作台可用。

Tests、Tools 与 Validation 为开发资源。Steam 创意工坊的更新需要单独发布。

## 0.9.75 更新

- 修复纸条和原版买家来信在 UI 尚未就绪时的启动异常。
- 有效配方成功率调整为 100%，无效配方仍会失败。
- 常规制作、料理研发与研发图鉴三页保持工作台位置，支持自由拖拽。
- 新产出的无效配方料理改名，基础价值为 8。历史存档已有的失败产物可能保留旧名称与价值。

## 技术与验证

项目使用 C#、.NET 与 Unity 游戏程序集，通过工作台、库存事务、研发、销售反馈和事件模块组织玩法。模块及入口见 [项目索引](PROJECT_INDEX.md)。

## 构建与验证

需要 .NET SDK、Python 3，以及本机游戏 `Probably Stolen_Data/Managed` 依赖；仓库不分发游戏 DLL。

```powershell
python Tools/verify-repairs.py --managed "游戏安装目录/Probably Stolen_Data/Managed"
python Tools/check-build.py --write  # 仅在编译与验证通过后记录
python Tools/check-build.py          # 上传前检查源码、版本和 DLL 是否一致
```

自动化使用部分游戏边界替身，不能代替游戏内验收。请在测试存档中验证原版旧存档补发、满库存投递、举报与商贩来访、存档重载以及人物显示。

F9 为开发测试工具，默认关闭，需同时开启本模组的原版开发者模式与 F9 设置。部分测试会修改存档。

更早的开发过程保留在 `DEVELOPMENT-*.md`，历史文档不代表当前版本的实测结果。


构建记录：[BUILD-INFO.json](BUILD-INFO.json)。2026-11-24 的版本记录报告实验室 449 项断言通过，并记载了本轮五项功能的用户实机验收。详见 [版本验收记录](DEVELOPMENT-0.9.75.md)。

## 历史变更

[CHANGELOG.md](CHANGELOG.md) 汇总 0.9.74 与 0.9.75 版本；完整历史见 [DEVELOPMENT-HISTORY.md](DEVELOPMENT-HISTORY.md)。

## 反馈与协作

- [贡献指南](CONTRIBUTING.md)
- [问题反馈与使用支持](SUPPORT.md)
- [安全问题报告](SECURITY.md)

许可条款请向项目维护者确认。
