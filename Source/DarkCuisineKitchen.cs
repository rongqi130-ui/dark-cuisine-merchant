using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

// The original table remains available for recovering items left in its slots.
public static partial class DarkCuisineKitchen {
 sealed class Dish { public string name, output, process, description, category; public string[] ingredients; }
 static readonly List<Dish> dishes=new List<Dish>();
 static Dish selected; static int quantity=1; static GameItem station;
 static CustomUIWindow window; static CustomUIElement title,details,amount,notice,preview;
 // Shared workbench window position across the "常规制作" (this) and "料理研发/研发图鉴" (laboratory)
 // pages. A page switch preserves the player-dragged position; a true first open clears it back to centered.
 internal static Vector2? workbenchPosition;
 static readonly Dictionary<string,Sprite> icons=new Dictionary<string,Sprite>();
 static readonly string[] families={"汉堡","汤品","米饭","面食","烤物","罐头","奶冻","布丁","饮品","食材加工","汤泡面包","实验料理"};
 static string family;
 static readonly Dictionary<string,Dish> remembered=new Dictionary<string,Dish>();
 static CustomUIElement craftButton,recovery,progress,recommendation;
 static readonly Dictionary<string,string> rememberedMethods=new Dictionary<string,string>();
 sealed class IngredientView {public RectTransform container;public CustomUIElement label,count;}
 static readonly List<IngredientView> ingredientRows=new List<IngredientView>();
 internal static string RecipeRoot(string output){
  switch(output){case "dc_food_boiled_burger":return "dc_food_burger";case "dc_food_boiled_rat_burger":return "dc_food_special_burger";case "dc_food_soaked_pudding":return "dc_food_fruit_pudding";default:return output;}
 }
 static List<Dish> Methods(Dish dish){return dishes.FindAll(d=>RecipeRoot(d.output)==RecipeRoot(dish.output));}
 static void ChooseRecipe(Dish dish){string saved;Dish target=rememberedMethods.TryGetValue(RecipeRoot(dish.output),out saved)?dishes.Find(d=>d.output==saved):null;Select(target??dish);}

 static DarkCuisineCookingFeedback feedback;
 const string ModId="dark.cuisine.merchant";
 static bool Busy(){return feedback!=null&&feedback.Playing;}
 static bool Discovered(Dish d){return ModHelper.GetModDataInt(ModId,"cooked_"+d.output,0)>0;}
 static int Missing(Dish d){var needs=new Dictionary<string,int>();foreach(var id in d.ingredients){int n;needs.TryGetValue(id,out n);needs[id]=n+1;}int missing=0;foreach(var need in needs)missing+=Math.Max(0,need.Value-Count(need.Key));return missing;}
 static Dish Suggest(){Dish best=null;int score=int.MaxValue;foreach(var d in dishes){if(Discovered(d))continue;int n=Missing(d);if(n<score){best=d;score=n;}}return best;}
 static void Recommend(){if(Busy())return;var d=Suggest();if(d!=null){ChooseFamily(Family(d));Select(d);}}


