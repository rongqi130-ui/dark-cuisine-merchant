using System;
using System.Linq;
using System.Reflection;
static class BenefitTests {
 const string Mod="dark.cuisine.merchant";
 static void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);}
 static void Set(string key,int value)=>ModHelper.SetModDataInt(Mod,key,value);
 static void Queue(StoreClientManager m)=>ModHook.OnGenerateCustomerLate(m);
 public static void Run(){
  ModHelper.db.Clear();StoreStation.Instance.dayCounter=10;PlayerStore.Instance.currentClientInstance=null;
  Set("penalty_risk",15);Set("penalty_service_next",20);
  Check(DarkCuisineWildBenefits.CanUse(4)&&DarkCuisineWildBenefits.CanUse(5),"new services independent of investigation shared cooldown");
  int cash=PlayerStore.Instance.playerCash;ModHelper.callbacks["dc_wild_supply_connection"]();Check(DarkCuisineSupplyDiscount.Pending&&PlayerStore.Instance.playerCash==cash,"native supply callback grants saved coupon without second charge");
  DarkCuisineWildBenefits.Apply(4);Check(!DarkCuisineWildBenefits.CanUse(4),"pending coupon cannot stack");
  var coupon=DarkCuisineSupplyDiscount.Quote(100,100);DarkCuisineSupplyDiscount.Consume(coupon);Check(!DarkCuisineWildBenefits.CanUse(4),"consuming coupon does not bypass independent three-day cooldown");
  Check(DarkCuisineWildBenefits.CanUse(5)&&DarkCuisinePenalty.Risk==15,"supply does not block referral or alter food risk");
  DarkCuisineWildBenefits.Apply(5);var m=new StoreClientManager();Queue(m);Check(m.clientStack.Count==0&&DarkCuisineWildBenefits.ReferralRemaining()==2,"referrals do not arrive on purchase day");
  StoreStation.Instance.dayCounter++;Set("penalty_review_until",12);Queue(m);Check(m.clientStack.Count==0,"review penalty postpones referral arrivals");
  StoreStation.Instance.dayCounter=13;m.clientStack.Add(new StoreClient{identifier="foreign"});UnityEngine.Random.position=1;Queue(m);
  var referrals=m.clientStack.Where(c=>c.identifier.StartsWith("dc_wild_referral_")).ToArray();Check(referrals.Length==2&&m.clientStack[0].identifier=="foreign","two referrals enter random queue positions without removing foreign customers");
  Check(referrals.All(c=>c.clientBuyingTagList.Contains("FOOD")&&c.clientBuyingIdList.Contains("dc_food_happy_drink")),"referrals accept vanilla food and mod recipes");
  Queue(m);Check(m.clientStack.Count==3&&DarkCuisineWildBenefits.ReferralRemaining()==2,"queued referrals not fulfilled or duplicated by regeneration");
  DarkCuisineWildBenefits.Unregister();DarkCuisineWildBenefits.Register();Queue(m);Check(m.clientStack.Count==3,"hook reload retains saved referral tickets and queue deduplication");
  DarkCuisineWildBenefits.Arrived(referrals[0]);DarkCuisineWildBenefits.Arrived(referrals[0]);Check(DarkCuisineWildBenefits.ReferralRemaining()==1,"arrival fulfills exactly one ticket once");
  m.clientStack.Clear();Queue(m);Check(m.clientStack.Count==1&&m.clientStack[0].identifier==referrals[1].identifier,"lost queue rebuilds only outstanding ticket");
  PlayerStore.Instance.currentClientInstance=new(){client=referrals[1]};typeof(DarkCuisineWildArrivalPatch).GetMethod("Postfix",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{PlayerStore.Instance});Check(DarkCuisineWildBenefits.ReferralRemaining()==0&&DarkCuisineWildBenefits.CanUse(5),"native arrival patch completes remaining ticket after cooldown");
  PlayerStore.Instance.currentClientInstance=null;Check(!DarkCuisineWildBenefits.CanUse(6),"no complaint cannot waste appointment service");
  Set("penalty_complaint_tail",2);Set("penalty_complaint_price_0",44);ModHelper.SetModData(Mod,"penalty_complaint_item_0","dc_food_happy_drink");Set("penalty_complaint_visit_day",13);
  DarkCuisineWildBenefits.Apply(6);m.clientStack.Clear();var foreign=new StoreClient{identifier="foreign"};m.clientStack.Add(foreign);Queue(m);
  Check(m.clientStack.Count==2&&m.clientStack[0].identifier=="dc_complaint_0"&&ReferenceEquals(m.clientStack[1],foreign),"appointment creates complaint despite daily guard and prioritizes native index zero");
  var complaint=m.clientStack[0];Check(PlayerStore.Instance.playerCash==cash&&DarkCuisinePenalty.Risk==15&&DarkCuisinePenalty.ComplaintHead==0,"appointment does not refund or change risk automatically");
  Check(!DarkCuisineWildBenefits.CanUse(6),"queued appointment cannot be purchased twice");Queue(m);Check(m.clientStack.Count==2,"repeat queue does not duplicate booked complaint");
  m.clientStack.Remove(complaint);m.clientStack.Add(complaint);Queue(m);Check(ReferenceEquals(m.clientStack[0],complaint)&&ReferenceEquals(m.clientStack[1],foreign),"appointment reprioritizes an already queued complaint");
  DarkCuisineWildBenefits.Arrived(complaint);complaint.mainDialogue.choices[0].Click();Check(PlayerStore.Instance.playerCash==cash-44&&DarkCuisinePenalty.ComplaintHead==1&&DarkCuisinePenalty.Risk==14,"booked complaint uses existing in-person refund action");
  complaint.mainDialogue.choices[0].Click();Check(PlayerStore.Instance.playerCash==cash-44&&DarkCuisinePenalty.ComplaintHead==1,"appointment refund callback still idempotent");
  StoreStation.Instance.dayCounter=16;PlayerStore.Instance.currentClientInstance=new(){client=new StoreClient{identifier="dc_complaint_1"}};Check(!DarkCuisineWildBenefits.CanUse(6),"cannot book complaint already in active conversation");PlayerStore.Instance.currentClientInstance=null;
  DarkCuisineWildBenefits.Apply(6);Set("penalty_complaint_head",2);m.clientStack.Clear();Queue(m);Check(m.clientStack.Count==0&&!DarkCuisineWildBenefits.Status(6).Contains("已预约"),"resolved claim clears stale appointment without creating obsolete visitor");
  var art=new LoadedMod{Manifest=new(){ID=Mod}};foreach(string key in new[]{"dc_wild_supply_connection","dc_wild_guest_referral","dc_wild_aftercare_appointment"})art.Textures[key]=new();DarkCuisineWildServices.PrepareIcon(art);
  Check(art.Sprites.Count==3&&ModHelper.definitions["dc_wild_guest_referral"].iconKey==Mod+":dc_wild_guest_referral","each new service has its own full illustration");
 }
}

