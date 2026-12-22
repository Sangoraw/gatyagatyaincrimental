using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 void MoreToys(){
  var gold=brass;var bright=Paint("FFDA87",.86f,10);var brown=Paint("582A37");var cream=Paint("FFF2C9");var cherry=Paint("FF4055",.65f);
  for(int i=4;i<11;i++)toys[i]=Group(catRoll,names[i]);
  Transform t=toys[4];Cyl(t,gold,0,0,0,.435f,.119f,true);
  for(int j=0;j<60;j++){
   var cut=Group(t,"Milled edge");cut.localRotation=Q.Euler(0,0,j*6);
   Box(cut,bright,0,.435f,0,.011f,.009f,.096f);
  }
  foreach(int a in new[]{1,-1}){
   Hoop(t,bright,P(0,0,a*.059f),.401f,.017f);
   var enamel=Cyl(t,peach,0,0,a*.061f,.375f,.019f,true);enamel.name="Enamel";
   Hoop(t,bright,P(0,0,a*.079f),.291f,.009f);
   for(int i=0;i<10;i++){
    float x=PI*i/5,y=PI*(i+1)/5,r=i%2==0?.259f:.124f,s=i%2==1?.259f:.124f;
    var tip=P(Sin(x)*r,Cos(x)*r,.084f*a);
    var other=P(Sin(y)*s,Cos(y)*s,.084f*a);
    Form(t,Grid(1,1,(u,v)=>V.Lerp(P(0,0,.147f*a),V.Lerp(tip,other,u),v),a<0),i%2==0?bright:gold,V.zero,V.one);
    float rad=.332f;
    Ball(t,gold,rad*Sin(x),rad*Cos(x),.073f*a,.016f,.016f,.008f);
   }
  }
  t=toys[5];Cyl(t,Paint("13C5C1",.8f),0,-.084f,0,.254f,.59f);
  Rim(t,cream,.25f,.211f,.021f);Rim(t,cream,.25f,-.369f,.016f);
  for(int i=0;i<6;i++)Ball(t,cream,.13f*Cos(i*PI/3),.25f,.13f*Sin(i*PI/3),.139f);
  Ball(t,cherry,.047f,.422f,-.042f,.115f);Cyl(t,cherry,-.143f,.38f,.05f,.025f,.41f).localEulerAngles=P(0,0,17);
  t=toys[6];Round(t,Paint("BB591D"),0,-.05f,0,.76f,.715f,.204f,.134f);Round(t,cream,0,-.05f,-.04f,.666f,.64f,.16f,.122f);
  for(int i=-1;i<=1;i+=2){Ball(t,Paint("BB591D"),i*.164f,.249f,0,.258f,.213f,.1f);Ball(t,cream,i*.152f,.24f,-.023f,.222f,.178f,.102f);}
  Box(t,gold,.042f,.09f,-.137f,.208f,.171f,.061f).localEulerAngles=P(0,0,25);
  t=toys[7];Round(t,cherry,0,0,0,.58f,.85f,.454f,.078f);
  Round(t,brown,0,.11f,-.24f,.492f,.357f,.041f,.04f);
  Box(t,cream,0,-.123f,-.27f,.536f,.072f,.237f);
  for(int i=-1;i<=1;i+=2)Ball(t,Paint(Teal),i*.1f,.136f,-.265f,.027f,.066f,.012f);
  Ball(t,cherry,-.113f,-.044f,-.347f,.051f);Cyl(t,gold,.121f,-.08f,-.319f,.033f,.044f);
  t=toys[8];Ball(t,cherry,0,.074f,0,.312f,.352f,.312f);
  for(int j=0;j<8;j++)Ball(t,cherry,.316f*Cos(j*PI/4),-.182f,.316f*Sin(j*PI/4),.16f,.092f,.143f);
  Ball(t,gold,0,.018f,-.308f,.09f,.082f,.065f);
  t=toys[9];Cyl(t,Paint("677FEC"),0,-.2f,0,.484f,.066f);
  Cyl(t,gold,0,.035f,0,.284f,.415f);Cyl(t,brown,0,.259f,0,.285f,.041f);
  Rim(t,bright,.489f,-.2f,.018f);Ball(t,cream,0,.33f,0,.124f);
  t=toys[10];Ball(t,cream,0,-.078f,0,.341f,.418f,.315f);Cyl(t,gold,0,.296f,0,.194f,.12f);
  for(int i=0;i<5;i++){float a=i*PI*.4f;Ball(t,gold,.136f*Cos(a),.354f,.136f*Sin(a),.068f,.15f,.068f);}
  Ball(t,cherry,0,.29f,-.198f,.045f);
  foreach(int id in new[]{5,6,8,9,10})for(int i=-1;i<=1;i+=2){
   float z=id==6?-.129f:id==5?-.243f:id==9?-.274f:-.295f;
   Ball(toys[id],brown,.107f*i,id==6?-.127f:.083f,z,.025f,.043f,.024f);
  }
 }
 AudioSource music;
 AudioClip theme,sparkle;
 void Music(){SummerSounds();
  int hz=44100;float beat=.5f;int n=(int)(hz*beat*128);float[] b=new float[n];
  int[] root={53,55,52,57,50,55,48,48},mel={76,79,81,84,83,79,74,71,72,76,79,83,81,76,72,69,74,77,81,84,83,86,79,77,76,79,84,88,86,84,79,76};
  System.Random rng=new System.Random(92);
  float[] notes={659.3f,830.6f,988,1318.5f};float[] arp=new float[hz/2];
  for(int i=0;i<arp.Length;i++){
   for(int j=0;j<4;j++){
    float sec=(float)i/hz-.104f-j*.062f;if(sec<0)continue;
    float f=2*PI*notes[j];
    arp[i]+=.29f*Sin(f*sec)*Exp(-21*sec)*Min(1,700*sec)*Min(1,(arp.Length-i)/660f);
   }
  }
  sparkle=AudioClip.Create("Discovery",arp.Length,1,hz,false);sparkle.SetData(arp,0);
  for(int i=0;i<n;i++){
   float q=i/(beat*hz);int j=FloorToInt(q);float t=(q-j)*beat;
   int phrase=j/32;j%=32;int note=mel[phrase==2?(j/4)*4+(3-j%4):j];
   if(phrase==1)note-=12;
   float f=2*PI*440*Pow(2,(note-69)/12f),bass=2*PI*440*Pow(2,(root[j/4]-81)/12f);
   float hat=(float)rng.NextDouble()-.5f;
   float v=.28f*Sin(bass*t)*Exp(-6*t)+(phrase==3&&j<28?0:phrase==1?.62f:1)*(.3f*Sin(f*t)+.08f*Sin(2*f*t))*Exp(-10*t);
   if(j%2==0)v+=.37f*Sin(2*PI*(112-130*t)*t)*Exp(-19*t);else v+=.38f*hat*Exp(-32*t);
   if(t>.25f){
    float u=t-.25f;
    v+=.17f*hat*Exp(-62*u);
    if(phrase>0)v+=.12f*(Sin(bass*4*u)+Sin(bass*6*u)+Sin(bass*4*(j<4||j>=24?1.25f:1.19f)*u))*Exp(-14*u)*Min(1,400*u);
   }
   b[i]=v*Min(1,t*370)*Min(1,(beat-t)*160);
  }
  theme=AudioClip.Create("Candy shift",n,1,hz,false);theme.SetData(b,0);
  music=gameObject.AddComponent<AudioSource>();music.loop=true;music.clip=theme;music.volume=d.music?d.volume:0;
  if(!proof)music.Play();
 }
}
