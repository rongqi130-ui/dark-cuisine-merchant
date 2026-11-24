using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static partial class DarkCuisineKitchen {
 internal const float BookWidth=1180, SheetWidth=1134, SheetHeight=606, PageWidth=567;
 internal static readonly Color BookInk=BookColor("#3c2b21"), BookMuted=BookColor("#65513e");
 internal static readonly Color BookPaper=BookColor("#ddcda8"), BookGold=BookColor("#d5b471");
 static CustomUIElement bookKind, heroIcon, pageCounter, bookHint, categoryPicker, previousPage, nextPage, bookPreviewLabel;
 static readonly List<CustomUIElement> bookMethods=new List<CustomUIElement>();
 static readonly List<CustomUIElement> busyControls=new List<CustomUIElement>();
 static readonly List<CustomUIElement> quickAmounts=new List<CustomUIElement>();
 static RectTransform amountControls;
 static string[] bookFamilies;
 static string bookActionStatus;
 static readonly int[] quickCounts={1,5,10};

 internal static Color BookColor(string hex){
  Color c;
  return ColorUtility.TryParseHtmlString(hex,out c)?c:Color.black;
 }

 internal static RectTransform Place(RectTransform rect,float x,float y,float width,float height){
  var layout=rect.GetComponent<LayoutElement>()??rect.gameObject.AddComponent<LayoutElement>();
  layout.ignoreLayout=true;
  rect.anchorMin=rect.anchorMax=new Vector2(0,1);
  rect.pivot=new Vector2(0,1);
  rect.anchoredPosition=new Vector2(x,-y);
  rect.sizeDelta=new Vector2(width,height);
  return rect;
 }

 internal static RectTransform BookBox(RectTransform parent,string name,float x,float y,float w,float h,Color color){
  var obj=new GameObject(name,typeof(RectTransform),typeof(Image));
  obj.transform.SetParent(parent,false);
  var image=obj.GetComponent<Image>();
  image.color=color;
  image.raycastTarget=false;
  return Place(obj.GetComponent<RectTransform>(),x,y,w,h);
 }

 internal static void BookPosition(CustomUIElement element,RectTransform parent,float x,float y,float w,float h){
  element.Rect.SetParent(parent,false);
  Place(element.Rect,x,y,w,h);
 }

 internal static void BookType(TMP_Text text,float size,Color color,TextAlignmentOptions align,bool wrap=false){
  if(text==null)return;
  var loader=FontLoader.Instance;
  if(loader!=null&&loader.simplifiedChineseFont!=null){
   text.font=loader.simplifiedChineseFont;
   text.fontSharedMaterial=text.font.material;
  }
  text.enableAutoSizing=false;
  text.fontSize=size;
  text.color=color;
  text.alignment=align;
  text.margin=Vector4.zero;
  text.enableWordWrapping=wrap;
  text.overflowMode=TextOverflowModes.Ellipsis;
  text.maxVisibleLines=text.maxVisibleCharacters=int.MaxValue;
 }

 internal static CustomUIElement BookLabel(CustomUIBuilder ui,RectTransform parent,string name,float x,float y,float w,float h,float size,Color color,TextAlignmentOptions align=TextAlignmentOptions.MidlineLeft,bool wrap=false){
  ui.AddLabel(name,null);
  var element=ui.Last;
  BookPosition(element,parent,x,y,w,h);
  BookType(element.text,size,color,align,wrap);
  return element;
 }

 internal static CustomUIElement BookImage(CustomUIBuilder ui,RectTransform parent,Sprite sprite,float x,float y,float w,float h){
  ui.AddImage(sprite,w,h,null);
  var element=ui.Last;
  BookPosition(element,parent,x,y,w,h);
  DarkCuisineUI.Image(element);
  return element;
 }

 internal static CustomUIElement BookButton(CustomUIBuilder ui,RectTransform parent,string name,Action action,float x,float y,float w,float h,bool paper,bool selected=false,bool primary=false){
  ui.AddButton(name,action,null);
  var element=ui.Last;
  BookPosition(element,parent,x,y,w,h);
  SkinBookButton(element,paper,selected,primary);
  return element;
 }

 internal static void SkinBookButton(CustomUIElement element,bool paper,bool selected=false,bool primary=false){
  var button=element.button;
  var title=button.GetComponentInChildren<TextMeshProUGUI>(true);
  var nativeTone=button.GetComponent<ButtonTextColor>();
  if(nativeTone!=null)nativeTone.enabled=false;
  var image=button.targetGraphic as Image;
  if(image!=null){
   image.sprite=null;
   image.type=Image.Type.Simple;
   image.color=Color.white;
   var line=image.GetComponent<Outline>()??image.gameObject.AddComponent<Outline>();
   line.effectDistance=new Vector2(1,-1);
   line.effectColor=BookColor(paper?(primary?"#563a31":selected?"#6c5037":"#9d805c"):selected?"#94bcb4":"#655c68");
  }
  var block=ColorBlock.defaultColorBlock;
  block.normalColor=BookColor(paper?(primary?"#78523b":selected?"#ac8e5c":"#d1bf98"):selected?"#404943":"#302b3a");
  block.selectedColor=block.normalColor;
  block.highlightedColor=Color.Lerp(block.normalColor,Color.white,.10f);
  block.pressedColor=Color.Lerp(block.normalColor,Color.black,.12f);
  block.disabledColor=BookColor(paper?"#c6b698":"#292530");
  block.fadeDuration=0;
  button.transition=Selectable.Transition.ColorTint;
  button.colors=block;
  if(title==null)return;
  var rect=title.rectTransform;
  var layout=rect.GetComponent<LayoutElement>()??rect.gameObject.AddComponent<LayoutElement>();
  layout.ignoreLayout=true;
  rect.anchorMin=Vector2.zero;
  rect.anchorMax=Vector2.one;
  rect.offsetMin=new Vector2(4,0);
  rect.offsetMax=new Vector2(-4,0);
  BookType(title,primary?18:17,paper?(primary&&button.interactable?BookColor("#f3e7c7"):BookInk):selected?BookColor("#e0b86d"):BookColor("#d0b98c"),TextAlignmentOptions.Center);
 }

 internal static RectTransform OpenBookFrame(CustomUIBuilder ui,out CustomUIWindow window,bool center=true){
  ui.UseMetaPrefabs(false);
  window=ui.GetWindow();
  ui.SetSize(BookWidth,866);
  if(center)ui.Center();
  DarkCuisineKitchenTone.Frame(window);
  var outer=window.root.GetComponent<Image>();
  if(outer!=null){outer.sprite=null;outer.type=Image.Type.Simple;outer.color=BookColor("#282330");}
  if(window.frame!=null&&window.frame.titleText!=null){
   var caption=window.frame.titleText;
   BookType(caption,20,BookGold,TextAlignmentOptions.MidlineLeft);
   var chrome=caption.transform.parent.GetComponent<Image>();
   if(chrome!=null&&chrome.gameObject!=window.root){chrome.sprite=null;chrome.type=Image.Type.Simple;chrome.color=BookColor("#3f3540");}
  }
  ui.BeginPanel(BookWidth-12,807,TextAnchor.UpperLeft,0,0,null);
  var content=ui.CurrentContainer;
  return content;
 }

 internal static RectTransform OpenBookPages(RectTransform content){
  BookBox(content,"Paper shadow",24,146,SheetWidth,SheetHeight,BookColor("#19151f"));
  var border=BookBox(content,"Book binding",20,141,SheetWidth,SheetHeight,BookColor("#886c50"));
  var sheet=BookBox(border,"Paper",3,3,SheetWidth-6,SheetHeight-6,BookPaper);
  BookBox(sheet,"Page seam",PageWidth-4,0,2,SheetHeight-6,BookColor("#b49c73"));
  return sheet;
 }

 static void Build(){
  // 切页时旧窗口仍存活，先把玩家手动拖动后的位置保存到共享字段；真正首次打开（workbenchPosition==null）则保持居中。
  if(window!=null&&window.IsAlive&&window.Rect!=null)workbenchPosition=window.Rect.anchoredPosition;
  if(window!=null&&window.IsAlive)window.Close();
  bookMethods.Clear();
  busyControls.Clear();
  quickAmounts.Clear();
  ingredientRows.Clear();
  bookActionStatus=null;
  bookFamilies=Array.FindAll(families,group=>dishes.Exists(dish=>Family(dish)==group));
  var ui=CustomUIManager.Instance.CreateWindow("dc_kitchen_new","料理工作台",ModId,null,CustomUIManager.Style.Meta);
  var content=OpenBookFrame(ui,out window,center:workbenchPosition==null);
  content.gameObject.AddComponent<DarkCuisineBookStockRefresh>();
  var background=content.GetComponent<Image>();
  if(background!=null)background.color=Color.clear;

  BookButton(ui,content,"常规制作",()=>{},20,8,118,42,false,true);
  busyControls.Add(BookButton(ui,content,"料理研发",()=>{if(!Busy())DarkCuisineLaboratoryUI.Open(station,false);},146,8,118,42,false));
  busyControls.Add(BookButton(ui,content,"研发图鉴",()=>{if(!Busy())DarkCuisineLaboratoryUI.Open(station,true);},272,8,118,42,false));
  progress=BookLabel(ui,content,"",520,8,626,42,13,BookColor("#c2bbb7"),TextAlignmentOptions.MidlineRight);
  BookBox(content,"Tab rule",0,62,BookWidth-12,1,BookColor("#5b505b"));

  ui.AddDropdown(bookFamilies,Math.Max(0,Array.IndexOf(bookFamilies,family)),i=>{
   if(!Busy()&&i>=0&&i<bookFamilies.Length)ChooseFamily(bookFamilies[i]);
  },null);
  categoryPicker=ui.Last;
  BookPosition(categoryPicker,content,20,83,140,42);
  DarkCuisineBookDropdown.Apply(categoryPicker.dropdown);
  previousPage=BookButton(ui,content,"← 上一道",()=>FlipPage(-1),172,83,112,42,false);
  nextPage=BookButton(ui,content,"下一道 →",()=>FlipPage(1),296,83,112,42,false);
  pageCounter=BookLabel(ui,content,"",920,83,230,42,14,BookColor("#c7c0b2"),TextAlignmentOptions.MidlineRight);

  var sheet=OpenBookPages(content);
  const float left=24,right=PageWidth+22,pageContent=514;
  BookBox(sheet,"Recipe portrait border",left,24,100,100,BookColor("#b09770"));
  BookBox(sheet,"Recipe portrait ground",left+1,25,98,98,BookColor("#ccb88f"));
  heroIcon=BookImage(ui,sheet,Icon(selected.output),left+18,42,64,64);
  title=BookLabel(ui,sheet,"",left,143,pageContent,34,23,BookInk);
  bookKind=BookLabel(ui,sheet,"",left,176,pageContent,28,14,BookMuted);
  BookLabel(ui,sheet,"选择做法",left,224,pageContent,25,17,BookInk);
  int methodCount=1;
  foreach(var dish in dishes)methodCount=Math.Max(methodCount,Methods(dish).Count);
  for(int i=0;i<methodCount;i++){
   int index=i;
   bookMethods.Add(BookButton(ui,sheet,"",()=>{var options=Methods(selected);if(index<options.Count)Select(options[index]);},left,258,120,42,true));
  }
  bookPreviewLabel=BookLabel(ui,sheet,"",left+12,323,pageContent-24,26,13,BookInk);
  preview=BookImage(ui,sheet,Icon(selected.output),left+(pageContent-136)/2,400,136,136);
  feedback=preview.Rect.gameObject.AddComponent<DarkCuisineCookingFeedback>();
  details=BookLabel(ui,sheet,"",left,547,pageContent,43,14,BookMuted,TextAlignmentOptions.TopLeft,true);

  BookLabel(ui,sheet,"所需食材",right,30,228,36,13,BookMuted);
  BookLabel(ui,sheet,"本次用量 / 可用库存",right+228,30,286,36,13,BookMuted,TextAlignmentOptions.MidlineRight);
  BookBox(sheet,"Table header rule",right,66,pageContent,1,BookColor("#b59d75"));
  for(int i=0;i<6;i++){
   var row=BookBox(sheet,"Ingredient row",right,67+i*42,pageContent,42,Color.clear);
   BookBox(row,"Ingredient rule",0,41,pageContent,1,BookColor("#b59d75"));
   var label=BookLabel(ui,row,"",0,0,315,41,15,BookInk);
   var count=BookLabel(ui,row,"",315,0,199,41,15,BookInk,TextAlignmentOptions.MidlineRight);
   ingredientRows.Add(new IngredientView{container=row,label=label,count=count});
  }
  amountControls=BookBox(sheet,"Quantity and production",right,210,pageContent,210,Color.clear);
  BookLabel(ui,amountControls,"制作份数",0,0,180,42,17,BookInk);
  busyControls.Add(BookButton(ui,amountControls,"−",()=>Change(-1),350,0,42,42,true));
  amount=BookLabel(ui,amountControls,"1 份",397,0,70,42,17,BookInk,TextAlignmentOptions.Center);
  busyControls.Add(BookButton(ui,amountControls,"＋",()=>Change(1),472,0,42,42,true));
  for(int i=0;i<4;i++){
   int count=i==3?0:quickCounts[i];
   string label=count==0?"最多":count+" 份";
   var button=BookButton(ui,amountControls,label,()=>{if(count==0)Maximum();else SetQuantity(count);},i*130,54,124,42,true);
   quickAmounts.Add(button);
   busyControls.Add(button);
  }
  craftButton=BookButton(ui,amountControls,"开始制作",Craft,0,112,pageContent,50,true,primary:true);
  bookHint=BookLabel(ui,amountControls,"",0,171,pageContent,25,13,BookMuted);

  BookBox(content,"Footer rule",20,763,SheetWidth,1,BookColor("#65565d"));
  notice=BookLabel(ui,content,"",20,775,760,28,15,BookColor("#d0b27a"));
  recovery=BookButton(ui,content,"取回暂存材料",Legacy,792,772,173,34,false);
  recommendation=BookButton(ui,content,"推荐菜谱",Recommend,977,772,177,34,false);
  ui.End();
  Refresh();
  ui.Show();
  DarkCuisineUI.FitWindow(window,0,allowFreeDrag:true);
  // 切页时恢复玩家手动拖动后的窗口位置；自由拖拽模式下 FitWindow 不再钳制坐标，这里直接还原原始位置。
  if(workbenchPosition!=null&&window!=null&&window.IsAlive)window.SetPosition(workbenchPosition.Value);
 }

 static List<Dish> BookRecipes(){
  return dishes.FindAll(d=>Family(d)==family&&RecipeRoot(d.output)==d.output);
 }

 static void FlipPage(int direction){
  if(Busy()||selected==null)return;
  var recipes=BookRecipes();
  if(recipes.Count<2)return;
  int current=recipes.FindIndex(d=>d.output==RecipeRoot(selected.output));
  ChooseRecipe(recipes[(Math.Max(0,current)+direction+recipes.Count)%recipes.Count]);
 }

 static void ShowBurgerStage(string stage){
  if(bookPreviewLabel!=null&&bookPreviewLabel.IsAlive)bookPreviewLabel.SetText(stage);
  if(notice!=null&&notice.IsAlive)notice.SetText(stage+" · 本批 "+quantity+" 份");
 }

 static void RefreshBookNavigation(){
  if(selected==null)return;
  var recipes=BookRecipes();
  int index=recipes.FindIndex(d=>d.output==RecipeRoot(selected.output));
  pageCounter.SetText("第 "+(index+1)+" / "+recipes.Count+" 道");
  var dropdown=categoryPicker.dropdown;
  dropdown.SetValueWithoutNotify(Math.Max(0,Array.IndexOf(bookFamilies,family)));
  dropdown.interactable=!Busy();
  DarkCuisineUI.Enabled(previousPage,!Busy()&&recipes.Count>1);
  DarkCuisineUI.Enabled(nextPage,!Busy()&&recipes.Count>1);
  foreach(var control in busyControls)DarkCuisineUI.Enabled(control,!Busy());
  title.SetText(selected.name);
  bookKind.SetText(selected.category+" · "+selected.process);
  heroIcon.SetSprite(Icon(selected.output));
  bookPreviewLabel.SetText(selected.process+(Busy()?" · 加工中":feedback!=null&&feedback.BurgerServed?" · 已装盘":" · 待制作"));
  var options=Methods(selected);
  float width=(514-8*(options.Count-1))/(float)Math.Max(1,options.Count);
  for(int i=0;i<bookMethods.Count;i++){
   var button=bookMethods[i];
   button.SetVisible(i<options.Count);
   if(i>=options.Count)continue;
   Place(button.Rect,24+i*(width+8),258,width,42);
   button.SetText(options[i].process);
   DarkCuisineUI.Enabled(button,!Busy());
   SkinBookButton(button,true,selected.output==options[i].output);
  }
  for(int i=0;i<quickAmounts.Count;i++)
   SkinBookButton(quickAmounts[i],true,i<quickCounts.Length&&quantity==quickCounts[i]);
 }
}

// Inventory can change while the workbench is visible. Refresh only the stock
// section; keep the current page, selection, artwork and transaction feedback.
public sealed class DarkCuisineBookStockRefresh:MonoBehaviour {
 float nextRefresh;
 void OnEnable(){nextRefresh=Time.unscaledTime+.5f;}
 void Update(){
  if(Time.unscaledTime<nextRefresh)return;
  nextRefresh=Time.unscaledTime+.5f;
  DarkCuisineKitchen.RefreshVisibleBookStock();
 }
}
