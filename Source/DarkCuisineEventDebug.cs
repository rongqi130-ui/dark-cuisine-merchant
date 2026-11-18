using System;
using System.Collections.Generic;
using UnityEngine;

// F9-only launchers; never advance the world clock or broadcast generation/night hooks.
public static class DarkCuisineEventDebug {
 const string Mod="dark.cuisine.merchant";
 static int generation=-1,group;static readonly HashSet<StoreClient> visitors=new HashSet<StoreClient>();
 static readonly List<string> messages=new List<string>();
 public static readonly string[] NoteIds={"food_praise_note","food_concern_note","food_threat_note","dependency_threat_note","original_foodbank_thanks","original_foodbuyer_question","original_foodbuyer_happy_question","melon_door_note","melon_ripe_door_note"};
 static readonly string[] NoteNames={"老周感谢信","调查质问信","愤怒顾客警告信","依赖回头客留言","食物银行感谢信","食材质问信","添加物质问信","生瓜彩蛋纸条","熟瓜彩蛋纸条"};
 static void Session(){if(generation==DarkCuisineFoodCases.Generation)return;generation=DarkCuisineFoodCases.Generation;visitors.Clear();messages.Clear();}
 static void Log(string s){Session();messages.Add(s);while(messages.Count>8)messages.RemoveAt(0);}
 public static bool QueueVisitor(string role,out string message){
  Session();var store=PlayerStore.Instance;var manager=store==null?null:store.storeClientManager;
  if(StoreStation.Instance==null||manager==null||manager.clientStack==null){message="请先进入店铺存档。";return false;}
  string id=role=="chef"?"dc_neighbour_chef":role=="regular"?"dc_food_regular":role=="bank"?"foodBankBuyer":role=="spacer"?"spacerFood":null;
  if(id==null){message="未知的测试人物。";return false;}
  var active=store.currentClientInstance==null?null:store.currentClientInstance.GetClientBlueprint();
  if(active!=null&&active.identifier==id||manager.clientStack.Exists(x=>x!=null&&x.identifier==id)){message="当前或队列中已有该角色，未重复安排。";return false;}
  StoreClient c;
  if(role=="bank")c=StoreClientList.CreateFoodBankBuyer();else if(role=="spacer")c=StoreClientList.CreateSpacerClientFood();else{
   c=new StoreClient{identifier=id,displayName=role=="chef"?"邻街厨师 老周":"附近的食客",spriteName=SpriteDict.GetRandomChefSpriteName(),clientFaction=StoreClient.FACTION_LOWER,clientIntent=StoreClient.ClientIntent.BUY,dismissable=true,CanReturn=false,CanReturnAsBuyer=false};
   c.SetBudget(500);DarkCuisineCharacters.AcceptFood(c);c.AddBasicCheck();c.mainDialogue.SetText("CLIENT","今天有什么料理？给我看看吧。");c.AddBasicDialog();c.CompleteClientCreation(false);
  }
  if(c==null){message="该人物暂不可创建。";return false;}
  ModHelper.SetClientSource(c,Mod);c.displayName+="（F9测试）";manager.AddNextClient(c);
  if(!manager.clientStack.Contains(c)){message="人物未能加入队列。";return false;}
  visitors.Add(c);message="已加入来访队列："+c.displayName+"。关闭 F9 后按原流程接待；实际买卖和回访会影响当前存档。";return true;
 }
 public static bool DeliverNote(string id,out string message){
  Session();if(Array.IndexOf(NoteIds,id)<0){message="未知的测试纸条。";return false;}
  bool delivered=DarkCuisineCounterLetters.Deliver(id);message=delivered?"纸条已放到售货窗口台面；按原版阅读操作打开，可用收起按钮关闭。":"纸条未送达：请进入店铺、确认台面有空位，再点击重试。";return delivered;
 }
 public static int ClearQueued(){Session();var store=PlayerStore.Instance;var manager=store==null?null:store.storeClientManager;if(manager==null||manager.clientStack==null)return 0;int n=manager.clientStack.RemoveAll(x=>x!=null&&visitors.Contains(x));visitors.Clear();return n;}
 public static void Draw(){
  Session();GUILayout.Label("F9 事件测试：人物会进入真实来访队列，纸条放在真实售货窗口。真实交易、退款可能改动存档；调查预设仅使用独立测试案件。");
  var store=PlayerStore.Instance;var manager=store==null?null:store.storeClientManager;var active=store==null||store.currentClientInstance==null?null:store.currentClientInstance.GetClientBlueprint();
  GUILayout.Label("第 "+(StoreStation.Instance==null?"?":StoreStation.Instance.dayCounter.ToString())+" 天 | 当前："+(active==null?"无":active.displayName)+" | 排队："+(manager==null||manager.clientStack==null?0:manager.clientStack.Count));
  group=Math.Max(0,Math.Min(2,GUILayout.Toolbar(group,new[]{"人物来访","调查场景","窗口纸条"})));
  if(group==0){
   foreach(var role in new[]{"chef","regular","bank","spacer"}){string name=role=="chef"?"老周":role=="regular"?"附近食客":role=="bank"?"食物银行采购员":"星际食客";if(GUILayout.Button("安排来访："+name)){string msg;QueueVisitor(role,out msg);Log(msg);}}
   if(GUILayout.Button("安排已有退款投诉顾客")){if(manager==null||!DarkCuisinePenalty.HasComplaint)Log("没有可安排的真实退款投诉。先刷取料理并完成交易，产生投诉后再试；不会凭空补造退款记录。");else{DarkCuisinePenalty.ExpediteComplaint(manager,DarkCuisinePenalty.ComplaintHead);Log("已请求安排现有退款顾客；若该顾客已在当前或队列中，不再重复添加。");}}
   if(GUILayout.Button("清理本页加入的待来访人物"))Log("移除 "+ClearQueued()+" 位待来访测试人物；当前顾客和自然来访队列保留。");
  }
  if(group==1){
   DarkCuisineFoodCases.DrawTests();
  }
  if(group==2){GUILayout.Label("点击即投递对应纸条；台面满时不会虚报成功。重复点击会新增一张测试纸条，不发奖励、不重置正式剧情进度。");for(int i=0;i<NoteIds.Length;i++)if(GUILayout.Button("投递："+NoteNames[i])){string msg;DeliverNote(NoteIds[i],out msg);Log(msg);}GUILayout.Space(6);GUILayout.Label("模拟举报成功：排队一次商贩报复。下次夜间结算写场景文字，次日醒来投递对应纸条与报复道具，并安排商贩上门。");if(GUILayout.Button("模拟报复（纸条+道具+上门）")){DarkCuisineStoryEvents.QueueBetrayal();DarkCuisineBetrayalVisits.QueueNext();Log("已排队一次报复：夜间写场景文字，醒来投递纸条与报复道具，并安排对应商贩上门。");}}
  if(messages.Count>0){GUILayout.Space(8);GUILayout.Label("最近测试结果（本次会话，最多 8 条）");for(int i=messages.Count-1;i>=0;i--)GUILayout.Label(messages[i]);}
 }
}

