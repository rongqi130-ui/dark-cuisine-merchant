using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// A page of the existing workbench, not a new world item or inventory.
public static class DarkCuisineLaboratoryUI {
 static GameItem table;static CustomUIWindow window;static CustomUIElement notice,start,preview,resultName;static DarkCuisineCookingFeedback effect;
 static string main="rat",aux="mushroom",method="boil",request;static int generation,view,bookIndex;static bool confirmed,executing,book;
 static DarkCuisineExperiments.Result result;
 static readonly Color Ink=new Color(.91f,.91f,.84f,1f);
 static bool Busy {get{return executing||effect!=null&&effect.Playing;}}
 static bool Valid(int epoch){return epoch==view&&generation==DarkCuisineExperiments.Generation&&window!=null&&window.IsAlive&&window.IsVisible&&table!=null&&GeneralHelper.IsItemOwned(table);}
 public static void Close(){unchecked{view++;}if(effect!=null)effect.Cancel();effect=null;if(window!=null&&window.IsAlive)window.Close();window=null;table=null;}
 public static bool Open(GameItem station,bool encyclopedia){
  if(Busy||DarkCuisineKitchen.IsProducing||station==null||station.identifier!="dc_kitchen_station"||!GeneralHelper.IsItemOwned(station)||CustomUIManager.Instance==null)return false;
  Close();DarkCuisineKitchen.CloseForLaboratory();table=station;generation=DarkCuisineExperiments.Generation;book=encyclopedia;request=DarkCuisineExperiments.NewRequest();result=null;confirmed=false;Build();return true;
 }
 static void Text(CustomUIBuilder ui,string text,float width,float height){ui.AddLabel(text,null);if(ui.Last!=null){ui.Last.SetPreferredSize(width,height);ui.Last.SetTextColor(Ink);if(ui.Last.text!=null){ui.Last.text.fontSize=20;ui.Last.text.enableAutoSizing=false;ui.Last.text.enableWordWrapping=true;}}}
 static void Button(CustomUIBuilder ui,string text,Action action,float width=195,float height=42){int epoch=view;ui.AddButton(text,()=>{if(!Busy&&Valid(epoch))action();},null);if(ui.Last!=null){ui.Last.SetPreferredSize(width,height);DarkCuisineKitchenTone.Paint(ui.Last.button,false);if(ui.Last.text!=null){ui.Last.text.fontSize=20;ui.Last.text.enableAutoSizing=false;ui.Last.text.enableWordWrapping=true;}}}
 static void Panel(CustomUIBuilder ui,float width,float height){ui.BeginPanel(width,height,TextAnchor.UpperLeft,12,7,null);if(ui.Last!=null)DarkCuisineKitchenTone.Panel(ui.Last.image);}
 static void Select(string slot,string value){if(slot=="main")main=value;else if(slot=="aux")aux=value;else method=value;confirmed=false;request=DarkCuisineExperiments.NewRequest();result=null;Build();}
 static void Build(){
  if(window!=null&&window.IsAlive)window.Close();unchecked{view++;}effect=null;
  var ui=CustomUIManager.Instance.CreateWindow("dc_laboratory","黑暗料理实验室",DarkCuisineExperiments.Mod,null,CustomUIManager.Style.Meta);window=ui.GetWindow();float height=DarkCuisineUI.Height(window,850,750);ui.SetSize(1210,height);ui.Center();DarkCuisineKitchenTone.Frame(window);
  ui.BeginRow(8,TextAnchor.MiddleLeft);Button(ui,"常规制作",()=>{var saved=table;Close();DarkCuisineKitchen.Open(saved);},200,36);Button(ui,"料理研发",()=>{book=false;Build();},200,36);Button(ui,"研发图鉴",()=>{book=true;Build();},200,36);ui.End();
  if(book)Book(ui,height-150);else Experiment(ui,height-175);
  ui.Show();DarkCuisineUI.FitWindow(window,0);
 }
 static void Experiment(CustomUIBuilder ui,float height){
  Text(ui,"每次投入一组材料，最多得到一份产物。未知组合需要确认；水煮额外消耗一满瓶净水。",1140,44);
  ui.BeginRow(10,TextAnchor.UpperLeft);
  Panel(ui,205,height);Text(ui,"① 主食材",180,32);ui.BeginScroll(height-64);
  foreach(var ingredient in DarkCuisineExperiments.Mains){var choice=ingredient;Button(ui,(main==choice.key?"● ":"")+choice.name+"  库存 "+DarkCuisineKitchen.MaterialCount(choice.key),()=>Select("main",choice.key),175,48);}ui.End();ui.End();
  Panel(ui,205,height);Text(ui,"② 辅助食材",180,32);ui.BeginScroll(height-64);
  foreach(var ingredient in DarkCuisineExperiments.Auxiliaries){var choice=ingredient;Button(ui,(aux==choice.key?"● ":"")+choice.name+"  库存 "+DarkCuisineKitchen.MaterialCount(choice.key),()=>Select("aux",choice.key),175,56);}ui.End();ui.End();
  Panel(ui,180,height);Text(ui,"③ 加工工艺",155,32);foreach(string key in DarkCuisineExperiments.Methods){string choice=key;Button(ui,(method==choice?"● ":"")+DarkCuisineExperiments.Process(choice),()=>Select("method",choice),150,52);}Text(ui,"有效配方成功率 70%\n同配方连续失败三次，下一次保证成功。",150,140);ui.End();
  Panel(ui,535,height);var definition=DarkCuisineExperiments.Combination(main,aux,method);bool known=definition!=null&&DarkCuisineExperiments.Unlocked(definition.id);
  Text(ui,known?definition.name:"尚未发现的实验结果",495,50);resultName=ui.Last;
  string output=result!=null&&!result.technical&&!result.duplicate?result.output:known?definition.item:null;
  ui.AddImage(Icon(output),95,95,null);preview=ui.Last;DarkCuisineUI.Image(preview);if(preview!=null&&preview.Rect!=null)effect=preview.Rect.gameObject.AddComponent<DarkCuisineCookingFeedback>();
  ui.BeginScroll(Math.Max(100,height-390));var needs=definition==null?DarkCuisineExperiments.Needs(main,aux,method):definition.needs;var summary=new StringBuilder("本次投入 / 可用库存\n");bool enough=needs!=null;var counts=new Dictionary<string,int>();if(needs!=null)foreach(string key in needs){int n;counts.TryGetValue(key,out n);counts[key]=n+1;}
  foreach(var need in counts){int available=DarkCuisineKitchen.MaterialCount(need.Key);summary.AppendLine(DarkCuisineRecipes.Name(need.Key)+" ×"+need.Value+" / "+available+(available<need.Value?"  缺少":""));if(available<need.Value)enough=false;}
  summary.AppendLine(known?"此配方已发现，可直接前往常规制作量产。":"最终产物未知；本组可能研发失败或无法稳定融合。");Text(ui,summary.ToString(),495,180);ui.End();
  Text(ui,result==null?"准备好后开始实验；程序异常不会算作普通研发失败。":result.message,495,88);notice=ui.Last;
  Button(ui,result!=null&&!result.technical?"准备下一次实验":confirmed?"确认投入并实验":"开始实验",()=>{
   if(result!=null&&!result.technical){result=null;confirmed=false;request=DarkCuisineExperiments.NewRequest();Build();return;}
   if(!known&&!confirmed){confirmed=true;if(notice!=null)notice.SetText("请确认：本次会投入上述材料。未知组合可能失败，普通失败会消耗材料。点击“确认投入并实验”继续。");if(start!=null)start.SetText("确认投入并实验");return;}
   Run();
  },495,44);start=ui.Last;DarkCuisineUI.Enabled(start,enough||result!=null&&!result.technical);
  string product=result!=null&&result.success?result.output:known?definition.item:null;
  Button(ui,"前往常规量产",()=>{if(product==null||!DarkCuisineExperiments.Unlocked(product))return;var saved=table;Close();DarkCuisineKitchen.OpenProduction(saved,product);},495,40);DarkCuisineUI.Enabled(ui.Last,product!=null&&DarkCuisineExperiments.Unlocked(product));ui.End();ui.End();
 }
 static void Run(){
  if(executing||Busy)return;executing=true;try{result=DarkCuisineExperiments.Run(main,aux,method,request,confirmed,DarkCuisineExperiments.Force.None,generation);}finally{executing=false;}
  if(notice!=null)notice.SetText(result.message);if(resultName!=null&&!result.technical&&!result.duplicate)resultName.SetText(DarkCuisineExperiments.FoodName(result.output));if(preview!=null&&!result.technical&&!result.duplicate)preview.SetSprite(Icon(result.output));
  if(start!=null)start.SetText(result.technical?"重试本次实验":"准备下一次实验");
  if(!result.technical&&!result.duplicate&&effect!=null){int epoch=view;try{effect.Play(DarkCuisineExperiments.Process(method),result.newDiscovery,()=>{if(Valid(epoch))Build();});}catch(Exception e){effect.Cancel();Debug.LogWarning("[DarkCuisine] Research animation: "+e.Message);Build();}}
  else if(!result.technical)Build();
 }
 static Sprite Icon(string output){GameItem sample=null;try{if(output==null)output="dc_kitchen_station";sample=ItemSpawner.Spawn(output);if(sample==null)return null;return sample.useSpriteFromMod?CustomUIManager.Instance.GetModSprite(sample.spriteAtlasPath,sample.spritePath):RenderHandler.LoadFromAtlas(sample.spriteAtlasPath,sample.spritePath);}catch(Exception e){Debug.LogWarning("[DarkCuisine] Research preview: "+e.Message);return null;}finally{if(sample!=null&&sample.parentInventory==null)sample.Destroy();}}
 static void Book(CustomUIBuilder ui,float height){
  var s=DarkCuisineExperiments.Read();int unlocked=s==null?0:s.entries.FindAll(x=>x.unlocked).Count;Text(ui,"研发图鉴：已发现 "+unlocked+" / "+DarkCuisineExperiments.Definitions.Length+"  ·  未发现条目不公开完整组合",1140,44);
  ui.BeginRow(10,TextAnchor.UpperLeft);Panel(ui,300,height-50);ui.BeginScroll(height-82);
  for(int i=0;i<DarkCuisineExperiments.Definitions.Length;i++){int index=i;var d=DarkCuisineExperiments.Definitions[i];Button(ui,DarkCuisineExperiments.Unlocked(d.id)?d.name:"未发现条目 "+(i+1),()=>{bookIndex=index;Build();},265,48);}ui.End();ui.End();
  Panel(ui,835,height-50);ui.BeginScroll(height-130);var selected=DarkCuisineExperiments.Definitions[Math.Max(0,Math.Min(bookIndex,DarkCuisineExperiments.Definitions.Length-1))];Text(ui,DarkCuisineExperiments.Book(selected),790,300);
  if(s!=null){Text(ui,"最近研发记录（最多保留 32 条）",790,32);for(int i=s.recent.Count-1;i>=Math.Max(0,s.recent.Count-6);i--)Text(ui,"第 "+s.recent[i].day+" 天 · "+s.recent[i].message,790,65);}
  ui.End();Button(ui,"量产此料理",()=>{if(!DarkCuisineExperiments.Unlocked(selected.id))return;var saved=table;Close();DarkCuisineKitchen.OpenProduction(saved,selected.item);},300,42);DarkCuisineUI.Enabled(ui.Last,DarkCuisineExperiments.Unlocked(selected.id));ui.End();ui.End();
 }
}
