using System;

// Kept separate so the real checkout and saved coupon can be exercised together.
public static class DarkCuisineSupplyDiscount {
 const string Mod="dark.cuisine.merchant",Prefix="wild_benefit_";
 static int Get(string key){return ModHelper.GetModDataInt(Mod,Prefix+key,0);}
 static void Set(string key,int value){ModHelper.SetModDataInt(Mod,Prefix+key,value);}
 public static bool Pending {get{return Get("coupon")==1;}}
 public static void Grant(){Set("coupon_serial",Get("coupon_serial")+1);Set("coupon",1);}
 public sealed class PurchaseQuote {public long Gross,Eligible,Saving,Payable;public int Token;}
 public static PurchaseQuote Quote(long gross,long eligible){
  gross=Math.Max(0,gross);eligible=Math.Max(0,Math.Min(gross,eligible));long saving=Pending?eligible/5:0;
  return new PurchaseQuote{Gross=gross,Eligible=eligible,Saving=saving,Payable=gross-saving,Token=Get("coupon_serial")};
 }
 public static bool Consume(PurchaseQuote quote){
  if(quote==null)return false;if(quote.Saving==0)return true;
  if(!Pending||quote.Token!=Get("coupon_serial"))return false;
  Set("coupon",0);return true;
 }
}
