using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class DarkCuisineUI {
 static readonly List<CustomUIWindow> windows=new List<CustomUIWindow>();
 // Windows that may be dragged freely off-screen (the workbench pages). They are
 // still scaled to fit the viewport, but their position is never clamped back.
 static readonly HashSet<CustomUIWindow> freeDrag=new HashSet<CustomUIWindow>();
 public static Vector2 Viewport(CustomUIWindow window){
  if(window!=null&&window.Rect!=null){var canvas=window.Rect.GetComponentInParent<Canvas>();if(canvas!=null){var root=canvas.rootCanvas.transform as RectTransform;if(root!=null&&root.rect.width>0&&root.rect.height>0)return root.rect.size;}}
  return new Vector2(1920f,Screen.width>0?1920f*Screen.height/Screen.width:1080f);
 }
 public static float Height(CustomUIWindow window,float preferred,float minimum){return Math.Max(minimum,Math.Min(preferred,Viewport(window).y-48f));}
 internal static float Scale(float width,float height,Vector2 available){return Math.Max(.1f,Math.Min(1f,Math.Min((available.x-48f)/Math.Max(1f,width),(available.y-48f)/Math.Max(1f,height))));}
 // Resize only: fit the window's scale to the viewport. Position is untouched.
 static void ScaleToViewport(CustomUIWindow window){
  var rect=window.Rect;if(rect==null)return;var available=Viewport(window);float scale=Scale(rect.sizeDelta.x,rect.sizeDelta.y,available);rect.localScale=new Vector3(scale,scale,1f);
 }
 public static void FitWindow(CustomUIWindow window,float offset,bool allowFreeDrag=false){
  if(window==null||!window.IsAlive||window.Rect==null)return;
  if(!windows.Contains(window))windows.Add(window);
  if(allowFreeDrag)freeDrag.Add(window);else freeDrag.Remove(window);
  window.SetPosition(new Vector2(offset,0f));
  if(allowFreeDrag)ScaleToViewport(window);else Constrain(window);
 }
 // Scale + clamp position so the window stays fully on-screen (used by other
 // mod windows such as the report and the market).
 static void Constrain(CustomUIWindow window){
  var rect=window.Rect;if(rect==null)return;ScaleToViewport(window);var available=Viewport(window);float scale=Scale(rect.sizeDelta.x,rect.sizeDelta.y,available);
  float x=Math.Max(0f,(available.x-rect.sizeDelta.x*scale)*.5f-24f),y=Math.Max(0f,(available.y-rect.sizeDelta.y*scale)*.5f-24f);
  var position=rect.anchoredPosition;window.SetPosition(new Vector2(Math.Max(-x,Math.Min(x,position.x)),Math.Max(-y,Math.Min(y,position.y))));
 }
 public static void Tick(){for(int i=windows.Count-1;i>=0;i--){var window=windows[i];if(window==null||!window.IsAlive){windows.RemoveAt(i);freeDrag.Remove(window);continue;}if(window.IsVisible){if(freeDrag.Contains(window))ScaleToViewport(window);else Constrain(window);}}DarkCuisineLedger.RefreshCash();DarkCuisinePenalty.RefreshView();}
 public static void Wrap(CustomUIElement element,string value,float width){
  if(element==null||!element.IsAlive)return;value=value??"";element.SetText(value);float h=EstimatedHeight(value,width);
  if(element.text!=null){element.text.enableAutoSizing=false;element.text.fontSize=20f;element.text.enableWordWrapping=true;float preferred=element.text.GetPreferredValues(value,Math.Max(80f,width),0f).y;h=Math.Max(h,preferred+12f);}
  element.SetPreferredSize(-1,h);var rect=element.Rect;if(rect!=null){var layout=rect.GetComponent<LayoutElement>();if(layout==null)layout=rect.gameObject.AddComponent<LayoutElement>();layout.minHeight=h;layout.preferredHeight=h;layout.flexibleHeight=0;}
 }
 // TMP measurements can be unavailable before the first layout pass. Reserve
 // enough lines independently so longer Chinese descriptions never overlap.
 internal static float EstimatedHeight(string value,float width){
  int columns=Math.Max(8,(int)(Math.Max(80f,width)/25f));int lines=1,used=0;bool tag=false;
  foreach(char c in value??""){if(c=='<'){tag=true;continue;}if(tag){if(c=='>')tag=false;continue;}if(c=='\r')continue;if(c=='\n'){lines++;used=0;continue;}int units=c<128?1:2;int capacity=columns*2;if(used+units>capacity){lines++;used=0;}used+=units;}
  return Math.Max(32f,lines*31f+10f);
 }
 public static void FitPaper(PaperUI paper){
  if(paper==null||paper.Rect==null)return;var rect=paper.Rect;var canvas=rect.GetComponentInParent<Canvas>();if(canvas==null)return;var root=canvas.rootCanvas.transform as RectTransform;if(root==null||root.rect.width<=0||root.rect.height<=0)return;
  float scale=Scale(rect.sizeDelta.x,rect.sizeDelta.y,root.rect.size);rect.localScale=new Vector3(scale,scale,1f);rect.anchoredPosition=Vector2.zero;
 }
 public static void Enabled(CustomUIElement element,bool enabled){if(element!=null&&element.IsAlive&&element.button!=null)element.button.interactable=enabled;}
 public static void Selected(CustomUIElement element,bool selected){
  if(element==null||!element.IsAlive||element.button==null)return;DarkCuisineMarketStyle.Paint(element.button);
  var image=element.button.targetGraphic as Image;if(image!=null)image.color=selected?new Color(.65f,.41f,.16f,1f):new Color(.48f,.22f,.13f,1f);
 }
 public static void Image(CustomUIElement element){if(element!=null&&element.image!=null)element.image.preserveAspect=true;}
}
public class DarkCuisineUIDriver:MonoBehaviour {
 float next;
 void LateUpdate(){if(Time.unscaledTime<next)return;next=Time.unscaledTime+.25f;DarkCuisineUI.Tick();}
}
