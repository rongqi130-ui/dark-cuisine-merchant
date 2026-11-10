using System;
using UnityEngine;

// Story characters use existing game sprites and the standard customer queue.
public static class DarkCuisineCharacters {
 const string ModId="dark.cuisine.merchant";
 static bool registered;
 public static void AcceptFood(StoreClient c){if(c==null||c.clientBuyingTagList==null)return;if(c.identifier!="dc_neighbour_chef"&&c.identifier!="dc_food_investigator"&&c.identifier!="dc_food_regular")return;if(!c.clientBuyingTagList.Contains("FOOD"))c.clientBuyingTagList.Add("FOOD");}
 public static void Register(){if(registered)return;registered=true;ModHook.OnGenerateCustomerLate+=TryQueue;}
 public static void Unregister(){if(!registered)return;ModHook.OnGenerateCustomerLate-=TryQueue;registered=false;}
 static void QueueFoodGuest(StoreClientManager manager,int day){
  if(day%2!=0||DarkCuisinePenalty.ReviewActive()||ModHelper.GetModDataInt(ModId,"regular_guest_day",-1)==day)return;
  var c=new StoreClient();ModHelper.SetClientSource(c,ModId);c.identifier="dc_food_regular";c.displayName="附近的食客";c.spriteName=SpriteDict.GetRandomChefSpriteName();
  c.clientFaction=StoreClient.FACTION_LOWER;c.clientIntent=StoreClient.ClientIntent.BUY;c.dismissable=true;c.CanReturn=false;c.CanReturnAsBuyer=false;c.SetBudget(500);
  foreach(var r in DarkCuisineRecipes.recipes)c.clientBuyingIdList.Add("dc_food_"+r.id);c.clientBuyingIdList.Add("dark_cuisine_rat_soup");c.clientBuyingIdList.Add("dark_cuisine_fruit_milk");c.clientBuyingIdList.Add("dark_cuisine_cheese_soup");
  AcceptFood(c);c.AddBasicCheck();c.mainDialogue.SetText(c.displayName,"听说这里有热乎的料理，今天有什么好吃的？");c.AddBasicDialog();c.CompleteClientCreation(false);manager.AddClient(c);
  if(manager.clientStack.Contains(c))ModHelper.SetModDataInt(ModId,"regular_guest_day",day);
 }
 static void TryQueue(StoreClientManager manager){
  try{
   if(manager==null||manager.clientStack==null||StoreStation.Instance==null)return;
   int day=StoreStation.Instance.dayCounter;
   if(day<1||ModHelper.GetModDataInt(ModId,"story_guest_day",-1)==day)return;
   int dark=ModHelper.GetModDataInt(ModId,"sales_dark",0);
   bool inspector=DarkCuisinePenalty.InspectorAllowed()&&(dark>=2||DarkCuisinePenalty.Risk>=10)&&day>=ModHelper.GetModDataInt(ModId,"next_inspector_day",1);
   bool chef=!inspector; // Daily fallback, including saves with a previous chef cooldown.
   if(!chef&&!inspector)return;
   string id=inspector?"dc_food_investigator":"dc_neighbour_chef";
   foreach(var queued in manager.clientStack)if(queued!=null&&queued.identifier==id)return;
   var client=new StoreClient();ModHelper.SetClientSource(client,ModId);
   client.identifier=id;client.displayName=inspector?"食材调查员 阿岚":"邻街厨师 老周";
   string spriteKey=inspector?"story_inspector_sprite":"story_chef_sprite";
   string sprite=ModHelper.GetModData(ModId,spriteKey,"");
   if(string.IsNullOrEmpty(sprite)){sprite=inspector?SpriteDict.GetRandomScientistSpriteName():SpriteDict.GetRandomChefSpriteName();if(!string.IsNullOrEmpty(sprite))ModHelper.SetModData(ModId,spriteKey,sprite);}
   client.spriteName=sprite;
   client.clientFaction=StoreClient.FACTION_LOWER;client.clientIntent=StoreClient.ClientIntent.BUY;
   client.dismissable=true;client.CanReturn=false;client.CanReturnAsBuyer=false;client.SetBudget(inspector?600:500);
   foreach(var recipe in DarkCuisineRecipes.recipes)client.clientBuyingIdList.Add("dc_food_"+recipe.id);
   client.clientBuyingIdList.Add("dark_cuisine_rat_soup");client.clientBuyingIdList.Add("dark_cuisine_fruit_milk");client.clientBuyingIdList.Add("dark_cuisine_cheese_soup");AcceptFood(client);client.AddBasicCheck();
   client.mainDialogue.SetText(client.displayName,inspector?"听说这里的招牌菜很受欢迎。我买一份回去看看食材。":"听说你开始做料理了。给我看看今天有什么新菜吧。");
   if(inspector)client.mainDialogue.SetStartAction(DarkCuisinePenalty.InspectorVisit);
   client.AddBasicDialog();client.CompleteClientCreation(false);manager.AddClient(client);
   if(!manager.clientStack.Contains(client))return;
   ModHelper.SetModDataInt(ModId,"story_guest_day",day);
   QueueFoodGuest(manager,day);
   ModHelper.SetModDataInt(ModId,inspector?"next_inspector_day":"next_chef_day",day+(inspector?3:2));
  }catch(Exception e){Debug.LogWarning("DarkCuisine story guest: "+e);}
 }
}




// Apply to queued customers loaded from older saves as well as newly generated ones.
[HarmonyLib.HarmonyPatch(typeof(StoreClient),"IsClientBuyingThisItem",new Type[]{typeof(GameItem),typeof(bool)})]
public static class DarkCuisineCustomerFoodCompatibility {
 static void Prefix(StoreClient __instance){DarkCuisineCharacters.AcceptFood(__instance);}
}
