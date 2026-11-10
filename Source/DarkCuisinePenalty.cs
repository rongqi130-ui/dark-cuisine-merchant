using System;
using UnityEngine;

// Separate from the vanilla crime/evidence system; state is saved with the mod.
public static class DarkCuisinePenalty {
 const string ModId="dark.cuisine.merchant";
 static CustomUIElement status, serviceStatus;
 static int chosenService;
 static int Get(string k,int d=0){return ModHelper.GetModDataInt(ModId,"penalty_"+k,d);}
 static void Set(string k,int v){ModHelper.SetModDataInt(ModId,"penalty_"+k,v);}
 static string Text(string k,string d=""){return ModHelper.GetModData(ModId,"penalty_"+k,d);}
 static void TextSet(string k,string v){ModHelper.SetModData(ModId,"penalty_"+k,v??"");}
 static int Day(){return StoreStation.Instance==null?-1:StoreStation.Instance.dayCounter;}
 public static int Risk {get{return Math.Max(0,Get("risk"));}}
 public static void ApplyStoryRefund(){Set("risk",Math.Max(0,Risk-1));}
 public static int RiskPerUnit(string id){return DarkCuisineClassification.IsDark(id)?Level(id):0;}
 static int Level(string id){if(id=="dc_food_happy_drink"||id=="dc_food_happy_pudding"||id=="dc_food_happy_jelly"||id=="dc_food_soaked_pudding")return 3;if(id=="dc_food_boiled_burger")return 1;return 2;}
 static string Name(string id){if(id=="dark_cuisine_rat_soup")return "特制肉汤";foreach(var r in DarkCuisineRecipes.recipes)if("dc_food_"+r.id==id)return r.name;return "黑暗料理";}
 public static void Register(){ModHook.OnHandlingNightlyServicesLate+=Night;}
 public static void Unregister(){ModHook.OnHandlingNightlyServicesLate-=Night;status=null;serviceStatus=null;}
 public static void Sold(string id,int count,int paid){Sold(id,count,paid,true);}
 public static void Sold(string id,int count,int paid,bool priceKnown){
  if(!DarkCuisineClassification.IsDark(id)||Day()<0)return;
  int day=Day(), q=Math.Max(1,count), extra=(Get("warned_"+id)==1||Get("case_active")==1&&Text("case_item")==id)?1:0;
  Set("risk",(int)Math.Min(1000000L,(long)Risk+(long)(Level(id)+extra)*q));Set("sale_day",day);TextSet("last_item",id);Set("sold_value_"+id,(int)Math.Min(1000000L,(long)Get("sold_value_"+id)+Math.Max(0,paid)));
  if(Get("case_active")==1&&Text("case_item")==id){Set("case_breaches",Get("case_breaches")+q);Set("case_value",(int)Math.Min(1000000L,(long)Get("case_value")+Math.Max(0,paid)));}
  bool eventComplaint=DarkCuisineOriginalEvents.CaptureQuestionPrice(id,paid,priceKnown);
  if(Risk>=5&&Get("warning",0)==0){Set("warning",1);Set("warning_day",day);Set("warned_"+id,1);if(PlayerStore.Instance!=null)PlayerStore.Instance.AddNightLog("有顾客对黑暗料理提出疑问，请留意食品经营记录。","9c3738");}
  else if(!eventComplaint&&priceKnown&&Risk>=5&&UnityEngine.Random.value<0.35f){Set("warned_"+id,1);int tail=Get("complaint_tail");Set("complaint_price_"+tail,Math.Max(0,paid));TextSet("complaint_item_"+tail,id);Set("complaint_tail",tail+1);}
 }
 public static bool MaySevere(int day){return day>2&&day>=Get("severe_until",0);}
 public static void SevereOccurred(int day){Set("severe_until",day+5);}
 public static bool ReviewActive(){return Day()<=Get("review_until",-1);}
 public static bool IsSuspended(GameItem item){if(item==null||!DarkCuisineClassification.IsDark(item.identifier)||Day()>Get("suspend_until",-1)||item.identifier!=Text("suspend_item"))return false;var store=PlayerStore.Instance;if(store==null||store.currentClientInstance==null)return false;var client=store.currentClientInstance.GetClientBlueprint();return client!=null&&!string.IsNullOrEmpty(client.identifier)&&client.identifier.StartsWith("dc_");}
 public static bool InspectorAllowed(){return Day()>=Get("inspector_delay",0);}
 public static void InspectorVisit(){
  int day=Day();if(day<0||Risk<10||Get("case_active")==1||Get("debt")>0||day<Get("inspector_delay",0))return;
  string id=Text("last_item");if(!DarkCuisineClassification.IsDark(id))return;
  Set("case_active",1);Set("case_start",day);Set("case_deadline",day+3);Set("case_breaches",0);Set("case_value",Math.Max(0,Get("sold_value_"+id)));TextSet("case_item",id);
  DarkCuisineStoryEvents.QueueInvestigation();
  if(PlayerStore.Instance!=null)PlayerStore.Instance.AddNightLog("食材调查员要求整改："+Name(id)+"，期限 3 天；请查看食品经营记录。","9c3738");
 }
 public static void SaveLastPrice(int paid){Set("last_price",Math.Max(0,paid));}
 static void Night(){try{
  int day=Day();var store=PlayerStore.Instance;int last=Get("night",-1);if(day<0||store==null||last>=day)return;
  int saleDay=Get("sale_day",-1);long quietDays=last<0?(saleDay==day?0L:1L):saleDay>last?Math.Max(0L,(long)day-saleDay):Math.Max(0L,(long)day-last);
  if(quietDays>0)Set("risk",(int)Math.Max(0L,(long)Risk-2L*quietDays));
  if(Get("debt")>0&&Get("debt_warned",0)==0){store.AddNightLog("食品赔偿尚未支付，可在经营记录中付清或延期。","9c3738");Set("debt_warned",1);}
  if(Get("case_active")==1&&day>=Get("case_deadline",int.MaxValue)){
   if(Get("case_breaches")==0){Set("risk",Math.Max(0,Risk-3));Set("case_active",0);Set("sold_value_"+Text("case_item"),0);store.AddNightLog("整改期结束：相关料理已停售，本次调查结束。","9c3738");}
   else if(MaySevere(day)){
    Set("case_active",0);Set("sold_value_"+Text("case_item"),0);Set("severe_until",day+5);int mode=Get("outcome_cycle")%4;Set("outcome_cycle",mode+1);
    if(mode==0){Set("review_until",day+2);store.AddNightLog("顾客公开差评：两天内前来购买料理的普通食客减少。","9c3738");}
    else if(mode==1){Set("debt",(int)Math.Min(2000L,(long)Get("debt")+Math.Max(1,Get("case_value")/2)));Set("debt_warned",0);store.AddNightLog("整改期内继续出售相关料理：收到赔偿要求，可在食品经营记录中支付或延期。","9c3738");}
    else if(mode==2){TextSet("suspend_item",Text("case_item"));Set("suspend_until",day+2);store.AddNightLog("被投诉料理将在两天内不能卖给模组专属顾客。","9c3738");}
    else if(!store.isVandalized&&store.daySinceLastVandalism>=2){store.isVandalized=true;store.daySinceLastVandalism=0;DarkCuisineStoryEvents.QueueThreat();store.AddNightLog("顾客在整改警告后破坏了店铺。","9c3738");}
    else {Set("debt",(int)Math.Min(2000L,(long)Get("debt")+Math.Max(1,Get("case_value")/2)));Set("debt_warned",0);store.AddNightLog("顾客要求赔偿，请查看食品经营记录。","9c3738");}
   }
  }
  Set("night",day);
 }catch(Exception e){Debug.LogWarning("DarkCuisine penalty: "+e);}}
 static void Report(string msg){if(status!=null&&status.IsAlive)status.SetText(msg+"\n"+Summary());if(serviceStatus!=null&&serviceStatus.IsAlive)serviceStatus.SetText(msg+"\n"+Summary());}
 public static string Summary(){int risk=Risk,day=Day();string phase=risk<5?"平静":risk<10?"起疑":risk<18?"调查":"危机";string c=Get("case_active")==1?"调查料理："+Name(Text("case_item"))+"；剩余 "+Math.Max(0,Get("case_deadline")-day)+" 天；和解 "+Math.Min(2000,Math.Max(1,Get("case_value")/2))+" 信用点":"无进行中的调查";return "食品风险："+risk+"（"+phase+"）\n"+c+"\n待处理退款："+(Get("complaint_head")<Get("complaint_tail")?Name(Text("complaint_item_"+Get("complaint_head")))+"，"+Get("complaint_price_"+Get("complaint_head"))+"信用点；共 "+(Get("complaint_tail")-Get("complaint_head"))+" 笔":"无")+"；待付赔偿："+Get("debt")+"信用点";}
 static bool Pay(int amount){var store=PlayerStore.Instance;if(store==null||store.playerCash<amount){Report("信用点不足，未扣款。");return false;}store.ModCash(-amount,false);return true;}
 public static void Build(CustomUIBuilder ui){
  ui.AddHeader("食品经营记录",null);ui.AddLabel(Summary(),null);status=ui.Last;if(status!=null)status.SetPreferredSize(-1f,110f);
  ui.AddButton("退款：退还该笔售价，风险 -1",()=>{if(Get("complaint_head")>=Get("complaint_tail")){Report("没有待处理的退款。");return;}int head=Get("complaint_head");if(!Pay(Get("complaint_price_"+head)))return;Set("complaint_head",head+1);Set("risk",Math.Max(0,Risk-1));Report("已退款。");},null);
  ui.AddButton("拒绝退款：风险不变",()=>{if(Get("complaint_head")>=Get("complaint_tail")){Report("没有待处理的退款。");return;}Set("complaint_head",Get("complaint_head")+1);Report("已拒绝退款，风险不变。");},null);
  ui.AddButton("调查和解：支付记录中显示的金额",()=>{if(Get("case_active")!=1){Report("没有进行中的调查。");return;}int price=Math.Min(2000,Math.Max(1,Get("case_value")/2));if(!Pay(price))return;Set("case_active",0);Set("sold_value_"+Text("case_item"),0);Set("risk",Math.Max(0,Risk-3));Report("已支付 "+price+" 信用点并结束调查。");},null);
  ui.AddButton("支付到期赔偿：支付记录中显示的金额",()=>{int price=Get("debt");if(price<=0){Report("没有待付赔偿。");return;}if(!Pay(price))return;Set("debt",0);Report("赔偿已付清。");},null);
  ui.AddButton("分期支付赔偿：本次支付一半",()=>{int debt=Get("debt");if(debt<=0){Report("没有待付赔偿。");return;}int amount=(debt+1)/2;if(!Pay(amount))return;Set("debt",debt-amount);Report("已分期支付 "+amount+" 信用点。");},null);
  ui.AddButton("拒绝整改：在本次日结升级调查",()=>{if(Get("case_active")!=1){Report("没有进行中的调查。");return;}Set("case_breaches",Math.Max(1,Get("case_breaches")));Set("case_deadline",Day());Report("已拒绝整改，调查将在日结时升级。");},null);

 }
 public static bool CanUseWildFoodService(int choice){
  var service=StoreService.GetWildFixerService();int day=Day();
  if(service==null||!service.unlocked||day<0||day<Get("service_next",0))return false;
  if(choice==1)return Risk>0;
  if(choice==2)return Risk>=10&&Get("case_active")==0;
  if(choice==3)return Risk>0||Get("case_active")==1;
  return false;
 }
 // Payment is performed once by the native Wild network before this callback.
 public static void ApplyWildFoodService(int choice){
  if(!CanUseWildFoodService(choice))return;
  if(choice==1)Set("risk",Math.Max(0,Risk-3));
  if(choice==2)Set("inspector_delay",Math.Max(Get("inspector_delay",0),Day()+2));
  if(choice==3){Set("risk",Math.Max(0,Risk-5));if(Get("case_active")==1)Set("sold_value_"+Text("case_item"),0);Set("case_active",0);}
  Set("service_next",Day()+3);
 }
 public static void BuildServices(CustomUIBuilder ui){
  ui.AddHeader("王尔德·食品调查服务",null);ui.AddLabel("需解锁原版摆平服务；信用点计费。请先选服务，再确认。\n"+Summary(),null);serviceStatus=ui.Last;if(serviceStatus!=null)serviceStatus.SetPreferredSize(-1f,140f);
  ui.AddButton("选择压下投诉：100 信用点，风险 -3",()=>SelectService(1),null);
  ui.AddButton("选择清理调查线索：150 信用点，延缓调查 2 天",()=>SelectService(2),null);
  ui.AddButton("选择处理调查：250 信用点，风险 -5 并结束当前调查",()=>SelectService(3),null);
  ui.AddButton("确认使用选中的服务",()=>UseService(),null);

 }
 static void SelectService(int choice){chosenService=choice;Report("已选择服务，请检查价格和效果后点击确认。");}
 static void UseService(){
  var service=StoreService.GetWildFixerService();int day=Day();
  if(service==null||!service.unlocked){Report("请先解锁王尔德的原版摆平服务。");return;}
  if(chosenService<1||chosenService>3){Report("请先选择服务。");return;}
  if(day<Get("service_next",0)){Report("王尔德的食品服务冷却中。");return;}
  int price=chosenService==1?100:chosenService==2?150:250;
  if(chosenService==1&&Risk==0||chosenService==2&&(Risk<10||Get("case_active")==1)||chosenService==3&&Risk==0&&Get("case_active")==0){Report("当前没有可处理的问题。");return;}
  if(!Pay(price))return;
  if(chosenService==1)Set("risk",Math.Max(0,Risk-3));
  if(chosenService==2)Set("inspector_delay",Math.Max(Get("inspector_delay",0),day+2));
  if(chosenService==3){Set("risk",Math.Max(0,Risk-5));if(Get("case_active")==1)Set("sold_value_"+Text("case_item"),0);Set("case_active",0);}
  Set("service_next",day+3);chosenService=0;Report("王尔德已处理食品调查；已生效的赔偿和顾客状态不变。");
 }

}

[HarmonyLib.HarmonyPatch(typeof(PlayerStore),"SellItem")]
public static class DarkCuisinePenaltySalePatch {
 public struct Sale {public string id;public int amount;public int cash;}
 static void Prefix(PlayerStore __instance,GameItem __0,out Sale __state){__state=new Sale();if(__instance==null||__0==null)return;__state.id=__0.identifier;__state.amount=__0.unitCount;__state.cash=__instance.playerCash;}
 static void Postfix(PlayerStore __instance,Sale __state,bool __runOriginal){if(!__runOriginal||__instance==null||!DarkCuisineClassification.IsDark(__state.id))return;int paid=(int)Math.Min(int.MaxValue,Math.Max(0L,(long)__instance.playerCash-__state.cash));DarkCuisinePenalty.SaveLastPrice(paid);DarkCuisinePenalty.Sold(__state.id,__state.amount,paid);}
}

[HarmonyLib.HarmonyPatch(typeof(PlayerStore),"CanSellThisItem")]
public static class DarkCuisineSuspensionPatch {
 static void Postfix(GameItem __0, ref bool __result){if(__result&&DarkCuisinePenalty.IsSuspended(__0))__result=false;}
}
