using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// One save-backed authority for food cases. Legacy penalty keys are a UI/service
// projection, not a second decision engine. The debug ledger uses a separate key.
public static partial class DarkCuisineFoodCases {
 const string Mod="dark.cuisine.merchant",Key="food_cases_v1",DebugKey="food_cases_debug_v1";
 public const string Pending="待核查",Investigating="调查中",Remedy="整改中",Review="待复查",Settled="已和解",Punished="已处罚",Insufficient="证据不足结案",Completed="整改完成";
 public static int Generation {get;private set;}
 static int testEpoch;
 public static void Invalidate(){unchecked{Generation++;}singleSale=null;}
 [Serializable] public class Trade {public string id,item,buyer,name,caseId;public int uid,day,paid,units;public bool priceKnown,undercover,refunded,test;}
 [Serializable] public class Evidence {public string id,caseId,kind,source,tradeId,item,reason;public int day,points;public bool revoked,fact;}
 [Serializable] public class Case {public string id,kind,item,customer,tradeId,status=Pending,lastAction="";public int occurred,discovered,deadline=-1,start=-1,closed=-1,pausedUntil=-1,severity,repeats,settlementPaid,compensationPaid,debt,compensationAssigned,penaltyRound,handledRepeats,historyRepeats;public bool observationPending,observationDeferred,observationComplete;public bool remedy,refused,warning,legacy,test,searchPending,searchDeferred,searchComplete,refundReturned,appealGoodwillUsed,appealPayUsed,appealFoodUsed,appealReportUsed,compensationHalved;public List<string> trades=new List<string>(),customers=new List<string>(),violations=new List<string>(),sanctions=new List<string>();public List<Evidence> evidence=new List<Evidence>();}
 [Serializable] public class Ticket {public string buyer,caseId,item;public int day;public bool fulfilled;}
 [Serializable] public class Purchase {public string id,item;public int day,units,paid;}
 [Serializable] public class State {internal string snapshot="";public int version=1,sequence;public string active="",lastPenalty="",log="";public List<Trade> trades=new List<Trade>();public List<Case> cases=new List<Case>();public List<Ticket> tickets=new List<Ticket>();public List<Purchase> purchases=new List<Purchase>();}
 public sealed class SaleAttempt {public string id,item,buyer,name;public int uid,day,cash,units,observedPaid;public bool owned,test,paymentKnown;public SaleAttempt previous;}
 [ThreadStatic] static SaleAttempt singleSale;
 public static SaleAttempt BeginSingle(PlayerStore store,GameItem item){var a=Capture(store,item);if(a!=null){a.previous=singleSale;singleSale=a;}return a;}
 public static void EndSingle(SaleAttempt a){if(a!=null&&ReferenceEquals(singleSale,a))singleSale=a.previous;}
 public static void ObservePayment(StoreClient buyer,GameItem item,int paid,bool ran){var a=singleSale;if(ran&&a!=null&&buyer!=null&&item!=null&&a.uid==item.uniqueId&&a.buyer==buyer.identifier){a.observedPaid=Math.Max(0,paid);a.paymentKnown=true;}}
 static int Get(string key,int fallback=0){return ModHelper.GetModDataInt(Mod,"penalty_"+key,fallback);}
 static void Set(string key,int value){ModHelper.SetModDataInt(Mod,"penalty_"+key,value);}
 static string Text(string key,string fallback=""){return ModHelper.GetModData(Mod,"penalty_"+key,fallback);}
 static void Put(string key,string value){ModHelper.SetModData(Mod,"penalty_"+key,value??"");}
 public static int Today {get{return StoreStation.Instance==null?-1:StoreStation.Instance.dayCounter;}}
 static bool corrupted;
 public static State Read(bool test=false){
  string raw=ModHelper.GetModData(Mod,test?DebugKey:Key,"");if(string.IsNullOrEmpty(raw))return new State();
  try{var s=Newtonsoft.Json.JsonConvert.DeserializeObject<State>(raw);if(s==null||s.version!=1)throw new InvalidOperationException("unsupported case format");Normalize(s);s.snapshot=raw;return s;}
  catch(Exception e){if(!test)corrupted=true;Debug.LogWarning("[DarkCuisine] Case data retained, enforcement disabled: "+e.Message);return new State{log="案件存档读取异常：已保留原始数据，暂停新处罚。"};}
 }
 static void Normalize(State s){if(s.trades==null)s.trades=new List<Trade>();if(s.cases==null)s.cases=new List<Case>();if(s.tickets==null)s.tickets=new List<Ticket>();if(s.purchases==null)s.purchases=new List<Purchase>();foreach(var c in s.cases){if(c.trades==null)c.trades=new List<string>();if(c.customers==null)c.customers=new List<string>();if(c.violations==null)c.violations=new List<string>();if(c.sanctions==null)c.sanctions=new List<string>();if(c.evidence==null)c.evidence=new List<Evidence>();}}
 static void Save(State s,bool test=false){
  if(corrupted&&!test)return;
  string latest=ModHelper.GetModData(Mod,test?DebugKey:Key,"");
  if(!string.IsNullOrEmpty(latest)&&latest!=s.snapshot){
   // Native cash/removal callbacks may complete another real sale. Keep those
   // appended records instead of replacing them with an older case-operation view.
   var live=Read(test);if(corrupted&&!test)return;
   foreach(var t in live.trades){var own=s.trades.Find(x=>x.id==t.id);if(own==null)s.trades.Add(t);else own.refunded|=t.refunded;}
   foreach(var c in live.cases){var own=Find(s,c.id);if(own==null){s.cases.Add(c);continue;}foreach(string id in c.trades)if(!own.trades.Contains(id))own.trades.Add(id);foreach(string id in c.customers)if(!own.customers.Contains(id))own.customers.Add(id);foreach(string id in c.violations)if(!own.violations.Contains(id))own.violations.Add(id);own.repeats=Math.Max(own.repeats,own.violations.Count);foreach(var e in c.evidence){var existing=own.evidence.Find(x=>x.id==e.id);if(existing==null)own.evidence.Add(e);else existing.revoked|=e.revoked;}}
   foreach(var p in live.purchases)if(!s.purchases.Exists(x=>x.id==p.id))s.purchases.Add(p);foreach(var t in live.tickets){var own=s.tickets.Find(x=>x.buyer==t.buyer);if(own==null)s.tickets.Add(t);else own.fulfilled|=t.fulfilled;}s.sequence=Math.Max(s.sequence,live.sequence);
  }
  string raw=Newtonsoft.Json.JsonConvert.SerializeObject(s);ModHelper.SetModData(Mod,test?DebugKey:Key,raw);s.snapshot=raw;
 }
 static string Next(State s,string prefix,bool test){if(s.sequence==int.MaxValue)throw new InvalidOperationException("case sequence exhausted");return (test?"TEST-":"")+prefix+(++s.sequence);}
 static void Log(State s,string line,bool test=false){string message=(test?"[测试] ":"")+line;s.log=(s.log??"")+"\n第 "+Today+" 天："+message;if(s.log.Length>12000)s.log=s.log.Substring(s.log.Length-12000);if(!test)DarkCuisineHistory.Add(message);}
 public static Case Find(State s,string id){return s.cases.Find(c=>c.id==id);}
 public static Trade FindTrade(State s,string id){return s.trades.Find(t=>t.id==id);}
 public static bool Paused(Case c){return c!=null&&c.pausedUntil>Today;}
 public static bool Open(Case c){return c!=null&&c.closed<0;}
 static bool Related(string id){return DarkCuisineClassification.IsDark(id);}
 public static int Score(Case c){long n=0;if(c!=null)foreach(var e in c.evidence)if(!e.revoked)n+=Math.Max(0,e.points);return (int)Math.Min(100,n);}
 public static bool HasFact(Case c){return c!=null&&c.evidence.Exists(e=>!e.revoked&&e.fact);}
 public static int CaseValue(State s,Case c){long n=0;foreach(var id in c.trades){var t=FindTrade(s,id);if(t!=null&&t.caseId==c.id&&t.item==c.item&&t.priceKnown)n+=Math.Max(0,t.paid);}return (int)Math.Min(int.MaxValue,n);}
 public static int Fee(State s,Case c){return (int)Math.Min(60,Math.Max(10,(long)CaseValue(s,c)*10/100));}
 static Case Create(State s,string item,string customer,string trade,int day,bool test){
  var c=new Case{id=Next(s,"C",test),kind=DarkCuisineClassification.IsHappy(item)?"添加物投诉":"配料争议",item=item,customer=customer??"",tradeId=trade??"",occurred=day,discovered=Today,severity=DarkCuisineClassification.IsHappy(item)?2:item=="dc_food_boiled_burger"?0:1,test=test};
  var experimental=DarkCuisineExperiments.Find(item);if(experimental!=null)c.severity=experimental.severity;
  c.historyRepeats=s.cases.FindAll(x=>x.item==item&&x.penaltyRound>0&&x.status!=Insufficient).Count;s.cases.Add(c);Log(s,"新增食品案件 "+c.id+"：「"+DarkCuisineHistory.FoodName(item)+"」，仅记录待核查事实。",test);return c;
 }
 static bool Add(State s,Case c,string kind,string source,string tx,string item,bool fact=false,string reason=""){
  string id=kind+":"+source;if(c.evidence.Exists(e=>e.id==id))return false;
  int points=kind=="成交记录"?10:kind=="顾客投诉"?20:kind=="暗访购买"?25:kind=="现场查获"||kind=="整改违规"?30:0;
  c.evidence.Add(new Evidence{id=id,caseId=c.id,kind=kind,source=source,tradeId=tx??"",item=item??"",day=Today,points=points,fact=fact,reason=EvidenceStory(c,kind)+(string.IsNullOrEmpty(reason)?"":" "+reason)});Log(s,EvidenceStory(c,kind)+" 案件 "+c.id+" 新增"+kind+"（+"+points+"，当前 "+Score(c)+"）。",c.test);return true;
 }
 public static SaleAttempt Capture(PlayerStore store,GameItem item){
  if(store==null||item==null||!GeneralHelper.IsItemOwned(item)||!DarkCuisineCustomerFood.IsFinishedFood(item.identifier))return null;
  var buyer=store.currentClientInstance==null?null:store.currentClientInstance.GetClientBlueprint();if(buyer==null)return null;
  return new SaleAttempt{id=Guid.NewGuid().ToString("N"),item=item.identifier,uid=item.uniqueId,units=Math.Max(1,item.unitCount),buyer=buyer.identifier??"",name=buyer.displayName??"顾客",day=Today,cash=store.playerCash,owned=true,test=buyer.identifier!=null&&buyer.identifier.StartsWith("dc_test_visit_",StringComparison.Ordinal)};
 }
 public static bool Complete(PlayerStore store,GameItem item,SaleAttempt attempt,bool ran,int paid,bool known){
  if(!ran||attempt==null||!attempt.owned||store==null||item==null||GeneralHelper.IsItemOwned(item)||attempt.day!=Today)return false;
  return Record(attempt,paid,known);
 }
 public static bool Record(SaleAttempt a,int paid,bool known){
  if(a==null||a.day<0)return false;var s=Read(a.test);if(corrupted&&!a.test||s.trades.Exists(t=>t.id==a.id))return false;
  if(a.test&&a.buyer!=null&&a.buyer.StartsWith("dc_test_visit_",StringComparison.Ordinal)&&!s.tickets.Exists(t=>t.buyer==a.buyer&&!t.fulfilled))return false;
  var t=new Trade{id=a.id,item=a.item,uid=a.uid,buyer=a.buyer,name=a.name,day=a.day,paid=Math.Max(0,paid),priceKnown=known,units=a.units,test=a.test};s.trades.Add(t);
  if(Related(t.item)){
   var ticket=s.tickets.Find(x=>x.buyer==t.buyer&&!x.fulfilled&&x.item==t.item);Case c=ticket==null?null:Find(s,ticket.caseId);
   if(!Open(c))c=s.cases.Find(x=>Open(x)&&x.item==t.item&&(x.remedy&&t.day<x.deadline||x.searchPending||t.day-x.occurred<=2));
   if(c==null)c=Create(s,t.item,t.buyer,t.id,t.day,a.test);t.caseId=c.id;c.trades.Add(t.id);if(!c.customers.Contains(t.buyer))c.customers.Add(t.buyer);
   Add(s,c,"成交记录",t.id,t.id,t.item);
   if(ticket!=null){ticket.fulfilled=true;t.undercover=true;Add(s,c,"暗访购买",t.id,t.id,t.item);Log(s,"食品调查获得一笔抽样购买记录，案件 "+c.id+"。",a.test);}
   if(c.remedy&&t.day>=c.start&&t.day<c.deadline){c.violations.Add(t.id);c.repeats++;Add(s,c,"整改违规",t.id,t.id,t.item,true,"已生效的指定料理整改要求下发生新成交");Log(s,"案件 "+c.id+" 整改期间新增违规成交，收入正常到账，等待食品调查员复查。",a.test);}
  }
  Save(s,a.test);
  if(!a.test&&Related(t.item)){
   bool original=DarkCuisinePenalty.RecordRisk(t.item,t.units,t.paid,t.priceKnown);
   if(original){ModHelper.SetModData(Mod,"original_event_question_trade",t.id);Complaint(t.id,"original:"+t.id);}
   else if(t.priceKnown&&DarkCuisinePenalty.Risk>=5&&UnityEngine.Random.value<.35f){int head=Get("complaint_tail");Set("complaint_price_"+head,t.paid);Put("complaint_item_"+head,t.item);Put("complaint_trade_"+head,t.id);Set("complaint_tail",head+1);Complaint(t.id,"refund:"+head);}
  }
  return true;
 }
 public static void Complaint(string transaction,string source){var s=Read();var t=FindTrade(s,transaction);if(t==null||string.IsNullOrEmpty(t.caseId))return;var c=Find(s,t.caseId);if(c==null)return;Add(s,c,"顾客投诉",source,t.id,t.item,false,"有实际成交记录的顾客提出配料或添加物疑问，仍待核实");Save(s);}
 public static void Refund(string transaction){var s=Read();var t=FindTrade(s,transaction);if(t==null||t.refunded)return;t.refunded=true;Log(s,"案件 "+t.caseId+" 的成交 "+t.id+" 已退还实际金额；投诉证据保留。");Save(s);}
 public static void PurchaseRecorded(string item,int units,int paid){if(string.IsNullOrEmpty(item)||units<1)return;var s=Read();if(corrupted)return;s.purchases.Add(new Purchase{id=Next(s,"P",false),item=item,units=units,paid=Math.Max(0,paid),day=Today});Save(s);}
 public static void Loaded(){Invalidate();corrupted=false;var s=Read();if(corrupted)return;
  if(ModHelper.GetModDataInt(Mod,"food_cases_migrated",0)==0){
   if(Get("case_active")==1||Get("seizure_pending")==1||Get("debt")>0||Today<=Get("suspend_until",-1)){
    string item=Text(Get("case_active")==1?"case_item":Get("seizure_pending")==1?"seizure_item":"suspend_item");var c=Create(s,item,"legacy","",Today,false);c.legacy=true;c.kind="旧版待办";c.warning=true;c.debt=Math.Min(120,Math.Max(0,Get("debt")));c.searchPending=Get("seizure_pending")==1;c.searchDeferred=Get("seizure_deferred")==1;
    c.remedy=Get("case_active")==1||Today<=Get("suspend_until",-1);c.start=Get("case_start",Today);c.deadline=Get("case_active")==1?Get("case_deadline",Today):Get("suspend_until",Today);c.status=c.remedy?Remedy:Pending;s.active=c.id;
    Log(s,"0.9.56 待办已迁移：保留整改、欠款和检查单，不补造旧成交或证据；旧违规次数不作为新罚款依据。");
   }else Log(s,"案件格式初始化：已有风险、依赖、优惠、冷却、预约和来信原样保留，无历史证据补造。");
   Save(s);ModHelper.SetModDataInt(Mod,"food_cases_migrated",1);
  }
  foreach(var c in s.cases)if(c.remedy&&Today>=c.deadline)c.status=Review;Save(s);Project(s);
 }
 static void Project(State s){var c=Find(s,s.active);if(!Open(c)){s.active="";c=null;foreach(var x in s.cases)if(Open(x)&&(x.remedy||x.searchPending||x.debt>0)){c=x;s.active=x.id;break;}}
  Set("case_active",c!=null&&c.remedy?1:0);if(c!=null){Put("case_item",c.item);Set("case_start",c.start);Set("case_deadline",c.deadline);Set("case_accepted",c.remedy?1:0);Set("case_breaches",c.repeats);Set("case_value",CaseValue(s,c));}
  long debt=0;Case search=null;foreach(var x in s.cases){debt+=Math.Max(0,x.debt);if(x.searchPending&&search==null)search=x;}Set("debt",(int)Math.Min(120,debt));Set("seizure_pending",search==null?0:1);if(search!=null){Put("seizure_item",search.item);Set("seizure_deferred",search.searchDeferred?1:0);}Save(s);
 }
 static void Close(State s,Case c,string status){c.status=status;c.closed=Today;c.remedy=false;if(s.active==c.id)s.active="";Log(s,"案件 "+c.id+" "+status+"。",c.test);}
 public static bool Due(){var s=Read();if(corrupted)return false;return s.cases.Exists(c=>!Paused(c)&&(Open(c)&&c.observationPending||c.searchPending||c.debt>0||Open(c)&&c.remedy&&Today>=c.deadline));}
 public static bool HasCandidate(){var s=Read();return !corrupted&&s.cases.Exists(c=>Open(c)&&!Paused(c));}
 public static bool HasFormal(){var s=Read();return s.cases.Exists(c=>Open(c)&&(c.remedy||c.status==Investigating));}
 public static Case Current(State s){foreach(var x in s.cases)if((Open(x)&&!Paused(x))&&x.observationPending)return x;foreach(var x in s.cases)if(x.searchPending&&!Paused(x))return x;foreach(var x in s.cases)if((Open(x)&&!Paused(x))&&x.remedy&&Today>=x.deadline)return x;foreach(var x in s.cases)if(x.debt>0&&!Paused(x))return x;var c=Find(s,s.active);if(Open(c)&&!Paused(c))return c;foreach(var x in s.cases)if((Open(x)&&!Paused(x))&&x.remedy)return x;Case best=null;foreach(var x in s.cases)if((Open(x)&&!Paused(x))&&(best==null||Score(x)>Score(best)))best=x;return best;}
 public static void WildClosed(){var s=Read();var c=Current(s);if(c!=null){c.remedy=false;Close(s,c,Settled);c.lastAction="王尔德处理调查；未付赔偿及检查单保留。";}Save(s);Project(s);}
 public static string Summary(){var s=Read();var c=Current(s);int count=s.cases.FindAll(Open).Count;string text="食品风险："+DarkCuisinePenalty.Risk+"\n正在核查案件："+count;
  if(c!=null)text+="\n"+c.id+" · "+c.kind+" · "+c.status+"\n料理："+DarkCuisineHistory.FoodName(c.item)+"；证据 "+Score(c)+" / 100"+(c.remedy?"；整改剩余 "+Math.Max(0,c.deadline-Today)+" 天":"")+(c.searchPending?"\n待执行食材检查单":"");
  foreach(var paused in s.cases)if(Paused(paused)&&(Open(paused)||paused.searchPending||paused.debt>0))text+="\n"+paused.id+" · 调查暂缓至第 "+paused.pausedUntil+" 天";
  return text+"\n待付赔偿："+Get("debt")+" 信用点"+(string.IsNullOrEmpty(s.lastPenalty)?"":"\n最近处理："+s.lastPenalty)+(corrupted?"\n案件读取异常，已暂停处罚。":"");}
}


