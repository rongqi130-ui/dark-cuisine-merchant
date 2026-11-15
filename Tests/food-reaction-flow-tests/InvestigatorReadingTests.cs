using System;
partial class Program {
 static void InvestigatorReadingTests(){
  foreach(string id in new[]{"dc_food_investigator","dc_test_investigator"}){
   PlayerStore.Instance.currentClientInstance=new StoreClientInstance{client=new StoreClient{identifier=id}};
   var first=new Dialogue().SetText("CLIENT","请核对这笔交易。");var second=new Dialogue().SetText("CLIENT","你可以提出异议。");first.nextDialogue=second;
   int ended=0;first.endAction=()=>ended++;
   var ui=new DialogUIManager{globalAuto=true};DialogUIManager.Instance=ui;ui.Display(first);ui.typing=true;ui.Click();
   Check(ReferenceEquals(ui.GetCurrentDialog(),first)&&!ui.typing,"first inspector click reveals current line "+id);
   ui.NativeTick();Check(ReferenceEquals(ui.GetCurrentDialog(),first),"native auto timer cannot skip inspector line "+id);
   ui.Click();Check(ReferenceEquals(ui.GetCurrentDialog(),second)&&ended==1,"second inspector click advances once "+id);
   ui.NativeTick();Check(ReferenceEquals(ui.GetCurrentDialog(),second),"last inspector line waits for click "+id);
   var choice=new Dialogue().SetText("CLIENT","请选择处理方式。");choice.choices.Add(new object());ui.Display(choice);ui.NativeTick();Check(ui.GetCurrentDialog()==null,"choice page retains native scheduling "+id);
  }
  PlayerStore.Instance.currentClientInstance=new StoreClientInstance{client=new StoreClient{identifier="vanilla"}};
  var other=new DialogUIManager();other.Display(new Dialogue().SetText("CLIENT","原版顾客"));other.NativeTick();Check(other.GetCurrentDialog()==null,"ordinary customers keep original automatic flow");
 }
}

