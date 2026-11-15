
using System;using System.Collections.Generic;using System.Linq;using System.Reflection;
namespace UnityEngine{public enum TextAnchor{UpperLeft}public struct Color{public Color(float a,float b,float c,float d){}public static Color white=>new();}public static class Debug{public static void LogWarning(object x){Console.WriteLine(x);}}public static class Random{public static float value=0;public static int position;public static int Range(int a,int b)=>Math.Clamp(position,a,b-1);}}
namespace HarmonyLib{[AttributeUsage(AttributeTargets.Class,AllowMultiple=true)]public class HarmonyPatch:Attribute{public HarmonyPatch(Type t,string s){}public HarmonyPatch(Type t,string s,Type[] types){}}public static class AccessTools{public static MethodInfo Method(Type t,string n)=>t.GetMethod(n,BindingFlags.Instance|BindingFlags.NonPublic);}}
public class Txt{public bool enableWordWrapping;}public class Button{}
public class CustomUIElement{public bool IsAlive=true;public Button button=new();public Txt text=new();public string value;public void SetPreferredSize(float a,float b){}public void SetText(string s){value=s;}public void SetVisible(bool b){}public void SetSprite(string s){}public void SetImageColor(UnityEngine.Color c){}public void SetTextColor(UnityEngine.Color c){}}
public class CustomUIWindow{public bool IsAlive=true,IsVisible=true;public void Hide(){IsVisible=false;}public void Show(){IsVisible=true;}public void Close(){IsAlive=false;DarkCuisineHistory.ReportClosed(this);}}
public class CustomUIBuilder{public CustomUIElement Last=new();public List<string> buttons=new();CustomUIWindow window=new();public void AddHeader(string s,string id){Last=new();}public void AddLabel(string s,string id){Last=new(){value=s};}public void AddButton(string s,Action a,string id){buttons.Add(s);Last=new();}public void BeginPanel(float a,float b,UnityEngine.TextAnchor t,float c,float d,string id){Last=new();}public void BeginScroll(float a){}public void End(){}public void SetSize(float a,float b){}public void Center(){}public CustomUIWindow GetWindow()=>window;public void AddSpace(float a){}public void Show(){}}
public class CustomUIManager{public enum Style{Meta}public static CustomUIManager Instance=new();public CustomUIBuilder CreateWindow(string a,string b,string c,object d,Style e)=>new();}
public static class DarkCuisineUI{public static void Wrap(CustomUIElement e,string s,float w){e.SetText(s);}public static float Height(CustomUIWindow w,float a,float b)=>a;public static void FitWindow(CustomUIWindow w,float n){}}
public static class DarkCuisineMarketStyle{public static void Paint(Button b){}}
public static class DarkCuisineMarket{public static CustomUIWindow Window;public static object Location=new();}
public class MapUIManager{public static MapUIManager Instance=new();public object Current=DarkCuisineMarket.Location;}
public static class ModHelper{
public static int attempts;public static bool ready=true;public static Dictionary<string,NetworkUpgrade> definitions=new();public static Dictionary<string,Action> callbacks=new();
public static void SetNetworkTabLabel(string id,Func<string> label){}
public static void AddNetworkUpgrade(string mod,string id,int cost,string subtitle,Func<string> title,Func<string> description,Action action,string tab,string icon,string[] prerequisites,int cooldown,Func<string> sub,Func<string> bought,bool recommended){attempts++;if(!ready)throw new Exception("not ready");var d=new NetworkUpgrade{id=id,source=mod,cost=cost,iconKey=icon,prerequisite=new(prerequisites),cooldownDuration=cooldown};definitions[id]=d;callbacks[id]=action;if(!PlayerStore.Instance.networkUpgrade.ContainsKey(id))PlayerStore.Instance.networkUpgrade[id]=d;}
public static void RemoveNetworkUpgrades(string id){definitions.Clear();callbacks.Clear();}
public static Dictionary<string,string> db=new();public static int GetModDataInt(string m,string k,int d=0)=>db.TryGetValue(k,out var v)&&int.TryParse(v,out var n)?n:d;public static string GetModData(string m,string k,string d)=>db.TryGetValue(k,out var v)?v:d;public static void SetModDataInt(string m,string k,int v)=>db[k]=v.ToString();public static void SetModData(string m,string k,string v)=>db[k]=v;public static void SetClientSource(StoreClient c,string m){}}
public static class ModHook{public static Action OnGameLoadedNormal,OnWakingUpLate;public static Action<string> OnNewGameStarted;public static Action OnHandlingNightlyServicesLate;public static Action<StoreClientManager> OnGenerateCustomerLate;}
public class GameItem{public string identifier;public int unitCount=1;public long unitValue;public bool owned=true;public int markup;public void RemoveItemFeatureByID(string id){markup=0;}public void AddItemFeature(ItemFeature f){markup=f.amount;}}
public class ItemFeature{public int amount;}public static class ItemFeatureList{public static ItemFeature BargainMarkup(int n)=>new(){amount=n};}
public class GameInventory{public List<GameItem> childItems=new();}
public class EmporiumEntry{public static EmporiumEntry Instance=new();public GameInventory invElement=new(),frontInvinvElement=new(),backInvinvElement=new();}
public static class GeneralHelper{public static bool IsItemOwned(GameItem i)=>i.owned;}
public class PlayerStore{public StoreClientManager storeClientManager=new();public Dictionary<string,NetworkUpgrade> networkUpgrade=new();public static PlayerStore Instance=new();public StoreClientInstance currentClientInstance;public int playerCash=1000;public bool isVandalized;public int daySinceLastVandalism=10;public void ModCash(int v,bool b){playerCash+=v;}public void AddNightLog(string a,string b){}public void RefreshCounterItem(){}}
public class StoreClientInstance{public StoreClient client;public StoreClient GetClientBlueprint()=>client;}
public class StoreStation{public static StoreStation Instance=new();public int dayCounter=1;}
public class StoreClientManager{public List<StoreClient> clientStack=new();public void AddClient(StoreClient c)=>clientStack.Add(c);}
public class StoreClient{public enum ClientIntent{BUY,DIALOGUE}public const string FACTION_LOWER="lower";public string identifier,displayName,spriteName,clientFaction;public ClientIntent clientIntent;public bool dismissable,CanReturn,CanReturnAsBuyer;public List<string> clientBuyingIdList=new(),clientBuyingTagList=new();public Dialogue mainDialogue=new();public Action<GameItem> onItemAddedToWeighted;public void SetBudget(int n){}public void AddBasicCheck(){}public void AddBasicDialog(){}public void CompleteClientCreation(bool b){}public bool IsClientBuying()=>clientIntent==ClientIntent.BUY;}
public class Dialogue{public string title,plainText;public string text;public Action start;public Dialogue nextDialogue;public List<Choice> choices=new();public Dialogue SetText(string a,string b){title=a;plainText=text=b;return this;}public void SetStartAction(Action a){start=a;}public void AddChoice(object icon,string text,string description,Dialogue next,Action action,Func<bool> enabled){choices.Add(new(){text=next.plainText,action=action,enabled=enabled,next=next});}}
public class Choice{public Dialogue next;public string text;public Action action;public Func<bool> enabled;public void Click(){if(enabled==null||enabled())action();}}
public static class DirectoryMaster{public static object Item(string s,bool b)=>new();}public class StoreService{public bool unlocked=true;public static StoreService GetWildFixerService()=>throw new Exception("original fixer must not be queried");}
public static class SpriteDict{public static string GetRandomChefSpriteName()=>"chef";public static string GetRandomScientistSpriteName()=>"scientist";}
public static class DarkCuisineRecipes{public class Recipe{public string id="happy_drink",name="快乐特饮";}public static Recipe[] recipes={new()};}
public static class DarkCuisineClassification{public static bool IsHappy(string id)=>id=="dc_food_happy_drink";public static bool IsDark(string id)=>id=="dc_food_happy_drink";}
public static class DarkCuisineCustomerFood{public static bool IsFinishedFood(string id)=>id=="dc_food_happy_drink";}
public static class DarkCuisineWatermelon{public const string Unripe="unripe",Ripe="ripe";}
public static class DarkCuisineStoryEvents{public static void QueueInvestigation(){}public static void QueueThreat(){}}
public static class DarkCuisineOriginalEvents{public static bool CaptureQuestionPrice(string a,int b,bool c)=>false;}
public static class DarkCuisineGuestDependency{public static bool allow;public static bool CanNamePrice(StoreClient c)=>allow;}
public class BargainUIManager{private void RecomputeTradeRepMultiplier(){}}
public class DialogUIManager{public static DialogUIManager Instance=new();public bool StartDialogue(Dialogue d,bool b)=>true;}

