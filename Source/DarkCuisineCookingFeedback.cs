using System;
using UnityEngine;
using UnityEngine.UI;

// Presentation only: inventory transaction finishes before this component starts.
// Closing the window can discard the effect without changing any items or save data.
public class DarkCuisineCookingFeedback:MonoBehaviour {
 public bool Playing {get;private set;}
 RectTransform picture;Image pictureImage;RectTransform[] motes;Image[] colors;
 float start;string process;Action finished;
 DarkCuisineBurgerAssembly burger;
 DarkCuisineCookingScene cookware;
 Action<string> cookwareStageChanged;
 int cookwareStage;
 string cookwareProcessLabel;
 Action<string> burgerStageChanged;
 int burgerStage;
 Vector3 originalScale,originalAngles;Color originalColor;
 public void Cancel(){ResetEffect();finished=null;}
 // Completion text belongs to the fixed status area, never to the image.
 public void ClearStamp(){
  if(Playing||burger==null)return;
  burger.Dispose();
  burger=null;
 }
 internal bool BurgerServed {get{return burger!=null&&!Playing;}}
 internal bool PlayBurger(Sprite[] ingredients,string output,Action<string> onStage,Action done){
  if(Playing)return false;
  ClearStamp();
  var animation=new DarkCuisineBurgerAssembly();
  try{
   if(!animation.Create((RectTransform)transform,ingredients,output)){
    animation.Dispose();
    Debug.LogWarning("[DarkCuisine] Burger animation atlases unavailable.");
    return false;
   }
  }catch{
   animation.Dispose();
   throw;
  }
  burger=animation;
  burgerStage=-1;
  burgerStageChanged=onStage;
  finished=done;
  start=Time.unscaledTime;
  Playing=true;
  AnimateBurger();
  return true;
 }
 internal bool PlayCookware(string method,Sprite[] ingredients,string[] labels,string[] materialIds,Action<string> onStage,Action done){
  if(Playing)return false;
  bool baking=method=="烘烤";
  if(!baking&&!DarkCuisineCookingScene.IsBoiling(method))return false;
  ClearStamp();
  var scene=new DarkCuisineCookingScene();
  cookware=scene;
  if(!scene.Create((RectTransform)transform,baking,ingredients,labels,materialIds)){
   cookware=null;
   Debug.LogWarning("[DarkCuisine] Reference cookware sprites unavailable.");
   return false;
  }
  finished=done;
  cookwareStageChanged=ingredients==null?null:onStage;
  cookwareStage=-1;
  cookwareProcessLabel=baking?"正在烘烤 · 炉内加热":"正在水煮 · 锅内加热";
  start=Time.unscaledTime;
  Playing=true;
  AnimateCookware();
  return true;
 }
 public void Play(string method,bool debut,Action done){
  if(Playing)return;ClearStamp();picture=transform as RectTransform;if(picture==null){done();return;}
  pictureImage=GetComponent<Image>();originalScale=picture.localScale;originalAngles=picture.localEulerAngles;if(pictureImage!=null)originalColor=pictureImage.color;
  process=method??"";finished=done;start=Time.unscaledTime;Playing=true;
  if(motes==null){motes=new RectTransform[9];colors=new Image[9];for(int i=0;i<9;i++){var obj=new GameObject("CookingPixel",typeof(RectTransform),typeof(Image),typeof(LayoutElement));obj.transform.SetParent(transform,false);obj.GetComponent<LayoutElement>().ignoreLayout=true;motes[i]=obj.GetComponent<RectTransform>();motes[i].sizeDelta=new Vector2(5+i%3*2,5+i%3*2);colors[i]=obj.GetComponent<Image>();colors[i].raycastTarget=false;}
  }
 }
 void Update(){if(!Playing)return;try{if(burger!=null)AnimateBurger();else if(cookware!=null)AnimateCookware();else Animate();}catch(Exception e){Debug.LogWarning("[DarkCuisine] Cooking animation: "+e);Complete();}}
 void AnimateCookware(){
  float elapsed=Time.unscaledTime-start;
  if(elapsed>=DarkCuisineBurgerAssembly.Duration){Complete();return;}
  cookware.Draw(elapsed);
  int stage=elapsed<DarkCuisineBurgerAssembly.PreparationEnd?0:elapsed<DarkCuisineBurgerAssembly.AssemblyEnd?1:2;
  if(stage==cookwareStage)return;
  cookwareStage=stage;
  cookwareStageChanged?.Invoke(stage==0?"正在备料 · 食材摆放":stage==1?cookwareProcessLabel:"正在装盘 · 准备出餐");
 }
 void Complete(bool keepServedBurger=false){
  if(keepServedBurger){Playing=false;burgerStageChanged=null;}
  else ResetEffect();
  var done=finished;
  finished=null;
  if(done!=null)done();
 }
 void AnimateBurger(){
  float elapsed=Time.unscaledTime-start;
  if(elapsed>=DarkCuisineBurgerAssembly.Duration){
   burger.Draw(DarkCuisineBurgerAssembly.Duration);
   Complete(true);
   return;
  }
  int stage=elapsed<DarkCuisineBurgerAssembly.PreparationEnd?0:elapsed<DarkCuisineBurgerAssembly.AssemblyEnd?1:2;
  burger.Draw(elapsed);
  if(stage==burgerStage)return;
  burgerStage=stage;
  burgerStageChanged?.Invoke(stage==0?"正在备料 · 食材摆放":stage==1?"正在组装 · 逐层叠放":"正在装盘 · 准备出餐");
 }
 void Animate(){float elapsed=Time.unscaledTime-start;float t=Mathf.Clamp01(elapsed/1.65f);bool liquid=process.Contains("煮")||process.Contains("泡")||process.Contains("调")||process.Contains("炖");
  float motion=Mathf.Sin(elapsed*(liquid?9f:16f));picture.localEulerAngles=originalAngles+new Vector3(0,0,motion*(liquid?3f:9f)*(1-t));picture.localScale=originalScale*(1+Mathf.Sin(t*Mathf.PI)*.08f);
  for(int i=0;i<motes.Length;i++){float phase=(elapsed*.85f+i/9f)%1f;float x=liquid?Mathf.Sin(phase*6.28f+i)*32f:(i-4)*8f;float y=-10+phase*75f;motes[i].anchoredPosition=new Vector2(x,y);colors[i].color=liquid?new Color(.92f,.91f,.78f,(1-phase)*.8f):new Color(1f,.58f,.18f,(1-phase)*.85f);}
  if(t>=1)Complete();
 }
 void ResetEffect(){Playing=false;if(burger!=null){burger.Dispose();burger=null;burgerStageChanged=null;return;}if(cookware!=null){cookware.Dispose();cookware=null;cookwareStageChanged=null;return;}if(picture!=null){picture.localScale=originalScale;picture.localEulerAngles=originalAngles;}if(pictureImage!=null)pictureImage.color=originalColor;if(colors!=null)foreach(var c in colors)if(c!=null)c.color=Color.clear;}
 void OnDisable(){ResetEffect();finished=null;}
}
