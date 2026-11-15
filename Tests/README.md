# 测试夹具

以 Tests 为运行目录。安装 .NET SDK；将环境变量 DARK_CUISINE_MANAGED 指向游戏 Probably Stolen_Data/Managed。运行 dotnet run --project cases-0957-tests/tests.csproj -p:GameManagedPath="游戏 Managed 绝对路径"，其他 .NET 夹具同理。food-reaction-flow-tests/run-framework.ps1 与 scoped-transaction-tests/run-framework.ps1 使用 Windows .NET Framework 和游戏 Harmony；传入环境变量后运行。

RecipesUnderTest.cs / SaleUnderTest.cs 是本版从正式源码提取的入口。夹具模拟部分 Unity 边界，不能替代实际游戏验收。需要更新测试入口时重新从 Source/DarkCuisineMerchant.cs 对应类型提取。编译生产 DLL 使用 Tools/build.ps1。