 static string Family(Dish d){
  if(DarkCuisineExperiments.Find(d.output)!=null)return "实验料理";
  if(d.category=="食材加工")return "食材加工";
  string id=d.output;
  if(id.Contains("burger"))return "汉堡";if(id.Contains("bread"))return "汤泡面包";
  if(id.Contains("soup")||id.Contains("stew"))return "汤品";
  if(id.Contains("rice"))return "米饭";if(id.Contains("pasta"))return "面食";
  if(id.Contains("skewer")||id.Contains("baked_mushroom"))return "烤物";
  if(id.Contains("can"))return "罐头";if(id.Contains("jelly"))return "奶冻";
  if(id.Contains("pudding"))return "布丁";return "饮品";
 }
 static List<Dish> Variants(string group){return dishes.FindAll(d=>Family(d)==group);}
 static void Apply(Dish d){selected=d;family=Family(d);remembered[family]=d;rememberedMethods[RecipeRoot(d.output)]=d.output;}
 static void ChooseFamily(string name){
  if(Busy())return;
  var options=Variants(name);
  if(options.Count==0)return;
  if(feedback!=null)feedback.ClearStamp();
  Dish last;
  Apply(remembered.TryGetValue(name,out last)?options.Find(d=>d.output==last.output)??options[0]:options[0]);
  bookActionStatus=null;
  Refresh();
 }
 static string IngredientIcon(string id){if(id=="rotten_veg")return "dc_betray_prop_veg";if(id=="spice")return "dc_betray_prop_spice";if(id=="wood")return "dc_betray_prop_crate";if(id=="rat")return "morsel";if(id=="meat")return "morsel";if(id=="fruit")return "nutrifruit";if(id=="rat_soup")return "dark_cuisine_rat_soup";if(id.StartsWith("food_"))return "dc_"+id;return id.StartsWith("processed_")||id=="bottled_water"?id:"dc_ing_"+id;}
 static string Flavor(Dish d){if(d.process.Contains("煮")&&d.output.Contains("burger"))return "面包喝饱了汤，汉堡有了新的命运。";if(d.category=="快乐料理")return "客人惦记的，也许不只是味道。";if(d.category=="黑暗料理")return "香味很诚实，配方就不一定了。";if(d.process.Contains("切"))return "刀工到位，下一道菜就有着落。";return "认真做一份，今晚的招牌从这里开始。";}
 static void Add(string n,string o,string p,string c,params string[] ingredients){dishes.Add(new Dish{name=n,output=o,process=p,description="",category=c,ingredients=ingredients});}
 static void Catalog(){
  dishes.Clear();
  Add("肉馅","dc_ing_rat_mince","切碎","食材加工","rat");
  Add("肉饼","dc_ing_rat_patty","煎制","食材加工","rat_mince");
  Add("上等肉排","dc_ing_patty","煎制","食材加工","meat");
  Add("特制肉汤","dark_cuisine_rat_soup","熬煮","正常料理","rat","bottled_water");
  Add("奶香果饮","dark_cuisine_fruit_milk","调制","正常料理","processed_milk","processed_juice");
  Add("芝士肉汤","dark_cuisine_cheese_soup","熬煮","正常料理","meat","processed_cheese","bottled_water");
  foreach(var r in DarkCuisineRecipes.recipes){string id="dc_food_"+r.id;bool happy=r.id=="happy_drink"||r.id=="happy_pudding"||r.id=="happy_jelly"||r.id=="soaked_pudding";
   dishes.Add(new Dish{name=r.name,output=id,process=DarkCuisineRecipes.ProcessName(r),description=r.description,category=happy?"快乐料理":DarkCuisineClassification.IsDark(id)?"黑暗料理":"正常料理",ingredients=r.ingredients});}
  foreach(var e in DarkCuisineExperiments.Definitions)if(DarkCuisineExperiments.Unlocked(e.id))Add(e.name,e.item,DarkCuisineExperiments.Process(e.method),e.kind,e.needs);
 }
 static Sprite Icon(string id){Sprite cached;if(icons.TryGetValue(id,out cached)&&cached!=null)return cached;GameItem sample=null;try{sample=ItemSpawner.Spawn(id);if(sample==null)return null;DarkCuisineWater.PrepareNew(sample);var sprite=sample.useSpriteFromMod?CustomUIManager.Instance.GetModSprite(sample.spriteAtlasPath,sample.spritePath):RenderHandler.LoadFromAtlas(sample.spriteAtlasPath,sample.spritePath);if(sprite!=null)icons[id]=sprite;return sprite;}catch(Exception e){Debug.LogWarning("[DarkCuisine kitchen] icon: "+e.Message);return null;}finally{if(sample!=null&&sample.parentInventory==null)sample.Destroy();}}
 public static bool Open(GameItem item){
  return Open(item,false);
 }
 public static bool Open(GameItem item,bool preservePosition){
  if(item==null||item.identifier!="dc_kitchen_station"||!GeneralHelper.IsItemOwned(item)||CustomUIManager.Instance==null)return false;
  if(!preservePosition)workbenchPosition=null;
  try{DarkCuisineLaboratoryUI.Close();station=item;Catalog();Dish last;var first=remembered.TryGetValue(family??"汉堡",out last)?dishes.Find(d=>d.output==last.output):dishes.Find(d=>Family(d)=="汉堡");Apply(first??dishes[0]);quantity=1;Build();return true;}
  catch(Exception e){Debug.LogWarning("[DarkCuisine kitchen] open: "+e);return false;}
 }
 static void SetQuantity(int count){
  if(Busy())return;
  quantity=Math.Max(1,Math.Min(999,count));
  bookActionStatus=null;
  Refresh();
 }
 static void Maximum(){
  if(Busy()||selected==null)return;
  int low=0,high=999;
  while(low<high){
   int mid=(low+high+1)/2;
   if(Plan(selected,mid)!=null)low=mid;
   else high=mid-1;
  }
  if(low==0){
   bookActionStatus="可制作 0 份 · 请补齐至少一份的材料。";
   Refresh();
   return;
  }
  SetQuantity(low);
 }
 static bool HasRecovery(){if(station==null||station.children==null)return false;var queue=new Queue<GraphNodeStorage>(station.children);var seen=new HashSet<GraphNodeStorage>();while(queue.Count>0){var node=queue.Dequeue();if(node==null||!seen.Add(node))continue;if(node is GameItem)return true;if(node.children!=null)foreach(var child in node.children)queue.Enqueue(child);}return false;}
 static void Select(Dish d){if(Busy())return;if(feedback!=null)feedback.ClearStamp();Apply(d);bookActionStatus=null;Refresh();}
 static void Change(int n){SetQuantity(quantity+n);}
 static GameGridInventory Inventory(){var e=EmporiumEntry.Instance;return e==null?null:e.invElement;}
 // Walk only from the player's shop inventory. A pinned or non-owned container
 // protects its contents as well. The old workbench keeps its separate slots.
 static List<GameItem> Materials(){var result=new List<GameItem>();var root=Inventory();if(root==null)return result;var seen=new HashSet<GraphNodeStorage>();var queue=new Queue<GraphNodeStorage>();queue.Enqueue(root);
  while(queue.Count>0){var node=queue.Dequeue();if(node==null||!seen.Add(node))continue;var inv=node as GameInventory;if(inv!=null&&inv.IsRemoveLocked())continue;var item=node as GameItem;if(item!=null){if(item.identifier=="dc_kitchen_station"||!GeneralHelper.IsItemOwned(item)||ItemPinHelper.IsPinned(item))continue;if(item.parentInventory!=null&&item.MayRemove())result.Add(item);}var children=node.children;if(children!=null)foreach(var child in children)if(child!=null)queue.Enqueue(child);}
  return result;}
 static Dictionary<GameItem,int> Plan(Dish dish,int count){return dish==null?null:PlanMaterials(dish.ingredients,count);}
 static List<GameItem> refreshMaterials;
 static int Count(string need){long n=0;foreach(var item in refreshMaterials??Materials())if(DarkCuisineRecipes.Matches(item,need))n+=Math.Max(0,Math.Min(item.unitCount,item.MaxNumRemove()));return (int)Math.Min(int.MaxValue,n);}
 static void Refresh(){
  int complete=0;
  foreach(var dish in dishes)if(Discovered(dish))complete++;
  if(progress!=null)progress.SetText("料理图鉴 "+complete+" / "+dishes.Count+"  ·  从库存自动取料");
  RefreshBookNavigation();
  if(preview!=null)preview.SetSprite(Icon(selected.output));
  string hint=selected.output=="dc_food_boiled_burger"?"二次制作：先做肉排汉堡，再加净水水煮。":
   selected.output=="dc_food_boiled_rat_burger"?"二次制作：先做招牌特制汉堡，再加净水水煮。":
   selected.output=="dc_food_soaked_pudding"?"二次制作：先做营养果布丁，再加入浓缩液浸泡。":Flavor(selected);
  if(details!=null)details.SetText(hint);
  if(amount!=null)amount.SetText(quantity+" 份");
  RefreshBookStock(true);
 }

