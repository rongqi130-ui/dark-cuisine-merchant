using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using static DarkCuisineKitchen;
using UnityEngine;

// A page of the existing workbench, not a new world item or inventory.
public static class DarkCuisineLaboratoryUI {
 static GameItem table;static CustomUIWindow window;static CustomUIElement notice,start,preview,resultName,resultDetail,unknownMark,feedbackTitle;static DarkCuisineCookingFeedback effect;
 static string main="rat",aux="mushroom",method="boil",request;static int generation,view,bookIndex;static bool confirmed,executing,book;
 static DarkCuisineExperiments.Result result;
 const float Left=24,Right=PageWidth+22,Width=514;
 static readonly List<Selectable> interactive=new List<Selectable>();
 static readonly List<StockRow> stockRows=new List<StockRow>();
 static readonly Dictionary<string,CustomUIElement> methodButtons=new Dictionary<string,CustomUIElement>();
 static TMP_Dropdown mainPicker,auxPicker;
 static CustomUIElement produce;
 static string activeProduct,shownOutput;
 static readonly Color Rule=BookColor("#b59d75"),Missing=BookColor("#8b352b"),ResultPaper=BookColor("#d4bf95");
 sealed class StockRow {
  public string key;
  public int need;
  public int available=-1;
  public RectTransform root;
  public CustomUIElement name,amount;
 }
 static bool Busy {get{return executing||effect!=null&&effect.Playing;}}
 static bool Valid(int epoch){return epoch==view&&generation==DarkCuisineExperiments.Generation&&window!=null&&window.IsAlive&&window.IsVisible&&table!=null&&GeneralHelper.IsItemOwned(table);}
 public static void Close(){unchecked{view++;}if(effect!=null)effect.Cancel();effect=null;if(window!=null&&window.IsAlive&&window.Rect!=null)workbenchPosition=window.Rect.anchoredPosition;if(window!=null&&window.IsAlive)window.Close();window=null;table=null;}
 public static bool Open(GameItem station,bool encyclopedia){
  if(Busy||DarkCuisineKitchen.IsProducing||station==null||station.identifier!="dc_kitchen_station"||!GeneralHelper.IsItemOwned(station)||CustomUIManager.Instance==null)return false;
  Close();DarkCuisineKitchen.CloseForLaboratory();table=station;generation=DarkCuisineExperiments.Generation;book=encyclopedia;request=DarkCuisineExperiments.NewRequest();result=null;confirmed=false;Build();return true;
 }
 static void Select(string slot,string value){
  if(slot=="main")main=value;
  else if(slot=="aux")aux=value;
  else method=value;
  ResetExperimentDraft();
  RefreshExperiment();
 }

 static void ResetExperimentDraft(){
  confirmed=false;
  request=DarkCuisineExperiments.NewRequest();
  result=null;
 }

 static CustomUIElement Label(CustomUIBuilder ui,RectTransform parent,string text,float x,float y,float w,float h,float size,Color color,bool wrap=false){
  return BookLabel(ui,parent,text,x,y,w,h,size,color,wrap?TextAlignmentOptions.TopLeft:TextAlignmentOptions.MidlineLeft,wrap);
 }

 static CustomUIElement ActionButton(CustomUIBuilder ui,RectTransform parent,string text,Action action,float x,float y,float w,float h,bool paper=true,bool selected=false,bool primary=false){
  int epoch=view;
  var button=BookButton(ui,parent,text,()=>{if(!Busy&&Valid(epoch))action();},x,y,w,h,paper,selected,primary);
  interactive.Add(button.button);
  return button;
 }

