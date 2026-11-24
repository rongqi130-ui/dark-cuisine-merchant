using System;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Reflection;using E=DarkCuisineExperiments;
partial class Program {
 static int checks;static Type K=typeof(DarkCuisineKitchen);const string Mod=E.Mod;
 static void Check(bool c,string s){checks++;if(!c)throw new Exception("FAIL "+s);}
 static object Call(string n,params object[] a)=>K.GetMethod(n,BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,a);
 static IList Dishes(){Call("Catalog");return (IList)K.GetField("dishes",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);}
 static string Field(object o,string n)=>(string)o.GetType().GetField(n).GetValue(o);
 static GameItem Stock(string key,GameInventory inv=null,int count=1){var i=ItemSpawner.Spawn(E.Physical(key));i.unitCount=count;DarkCuisineWater.PrepareNew(i);(inv??EmporiumEntry.Instance.invElement).Put(i);return i;}
 static void Costs(E.Definition d,int n=1){foreach(string k in d.needs)Stock(k,count:n);}
 static void Reset(){DarkCuisineLaboratoryUI.Close();DarkCuisineKitchen.CloseForSaveChange();ModHelper.profiles.Clear();ModHelper.profile="A";ModHelper.throwAfterSave=false;GraphUtils.calls=GraphUtils.failAt=0;GraphUtils.callback=null;ItemSpawner.missing=null;EmporiumEntry.Instance=new();EmporiumEntry.Instance.invElement.capacity=10000;StoreStation.Instance.dayCounter=4;PlayerStore.Instance.logs.Clear();DarkCuisineHistory.logs.Clear();ModHook.OnGameLoadedNormal?.Invoke();UnityEngine.Random.value=.99f;}
 static (string,string) Keys(E.Definition d)=>(Array.Find(E.Mains,x=>x.item==d.mainItem).key,Array.Find(E.Auxiliaries,x=>x.item==d.auxItem).key);
 static E.Result Run(E.Definition d,E.Force f=E.Force.Success,string token=null){var k=Keys(d);return E.Run(k.Item1,k.Item2,d.method,token??E.NewRequest(),true,f,E.Generation);}
 static int Count(string id)=>EmporiumEntry.Instance.invElement.childItems.Where(i=>i.identifier==id).Sum(i=>i.unitCount);
 static void Setup(){var dir=new ModItemDirectory();DarkCuisineRecipes.Register(dir);E.RegisterItems(dir);ItemSpawner.factories[DarkCuisineRat.MorselId]=()=>DarkCuisineRat.Create(dir,true);E.Register();}
 static void Main(){Setup();Definitions();Flows();Safety();Saves();Production();UIAndF9();WorkbenchPosition();FoodGrants(); NativeMeat();Console.WriteLine("PASS laboratory source-linked isolation: "+checks+" assertions");}
 static void Definitions(){Reset();Check(E.Definitions.Length==10,"ten definitions");Check(E.Definitions.Select(x=>x.item).Distinct().Count()==10&&E.Definitions.All(x=>x.item.StartsWith("dc_lab_food_")),"stable non-conflicting item IDs");Check(E.Mains.Length==8&&E.Auxiliaries.Length==5&&E.Methods.Length==3,"finite slots");Check(DarkCuisineRecipes.recipes.Length==30&&Dishes().Count==36,"original 33 cards /36 outputs retained");var roots=Dishes().Cast<object>().Select(x=>DarkCuisineKitchen.RecipeRoot(Field(x,"output"))).Distinct().Count();Check(roots==33,"33 original recipe cards");
 foreach(var d in E.Definitions){var k=Keys(d);Check(E.Combination(k.Item1,k.Item2,d.method)==d,"exact stable combination "+d.id);var p=ItemSpawner.Spawn(d.item);Check(p.type=="FOOD"&&p.unitValue==d.value&&p.name==d.name,"food registration/name/value "+d.id);Check(!p.useSpriteFromMod&&!string.IsNullOrEmpty(p.spritePath),"native artwork fallback "+d.id);Check(DarkCuisinePricing.BaseValue(d.item)==d.value,"price registry "+d.id);Check(DarkCuisineClassification.IsHappy(d.item)==d.dependency,"explicit dependency "+d.id);Check(!E.Book(d).Contains(d.name)&&!E.Book(d).Contains("材料："),"hidden encyclopedia "+d.id);}
 Check(E.Definitions.Count(x=>x.dependency)==2,"only two happy experiments");foreach(string id in new[]{"happy_drink","happy_jelly","happy_pudding","soaked_pudding"})Check(DarkCuisineClassification.IsHappy("dc_food_"+id),"legacy happy rule "+id);
 var loaded=new LoadedMod();loaded.Sprites[E.Definitions[0].icon]=new();ModLoader.Mods.Add(loaded);Check(ItemSpawner.Spawn(E.Definitions[0].item).useSpriteFromMod,"loaded existing bitmap reused");ModLoader.Mods.Clear();var failed=ItemSpawner.Spawn(E.FailedItem);Check(failed.type=="FOOD"&&failed.unitValue==8&&DarkCuisinePricing.BaseValue(E.FailedItem)==8&&failed.name=="不可名状的料理","failed sample renamed and valued at 8");}
 static void Flows(){foreach(var d in E.Definitions){Reset();Costs(d);string token=E.NewRequest();var r=Run(d,token:token);Check(r.success&&r.newDiscovery&&Count(d.item)==1,"one success product "+d.id);Check(E.Unlocked(d.recipe)&&E.Unlocked(d.item),"one stable production unlock "+d.id);foreach(string key in d.needs)Check(DarkCuisineKitchen.MaterialCount(key)==0,"real consumption "+d.id+key);Check(E.Read().entries[0].successes==1&&E.Read().entries[0].discovered==4,"success stats date");Check(E.Book(d).Contains(d.name)&&E.Book(d).Contains("材料：")&&E.Book(d).Contains(E.Process(d.method)),"discovered details");Check(Run(d,token:token).duplicate&&Count(d.item)==1,"duplicate blocked");}
 Reset();var def=E.Definitions[0];Costs(def);var ordinary=Run(def,E.Force.None);Check(ordinary.success&&ordinary.newDiscovery&&Count(def.item)==1,"valid recipe succeeds on first ordinary attempt");Check(E.Read().entries[0].streak==0&&E.Read().entries[0].failures==0,"no failure or streak for valid recipe");Check(E.Book(def).Contains(def.name)&&E.Book(def).Contains("材料："),"valid recipe reveals details");
 Reset();Costs(def);var forcedFail=Run(def,E.Force.Failure);Check(!forcedFail.success&&!forcedFail.technical&&Count(E.FailedItem)==1,"F9 forced failure still fails valid recipe");Check(E.Read().entries[0].failures==1,"forced failure still recorded for compatibility");
 Reset();Stock("patty");Stock("sauce");string t=E.NewRequest();var invalid=E.Run("patty","sauce","soak",t,false);Check(invalid.technical&&DarkCuisineKitchen.MaterialCount("patty")==1&&E.Read().sequence==0,"undefined combo requires confirmation");invalid=E.Run("patty","sauce","soak",t,true,E.Force.Success);Check(!invalid.success&&!invalid.technical&&Count(E.FailedItem)==1&&!E.Read().entries.Any(),"undefined even forced success only failed sample");Check(invalid.message.Contains("无法稳定融合"),"clear undefined result");
 Reset();Costs(def,40);string original=E.NewRequest();Run(def,E.Force.Failure,original);for(int i=1;i<40;i++)Run(def,E.Force.Failure);Check(E.Read().recent.Count==32&&E.Read().diagnostics.Count==16&&E.Read().combinations.Count==1,"bounded deduplicated logs");Check(Run(def,token:original).duplicate&&Count(E.FailedItem)==40,"old nonce protected after history pruning");ModHook.OnHandlingNightlyServicesLate();ModHook.OnHandlingNightlyServicesLate();Check(PlayerStore.Instance.logs.Count==1&&PlayerStore.Instance.logs[0].Contains("40 次")&&DarkCuisineHistory.logs.Count==1,"one aggregated daily report");}
 static void Safety(){var d=E.Definitions[0];Reset();Check(Run(d).technical&&E.Read().entries.Count==0,"missing inputs no stats");Reset();Costs(d);var rat=EmporiumEntry.Instance.invElement.childItems.First(i=>DarkCuisineRat.IsRat(i));rat.pinned=true;Check(Run(d).technical&&rat.unitCount==1,"favorite protected");rat.pinned=false;rat.owned=false;Check(Run(d).technical&&rat.unitCount==1,"nonowned protected");
 foreach(string protection in new[]{"pinned","unowned","locked","owned"}){Reset();var bag=Stock("bag");bag.container=new GameInventory();bag.pinned=protection=="pinned";bag.owned=protection!="unowned";bag.container.locked=protection=="locked";foreach(string k in d.needs)Stock(k,bag.container);var r=Run(d);Check(protection=="owned"?r.success:r.technical,"container protection "+protection);Check(bag.container.childItems.Count==(protection=="owned"?0:3),"container costs "+protection);}
 Reset();Costs(d);EmporiumEntry.Instance.invElement.capacity=3;Check(Run(d).success&&Count(d.item)==1,"full bag consumes ingredients before checking output space");
 foreach(string failure in new[]{"spawn","placement","debit","save"}){Reset();Costs(d);var inputs=EmporiumEntry.Instance.invElement.childItems.ToArray();if(failure=="spawn")ItemSpawner.missing=d.item;if(failure=="placement")GraphUtils.failAt=1;if(failure=="debit")inputs[1].throwAfterDebit=true;if(failure=="save")ModHelper.throwAfterSave=true;var r=Run(d);Check(r.technical&&inputs.All(x=>x.unitCount==1&&!x.dead&&x.parentInventory!=null),"technical restores all original ingredients "+failure);Check(Count(d.item)==0&&E.Read().entries.Count==0&&E.Read().sequence==0,"technical no unlock stats or output "+failure);}
 Reset();Costs(d,2);EmporiumEntry.Instance.invElement.capacity=3;var noRoom=Run(d);Check(noRoom.technical&&DarkCuisineKitchen.MaterialCount("rat")==2,"partial stacks do not invent room");
 Reset();Costs(d);var old=EmporiumEntry.Instance.invElement;GraphUtils.callback=()=>{GraphUtils.callback=null;ModHelper.profile="B";EmporiumEntry.Instance=new();ModHook.OnGameLoadedNormal();};var changed=Run(d);Check(changed.technical&&old.childItems.Count==3&&old.childItems.All(x=>x.unitCount==1),"mid-operation profile switch restores original objects");Check(E.Read().entries.Count==0&&E.Read().diagnostics.Count==0&&EmporiumEntry.Instance.invElement.childItems.Count==0,"no cross-profile writes");
 Reset();Costs(d);E.Result reentry=null;GraphUtils.callback=()=>{GraphUtils.callback=null;reentry=Run(d);};Check(Run(d).success&&reentry.technical&&Count(d.item)==1,"reentrant rapid click cannot consume or grant twice");
 }
 static void Saves(){Reset();foreach(string key in new[]{"guest_0_level","penalty_risk","food_cases_v1","wild_benefit_next_4","story_praise_pending","cooked_dc_food_burger"})ModHelper.db[key]="sentinel:"+key;var before=new Dictionary<string,string>(ModHelper.db);Costs(E.Definitions[6]);Run(E.Definitions[6]);foreach(var kv in before.Where(x=>x.Key!="laboratory_v1"))Check(ModHelper.db[kv.Key]==kv.Value,"old state untouched "+kv.Key);var raw=ModHelper.GetModData(Mod,"laboratory_v1","");int outputs=Count(E.Definitions[6].item);ModHook.OnGameLoadedNormal();Check(E.Unlocked(E.Definitions[6].id)&&Count(E.Definitions[6].item)==outputs,"reload preserves unlock without regrant");ModHelper.profile="B";ModHook.OnGameLoadedNormal();Check(!E.Unlocked(E.Definitions[6].id)&&E.Read().entries.Count==0,"new old-style save empty lab");ModHelper.profile="A";ModHook.OnGameLoadedNormal();Check(E.Unlocked(E.Definitions[6].id),"return to save restores own unlock");string token=E.NewRequest();int gen=E.Generation;ModHook.OnGameLoadedNormal();Check(E.Run("rat","mushroom","boil",token,true,E.Force.Success,gen).technical,"stale UI generation rejected");E.DeveloperReset(E.Definitions[6].id);Check(!E.Unlocked(E.Definitions[6].id)&&E.Read().sequence==1,"F9 reset keeps request ledger");ModHelper.SetModData(Mod,"laboratory_v1","broken json");Check(E.Read()==null&&ModHelper.GetModData(Mod,"laboratory_v1","")=="broken json","corrupt lab data preserved");}
 static void Production(){
 Reset();var fresh=E.Definitions[1];Costs(fresh);Run(fresh);var table=Stock("station");table.identifier="dc_kitchen_station";Check(DarkCuisineKitchen.OpenProduction(table,fresh.item),"real unlocked recipe entry opens normal kitchen");Costs(fresh,5);K.GetField("quantity",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,5);Call("Craft");Check(Count(fresh.item)==6,"normal CraftOnce and animation path produces five correct products");Costs(fresh,7);Call("Maximum");Check((int)K.GetField("quantity",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null)==7,"real maximum UI uses available materials");E.DeveloperReset(fresh.id);Call("Craft");Check(Count(fresh.item)==6&&DarkCuisineKitchen.MaterialCount("rat")==7,"stale normal recipe cannot bypass research lock");
 Reset();Costs(fresh,2);GraphUtils.failAt=2;string failedBatch;Check(!DarkCuisineKitchen.TryProduce(fresh.item,fresh.needs,2,out failedBatch),"second insertion interrupts whole batch");Check(Count(fresh.item)==0&&fresh.needs.All(k=>DarkCuisineKitchen.MaterialCount(k)==2),"whole batch rollback preserves exact stack quantities");
foreach(var d in E.Definitions){Reset();Check(!Dishes().Cast<object>().Any(x=>Field(x,"output")==d.item),"hidden excluded "+d.id);Costs(d);Run(d);var dish=Dishes().Cast<object>().First(x=>Field(x,"output")==d.item);foreach(int n in new[]{1,5,10}){Costs(d,n);string msg;Check(DarkCuisineKitchen.TryProduce(Field(dish,"output"),d.needs,n,out msg),"real shared batch "+d.id+" "+n);}Check(Count(d.item)==17&&d.needs.All(k=>DarkCuisineKitchen.MaterialCount(k)==0),"research /production same item exact yield "+d.id);Costs(d,7);K.GetField("selected",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,dish); // maximum uses same real planner, avoid UI refresh in isolation
 var plan=Call("Plan",dish,7);Check(plan!=null&&Call("Plan",dish,8)==null,"max materials calculation "+d.id);}
 Reset();var legacy=Dishes().Cast<object>().ToArray();foreach(var dish in legacy){EmporiumEntry.Instance.invElement.childItems.Clear();var needs=(string[])dish.GetType().GetField("ingredients").GetValue(dish);foreach(string key in needs){if(key=="meat"){var p=ItemSpawner.Spawn("morsel");EmporiumEntry.Instance.invElement.Put(p);}else if(key=="rat_soup")EmporiumEntry.Instance.invElement.Put(ItemSpawner.Spawn("dark_cuisine_rat_soup"));else if(key.StartsWith("food_"))EmporiumEntry.Instance.invElement.Put(ItemSpawner.Spawn("dc_"+key));else Stock(key);}string msg;Check(DarkCuisineKitchen.TryProduce(Field(dish,"output"),needs,1,out msg),"original output craft "+Field(dish,"output"));}
 }
 static void UIAndF9(){Reset();var station=Stock("station");station.identifier="dc_kitchen_station";Check(DarkCuisineKitchen.Open(station),"regular workbench opens");Check(CustomUIManager.last.actions.ContainsKey("常规制作")&&CustomUIManager.last.actions.ContainsKey("料理研发")&&CustomUIManager.last.actions.ContainsKey("研发图鉴"),"three real workbench entries");CustomUIManager.last.actions["料理研发"]();var builder=CustomUIManager.last;Check(builder.actions.ContainsKey("开始实验")&&builder.actions.ContainsKey("研发图鉴"),"real lab UI builders");Costs(E.Definitions[0]);builder.actions["开始实验"]();Check(E.Read().sequence==0,"first unknown click only confirms");builder.actions["开始实验"]();Check(E.Read().sequence==1&&Count(E.Definitions[0].item)==1,"confirmed UI runs one group and unlocks valid recipe");builder.actions["开始实验"]();Check(E.Read().sequence==1,"destroyed UI callbacks cannot resubmit");
   Reset();UnityEngine.GUILayout.press="获取所选配方合法材料一组";E.DrawTests();Check(E.Definitions[0].needs.All(k=>DarkCuisineKitchen.MaterialCount(k)==1),"F9 grant via shared inventory transaction with filled water");UnityEngine.GUILayout.press="强制本次研发成功（真实扣料与产出）";E.DrawTests();Check(E.Read().recent[0].forced&&Count(E.Definitions[0].item)==1&&E.Unlocked(E.Definitions[0].id),"F9 actual business force labeled");UnityEngine.GUILayout.press="重复上次请求，检测是否重复发放";E.DrawTests();Check(Count(E.Definitions[0].item)==1,"F9 real duplicate detection");}
 static UnityEngine.Vector2 KitchenPos(){
  var w=(CustomUIWindow)K.GetField("window",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
  return w==null||!w.IsAlive?default:w.Rect.anchoredPosition;
 }
 static UnityEngine.Vector2 LabPos(){
  var t=typeof(DarkCuisineLaboratoryUI);
  var w=(CustomUIWindow)t.GetField("window",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
  return w==null||!w.IsAlive?default:w.Rect.anchoredPosition;
 }
 static void DragTo(float x,float y){
  var w=(CustomUIWindow)K.GetField("window",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
  if(w==null||!w.IsAlive){var t=typeof(DarkCuisineLaboratoryUI);w=(CustomUIWindow)t.GetField("window",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);}
  if(w!=null&&w.IsAlive)w.Rect.anchoredPosition=new UnityEngine.Vector2(x,y);
 }
 static void WorkbenchPosition(){
  Reset();var station=Stock("station");station.identifier="dc_kitchen_station";
  // 真正首次打开：共享位置为空，应居中（anchoredPosition 归零）。
  Check(DarkCuisineKitchen.Open(station),"position fixture first open");
  Check(KitchenPos().x==0&&KitchenPos().y==0,"first open centers the workbench");
  // 玩家拖动窗口到非中心位置。
  DragTo(-200f,-120f);
  // 常规制作 → 料理研发：位置必须保持。
  CustomUIManager.last.actions["料理研发"]();
  var afterLab=LabPos();
  Check(afterLab.x==-200f&&afterLab.y==-120f,"常规制作 → 料理研发 keeps dragged position");
  // 料理研发 → 研发图鉴：位置必须保持。
  CustomUIManager.last.actions["研发图鉴"]();
  Check(LabPos().x==-200f&&LabPos().y==-120f,"料理研发 → 研发图鉴 keeps dragged position");
  // 研发图鉴 → 常规制作：位置必须保持。
  CustomUIManager.last.actions["常规制作"]();
  Check(KitchenPos().x==-200f&&KitchenPos().y==-120f,"研发图鉴 → 常规制作 keeps dragged position");
  // 三页面反复来回切换，位置始终不变。
  for(int i=0;i<4;i++){
   CustomUIManager.last.actions["料理研发"]();
   CustomUIManager.last.actions["研发图鉴"]();
   CustomUIManager.last.actions["常规制作"]();
   Check(KitchenPos().x==-200f&&KitchenPos().y==-120f,"repeated switching keeps position ("+(i+1)+")");
  }
  // 真正关闭整个工作台后再次打开，应恢复首次居中默认行为。
  DarkCuisineLaboratoryUI.Close();
  DarkCuisineKitchen.CloseForSaveChange();
  var fresh=Stock("station");fresh.identifier="dc_kitchen_station";
  Check(DarkCuisineKitchen.Open(fresh),"position fixture reopen");
  Check(KitchenPos().x==0&&KitchenPos().y==0,"reopen after true close centers again");

  // 自由拖拽：工作台窗口应通过 allowFreeDrag=true 进入自由拖拽模式（不被 Constrain 钳制）。
  int fitsBefore=DarkCuisineUI.freeDragFits;
  DragTo(-2000f,-1500f); // 拖到远超屏幕左/下边缘（部分甚至全部出屏）
  CustomUIManager.last.actions["料理研发"]();
  Check(LabPos().x==-2000f&&LabPos().y==-1500f,"off-screen drag keeps exact coordinate across page switch");
  Check(DarkCuisineUI.freeDragFits>fitsBefore,"workbench pages opt into free-drag (allowFreeDrag)");
  CustomUIManager.last.actions["研发图鉴"]();
  Check(LabPos().x==-2000f&&LabPos().y==-1500f,"off-screen position persists through encyclopedia switch");
  CustomUIManager.last.actions["常规制作"]();
  Check(KitchenPos().x==-2000f&&KitchenPos().y==-1500f,"off-screen position persists back to kitchen page");
 }
}


