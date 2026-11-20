using System;using System.Collections.Generic;using System.Runtime.CompilerServices;using HarmonyLib;
namespace UnityEngine{public static class Debug{public static void LogWarning(object x){Console.WriteLine(x);}}}
public class GameInventory{public bool Expel(GameItem i){items.Remove(i);i.parentInventory=null;return true;}public SlotMarker TryInventorySlot(GameItem i,GridShape shape,object other)=>new(){item=i,inventory=this};public List<GameItem> items=new();public void Put(GameItem x){x.parentInventory=this;items.Add(x);}}
public class GridShape{public GridShape Clone()=>new();}public class GameGridInventory:GameInventory{}
public class GameItem{
 public long unitValue;public string shortDescription;public bool useSpriteFromMod;public GameItem SetName(string s)=>this;public GameItem SetSpriteAndShape(string a,string b)=>this;public void SetSprite(string a,string b){}
 public GridShape modifiedShape=new();int count=1;public string identifier;public GameInventory parentInventory;public bool dead;public Action<GameItem> onValidate;
 public int unitCount{[MethodImpl(MethodImplOptions.NoInlining)]get=>count;[MethodImpl(MethodImplOptions.NoInlining)]set{count=value;}}
 public bool pinned,locked,owned=true; public int MaxNumRemove()=>locked?0:unitCount;
 [MethodImpl(MethodImplOptions.NoInlining)]public GameItem SetAmount(int n){unitCount=n;onValidate?.Invoke(this);return this;}
 public void Destroy(){parentInventory?.items.Remove(this);parentInventory=null;dead=true;}
}
public class GameItemElement:GameItem{public bool IsDestroyed()=>dead;}
public class SlotMarker{public GameItem item;public GameInventory inventory;public int TryAcceptOnce(int amount){inventory.Put(item);return amount;}
 [MethodImpl(MethodImplOptions.NoInlining)]public static void StackItemUnchecked(GameItem source,GameItem target,int amount){target.unitCount+=amount;source.unitCount-=amount;target.onValidate?.Invoke(target);source.onValidate?.Invoke(source);}
}
public static class GraphUtils{
 public static Action<GameGridInventory,GameItem> before;public static GameItem mergeTarget;public static bool fail,throwAfter;
 public static bool canAccept=true;public static bool CanAccept(GameGridInventory inv,GameItem p)=>canAccept;
 public static int TryAcceptAll(GameGridInventory inv,GameItem p,int n){before?.Invoke(inv,p);if(fail)return 1;if(mergeTarget!=null)SlotMarker.StackItemUnchecked(p,mergeTarget,p.unitCount);else inv.Put(p);if(throwAfter)throw new Exception("injected placement failure");return 0;}
}
partial class Program{
 static void Check(bool c,string s){if(!c)throw new Exception(s);Console.WriteLine("PASS "+s);}
 static GameItemElement Item(GameGridInventory inv,string id,int n=1){var x=new GameItemElement{identifier=id,unitCount=n};inv.Put(x);return x;}
 static void Reset(){GraphUtils.canAccept=true;GraphUtils.before=null;GraphUtils.mergeTarget=null;GraphUtils.fail=false;GraphUtils.throwAfter=false;}
 static void Main(){new Harmony("dark.cuisine.audit.tests").PatchAll(typeof(DarkCuisineTransaction).Assembly);
 PropTests();
 GiftTests();
 Reset();var inv=new GameGridInventory();var p=new GameItemElement();var tx=new DarkCuisineTransaction();tx.Own(p);GameItem gift=null;GraphUtils.before=(i,x)=>gift=Item(i,"gift");GraphUtils.fail=true;Check(!tx.Insert(inv,p)&&tx.Rollback()&&inv.items.Contains(gift),"placement failure keeps callback gift");
 Reset();inv=new();var target=Item(inv,"rice",4);tx=new();p=new();tx.Own(p);GraphUtils.mergeTarget=target;target.onValidate=x=>{x.unitCount+=5;Item(inv,"gift");};GraphUtils.throwAfter=true;try{tx.Insert(inv,p);}catch{}target.onValidate=null;Check(tx.Rollback()&&target.unitCount==9&&inv.items.Exists(x=>x.identifier=="gift"),"stack rollback subtracts own unit and preserves callback additions");
 Reset();inv=new();var a=Item(inv,"a",3);var b=Item(inv,"b",3);tx=new();p=new();tx.Own(p);Check(tx.Insert(inv,p),"output placed");a.onValidate=x=>{x.unitCount+=5;Item(inv,"gift");};b.onValidate=x=>throw new Exception("ingredient validation failure");try{tx.Consume(a,1);tx.Consume(b,1);}catch{}a.onValidate=b.onValidate=null;Check(tx.Rollback()&&a.unitCount==8&&b.unitCount==3&&!inv.items.Contains(p)&&inv.items.Exists(x=>x.identifier=="gift"),"ingredient rollback adds own debits without erasing callback changes");
 Reset();inv=new();tx=new();p=new();tx.Own(p);Check(tx.Insert(inv,p),"new output placed");p.unitCount+=2;Check(tx.Rollback()&&p.unitCount==2&&inv.items.Contains(p),"new output merged with external units keeps external units");
 Reset();inv=new();tx=new();var first=new GameItemElement();tx.Own(first);tx.Insert(inv,first);var second=new GameItemElement();tx.Own(second);GraphUtils.mergeTarget=first;tx.Insert(inv,second);Check(tx.Rollback()&&inv.items.Count==0,"batch outputs forming new stack fully undo");
 Reset();inv=new();a=Item(inv,"a",2);tx=new();tx.Consume(a,1);tx.Commit();Check(a.unitCount==1&&!tx.Rollback(),"committed operation cannot be rolled back");
 Reset();inv=new();target=Item(inv,"target",2);p=new();tx=new();tx.Own(p);GraphUtils.mergeTarget=target;target.onValidate=x=>{x.parentInventory.items.Remove(x);x.parentInventory=null;};try{tx.Insert(inv,p);}catch{}Check(!tx.Rollback(),"moved target reports conflict instead of touching unrelated inventories");
 }
}