 internal static void RefreshVisibleBookStock(){
  if(window==null||!window.IsAlive||!window.IsVisible||selected==null||IsProducing)return;
  RefreshBookStock(false);
 }

 static void RefreshBookStock(bool updateRecommendation){
  if(selected==null||amountControls==null)return;
  refreshMaterials=Materials();
  try{
   if(updateRecommendation&&recommendation!=null)DarkCuisineUI.Enabled(recommendation,!Busy()&&Suggest()!=null);
   var required=new Dictionary<string,int>();
   foreach(var id in selected.ingredients){
    int previous;
    required.TryGetValue(id,out previous);
    required[id]=previous+quantity;
   }
   int index=0,missing=0;
   foreach(var pair in required){
    int available=Count(pair.Key);
    int lack=Math.Max(0,pair.Value-available);
    if(lack>0)missing++;
    if(index>=ingredientRows.Count)continue;
    var row=ingredientRows[index++];
    row.container.gameObject.SetActive(true);
    row.label.SetText(DarkCuisineRecipes.Name(pair.Key));
    row.count.SetText(pair.Value+" / "+available+(lack>0?" · 缺 "+lack:""));
    row.count.SetTextColor(lack>0?BookColor("#8b352b"):BookInk);
   }
   Place(amountControls,PageWidth+22,87+index*42,514,210);
   for(;index<ingredientRows.Count;index++)ingredientRows[index].container.gameObject.SetActive(false);

   bool busy=Busy();
   bool ready=missing==0&&Plan(selected,quantity)!=null;
   string label=busy?"正在"+selected.process+"…":ready?selected.process+" "+quantity+" 份":missing>0?"材料不足":"暂不可制作";
   craftButton.SetText(label);
   DarkCuisineUI.Enabled(craftButton,ready&&!busy);
   SkinBookButton(craftButton,true,primary:true);
   bookHint.SetText(busy?"本批次正在出餐":ready?"自动从库存取材，成品放回库存":
    missing>0?"请补齐上方缺少的材料":"请检查可用材料与库存状态");
   if(notice!=null)notice.SetText(busy?selected.process+"中… 本批 "+quantity+" 份":
    bookActionStatus??(ready?"材料齐全 · 可制作 "+quantity+" 份":
     missing>0?"有 "+missing+" 种材料不足，请查看上方用料清单":"当前材料无法安排制作"));
   if(recovery!=null){
    recovery.SetVisible(HasRecovery());
    DarkCuisineUI.Enabled(recovery,!busy);
   }
  }finally{refreshMaterials=null;}
 }

