using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {

 Font headline,scriptFont,bodyFace,customFace;
 float slant;
 void LoadLetters(){
  headline=Resources.Load<Font>("ZenMaruGothic-Black");scriptFont=Resources.Load<Font>("KleeOne-SemiBold");
  bodyFace=Resources.Load<Font>("ZenMaruGothic-Bold");
 }
 Font FaceFor(int size)=>customFace?customFace:size>=23?headline:bodyFace;
 void InkLabel(string s,float x,float y,float w,float h,int size,string color,float angle=0,bool script=false){
  slant=angle;customFace=script?scriptFont:headline;
  Txt(s,x,y,w,h,size,color);
  slant=0;customFace=null;
 }
 Texture2D ticketRed,ticketBlue,ticketGold,seal;
 Texture2D InkPatch(string hex,int seed,bool round=false){
  int w=round?180:520,h=round?180:140;
  var tex=new Texture2D(w,h,TextureFormat.RGBA32,true);
  var data=new Color32[w*h];Color baseTint=C(hex);
  var rng=new System.Random(seed);
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){
   float dx=x*.5f-w*.25f,dy=y*.5f-h*.25f;
   float r=Sqrt(dx*dx+dy*dy);
   float edge=round?43-r:Min(Min(x,w-x-1),Min(y,h-y-1));
   float grit=(float)rng.NextDouble();
   float cut=1.6f*Sin(.27f*x+.41f*y)+1.1f*Cos(.6f*x-.3f*y)+1.7f*Sin(.08f*x+.1f*y)+3.2f*grit;
   float alpha=Clamp01(edge+cut*(round?.2f:1)- (round?.5f:4f));
   if(round&&r<38&&r>33)alpha=0;
   if(!round&&y>7&&y<11||!round&&y>128&&y<132)alpha*=.45f;
   Color c=baseTint;c.a=alpha*(grit<.036f?.08f:.83f+.17f*grit);
   data[x+y*w]=c;
  }
  tex.SetPixels32(data);tex.Apply(true,true);return tex;
 }
 void PatchAt(Texture tex,Rect rect,float angle=0,float opacity=1){
  if(filmingUI){FilmPanel(rect,"FFFFFF",opacity,0,tex,angle);return;}
  var m=GUI.matrix;Color old=GUI.color;GUI.color=new Color(1,1,1,opacity);
  if(angle!=0)GUIUtility.RotateAroundPivot(angle,rect.center);
  GUI.DrawTexture(rect,tex);GUI.matrix=m;GUI.color=old;
 }
 void PrintSeal(Vector2 p,float size,string msg,float angle){
  PatchAt(seal,new Rect(p.x-size/2,p.y-size/2,size,size),angle);
  InkLabel(msg,p.x-size*.5f,p.y-size*.56f,size,size,RoundToInt(size*.43f),Paper,angle);
 }
}
