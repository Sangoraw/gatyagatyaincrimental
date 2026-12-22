using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {

 struct AirBall{
  public Transform shell;
  public MeshRenderer color;
  public V start;public Q original;
  public float t,bend;
  public int key,slot;
 }
 readonly AirBall[] catches=new AirBall[42];
 readonly AudioClip[] chimes=new AudioClip[8];
 AudioClip fanfare;
 int cursorBall,grabCount,burstValue;
 float grabAge=2,repeatTime,bonusAge=3;
 bool gathering;
 string banner="";
 void InitCatch(){
  var source=Group(world,"Carry");
  Form(source,Dome(-1,36),peach,V.zero,V.one);
  Form(source,Dome(1,36),milk,V.zero,V.one);
  Rim(source,Paint("C6B8A5",.8f),1,0,.017f);
  for(int i=0;i<catches.Length;i++){
   var t=i==0?source:Instantiate(source,world,false);
   catches[i].shell=t;catches[i].color=t.GetChild(0).GetComponent<MeshRenderer>();t.gameObject.SetActive(false);
  }
  for(int j=0;j<6;j++)carryPaint[j]=Paint(colors[j],.89f);
  MakeBasket();
  float[] chord=new float[33075];
  for(int j=0;j<5;j++){
   float hz=new float[]{523,659,784,1047,1319}[j];
   for(int i=0;i<chord.Length-3150*j;i++){
    float t=i/44100f;
    chord[i+3150*j]+=.28f*Min(1,900*t)*Exp(-8*t)*(Sin(2*PI*t*hz)+.28f*Sin(4*PI*t*hz));
   }
  }
  fanfare=AudioClip.Create("Lights on",chord.Length,1,44100,false);fanfare.SetData(chord,0);
  int[] tune={0,4,7,12,14,16,19,24};
  for(int j=0;j<8;j++){
   float f=330*Pow(2,tune[j]/12f);
   float[] s=new float[11466];
   for(int k=0;k<s.Length;k++){
    float t=k/44100f,w=2*PI*f*t;
    s[k]=Min(1,t*600)*Exp(-t*17)*(.48f*Sin(w)+.19f*Sin(2*w)+.085f*Sin(w*3.03f));
   }
   chimes[j]=AudioClip.Create("Ticket "+j,s.Length,1,44100,false);chimes[j].SetData(s,0);
  }
 }
 void IntoBag(V start,int color,int index,Q original){
  int i=cursorBall++%catches.Length;
  ref AirBall ball=ref catches[i];
  ball.shell.gameObject.SetActive(true);
  ball.color.sharedMaterial=Paint(colors[color],.89f);
  ball.shell.localRotation=ball.original=original;ball.start=start;ball.shell.position=start;ball.shell.localScale=V.one*Radius;
  ball.t=-index*.022f;ball.bend=Sin(i*2.4f);
  ball.slot=d.bag.Count;
  ball.key=(d.bag.Count+index)%8;
 }
 void HideCatch(){ClearFall();foreach(var b in catches)b.shell.gameObject.SetActive(false);grabAge=2;gathering=false;}
 void AnimatePick(float dt){
  FallTick50(dt);grabAge+=dt;repeatTime-=dt;

  for(int i=0;i<catches.Length;i++){
   ref AirBall b=ref catches[i];
   if(!b.shell.gameObject.activeSelf)continue;
   b.t+=dt;
   if(b.t<0)continue;
   float t=Clamp01(b.t/.41f);
   float s=t*t*(2-t);
   bool intoCart=handCart.gameObject.activeSelf;
   var end=intoCart?handCart.TransformPoint(CartSlot(b.slot%6)):roomCam.ViewportToWorldPoint(P(.094f,.083f,.48f));
   var arc=roomCam.transform.right*(-.24f+b.bend*.14f)-roomCam.transform.up*.065f;
   b.shell.position=V.Lerp(b.start,end,s)+arc*Sin(PI*t);
   b.shell.localScale=V.one*Lerp(Radius,intoCart?handCart.localScale.x*.494f:.016f,s);
   b.shell.localRotation=Q.Euler(22*t,95*t,-67*t)*b.original;
   if(t>=1){
    b.shell.gameObject.SetActive(false);
    if(b.slot<6)landed[b.slot]=.18f;carrySpring=.23f;
    Play(chimes[b.key],.23f);
   }
  }
 }
 void CollectBeat(int n,V p){
  grabAge=0;repeatTime=.215f;grabCount=n;

  pending58=true;
  Play(chimes[Min(7,Max(0,d.bag.Count-1))],.3f);
  if(d.bag.Count==BagMax)Play(bell,.26f);
 }
 void Feedback(float dt){
  if(basketGlow>0)basketGlow-=dt;
  float before=bonusAge;bonusAge+=dt;
  if(!AtDesk||burstValue<=0||prize<0)return;
  for(int i=0;i<Min(burstValue,5);i++){
   float hit=.39f+.047f*i;
   if(before<hit&&bonusAge>=hit)Play(chimes[3+i],.21f);
  }
 }
 void Celebrate(string message,int value=0){
  banner=message;burstValue=value;bonusAge=0;
 }
 void PopText(string msg,float x,float y,int fs,string col,float tilt=0){
  InkLabel(msg,x-199,y-29,400,64,fs,"401E2B",tilt);
  InkLabel(msg,x-201,y-33,400,64,fs,col,tilt);
 }
 void DrawRush(){
  float mx=22,my=ShownLeft<=100?126:17;
  if(!trial){
  PatchAt(ShownFever?ticketRed:ticketBlue,new Rect(mx,my,223,66),-2);
  InkLabel(ShownFever?"フィーバー  残り"+(13-ShownTempo)+"回":"開封スタンプ    "+ShownTempo+" / 10",mx,my+3,223,33,16,Paper,-2);
  int count=ShownFever?3:10;
  for(int i=0;i<count;i++){
   float w=184f/count;
   Pad(mx+19+w*i,my+40-i*.45f,w-4,10,i<(ShownFever?13-ShownTempo:ShownTempo)?BoardLemon:"817FA4",1,4);
  }
  if(ShownFever){
   PatchAt(ticketGold,new Rect(mx,my+61,260,37),-1);
   InkLabel("収集・開封 ＋2個    コイン２倍",mx,my+60,260,37,15,BoardInk,-1);
  }
  }
  if(!AtDesk&&grabAge<.72f){
   float u=grabAge/.72f;
   PopText("＋"+grabCount,W*.59f,H*(.44f-.1f*u),RoundToInt(37+13*Sin(PI*Min(1,u*3))),Sun,-7);
  }
  if(bonusAge>=0&&bonusAge<1.13f&&banner!=""){
   float u=bonusAge/1.13f;
   float pos=AtDesk?(found!=""?.785f:.125f):.27f;
   if(!AtDesk||found==""||burstValue>0)PopText(banner,W*.5f,H*(pos-u*.047f),u<.15f?24+(int)(u*50):31,Sun,-4);
   if(burstValue>0)for(int i=0;i<Min(14,burstValue);i++){
    float t=Clamp01((bonusAge-.018f*i)/.48f);
    if(t<=0||t>=1)continue;
    float a=i*2.4f;float s=Sin(t*PI);
    float x=Lerp(W*.5f,W-299,t*t)+s*Cos(a)*(.12f*W);
    float y=Lerp(H*.5f,43,t*t)-s*(85+72*Sin(a));
    float r=12+6*s,w=r*(.26f+.74f*Abs(Cos(10*t+a)));
    Pad(x-w-2,y-r-2,w*2+4,r*2+4,"B35712",1,22);
    Pad(x-w,y-r,w*2,r*2,"FFCB33",1,21);
    if(w>8)Txt("★",x-15,y-16,30,30,16,Paper);
   }
  }
 }
}