 static void BookStatus(string message){
  bookActionStatus=message;
  if(notice!=null&&notice.IsAlive)notice.SetText(message);
 }
 // Collect top-level items only: a stored container moves together with its contents.
 static List<GameItem> RecoveryItems(){var result=new List<GameItem>();if(station==null||station.children==null)return result;var queue=new Queue<GraphNodeStorage>(station.children);var seen=new HashSet<GraphNodeStorage>();while(queue.Count>0){var node=queue.Dequeue();if(node==null||!seen.Add(node))continue;var item=node as GameItem;if(item!=null){result.Add(item);continue;}if(node.children!=null)foreach(var child in node.children)queue.Enqueue(child);}return result;}
 static void Legacy(){if(Busy())return;int moved=0,remaining=0;bool error=false;try{var inv=Inventory();var items=RecoveryItems();if(inv==null){BookStatus("店铺库存不可用，暂存材料未移动");return;}
  foreach(var item in items){int before=Math.Max(0,item.unitCount),done=0;try{if(item.parentInventory!=null&&item.MayRemove()){for(int attempt=0;attempt<40&&done<before;attempt++){var slot=inv.TryFindOneValidInventorySlot(item);if(slot==null||slot.inventory!=inv||slot.numTransfer<=0)break;int amount=slot.TryAcceptOnce(before-done);if(amount<=0)break;done+=Math.Min(amount,before-done);}}}catch(Exception e){error=true;Debug.LogWarning("[DarkCuisine kitchen] recover item: "+e);}moved+=done;remaining+=before-done;}
  Refresh();BookStatus("已取回 "+moved+" 件；暂存剩余 "+remaining+" 件"+(error?"。部分转移异常，请检查库存及日志。":remaining>0?"。请腾出空间后再试。":"。"));
 }catch(Exception e){Debug.LogWarning("[DarkCuisine kitchen] recovery: "+e);BookStatus("取回中断，请检查库存与暂存材料。");}}

