using HarmonyLib;

// Native first-click typewriter completion is retained. Only inspector lines wait
// for a second press after completion; choice scheduling stays entirely native.
[HarmonyPatch(typeof(DialogUIManager),"OnCurrentTextDisplayed")]
public static class DarkCuisineInvestigatorReading {
 public static bool IsInvestigator(string id){return id=="dc_food_investigator"||id=="dc_test_investigator";}
 static void Postfix(Dialogue ___currentDialog,bool __runOriginal,ref bool ___isSkipCurrentDialog,ref bool ___isWaitingForManualAdvance,ref bool ___isAutoAdvancePending,ref bool ___isEndPending,ref int ___advanceSerial){
  if(!__runOriginal||___currentDialog==null)return;
  var store=PlayerStore.Instance;var client=store==null||store.currentClientInstance==null?null:store.currentClientInstance.GetClientBlueprint();
  if(client==null||!IsInvestigator(client.identifier)||___currentDialog.choices.Count>0)return;
  unchecked{___advanceSerial++;}
  ___isSkipCurrentDialog=false;___isAutoAdvancePending=false;
  ___isEndPending=___currentDialog.nextDialogue==null;
  ___isWaitingForManualAdvance=!___isEndPending;
 }
}
