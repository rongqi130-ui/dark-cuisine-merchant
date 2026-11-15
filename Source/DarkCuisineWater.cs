using System;

// Only called on newly spawned mod supplies; never refill existing player bottles.
public static class DarkCuisineWater {
 public static void PrepareNew(GameItem item){
  if(item==null||item.identifier!="bottled_water")return;
  WaterHelper.AddWater(item,0,-1,true,10000,10000,true);
  SpriteHelper.UpdateWaterContainerSprite(item);
  if(!IsIngredient(item))throw new InvalidOperationException("Bottled cooking water could not be filled");
 }
 public static bool IsIngredient(GameItem item){
  return item!=null&&item.identifier=="bottled_water"&&WaterHelper.IsFull(item)&&WaterHelper.GetWaterPurity(item)>=9990;
 }
}
