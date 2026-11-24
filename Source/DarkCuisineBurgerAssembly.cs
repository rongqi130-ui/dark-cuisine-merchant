using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Visuals for layered burgers. The production transaction owns
// the ingredients and output; each actor here is just an image.
internal sealed class DarkCuisineBurgerAssembly : IDisposable {
 internal const float PreparationEnd=.9f, AssemblyEnd=3.3f, Duration=4.4f;
 const string ModId="dark.cuisine.merchant";
 const float PlateCenterY=-38, StackPlateOffset=12;
 static readonly Rect[] LayerCrops={
  new Rect(82,971,467,127), new Rect(696,333,476,100), new Rect(82,192,491,251)
 };
 static readonly float[] LayerWidths={106,100,106};
 static readonly float[] LayerHeights={28,24,61};
 static readonly float[] LayerBottoms={0,25,46};
 readonly List<Sprite> sprites=new List<Sprite>();
 RectTransform scene, stack;
 Image source, plate;
 Image garnish,variantResult;
 CanvasGroup variantLayers;
 bool sourceWasEnabled;
 Image[] materials, layers;

 internal bool Create(RectTransform preview,Sprite[] ingredients,string output){
  var manager=CustomUIManager.Instance;
  var parts=manager.GetModSprite(ModId,"dc_cooking_burger_parts");
  var props=manager.GetModSprite(ModId,"dc_cooking_props_pixel");
  if(parts==null||props==null)return false;
  source=preview.GetComponent<Image>();
  if(source!=null)sourceWasEnabled=source.enabled;
  scene=CreateRect("Burger assembly",preview);
  plate=CreateImage(scene,"Serving plate",Slice(props,new Rect(851,851,391,206),1254,1254),140,74);
  plate.rectTransform.anchoredPosition=new Vector2(0,PlateCenterY);
  stack=CreateRect("Assembled burger",scene);
  bool variant=output!="dc_food_burger";
  if(variant&&source!=null&&source.sprite!=null){
   variantLayers=stack.gameObject.AddComponent<CanvasGroup>();
   variantResult=CreateImage(scene,"Recipe-specific burger",source.sprite,136,136);
   variantResult.rectTransform.anchoredPosition=new Vector2(0,10);
  }
  layers=new Image[LayerCrops.Length];
  for(int i=0;i<layers.Length;i++){
   bool recipePatty=i==1&&output=="dc_food_special_burger";
   var sprite=recipePatty?ingredients[1]:Slice(parts,LayerCrops[i],1261,1247);
   layers[i]=CreateImage(stack,"Burger layer "+i,sprite,LayerWidths[i],recipePatty?42:LayerHeights[i]);
   if(sprite==null)layers[i].enabled=false;
   PoseLayer(i,0,1);
  }
  if(variant&&ingredients[2]!=null){
   garnish=CreateImage(stack,"Recipe topping",ingredients[2],46,46);
   garnish.transform.SetSiblingIndex(layers[2].transform.GetSiblingIndex());
  }
  materials=new Image[ingredients.Length];
  for(int i=0;i<ingredients.Length;i++){
   if(ingredients[i]==null)continue;
   materials[i]=CreateImage(scene,"Ingredient "+i,ingredients[i],52,52);
  }
  if(source!=null)source.enabled=false;
  return true;
 }

 internal void Draw(float elapsed){
  bool preparing=elapsed<PreparationEnd;
  bool plating=elapsed>=AssemblyEnd;
  stack.gameObject.SetActive(!preparing);
  plate.enabled=plating;
  if(variantResult!=null)variantResult.enabled=plating;
  for(int i=0;i<materials.Length;i++){
   var ingredient=materials[i];
   if(ingredient==null)continue;
   ingredient.enabled=preparing;
   if(!preparing)continue;
   float t=Mathf.Clamp01((elapsed-i*.12f)/.65f);
   ingredient.rectTransform.anchoredPosition=new Vector2((i-(materials.Length-1)*.5f)*64f,Land(t,.7f,65));
   ingredient.rectTransform.localEulerAngles=new Vector3(0,0,Mathf.Lerp(15,0,Ease(t)));
   ingredient.color=new Color(1,1,1,Mathf.Clamp01(t/.7f));
  }
  if(preparing)return;
  float assemblyTime=elapsed-PreparationEnd;
  float meat=Mathf.InverseLerp(0,.8f,assemblyTime);
  float cap=Mathf.InverseLerp(1.95f*.55f,1.95f,assemblyTime);
  PoseLayer(1,Land(meat,.8f,70),Mathf.Clamp01(meat*4));
  PoseLayer(2,Land(cap,(.88f-.55f)/(1-.55f),80),Mathf.Clamp01(cap*3));
  if(garnish!=null){
   float topping=Mathf.InverseLerp(.67f,1.38f,assemblyTime);
   garnish.rectTransform.anchoredPosition=new Vector2(0,Mathf.Lerp(55,2,Ease(topping)));
   garnish.color=new Color(1,1,1,Mathf.Sin(topping*Mathf.PI));
  }
  float plated=Ease(Mathf.InverseLerp(AssemblyEnd,AssemblyEnd+.6f,elapsed));
  plate.rectTransform.anchoredPosition=new Vector2(65*(1-plated),PlateCenterY);
  plate.color=new Color(1,1,1,plated);
  float serving=Ease(Mathf.InverseLerp(AssemblyEnd+.1f,AssemblyEnd+.9f,elapsed));
  stack.anchoredPosition=new Vector2(0,serving*StackPlateOffset);
  if(variantResult!=null){
   variantResult.color=new Color(1,1,1,serving);
   variantLayers.alpha=1-serving;
  }
 }

 void PoseLayer(int i,float lift,float alpha){
  layers[i].rectTransform.anchoredPosition=new Vector2(0,-46+LayerBottoms[i]+LayerHeights[i]*.5f+lift);
  layers[i].color=new Color(1,1,1,alpha);
 }

 static float Ease(float t){return t*t*(3-2*t);}

 // Let each layer touch down before settling at its final stacking height.
 static float Land(float t,float contact,float height){
  if(t<contact)return Mathf.Lerp(height,-2,Ease(t/contact));
  return Mathf.Lerp(-2,0,Ease((t-contact)/(1-contact)));
 }

 Sprite Slice(Sprite atlas,Rect crop,float width,float height){
  Rect region=atlas.rect;
  float x=region.width/width, y=region.height/height;
  var sprite=Sprite.Create(atlas.texture,new Rect(region.x+crop.x*x,region.y+region.height-crop.yMax*y,crop.width*x,crop.height*y),new Vector2(.5f,.5f));
  sprites.Add(sprite);
  return sprite;
 }

 static RectTransform CreateRect(string name,Transform parent){
  var obj=new GameObject(name,typeof(RectTransform));
  var rect=(RectTransform)obj.transform;
  rect.SetParent(parent,false);
  rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);
  return rect;
 }

 static Image CreateImage(RectTransform parent,string name,Sprite sprite,float width,float height){
  var rect=CreateRect(name,parent);
  rect.sizeDelta=new Vector2(width,height);
  var image=rect.gameObject.AddComponent<Image>();
  image.sprite=sprite;
  image.preserveAspect=true;
  image.raycastTarget=false;
  return image;
 }

 public void Dispose(){
  if(source!=null)source.enabled=sourceWasEnabled;
  source=null;
  if(scene!=null){
   scene.gameObject.SetActive(false);
   UnityEngine.Object.Destroy(scene.gameObject);
  }
  scene=null;
  foreach(var sprite in sprites)UnityEngine.Object.Destroy(sprite);
  sprites.Clear();
 }
}
