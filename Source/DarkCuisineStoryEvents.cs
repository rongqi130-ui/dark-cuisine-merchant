using System;
using UnityEngine;

// Customer letters and daily report: all counters are private to this mod.
// Register at mod enable and Unregister at disable; it does not change vanilla plot flags.
public static class DarkCuisineStoryEvents {
 const string ModId="dark.cuisine.merchant";
 const string Praise="food_praise_note", Concern="food_concern_note", Threat="food_threat_note", DependencyThreat="dependency_threat_note";
 static readonly string[] BetrayIds={"betray_wang_note","betray_cai_note","betray_po_note","betray_jing_note","betray_zhou_note"};
 static readonly string[] BetrayTitles={"售货窗口的带油纸条","售货窗口的菜叶纸条","售货窗口的香料纸条","售货窗口的水渍纸条","售货窗口的皱巴纸条"};
 static readonly string[] BetrayTexts={
  "举报我卖死肉？\n你那锅鼠肉汤我可都瞅见了。\n街坊不是眼瞎，是懒得说。\n\n——老王",
  "送你把菜，蔫了。\n没事，进你锅里照样能卖。\n你不是挺会整活的嘛。\n\n——阿菜",
  "你说我的料有问题。行。\n下回你来买，我给你留'特制'的。\n别客气。\n\n——婆婆",
  "水泼你门口了，就当洗洗晦气。\n举报我？随便。\n你那快乐水的来路，我可比调查员清楚。\n\n——老井",
  "都是夜市讨生活的，何必呢。\n我这人记性差，\n但谁的货不能碰，记得清。\n\n——老周"};
 static readonly string[] BetrayScenes={
  "今早开店，门口的招牌被人转了个方向，冲着墙。",
  "门槛上多了一筐烂菜叶子，谁放的没人承认。",
  "门口的地上撒了一小把香料，踩上去一股怪味。",
  "门板上被泼了一片水，还画了个歪歪扭扭的笑脸。",
  "门口堆了两个空货箱，堵了半扇门。搬开就行。"};
 static bool registered;
 static int Get(string k,int fallback){return ModHelper.GetModDataInt(ModId,"story_"+k,fallback);}
 static void Set(string k,int value){ModHelper.SetModDataInt(ModId,"story_"+k,value);}
 public static void Register(){
  if(registered)return;registered=true;
  RegisterNote(Praise,"食客的感谢信","店主：\n\n那碗热汤让我想起以前的日子。下次我会带朋友一起来。\n\n—— 邻里厨师");
  RegisterNote(Concern,"邻里的质问信","店主：\n\n你的料理收到投诉，请在三天内停止出售被调查的料理，或在调查员到店时当面处理。\n\n—— 食品调查员");
  RegisterNote(Threat,"被撕破的警告信","店主：\n\n我们已经提醒过你。再把来路不明的东西卖给邻居，就不只是警告了。\n\n—— 愤怒的顾客");
  RegisterNote(DependencyThreat,"回头客的留言","店主：\n\n我不想这样。可你明明知道我为什么来。\n\n—— 一位回头客");
  for(int i=0;i<BetrayIds.Length;i++)RegisterNote(BetrayIds[i],BetrayTitles[i],BetrayTexts[i]);
  ModHook.OnHandlingNightlyServicesLate+=OnNight;
  ModHook.OnWakingUpLate+=DeliverPending;
 }
 public static void Unregister(){if(!registered)return;registered=false;ModHook.OnHandlingNightlyServicesLate-=OnNight;ModHook.OnWakingUpLate-=DeliverPending;ModHelper.RemovePaperBooks(ModId);DarkCuisineCounterLetters.Clear();}
 internal static void RegisterNote(string id,string title,string text){
  DarkCuisineCounterLetters.Register(id,title,text);
 }
 // Call only after the game's SellItem returns normally, with the sold item identifier captured before sale.
 public static void RecordSale(PlayerStore store,string itemId){
  try{if(store==null||store.currentClientInstance==null||String.IsNullOrEmpty(itemId))return;
   var client=store.currentClientInstance.GetClientBlueprint();if(client==null)return;
   bool dark=DarkCuisineClassification.IsDark(itemId);
   bool normal=DarkCuisineExperiments.IsFood(itemId)&&!dark||DarkCuisineWatermelon.IsWatermelon(itemId)||itemId=="dark_cuisine_fruit_milk"||itemId=="dark_cuisine_cheese_soup"||itemId=="dc_food_burger"||itemId=="dc_food_cheeseburger"||itemId=="dc_food_meat_stew"||itemId=="dc_food_mushroom_soup"||itemId=="dc_food_pasta"||itemId=="dc_food_cheese_rice"||itemId=="dc_food_fruit_pudding"||itemId=="dc_food_fried_rice"||itemId=="dc_food_vegetable_soup"||itemId=="dc_food_meat_skewer"||itemId=="dc_food_baked_mushroom"||itemId=="dc_food_meat_can"||itemId=="dc_food_fruit_can"||itemId=="dc_food_milk_jelly"||itemId=="dc_food_fizzy_drink";
   if(client.identifier=="dc_neighbour_chef"&&normal&&Get("praise_triggered",0)==0)Set("praise_earned",1);
   if(client.identifier=="dc_food_investigator"&&dark&&Get("concern_triggered",0)==0)Set("concern_earned",1);
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Customer event failed: "+e);}
 }
 static void OnNight(){
  try{var station=StoreStation.Instance;var store=PlayerStore.Instance;if(station==null||store==null)return;int day=station.dayCounter;
   if(Get("last_day",-1)==day)return;
   if(Get("praise_earned",0)==1&&Get("praise_triggered",0)==0){Set("praise_triggered",1);Set("praise_pending",1);DarkCuisineHistory.Add("邻里厨师留下了感谢信。");store.AddNightLog("料理受到欢迎：邻里厨师留下感谢信。","9c3738");}
   if(Get("betrayal_scene_pending",0)==1){int i=Get("betrayal_scene",0);if(i<0||i>=BetrayScenes.Length)i=0;string scene=BetrayScenes[i];DarkCuisineHistory.Add(scene);store.AddNightLog(scene,"9c3738");Set("betrayal_scene_pending",0);}
   // The independent food-risk module owns investigation escalation.
   Set("last_day",day);
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Night event failed: "+e);}
 }
 public static void QueueDependencyThreat(){Set("dependency_threat_pending",1);}
 public static void QueueInvestigation(){Set("concern_pending",1);}
 public static void QueueThreat(){Set("threat_pending",1);}
 // A reported neighbour leaves a note and a small scene at the shop. Story only, no mechanical effect.
 public static void QueueBetrayal(){
  try{
   int last=Get("betrayal_scene",-1);
   int index=UnityEngine.Random.Range(0,BetrayIds.Length);
   if(BetrayIds.Length>1&&index==last)index=(index+1+UnityEngine.Random.Range(0,BetrayIds.Length-1))%BetrayIds.Length;
   Set("betrayal_scene",index);
   Set("betrayal_scene_pending",1);
   Set("betrayal_pending",1);
   Set("betrayal_prop_pending",1);
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Betrayal queue failed: "+e);}
 }
 public static int BetrayalIndex(){int i=Get("betrayal_scene",0);return i>=0&&i<BetrayIds.Length?i:0;}
 public static void DeliverPending(){
  if(!registered)return;
  // PlayerStore only exists once a shop save is loaded; reading mod data before then
  // triggers PlayerStore's lazy constructor, whose GameGridInventory depends on the
  // not-yet-ready TreeNodeRender and throws NullReferenceException.
  // Use PlayerStore.HasInstance (plain field check, no lazy construction) as the
  // readiness signal instead of StoreStation.Instance (which is itself lazy and
  // therefore never null, so a null check there is ineffective).
  if(!PlayerStore.HasInstance)return;
  try{Deliver(Praise,"praise_pending");Deliver(Concern,"concern_pending");Deliver(Threat,"threat_pending");Deliver(DependencyThreat,"dependency_threat_pending");
   if(Get("betrayal_pending",0)==1){int i=Get("betrayal_scene",0);if(i<0||i>=BetrayIds.Length)i=0;Deliver(BetrayIds[i],"betrayal_pending");}
   if(Get("betrayal_prop_pending",0)==1&&DarkCuisineBetrayalProps.TryDeliver(BetrayalIndex()))Set("betrayal_prop_pending",0);}
  catch(Exception e){Debug.LogWarning("[DarkCuisine] Note delivery failed: "+e);}
 }
 internal static void Deliver(string id,string pending){
  if(!PlayerStore.HasInstance)return;
  if(Get(pending,0)==1&&DarkCuisineCounterLetters.Deliver(id))Set(pending,0);
 }
}




