using System;
using System.Runtime.CompilerServices;
using System.Collections;
using HarmonyLib;
using UnityEngine;

public static class DarkCuisineWatermelon {
 public const string Unripe="dc_food_watermelon_unripe", Ripe="dc_food_watermelon_ripe";
 static readonly ConditionalWeakTable<Dialogue,object> reactionLines=new ConditionalWeakTable<Dialogue,object>();
 static readonly object lineTag=new object();
 public static bool IsReactionLine(Dialogue line){object tag;return line!=null&&reactionLines.TryGetValue(line,out tag);}
 static Dialogue ReactionChain(StoreClient client,string id,Dialogue original){
  string[] lines=id==Unripe?new[]{"这瓜保熟吗？","我要是买回去不熟怎么办？","……你这瓜是生的！"}:new[]{"这瓜保熟吗？","……嗯，切开是个熟瓜。","这回挑得不错。"};
  Dialogue head=null,last=null;
  foreach(string line in lines){var d=new Dialogue().SetText("CLIENT",line);reactionLines.Add(d,lineTag);if(head==null)head=d;else last.SetNextDialogue(d);last=d;}
  // Native acceptance callbacks may read client.acceptDealDialogue dynamically.
  // Restore its original identity before the original line starts executing.
  var start=original.startAction;
  Action restore=null;restore=()=>{client.acceptDealDialogue=original;original.startAction=start+(original.startAction-restore);if(start!=null)start();};original.startAction=restore;
  last.SetNextDialogue(original);return head;
 }
 public static bool IsWatermelon(string id){return id==Unripe||id==Ripe;}
 public static GameItem Create(ModItemDirectory dir,bool ripe){
  var item=dir.Empty().SetName(ripe?"熟西瓜":"生西瓜").SetSpriteAndShape("Items/items_food","small_raw_meat");
  item.useSpriteFromMod=true;item.SetSprite("dark.cuisine.merchant",ripe?"dc_watermelon_ripe":"dc_watermelon_unripe");
  item.unitValue=ripe?20:12;item.shortDescription=ripe?"水果｜熟透的西瓜，切开后瓜瓤鲜红。":"水果｜还没熟透的西瓜，切开后瓜瓤发白。";
  item.SetGameItemType("FOOD");FoodItemHelper.InitFoodItem(item,ripe?200:120,false,false);return item;
 }
 public static string Reaction(string id){return id==Unripe?"这瓜保熟吗？\n我要是买回去不熟怎么办？\n……你这瓜是生的！":id==Ripe?"这瓜保熟吗？……嗯，切开是个熟瓜。这回挑得不错。":null;}
 public static void OnBulkPurchased(PlayerStore store,string id){string line=Reaction(id);if(store!=null&&line!=null)store.AddNightLog("顾客买瓜："+line,"9c3738");}
 public static void OnPurchased(StoreClient client,GameItem item){
  if(client==null||item==null)return;string line=Reaction(item.identifier);if(line==null)return;
  // Play our paced lines first, retaining the original dialogue graph and actions intact.
  if(!client.acceptDealDialoguePlayed&&client.acceptDealDialogue!=null){
   if(!IsReactionLine(client.acceptDealDialogue))client.acceptDealDialogue=ReactionChain(client,item.identifier,client.acceptDealDialogue);
  }else{
   var store=PlayerStore.Instance;if(store!=null)store.AddNightLog("顾客买瓜："+line,"9c3738");
  }
 }
}

[HarmonyPatch(typeof(StoreClient),"OnItemBought")]
public static class DarkCuisineWatermelonSalePatch {
 static void Postfix(StoreClient __instance,GameItem __0,bool __runOriginal){if(__runOriginal)try{DarkCuisineWatermelon.OnPurchased(__instance,__0);}catch(Exception e){Debug.LogWarning("DarkCuisine watermelon dialogue: "+e.Message);}}
}

// A weak per-manager ticket prevents old timers advancing a different conversation.
public static class DarkCuisineMelonReading {
 sealed class Ticket {public Dialogue line;}
 static readonly ConditionalWeakTable<DialogUIManager,Ticket> tickets=new ConditionalWeakTable<DialogUIManager,Ticket>();
 public static float ReadDelay(Dialogue line){return Math.Max(3.5f,Math.Min(6f,1.8f+(line==null||line.plainText==null?0:line.plainText.Length)*.12f));}
 public static void Cancel(DialogUIManager ui){if(ui!=null)tickets.Remove(ui);}
 public static void Schedule(DialogUIManager ui,Dialogue line){Cancel(ui);var ticket=new Ticket{line=line};tickets.Add(ui,ticket);ui.StartCoroutine(Wait(ui,ticket));}
 static IEnumerator Wait(DialogUIManager ui,Ticket ticket){
  yield return new WaitForSecondsRealtime(ReadDelay(ticket.line));
  Ticket current;if(ui==null||!tickets.TryGetValue(ui,out current)||!ReferenceEquals(current,ticket))yield break;
  tickets.Remove(ui);if(ReferenceEquals(ui.GetCurrentDialog(),ticket.line))ui.ContinueConversation();
 }
}

// Only our meal and melon lines get a reading pause. Native clicking remains available.
[HarmonyPatch(typeof(DialogUIManager),"OnCurrentTextDisplayed")]
public static class DarkCuisineMelonReadingPatch {
 static void Postfix(DialogUIManager __instance,Dialogue ___currentDialog,bool __runOriginal,ref bool ___isSkipCurrentDialog,ref bool ___isWaitingForManualAdvance,ref bool ___isAutoAdvancePending,ref bool ___isEndPending,ref int ___advanceSerial){
  if(!__runOriginal)return;
  if(!DarkCuisineWatermelon.IsReactionLine(___currentDialog)&&!DarkCuisineFoodReactions.IsReactionLine(___currentDialog)){DarkCuisineMelonReading.Cancel(__instance);return;}
  // Invalidate the native short timer, retaining its clickable pending-advance state.
  unchecked{___advanceSerial++;}___isSkipCurrentDialog=false;___isWaitingForManualAdvance=false;___isAutoAdvancePending=true;___isEndPending=false;
  try{DarkCuisineMelonReading.Schedule(__instance,___currentDialog);}catch(Exception e){Debug.LogWarning("[DarkCuisine] Melon reading pause: "+e.Message);}
 }
}
