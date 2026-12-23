using UnityEngine;
using System.Collections;
using System.IO;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 Transform handCart;
 readonly Transform[] frontRow=new Transform[6];
 readonly MeshRenderer[] cartColor=new MeshRenderer[6];
 readonly float[] landed=new float[6];
 float shiftAge,carrySpring;
 bool cartHidden;
 void MakeBasket(){
  handCart=Group(world,"Hachihana | shopping basket");handCart.gameObject.layer=9;
  var jade=Paint("186955",.44f);var edge=Paint("34967D",.51f);var ivory=Paint("F8DCAC",.35f);
  var amber=Paint("CB4B2D",.28f);
  Box(handCart,jade,0,-.38f,0,3.16f,.095f,2.06f);
  for(int s=-1;s<=1;s+=2){
   float z=s*1.035f;
   Round(handCart,jade,0,-.3f,z,3.28f,.175f,.102f,.055f);
   for(int k=-10;k<=10;k++)Box(handCart,jade,k*.154f,-.051f,z,.057f,.46f,.063f);
   Round(handCart,edge,0,.208f,z,3.39f,.154f,.147f,.069f);
   Round(handCart,ivory,0,.282f,z,3.36f,.057f,.156f,.026f);
   Box(handCart,jade,s*1.59f,-.094f,0,.093f,.58f,2.08f);
   Box(handCart,ivory,s*1.604f,.257f,0,.105f,.098f,2.08f);
   Box(handCart,edge,s*1.593f,.161f,0,.149f,.14f,2.08f);
   for(int j=-1;j<=1;j+=2){
    Round(handCart,amber,s*1.683f,.27f,j*.548f,.082f,.087f,1.18f,.037f);
    Ball(handCart,ivory,s*1.68f,.27f,j*.08f,.083f);
   }
   Round(handCart,amber,0,.235f,s*1.146f,3.41f,.063f,.066f,.029f);
   Round(handCart,ivory,0,.235f,s*1.146f,1.22f,.106f,.115f,.045f);
  }
  Round(handCart,ivory,0,-.054f,-1.101f,1.14f,.4f,.071f,.055f);
  for(int j=0;j<8;j++){
   float a=j*PI/4;
   Ball(handCart,amber,.094f*Cos(a),-.054f+.094f*Sin(a),-1.15f,.048f,.048f,.02f);
  }
  Ball(handCart,gold,0,-.054f,-1.154f,.049f,.049f,.02f);
  for(int j=0;j<6;j++){
   var ball=frontRow[j]=Instantiate(catches[0].shell,handCart,false);
   cartColor[j]=ball.GetChild(0).GetComponent<MeshRenderer>();
   ball.localScale=V.one*.494f;
  }
  handCart.gameObject.SetActive(false);
 }
 V CartSlot(int j)=>P((j%3-1)*1.026f,.17f+(j==0?.085f:0),j<3?-.48f:.52f);
 bool CycleBasket(int delta){
  if(d.bag.Count<2||AtDesk||riding||menu!=Page.None||d.rooftop||delta==0)return false;
  foreach(var b in catches)if(b.shell.gameObject.activeSelf)return false;
  int n=d.bag.Count;
  if(delta>0){int first=d.bag[0];d.bag.RemoveAt(0);d.bag.Add(first);}
  else{int last=d.bag[n-1];d.bag.RemoveAt(n-1);d.bag.Insert(0,last);}
  dirty=true;shiftAge=.27f;
  Tell("次に開けるのは　"+colorNames[d.bag[0]]);
  return true;
 }
 void Carry(float dt){
  if(!handCart)return;
  bool show=!cartHidden&&mix66<=0&&!tour&&!d.rooftop&&!AtDesk&&menu==Page.None&&!riding&&letter<0&&(d.bag.Count>0||trial&&Loose>0);
  if(handCart.gameObject.activeSelf!=show)handCart.gameObject.SetActive(show);
  if(!show)return;
  carrySpring=Max(0,carrySpring-dt);shiftAge=Max(0,shiftAge-dt);
  float bump=Sin(carrySpring*PI/.23f);
  var lens=roomCam.transform;
  float ratio=Min(1,roomCam.aspect/1.7f);
  V anchorPoint=roomCam.ViewportToWorldPoint(P(.161f,.238f-.009f*bump,.144f));
  handCart.position=anchorPoint;
  handCart.rotation=Q.LookRotation(anchorPoint-lens.position,lens.up)*Q.Euler(-30,5,1+Sin(walkBob)*1.5f+bump*2);
  handCart.localScale=V.one*(.0162f*ratio);
  bool empties=trial&&d.bag.Count==0;string tones=d.empty64??"";   // on the way to the contraption it holds the empty ones
  for(int j=0;j<6;j++){
   var ball=frontRow[j];
   bool visible=j<(empties?Loose:d.bag.Count);
   if(visible)foreach(var b in catches)if(b.shell.gameObject.activeSelf&&b.slot==j){visible=false;break;}
   if(ball.gameObject.activeSelf!=visible)ball.gameObject.SetActive(visible);
   if(!visible)continue;
   var ink=empties?Tint64(tones,j):carryPaint[d.bag[j]];if(cartColor[j].sharedMaterial!=ink)cartColor[j].sharedMaterial=ink;
   landed[j]=Max(0,landed[j]-dt);
   float hop=Sin(PI*landed[j]/.18f),turn=Sin(PI*shiftAge/.27f);
   ball.localPosition=CartSlot(j)+V.up*(.15f*hop+(j==0?.34f:.052f)*turn);
   ball.localRotation=Q.Euler(24+11*Sin(j*3)+hop*19,15*j,-14+28*Sin(j*4)+10*turn);
  }
 }
 readonly Material[] carryPaint=new Material[6];Material goldCart64;
 Material Tint64(string tones,int j){int t=j<tones.Length?tones[j]-'0':j;if(t!=6)return carryPaint[Clamp(t,0,5)];if(!goldCart64){goldCart64=new Material(carryPaint[0]);goldCart64.SetColor("_Tint",C(GoldInk63));}return goldCart64;}
 IEnumerator ShoppingFilm(){
  const int frames=360;
  mix=new float[1470*frames];var wait=new WaitForEndOfFrame();
  yield return null;
  RoofVisit(false);d=Fresh();BuildPile();HideCatch();eye=P(-4.23f,1.6f,1.38f);Face(spill[0]+V.up*Radius);titleClock=0;toastTime=0;
  float dt=1/30f;
  using(var writer=new BinaryWriter(File.Create(Path.Combine(Folder,"shopping44.rgb")))){
   for(int i=0;i<frames;i++){
    stamp=i*dt;toastTime-=dt;payTime=Max(0,payTime-dt);Feedback(dt);
    if(i<180){
     if(i<124){
      float s1=Smooth((i-35)/17f),s2=Smooth((i-71)/17f);
      Face(V.Lerp(V.Lerp(spill[0],spill[2],s1),spill[1],s2)+V.up*Radius);
     }
     if(i==20||i==56||i==92){
      LookFor();Check(target==6,"reach in demo "+i);Use();BuildPile();LookFor();
     }
     if(i==124){Check(CycleBasket(1),"cycle carried");}
     if(i==146){eye=P(.18f,1.64f,-1.41f);Face(desk);}
     WalkCamera();Carry(dt);AnimatePick(dt);Carry(0);
    }else{
     int j=i-180;
     if(j==0){Check(target==1,"desk in demo");Use();}
     if(j>=8&&j<24)Turn(.021f);
     if(j>=30&&j<=73&&state==Step.Peel)Pull(Max(0,Smooth((j-29)/44f)-inputPath));
     if(j==78)Grab(252);
     if(j>=78&&j<=117)DragY(255+Stroke*(j-78-Clamp(j-90,0,4)-Clamp(j-105,0,4))/30f);
     if(j>=148&&j<160){holding=true;shellPos=Vector2.Lerp(rest,destination,Smooth((j-147)/12f));}
     if(j==160)Launch();
     DeskTick(dt,false);
    }
    if(i%6==0)yield return wait;
    Capture();writer.Write(capture.GetRawTextureData());
   }
  }
  Check(d.done==1&&d.stored==1&&d.bag.Count==2,"pickup to return");
  using(var writer=new BinaryWriter(File.Create(Path.Combine(Folder,"shopping44.f32"))))foreach(float v in mix)writer.Write(Clamp(v,-1,1));
  Debug.Log("FILM COMPLETE");Application.Quit();
 }
}
