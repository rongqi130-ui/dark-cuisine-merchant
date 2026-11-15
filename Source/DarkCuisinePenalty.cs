using System;
using UnityEngine;

// Separate from the vanilla crime/evidence system; state is saved with the mod.
public static class DarkCuisinePenalty {
 const string ModId="dark.cuisine.merchant";
 static CustomUIElement status, serviceStatus,caseDetails;
 static int chosenService;
 static int visitGeneration;
 static void InvalidateVisits(){unchecked{visitGeneration++;}}
 static void Loaded(){InvalidateVisits();NormalizeDebt();DarkCuisineFoodCases.Loaded();}
 static void InvalidateNewGame(string scenario){Loaded();}
 const int DebtLimit=120;
 public const string FineRules="和解金按涉事销售额的 10% 计算，10 至 60 信用点；违规赔偿按 20% 计算，20 至 120 信用点，待付赔偿总额最多 120。资金不足可暂缓赔偿；顾客退款仍按实际成交金额。";
 static int Charge(int value,int percent,int minimum,int maximum){return (int)Math.Min(maximum,Math.Max(minimum,(long)Math.Max(0,value)*percent/100));}
 static void NormalizeDebt(){if(Get("debt")>DebtLimit){Set("debt",DebtLimit);DarkCuisineHistory.Add("旧版食品赔偿按新上限调整，待付共 120 信用点。");}}
 public const string VisitRules="从首次售出黑暗或快乐料理当天起，前三天不发起新调查。第四天起，至少 3 天有售卖、累计成交 6 次且风险达到 10，才按每天 15% / 30% / 45%（风险 10 / 18 / 30 起）抽取调查员。首次抽查通过经营日志提醒，不安排上门；提醒至少两天后又有新交易，才可能正式调查。已有复查、赔偿和检查单照常处理。";
 public static bool ShouldQueueInspector(int day){
  if(InvestigationDue())return true;
  if(!DarkCuisineFoodCases.BusinessReady(day)||!DarkCuisineFoodCases.HasCandidate()||Get("case_active")==1)return false;
  if(Get("inspector_noticed")==1&&(day<Get("inspector_notice_day")+2||Get("sale_serial")<=Get("inspector_notice_sale")||Get("sale_serial")<=Get("last_case_sale")))return false;
  if(Get("inspector_roll_day",-1)!=day){Set("inspector_roll_day",day);float chance=Risk>=30?.45f:Risk>=18?.30f:.15f;Set("inspector_roll_pass",UnityEngine.Random.value<chance?1:0);}
  return Get("inspector_roll_pass")==1;
 }
 sealed class ViewAction {public CustomUIElement element;public Func<string> label;public Func<bool> visible;}
 sealed class ViewGroup {public CustomUIElement element;public Func<bool> visible;}
 static readonly System.Collections.Generic.List<ViewAction> viewActions=new System.Collections.Generic.List<ViewAction>();
 static readonly System.Collections.Generic.List<ViewGroup> viewGroups=new System.Collections.Generic.List<ViewGroup>();
 static string lastView;
 static void Group(CustomUIBuilder ui,string name,Func<bool> visible){ui.BeginPanel(-1,-1,TextAnchor.UpperLeft,8,5,null);viewGroups.Add(new ViewGroup{element=ui.Last,visible=visible});ui.AddHeader(name,null);}
 static void ActionButton(CustomUIBuilder ui,Func<string> label,Func<bool> visible,Action action){ui.AddButton(label(),action,null);if(ui.Last!=null){DarkCuisineMarketStyle.Paint(ui.Last.button);if(ui.Last.text!=null)ui.Last.text.enableWordWrapping=true;ui.Last.SetPreferredSize(-1,48);}viewActions.Add(new ViewAction{element=ui.Last,label=label,visible=visible});}
 static int RefundPrice(){return Get("complaint_price_"+Get("complaint_head"));}
 static int SettlePrice(){return Charge(Get("case_value"),10,10,60);}
 public static bool HasComplaint {get{return RefundPending();}}
 public static int ComplaintHead {get{return Get("complaint_head");}}
 public static void ExpediteComplaint(StoreClientManager manager,int head){if(head==ComplaintHead&&HasComplaint)QueueComplaintCore(manager,true);}
 static bool RefundPending(){return Get("complaint_head")<Get("complaint_tail");}
 public static void RefreshView(){if(status==null||!status.IsAlive)return;string current=Summary();if(current==lastView)return;lastView=current;DarkCuisineUI.Wrap(status,current,850);foreach(var group in viewGroups)if(group.element!=null&&group.element.IsAlive)group.element.SetVisible(group.visible());foreach(var item in viewActions)if(item.element!=null&&item.element.IsAlive){item.element.SetText(item.label());item.element.SetVisible(item.visible());}}

