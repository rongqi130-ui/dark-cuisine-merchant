using HarmonyLib;

// Observe the game's exact buyer payment, not a cash delta that another mod can change.
[HarmonyPatch(typeof(StoreClient),"OnItemBought")]
public static class DarkCuisineCasePaymentPatch {
 static void Postfix(StoreClient __instance,GameItem __0,int __1,bool __runOriginal){DarkCuisineFoodCases.ObservePayment(__instance,__0,__1,__runOriginal);}
}
