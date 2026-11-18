using System;
using UnityEngine;

// Reported vendors come to the shop to confront the player. Story-only: no cash, no stock, no risk changes.
// Portraits come from Textures/Items/dc_character_*_full.png; replace the same-named file to change art.
public static class DarkCuisineBetrayalVisits {
 const string ModId="dark.cuisine.merchant";
 static bool registered;
 static readonly string[] Ids={"dc_betray_wang","dc_betray_cai","dc_betray_po","dc_betray_jing","dc_betray_zhou_trader"};
 static readonly string[] Names={"肉铺老王","蔬果阿菜","调味料婆婆","水贩老井","批发商老周"};
 static readonly string[] Openers={
  "你小子跟调查员说我什么了？！我那肉怎么了？",
  "听说你最近很会打小报告啊。夜市就这么大。",
  "……听说你举报我了。没关系，我记性好。",
  "举报我？行啊。你那快乐水的来路，我可比调查员清楚。",
  "都是夜市讨生活的，何必呢。我记性差，但谁的货不能碰，记得清。"};
 static readonly string[] Replies={
  "哼，这次算你走运。下次再让我知道，我可不会只是说说。",
  "行，你走运。夜市里抬头不见低头见，你自己掂量。",
  "我今天不跟你吵。只是想让你知道，我不是好欺负的。",
  "你机灵。可我这人记仇，咱俩的账没完。",
  "算了，看你这态度……这次就当没发生过。"};
 static int Get(string k,int d=0){return ModHelper.GetModDataInt(ModId,"betray_visit_"+k,d);}
 static void Set(string k,int v){ModHelper.SetModDataInt(ModId,"betray_visit_"+k,v);}
 public static void Register(){if(registered)return;registered=true;ModHook.OnGenerateCustomerLate+=TryQueue;}
 public static void Unregister(){if(!registered)return;registered=false;ModHook.OnGenerateCustomerLate-=TryQueue;}
 // Called when a betrayal is queued; schedule the vendor for the next customer generation.
 public static void QueueNext(){
  try{Set("pending",1);}catch(Exception e){Debug.LogWarning("[DarkCuisine] Betrayal visit queue: "+e);}
 }
 static void TryQueue(StoreClientManager manager){
  try{
   if(manager==null||manager.clientStack==null||StoreStation.Instance==null)return;
   if(Get("pending",0)!=1)return;
   int day=StoreStation.Instance.dayCounter;
   if(Get("queued_day",-1)==day)return;
   foreach(var c in manager.clientStack)if(c!=null&&c.identifier!=null&&c.identifier.StartsWith("dc_betray_",StringComparison.Ordinal))return;
   int index=DarkCuisineStoryEvents.BetrayalIndex();if(index<0||index>=Ids.Length)index=0;
   if(!Build(manager,index))return;
   Set("pending",0);Set("queued_day",day);
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Betrayal visit: "+e);}
 }
 static bool Build(StoreClientManager manager,int index){
  var client=new StoreClient();ModHelper.SetClientSource(client,ModId);
  client.identifier=Ids[index];client.displayName=Names[index];
  client.spriteName=SpriteDict.GetRandomChefSpriteName();
  client.clientFaction=StoreClient.FACTION_LOWER;client.clientIntent=StoreClient.ClientIntent.DIALOGUE;
  client.dismissable=true;client.CanReturn=false;client.CanReturnAsBuyer=false;
  Configure(client,index);client.CompleteClientCreation(false);
  manager.AddClient(client);
  if(!manager.clientStack.Contains(client))return false;
  DarkCuisineCharacters.RandomizePosition(manager,client);return true;
 }
 static void Configure(StoreClient client,int index){
  var root=client.mainDialogue;root.SetText("CLIENT",Names[index]+"\n"+Openers[index]);
  var reply=DarkCuisineDialogue.Add(root,"「有话就直说。」","",()=>Replies[index]);
  DarkCuisineDialogue.Add(reply,"「知道了，这次是我不对。」","",()=>Names[index]+"冷哼一声，转身走了。今天这梁子算是结下了。");
 }
}
