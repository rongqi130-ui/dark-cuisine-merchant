using HarmonyLib;
using UnityEngine;
public class DarkCuisineMod : IMod {
 GameObject root;
 public void Init(ModManifest manifest){}
 public void OnEnable(){
  if(root!=null)return;
  ModHelper.AddStartingScenario("dark.cuisine.merchant","dark_cuisine_start",
   ()=>"黑暗料理商",
   ()=>"在原版当铺经营基础上采购食材、制作料理；顾客事件与调查仍在开发。",
   new System.Func<string>[] {()=> "夜间前往料理供货商，购买工作台和食材",()=> "使用料理工作台制作正常与黑心料理"},
   null,"icons_apprentice",()=>"扩展玩法 · 试玩版",StartingScenario.TagTone.Positive,false,false);
  DarkCuisineMarket.Register();
  DarkCuisineCharacters.Register();DarkCuisineStoryEvents.Register();
  DarkCuisineGuestDependency.Register();
  ModHook.OnHandlingNightlyServicesLate+=DarkCuisineNightEvents.Run;
  ModHook.OnModItemDirectoryInit+=RegisterItems;ModHook.OnModAssetsLoaded+=ScaleIcons;root=new GameObject("DarkCuisineMerchant");Object.DontDestroyOnLoad(root);root.AddComponent<DarkCuisineMenu>();}
 void ScaleIcons(LoadedMod mod){DarkCuisineIcons.Prepare(mod);}
 void RegisterItems(ModItemDirectory dir){dir.Add("dark_cuisine_rat_soup",()=>CreateSoup(dir));dir.Add("dark_cuisine_fruit_milk",()=>CreateFruitMilk(dir));dir.Add("dark_cuisine_cheese_soup",()=>CreateCheeseSoup(dir));dir.Add("dc_kitchen_station",()=>DarkCuisineRecipes.CreateStation(dir));dir.Add("dc_ing_rat_patty",()=>DarkCuisineRecipes.CreateProcessed(dir,"鼠肉肉排","鼠肉经切碎、压制和煎制后的半成品。"));dir.Add("dc_ing_rat_mince",()=>DarkCuisineRecipes.CreateProcessed(dir,"鼠肉碎","鼠肉经切碎后的半成品。"));DarkCuisineRecipes.Register(dir);}
 static GameItem CreateSoup(ModItemDirectory dir){
  GameItem item=dir.Empty().SetName("特制肉汤").SetSpriteAndShape("Items/items_food","cup_noodle");
  item.useSpriteFromMod=true;item.SetSprite("dark.cuisine.merchant","rat_soup");
  item.unitValue=200;item.shortDescription="料理成品｜用鼠肉和瓶装水熬制的浓汤。食材来源有些可疑。";item.SetGameItemType("FOOD");
  FoodItemHelper.InitFoodItem(item,500,false,false);return item;
 }
 static GameItem CreateFruitMilk(ModItemDirectory dir){
  GameItem item=dir.Empty().SetName("奶香果饮").SetSpriteAndShape("Items/items_food","items_food_juice");
  item.useSpriteFromMod=true;item.SetSprite("dark.cuisine.merchant","fruit_milk");
  item.unitValue=180;item.shortDescription="用牛奶和果汁调制的饮品。";item.SetGameItemType("FOOD");
  FoodItemHelper.InitFoodItem(item,400,false,false);return item;
 }
 static GameItem CreateCheeseSoup(ModItemDirectory dir){
  GameItem item=dir.Empty().SetName("芝士肉汤").SetSpriteAndShape("Items/items_food","cup_noodle");
  item.unitValue=230;item.shortDescription="料理成品｜生肉、奶酪与瓶装水熬制的浓汤。";item.SetGameItemType("FOOD");
  FoodItemHelper.InitFoodItem(item,550,false,false);return item;
 }
 public void OnDisable(){DarkCuisineCharacters.Unregister();DarkCuisineStoryEvents.Unregister();DarkCuisineGuestDependency.Unregister();ModHook.OnHandlingNightlyServicesLate-=DarkCuisineNightEvents.Run;KitchenCraftSafety.Clear();ModHelper.RemoveAfterhourLocations("dark.cuisine.merchant");ModHelper.RemoveStartingScenarios("dark.cuisine.merchant");ModHook.OnModItemDirectoryInit-=RegisterItems;ModHook.OnModAssetsLoaded-=ScaleIcons;if(root!=null)Object.Destroy(root);root=null;}
}
public class DarkCuisineMenu : MonoBehaviour {
 bool open;int page;string status="";Font font;Vector2 scroll;Rect box=new Rect(40,70,580,470);
 void Start(){font=Font.CreateDynamicFontFromOSFont(new string[]{"Microsoft YaHei","Arial"},16);}
 void Update(){if(Input.GetKeyDown(KeyCode.F9)){open=!open;if(open)RefreshExisting();}}
 void RefreshExisting(){try{var e=EmporiumEntry.Instance;if(e==null)return;RefreshInventory(e.invElement);RefreshInventory(e.frontInvinvElement);RefreshInventory(e.backInvinvElement);}catch(System.Exception ex){Debug.LogWarning("DarkCuisine refresh icons: "+ex.Message);}}
 void RefreshInventory(GameInventory inventory){if(inventory==null||inventory.childItems==null)return;foreach(var item in inventory.childItems){if(item==null||!GeneralHelper.IsItemOwned(item))continue;string icon=null;if(item.identifier=="dc_kitchen_station")icon="dc_kitchen_station";else if(item.identifier=="dark_cuisine_rat_soup")icon="rat_soup";else if(item.identifier=="dark_cuisine_fruit_milk")icon="fruit_milk";else {var tag=item.GetTagReadonly("MEAT_TYPE_TAG");if(tag!=null&&tag.GetString()=="ANIMAL_RAT")icon="rat_meat";}if(icon=="rat_meat"){string size=item.identifier=="small_raw_meat"?"小块":item.identifier=="raw_meat"?"大块":item.identifier=="small_morsel"?"碎块":item.identifier=="morsel"?"肉块":"食材";GeneralHelper.SetCustomName(item,"鼠肉（"+size+"）");item.shortDescription="料理原料｜来自老鼠的肉，可用于制作特制肉汤。";}else if(icon=="rat_soup"){GeneralHelper.SetCustomName(item,"特制肉汤");item.shortDescription="料理成品｜用鼠肉和瓶装水熬制的浓汤。食材来源有些可疑。";}if(icon!=null){item.useSpriteFromMod=true;item.SetSprite("dark.cuisine.merchant",icon);item.Validate();Debug.Log("[DarkCuisine interaction] "+item.identifier+" amount="+item.unitCount+" parent="+(item.parentInventory!=null)+" mayRemove="+item.MayRemove()+" maxRemove="+item.MaxNumRemove());}}}
 void OnGUI(){if(!open)return;var previous=GUI.skin.font;if(font!=null)GUI.skin.font=font;box=GUI.Window(827419,box,Draw,"黑暗料理商 · 料理测试");GUI.skin.font=previous;}
 void Draw(int id){
  GUILayout.BeginArea(new Rect(20,36,540,410));
  var style=new GUIStyle(GUI.skin.label);style.wordWrap=true;
  GUILayout.Label("F9 打开 / 关闭  |  拖动物品前请关闭此面板",style);
  int next=GUILayout.Toolbar(page,new string[]{"制作料理","获取材料","库存与记录"});if(next!=page){page=next;scroll=Vector2.zero;}
  if(!string.IsNullOrEmpty(status))GUILayout.Label(status,style);
  scroll=GUILayout.BeginScrollView(scroll);
  if(page==0){
  GUILayout.Label("试玩配方：特制肉汤（鼠肉 ×1 + 瓶装水 ×1）",style);
  if(GUILayout.Button("制作一份特制肉汤"))MakeSoup();
  GUILayout.Label("正常配方：奶香果饮（牛奶 ×1 + 果汁 ×1）",style);
  if(GUILayout.Button("制作一份奶香果饮"))MakeFruitMilk();
  GUILayout.Label("正常配方：芝士肉汤（非鼠肉生肉 ×1 + 奶酪 ×1 + 瓶装水 ×1）",style);
  if(GUILayout.Button("制作一份芝士肉汤"))MakeCheeseSoup();
  DarkCuisineRecipes.DrawRecipes(this);
  }
  if(page==1){
  GUILayout.Space(10);GUILayout.Label("测试材料",style);
  if(GUILayout.Button("测试：获取料理工作台"))DarkCuisineRecipes.GiveStation(this);
  DarkCuisineRecipes.DrawSupplies(this);
  GUILayout.Label("测试材料：点击直接获取，不扣信用点。",style);
  if(GUILayout.Button("获取小份鼠肉 ×1"))BuyIngredient(1);
  if(GUILayout.Button("获取瓶装水 ×1"))BuyIngredient(2);
  if(GUILayout.Button("获取牛奶 ×1"))BuyIngredient(3);
  if(GUILayout.Button("获取果汁 ×1"))BuyIngredient(4);
  if(GUILayout.Button("获取生肉 ×1"))BuyIngredient(5);
  if(GUILayout.Button("获取奶酪 ×1"))BuyIngredient(6);
  }
  if(page==2){
  GUILayout.Space(10);GUILayout.Label("经营记录",style);
  try {if(EmporiumEntry.Instance!=null){
   int good=ModHelper.GetModDataInt("dark.cuisine.merchant","sales_normal",0);
   int dark=ModHelper.GetModDataInt("dark.cuisine.merchant","sales_dark",0);
   int legacy=ModHelper.GetModDataInt("dark.cuisine.merchant","soup_sold",0);
   int happy=ModHelper.GetModDataInt("dark.cuisine.merchant","happy_sales",0);
   GUILayout.Label("正常料理成交次数："+good+"  黑心料理成交次数："+dark,style);
   GUILayout.Label("快乐料理成交次数："+happy+"（独立成瘾机制开发记录）",style);
   if(legacy>0)GUILayout.Label("旧版特制肉汤成交记录："+legacy+" 次（独立保留）",style);
   if(good+dark==0)GUILayout.Label("售出料理后，这里会显示经营反馈。",style);
   if(good>0)GUILayout.Label(good>=3?"顾客反馈：热菜越来越受欢迎，有人还带朋友来了。":"顾客反馈：味道不错，下次还想再尝尝。",style);
   if(dark>0)GUILayout.Label(dark>=3?"顾客反馈：回头客变多了，也有人开始打听食材来源。":"顾客反馈：味道很特别，就是说不上来放了什么。",style);
   GUILayout.Label("测试记录：快乐料理可引发回访；日结反馈请在游戏内核实。",style);
  }}catch(System.Exception){GUILayout.Label("经营记录暂不可用。",style);}
  GUILayout.Space(10);GUILayout.Label("食材检查（仅检查自己库存）",style);
  try{
   var entry=EmporiumEntry.Instance;
   if(entry==null)GUILayout.Label("进入存档后显示。",style);
   else {
    int meat=Count(entry.invElement,"raw_meat");
    int smallMeat=Count(entry.invElement,"small_raw_meat");
    int morsel=Count(entry.invElement,"morsel")+Count(entry.invElement,"small_morsel");
    int cheese=Count(entry.invElement,"processed_cheese");
    int juice=Count(entry.invElement,"processed_juice");
    int rat=CountRat(entry.invElement);
    int water=Count(entry.invElement,"bottled_water");
    int milk=Count(entry.invElement,"processed_milk");
    GUILayout.Label("生肉："+meat+"  小块生肉："+smallMeat+"  肉块："+morsel+"\n鼠肉（各规格）："+rat+"  瓶装水："+water+"\n牛奶："+milk+"  奶酪："+cheese+"  果汁："+juice,style);
    GUILayout.Label("以上均为游戏原版物品；鼠肉按来源标记识别，可能与其他肉类统计重复。",style);
    GUILayout.Label("鼠肉汤使用原版鼠肉和瓶装水；收藏物品不会被消耗。",style);
   }
  }catch(System.Exception){GUILayout.Label("库存暂不可读取。",style);}
  GUILayout.Space(10);GUILayout.Label("顾客专属事件及独立成瘾机制仍在开发。",style);
  }
  GUILayout.EndScrollView();
  if(GUILayout.Button("关闭面板"))open=false;
  GUILayout.EndArea();GUI.DragWindow(new Rect(0,0,580,28));
 }
 void BuyIngredient(int choice){
  GameItem result=null;bool delivered=false;
  try{
   var entry=EmporiumEntry.Instance;if(entry==null||entry.invElement==null){status="请先进入存档。";return;}
   bool rat=choice==1;
   string id=rat?"small_raw_meat":choice==2?"bottled_water":choice==3?"processed_milk":choice==4?"processed_juice":choice==5?"raw_meat":"processed_cheese";
   result=ItemSpawner.Spawn(id);
   if(result==null){status="原版食材暂不可用，未扣款。";return;}
   if(rat){result.ModifyTag("MEAT_TYPE_TAG",t=>t.Enable().SetString("ANIMAL_RAT"),false);GeneralHelper.SetCustomName(result,"鼠肉（小块）");result.shortDescription="料理原料｜来自老鼠的肉，可用于制作特制肉汤。";result.useSpriteFromMod=true;result.SetSprite("dark.cuisine.merchant","rat_meat");}
   ModHelper.SetItemOwnerShip(result,true);
   if(!GraphUtils.CanAccept(entry.invElement,result)){result.Destroy();status="库存空间不足，未扣款。";return;}
   int remaining=GraphUtils.TryAcceptAll(entry.invElement,result,-1);
   if(remaining!=0){if(result.parentInventory==null)result.Destroy();status="放入库存失败，未扣款。";return;}
   delivered=true;
   status="测试材料已放入库存。";
  }catch(System.Exception e){
   if(result!=null&&!delivered&&result.parentInventory==null)result.Destroy();
   status=delivered?"采购过程异常，请检查库存和余额。":"采购失败，未扣款。";
   Debug.LogWarning("DarkCuisine supply: "+e);
  }
 }
 void MakeCheeseSoup(){
  try{
   var entry=EmporiumEntry.Instance;if(entry==null||entry.invElement==null){status="请先进入存档。";return;}
   var inv=entry.invElement;GameItem meat=null,cheese=null,water=null;
   foreach(var item in inv.childItems){
    if(item==null||item.unitCount<1||!GeneralHelper.IsItemOwned(item)||ItemPinHelper.IsPinned(item))continue;
    if(item.identifier=="raw_meat"||item.identifier=="small_raw_meat"){
     var tag=item.GetTagReadonly("MEAT_TYPE_TAG");
     if(meat==null&&(tag==null||tag.GetString()!="ANIMAL_RAT"))meat=item;
    }
    if(cheese==null&&item.identifier=="processed_cheese")cheese=item;
    if(water==null&&item.identifier=="bottled_water")water=item;
   }
   if(meat==null||cheese==null||water==null){status="材料不足：需要未收藏的非鼠肉生肉、奶酪、瓶装水各 1 份。";return;}
   var result=ItemSpawner.Spawn("dark_cuisine_cheese_soup");if(result==null){status="料理尚未加载。";return;}
   ModHelper.SetItemOwnerShip(result,true);
   if(!GraphUtils.CanAccept(inv,result)){result.Destroy();status="库存空间不足，材料未消耗。";return;}
   if(GraphUtils.TryAcceptAll(inv,result,-1)!=0){if(result.parentInventory==null)result.Destroy();status="无法放入料理，材料未消耗。";return;}
   ConsumeOne(meat);ConsumeOne(cheese);ConsumeOne(water);status="制作完成：芝士肉汤已放入库存。";
  }catch(System.Exception e){status="制作未完成，请检查库存；"+e.Message;Debug.LogWarning("DarkCuisine cheese soup: "+e);}
 }
 void MakeFruitMilk(){
  try{
   var entry=EmporiumEntry.Instance;if(entry==null||entry.invElement==null){status="请先进入存档。";return;}
   GameItem milk=null,juice=null;var inv=entry.invElement;
   foreach(var item in inv.childItems){if(item==null||item.unitCount<1||!GeneralHelper.IsItemOwned(item)||ItemPinHelper.IsPinned(item))continue;
    if(milk==null&&item.identifier=="processed_milk")milk=item;
    if(juice==null&&item.identifier=="processed_juice")juice=item;}
   if(milk==null||juice==null){status="材料不足：需要未收藏的牛奶和果汁各 1 份。";return;}
   var result=ItemSpawner.Spawn("dark_cuisine_fruit_milk");if(result==null){status="料理尚未加载，请重新进入存档。";return;}
   ModHelper.SetItemOwnerShip(result,true);
   if(!GraphUtils.CanAccept(inv,result)){result.Destroy();status="库存空间不足，材料未消耗。";return;}
   if(GraphUtils.TryAcceptAll(inv,result,-1)!=0){if(result.parentInventory==null)result.Destroy();status="无法放入饮品，材料未消耗。";return;}
   ConsumeOne(milk);ConsumeOne(juice);status="制作完成：奶香果饮已放入库存。";
  }catch(System.Exception e){status="制作未完成，请检查库存；"+e.Message;Debug.LogWarning("DarkCuisine drink: "+e);}
 }
 void MakeSoup(){
  try{
   var entry=EmporiumEntry.Instance;if(entry==null||entry.invElement==null){status="请先进入存档。";return;}
   GameItem meat=null,water=null;var inv=entry.invElement;
   foreach(var item in inv.childItems){
    if(item==null||item.unitCount<1||!GeneralHelper.IsItemOwned(item)||ItemPinHelper.IsPinned(item))continue;
    if(water==null && item.identifier=="bottled_water")water=item;
    if(meat==null){var tag=item.GetTagReadonly("MEAT_TYPE_TAG");if(tag!=null&&tag.GetString()=="ANIMAL_RAT")meat=item;}
   }
   if(meat==null||water==null){status="材料不足：需要库存中未收藏的鼠肉和瓶装水各 1 份。";return;}
   var result=ItemSpawner.Spawn("dark_cuisine_rat_soup");
   if(result==null){status="料理尚未加载，请重新进入存档。";return;}
   ModHelper.SetItemOwnerShip(result,true);
   if(!GraphUtils.CanAccept(inv,result)){result.Destroy();status="库存空间不足，请先腾出空位。";return;}
   int remaining=GraphUtils.TryAcceptAll(inv,result,-1);
   if(remaining!=0){if(result.parentInventory==null)result.Destroy();status="无法放入料理，材料未消耗。";return;}
   ConsumeOne(meat);ConsumeOne(water);status="制作完成：特制肉汤已放入库存。";
  }catch(System.Exception e){status="制作未完成，请检查库存；"+e.Message;Debug.LogWarning("DarkCuisine craft: "+e);}
 }
 public void SetStatus(string message){status=message;}
 void ConsumeOne(GameItem item){item.SetAmount(item.unitCount-1);if(item.unitCount<=0)item.Destroy();}
 int CountRat(GameGridInventory inventory){int n=0;if(inventory==null||inventory.childItems==null)return 0;foreach(var item in inventory.childItems){if(item==null||!GeneralHelper.IsItemOwned(item))continue;var tag=item.GetTagReadonly("MEAT_TYPE_TAG");if(tag!=null && tag.GetString()=="ANIMAL_RAT")n+=item.unitCount;}return n;}
 int Count(GameGridInventory inventory,string id){int n=0;if(inventory==null||inventory.childItems==null)return 0;foreach(var item in inventory.childItems)if(item!=null && item.identifier==id && GeneralHelper.IsItemOwned(item))n+=item.unitCount;return n;}
 void OnDestroy(){if(font!=null)Object.Destroy(font);}
}

