using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

// Only recipes explicitly registered by this mod are checked. A registered
// recipe must have exactly one deterministic output with an amount of one.
public static class KitchenCraftSafety {
 static readonly Dictionary<CraftingRecipe, string> outputs = new Dictionary<CraftingRecipe, string>();

 public static void Register(CraftingRecipe recipe, string outputId) {
  if (recipe == null) throw new ArgumentNullException("recipe");
  if (string.IsNullOrEmpty(outputId)) throw new ArgumentException("Output identifier is required", "outputId");
  outputs[recipe] = outputId;
 }

 public static void Clear() { outputs.Clear(); }

 public static bool IsRecoveryStorage(GraphNodeStorage source) {
  var seen=new HashSet<GraphNodeStorage>();var queue=new Queue<GraphNodeStorage>();if(source!=null)queue.Enqueue(source);
  while(queue.Count>0){var node=queue.Dequeue();if(!seen.Add(node))continue;
   var item=node as GameItem;if(item!=null&&item.identifier=="dc_kitchen_station")return true;
   var parents=node.parents;if(parents!=null)foreach(var parent in parents)if(parent!=null)queue.Enqueue(parent);
  }return false;
 }

 public static bool TryGetOutput(CraftingRecipe recipe, out string outputId) {
  if (recipe == null) { outputId = null; return false; }
  return outputs.TryGetValue(recipe, out outputId);
 }
}

[HarmonyPatch(typeof(CraftingRecipe), "TryCraftInside", new Type[] { typeof(GraphNodeStorage), typeof(GraphNodeStorage) })]
public static class KitchenCraftSafetyPatch {
 static bool Prefix(CraftingRecipe __instance, GraphNodeStorage __0, GraphNodeStorage __1, ref List<GameItem> __result) {
  // Also cover recipe objects retained by an older save or supplied by another mod.
  if(KitchenCraftSafety.IsRecoveryStorage(__0)){
   __result=new List<GameItem>();Debug.LogWarning("[DarkCuisine] Old workbench is recovery-only; use the new kitchen to cook.");return false;
  }
  string id;
  if (!KitchenCraftSafety.TryGetOutput(__instance, out id)) return true;

  GameItem preview = null;
  try {
   // An absent output is a failure, not an implicit request to discard output.
   if (__0 == null || __1 == null || !DirectoryMaster.Has<GameItem>(id)) {
    __result = new List<GameItem>();
    Debug.LogWarning("[DarkCuisine] Craft blocked: input, output, or product is unavailable: " + id);
    return false;
   }
   // A real owned temporary item is necessary for the game's slot validation.
   // Destroy it afterwards; spawning it may still advance the unique-ID counter.
   preview = ItemSpawner.Spawn(id);
   if (preview != null) ModHelper.SetItemOwnerShip(preview, true);
   if (preview == null || preview.unitCount != 1 || !GraphUtils.CanAccept(__1, preview)) {
    __result = new List<GameItem>();
    Debug.LogWarning("[DarkCuisine] Craft blocked: output cannot accept " + id);
    return false;
   }
   return true;
  } catch (Exception ex) {
   __result = new List<GameItem>();
   Debug.LogWarning("[DarkCuisine] Craft preflight failed for " + id + ": " + ex);
   return false;
  } finally {
   if (preview != null) {
    try { preview.Destroy(); }
    catch (Exception ex) { Debug.LogWarning("[DarkCuisine] Preview cleanup failed: " + ex); }
   }
  }
 }
}
