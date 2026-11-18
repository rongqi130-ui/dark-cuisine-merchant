using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

// Preserve the original sprite in saves; substitute only our named characters at display time.
public static class DarkCuisinePortraits {
 public const string ChefKey="dc_character_laozhou_full", InspectorKey="dc_character_alan";
 // Betrayal vendors: PNG file name (without .png) is the key. Replace the file in Textures/Items to change art.
 public static readonly string[] VendorKeys={"dc_character_wang_full","dc_character_cai_full","dc_character_po_full","dc_character_jing_full","dc_character_zhou_trader_full"};
 static Sprite chef,inspector,chefNative,inspectorNative,chefAsset,inspectorAsset;
 static readonly Dictionary<string,Sprite> vendorImages=new Dictionary<string,Sprite>();
 static readonly Dictionary<string,Sprite> vendorNative=new Dictionary<string,Sprite>();
 static readonly Dictionary<string,Sprite> vendorAsset=new Dictionary<string,Sprite>();
 static Sprite FindAsset(string key){
  if(ModLoader.Mods==null)return null;
  foreach(var mod in ModLoader.Mods){if(mod==null||!mod.IsEnabled||mod.Manifest==null||mod.Manifest.ID!="dark.cuisine.merchant"||mod.Sprites==null)continue;Sprite sprite;if(mod.Sprites.TryGetValue(key,out sprite))return sprite;}
  return null;
 }
 public static bool Has(string key){return FindAsset(key)!=null;}
 static bool IsVendor(string key){return Array.IndexOf(VendorKeys,key)>=0;}
 // Ignore the soft transparent fringe and inspect only this sprite's atlas rectangle.
 internal static Rect Subject(Sprite image){return SubjectRect(image.texture,image.rect);}
 static Rect SubjectRect(Texture2D texture,Rect rect){
  try{var pixels=texture.GetPixels32();int w=texture.width,h=texture.height;
   int x0=Math.Max(0,(int)rect.x),y0=Math.Max(0,(int)rect.y),x1=Math.Min(w,(int)(rect.x+rect.width)),y1=Math.Min(h,(int)(rect.y+rect.height));
   int left=x1,bottom=y1,right=-1,top=-1;
   for(int y=y0;y<y1;y++)for(int x=x0;x<x1;x++)if(pixels[y*w+x].a>=96){left=Math.Min(left,x);bottom=Math.Min(bottom,y);right=Math.Max(right,x);top=Math.Max(top,y);}
   if(right>=left&&top>=bottom)return new Rect(left,bottom,right-left+1,top-bottom+1);
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Portrait bounds fallback: "+e.Message);}
  return rect;
 }
 internal static Rect PortraitArea(Rect subject,bool isChef){
  // Full-body artwork needs a portrait viewport, measured from its visible width.
  // Keep the head/shoulders at the top; do not crop a fixed percentage of the file.
  if(isChef){float height=Math.Min(subject.height,subject.width/.75f);return new Rect(subject.x,subject.y+subject.height-height,subject.width,height);}
  return subject;
 }
 internal static Rect Fit(Rect source,Rect frame){
  float scale=Math.Min(frame.width/source.width,frame.height/source.height);
  float width=source.width*scale,height=source.height*scale;
  return new Rect(frame.x+(frame.width-width)*.5f,frame.y,width,height);
 }
 static void Release(Sprite sprite){if(sprite==null)return;var texture=sprite.texture;UnityEngine.Object.Destroy(sprite);if(texture!=null)UnityEngine.Object.Destroy(texture);}
 static Sprite Compose(SpriteDict dict,Sprite asset,Sprite native,bool portraitCrop){
  try{
   if(asset==null||native==null||dict==null||native.pixelsPerUnit<=0||native.rect.width<1||native.rect.height<1||native.bounds.size.y<=0)return null;
   Rect area=SubjectRect(asset.texture,PortraitArea(Subject(asset),portraitCrop)),frame=Subject(native);
   if(area.width<1||area.height<1||frame.width<1||frame.height<1)return null;
   // Reuse the native canvas, anchor and world size. Padding is newly transparent,
   // so alignment never depends on out-of-range pivots or the source's blank margins.
   float factor=Math.Max(1f,Math.Min(8f,768f/Math.Max(native.rect.width,native.rect.height)));
   int width=Math.Max(1,(int)Math.Round(native.rect.width*factor)),height=Math.Max(1,(int)Math.Round(native.rect.height*factor));
   float sx=width/native.rect.width,sy=height/native.rect.height;
   Rect target=Fit(area,new Rect((frame.x-native.rect.x)*sx,(frame.y-native.rect.y)*sy,frame.width*sx,frame.height*sy));
   var input=asset.texture.GetPixels32();var output=new Color32[width*height];
   int drawW=Math.Max(1,Math.Min(width,(int)Math.Round(target.width))),drawH=Math.Max(1,Math.Min(height,(int)Math.Round(target.height)));
   int left=Math.Max(0,Math.Min(width-drawW,(int)Math.Round(target.x))),bottom=Math.Max(0,Math.Min(height-drawH,(int)Math.Round(target.y)));
   for(int y=0;y<drawH;y++)for(int x=0;x<drawW;x++){
    int ix=Math.Max(0,Math.Min(asset.texture.width-1,(int)(area.x+(x+.5f)*area.width/drawW)));
    int iy=Math.Max(0,Math.Min(asset.texture.height-1,(int)(area.y+(y+.5f)*area.height/drawH)));
    output[(bottom+y)*width+left+x]=input[iy*asset.texture.width+ix];
   }
   var texture=new Texture2D(width,height,TextureFormat.RGBA32,false);texture.filterMode=FilterMode.Point;texture.wrapMode=TextureWrapMode.Clamp;texture.SetPixels32(output);texture.Apply(false,false);
   var result=Sprite.Create(texture,new Rect(0,0,width,height),new Vector2(native.pivot.x/native.rect.width,native.pivot.y/native.rect.height),height/native.bounds.size.y,0,SpriteMeshType.FullRect);
   return result;
  }catch(Exception e){Debug.LogWarning("DarkCuisine portrait: "+e.Message);return null;}
 }
 public static Sprite Get(SpriteDict dict,string key){
  bool isChef=key==ChefKey;bool vendor=IsVendor(key);if(!isChef&&key!=InspectorKey&&!vendor)return null;
  try{
   var asset=FindAsset(key);if(asset==null||dict==null)return null;
   Sprite native;
   if(vendor){
    // Vendors share a native chef-template canvas; keep a stable fallback in saves-free memory.
    if(!vendorNative.TryGetValue(key,out native)||native==null)native=dict.GetSprite(SpriteDict.GetRandomChefSpriteName());
   }else{
    string fallback=ModHelper.GetModData("dark.cuisine.merchant",isChef?"story_chef_sprite":"story_inspector_sprite","");
    if(string.IsNullOrEmpty(fallback)||fallback==ChefKey||fallback==InspectorKey)fallback=isChef?SpriteDict.GetRandomChefSpriteName():SpriteDict.GetRandomScientistSpriteName();
    native=dict.GetSprite(fallback);
   }
   if(native==null)return null;
   Sprite cached;Sprite cachedNative,cachedAsset;
   if(vendor){vendorImages.TryGetValue(key,out cached);vendorNative.TryGetValue(key,out cachedNative);vendorAsset.TryGetValue(key,out cachedAsset);}
   else{cached=isChef?chef:inspector;cachedNative=isChef?chefNative:inspectorNative;cachedAsset=isChef?chefAsset:inspectorAsset;}
   if(cached!=null&&ReferenceEquals(cachedNative,native)&&ReferenceEquals(cachedAsset,asset))return cached;
   var result=Compose(dict,asset,native,vendor||isChef);if(result==null)return vendor?null:native;
   result.name="DCM_character_"+key;
   if(vendor){Sprite old;if(vendorImages.TryGetValue(key,out old))Release(old);vendorImages[key]=result;vendorNative[key]=native;vendorAsset[key]=asset;}
   else{Release(cached);if(isChef){chef=result;chefNative=native;chefAsset=asset;}else{inspector=result;inspectorNative=native;inspectorAsset=asset;}}
   return result;
  }catch(Exception e){Debug.LogWarning("DarkCuisine portrait: "+e.Message);return null;}
 }
 public static void Clear(){Release(chef);Release(inspector);chef=null;inspector=null;chefNative=null;inspectorNative=null;chefAsset=null;inspectorAsset=null;
  foreach(var s in vendorImages.Values)Release(s);vendorImages.Clear();vendorNative.Clear();vendorAsset.Clear();}

}

[HarmonyPatch(typeof(StoreClient),"GetSprite")]
public static class DarkCuisineCharacterKeyPatch {
 // identifier -> portrait key; vendor identifiers map to their named vendor key.
 public static string VendorKey(string id){
  switch(id){case "dc_betray_wang":return DarkCuisinePortraits.VendorKeys[0];case "dc_betray_cai":return DarkCuisinePortraits.VendorKeys[1];case "dc_betray_po":return DarkCuisinePortraits.VendorKeys[2];case "dc_betray_jing":return DarkCuisinePortraits.VendorKeys[3];case "dc_betray_zhou_trader":return DarkCuisinePortraits.VendorKeys[4];default:return null;}
 }
 static void Postfix(StoreClient __instance,ref string __result){
  if(__instance==null)return;
  string key=__instance.identifier=="dc_neighbour_chef"?DarkCuisinePortraits.ChefKey:(__instance.identifier=="dc_food_investigator"||__instance.identifier=="dc_test_investigator")?DarkCuisinePortraits.InspectorKey:VendorKey(__instance.identifier);
  if(key!=null&&DarkCuisinePortraits.Has(key))__result=key;
 }
}

[HarmonyPatch(typeof(SpriteDict),"GetSprite")]
public static class DarkCuisineCharacterSpritePatch {
 static bool Prefix(SpriteDict __instance,string __0,ref Sprite __result){
  if(__0!=DarkCuisinePortraits.ChefKey&&__0!=DarkCuisinePortraits.InspectorKey&&Array.IndexOf(DarkCuisinePortraits.VendorKeys,__0)<0)return true;
  Sprite image=DarkCuisinePortraits.Get(__instance,__0);if(image==null)return true;__result=image;return false;
 }
}