 static void Build(){
  // 切页时旧窗口仍存活，先把玩家手动拖动后的位置保存到共享字段；真正首次打开（workbenchPosition==null）则居中。
  if(window!=null&&window.IsAlive&&window.Rect!=null)workbenchPosition=window.Rect.anchoredPosition;
  if(window!=null&&window.IsAlive)window.Close();
  unchecked{view++;}
  effect=null;
  mainPicker=auxPicker=null;
  interactive.Clear();
  stockRows.Clear();
  methodButtons.Clear();

  var ui=CustomUIManager.Instance.CreateWindow("dc_laboratory","料理工作台",DarkCuisineExperiments.Mod,null,CustomUIManager.Style.Meta);
  var content=OpenBookFrame(ui,out window,center:workbenchPosition==null);
  ActionButton(ui,content,"常规制作",()=>{var saved=table;Close();DarkCuisineKitchen.Open(saved,true);},20,8,118,42,false);
  ActionButton(ui,content,"料理研发",()=>{if(book){book=false;Build();}},146,8,118,42,false,!book);
  ActionButton(ui,content,"研发图鉴",()=>{if(!book){book=true;Build();}},272,8,118,42,false,book);
  BookBox(content,"Tab rule",0,62,BookWidth-12,1,BookColor("#5b505b"));
  BookBox(content,"Footer rule",20,763,SheetWidth,1,BookColor("#65565d"));
  var sheet=OpenBookPages(content);
  if(book)Book(ui,content,sheet);
  else Experiment(ui,content,sheet);
  ui.End();
  ui.Show();
  DarkCuisineUI.FitWindow(window,0,allowFreeDrag:true);
  // 切页时恢复玩家手动拖动后的窗口位置；自由拖拽模式下 FitWindow 不再钳制坐标，这里直接还原原始位置。
  if(workbenchPosition!=null&&window!=null&&window.IsAlive)window.SetPosition(workbenchPosition.Value);
 }

 static string IngredientOption(DarkCuisineExperiments.Ingredient ingredient){
  return ingredient.name+"  ·  库存 "+MaterialCount(ingredient.key);
 }

 static TMP_Dropdown IngredientPicker(CustomUIBuilder ui,RectTransform page,DarkCuisineExperiments.Ingredient[] ingredients,string key,string slot,float x,float y,float width){
  int epoch=view;
  int index=Math.Max(0,Array.FindIndex(ingredients,x=>x.key==key));
  ui.AddDropdown(Array.ConvertAll(ingredients,IngredientOption),index,choice=>{
   if(!Busy&&Valid(epoch)&&choice>=0&&choice<ingredients.Length)Select(slot,ingredients[choice].key);
  },null);
  var picker=ui.Last;
  BookPosition(picker,page,x,y,width,46);
  DarkCuisineBookDropdown.Apply(picker.dropdown,onPaper:true);
  interactive.Add(picker.dropdown);
  return picker.dropdown;
 }

 static void Experiment(CustomUIBuilder ui,RectTransform frame,RectTransform page){
  Label(ui,frame,"料理研发  ·  每次实验投入一组材料",20,83,SheetWidth,42,15,BookGold);
  Label(ui,page,"实验配方",Left,24,Width,42,23,BookInk);
  const float pickerGap=12,pickerWidth=(Width-pickerGap)/2;
  float auxX=Left+pickerWidth+pickerGap;
  Label(ui,page,"主食材",Left,91,pickerWidth,30,17,BookInk);
  mainPicker=IngredientPicker(ui,page,DarkCuisineExperiments.Mains,main,"main",Left,124,pickerWidth);
  Label(ui,page,"辅助食材",auxX,91,pickerWidth,30,17,BookInk);
  auxPicker=IngredientPicker(ui,page,DarkCuisineExperiments.Auxiliaries,aux,"aux",auxX,124,pickerWidth);
  Label(ui,page,"加工工艺",Left,198,Width,30,17,BookInk);
  var methods=DarkCuisineExperiments.Methods;
  float buttonWidth=(Width-8*(methods.Length-1))/methods.Length;
  for(int i=0;i<methods.Length;i++){
   string choice=methods[i];
   methodButtons.Add(choice,ActionButton(ui,page,DarkCuisineExperiments.Process(choice),()=>{
    if(method!=choice)Select("method",choice);
   },Left+i*(buttonWidth+8),232,buttonWidth,44,true,method==choice));
  }
  BookBox(page,"Lab rules rule",Left,316,Width,1,Rule);
  Label(ui,page,"实验规则",Left,330,Width,35,17,BookInk);
  Label(ui,page,"水煮另需满瓶净水 ×1。",Left,375,Width,33,15,BookMuted);
  Label(ui,page,"材料与工艺符合有效配方即可研发成功。",Left,411,Width,33,15,BookMuted);
  Label(ui,page,"无效配方会得到不可名状的料理。",Left,447,Width,40,15,BookMuted,true);

  BookBox(page,"Lab portrait border",Right,26,106,106,Rule);
  BookBox(page,"Lab portrait paper",Right+1,27,104,104,ResultPaper);
  unknownMark=BookLabel(ui,page,"?",Right,26,106,106,30,BookMuted,TextAlignmentOptions.Center);
  preview=BookImage(ui,page,null,Right+11,37,84,84);
  effect=preview.Rect.gameObject.AddComponent<DarkCuisineCookingFeedback>();
  resultName=Label(ui,page,"",Right+122,31,Width-122,40,23,BookInk);
  resultDetail=Label(ui,page,"",Right+122,81,Width-122,51,14,BookMuted,true);

  Label(ui,page,"本次投入",Right,164,Width,32,17,BookInk);
  BookLabel(ui,page,"投入数量 / 可用库存",Right+238,164,Width-238,32,13,BookMuted,TextAlignmentOptions.MidlineRight);
  BookBox(page,"Lab material header",Right,197,Width,1,Rule);
  int slots=DarkCuisineExperiments.Needs(main,aux,"boil").Length;
  for(int i=0;i<slots;i++){
   var row=BookBox(page,"Lab input row",Right,198+i*42,Width,42,Color.clear);
   var name=Label(ui,row,"",0,0,330,41,15,BookInk);
   var amount=BookLabel(ui,row,"",330,0,Width-330,41,15,BookInk,TextAlignmentOptions.MidlineRight);
   BookBox(row,"Lab material rule",0,41,Width,1,Rule);
   stockRows.Add(new StockRow{root=row,name=name,amount=amount});
  }
  start=ActionButton(ui,page,"开始实验",BeginExperiment,Right,341,Width,50,true,primary:true);
  produce=ActionButton(ui,page,"前往常规量产",()=>OpenProduction(activeProduct),Right,402,Width,42);
  BookBox(page,"Lab feedback rule",Right,470,Width,1,Rule);
  feedbackTitle=Label(ui,page,"",Right,480,Width,34,17,BookInk);
  notice=Label(ui,page,"",Right,521,Width,57,15,BookInk,true);
  shownOutput=null;
  RefreshExperiment();
  frame.gameObject.AddComponent<DarkCuisineLaboratoryStockRefresh>();
 }

