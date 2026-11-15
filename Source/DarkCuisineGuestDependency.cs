using System;
using System.Collections.Generic;
using UnityEngine;

// The food-mod dependency state is separate from the base game's chemical addiction.
// Register/Unregister with the mod lifecycle and call RecordSale after PlayerStore.SellItem succeeds.
public static class DarkCuisineGuestDependency {
 const string ModId = "dark.cuisine.merchant";
 const string Prefix = "dc_happy_return_";
 const int MaxGuests = 32;
 static readonly Dictionary<StoreClient, int> visitSlots = new Dictionary<StoreClient, int>();
 static bool registered;

 public static void Register() {
  if (registered) return;
  registered = true;
  ModHook.OnGameLoadedNormal += OnLoad;
  ModHook.OnGenerateCustomerNormal += QueueVisit;
  ModHook.OnHandlingNightlyServicesLate += HandleConsequences;
 }
 public static void Unregister() {
  if (!registered) return;
  ModHook.OnGameLoadedNormal -= OnLoad;
  ModHook.OnGenerateCustomerNormal -= QueueVisit;
  ModHook.OnHandlingNightlyServicesLate -= HandleConsequences;
  visitSlots.Clear();
  registered = false;
 }
 static void OnLoad() { visitSlots.Clear(); }
 static string Key(int slot, string field) { return "guest_" + slot + "_" + field; }
 static int GetInt(int slot, string field, int fallback) { return ModHelper.GetModDataInt(ModId, Key(slot, field), fallback); }
 static void SetInt(int slot, string field, int value) { ModHelper.SetModDataInt(ModId, Key(slot, field), value); }
 static string GetText(int slot, string field, string fallback) { return ModHelper.GetModData(ModId, Key(slot, field), fallback); }
 static void SetText(int slot, string field, string value) { ModHelper.SetModData(ModId, Key(slot, field), value ?? ""); }
 static int Today() { return StoreStation.Instance != null ? StoreStation.Instance.dayCounter : -1; }

 // Two full days of grace after the last sale, followed by one level lost per day.
 public static int LevelAt(int stored, int lastDay, int today) {
  return Math.Max(0, Math.Min(6, stored) - Math.Max(0, today - lastDay - 2));
 }
 static int EffectiveLevel(int slot, int day) { return LevelAt(GetInt(slot, "level", 0), GetInt(slot, "last_day", day), day); }
 static int ParseReturningSlot(StoreClient client) {
  if (client == null || string.IsNullOrEmpty(client.identifier) || !client.identifier.StartsWith(Prefix, StringComparison.Ordinal)) return -1;
  int slot;
  if (!int.TryParse(client.identifier.Substring(Prefix.Length), out slot) || slot < 0 || slot >= MaxGuests) return -1;
  return GetInt(slot, "active", 0) == 1 ? slot : -1;
 }
 public static bool CanNamePrice(StoreClient client){int slot=ParseReturningSlot(client);return slot>=0&&EffectiveLevel(slot,Today())>=5&&GetInt(slot,"misses",0)==0;}
 static bool EligibleOriginal(StoreClient client) {
  return client != null && client.IsClientBuying() &&
    ((client.IsPersonalConsumption && client.CanReturn && client.CanReturnAsBuyer) || client.identifier == "dc_food_regular") &&
    !client.isWanted && !client.isSecurity && !client.isAug && !string.IsNullOrEmpty(client.identifier) &&
    !string.IsNullOrEmpty(client.spriteName) && !string.IsNullOrEmpty(client.displayName);
 }
 static int FindAvailableSlot(int day) {
  for (int i = 0; i < MaxGuests; i++) if (GetInt(i, "active", 0) != 1) return i;
  for (int i = 0; i < MaxGuests; i++) if (EffectiveLevel(i, day) == 0 && GetInt(i, "next_day", day) < day) return i;
  return -1;
 }
 static bool IsHappyFood(string id) { return DarkCuisineClassification.IsHappy(id); }

 // Call only after the original SellItem method returns successfully. One sale raises one level.
 public static void RecordSale(PlayerStore store, string itemIdentifier) {
  if (!IsHappyFood(itemIdentifier) || store == null || store.currentClientInstance == null) return;
  int day = Today(); if (day < 0) return;
  var client = store.currentClientInstance.GetClientBlueprint(); if (client == null) return;
  int slot = ParseReturningSlot(client);
  if (slot < 0 && !visitSlots.TryGetValue(client, out slot)) {
   if (!EligibleOriginal(client)) return;
   slot = FindAvailableSlot(day); if (slot < 0) return;
   SetInt(slot, "active", 1);
   SetText(slot, "name", client.displayName); SetText(slot, "sprite", client.spriteName);
   SetText(slot, "faction", client.clientFaction); SetText(slot, "origin", client.identifier);
   SetInt(slot, "level", 0); SetInt(slot, "last_day", day); SetInt(slot, "queued_day", -1);
   SetInt(slot,"misses",0);SetInt(slot,"served_day",-1);SetInt(slot,"missed_day",-1);SetInt(slot,"complaint_pending",0);SetInt(slot,"damage_done",0);SetInt(slot,"recovery_shown",0);
   visitSlots[client] = slot;
  }
  SetInt(slot, "level", Math.Min(6, EffectiveLevel(slot, day) + 1));
  SetInt(slot, "last_day", day); SetInt(slot, "next_day", day + 1); SetInt(slot,"misses",0); SetInt(slot,"served_day",day);
  SetText(slot, "product", itemIdentifier);
 }

