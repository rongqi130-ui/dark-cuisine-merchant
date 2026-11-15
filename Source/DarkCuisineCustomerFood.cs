using HarmonyLib;
using System;

// Returning dependent guests ask for their specific mod meal; all other customers keep their existing preferences.
public static class DarkCuisineCustomerFood {
 public static bool IsExclusiveCustomer(string id){
  return !string.IsNullOrEmpty(id)&&id.StartsWith("dc_happy_return_",StringComparison.Ordinal);
 }
 public static bool IsFinishedFood(string id){
  if(DarkCuisineExperiments.IsFood(id)||DarkCuisineWatermelon.IsWatermelon(id))return true;
  if(id=="dark_cuisine_rat_soup"||id=="dark_cuisine_fruit_milk"||id=="dark_cuisine_cheese_soup")return true;
  if(string.IsNullOrEmpty(id))return false;
  foreach(var recipe in DarkCuisineRecipes.recipes)if(id=="dc_food_"+recipe.id)return true;
  return false;
 }
}

[HarmonyPatch(typeof(StoreClient),"IsClientBuyingThisItem",new Type[]{typeof(GameItem),typeof(bool)})]
public static class DarkCuisineCustomerFoodPatch {
 static void Postfix(StoreClient __instance,GameItem __0,ref bool __result){
  if(__result&&__instance!=null&&DarkCuisineCustomerFood.IsExclusiveCustomer(__instance.identifier)&&
     (__0==null||!DarkCuisineCustomerFood.IsFinishedFood(__0.identifier)))__result=false;
 }
}
