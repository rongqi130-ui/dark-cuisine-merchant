using HarmonyLib;
using UnityEngine;
public class DarkCuisineMod : IMod {
 GameObject root;
 public void Init(ModManifest manifest){}
 public void OnEnable(){
  if(root!=null)return;
  DarkCuisineDeveloperTools.Initialize();
  ModHelper.AddStartingScenario("dark.cuisine.merchant","dark_cuisine_start",
   ()=>"黑暗料理商",
   ()=>"经营当铺之余采购食材、制作料理。正常料理安稳经营；黑暗料理可能带来顾客投诉与调查。",
   new System.Func<string>[] {()=> "新开局免费获得料理工作台",()=> "夜间向料理供货商领取食材并采购",()=> "制作料理并关注顾客反馈与调查"},
   null,"icons_apprentice",()=>"扩展玩法 · 黑暗料理商",StartingScenario.TagTone.Positive,false,false);
  DarkCuisineMarket.Register();
  DarkCuisineBetrayalVisits.Register();DarkCuisineCharacters.Register();DarkCuisineStoryEvents.Register();DarkCuisineOriginalEvents.Register();DarkCuisineMelonDoorNote.Register();
  ModHook.OnNewGameStarted+=DarkCuisineNightEvents.OnNewGame;ModHook.OnGameLoadedNormal+=DarkCuisineNightEvents.OnLoad;
  DarkCuisineGuestDependency.Register();DarkCuisinePenalty.Register();DarkCuisineWildServices.Register();DarkCuisineExperiments.Register();
  ModHook.OnGameLoadedNormal+=DarkCuisinePricing.RefreshOwned;ModHook.OnWakingUpLate+=DarkCuisinePricing.RefreshOwned;
  ModHook.OnHandlingNightlyServicesLate+=DarkCuisineNightEvents.Run;
  ModHook.OnModItemDirectoryInit+=RegisterItems;ModHook.OnModAssetsLoaded+=ScaleIcons;root=new GameObject("DarkCuisineMerchant");Object.DontDestroyOnLoad(root);root.AddComponent<DarkCuisineMenu>();root.AddComponent<DarkCuisineCounterLetterDriver>();root.AddComponent<DarkCuisineUIDriver>();}
 void ScaleIcons(LoadedMod mod){DarkCuisineIcons.Prepare(mod);DarkCuisineWildServices.PrepareIcon(mod);}
 void RegisterItems(ModItemDirectory dir){dir.Add(DarkCuisineWatermelon.Unripe,()=>DarkCuisineWatermelon.Create(dir,false));dir.Add(DarkCuisineWatermelon.Ripe,()=>DarkCuisineWatermelon.Create(dir,true));dir.Add(DarkCuisineRat.MorselId,()=>DarkCuisineRat.Create(dir,true));dir.Add(DarkCuisineRat.MeatId,()=>DarkCuisineRat.Create(dir,false));dir.Add("dark_cuisine_rat_soup",()=>CreateSoup(dir));dir.Add("dark_cuisine_fruit_milk",()=>CreateFruitMilk(dir));dir.Add("dark_cuisine_cheese_soup",()=>CreateCheeseSoup(dir));dir.Add("dc_kitchen_station",()=>DarkCuisineRecipes.CreateStation(dir));dir.Add("dc_ing_rat_patty",()=>DarkCuisineRecipes.CreateProcessed(dir,"肉饼","生肉经切碎、压制和煎制后的半成品。"));dir.Add("dc_ing_rat_mince",()=>DarkCuisineRecipes.CreateProcessed(dir,"肉馅","生肉经切碎后的半成品。"));DarkCuisineRecipes.Register(dir);DarkCuisineExperiments.RegisterItems(dir);DarkCuisineBetrayalProps.Register(dir);}
 static GameItem CreateSoup(ModItemDirectory dir){
  GameItem item=dir.Empty().SetName("特制肉汤").SetSpriteAndShape("Items/items_food","cup_noodle");
  item.useSpriteFromMod=true;item.SetSprite("dark.cuisine.merchant","rat_soup");
  item.unitValue=DarkCuisinePricing.BaseValue("dark_cuisine_rat_soup");item.shortDescription="料理成品｜用原版生肉和满瓶净水熬制的浓汤。";item.SetGameItemType("FOOD");
  FoodItemHelper.InitFoodItem(item,500,false,false);return item;
 }
 static GameItem CreateFruitMilk(ModItemDirectory dir){
  GameItem item=dir.Empty().SetName("奶香果饮").SetSpriteAndShape("Items/items_food","items_food_juice");
  item.useSpriteFromMod=true;item.SetSprite("dark.cuisine.merchant","fruit_milk");
  item.unitValue=DarkCuisinePricing.BaseValue("dark_cuisine_fruit_milk");item.shortDescription="用牛奶和果汁调制的饮品。";item.SetGameItemType("FOOD");
  FoodItemHelper.InitFoodItem(item,400,false,false);return item;
 }
 static GameItem CreateCheeseSoup(ModItemDirectory dir){
  GameItem item=dir.Empty().SetName("芝士肉汤").SetSpriteAndShape("Items/items_food","cup_noodle");
  item.unitValue=DarkCuisinePricing.BaseValue("dark_cuisine_cheese_soup");item.shortDescription="料理成品｜生肉、奶酪与瓶装水熬制的浓汤。";item.SetGameItemType("FOOD");
  FoodItemHelper.InitFoodItem(item,550,false,false);return item;
 }
 public void OnDisable(){DarkCuisineExperiments.Unregister();ModHook.OnNewGameStarted-=DarkCuisineNightEvents.OnNewGame;ModHook.OnGameLoadedNormal-=DarkCuisineNightEvents.OnLoad;DarkCuisinePortraits.Clear();DarkCuisineBetrayalVisits.Unregister();DarkCuisineCharacters.Unregister();DarkCuisineMelonDoorNote.Unregister();DarkCuisineOriginalEvents.Unregister();DarkCuisineStoryEvents.Unregister();DarkCuisineGuestDependency.Unregister();DarkCuisinePenalty.Unregister();DarkCuisineWildServices.Unregister();DarkCuisineMarket.Unregister();ModHook.OnGameLoadedNormal-=DarkCuisinePricing.RefreshOwned;ModHook.OnWakingUpLate-=DarkCuisinePricing.RefreshOwned;ModHook.OnHandlingNightlyServicesLate-=DarkCuisineNightEvents.Run;KitchenCraftSafety.Clear();ModHelper.RemoveAfterhourLocations("dark.cuisine.merchant");ModHelper.RemoveStartingScenarios("dark.cuisine.merchant");ModHook.OnModItemDirectoryInit-=RegisterItems;ModHook.OnModAssetsLoaded-=ScaleIcons;if(root!=null)Object.Destroy(root);root=null;}
}
public class DarkCuisineMenu : MonoBehaviour {
 bool open;int page;string status="";Font font;Vector2 scroll;Rect box=new Rect(40,70,580,470);
 void Start(){font=Font.CreateDynamicFontFromOSFont(new string[]{"Microsoft YaHei","Arial"},16);}
 void Update(){DarkCuisineDeveloperConfigGate.Refresh();if(DarkCuisineDeveloperTools.TryToggle(ref open,Input.GetKeyDown(KeyCode.F9)))RefreshExisting();}
 void RefreshExisting(){try{var e=EmporiumEntry.Instance;if(e==null)return;RefreshInventory(e.invElement);RefreshInventory(e.frontInvinvElement);RefreshInventory(e.backInvinvElement);}catch(System.Exception ex){Debug.LogWarning("DarkCuisine refresh icons: "+ex.Message);}}
 void RefreshInventory(GameInventory inventory){if(inventory==null||inventory.childItems==null)return;foreach(var item in inventory.childItems){if(item==null||!GeneralHelper.IsItemOwned(item))continue;string icon=null;if(item.identifier=="dc_kitchen_station")icon=item.spritePath=="dc_kitchen_station_large"?"dc_kitchen_station_large":"dc_kitchen_station";else if(item.identifier=="dark_cuisine_rat_soup")icon="rat_soup";else if(item.identifier=="dark_cuisine_fruit_milk")icon="fruit_milk";else if(item.identifier==DarkCuisineRat.MorselId||item.identifier==DarkCuisineRat.MeatId){GeneralHelper.SetCustomName(item,"生肉（旧材料）");item.shortDescription="旧版兼容材料｜可直接用于生肉配方。";item.useSpriteFromMod=false;item.SetSprite("Items/items_food","small_raw_meat");}else if(icon=="rat_soup"){GeneralHelper.SetCustomName(item,"特制肉汤");item.shortDescription="正常料理｜用原版生肉和满瓶净水熬制的浓汤。";item.EnableTag(DarkCuisineClassification.Tag,false);}if(icon!=null){item.useSpriteFromMod=true;item.SetSprite("dark.cuisine.merchant",icon);item.Validate();Debug.Log("[DarkCuisine interaction] "+item.identifier+" amount="+item.unitCount+" parent="+(item.parentInventory!=null)+" mayRemove="+item.MayRemove()+" maxRemove="+item.MaxNumRemove());}}}
 void OnGUI(){if(!DarkCuisineDeveloperTools.Enabled){open=false;return;}if(!open)return;var skin=GUI.skin;var previous=skin.font;bool labelWrap=skin.label.wordWrap,buttonWrap=skin.button.wordWrap;try{if(font!=null)skin.font=font;skin.label.wordWrap=true;skin.button.wordWrap=true;box=GUI.Window(827419,box,Draw,"黑暗料理商 · 料理测试");}finally{skin.font=previous;skin.label.wordWrap=labelWrap;skin.button.wordWrap=buttonWrap;}}
 void Draw(int id){
  GUILayout.BeginArea(new Rect(20,36,540,410));
  var style=new GUIStyle(GUI.skin.label);style.wordWrap=true;
  GUILayout.Label("F9 打开 / 关闭  |  拖动物品前请关闭此面板",style);
  int next=GUILayout.Toolbar(page,new string[]{"刷取料理","获取材料","库存与记录","案件测试","实验室测试","事件测试"});if(next!=page){page=next;scroll=Vector2.zero;}
  if(!string.IsNullOrEmpty(status))GUILayout.Label(status,style);
  scroll=GUILayout.BeginScrollView(scroll);
  if(page==3)DarkCuisineFoodCases.DrawTests();
  if(page==4)DarkCuisineExperiments.DrawTests();
  if(page==5)DarkCuisineEventDebug.Draw();
  if(page==0)DarkCuisineFoodDebug.Draw(SetStatus);
  if(page==1){
  GUILayout.Space(10);GUILayout.Label("测试材料",style);
  if(GUILayout.Button("测试：获取料理工作台"))DarkCuisineRecipes.GiveStation(this);
  DarkCuisineRecipes.DrawSupplies(this);
  GUILayout.Label("测试材料：点击直接获取，不扣信用点。",style);
  if(GUILayout.Button("获取小份生肉 ×1"))BuyIngredient(1);
  if(GUILayout.Button("获取瓶装水 ×1"))BuyIngredient(2);
  if(GUILayout.Button("获取牛奶 ×1"))BuyIngredient(3);
  if(GUILayout.Button("获取果汁 ×1"))BuyIngredient(4);
  if(GUILayout.Button("获取生肉 ×1"))BuyIngredient(5);
  if(GUILayout.Button("获取奶酪 ×1"))BuyIngredient(6);
  GUILayout.Space(6);GUILayout.Label("报复道具（举报商贩后的夜间痕迹，可作黑暗料理食材或当垃圾清理）",style);
  for(int i=0;i<DarkCuisineBetrayalProps.Props.Length;i++){int idx=i;if(GUILayout.Button("获取"+DarkCuisineBetrayalProps.Props[idx].name+" ×1")){string msg;DarkCuisineBetrayalProps.GrantTest(idx,out msg);status=msg;}}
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
    GUILayout.Label("生肉："+meat+"  小块生肉："+smallMeat+"  肉块："+morsel+"\n生肉（各规格）："+rat+"  瓶装水："+water+"\n牛奶："+milk+"  奶酪："+cheese+"  果汁："+juice,style);
    GUILayout.Label("原版养老鼠获得的生肉可直接烹饪；旧材料也可继续消耗。",style);
    GUILayout.Label("生肉汤使用生肉和原版瓶装水；收藏物品不会被消耗。",style);
   }
  }catch(System.Exception){GUILayout.Label("库存暂不可读取。",style);}
  GUILayout.Space(10);GUILayout.Label("快乐料理可能触发独立回访；投诉和调查请查看料理供货商的食品事务。",style);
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
   string id=rat?"morsel":choice==2?"bottled_water":choice==3?"processed_milk":choice==4?"processed_juice":choice==5?"raw_meat":"processed_cheese";
   result=ItemSpawner.Spawn(id);
   DarkCuisineWater.PrepareNew(result);
   if(result==null){status="原版食材暂不可用，未扣款。";return;}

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
    if(meat==null&&DarkCuisineRat.IsRat(item))meat=item;
    if(cheese==null&&item.identifier=="processed_cheese")cheese=item;
    if(water==null&&DarkCuisineWater.IsIngredient(item))water=item;
   }
   if(meat==null||cheese==null||water==null){status="材料不足：需要未收藏的生肉、奶酪、瓶装水各 1 份。";return;}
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
    if(water==null && DarkCuisineWater.IsIngredient(item))water=item;
    if(meat==null&&DarkCuisineRat.IsRat(item))meat=item;
   }
   if(meat==null||water==null){status="材料不足：需要库存中未收藏的生肉和瓶装水各 1 份。";return;}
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
 int CountRat(GameGridInventory inventory){int n=0;if(inventory==null||inventory.childItems==null)return 0;foreach(var item in inventory.childItems){if(item==null||!GeneralHelper.IsItemOwned(item))continue;if(DarkCuisineRat.IsRat(item))n+=item.unitCount;}return n;}
 int Count(GameGridInventory inventory,string id){int n=0;if(inventory==null||inventory.childItems==null)return 0;foreach(var item in inventory.childItems)if(item!=null && item.identifier==id && (id!="bottled_water"||DarkCuisineWater.IsIngredient(item)) && GeneralHelper.IsItemOwned(item))n+=item.unitCount;return n;}
 void OnDestroy(){open=false;DarkCuisineDeveloperTools.Shutdown();if(font!=null)Object.Destroy(font);}
}