 // At most two eligible visitors per day, and only after the prior sale's day.
 // Day stamps make repeated generation on the same day idempotent.
 static void QueueVisit(StoreClientManager manager) {
  if (manager == null || manager.clientStack == null) return;
  int day = Today(); if(day<0)return; int queuedToday=ModHelper.GetModDataInt(ModId,"last_guest_day",-1)==day?ModHelper.GetModDataInt(ModId,"guest_day_count",0):0; if(queuedToday>=2)return;
  try {
   for (int slot = 0; slot < MaxGuests; slot++) {
    if (GetInt(slot, "active", 0) != 1 || GetInt(slot, "next_day", int.MaxValue) > day || GetInt(slot, "queued_day", -1) == day) continue;
    bool alreadyQueued=false;foreach(var pending in manager.clientStack)if(pending!=null&&pending.identifier==Prefix+slot){alreadyQueued=true;break;}if(alreadyQueued)continue;
    int level = EffectiveLevel(slot, day); bool recovered=level==0&&GetInt(slot,"level",0)>0&&GetInt(slot,"recovery_shown",0)==0; if (level<1&&!recovered) continue;
    string name = GetText(slot, "name", ""), sprite = GetText(slot, "sprite", ""), product = GetText(slot, "product", "");
    if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(sprite) || !IsHappyFood(product)) continue;
    var client = new StoreClient();
    ModHelper.SetClientSource(client, ModId);
    client.identifier = Prefix + slot;
    client.displayName = name; client.spriteName = sprite;
    client.clientFaction = GetText(slot, "faction", "");
    client.cooldown = 0; client.clientIntent = StoreClient.ClientIntent.BUY;
    client.dismissable = true; client.CanReturn = true; client.CanReturnAsBuyer = false;
    client.SetBudget(600); if(!recovered)client.clientBuyingIdList.Add(product);
    int missed=GetInt(slot,"misses",0);
    string line = recovered?"这几天难受得很，不过……好像慢慢好些了。算了，也许我不该再吃那个东西。":missed>=3?"我知道你还有。你只是不想卖给我，对不对？":missed==2?"你上次也是这么说的。真的一点都没有了吗？":missed==1?"没有了？好吧……我过两天再来。":level>=5?"给我一份。价格……价格你说了算。":level>=4?"我昨晚没怎么睡。那东西还有吧？":level>=2?"我本来没打算过来……走着走着，就到你店门口了。":"上次那份还有吗？我后来一直记着那个味道。";
    int capturedSlot=slot; if(!recovered)client.OnDismiss+=()=>OnDismiss(capturedSlot);
    client.mainDialogue.SetText(name, line); client.AddBasicDialog(); if(!recovered&&client.acceptDealDialogue!=null)client.acceptDealDialogue.SetText(name,level>=5?"呼……这次应该能撑久一点。":level>=4?"别告诉别人我来过。钱放这儿了。":level>=2?"再给我一份吧。明天的事，明天再说。":"对，就是这个。今天总算能安心一点了。"); client.CompleteClientCreation(false);
    manager.AddClient(client);
    if (!manager.clientStack.Contains(client)) continue;
    SetInt(slot, "queued_day", day); SetInt(slot, "next_day", day + 1); if(recovered)SetInt(slot,"recovery_shown",1);
    ModHelper.SetModDataInt(ModId, "last_guest_day", day); ModHelper.SetModDataInt(ModId,"guest_day_count",queuedToday+1);
    return;
   }
  } catch (Exception e) { Debug.LogWarning("DarkCuisine guest visit: " + e); }
 }
 // Repeated unmet requests are tracked per returning customer, not by the vanilla addiction system.
 static void OnDismiss(int slot){
  try{int day=Today();if(day<0||GetInt(slot,"served_day",-1)==day||GetInt(slot,"missed_day",-1)==day)return;
   int misses=Math.Min(3,GetInt(slot,"misses",0)+1);SetInt(slot,"misses",misses);SetInt(slot,"missed_day",day);
   SetInt(slot,"next_day",day+1);if(misses>=2)SetInt(slot,"complaint_pending",1);
  }catch(Exception e){Debug.LogWarning("DarkCuisine dependency dismissal: "+e);}
 }
 static void HandleConsequences(){
  try{var store=PlayerStore.Instance;int day=Today();if(store==null||day<0)return;
   if(ModHelper.GetModDataInt(ModId,"dependency_night",-1)==day)return;
   for(int i=0;i<MaxGuests;i++){
    if(GetInt(i,"active",0)!=1||GetInt(i,"complaint_pending",0)!=1)continue;
    int misses=GetInt(i,"misses",0);string name=GetText(i,"name","顾客");
    if(misses>=3&&DarkCuisinePenalty.MaySevere(day)&&EffectiveLevel(i,day)>=2&&!store.isVandalized&&store.daySinceLastVandalism>=2&&GetInt(i,"damage_done",0)==0){
     store.isVandalized=true;store.daySinceLastVandalism=0;DarkCuisinePenalty.SevereOccurred(day);SetInt(i,"damage_done",1);DarkCuisineStoryEvents.QueueDependencyThreat();
     DarkCuisineHistory.Add(name+"多次未买到料理后破坏了店铺。");
     store.AddNightLog("一位多次空手而归的顾客破坏了店铺。","9c3738");
    }else if(misses>=2){DarkCuisineHistory.Add(name+"多次没买到想要的料理，留下了抱怨。");store.AddNightLog(name+"多次没买到想要的料理，留下了抱怨。","9c3738");}
    SetInt(i,"complaint_pending",0);
   }
   ModHelper.SetModDataInt(ModId,"dependency_night",day);
  }catch(Exception e){Debug.LogWarning("DarkCuisine dependency night: "+e);}
 }

}






