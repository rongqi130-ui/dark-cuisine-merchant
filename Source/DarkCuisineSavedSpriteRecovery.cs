using HarmonyLib;
using UnityEngine;

// Vanilla items can retain a mod sprite path in the save without retaining the transient mod-sprite flag.
// Restore that flag only when our own enabled mod actually supplies the requested sprite.
[HarmonyPatch(typeof(GameItemElement), "ResolveSpriteByName")]
public static class DarkCuisineSavedSpriteRecovery {
 static void Prefix(GameItemElement __instance,ref string __0){
  if(__instance==null)return;
  if(__instance.spriteAtlasPath=="dark.cuisine.merchant"&&__0=="rat_meat"){
   string original=__instance.identifier=="raw_meat"?"raw_meat":__instance.identifier=="small_raw_meat"?"small_raw_meat":__instance.identifier=="morsel"?"morsel":__instance.identifier=="small_morsel"?"morsel_small":null;
   if(original!=null){__instance.useSpriteFromMod=false;__instance.SetSprite("Items/items_food",original);__0=original;return;}
  }
  if(__instance.useSpriteFromMod||__instance.spriteAtlasPath!="dark.cuisine.merchant"||string.IsNullOrEmpty(__0)||ModLoader.Mods==null)return;
  foreach(var mod in ModLoader.Mods){
   if(mod==null||!mod.IsEnabled||mod.Manifest==null||mod.Manifest.ID!="dark.cuisine.merchant"||mod.Sprites==null)continue;
   Sprite sprite;if(mod.Sprites.TryGetValue(__0,out sprite)&&sprite!=null)__instance.useSpriteFromMod=true;
   return;
  }
 }
}
