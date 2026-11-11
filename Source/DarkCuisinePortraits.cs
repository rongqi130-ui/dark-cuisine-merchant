using System;
using HarmonyLib;
using UnityEngine;

// Preserve the original sprite in saves; substitute only our named characters at display time.
public static class DarkCuisinePortraits {
 public const string ChefKey="dc_character_laozhou_full", InspectorKey="dc_character_alan";
 static Sprite chef, inspector;
 static Sprite FindAsset(string key) {
  if(ModLoader.Mods==null)return null;
  foreach(var mod in ModLoader.Mods) {
   if(mod==null||!mod.IsEnabled||mod.Manifest==null||mod.Manifest.ID!="dark.cuisine.merchant"||mod.Sprites==null)continue;
   Sprite sprite; if(mod.Sprites.TryGetValue(key,out sprite))return sprite;
  }
  return null;
 }
 public static bool Has(string key){return FindAsset(key)!=null;}
 public static Sprite Get(SpriteDict dict,string key) {
  bool isChef=key==ChefKey;Sprite cached=isChef?chef:inspector;if(cached!=null)return cached;
  try {
   Sprite image=FindAsset(key);if(image==null||dict==null)return null;
   string fallback=ModHelper.GetModData("dark.cuisine.merchant",isChef?"story_chef_sprite":"story_inspector_sprite","");
   if(string.IsNullOrEmpty(fallback))fallback=isChef?SpriteDict.GetRandomChefSpriteName():SpriteDict.GetRandomScientistSpriteName();
   Sprite native=dict.GetSprite(fallback);if(native==null||native.bounds.size.y<=0f)return null;
   // Scale the full-body chef against the original customer; retain the inspector portrait size.
   Rect area=image.rect;
   if(isChef){float cut=area.height*0.40f;area=new Rect(area.x,area.y+cut,area.width,area.height-cut);}
   float ppu=area.height/(native.bounds.size.y*(isChef?0.68f:0.55f));
   Vector2 pivot=new Vector2(native.pivot.x/native.rect.width,native.pivot.y/native.rect.height);
   image.texture.filterMode=FilterMode.Point;
   Sprite result=Sprite.Create(image.texture,area,pivot,ppu,0,SpriteMeshType.FullRect);
   result.name="DCM_character_"+key;
   if(isChef)chef=result;else inspector=result;return result;
  }catch(Exception e){Debug.LogWarning("DarkCuisine portrait: "+e.Message);return null;}
 }
 public static void Clear(){chef=null;inspector=null;}
}

[HarmonyPatch(typeof(StoreClient),"GetSprite")]
public static class DarkCuisineCharacterKeyPatch {
 static void Postfix(StoreClient __instance,ref string __result){
  if(__instance==null)return;
  string key=__instance.identifier=="dc_neighbour_chef"?DarkCuisinePortraits.ChefKey:__instance.identifier=="dc_food_investigator"?DarkCuisinePortraits.InspectorKey:null;
  if(key!=null&&DarkCuisinePortraits.Has(key))__result=key;
 }
}

[HarmonyPatch(typeof(SpriteDict),"GetSprite")]
public static class DarkCuisineCharacterSpritePatch {
 static bool Prefix(SpriteDict __instance,string __0,ref Sprite __result){
  if(__0!=DarkCuisinePortraits.ChefKey&&__0!=DarkCuisinePortraits.InspectorKey)return true;
  Sprite image=DarkCuisinePortraits.Get(__instance,__0);if(image==null)return true;__result=image;return false;
 }
}
