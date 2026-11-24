using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;

// The transparent sprites are Chrome captures of the final recipe-book CSS.
// Coordinates preserve the props' positions relative to the prototype stage.
internal sealed class DarkCuisineCookingScene : IDisposable {
 const string ModId="dark.cuisine.merchant";
 const int AtlasSize=256;
 readonly List<Sprite> slices=new List<Sprite>();
 RectTransform root;
 Image preview, pot, lid, spoon, bubbles, flame, steam, oven, door, plate, servedDish;
 bool previewWasEnabled,bake,animateBake;
 Vector2 platePosition,spoonPosition,lidPosition,steamPosition;
 Image[] prepIcons,dropIcons;
 TextMeshProUGUI[] captions;
 sealed class Pour {
  internal Image vessel,stream;
  internal Color32 tint;
 }
 readonly List<Pour> pours=new List<Pour>();
 Image ovenHeat,ovenLamp,rawInOven,cookedInOven;
 Vector2 intakeCenter;
 const float LiquidY=-7;
 const float PrepY=1;

 internal static bool IsBoiling(string method){
  return method=="水煮"||method=="熬煮"||method=="煮制";
 }

 internal bool Create(RectTransform parent,bool baking,Sprite[] ingredients,string[] labels,string[] materialIds){
  var atlas=CustomUIManager.Instance.GetModSprite(ModId,"dc_cooking_cookware_reference");
  preview=parent.GetComponent<Image>();
  if(atlas==null||preview==null||preview.sprite==null)return false;
  bake=baking;
  animateBake=baking&&ingredients!=null;
  previewWasEnabled=preview.enabled;
  root=NewRect(parent,"Reference cookware");
  plate=Part(atlas,"Serving tray",133,140,120,10,0,-50);
  platePosition=plate.rectTransform.anchoredPosition;
  servedDish=NewImage("Recipe result",preview.sprite,84,84,0,-14);
  if(bake){
   oven=Part(atlas,"Oven body",0,63,130,92,-10,-4);
   if(animateBake)CreateOvenContents(ingredients,labels);
   door=Part(atlas,"Oven door",133,76,110,62,-10,-39);
   door.rectTransform.pivot=new Vector2(.5f,0);
  }else{
   pot=Part(atlas,"Pot and liquid",0,0,132,61,-10,-19.5f);
   spoon=Part(atlas,"Spoon",135,16,11,58,12.5f,-9.1f);
   spoon.rectTransform.pivot=new Vector2(.5f,.05f);
   spoonPosition=spoon.rectTransform.anchoredPosition;
   bubbles=Part(atlas,"Bubbles",0,158,54,12,-12,-4);
   flame=Part(atlas,"Stove flame",56,158,52,9,-10,-44.5f);
   steam=Part(atlas,"Steam",110,158,65,28,-9.5f,30);
   steamPosition=steam.rectTransform.anchoredPosition;
   lid=Part(atlas,"Lid",135,0,108,14,-10,16);
   lidPosition=lid.rectTransform.anchoredPosition;
   CreateBoilIngredients(ingredients,labels,materialIds);
  }
  return true;
 }

 internal void Draw(float elapsed){
  float cookStart=DarkCuisineBurgerAssembly.PreparationEnd;
  float serveStart=DarkCuisineBurgerAssembly.AssemblyEnd;
  bool cooking=elapsed>=cookStart&&elapsed<serveStart;
  bool serving=elapsed>=serveStart;
  preview.enabled=previewWasEnabled&&bake&&!animateBake&&!cooking&&!serving;
  float serveProgress=Ease((elapsed-serveStart)/.6f);
  plate.enabled=serving;
  plate.rectTransform.anchoredPosition=platePosition+Vector2.right*(1-serveProgress)*110;
  if(!bake||animateBake)Alpha(plate,serveProgress);
  servedDish.enabled=serving;
  float dishProgress=Ease((elapsed-serveStart-.1f)/.8f);
  servedDish.rectTransform.anchoredPosition=new Vector2(0,Mathf.Lerp(48,-14,dishProgress));
  Alpha(servedDish,Mathf.Clamp01(dishProgress*2));
  if(bake){
   oven.enabled=door.enabled=cooking;
   float phase=(elapsed-cookStart)/2.2f;
   float close=Mathf.InverseLerp(.2f,.35f,phase)*(1-Mathf.InverseLerp(.75f,1,phase));
   door.rectTransform.localScale=new Vector3(1,close,1);
   if(animateBake){
    DrawPrep(elapsed,cookStart);
    DrawOvenContents(cooking,phase,elapsed-cookStart);
   }
  }else{
   DrawPot(cooking,elapsed-cookStart,1-Ease((elapsed-serveStart+.14f)/.14f));
   DrawPrep(elapsed,cookStart);
   DrawBoilIngredients(elapsed,cookStart,serving);
  }
 }

