using System;using System.Collections.Generic;
public class ModItemDirectory{public void Add(string id,Func<GameItem> f){}public GameItem Empty()=>new GameItemElement();}
public static class ModHelper{public static void SetItemOwnerShip(GameItem i,bool b){i.owned=b;}}
public static class EmporiumEntry{public static Entry Instance=new();public class Entry{public GameGridInventory invElement=new();}}
public static class ItemSpawner{public static List<GameItem> spawned=new();public static GameItem Spawn(string id){var i=new GameItemElement{identifier=id};spawned.Add(i);return i;}}
public static class DarkCuisineHistory{public static bool fail;public static void Add(string s){if(fail)throw new Exception("injected prop log failure");}}
partial class Program{
 static void PropTests(){
  Reset();EmporiumEntry.Instance=new();ItemSpawner.spawned.Clear();GraphUtils.canAccept=false;
  for(int i=0;i<10;i++)Check(!DarkCuisineBetrayalProps.TryDeliver(0),"full inventory keeps prop pending "+i);
  Check(ItemSpawner.spawned.TrueForAll(x=>x.dead)&&EmporiumEntry.Instance.invElement.items.Count==0,"all ten failed prop previews destroyed");
  Reset();EmporiumEntry.Instance=new();ItemSpawner.spawned.Clear();DarkCuisineHistory.fail=true;
  bool delivered=DarkCuisineBetrayalProps.TryDeliver(0);DarkCuisineHistory.fail=false;if(!delivered)DarkCuisineBetrayalProps.TryDeliver(0);
  Check(delivered&&EmporiumEntry.Instance.invElement.items.Count==1&&ItemSpawner.spawned.Count==1,"log failure after committed prop cannot trigger duplicate retry");
  Reset();EmporiumEntry.Instance=new();GraphUtils.throwAfter=true;
  Check(!DarkCuisineBetrayalProps.TryDeliver(0)&&EmporiumEntry.Instance.invElement.items.Count==0,"prop insertion callback failure rolls back inserted item");
  Reset();Check(DarkCuisineBetrayalProps.TryDeliver(0)&&EmporiumEntry.Instance.invElement.items.Count==1,"successful retry delivers one prop");Reset();
 }
}
