using System;
using UnityEngine;

// Optional story chains involving ordinary vanilla buyers. All progress belongs to this mod.
public static class DarkCuisineOriginalEvents {
 const string ModId="dark.cuisine.merchant";
 const string Thanks="original_foodbank_thanks", Question="original_foodbuyer_question";
 const string HappyQuestion="original_foodbuyer_happy_question";
 static bool registered;
 static int Get(string key,int fallback=0){return ModHelper.GetModDataInt(ModId,"original_event_"+key,fallback);}
 static void Set(string key,int value){ModHelper.SetModDataInt(ModId,"original_event_"+key,value);}
 public static void Register(){
  if(registered)return; registered=true;
  DarkCuisineStoryEvents.RegisterNote(Thanks,"食物银行的感谢信","店主：\n\n你的菜太香了，夜班工人差点连饭盒都当加餐。\n\n附上20信用点，请再接再厉！\n\n—— 食物银行采购员");
  DarkCuisineStoryEvents.RegisterNote(Question,"顾客的质问信","店主：\n\n你说这是牛肉。\n\n那它怎么还吱了一声？\n\n—— 一位不敢细想的顾客");
  DarkCuisineStoryEvents.RegisterNote(HappyQuestion,"顾客的添加物质问信","店主：\n\n明明说好只买一份。\n怎么腿比脑子先到你门口了？\n\n—— 一位睡不着的回头客");
  ModHook.OnGenerateCustomerLate+=QueueVisitor;
  ModHook.OnGenerateCustomerLate+=QueueReturn;
  ModHook.OnHandlingNightlyServicesLate+=OnNight;
  ModHook.OnWakingUpLate+=Deliver;
 }
 public static void Unregister(){if(!registered)return;registered=false;ModHook.OnGenerateCustomerLate-=QueueVisitor;ModHook.OnGenerateCustomerLate-=QueueReturn;ModHook.OnHandlingNightlyServicesLate-=OnNight;ModHook.OnWakingUpLate-=Deliver;}
 public static void RecordSale(PlayerStore store,string itemId){
  try{
   if(store==null||store.currentClientInstance==null||String.IsNullOrEmpty(itemId)||!DarkCuisineCustomerFood.IsFinishedFood(itemId))return;
   var customer=store.currentClientInstance.GetClientBlueprint(); if(customer==null)return;
   bool dark=DarkCuisineClassification.IsDark(itemId);
   if(customer.identifier=="foodBankBuyer"&&!dark&&Get("thanks_done")==0){Set("thanks_earned",1);SaveSprite("thanks_sprite",customer.spriteName);}
   if(customer.identifier=="spacerFood"&&dark&&Get("question_done")==0){if(Get("question_earned")==0)Set("question_happy",DarkCuisineClassification.IsHappy(itemId)?1:0);Set("question_earned",1);SaveSprite("question_sprite",customer.spriteName);}
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Original buyer event: "+e);}
 }
 static void QueueVisitor(StoreClientManager manager){
  try{
   if(manager==null||manager.clientStack==null||StoreStation.Instance==null)return;
   int day=StoreStation.Instance.dayCounter;if(day<2||day<Get("next_visit",2))return;
   bool thanks=Get("thanks_done")==0&&Get("thanks_earned")==0&&ModHelper.GetModDataInt(ModId,"sales_normal",0)>=2;
   bool question=Get("question_done")==0&&Get("question_earned")==0&&ModHelper.GetModDataInt(ModId,"sales_dark",0)>=2;
   if(!thanks&&!question)return;
   foreach(var c in manager.clientStack)if(c!=null&&(c.identifier=="foodBankBuyer"||c.identifier=="spacerFood"))return;
   var store=PlayerStore.Instance;var current=store!=null&&store.currentClientInstance!=null?store.currentClientInstance.GetClientBlueprint():null;
   if(current!=null&&(current.identifier=="foodBankBuyer"||current.identifier=="spacerFood"))return;
   bool chooseThanks=thanks&&(!question||Get("turn")%2==0);
   var visitor=chooseThanks?StoreClientList.CreateFoodBankBuyer():StoreClientList.CreateSpacerClientFood();
   if(visitor==null)return;manager.AddClient(visitor);
   if(manager.clientStack.Contains(visitor)){Set("next_visit",day+3);Set("turn",Get("turn")+1);}
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Original buyer queue: "+e);}
 }

 static int CurrentDay(){return StoreStation.Instance==null?0:StoreStation.Instance.dayCounter;}
 static void SaveSprite(string key,string sprite){if(!String.IsNullOrEmpty(sprite)&&String.IsNullOrEmpty(ModHelper.GetModData(ModId,"original_event_"+key,"")))ModHelper.SetModData(ModId,"original_event_"+key,sprite);}
 // Called by the existing risk module with the actual sale amount; claim this complaint
 // so the same transaction is not also added to its generic refund queue.
 public static bool CaptureQuestionPrice(string itemId,int amount,bool known){
  var store=PlayerStore.Instance;var client=store!=null&&store.currentClientInstance!=null?store.currentClientInstance.GetClientBlueprint():null;
  if(client==null||client.identifier!="spacerFood"||!DarkCuisineCustomerFood.IsFinishedFood(itemId)||!DarkCuisineClassification.IsDark(itemId)||Get("question_done")!=0||Get("question_price_set")!=0)return false;
  Set("question_happy",DarkCuisineClassification.IsHappy(itemId)?1:0);Set("question_price_set",1);Set("question_price_known",known?1:0);Set("question_price",known?Math.Max(0,amount):0);return true;
 }
 static void QueueReturn(StoreClientManager manager){
  try{
   if(manager==null||manager.clientStack==null||StoreStation.Instance==null)return;
   int day=CurrentDay();if(day<Get("return_next_day",0))return;
   bool bank=Get("thanks_done")==1&&Get("thanks_return_done")==0&&ModHelper.GetModDataInt(ModId,"story_original_event_thanks_pending",0)==0&&day>=Get("thanks_return_after",day);
   bool question=Get("question_done")==1&&Get("question_return_done")==0&&ModHelper.GetModDataInt(ModId,"story_original_event_question_pending",0)==0&&day>=Get("question_return_after",day);
   if(!bank&&!question)return;
   foreach(var queued in manager.clientStack)if(queued!=null&&(queued.identifier=="dc_event_bank_return"||queued.identifier=="dc_event_question_return"))return;
   var store=PlayerStore.Instance;var active=store!=null&&store.currentClientInstance!=null?store.currentClientInstance.GetClientBlueprint():null;
   if(active!=null&&(active.identifier=="dc_event_bank_return"||active.identifier=="dc_event_question_return"))return;
   bool chooseBank=bank&&(!question||Get("return_turn")%2==0);
   var visitor=chooseBank?StoreClientList.CreateFoodBankBuyer():StoreClientList.CreateSpacerClientFood();if(visitor==null||visitor.mainDialogue==null)return;
   visitor.identifier=chooseBank?"dc_event_bank_return":"dc_event_question_return";
   string sprite=ModHelper.GetModData(ModId,"original_event_"+(chooseBank?"thanks_sprite":"question_sprite"),"");if(!String.IsNullOrEmpty(sprite))visitor.spriteName=sprite;
   // This is a separate mod-scheduled visitor; leave natural vanilla customers untouched.
   var dialogue=visitor.mainDialogue;dialogue.nextDialogue=null;dialogue.choices.Clear();
   if(chooseBank){
    dialogue.SetText("CLIENT","上次的热饭很受欢迎，今天再给我来点吧！");
    var previous=dialogue.startAction;dialogue.SetStartAction(()=>{if(previous!=null)previous();Set("thanks_return_done",1);});
   }else{
    string concern=Get("question_happy")==1?"上次那份吃完后总想再买，晚上都在惦记。你到底加了什么？":"上次的菜，肉和配料我还想问个明白。你打算怎么办？";
    dialogue.SetText("CLIENT",concern+(Get("question_price_known")==1?"":"旧账金额无法核实，这次只谈解释。"));
    DarkCuisineDialogue.Add(dialogue,Get("question_happy")==1?"解释添加物（风险不变）":"解释食材来源（风险不变）","不扣款",()=>ResolveQuestion(false),()=>Get("question_return_done")==0);
    if(Get("question_price_known")==1){
     int price=Get("question_price");
     DarkCuisineDialogue.Add(dialogue,"退款 "+price+" 信用点（风险 -1）","退还上次实际成交金额",()=>ResolveQuestion(true),CanRefund);
    }
   }
   manager.AddClient(visitor);if(manager.clientStack.Contains(visitor)){Set("return_next_day",day+3);Set("return_turn",Get("return_turn")+1);}
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Return visit queue: "+e);}
 }
 static bool CanRefund(){var store=PlayerStore.Instance;return Get("question_return_done")==0&&Get("question_price_known")==1&&store!=null&&store.playerCash>=Get("question_price");}
 static string ResolveQuestion(bool refund){
  if(Get("question_return_done")!=0)return "这笔交涉已处理，未重复扣款。";
  if(refund){if(!CanRefund())return "金额无法核实或资金不足，未扣款，退款请求保留。";PlayerStore.Instance.ModCash(-Get("question_price"),false);DarkCuisinePenalty.ApplyStoryRefund();DarkCuisineFoodCases.Refund(ModHelper.GetModData(ModId,"original_event_question_trade",""));}
  Set("question_return_done",1);
  DarkCuisineHistory.Add(refund?"质疑顾客再次到店，已退款，食品风险降低。":"质疑顾客再次到店，选择了解释，食品风险不变。");
  if(Get("question_happy")==1)return refund?"已收到退款 "+Get("question_price")+" 信用点。下次把添加物说清楚，别让我总惦记着再买；食品风险 -1。":"行，下次把添加物写清楚。我可不想天天管不住腿。这次不退款，食品风险不变。";
  return refund?"已收到退款 "+Get("question_price")+" 信用点。下次可别让菜先开口；本次食品风险 -1。":"行吧，下次记得把招牌菜写清楚。这次不退款，食品风险不变。";
 }

 static void OnNight(){
  try{
   var store=PlayerStore.Instance;if(store==null)return;
   if(Get("thanks_earned")==1&&Get("thanks_done")==0){
    Set("thanks_done",1);Set("thanks_earned",0);Set("thanks_return_after",CurrentDay()+2);ModHelper.SetModDataInt(ModId,"story_original_event_thanks_pending",1);
    DarkCuisineHistory.Add("食物银行采购员留下感谢信。");
    try{store.ModCash(20,false);store.AddNightLog("食物银行感谢你的热食，送来 20 信用点和一封信。","9c3738");}
    catch(Exception e){Debug.LogWarning("[DarkCuisine] Food bank reward: "+e);store.AddNightLog("食物银行为你的热食送来一封感谢信。","9c3738");}
   }
   if(Get("question_earned")==1&&Get("question_done")==0){Set("question_done",1);Set("question_earned",0);Set("question_return_after",CurrentDay()+2);ModHelper.SetModDataInt(ModId,"story_original_event_question_pending",1);string concern=Get("question_happy")==1?"顾客对快乐料理的添加物和异常回购提出质疑，留下了一封信。":"顾客对招牌料理的肉和配料提出质疑，留下了一封信。";DarkCuisineHistory.Add(concern);store.AddNightLog(concern,"9c3738");}
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Original buyer night event: "+e);}
 }
 public static void Deliver(){
  if(!registered)return;
  // Same early-out as DarkCuisineStoryEvents: avoid touching PlayerStore before a shop save exists.
  if(!PlayerStore.HasInstance)return;
  try{DarkCuisineStoryEvents.Deliver(Thanks,"original_event_thanks_pending");DarkCuisineStoryEvents.Deliver(Get("question_happy")==1?HappyQuestion:Question,"original_event_question_pending");}
  catch(Exception e){Debug.LogWarning("[DarkCuisine] Original buyer letters: "+e);}
 }
}

