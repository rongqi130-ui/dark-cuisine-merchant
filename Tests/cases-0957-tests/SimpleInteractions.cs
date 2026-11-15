using System;using System.Collections.Generic;using System.Linq;
partial class Program {
 static void SimpleInteractions(){
  foreach(string preset in new[]{"weak","ingredient","happy","review"}){
   Reset();DarkCuisineFoodCases.PrepareDebugScenario(preset);var actor=PlayerStore.Instance.storeClientManager.clientStack.Single();actor.mainDialogue.start();
   var pages=new Queue<(Dialogue,int)>();pages.Enqueue((actor.mainDialogue,0));int seen=0;
   while(pages.Count>0){var pair=pages.Dequeue();var page=pair.Item1;if(pair.Item2>3)continue;page.start?.Invoke();
    Check(page.choices.Count<=2,"two options maximum in "+preset+" depth "+pair.Item2);seen++;
    foreach(var line in (page.plainText??"").Split('\n'))Check(line.Length<=40,"short dialogue or numeric line "+preset);
    foreach(var choice in page.choices){var target=choice.next?.nextDialogue;if(choice.action==null&&target!=null)pages.Enqueue((target,pair.Item2+1));}
   }
   Check(seen<=4,"compact navigation "+preset);
  }
  Reset();Eligible();Set("inspector_noticed",0);Sale();int cash=PlayerStore.Instance.playerCash;
  Check(!DarkCuisineFoodCases.NeedsDecisionVisit()&&Get("inspector_noticed")==1,"first reminder logged without decision visit");
  Check(PlayerStore.Instance.playerCash==cash&&!First().remedy,"automatic reminder cannot debit or order remedy");
  Reset();var c=Strong();DarkCuisineFoodCases.Act(c.id,"remedy");StoreStation.Instance.dayCounter+=3;
  Check(!DarkCuisineFoodCases.NeedsDecisionVisit()&&!DarkCuisineFoodCases.Open(First()),"clean due review auto completes without arrival");
  Reset();c=Strong();DarkCuisineFoodCases.Act(c.id,"remedy");Sale();StoreStation.Instance.dayCounter+=3;var before=First().penaltyRound;DarkCuisineFoodCases.Arrive();Check(First().penaltyRound==before&&First().remedy,"arrival does not execute contested review before choice");
  Reset();c=Strong();Check(DarkCuisineFoodCases.NeedsDecisionVisit(),"formal case still needs player decision");
  Check(DarkCuisineFoodCases.Details().Contains("顾客投诉")&&DarkCuisineFoodCases.Details().Contains("采购记录"),"food affairs contains evidence and procurement details");
 }
}