 static void RefreshExperiment(){
  var definition=DarkCuisineExperiments.Combination(main,aux,method);
  var needs=definition==null?DarkCuisineExperiments.Needs(main,aux,method):definition.needs;
  var counts=new Dictionary<string,int>();
  if(needs!=null)foreach(string key in needs){
   int n;
   counts.TryGetValue(key,out n);
   counts[key]=n+1;
  }
  foreach(var row in stockRows){
   row.key=null;
   row.root.gameObject.SetActive(false);
  }
  int index=0;
  foreach(var need in counts){
   var row=stockRows[index++];
   row.key=need.Key;
   row.need=need.Value;
   row.available=-1;
   row.name.SetText(DarkCuisineRecipes.Name(need.Key));
   row.root.gameObject.SetActive(true);
  }
  foreach(var button in methodButtons)SkinBookButton(button.Value,true,method==button.Key);
  RefreshOutcome(definition);
 }

 static void RefreshOutcome(DarkCuisineExperiments.Definition definition){
  bool known=definition!=null&&DarkCuisineExperiments.Unlocked(definition.id);
  bool completed=result!=null&&!result.technical&&!result.duplicate;
  string output=completed?result.output:known?definition.item:null;
  if(shownOutput!=output){
   shownOutput=output;
   preview.SetSprite(output==null?null:Icon(output));
  }
  bool hasImage=output!=null&&preview.image!=null&&preview.image.sprite!=null;
  if(preview.image!=null)preview.image.enabled=hasImage;
  unknownMark.Rect.gameObject.SetActive(!hasImage);
  resultName.SetText(DarkCuisineExperiments.FoodName(output)??"尚未发现的结果");
  resultDetail.SetText(completed&&!result.success?"实验产物 · 无法稳定融合":known?definition.kind+" · "+DarkCuisineExperiments.Process(method)+"\n配方已解锁，可前往常规制作。":"实验成功后可查看成品并解锁配方。");
  feedbackTitle.SetText(Busy?"实验进行中":completed?(result.success?"实验成功":"实验失败"):result!=null?"实验记录":confirmed?"确认投入":"准备实验");
  feedbackTitle.SetTextColor(!Busy&&completed&&!result.success?Missing:BookInk);
  notice.SetText(Busy?"正在处理本次投入，请稍候。":result?.message??(confirmed?"未知组合可能失败。普通失败仍会消耗本组材料。":"核对本次投入后开始实验。"));
  start.SetText(Busy?"实验进行中…":StartLabel());
  activeProduct=completed&&result.success?result.output:known?definition.item:null;
  foreach(var control in interactive)control.interactable=!Busy;
  DarkCuisineUI.Enabled(produce,!Busy&&activeProduct!=null&&DarkCuisineExperiments.Unlocked(activeProduct));
  RefreshPicker(mainPicker,DarkCuisineExperiments.Mains);
  RefreshPicker(auxPicker,DarkCuisineExperiments.Auxiliaries);
  UpdateStock(stockRows[0].key!=null);
 }