[HarmonyPatch(typeof(PlayerStore),"SellItem")]
public static class DarkCuisineSalePatch {
 static void Prefix(PlayerStore __instance,GameItem __0,out DarkCuisineFoodCases.SaleAttempt __state){__state=DarkCuisineFoodCases.BeginSingle(__instance,__0);}
 static void Postfix(PlayerStore __instance,GameItem __0,DarkCuisineFoodCases.SaleAttempt __state,bool __runOriginal){
  int paid=__state==null?0:__state.observedPaid;
  if(!DarkCuisineFoodCases.Complete(__instance,__0,__state,__runOriginal,paid,__state!=null&&__state.paymentKnown))return;
  DarkCuisineBulkSalePatch.MarkSingleSale(__0);
  if(!__state.test)RecordSale(__instance,__state.item);
 }
 static System.Exception Finalizer(DarkCuisineFoodCases.SaleAttempt __state,System.Exception __exception){DarkCuisineFoodCases.EndSingle(__state);return __exception;}
 public static void RecordSale(PlayerStore __instance,string __state){
  DarkCuisineStoryEvents.RecordSale(__instance,__state);
  DarkCuisineOriginalEvents.RecordSale(__instance,__state);
  DarkCuisineMelonDoorNote.RecordSale(__instance,__state);
  if(string.IsNullOrEmpty(__state))return;
  bool dark=DarkCuisineClassification.IsDark(__state);
  bool normal=DarkCuisineExperiments.IsFood(__state)&&!dark||__state=="dark_cuisine_fruit_milk"||__state=="dark_cuisine_cheese_soup"||DarkCuisineWatermelon.IsWatermelon(__state);
  foreach(var r in DarkCuisineRecipes.recipes)if(__state=="dc_food_"+r.id&&!dark){normal=true;break;}
  if(!dark&&!normal)return;
  try{DarkCuisineFoodReactions.Record(__instance,__state);}catch(System.Exception e){Debug.LogWarning("[DarkCuisine] Meal reaction: "+e.Message);}
  DarkCuisineHistory.RecordSale(__instance,__state);
  try{string key=dark?"sales_dark":"sales_normal";int count=ModHelper.GetModDataInt("dark.cuisine.merchant",key,0);ModHelper.SetModDataInt("dark.cuisine.merchant",key,count+1);if(DarkCuisineClassification.IsHappy(__state)){int happy=ModHelper.GetModDataInt("dark.cuisine.merchant","happy_sales",0);ModHelper.SetModDataInt("dark.cuisine.merchant","happy_sales",happy+1);DarkCuisineGuestDependency.RecordSale(__instance,__state);}}
  catch(System.Exception e){Debug.LogWarning("DarkCuisine sale record: "+e.Message);}
 }
}

