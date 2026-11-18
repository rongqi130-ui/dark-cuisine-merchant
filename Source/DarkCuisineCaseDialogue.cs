using System;
using System.Text;
using UnityEngine;

public static partial class DarkCuisineFoodCases {
 // The arrival menu is a two-choice decision tree; detailed facts live in Food Affairs.
 public static void Configure(StoreClient client,bool test=false){
  if(client==null||client.mainDialogue==null)return;
  client.displayName=test?"食品调查员（案件测试）":"食品调查员";
  client.clientIntent=StoreClient.ClientIntent.DIALOGUE;
  var root=client.mainDialogue;int generation=Generation,epoch=testEpoch;string id=null;bool started=false;
  Func<bool> valid=()=>generation==Generation&&(!test||epoch==testEpoch);
  Action<Dialogue> build=null,options=null,resolve=null;
  Action<Dialogue,string,string> action=(page,label,key)=>{
   var reply=DarkCuisineDialogue.Add(page,label,"",()=>{
    if(!valid())return "交涉已过期，请重新接待。";
    string outcome=Act(id,key,test);var current=Find(Read(test),id);
    int stop=outcome.IndexOf("。");string line=stop>=0?outcome.Substring(0,stop+1):outcome;if(line.Length>40)line="处理结果已记录，请查看食品事务。";return line+"\n"+Brief(current,test);
   },()=>valid());
   var next=new Dialogue();next.SetStartAction(()=>build(next));reply.nextDialogue=next;
  };
  Action<Dialogue> reset=page=>{page.choices.Clear();page.nextDialogue=null;};
  Action<Dialogue> finish=page=>DarkCuisineDialogue.Add(page,"结束交涉","",()=>"今天先到这里。处理记录留在食品事务里。",()=>valid());
  Action<Dialogue,int> strategies=null;
  strategies=(page,index)=>{reset(page);page.SetText("CLIENT","交涉方式只对本案生效。");
   if(index==0){var first=new Dialogue();first.SetStartAction(()=>strategies(first,1));DarkCuisineDialogue.Page(page,"求情 / 赠菜",first);var second=new Dialogue();second.SetStartAction(()=>strategies(second,2));DarkCuisineDialogue.Page(page,"加付和解金 / 举报",second);}
   else if(index==1){action(page,"求情：请求从轻处理","appeal-goodwill");action(page,"赠送快乐料理 3 份","appeal-food");}
   else{var c=Find(Read(test),id);action(page,"加付和解金 "+(c==null?0:Fee(Read(test),c)*3/2)+" 信用点","appeal-pay");action(page,"举报：尝试暂缓调查 3 天","appeal-report");}
  };
  resolve=page=>{reset(page);var c=Find(Read(test),id);page.SetText("CLIENT",Brief(c,test));
   if(c==null||!valid()){finish(page);return;}
   if(FormalReady(c,test)&&Open(c))action(page,"和解 " +Fee(Read(test),c)+" 信用点","settle");
   else finish(page);
   if(Open(c))action(page,"拒绝整改，按证据处理","refuse");else finish(page);
  };
  options=page=>{reset(page);page.SetText("CLIENT","有异议就提出来。证据和处理依据都在食品事务里。");
   var strategy=new Dialogue();strategy.SetStartAction(()=>strategies(strategy,0));DarkCuisineDialogue.Page(page,"申辩 / 交涉",strategy);
   var next=new Dialogue();next.SetStartAction(()=>resolve(next));DarkCuisineDialogue.Page(page,"和解 / 拒绝整改",next);
  };
  build=page=>{reset(page);var c=Find(Read(test),id);page.SetText("CLIENT",valid()?Brief(c,test):"交涉已过期，请重新接待。");
   if(c==null||!valid()||!Open(c)&&!c.searchPending&&c.debt<=0){finish(page);return;}
   if(Paused(c)){page.SetText("CLIENT","本案暂缓至第 "+c.pausedUntil+" 天，到期再核查。");finish(page);return;}
   if(c.observationPending){
    page.SetText("CLIENT","我来核对这道料理的相关物品。\n确认后开始检查，这次只记录现场情况。");
    action(page,"现在检查现场","observe");
    var objection=new Dialogue();objection.SetStartAction(()=>options(objection));DarkCuisineDialogue.Page(page,"申辩 / 其他处理",objection);return;
   }
   if(c.searchPending){page.SetText("CLIENT","本案检查单在这里。\n确认后按现场查获物处理。");action(page,"接受检查，按实物没收","search");
    var objection=new Dialogue();objection.SetStartAction(()=>options(objection));DarkCuisineDialogue.Page(page,"申辩 / 其他处理",objection);return;}
   if(c.debt>0){action(page,"支付赔偿 "+c.debt+" 信用点","pay-debt");finish(page);return;}
   if(c.remedy&&Today<c.deadline){finish(page);var other=new Dialogue();other.SetStartAction(()=>options(other));DarkCuisineDialogue.Page(page,"申辩 / 其他处理",other);return;}
   if(c.remedy)action(page,"到期复查","review");
   else if(FormalReady(c,test))action(page,"接受整改 3 天","remedy");
   else action(page,"核对现场（不没收）","observe");
   var more=new Dialogue();more.SetStartAction(()=>options(more));DarkCuisineDialogue.Page(page,"申辩 / 其他处理",more);
  };
  reset(root);root.SetStartAction(()=>{if(!started&&valid()){started=true;Arrive(test);var c=Current(Read(test));id=c==null?null:c.id;}build(root);});
 }