 static string StartLabel(){
  if(result!=null)return result.technical?"重试本次实验":"准备下一次实验";
  return confirmed?"确认投入并实验":"开始实验";
 }

 static void BeginExperiment(){
  if(result!=null&&!result.technical){
   result=null;
   confirmed=false;
   request=DarkCuisineExperiments.NewRequest();
   RefreshOutcome(DarkCuisineExperiments.Combination(main,aux,method));
   return;
  }
  if(!UpdateStock(stockRows[0].key!=null)){
   notice.SetText("材料不足，请补齐上方标记的食材。");
   return;
  }
  var definition=DarkCuisineExperiments.Combination(main,aux,method);
  if((definition==null||!DarkCuisineExperiments.Unlocked(definition.id))&&!confirmed){
   confirmed=true;
   RefreshOutcome(definition);
   return;
  }
  Run();
 }

 static void OpenProduction(string product){
  if(product==null||!DarkCuisineExperiments.Unlocked(product))return;
  var saved=table;
  Close();
  DarkCuisineKitchen.OpenProduction(saved,product);
 }

 static void OpenResearchFromBook(string recipeId,CustomUIElement status){
  var definition=DarkCuisineExperiments.Find(recipeId);
  var primary=definition==null?null:Array.Find(DarkCuisineExperiments.Mains,item=>item.item==definition.mainItem);
  var secondary=definition==null?null:Array.Find(DarkCuisineExperiments.Auxiliaries,item=>item.item==definition.auxItem);
  if(!HasResearchMaterials(definition)||primary==null||secondary==null||
     Array.IndexOf(DarkCuisineExperiments.Methods,definition.method)<0||
     DarkCuisineExperiments.Combination(primary.key,secondary.key,definition.method)!=definition){
   status.SetText("此配方数据不完整，暂时无法开始研发。");
   return;
  }
  if(!DarkCuisineExperiments.Unlocked(definition.id)){
   status.SetText("此配方当前未解锁。");
   return;
  }
  main=primary.key;
  aux=secondary.key;
  method=definition.method;
  ResetExperimentDraft();
  book=false;
  Build();
 }

 static bool HasResearchMaterials(DarkCuisineExperiments.Definition definition){
  return definition?.needs!=null&&definition.needs.Length>0&&!Array.Exists(definition.needs,string.IsNullOrWhiteSpace);
 }

 static bool UpdateStock(bool enough){
  foreach(var row in stockRows){
   if(row.key==null)continue;
   int available=MaterialCount(row.key),missing=Math.Max(0,row.need-available);
   if(row.available!=available){
    row.available=available;
    row.amount.SetText(row.need+" / "+available+(missing>0?" · 缺 "+missing:""));
    row.amount.SetTextColor(missing>0?Missing:BookInk);
   }
   if(missing>0)enough=false;
  }
  DarkCuisineUI.Enabled(start,!Busy&&(enough||result!=null&&!result.technical));
  SkinBookButton(start,true,primary:true);
  return enough;
 }

 static void RefreshPicker(TMP_Dropdown picker,DarkCuisineExperiments.Ingredient[] ingredients){
  if(picker==null||picker.IsExpanded)return;
  bool changed=false;
  for(int i=0;i<ingredients.Length;i++){
   string text=IngredientOption(ingredients[i]);
   if(picker.options[i].text==text)continue;
   picker.options[i].text=text;
   changed=true;
  }
  if(changed)picker.RefreshShownValue();
 }

