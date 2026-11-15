using System;
using HarmonyLib;
using UnityEngine;

// Preserve the original sprite in saves; substitute only our named characters at display time.
public static class DarkCuisinePortraits {
 public const string ChefKey="dc_character_laozhou_full", InspectorKey="dc_character_alan";
 static Sprite chef,inspector,chefNative,inspectorNative,chefAsset,inspectorAsset;
 static Sprite FindAsset(string key){
  if(ModLoader.Mods==null)return null;
  foreach(var mod in ModLoader.Mods){if(mod==null||!mod.IsEnabled||mod.Manifest==null||mod.Manifest.ID!="dark.cuisine.merchant"||mod.Sprites==null)continue;Sprite sprite;if(mod.Sprites.TryGetValue(key,out sprite))return sprite;}
  return null;
 }
 public static bool Has(string key){return FindAsset(key)!=null;}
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
  // Full-body chef artwork needs a portrait viewport, measured from its visible width.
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
 public static Sprite Get(SpriteDict dict,string key){
  bool isChef=key==ChefKey;Sprite native=null;
  try{
   var asset=FindAsset(key);if(asset==null||dict==null)return null;
   string fallback=ModHelper.GetModData("dark.cuisine.merchant",isChef?"story_chef_sprite":"story_inspector_sprite","");
   if(string.IsNullOrEmpty(fallback)||fallback==ChefKey||fallback==InspectorKey)fallback=isChef?SpriteDict.GetRandomChefSpriteName():SpriteDict.GetRandomScientistSpriteName();
   native=dict.GetSprite(fallback);if(native==null||native.pixelsPerUnit<=0||native.rect.width<1||native.rect.height<1||native.bounds.size.y<=0)return null;
   var cached=isChef?chef:inspector;
   if(cached!=null&&ReferenceEquals(isChef?chefNative:inspectorNative,native)&&ReferenceEquals(isChef?chefAsset:inspectorAsset,asset))return cached;
   Rect area=SubjectRect(asset.texture,PortraitArea(Subject(asset),isChef)),frame=Subject(native);
   if(area.width<1||area.height<1||frame.width<1||frame.height<1)return native;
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
   result.name="DCM_character_"+key;
   Release(cached);
   if(isChef){chef=result;chefNative=native;chefAsset=asset;}else{inspector=result;inspectorNative=native;inspectorAsset=asset;}
   return result;
  }catch(Exception e){Debug.LogWarning("DarkCuisine portrait: "+e.Message);return native;}
 }
 public static void Clear(){Release(chef);Release(inspector);chef=null;inspector=null;chefNative=null;inspectorNative=null;chefAsset=null;inspectorAsset=null;}

}

[HarmonyPatch(typeof(StoreClient),"GetSprite")]
public static class DarkCuisineCharacterKeyPatch {
 static void Postfix(StoreClient __instance,ref string __result){
  if(__instance==null)return;
  string key=__instance.identifier=="dc_neighbour_chef"?DarkCuisinePortraits.ChefKey:(__instance.identifier=="dc_food_investigator"||__instance.identifier=="dc_test_investigator")?DarkCuisinePortraits.InspectorKey:null;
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
