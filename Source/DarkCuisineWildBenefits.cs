using System;
using HarmonyLib;
using UnityEngine;

// Benefits are save-backed tickets. Queue insertion is not fulfillment.
public static class DarkCuisineWildBenefits {
 const string Mod="dark.cuisine.merchant",Prefix="wild_benefit_",Referral="dc_wild_referral_";
 static bool registered;
 static int Get(string key,int fallback=0){return ModHelper.GetModDataInt(Mod,Prefix+key,fallback);}
 static void Set(string key,int value){ModHelper.SetModDataInt(Mod,Prefix+key,value);}
 static int Day(){return StoreStation.Instance==null?-1:StoreStation.Instance.dayCounter;}
 public static int ReferralRemaining(){if(Get("referral_serial")==0)return 0;return (Get("done_0")==0?1:0)+(Get("done_1")==0?1:0);}
 static string ReferralId(int slot){return Referral+Get("referral_serial")+"_"+slot;}
 static StoreClient Active(){var store=PlayerStore.Instance;return store!=null&&store.currentClientInstance!=null?store.currentClientInstance.GetClientBlueprint():null;}
 static void ReconcileAppointment(){if(Get("appointment")==1&&(!DarkCuisinePenalty.HasComplaint||Get("appointment_head")!=DarkCuisinePenalty.ComplaintHead))Set("appointment",0);}
 public static bool CanUse(int kind){
  if(Day()<0||Day()<Get("next_"+kind))return false;
  if(kind==4)return !DarkCuisineSupplyDiscount.Pending;
  if(kind==5)return ReferralRemaining()==0;
  if(kind==6){ReconcileAppointment();var active=Active();return Get("appointment")!=1&&DarkCuisinePenalty.HasComplaint&&(active==null||active.identifier!="dc_complaint_"+DarkCuisinePenalty.ComplaintHead);}
  return false;
 }
 public static string Status(int kind){
  if(kind==4)return DarkCuisineSupplyDiscount.Pending?"\n已有一次八折采购优惠，成功采购时自动使用。":"";
  if(kind==5)return ReferralRemaining()>0?"\n待到店食客："+ReferralRemaining()+" 名。":"";
  ReconcileAppointment();return Get("appointment")==1?"\n已预约投诉顾客，等待到店。":"";
 }
 public static void Apply(int kind){
  if(!CanUse(kind))return;
  if(kind==4){DarkCuisineSupplyDiscount.Grant();}
  if(kind==5){Set("referral_serial",Get("referral_serial")+1);Set("referral_from",Day()+1);Set("done_0",0);Set("done_1",0);}
  if(kind==6){Set("appointment_head",DarkCuisinePenalty.ComplaintHead);Set("appointment",1);}
  Set("next_"+kind,Day()+3);
  DarkCuisineHistory.Add(kind==4?"王尔德牵线供货：下一次成功采购食材八折，工作台除外。":kind==5?"王尔德引荐两名食客，次日起随机到店。":"王尔德预约了投诉顾客，退款仍需当面决定。");
 }
 public static void Register(){if(registered)return;registered=true;ModHook.OnGenerateCustomerLate+=Queue;}
 public static void Unregister(){if(!registered)return;registered=false;ModHook.OnGenerateCustomerLate-=Queue;}
 static void Queue(StoreClientManager manager){try{
  if(manager==null||manager.clientStack==null||Day()<0)return;
  if(Day()>=Get("referral_from",int.MaxValue)&&!DarkCuisinePenalty.ReviewActive())for(int slot=0;slot<2;slot++){
   if(Get("referral_serial")==0||Get("done_"+slot)!=0)continue;
   string id=ReferralId(slot);var active=Active();if(active!=null&&active.identifier==id){Arrived(active);continue;}
   bool queued=false;foreach(var c in manager.clientStack)if(c!=null&&c.identifier==id){queued=true;break;}if(queued)continue;
   var client=new StoreClient();ModHelper.SetClientSource(client,Mod);client.identifier=id;client.displayName="王尔德介绍的食客";client.spriteName=SpriteDict.GetRandomChefSpriteName();
   client.clientFaction=StoreClient.FACTION_LOWER;client.clientIntent=StoreClient.ClientIntent.BUY;client.dismissable=true;client.CanReturn=false;client.CanReturnAsBuyer=false;client.SetBudget(500);
   foreach(var recipe in DarkCuisineRecipes.recipes)client.clientBuyingIdList.Add("dc_food_"+recipe.id);
   client.clientBuyingIdList.Add("dark_cuisine_rat_soup");client.clientBuyingIdList.Add("dark_cuisine_fruit_milk");client.clientBuyingIdList.Add("dark_cuisine_cheese_soup");client.clientBuyingTagList.Add("FOOD");
   client.AddBasicCheck();client.mainDialogue.SetText(client.displayName,"王尔德说你这里有好吃的，给我看看今天的菜单。");client.AddBasicDialog();client.CompleteClientCreation(false);manager.AddClient(client);
   if(manager.clientStack.Contains(client))DarkCuisineCharacters.RandomizePosition(manager,client);
  }
  ReconcileAppointment();
  if(Get("appointment")==1)DarkCuisinePenalty.ExpediteComplaint(manager,Get("appointment_head"));
 }catch(Exception e){Debug.LogWarning("[DarkCuisine] Wild benefit queue: "+e);}}
 public static void Arrived(StoreClient client){
  if(client==null)return;
  for(int slot=0;slot<2;slot++)if(Get("referral_serial")>0&&client.identifier==ReferralId(slot)&&Get("done_"+slot)==0){Set("done_"+slot,1);DarkCuisineHistory.Add("王尔德介绍的食客到店（尚未成交）。");}
  if(Get("appointment")==1&&client.identifier=="dc_complaint_"+Get("appointment_head")){Set("appointment",0);DarkCuisineHistory.Add("预约的投诉顾客已到店，请当面处理。");}
 }
}
[HarmonyPatch(typeof(PlayerStore),"GetNextClient")]
public static class DarkCuisineWildArrivalPatch {
 static void Postfix(PlayerStore __instance){if(__instance!=null&&__instance.currentClientInstance!=null)DarkCuisineWildBenefits.Arrived(__instance.currentClientInstance.GetClientBlueprint());}
}