 static Color32? LiquidTint(string id){
  switch(id){
   case "bottled_water":return new Color32(163,191,174,255);
   case "processed_milk":return new Color32(238,220,178,255);
   case "rat_soup":return new Color32(168,126,75,255);
   case "sauce":return new Color32(151,87,56,255);
   default:return null;
  }
 }

 void CreateBoilIngredients(Sprite[] ingredients,string[] labels,string[] materialIds){
  CreatePrep(ingredients,labels);
  // Clip the falling food and stream at the surface rather than drawing over the pot front.
  var intake=NewRect(root,"Above liquid");
  intakeCenter=new Vector2(0,LiquidY+56);
  intake.anchoredPosition=intakeCenter;
  intake.sizeDelta=new Vector2(190,112);
  intake.gameObject.AddComponent<RectMask2D>();
  intake.SetSiblingIndex(bubbles.transform.GetSiblingIndex());
  var solids=new List<Image>();
  for(int i=0;i<ingredients.Length;i++){
   var tint=LiquidTint(materialIds[i]);
   if(tint.HasValue){
    var pour=new Pour{
     vessel=NewImage("Pouring vessel",ingredients[i],58,58,55,53),
     stream=NewImage("Liquid stream",null,4,1,0,0),
     tint=tint.Value
    };
    pour.stream.rectTransform.SetParent(intake,false);
    pour.stream.rectTransform.pivot=new Vector2(.5f,1);
    if(materialIds[i]=="bottled_water")pours.Insert(0,pour);
    else pours.Add(pour);
    continue;
   }
   var drop=NewImage("Falling ingredient "+i,ingredients[i],48,48,0,0);
   drop.rectTransform.SetParent(intake,false);
   solids.Add(drop);
  }
  dropIcons=solids.ToArray();
 }

 void CreatePrep(Sprite[] ingredients,string[] labels){
  prepIcons=new Image[ingredients.Length];
  captions=new TextMeshProUGUI[ingredients.Length];
  float spacing=Mathf.Min(68,190f/Mathf.Max(1,ingredients.Length-1));
  for(int i=0;i<ingredients.Length;i++){
   float x=-74+i*spacing;
   prepIcons[i]=NewImage("Prep ingredient "+i,ingredients[i],48,48,x,PrepY);
   captions[i]=NewRect(root,"Prep caption "+i).gameObject.AddComponent<TextMeshProUGUI>();
   captions[i].rectTransform.sizeDelta=new Vector2(spacing+2,16);
   captions[i].text=labels[i];
   captions[i].raycastTarget=false;
   DarkCuisineKitchen.BookType(captions[i],11,new Color32(60,43,33,255),TextAlignmentOptions.Center);
  }
 }

 void DrawPrep(float elapsed,float cookStart){
  bool preparing=elapsed<cookStart;
  for(int i=0;i<prepIcons.Length;i++){
   var icon=prepIcons[i];
   var caption=captions[i];
   float t=Mathf.Clamp01((elapsed-i*.12f)/.65f);
   float shift=t<.7f?Mathf.Lerp(65,-2,Ease(t/.7f)):Mathf.Lerp(-2,0,Ease((t-.7f)/.3f));
   float alpha=Mathf.InverseLerp(0,.7f,t);
   icon.enabled=preparing&&icon.sprite!=null&&alpha>0;
   caption.enabled=preparing&&alpha>0;
   var position=icon.rectTransform.anchoredPosition;
   icon.rectTransform.anchoredPosition=new Vector2(position.x,PrepY+shift);
   icon.rectTransform.localEulerAngles=new Vector3(0,0,Mathf.Lerp(15,0,Ease(t)));
   caption.rectTransform.anchoredPosition=new Vector2(position.x,PrepY+shift-34);
   caption.alpha=alpha;
   Alpha(icon,alpha);
  }
 }