 sealed class Taken {public GameItem item;public int before,amount;}
 static bool crafting;
 static void Craft(){
  if(crafting||Busy())return;crafting=true;
  try{CraftOnce();}finally{crafting=false;}
 }
 static void CraftOnce(){
  if(selected==null)return;
  if(DarkCuisineExperiments.Find(selected.output)!=null&&!DarkCuisineExperiments.Unlocked(selected.output)){BookStatus("此配方尚未研发解锁。");return;}
  string failure;bool committed=TryProduce(selected.output,selected.ingredients,quantity,out failure);
  if(!committed){Refresh();BookStatus(failure);return;}
  bookActionStatus=null;
  bool first=!Discovered(selected);
  try{ModHelper.SetModDataInt(ModId,"cooked_"+selected.output,1);}
  catch(Exception e){Debug.LogWarning("[DarkCuisine] Cookbook save: "+e);}
  string result=(first?"首次收录 · ":"制作完成 · ")+selected.name+" ×"+quantity;
  Refresh();

  var completedWindow=window;
  Action showResult=()=>{
   if(window!=completedWindow||window==null||!window.IsAlive)return;
   Refresh();
   BookStatus(result);
  };
  if(feedback==null){showResult();return;}
  try{
   bool burgerAssembly=selected.process=="组装"&&
    (selected.output=="dc_food_burger"||selected.output=="dc_food_cheeseburger"||selected.output=="dc_food_special_burger");
   string visualStage=null;
   Action<string> showStage=stage=>{
    visualStage=stage;
    ShowBurgerStage(stage);
   };
   bool boiling=DarkCuisineCookingScene.IsBoiling(selected.process);
   bool bakeIngredients=selected.process=="烘烤";
   var materialSprites=burgerAssembly||boiling||bakeIngredients?Array.ConvertAll(selected.ingredients,id=>Icon(IngredientIcon(id))):null;
   if(materialSprites!=null)
    for(int i=0;i<materialSprites.Length;i++)
     if(materialSprites[i]==null)
      Debug.LogWarning("[DarkCuisine] Missing cooking ingredient sprite: "+selected.output+" / "+IngredientIcon(selected.ingredients[i]));
   bool animatedBurger=burgerAssembly&&feedback.PlayBurger(materialSprites,selected.output,showStage,showResult);
   if(!animatedBurger&&!feedback.PlayCookware(selected.process,materialSprites,
    boiling||bakeIngredients?Array.ConvertAll(selected.ingredients,DarkCuisineRecipes.Name):null,
    boiling?selected.ingredients:null,showStage,showResult))
    feedback.Play(selected.process,first,showResult);
   if(Busy()){
    Refresh();
    if(visualStage!=null)ShowBurgerStage(visualStage);
    else if(notice!=null)notice.SetText(selected.process+"中… 本批 "+quantity+" 份");
   }
  }catch(Exception e){
   feedback.Cancel();
   Debug.LogWarning("[DarkCuisine] Cooking effect: "+e);
   showResult();
  }
 }

}

[HarmonyPatch(typeof(ItemMouseDoubleClickHandler),"OpenContentAction")]
public static class DarkCuisineKitchenOpenPatch {
 static bool Prefix(GameItem __0){return !DarkCuisineKitchen.Open(__0);}
}