 static int Get(string k,int d=0){return ModHelper.GetModDataInt(ModId,"penalty_"+k,d);}
 static void Set(string k,int v){ModHelper.SetModDataInt(ModId,"penalty_"+k,v);}
 static string Text(string k,string d=""){return ModHelper.GetModData(ModId,"penalty_"+k,d);}
 static void TextSet(string k,string v){ModHelper.SetModData(ModId,"penalty_"+k,v??"");}
 static int Day(){return StoreStation.Instance==null?-1:StoreStation.Instance.dayCounter;}
 public static int Risk {get{return Math.Max(0,Get("risk"));}}
 public static void ApplyStoryRefund(){Set("risk",Math.Max(0,Risk-1));}
 public static int RiskPerUnit(string id){return DarkCuisineClassification.IsDark(id)?Level(id):0;}
 static int Level(string id){var experimental=DarkCuisineExperiments.Find(id);if(experimental!=null)return experimental.risk;if(id=="dc_food_happy_drink"||id=="dc_food_happy_pudding"||id=="dc_food_happy_jelly"||id=="dc_food_soaked_pudding")return 3;if(id=="dc_food_boiled_burger")return 1;return 2;}
 static string Name(string id){if(id=="dark_cuisine_rat_soup")return "特制肉汤";foreach(var r in DarkCuisineRecipes.recipes)if("dc_food_"+r.id==id)return r.name;return "黑暗料理";}
 public static void Register(){ModHook.OnHandlingNightlyServicesLate+=Night;ModHook.OnGenerateCustomerLate+=QueueComplaint;ModHook.OnGameLoadedNormal+=Loaded;ModHook.OnNewGameStarted+=InvalidateNewGame;}
 public static void Unregister(){ModHook.OnHandlingNightlyServicesLate-=Night;ModHook.OnGenerateCustomerLate-=QueueComplaint;ModHook.OnGameLoadedNormal-=Loaded;ModHook.OnNewGameStarted-=InvalidateNewGame;InvalidateVisits();DarkCuisineFoodCases.Invalidate();status=null;serviceStatus=null;}
 public static void Sold(string id,int count,int paid){Sold(id,count,paid,true);}
 public static void Sold(string id,int count,int paid,bool priceKnown){RecordRisk(id,count,paid,priceKnown);}
 public static bool RecordRisk(string id,int count,int paid,bool priceKnown){
  if(!DarkCuisineClassification.IsDark(id)||Day()<0)return false;
  int day=Day(), q=Math.Max(1,count), extra=(Get("warned_"+id)==1||Get("case_active")==1&&Text("case_item")==id)?1:0;
  if(Get("business_first_day",-1)<0)Set("business_first_day",day);
  if(Get("business_sale_day",-1)!=day){Set("business_sale_day",day);Set("business_sale_days",Math.Min(1000000,Get("business_sale_days")+1));}
  Set("sale_serial",Math.Min(1000000,Get("sale_serial")+1));
  Set("risk",(int)Math.Min(1000000L,(long)Risk+(long)(Level(id)+extra)*q));Set("sale_day",day);TextSet("last_item",id);Set("sold_value_"+id,(int)Math.Min(1000000L,(long)Get("sold_value_"+id)+Math.Max(0,paid)));
  bool eventComplaint=DarkCuisineOriginalEvents.CaptureQuestionPrice(id,paid,priceKnown);
  if(Risk>=5&&Get("warning",0)==0){Set("warning",1);Set("warning_day",day);Set("warned_"+id,1);if(PlayerStore.Instance!=null)PlayerStore.Instance.AddNightLog(DarkCuisineClassification.IsHappy(id)?"有顾客反映吃过快乐料理后总想回购，请留意添加物相关投诉。":"有顾客质疑黑暗料理的肉和配料，请留意食材来源相关投诉。","9c3738");}
  return eventComplaint;
 }
 public static bool MaySevere(int day){return day>2&&day>=Get("severe_until",0);}
 public static void SevereOccurred(int day){Set("severe_until",day+5);}
 public static bool ReviewActive(){return Day()<=Get("review_until",-1);}
 // Compatibility helper: food orders never override native sell eligibility.
 public static bool IsSuspended(GameItem item){return false;}
 public static bool InspectorAllowed(){return Day()>=Get("inspector_delay",0);}
 public static string InspectorVisit(){return DarkCuisineFoodCases.Arrive();}
 public static void SaveLastPrice(int paid){Set("last_price",Math.Max(0,paid));}
 static void Night(){try{
  int day=Day();var store=PlayerStore.Instance;int last=Get("night",-1);if(day<0||store==null||last>=day)return;
  int saleDay=Get("sale_day",-1);long quietDays=last<0?(saleDay==day?0L:1L):saleDay>last?Math.Max(0L,(long)day-saleDay):Math.Max(0L,(long)day-last);
  if(quietDays>0)Set("risk",(int)Math.Max(0L,(long)Risk-2L*quietDays));
  if(Get("debt")>0&&Get("debt_warned",0)==0){store.AddNightLog("食品赔偿尚未支付，等待食品调查员到店交涉。","9c3738");Set("debt_warned",1);}
  Set("night",day);
 }catch(Exception e){Debug.LogWarning("DarkCuisine penalty: "+e);}}
 public static bool InvestigationDue(){return DarkCuisineFoodCases.Due();}
 public static void ConfigureInvestigator(StoreClient client){DarkCuisineFoodCases.Configure(client);}
 static void QueueComplaint(StoreClientManager manager){QueueComplaintCore(manager,false);}
 static void QueueComplaintCore(StoreClientManager manager,bool priority){try{
  int day=Day(),head=Get("complaint_head");if(manager==null||manager.clientStack==null||day<0||!RefundPending()||!priority&&Get("complaint_visit_day",-1)==day)return;
  foreach(var pending in manager.clientStack)if(pending!=null&&pending.identifier!=null&&pending.identifier.StartsWith("dc_complaint_",StringComparison.Ordinal)){if(priority&&pending.identifier=="dc_complaint_"+head){manager.clientStack.Remove(pending);manager.clientStack.Insert(0,pending);}return;}
  var store=PlayerStore.Instance;var active=store!=null&&store.currentClientInstance!=null?store.currentClientInstance.GetClientBlueprint():null;
  if(active!=null&&active.identifier!=null&&active.identifier.StartsWith("dc_complaint_",StringComparison.Ordinal))return;
  int price=Math.Max(0,Get("complaint_price_"+head));string item=Text("complaint_item_"+head);
  var c=new StoreClient();ModHelper.SetClientSource(c,ModId);c.identifier="dc_complaint_"+head;c.displayName="上门投诉的顾客";c.spriteName=SpriteDict.GetRandomChefSpriteName();c.clientFaction=StoreClient.FACTION_LOWER;c.clientIntent=StoreClient.ClientIntent.DIALOGUE;c.dismissable=true;c.CanReturn=false;c.CanReturnAsBuyer=false;
  c.mainDialogue.SetText(c.displayName,DarkCuisineClassification.IsHappy(item)?"买了你的「"+Name(item)+"」后，我总想再来买，晚上也睡不好。里面到底加了什么？我付了 "+price+" 信用点，要你给个说法。":"你卖的「"+Name(item)+"」肉味不对，配料也不像你说的那样。我付了 "+price+" 信用点，你怎么处理？");
  DarkCuisineDialogue.Add(c.mainDialogue,"退款 "+price+" 信用点（风险 -1）","支付该笔实际成交金额",()=>ResolveComplaint(head,true),()=>Get("complaint_head")==head&&PlayerStore.Instance!=null&&PlayerStore.Instance.playerCash>=price);
  DarkCuisineDialogue.Add(c.mainDialogue,"拒绝退款（风险不变）","不扣款，不增加风险",()=>ResolveComplaint(head,false),()=>Get("complaint_head")==head);
  c.AddBasicDialog();c.CompleteClientCreation(false);manager.AddClient(c);if(manager.clientStack.Contains(c)){Set("complaint_visit_day",day);if(priority){manager.clientStack.Remove(c);manager.clientStack.Insert(0,c);}else DarkCuisineCharacters.RandomizePosition(manager,c);}
 }catch(Exception e){Debug.LogWarning("[DarkCuisine] Complaint visit: "+e);}}
 static string ResolveComplaint(int head,bool refund){
  if(Get("complaint_head")!=head||!RefundPending())return "该笔投诉已处理，未重复扣款。";
  int price=Math.Max(0,Get("complaint_price_"+head));if(refund&&!Pay(price))return "资金不足，这笔退款尚未处理。";
  if(refund){Set("risk",Math.Max(0,Risk-1));DarkCuisineFoodCases.Refund(Text("complaint_trade_"+head));}Set("complaint_head",head+1);DarkCuisineHistory.Add((refund?"已退款 "+price+" 信用点":"拒绝退款，风险不变")+"，涉及「"+Name(Text("complaint_item_"+head))+"」。");
  return refund?"已收到退款 "+price+" 信用点。这笔投诉结束，食品风险 -1。":"你拒绝了退款，我记下了。这笔交涉结束，食品风险不变。";
 }
 static void Report(string msg){if(caseDetails!=null&&caseDetails.IsAlive)DarkCuisineUI.Wrap(caseDetails,DarkCuisineFoodCases.Details(),850);lastView=null;RefreshView();if(status!=null&&status.IsAlive)DarkCuisineUI.Wrap(status,msg+"\n"+Summary(),850);if(serviceStatus!=null&&serviceStatus.IsAlive)DarkCuisineUI.Wrap(serviceStatus,msg+"\n"+Summary(),850);}
 public static string Summary(){return DarkCuisineFoodCases.Summary()+"\n待处理退款："+(RefundPending()?Name(Text("complaint_item_"+Get("complaint_head")))+"，"+RefundPrice()+" 信用点；共 "+(Get("complaint_tail")-Get("complaint_head"))+" 笔":"无");}
 static bool Pay(int amount){var store=PlayerStore.Instance;if(store==null||store.playerCash<amount){Report("信用点不足，未扣款。");return false;}store.ModCash(-amount,false);return true;}
 public static void Build(CustomUIBuilder ui){
  viewActions.Clear();viewGroups.Clear();lastView=null;ui.AddHeader("食品事务 · 调查记录",null);ui.AddLabel(Summary(),null);status=ui.Last;DarkCuisineUI.Wrap(status,Summary(),850);
  string hint="本页查看证据、采购记录并提交申辩。退款由投诉顾客到店交涉；整改、和解、复查、赔偿与食材没收由食品调查员当面处理。\n"+VisitRules+"\n拒绝退款不增加风险；退款降低 1 点风险。停售仅涉及指定料理，交易不拦截；成功成交会加入对应案件，复查时按证据处理。\n"+FineRules+"\n"+DarkCuisineConfiscation.Rules;
  ui.AddLabel(hint,null);DarkCuisineUI.Wrap(ui.Last,hint,850);
  ui.AddHeader("案件证据与处罚依据",null);ui.AddLabel(DarkCuisineFoodCases.Details(),null);caseDetails=ui.Last;DarkCuisineUI.Wrap(ui.Last,DarkCuisineFoodCases.Details(),850);
  var selected=DarkCuisineFoodCases.Current(DarkCuisineFoodCases.Read());if(selected!=null){string caseId=selected.id;int generation=DarkCuisineFoodCases.Generation;foreach(string key in new[]{"explain","provenance","examine"}){string action=key;string label=key=="explain"?"核对配方":key=="provenance"?"核对采购凭证":"提交申辩并复核证据";ui.AddButton(label,()=>{if(generation!=DarkCuisineFoodCases.Generation)return;Report(DarkCuisineFoodCases.Act(caseId,action));},null);}}RefreshView();
 }
 public static bool CanUseWildFoodService(int choice){
  int day=Day();
  if(day<0||day<Get("service_next",0))return false;
  if(choice==1)return Risk>0;
  if(choice==2)return Risk>=10&&!DarkCuisineFoodCases.HasFormal();
  if(choice==3)return Risk>0||DarkCuisineFoodCases.HasFormal();
  return false;
 }
 // Payment is performed once by the native Wild network before this callback.
 public static void ApplyWildFoodService(int choice){
  if(!CanUseWildFoodService(choice))return;
  if(choice==1)Set("risk",Math.Max(0,Risk-3));
  if(choice==2)Set("inspector_delay",Math.Max(Get("inspector_delay",0),Day()+2));
  if(choice==3){Set("risk",Math.Max(0,Risk-5));DarkCuisineFoodCases.WildClosed();}
  Set("service_next",Day()+3);
  DarkCuisineHistory.Add(choice==1?"王尔德处理了食品投诉。":choice==2?"王尔德清理了食品调查线索。":"王尔德处理了食品调查。");
 }
 public static void BuildServices(CustomUIBuilder ui){
  ui.AddHeader("王尔德·食品调查服务",null);ui.AddLabel("食品类服务直接开放，无需前置解锁；信用点计费，三项共享三天冷却。请先选服务，再确认。\n"+Summary(),null);serviceStatus=ui.Last;if(serviceStatus!=null)serviceStatus.SetPreferredSize(-1f,140f);
  ui.AddButton("选择压下投诉：100 信用点，风险 -3",()=>SelectService(1),null);
  ui.AddButton("选择清理调查线索：150 信用点，延缓调查 2 天",()=>SelectService(2),null);
  ui.AddButton("选择处理调查：250 信用点，风险 -5 并结束当前调查",()=>SelectService(3),null);
  ui.AddButton("确认使用选中的服务",()=>UseService(),null);

 }
 static void SelectService(int choice){chosenService=choice;Report("已选择服务，请检查价格和效果后点击确认。");}
 static void UseService(){
  int day=Day();
  if(day<0){Report("当前尚未开始营业。");return;}
  if(chosenService<1||chosenService>3){Report("请先选择服务。");return;}
  if(day<Get("service_next",0)){Report("王尔德的食品服务冷却中。");return;}
  int price=chosenService==1?100:chosenService==2?150:250;
  if(!CanUseWildFoodService(chosenService)){Report("当前没有可处理的问题，或服务仍在冷却。");return;}
  if(!Pay(price))return;
  ApplyWildFoodService(chosenService);chosenService=0;Report("王尔德已处理本次食品事务；既有赔偿和检查单保留。");
 }

}



