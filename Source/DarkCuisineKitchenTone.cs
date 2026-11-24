using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Local to the workbench: native palette, no supplier recolour or global hooks.
public class DarkCuisineKitchenTone:MonoBehaviour {
 Button button;TextMeshProUGUI label;bool selected;
 static readonly Color Mint=new Color(.54f,.71f,.69f,1);
 static readonly Color Cream=new Color(.91f,.91f,.84f,1);
 static readonly Color Gold=new Color(.94f,.89f,.54f,1);
 public static void Panel(Image image){
  if(image==null)return;image.sprite=null;image.type=Image.Type.Simple;image.color=new Color(.16f,.14f,.21f,1);
  var border=image.GetComponent<Outline>();if(border==null)border=image.gameObject.AddComponent<Outline>();border.effectColor=new Color(.36f,.44f,.45f,1);border.effectDistance=new Vector2(1,-1);border.useGraphicAlpha=true;
 }
 public static void Paint(Button target,bool chosen){
  if(target==null)return;var tone=target.GetComponent<DarkCuisineKitchenTone>();if(tone==null)tone=target.gameObject.AddComponent<DarkCuisineKitchenTone>();tone.button=target;tone.selected=chosen;tone.label=target.GetComponentInChildren<TextMeshProUGUI>(true);
  var image=target.targetGraphic as Image;if(image!=null){image.sprite=null;image.type=Image.Type.Simple;image.color=chosen?new Color(.29f,.28f,.25f,1):new Color(.18f,.17f,.23f,1);var edge=image.GetComponent<Outline>();if(edge==null)edge=image.gameObject.AddComponent<Outline>();edge.effectColor=chosen?Gold:Mint;edge.effectDistance=new Vector2(1,-1);edge.useGraphicAlpha=true;}
  var colors=target.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(1.12f,1.12f,1.08f,1);colors.pressedColor=new Color(.75f,.82f,.8f,1);colors.disabledColor=new Color(.52f,.52f,.52f,1);target.colors=colors;
  if(tone.label!=null){tone.label.enableAutoSizing=false;tone.label.fontSize=20;tone.label.enableWordWrapping=true;tone.label.color=chosen?Gold:Cream;}
 }
 public static void Frame(CustomUIWindow window){
  if(window==null)return;if(window.root!=null){var image=window.root.GetComponent<Image>();if(image!=null)image.color=new Color(.16f,.14f,.21f,1);}
  var frame=window.frame;if(frame==null)return;
  // Free drag: the workbench may be dragged partially (or fully) off-screen.
  // The native UIDragHandler clamps to keep 75% visible; disable that clamp so
  // the player's drag is never pulled back. Size scaling is handled separately.
  if(frame.dragHandle!=null)frame.dragHandle.ignoreClamp=true;
  else{var rootDrag=window.root==null?null:window.root.GetComponent<UIDragHandler>();if(rootDrag!=null)rootDrag.ignoreClamp=true;}
  if(frame.titleText!=null){frame.titleText.color=Cream;var parent=frame.titleText.transform.parent;var rect=parent as RectTransform;var image=parent==null?null:parent.GetComponent<Image>();if(image!=null&&parent.gameObject!=window.root&&rect!=null&&rect.rect.height>0&&rect.rect.height<=100){image.color=Mint;frame.titleText.color=new Color(.16f,.14f,.21f,1);}}
  if(frame.closeButton!=null){var r=frame.closeButton.GetComponent<RectTransform>();if(r!=null)r.sizeDelta=new Vector2(32,32);var layout=frame.closeButton.GetComponent<LayoutElement>();if(layout!=null){layout.minWidth=layout.preferredWidth=32;layout.minHeight=layout.preferredHeight=32;}}
 }
 void LateUpdate(){if(label!=null&&button!=null)label.color=button.interactable?(selected?Gold:Cream):new Color(.58f,.59f,.59f,1);}
}