[HarmonyPatch(typeof(PlayerStore),"SellItem")]
public static class DarkCuisineSalePatch {
 static void Prefix(GameItem __0,out string __state){__state=__0==null?null:__0.identifier;}
 static void Postfix(PlayerStore __instance,string __state){
  DarkCuisineStoryEvents.RecordSale(__instance,__state);
  if(string.IsNullOrEmpty(__state))return;
  bool dark=__state=="dark_cuisine_rat_soup"||__state=="dc_food_special_burger"||__state=="dc_food_special_pasta"||__state=="dc_food_mixed_can"||__state=="dc_food_happy_drink"||__state=="dc_food_happy_pudding"||__state=="dc_food_happy_jelly"||__state=="dc_food_rat_fried_rice"||__state=="dc_food_rat_skewer"||__state=="dc_food_mystery_soup";
  bool normal=__state=="dark_cuisine_fruit_milk"||__state=="dark_cuisine_cheese_soup";
  foreach(var r in DarkCuisineRecipes.recipes)if(__state=="dc_food_"+r.id&&!dark){normal=true;break;}
  if(!dark&&!normal)return;
  try{string key=dark?"sales_dark":"sales_normal";int count=ModHelper.GetModDataInt("dark.cuisine.merchant",key,0);ModHelper.SetModDataInt("dark.cuisine.merchant",key,count+1);if(__state=="dc_food_happy_drink"||__state=="dc_food_happy_pudding"||__state=="dc_food_happy_jelly"){int happy=ModHelper.GetModDataInt("dark.cuisine.merchant","happy_sales",0);ModHelper.SetModDataInt("dark.cuisine.merchant","happy_sales",happy+1);DarkCuisineGuestDependency.RecordSale(__instance,__state);}}
  catch(System.Exception e){Debug.LogWarning("DarkCuisine sale record: "+e.Message);}
 }
}

