using System;
using UnityEngine;

// Story characters use existing game sprites and the standard customer queue.
public static class DarkCuisineCharacters {
 const string ModId="dark.cuisine.merchant";
 static bool registered;
 public static void Register(){if(registered)return;registered=true;ModHook.OnGenerateCustomerLate+=TryQueue;}
 public static void Unregister(){if(!registered)return;ModHook.OnGenerateCustomerLate-=TryQueue;registered=false;}
 static void TryQueue(StoreClientManager manager){
  try{
   if(manager==null||manager.clientStack==null||StoreStation.Instance==null)return;
   int day=StoreStation.Instance.dayCounter;
   if(day<2||ModHelper.GetModDataInt(ModId,"story_guest_day",-1)==day)return;
   int normal=ModHelper.GetModDataInt(ModId,"sales_normal",0);
   int dark=ModHelper.GetModDataInt(ModId,"sales_dark",0);
   bool inspector=dark>=3&&day>=ModHelper.GetModDataInt(ModId,"next_inspector_day",2);
   bool chef=!inspector&&normal+dark>=1&&day>=ModHelper.GetModDataInt(ModId,"next_chef_day",2);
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
   client.clientBuyingTagList.Add("FOOD");client.AddBasicCheck();
   client.mainDialogue.SetText(client.displayName,inspector?"听说这里的招牌菜很受欢迎。我买一份回去看看食材。":"听说你开始做料理了。给我看看今天有什么新菜吧。");
   client.AddBasicDialog();client.CompleteClientCreation(false);manager.AddClient(client);
   if(!manager.clientStack.Contains(client))return;
   ModHelper.SetModDataInt(ModId,"story_guest_day",day);
   ModHelper.SetModDataInt(ModId,inspector?"next_inspector_day":"next_chef_day",day+(inspector?7:5));
  }catch(Exception e){Debug.LogWarning("DarkCuisine story guest: "+e);}
 }
}


