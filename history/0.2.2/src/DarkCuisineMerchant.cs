using HarmonyLib;
using UnityEngine;
public class DarkCuisineMod : IMod {
 GameObject root;
 public void Init(ModManifest manifest){}
 public void OnEnable(){
  ModHelper.AddStartingScenario("dark.cuisine.merchant","dark_cuisine_start",
   ()=>"黑暗料理商",
   ()=>"在原版当铺经营基础上尝试料理扩展。使用原版食材制作料理；更多食谱、顾客事件与调查仍在开发。",
   new System.Func<string>[] {()=> "F9 打开黑暗料理商面板",()=> "试玩配方：鼠肉与瓶装水制作特制肉汤"},
   null,"icons_apprentice",()=>"扩展玩法 · 试玩版",StartingScenario.TagTone.Positive,false,false);
  ModHook.OnModItemDirectoryInit+=RegisterItems;if(root!=null)return;root=new GameObject("DarkCuisineMerchant");Object.DontDestroyOnLoad(root);root.AddComponent<DarkCuisineMenu>();}
 void RegisterItems(ModItemDirectory dir){dir.Add("dark_cuisine_rat_soup",()=>CreateSoup(dir));}
 static GameItem CreateSoup(ModItemDirectory dir){
  GameItem item=dir.Empty().SetName("特制肉汤").SetSpriteAndShape("Items/items_food","cup_noodle");
  item.unitValue=200;item.shortDescription="一份热腾腾的特制肉汤。";item.SetGameItemType("FOOD");
  FoodItemHelper.InitFoodItem(item,500,false,false);return item;
 }
 public void OnDisable(){ModHelper.RemoveStartingScenarios("dark.cuisine.merchant");ModHook.OnModItemDirectoryInit-=RegisterItems;if(root!=null)Object.Destroy(root);root=null;}
}
public class DarkCuisineMenu : MonoBehaviour {
 bool open;string status="";Font font;Vector2 scroll;Rect box=new Rect(40,70,580,470);
 void Start(){font=Font.CreateDynamicFontFromOSFont(new string[]{"Microsoft YaHei","Arial"},16);}
 void Update(){if(Input.GetKeyDown(KeyCode.F9))open=!open;}
 void OnGUI(){if(!open)return;var previous=GUI.skin.font;if(font!=null)GUI.skin.font=font;box=GUI.Window(827419,box,Draw,"黑暗料理商 · 配方预览");GUI.skin.font=previous;}
 void Draw(int id){
  GUILayout.BeginArea(new Rect(20,36,540,410));scroll=GUILayout.BeginScrollView(scroll);
  var style=new GUIStyle(GUI.skin.label);style.wordWrap=true;
  GUILayout.Label("F9 打开 / 关闭  |  独立模组",style);
  GUILayout.Label("试玩配方：特制肉汤（鼠肉 ×1 + 瓶装水 ×1）",style);
  if(GUILayout.Button("制作一份特制肉汤"))MakeSoup();
  if(!string.IsNullOrEmpty(status))GUILayout.Label(status,style);
  GUILayout.Space(10);GUILayout.Label("经营记录",style);
  try {if(EmporiumEntry.Instance!=null){
   int sales=ModHelper.GetModDataInt("dark.cuisine.merchant","soup_sold",0);
   GUILayout.Label("特制肉汤售出："+sales+" 份",style);
   if(sales>=3)GUILayout.Label("顾客留言：你家的汤颇受欢迎，不过有人开始好奇食材来源。",style);
   else if(sales>0)GUILayout.Label("顾客留言：热汤不错，下次再来看看。",style);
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
  GUILayout.Space(10);GUILayout.Label("正常料理",style);
  GUILayout.Label("肉排汉堡：汉堡胚 + 上等肉排 + 包装盒\n奶酪汉堡：汉堡胚 + 肉排 + 奶酪 + 包装盒\n暖心肉汤：生肉 + 蔬菜 + 水\n蘑菇浓汤：食用蘑菇 + 牛奶 + 水\n肉酱面：面条 + 生肉 + 酱料\n芝士烤饭：米饭 + 奶酪 + 蔬菜\n营养果布丁：营养果 + 牛奶 + 糖",style);
  GUILayout.Space(10);GUILayout.Label("黑心配方",style);
  GUILayout.Label("招牌特制汉堡：汉堡胚 + 鼠肉肉排 + 酱料 + 包装盒\n招牌肉酱面：面条 + 鼠肉碎 + 酱料\n混合肉罐头：生肉 + 鼠肉碎 + 空罐\n快乐特饮：果汁 + 快乐水浓缩液 + 饮料杯\n快乐布丁：牛奶 + 糖 + 快乐水浓缩液",style);
  GUILayout.Space(10);GUILayout.Label("其余配方、专属事件和顾客反馈尚在开发。",style);
  if(GUILayout.Button("关闭"))open=false;
  GUILayout.EndScrollView();GUILayout.EndArea();GUI.DragWindow(new Rect(0,0,580,28));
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
   int added=GraphUtils.TryAcceptAll(inv,result,-1);
   if(added!=1){if(result.parentInventory==null)result.Destroy();status="无法放入料理，材料未消耗。";return;}
   ConsumeOne(meat);ConsumeOne(water);status="制作完成：特制肉汤已放入库存。";
  }catch(System.Exception e){status="制作未完成，请检查库存；"+e.Message;Debug.LogWarning("DarkCuisine craft: "+e);}
 }
 void ConsumeOne(GameItem item){item.SetAmount(item.unitCount-1);if(item.unitCount<=0)item.Destroy();}
 int CountRat(GameGridInventory inventory){int n=0;if(inventory==null||inventory.childItems==null)return 0;foreach(var item in inventory.childItems){if(item==null||!GeneralHelper.IsItemOwned(item))continue;var tag=item.GetTagReadonly("MEAT_TYPE_TAG");if(tag!=null && tag.GetString()=="ANIMAL_RAT")n+=item.unitCount;}return n;}
 int Count(GameGridInventory inventory,string id){int n=0;if(inventory==null||inventory.childItems==null)return 0;foreach(var item in inventory.childItems)if(item!=null && item.identifier==id && GeneralHelper.IsItemOwned(item))n+=item.unitCount;return n;}
 void OnDestroy(){if(font!=null)Object.Destroy(font);}
}

[HarmonyPatch(typeof(PlayerStore),"SellItem")]
public static class DarkCuisineSalePatch {
 static void Prefix(GameItem __0,out bool __state){__state=__0!=null&&__0.identifier=="dark_cuisine_rat_soup";}
 static void Postfix(bool __state){
  if(!__state)return;
  try{int n=ModHelper.GetModDataInt("dark.cuisine.merchant","soup_sold",0);ModHelper.SetModDataInt("dark.cuisine.merchant","soup_sold",n+1);}
  catch(System.Exception e){Debug.LogWarning("DarkCuisine sale record: "+e.Message);}
 }
}