// Keep the existing native item shape, slots, ownership and removal rules.
// Normalize artwork to its native template instead of faking its size with PPU.
public static class DarkCuisineIcons {
 const string ModId="dark.cuisine.merchant";
 public static void Prepare(LoadedMod mod){
  if(mod==null||mod.Manifest==null||mod.Manifest.ID!=ModId||mod.Sprites==null)return;
  Fit(mod,"rat_meat","small_raw_meat");
  Fit(mod,"rat_soup","cup_noodle");
  Fit(mod,"fruit_milk","items_food_juice");
  Fit(mod,"dc_kitchen_station","cup_noodle");
  Fit(mod,"dc_ing_rat_patty","small_raw_meat");Fit(mod,"dc_ing_rat_mince","small_raw_meat");
  foreach(var recipe in DarkCuisineRecipes.recipes)Fit(mod,recipe.icon,DarkCuisineRecipes.RecipeTemplate(recipe));
  foreach(var supply in DarkCuisineRecipes.supplies)Fit(mod,"dc_ing_"+supply.id,DarkCuisineRecipes.SupplyTemplate(supply));
 }
 static void Fit(LoadedMod mod,string key,string template){
  Sprite source;
  if(!mod.Sprites.TryGetValue(key,out source)||source==null||source.name=="DCM_fitted_"+key)return;
  try {
   Sprite native=RenderHandler.LoadFromAtlas("Items/items_food",template);
   if(native==null||native==RenderHandler.unknownSprite)return;
   Texture2D input=source.texture;
   Color32[] pixels=input.GetPixels32();
   int sw=input.width,sh=input.height,x0=sw,y0=sh,x1=-1,y1=-1;
   if(key.StartsWith("dc_"))RemoveEdgeBackground(pixels,sw,sh);
   for(int y=0;y<sh;y++)for(int x=0;x<sw;x++)if(pixels[y*sw+x].a>16){x0=Mathf.Min(x0,x);y0=Mathf.Min(y0,y);x1=Mathf.Max(x1,x);y1=Mathf.Max(y1,y);}
   if(x1<x0||y1<y0)return;
   int w=Mathf.RoundToInt(native.rect.width),h=Mathf.RoundToInt(native.rect.height);
   if(w<2||h<2)return;
   // Crop transparent margins; preserve aspect ratio and leave one pixel padding.
   float scale=Mathf.Min((w-2f)/(x1-x0+1),(h-2f)/(y1-y0+1));
   int dw=Mathf.Max(1,Mathf.RoundToInt((x1-x0+1)*scale));
   int dh=Mathf.Max(1,Mathf.RoundToInt((y1-y0+1)*scale));
   int ox=(w-dw)/2,oy=(h-dh)/2;
   Color32[] output=new Color32[w*h];
   for(int y=0;y<dh;y++)for(int x=0;x<dw;x++){
    int sx=x0+Mathf.Min(x1-x0,(int)((x+.5f)*(x1-x0+1)/dw));
    int sy=y0+Mathf.Min(y1-y0,(int)((y+.5f)*(y1-y0+1)/dh));
    output[(oy+y)*w+ox+x]=pixels[sy*sw+sx];
   }
   Texture2D texture=new Texture2D(w,h,TextureFormat.RGBA32,false);
   texture.filterMode=FilterMode.Point;texture.wrapMode=TextureWrapMode.Clamp;
   texture.SetPixels32(output);texture.Apply(false,false);
   Sprite fitted=Sprite.Create(texture,new Rect(0,0,w,h),new Vector2(.5f,.5f),native.pixelsPerUnit,0,SpriteMeshType.FullRect);
   fitted.name="DCM_fitted_"+key;mod.Sprites[key]=fitted;
   Debug.Log("[DarkCuisine icons] "+key+" native="+w+"x"+h+" ppu="+native.pixelsPerUnit);
  }catch(System.Exception e){Debug.LogWarning("[DarkCuisine icons] "+key+": "+e.Message);}
 }
 static void RemoveEdgeBackground(Color32[] pixels,int w,int h){
  Color32 bg=pixels[0];
  // Only remove an opaque, near-uniform edge background; preserve existing transparency.
  Color32 corner=pixels[w-1],bottom=pixels[(h-1)*w];
  if(bg.a<240||ColorDistance(bg,corner)>25||ColorDistance(bg,bottom)>25)return;
  bool[] seen=new bool[w*h];var queue=new System.Collections.Generic.Queue<int>();
  for(int x=0;x<w;x++){queue.Enqueue(x);queue.Enqueue((h-1)*w+x);}
  for(int y=0;y<h;y++){queue.Enqueue(y*w);queue.Enqueue(y*w+w-1);}
  while(queue.Count>0){int i=queue.Dequeue();if(seen[i])continue;seen[i]=true;Color32 c=pixels[i];if(c.a<16||ColorDistance(c,bg)>35)continue;pixels[i]=new Color32(c.r,c.g,c.b,0);int x=i%w,y=i/w;if(x>0)queue.Enqueue(i-1);if(x+1<w)queue.Enqueue(i+1);if(y>0)queue.Enqueue(i-w);if(y+1<h)queue.Enqueue(i+w);}
 }
 static int ColorDistance(Color32 a,Color32 b){return Mathf.Max(Mathf.Abs((int)a.r-b.r),Mathf.Max(Mathf.Abs((int)a.g-b.g),Mathf.Abs((int)a.b-b.b)));}
 public static void RepairHitArea(GameItemElement item){
  if(item==null||!item.useSpriteFromMod||item.spriteAtlasPath!=ModId)return;
  if(item.spritePath!="rat_meat"&&item.spritePath!="rat_soup"&&item.spritePath!="fruit_milk"&&item.spritePath!="dc_kitchen_station"&&!DarkCuisineRecipes.IsIcon(item.spritePath)&&!item.spritePath.StartsWith("dc_ing_"))return;
  foreach(var mod in ModLoader.Mods)if(mod.Manifest!=null&&mod.Manifest.ID==ModId){Prepare(mod);break;}
  item.ValidatePartialSprite();
  // Only the item's bounded image receives clicks. Never bypass MayRemove or inventory locks.
  if(item.background!=null&&item.background.image!=null){
   item.background.image.raycastTarget=true;
   item.background.image.alphaHitTestMinimumThreshold=0f;
  }
  if(item.fakeBackground!=null&&item.fakeBackground.image!=null)item.fakeBackground.image.raycastTarget=false;
 }
}
[HarmonyPatch(typeof(GameItemElement),"ValidateSelectLocked")]
public static class DarkCuisineHitAreaPatch {
 static void Postfix(GameItemElement __instance){DarkCuisineIcons.RepairHitArea(__instance);}
}

