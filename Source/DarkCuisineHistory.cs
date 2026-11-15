using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// A bounded per-save history; observational only and never changes gameplay state.
public static class DarkCuisineHistory {
 const string ModId="dark.cuisine.merchant",Prefix="history_";
 const int Capacity=60;
 static int Get(string key,int fallback=0){return ModHelper.GetModDataInt(ModId,Prefix+key,fallback);}
 public static void Add(string text){
  try{var station=StoreStation.Instance;if(station==null||station.dayCounter<0||string.IsNullOrEmpty(text))return;
   int sequence=Math.Max(0,Get("sequence")),slot=sequence%Capacity;
   if(sequence>0&&Get("day_"+((sequence-1)%Capacity),-1)==station.dayCounter){
    slot=(sequence-1)%Capacity;
    string old=ModHelper.GetModData(ModId,Prefix+"text_"+slot,"");
    ModHelper.SetModData(ModId,Prefix+"text_"+slot,Limit(old+"\n"+text,24000));return;
   }
   ModHelper.SetModData(ModId,Prefix+"text_"+slot,Limit(text,24000));
   ModHelper.SetModDataInt(ModId,Prefix+"day_"+slot,station.dayCounter);
   ModHelper.SetModDataInt(ModId,Prefix+"sequence",sequence==int.MaxValue?Capacity:sequence+1);
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] History: "+e.Message);}
 }
 public static string FoodName(string id){
  string laboratory=DarkCuisineExperiments.FoodName(id);if(laboratory!=null)return laboratory;
  if(id=="dark_cuisine_rat_soup")return "特制肉汤";if(id=="dark_cuisine_fruit_milk")return "奶香果饮";if(id=="dark_cuisine_cheese_soup")return "芝士肉汤";
  if(id==DarkCuisineWatermelon.Unripe)return "生西瓜";if(id==DarkCuisineWatermelon.Ripe)return "熟西瓜";
  foreach(var r in DarkCuisineRecipes.recipes)if(id=="dc_food_"+r.id)return r.name;return "料理";
 }
 public static void RecordSale(PlayerStore store,string id){
  try{if(!DarkCuisineCustomerFood.IsFinishedFood(id))return;var client=store!=null&&store.currentClientInstance!=null?store.currentClientInstance.GetClientBlueprint():null;string name=client==null||string.IsNullOrWhiteSpace(client.displayName)?"顾客":client.displayName;
   Add(name+"购买了「"+FoodName(id)+"」。");
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] History sale: "+e.Message);}
 }
 public static void Build(CustomUIBuilder ui){
  ui.AddHeader("料理经营报告",null);ui.AddLabel("按天汇总经营记录；同类事件合并计数，最多保存 60 个有记录的营业日。",null);if(ui.Last!=null)ui.Last.SetPreferredSize(-1f,45f);
  ui.AddButton("打开料理经营报告",OpenReport,null);
 }
 static string Limit(string text,int limit){if(text.Length<=limit)return text;var starts=StringInfo.ParseCombiningCharacters(text);int end=0;foreach(int start in starts){if(start>limit)break;end=start;}return text.Substring(0,end);}
 // Bound both automatic wrapping and explicit newlines: at most two body lines,
 // plus one date line, fit the report's fixed-height record area.
 internal static List<string> Chunks(string value){
  string text=(value??"").Replace("\r\n","\n").Replace("\r","\n").Replace("\t","    ");
  var chunks=new List<string>();var starts=StringInfo.ParseCombiningCharacters(text);int first=0,column=0,lines=1;
  for(int i=0;i<starts.Length;i++){int begin=starts[i],end=i+1<starts.Length?starts[i+1]:text.Length;bool newline=text[begin]=='\n';
   bool nextLine=newline||column>=24;
   if(nextLine&&lines==2){chunks.Add(text.Substring(first,begin-first));first=begin;column=0;lines=1;nextLine=newline;}
   if(nextLine){lines++;column=0;}if(!newline)column++;
  }
  chunks.Add(text.Substring(first));return chunks;
 }
 internal static List<string> ReportRows(int sequence){
  var days=new List<int>();var grouped=new Dictionary<int,List<string>>();
  int count=Math.Min(Math.Max(0,sequence),Capacity);
  // Read old per-event saves as well as new daily entries, in chronological order.
  for(int i=count-1;i>=0;i--){int slot=(sequence-1-i)%Capacity,day=Get("day_"+slot,-1);
   if(!grouped.ContainsKey(day)){days.Add(day);grouped[day]=new List<string>();}
   string message=ModHelper.GetModData(ModId,Prefix+"text_"+slot,"");
   foreach(string line in message.Replace("\r","").Split('\n'))if(!string.IsNullOrWhiteSpace(line))grouped[day].Add(line);
  }
  var rows=new List<string>();
  for(int i=days.Count-1;i>=0;i--){int day=days[i];var order=new List<string>();var totals=new Dictionary<string,int>();
   foreach(string line in grouped[day]){if(!totals.ContainsKey(line)){order.Add(line);totals[line]=0;}totals[line]++;}
   string body="";foreach(string line in order)body+="\n• "+line+(totals[line]>1?" ×"+totals[line]:"");
   rows.Add((day<0?"日期未知":"第 "+day+" 天 · 经营汇总")+body);
  }return rows;
 }
 static CustomUIWindow reportWindow,suspendedMarket;
 public static void ReportClosed(CustomUIWindow window){if(window!=reportWindow)return;reportWindow=null;var market=suspendedMarket;suspendedMarket=null;var map=MapUIManager.Instance;if(market!=null&&market.IsAlive&&map!=null&&map.Current==DarkCuisineMarket.Location)market.Show();}
 public static void OpenReport(){
  if(reportWindow!=null&&reportWindow.IsAlive){reportWindow.Show();return;}
  try{var rows=ReportRows(Math.Max(0,Get("sequence")));var ui=CustomUIManager.Instance.CreateWindow("dc_food_report_window","料理经营报告",ModId,null,CustomUIManager.Style.Meta);reportWindow=ui.GetWindow();float h=DarkCuisineUI.Height(reportWindow,800,560);ui.SetSize(660,h);ui.Center();
   ui.BeginPanel(620,h-120,TextAnchor.UpperLeft,22,10,null);if(ui.Last!=null){ui.Last.SetSprite("dark.cuisine.merchant:dc_ledger_paper");ui.Last.SetImageColor(Color.white);}ui.BeginScroll(h-180);
   if(rows.Count==0)rows.Add("目前没有新记录。");foreach(string row in rows){ui.AddLabel(row,null);DarkCuisineUI.Wrap(ui.Last,row,540);if(ui.Last!=null)ui.Last.SetTextColor(new Color(.18f,.13f,.12f,1f));ui.AddSpace(14);}ui.End();ui.End();
   var opened=reportWindow;ui.AddButton("收起报告",()=>opened.Close(),null);ui.Last.SetPreferredSize(-1,44);DarkCuisineMarketStyle.Paint(ui.Last.button);
   var market=DarkCuisineMarket.Window;if(market!=null&&market.IsAlive&&market.IsVisible){suspendedMarket=market;market.Hide();}ui.Show();DarkCuisineUI.FitWindow(reportWindow,0);
  }catch(Exception e){ReportClosed(reportWindow);Debug.LogWarning("[DarkCuisine] Open history report: "+e);}
 }
}
[HarmonyLib.HarmonyPatch(typeof(CustomUIWindow),"Close")]
public static class DarkCuisineReportClosePatch {
 static void Postfix(CustomUIWindow __instance){DarkCuisineHistory.ReportClosed(__instance);}
}
