using System;
using UnityEngine;

// Customer letters and daily report: all counters are private to this mod.
// Register at mod enable and Unregister at disable; it does not change vanilla plot flags.
public static class DarkCuisineStoryEvents {
 const string ModId="dark.cuisine.merchant";
 const string Praise="food_praise_note", Concern="food_concern_note", Threat="food_threat_note";
 static bool registered;
 static int Get(string k,int fallback){return ModHelper.GetModDataInt(ModId,"story_"+k,fallback);}
 static void Set(string k,int value){ModHelper.SetModDataInt(ModId,"story_"+k,value);}
 public static void Register(){
  if(registered)return;registered=true;
  RegisterNote(Praise,"食客的感谢信","店主：\n\n那碗热汤让我想起以前的日子。下次我会带朋友一起来。\n\n—— 邻里厨师");
  RegisterNote(Concern,"邻里的质问信","店主：\n\n我注意到招牌菜的食材有些可疑。希望你能说明食材来源。\n\n—— 食材调查员");
  RegisterNote(Threat,"被撕破的警告信","店主：\n\n我们已经提醒过你。再把来路不明的东西卖给邻居，就不只是警告了。\n\n—— 愤怒的顾客");
  ModHook.OnHandlingNightlyServicesLate+=OnNight;
  ModHook.OnWakingUpLate+=DeliverPending;
 }
 public static void Unregister(){if(!registered)return;registered=false;ModHook.OnHandlingNightlyServicesLate-=OnNight;ModHook.OnWakingUpLate-=DeliverPending;ModHelper.RemovePaperBooks(ModId);}
 static void RegisterNote(string id,string title,string text){
  var book=new PaperBookData();book.id=id;book.title=title;book.width=440;book.height=560;book.designWidth=440;book.designHeight=560;
  var page=new PaperPageData();page.name="信";
  var content=new PaperElementData();content.id="body";content.type="text";content.x=35;content.y=50;content.w=370;content.h=430;content.text=text;content.fontSize=20;content.wrap=true;
  page.elements.Add(content);book.pages.Add(page);
  book.item=new PaperItemData();book.item.id="dc_paper_"+id;book.item.name=title;book.item.description="一封与料理店有关的来信。";book.item.value=0;book.item.important=false;
  ModHelper.RegisterPaperBook(ModId,book);
 }
 // Call only after the game's SellItem returns normally, with the sold item identifier captured before sale.
 public static void RecordSale(PlayerStore store,string itemId){
  try{if(store==null||store.currentClientInstance==null||String.IsNullOrEmpty(itemId))return;
   var client=store.currentClientInstance.GetClientBlueprint();if(client==null)return;
   bool dark=itemId=="dark_cuisine_rat_soup"||itemId=="dc_food_special_burger"||itemId=="dc_food_special_pasta"||itemId=="dc_food_mixed_can"||itemId=="dc_food_happy_drink"||itemId=="dc_food_happy_pudding"||itemId=="dc_food_happy_jelly"||itemId=="dc_food_rat_fried_rice"||itemId=="dc_food_rat_skewer"||itemId=="dc_food_mystery_soup";
   bool normal=itemId=="dark_cuisine_fruit_milk"||itemId=="dark_cuisine_cheese_soup"||itemId=="dc_food_burger"||itemId=="dc_food_cheeseburger"||itemId=="dc_food_meat_stew"||itemId=="dc_food_mushroom_soup"||itemId=="dc_food_pasta"||itemId=="dc_food_cheese_rice"||itemId=="dc_food_fruit_pudding"||itemId=="dc_food_fried_rice"||itemId=="dc_food_vegetable_soup"||itemId=="dc_food_meat_skewer"||itemId=="dc_food_baked_mushroom"||itemId=="dc_food_meat_can"||itemId=="dc_food_fruit_can"||itemId=="dc_food_milk_jelly"||itemId=="dc_food_fizzy_drink";
   if(client.identifier=="dc_neighbour_chef"&&normal&&Get("praise_triggered",0)==0)Set("praise_earned",1);
   if(client.identifier=="dc_food_investigator"&&dark&&Get("concern_triggered",0)==0)Set("concern_earned",1);
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Customer event failed: "+e);}
 }
 static void OnNight(){
  try{var station=StoreStation.Instance;var store=PlayerStore.Instance;if(station==null||store==null)return;int day=station.dayCounter;
   if(Get("last_day",-1)==day)return;
   if(Get("praise_earned",0)==1&&Get("praise_triggered",0)==0){Set("praise_triggered",1);Set("praise_pending",1);store.AddNightLog("料理受到欢迎：邻里厨师留下感谢信。","9c3738");}
   if(Get("concern_earned",0)==1&&Get("concern_triggered",0)==0){Set("concern_triggered",1);Set("concern_pending",1);Set("concern_day",day);Set("concern_baseline",ModHelper.GetModDataInt(ModId,"sales_dark",0));store.AddNightLog("食材引起争议：食材调查员留下质问信。","9c3738");}
   // Escalate only after the investigation letter and subsequent dark-food sales.
   // Respect existing damage and the vanilla cooldown; never touch story flags.
   if(Get("concern_triggered",0)==1&&Get("vandal_done",0)==0&&Get("concern_day",-1)>=0&&day>=Get("concern_day",day)+2&&ModHelper.GetModDataInt(ModId,"sales_dark",0)>=(long)Get("concern_baseline",int.MaxValue)+3L&&!store.isVandalized&&store.daySinceLastVandalism>=2){
    store.isVandalized=true;store.daySinceLastVandalism=0;Set("vandal_done",1);Set("threat_pending",1);
    store.AddNightLog("警告后黑心料理继续出售，愤怒的顾客破坏了店铺并留下了一封信。","9c3738");
   }
   Set("last_day",day);
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Night event failed: "+e);}
 }
 static void DeliverPending(){
  try{Deliver(Praise,"praise_pending");Deliver(Concern,"concern_pending");Deliver(Threat,"threat_pending");}
  catch(Exception e){Debug.LogWarning("[DarkCuisine] Note delivery failed: "+e);}
 }
 static void Deliver(string id,string pending){
  if(Get(pending,0)!=1)return;var entry=EmporiumEntry.Instance;if(entry==null||entry.invElement==null)return;
  GameItem item=null;
  try{item=ModHelper.SpawnPaperItem(ModId,id);if(item==null)return;ModHelper.SetItemOwnerShip(item,true);
   if(!GraphUtils.CanAccept(entry.invElement,item)){item.Destroy();return;}
   if(GraphUtils.TryAcceptAll(entry.invElement,item,-1)!=0){if(item.parentInventory==null)item.Destroy();return;}
   Set(pending,0);
  }catch(Exception){if(item!=null&&item.parentInventory==null)item.Destroy();throw;}
 }
}
