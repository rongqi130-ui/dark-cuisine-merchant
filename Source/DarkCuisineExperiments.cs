using System;
using System.Collections.Generic;
using UnityEngine;

// Stable IDs and the same material match keys as the existing kitchen.
public static partial class DarkCuisineExperiments {
 public const string Mod="dark.cuisine.merchant",FailedItem="dc_lab_failed_sample";
 public const float SuccessRate=.70f;
 public const int GuaranteedAfterFailures=3;
 public sealed class Ingredient {public string key,item,name;public Ingredient(string k,string i,string n){key=k;item=i;name=n;}}
 public sealed class Definition {
  public string id,mainItem,auxItem,method,item,recipe,name,kind,icon,template,hint,description,reaction;public string[] needs;public int value,risk,severity;public bool dependency;public float successRate=SuccessRate;
  public Definition(string id,string main,string aux,string method,string name,string kind,int price,int risk,int severity,string icon,string template,string hint,string reaction,params string[] needs){this.id=id;mainItem=Main(main).item;auxItem=Aux(aux).item;this.method=method;item="dc_lab_food_"+id;recipe="lab_recipe_"+id;this.name=name;this.kind=kind;value=price;this.risk=risk;this.severity=severity;dependency=kind=="快乐料理";this.icon=icon;this.template=template;this.hint=hint;this.reaction=reaction;this.needs=needs;description=kind+"｜实验室发现的"+name+"。使用"+Process(method)+"工艺。";}
 }
 public static readonly Ingredient[] Mains={new Ingredient("rat","morsel","生肉"),new Ingredient("patty","dc_ing_patty","肉排"),new Ingredient("rice","dc_ing_rice","米饭"),new Ingredient("noodle","dc_ing_noodle","面条"),new Ingredient("processed_milk","processed_milk","牛奶"),new Ingredient("processed_juice","processed_juice","果汁"),new Ingredient("bun","dc_ing_bun","汉堡胚"),new Ingredient("vegetable","dc_ing_vegetable","蔬菜")};
 public static readonly Ingredient[] Auxiliaries={new Ingredient("mushroom","dc_ing_mushroom","蘑菇"),new Ingredient("processed_cheese","processed_cheese","奶酪"),new Ingredient("sauce","dc_ing_sauce","酱料"),new Ingredient("sugar","dc_ing_sugar","糖"),new Ingredient("concentrate","dc_ing_concentrate","快乐水浓缩液")};
 public static readonly string[] Methods={"boil","roast","soak"};
 public static readonly Definition[] Definitions={
  new Definition("grey_fungus_soup","rat","mushroom","boil","灰菌肉汤","黑暗料理",55,2,1,"dc_mystery_soup","cup_noodle","肉类和菌类似乎可以产生奇怪的反应。","老板，这汤怎么还会冒绿色的泡泡？","rat","mushroom","bottled_water"),
  new Definition("cheese_rat_steak","rat","processed_cheese","roast","芝士肉排","正常料理",68,0,0,"dc_special_burger","small_raw_meat","奶酪也许能裹住某种肉的味道。","奶酪裹着肉香，这份火候正好。","rat","processed_cheese"),
  new Definition("caramel_steak","patty","sugar","roast","焦糖肉排","正常料理",85,0,0,"dc_ing_patty","small_raw_meat","甜味调料可能改变肉类的口感。","外面是甜的，里面是肉。这个组合居然不错。","patty","sugar"),
  new Definition("charred_sauce_rice","rice","sauce","roast","焦酱烤饭","黑暗料理",20,1,0,"dc_burnt_rice","cup_noodle","米饭与浓酱在高温下会留下特别的香味。","这饭壳够脆，锅底是不是也一起盛进来了？","rice","sauce"),
  new Definition("mycelium_noodles","noodle","mushroom","boil","菌丝面","黑暗料理",39,1,0,"dc_special_pasta","cup_noodle","菌类与细长主食在水里有些相似。","这根是面条，还是蘑菇？我有点分不清。","noodle","mushroom","bottled_water"),
  new Definition("mushroom_milk_jelly","processed_milk","mushroom","soak","蘑菇奶冻","黑暗料理",45,1,0,"dc_milk_jelly","cup_noodle","奶香和菌香需要一次安静的融合。","我第一次见到长得像蘑菇的奶冻。","processed_milk","mushroom"),
  new Definition("happy_research_juice","processed_juice","concentrate","soak","快乐实验果饮","快乐料理",64,3,2,"dc_happy_drink","items_food_juice","某种浓缩添加物可能产生异常效果。","这饮料是什么配方？我明天还想来一瓶。","processed_juice","concentrate"),
  new Definition("mushroom_soaked_bun","bun","mushroom","boil","蘑菇泡胚","黑暗料理",39,1,0,"dc_soup_bread","cup_noodle","松软的主食也许会吸满菌汤。","面包喝饱了汤，我倒是不知道从哪儿下口了。","bun","mushroom","bottled_water"),
  new Definition("stretchy_vegetable_pie","vegetable","processed_cheese","roast","拉丝蔬菜饼","正常料理",52,0,0,"dc_cheese_rice","cup_noodle","蔬菜需要一点能把它们连起来的东西。","拉丝比我胳膊还长，不过蔬菜挺香。","vegetable","processed_cheese"),
  new Definition("happy_rat_steak","rat","concentrate","roast","快乐肉排","快乐料理",69,3,2,"dc_ing_rat_patty","small_raw_meat","特殊肉类与浓缩添加物的组合值得谨慎。","这肉味道怪，但我怎么还想再来一份？","rat","concentrate")
 };
 public static Ingredient Main(string key){return Array.Find(Mains,x=>x.key==key);}
 public static Ingredient Aux(string key){return Array.Find(Auxiliaries,x=>x.key==key);}
 public static string Process(string key){return key=="boil"?"水煮":key=="roast"?"烘烤":key=="soak"?"浸泡":"未知工艺";}
 public static Definition Find(string id){return Array.Find(Definitions,x=>x.id==id||x.item==id||x.recipe==id);}
 public static Definition Combination(string main,string aux,string method){var m=Main(main);var a=Aux(aux);return m==null||a==null?null:Array.Find(Definitions,x=>x.mainItem==m.item&&x.auxItem==a.item&&x.method==method);}
 public static bool IsFood(string id){return id==FailedItem||Find(id)!=null;}
 public static bool IsDark(string id){var d=Find(id);return d!=null&&d.kind!="正常料理";}
 public static bool IsHappy(string id){var d=Find(id);return d!=null&&d.dependency;}
 public static string[] Ingredients(string id){var d=Find(id);return d==null?null:d.needs;}
 public static string FoodName(string id){if(id==FailedItem)return "失败实验品";var d=Find(id);return d==null?null:d.name;}
 public static string Reaction(string id){if(id==FailedItem)return "这个实验结果……你确定要把它当菜端出来吗？";var d=Find(id);return d==null?null:d.reaction;}
 public static bool MatchesMaterialId(string output,string physical){var needs=Ingredients(output);if(needs==null)return false;foreach(string n in needs){if(physical==Physical(n))return true;if(n=="rat"&&(physical==DarkCuisineRat.MeatId||physical=="raw_meat"||physical=="small_raw_meat"||physical=="morsel"||physical=="small_morsel"))return true;}return false;}
 public static string Physical(string key){var m=Main(key);if(m!=null)return m.item;var a=Aux(key);if(a!=null)return a.item;return key=="bottled_water"?key:"dc_ing_"+key;}
 public static string[] Needs(string main,string aux,string method){if(Main(main)==null||Aux(aux)==null||Array.IndexOf(Methods,method)<0)return null;return method=="boil"?new[]{main,aux,"bottled_water"}:new[]{main,aux};}
 public static void RegisterItems(ModItemDirectory dir){foreach(var d in Definitions){var captured=d;dir.Add(d.item,()=>Create(dir,captured));}dir.Add(FailedItem,()=>Create(dir,null));}
 static GameItem Create(ModItemDirectory dir,Definition d){
  string name=d==null?"失败实验品":d.name,icon=d==null?"dc_burnt_rice":d.icon,template=d==null?"cup_noodle":d.template;
  var item=dir.Empty().SetName(name).SetSpriteAndShape("Items/items_food",template);
  // A native template remains usable even if mod artwork has not loaded yet.
  if(ModLoader.Mods!=null)foreach(var mod in ModLoader.Mods){if(mod==null||!mod.IsEnabled||mod.Manifest==null||mod.Manifest.ID!=Mod||mod.Sprites==null)continue;Sprite sprite;if(mod.Sprites.TryGetValue(icon,out sprite)&&sprite!=null){item.useSpriteFromMod=true;item.SetSprite(Mod,icon);}break;}
  item.unitValue=d==null?1:d.value;item.shortDescription=d==null?"实验产物｜无法稳定融合的样品。几乎没有销售价值。":d.description;item.SetGameItemType("FOOD");FoodItemHelper.InitFoodItem(item,d==null?50:400,false,false);if(d!=null&&IsDark(d.item))DarkCuisineClassification.Mark(item);return item;
 }
}