// Keep the existing native item shape, slots, ownership and removal rules.
// Normalize artwork to its native template instead of faking its size with PPU.
public static class DarkCuisineIcons {
 const string ModId="dark.cuisine.merchant";
 public static void Prepare(LoadedMod mod){
  if(mod==null||mod.Manifest==null||mod.Manifest.ID!=ModId||mod.Sprites==null)return;
  Fit(mod,"dc_watermelon_unripe","small_raw_meat");Fit(mod,"dc_watermelon_ripe","small_raw_meat");
  Fit(mod,"rat_meat","small_raw_meat");
  Fit(mod,"rat_soup","cup_noodle");
  Fit(mod,"fruit_milk","items_food_juice");
  Fit(mod,"dc_kitchen_station","cup_noodle");
  Fit(mod,"dc_kitchen_station_large","cup_noodle");
  Fit(mod,"dc_ing_rat_patty","small_raw_meat");Fit(mod,"dc_ing_rat_mince","small_raw_meat");
  foreach(var recipe in DarkCuisineRecipes.recipes)Fit(mod,recipe.icon,DarkCuisineRecipes.RecipeTemplate(recipe));
  foreach(var supply in DarkCuisineRecipes.supplies)Fit(mod,"dc_ing_"+supply.id,DarkCuisineRecipes.SupplyTemplate(supply));
  foreach(var p in DarkCuisineBetrayalProps.Props)Fit(mod,p.icon,"small_raw_meat");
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
   int w=key=="dc_kitchen_station_large"?64:Mathf.RoundToInt(native.rect.width),h=key=="dc_kitchen_station_large"?48:Mathf.RoundToInt(native.rect.height);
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
  if(item.spritePath!="rat_meat"&&item.spritePath!="rat_soup"&&item.spritePath!="fruit_milk"&&item.spritePath!="dc_watermelon_unripe"&&item.spritePath!="dc_watermelon_ripe"&&item.spritePath!="dc_kitchen_station"&&item.spritePath!="dc_kitchen_station_large"&&!DarkCuisineRecipes.IsIcon(item.spritePath)&&!item.spritePath.StartsWith("dc_ing_"))return;
  foreach(var mod in ModLoader.Mods)if(mod.Manifest!=null&&mod.Manifest.ID==ModId){Prepare(mod);break;}
  item.ValidatePartialSprite();
  FitItemImageToGrid(item);
  // Only the item's bounded image receives clicks. Never bypass MayRemove or inventory locks.
  if(item.background!=null&&item.background.image!=null){
   item.background.image.raycastTarget=true;
   item.background.image.alphaHitTestMinimumThreshold=0f;
  }
  if(item.fakeBackground!=null&&item.fakeBackground.image!=null)item.fakeBackground.image.raycastTarget=false;
 }
 public static void FitItemImageToGrid(GameItemElement item){
  if(item.modifiedShape==null||item.widthPixels<=0||item.heightPixels<=0)return;
  var normal=item.background!=null?item.background.image:null;var ghost=item.fakeBackground!=null?item.fakeBackground.image:null;
  if(normal==null)return;var size=normal.rectTransform.sizeDelta;if(size.x<=0||size.y<=0)return;
  float scale=Mathf.Min(1f,Mathf.Min(item.widthPixels/size.x,item.heightPixels/size.y));
  if(scale>=1f)return;normal.rectTransform.sizeDelta=size*scale;if(ghost!=null)ghost.rectTransform.sizeDelta=size*scale;
 }
}
[HarmonyPatch(typeof(GameItemElement),"ValidatePartialSprite")]
public static class DarkCuisineImageBoundsPatch {
 static void Postfix(GameItemElement __instance){
  if(__instance==null||!__instance.useSpriteFromMod||__instance.spriteAtlasPath!="dark.cuisine.merchant")return;
  DarkCuisineIcons.FitItemImageToGrid(__instance);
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
  new Recipe("happy_pudding","快乐布丁","dc_happy_pudding","黑心料理｜加了快乐水浓缩液的甜品。","processed_milk","sugar","concentrate"),
  new Recipe("rotten_stew","烂菜炖肉","dc_rotten_stew","黑暗料理｜把商贩丢下的烂菜叶和肉炖在一起，反正闻不出来。","rotten_veg","meat","bottled_water"),
  new Recipe("spiced_skewer","加料肉串","dc_spiced_skewer","黑暗料理｜撒上门口捡来的来路不明香料，味道冲得鼻子疼。","meat","spice"),
  new Recipe("wood_bread","木屑充数面包","dc_wood_bread","黑暗料理｜面包里掺了木屑，吃着刮嗓子，成本还更低。","bun","wood")};
 public static bool IsIcon(string key){foreach(var r in recipes)if(r.icon==key)return true;return false;}
 public static void Register(ModItemDirectory dir){
  foreach(var supply in supplies){var x=supply;dir.Add("dc_ing_"+x.id,()=>CreateSupply(dir,x));}
  foreach(var recipe in recipes){var x=recipe;dir.Add("dc_food_"+x.id,()=>CreateFood(dir,x));}
 }
 public static string SupplyTemplate(Supply s){return s.id=="concentrate"||s.id=="cup"||s.id=="sauce"?"items_food_juice":s.id=="can"?"cup_noodle":"small_raw_meat";}
 public static string RecipeTemplate(Recipe r){return (r.id=="happy_drink"||r.id=="fizzy_drink")?"items_food_juice":r.id=="burger"||r.id=="cheeseburger"||r.id=="special_burger"?"small_raw_meat":"cup_noodle";}
 public static string ProcessName(Recipe r){if(r.id=="rotten_stew")return "熬煮";if(r.id=="spiced_skewer"||r.id=="wood_bread")return "烘烤";if(r.id=="boiled_burger"||r.id=="boiled_rat_burger"||r.id=="soup_bread")return "水煮";if(r.id=="scrap_can")return "混合装罐";if(r.id=="burnt_rice")return "烘烤";if(r.id=="soaked_pudding")return "浸泡";if(r.id=="burger"||r.id=="cheeseburger"||r.id=="special_burger")return "组装";if(r.id=="meat_stew"||r.id=="mushroom_soup")return "熬煮";if(r.id=="pasta"||r.id=="special_pasta")return "煮制";if(r.id=="cheese_rice")return "烘烤";if(r.id=="mixed_can")return "混合装罐";if(r.id=="happy_drink"||r.id=="fizzy_drink")return "调制";if(r.id=="fried_rice"||r.id=="rat_fried_rice")return "炒制";if(r.id=="vegetable_soup"||r.id=="mystery_soup")return "熬煮";if(r.id=="meat_can"||r.id=="fruit_can")return "装罐";if(r.id=="meat_skewer"||r.id=="rat_skewer"||r.id=="baked_mushroom")return "烘烤";return "凝制";}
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
 internal static string Name(string id){if(id=="rotten_veg")return "烂菜叶";if(id=="spice")return "来路不明香料";if(id=="wood")return "木料";if(id=="food_burger")return "肉排汉堡";if(id=="food_special_burger")return "招牌特制汉堡";if(id=="food_fruit_pudding")return "营养果布丁";if(id=="rat_soup")return "特制肉汤";if(id=="rat_mince")return "肉馅";if(id=="rat_patty")return "肉饼";if(id=="meat")return "生肉";if(id=="rat")return "生肉";if(id=="processed_cheese")return "奶酪";if(id=="processed_milk")return "牛奶";if(id=="processed_juice")return "果汁";if(id=="bottled_water")return "满瓶净水";foreach(var s in supplies)if(s.id==id)return s.name;return id;}
 public static void DrawRecipes(DarkCuisineMenu menu){GUILayout.Space(8);GUILayout.Label("更多料理（材料从自己库存中取用）");foreach(var r in recipes){GUILayout.Label(r.name+"："+string.Join(" + ",System.Array.ConvertAll(r.ingredients,Name)));if(GUILayout.Button("制作「"+r.name+"」"))Craft(menu,r);}}
 public static void DrawSupplies(DarkCuisineMenu menu){GUILayout.Label("测试材料：点击直接获取，不扣信用点。");foreach(var supply in supplies){if(GUILayout.Button("获取"+supply.name+" ×1"))Buy(menu,supply);}foreach(var supply in new[]{new Supply("rat_mince","肉馅",0),new Supply("rat_patty","肉饼",0)})if(GUILayout.Button("获取"+supply.name+" ×1"))Buy(menu,supply);}
 internal static bool Matches(GameItem item,string id){if(item==null||id==null)return false;if(id=="bottled_water")return DarkCuisineWater.IsIngredient(item);if(id.StartsWith("food_"))return item.identifier=="dc_"+id;if(id=="rat_soup")return item.identifier=="dark_cuisine_rat_soup";if(id=="fruit")return item.identifier=="nutrifruit"||item.identifier=="dc_ing_fruit";if(id=="rat")return DarkCuisineRat.IsRat(item);if(id=="meat"){return DarkCuisineRat.IsRat(item);}if(DarkCuisineBetrayalProps.Matches(item,id))return true;return item.identifier==(id.StartsWith("processed_")||id=="bottled_water"?id:"dc_ing_"+id);}
 static void Buy(DarkCuisineMenu menu,Supply s){try{var e=EmporiumEntry.Instance;if(e==null||e.invElement==null){menu.SetStatus("请先进入存档。");return;}var item=ItemSpawner.Spawn("dc_ing_"+s.id);if(item==null){menu.SetStatus("材料尚未加载。");return;}ModHelper.SetItemOwnerShip(item,true);if(!GraphUtils.CanAccept(e.invElement,item)){item.Destroy();menu.SetStatus("库存空间不足，未扣款。");return;}if(GraphUtils.TryAcceptAll(e.invElement,item,-1)!=0){if(item.parentInventory==null)item.Destroy();menu.SetStatus("放入失败，未扣款。");return;}menu.SetStatus("已获取测试材料："+s.name);}catch(System.Exception ex){menu.SetStatus("采购异常，请检查库存和余额。");Debug.LogWarning("DarkCuisine purchase: "+ex);}}
 static void Craft(DarkCuisineMenu menu,Recipe r){try{var e=EmporiumEntry.Instance;if(e==null||e.invElement==null){menu.SetStatus("请先进入存档。");return;}var inv=e.invElement;var chosen=new System.Collections.Generic.List<GameItem>();foreach(string need in r.ingredients){GameItem found=null;foreach(var item in inv.childItems){if(item==null||!GeneralHelper.IsItemOwned(item)||ItemPinHelper.IsPinned(item)||!Matches(item,need))continue;int used=0;foreach(var previous in chosen)if(previous==item)used++;if(item.unitCount>used){found=item;break;}}if(found==null){menu.SetStatus("材料不足：需要未收藏的"+Name(need)+"。");return;}chosen.Add(found);}var product=ItemSpawner.Spawn("dc_food_"+r.id);if(product==null){menu.SetStatus("料理尚未加载。");return;}ModHelper.SetItemOwnerShip(product,true);if(!GraphUtils.CanAccept(inv,product)){product.Destroy();menu.SetStatus("库存空间不足，材料未消耗。");return;}if(GraphUtils.TryAcceptAll(inv,product,-1)!=0){if(product.parentInventory==null)product.Destroy();menu.SetStatus("放入失败，材料未消耗。");return;}foreach(var item in chosen){item.SetAmount(item.unitCount-1);if(item.unitCount<=0)item.Destroy();}menu.SetStatus("制作完成："+r.name);}catch(System.Exception ex){menu.SetStatus("制作异常，请检查库存。");Debug.LogWarning("DarkCuisine craft: "+ex);}}
}

