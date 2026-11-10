using System;
using UnityEngine;

// Optional story chains involving ordinary vanilla buyers. All progress belongs to this mod.
public static class DarkCuisineOriginalEvents {
 const string ModId="dark.cuisine.merchant";
 const string Thanks="original_foodbank_thanks", Question="original_foodbuyer_question";
 static bool registered;
 static int Get(string key,int fallback=0){return ModHelper.GetModDataInt(ModId,"original_event_"+key,fallback);}
 static void Set(string key,int value){ModHelper.SetModDataInt(ModId,"original_event_"+key,value);}
 public static void Register(){
  if(registered)return; registered=true;
  DarkCuisineStoryEvents.RegisterNote(Thanks,"食物银行的感谢信","店主：\n\n你的菜太香了，夜班工人差点连饭盒都当加餐。\n\n附上20信用点，请再接再厉！\n\n—— 食物银行采购员");
  DarkCuisineStoryEvents.RegisterNote(Question,"顾客的质问信","店主：\n\n你说这是牛肉。\n\n那它怎么还吱了一声？\n\n—— 一位不敢细想的顾客");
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
   if(customer.identifier=="spacerFood"&&dark&&Get("question_done")==0){Set("question_earned",1);SaveSprite("question_sprite",customer.spriteName);}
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
  Set("question_price_set",1);Set("question_price_known",known?1:0);Set("question_price",known?Math.Max(0,amount):0);return true;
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
    dialogue.SetText("CLIENT",Get("question_price_known")==1?"上次的菜，我还想问个明白。你打算怎么办？":"上次的菜，我还想问个明白。旧账金额无法核实，这次只谈解释。");
    var explain=new Dialogue().SetText("CLIENT","行吧，下次记得把招牌菜写清楚。");
    dialogue.AddChoice(DirectoryMaster.Item("$",true),"解释一下","风险不变",explain,()=>ResolveQuestion(false),null);
    if(Get("question_price_known")==1){
     int price=Get("question_price");var refund=new Dialogue().SetText("CLIENT","这次算了，下次可别让菜先开口。");
     dialogue.AddChoice(DirectoryMaster.Item("$",true),"退款 "+price+" 信用点","风险 -1",refund,()=>ResolveQuestion(true),()=>CanRefund());
    }
   }
   manager.AddClient(visitor);if(manager.clientStack.Contains(visitor)){Set("return_next_day",day+3);Set("return_turn",Get("return_turn")+1);}
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Return visit queue: "+e);}
 }
 static bool CanRefund(){var store=PlayerStore.Instance;return Get("question_return_done")==0&&Get("question_price_known")==1&&store!=null&&store.playerCash>=Get("question_price");}
 static void ResolveQuestion(bool refund){
  if(Get("question_return_done")!=0)return;
  if(refund){if(!CanRefund())return;PlayerStore.Instance.ModCash(-Get("question_price"),false);DarkCuisinePenalty.ApplyStoryRefund();}
  Set("question_return_done",1);
 }

 static void OnNight(){
  try{
   var store=PlayerStore.Instance;if(store==null)return;
   if(Get("thanks_earned")==1&&Get("thanks_done")==0){
    Set("thanks_done",1);Set("thanks_earned",0);Set("thanks_return_after",CurrentDay()+2);ModHelper.SetModDataInt(ModId,"story_original_event_thanks_pending",1);
    try{store.ModCash(20,false);store.AddNightLog("食物银行感谢你的热食，送来 20 信用点和一封信。","9c3738");}
    catch(Exception e){Debug.LogWarning("[DarkCuisine] Food bank reward: "+e);store.AddNightLog("食物银行为你的热食送来一封感谢信。","9c3738");}
   }
   if(Get("question_earned")==1&&Get("question_done")==0){Set("question_done",1);Set("question_earned",0);Set("question_return_after",CurrentDay()+2);ModHelper.SetModDataInt(ModId,"story_original_event_question_pending",1);store.AddNightLog("顾客对招牌料理的食材提出质疑，留下了一封信。","9c3738");}
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Original buyer night event: "+e);}
 }
 static void Deliver(){
  try{DarkCuisineStoryEvents.Deliver(Thanks,"original_event_thanks_pending");DarkCuisineStoryEvents.Deliver(Question,"original_event_question_pending");}
  catch(Exception e){Debug.LogWarning("[DarkCuisine] Original buyer letters: "+e);}
 }
}

