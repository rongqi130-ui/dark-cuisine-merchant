using System;using System.Linq;
partial class Program {
 static void EvidenceNarrative(){
  Reset();string tx=Sale();DarkCuisineFoodCases.Complaint(tx,"story-check");var c=First();
  Check(c.evidence.All(e=>!string.IsNullOrEmpty(e.reason)),"new evidence stores narrative reason");
  Check(DarkCuisineFoodCases.EvidenceOpening(c).Contains("添加物"),"happy complaint has additive opening");
  c.kind="配料争议";Check(DarkCuisineFoodCases.EvidenceOpening(c).Contains("配料"),"ingredient complaint has distinct opening");
  foreach(string kind in new[]{"成交记录","顾客投诉","暗访购买","现场查获","整改违规"})Check(DarkCuisineFoodCases.EvidenceStory(c,kind).Length<=40,"short evidence scene "+kind);
  foreach(var e in c.evidence)e.revoked=true;Check(!DarkCuisineFoodCases.EvidenceOpening(c).Contains("顾客质疑"),"revoked evidence cannot drive accusation");
  int cash=PlayerStore.Instance.playerCash,score=DarkCuisineFoodCases.Score(First());
  DarkCuisineFoodCases.Details();DarkCuisineFoodCases.Brief(c);Check(PlayerStore.Instance.playerCash==cash&&DarkCuisineFoodCases.Score(First())==score,"narrative display does not add evidence or charge cash");
  DarkCuisineFoodCases.Loaded();Check(First().evidence.All(e=>!string.IsNullOrEmpty(e.reason)),"narrative persists in existing evidence save format");
 }
}

