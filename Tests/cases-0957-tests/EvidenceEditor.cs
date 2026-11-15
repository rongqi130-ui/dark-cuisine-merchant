using System;using System.Linq;
partial class Program {
 static void EvidenceEditor(){
  Reset();DarkCuisineFoodCases.PrepareDebugScenario("weak");var c=DarkCuisineFoodCases.Current(DarkCuisineFoodCases.Read(true));
  var raw=ModHelper.GetModData(Mod,"food_cases_debug_v1","");
  DarkCuisineFoodCases.DebugEvidence(c.id,"bad");Check(raw==ModHelper.GetModData(Mod,"food_cases_debug_v1",""),"unknown evidence cannot mutate state");
  DarkCuisineFoodCases.DebugEvidence(c.id,"顾客投诉");var a=DarkCuisineFoodCases.Read(true);Check(a.trades.Count==1&&a.cases[0].evidence.Count==2,"complaint links existing trade without inventing a sale");
  DarkCuisineFoodCases.DebugEvidence(c.id,"顾客投诉");Check(DarkCuisineFoodCases.Read(true).cases[0].evidence.Count==2,"duplicate complaint does not stack scores");
  DarkCuisineFoodCases.DebugEvidence(c.id,"暗访购买");a=DarkCuisineFoodCases.Read(true);Check(a.trades[0].undercover&&a.cases[0].evidence.Count==3,"undercover links existing actual test trade");
  DarkCuisineFoodCases.DebugEvidence(c.id,"整改违规");Check(DarkCuisineFoodCases.Read(true).cases[0].repeats==0,"violation cannot precede remedy");
  var actor=PlayerStore.Instance.storeClientManager.clientStack[0];PlayerStore.Instance.storeClientManager.clientStack.Clear();
  DarkCuisineFoodCases.PrepareDebugScenario("happy");var second=DarkCuisineFoodCases.Current(DarkCuisineFoodCases.Read(true));
  DarkCuisineFoodCases.Act(c.id,"remedy",true); // evidence 55 is formal-ready in tests
  DarkCuisineFoodCases.DebugEvidence(c.id,"整改违规");a=DarkCuisineFoodCases.Read(true);
  Check(a.cases.First(x=>x.id==c.id).repeats==1&&a.cases.First(x=>x.id==second.id).repeats==0,"violation belongs to selected case not most recent active case");
  Check(DarkCuisinePenalty.Risk==0&&PlayerStore.Instance.playerCash==1000,"evidence editor changes no normal risk or cash");
 }
}

