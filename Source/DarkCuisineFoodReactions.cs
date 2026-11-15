using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

// Add a meal reaction to the native sale conversation without replaying deal actions.
public static class DarkCuisineFoodReactions {
 const string Mod="dark.cuisine.merchant";
 static readonly ConditionalWeakTable<Dialogue,object> lines=new ConditionalWeakTable<Dialogue,object>();
 static readonly object tag=new object();
 public sealed class Trade {public Trade previous;public StoreClient client;public List<string> reactions=new List<string>();public List<int> order=new List<int>();public HashSet<int> kinds=new HashSet<int>();public bool attempted,shown;public int afterDeal;}
 [ThreadStatic] static Trade active;
 public static bool IsReactionLine(Dialogue line){object value;return line!=null&&lines.TryGetValue(line,out value);}
 public static int Kind(string id){if(DarkCuisineWatermelon.IsWatermelon(id))return 0;if(DarkCuisineClassification.IsHappy(id))return 3;if(DarkCuisineClassification.IsDark(id))return 2;return DarkCuisineCustomerFood.IsFinishedFood(id)?1:0;}
 static string Line(int kind,int variant){
  string[] choices=kind==3?new[]{"这口甜味有点特别……明明已经吃够了，怎么还想再买一份？","刚走出去就又惦记上了。你这配方里到底加了什么？","吃的时候挺开心，过后却总想着它。下次……你还卖吧？"}:kind==2?new[]{"这肉的口感不太对。老板，你说的到底是什么肉？","酱味倒挺重，可这配料怎么越吃越可疑？","这做法我还是头一回见。味道先不说，食材来源你得讲清楚。"}:new[]{"热乎，料也实在。下次我还来。","味道不错，这顿饭吃得踏实。","分量挺足，今晚总算吃上一顿像样的饭了。"};
  return choices[variant%choices.Length];
 }
 public static Trade Begin(PlayerStore store){var trade=new Trade{previous=active,client=store!=null&&store.currentClientInstance!=null?store.currentClientInstance.GetClientBlueprint():null};active=trade;return trade;}
 public static void Record(PlayerStore store,string id){
  int kind=Kind(id);if(kind==0||store==null)return;var client=store.currentClientInstance==null?null:store.currentClientInstance.GetClientBlueprint();
  // These visitors already have dedicated dependency-stage responses.
  if(client!=null&&DarkCuisineCustomerFood.IsExclusiveCustomer(client.identifier))return;
  int n=Math.Max(0,ModHelper.GetModDataInt(Mod,"reaction_count_"+kind,0));string line=DarkCuisineExperiments.Reaction(id)??Line(kind,n);ModHelper.SetModDataInt(Mod,"reaction_count_"+kind,n==int.MaxValue?0:n+1);
  if(active!=null&&ReferenceEquals(active.client,client)&&!active.attempted){if(active.kinds.Add(kind)){active.order.Add(kind);active.reactions.Add(line);}return;}
  Report(store,kind,line);
 }
 static void Report(PlayerStore store,int kind,string line){
  int day=StoreStation.Instance==null?-1:StoreStation.Instance.dayCounter;if(day<0||store==null||ModHelper.GetModDataInt(Mod,"reaction_report_"+kind,-1)==day)return;
  ModHelper.SetModDataInt(Mod,"reaction_report_"+kind,day);string message=(kind==3?"快乐料理反馈：":kind==2?"黑暗料理反馈：":"正常料理反馈：")+line;store.AddNightLog(message,"9c3738");DarkCuisineHistory.Add(message);
 }
 public static Trade Wrap(ref Dialogue dialogue){
  var trade=active;if(dialogue==null||trade==null||trade.client==null||trade.attempted||trade.reactions.Count==0)return null;
  if(!ReferenceEquals(dialogue,trade.client.acceptDealDialogue)&&trade.afterDeal==0)return null;
  var store=PlayerStore.Instance;if(store==null||store.currentClientInstance==null||!ReferenceEquals(store.currentClientInstance.GetClientBlueprint(),trade.client))return null;
  Dialogue head=null,last=null;foreach(string text in trade.reactions){var line=new Dialogue().SetText("CLIENT",text);lines.Add(line,tag);if(head==null)head=line;else last.nextDialogue=line;last=line;}
  last.nextDialogue=dialogue;dialogue=head;trade.attempted=true;return trade;
 }
 public static Trade EnterAfterDeal(StoreClient client,Dialogue dialogue){if(active==null||dialogue!=null||!ReferenceEquals(active.client,client))return null;active.afterDeal++;return active;}
 public static void LeaveAfterDeal(Trade trade){if(trade!=null)trade.afterDeal=Math.Max(0,trade.afterDeal-1);}
 public static void End(Trade trade){
  if(trade==null)return;try{if(!trade.shown&&trade.reactions.Count>0)for(int i=0;i<trade.reactions.Count;i++)Report(PlayerStore.Instance,trade.order[i],trade.reactions[i]);}
  catch(Exception e){Debug.LogWarning("[DarkCuisine] Meal reaction report: "+e.Message);}
  finally{if(ReferenceEquals(active,trade))active=trade.previous;}
 }
}
[HarmonyPatch(typeof(PlayerStore),"SellItemFromTable")]
public static class DarkCuisineReactionTradePatch {
 static void Prefix(PlayerStore __instance,out DarkCuisineFoodReactions.Trade __state){__state=DarkCuisineFoodReactions.Begin(__instance);}
 static Exception Finalizer(DarkCuisineFoodReactions.Trade __state,Exception __exception){DarkCuisineFoodReactions.End(__state);return __exception;}
}
[HarmonyPatch(typeof(StoreClient),"OnDealAccepted")]
public static class DarkCuisineReactionAfterDealPatch {
 static void Prefix(StoreClient __instance,Dialogue __0,out DarkCuisineFoodReactions.Trade __state){__state=DarkCuisineFoodReactions.EnterAfterDeal(__instance,__0);}
 static Exception Finalizer(DarkCuisineFoodReactions.Trade __state,Exception __exception){DarkCuisineFoodReactions.LeaveAfterDeal(__state);return __exception;}
}
[HarmonyPatch(typeof(DialogUIManager),"StartDialogue")]
public static class DarkCuisineReactionStartPatch {
 static void Prefix(ref Dialogue __0,out DarkCuisineFoodReactions.Trade __state){__state=null;try{__state=DarkCuisineFoodReactions.Wrap(ref __0);}catch(Exception e){Debug.LogWarning("[DarkCuisine] Meal reaction: "+e.Message);}}
 static void Postfix(DarkCuisineFoodReactions.Trade __state,bool __result){if(__state!=null)__state.shown=__result;}
}
