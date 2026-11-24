using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UnityEngine {
 public class MonoBehaviour {}
 public static class Time { public static float unscaledTime; }
}

namespace TMPro {
 public enum TextAlignmentOptions { MidlineLeft, MidlineRight, TopLeft, Center }
 public class TMP_Dropdown : Selectable {
  public class Option { public string text; }
  public readonly List<Option> options=new();
  public bool IsExpanded=>false;
  public TMP_Dropdown(string[] labels){
   foreach(var label in labels)options.Add(new Option{text=label});
  }
  public void RefreshShownValue(){}
 }
}

public static class DarkCuisineBookDropdown {
 public static void Apply(TMP_Dropdown picker,bool onPaper=false){}
}

// Keep Unity layout outside the isolated test. Register button callbacks so
// the fixture can exercise the production research UI and actual transactions.
public static partial class DarkCuisineKitchen {
 internal const float BookWidth=1180,SheetWidth=1134,PageWidth=567;
 internal static readonly Color BookInk,BookMuted,BookGold;
 static CustomUIElement bookHint;
 static RectTransform amountControls;
 static string bookActionStatus;

 internal static Color BookColor(string hex)=>new();
 internal static RectTransform Place(RectTransform rect,float x,float y,float width,float height)=>rect;
 internal static RectTransform BookBox(RectTransform parent,string name,float x,float y,float w,float h,Color color)=>new();
 internal static void BookPosition(CustomUIElement element,RectTransform parent,float x,float y,float w,float h){}
 internal static CustomUIElement BookLabel(CustomUIBuilder ui,RectTransform parent,string name,float x,float y,float w,float h,float size,Color color,TextAlignmentOptions align=TextAlignmentOptions.MidlineLeft,bool wrap=false){
  ui.AddLabel(name,null);
  return ui.Last;
 }
 internal static CustomUIElement BookButton(CustomUIBuilder ui,RectTransform parent,string name,Action action,float x,float y,float w,float h,bool paper,bool selected=false,bool primary=false){
  ui.AddButton(name,action,null);
  return ui.Last;
 }
 internal static CustomUIElement BookImage(CustomUIBuilder ui,RectTransform parent,Sprite image,float x,float y,float w,float h)=>new();
 internal static void SkinBookButton(CustomUIElement element,bool paper,bool selected=false,bool primary=false){}
 internal static RectTransform OpenBookFrame(CustomUIBuilder ui,out CustomUIWindow window,bool center=true){
  window=ui.GetWindow();
  if(center&&window!=null&&window.Rect!=null)window.Rect.anchoredPosition=UnityEngine.Vector2.zero;
  return ui.CurrentContainer;
 }
 internal static RectTransform OpenBookPages(RectTransform content)=>new();
 static void RefreshBookNavigation(){}
 static void ShowBurgerStage(string stage){}
 static void Build(){
  if(window!=null&&window.IsAlive&&window.Rect!=null)workbenchPosition=window.Rect.anchoredPosition;
  if(window!=null&&window.IsAlive)window.Close();
  var ui=CustomUIManager.Instance.CreateWindow("test-kitchen","",ModId,null,CustomUIManager.Style.Meta);
  var content=OpenBookFrame(ui,out window,center:workbenchPosition==null);
  ui.AddButton("常规制作",()=>{},null);
  ui.AddButton("料理研发",()=>DarkCuisineLaboratoryUI.Open(station,false),null);
  ui.AddButton("研发图鉴",()=>DarkCuisineLaboratoryUI.Open(station,true),null);
  craftButton=notice=bookHint=new CustomUIElement();
  amountControls=new RectTransform();
  bookActionStatus=null;
  feedback=new DarkCuisineCookingFeedback();
  if(workbenchPosition!=null&&window!=null&&window.IsAlive)window.SetPosition(workbenchPosition.Value);
 }
}
