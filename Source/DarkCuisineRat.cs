// Legacy item IDs remain loadable only. All new acquisition uses native meat.
// IsRat is a historical recipe API alias for any supported raw meat.
public static class DarkCuisineRat {
 public const string MorselId="dc_ing_rat_morsel";
 public const string MeatId="dc_ing_rat_meat";
 public static bool IsRat(GameItem item){
  return item!=null&&IsMeatId(item.identifier);
 }
 public static bool IsMeatId(string id){return id==MorselId||id==MeatId||id=="raw_meat"||id=="small_raw_meat"||id=="morsel"||id=="small_morsel";
 }
 public static GameItem Create(ModItemDirectory dir,bool morsel){
  var item=dir.Empty().SetName(morsel?"生肉（旧材料）":"生肉（旧材料）").SetSpriteAndShape("Items/items_food","small_raw_meat");
  item.useSpriteFromMod=false;item.unitValue=morsel?15:65;
  item.shortDescription="旧版兼容材料｜可直接按生肉用于所有肉类配方。";item.SetGameItemType("FOOD");

  FoodItemHelper.InitFoodItem(item,morsel?250:550,false,true);return item;
 }
}
