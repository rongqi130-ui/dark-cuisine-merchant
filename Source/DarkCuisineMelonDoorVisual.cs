using System;
using HarmonyLib;
using UnityEngine;

// A non-intercepting world sprite sits inside the existing StoreDoor click target.
public static class DarkCuisineMelonDoorVisual {
 const string ModId="dark.cuisine.merchant", TextureKey="dc_melon_door_note";
 static StoreDoor currentDoor;
 static GameObject marker;
 static SpriteRenderer markerRenderer;
 static Sprite markerSprite;
 static float retryAfter;
 static Texture2D FindTexture(){
  if(ModLoader.Mods==null)return null;
  foreach(var mod in ModLoader.Mods){if(mod==null||!mod.IsEnabled||mod.Manifest==null||mod.Manifest.ID!=ModId||mod.Textures==null)continue;Texture2D texture;if(mod.Textures.TryGetValue(TextureKey,out texture))return texture;}
  return null;
 }
 static Rect VisibleRect(Texture2D texture){
  int minX=texture.width,minY=texture.height,maxX=-1,maxY=-1;
  try{var pixels=texture.GetPixels32();for(int y=0;y<texture.height;y++)for(int x=0;x<texture.width;x++)if(pixels[y*texture.width+x].a>32){minX=Mathf.Min(minX,x);minY=Mathf.Min(minY,y);maxX=Mathf.Max(maxX,x);maxY=Mathf.Max(maxY,y);}}
  catch(Exception e){Debug.LogWarning("[DarkCuisine] Door note alpha bounds: "+e.Message);}
  return maxX<minX||maxY<minY?new Rect(0,0,texture.width,texture.height):new Rect(minX,minY,maxX-minX+1,maxY-minY+1);
 }
 static Bounds DoorBounds(StoreDoor door){
  var c2=door.GetComponentInChildren<Collider2D>();if(c2!=null&&c2.bounds.size.x>0&&c2.bounds.size.y>0)return c2.bounds;
  var c3=door.GetComponentInChildren<Collider>();if(c3!=null&&c3.bounds.size.x>0&&c3.bounds.size.y>0)return c3.bounds;
  var r=door.GetComponentInChildren<SpriteRenderer>();if(r!=null&&r.bounds.size.x>0&&r.bounds.size.y>0)return r.bounds;
  return new Bounds(door.transform.position,new Vector3(1f,2f,0.1f));
 }
 static bool Create(StoreDoor door){
  var texture=FindTexture();if(texture==null||texture.width<2||texture.height<2)return false;
  var bounds=DoorBounds(door);Rect rect=VisibleRect(texture);
  float w=Mathf.Clamp(bounds.size.x*.36f,.18f,.55f),h=Mathf.Clamp(bounds.size.y*.22f,.16f,.55f);
  float ppu=Mathf.Max(rect.width/w,rect.height/h);texture.filterMode=FilterMode.Point;
  markerSprite=Sprite.Create(texture,rect,new Vector2(.5f,.5f),ppu,0,SpriteMeshType.FullRect);
  markerSprite.name="DCM_melon_door_note";marker=new GameObject("DarkCuisine_MelonDoorNote");
  markerRenderer=marker.AddComponent<SpriteRenderer>();markerRenderer.sprite=markerSprite;
  var layers=SortingLayer.layers;if(layers!=null&&layers.Length>0)markerRenderer.sortingLayerID=layers[layers.Length-1].id;
  markerRenderer.sortingOrder=30000;currentDoor=door;Position(door);return true;
 }
 static void Position(StoreDoor door){
  if(marker==null||door==null)return;var bounds=DoorBounds(door);var pos=bounds.center;pos.y+=bounds.size.y*.12f;
  var camera=Camera.main;if(camera!=null)pos-=camera.transform.forward*.05f;
  marker.transform.position=pos;
 }
 public static void Sync(StoreDoor door){
  try{
   if(door==null)return;
   if(!DarkCuisineMelonDoorNote.HasPending()){if(marker!=null&&marker.activeSelf)marker.SetActive(false);return;}
   if(currentDoor!=null&&currentDoor!=door)return;
   if(currentDoor==null){Clear();currentDoor=door;}
   if(marker==null){if(Time.unscaledTime<retryAfter)return;if(!Create(door)){retryAfter=Time.unscaledTime+2f;return;}}
   if(!marker.activeSelf)marker.SetActive(true);Position(door);
  }catch(Exception e){if(Time.unscaledTime>=retryAfter){retryAfter=Time.unscaledTime+5f;Debug.LogWarning("[DarkCuisine] Door note visual: "+e.Message);}}
 }
 public static void Hide(){if(marker!=null)marker.SetActive(false);}
 public static void Clear(){if(marker!=null)UnityEngine.Object.Destroy(marker);if(markerSprite!=null)UnityEngine.Object.Destroy(markerSprite);marker=null;markerRenderer=null;markerSprite=null;currentDoor=null;retryAfter=0;}
}
[HarmonyPatch(typeof(StoreDoor),"Update")]
public static class DarkCuisineMelonDoorVisualPatch {static void Postfix(StoreDoor __instance){DarkCuisineMelonDoorVisual.Sync(__instance);}}
