using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

// The original table remains available for recovering items left in its slots.
public static class DarkCuisineKitchen {
 sealed class Dish { public string name, output, process, description, category; public string[] ingredients; }
 static readonly List<Dish> dishes=new List<Dish>();
 static Dish selected; static int quantity=1; static GameItem station;
 static CustomUIWindow window; static CustomUIElement title,details,stock,amount,notice,preview;
 static readonly Dictionary<string,Sprite> icons=new Dictionary<string,Sprite>();
 static readonly Color ink=new Color(.18f,.13f,.12f,1f);
 static void Add(string n,string o,string p,string c,params string[] ingredients){dishes.Add(new Dish{name=n,output=o,process=p,description="",category=c,ingredients=ingredients});}
 static void Catalog(){
  dishes.Clear();
  Add("鼠肉碎","dc_ing_rat_mince","切碎","食材加工","rat");
  Add("鼠肉肉排","dc_ing_rat_patty","煎制","食材加工","rat_mince");
  Add("上等肉排","dc_ing_patty","煎制","食材加工","meat");
  Add("特制肉汤","dark_cuisine_rat_soup","熬煮","黑暗料理","rat","bottled_water");
  Add("奶香果饮","dark_cuisine_fruit_milk","调制","正常料理","processed_milk","processed_juice");
  Add("芝士肉汤","dark_cuisine_cheese_soup","熬煮","正常料理","meat","processed_cheese","bottled_water");
  foreach(var r in DarkCuisineRecipes.recipes){string id="dc_food_"+r.id;bool happy=r.id=="happy_drink"||r.id=="happy_pudding"||r.id=="happy_jelly"||r.id=="soaked_pudding";
   dishes.Add(new Dish{name=r.name,output=id,process=DarkCuisineRecipes.ProcessName(r),description=r.description,category=happy?"快乐料理":DarkCuisineClassification.IsDark(id)?"黑暗料理":"正常料理",ingredients=r.ingredients});}
 }
 static void Size(CustomUIElement e,float w,float h){if(e==null||!e.IsAlive)return;if(w>0)e.SetFixedWidth(w);e.SetPreferredSize(w,h);var r=e.Rect;if(r==null)return;var l=r.GetComponent<LayoutElement>();if(l==null)l=r.gameObject.AddComponent<LayoutElement>();l.minHeight=h;l.preferredHeight=h;l.flexibleHeight=0;if(e.text!=null){e.text.enableAutoSizing=false;e.text.fontSize=20;e.text.enableWordWrapping=false;}}
 static CustomUIElement Text(CustomUIBuilder ui,string s,float w,float h){ui.AddLabel(s,null);Size(ui.Last,w,h);if(ui.Last!=null)ui.Last.SetTextColor(ink);return ui.Last;}
 static void Button(CustomUIBuilder ui,string s,Action a,float w,float h){ui.AddButton(s,a,null);Size(ui.Last,w,h);if(ui.Last!=null)DarkCuisineMarketStyle.Paint(ui.Last.button);}
 static Sprite Icon(string id){Sprite cached;if(icons.TryGetValue(id,out cached)&&cached!=null)return cached;GameItem sample=null;try{sample=ItemSpawner.Spawn(id);if(sample==null)return null;var sprite=sample.useSpriteFromMod?CustomUIManager.Instance.GetModSprite(sample.spriteAtlasPath,sample.spritePath):RenderHandler.LoadFromAtlas(sample.spriteAtlasPath,sample.spritePath);if(sprite!=null)icons[id]=sprite;return sprite;}catch(Exception e){Debug.LogWarning("[DarkCuisine kitchen] icon: "+e.Message);return null;}finally{if(sample!=null&&sample.parentInventory==null)sample.Destroy();}}
 static void Panel(CustomUIBuilder ui,float w,float h){ui.BeginPanel(w,h,TextAnchor.UpperLeft,14f,5f,null);if(ui.Last!=null){ui.Last.SetSprite("dark.cuisine.merchant:dc_ledger_paper");ui.Last.SetImageColor(Color.white);}}
 public static bool Open(GameItem item){
  if(item==null||item.identifier!="dc_kitchen_station"||!GeneralHelper.IsItemOwned(item)||CustomUIManager.Instance==null)return false;
  try{station=item;Catalog();selected=dishes[0];quantity=1;var ui=CustomUIManager.Instance.CreateWindow("dc_kitchen_new","料理工作台","dark.cuisine.merchant",null,CustomUIManager.Style.Meta);ui.SetSize(1250f,800f);ui.Center();window=ui.GetWindow();
   ui.AddLabel("选择菜品和做法，从店铺库存直接取用未收藏材料。",null);Size(ui.Last,-1,32);
   ui.BeginRow(10f,TextAnchor.UpperLeft);Panel(ui,470,640);Text(ui,"食谱分类与做法",430,36);ui.BeginTabs(3f);
   foreach(string cat in new[]{"正常料理","黑暗料理","快乐料理","食材加工"}){string category=cat;ui.BeginTab(category);ui.BeginScroll(500);
    foreach(var d in dishes){var dish=d;if(dish.category!=category)continue;ui.BeginRow(6f,TextAnchor.MiddleLeft);var icon=Icon(dish.output);if(icon!=null){ui.AddImage(icon,42,42,null);Size(ui.Last,42,42);}Button(ui,dish.name+" · "+dish.process,()=>Select(dish),330,44);ui.End();}
    ui.End();ui.End();}ui.EndTabs();ui.End();
   Panel(ui,375,640);title=Text(ui,"",335,42);ui.AddImage(Icon(selected.output),96,96,null);preview=ui.Last;Size(preview,96,96);details=Text(ui,"",335,80);Text(ui,"所需材料 / 库存",335,36);stock=Text(ui,"",335,200);ui.End();
   Panel(ui,270,640);Text(ui,"制作数量",240,38);ui.BeginRow(5,TextAnchor.MiddleLeft);Button(ui,"−",()=>Change(-1),55,44);amount=Text(ui,"1",65,44);Button(ui,"+",()=>Change(1),55,44);ui.End();
   Button(ui,"一键制作",Craft,235,48);notice=Text(ui,"",235,100);Text(ui,"材料从店内库存取用",235,32);Text(ui,"收藏物品不会被使用",235,32);ui.AddSpace(30);Button(ui,"打开旧工作台取回物品",Legacy,235,54);ui.End();ui.End();
   Refresh();ui.Show();return true;
  }catch(Exception e){Debug.LogWarning("[DarkCuisine kitchen] open: "+e);return false;}
 }
 static void Select(Dish d){selected=d;quantity=1;Refresh();}
 static void Change(int n){quantity=Math.Max(1,Math.Min(999,quantity+n));Refresh();}
 static GameGridInventory Inventory(){var e=EmporiumEntry.Instance;return e==null?null:e.invElement;}
 static Dictionary<GameItem,int> Plan(Dish dish,int count){var inv=Inventory();if(inv==null||inv.childItems==null)return null;var used=new Dictionary<GameItem,int>();
  for(int i=0;i<count;i++)foreach(var need in dish.ingredients){bool found=false;foreach(var item in inv.childItems){if(item==null||!GeneralHelper.IsItemOwned(item)||ItemPinHelper.IsPinned(item)||!item.MayRemove()||!DarkCuisineRecipes.Matches(item,need))continue;int n;used.TryGetValue(item,out n);if(n>=item.unitCount||n>=item.MaxNumRemove())continue;used[item]=n+1;found=true;break;}if(!found)return null;}return used;}
 static int Count(string need){int n=0;var inv=Inventory();if(inv==null||inv.childItems==null)return 0;foreach(var item in inv.childItems)if(item!=null&&GeneralHelper.IsItemOwned(item)&&!ItemPinHelper.IsPinned(item)&&item.MayRemove()&&DarkCuisineRecipes.Matches(item,need))n+=Math.Max(0,Math.Min(item.unitCount,item.MaxNumRemove()));return n;}
 static void Refresh(){if(selected==null)return;if(title!=null&&title.IsAlive)title.SetText(selected.name);if(preview!=null&&preview.IsAlive)preview.SetSprite(Icon(selected.output));if(details!=null&&details.IsAlive)details.SetText("做法："+selected.process+"\n"+selected.description);var lines=new List<string>();foreach(var need in selected.ingredients)lines.Add(DarkCuisineRecipes.Name(need)+"  " + Count(need)+" / "+quantity);if(stock!=null&&stock.IsAlive)stock.SetText(string.Join("\n",lines.ToArray()));if(amount!=null&&amount.IsAlive)amount.SetText(quantity.ToString());if(notice!=null&&notice.IsAlive)notice.SetText(Plan(selected,quantity)==null?"材料不足":"材料齐全");}
 static void Legacy(){try{if(window!=null)window.Close();if(station!=null&&OverlayHandler.current!=null)OverlayHandler.current.ShowInventory(station);}catch(Exception e){Debug.LogWarning("[DarkCuisine kitchen] old table: "+e);}}
 static void Craft(){var inv=Inventory();var plan=Plan(selected,quantity);if(inv==null||plan==null){Refresh();return;}var pending=new List<GameItem>();var originals=new List<GameItem>(inv.childItems);var counts=new Dictionary<GameItem,int>();foreach(var x in originals)if(x!=null)counts[x]=x.unitCount;bool committed=false;
  try{for(int i=0;i<quantity;i++){var p=ItemSpawner.Spawn(selected.output);if(p==null)throw new InvalidOperationException("missing output");pending.Add(p);ModHelper.SetItemOwnerShip(p,true);}if(!DarkCuisineLedger.HasRoom(inv,pending)){if(notice!=null)notice.SetText("库存空间不足，材料未消耗");return;}
   foreach(var p in pending)if(!GraphUtils.CanAccept(inv,p)||GraphUtils.TryAcceptAll(inv,p,-1)!=0)throw new InvalidOperationException("output placement failed");
   foreach(var pair in plan)pair.Key.SetAmount(pair.Key.unitCount-pair.Value);
   committed=true;foreach(var pair in plan)if(pair.Key.unitCount<=0)pair.Key.Destroy();
  }catch(Exception e){Debug.LogWarning("[DarkCuisine kitchen] craft: "+e);if(!committed)try{foreach(var x in new List<GameItem>(inv.childItems))if(x!=null&&!counts.ContainsKey(x))x.Destroy();foreach(var pair in counts)if(pair.Key!=null&&pair.Key.unitCount!=pair.Value)pair.Key.SetAmount(pair.Value);}catch(Exception rollback){Debug.LogWarning("[DarkCuisine kitchen] rollback: "+rollback);}if(notice!=null)notice.SetText("制作异常，请检查库存");
  }finally{if(!committed)foreach(var p in pending){var element=p as GameItemElement;if(p!=null&&p.parentInventory==null&&(element==null||!element.IsDestroyed()))p.Destroy();}}
  if(committed){Refresh();if(notice!=null&&notice.IsAlive)notice.SetText("制作完成："+selected.name+" ×"+quantity);}
 }
}

[HarmonyPatch(typeof(ItemMouseDoubleClickHandler),"OpenContentAction")]
public static class DarkCuisineKitchenOpenPatch {
 static bool Prefix(GameItem __0){return !DarkCuisineKitchen.Open(__0);}
}
