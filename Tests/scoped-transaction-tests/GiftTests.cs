using System;using System.Collections.Generic;
public static class DarkCuisineExperiments{public static int Generation;}
public static class DarkCuisineClassification{public static bool IsHappy(string id)=>id=="happy";}
public static partial class DarkCuisineKitchen{
 public static GameGridInventory inventory;
 static GameGridInventory Inventory()=>inventory;
 static List<GameItem> Materials()=>inventory.items.FindAll(i=>i.owned&&!i.pinned&&!i.locked&&i.unitCount>0);
}
partial class Program{
 static void GiftTests(){
  string msg;var inv=new GameGridInventory();DarkCuisineKitchen.inventory=inv;
  var a=Item(inv,"happy",7);Check(DarkCuisineKitchen.TryGiftHappy(out msg)&&a.unitCount==4,"gift removes exactly three from one stack");
  inv=new GameGridInventory();DarkCuisineKitchen.inventory=inv;a=Item(inv,"happy",1);var b=Item(inv,"happy",2);Check(DarkCuisineKitchen.TryGiftHappy(out msg)&&inv.items.Count==0,"gift consumes split stacks and removes empty objects");
  inv=new GameGridInventory();DarkCuisineKitchen.inventory=inv;a=Item(inv,"happy",2);Check(!DarkCuisineKitchen.TryGiftHappy(out msg)&&a.unitCount==2,"insufficient gift leaves stock unchanged");
  var pinned=Item(inv,"happy",5);pinned.pinned=true;var locked=Item(inv,"happy",5);locked.locked=true;var foreign=Item(inv,"happy",5);foreign.owned=false;Check(!DarkCuisineKitchen.TryGiftHappy(out msg)&&pinned.unitCount==5&&locked.unitCount==5&&foreign.unitCount==5,"gift eligibility excludes protected and foreign stock");
  inv=new GameGridInventory();DarkCuisineKitchen.inventory=inv;a=Item(inv,"happy",1);b=Item(inv,"happy",2);b.onValidate=x=>throw new Exception("injected gift callback failure");Check(!DarkCuisineKitchen.TryGiftHappy(out msg)&&a.unitCount==1&&b.unitCount==2,"gift callback exception restores all own debits");
  inv=new GameGridInventory();DarkCuisineKitchen.inventory=inv;a=Item(inv,"happy",1);b=Item(inv,"happy",2);a.onValidate=x=>b.pinned=true;Check(!DarkCuisineKitchen.TryGiftHappy(out msg)&&a.unitCount==1&&b.unitCount==2,"gift rechecks protection after callback");
  inv=new GameGridInventory();DarkCuisineKitchen.inventory=inv;a=Item(inv,"happy",4);a.onValidate=x=>DarkCuisineExperiments.Generation++;Check(!DarkCuisineKitchen.TryGiftHappy(out msg)&&a.unitCount==4,"save change before gift commit restores units");
  inv=new GameGridInventory();DarkCuisineKitchen.inventory=inv;a=Item(inv,"happy",1);b=Item(inv,"happy",2);a.onValidate=x=>{x.unitCount+=5;x.onValidate=null;};b.onValidate=x=>throw new Exception("callback failure");Check(!DarkCuisineKitchen.TryGiftHappy(out msg)&&a.unitCount==6&&b.unitCount==2,"gift rollback preserves unrelated callback additions");
 }
}
