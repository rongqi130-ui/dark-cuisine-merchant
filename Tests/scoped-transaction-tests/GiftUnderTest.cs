using System;using System.Collections.Generic;using UnityEngine;
// Generated verbatim from production by Tools/verify-repairs.py.
public static partial class DarkCuisineKitchen {
 public static bool TryGiftHappy(out string message){
  message="快乐料理不足 3 份，收藏或锁定物品不会使用。";
  var plan=new Dictionary<GameItem,int>();int remaining=3;
  foreach(var item in Materials()){if(!DarkCuisineClassification.IsHappy(item.identifier))continue;int n=Math.Min(remaining,Math.Min(item.unitCount,item.MaxNumRemove()));if(n>0){plan[item]=n;remaining-=n;}if(remaining==0)break;}
  if(remaining>0)return false;
  var inv=Inventory();int generation=DarkCuisineExperiments.Generation;var tx=new DarkCuisineTransaction();try{foreach(var pair in plan){if(generation!=DarkCuisineExperiments.Generation||!ReferenceEquals(inv,Inventory())||!new HashSet<GameItem>(Materials()).Contains(pair.Key))throw new InvalidOperationException("gift protection or save changed");tx.Consume(pair.Key,pair.Value);}if(generation!=DarkCuisineExperiments.Generation||!ReferenceEquals(inv,Inventory()))throw new InvalidOperationException("save changed during gift");tx.Commit();}
  catch(Exception e){bool restored=tx.Rollback();Debug.LogWarning("[DarkCuisine] Gift transaction: "+e);message=restored?"赠送未完成，材料已恢复。":"赠送回退冲突，请检查库存及日志。";return false;}
  foreach(var pair in plan)if(pair.Key.unitCount<=0)try{pair.Key.Destroy();}catch(Exception e){Debug.LogWarning(e.Message);}message="已赠送快乐料理 3 份。";return true;
 }
}
