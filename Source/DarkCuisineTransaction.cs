using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

// Observe only writes owned by this operation. Never restore an inventory/cash snapshot.
public sealed class DarkCuisineTransaction {
 sealed class Released {public GameItem item;public GameInventory parent;public GridShape shape;}
 readonly List<Released> released=new List<Released>();
 bool IsReleased(GameItem item){foreach(var r in released)if(ReferenceEquals(r.item,item))return true;return false;}
 sealed class Output {public GameItem item;public int units,stacked;public GameInventory parent;}
 sealed class Delta {public GameItem item;public GameInventory parent;public int before,change;}
 public sealed class Write {
  internal DarkCuisineTransaction owner;internal Write previous;
  internal GameItem item,source;internal int before,after;internal bool observed;
 }
 [ThreadStatic] static DarkCuisineTransaction inserting;
 [ThreadStatic] static Write writing;
 readonly List<Output> outputs=new List<Output>();
 readonly List<Delta> changes=new List<Delta>();
 bool uncertain,finished;
 public void Own(GameItem item){if(item==null||item.unitCount<1)throw new InvalidOperationException("Invalid transaction output");outputs.Add(new Output{item=item,units=item.unitCount});}
 bool Owns(GameItem item){foreach(var o in outputs)if(ReferenceEquals(o.item,item))return true;return false;}
 public bool Insert(GameGridInventory inv,GameItem item){
  var previous=inserting;inserting=this;
  try{return GraphUtils.CanAccept(inv,item)&&GraphUtils.TryAcceptAll(inv,item,-1)==0;}
  finally{inserting=previous;foreach(var o in outputs)if(ReferenceEquals(o.item,item)){
   o.parent=item.parentInventory;
   if(o.parent==null&&(Dead(item)||item.unitCount<o.units)&&o.stacked<(Dead(item)?o.units:o.units-item.unitCount))uncertain=true;
  }}
 }
 // Retain the original object and its original grid transform until commit.
 public void ReleaseForCraft(GameItem item,int amount){
  if(item==null||amount!=item.unitCount)return;
  if(item.parentInventory==null||item.modifiedShape==null||item.MaxNumRemove()<amount)throw new InvalidOperationException("Ingredient cannot be reserved");
  if(IsReleased(item))throw new InvalidOperationException("Ingredient already reserved");
  var record=new Released{item=item,parent=item.parentInventory,shape=item.modifiedShape.Clone()};released.Add(record);
  if(!record.parent.Expel(item)||item.parentInventory!=null)throw new InvalidOperationException("Ingredient reservation failed");
 }
 public void Consume(GameItem item,int amount){
  if(item==null||(item.parentInventory==null&&!IsReleased(item))||amount<1||item.unitCount<amount||item.MaxNumRemove()<amount)throw new InvalidOperationException("Ingredient changed during crafting");
  var scope=Begin(this,item,item.unitCount-amount);
  try{item.SetAmount(scope.after);if(!scope.observed){uncertain=true;throw new InvalidOperationException("Ingredient write was replaced by another patch");}}
  finally{if(!scope.observed&&item.unitCount!=scope.before)uncertain=true;End(scope);}
 }
 static Write Begin(DarkCuisineTransaction owner,GameItem item,int after){var s=new Write{owner=owner,item=item,before=item.unitCount,after=after,previous=writing};writing=s;return s;}
 static void End(Write scope){if(scope!=null&&ReferenceEquals(writing,scope))writing=scope.previous;}
 // Called around the engine's actual stack destination, rather than guessing it from inventory differences.
 public static Write BeginStack(GameItem source,GameItem target,int amount){
  var tx=inserting;if(tx==null||!tx.Owns(source)||target==null)return null;
  int n=amount<0?source.unitCount:amount;
  if(n<1||target.unitCount>int.MaxValue-n){tx.uncertain=true;return null;}
  var scope=Begin(tx,target,target.unitCount+n);scope.source=source;return scope;
 }
 public static void EndStack(Write scope){if(scope!=null&&!scope.observed)scope.owner.uncertain=true;End(scope);}
 public static void QuantityWritten(GameItem item,int value,bool ranOriginal){
  var s=writing;if(s==null||s.observed||!ReferenceEquals(item,s.item)||value!=s.after)return;
  if(!ranOriginal||item.unitCount!=value){s.owner.uncertain=true;return;}
  s.observed=true;s.owner.changes.Add(new Delta{item=item,parent=item.parentInventory,before=s.before,change=s.after-s.before});
  if(s.source!=null)foreach(var output in s.owner.outputs)if(ReferenceEquals(output.item,s.source))output.stacked+=s.after-s.before;
 }
 static bool Dead(GameItem item){var e=item as GameItemElement;return e!=null&&e.IsDestroyed();}
 public void Commit(){finished=true;}
 public bool Rollback(){
  if(finished)return false;finished=true;bool ok=!uncertain;
  for(int i=changes.Count-1;i>=0;i--){var d=changes[i];
   try{if(Dead(d.item)||d.item.parentInventory!=d.parent||d.change>0&&d.item.unitCount<d.before+d.change){ok=false;continue;}
    long next=(long)d.item.unitCount-d.change;if(next<0||next>int.MaxValue){ok=false;continue;}d.item.SetAmount((int)next);
   }catch(Exception e){ok=false;Debug.LogWarning("[DarkCuisine] Scoped rollback quantity: "+e.Message);}
  }
  foreach(var output in outputs){var item=output.item;
   try{if(Dead(item))continue;
    if(item.parentInventory==null){if(item.unitCount<=output.units)item.Destroy();else ok=false;continue;}
    // A source consumed by a stack operation is not an inserted standalone item.
    if(item.parentInventory!=output.parent){ok=false;continue;}
    int ownUnits=output.units-output.stacked;if(ownUnits<=0)continue;
    if(item.unitCount<ownUnits){ok=false;continue;}
    item.SetAmount(item.unitCount-ownUnits);if(item.unitCount==0)item.Destroy();
   }catch(Exception e){ok=false;Debug.LogWarning("[DarkCuisine] Scoped rollback output: "+e.Message);}
  }
  foreach(var r in released){try{
   if(Dead(r.item)){ok=false;continue;}if(r.item.parentInventory==r.parent)continue;
   if(r.item.parentInventory!=null||r.item.unitCount<=0){ok=false;continue;}
   var slot=r.parent.TryInventorySlot(r.item,r.shape,null);
   if(slot==null||slot.TryAcceptOnce(r.item.unitCount)<=0||r.item.parentInventory!=r.parent){ok=false;Debug.LogWarning("[DarkCuisine] Reserved ingredient position unavailable: "+r.item.identifier);}
  }catch(Exception e){ok=false;Debug.LogWarning("[DarkCuisine] Reserved ingredient restore: "+e);}}
  return ok;
 }
}

[HarmonyPatch(typeof(SlotMarker),"StackItemUnchecked")]
public static class DarkCuisineStackJournalPatch {
 static void Prefix(GameItem __0,GameItem __1,int __2,out DarkCuisineTransaction.Write __state){__state=DarkCuisineTransaction.BeginStack(__0,__1,__2);}
 static Exception Finalizer(DarkCuisineTransaction.Write __state,Exception __exception){DarkCuisineTransaction.EndStack(__state);return __exception;}
}
[HarmonyPatch(typeof(GameItem),"set_unitCount")]
public static class DarkCuisineQuantityJournalPatch {
 static void Postfix(GameItem __instance,int __0,bool __runOriginal){DarkCuisineTransaction.QuantityWritten(__instance,__0,__runOriginal);}
}
