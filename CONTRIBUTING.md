# 贡献指南

欢迎提出与 黑暗料理商 相关的改进建议、可复现的问题和文档修正。

## 开发准备

Windows；.NET SDK、Python 3；合法安装的原版游戏及 Probably Stolen_Data/Managed。

从仓库的默认分支创建工作分支，按 [README](README.md) 搭建开发环境。修改前先确认当前版本及相关功能。

## 测试

`python Tools/verify-repairs.py --managed "游戏安装目录/Probably Stolen_Data/Managed"`；编译后运行 `python Tools/check-build.py` 并在测试存档进行游戏内验收。

提交时说明测试命令、结果、使用的环境和仍待验证的事项。

## 提交变更

1. 对照已有 Issue，明确改动的范围。
2. 使用清晰的提交说明，遵循现有代码风格，覆盖必要的回归场景。
3. 提交 PR，附复现步骤、验证结果，以及界面改动的脱敏截图（如适用）。

不要上传原版游戏程序集、个人存档或授权不明的资源。F9 仅用于开发测试，操作测试存档。
