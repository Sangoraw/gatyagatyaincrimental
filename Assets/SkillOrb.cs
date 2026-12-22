using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {

 readonly Texture2D[,] skillArt=new Texture2D[10,3];
 static float Distance2D(float x,float y)=>Sqrt(x*x+y*y);
 static bool Symbol(int id,float x,float y){
  float u=Abs(x);
  bool Line(float a,float b,float c,float e,float w=1.55f){
   float dx=c-a,dy=e-b,t=Clamp01(((x-a)*dx+(y-b)*dy)/(dx*dx+dy*dy));
   return Distance2D(x-a-t*dx,y-b-t*dy)<w;
  }
  bool Ring(float a,float b,float r,float w=1.55f)=>Abs(Distance2D(x-a,y-b)-r)<w;
  switch(id){
   case 1: // basket
    return Line(-13,-4,13,-4)||Line(-11,-4,-8,9)||Line(11,-4,8,9)||Line(-8,9,8,9)
     ||Line(-9,-4,-4,-11)||Line(9,-4,4,-11)||u>1.7f&&u<4.5f&&y>-.5f&&y<5.5f;
   case 0:return y<0&&y>=-14&&x>-5-y*.65f&&x<10+y*.4f||y>=0&&y<14&&x<5-y*.65f&&x>-10+y*.4f;
   case 2:return y>=0&&Ring(0,0,8,3)||y<0&&y>=-11&&u>=5&&u<=11&&Abs(y+6)>1;
   case 3:return Ring(-6,0,7)&&x<0||Ring(6,0,7)&&x>0||Line(-6,0,6,0);
   case 4:return Ring(0,0,10)&&!(x<0&&y<1)||Line(-9,-10,-9,-3)||Line(-9,-3,-2,-3);
   case 5:return u<12&&y>=-8&&y<10&&!(y>-3&&y<3&&Abs(u-5)<2)
     ||Line(0,-12,0,-8)||Distance2D(x,y+12)<2.3f||u<15&&Abs(y)<4&&u>13;
   case 6:return Ring(0,0,9)||u<1.5f&&Abs(y)<14&&Abs(y)>5||Abs(y)<1.5f&&u<14&&u>5||Distance2D(x,y)<2;
   case 7:return Ring(0,4,7)||Line(-10,-11,-5,-2)||Line(10,-11,5,-2)||Line(-3,-11,0,-5)||Line(3,-11,0,-5)||Distance2D(x,y-4)<2.6f;
   case 8:return Ring(0,0,11)||Line(0,-5,0,5)||Line(-5,0,5,0);
   default:return Ring(-3,-3,8)||Line(3,3,11,11,2.3f)||Abs(x+3)+Abs(y+3)<3.8f;
  }
 }
 Texture2D SkillArt(int id,int state,bool mint){
  if(skillArt[id,state])return skillArt[id,state];
  const int n=160;
  var tex=new Texture2D(n,n,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
  var pix=new Color32[n*n];
  Color edge=C(state==0?"766A87":mint?Mint:"FFACCA");
  Color baseCol=C(state==0?"51465F":state==1?(mint?"27545F":"673951"):(mint?"19CEB1":"F26D9D"));
  Color ink=C(state==0?"B2A7C0":state==1?(mint?Mint:"FFC5DD"):"FFFFFF");
  for(int j=0;j<n;j++)for(int k=0;k<n;k++){
   float x=(k+.5f)*64/n-32,y=32-(j+.5f)*64/n;
   float r=Distance2D(x,y);
   if(r>32)continue;
   float depth=Sqrt(Max(0,1-r*r/1024));
   Color c=Color.Lerp(baseCol*.49f,baseCol,.8f*depth+.2f-y*.012f);
   c=Color.Lerp(c,edge,.24f*Pow(1-depth,2)+.23f*Clamp01((-y-7)/20));
   if(r>29.7f)c=edge;
   else if(Symbol(id,x,y-1))c=ink;
   else{
    float shine=Distance2D((x+12)*.6f,(y+18)-.5f*(x+12));
    c=Color.Lerp(c,Color.white,(state==0?.22f:.67f)*Clamp01(4-shine));
    if(Distance2D(x+2,y+21)<1.65f)c=Color.Lerp(c,Color.white,.58f);
   }
   c.a=Clamp01((32-r)*2.5f);pix[k+j*n]=c;
  }
  tex.SetPixels32(pix);tex.Apply(true,true);return skillArt[id,state]=tex;
 }
 void SkillLink(Vector2 a,Vector2 b,string color){
  var m=(a+b)*.5f;var v=b-a;
  float angle=Atan2(v.y,v.x)*Rad2Deg;
  Rect rect=new Rect(m.x-v.magnitude/2,m.y-5,v.magnitude,10);
  if(filmingUI){FilmPanel(rect,color,1,0,null,angle);return;}
  var old=GUI.matrix;GUIUtility.RotateAroundPivot(angle,m);Panel(rect,color,1,0);GUI.matrix=old;
 }
 static bool OnOrb(Vector2 cursor,Vector2 center,float radius)=>(cursor-center).sqrMagnitude<=radius*radius;
}
