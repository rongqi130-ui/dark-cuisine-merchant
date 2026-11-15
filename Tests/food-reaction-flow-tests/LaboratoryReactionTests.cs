using System;
partial class Program {
 static void LaboratoryReactionTests(){foreach(var d in DarkCuisineExperiments.Definitions){ModHelper.data.Clear();PlayerStore.Instance=new PlayerStore{saleId=d.item,currentClientInstance=new StoreClientInstance{client=new StoreClient{identifier="native_food_buyer",acceptDealDialogue=new Dialogue().SetText("CLIENT","原交易完成")}}};DialogUIManager.Instance=new DialogUIManager();PlayerStore.Instance.SellItemFromTable();Check(DialogUIManager.Instance.GetCurrentDialog().plainText==d.reaction,"lab dish actual Harmony sale feedback: "+d.id);Check(DarkCuisineFoodReactions.Kind(d.item)==(d.dependency?3:d.risk>0?2:1),"lab dish feedback category: "+d.id);}}
}

