using Newtonsoft.Json.Linq;
partial class Program {
 static void PersistenceRegression(){
  foreach(string id in new[]{"raw_meat","small_raw_meat","morsel","small_morsel","dc_ing_rat_morsel","dc_ing_rat_meat","dc_ing_rat_mince","dc_ing_rat_patty"})Check(!DarkCuisineConfiscation.IsTarget(new GameItem{identifier=id}),"ordinary meat is not confiscation target "+id);
  Reset();ModHelper.SetModData(Mod,"food_cases_v1","{\"version\":1,\"sequence\":67,\"active\":\"\",\"lastPenalty\":\"\",\"log\":\"legacy header without collections\"}");
  Check(DarkCuisineFoodCases.Read().cases.Count==0,"legacy omitted collections load without fabricated evidence");
  Sale();var raw=ModHelper.GetModData(Mod,"food_cases_v1","");var json=JObject.Parse(raw);
  Check(json["cases"] is JArray && json["trades"] is JArray,"production serializer writes actual case and trade arrays");
  Check(((JArray)json["cases"]).Count==1 && ((JArray)json["trades"]).Count==1,"new transaction persists after affected legacy header");
  Check(((JArray)json["cases"][0]["evidence"]).Count==1,"nested evidence survives production save");
  DarkCuisineFoodCases.Loaded();Check(DarkCuisineFoodCases.Current(DarkCuisineFoodCases.Read())!=null,"reload has a current case for investigator");
  Check(DarkCuisineFoodCases.Read().sequence>67,"legacy case sequence retained");
  Check(!raw.Contains("snapshot"),"internal snapshot excluded from persisted document");
 }
}


