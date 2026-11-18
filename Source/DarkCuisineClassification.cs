using HarmonyLib;
using System.Collections.Generic;

// Private classification: retain the game's FOOD type for inventory and cooking compatibility.
public static class DarkCuisineClassification {
 public const string Tag = "DC_DARK_CUISINE";
 static readonly HashSet<string> DarkFoods = new HashSet<string> {
  "dc_food_boiled_burger", "dc_food_boiled_rat_burger", "dc_food_soup_bread", "dc_food_scrap_can",
  "dc_food_burnt_rice", "dc_food_soaked_pudding",  
    "dc_food_happy_drink", "dc_food_happy_pudding",
  "dc_food_happy_jelly",
  "dc_food_rotten_stew", "dc_food_spiced_skewer", "dc_food_wood_bread"
 };
 public static bool IsDark(string id) { return id != null && (DarkFoods.Contains(id)||DarkCuisineExperiments.IsDark(id)); }
 public static bool IsHappy(string id){return DarkCuisineExperiments.IsHappy(id)||id=="dc_food_happy_drink"||id=="dc_food_happy_pudding"||id=="dc_food_happy_jelly"||id=="dc_food_soaked_pudding";}
 public static void Mark(GameItem item) {
  if(item==null)return;
  item.EnableTag(Tag, true);
  if(item.shortDescription==null)item.shortDescription="黑暗料理";
  else if(!item.shortDescription.StartsWith("黑暗料理｜"))item.shortDescription="黑暗料理｜"+item.shortDescription;
 }
 public static bool AllowVanillaCrimeCheck(GameItem item) { return item==null || !IsDark(item.identifier); }
}

// These checks are scoped to dark-cuisine products only. Other goods keep vanilla rules.
[HarmonyPatch(typeof(SecData), "CheckSoldContraband")]
public static class DarkCuisineContrabandIsolation { static bool Prefix(GameItem __0) { return DarkCuisineClassification.AllowVanillaCrimeCheck(__0); } }
[HarmonyPatch(typeof(SecData), "CheckSoldEndangermentItem")]
public static class DarkCuisineEndangermentIsolation { static bool Prefix(GameItem __0) { return DarkCuisineClassification.AllowVanillaCrimeCheck(__0); } }
[HarmonyPatch(typeof(SecData), "CheckSoldDirtyWater")]
public static class DarkCuisineDirtyWaterIsolation { static bool Prefix(GameItem __0) { return DarkCuisineClassification.AllowVanillaCrimeCheck(__0); } }
[HarmonyPatch(typeof(SecData), "CheckSoldChem")]
public static class DarkCuisineChemIsolation { static bool Prefix(GameItem __0) { return DarkCuisineClassification.AllowVanillaCrimeCheck(__0); } }
