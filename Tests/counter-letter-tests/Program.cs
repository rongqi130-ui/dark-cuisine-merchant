using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
namespace HarmonyLib {public class HarmonyPatch:Attribute{public HarmonyPatch(Type t,string name){}}}
namespace UnityEngine {
 public class MonoBehaviour{}
 public struct Vector2{public float x,y;public Vector2(float a,float b){x=a;y=b;}}
 public static class Time{public static float unscaledTime;}
 public static class Debug{public static List<string> warnings=new();public static void LogWarning(object value){warnings.Add(value.ToString());}}
}
public class PaperElementData{public string id,type,text,color,action,sprite;public float x,y,w,h,fontSize;public bool wrap;}
public class PaperPageData{public string name;public List<PaperElementData> elements=new();}
public class PaperItemData{public string id,name,description,sprite;public int value;public bool important;}
public class PaperBookData{public string id,title;public float width,height,designWidth,designHeight;public List<PaperElementData> chrome=new();public List<PaperPageData> pages=new();public PaperItemData item;}
public static class PaperStarters{public static List<PaperElementData> DefaultChrome(UnityEngine.Vector2 size,float scale,bool close,bool zoom,bool flip,bool page)=>close?new(){new(){id="close",type="button",action="close",x=size.x-34,y=5,w=28,h=30}}:new();}
public class CustomUIElement{public object button=new();}
public class PaperUI{public string ModId;public PaperBookData Data;public CustomUIElement close=new();public bool closed;public Dictionary<string,Action> actions=new();public CustomUIElement Get(string id)=>close;public void Show(){}public void Close(){closed=true;}public PaperUI OnAction(string id,Action run){actions[id]=run;return this;}}
public static class DarkCuisineUI{public static int fits;public static void FitPaper(PaperUI paper){fits++;}}
public static class DarkCuisineKitchenTone{public static int paints;public static void Paint(object button,bool selected){paints++;}}
public class GameItem{public string identifier;public bool owned=true,pinned;public int destroys;public GameGridInventory parentInventory;public bool MayRemove()=>parentInventory!=null;public void Destroy(){if(destroys>0)throw new Exception("double destroy");destroys++;if(parentInventory!=null)parentInventory.Remove(this);}}
public class GameItemElement:GameItem{public bool IsDestroyed()=>destroys>0;}
public class GameGridInventory{
 public List<GameItem> childItems=new();public int capacity=20;
 public void Put(GameItem item){item.parentInventory?.Remove(item);childItems.Add(item);item.parentInventory=this;}
 public void Remove(GameItem item){childItems.Remove(item);item.parentInventory=null;}
 public SlotMarker TryFindOneValidInventorySlot(GameItem item)=>childItems.Count>=capacity?null:new(){inventory=this};
}
public class SlotMarker{public GameGridInventory inventory;public int numTransfer=1;public static GameItem migrating;public int TryAcceptOnce(int count){inventory.Put(migrating);return 1;}}
public static class GeneralHelper{public static bool IsItemOwned(GameItem item)=>item.owned;}
public static class ItemPinHelper{public static bool IsPinned(GameItem item){SlotMarker.migrating=item;return item.pinned;}}
public class EmporiumEntry{public static EmporiumEntry Instance=new();public GameGridInventory invElement=new(),frontInvinvElement=new();}
public class StoreStation{public static StoreStation Instance=new();public int dayCounter=3;}
public class Blueprint{public string identifier;}
public class Client{public Blueprint blueprint=new(){identifier="dc_neighbour_chef"};public Blueprint GetClientBlueprint()=>blueprint;}
public class PlayerStore{
 public static PlayerStore Instance=new();public Client currentClientInstance=new();public int calls,fail;public List<string> logs=new();
 // HasInstance mirrors the real game's plain field check (instance != null); it does NOT lazily
 // construct. Used by DeliverPending/Deliver to gate on "a shop save exists" before reading mod data.
 public static bool HasInstance=>Instance!=null;
 public bool TryAddDirectSellingItemToTable(GameItem item,bool owned,bool stolen,bool ignore,int heat){
  calls++;if(!owned||stolen||!ignore||heat!=0)throw new Exception("invalid delivery flags");
  if(fail==1)throw new Exception("before placement");var target=EmporiumEntry.Instance.frontInvinvElement;
  if(target.childItems.Count>=target.capacity){item.Destroy();return false;}target.Put(item);if(fail==2)throw new Exception("after placement");return true;
 }
 public void AddNightLog(string text,string color){logs.Add(text);}
}
public static class ModHelper{
 public static Dictionary<string,int> values=new();public static Dictionary<string,PaperBookData> books=new();public static GameItemElement lastSpawn;public static bool spawnFails;
 public static int getModDataIntCalls;public static void ResetProbe(){getModDataIntCalls=0;}
 public static int GetModDataInt(string mod,string key,int fallback){getModDataIntCalls++;return values.TryGetValue(key,out var value)?value:fallback;}
 public static void SetModDataInt(string mod,string key,int value){values[key]=value;}
 public static void RegisterPaperBook(string mod,PaperBookData book){books[book.id]=book;}
 public static void RemovePaperBooks(string mod){books.Clear();}
 public static GameItem SpawnPaperItem(string mod,string id)=>spawnFails?null:lastSpawn=new GameItemElement{identifier=books[id].item.id};
}
public static class ModHook{public static Action OnHandlingNightlyServicesLate,OnWakingUpLate,OnGameLoadedNormal;}
public static class DarkCuisineClassification{public static bool IsDark(string id)=>id=="dark";}
public static class DarkCuisineWatermelon{public const string Unripe="unripe",Ripe="ripe";public static bool IsWatermelon(string id)=>id==Unripe||id==Ripe;}
public static class DarkCuisineHistory{public static void Add(string text){}}
public static class DarkCuisineOriginalEvents{public static void Deliver(){DarkCuisineStoryEvents.Deliver("original_foodbank_thanks","original_event_thanks_pending");}}
class Program{
 static void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);}
 static void Set(string key,int value){ModHelper.values[key]=value;}
 static int Get(string key)=>ModHelper.GetModDataInt("",key,0);
 static void Tick(){typeof(DarkCuisineCounterLetterDriver).GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(new DarkCuisineCounterLetterDriver(),null);}
 static void Fit(PaperUI paper){typeof(DarkCuisineCounterLetterReader).GetMethod("Postfix",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{paper});}
 static void Main(){
  DarkCuisineStoryEvents.Register();DarkCuisineMelonDoorNote.Register();
  DarkCuisineStoryEvents.RegisterNote("original_foodbank_thanks","食物银行的感谢信","店主：\n谢谢。\n——食物银行采购员");
  foreach(var book in ModHelper.books.Values){
   Check(book.chrome.Exists(x=>x.action=="close")&&book.pages[0].elements.Exists(x=>x.action=="dc_close_letter"&&x.text=="收起纸条"&&string.IsNullOrEmpty(x.sprite)),book.id+" has icon close and visible text close");
   Check(book.item.sprite=="items_misc/handnote",book.id+" uses native handnote sprite");
  }
  var thanks=ModHelper.books["food_praise_note"];var close=thanks.pages[0].elements.Find(x=>x.id=="close_letter");var body=thanks.pages[0].elements.Find(x=>x.id=="body");
  Check(body.y+body.h<=close.y&&close.y+close.h<=thanks.height,"letter body and close row do not overlap");
  Fit(new PaperUI{ModId="another.mod",Data=thanks});Check(DarkCuisineUI.fits==0,"foreign mod papers are untouched");
  var reading=new PaperUI{ModId="dark.cuisine.merchant",Data=thanks};Fit(reading);Check(DarkCuisineUI.fits==1&&DarkCuisineKitchenTone.paints==1,"own letter fits viewport and styles readable close button");reading.actions["dc_close_letter"]();Check(reading.closed,"text close action closes the exact opened paper");
  DarkCuisineStoryEvents.RecordSale(PlayerStore.Instance,"dc_food_burger");ModHook.OnHandlingNightlyServicesLate();Tick();
  var front=EmporiumEntry.Instance.frontInvinvElement;var main=EmporiumEntry.Instance.invElement;
  Check(front.childItems.Exists(x=>x.identifier=="dc_paper_food_praise_note")&&main.childItems.Count==0,"chef thanks delivered to native sales counter");
  int count=front.childItems.Count;Tick();Check(front.childItems.Count==count,"retries do not duplicate delivered thanks");
  Set("story_original_event_thanks_pending",1);Tick();Check(front.childItems.Exists(x=>x.identifier=="dc_paper_original_foodbank_thanks")&&Get("story_original_event_thanks_pending")==0,"food bank thanks shares counter delivery");
  front.capacity=front.childItems.Count;DarkCuisineStoryEvents.QueueThreat();Tick();
  Check(Get("story_threat_pending")==1&&ModHelper.lastSpawn.IsDestroyed(),"full counter retains pending and cleans failed spawn once");
  front.capacity=20;Tick();Check(Get("story_threat_pending")==0&&front.childItems.Exists(x=>x.identifier=="dc_paper_food_threat_note"),"free counter space retries pending letter");
  DarkCuisineStoryEvents.QueueInvestigation();PlayerStore.Instance.fail=1;Tick();Check(Get("story_concern_pending")==1&&ModHelper.lastSpawn.destroys==1,"pre-placement exception keeps pending and destroys loose paper");
  PlayerStore.Instance.fail=2;Tick();Check(Get("story_concern_pending")==0&&ModHelper.lastSpawn.parentInventory==front&&ModHelper.lastSpawn.destroys==0,"post-placement exception acknowledges delivered object");PlayerStore.Instance.fail=0;
  int placed=front.childItems.Count;Tick();Check(front.childItems.Count==placed,"post-placement recovery does not duplicate paper");
  DarkCuisineMelonDoorNote.RecordSale(PlayerStore.Instance,DarkCuisineWatermelon.Unripe);DarkCuisineMelonDoorNote.RecordSale(PlayerStore.Instance,DarkCuisineWatermelon.Ripe);
  Check(Get("melon_note_earned")==1&&Get("melon_note_ripe_earned")==1,"both melon outcomes wait for night");ModHook.OnHandlingNightlyServicesLate();
  Check(front.childItems.Exists(x=>x.identifier=="dc_paper_melon_door_note")&&front.childItems.Exists(x=>x.identifier=="dc_paper_melon_ripe_door_note")&&!DarkCuisineMelonDoorNote.HasPending(),"both melon papers delivered independently to counter");
  Check(ModHelper.books["melon_door_note"].pages[0].elements[0].text=="敢卖我生瓜蛋子\n\n——华强","unripe meme text preserved");
  front.capacity=front.childItems.Count;Set("melon_note_door_pending",1);Set("melon_note_ripe_pending",1);ModHook.OnGameLoadedNormal();Check(DarkCuisineMelonDoorNote.PendingCount()==2,"legacy melon pending flags survive full counter on load");
  front.capacity+=1;Tick();Check(DarkCuisineMelonDoorNote.PendingCount()==1,"partial melon delivery preserves other pending paper");front.capacity+=1;Tick();Check(!DarkCuisineMelonDoorNote.HasPending(),"second melon paper retries after space is freed");
  Set("counter_letter_migration_v1",0);var legacy=new GameItemElement{identifier="dc_paper_food_praise_note"};var foreign=new GameItemElement{identifier="other_note"};main.Put(legacy);main.Put(foreign);front.capacity=front.childItems.Count;
  DarkCuisineCounterLetters.MigrateLegacy();Check(legacy.parentInventory==main&&legacy.destroys==0&&Get("counter_letter_migration_v1")==0,"full counter keeps legacy letter intact and migration pending");
  front.capacity+=1;DarkCuisineCounterLetters.MigrateLegacy();Check(legacy.parentInventory==front&&legacy.destroys==0&&foreign.parentInventory==main,"legacy letter moves to counter using same object without moving foreign item");
  main.Put(legacy);DarkCuisineCounterLetters.MigrateLegacy();Check(legacy.parentInventory==main,"one-time migration respects later player storage");
  Set("counter_letter_migration_v1",0);legacy.pinned=true;DarkCuisineCounterLetters.MigrateLegacy();Check(legacy.parentInventory==main,"pinned legacy papers stay protected");
  Set("story_dependency_threat_pending",1);var saved=EmporiumEntry.Instance.frontInvinvElement;EmporiumEntry.Instance.frontInvinvElement=null;DarkCuisineStoryEvents.DeliverPending();Check(Get("story_dependency_threat_pending")==1,"missing counter leaves delivery pending");EmporiumEntry.Instance.frontInvinvElement=saved;
  ModHelper.spawnFails=true;DarkCuisineStoryEvents.DeliverPending();Check(Get("story_dependency_threat_pending")==1,"missing paper registration leaves delivery pending");ModHelper.spawnFails=false;

  // ---- HasInstance readiness: not-ready must NOT read ModDataStore ----
  Set("story_praise_pending",1); // queue a letter that would otherwise deliver
  PlayerStore.Instance=null;      // simulate "no shop save yet" (pre-load / init window)
  ModHelper.ResetProbe();
  DarkCuisineStoryEvents.DeliverPending();
  Check(ModHelper.getModDataIntCalls==0,"not-ready: DeliverPending does not read ModDataStore");
  Check(Get("story_praise_pending")==1,"not-ready: pending letter is preserved, not consumed");
  ModHelper.ResetProbe();
  DarkCuisineOriginalEvents.Deliver();
  Check(ModHelper.getModDataIntCalls==0,"not-ready: OriginalEvents.Deliver does not read ModDataStore");
  ModHelper.ResetProbe();
  DarkCuisineMelonDoorNote.DeliverPending();
  Check(ModHelper.getModDataIntCalls==0,"not-ready: MelonDoorNote.DeliverPending does not read ModDataStore");

  // ---- HasInstance readiness: ready still delivers normally ----
  PlayerStore.Instance=new PlayerStore(); // restore shop-save state
  Set("story_praise_pending",1);
  DarkCuisineStoryEvents.DeliverPending();
  Check(Get("story_praise_pending")==0,"ready: pending praise letter is delivered normally");

  DarkCuisineMelonDoorNote.Unregister();DarkCuisineStoryEvents.Unregister();Check(!DarkCuisineCounterLetters.Deliver("food_praise_note"),"disabled letters stop delivery without consuming saved pending");
 }
}

