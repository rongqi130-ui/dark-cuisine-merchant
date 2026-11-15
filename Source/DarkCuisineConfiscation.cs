using System;
using System.Collections.Generic;
using UnityEngine;

// Food enforcement only: never call the vanilla contraband inspection/destruction path.
public static class DarkCuisineConfiscation {
 public const string Rules="只没收查获的快乐水浓缩液和黑暗料理；原版生肉、肉馅和肉饼不作为违禁食材。普通箱子会打开检查；海报须盖回。垃圾桶内一律不查，直接放入或装箱后放入都能藏匿。查完及时取回，原版清理垃圾仍会清走食材、普通箱子及内容物。";
 public static bool IsTarget(GameItem item){
  if(item==null)return false;
  return DarkCuisineClassification.IsDark(item.identifier)||item.identifier=="dc_ing_concentrate";
 }
 static bool HasInventory(GameItem item){
  var seen=new HashSet<GraphNodeStorage>();var nodes=new Queue<GraphNodeStorage>();
  foreach(var child in item.children)if(child!=null)nodes.Enqueue(child);
  while(nodes.Count>0){var node=nodes.Dequeue();if(!seen.Add(node))continue;if(node is GameInventory)return true;if(node is GameItem)continue;if(node.children!=null)foreach(var child in node.children)if(child!=null)nodes.Enqueue(child);}
  return false;
 }
 static void Walk(GraphNodeStorage node,EmporiumEntry entry,HashSet<GraphNodeStorage> visited,HashSet<GameItem> found){
  if(node==null||ReferenceEquals(node,entry.trashcan)||ReferenceEquals(node,entry.trashcanInvElement)||ReferenceEquals(node,entry.trashInvElement)||ReferenceEquals(node,entry.hiddenElement)&&(StorePoster.Instance==null||!StorePoster.Instance.isPulled)||!visited.Add(node))return;
  var item=node as GameItem;
  if(item!=null){
   if(ContrabandHelper.IsBlockSearchContainer(item))return;
   // Never enter another owner's container or touch the visitor's merchandise.
   if(!GeneralHelper.IsItemOwned(item))return;
   bool hasContent=HasInventory(item);
   // Do not destroy containers and their unrelated contents, even if modified by another mod.
   if(!hasContent&&item.unitCount>0&&IsTarget(item))found.Add(item);
  }
  if(node.children==null)return;
  foreach(var child in new List<GraphNodeStorage>(node.children))Walk(child,entry,visited,found);
 }
 static HashSet<GameItem> Find(EmporiumEntry entry){
  var found=new HashSet<GameItem>();var visited=new HashSet<GraphNodeStorage>();
  foreach(var root in new GraphNodeStorage[]{entry.invElement,entry.frontInvinvElement,entry.backInvinvElement,entry.backInvinvElementCounter,entry.showcaseElement})Walk(root,entry,visited,found);
  // Same poster state used by vanilla ContrabandHelper.StartInspection.
  if(StorePoster.Instance!=null&&StorePoster.Instance.isPulled)Walk(entry.hiddenElement,entry,visited,found);
  return found;
 }
 public static bool Visible(out List<GameItem> found){found=new List<GameItem>();var entry=EmporiumEntry.Instance;if(entry==null||entry.invElement==null)return false;entry.DeselectDragItem(false);found.AddRange(Find(entry));return true;}
 public static bool Search(out string summary,out string details){return Search(out summary,out details,null);}
 public static bool Search(out string summary,out string details,Func<GameItem,bool> scope){
  summary="店铺库存暂不可用，检查单保留，没有没收物品。";details=summary;
  var entry=EmporiumEntry.Instance;if(entry==null||entry.invElement==null)return false;
  try{
   // Return the item held by the cursor before taking the inspection snapshot.
   entry.DeselectDragItem(false);
   var targets=new List<GameItem>(Find(entry));var lines=new List<string>();long units=0;int failed=0;
   foreach(var item in targets){
    try{
     if(scope!=null&&!scope(item))continue;
     // Native remove callbacks may relocate subsequent items; respect their current hiding place.
     if(!Find(entry).Contains(item))continue;
     int count=item.unitCount;string name=string.IsNullOrWhiteSpace(item.name)?item.identifier:item.name;
     try{item.Destroy();}catch(Exception e){Debug.LogWarning("[DarkCuisine] Confiscation removal: "+e);}
     if(item.parents!=null&&item.parents.Count>0){failed++;continue;}
     units+=count;lines.Add(name+" ×"+count);
    }catch(Exception e){failed++;Debug.LogWarning("[DarkCuisine] Confiscation item: "+e);}
   }
   summary=units>0?"现场已没收 "+units+" 份涉事食材及黑暗料理，清单已记入经营报告。":"现场未查获可没收的涉事食材或黑暗料理。";
   if(failed>0)summary+="有 "+failed+" 件未能完成处理，检查单保留，未另行扣款。";
   else summary+="本次检查结束，未另行扣款。";
   details=summary+(lines.Count==0?"":"\n没收清单："+string.Join("；",lines.ToArray()));
   return failed==0;
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Confiscation search: "+e);summary="检查暂未完成，检查单保留，请稍后由调查员重新检查。";details=summary;return false;}
 }
}
