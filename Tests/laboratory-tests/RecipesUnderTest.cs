using System;using UnityEngine;
public static class DarkCuisineRecipes {
 public class Recipe {public string id,name,icon,description;public string[] ingredients;public Recipe(string i,string n,string k,string d,params string[] a){id=i;name=n;icon=k;description=d;ingredients=a;}}
 public class Supply {public string id,name;public int price;public Supply(string i,string n,int p){id=i;name=n;price=p;}}
 public static readonly Supply[] supplies={
  new Supply("bun","汉堡胚",8),new Supply("patty","上等肉排",50),new Supply("box","包装盒",3),new Supply("vegetable","蔬菜",8),new Supply("mushroom","食用蘑菇",10),new Supply("noodle","面条",8),new Supply("sauce","酱料",5),new Supply("rice","米饭",7),new Supply("fruit","营养果",15),new Supply("sugar","糖",3),new Supply("can","空罐",4),new Supply("concentrate","快乐水浓缩液",20),new Supply("cup","饮料杯",3)};
 public static readonly Recipe[] recipes={
  new Recipe("fried_rice","蔬菜炒饭","dc_fried_rice","料理成品｜用米饭与蔬菜炒制。","rice","vegetable"),
  new Recipe("vegetable_soup","蔬菜汤","dc_vegetable_soup","料理成品｜用蔬菜和水熬制。","vegetable","bottled_water"),
  new Recipe("meat_skewer","烤肉串","dc_meat_skewer","料理成品｜生肉和调味酱烤制。","meat","sauce"),
  new Recipe("baked_mushroom","烤蘑菇","dc_baked_mushroom","料理成品｜蘑菇烘烤至熟。","mushroom","sauce"),
  new Recipe("meat_can","肉罐头","dc_meat_can","料理成品｜将生肉加工装罐。","meat","can"),
  new Recipe("fruit_can","水果罐头","dc_fruit_can","料理成品｜营养果加糖装罐。","fruit","sugar","can"),
  new Recipe("milk_jelly","牛奶冻","dc_milk_jelly","料理成品｜牛奶和糖制成。","processed_milk","sugar"),
  new Recipe("fizzy_drink","果味汽饮","dc_fizzy_drink","料理成品｜果汁与瓶装水调制。","processed_juice","bottled_water","cup"),
  new Recipe("rat_fried_rice","特制炒饭","dc_rat_fried_rice","正常料理｜肉馅与米饭、蔬菜炒香。","rice","rat_mince","vegetable"),
  new Recipe("rat_skewer","特制肉串","dc_rat_skewer","正常料理｜肉馅调味后烤制的肉串。","rat_mince","sauce"),
  new Recipe("mystery_soup","神秘蘑菇汤","dc_mystery_soup","正常料理｜蘑菇与肉馅熬制的鲜汤。","mushroom","rat_mince","bottled_water"),
  new Recipe("happy_jelly","快乐牛奶冻","dc_happy_jelly","快乐料理｜牛奶冻里掺入快乐水浓缩液。","processed_milk","sugar","concentrate"),
  new Recipe("boiled_burger","水煮汉堡","dc_boiled_burger","黑暗料理｜将整份汉堡水煮，面包湿软，汤中漂着碎屑。","food_burger","bottled_water"),
  new Recipe("boiled_rat_burger","肉饼水煮堡","dc_boiled_rat_burger","黑暗料理｜生肉汉堡浸在油腻的汤里。","food_special_burger","bottled_water"),
  new Recipe("soup_bread","浓汤泡面包","dc_soup_bread","黑暗料理｜面包浸在可疑肉汤里。","bun","rat_soup"),
  new Recipe("scrap_can","大杂烩罐头","dc_scrap_can","黑暗料理｜将肉馅和蔬菜混合装罐。","rat_mince","vegetable","can"),
  new Recipe("burnt_rice","黑锅焦饭","dc_burnt_rice","黑暗料理｜肉馅和米饭烘烤过度，表面焦黑。","rice","rat_mince","sauce"),
  new Recipe("soaked_pudding","快乐浸泡布丁","dc_soaked_pudding","快乐料理｜制成后的布丁再次加入快乐水浓缩液。","food_fruit_pudding","concentrate"),
  new Recipe("burger","肉排汉堡","dc_burger","料理成品｜汉堡胚夹着上等肉排。","bun","patty","box"),
  new Recipe("cheeseburger","奶酪汉堡","dc_cheeseburger","料理成品｜肉排与奶酪的组合。","bun","patty","processed_cheese","box"),
  new Recipe("meat_stew","暖心肉汤","dc_meat_stew","料理成品｜生肉和蔬菜熬成的热汤。","meat","vegetable","bottled_water"),
  new Recipe("mushroom_soup","蘑菇浓汤","dc_mushroom_soup","料理成品｜用蘑菇与牛奶熬制。","mushroom","processed_milk","bottled_water"),
  new Recipe("pasta","肉酱面","dc_pasta","料理成品｜肉酱与面条。","noodle","meat","sauce"),
  new Recipe("cheese_rice","芝士烤饭","dc_cheese_rice","料理成品｜奶酪与蔬菜烤饭。","rice","processed_cheese","vegetable"),
  new Recipe("fruit_pudding","营养果布丁","dc_fruit_pudding","料理成品｜营养果、牛奶和糖制作。","fruit","processed_milk","sugar"),
  new Recipe("special_burger","招牌特制汉堡","dc_special_burger","正常料理｜自制肉饼搭配面包和酱料。","bun","rat_patty","sauce","box"),
  new Recipe("special_pasta","招牌肉酱面","dc_special_pasta","正常料理｜肉馅炒成浓酱，拌入面条。","noodle","rat_mince","sauce"),
  new Recipe("mixed_can","混合肉罐头","dc_mixed_can","正常料理｜肉块与肉馅混合烹煮后装罐。","meat","rat_mince","can"),
  new Recipe("happy_drink","快乐特饮","dc_happy_drink","黑心料理｜添加了来源不明的快乐水浓缩液。","processed_juice","concentrate","cup"),
  new Recipe("happy_pudding","快乐布丁","dc_happy_pudding","黑心料理｜加了快乐水浓缩液的甜品。","processed_milk","sugar","concentrate")};
 public static bool IsIcon(string key){foreach(var r in recipes)if(r.icon==key)return true;return false;}
 public static void Register(ModItemDirectory dir){
  foreach(var supply in supplies){var x=supply;dir.Add("dc_ing_"+x.id,()=>CreateSupply(dir,x));}
  foreach(var recipe in recipes){var x=recipe;dir.Add("dc_food_"+x.id,()=>CreateFood(dir,x));}
 }
 public static string SupplyTemplate(Supply s){return s.id=="concentrate"||s.id=="cup"||s.id=="sauce"?"items_food_juice":s.id=="can"?"cup_noodle":"small_raw_meat";}
 public static string RecipeTemplate(Recipe r){return (r.id=="happy_drink"||r.id=="fizzy_drink")?"items_food_juice":r.id=="burger"||r.id=="cheeseburger"||r.id=="special_burger"?"small_raw_meat":"cup_noodle";}
 public static string ProcessName(Recipe r){if(r.id=="boiled_burger"||r.id=="boiled_rat_burger"||r.id=="soup_bread")return "水煮";if(r.id=="scrap_can")return "混合装罐";if(r.id=="burnt_rice")return "烘烤";if(r.id=="soaked_pudding")return "浸泡";if(r.id=="burger"||r.id=="cheeseburger"||r.id=="special_burger")return "组装";if(r.id=="meat_stew"||r.id=="mushroom_soup")return "熬煮";if(r.id=="pasta"||r.id=="special_pasta")return "煮制";if(r.id=="cheese_rice")return "烘烤";if(r.id=="mixed_can")return "混合装罐";if(r.id=="happy_drink"||r.id=="fizzy_drink")return "调制";if(r.id=="fried_rice"||r.id=="rat_fried_rice")return "炒制";if(r.id=="vegetable_soup"||r.id=="mystery_soup")return "熬煮";if(r.id=="meat_can"||r.id=="fruit_can")return "装罐";if(r.id=="meat_skewer"||r.id=="rat_skewer"||r.id=="baked_mushroom")return "烘烤";return "凝制";}
 public static GameItem CreateProcessed(ModItemDirectory dir,string name,string description){var item=dir.Empty().SetName(name).SetSpriteAndShape("Items/items_food","small_raw_meat");item.useSpriteFromMod=true;item.SetSprite("dark.cuisine.merchant",name=="肉馅"?"dc_ing_rat_mince":"dc_ing_rat_patty");item.unitValue=DarkCuisinePricing.BaseValue(name=="肉馅"?"dc_ing_rat_mince":"dc_ing_rat_patty");item.shortDescription="加工半成品｜"+description;item.SetGameItemType("FOOD");FoodItemHelper.InitFoodItem(item,300,false,false);return item;}
 public static GameItem CreateStation(ModItemDirectory dir){
  GameItem item=dir.Empty().SetName("料理工作台").SetSpriteAndShape("Items/items_food","cup_noodle");
  item.SetShape(new GridShapeBuilder().SetDataFill(4,3,1));
  item.useSpriteFromMod=true;item.SetSprite("dark.cuisine.merchant","dc_kitchen_station_large");
  item.unitValue=120;item.shortDescription="料理设备｜双击打开常规制作、料理研发或研发图鉴。自动从店铺及自有容器取用未收藏、未锁定的自有材料；研发成功解锁隐藏菜谱。";
  var manager=CraftingHelper.InitCraftingTable(item);
  // Keep native storage slots for recovering old items, with no native recipes.
  return item;
 }
 static void AddNativeRecipe(CraftingRecipeManager manager,string title,string result,string[] ingredients){
  var craft=new CraftingRecipe(title);craft.customName=title;
  if(result.StartsWith("dark_cuisine_"))craft.SetDescription("基础价值 "+DarkCuisinePricing.BaseValue(result)+"；出售基础风险 +"+DarkCuisinePenalty.RiskPerUnit(result)+"。实际成交价以交易页面为准。");
  foreach(var ingredient in ingredients){string required=ingredient;craft.AddMaterial(Name(required),1,item=>Matches(item,required));}
  craft.SetCraftingConstantFunc(result,1);KitchenCraftSafety.Register(craft,result);manager.AddRecipe(craft);
 }
 public static void GiveStation(DarkCuisineMenu menu){try{var entry=EmporiumEntry.Instance;if(entry==null||entry.invElement==null){menu.SetStatus("请先进入存档。");return;}var item=ItemSpawner.Spawn("dc_kitchen_station");if(item==null){menu.SetStatus("工作台尚未加载。");return;}ModHelper.SetItemOwnerShip(item,true);if(!GraphUtils.CanAccept(entry.invElement,item)){item.Destroy();menu.SetStatus("库存空间不足。");return;}if(GraphUtils.TryAcceptAll(entry.invElement,item,-1)!=0){if(item.parentInventory==null)item.Destroy();menu.SetStatus("放入工作台失败。");return;}menu.SetStatus("工作台已放入库存，双击打开自选配料工作台。");}catch(System.Exception e){menu.SetStatus("工作台获取异常，请检查库存。");Debug.LogWarning("DarkCuisine station: "+e);}}
 static GameItem CreateSupply(ModItemDirectory dir,Supply s){var i=dir.Empty().SetName(s.name).SetSpriteAndShape("Items/items_food",SupplyTemplate(s));i.useSpriteFromMod=true;i.SetSprite("dark.cuisine.merchant","dc_ing_"+s.id);i.unitValue=s.price;i.shortDescription="料理原料｜黑暗料理商采购材料。";return i;}
 static GameItem CreateFood(ModItemDirectory dir,Recipe r){var i=dir.Empty().SetName(r.name).SetSpriteAndShape("Items/items_food",RecipeTemplate(r));i.useSpriteFromMod=true;i.SetSprite("dark.cuisine.merchant",r.icon);i.unitValue=DarkCuisinePricing.BaseValue("dc_food_"+r.id);i.shortDescription=r.description;i.SetGameItemType("FOOD");FoodItemHelper.InitFoodItem(i,500,false,false);if(DarkCuisineClassification.IsDark("dc_food_"+r.id))DarkCuisineClassification.Mark(i);return i;}
 internal static string Name(string id){if(id=="food_burger")return "肉排汉堡";if(id=="food_special_burger")return "招牌特制汉堡";if(id=="food_fruit_pudding")return "营养果布丁";if(id=="rat_soup")return "特制肉汤";if(id=="rat_mince")return "肉馅";if(id=="rat_patty")return "肉饼";if(id=="meat")return "生肉";if(id=="rat")return "生肉";if(id=="processed_cheese")return "奶酪";if(id=="processed_milk")return "牛奶";if(id=="processed_juice")return "果汁";if(id=="bottled_water")return "满瓶净水";foreach(var s in supplies)if(s.id==id)return s.name;return id;}
 public static void DrawRecipes(DarkCuisineMenu menu){GUILayout.Space(8);GUILayout.Label("更多料理（材料从自己库存中取用）");foreach(var r in recipes){GUILayout.Label(r.name+"："+string.Join(" + ",System.Array.ConvertAll(r.ingredients,Name)));if(GUILayout.Button("制作「"+r.name+"」"))Craft(menu,r);}}
 public static void DrawSupplies(DarkCuisineMenu menu){GUILayout.Label("测试材料：点击直接获取，不扣信用点。");foreach(var supply in supplies){if(GUILayout.Button("获取"+supply.name+" ×1"))Buy(menu,supply);}foreach(var supply in new[]{new Supply("rat_mince","肉馅",0),new Supply("rat_patty","肉饼",0)})if(GUILayout.Button("获取"+supply.name+" ×1"))Buy(menu,supply);}
 internal static bool Matches(GameItem item,string id){if(item==null||id==null)return false;if(id=="bottled_water")return DarkCuisineWater.IsIngredient(item);if(id.StartsWith("food_"))return item.identifier=="dc_"+id;if(id=="rat_soup")return item.identifier=="dark_cuisine_rat_soup";if(id=="fruit")return item.identifier=="nutrifruit"||item.identifier=="dc_ing_fruit";if(id=="rat")return DarkCuisineRat.IsRat(item);if(id=="meat"){return DarkCuisineRat.IsRat(item);}return item.identifier==(id.StartsWith("processed_")||id=="bottled_water"?id:"dc_ing_"+id);}
 static void Buy(DarkCuisineMenu menu,Supply s){try{var e=EmporiumEntry.Instance;if(e==null||e.invElement==null){menu.SetStatus("请先进入存档。");return;}var item=ItemSpawner.Spawn("dc_ing_"+s.id);if(item==null){menu.SetStatus("材料尚未加载。");return;}ModHelper.SetItemOwnerShip(item,true);if(!GraphUtils.CanAccept(e.invElement,item)){item.Destroy();menu.SetStatus("库存空间不足，未扣款。");return;}if(GraphUtils.TryAcceptAll(e.invElement,item,-1)!=0){if(item.parentInventory==null)item.Destroy();menu.SetStatus("放入失败，未扣款。");return;}menu.SetStatus("已获取测试材料："+s.name);}catch(System.Exception ex){menu.SetStatus("采购异常，请检查库存和余额。");Debug.LogWarning("DarkCuisine purchase: "+ex);}}
 static void Craft(DarkCuisineMenu menu,Recipe r){try{var e=EmporiumEntry.Instance;if(e==null||e.invElement==null){menu.SetStatus("请先进入存档。");return;}var inv=e.invElement;var chosen=new System.Collections.Generic.List<GameItem>();foreach(string need in r.ingredients){GameItem found=null;foreach(var item in inv.childItems){if(item==null||!GeneralHelper.IsItemOwned(item)||ItemPinHelper.IsPinned(item)||!Matches(item,need))continue;int used=0;foreach(var previous in chosen)if(previous==item)used++;if(item.unitCount>used){found=item;break;}}if(found==null){menu.SetStatus("材料不足：需要未收藏的"+Name(need)+"。");return;}chosen.Add(found);}var product=ItemSpawner.Spawn("dc_food_"+r.id);if(product==null){menu.SetStatus("料理尚未加载。");return;}ModHelper.SetItemOwnerShip(product,true);if(!GraphUtils.CanAccept(inv,product)){product.Destroy();menu.SetStatus("库存空间不足，材料未消耗。");return;}if(GraphUtils.TryAcceptAll(inv,product,-1)!=0){if(product.parentInventory==null)product.Destroy();menu.SetStatus("放入失败，材料未消耗。");return;}foreach(var item in chosen){item.SetAmount(item.unitCount-1);if(item.unitCount<=0)item.Destroy();}menu.SetStatus("制作完成："+r.name);}catch(System.Exception ex){menu.SetStatus("制作异常，请检查库存。");Debug.LogWarning("DarkCuisine craft: "+ex);}}
}


