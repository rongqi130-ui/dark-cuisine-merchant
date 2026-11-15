using System;
using UnityEngine;
using UnityEngine.UI;

// Presentation only: inventory transaction finishes before this component starts.
// Closing the window can discard the effect without changing any items or save data.
public class DarkCuisineCookingFeedback:MonoBehaviour {
 public bool Playing {get;private set;}
 RectTransform picture;Image pictureImage;RectTransform[] motes;Image[] colors;
 float start;string process;Action finished;
 Vector3 originalScale,originalAngles;Color originalColor;
 public void Cancel(){ResetEffect();finished=null;ClearStamp();}
 // Completion text belongs to the fixed status area, never to the image.
 public void ClearStamp(){}
 public void Play(string method,bool debut,Action done){
  if(Playing)return;picture=transform as RectTransform;if(picture==null){done();return;}
  pictureImage=GetComponent<Image>();originalScale=picture.localScale;originalAngles=picture.localEulerAngles;if(pictureImage!=null)originalColor=pictureImage.color;
  process=method??"";finished=done;start=Time.unscaledTime;Playing=true;
  if(motes==null){motes=new RectTransform[9];colors=new Image[9];for(int i=0;i<9;i++){var obj=new GameObject("CookingPixel",typeof(RectTransform),typeof(Image),typeof(LayoutElement));obj.transform.SetParent(transform,false);obj.GetComponent<LayoutElement>().ignoreLayout=true;motes[i]=obj.GetComponent<RectTransform>();motes[i].sizeDelta=new Vector2(5+i%3*2,5+i%3*2);colors[i]=obj.GetComponent<Image>();colors[i].raycastTarget=false;}
  }
 }
 void Update(){if(!Playing)return;try{Animate();}catch(Exception e){Debug.LogWarning("[DarkCuisine] Cooking animation: "+e);Complete();}}
 void Complete(){ResetEffect();var done=finished;finished=null;if(done!=null)done();}
 void Animate(){float elapsed=Time.unscaledTime-start;float t=Mathf.Clamp01(elapsed/1.65f);bool liquid=process.Contains("煮")||process.Contains("泡")||process.Contains("调")||process.Contains("炖");
  float motion=Mathf.Sin(elapsed*(liquid?9f:16f));picture.localEulerAngles=originalAngles+new Vector3(0,0,motion*(liquid?3f:9f)*(1-t));picture.localScale=originalScale*(1+Mathf.Sin(t*Mathf.PI)*.08f);
  for(int i=0;i<motes.Length;i++){float phase=(elapsed*.85f+i/9f)%1f;float x=liquid?Mathf.Sin(phase*6.28f+i)*32f:(i-4)*8f;float y=-10+phase*75f;motes[i].anchoredPosition=new Vector2(x,y);colors[i].color=liquid?new Color(.92f,.91f,.78f,(1-phase)*.8f):new Color(1f,.58f,.18f,(1-phase)*.85f);}
  if(t>=1)Complete();
 }
 void ResetEffect(){Playing=false;if(picture!=null){picture.localScale=originalScale;picture.localEulerAngles=originalAngles;}if(pictureImage!=null)pictureImage.color=originalColor;if(colors!=null)foreach(var c in colors)if(c!=null)c.color=Color.clear;}
 void OnDisable(){ResetEffect();finished=null;}
}
