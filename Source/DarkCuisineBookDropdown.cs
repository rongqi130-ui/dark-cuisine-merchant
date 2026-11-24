using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Build an ordinary uGUI template with a real masked ScrollRect. No native
// dropdown sprites, green selection animation or prefab-sized content area.
public static class DarkCuisineBookDropdown {
 static readonly Color Ink=new Color32(208,185,140,255), Paper=new Color32(48,43,58,255);
 static RectTransform Rect(string name,Transform parent){var obj=new GameObject(name,typeof(RectTransform));obj.transform.SetParent(parent,false);return obj.GetComponent<RectTransform>();}
 static void Fill(RectTransform r){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;}
 static Image Image(RectTransform r,Color color){var i=r.gameObject.AddComponent<Image>();i.color=color;return i;}
 static TextMeshProUGUI Label(RectTransform parent,string text,TMP_Text source,Color ink){var obj=Object.Instantiate(source.gameObject,parent,false);obj.name="BookLabel";obj.SetActive(true);var t=obj.GetComponent<TextMeshProUGUI>();var r=t.rectTransform;Fill(r);r.localScale=Vector3.one;r.offsetMin=new Vector2(12,0);r.offsetMax=new Vector2(-28,0);t.enabled=true;if(FontLoader.Instance!=null&&FontLoader.Instance.simplifiedChineseFont!=null)t.font=FontLoader.Instance.simplifiedChineseFont;if(t.font!=null)t.fontSharedMaterial=t.font.material;t.canvasRenderer.SetAlpha(1);t.canvasRenderer.cull=false;t.margin=Vector4.zero;t.overflowMode=TextOverflowModes.Ellipsis;t.enableAutoSizing=false;t.fontSize=17;t.text=text;t.color=ink;t.alignment=TextAlignmentOptions.MidlineLeft;t.raycastTarget=false;t.maxVisibleCharacters=int.MaxValue;t.maxVisibleLines=int.MaxValue;return t;}
 public static void Apply(TMP_Dropdown d,bool onPaper=false){
  if(d==null||d.GetComponent<DarkCuisineDropdownMarker>()!=null)return;
  Color ink=onPaper?DarkCuisineKitchen.BookInk:Ink;
  Color paper=onPaper?DarkCuisineKitchen.BookColor("#d1bf98"):Paper;
  var source=d.captionText;if(source==null)return;d.gameObject.AddComponent<DarkCuisineDropdownMarker>();
  var root=d.transform as RectTransform;
  // Keep the dropdown and its onValueChanged listener, replace only its visuals.
  foreach(Transform child in root)child.gameObject.SetActive(false);
  var image=d.GetComponent<Image>();if(image==null)image=d.gameObject.AddComponent<Image>();image.sprite=null;image.type=UnityEngine.UI.Image.Type.Simple;image.color=paper;d.targetGraphic=image;d.transition=Selectable.Transition.ColorTint;
  var caption=Label(root,"",source,ink);d.captionText=caption;var arrow=Rect("Arrow",root);arrow.anchorMin=arrow.anchorMax=new Vector2(1,.5f);arrow.anchoredPosition=new Vector2(-15,0);arrow.sizeDelta=new Vector2(12,8);var chevron=arrow.gameObject.AddComponent<DarkCuisineBookArrow>();chevron.color=ink;chevron.raycastTarget=false;
  var template=Rect("BookChoices",root);template.anchorMin=new Vector2(0,0);template.anchorMax=new Vector2(1,0);template.pivot=new Vector2(.5f,1);template.anchoredPosition=new Vector2(0,-4);template.sizeDelta=new Vector2(0,240);Image(template,paper);
  var viewport=Rect("Viewport",template);Fill(viewport);viewport.offsetMax=new Vector2(-18,0);Image(viewport,paper);viewport.gameObject.AddComponent<RectMask2D>();
  var content=Rect("Content",viewport);content.anchorMin=new Vector2(0,1);content.anchorMax=Vector2.one;content.pivot=new Vector2(.5f,1);content.sizeDelta=new Vector2(0,42);
  var item=Rect("Item",content);item.anchorMin=new Vector2(0,.5f);item.anchorMax=new Vector2(1,.5f);item.sizeDelta=new Vector2(0,42);
  var toggle=item.gameObject.AddComponent<Toggle>();var bg=Image(item,paper);toggle.targetGraphic=bg;toggle.transition=Selectable.Transition.ColorTint;
  var check=Rect("Selected",item);Fill(check);toggle.graphic=Image(check,onPaper?DarkCuisineKitchen.BookColor("#ac8e5c"):new Color32(64,73,67,255));
  d.itemText=Label(item,"选项",source,ink);d.template=template;
  var scroll=template.gameObject.AddComponent<ScrollRect>();scroll.viewport=viewport;scroll.content=content;scroll.horizontal=false;scroll.vertical=true;scroll.scrollSensitivity=28;scroll.movementType=ScrollRect.MovementType.Clamped;
  var track=Rect("Scrollbar",template);track.anchorMin=new Vector2(1,0);track.anchorMax=Vector2.one;track.pivot=new Vector2(1,.5f);track.sizeDelta=new Vector2(16,0);Image(track,new Color(.72f,.63f,.48f,1));var bar=track.gameObject.AddComponent<Scrollbar>();bar.direction=Scrollbar.Direction.BottomToTop;
  var sliding=Rect("SlidingArea",track);Fill(sliding);sliding.offsetMin=new Vector2(2,2);sliding.offsetMax=new Vector2(-2,-2);var handle=Rect("Handle",sliding);Fill(handle);var handleImage=Image(handle,new Color(.39f,.29f,.19f,1));bar.handleRect=handle;bar.targetGraphic=handleImage;scroll.verticalScrollbar=bar;scroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.Permanent;
  var colors=ColorBlock.defaultColorBlock;colors.normalColor=Color.white;colors.selectedColor=Color.white;colors.highlightedColor=new Color(.93f,.87f,.75f,1);colors.pressedColor=new Color(.80f,.72f,.58f,1);colors.disabledColor=new Color(.85f,.83f,.78f,1);toggle.colors=colors;d.colors=colors;
  template.gameObject.SetActive(false);d.RefreshShownValue();
 }
}
public class DarkCuisineDropdownMarker:MonoBehaviour {}
public class DarkCuisineBookArrow:MaskableGraphic {
 protected override void OnPopulateMesh(VertexHelper mesh){mesh.Clear();var r=rectTransform.rect;var v=UIVertex.simpleVert;v.color=color;v.position=new Vector3(r.xMin,r.yMax);mesh.AddVert(v);v.position=new Vector3(r.xMax,r.yMax);mesh.AddVert(v);v.position=new Vector3(r.center.x,r.yMin);mesh.AddVert(v);mesh.AddTriangle(0,1,2);}
}

