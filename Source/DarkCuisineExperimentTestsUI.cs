using System;
using System.Text;
using UnityEngine;

public static partial class DarkCuisineExperiments {
 static int selectedTest;static string testMessage="",lastTestRequest,testMain,testAux,testMethod;static bool developerEnabled;
 public static void DrawTests(){
  GUILayout.Label("实验室开发测试：强制结果会实际扣料、产出并保存到当前存档，全部标注 F9。请在测试存档使用。");developerEnabled=GUILayout.Toggle(developerEnabled,"启用实验室开发操作");if(!developerEnabled)return;
  for(int i=0;i<Definitions.Length;i++){int index=i;if(GUILayout.Button((selectedTest==index?"● ":"")+Definitions[i].name))selectedTest=index;}
  var d=Definitions[Math.Max(0,Math.Min(selectedTest,Definitions.Length-1))];
  if(GUILayout.Button("查看全部实验定义")){var b=new StringBuilder();foreach(var x in Definitions)b.AppendLine(x.id+" | "+x.mainItem+" + "+x.auxItem+" | "+x.method+" | "+x.item+" | "+x.recipe+" | 成功率 "+x.successRate+" | "+x.kind+" | 风险 "+x.risk+" | 依赖 "+x.dependency);testMessage=b.ToString();}
  if(GUILayout.Button("获取所选配方合法材料一组")){int given=0;foreach(string need in d.needs){string failure;if(!DarkCuisineKitchen.TryProduce(Physical(need),new string[0],1,out failure)){testMessage="已获取 "+given+" 件；"+failure;break;}given++;testMessage="F9 已获取本组材料 "+given+" 件。";}Diagnostic(testMessage);}
  if(GUILayout.Button("强制本次研发成功（真实扣料与产出）"))DeveloperRun(d,Force.Success);
  if(GUILayout.Button("强制本次研发失败（真实扣料与产出）"))DeveloperRun(d,Force.Failure);
  if(GUILayout.Button("测试无效组合：肉排 + 酱料 + 浸泡")){testMain="patty";testAux="sauce";testMethod="soak";lastTestRequest=NewRequest();testMessage=Run(testMain,testAux,testMethod,lastTestRequest,true,Force.None,Generation).message;}
  if(GUILayout.Button("仅解锁所选隐藏配方（不发成品）")){DeveloperUnlock(d.id);DarkCuisineKitchen.ResearchChanged();testMessage="F9 已解锁："+d.name+"；未发放物品。";}
  if(GUILayout.Button("重置所选研发记录（保留已有物品与请求序号）")){DeveloperReset(d.id);DarkCuisineKitchen.ResearchChanged();testMessage="F9 已重置："+d.id+"；不删除已存在的成品。";}
  if(GUILayout.Button("重复上次请求，检测是否重复发放"))testMessage=lastTestRequest==null?"尚未运行测试实验。":Run(testMain,testAux,testMethod,lastTestRequest,true,Force.None,Generation).message;
  if(GUILayout.Button("查看当前存档解锁、计数及扣料产物日志")){var s=Read();var b=new StringBuilder();if(s==null)b.AppendLine("研发数据读取失败，原文保留。");else{b.AppendLine("存档研发标识："+s.epoch+"；已提交实验序号："+s.sequence);foreach(var e in s.entries)b.AppendLine(e.id+" | 解锁 "+e.unlocked+" | 成功 "+e.successes+" | 失败 "+e.failures+" | 连败 "+e.streak);foreach(string line in s.diagnostics)b.AppendLine(line);}testMessage=b.ToString();}
  if(!string.IsNullOrEmpty(testMessage))GUILayout.Label(testMessage);
 }
 static void DeveloperRun(Definition d,Force force){testMain=Array.Find(Mains,x=>x.item==d.mainItem).key;testAux=Array.Find(Auxiliaries,x=>x.item==d.auxItem).key;testMethod=d.method;lastTestRequest=NewRequest();testMessage=Run(testMain,testAux,testMethod,lastTestRequest,true,force,Generation).message;DarkCuisineKitchen.ResearchChanged();}
}
