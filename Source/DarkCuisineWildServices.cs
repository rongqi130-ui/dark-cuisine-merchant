using HarmonyLib;

// Native Wild network tab: payment and confirmation are handled by the game.
public static class DarkCuisineWildServices {
 const string ModId="dark.cuisine.merchant",Tab="dc_food_affairs",Icon="dc_wild_food_services";
 const string A="dc_wild_food_suppress",B="dc_wild_food_delay",C="dc_wild_food_settle";
 static bool subscribed;
 public static void PrepareIcon(LoadedMod mod){
  if(mod==null||mod.Manifest==null||mod.Manifest.ID!=ModId||mod.Sprites==null||mod.Textures==null)return;
  foreach(string key in new[]{Icon,"dc_wild_supply_connection","dc_wild_guest_referral","dc_wild_aftercare_appointment"}){
   UnityEngine.Texture2D texture;if(!mod.Textures.TryGetValue(key,out texture)||texture==null)continue;texture.filterMode=UnityEngine.FilterMode.Point;
   UnityEngine.Sprite previous;if(mod.Sprites.TryGetValue(key,out previous)&&previous!=null&&previous.name=="DCM_"+key)UnityEngine.Object.Destroy(previous);
   var copy=UnityEngine.Sprite.Create(texture,new UnityEngine.Rect(0,0,texture.width,texture.height),new UnityEngine.Vector2(.5f,.5f),100,0,UnityEngine.SpriteMeshType.FullRect);copy.name="DCM_"+key;mod.Sprites[key]=copy;
  }
 }

 public static void Register(){
  if(subscribed)return;subscribed=true;DarkCuisineWildBenefits.Register();
  // Registering definitions during mod loading can instantiate PlayerStore too early.
  ModHook.OnGameLoadedNormal+=Install;ModHook.OnNewGameStarted+=OnNewGame;ModHook.OnWakingUpLate+=Install;
 }
 static void OnNewGame(string scenario){Install();}
 static void Install(){
  try{
   ModHelper.SetNetworkTabLabel(Tab,()=>"食品事务");
   Add(A,100,"压下食品投诉","食品风险 -3。三项调查服务共享三天冷却。",1);
   Add(B,150,"清理调查线索","食品调查延缓两天；需要风险达到10且没有进行中的调查。",2);
   Add(C,250,"处理食品调查","食品风险 -5，并结束当前食品调查；未付赔偿和已签检查单仍保留。",3);
   Add("dc_wild_supply_connection",20,"供货牵线","下一次成功采购食材八折；工作台除外。不限金额，向下取整减免；失败不消耗，不叠加。独立三天冷却。",4,"dc_wild_supply_connection");
   Add("dc_wild_guest_referral",60,"食客引荐","从次日起安排两名额外食客，随机加入顾客队列。可购买原版食物，不保证成交；差评期顺延，未到店名额保留。独立三天冷却。",5,"dc_wild_guest_referral");
   Add("dc_wild_aftercare_appointment",30,"售后预约","优先安排一位待处理的投诉顾客到店。退款或拒绝仍由当面对话决定，不自动扣退款或改变风险。独立三天冷却。",6,"dc_wild_aftercare_appointment");
  }catch(System.Exception e){UnityEngine.Debug.LogWarning("[DarkCuisine] Wild service registration will retry: "+e.Message);}
 }
 static void Add(string id,int cost,string title,string desc,int kind,string icon=Icon){
  ModHelper.AddNetworkUpgrade(ModId,id,cost,"食品事务 · 无前置解锁",()=>title,()=>desc+(kind>3?DarkCuisineWildBenefits.Status(kind):""),()=>{if(kind<=3)DarkCuisinePenalty.ApplyWildFoodService(kind);else DarkCuisineWildBenefits.Apply(kind);},Tab,ModId+":"+icon,new string[0],3,null,null,false);
  // RegisterModUpgrade does not replace saved runtime entries. Migrate only our
  // definitions, retaining their purchased state and remaining cooldown.
  var store=PlayerStore.Instance;NetworkUpgrade runtime;
  if(store!=null&&store.networkUpgrade!=null&&store.networkUpgrade.TryGetValue(id,out runtime)&&runtime!=null){runtime.prerequisite.Clear();runtime.iconKey=ModId+":"+icon;}
 }
 public static void Unregister(){DarkCuisineWildBenefits.Unregister();if(subscribed){ModHook.OnGameLoadedNormal-=Install;ModHook.OnNewGameStarted-=OnNewGame;ModHook.OnWakingUpLate-=Install;subscribed=false;}ModHelper.RemoveNetworkUpgrades(ModId);}
 public static int Kind(string id){return id==A?1:id==B?2:id==C?3:id=="dc_wild_supply_connection"?4:id=="dc_wild_guest_referral"?5:id=="dc_wild_aftercare_appointment"?6:0;}
}
[HarmonyPatch(typeof(NetworkUpgrade),"IsReady")]
public static class DarkCuisineWildServiceReadyPatch {
 static void Postfix(NetworkUpgrade __instance,ref bool __result){
  if(!__result||__instance==null)return;int kind=DarkCuisineWildServices.Kind(__instance.id);
  if(kind!=0&&!(kind<=3?DarkCuisinePenalty.CanUseWildFoodService(kind):DarkCuisineWildBenefits.CanUse(kind)))__result=false;
 }
}