namespace UnityEngine{
 public class Object{public bool destroyed;public static void Destroy(Object value){value.destroyed=true;}}
 public struct Vector2{public float x,y;public Vector2(float a,float b){x=a;y=b;}}
 public struct Rect{public float x,y,width,height;public Rect(float a,float b,float c,float d){x=a;y=b;width=c;height=d;}}
 public enum FilterMode{Point}public enum SpriteMeshType{FullRect}
 public class Texture2D:Object{public int width=1536,height=1024;public FilterMode filterMode;}
 public class Sprite:Object{public string name;public Texture2D texture;public Rect rect;public static Sprite Create(Texture2D t,Rect r,Vector2 pivot,int ppu,int border,SpriteMeshType mesh)=>new(){texture=t,rect=r};}
}
public class ModManifest{public string ID;}
public class LoadedMod{public ModManifest Manifest;public Dictionary<string,UnityEngine.Sprite> Sprites=new();public Dictionary<string,UnityEngine.Texture2D> Textures=new();}
public class NetworkUpgrade{public string id,source,iconKey;public int cost,state=1,cooldownDuration,cooldownCurrent;public List<string> prerequisite=new();}
class Program{
 const string A="dc_wild_food_suppress",B="dc_wild_food_delay",C="dc_wild_food_settle",Mod="dark.cuisine.merchant",Icon="dc_wild_food_services";
 static void Check(bool b,string name){if(!b)throw new Exception(name);Console.WriteLine("PASS "+name);}
 static void Set(string k,int value)=>ModHelper.SetModDataInt(Mod,"penalty_"+k,value);
 static int Get(string k)=>ModHelper.GetModDataInt(Mod,"penalty_"+k,0);
 static bool Ready(NetworkUpgrade n,bool original=true){object[] args={n,original};typeof(DarkCuisineWildServiceReadyPatch).GetMethod("Postfix",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,args);return (bool)args[1];}
 static void Main(){
  var old=new NetworkUpgrade{id=A,source=Mod,iconKey="old",state=1,cooldownCurrent=2,prerequisite=new(){"WILD_FIXER"}};PlayerStore.Instance.networkUpgrade[A]=old;
  var foreign=new NetworkUpgrade{id="WILD_FIXER",prerequisite=new(){"VANILLA"},cooldownCurrent=4};PlayerStore.Instance.networkUpgrade[foreign.id]=foreign;
  DarkCuisineWildServices.Register();Check(ModHelper.attempts==0,"enable defers player store registration");
  ModHelper.ready=false;ModHook.OnGameLoadedNormal();Check(ModHelper.definitions.Count==0,"registration failure contained for later retry");
  ModHelper.ready=true;ModHook.OnWakingUpLate();Check(ModHelper.definitions.Count==6,"retry installs six food services");
  Check(ModHelper.definitions.Values.All(x=>x.prerequisite.Count==0),"all food definitions have no unlock prerequisite");
  Check(old.prerequisite.Count==0&&old.iconKey==Mod+":"+Icon,"old saved prerequisite and icon migrated");
  Check(old.state==1&&old.cooldownCurrent==2,"migration retains saved state and cooldown");
  Check(foreign.prerequisite.SequenceEqual(new[]{"VANILLA"})&&foreign.cooldownCurrent==4,"vanilla network state untouched");
  Check(ModHelper.definitions.Values.All(x=>x.cooldownDuration==3),"native three day cooldown preserved");
  ModHook.OnNewGameStarted("test");Check(ModHelper.definitions.Count==6&&ReferenceEquals(old,PlayerStore.Instance.networkUpgrade[A]),"reinstall does not replace runtime entries");
  StoreStation.Instance.dayCounter=3;Set("risk",0);Set("case_active",0);Check(!DarkCuisinePenalty.CanUseWildFoodService(1),"no issue cannot waste service purchase");
  Set("risk",12);Check(DarkCuisinePenalty.CanUseWildFoodService(1)&&DarkCuisinePenalty.CanUseWildFoodService(2)&&DarkCuisinePenalty.CanUseWildFoodService(3),"risk permits food services without querying original fixer");
  Check(Ready(new(){id=A})&&Ready(new(){id="vanilla"}),"food readiness permits absent fixer and leaves vanilla readiness");
  Check(!Ready(new(){id=A},false),"native readiness failure including cooldown is not overridden");
  int cash=PlayerStore.Instance.playerCash;ModHelper.callbacks[A]();Check(Get("risk")==9&&PlayerStore.Instance.playerCash==cash,"native service callback lowers risk without duplicate charge");
  Check(!DarkCuisinePenalty.CanUseWildFoodService(1)&&!DarkCuisinePenalty.CanUseWildFoodService(2)&&!DarkCuisinePenalty.CanUseWildFoodService(3),"shared cooldown still gates all food services");
  StoreStation.Instance.dayCounter+=3;Check(DarkCuisinePenalty.CanUseWildFoodService(1)&&!DarkCuisinePenalty.CanUseWildFoodService(2),"cooldown expiry retains delay risk threshold");
  Set("risk",12);Set("case_active",1);Set("case_item",0);Set("debt",77);Check(!DarkCuisinePenalty.CanUseWildFoodService(2)&&DarkCuisinePenalty.CanUseWildFoodService(3),"active case retains service applicability rules");
  ModHelper.callbacks[C]();Check(Get("risk")==7&&Get("case_active")==0&&Get("debt")==77,"case service clears active case and retains existing compensation");
  StoreStation.Instance.dayCounter+=3;Set("risk",12);ModHelper.callbacks[B]();Check(Get("inspector_delay")==StoreStation.Instance.dayCounter+2,"delay service still delays food inspection");
  StoreStation.Instance.dayCounter=-1;Check(!DarkCuisinePenalty.CanUseWildFoodService(1),"menu cannot use food service without active business day");
  var texture=new UnityEngine.Texture2D();var art=new LoadedMod{Manifest=new(){ID=Mod}};art.Textures[Icon]=texture;DarkCuisineWildServices.PrepareIcon(art);var first=art.Sprites[Icon];Check(first.texture==texture&&first.rect.width==1536&&first.rect.height==1024,"new complete illustration registered without crop or manual sprite");
  DarkCuisineWildServices.PrepareIcon(art);Check(first.destroyed&&art.Sprites[Icon]!=first,"repeat asset preparation releases prior generated sprite");
  var other=new LoadedMod{Manifest=new(){ID="other"}};DarkCuisineWildServices.PrepareIcon(other);Check(other.Sprites.Count==0,"foreign mod artwork untouched");
  BenefitTests.Run();
  DarkCuisineWildServices.Unregister();Check(ModHelper.definitions.Count==0&&ModHook.OnGameLoadedNormal==null&&ModHook.OnWakingUpLate==null&&ModHook.OnNewGameStarted==null,"disable removes food services and hooks");
 }
}