 internal static void RefreshVisibleStock(){
  if(book||Busy||!Valid(view))return;
  RefreshPicker(mainPicker,DarkCuisineExperiments.Mains);
  RefreshPicker(auxPicker,DarkCuisineExperiments.Auxiliaries);
  UpdateStock(stockRows[0].key!=null);
 }
 static void Run(){
  if(Busy)return;
  executing=true;
  try{result=DarkCuisineExperiments.Run(main,aux,method,request,confirmed,DarkCuisineExperiments.Force.None,generation);}
  finally{executing=false;}
  var definition=DarkCuisineExperiments.Combination(main,aux,method);
  RefreshOutcome(definition);
  if(result.technical||result.duplicate||effect==null)return;
  int epoch=view;
  try{
   effect.Play(DarkCuisineExperiments.Process(method),result.newDiscovery,()=>{if(Valid(epoch))RefreshOutcome(definition);});
   RefreshOutcome(definition);
  }catch(Exception e){
   effect.Cancel();
   Debug.LogWarning("[DarkCuisine] Research animation: "+e.Message);
   RefreshOutcome(definition);
  }
 }
 static Sprite Icon(string output){GameItem sample=null;try{if(output==null)output="dc_kitchen_station";sample=ItemSpawner.Spawn(output);if(sample==null)return null;return sample.useSpriteFromMod?CustomUIManager.Instance.GetModSprite(sample.spriteAtlasPath,sample.spritePath):RenderHandler.LoadFromAtlas(sample.spriteAtlasPath,sample.spritePath);}catch(Exception e){Debug.LogWarning("[DarkCuisine] Research preview: "+e.Message);return null;}finally{if(sample!=null&&sample.parentInventory==null)sample.Destroy();}}
 static void Book(CustomUIBuilder ui,RectTransform frame,RectTransform page){
  var state=DarkCuisineExperiments.Read();
  var definitions=DarkCuisineExperiments.Definitions;
  var records=Array.ConvertAll(definitions,d=>state?.entries.Find(entry=>entry.id==d.id));
  int unlocked=Array.FindAll(records,entry=>entry!=null&&entry.unlocked).Length;
  Label(ui,page,"研发图鉴",Left,24,Width-130,42,23,BookInk);
  BookLabel(ui,page,"已发现 "+unlocked+" / "+definitions.Length,Left,24,Width,42,15,BookMuted,TextAlignmentOptions.MidlineRight);
  BookBox(page,"Discovery track",Left,76,Width,4,Rule);
  BookBox(page,"Discovery progress",Left,76,Width*unlocked/Mathf.Max(1,definitions.Length),4,BookMuted);

  const int step=56,visibleHeight=433;
  var catalog=BookScroll(page,"Research catalog",Left,144,Width,visibleHeight,definitions.Length*step,out var catalogScroll);
  var entries=new CustomUIElement[definitions.Length];
  var sprites=new Sprite[definitions.Length];
  var found=Array.ConvertAll(records,entry=>entry!=null&&entry.unlocked);
  var filterButtons=new CustomUIElement[3];
  string[] filters={"全部","已发现","未发现"};
  int filter=0;
  var empty=Label(ui,page,"此分类暂无配方。",Left,158,Width,36,15,BookMuted);
  bookIndex=Math.Max(0,Math.Min(bookIndex,definitions.Length-1));

  BookBox(page,"Entry portrait frame",Right,26,106,106,Rule);
  BookBox(page,"Entry portrait paper",Right+1,27,104,104,ResultPaper);
  var unknown=BookLabel(ui,page,"?",Right,26,106,106,30,BookMuted,TextAlignmentOptions.Center);
  var portrait=BookImage(ui,page,null,Right+11,37,84,84);
  var title=Label(ui,page,"",Right+122,31,Width-122,40,23,BookInk);
  var status=Label(ui,page,"",Right+122,79,Width-122,30,15,BookMuted);
  var stats=BookBox(page,"Discovery statistics",Right,149,Width,65,Color.clear);
  var values=new CustomUIElement[3];
  string[] labels={"发现日期","成功次数","失败次数"};
  float column=(Width-16)/3;
  for(int i=0;i<labels.Length;i++){
   float x=i*(column+8);
   BookBox(stats,"Statistic rule",x,0,column,1,Rule);
   Label(ui,stats,labels[i],x,7,column,23,13,BookMuted);
   values[i]=Label(ui,stats,"",x,33,column,28,17,BookInk);
  }
  BookBox(page,"Entry detail rule",Right,224,Width,1,Rule);
  var materialsTitle=Label(ui,page,"配方用料",Right,231,Width,27,16,BookInk);
  var materials=Label(ui,page,"",Right,264,Width,37,15,BookInk,true);
  var descriptionTitle=Label(ui,page,"料理简介",Right,308,Width,26,16,BookInk);
  var description=Label(ui,page,"",Right,339,Width,72,15,BookMuted,true);
  const float actionWidth=(Width-8)/2;
  var research=ActionButton(ui,page,"用此配方开始研发",()=>{
   if(bookIndex>=0)OpenResearchFromBook(definitions[bookIndex].id,status);
  },Right,535,actionWidth,44,true);
  var production=ActionButton(ui,page,"前往常规量产",()=>{if(bookIndex>=0)OpenProduction(definitions[bookIndex].item);},Right,535,Width,44,true,primary:true);

  void ShowEntry(){
   var selected=bookIndex>=0?definitions[bookIndex]:null;
   var record=bookIndex>=0?records[bookIndex]:null;
   bool known=bookIndex>=0&&found[bookIndex];
   title.SetText(selected==null?"暂无条目":known?selected.name:"未发现条目 "+(bookIndex+1));
   status.SetText(selected==null?"":known?selected.kind+"  ·  "+DarkCuisineExperiments.Process(selected.method):"待研究");
   stats.gameObject.SetActive(known);
   materialsTitle.Rect.gameObject.SetActive(known);
   materials.Rect.gameObject.SetActive(known);
   descriptionTitle.SetText(known?"料理简介":"研发线索");
   if(known){
    values[0].SetText(record.discovered<0?"未记录":"第 "+record.discovered+" 天");
    values[1].SetText(record.successes.ToString());
    values[2].SetText(record.failures.ToString());
    materials.SetText(HasResearchMaterials(selected)
     ?string.Join("  ·  ",Array.ConvertAll(selected.needs,key=>DarkCuisineRecipes.Name(key)+" ×1"))
     :"此配方的用料记录暂不可用。");
    string effectText=selected.dependency?"具有依赖效果。":selected.risk>0?"销售可能带来食品风险。":"正常料理不会增加食品风险。";
    description.SetText(selected.hint+"\n"+effectText+(record.developerUnlocked?"  此条曾由 F9 解锁。":""));
   }else{
    string hint=selected==null?"请切换筛选条件。":"首次研发成功后可查看配方。";
    if(record!=null&&record.failures>0)hint=selected.hint+"\n失败 "+record.failures+" 次。";
    description.SetText(hint);
   }
   Place(descriptionTitle.Rect,Right,known?308:157,Width,26);
   Place(description.Rect,Right,known?339:188,Width,72);
   var sprite=known?sprites[bookIndex]:null;
   portrait.SetSprite(sprite);
   portrait.image.enabled=sprite!=null;
   unknown.Rect.gameObject.SetActive(sprite==null);
   research.Rect.gameObject.SetActive(known);
   DarkCuisineUI.Enabled(research,known);
   Place(production.Rect,known?Right+actionWidth+8:Right,535,known?actionWidth:Width,44);
   DarkCuisineUI.Enabled(production,known);
   SkinBookButton(production,true,primary:true);
  }

  for(int i=0;i<definitions.Length;i++){
   int index=i;
   var definition=definitions[i];
   bool known=found[i];
   sprites[i]=known?Icon(definition.item):null;
   entries[i]=ActionButton(ui,catalog,"",()=>{
    if(index==bookIndex)return;
    SkinBookButton(entries[bookIndex],true);
    bookIndex=index;
    SkinBookButton(entries[bookIndex],true,selected:true);
    ShowEntry();
   },1,1+i*step,Width-22,48,true,i==bookIndex);
   var row=entries[i].Rect;
   if(sprites[i]!=null){
    var icon=BookImage(ui,row,sprites[i],10,6,36,36);
    icon.image.raycastTarget=false;
   }else{
    Label(ui,row,known?"":"◇",16,0,30,48,16,BookMuted).text.raycastTarget=false;
   }
   Label(ui,row,known?definition.name:"未发现条目 "+(i+1),56,0,310,48,17,BookInk).text.raycastTarget=false;
   BookLabel(ui,row,known?DarkCuisineExperiments.Process(definition.method):"待研究",Width-130,0,96,48,14,BookMuted,TextAlignmentOptions.MidlineRight).text.raycastTarget=false;
  }
  void ApplyFilter(){
   int first=-1,visible=0,selectedRow=-1;
   for(int i=0;i<entries.Length;i++){
    bool include=filter==0||found[i]==(filter==1);
    entries[i].Rect.gameObject.SetActive(include);
    if(!include)continue;
    if(first<0)first=i;
    if(i==bookIndex)selectedRow=visible;
    Place(entries[i].Rect,1,1+visible*step,Width-22,48);
    visible++;
   }
   if(selectedRow<0)bookIndex=first;
   for(int i=0;i<entries.Length;i++)SkinBookButton(entries[i],true,selected:i==bookIndex);
   for(int i=0;i<filterButtons.Length;i++)SkinBookButton(filterButtons[i],true,selected:i==filter);
   empty.Rect.gameObject.SetActive(visible==0);
   float contentHeight=Mathf.Max(visibleHeight,visible*step);
   catalog.sizeDelta=new Vector2(catalog.sizeDelta.x,contentHeight);
   catalogScroll.StopMovement();
   Canvas.ForceUpdateCanvases();
   float overflow=contentHeight-visibleHeight;
   catalogScroll.verticalNormalizedPosition=overflow>0?1-Mathf.Clamp01((selectedRow*step+48-visibleHeight)/overflow):1;
   ShowEntry();
  }
  for(int i=0;i<filters.Length;i++){
   int index=i;
   filterButtons[i]=ActionButton(ui,page,filters[i],()=>{filter=index;ApplyFilter();},Left+i*102,94,94,36,true,i==0);
  }
  int count=state?.recent.Count??0;
  BookBox(page,"Research history rule",Right,414,Width,1,Rule);
  Label(ui,page,"最近研发记录",Right,419,Width,27,17,BookInk);
  if(count==0)Label(ui,page,"还没有研发记录。",Right,448,Width,32,15,BookMuted);
  else{
   const int logHeight=44;
   int recent=Math.Min(6,count);
   var history=BookScroll(page,"Research history",Right,450,Width,72,recent*logHeight,out _);
   for(int i=0;i<recent;i++){
    var record=state.recent[count-1-i];
    bool reveal=!record.success||state.entries.Exists(e=>e.id==record.recipe&&e.unlocked);
    string message=reveal?record.message:"此条目的配方当前未公开。";
    Label(ui,history,"第 "+record.day+" 天 · "+message,4,i*logHeight,Width-27,logHeight,14,BookMuted,true);
   }
  }
  ApplyFilter();
 }

