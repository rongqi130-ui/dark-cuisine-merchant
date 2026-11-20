# 0.9.74 道具投递、构建产物与仓库整理

基于 GitHub main 85966408212b6b705382e185facdf5b7f847b3fe（包含旧存档补发源码）。稳定备份位于工作区 work/baseline-0973-before-upload-fix-*。

报复道具投递复用 DarkCuisineTransaction，失败回退并清理本次生成物。成功提交与日志写入分离，日志异常仍返回投递成功，防止待发标记导致重复发放。保留求情、赠菜、加付和解金和举报，不新增假证据剧情。

案件夹具移除对已删除 examine/explain 操作的旧语义断言，改验无效命令不能修改真实证据或返款；库存事务夹具新增库存满十次重试、日志故障、放入后回调异常与成功重试测试。

仓库 README 与 manifest 作者统一为 rongqi130-ui；.mailmap 仅映射已知旧身份 syj <@email>，不重写历史。Tools/check-build.py 与 BUILD-INFO.json 用于发布前校验源码、版本号及 DLL。GitHub 更新和 Steam 上传是两个独立步骤。

本轮生产编译通过，案件隔离断言 392 项通过，真实事务与送菜/报复道具边界夹具通过。图形、库存场景与部分回调以替身测试；本轮未进入游戏，未自动更新 Steam。