public static class DarkCuisineRecipes {
 public class Recipe {public string id,name,icon,description;public string[] ingredients;public Recipe(string i,string n,string k,string d,params string[] a){id=i;name=n;icon=k;description=d;ingredients=a;}}
 public class Supply {public string id,name;public int price;public Supply(string i,string n,int p){id=i;name=n;price=p;}}
 public static readonly Supply[] supplies={
  new Supply("bun","汉堡胚",35),new Supply("patty","上等肉排",100),new Supply("box","包装盒",15),new Supply("vegetable","蔬菜",35),new Supply("mushroom","食用蘑菇",40),new Supply("noodle","面条",35),new Supply("sauce","酱料",25),new Supply("rice","米饭",30),new Supply("fruit","营养果",45),new Supply("sugar","糖",15),new Supply("can","空罐",20),new Supply("concentrate","快乐水浓缩液",80),new Supply("cup","饮料杯",15)};
 public static readonly Recipe[] recipes={
  new Recipe("fried_rice","蔬菜炒饭","dc_fried_rice","料理成品｜用米饭与蔬菜炒制。","rice","vegetable"),
  new Recipe("vegetable_soup","蔬菜汤","dc_vegetable_soup","料理成品｜用蔬菜和水熬制。","vegetable","bottled_water"),
  new Recipe("meat_skewer","烤肉串","dc_meat_skewer","料理成品｜生肉和调味酱烤制。","meat","sauce"),
  new Recipe("baked_mushroom","烤蘑菇","dc_baked_mushroom","料理成品｜蘑菇烘烤至熟。","mushroom","sauce"),
  new Recipe("meat_can","肉罐头","dc_meat_can","料理成品｜将生肉加工装罐。","meat","can"),
  new Recipe("fruit_can","水果罐头","dc_fruit_can","料理成品｜营养果加糖装罐。","fruit","sugar","can"),
  new Recipe("milk_jelly","牛奶冻","dc_milk_jelly","料理成品｜牛奶和糖制成。","processed_milk","sugar"),
  new Recipe("fizzy_drink","果味汽饮","dc_fizzy_drink","料理成品｜果汁与瓶装水调制。","processed_juice","bottled_water","cup"),
  new Recipe("rat_fried_rice","特制炒饭","dc_rat_fried_rice","劣质料理｜混入鼠肉碎的炒饭。","rice","rat_mince","vegetable"),
  new Recipe("rat_skewer","特制肉串","dc_rat_skewer","劣质料理｜用鼠肉制作并调味的肉串。","rat_mince","sauce"),
  new Recipe("mystery_soup","神秘蘑菇汤","dc_mystery_soup","劣质料理｜蘑菇汤里混入可疑的鼠肉碎。","mushroom","rat_mince","bottled_water"),
  new Recipe("happy_jelly","快乐牛奶冻","dc_happy_jelly","快乐料理｜牛奶冻里掺入快乐水浓缩液。","processed_milk","sugar","concentrate"),
  new Recipe("burger","肉排汉堡","dc_burger","料理成品｜汉堡胚夹着上等肉排。","bun","patty","box"),
  new Recipe("cheeseburger","奶酪汉堡","dc_cheeseburger","料理成品｜肉排与奶酪的组合。","bun","patty","processed_cheese","box"),
  new Recipe("meat_stew","暖心肉汤","dc_meat_stew","料理成品｜生肉和蔬菜熬成的热汤。","meat","vegetable","bottled_water"),
  new Recipe("mushroom_soup","蘑菇浓汤","dc_mushroom_soup","料理成品｜用蘑菇与牛奶熬制。","mushroom","processed_milk","bottled_water"),
  new Recipe("pasta","肉酱面","dc_pasta","料理成品｜肉酱与面条。","noodle","meat","sauce"),
  new Recipe("cheese_rice","芝士烤饭","dc_cheese_rice","料理成品｜奶酪与蔬菜烤饭。","rice","processed_cheese","vegetable"),
  new Recipe("fruit_pudding","营养果布丁","dc_fruit_pudding","料理成品｜营养果、牛奶和糖制作。","fruit","processed_milk","sugar"),
  new Recipe("special_burger","招牌特制汉堡","dc_special_burger","黑心料理｜看似普通的肉排掩盖了可疑的食材来源。","bun","rat_patty","sauce","box"),
  new Recipe("special_pasta","招牌肉酱面","dc_special_pasta","黑心料理｜浓重的酱料掩盖了鼠肉的味道。","noodle","rat_mince","sauce"),
  new Recipe("mixed_can","混合肉罐头","dc_mixed_can","黑心料理｜混合了普通肉与鼠肉的罐头。","meat","rat_mince","can"),
  new Recipe("happy_drink","快乐特饮","dc_happy_drink","黑心料理｜添加了来源不明的快乐水浓缩液。","processed_juice","concentrate","cup"),
  new Recipe("happy_pudding","快乐布丁","dc_happy_pudding","黑心料理｜加了快乐水浓缩液的甜品。","processed_milk","sugar","concentrate")};
 public static bool IsIcon(string key){foreach(var r in recipes)if(r.icon==key)return true;return false;}
 public static void Register(ModItemDirectory dir){
  foreach(var supply in supplies){var x=supply;dir.Add("dc_ing_"+x.id,()=>CreateSupply(dir,x));}
  foreach(var recipe in recipes){var x=recipe;dir.Add("dc_food_"+x.id,()=>CreateFood(dir,x));}
 }
 public static string SupplyTemplate(Supply s){return s.id=="concentrate"||s.id=="cup"||s.id=="sauce"?"items_food_juice":s.id=="can"?"cup_noodle":"small_raw_meat";}
 public static string RecipeTemplate(Recipe r){return (r.id=="happy_drink"||r.id=="fizzy_drink")?"items_food_juice":r.id=="burger"||r.id=="cheeseburger"||r.id=="special_burger"?"small_raw_meat":"cup_noodle";}
 public static string ProcessName(Recipe r){if(r.id=="burger"||r.id=="cheeseburger"||r.id=="special_burger")return "组装";if(r.id=="meat_stew"||r.id=="mushroom_soup")return "熬煮";if(r.id=="pasta"||r.id=="special_pasta")return "煮制";if(r.id=="cheese_rice")return "烘烤";if(r.id=="mixed_can")return "混合装罐";if(r.id=="happy_drink"||r.id=="fizzy_drink")return "调制";if(r.id=="fried_rice"||r.id=="rat_fried_rice")return "炒制";if(r.id=="vegetable_soup"||r.id=="mystery_soup")return "熬煮";if(r.id=="meat_can"||r.id=="fruit_can")return "装罐";if(r.id=="meat_skewer"||r.id=="rat_skewer"||r.id=="baked_mushroom")return "烘烤";return "凝制";}
 public static GameItem CreateProcessed(ModItemDirectory dir,string name,string description){var item=dir.Empty().SetName(name).SetSpriteAndShape("Items/items_food","small_raw_meat");item.useSpriteFromMod=true;item.SetSprite("dark.cuisine.merchant",name=="鼠肉碎"?"dc_ing_rat_mince":"dc_ing_rat_patty");item.unitValue=90;item.shortDescription="加工半成品｜"+description;item.SetGameItemType("FOOD");FoodItemHelper.InitFoodItem(item,300,false,false);return item;}
 public static GameItem CreateStation(ModItemDirectory dir){
  GameItem item=dir.Empty().SetName("料理工作台").SetSpriteAndShape("Items/items_food","cup_noodle");
  item.useSpriteFromMod=true;item.SetSprite("dark.cuisine.merchant","dc_kitchen_station");
  item.unitValue=500;item.shortDescription="料理设备｜便携灶台与砧板。放入食材，选择切碎、煎制、熬煮等食谱后制作。";
  var manager=CraftingHelper.InitCraftingTable(item);
  if(manager!=null){
   AddNativeRecipe(manager,"切碎鼠肉 → 鼠肉碎","dc_ing_rat_mince",new[]{"rat"});
   AddNativeRecipe(manager,"煎制鼠肉碎 → 鼠肉肉排","dc_ing_rat_patty",new[]{"rat_mince"});
   AddNativeRecipe(manager,"煎制生肉 → 上等肉排","dc_ing_patty",new[]{"meat"});
   AddNativeRecipe(manager,"熬煮：特制肉汤","dark_cuisine_rat_soup",new[]{"rat","bottled_water"});
   AddNativeRecipe(manager,"调制：奶香果饮","dark_cuisine_fruit_milk",new[]{"processed_milk","processed_juice"});
   AddNativeRecipe(manager,"熬煮：芝士肉汤","dark_cuisine_cheese_soup",new[]{"meat","processed_cheese","bottled_water"});
   foreach(var recipe in recipes){var r=recipe;var craft=new CraftingRecipe(ProcessName(r)+"："+r.name);craft.customName=ProcessName(r)+"："+r.name;craft.SetDescription(r.description+" 加工方式："+ProcessName(r)+"。");
   foreach(var ingredient in r.ingredients){string required=ingredient;craft.AddMaterial(Name(required),1,itemToCheck=>Matches(itemToCheck,required));}
   craft.SetCraftingConstantFunc("dc_food_"+r.id,1);KitchenCraftSafety.Register(craft,"dc_food_"+r.id);manager.AddRecipe(craft);
  }}
  return item;
 }
 static void AddNativeRecipe(CraftingRecipeManager manager,string title,string result,string[] ingredients){
  var craft=new CraftingRecipe(title);craft.customName=title;
  foreach(var ingredient in ingredients){string required=ingredient;craft.AddMaterial(Name(required),1,item=>Matches(item,required));}
  craft.SetCraftingConstantFunc(result,1);KitchenCraftSafety.Register(craft,result);manager.AddRecipe(craft);
 }
 public static void GiveStation(DarkCuisineMenu menu){try{var entry=EmporiumEntry.Instance;if(entry==null||entry.invElement==null){menu.SetStatus("请先进入存档。");return;}var item=ItemSpawner.Spawn("dc_kitchen_station");if(item==null){menu.SetStatus("工作台尚未加载。");return;}ModHelper.SetItemOwnerShip(item,true);if(!GraphUtils.CanAccept(entry.invElement,item)){item.Destroy();menu.SetStatus("库存空间不足。");return;}if(GraphUtils.TryAcceptAll(entry.invElement,item,-1)!=0){if(item.parentInventory==null)item.Destroy();menu.SetStatus("放入工作台失败。");return;}menu.SetStatus("工作台已放入库存，可打开后测试原版制作界面。");}catch(System.Exception e){menu.SetStatus("工作台获取异常，请检查库存。");Debug.LogWarning("DarkCuisine station: "+e);}}
 static GameItem CreateSupply(ModItemDirectory dir,Supply s){var i=dir.Empty().SetName(s.name).SetSpriteAndShape("Items/items_food",SupplyTemplate(s));i.useSpriteFromMod=true;i.SetSprite("dark.cuisine.merchant","dc_ing_"+s.id);i.unitValue=s.price;i.shortDescription="料理原料｜黑暗料理商采购材料。";return i;}
 static GameItem CreateFood(ModItemDirectory dir,Recipe r){var i=dir.Empty().SetName(r.name).SetSpriteAndShape("Items/items_food",RecipeTemplate(r));i.useSpriteFromMod=true;i.SetSprite("dark.cuisine.merchant",r.icon);i.unitValue=250;i.shortDescription=r.description;i.SetGameItemType("FOOD");FoodItemHelper.InitFoodItem(i,500,false,false);return i;}
 static string Name(string id){if(id=="rat_mince")return "鼠肉碎";if(id=="rat_patty")return "鼠肉肉排";if(id=="meat")return "非鼠肉生肉";if(id=="rat")return "鼠肉";if(id=="processed_cheese")return "奶酪";if(id=="processed_milk")return "牛奶";if(id=="processed_juice")return "果汁";if(id=="bottled_water")return "瓶装水";foreach(var s in supplies)if(s.id==id)return s.name;return id;}
 public static void DrawRecipes(DarkCuisineMenu menu){GUILayout.Space(8);GUILayout.Label("更多料理（材料从自己库存中取用）");foreach(var r in recipes){GUILayout.Label(r.name+"："+string.Join(" + ",System.Array.ConvertAll(r.ingredients,Name)));if(GUILayout.Button("制作「"+r.name+"」"))Craft(menu,r);}}
 public static void DrawSupplies(DarkCuisineMenu menu){GUILayout.Label("测试材料：点击直接获取，不扣信用点。");foreach(var supply in supplies){if(GUILayout.Button("获取"+supply.name+" ×1"))Buy(menu,supply);}foreach(var supply in new[]{new Supply("rat_mince","鼠肉碎",0),new Supply("rat_patty","鼠肉肉排",0)})if(GUILayout.Button("获取"+supply.name+" ×1"))Buy(menu,supply);}
 static bool Matches(GameItem item,string id){if(id=="fruit")return item.identifier=="nutrifruit"||item.identifier=="dc_ing_fruit";if(id=="meat"||id=="rat"){if(item.identifier!="raw_meat"&&item.identifier!="small_raw_meat"&&item.identifier!="morsel"&&item.identifier!="small_morsel")return false;var tag=item.GetTagReadonly("MEAT_TYPE_TAG");bool rat=tag!=null&&tag.GetString()=="ANIMAL_RAT";return id=="rat"?rat:!rat;}return item.identifier==(id.StartsWith("processed_")||id=="bottled_water"?id:"dc_ing_"+id);}
 static void Buy(DarkCuisineMenu menu,Supply s){try{var e=EmporiumEntry.Instance;if(e==null||e.invElement==null){menu.SetStatus("请先进入存档。");return;}var item=ItemSpawner.Spawn("dc_ing_"+s.id);if(item==null){menu.SetStatus("材料尚未加载。");return;}ModHelper.SetItemOwnerShip(item,true);if(!GraphUtils.CanAccept(e.invElement,item)){item.Destroy();menu.SetStatus("库存空间不足，未扣款。");return;}if(GraphUtils.TryAcceptAll(e.invElement,item,-1)!=0){if(item.parentInventory==null)item.Destroy();menu.SetStatus("放入失败，未扣款。");return;}menu.SetStatus("已获取测试材料："+s.name);}catch(System.Exception ex){menu.SetStatus("采购异常，请检查库存和余额。");Debug.LogWarning("DarkCuisine purchase: "+ex);}}
 static void Craft(DarkCuisineMenu menu,Recipe r){try{var e=EmporiumEntry.Instance;if(e==null||e.invElement==null){menu.SetStatus("请先进入存档。");return;}var inv=e.invElement;var chosen=new System.Collections.Generic.List<GameItem>();foreach(string need in r.ingredients){GameItem found=null;foreach(var item in inv.childItems){if(item==null||!GeneralHelper.IsItemOwned(item)||ItemPinHelper.IsPinned(item)||!Matches(item,need))continue;int used=0;foreach(var previous in chosen)if(previous==item)used++;if(item.unitCount>used){found=item;break;}}if(found==null){menu.SetStatus("材料不足：需要未收藏的"+Name(need)+"。");return;}chosen.Add(found);}var product=ItemSpawner.Spawn("dc_food_"+r.id);if(product==null){menu.SetStatus("料理尚未加载。");return;}ModHelper.SetItemOwnerShip(product,true);if(!GraphUtils.CanAccept(inv,product)){product.Destroy();menu.SetStatus("库存空间不足，材料未消耗。");return;}if(GraphUtils.TryAcceptAll(inv,product,-1)!=0){if(product.parentInventory==null)product.Destroy();menu.SetStatus("放入失败，材料未消耗。");return;}foreach(var item in chosen){item.SetAmount(item.unitCount-1);if(item.unitCount<=0)item.Destroy();}menu.SetStatus("制作完成："+r.name);}catch(System.Exception ex){menu.SetStatus("制作异常，请检查库存。");Debug.LogWarning("DarkCuisine craft: "+ex);}}
}