 public static string EvidenceStory(Case c,string kind){
  bool happy=c!=null&&c.kind=="添加物投诉";
  switch(kind){
   case "成交记录":return "一份料理卖出，买卖记录留了下来。";
   case "顾客投诉":return happy?"买过料理的顾客说：吃完总想再来，里面加了什么？":"买过料理的顾客说：这份配料，和你说的一样吗？";
   case "暗访购买":return "那位普通买家，其实在替调查员核对这份料理。";
   case "现场查获":return happy?"调查员核对现场物品，记录了与添加物线索相关的证物。":"调查员核对现场物品，记录了与涉事配方相关的证物。";
   case "整改违规":return "整改尚未到期，这道料理又完成了一笔交易。";
   default:return "这条线索仍需核实。";
  }
 }
 public static string EvidenceDetail(Case c,Evidence e){string story=EvidenceStory(c,e.kind);return string.IsNullOrEmpty(e.reason)?story:e.reason.Contains(story)?e.reason:story+" "+e.reason;}
 public static string EvidenceOpening(Case c){
  if(c==null)return "暂无待处理案件。";
  if(c.searchPending)return "检查单在这里，只核对本案相关物品。";
  if(c.debt>0)return "这笔赔偿还没付清。今天把金额核对一下。";
  foreach(string kind in new[]{"整改违规","现场查获","暗访购买","顾客投诉","成交记录"})
   if(c.evidence.Exists(e=>!e.revoked&&e.kind==kind)){
    if(kind=="顾客投诉")return c.kind=="添加物投诉"?"有顾客说吃完总惦记着这味道。我来核对添加物。":"有顾客说配料和招牌对不上。咱们核对一下。";
    if(kind=="暗访购买")return "上次那位买家是来取样的。这笔交易我们有记录。";
    if(kind=="现场查获")return "现场找到了与这道料理有关的物品，请说明用途。";
    if(kind=="整改违规")return "整改还没到期，这道菜又卖出去了。请核对这笔交易。";
    return "买卖有记录，但还不能说明食品有问题。先核实情况。";
   }
  return "线索还不够。今天只核实情况，不凭空认定问题。";
 }
 public static string Brief(Case c,bool test=false){
  if(c==null)return "暂无待处理案件。";
  string reason=EvidenceOpening(c);
  if(!Open(c))reason="这次核查结束了。处理结果可以在食品事务里查看。";else if(c.repeats>c.handledRepeats)reason="整改期间有了新成交。我们按记录复查。";
  string state=c.observationPending?"待现场核对":c.searchPending?"待检查":c.debt>0?"待赔偿":!Open(c)?c.status:c.remedy?"整改中":"待处理";
  return (test?"【测试】\n":"")+reason+"\n"+DarkCuisineHistory.FoodName(c.item)+" · "+state+"\n赔偿 "+c.debt+" | 和解 "+(Open(c)&&FormalReady(c,test)?Fee(Read(test),c).ToString():"—")+" 信用点"+(c.remedy?"\n整改剩余 "+Math.Max(0,c.deadline-Today)+" 天":"");
 }
 public static string Details(){
  var s=Read();var b=new StringBuilder();
  foreach(var c in s.cases){b.AppendLine(c.id+" · "+DarkCuisineHistory.FoodName(c.item)+" · "+c.status);
   b.AppendLine("证据 "+Score(c)+"/100 | 已付和解 "+c.settlementPaid+" | 已付赔偿 "+c.compensationPaid+" | 待付 "+c.debt);
   if(Paused(c))b.AppendLine("调查暂缓至第 "+c.pausedUntil+" 天，检查单与记录保留");
    if(c.observationPending)b.AppendLine("现场核对待办；等待玩家确认检查");
   if(c.remedy)b.AppendLine("整改截止：第 "+c.deadline+" 天；违规成交 "+c.repeats+" 次");
   foreach(var e in c.evidence)b.AppendLine((e.revoked?"[撤销] ":"[有效] ")+e.kind+" +"+e.points+" · 第 "+e.day+" 天 · "+EvidenceDetail(c,e));
   foreach(string tx in c.trades){var t=FindTrade(s,tx);if(t!=null)b.AppendLine("成交 "+t.id+" · 第 "+t.day+" 天 · "+t.name+" · 数量 "+t.units+" · 实付 "+(t.priceKnown?t.paid.ToString():"未知"));}
   foreach(var sanction in c.sanctions)b.AppendLine(sanction);
   if(!string.IsNullOrEmpty(c.lastAction))b.AppendLine(c.lastAction);
  }
  b.AppendLine("采购记录（采购来源不等于食品安全证明）");
  foreach(var p in s.purchases)b.AppendLine("第 "+p.day+" 天 · "+p.item+" ×"+p.units+" · "+p.paid+" 信用点");
  return b.ToString();
 }
 // Called only after the existing daily random inspection roll succeeds.
 public static bool NeedsDecisionVisit(){
  var s=Read();var c=Current(s);if(c==null||Paused(c))return false;
  if(Due()){
   if(c.remedy&&Today>=c.deadline&&!c.searchPending&&c.debt<=0&&c.repeats<=c.handledRepeats){Act(c.id,"review");return false;}
   return true;
  }
  if(Get("inspector_noticed")==0){Arrive();if(PlayerStore.Instance!=null)PlayerStore.Instance.AddNightLog("食品提醒：留意配料及添加物。扣款 0，整改 0 天；详情见食品事务。","9c3738");return false;}
  Validate(s,c);Save(s);
  if(FormalReady(c))return true;
  if(!c.warning){c.warning=true;Log(s,"料理线索待核实：本次仅提醒，无扣款、没收或整改。");Save(s);}
  return false;
 }
 static string debugSelected="",debugMessage="",debugType="dc_food_happy_drink";static bool debugEnabled;
 static int debugTab,debugKind,debugGeneration=-1;
 static readonly string[] EvidenceKinds={"成交记录","顾客投诉","暗访购买","现场查获","整改违规"};
 static readonly int[] EvidencePoints={10,20,25,30,30};
 public static string DebugEvidence(string caseId,string kind){
  var s=Read(true);var c=Find(s,caseId);if(c==null||!Open(c))return "请先选择一个未结案的测试案件。";
  if(Array.IndexOf(EvidenceKinds,kind)<0)return "未知证据类型，未修改。";
  if(kind=="整改违规"&&!c.remedy)return "请先开始测试整改，再模拟违规成交。";
  if(kind=="整改违规"){if(Today>=c.deadline)return "整改已到期，请新建整改场景后测试期间违规。";int before=c.repeats;string buyer="dc_test_visit_"+Guid.NewGuid().ToString("N");s.tickets.Add(new Ticket{buyer=buyer,caseId=c.id,item=c.item,day=Today});Save(s,true);Record(new SaleAttempt{id=Guid.NewGuid().ToString("N"),item=c.item,buyer=buyer,name="测试顾客",day=Today,units=1,test=true,owned=true},50,true);return "模拟成交完成，违规次数 "+before+" → "+Find(Read(true),caseId).repeats+"。";}
  Trade trade=null;
  if(kind=="顾客投诉"||kind=="暗访购买"){
   trade=s.trades.FindLast(t=>t.caseId==c.id&&t.item==c.item);
   if(trade==null)return "先添加一笔成交记录，再关联投诉或暗访。";
  }
  string token="TEST-T-"+Guid.NewGuid().ToString("N");
  if(kind=="成交记录"){trade=new Trade{id=token,item=c.item,buyer="测试顾客",caseId=c.id,day=Today,paid=50,priceKnown=true,units=1,test=true};s.trades.Add(trade);c.trades.Add(token);}
  if(kind=="暗访购买")trade.undercover=true;
  string source=trade==null?token:trade.id;
  bool added=Add(s,c,kind,source,trade==null?"":trade.id,c.item,kind=="现场查获","F9模拟证据，不删除真实物品");Save(s,true);
  return added?"【模拟剧情】"+EvidenceStory(c,kind)+"\n已添加 "+kind+"；当前证据 "+Score(c)+"/100。":"这笔成交已有该证据，未重复添加。";
 }
 public static void DrawTests(){
  if(debugGeneration!=Generation){debugGeneration=Generation;var saved=Current(Read(true));debugSelected=saved==null?"":saved.id;debugMessage="";debugTab=0;debugKind=0;}
  GUILayout.Label("调查操控 · 独立 TEST 账本");
  debugTab=Math.Max(0,Math.Min(3,GUILayout.Toolbar(debugTab,new[]{"快捷场景","案件与证据","流程推进","记录与清理"})));
  if(!string.IsNullOrEmpty(debugMessage))GUILayout.Label("操作结果："+debugMessage);
  var s=Read(true);var c=Find(s,debugSelected);
  if(c!=null)GUILayout.Label("选中 "+c.id+" · "+DarkCuisineHistory.FoodName(c.item)+"\n"+c.status+" | 证据 "+Score(c)+"/100 | 违规 "+c.repeats+" 次");
  if(debugTab==0){
   GUILayout.Label("选目标即可准备案件并安排下一位调查员，无需手动加证据。");
   foreach(string preset in new[]{"weak","ingredient","happy","review"}){string label=preset=="weak"?"提醒（证据 10）":preset=="ingredient"?"配料调查（证据 60）":preset=="happy"?"添加物调查（证据 60）":"整改到期复查（无违规）";if(GUILayout.Button("准备并接待："+label))debugMessage=PrepareDebugScenario(preset);}
   GUILayout.Label("关闭 F9，完成当前顾客后接待；夜间先返回营业。");return;
  }
  if(debugTab==1){
   GUILayout.Label("1 选择案件：点击切换，后续操作只作用于该测试案件。");
   foreach(var record in s.cases)if(GUILayout.Button(record.id+" · "+DarkCuisineHistory.FoodName(record.item)+" · "+record.status)){debugSelected=record.id;debugMessage="已选中 "+record.id;}
   debugEnabled=GUILayout.Toggle(debugEnabled,"新建空案件 / 自定义料理 ID");
   if(debugEnabled){int type=debugType=="dc_food_boiled_rat_burger"?0:1;type=GUILayout.Toolbar(type,new[]{"配料争议","添加物投诉"});debugType=type==0?"dc_food_boiled_rat_burger":"dc_food_happy_drink";debugType=GUILayout.TextField(debugType);
    if(GUILayout.Button("创建指定料理测试案件")){if(!DarkCuisineClassification.IsDark(debugType))debugMessage="请选择已注册的黑暗或快乐料理。";else{c=Create(s,debugType,"测试顾客","",Today,true);debugSelected=c.id;s.active=c.id;Save(s,true);debugMessage="已创建空案件，请先添加成交。";}}}
   if(c==null){GUILayout.Label("尚未选择案件，可在快捷场景直接准备。 ");return;}
   GUILayout.Space(8);GUILayout.Label("2 选择证据（此处只选择，不添加）");
   for(int i=0;i<EvidenceKinds.Length;i++)if(GUILayout.Button((debugKind==i?"● ":"○ ")+EvidenceKinds[i]+" +"+EvidencePoints[i]))debugKind=i;
   GUILayout.Label("剧情预览（未执行）："+EvidenceStory(c,EvidenceKinds[debugKind]));
   GUILayout.Label("待添加："+EvidenceKinds[debugKind]+" +"+EvidencePoints[debugKind]+"\n成交=模拟收入50；投诉/暗访关联最近成交；现场=模拟物证；违规须先整改。\n50 分可进入调查，70 分且有具体事实才可能处罚；分数上限100。");
   if(GUILayout.Button("确认添加选中证据"))debugMessage=DebugEvidence(c.id,EvidenceKinds[debugKind]);
   GUILayout.Label("3 当前证据");if(c.evidence.Count==0)GUILayout.Label("暂无证据。");
   foreach(var e in c.evidence)GUILayout.Label((e.revoked?"已撤销":"有效")+" · "+e.kind+" +"+e.points+" · 第"+e.day+"天\n"+EvidenceStory(c,e.kind));return;
  }
  if(debugTab==2){
   if(c==null){GUILayout.Label("请先到快捷场景准备，或在案件与证据选择案件。");return;}
   GUILayout.Label("按需要推进；操作前检查选中案件。调查员到店后，不点检查即可自行移动库存物品；关闭 F9 再拖动。确认时才读取实际位置。");
   if(GUILayout.Button("安排调查员（下一位）")){s.active=c.id;Save(s,true);debugMessage=QueueTestInvestigator()?"已安排下一位，关闭 F9 后接待。":"未安排，请先完成当前或排队的测试调查员。";}
   if(GUILayout.Button("开始三天测试整改")){Order(s,c);Save(s,true);debugMessage="测试整改已开始。";}
   if(GUILayout.Button("模拟整改期间成功销售"))debugMessage=DebugEvidence(c.id,"整改违规");
   if(GUILayout.Button("设置到期并安排复查")){if(!c.remedy)debugMessage="请先开始测试整改。";else{c.deadline=Today;c.status=Review;s.active=c.id;Save(s,true);debugMessage=QueueTestInvestigator()?"测试期限已到，下一位确认复查。":"期限已到；请先完成排队的测试调查员。";}}
    if(GUILayout.Button("测试证据不足结案"))debugMessage=Act(c.id,"close-weak",true);
   if(GUILayout.Button("准备没收剧情并安排调查员")){c.searchPending=true;c.searchDeferred=false;s.active=c.id;Save(s,true);debugMessage=QueueTestInvestigator()?"检查单已准备；接待时先自行操作库存，确认才检查。":"检查单已保留，请先完成排队调查员。";}
   GUILayout.Space(8);GUILayout.Label("高级：真实交易测试会改变物品和资金。");
   if(GUILayout.Button("安排真实购买的测试暗访顾客")){var store=PlayerStore.Instance;debugMessage=store!=null&&TryUndercover(store.storeClientManager,true,c.id)?"已排队，实际交易仍会扣物品并收入款项。":"未能安排暗访。";}return;
  }
  if(GUILayout.Button("只读查看正常案件、交易和完整证据"))debugMessage=Details();
  if(GUILayout.Button("查看迁移与异常记录"))debugMessage=Read().log;
  if(GUILayout.Button("重置测试案件（不删除正常案件）")){ModHelper.SetModData(Mod,DebugKey,"");unchecked{testEpoch++;}var store=PlayerStore.Instance;if(store!=null&&store.storeClientManager!=null)store.storeClientManager.clientStack.RemoveAll(x=>x!=null&&x.identifier!=null&&x.identifier.StartsWith("dc_test_",StringComparison.Ordinal));debugSelected="";debugMessage="测试账本及排队测试人物已清理。";}
 }
 static bool QueueTestInvestigator(){var store=PlayerStore.Instance;if(store==null||store.storeClientManager==null||store.storeClientManager.clientStack==null)return false;if(store.currentClientInstance!=null&&store.currentClientInstance.GetClientBlueprint()!=null&&store.currentClientInstance.GetClientBlueprint().identifier=="dc_test_investigator")return false;foreach(var queued in store.storeClientManager.clientStack)if(queued!=null&&queued.identifier=="dc_test_investigator")return false;var client=new StoreClient{identifier="dc_test_investigator",displayName="食品调查员（案件测试）",spriteName=SpriteDict.GetRandomScientistSpriteName(),dismissable=true,CanReturn=false,CanReturnAsBuyer=false};ModHelper.SetClientSource(client,Mod);Configure(client,true);client.CompleteClientCreation(false);store.storeClientManager.AddNextClient(client);return store.storeClientManager.clientStack.Contains(client);}
}










