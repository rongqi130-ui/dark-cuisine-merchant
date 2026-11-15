using HarmonyLib;using UnityEngine;
public static class DarkCuisineSalePatch {
 static void Prefix(PlayerStore __instance,GameItem __0,out DarkCuisineFoodCases.SaleAttempt __state){__state=DarkCuisineFoodCases.BeginSingle(__instance,__0);}
 static void Postfix(PlayerStore __instance,GameItem __0,DarkCuisineFoodCases.SaleAttempt __state,bool __runOriginal){
  int paid=__state==null?0:__state.observedPaid;
  if(!DarkCuisineFoodCases.Complete(__instance,__0,__state,__runOriginal,paid,__state!=null&&__state.paymentKnown))return;
  DarkCuisineBulkSalePatch.MarkSingleSale(__0);
  if(!__state.test)RecordSale(__instance,__state.item);
 }
 static System.Exception Finalizer(DarkCuisineFoodCases.SaleAttempt __state,System.Exception __exception){DarkCuisineFoodCases.EndSingle(__state);return __exception;}
 public static void RecordSale(PlayerStore __instance,string __state){
  DarkCuisineStoryEvents.RecordSale(__instance,__state);
  DarkCuisineOriginalEvents.RecordSale(__instance,__state);
  DarkCuisineMelonDoorNote.RecordSale(__instance,__state);
  if(string.IsNullOrEmpty(__state))return;
  bool dark=DarkCuisineClassification.IsDark(__state);
  bool normal=DarkCuisineExperiments.IsFood(__state)&&!dark||__state=="dark_cuisine_fruit_milk"||__state=="dark_cuisine_cheese_soup"||DarkCuisineWatermelon.IsWatermelon(__state);
  foreach(var r in DarkCuisineRecipes.recipes)if(__state=="dc_food_"+r.id&&!dark){normal=true;break;}
  if(!dark&&!normal)return;
  try{DarkCuisineFoodReactions.Record(__instance,__state);}catch(System.Exception e){Debug.LogWarning("[DarkCuisine] Meal reaction: "+e.Message);}
  DarkCuisineHistory.RecordSale(__instance,__state);
  try{string key=dark?"sales_dark":"sales_normal";int count=ModHelper.GetModDataInt("dark.cuisine.merchant",key,0);ModHelper.SetModDataInt("dark.cuisine.merchant",key,count+1);if(DarkCuisineClassification.IsHappy(__state)){int happy=ModHelper.GetModDataInt("dark.cuisine.merchant","happy_sales",0);ModHelper.SetModDataInt("dark.cuisine.merchant","happy_sales",happy+1);DarkCuisineGuestDependency.RecordSale(__instance,__state);}}
  catch(System.Exception e){Debug.LogWarning("DarkCuisine sale record: "+e.Message);}
 }
}


