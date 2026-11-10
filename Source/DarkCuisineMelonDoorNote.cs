using System;
using HarmonyLib;
using UnityEngine;

// The buyer leaves a note at the door after a completed unripe-watermelon sale.
public static class DarkCuisineMelonDoorNote {
 const string ModId="dark.cuisine.merchant", NoteId="melon_door_note";
 static bool registered;
 static int Get(string key){return ModHelper.GetModDataInt(ModId,"melon_note_"+key,0);}
 static void Set(string key,int value){ModHelper.SetModDataInt(ModId,"melon_note_"+key,value);}
 public static void Register(){
  if(registered)return;registered=true;
  var book=new PaperBookData();book.id=NoteId;book.title="门口的纸条";book.width=440;book.height=560;book.designWidth=440;book.designHeight=560;
  var page=new PaperPageData();page.name="纸条";
  var text=new PaperElementData();text.id="body";text.type="text";text.x=35;text.y=65;text.w=370;text.h=390;text.text="敢卖我生瓜蛋子\n\n——华强";text.fontSize=24;text.wrap=true;
  page.elements.Add(text);book.pages.Add(page);ModHelper.RegisterPaperBook(ModId,book);
  ModHook.OnHandlingNightlyServicesLate+=OnNight;
 }
 public static void Unregister(){if(!registered)return;registered=false;ModHook.OnHandlingNightlyServicesLate-=OnNight;DarkCuisineMelonDoorVisual.Clear();}
 public static void RecordSale(PlayerStore store,string itemId){
  if(store==null||store.currentClientInstance==null||itemId!=DarkCuisineWatermelon.Unripe)return;Set("earned",1);
 }
 static void OnNight(){try{if(Get("earned")!=1)return;Set("earned",0);Set("door_pending",1);var store=PlayerStore.Instance;if(store!=null)store.AddNightLog("门口多了一张纸条，点击店门查看。","9c3738");}catch(Exception e){Debug.LogWarning("DarkCuisine melon note: "+e.Message);}}
 public static bool HasPending(){return registered&&Get("door_pending")==1;}
 public static bool Open(){
  if(!HasPending())return false;
  try{var entry=PaperBookRegistry.Find(ModId,NoteId);if(entry==null)return false;var paper=PaperBookRegistry.Open(entry);if(paper==null)return false;Set("door_pending",0);DarkCuisineMelonDoorVisual.Hide();return true;}
  catch(Exception e){Debug.LogWarning("DarkCuisine melon door note: "+e.Message);return false;}
 }
}
[HarmonyPatch(typeof(StoreDoor),"GetTooltip")]
public static class DarkCuisineMelonDoorTooltip {static void Postfix(ref string __result){if(DarkCuisineMelonDoorNote.HasPending())__result=(__result??"")+"\n门口有一张纸条（点击查看）";}}
[HarmonyPatch(typeof(StoreDoor),"IsTooltipEnabled")]
public static class DarkCuisineMelonDoorTooltipEnabled {static void Postfix(ref bool __result){if(DarkCuisineMelonDoorNote.HasPending())__result=true;}}
[HarmonyPatch(typeof(StoreDoor),"OnClick")]
public static class DarkCuisineMelonDoorClick {static bool Prefix(){return !DarkCuisineMelonDoorNote.Open();}}