 static RectTransform BookScroll(RectTransform page,string name,float x,float y,float width,float height,float contentHeight,out ScrollRect scroll){
  var root=BookBox(page,name,x,y,width,height,Color.clear);
  var viewport=BookBox(root,"Viewport",0,0,width-17,height,Color.clear);
  viewport.GetComponent<Image>().raycastTarget=true;
  viewport.gameObject.AddComponent<RectMask2D>();
  var list=BookBox(viewport,"Contents",0,0,width-17,Mathf.Max(height,contentHeight),Color.clear);
  scroll=root.gameObject.AddComponent<ScrollRect>();
  scroll.viewport=viewport;
  scroll.content=list;
  scroll.horizontal=false;
  scroll.movementType=ScrollRect.MovementType.Clamped;
  scroll.inertia=false;
  scroll.scrollSensitivity=28;
  if(contentHeight>height){
   var rail=BookBox(root,"Scrollbar",width-12,0,12,height,ResultPaper);
   rail.GetComponent<Image>().raycastTarget=true;
   var slidingArea=BookBox(rail,"Sliding area",2,2,8,height-4,Color.clear);
   var handle=BookBox(slidingArea,"Handle",0,0,8,height-4,BookMuted);
   handle.anchorMin=Vector2.zero;
   handle.anchorMax=Vector2.one;
   handle.offsetMin=Vector2.zero;
   handle.offsetMax=Vector2.zero;
   handle.GetComponent<Image>().raycastTarget=true;
   var bar=rail.gameObject.AddComponent<Scrollbar>();
   bar.direction=Scrollbar.Direction.BottomToTop;
   bar.handleRect=handle;
   bar.targetGraphic=handle.GetComponent<Image>();
   scroll.verticalScrollbar=bar;
   scroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;
  }
  return list;
 }
}

public sealed class DarkCuisineLaboratoryStockRefresh : MonoBehaviour {
 float nextRefresh;
 void OnEnable(){nextRefresh=Time.unscaledTime+.75f;}
 void Update(){
  if(Time.unscaledTime<nextRefresh)return;
  nextRefresh=Time.unscaledTime+.75f;
  DarkCuisineLaboratoryUI.RefreshVisibleStock();
 }
}
