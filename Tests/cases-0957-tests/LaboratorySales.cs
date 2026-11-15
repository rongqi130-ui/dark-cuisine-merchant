using System;using System.Linq;
partial class Program {
 static void EligibleBuyer(){var c=PlayerStore.Instance.currentClientInstance.client;c.IsPersonalConsumption=c.CanReturn=c.CanReturnAsBuyer=true;c.spriteName="native_sprite";}
 static void LaboratorySales(){
 foreach(var d in DarkCuisineExperiments.Definitions){Reset();EligibleBuyer();var item=Stock(d.item);var attempt=DarkCuisineFoodCases.Capture(PlayerStore.Instance,item);Check(attempt!=null,"experimental FOOD accepted by existing sale capture "+d.id);item.owned=false;PlayerStore.Instance.playerCash+=d.value;Check(DarkCuisineFoodCases.Complete(PlayerStore.Instance,item,attempt,true,d.value,true),"experimental sale confirmed by real ownership and paid delta "+d.id);DarkCuisineSalePatch.RecordSale(PlayerStore.Instance,d.item);Check(ModHelper.GetModDataInt(Mod,d.risk>0?"sales_dark":"sales_normal",0)==1,"sale report classification "+d.id);var state=DarkCuisineFoodCases.Read();Check(d.risk>0?state.cases.Count==1&&state.cases[0].severity==d.severity:state.cases.Count==0,"existing case linkage /normal exclusion "+d.id);Check(DarkCuisinePenalty.RiskPerUnit(d.item)==d.risk,"explicit configured food risk "+d.id);Check(ModHelper.GetModDataInt(Mod,"guest_0_level",0)==(d.dependency?1:0),"existing dependency eligibility "+d.id);if(d.dependency)Check(ModHelper.GetModData(Mod,"guest_0_product","")==d.item,"return guest remembers experimental product "+d.id);}
 foreach(string old in new[]{"happy_drink","happy_jelly","happy_pudding","soaked_pudding"}){Reset();EligibleBuyer();DarkCuisineSalePatch.RecordSale(PlayerStore.Instance,"dc_food_"+old);Check(ModHelper.GetModDataInt(Mod,"guest_0_level",0)==1,"original four dependency sales retained "+old);}
 Reset();EligibleBuyer();var d2=DarkCuisineExperiments.Definitions[6];for(int i=0;i<9;i++)DarkCuisineGuestDependency.RecordSale(PlayerStore.Instance,d2.item);Check(ModHelper.GetModDataInt(Mod,"guest_0_level",0)==6,"new happy foods share existing level-six cap");
 }
}