// Player-facing vendor; F9 stays a separate free developer tool.
public static class DarkCuisineMarket {
 const string ModId="dark.cuisine.merchant";
 internal static DelegateAfterhourLocation Location;
 internal static CustomUIWindow Window;
 internal static bool Returning;
 internal static UnityEngine.GameObject Stage;
 internal static UnityEngine.Vector3 OriginalStageScale;
 public static void Register(){
  ModHook.OnNewGameStarted+=OnNewGame;ModHook.OnGameLoadedNormal+=TryDeliverOpeningStation;ModHook.OnGameLoadedNormal+=OnLoadLegacyGrant;ModHook.OnWakingUpLate+=TryDeliverOpeningStation;
  var location=ModHelper.AddAfterhourLocation(ModId,"dark_cuisine_market",()=>"料理供货商",null,OnLeave,Build,"dark.cuisine.merchant:dc_supplier_scene_v3","dark.cuisine.merchant:dc_supplier_scene_v3",null,()=>true,()=>true);
  Location=location;if(location!=null){location.usesAfterhourBag=false;location.showsStoreCounters=true;}
 }
 public static void Unregister(){OnLeave();Location=null;ModHook.OnNewGameStarted-=OnNewGame;ModHook.OnGameLoadedNormal-=TryDeliverOpeningStation;ModHook.OnGameLoadedNormal-=OnLoadLegacyGrant;ModHook.OnWakingUpLate-=TryDeliverOpeningStation;}
 static void OnLeave(){DarkCuisineLedger.Clear();if(Stage!=null)Stage.transform.localScale=OriginalStageScale;Stage=null;Window=null;Returning=false;}
 static void OnNewGame(string scenario){ModHelper.SetModDataInt(ModId,"opening_scenario",1);if(ModHelper.GetModDataInt(ModId,"opening_station_delivered",0)==1)return;ModHelper.SetModDataInt(ModId,"opening_station_pending",1);TryDeliverOpeningStation();if(ModHelper.GetModDataInt(ModId,"opening_station_pending",0)==1&&ModHelper.GetModDataInt(ModId,"opening_station_notified",0)==0){try{var store=PlayerStore.Instance;if(store!=null){store.AddNightLog("开局料理工作台暂未放入库存；腾出空间后可自动补发，也可在料理供货商领取。","9c3738");ModHelper.SetModDataInt(ModId,"opening_station_notified",1);}}catch(System.Exception e){Debug.LogWarning("DarkCuisine opening notice: "+e.Message);}}}
 // Grant the starter kit only to vanilla saves loading this mod for the first time.
 // All markers below live under this mod's "dark.cuisine.merchant" namespace, so the
 // check never reads or affects other installed mods. New games (opening_scenario)
 // and saves already initialized by an earlier version of this mod (food_cases_migrated)
 // are left untouched.
 static void OnLoadLegacyGrant(){
  if(ModHelper.GetModDataInt(ModId,"opening_scenario",0)==1)return;
  if(ModHelper.GetModDataInt(ModId,"legacy_kit_granted",0)==1)return;
  if(ModHelper.GetModDataInt(ModId,"food_cases_migrated",0)==1)return;
  ModHelper.SetModDataInt(ModId,"legacy_kit_granted",1);
  if(ModHelper.GetModDataInt(ModId,"opening_station_delivered",0)!=1)ModHelper.SetModDataInt(ModId,"opening_station_pending",1);
  TryDeliverOpeningStation();
  GrantStarter();
 }
 static void TryDeliverOpeningStation(){
  if(ModHelper.GetModDataInt(ModId,"opening_station_pending",0)!=1||ModHelper.GetModDataInt(ModId,"opening_station_delivered",0)==1)return;
  GameItem item=null;try{var entry=EmporiumEntry.Instance;if(entry==null||entry.invElement==null)return;item=ItemSpawner.Spawn("dc_kitchen_station");if(item==null)return;ModHelper.SetItemOwnerShip(item,true);
   if(!GraphUtils.CanAccept(entry.invElement,item)){item.Destroy();return;}
   if(GraphUtils.TryAcceptAll(entry.invElement,item,-1)!=0){if(item.parentInventory==null)item.Destroy();return;}
   ModHelper.SetModDataInt(ModId,"opening_station_delivered",1);ModHelper.SetModDataInt(ModId,"opening_station_pending",0);
  }catch(System.Exception e){if(item!=null&&item.parentInventory==null)item.Destroy();Debug.LogWarning("DarkCuisine opening station: "+e.Message);}
 }
 internal static bool HasPendingStation(){return ModHelper.GetModDataInt(ModId,"opening_station_pending",0)==1&&ModHelper.GetModDataInt(ModId,"opening_station_delivered",0)!=1;}
 internal static int StarterRemaining(){int n=0;for(int i=0;i<StarterIds.Length;i++)if(ModHelper.GetModDataInt(ModId,"starter_supply_"+i,0)!=1)n++;return n;}
 internal static void ClaimOpeningStation(){if(ModHelper.GetModDataInt(ModId,"opening_station_pending",0)!=1){Report("本存档没有待领取的开局工作台；已有存档可在此购买。");return;}TryDeliverOpeningStation();Report(ModHelper.GetModDataInt(ModId,"opening_station_delivered",0)==1?"免费开局工作台已放入店内库存。":"库存空间不足或工作台暂不可用，腾出空间后可重试。 ");}
 static void Build(CustomUIBuilder ui){
  Window=ui.GetWindow();float height=DarkCuisineUI.Height(Window,850f,680f);ui.SetSize(980f,height);
  ui.BeginRow(8,TextAnchor.MiddleLeft);ui.AddButton("经营报告",DarkCuisineHistory.OpenReport,null);if(ui.Last!=null)ui.Last.SetPreferredSize(220,38);ui.AddLabel("查看纸张形式的经营历史",null);ui.End();
  ui.BeginTabs(4);
  ui.BeginTab("食材采购");DarkCuisineLedger.Build(ui);ui.End();
  ui.BeginTab("食品事务");ui.BeginScroll(height-160);DarkCuisinePenalty.Build(ui);ui.End();ui.End();
  ui.BeginTab("玩法说明");ui.BeginScroll(height-160);
  ui.AddHeader("黑暗料理商玩法",null);
  Label(ui,"1. 启用模组后开始的新存档会免费收到工作台。夜间前往料理供货商领取一次基础食材包；在采购页加入购物车、调整数量后统一结算，不限购买次数。",null);
  Label(ui,"2. 在店内打开料理工作台，左侧选择分类，中间选择菜谱，右侧选择制作方式；成品、用料和库存随做法同步更新，设置份数后即可制作。水煮汉堡等二次制作需要先做对应半成品；材料从店铺库存及其中自有容器取用，收藏或锁定的物品不会消耗。旧工作台里的暂存物品可在工作台内点击取回，库存放不下的会留在原处。",null);
  Label(ui,"料理用水：采购与基础食材包提供装满的 750 毫升净水瓶。食谱每份消耗整瓶；原版同规格满瓶净水也可使用，空瓶、半瓶水和其他液体不能替代。",null);
  Label(ui,"料理研发：工作台上方可切换常规制作、料理研发和研发图鉴。研发选择主食材、辅助食材和工艺，每次投入一组；水煮另耗一满瓶净水。未知组合需确认，有效配方成功率 70%，同配方连续失败三次后下一次必成。普通失败会耗料并得到失败实验品；程序异常走材料回退。首次成功解锁本存档的隐藏菜谱，进入常规制作的实验料理分类量产，原有 33 张基础菜谱继续保留。研发本身不产生投诉、销售风险或交易证据。",null);
  Label(ui,"来信：角色感谢信、质问信和生熟瓜彩蛋信统一放在售货窗口台面，使用原版纸条图标。按原版物品阅读操作打开，用底部“收起纸条”或右上叉号关闭，还可再次阅读。台面满时保留待发，腾出位置后自动补放。",null);
  Label(ui,"西瓜：生瓜和熟瓜都可在采购页购买；卖给顾客时出现不同的买瓜彩蛋，日结在售货台口留下各自的纸条。",null);
  Label(ui,"3. 料理分为正常、黑暗和快乐料理。食品风险控制到访机会，案件证据单独保存；交易本身不证明食品有问题。正常反馈、配料投诉和添加物投诉分别处理，退款仍由顾客到店提出。",null);
  Label(ui,"4. 食品调查员首次到访只提醒。后续正式调查要求证据至少 50，并满足三天经营保护及原有销售条件；可以解释原料、出示实际采购记录、质疑关联、三天整改或和解。证据至少 70 且有具体事实才可能严重处理。整改不拦截交易，成功销售会记录违规；复查由食品调查员当面处理。",null);
  Label(ui,DarkCuisinePenalty.VisitRules,null);
  Label(ui,DarkCuisinePenalty.FineRules,null);
  Label(ui,DarkCuisineConfiscation.Rules,null);
  Label(ui,"5. 王尔德食品服务在原版王尔德网络的“食品事务”页，直接开放，无需解锁原版摆平服务。调查类三项共享三天冷却；无相应问题时不可使用。新增供货牵线 20 信用点（下次成功采购食材八折，工作台除外）、食客引荐 60 信用点（次日起两名额外食客）、售后预约 30 信用点（优先安排待处理投诉顾客，当面决定退款）；新增三项各自三天冷却，未兑现时不能重复购买。",null);
  Label(ui,"风险提示：正常料理基础风险 0；特殊做法 1；劣质材料 2；快乐料理 3。被提醒后继续出售相关料理可能额外增加风险。",null);
  Label(ui,"食谱所列价值为基础价值，不是保证成交价；实际价格和盈利受原版交易、材料成本及其他模组影响。",null);
  ui.End();ui.End();
  ui.EndTabs();
 }
 static void Label(CustomUIBuilder ui,string text,string id){ui.AddLabel(text,id);DarkCuisineUI.Wrap(ui.Last,text,880);}
 internal static void Report(string text){DarkCuisineLedger.SetNotice(text);Debug.Log("[DarkCuisine market] "+text);}
 internal static void PrepareIngredient(GameItem item,string id,bool rat){if(id=="bottled_water")DarkCuisineWater.PrepareNew(item);}

