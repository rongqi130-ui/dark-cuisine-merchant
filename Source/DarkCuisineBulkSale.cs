using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

// Observe the vanilla bulk-sale path, which does not call PlayerStore.SellItem.
// Never infer an individual refund price unless the observed total is unambiguous.
[HarmonyPatch(typeof(PlayerStore), "SellAllItemFromTable")]
public static class DarkCuisineBulkSalePatch {
 public sealed class Entry { public GameItem item; public string id; public int units; public long price; }
 public sealed class State { public List<Entry> items=new List<Entry>(); public HashSet<GameItem> singles=new HashSet<GameItem>(); public State previous; public int cash; public GameInventory table; }
 [ThreadStatic] static State active;
 public static void MarkSingleSale(GameItem item){if(item!=null)for(var state=active;state!=null;state=state.previous)state.singles.Add(item);}
 static bool Prefix(PlayerStore __instance,out State __state){
  __state=null;
  try {
   var entry=EmporiumEntry.Instance;var table=entry==null?null:entry.backInvinvElement;
   if(__instance==null||table==null||table.childItems==null)return true;
   foreach(var item in table.childItems)if(item!=null&&DarkCuisinePenalty.IsSuspended(item)){Debug.LogWarning("[DarkCuisine] Bulk sale blocked: a suspended dish is on the counter.");return false;}
   var state=new State();state.table=table;state.cash=__instance.playerCash;state.previous=active;
   foreach(var item in table.childItems){if(item==null)continue;state.items.Add(new Entry{item=item,id=item.identifier,units=item.unitCount,price=Math.Max(0,item.GetNegociatedValue())});}
   __state=state;active=state;return true;
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Bulk observation skipped: "+e.Message);return true;}
 }
 static void Postfix(PlayerStore __instance,State __state,bool __runOriginal){
  if(__state==null)return;
  try {
   if(!__runOriginal||__instance==null||__state.table==null||__state.table.childItems==null)return;
   long expected=0;bool allSold=true;var sold=new List<Entry>();
   foreach(var e in __state.items){
    bool removed=!__state.table.childItems.Contains(e.item)&&!GeneralHelper.IsItemOwned(e.item);
    if(!removed){allSold=false;continue;}
    if(expected>long.MaxValue-e.price){allSold=false;}else expected+=e.price;
    if(!__state.singles.Contains(e.item))sold.Add(e);
   }
   bool priceKnown=allSold&&__state.singles.Count==0&&(long)__instance.playerCash-__state.cash==expected;
   bool unknownRecorded=false;
   foreach(var e in sold){
    if(!DarkCuisineCustomerFood.IsFinishedFood(e.id))continue;
    DarkCuisineSalePatch.RecordSale(__instance,e.id);
    if(DarkCuisineWatermelon.IsWatermelon(e.id))DarkCuisineWatermelon.OnBulkPurchased(__instance,e.id);
    if(DarkCuisineClassification.IsDark(e.id)){
     int price=priceKnown?(int)Math.Min(int.MaxValue,e.price):0;
     DarkCuisinePenalty.Sold(e.id,e.units,price,priceKnown);if(!priceKnown)unknownRecorded=true;
    }
   }
   if(unknownRecorded){Debug.LogWarning("[DarkCuisine] Bulk sale recorded without a refund amount: individual transaction prices could not be verified.");__instance.AddNightLog("批量售出黑暗料理：无法核对单件成交价，本次不生成退款金额。","9c3738");}
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Bulk sale record skipped: "+e);}
  finally {active=__state.previous;}
 }
 static Exception Finalizer(State __state,Exception __exception){if(__state!=null&&active==__state)active=__state.previous;return __exception;}
}
