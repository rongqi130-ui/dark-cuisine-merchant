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
 static readonly Dictionary<string,Sprite> icons=new Dictionary<string,Sprite>();
 static readonly Color ink=new Color(.91f,.91f,.84f,1f);
 static readonly string[] families={"汉堡","汤品","米饭","面食","烤物","罐头","奶冻","布丁","饮品","食材加工","汤泡面包","实验料理"};
 static string family;
 static readonly Dictionary<string,Dish> remembered=new Dictionary<string,Dish>();
 static readonly Dictionary<string,CustomUIElement> methodButtons=new Dictionary<string,CustomUIElement>();
 static CustomUIElement craftButton,recovery,progress,recommendation;
 static readonly Dictionary<string,CustomUIElement> methodPanels=new Dictionary<string,CustomUIElement>();
 static readonly Dictionary<string,string> rememberedMethods=new Dictionary<string,string>();
 sealed class IngredientView {public CustomUIElement row,image,label,count;}
 static readonly List<IngredientView> ingredientRows=new List<IngredientView>();
 internal static string RecipeRoot(string output){
  switch(output){case "dc_food_boiled_burger":return "dc_food_burger";case "dc_food_boiled_rat_burger":return "dc_food_special_burger";case "dc_food_soaked_pudding":return "dc_food_fruit_pudding";default:return output;}
 }
 static List<Dish> Methods(Dish dish){return dishes.FindAll(d=>RecipeRoot(d.output)==RecipeRoot(dish.output));}
 static void ChooseRecipe(Dish dish){string saved;Dish target=rememberedMethods.TryGetValue(RecipeRoot(dish.output),out saved)?dishes.Find(d=>d.output==saved):null;Select(target??dish);}

 static DarkCuisineCookingFeedback feedback;
 sealed class Card {public Dish dish;public CustomUIElement row,button;}
 static readonly List<Card> cards=new List<Card>();
 const string ModId="dark.cuisine.merchant";
 static bool Busy(){return feedback!=null&&feedback.Playing;}
 static bool Discovered(Dish d){return ModHelper.GetModDataInt(ModId,"cooked_"+d.output,0)>0;}
 static int Missing(Dish d){var needs=new Dictionary<string,int>();foreach(var id in d.ingredients){int n;needs.TryGetValue(id,out n);needs[id]=n+1;}int missing=0;foreach(var need in needs)missing+=Math.Max(0,need.Value-Count(need.Key));return missing;}
 static Dish Suggest(){Dish best=null;int score=int.MaxValue;foreach(var d in dishes){if(Discovered(d))continue;int n=Missing(d);if(n<score){best=d;score=n;}}return best;}
 static void Recommend(){if(Busy())return;var d=Suggest();if(d!=null){ChooseFamily(Family(d));Select(d);}}

 sealed class FamilyView {public CustomUIElement panel,button;public float scroll=1f;}
 static readonly Dictionary<string,FamilyView> views=new Dictionary<string,FamilyView>();
 static ScrollRect middleScroll;
 static RectTransform middleContent;

 static string Family(Dish d){
  if(DarkCuisineExperiments.Find(d.output)!=null)return "实验料理";
  if(d.category=="食材加工")return "食材加工";
  string id=d.output;
  if(id.Contains("burger"))return "汉堡";if(id.Contains("soup_bread"))return "汤泡面包";
  if(id.Contains("soup")||id.Contains("stew"))return "汤品";
  if(id.Contains("rice"))return "米饭";if(id.Contains("pasta"))return "面食";
  if(id.Contains("skewer")||id.Contains("baked_mushroom"))return "烤物";
  if(id.Contains("can"))return "罐头";if(id.Contains("jelly"))return "奶冻";
  if(id.Contains("pudding"))return "布丁";return "饮品";
 }
 static List<Dish> Variants(){return dishes.FindAll(d=>Family(d)==family);}
 static void Apply(Dish d){selected=d;family=Family(d);remembered[family]=d;rememberedMethods[RecipeRoot(d.output)]=d.output;}
 static void ChooseFamily(string name){if(Busy())return;if(feedback!=null)feedback.ClearStamp();FamilyView previous;if(middleScroll!=null&&family!=null&&views.TryGetValue(family,out previous))previous.scroll=middleScroll.verticalNormalizedPosition;family=name;var options=Variants();if(options.Count==0)return;Dish last;if(remembered.TryGetValue(name,out last)){var found=options.Find(d=>d.output==last.output);Apply(found??options[0]);}else Apply(options[0]);Refresh();FamilyView view;if(middleScroll!=null&&views.TryGetValue(family,out view))middleScroll.verticalNormalizedPosition=view.scroll;}
 static string IngredientIcon(string id){if(id=="rat")return "morsel";if(id=="meat")return "morsel";if(id=="fruit")return "nutrifruit";if(id=="rat_soup")return "dark_cuisine_rat_soup";if(id.StartsWith("food_"))return "dc_"+id;return id.StartsWith("processed_")||id=="bottled_water"?id:"dc_ing_"+id;}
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
 static void Size(CustomUIElement e,float w,float h){if(e==null||!e.IsAlive)return;if(w>0)e.SetFixedWidth(w);e.SetPreferredSize(w,h);var r=e.Rect;if(r==null)return;var l=r.GetComponent<LayoutElement>();if(l==null)l=r.gameObject.AddComponent<LayoutElement>();l.minHeight=h;l.preferredHeight=h;l.flexibleHeight=0;if(e.text!=null){e.text.enableAutoSizing=false;e.text.fontSize=20;e.text.enableWordWrapping=false;}}
 static CustomUIElement Text(CustomUIBuilder ui,string s,float w,float h){ui.AddLabel(s,null);Size(ui.Last,w,h);if(ui.Last!=null){ui.Last.SetTextColor(ink);if(ui.Last.text!=null)ui.Last.text.enableWordWrapping=true;}return ui.Last;}
 static void Button(CustomUIBuilder ui,string s,Action a,float w,float h){ui.AddButton(s,a,null);Size(ui.Last,w,h);if(ui.Last!=null)DarkCuisineKitchenTone.Paint(ui.Last.button,false);}
 static Sprite Icon(string id){Sprite cached;if(icons.TryGetValue(id,out cached)&&cached!=null)return cached;GameItem sample=null;try{sample=ItemSpawner.Spawn(id);if(sample==null)return null;DarkCuisineWater.PrepareNew(sample);var sprite=sample.useSpriteFromMod?CustomUIManager.Instance.GetModSprite(sample.spriteAtlasPath,sample.spritePath):RenderHandler.LoadFromAtlas(sample.spriteAtlasPath,sample.spritePath);if(sprite!=null)icons[id]=sprite;return sprite;}catch(Exception e){Debug.LogWarning("[DarkCuisine kitchen] icon: "+e.Message);return null;}finally{if(sample!=null&&sample.parentInventory==null)sample.Destroy();}}
 // Style only the workbench's own scrollbars; preserve the native drag and wheel handling.
 static void ScrollStyle(RectTransform content){
  if(content==null)return;var scroll=content.GetComponentInParent<ScrollRect>();if(scroll==null||scroll.verticalScrollbar==null)return;var bar=scroll.verticalScrollbar;
  var track=bar.GetComponent<Image>();if(track!=null){track.sprite=null;track.type=Image.Type.Simple;track.color=new Color(.12f,.11f,.17f,1);}
  var rect=bar.transform as RectTransform;if(rect!=null)rect.sizeDelta=new Vector2(18,rect.sizeDelta.y);
  var handle=bar.targetGraphic as Image;if(handle!=null){handle.sprite=null;handle.type=Image.Type.Simple;handle.color=new Color(.52f,.67f,.65f,1);}
  var colors=bar.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(.9f,1f,.97f,1);colors.pressedColor=new Color(.7f,.86f,.82f,1);bar.colors=colors;
 }
 static void Panel(CustomUIBuilder ui,float w,float h){ui.BeginPanel(w,h,TextAnchor.UpperLeft,12f,6f,null);if(ui.Last!=null)DarkCuisineKitchenTone.Panel(ui.Last.image);}
 public static bool Open(GameItem item){
  if(item==null||item.identifier!="dc_kitchen_station"||!GeneralHelper.IsItemOwned(item)||CustomUIManager.Instance==null)return false;
  try{DarkCuisineLaboratoryUI.Close();station=item;Catalog();Dish last;var first=remembered.TryGetValue(family??"汉堡",out last)?dishes.Find(d=>d.output==last.output):dishes.Find(d=>Family(d)=="汉堡");Apply(first??dishes[0]);quantity=1;Build();return true;}
  catch(Exception e){Debug.LogWarning("[DarkCuisine kitchen] open: "+e);return false;}
 }
 static void Build(){
  if(window!=null&&window.IsAlive)window.Close();methodButtons.Clear();methodPanels.Clear();ingredientRows.Clear();views.Clear();cards.Clear();feedback=null;recommendation=null;
  var ui=CustomUIManager.Instance.CreateWindow("dc_kitchen_new","料理工作台",ModId,null,CustomUIManager.Style.Meta);window=ui.GetWindow();
  float height=DarkCuisineUI.Height(window,870,770),body=height-230;ui.SetSize(1240,height);ui.Center();DarkCuisineKitchenTone.Frame(window);
  ui.BeginRow(8,TextAnchor.MiddleLeft);Button(ui,"常规制作",()=>{},200,34);Button(ui,"料理研发",()=>{if(!Busy())DarkCuisineLaboratoryUI.Open(station,false);},200,34);Button(ui,"研发图鉴",()=>{if(!Busy())DarkCuisineLaboratoryUI.Open(station,true);},200,34);ui.End();
  ui.BeginRow(10,TextAnchor.MiddleLeft);progress=Text(ui,"",920,30);Button(ui,"推荐菜谱",Recommend,240,30);recommendation=ui.Last;ui.End();
  ui.BeginRow(10,TextAnchor.UpperLeft);
  Panel(ui,210,body);Text(ui,"料理类别",180,32);ui.BeginScroll(body-130);ScrollStyle(ui.CurrentContainer);
  foreach(var f in families){string choice=f;Button(ui,f,()=>ChooseFamily(choice),175,42);views[f]=new FamilyView{button=ui.Last};}ui.End();
  Button(ui,"取回暂存材料",Legacy,175,38);recovery=ui.Last;ui.End();
  Panel(ui,440,body);Text(ui,"菜谱  ·  滚动查看更多",405,32);ui.BeginScroll(body-74);ScrollStyle(ui.CurrentContainer);middleContent=ui.CurrentContainer;middleScroll=middleContent==null?null:middleContent.GetComponentInParent<ScrollRect>();
  foreach(var f in families){var view=views[f];ui.BeginPanel(402,-1,TextAnchor.UpperLeft,0,6,null);view.panel=ui.Last;
   foreach(var d in dishes){if(Family(d)!=f||RecipeRoot(d.output)!=d.output)continue;var recipe=d;
    ui.BeginPanel(394,88,TextAnchor.UpperLeft,4,0,null);var row=ui.Last;if(row.image!=null)row.image.color=new Color(0,0,0,0);
    ui.BeginRow(8,TextAnchor.MiddleLeft);ui.AddImage(Icon(d.output),60,60,null);Size(ui.Last,60,60);DarkCuisineUI.Image(ui.Last);
    Button(ui,d.name,()=>ChooseRecipe(recipe),308,76);cards.Add(new Card{dish=d,row=row,button=ui.Last});ui.End();ui.End();
   }ui.End();
  }ui.End();ui.End();
  Panel(ui,500,body);Text(ui,"制作方式",466,28);
  foreach(var d in dishes){if(RecipeRoot(d.output)!=d.output)continue;
   ui.BeginPanel(466,78,TextAnchor.UpperLeft,0,0,null);methodPanels[d.output]=ui.Last;ui.BeginRow(8,TextAnchor.MiddleLeft);
   foreach(var option in Methods(d)){var choice=option;ui.BeginPanel(220,76,TextAnchor.MiddleLeft,0,0,null);ui.BeginRow(6,TextAnchor.MiddleLeft);ui.AddImage(Icon(option.output),42,42,null);Size(ui.Last,42,42);DarkCuisineUI.Image(ui.Last);Button(ui,option.process,()=>Select(choice),162,66);methodButtons[option.output]=ui.Last;ui.End();ui.End();}ui.End();ui.End();
  }
  ui.BeginRow(12,TextAnchor.MiddleLeft);ui.AddImage(Icon(selected.output),100,100,null);preview=ui.Last;Size(preview,100,100);DarkCuisineUI.Image(preview);title=Text(ui,"",345,100);ui.End();feedback=preview.Rect.gameObject.AddComponent<DarkCuisineCookingFeedback>();
  ui.BeginScroll(Math.Max(120,body-400));ScrollStyle(ui.CurrentContainer);details=Text(ui,"",444,60);Text(ui,"所需材料  ·  库存 / 本次用量",444,30);
  for(int i=0;i<6;i++){ui.BeginPanel(444,48,TextAnchor.MiddleLeft,0,0,null);var row=ui.Last;ui.BeginRow(8,TextAnchor.MiddleLeft);ui.AddImage((Sprite)null,32,32,null);var image=ui.Last;Size(image,32,32);DarkCuisineUI.Image(image);var label=Text(ui,"",250,42);var count=Text(ui,"",138,42);ingredientRows.Add(new IngredientView{row=row,image=image,label=label,count=count});ui.End();ui.End();}ui.End();
  ui.BeginRow(8,TextAnchor.MiddleLeft);Button(ui,"−",()=>Change(-1),55,40);amount=Text(ui,"1 份",90,40);Button(ui,"+",()=>Change(1),55,40);ui.End();
  ui.BeginRow(6,TextAnchor.MiddleLeft);Button(ui,"1份",()=>SetQuantity(1),70,32);Button(ui,"5份",()=>SetQuantity(5),70,32);Button(ui,"10份",()=>SetQuantity(10),70,32);Button(ui,"最多",Maximum,100,32);ui.End();
  Button(ui,"开始制作",Craft,458,44);craftButton=ui.Last;ui.End();ui.End();
  // Completion text occupies its own full-width footer outside the work area.
  Panel(ui,1170,70);notice=Text(ui,"",1140,44);if(notice.text!=null){notice.text.maxVisibleLines=2;notice.text.overflowMode=TMPro.TextOverflowModes.Ellipsis;}ui.End();
  Refresh();ui.Show();DarkCuisineUI.FitWindow(window,0);
 }
 static void SetQuantity(int count){if(Busy())return;quantity=Math.Max(1,Math.Min(999,count));Refresh();}
 static void Maximum(){if(Busy()||selected==null)return;int low=0,high=999;while(low<high){int mid=(low+high+1)/2;if(Plan(selected,mid)!=null)low=mid;else high=mid-1;}SetQuantity(Math.Max(1,low));}
 static bool HasRecovery(){if(station==null||station.children==null)return false;var queue=new Queue<GraphNodeStorage>(station.children);var seen=new HashSet<GraphNodeStorage>();while(queue.Count>0){var node=queue.Dequeue();if(node==null||!seen.Add(node))continue;if(node is GameItem)return true;if(node.children!=null)foreach(var child in node.children)queue.Enqueue(child);}return false;}
 static void CalmSelected(CustomUIElement element,bool chosen){if(element!=null&&element.IsAlive)DarkCuisineKitchenTone.Paint(element.button,chosen);}
 static void Select(Dish d){if(Busy())return;if(feedback!=null)feedback.ClearStamp();Apply(d);Refresh();}
 static void Change(int n){if(Busy())return;quantity=Math.Max(1,Math.Min(999,quantity+n));Refresh();}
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
  refreshMaterials=Materials();try{
   int complete=0;foreach(var d in dishes)if(Discovered(d))complete++;
   if(progress!=null)progress.SetText("料理图鉴 "+complete+" / "+dishes.Count+"  ·  从库存自动取料");
   if(recommendation!=null)DarkCuisineUI.Enabled(recommendation,!Busy()&&Suggest()!=null);
   foreach(var f in families){var view=views[f];bool active=f==family;view.panel.SetVisible(active);CalmSelected(view.button,active);DarkCuisineUI.Enabled(view.button,!Busy()&&dishes.Exists(d=>Family(d)==f));}
   foreach(var card in cards){bool chosen=selected!=null&&RecipeRoot(selected.output)==card.dish.output;Dish showing=chosen?selected:card.dish;
    card.button.SetText(card.dish.name+"\n"+(Missing(showing)==0?"可制作":"缺少材料")+(Discovered(showing)?" · 已收录":""));CalmSelected(card.button,chosen);DarkCuisineUI.Enabled(card.button,!Busy());}
   foreach(var panel in methodPanels)panel.Value.SetVisible(selected!=null&&RecipeRoot(selected.output)==panel.Key);
   foreach(var pair in methodButtons){CalmSelected(pair.Value,selected!=null&&selected.output==pair.Key);DarkCuisineUI.Enabled(pair.Value,!Busy());}
   if(title!=null)title.SetText(selected==null?"请选择菜谱":selected.name+"\n"+selected.category);
   if(preview!=null)preview.SetSprite(selected==null?(Sprite)null:Icon(selected.output));
   string hint=selected==null?"请先选择菜谱，再选择支持的做法。":selected.output=="dc_food_boiled_burger"?"二次制作：先做肉排汉堡，再加净水水煮。":selected.output=="dc_food_boiled_rat_burger"?"二次制作：先做招牌特制汉堡，再加净水水煮。":selected.output=="dc_food_soaked_pudding"?"二次制作：先做营养果布丁，再加入浓缩液浸泡。":Flavor(selected);
   DarkCuisineUI.Wrap(details,hint,444);
   var required=new Dictionary<string,int>();if(selected!=null)foreach(var id in selected.ingredients){int n;required.TryGetValue(id,out n);required[id]=n+quantity;}
   int index=0,missing=0;foreach(var pair in required){int have=Count(pair.Key),lack=Math.Max(0,pair.Value-have);if(lack>0)missing++;if(index>=ingredientRows.Count)continue;var row=ingredientRows[index++];row.row.SetVisible(true);row.image.SetSprite(Icon(IngredientIcon(pair.Key)));row.label.SetText(DarkCuisineRecipes.Name(pair.Key));row.count.SetText(have+" / "+pair.Value+(lack>0?" 缺":""));row.count.SetTextColor(lack>0?new Color(.86f,.66f,.53f,1):new Color(.72f,.80f,.61f,1));}
   for(;index<ingredientRows.Count;index++)ingredientRows[index].row.SetVisible(false);
   if(amount!=null)amount.SetText(quantity+" 份");bool ready=selected!=null&&Plan(selected,quantity)!=null;
   if(craftButton!=null)craftButton.SetText(selected==null?"开始制作":selected.process=="组装"?"组装制作":"开始"+selected.process);DarkCuisineUI.Enabled(craftButton,ready&&!Busy());
   if(notice!=null)notice.SetText(selected==null?"选择菜谱和做法后制作":ready?"材料齐全 · 可制作 "+quantity+" 份":missing>0?"有 "+missing+" 种材料不足，请查看上方用料清单":"材料状态已改变，请重新选择配方");
   if(recovery!=null){recovery.SetVisible(HasRecovery());DarkCuisineUI.Enabled(recovery,!Busy());}if(middleContent!=null)LayoutRebuilder.ForceRebuildLayoutImmediate(middleContent);
  }finally{refreshMaterials=null;}
 }
 // Collect top-level items only: a stored container moves together with its contents.
 static List<GameItem> RecoveryItems(){var result=new List<GameItem>();if(station==null||station.children==null)return result;var queue=new Queue<GraphNodeStorage>(station.children);var seen=new HashSet<GraphNodeStorage>();while(queue.Count>0){var node=queue.Dequeue();if(node==null||!seen.Add(node))continue;var item=node as GameItem;if(item!=null){result.Add(item);continue;}if(node.children!=null)foreach(var child in node.children)queue.Enqueue(child);}return result;}
 static void Legacy(){if(Busy())return;int moved=0,remaining=0;bool error=false;try{var inv=Inventory();var items=RecoveryItems();if(inv==null){if(notice!=null)notice.SetText("店铺库存不可用，暂存材料未移动");return;}
  foreach(var item in items){int before=Math.Max(0,item.unitCount),done=0;try{if(item.parentInventory!=null&&item.MayRemove()){for(int attempt=0;attempt<40&&done<before;attempt++){var slot=inv.TryFindOneValidInventorySlot(item);if(slot==null||slot.inventory!=inv||slot.numTransfer<=0)break;int amount=slot.TryAcceptOnce(before-done);if(amount<=0)break;done+=Math.Min(amount,before-done);}}}catch(Exception e){error=true;Debug.LogWarning("[DarkCuisine kitchen] recover item: "+e);}moved+=done;remaining+=before-done;}
  Refresh();if(notice!=null&&notice.IsAlive)notice.SetText("已取回 "+moved+" 件；暂存剩余 "+remaining+" 件"+(error?"。部分转移异常，请检查库存及日志。":remaining>0?"。请腾出空间后再试。":"。"));
 }catch(Exception e){Debug.LogWarning("[DarkCuisine kitchen] recovery: "+e);if(notice!=null&&notice.IsAlive)notice.SetText("取回中断，请检查库存与暂存材料。");}}

 sealed class Taken {public GameItem item;public int before,amount;}
 static bool crafting;
 static void Craft(){
  if(crafting||Busy())return;crafting=true;
  try{CraftOnce();}finally{crafting=false;}
 }
 static void CraftOnce(){
  if(selected==null)return;
  if(DarkCuisineExperiments.Find(selected.output)!=null&&!DarkCuisineExperiments.Unlocked(selected.output)){if(notice!=null)notice.SetText("此配方尚未研发解锁。");return;}
  string failure;bool committed=TryProduce(selected.output,selected.ingredients,quantity,out failure);
  if(!committed){if(notice!=null&&notice.IsAlive)notice.SetText(failure);return;}
  if(committed){bool first=!Discovered(selected);try{ModHelper.SetModDataInt(ModId,"cooked_"+selected.output,1);}catch(Exception e){Debug.LogWarning("[DarkCuisine] Cookbook save: "+e);}string result=(first?"首次收录 · ":"制作完成 · ")+selected.name+" ×"+quantity;Refresh();var completedWindow=window;Action showResult=()=>{if(window!=completedWindow||window==null||!window.IsAlive)return;Refresh();if(notice!=null&&notice.IsAlive)notice.SetText(result);};if(feedback!=null){try{feedback.Play(selected.process,first,showResult);if(Busy()){Refresh();if(notice!=null)notice.SetText(selected.process+"中… 本批 "+quantity+" 份");}}catch(Exception e){feedback.Cancel();Debug.LogWarning("[DarkCuisine] Cooking effect: "+e);showResult();}}else showResult();}
 }

}

[HarmonyPatch(typeof(ItemMouseDoubleClickHandler),"OpenContentAction")]
public static class DarkCuisineKitchenOpenPatch {
 static bool Prefix(GameItem __0){return !DarkCuisineKitchen.Open(__0);}
}

