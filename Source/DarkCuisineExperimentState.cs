using System;
using System.Collections.Generic;
using UnityEngine;

public static partial class DarkCuisineExperiments {
 const string SaveKey="laboratory_v1";
 public enum Force {None,Success,Failure}
 public static int Generation {get;private set;}
 static bool subscribed,running;
 [Serializable] public class Entry {public string id;public bool unlocked,developerUnlocked;public int discovered=-1,successes,failures,streak;}
 [Serializable] public class Attempted {public string combination;public int attempts,failures;}
 [Serializable] public class Result {public string request,recipe,combination,output,message;public int day;public bool success,technical,duplicate,forced,newDiscovery;}
 [Serializable] public class DayRecord {public int day,attempts,successes,failures,unstable,forced;public bool reported;public List<string> discoveries=new List<string>();}
 [Serializable] public class SaveData {public int version=1,sequence;public string epoch;public List<Entry> entries=new List<Entry>();public List<Attempted> combinations=new List<Attempted>();public List<Result> recent=new List<Result>();public List<DayRecord> days=new List<DayRecord>();public List<string> diagnostics=new List<string>();}
 static int Today {get{return StoreStation.Instance==null?-1:StoreStation.Instance.dayCounter;}}
 static int Increment(int n){return n==int.MaxValue?n:n+1;}
 public static void Register(){if(subscribed)return;subscribed=true;ModHook.OnGameLoadedNormal+=Loaded;ModHook.OnNewGameStarted+=NewGame;ModHook.OnHandlingNightlyServicesLate+=Night;}
 public static void Unregister(){if(subscribed){ModHook.OnGameLoadedNormal-=Loaded;ModHook.OnNewGameStarted-=NewGame;ModHook.OnHandlingNightlyServicesLate-=Night;subscribed=false;}Invalidate();}
 static void NewGame(string scenario){Loaded();}
 static void Invalidate(){unchecked{Generation++;}DarkCuisineLaboratoryUI.Close();DarkCuisineKitchen.CloseForSaveChange();}
 static void Loaded(){Invalidate();Read();}
 public static SaveData Read(){
  try{
   string raw=ModHelper.GetModData(Mod,SaveKey,"");
   if(string.IsNullOrEmpty(raw)){var empty=new SaveData{epoch=Guid.NewGuid().ToString("N")};ModHelper.SetModData(Mod,SaveKey,Newtonsoft.Json.JsonConvert.SerializeObject(empty));return empty;}
   var s=Newtonsoft.Json.JsonConvert.DeserializeObject<SaveData>(raw);if(s==null||s.version!=1||string.IsNullOrEmpty(s.epoch)||s.sequence<0)throw new InvalidOperationException("unsupported laboratory save");
   if(s.entries==null)s.entries=new List<Entry>();if(s.combinations==null)s.combinations=new List<Attempted>();if(s.recent==null)s.recent=new List<Result>();if(s.days==null)s.days=new List<DayRecord>();if(s.diagnostics==null)s.diagnostics=new List<string>();return s;
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Laboratory save retained: "+e.Message);return null;}
 }
 static Entry EntryFor(SaveData s,string id){var entry=s.entries.Find(x=>x.id==id);if(entry==null){entry=new Entry{id=id};s.entries.Add(entry);}return entry;}
 public static bool Unlocked(string id){var definition=Find(id);if(definition==null)return false;var s=Read();return s!=null&&s.entries.Exists(x=>x.id==definition.id&&x.unlocked);}
 public static string NewRequest(){var s=Read();return s==null||s.sequence==int.MaxValue?null:s.epoch+":"+(s.sequence+1)+":"+Guid.NewGuid().ToString("N");}
 public static string CombinationKey(string main,string aux,string method){return main+"|"+aux+"|"+method;}
 static Result Problem(string message){return new Result{technical=true,message=message,day=Today};}
 public static Result Run(string main,string aux,string method,string request,bool confirmed,Force force=Force.None,int expectedGeneration=-1){
  if(running)return Problem("实验正在处理中，请勿重复点击。");running=true;
  try{return RunOnce(main,aux,method,request,confirmed,force,expectedGeneration);}
  catch(Exception e){Debug.LogWarning("[DarkCuisine] Laboratory execution: "+e);return Problem("研发遇到程序异常，请检查库存并保留日志；本次异常不计为普通研发失败。");}
  finally{running=false;}
 }
 static Result RunOnce(string main,string aux,string method,string request,bool confirmed,Force force,int expectedGeneration){
  if(Today<0||expectedGeneration>=0&&expectedGeneration!=Generation)return Problem("存档已变化，请重新打开工作台。");
  var s=Read();if(s==null)return Problem("研发记录暂不可用，未消耗材料，请保留日志。");
  string[] token=request==null?new string[0]:request.Split(':');int sequence;
  if(token.Length!=3||token[0]!=s.epoch||!int.TryParse(token[1],out sequence))return Problem("实验请求已过期，请重新选择材料。");
  if(sequence<=s.sequence)return new Result{duplicate=true,message="这次请求已经处理，不会再次扣料或发放产物。",day=Today};
  if(sequence!=s.sequence+1)return Problem("研发状态已变化，请重新准备实验。");
  var needs=Needs(main,aux,method);if(needs==null)return Problem("请选择有效的食材和加工方式。");
  var definition=Combination(main,aux,method);
  if((definition==null||!Unlocked(definition.id))&&!confirmed)return Problem("未知组合可能消耗材料而无法成功，请先确认本次投入。");
  if(definition!=null)needs=definition.needs;
  // Validate costs before deciding an ordinary research result.
  var quantities=new Dictionary<string,int>();foreach(string n in needs){int count;quantities.TryGetValue(n,out count);quantities[n]=count+1;}foreach(var need in quantities)if(DarkCuisineKitchen.MaterialCount(need.Key)<need.Value)return Problem("材料不足："+DarkCuisineRecipes.Name(need.Key)+"；未开始实验。");
  Entry e=definition==null?null:EntryFor(s,definition.id);
  bool success=definition!=null&&(force==Force.Success||force!=Force.Failure&&(e.streak>=GuaranteedAfterFailures||UnityEngine.Random.value<definition.successRate));
  string output=success?definition.item:FailedItem;
  var result=new Result{request=request,recipe=definition==null?"":definition.id,combination=CombinationKey(main,aux,method),output=output,success=success,forced=force!=Force.None,day=Today,newDiscovery=success&&!e.unlocked};
  result.message=definition==null?"无法稳定融合。已消耗本组材料，得到失败实验品 ×1。":success?(result.newDiscovery?"研发成功，发现「":"实验成功：「")+definition.name+"」×1；正式配方已解锁。":"本次配方未能稳定成形。已消耗本组材料，得到失败实验品 ×1。";
  if(force!=Force.None)result.message="【F9 强制结果】"+result.message;
  if(e!=null){if(success){e.successes=Increment(e.successes);e.streak=0;e.unlocked=true;if(e.discovered<0)e.discovered=Today;}else{e.failures=Increment(e.failures);e.streak=Math.Min(GuaranteedAfterFailures,e.streak+1);}}
  var combo=s.combinations.Find(x=>x.combination==result.combination);if(combo==null){combo=new Attempted{combination=result.combination};s.combinations.Add(combo);}combo.attempts=Increment(combo.attempts);if(!success)combo.failures=Increment(combo.failures);
  var day=s.days.Find(x=>x.day==Today);if(day==null){day=new DayRecord{day=Today};s.days.Add(day);}day.attempts=Increment(day.attempts);if(definition==null)day.unstable=Increment(day.unstable);if(force!=Force.None)day.forced=Increment(day.forced);if(success)day.successes=Increment(day.successes);else day.failures=Increment(day.failures);if(result.newDiscovery&&!day.discoveries.Contains(definition.id))day.discoveries.Add(definition.id);
  while(s.days.Count>60)s.days.RemoveAt(0);s.recent.Add(result);while(s.recent.Count>32)s.recent.RemoveAt(0);s.sequence=sequence;
  string before=ModHelper.GetModData(Mod,SaveKey,""),after=null;int generation=Generation;string failure;
  bool committed=DarkCuisineKitchen.TryProduce(output,needs,1,out failure,()=>{if(generation!=Generation)throw new InvalidOperationException("save changed before research commit");after=Newtonsoft.Json.JsonConvert.SerializeObject(s);ModHelper.SetModData(Mod,SaveKey,after);if(ModHelper.GetModData(Mod,SaveKey,"")!=after)throw new InvalidOperationException("research save was not committed");});
  if(!committed){
   if(generation==Generation&&after!=null&&ModHelper.GetModData(Mod,SaveKey,"")==after)try{ModHelper.SetModData(Mod,SaveKey,before);}catch(Exception ex){Debug.LogWarning("[DarkCuisine] Research metadata rollback: "+ex.Message);}
   if(generation==Generation)Diagnostic("程序执行未提交："+failure);return Problem(failure+" 本次不计普通研发失败，不增加保底计数。");
  }
  if(generation==Generation)Diagnostic((force==Force.None?"正式":"F9 强制")+"实验 #"+sequence+"：扣除 "+string.Join("、",needs)+"；生成 "+output+" ×1；已提交，重复请求不再发放。");return result;
 }
 static void Diagnostic(string text){try{var s=Read();if(s==null)return;s.diagnostics.Add(text);while(s.diagnostics.Count>16)s.diagnostics.RemoveAt(0);ModHelper.SetModData(Mod,SaveKey,Newtonsoft.Json.JsonConvert.SerializeObject(s));}catch(Exception e){Debug.LogWarning("[DarkCuisine] Lab diagnostic: "+e.Message);}}
 static void Night(){try{var s=Read();if(s==null||PlayerStore.Instance==null)return;var d=s.days.Find(x=>x.day==Today);if(d==null||d.reported)return;d.reported=true;ModHelper.SetModData(Mod,SaveKey,Newtonsoft.Json.JsonConvert.SerializeObject(s));string names="";foreach(string id in d.discoveries){var definition=Find(id);if(definition!=null)names+=(names.Length>0?"、":"")+definition.name;}string line="料理研发：今日实验 "+d.attempts+" 次，成功 "+d.successes+"，失败 "+d.failures+(d.unstable>0?"；无法稳定融合 "+d.unstable+" 次":"")+(d.forced>0?"；其中 F9 强制 "+d.forced+" 次":"")+(names.Length>0?"；新发现："+names:"")+"。";PlayerStore.Instance.AddNightLog(line,"9c3738");DarkCuisineHistory.Add(line);}catch(Exception e){Debug.LogWarning("[DarkCuisine] Lab day report: "+e.Message);}}
 public static string Book(Definition d){var s=Read();if(s==null)return "研发记录暂不可用。";var e=s.entries.Find(x=>x.id==d.id);if(e==null)return "未发现的实验条目\n还没有留下可用的研发记录。";if(!e.unlocked)return "未发现的实验条目\n"+d.hint+"\n失败 "+e.failures+" 次；连续失败 "+e.streak+" / "+GuaranteedAfterFailures+"。";var names=new List<string>();foreach(string n in d.needs)names.Add(DarkCuisineRecipes.Name(n)+" ×1");return d.name+"\n第 "+e.discovered+" 天发现；成功 "+e.successes+" 次，失败 "+e.failures+" 次。\n材料："+string.Join("、",names.ToArray())+"\n工艺："+Process(d.method)+"\n"+d.description+"\n"+(d.dependency?"特殊效果：按原有 0～6 级独立依赖机制生效。":d.risk>0?"销售可能引起对应食品风险；研发本身不产生交易证据。":"正常料理，不增加食品风险。")+(e.developerUnlocked?"\n此条曾由 F9 开发操作解锁。":"");}
 public static void DeveloperUnlock(string id){var d=Find(id);var s=Read();if(d==null||s==null)return;var e=EntryFor(s,d.id);e.unlocked=true;e.developerUnlocked=true;if(e.discovered<0)e.discovered=Today;ModHelper.SetModData(Mod,SaveKey,Newtonsoft.Json.JsonConvert.SerializeObject(s));Diagnostic("F9 解锁配方："+d.id+"，没有发放成品。");}
 public static void DeveloperReset(string id){var d=Find(id);var s=Read();if(d==null||s==null)return;s.entries.RemoveAll(x=>x.id==d.id);string combo=CombinationKey(Array.Find(Mains,x=>x.item==d.mainItem).key,Array.Find(Auxiliaries,x=>x.item==d.auxItem).key,d.method);s.combinations.RemoveAll(x=>x.combination==combo);s.recent.RemoveAll(x=>x.recipe==d.id);ModHelper.SetModData(Mod,SaveKey,Newtonsoft.Json.JsonConvert.SerializeObject(s));Diagnostic("F9 重置指定研发记录："+d.id+"；请求序号保留，旧请求不能重发产物。");}
}