// Player-facing vendor; F9 stays a separate free developer tool.
public static class DarkCuisineMarket {
 const string ModId="dark.cuisine.merchant";
 static CustomUIElement message;
 public static void Register(){
  var location=ModHelper.AddAfterhourLocation(ModId,"dark_cuisine_market",()=>"料理供货商",null,null,Build,"dark.cuisine.merchant:dc_kitchen_station",null,null,()=>true,()=>true);
  if(location!=null){location.usesAfterhourBag=false;location.showsStoreCounters=true;}
 }
 static void Build(CustomUIBuilder ui){
  ui.AddHeader("料理供货商",null);ui.AddLabel("购买工作台和食材，商品送入店内库存；不限购买次数。信用点或空间不足时不会购买。",null);
  ui.AddLabel("请选择商品。",null);message=ui.Last;
  ui.BeginScroll(450);
  Add(ui,"料理工作台","dc_kitchen_station",500,false);
  Add(ui,"小块鼠肉","small_raw_meat",80,true);
  Add(ui,"瓶装水","bottled_water",35,false);
  Add(ui,"牛奶","processed_milk",60,false);
  Add(ui,"果汁","processed_juice",60,false);
  Add(ui,"生肉","raw_meat",90,false);
  Add(ui,"奶酪","processed_cheese",70,false);
  foreach(var supply in DarkCuisineRecipes.supplies){var x=supply;Add(ui,x.name,x.id=="fruit"?"nutrifruit":"dc_ing_"+x.id,x.price,false);}
  ui.End();
 }
 static void Add(CustomUIBuilder ui,string name,string id,int price,bool rat){ui.AddButton(name+"  ·  "+price+"信用点",()=>Purchase(name,id,price,rat),null);}
 static void Report(string text){if(message!=null&&message.IsAlive)message.SetText(text);Debug.Log("[DarkCuisine market] "+text);}
 static void Purchase(string name,string id,int price,bool rat){
  GameItem item=null;bool delivered=false;
  try{var entry=EmporiumEntry.Instance;var store=PlayerStore.Instance;
   if(entry==null||entry.invElement==null||store==null){Report("库存暂不可用，请回店后再试。");return;}
   if(store.playerCash<price){Report("信用点不足，需要 "+price+"。");return;}
   item=ItemSpawner.Spawn(id);if(item==null){Report("商品暂不可用。");return;}
   if(rat){item.ModifyTag("MEAT_TYPE_TAG",t=>t.Enable().SetString("ANIMAL_RAT"),false);GeneralHelper.SetCustomName(item,"鼠肉（小块）");item.useSpriteFromMod=true;item.SetSprite(ModId,"rat_meat");}
   ModHelper.SetItemOwnerShip(item,true);
   if(!GraphUtils.CanAccept(entry.invElement,item)){item.Destroy();Report("库存空间不足，未扣款。");return;}
   if(GraphUtils.TryAcceptAll(entry.invElement,item,-1)!=0){if(item.parentInventory==null)item.Destroy();Report("放入库存失败，未扣款。");return;}
   delivered=true;store.ModCash(-price,false);Report("已购买 "+name+"，花费 "+price+"。");
  }catch(System.Exception e){if(item!=null&&!delivered&&item.parentInventory==null)item.Destroy();Report(delivered?"交易异常，请检查库存和余额。":"购买失败，请检查库存。");Debug.LogWarning("DarkCuisine market: "+e);}
 }
}


