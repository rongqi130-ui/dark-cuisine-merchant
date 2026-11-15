using System;
partial class Program {
 static void NativeMeat(){
  foreach(var id in new[]{"raw_meat","small_raw_meat","morsel","small_morsel",DarkCuisineRat.MorselId,DarkCuisineRat.MeatId}){
   Reset();var item=ItemSpawner.Spawn(id);EmporiumEntry.Instance.invElement.Put(item);
   Check(DarkCuisineRecipes.Matches(item,"rat")&&DarkCuisineRecipes.Matches(item,"meat"),"all native and legacy meat accepted "+id);
   item.ModifyTag("MEAT_TYPE_TAG",t=>t.Enable().SetString("ANIMAL_RAT"),false);
   Check(DarkCuisineRecipes.Matches(item,"meat"),"rat farm tag does not exclude normal recipes "+id);
   string error;Check(DarkCuisineKitchen.TryProduce("dc_ing_rat_mince",new[]{"rat"},1,out error)&&Count(id)==0&&Count("dc_ing_rat_mince")==1,"native meat consumed into mince "+id);
  }
  Check(DarkCuisineExperiments.Main("rat").item=="morsel","research gives native meat");
  foreach(var id in new[]{"dark_cuisine_rat_soup","dc_food_special_burger","dc_food_special_pasta","dc_food_mixed_can","dc_food_rat_fried_rice","dc_food_rat_skewer","dc_food_mystery_soup","dc_lab_food_cheese_rat_steak"})Check(!DarkCuisineClassification.IsDark(id),"normal meat cooking not dark "+id);
  Check(DarkCuisineClassification.IsDark("dc_food_boiled_rat_burger")&&DarkCuisineClassification.IsHappy("dc_lab_food_happy_rat_steak"),"unusual method and additive retain effects");
 }
}

