using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

// Use the same front-counter inventory as vanilla customer feedback letters.
public static class DarkCuisineCounterLetters {
 const string ModId="dark.cuisine.merchant";
 static readonly HashSet<string> books=new HashSet<string>();
 static readonly HashSet<string> items=new HashSet<string>();
 public static void Register(string id,string title,string message){
  var book=new PaperBookData();book.id=id;book.title=title;book.width=440;book.height=560;book.designWidth=440;book.designHeight=560;
  book.chrome=PaperStarters.DefaultChrome(new Vector2(440,560),1,true,false,false,false);
  var page=new PaperPageData();page.name="纸条";
  page.elements.Add(new PaperElementData{id="body",type="text",x=35,y=50,w=370,h=430,text=message,fontSize=22,color="#302E33",wrap=true});
  // A custom action keeps this a text button: native chrome actions render icons only.
  page.elements.Add(new PaperElementData{id="close_letter",type="button",x=120,y=500,w=200,h=40,text="收起纸条",fontSize=22,action="dc_close_letter"});
  book.pages.Add(page);
  book.item=new PaperItemData{id="dc_paper_"+id,name=title,description="留在售货窗口的来信。点击阅读，可收起。",sprite="items_misc/handnote",value=0,important=false};
  ModHelper.RegisterPaperBook(ModId,book);books.Add(id);items.Add(book.item.id);
 }
 public static bool Owns(PaperUI paper){return paper!=null&&paper.ModId==ModId&&paper.Data!=null&&books.Contains(paper.Data.id);}
 static void DestroyLoose(GameItem item){if(item==null||item.parentInventory!=null)return;var element=item as GameItemElement;if(element==null||!element.IsDestroyed())item.Destroy();}
 public static bool Deliver(string id){
  var entry=EmporiumEntry.Instance;var store=PlayerStore.Instance;
  if(!books.Contains(id)||entry==null||entry.frontInvinvElement==null||store==null)return false;
  GameItem item=null;
  try{item=ModHelper.SpawnPaperItem(ModId,id);if(item==null)return false;
   // This bool-returning native path reports a full counter; don't clear pending on failure.
   return store.TryAddDirectSellingItemToTable(item,true,false,true,0);
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Counter letter delivery: "+e);return item!=null&&item.parentInventory==entry.frontInvinvElement;}
  finally{DestroyLoose(item);}
 }
 public static void MigrateLegacy(){
  var entry=EmporiumEntry.Instance;
  if(entry==null||entry.invElement==null||entry.invElement.childItems==null||entry.frontInvinvElement==null||ModHelper.GetModDataInt(ModId,"counter_letter_migration_v1",0)!=0)return;
  bool remaining=false;
  foreach(var item in new List<GameItem>(entry.invElement.childItems)){
   if(item==null||!items.Contains(item.identifier)||!GeneralHelper.IsItemOwned(item)||ItemPinHelper.IsPinned(item)||!item.MayRemove())continue;
   var slot=entry.frontInvinvElement.TryFindOneValidInventorySlot(item);
   if(slot==null||slot.inventory!=entry.frontInvinvElement||slot.numTransfer<1||slot.TryAcceptOnce(1)<1)remaining=true;
  }
  if(!remaining)ModHelper.SetModDataInt(ModId,"counter_letter_migration_v1",1);
 }
 public static void Clear(){books.Clear();items.Clear();}
}

// Scope paper fitting and close-button styling to this mod's registered letters.
[HarmonyPatch(typeof(PaperUI),"Show")]
public static class DarkCuisineCounterLetterReader {
 static void Postfix(PaperUI __instance){
  if(!DarkCuisineCounterLetters.Owns(__instance))return;
  var opened=__instance;opened.OnAction("dc_close_letter",()=>opened.Close());
  DarkCuisineUI.FitPaper(__instance);
  var close=__instance.Get("close_letter");if(close!=null)DarkCuisineKitchenTone.Paint(close.button,false);
 }
}

public class DarkCuisineCounterLetterDriver:MonoBehaviour {
 float nextCheck;
 void LateUpdate(){if(Time.unscaledTime<nextCheck)return;nextCheck=Time.unscaledTime+1f;
  try{DarkCuisineCounterLetters.MigrateLegacy();DarkCuisineStoryEvents.DeliverPending();DarkCuisineOriginalEvents.Deliver();DarkCuisineMelonDoorNote.DeliverPending();}
  catch(Exception e){Debug.LogWarning("[DarkCuisine] Counter letter retry: "+e.Message);}
 }
}
