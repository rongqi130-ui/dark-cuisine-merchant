using System;
using System.Collections.Generic;
using UnityEngine;

public static partial class DarkCuisineFoodCases {
 public static bool BusinessReady(int day){return !corrupted&&day>=1&&day>=Get("business_first_day",int.MaxValue)+3L&&Get("business_sale_days")>=3&&Get("sale_serial")>=6&&DarkCuisinePenalty.Risk>=10&&day>=Get("inspector_delay");}
 public static bool FormalReady(Case c,bool test=false){return c!=null&&Score(c)>=50&&c.evidence.Exists(e=>!e.revoked&&(e.kind=="顾客投诉"||e.kind=="暗访购买"||e.kind=="现场查获"||e.kind=="整改违规"))&&(test||BusinessReady(Today)&&Get("inspector_noticed")==1&&Today>=Get("inspector_notice_day")+2&&Get("sale_serial")>Get("inspector_notice_sale"));}
 public static bool TryUndercover(StoreClientManager manager,bool test=false,string requested=null){
  if(manager==null||manager.clientStack==null||!test&&(!BusinessReady(Today)||Get("inspector_noticed")!=1||Today<Get("inspector_notice_day")+2||Get("sale_serial")<=Get("inspector_notice_sale")||Today<Get("undercover_next")))return false;
  var s=Read(test);if(corrupted&&!test)return false;var c=string.IsNullOrEmpty(requested)?Current(s):Find(s,requested);if(!Open(c)||c.remedy||c.searchPending)return false;
  foreach(var ticket in s.tickets)if(!ticket.fulfilled&&Today-ticket.day<=3)return false;
  var client=new StoreClient();ModHelper.SetClientSource(client,Mod);client.identifier=(test?"dc_test_visit_":"dc_food_guest_")+Guid.NewGuid().ToString("N");client.displayName="买晚饭的顾客";client.spriteName=SpriteDict.GetRandomChefSpriteName();client.clientFaction=StoreClient.FACTION_LOWER;client.clientIntent=StoreClient.ClientIntent.BUY;client.dismissable=true;client.CanReturn=false;client.CanReturnAsBuyer=false;client.SetBudget(600);client.clientBuyingIdList.Add(c.item);client.AddBasicCheck();client.mainDialogue.SetText("CLIENT","听说你这里有「"+DarkCuisineHistory.FoodName(c.item)+"」，给我看看吧。");client.AddBasicDialog();client.CompleteClientCreation(false);manager.AddClient(client);if(!manager.clientStack.Contains(client))return false;
  DarkCuisineCharacters.RandomizePosition(manager,client);s.tickets.Add(new Ticket{buyer=client.identifier,caseId=c.id,item=c.item,day=Today});Save(s,test);if(!test)Set("undercover_next",Today+3);return true;
 }
 static bool CaseMaterial(Case c,GameItem item){if(!DarkCuisineConfiscation.IsTarget(item))return false;if(item.identifier==c.item)return true;var labNeeds=DarkCuisineExperiments.Ingredients(c.item);if(labNeeds!=null){foreach(string need in labNeeds)if(DarkCuisineRecipes.Matches(item,need))return true;return false;}if(c.item=="dark_cuisine_rat_soup")return DarkCuisineRat.IsRat(item);foreach(var r in DarkCuisineRecipes.recipes)if("dc_food_"+r.id==c.item)foreach(string need in r.ingredients)if(DarkCuisineRecipes.Matches(item,need))return true;return c.legacy;}
 static string Observe(State s,Case c){
  if(c.test)return "测试检查只预览，不删除正常库存；可在测试页添加现场证据。";
  List<GameItem> visible;if(!DarkCuisineConfiscation.Visible(out visible))return "库存场景尚未就绪，没有生成现场证据，也没有删除物品。";
  int count=0;foreach(var item in visible){if(!CaseMaterial(c,item))continue;bool corroborated=c.severity>0&&c.evidence.Exists(e=>!e.revoked&&(e.kind=="顾客投诉"||e.kind=="暗访购买"));if(Add(s,c,"现场查获",item.uniqueId+":"+item.identifier,"",item.identifier,corroborated,"现场持有与涉事配方匹配的可疑原料或成品；普通原料不证明违法"))count++;}
  return count==0?"现场没有新增可关联物品。历史成交和投诉记录保留；没有凭空增加证据。":"现场核对了 "+count+" 件相关物品，记录已加入本案。未没收，也未扣钱。";
 }
 static int Validate(State s,Case c){
  int removed=0;foreach(var e in c.evidence){if(e.revoked)continue;bool wrong=e.caseId!=c.id;
   if(!string.IsNullOrEmpty(e.tradeId)){var t=FindTrade(s,e.tradeId);wrong=wrong||t==null||t.caseId!=c.id||t.item!=c.item||!c.trades.Contains(t.id);if(!wrong&&e.kind=="暗访购买")wrong=!t.undercover;if(!wrong&&e.kind=="整改违规")wrong=!c.violations.Contains(t.id);}
   else if(e.kind=="成交记录"||e.kind=="顾客投诉"||e.kind=="暗访购买"||e.kind=="整改违规")wrong=true;
   if(e.kind=="现场查获"&&e.item!=c.item&&!c.legacy){bool related=DarkCuisineExperiments.MatchesMaterialId(c.item,e.item);foreach(var r in DarkCuisineRecipes.recipes)if("dc_food_"+r.id==c.item)foreach(string n in r.ingredients)if(e.item=="dc_ing_"+n||n=="rat"&&(e.item==DarkCuisineRat.MorselId||e.item==DarkCuisineRat.MeatId)||n=="rat_mince"&&e.item=="dc_ing_rat_mince"||n=="rat_patty"&&e.item=="dc_ing_rat_patty")related=true;if(c.item=="dark_cuisine_rat_soup"&&(e.item==DarkCuisineRat.MorselId||e.item==DarkCuisineRat.MeatId||e.item=="raw_meat"||e.item=="small_raw_meat"||e.item=="morsel"||e.item=="small_morsel"))related=true;wrong=wrong||!related;}
   if(wrong){e.revoked=true;removed++;Log(s,"案件 "+c.id+" 撤销错误关联证据："+e.kind,c.test);}
  }
  // Corroboration cannot survive after every supporting complaint and sample is revoked.
  bool supported=c.evidence.Exists(e=>!e.revoked&&(e.kind=="顾客投诉"||e.kind=="暗访购买"));foreach(var e in c.evidence)if(e.kind=="现场查获")e.fact=c.severity>0&&supported&&!e.revoked;
  return removed;
 }
 static bool Enough(int amount,bool test){return test||PlayerStore.Instance!=null&&PlayerStore.Instance.playerCash>=amount;}
 static bool Debit(int amount,bool test){if(test)return true;if(!Enough(amount,false))return false;PlayerStore.Instance.ModCash(-amount,false);return true;}
 static void RiskDown(int n,bool test){if(!test)Set("risk",Math.Max(0,DarkCuisinePenalty.Risk-n));}
 static void Order(State s,Case c){c.remedy=true;c.start=Today;c.deadline=Today+3;c.status=Remedy;c.closed=-1;s.active=c.id;Log(s,"案件 "+c.id+" 开始三天整改，截止第 "+c.deadline+" 天；允许正常交易，新增违规会记录。",c.test);if(!c.test)DarkCuisineStoryEvents.QueueInvestigation();}
 static string Decide(State s,Case c){
  Validate(s,c);
  if(Score(c)<70||!HasFact(c))return "目前证据还不足以实施正式处罚。拒绝解释不会被当作违法证据；本案保留核查，你可以申辩或自愿整改。";
  if(c.penaltyRound>0&&c.repeats<=c.handledRepeats)return "这些事实已经处理过，不重复处罚。";
  if(!c.test&&!DarkCuisinePenalty.MaySevere(Today))return "新增事实已经登记，今天不追加处罚，等待后续复查。";
  bool major=Score(c)>=90&&c.severity>=2&&c.historyRepeats>=2&&c.repeats>=3;
  bool compensation=c.severity>=2||c.repeats>0||c.historyRepeats>0;
  bool search=c.repeats>=2||c.historyRepeats>0||c.severity==1;
  string result="";
  if(compensation){long value=0;foreach(string id in c.trades){var t=FindTrade(s,id);if(t!=null&&t.caseId==c.id&&t.item==c.item&&t.priceKnown&&!t.refunded)value+=t.paid;}int target=(int)Math.Min(120,Math.Max(20,value*20/100));int existing=0;foreach(var x in s.cases)existing+=Math.Max(0,x.debt);int added=Math.Max(0,Math.Min(120-existing,target-c.compensationAssigned));c.compensationAssigned+=added;c.debt+=added;result+="本次登记赔偿 "+added+" 信用点，尚未扣钱。";}
  if(search){c.searchPending=true;c.searchDeferred=false;c.searchComplete=false;result+="已开具食材检查单，确认后按现场查获物没收。";}
  if(major){c.kind="重大食品案件";result+="本案转入重点监管；采用模组内部处理，不追加原版罪名。";}
  if(!compensation&&!search)result="本次登记监管警告，并要求三天整改，没有扣款或没收。";
  if(c.repeats>0||c.historyRepeats>0){if(!c.test){Set("review_until",Today+2);var manager=PlayerStore.Instance==null?null:PlayerStore.Instance.storeClientManager;if(manager!=null&&manager.clientStack!=null)manager.clientStack.RemoveAll(x=>x!=null&&(x.identifier=="dc_food_regular"||x.identifier!=null&&x.identifier.StartsWith("dc_wild_referral_",StringComparison.Ordinal)));}result+="已留下监管负面记录，额外普通食客暂停两天，引荐名额顺延。";}
  c.penaltyRound++;c.handledRepeats=c.repeats;c.sanctions.Add("第 "+Today+" 天："+result);s.lastPenalty=c.id+"："+result;Log(s,"案件 "+c.id+" 执行处理："+result,c.test);if(!c.test)DarkCuisinePenalty.SevereOccurred(Today);Order(s,c);c.status=Punished;return result+"这道料理整改至第 "+c.deadline+" 天；继续出售会留下新的违规记录。";
 }
 [ThreadStatic] static bool acting;
 public static string Act(string id,string action,bool test=false){if(acting)return "当前交涉正在处理，未重复执行。";acting=true;try{return ActCore(id,action,test);}finally{acting=false;}}
 static string ActCore(string id,string action,bool test){
  var s=Read(test);if(corrupted&&!test)return "案件数据异常，已暂停处罚，原数据保留。";var c=Find(s,id);if(c==null)return "案件不存在，未执行任何操作。";string answer="";
  if(action=="pay-debt"){
   if(c.debt<=0)return "本案赔偿已经付清，未重复扣款。";int due=c.debt;if(!Debit(due,test))return "资金不足，未扣款，欠款保留。";c.debt=0;c.compensationPaid+=due;c.refundReturned=false;answer="已收到赔偿 "+due+" 信用点，本案欠款已清零。";
  }else if(action=="examine"){
   int removed=Validate(s,c);c.appealed=true;answer=removed>0?"已撤销 "+removed+" 条关联错误的证据。":"已经核对关联交易、料理和证物，没有发现可撤销的错误。解释不会反复降低证据。";
   if(Score(c)<30){if(!c.searchPending)Close(s,c,Insufficient);answer+="证据不足，取消本案新增处罚；既有独立检查单或旧欠款不凭空删除。";}
   if(removed>0&&(Score(c)<50||!HasFact(c))&&!c.refundReturned){int refund=c.settlementPaid+c.compensationPaid;if(refund>0){if(!test&&PlayerStore.Instance==null)return "已发现错误，店铺未就绪，退还待下次处理。";if(!test)PlayerStore.Instance.ModCash(refund,false);c.refundReturned=true;c.settlementPaid=0;c.compensationPaid=0;answer+="已一次性退还可追溯的本案扣款 "+refund+" 信用点。";}c.debt=0;c.remedy=false;if(!c.legacy){c.searchPending=false;Close(s,c,Insufficient);}}
  }else if(action=="explain"){
   var names=new List<string>();var labNeeds=DarkCuisineExperiments.Ingredients(c.item);if(labNeeds!=null)foreach(string need in labNeeds)names.Add(DarkCuisineRecipes.Name(need));foreach(var r in DarkCuisineRecipes.recipes)if("dc_food_"+r.id==c.item)foreach(string n in r.ingredients)names.Add(DarkCuisineRecipes.Name(n));if(c.item=="dark_cuisine_rat_soup"){names.Add("生肉");names.Add("满瓶净水");}answer=names.Count>0?"本模组登记的实际配方用料为："+string.Join("、",names.ToArray())+"。这说明配方，不替代采购凭证，也不删除已核实投诉。":"没有可核对的模组配方记录，不替你编造原料来源。";
  }else if(action=="provenance"){
   if(c.provenanceShown)answer="采购记录已经核对过，不重复增减证据。";else{c.provenanceShown=true;int count=0;foreach(var p in s.purchases)if(p.day<=c.occurred&&p.units>0){bool relevant=DarkCuisineExperiments.MatchesMaterialId(c.item,p.item);foreach(var r in DarkCuisineRecipes.recipes)if("dc_food_"+r.id==c.item)foreach(string need in r.ingredients)if(p.item==need||p.item=="dc_ing_"+need||need=="meat"&&(p.item=="morsel"||p.item=="raw_meat"))relevant=true;if(c.item=="dark_cuisine_rat_soup"&&(p.item==DarkCuisineRat.MorselId||p.item==DarkCuisineRat.MeatId))relevant=true;if(relevant)count++;}answer=count>0?"找到 "+count+" 条本模组实际采购记录，可说明这些原料的采购来源。采购正规不等于成品一定安全，其他有效证据保留。":"没有找到可以对应本案的已保存采购凭证，不能替你补造。旧版未记录的采购也不推定违法。";}
  }else if(action=="observe"){
   if(!Open(c))return "本案已经结束，未重复检查。";
   if(c.observationComplete)return "本次现场核对已完成，未重复登记。";
   if(!test){List<GameItem> ready;if(!DarkCuisineConfiscation.Visible(out ready))return "店铺尚未就绪，检查待办保留。";}
   answer=Observe(s,c);c.observationPending=false;c.observationComplete=true;
  }

  else if(action=="search"){
   if(!c.searchPending)return "检查单已处理，未重复没收。";
   if(test)answer="测试检查只预览：没有删除真实库存，测试案件检查单已完成。";
   else{var observed=Observe(s,c);Save(s);string summary,details;bool done=DarkCuisineConfiscation.Search(out summary,out details,item=>CaseMaterial(c,item));answer=observed+"\n"+summary;Log(s,"案件 "+c.id+" 检查结果："+details);if(!done){c.lastAction=answer;Save(s);Project(s);return answer;}}
   c.searchPending=false;c.searchComplete=true;
  }else{
   if(!Open(c))return "本案已经处理，未重复操作。";
   if(action=="remedy"){if(c.remedy)return "整改已经生效，截止日期不因重复点击延长。";if(!FormalReady(c,test))return "尚不满足正式调查条件，不能提前要求整改。";Order(s,c);answer="已登记：请暂停出售「"+DarkCuisineHistory.FoodName(c.item)+"」至第 "+c.deadline+" 天。交易仍可进行，成功售出会记录违规；其他商品照卖。";}
   else if(action=="settle"){if(!FormalReady(c,test)||c.legacy&&c.trades.Count==0)return "证据或关联成交不足，本次不收和解金。";int fee=Fee(s,c);if(!Debit(fee,test))return "资金不足，未扣款，案件保留。";c.settlementPaid+=fee;c.refundReturned=false;Close(s,c,Settled);RiskDown(3,test);answer="已收到和解金 "+fee+" 信用点，调查结束；原有欠款和检查单保留。";}
   else if(action=="refuse"){c.refused=true;answer=Decide(s,c);}
   else if(action=="review"){
    if(!c.remedy||Today<c.deadline)return "尚未到复查日期，不提前处罚。";
    if(c.repeats<=c.handledRepeats){c.remedy=false;Close(s,c,Completed);RiskDown(3,test);answer="本期没有新的指定料理违规成交，复查通过，不罚款。独立欠款和检查单仍保留。";}
    else if(Score(c)<70||!HasFact(c)){c.remedy=false;Close(s,c,Insufficient);answer="原有状态缺乏足够的新证据，本次安全结案，不补造旧违规处罚。";}
    else answer=Decide(s,c);
   }else if(action=="close-weak"){Validate(s,c);if(Score(c)>=30)return "仍有有效线索，先核对证据，不能无条件删除。";Close(s,c,Insufficient);answer="本案证据不足，调查结束，没有新增扣款或没收。";}
   else answer="没有执行此操作。";
  }
  c.lastAction=answer;Log(s,"案件 "+c.id+"："+answer,test);Save(s,test);if(!test)Project(s);return answer;
 }
 public static string Arrive(bool test=false){
  var s=Read(test);if(corrupted&&!test)return "案件存档异常，已暂停处理。";var c=Current(s);if(c==null)return "目前没有需要处理的食品案件。";s.active=c.id;
  if(!Open(c)){Save(s,test);return "调查已结案，今天只处理尚未付清的赔偿或已有检查单，不重新立案。";}
  if(!test&&!Due()&&!BusinessReady(Today))return "今天只了解情况，不检查、不罚款。";
  if(!test&&Get("inspector_noticed")==0&&!c.legacy&&!Due()){Set("inspector_noticed",1);Set("inspector_notice_day",Today);Set("inspector_notice_sale",Get("sale_serial"));c.warning=true;Log(s,"调查员首次到访只提醒，不检查、不罚款、不要求停售。");Save(s);return "最近有人对你的料理有疑问。今天先提醒你注意食材和添加物，不检查、不罚款，也不要求停售。";}
  if(c.remedy&&Today>=c.deadline){Save(s,test);return "整改已到期，请确认复查。";}
  if(!c.remedy&&!c.searchPending&&c.debt<=0&&!c.observationComplete)c.observationPending=true;
  Validate(s,c);if(FormalReady(c,test)){c.status=Investigating;c.warning=true;Log(s,"案件 "+c.id+" 进入正式调查，证据 "+Score(c)+"。",test);}
  else{c.warning=true;Log(s,"案件 "+c.id+" 监管提醒：证据或调查日程不足，不处罚。",test);}
  Save(s,test);if(!test)Project(s);
  return EvidenceOpening(c)+(FormalReady(c,test)?"本案已达到正式调查条件，你可以整改、和解或申辩。":"目前只核对线索，没有达到正式处理条件，不扣钱。" );
 }
}

