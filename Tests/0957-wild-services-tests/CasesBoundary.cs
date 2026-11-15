// Isolate native service registration and referral tickets from the case engine.
// Real case integration is separately exercised in cases-0957-tests.
public static class DarkCuisineFoodCases { public class Case{public string id;} public static int Generation=>0;public static object Read()=>null;public static Case Current(object s)=>null;public static string Act(string id,string action)=>"";public static string Details()=>"";public static bool NeedsDecisionVisit()=>true;
 const string M="dark.cuisine.merchant";
 static int Get(string k)=>ModHelper.GetModDataInt(M,"penalty_"+k,0);
 public static void Loaded(){}public static void Invalidate(){}
 public static bool BusinessReady(int day)=>false;
 public static bool HasCandidate()=>false;
 public static bool HasFormal()=>Get("case_active")==1;
 public static bool Due()=>false;
 public static string Arrive()=>"";
 public static string Summary()=>"";
 public static void Configure(StoreClient c){}
 public static bool TryUndercover(StoreClientManager m)=>false;
 public static void Refund(string t){}
 public static void WildClosed(){ModHelper.SetModDataInt(M,"penalty_case_active",0);}
}
public static class DarkCuisineConfiscation {public const string Rules="inspection boundary";}


