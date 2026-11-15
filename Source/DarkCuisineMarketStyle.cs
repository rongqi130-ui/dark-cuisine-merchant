using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Scoped to the supplier window; does not recolour vanilla or other mods.
public static class DarkCuisineMarketStyle {
 public static void Paint(Button button){
  if(button==null)return;
  var image=button.targetGraphic as Image;if(image==null)image=button.GetComponent<Image>();
  if(image!=null){image.sprite=null;image.type=Image.Type.Simple;image.color=new Color(.48f,.22f,.13f,1f);}
  var colors=button.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(1f,.9f,.78f,1f);colors.pressedColor=new Color(.72f,.65f,.58f,1f);colors.disabledColor=new Color(.55f,.55f,.55f,1f);button.colors=colors;
  var text=button.GetComponentInChildren<TextMeshProUGUI>(true);if(text!=null){text.color=new Color(1f,.93f,.8f,1f);text.enableAutoSizing=false;text.fontSize=19f;text.enableWordWrapping=false;var keeper=button.GetComponent<DarkCuisineMarketButtonText>();if(keeper==null)keeper=button.gameObject.AddComponent<DarkCuisineMarketButtonText>();keeper.label=text;keeper.button=button;}
 }
 public static bool IsCategoryTab(string name){return name=="tab_肉类"||name=="tab_蔬果"||name=="tab_主食"||name=="tab_调味"||name=="tab_饮品"||name=="tab_器具";}
 public static void Categories(RectTransform root){
  if(root==null)return;
  foreach(var button in root.GetComponentsInChildren<Button>(true)){
   if(button==null)continue;var node=button.transform;
   while(node!=null&&node!=root&&!IsCategoryTab(node.gameObject.name))node=node.parent;
   if(node==null||node==root)continue;
   var e=node.GetComponent<LayoutElement>();if(e==null)e=node.gameObject.AddComponent<LayoutElement>();
   e.minWidth=76f;e.preferredWidth=76f;e.flexibleWidth=0;e.minHeight=42f;e.preferredHeight=42f;e.flexibleHeight=0;Paint(button);
  }
 }
}

// Native hover handlers also tint labels. Keep this correction local to our buttons.
public class DarkCuisineMarketButtonText:MonoBehaviour {
 public TextMeshProUGUI label;public Button button;
 void LateUpdate(){if(label!=null&&button!=null)label.color=button.interactable?new Color(1f,.93f,.8f,1f):new Color(.65f,.61f,.55f,1f);}
}
