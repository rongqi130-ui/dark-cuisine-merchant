using System;
using HarmonyLib;
using UnityEngine;

// Make the built-in title-bar close act like the native Return button. If the
// game asks about items left behind, keep the panel open until the player decides.
[HarmonyPatch(typeof(CustomUIWindow),"Close")]
public static class DarkCuisineMarketClosePatch {
 static bool Prefix(CustomUIWindow __instance){
  if(__instance==null||__instance!=DarkCuisineMarket.Window||DarkCuisineMarket.Returning)return true;
  var map=MapUIManager.Instance;if(map==null||map.Current!=DarkCuisineMarket.Location)return true;
  try{map.Return();}catch(Exception e){Debug.LogWarning("[DarkCuisine] Supplier return: "+e);}
  return false;
 }
}
[HarmonyPatch(typeof(MapUIManager),"ReturnNow")]
public static class DarkCuisineMarketReturnPatch {
 static void Prefix(MapUIManager __instance){if(__instance!=null&&__instance.Current==DarkCuisineMarket.Location)DarkCuisineMarket.Returning=true;}
}
[HarmonyPatch(typeof(MapUIManager),"OpenLocationPanel")]
public static class DarkCuisineMarketPanelPatch {
 static void Postfix(MapUIManager __instance,AfterhourLocation __0){
  if(__0!=DarkCuisineMarket.Location||DarkCuisineMarket.Window==null)return;
  DarkCuisineUI.FitWindow(DarkCuisineMarket.Window,270f);
  var close=DarkCuisineMarket.Window.frame!=null?DarkCuisineMarket.Window.frame.closeButton:null;
  if(close!=null){var rect=close.GetComponent<RectTransform>();if(rect!=null)rect.sizeDelta=new Vector2(36f,36f);var layout=close.GetComponent<UnityEngine.UI.LayoutElement>();if(layout==null)layout=close.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();layout.minWidth=layout.preferredWidth=36f;layout.minHeight=layout.preferredHeight=36f;layout.flexibleWidth=layout.flexibleHeight=0f;var image=close.targetGraphic as UnityEngine.UI.Image;if(image!=null)image.preserveAspect=true;}

  if(DarkCuisineMarket.Window.root!=null)foreach(var button in DarkCuisineMarket.Window.root.GetComponentsInChildren<UnityEngine.UI.Button>(true)){if(DarkCuisineMarket.Window.frame!=null&&button==DarkCuisineMarket.Window.frame.closeButton)continue;var text=button.GetComponentInChildren<TMPro.TextMeshProUGUI>(true);if(text!=null&&!string.IsNullOrEmpty(text.text))DarkCuisineMarketStyle.Paint(button);}
 }
}
[HarmonyPatch(typeof(MapUIManager),"ShowStage")]
public static class DarkCuisineMarketStagePatch {
 static void Postfix(MapUIManager __instance,AfterhourLocation __0){
  if(__0!=DarkCuisineMarket.Location)return;
  try{
   var stage=GameObject.Find("AfterhourStage");var cam=Camera.main;if(stage==null||cam==null||!cam.orthographic)return;
   var renderer=stage.GetComponent<SpriteRenderer>();if(renderer==null||renderer.sprite==null)return;
   var size=renderer.sprite.bounds.size;if(size.x<=0||size.y<=0)return;
   if(DarkCuisineMarket.Stage!=stage){DarkCuisineMarket.Stage=stage;DarkCuisineMarket.OriginalStageScale=stage.transform.localScale;}
   float h=cam.orthographicSize*2f,w=h*cam.aspect;
   float scale=Mathf.Max(w/size.x,h/size.y);
   stage.transform.localScale=new Vector3(scale,scale,1f);
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Supplier background sizing: "+e);}
 }
}
