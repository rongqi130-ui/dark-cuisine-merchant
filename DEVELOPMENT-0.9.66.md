# 0.9.66 食品调查员台词与点击阅读

基线 0.9.65，2026-11-15。

润色配料投诉、添加物投诉、暗访、现场证物、整改违规、检查单、赔偿、证据不足和结束交涉台词。保持短句、最多两个选项及金额/天数摘要，细节继续在食品事务查看。

读取当前游戏程序集确认：OnAdvancePressed 在打字期间调用 SkipTypewriters，原版 OnCurrentTextDisplayed 在自动对话开启时可能安排极短的自动下一句。新增 DarkCuisineInvestigatorReading.cs 在文字完整后的回调中，仅对 dc_food_investigator 和 dc_test_investigator 且非选项页取消该自动跳转，保留原版打字补全与点击推进。首击补全文字，下一击进入下一段；末段等待点击结束。选项页保留原版显示和选择流程，不能通过点击代选。无需修改全局自动对话设置。

原生动作调度和 Dialogue 图保持原状，未重新执行业务选择、扣款或处罚。其他顾客的自动播放、料理反馈与买瓜流程沿用原来的规则。

修改 Source/DarkCuisineCaseDialogue.cs、新增 Source/DarkCuisineInvestigatorReading.cs、manifest.xml 及使用说明。新增真实 Harmony 补丁夹具 InvestigatorReadingTests.cs：正式/测试调查员首击补全、第二击前进、旧自动计时无效、末段等待、选择页保留原调度和普通顾客自动流程。

完整结果见 work/0966-validation.txt，生产编译见 work/0966-build.txt。隔离夹具使用模拟气泡状态配合真实 Harmony，未在游戏中实点；真实打字机视觉与鼠标输入仍需玩家确认。

基线恢复备份：work/baseline-0965-before-investigator-reading。

最终验证：实验室 438、案件 354、服务 49、采购 13、真实 Harmony 对话 67、事务 9，共 930 项自动化与隔离断言通过。生产编译与安全扫描通过（Refused=False、Methods=884、Capabilities 为空）。
