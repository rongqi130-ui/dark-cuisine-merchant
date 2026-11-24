using System;
using System.Collections.Generic;
using UnityEngine;

// Both normal production and experiments use this exact inventory transaction.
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
 public static int MaterialCount(string key){return Count(key);}
 static Dictionary<GameItem,int> PlanMaterials(string[] needs,int count){
  if(needs==null||count<1||count>999||Inventory()==null)return null;var candidates=Materials();var used=new Dictionary<GameItem,int>();
  for(int i=0;i<count;i++)foreach(var need in needs){bool found=false;foreach(var item in candidates){if(!DarkCuisineRecipes.Matches(item,need))continue;int n;used.TryGetValue(item,out n);if(n>=item.unitCount||n>=item.MaxNumRemove())continue;used[item]=n+1;found=true;break;}if(!found)return null;}return used;
 }
 internal static bool TryProduce(string output,string[] needs,int count,out string message,Action beforeCommit=null){
  message="材料不足或库存暂不可用，未开始制作。";var inv=Inventory();var plan=PlanMaterials(needs,count);if(inv==null||inv.childItems==null||plan==null||string.IsNullOrEmpty(output))return false;
  int generation=DarkCuisineExperiments.Generation;var tx=new DarkCuisineTransaction();var taken=new List<Taken>();
  foreach(var pair in plan){var item=pair.Key;if(item==null||item.parentInventory==null||item.modifiedShape==null){message="材料位置已变化，未开始制作。";return false;}taken.Add(new Taken{item=item,before=item.unitCount,amount=pair.Value});}
  var pending=new List<GameItem>();bool committed=false,rollbackOk=true;
  Action validate=()=>{if(generation!=DarkCuisineExperiments.Generation||!ReferenceEquals(inv,Inventory()))throw new InvalidOperationException("save changed during inventory operation");};
  try{
   for(int i=0;i<count;i++){validate();var p=ItemSpawner.Spawn(output);if(p==null)throw new InvalidOperationException("output is not registered: "+output);if(p.identifier!=output||p.parentInventory!=null||pending.Contains(p))throw new InvalidOperationException("output identity or ownership is invalid: "+output);pending.Add(p);tx.Own(p);DarkCuisineWater.PrepareNew(p);ModHelper.SetItemOwnerShip(p,true);}
   var stillUsable=new HashSet<GameItem>(Materials());foreach(var t in taken)if(!stillUsable.Contains(t.item)||t.item.unitCount<t.amount)throw new InvalidOperationException("ingredient protection changed before reservation");
   foreach(var t in taken){validate();tx.ReleaseForCraft(t.item,t.amount);}
   foreach(var p in pending){validate();if(!tx.Insert(inv,p))throw new InvalidOperationException("output space or placement unavailable");}
   foreach(var t in taken){validate();tx.Consume(t.item,t.amount);}
   validate();if(beforeCommit!=null)beforeCommit();validate();tx.Commit();committed=true;
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Production transaction: "+e);}
  finally{if(!committed)rollbackOk=tx.Rollback();}
  if(!committed){message=rollbackOk?"制作未完成，已恢复本次材料；请检查产物、空间或物品状态。":"制作回退发生冲突，请检查库存及日志。本次未记为正常实验失败。";return false;}
  foreach(var t in taken)if(t.item.unitCount<=0)try{t.item.Destroy();}catch(Exception e){Debug.LogWarning("[DarkCuisine] Ingredient cleanup: "+e.Message);}
  message="制作完成";return true;
 }
 internal static void CloseForLaboratory(){if(Busy())return;if(window!=null&&window.IsAlive&&window.Rect!=null)workbenchPosition=window.Rect.anchoredPosition;if(window!=null&&window.IsAlive)window.Close();window=null;}
 internal static bool IsProducing {get{return crafting||Busy();}}
 internal static void ResearchChanged(){if(window==null||!window.IsAlive||Busy())return;string id=selected==null?null:selected.output;Catalog();var next=dishes.Find(d=>d.output==id);Apply(next??dishes[0]);Build();}
 internal static void CloseForSaveChange(){if(feedback!=null)feedback.Cancel();if(window!=null&&window.IsAlive)window.Close();window=null;station=null;refreshMaterials=null;}
 public static bool OpenProduction(GameItem table,string output){if(!Open(table,true))return false;var dish=dishes.Find(d=>d.output==output);if(dish==null)return false;ChooseFamily(Family(dish));Select(dish);return true;}
}
