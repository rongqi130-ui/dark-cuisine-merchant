using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

// All prices and icons come from the same products that are delivered to inventory.
public static class DarkCuisineLedger {
 const string ModId="dark.cuisine.merchant",Paper="dark.cuisine.merchant:dc_ledger_paper";
 sealed class Product {public string name,id,category;public int price,count;public bool rat;public Sprite icon;public CustomUIElement cartPanel,qty;}
 static readonly List<Product> products=new List<Product>();
 static CustomUIElement notice,total,empty;
 static RectTransform cartContent;
 static readonly Color Ink=new Color(.18f,.13f,.12f,1f);
 static void Add(string category,string name,string id,int price,bool rat=false){products.Add(new Product{category=category,name=name,id=id,price=price,rat=rat});}
 static string Category(string id){switch(id){case "patty":return "肉类";case "vegetable":case "mushroom":case "fruit":return "蔬果";case "bun":case "noodle":case "rice":return "主食";case "sauce":case "sugar":case "concentrate":return "调味";default:return "器具";}}
 static void Catalog(){
  products.Clear();
  Add("肉类","鼠肉碎块",DarkCuisineRat.MorselId,18,true);Add("肉类","小块鼠肉",DarkCuisineRat.MeatId,80,true);
  Add("肉类","普通肉块","morsel",35);Add("肉类","大块生肉","raw_meat",90);
  Add("蔬果","生西瓜",DarkCuisineWatermelon.Unripe,15);Add("蔬果","熟西瓜",DarkCuisineWatermelon.Ripe,24);
  Add("饮品","瓶装水","bottled_water",6);Add("饮品","牛奶","processed_milk",18);Add("饮品","果汁","processed_juice",16);Add("调味","奶酪","processed_cheese",24);
  Add("器具","料理工作台","dc_kitchen_station",150);
  foreach(var s in DarkCuisineRecipes.supplies)Add(Category(s.id),s.name,s.id=="fruit"?"nutrifruit":"dc_ing_"+s.id,s.price);
 }
 // This resolves exactly the sprite that a freshly purchased instance will use.
 static Sprite GetIcon(Product p){
  if(p.icon!=null)return p.icon;GameItem sample=null;
  try{sample=ItemSpawner.Spawn(p.id);if(sample==null)return null;DarkCuisineMarket.PrepareIngredient(sample,p.id,p.rat);
   p.icon=sample.useSpriteFromMod?CustomUIManager.Instance.GetModSprite(sample.spriteAtlasPath,sample.spritePath):RenderHandler.LoadFromAtlas(sample.spriteAtlasPath,sample.spritePath);
   return p.icon;
  }catch(Exception e){Debug.LogWarning("[DarkCuisine] Product icon "+p.id+": "+e.Message);return null;}
  finally{if(sample!=null&&sample.parentInventory==null)SafeDestroy(sample);}
 }
 static void Size(CustomUIElement element,float width,float height){
  if(element==null||!element.IsAlive)return;if(width>0)element.SetFixedWidth(width);
  element.SetPreferredSize(width,height);var r=element.Rect;if(r==null)return;
  var layout=r.GetComponent<LayoutElement>();if(layout==null)layout=r.gameObject.AddComponent<LayoutElement>();
  if(height>0){layout.minHeight=height;layout.preferredHeight=height;layout.flexibleHeight=0;}
  if(element.text!=null){element.text.enableAutoSizing=false;element.text.fontSize=20f;element.text.enableWordWrapping=false;}
 }
 static void Text(CustomUIBuilder ui,string value,float width,float height){ui.AddLabel(value,null);if(ui.Last!=null){Size(ui.Last,width,height);ui.Last.SetTextColor(Ink);}}
 static void Button(CustomUIBuilder ui,string value,Action onClick,float width,float height){ui.AddButton(value,onClick,null);if(ui.Last!=null){Size(ui.Last,width,height);DarkCuisineMarketStyle.Paint(ui.Last.button);}}
 static void PaperPanel(CustomUIBuilder ui,float width,float height){ui.BeginPanel(width,height,TextAnchor.UpperLeft,18f,5f,null);if(ui.Last!=null){ui.Last.SetSprite(Paper);ui.Last.SetImageColor(Color.white);}}
 static void Icon(CustomUIBuilder ui,Product p,float size){var icon=GetIcon(p);if(icon!=null){ui.AddImage(icon,size,size,null);Size(ui.Last,size,size);}else Text(ui,"",size,size);}
 public static void Build(CustomUIBuilder ui){
  Catalog();Text(ui,"选择分类，将材料加入购物车后统一结算。",-1f,30f);notice=ui.Last;if(notice!=null)notice.SetTextColor(new Color(.92f,.88f,.78f,1f));
  ui.BeginRow(8f,TextAnchor.UpperLeft);
  PaperPanel(ui,570f,580f);Text(ui,"食材进货单",-1f,40f);
  ui.BeginTabs(3f);var categoryRoot=ui.CurrentContainer;
  foreach(string category in new[]{"肉类","蔬果","主食","调味","饮品","器具"}){
   string cat=category;ui.BeginTab(cat);ui.BeginScroll(440f);
   foreach(var product in products){var p=product;if(p.category!=cat)continue;
    ui.BeginRow(6f,TextAnchor.MiddleLeft);Icon(ui,p,44f);Text(ui,p.name,155f,44f);Text(ui,p.price+" 信用点",105f,44f);Button(ui,"加入",()=>Change(p,1),76f,42f);ui.End();
   }
   ui.End();ui.End();
  }
  ui.EndTabs();DarkCuisineMarketStyle.Categories(categoryRoot);ui.End();
  PaperPanel(ui,310f,580f);Text(ui,"购物车",-1f,40f);
  Text(ui,"尚未选择材料",-1f,32f);empty=ui.Last;
  ui.BeginScroll(360f);cartContent=ui.CurrentContainer;
  foreach(var product in products){var p=product;
   ui.BeginPanel(270f,90f,TextAnchor.UpperLeft,1f,1f,null);p.cartPanel=ui.Last;if(p.cartPanel!=null)p.cartPanel.SetImageColor(new Color(1f,1f,1f,0f));
   ui.BeginRow(5f,TextAnchor.MiddleLeft);Icon(ui,p,36f);Text(ui,p.name+" · "+p.price,205f,38f);ui.End();
   ui.BeginRow(5f,TextAnchor.MiddleLeft);Button(ui,"-",()=>Change(p,-1),42f,40f);Text(ui,"0",46f,40f);p.qty=ui.Last;Button(ui,"+",()=>Change(p,1),42f,40f);Button(ui,"删除",()=>Remove(p),75f,40f);ui.End();ui.End();
  }
  ui.End();Text(ui,"合计：0 信用点",-1f,34f);total=ui.Last;
  Button(ui,"确认购买",Checkout,250f,44f);Button(ui,"清空购物车",ClearCart,250f,40f);ui.End();ui.End();
  ui.BeginRow(6f,TextAnchor.UpperLeft);Button(ui,"领取待发放工作台",DarkCuisineMarket.ClaimOpeningStation,210f,36f);Button(ui,"领取首次基础食材包",DarkCuisineMarket.GrantStarter,220f,36f);ui.End();
  Refresh();
 }
 public static void SetNotice(string text){if(notice!=null&&notice.IsAlive)notice.SetText(text);}
 static void Change(Product p,int by){if(by>0&&p.count==int.MaxValue){SetNotice("数量已达到上限。");return;}p.count=Math.Max(0,p.count+by);Refresh();}
 static void Remove(Product p){p.count=0;Refresh();}
 static void ClearCart(){foreach(var p in products)p.count=0;Refresh();SetNotice("购物车已清空。");}
 public static void Clear(){products.Clear();notice=null;total=null;empty=null;cartContent=null;}
 static long Total(){long sum=0;foreach(var p in products){long part=(long)p.price*p.count;if(sum>long.MaxValue-part)return long.MaxValue;sum+=part;}return sum;}
 static void Refresh(){
  int rows=0;foreach(var p in products){if(p.count>0)rows++;if(p.cartPanel!=null&&p.cartPanel.IsAlive)p.cartPanel.SetVisible(p.count>0);if(p.qty!=null&&p.qty.IsAlive)p.qty.SetText(p.count.ToString());}
  if(empty!=null&&empty.IsAlive)empty.SetVisible(rows==0);if(total!=null&&total.IsAlive)total.SetText("合计："+Total()+" 信用点");
  if(cartContent!=null)LayoutRebuilder.ForceRebuildLayoutImmediate(cartContent);
 }
 static void SafeDestroy(GameItem item){if(item==null)return;var element=item as GameItemElement;if(element!=null&&element.IsDestroyed())return;item.Destroy();}
 // Reserve capacity in existing stacks using the native stack rules, then
 // conservatively reserve rectangular grid space for remaining items.
 internal static bool HasRoom(GameGridInventory inv,List<GameItem> pending){
  if(inv==null||inv.inventoryShape==null||inv.childItems==null||inv.IsInsertLocked())return false;
  var shape=inv.inventoryShape;int minX=shape.minX,minY=shape.minY,w=shape.width,h=shape.height;if(w<=0||h<=0||w>500||h>500)return false;
  bool[,] used=new bool[w,h];for(int y=0;y<h;y++)for(int x=0;x<w;x++)used[x,y]=shape.Get(x+minX,y+minY)!=0;
  foreach(var existing in inv.childItems){if(existing==null||existing.modifiedShape==null)continue;var sh=existing.modifiedShape;
   for(int y=0;y<h;y++)for(int x=0;x<w;x++)if(x+minX>=sh.minX&&x+minX<=sh.maxX&&y+minY>=sh.minY&&y+minY<=sh.maxY&&sh.Get(x+minX,y+minY)!=0)used[x,y]=true;
  }
  var reserved=new Dictionary<GameItem,int>();var newStacks=new List<GameItem>();
  foreach(var item in pending){if(item==null||item.modifiedShape==null)return false;
   int units=Math.Max(1,item.unitCount);bool stacked=false;
   foreach(var existing in inv.childItems){
    if(existing==null)continue;var slot=existing.GetStackSlot(item);if(slot==null||slot.inventory!=inv)continue;
    int usedUnits;reserved.TryGetValue(existing,out usedUnits);
    if((long)slot.numTransfer-usedUnits<units)continue;
    reserved[existing]=usedUnits+units;stacked=true;break;
   }
   if(!stacked)foreach(var target in newStacks){
    if(!target.MayStack(item))continue;
    var slot=new SlotMarker{inventory=inv,item=item,targetItem=target,itemGridShape=item.modifiedShape};
    int capacity=target.MaxNumAdd(slot),usedUnits;reserved.TryGetValue(target,out usedUnits);
    if((long)capacity-usedUnits<units)continue;
    reserved[target]=usedUnits+units;stacked=true;break;
   }
   if(stacked)continue;
   int iw=item.modifiedShape.width,ih=item.modifiedShape.height;if(iw<=0||ih<=0)return false;bool found=false;
   for(int y=0;y<=h-ih&&!found;y++)for(int x=0;x<=w-iw&&!found;x++){bool free=true;for(int j=0;j<ih&&free;j++)for(int i=0;i<iw;i++)if(used[x+i,y+j]){free=false;break;}
    if(!free)continue;for(int j=0;j<ih;j++)for(int i=0;i<iw;i++)used[x+i,y+j]=true;found=true;
   }
   if(!found)return false;newStacks.Add(item);
  }
  return true;
 }
 static void Checkout(){
  var entry=EmporiumEntry.Instance;var store=PlayerStore.Instance;long sum=Total();
  if(sum<=0){SetNotice("购物车为空，请先添加材料。");return;}
  if(entry==null||entry.invElement==null||store==null){SetNotice("店铺库存暂不可用。");return;}
  if(sum>int.MaxValue||store.playerCash<sum){SetNotice("信用点不足，请调整购物车。");return;}
  var inventory=entry.invElement;var pending=new List<GameItem>();var originals=new List<GameItem>();var originalCounts=new List<int>();int cashBefore=store.playerCash;bool committed=false;
  if(inventory.childItems==null||inventory.inventoryShape==null){SetNotice("库存暂不可用，请稍后重试。");return;}
  foreach(var original in inventory.childItems){originals.Add(original);originalCounts.Add(original==null?0:original.unitCount);}
  try{
   foreach(var p in products)for(int n=0;n<p.count;n++){
    var item=ItemSpawner.Spawn(p.id);if(item==null){SetNotice("商品暂不可用，请稍后重试。");return;}pending.Add(item);
    DarkCuisineMarket.PrepareIngredient(item,p.id,p.rat);ModHelper.SetItemOwnerShip(item,true);
   }
   if(!HasRoom(inventory,pending)){SetNotice("库存空间可能不足，请腾出空间或减少数量。");return;}
   foreach(var item in pending)if(!GraphUtils.CanAccept(inventory,item)||GraphUtils.TryAcceptAll(inventory,item,-1)!=0)throw new InvalidOperationException("inventory placement failed");
   store.ModCash(-(int)sum,false);committed=true;
  }catch(Exception e){
   // Restore existing stack counts and remove items inserted by this transaction.
   try{var now=new List<GameItem>(inventory.childItems);foreach(var item in now)if(item!=null&&!originals.Contains(item))SafeDestroy(item);
    for(int i=0;i<originals.Count;i++){var item=originals[i];if(item!=null&&item.unitCount!=originalCounts[i])item.SetAmount(originalCounts[i]);}
    if(store.playerCash!=cashBefore)store.ModCash(cashBefore-store.playerCash,false);
   }catch(Exception rollback){Debug.LogWarning("[DarkCuisine] Checkout rollback: "+rollback);SetNotice("购买异常，请检查库存与余额。");return;}
   Debug.LogWarning("[DarkCuisine] Checkout: "+e);SetNotice("购买未完成，请检查库存空间后重试。");
  }finally{if(!committed)foreach(var item in pending)if(item!=null&&item.parentInventory==null)SafeDestroy(item);}
  if(committed){foreach(var p in products)p.count=0;try{Refresh();SetNotice("购买完成，共花费 "+sum+" 信用点。");}catch(Exception uiError){Debug.LogWarning("[DarkCuisine] Checkout display: "+uiError.Message);}}
 }
}
