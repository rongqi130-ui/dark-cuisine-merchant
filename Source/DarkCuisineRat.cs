// Independent rat ingredients. Vanilla rat-sourced meat remains usable for older saves.
public static class DarkCuisineRat {
 public const string MorselId="dc_ing_rat_morsel";
 public const string MeatId="dc_ing_rat_meat";
 public static bool IsRat(GameItem item){
  if(item==null)return false;
  if(item.identifier==MorselId||item.identifier==MeatId)return true;
  if(item.identifier!="raw_meat"&&item.identifier!="small_raw_meat"&&item.identifier!="morsel"&&item.identifier!="small_morsel")return false;
  var tag=item.GetTagReadonly("MEAT_TYPE_TAG");return tag!=null&&tag.GetString()=="ANIMAL_RAT";
 }
 public static GameItem Create(ModItemDirectory dir,bool morsel){
  var item=dir.Empty().SetName(morsel?"鼠肉（碎块）":"鼠肉（小块）").SetSpriteAndShape("Items/items_food",morsel?"morsel_small":"small_raw_meat");
  item.useSpriteFromMod=true;item.SetSprite("dark.cuisine.merchant","rat_meat");item.unitValue=morsel?15:65;
  item.shortDescription="料理原料｜来自老鼠的肉，可用于黑暗料理。";item.SetGameItemType("FOOD");
  item.ModifyTag("MEAT_TYPE_TAG",t=>t.Enable().SetString("ANIMAL_RAT"),false);
  FoodItemHelper.InitFoodItem(item,morsel?250:550,false,true);return item;
 }
}