 void CreateOvenContents(Sprite[] ingredients,string[] labels){
  CreatePrep(ingredients,labels);
  var cavity=NewRect(root,"Oven cavity");
  cavity.anchoredPosition=new Vector2(-10,-8);
  cavity.sizeDelta=new Vector2(94,47);
  cavity.gameObject.AddComponent<RectMask2D>();
  ovenHeat=NewImage("Cavity heat tint",null,94,47,0,0);
  rawInOven=NewImage("Raw main ingredient",ingredients[0],46,46,0,0);
  cookedInOven=NewImage("Cooked result in oven",servedDish.sprite,46,46,0,0);
  ovenHeat.rectTransform.SetParent(cavity,false);
  rawInOven.rectTransform.SetParent(cavity,false);
  cookedInOven.rectTransform.SetParent(cavity,false);
  ovenLamp=NewImage("Oven heat indicator tint",null,6,6,36,31);
 }

 void DrawOvenContents(bool cooking,float phase,float cookTime){
  float entering=Ease(phase/.25f);
  float leaving=Ease((phase-.78f)/.22f);
  float cooked=Ease((phase-.40f)/.29f);
  float opacity=entering*(1-leaving);
  float x=Mathf.Lerp(-70,0,entering)+65*leaving;
  rawInOven.enabled=cooking&&opacity>0&&cooked<1;
  cookedInOven.enabled=cooking&&opacity>0&&cooked>0;
  rawInOven.rectTransform.anchoredPosition=cookedInOven.rectTransform.anchoredPosition=new Vector2(x,0);
  Alpha(rawInOven,opacity*(1-cooked));
  Alpha(cookedInOven,opacity*cooked);
  float heat=Mathf.Floor(Mathf.PingPong(cookTime/.7f,1)*3)/3;
  ovenHeat.enabled=ovenLamp.enabled=cooking;
  ovenHeat.color=new Color(.533f,.318f,.227f,.18f+.52f*heat);
  ovenLamp.color=new Color(1,.79f,.39f,.12f+.54f*heat);
 }

 void DrawBoilIngredients(float elapsed,float cookStart,bool serving){
  float boil=elapsed-cookStart;
  float firstDrop=pours.Count>1?.70f:.45f;
  for(int i=0;i<dropIcons.Length;i++){
   var drop=dropIcons[i];
   float travel=(boil-firstDrop-i*.22f)/.65f;
   drop.enabled=!serving&&drop.sprite!=null&&travel>0&&travel<1;
   float t=Ease(travel);
   float x=Mathf.Min(20,-37+i*27);
   drop.rectTransform.anchoredPosition=new Vector2(x,Mathf.Lerp(65,-24,t))-intakeCenter;
   drop.rectTransform.localEulerAngles=new Vector3(0,0,Mathf.Lerp(15,-20,t));
   Alpha(drop,Mathf.Min(Mathf.InverseLerp(0,.3f,travel),1-Mathf.InverseLerp(.7f,1,travel)));
  }
  float pourDuration=pours.Count>1?.45f:.65f;
  for(int i=0;i<pours.Count;i++)DrawPour(pours[i],(boil-i*pourDuration)/pourDuration);
 }

