using HarmonyLib;

// Native Wild network tab: payment and confirmation are handled by the game.
public static class DarkCuisineWildServices {
 const string ModId="dark.cuisine.merchant",Tab="dc_food_affairs";
 const string A="dc_wild_food_suppress",B="dc_wild_food_delay",C="dc_wild_food_settle";
 public static void Register(){
  ModHelper.SetNetworkTabLabel(Tab,()=>"食品事务");
  Add(A,100,"压下食品投诉","食品风险 -3。三项食品服务共享三天冷却。",1);
  Add(B,150,"清理调查线索","食品调查延缓两天；需要风险达到10且没有进行中的调查。",2);
  Add(C,250,"处理食品调查","食品风险 -5，并结束当前食品调查；不清除已生效赔偿。",3);
 }
 static void Add(string id,int cost,string title,string desc,int kind){
  ModHelper.AddNetworkUpgrade(ModId,id,cost,"食品事务",()=>title,()=>desc,()=>DarkCuisinePenalty.ApplyWildFoodService(kind),Tab,"dark.cuisine.merchant:dc_ing_sauce",new[]{"WILD_FIXER"},3,null,null,false);
 }
 public static void Unregister(){ModHelper.RemoveNetworkUpgrades(ModId);}
 public static int Kind(string id){return id==A?1:id==B?2:id==C?3:0;}
}
[HarmonyPatch(typeof(NetworkUpgrade),"IsReady")]
public static class DarkCuisineWildServiceReadyPatch {
 static void Postfix(NetworkUpgrade __instance,ref bool __result){
  if(!__result||__instance==null)return;int kind=DarkCuisineWildServices.Kind(__instance.id);
  if(kind!=0&&!DarkCuisinePenalty.CanUseWildFoodService(kind))__result=false;
 }
}