 static readonly string[] StarterIds={"morsel","bottled_water","dc_ing_bun","dc_ing_patty","dc_ing_box","processed_milk","processed_juice"};
 internal static void GrantStarter(){
  var entry=EmporiumEntry.Instance;if(entry==null||entry.invElement==null){Report("库存暂不可用，食材包未领取。 ");return;}
  int given=0;
  for(int i=0;i<StarterIds.Length;i++){
   string key="starter_supply_"+i;if(ModHelper.GetModDataInt(ModId,key,0)==1)continue;GameItem item=null;
   try{item=ItemSpawner.Spawn(StarterIds[i]);if(item==null){Report("食材包部分到账；材料尚未加载，可稍后继续领取。");return;}
    PrepareIngredient(item,StarterIds[i],i==0);ModHelper.SetItemOwnerShip(item,true);
    if(!GraphUtils.CanAccept(entry.invElement,item)){item.Destroy();Report("食材包已领取 "+given+" 份；库存空间不足，腾出空间后可继续领取剩余部分。");return;}
    if(GraphUtils.TryAcceptAll(entry.invElement,item,-1)!=0){if(item.parentInventory==null)item.Destroy();Report("食材包部分到账，请检查库存后继续领取。");return;}
    ModHelper.SetModDataInt(ModId,key,1);given++;
   }catch(System.Exception e){if(item!=null&&item.parentInventory==null)item.Destroy();Debug.LogWarning("DarkCuisine starter: "+e);Report("食材包部分到账，请检查库存后继续领取。");return;}
  }
  Report(given==0?"本存档已领完首次食材包。":"首次食材包领取完成：生肉、瓶装水、汉堡胚、肉排、包装盒、牛奶和果汁各 1 份。");
 }

}


