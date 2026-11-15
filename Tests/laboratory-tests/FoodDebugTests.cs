using E=DarkCuisineExperiments;using System;using System.Linq;using System.Collections.Generic;
partial class Program {
 static void FoodGrants(){
  Reset();var foods=DarkCuisineFoodDebug.Catalog();Check(foods.Count==44&&foods.Select(x=>x.id).Distinct().Count()==44,"44 unique finished dishes including all ten experiments and failed sample");
  foreach(var f in foods){Reset();var protectedItem=Stock("rat");protectedItem.pinned=true;var before=new Dictionary<string,string>(ModHelper.db);string msg;Check(DarkCuisineFoodDebug.Grant(f.id,1,out msg)&&Count(f.id)==1,"direct food grant without ingredients "+f.id);Check(protectedItem.unitCount==1&&!protectedItem.dead&&ModHelper.db.Count==before.Count&&before.All(k=>ModHelper.db[k.Key]==k.Value),"grant preserves inventory and research/sale metadata "+f.id);}
  var dish=foods.First(x=>x.experimental&&x.kind=="快乐");foreach(int qty in new[]{5,10}){Reset();string msg;Check(DarkCuisineFoodDebug.Grant(dish.id,qty,out msg)&&Count(dish.id)==qty,"direct batch quantity "+qty);Check(!E.Unlocked(dish.id),"batch grant does not unlock hidden recipe "+qty);}
  Reset();string message;Check(!DarkCuisineFoodDebug.Grant("other_mod_unknown_food",1,out message)&&EmporiumEntry.Instance.invElement.childItems.Count==0,"only allowlisted dishes can be granted");foreach(int n in new[]{0,2,999})Check(!DarkCuisineFoodDebug.Grant(dish.id,n,out message),"reject unsupported grant quantity "+n);
  Reset();EmporiumEntry.Instance=null;Check(!DarkCuisineFoodDebug.Grant(dish.id,1,out message),"missing shop inventory fails without spawning");
  Reset();EmporiumEntry.Instance.invElement.capacity=2;var original=Stock("rat");GraphUtils.failAt=2;Check(!DarkCuisineFoodDebug.Grant(dish.id,5,out message)&&Count(dish.id)==0&&original.unitCount==1&&!original.dead,"second output failure removes whole debug batch without touching existing food");
  Reset();EmporiumEntry.Instance.invElement.capacity=0;Check(!DarkCuisineFoodDebug.Grant(dish.id,1,out message)&&Count(dish.id)==0,"full inventory cannot leave orphan grant");
  Reset();ItemSpawner.missing=dish.id;Check(!DarkCuisineFoodDebug.Grant(dish.id,1,out message)&&Count(dish.id)==0,"missing registered output cancels grant");
  Reset();bool nested=true;GraphUtils.callback=()=>{GraphUtils.callback=null;string msg;nested=DarkCuisineFoodDebug.Grant(dish.id,1,out msg);};Check(DarkCuisineFoodDebug.Grant(dish.id,1,out message)&&!nested&&Count(dish.id)==1,"reentrant grant blocked");
  Reset();UnityEngine.GUILayout.toolbar=2;UnityEngine.GUILayout.press="领取「"+dish.name+"」×10  [快乐 · 实验]";string shown=null;DarkCuisineFoodDebug.Draw(s=>shown=s);Check(Count(dish.id)==10&&shown.Contains("×10"),"actual F9 drawer grants selected ten-portion button");
 }
}