public static partial class DarkCuisineFoodCases {
 public static string PrepareDebugScenario(string scenario){
  if(scenario!="weak"&&scenario!="ingredient"&&scenario!="happy"&&scenario!="review")return "未知测试场景。";
  var store=PlayerStore.Instance;var manager=store==null?null:store.storeClientManager;
  if(Today<0||manager==null||manager.clientStack==null)return "请先进入店铺存档。";
  var active=store.currentClientInstance==null?null:store.currentClientInstance.GetClientBlueprint();
  if(active!=null&&active.identifier=="dc_test_investigator"||manager.clientStack.Exists(x=>x!=null&&x.identifier=="dc_test_investigator"))return "已有测试食品调查员正在交涉或排队，请先完成；可在案件测试页重置测试案件。";
  var s=Read(true);var c=Create(s,scenario=="happy"?"dc_food_happy_drink":"dc_food_boiled_rat_burger","F9场景顾客","",Today,true);
  string token="TEST-SCENE-"+Guid.NewGuid().ToString("N");var trade=new Trade{id=token,item=c.item,buyer="F9场景顾客",caseId=c.id,day=Today,paid=50,priceKnown=true,units=1,test=true};s.trades.Add(trade);c.trades.Add(token);Add(s,c,"成交记录",token,token,c.item);
  if(scenario!="weak"){Add(s,c,"顾客投诉",token,token,c.item);Add(s,c,"现场查获",token+"-sample","",c.item,true,"F9独立场景模拟现场证据，不读取或删除正常库存");c.status=Investigating;}
  if(scenario=="review"){Order(s,c);c.deadline=Today;c.status=Review;}
  s.active=c.id;debugSelected=c.id;debugType=c.item;Save(s,true);
  return QueueTestInvestigator()?"测试场景已准备，食品调查员已安排为下一位："+c.kind+" / "+c.status+" / 证据 "+Score(c)+"。关闭 F9，完成当前顾客后接待；夜间需先返回营业。":"测试案件已准备，人物暂未排入队列，请在案件测试页重试。";
 }
}