 void DrawPour(Pour item,float pour){
  Image bottle=item.vessel,stream=item.stream;
  bottle.enabled=bottle.sprite!=null&&pour>0&&pour<1;
  float tip=Ease(Mathf.Min(pour/.25f,(1-pour)/.35f));
  var bottlePosition=new Vector2(55,53+Mathf.Lerp(24,0,tip));
  float angle=132*tip;
  bottle.rectTransform.anchoredPosition=bottlePosition;
  bottle.rectTransform.localEulerAngles=new Vector3(0,0,angle);
  Alpha(bottle,tip);
  Vector2 mouth=bottlePosition+(Vector2)(Quaternion.Euler(0,0,angle)*Vector3.up*25);
  float water=Mathf.Min(Mathf.InverseLerp(.18f,.34f,pour),1-Mathf.InverseLerp(.64f,.83f,pour));
  stream.enabled=bottle.enabled&&water>0;
  stream.rectTransform.anchoredPosition=mouth-intakeCenter;
  stream.rectTransform.sizeDelta=new Vector2(4,Mathf.Max(0,mouth.y-LiquidY)*Ease(water));
  var tint=item.tint;
  tint.a=(byte)(255*water);
  stream.color=tint;
 }

 void DrawPot(bool visible,float t,float clear){
  pot.enabled=bubbles.enabled=flame.enabled=steam.enabled=visible;
  Alpha(pot,clear);
  float vapor=Mathf.Repeat(t/1.1f,1);
  steam.rectTransform.anchoredPosition=steamPosition+Vector2.up*Mathf.Lerp(-4,15,vapor);
  Alpha(steam,Mathf.Lerp(.20f,.70f,Mathf.Sin(vapor*Mathf.PI))*(1-vapor)*clear);
  Alpha(bubbles,(.55f+.45f*Mathf.PingPong(t*5,1))*clear);
  flame.rectTransform.localScale=new Vector3(1,.7f+.5f*Mathf.PingPong(t/.175f,1),1);
  Alpha(flame,clear);

  float stir=(t-1.1f)/.75f;
  spoon.enabled=visible&&stir>0&&stir<1;
  float dip=Ease(Mathf.Min(stir/.20f,(1-stir)/.20f));
  spoon.rectTransform.anchoredPosition=spoonPosition+Vector2.up*(1-dip)*40;
  spoon.rectTransform.localEulerAngles=new Vector3(0,0,Mathf.Sin(stir*4*Mathf.PI)*19*dip);
  Alpha(spoon,dip*clear);

  float cover=Mathf.Clamp01((t-1.65f)/.65f);
  lid.enabled=visible&&cover>0;
  float settled=Ease(cover/.30f);
  lid.rectTransform.anchoredPosition=lidPosition+Vector2.up*(1-settled)*35;
  lid.rectTransform.localEulerAngles=new Vector3(0,0,Mathf.Sin(cover*4*Mathf.PI)*(1-cover)*4);
  Alpha(lid,settled*clear);
 }

 static void Alpha(Image image,float alpha){image.color=new Color(1,1,1,alpha);}
 static float Ease(float t){t=Mathf.Clamp01(t);return t*t*(3-2*t);}

 static RectTransform NewRect(Transform parent,string name){
  var rect=(RectTransform)new GameObject(name,typeof(RectTransform)).transform;
  rect.SetParent(parent,false);
  rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);
  return rect;
 }
 Image Part(Sprite atlas,string name,int x,int y,int w,int h,float cx,float cy){
  Rect region=atlas.rect;
  float sx=region.width/AtlasSize,sy=region.height/AtlasSize;
  var sprite=Sprite.Create(atlas.texture,
   new Rect(region.x+x*sx,region.y+region.height-(y+h)*sy,w*sx,h*sy),
   new Vector2(.5f,.5f));
  slices.Add(sprite);
  return NewImage(name,sprite,w,h,cx,cy);
 }
 Image NewImage(string name,Sprite sprite,int w,int h,float cx,float cy){
  var rect=NewRect(root,name);
  rect.sizeDelta=new Vector2(w,h);
  rect.anchoredPosition=new Vector2(cx,cy);
  var image=rect.gameObject.AddComponent<Image>();
  image.sprite=sprite;
  image.preserveAspect=true;
  image.raycastTarget=false;
  return image;
 }
 public void Dispose(){
  if(preview!=null)preview.enabled=previewWasEnabled;
  if(root!=null){root.gameObject.SetActive(false);Object.Destroy(root.gameObject);}
  foreach(var sprite in slices)Object.Destroy(sprite);
 }
}
