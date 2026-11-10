using System;
using HarmonyLib;
using UnityEngine;

public static class DarkCuisineWatermelon {
 public const string Unripe="dc_food_watermelon_unripe", Ripe="dc_food_watermelon_ripe";
 public static bool IsWatermelon(string id){return id==Unripe||id==Ripe;}
 public static GameItem Create(ModItemDirectory dir,bool ripe){
  var item=dir.Empty().SetName(ripe?"熟西瓜":"生西瓜").SetSpriteAndShape("Items/items_food","small_raw_meat");
  item.useSpriteFromMod=true;item.SetSprite("dark.cuisine.merchant",ripe?"dc_watermelon_ripe":"dc_watermelon_unripe");
  item.unitValue=ripe?20:12;item.shortDescription=ripe?"水果｜熟透的西瓜，切开后瓜瓤鲜红。":"水果｜还没熟透的西瓜，切开后瓜瓤发白。";
  item.SetGameItemType("FOOD");FoodItemHelper.InitFoodItem(item,ripe?200:120,false,false);return item;
 }
 public static string Reaction(string id){return id==Unripe?"这瓜保熟吗？\n我要是买回去不熟怎么办？\n……你这瓜是生的！":id==Ripe?"这瓜保熟吗？……嗯，切开是个熟瓜。这回挑得不错。":null;}
 public static void OnBulkPurchased(PlayerStore store,string id){string line=Reaction(id);if(store!=null&&line!=null)store.AddNightLog("顾客买瓜："+line,"9c3738");}
 public static void OnPurchased(StoreClient client,GameItem item){
  if(client==null||item==null)return;string line=Reaction(item.identifier);if(line==null)return;
  // Keep the original customer dialogue and its actions; append once when it will be shown.
  if(!client.acceptDealDialoguePlayed&&client.acceptDealDialogue!=null){
   string original=client.acceptDealDialogue.plainText??"";
   if(!original.Contains("这瓜保熟吗"))client.acceptDealDialogue.plainText=original+"\n"+line;
  }else{
   var store=PlayerStore.Instance;if(store!=null)store.AddNightLog("顾客买瓜："+line,"9c3738");
  }
 }
}

[HarmonyPatch(typeof(StoreClient),"OnItemBought")]
public static class DarkCuisineWatermelonSalePatch {
 static void Postfix(StoreClient __instance,GameItem __0,bool __runOriginal){if(__runOriginal)try{DarkCuisineWatermelon.OnPurchased(__instance,__0);}catch(Exception e){Debug.LogWarning("DarkCuisine watermelon dialogue: "+e.Message);}}
}
