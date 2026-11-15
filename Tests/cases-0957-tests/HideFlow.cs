using System;using System.Linq;
partial class Program {
 static void HideFlow(){
  Reset();Eligible();var tx=Sale();DarkCuisineFoodCases.Complaint(tx,"hide-flow");Sale();Sale();var c=First();
  var actor=new StoreClient{identifier="dc_food_investigator"};DarkCuisineFoodCases.Configure(actor);actor.mainDialogue.start();
  Check(First().observationPending&&!First().observationComplete,"arrival waits for explicit inspection confirmation");
  Check(actor.mainDialogue.choices.Count==2&&!actor.mainDialogue.choices.Any(x=>x.text.Contains("藏")||x.text.Contains("整理")),"no hiding or preparation choice in actual menu");
  Check(!actor.mainDialogue.plainText.Contains("垃圾桶")&&!actor.mainDialogue.plainText.Contains("海报"),"investigator never teaches hiding places");
  int score=DarkCuisineFoodCases.Score(First());var stock=Stock("dc_ing_concentrate");
  // Player moves an item before selecting any dialogue option.
  EmporiumEntry.Instance.invElement.children.Remove(stock);EmporiumEntry.Instance.invElement.childItems.Remove(stock);stock.parents.Clear();Put(EmporiumEntry.Instance.trashcanInvElement,stock);
  Check(First().observationPending&&stock.destroyed==0&&DarkCuisineFoodCases.Score(First())==score,"moving stock before choice cannot trigger inspection");
  actor.mainDialogue.choices[0].action();Check(!First().observationPending&&First().observationComplete&&DarkCuisineFoodCases.Score(First())==score&&stock.destroyed==0,"confirmation reads current post-hiding inventory");
  DarkCuisineFoodCases.Act(c.id,"observe");Check(DarkCuisineFoodCases.Score(First())==score,"completed inspection cannot replay evidence");
  Reset();c=Strong("dc_food_boiled_rat_burger");DarkCuisineFoodCases.Act(c.id,"refuse");actor=new StoreClient{identifier="dc_food_investigator"};DarkCuisineFoodCases.Configure(actor);actor.mainDialogue.start();
  Check(First().searchPending&&!actor.mainDialogue.choices.Any(x=>x.text.Contains("藏")||x.text.Contains("整理")),"confiscation awaits confirmation without dedicated hiding choice");
  DarkCuisineFoodCases.Loaded();Check(First().searchPending,"unconfirmed confiscation persists over load");
 }
}

