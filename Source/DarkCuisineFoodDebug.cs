using System;
using System.Collections.Generic;
using UnityEngine;

// Developer-only inventory grants. Never call cooking/research/sale callbacks here.
public static class DarkCuisineFoodDebug {
 public sealed class Food {public string id,name,kind;public bool experimental;}
 static bool granting;static int amountIndex,filter;
 static readonly int[] Amounts={1,5,10};
 static readonly string[] Filters={"全部","正常","黑暗","快乐","实验"};
 public static List<Food> Catalog(){
  var foods=new List<Food>();
  Add(foods,"dark_cuisine_rat_soup","特制肉汤",false);
  Add(foods,"dark_cuisine_fruit_milk","奶香果饮",false);
  Add(foods,"dark_cuisine_cheese_soup","芝士肉汤",false);
  foreach(var r in DarkCuisineRecipes.recipes)Add(foods,"dc_food_"+r.id,r.name,false);
  foreach(var d in DarkCuisineExperiments.Definitions)Add(foods,d.item,d.name,true);
  Add(foods,DarkCuisineExperiments.FailedItem,"不可名状的料理",true);
  return foods;
 }
 static void Add(List<Food> foods,string id,string name,bool experimental){foods.Add(new Food{id=id,name=name,experimental=experimental,kind=DarkCuisineClassification.IsHappy(id)?"快乐":DarkCuisineClassification.IsDark(id)?"黑暗":id==DarkCuisineExperiments.FailedItem?"失败品":"正常"});}
 public static bool Grant(string id,int count,out string message){
  if(granting){message="正在领取，请稍候。";return false;}
  var food=Catalog().Find(x=>x.id==id);
  if(food==null||Array.IndexOf(Amounts,count)<0){message="请选择列表中的料理及 1、5 或 10 份。";return false;}
  granting=true;
  try{
   string failure;
   if(!DarkCuisineKitchen.TryProduce(id,new string[0],count,out failure)){message="刷取未完成："+failure;return false;}
   message="F9 已直接领取「"+food.name+"」×"+count+"，放入店铺库存；未消耗食材或信用点。";
   Debug.LogWarning("[DarkCuisine F9] Direct food grant: "+id+" x"+count);return true;
  }catch(Exception e){Debug.LogWarning("[DarkCuisine F9] Food grant: "+e);message="刷取遇到异常，请检查库存及日志。";return false;}
  finally{granting=false;}
 }
 public static void Draw(Action<string> status){
  GUILayout.Label("直接刷取成品：不需要材料、不扣信用点、不要求研发解锁。出售后仍按正常规则产生反馈、依赖和食品风险。");
  amountIndex=Math.Max(0,Math.Min(2,GUILayout.Toolbar(amountIndex,new[]{"每次 1 份","每次 5 份","每次 10 份"})));
  filter=Math.Max(0,Math.Min(Filters.Length-1,GUILayout.Toolbar(filter,Filters)));
  GUILayout.Label("领取不会解锁配方或增加研发计数。空间不足时整批取消，请关闭 F9 后拖动物品。");
  foreach(var food in Catalog()){
   if(filter!=0&&(filter==4?!food.experimental:food.kind!=Filters[filter]))continue;
   if(GUILayout.Button("领取「"+food.name+"」×"+Amounts[amountIndex]+"  ["+food.kind+(food.experimental?" · 实验":"")+"]")){string message;Grant(food.id,Amounts[amountIndex],out message);if(status!=null)status(message);}
  }
 }
}
