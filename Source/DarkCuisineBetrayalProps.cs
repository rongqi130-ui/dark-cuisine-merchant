using System;
using UnityEngine;

// Reported vendors leave a visible junk prop inside the shop inventory.
// Story only: no cash, no risk, no customer changes. The prop is a plain
// removable item the player can inspect, move, sell, drop as garbage —
// and cook into dark cuisine via the recipe keys below (rotten_veg / spice / wood).
// Icons come from Textures/Items/dc_betray_prop_*.png; replace the file to change art.
public static class DarkCuisineBetrayalProps {
 const string ModId="dark.cuisine.merchant";
 public sealed class Prop {public string id,name,icon,key,description;
  public Prop(string i,string n,string k,string d){id="dc_betray_prop_"+i;name=n;icon=id;key=k;description=d;}}

 // Index-aligned with the vendor arrays in DarkCuisineStoryEvents and DarkCuisineBetrayalVisits.
 public static readonly Prop[] Props={
  new Prop("sign","被转反的招牌","wood","报复痕迹｜有人把门口的招牌转了个方向冲着墙，板上留着一圈油手印。木料，可作黑暗料理食材或当垃圾清理。"),
  new Prop("veg","一筐烂菜叶","rotten_veg","报复痕迹｜门槛上多出来的一筐烂菜叶，蔫得发黑。烂菜叶，可作黑暗料理食材或当垃圾清理。"),
  new Prop("spice","撒落的香料","spice","报复痕迹｜一小把来路不明的香料撒在门口。香料，可作黑暗料理食材或当垃圾清理。"),
  new Prop("water","画了笑脸的水渍板","wood","报复痕迹｜门板上被泼了水，还画了个歪歪扭扭的笑脸。木料，可作黑暗料理食材或当垃圾清理。"),
  new Prop("crate","堵门的空货箱","wood","报复痕迹｜空货箱堆在门口堵了半扇门。木料，可作黑暗料理食材或当垃圾清理。")};

 public static void Register(ModItemDirectory dir){
  if(dir==null)return;
  foreach(var p in Props){var captured=p;dir.Add(p.id,()=>Create(dir,captured));}
 }
 static GameItem Create(ModItemDirectory dir,Prop p){
  var item=dir.Empty().SetName(p.name).SetSpriteAndShape("Items/items_food","small_raw_meat");
  item.useSpriteFromMod=true;item.SetSprite(ModId,p.icon);
  item.unitValue=0;item.shortDescription=p.description;
  return item;
 }
 // Recipe key lookup used by DarkCuisineRecipes.Matches. Wood is shared by the three wooden props.
 public static bool Matches(GameItem item,string key){
  if(item==null||item.identifier==null)return false;
  foreach(var p in Props)if(p.key==key&&p.id==item.identifier)return true;
  return false;
 }
 // StoryEvents queues one prop per successful report; delivery retries like counter letters.
 // Returns true only when the prop actually sits inside the shop inventory.
 public static bool TryDeliver(int index){
  var entry=EmporiumEntry.Instance;if(entry==null||entry.invElement==null)return false;
  if(index<0||index>=Props.Length)index=0;
  var tx=new DarkCuisineTransaction();bool committed=false;
  try{
   var item=ItemSpawner.Spawn(Props[index].id);if(item==null)return false;
   tx.Own(item);ModHelper.SetItemOwnerShip(item,true);
   if(!tx.Insert(entry.invElement,item))return false;
   tx.Commit();committed=true;
   try{DarkCuisineHistory.Add("报复的痕迹留在了店里："+Props[index].name+"。可当垃圾清理，也可作黑暗料理食材。");}
   catch(Exception e){Debug.LogWarning("[DarkCuisine] Delivered prop log: "+e.Message);}
   return true;
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Betrayal prop: "+e.Message);return committed;}
  finally{if(!committed&&!tx.Rollback())Debug.LogWarning("[DarkCuisine] Prop rollback conflict; inspect inventory before retry.");}
 }
 // F9 developer grant: drop one prop into the shop inventory without the report flow.
 public static bool GrantTest(int index,out string message){
  var entry=EmporiumEntry.Instance;
  if(entry==null||entry.invElement==null){message="请先进入店铺存档。";return false;}
  if(index<0||index>=Props.Length){message="未知道具。";return false;}
  GameItem item=null;bool placed=false;
  try{
   item=ItemSpawner.Spawn(Props[index].id);
   if(item==null){message="道具尚未加载。";return false;}
   ModHelper.SetItemOwnerShip(item,true);
   if(!GraphUtils.CanAccept(entry.invElement,item)){item.Destroy();message="库存空间不足，未放入。";return false;}
   if(GraphUtils.TryAcceptAll(entry.invElement,item,-1)!=0){if(item.parentInventory==null)item.Destroy();message="放入失败，未放入。";return false;}
   placed=true;message="F9 已获取报复道具「"+Props[index].name+"」×1，放入店铺库存。";return true;
  }catch(Exception e){Debug.LogWarning("[DarkCuisine F9] Betrayal prop grant: "+e);if(item!=null&&!placed&&item.parentInventory==null)item.Destroy();message="获取异常，请检查库存。";return false;}
 }
}