// Player-facing messages use the game's morning report. No original story flags are changed.
public static class DarkCuisineNightEvents {
 const string ModId="dark.cuisine.merchant";
 public static void Run(){
  try{var store=PlayerStore.Instance;var station=StoreStation.Instance;if(store==null||station==null)return;
   int day=station.dayCounter;if(ModHelper.GetModDataInt(ModId,"food_report_day",-1)==day)return;
   int normal=ModHelper.GetModDataInt(ModId,"sales_normal",0),dark=ModHelper.GetModDataInt(ModId,"sales_dark",0);
   if(!ModHelper.GetModDataBool(ModId,"report_initialized",false)){
    ModHelper.SetModDataInt(ModId,"report_normal",normal);ModHelper.SetModDataInt(ModId,"report_dark",dark);ModHelper.SetModDataInt(ModId,"food_report_day",day);ModHelper.SetModDataBool(ModId,"report_initialized",true);return;
   }
   int oldNormal=ModHelper.GetModDataInt(ModId,"report_normal",0),oldDark=ModHelper.GetModDataInt(ModId,"report_dark",0);
   if(normal>oldNormal)store.AddNightLog("顾客留言：热食味道不错，有人打算再带朋友光顾。","9c3738");
   if(dark>oldDark){
    store.AddNightLog(dark>=3?"顾客留言：有人很喜欢你的招牌菜，也有人对食材来源起了疑心。":"顾客留言：招牌菜的味道很特别，有人问起里面放了什么。","9c3738");
   }
   ModHelper.SetModDataInt(ModId,"report_normal",normal);ModHelper.SetModDataInt(ModId,"report_dark",dark);ModHelper.SetModDataInt(ModId,"food_report_day",day);
  }catch(System.Exception ex){Debug.LogWarning("DarkCuisine nightly feedback: "+ex);}
 }
}
