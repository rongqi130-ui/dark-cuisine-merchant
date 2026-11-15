using System;
using UnityEngine;

// Persist one undelivered paper per melon outcome; successful delivery lives on the native counter.
public static class DarkCuisineMelonDoorNote {
 const string ModId="dark.cuisine.merchant", NoteId="melon_door_note",RipeNoteId="melon_ripe_door_note";
 static bool registered;
 static int Get(string key){return ModHelper.GetModDataInt(ModId,"melon_note_"+key,0);}
 static void Set(string key,int value){ModHelper.SetModDataInt(ModId,"melon_note_"+key,value);}
 static void Book(string id,string title,string message){
  DarkCuisineCounterLetters.Register(id,title,message);
 }
 public static void Register(){
  if(registered)return;registered=true;
  Book(NoteId,"售货窗口的质问纸条","敢卖我生瓜蛋子\n\n——华强");
  Book(RipeNoteId,"售货窗口的回信","这瓜确实保熟。\n下回还找你。\n\n——华强");
  ModHook.OnHandlingNightlyServicesLate+=OnNight;ModHook.OnGameLoadedNormal+=OnLoad;
 }
 public static void Unregister(){if(!registered)return;registered=false;ModHook.OnHandlingNightlyServicesLate-=OnNight;ModHook.OnGameLoadedNormal-=OnLoad;}
 static void OnLoad(){DeliverPending();}
 public static void RecordSale(PlayerStore store,string itemId){
  if(!registered||store==null||store.currentClientInstance==null)return;
  if(itemId==DarkCuisineWatermelon.Unripe)Set("earned",1);else if(itemId==DarkCuisineWatermelon.Ripe)Set("ripe_earned",1);
 }
 static void OnNight(){try{
  bool delivered=false;
  if(Get("earned")==1){Set("door_pending",1);Set("earned",0);delivered=true;}
  if(Get("ripe_earned")==1){Set("ripe_pending",1);Set("ripe_earned",0);delivered=true;}
  if(!delivered)return;
  DeliverPending();var store=PlayerStore.Instance;if(store!=null)store.AddNightLog("买瓜顾客留下纸条，放在售货窗口处；若台面已满，腾出位置后自动补放。","9c3738");
 }catch(Exception e){Debug.LogWarning("DarkCuisine melon note: "+e.Message);}}
 public static int PendingCount(){return registered? (Get("door_pending")==1?1:0)+(Get("ripe_pending")==1?1:0):0;}
 public static bool HasPending(){return registered&&(Get("door_pending")==1||Get("ripe_pending")==1);}
 public static void DeliverPending(){
  if(!registered)return;
  if(Get("door_pending")==1&&DarkCuisineCounterLetters.Deliver(NoteId))Set("door_pending",0);
  if(Get("ripe_pending")==1&&DarkCuisineCounterLetters.Deliver(RipeNoteId))Set("ripe_pending",0);
 }
}
