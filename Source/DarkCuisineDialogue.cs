using System;

// Native bubbles display choiceNextDialogue.plainText; SelectChoice then advances
// to its nextDialogue. The option line and the NPC reply must be separate nodes.
public static class DarkCuisineDialogue {
 public static Dialogue Add(Dialogue root,string label,string description,Func<string> commit,Func<bool> enabled=null){
  var reply=new Dialogue().SetText("CLIENT","");
  var option=new Dialogue().SetText("PLAYER",label);option.nextDialogue=reply;
  root.AddChoice(DirectoryMaster.Item("$",true),label,description,option,()=>reply.SetText("CLIENT",commit()),enabled);
  return reply;
 }
 public static void Page(Dialogue root,string label,Dialogue page){
  var option=new Dialogue().SetText("PLAYER",label);option.nextDialogue=page;
  root.AddChoice(DirectoryMaster.Item("$",true),label,"",option,null,null);
 }
}