// Player-facing messages use the game's morning report. No original story flags are changed.
public static class DarkCuisineNightEvents {
 const string ModId="dark.cuisine.merchant";
 public static void OnNewGame(string scenario){Initialize(0,0);}
 public static void OnLoad(){if(!ModHelper.GetModDataBool(ModId,"report_initialized",false))Initialize(ModHelper.GetModDataInt(ModId,"sales_normal",0),ModHelper.GetModDataInt(ModId,"sales_dark",0));if(!ModHelper.GetModDataBool(ModId,"report_happy_split",false)){ModHelper.SetModDataInt(ModId,"report_happy",ModHelper.GetModDataInt(ModId,"happy_sales",0));ModHelper.SetModDataBool(ModId,"report_happy_split",true);}}
 static void Initialize(int normal,int dark){ModHelper.SetModDataInt(ModId,"report_normal",normal);ModHelper.SetModDataInt(ModId,"report_dark",dark);ModHelper.SetModDataInt(ModId,"report_happy",ModHelper.GetModDataInt(ModId,"happy_sales",0));ModHelper.SetModDataBool(ModId,"report_happy_split",true);ModHelper.SetModDataInt(ModId,"food_report_day",-1);ModHelper.SetModDataBool(ModId,"report_initialized",true);}
 public static void Run(){
  try{var store=PlayerStore.Instance;var station=StoreStation.Instance;if(store==null||station==null)return;
   int day=station.dayCounter;if(ModHelper.GetModDataInt(ModId,"food_report_day",-1)==day)return;
   int normal=ModHelper.GetModDataInt(ModId,"sales_normal",0),dark=ModHelper.GetModDataInt(ModId,"sales_dark",0);
   if(!ModHelper.GetModDataBool(ModId,"report_initialized",false)){
    Initialize(normal,dark);ModHelper.SetModDataInt(ModId,"food_report_day",day);return;
   }
   int happy=ModHelper.GetModDataInt(ModId,"happy_sales",0),oldHappy=ModHelper.GetModDataInt(ModId,"report_happy",happy);
   int oldNormal=ModHelper.GetModDataInt(ModId,"report_normal",0),oldDark=ModHelper.GetModDataInt(ModId,"report_dark",0);
   if(normal>oldNormal)store.AddNightLog("顾客留言：热食味道不错，有人打算再带朋友光顾。","9c3738");
   if((long)dark-oldDark>System.Math.Max(0L,(long)happy-oldHappy)){
    store.AddNightLog(dark>=3?"顾客留言：有人很喜欢你的招牌菜，也有人对食材来源起了疑心。":"顾客留言：招牌菜的味道很特别，有人问起里面放了什么。","9c3738");
   }
   if(happy>oldHappy)store.AddNightLog("快乐料理留言：有人刚离开又来回购，也有人抱怨总惦记配方里的添加物。","9c3738");
   ModHelper.SetModDataInt(ModId,"report_happy",happy);
   ModHelper.SetModDataInt(ModId,"report_normal",normal);ModHelper.SetModDataInt(ModId,"report_dark",dark);ModHelper.SetModDataInt(ModId,"food_report_day",day);
  }catch(System.Exception ex){Debug.LogWarning("DarkCuisine nightly feedback: "+ex);}
 }
}







