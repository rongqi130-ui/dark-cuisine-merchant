using System;
using HarmonyLib;
using UnityEngine;

// Per-client mutable quote: changing a price replaces the modifier instead of stacking it.
[HarmonyPatch(typeof(BargainUIManager),"OfferMarkup")]
public static class DarkCuisineDependentBargain {
 sealed class Quote {public int percent;public string product;}
 static readonly System.Runtime.CompilerServices.ConditionalWeakTable<StoreClient,Quote> quotes=new System.Runtime.CompilerServices.ConditionalWeakTable<StoreClient,Quote>();
 static readonly System.Reflection.MethodInfo recompute=AccessTools.Method(typeof(BargainUIManager),"RecomputeTradeRepMultiplier");
 static void Apply(GameItem item,Quote quote){if(item==null||item.identifier!=quote.product||!GeneralHelper.IsItemOwned(item))return;item.RemoveItemFeatureByID("bargainMarkup");item.AddItemFeature(ItemFeatureList.BargainMarkup(quote.percent));}
 static bool Prefix(BargainUIManager __instance,int percent,StoreClient ___trackedClient,
  ref bool ___markupOffered,ref int ___markupPercent,ref bool ___markupApplied,
  bool ___discountOffered,bool ___blackmailOffered,bool ___threatenOffered){
  if(!DarkCuisineGuestDependency.CanNamePrice(___trackedClient))return true;
  if(___discountOffered||___blackmailOffered||___threatenOffered)return false;
  if(recompute==null){Debug.LogWarning("[DarkCuisine] Native bargain API unavailable.");return false;}
  try{
   if(percent==int.MinValue)return false;int amount=Math.Abs(percent);if(amount>10000)return false;
   Quote quote;if(!quotes.TryGetValue(___trackedClient,out quote)){
    quote=new Quote();quotes.Add(___trackedClient,quote);var captured=quote;
    ___trackedClient.onItemAddedToWeighted+=item=>Apply(item,captured);
   }
   quote.percent=amount;quote.product=___trackedClient.clientBuyingIdList.Count>0?___trackedClient.clientBuyingIdList[0]:null;
   var entry=EmporiumEntry.Instance;if(entry!=null&&entry.backInvinvElement!=null)foreach(var item in entry.backInvinvElement.childItems)Apply(item,quote);
   ___markupOffered=true;___markupPercent=amount;___markupApplied=true;
   recompute.Invoke(__instance,null);if(PlayerStore.Instance!=null)PlayerStore.Instance.RefreshCounterItem();
   if(DialogUIManager.Instance!=null)DialogUIManager.Instance.StartDialogue(new Dialogue().SetText(___trackedClient.displayName,"行，就按这个价。钱够的话，给我留一份。"),false);
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Dependent bargain: "+e);}
  return false;
 }
}
[HarmonyPatch(typeof(BargainUIManager),"CanOfferMarkup")]
public static class DarkCuisineDependentBargainAvailability {
 static void Postfix(StoreClient ___trackedClient,bool ___discountOffered,bool ___blackmailOffered,bool ___threatenOffered,ref bool __result){
  if(DarkCuisineGuestDependency.CanNamePrice(___trackedClient)&&___trackedClient.IsClientBuying()&&!___discountOffered&&!___blackmailOffered&&!___threatenOffered)__result=true;
 }
}
