using System;using System.Linq;
partial class Program{
 static void NewAppeals(){
 Reset();var debugCase=new DarkCuisineFoodCases.Case{id="TEST-gift",test=true};Write(new DarkCuisineFoodCases.State{cases=new(){debugCase}},true);int gifts=DarkCuisineKitchen.giftCalls;DarkCuisineFoodCases.Act(debugCase.id,"appeal-food",true);Check(DarkCuisineKitchen.giftCalls==gifts,"debug gift never accesses real inventory");
 Reset();var c=Strong();int cash=PlayerStore.Instance.playerCash;DarkCuisineFoodCases.Act(c.id,"settle");int paid=PlayerStore.Instance.playerCash;DarkCuisineFoodCases.Act(c.id,"appeal-pay");Check(PlayerStore.Instance.playerCash==paid,"closed settlement cannot charge appeal again");
 Reset();Sale();c=First();cash=PlayerStore.Instance.playerCash;DarkCuisineFoodCases.Act(c.id,"appeal-pay");Check(PlayerStore.Instance.playerCash==cash,"weak evidence cannot charge appeal fee");
 Reset();c=Strong();UnityEngine.Random.value=0;DarkCuisineFoodCases.Act(c.id,"appeal-report");Check(First().pausedUntil==11&&!DarkCuisineFoodCases.FormalReady(First()),"report grants three-day pause");DarkCuisineFoodCases.Act(c.id,"refuse");Check(First().penaltyRound==0,"pause prevents sanctions");

 Reset();c=Strong();DarkCuisineFoodCases.Act(c.id,"appeal-pay");paid=PlayerStore.Instance.playerCash;DarkCuisineFoodCases.Act(c.id,"appeal-pay");DarkCuisineFoodCases.Act(c.id,"settle");Check(PlayerStore.Instance.playerCash==paid,"appeal fee and standard settlement cannot both debit");
 Reset();c=Strong();var state=DarkCuisineFoodCases.Read();state.cases[0].pausedUntil=11;state.cases[0].searchPending=true;state.cases[0].debt=20;var second=new DarkCuisineFoodCases.Case{id="other",item="dc_food_boiled_burger"};state.cases.Add(second);Write(state);Check(DarkCuisineFoodCases.Current(DarkCuisineFoodCases.Read()).id=="other","paused search and debt do not hide another available case");
 state=DarkCuisineFoodCases.Read();state.cases.RemoveAll(x=>x.id=="other");Write(state);Check(DarkCuisineFoodCases.Current(DarkCuisineFoodCases.Read())==null&&!DarkCuisineFoodCases.Due(),"paused pending orders never schedule a visit");
 Check(DarkCuisineFoodCases.Summary().Contains("暂缓至第 11 天")&&DarkCuisineFoodCases.Details().Contains("暂缓至第 11 天"),"pause deadline visible in summary and details");
 int stockBefore=EmporiumEntry.Instance.invElement.childItems.Count;DarkCuisineFoodCases.Act(c.id,"search");Check(First().searchPending&&EmporiumEntry.Instance.invElement.childItems.Count==stockBefore,"pause preserves inspection order and inventory");
 StoreStation.Instance.dayCounter=11;Check(DarkCuisineFoodCases.Current(DarkCuisineFoodCases.Read()).id==c.id&&DarkCuisineFoodCases.Due(),"pending orders resume on exact pause deadline");
 Reset();c=Strong();UnityEngine.Random.value=0;DarkCuisineFoodCases.Act(c.id,"appeal-goodwill");int severity=First().severity;DarkCuisineFoodCases.Act(c.id,"appeal-goodwill");Check(First().severity==severity,"repeated goodwill cannot stack reductions");
 Reset();c=Strong();PlayerStore.Instance.playerCash=0;DarkCuisineFoodCases.Act(c.id,"appeal-pay");Check(!First().appealPayUsed&&DarkCuisineFoodCases.Open(First()),"insufficient funds preserve appeal eligibility and case");

 }
}
