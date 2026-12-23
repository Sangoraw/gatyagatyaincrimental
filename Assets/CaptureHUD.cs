using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 // Draw the same labels and panels into the off-screen QA camera in batch mode.
 Camera overlay;
 List<Transform> plates=new List<Transform>();
 List<TextMesh> words=new List<TextMesh>();
 int plateNum,wordNum,order;
 bool filmingUI;
 void FilmPanel(Rect r,string color,float a,int radius,Texture texture=null,float angle=0){
  if(plateNum==plates.Count){
   var t=Form(overlay.transform,quad,new Material(Resources.Load<Shader>("Plate")),V.zero,V.one);
   plates.Add(t);
  }
  var panel=plates[plateNum++];panel.gameObject.SetActive(true);
  panel.localPosition=P(r.center.x-W*.5f,H*.5f-r.center.y,20-order++*.05f);
  panel.localScale=P(r.width,r.height,1);
  var mat=panel.GetComponent<MeshRenderer>().sharedMaterial;
  panel.localRotation=Q.Euler(0,0,-angle);
  mat.mainTexture=texture?texture:Texture2D.whiteTexture;
  var c=C(color);c.a=a;mat.SetColor("_Tint",c);mat.SetVector("_Rect",new Vector4(r.width,r.height,Min(radius,Min(r.width,r.height)/2),0));
 }
 void FilmText(string msg,Rect r,int size,string color,TextAnchor align){
  if(wordNum==words.Count){
   var t=Group(overlay.transform,"Text").gameObject.AddComponent<TextMesh>();t.font=font;
   t.GetComponent<MeshRenderer>().sharedMaterial=font.material;words.Add(t);
  }
  var m=words[wordNum++];m.gameObject.SetActive(true);
  m.transform.localPosition=P((align==TextAnchor.MiddleLeft?r.x+3:r.center.x)-W*.5f,H*.5f-r.center.y,20-order++*.05f);
  m.font=FaceFor(size);m.GetComponent<MeshRenderer>().sharedMaterial=m.font.material;
  m.transform.localRotation=Q.Euler(0,0,-slant);m.transform.localScale=V.one*swell63;m.characterSize=10;m.fontSize=size;m.fontStyle=FontStyle.Normal;m.anchor=align;m.text=msg;m.color=C(color);
 }
 void FrameHUD(){
  if(!overlay){
   var t=Group(transform,"Overlay");t.gameObject.layer=10;
   overlay=t.gameObject.AddComponent<Camera>();overlay.orthographic=true;overlay.clearFlags=CameraClearFlags.Depth;overlay.enabled=false;overlay.cullingMask=1<<10;
  }
  float shrink=trial?Min(1,Min(sw/1280f,sh/720f)):1;W=sw/shrink/Ui63;H=sh/shrink/Ui63;overlay.orthographicSize=H*.5f;overlay.aspect=W/H;
  plateNum=wordNum=order=0;filmingUI=true;DrawUI();filmingUI=false;
  for(int i=plateNum;i<plates.Count;i++)plates[i].gameObject.SetActive(false);
  for(int i=wordNum;i<words.Count;i++)words[i].gameObject.SetActive(false);
  overlay.targetTexture=playerView;overlay.Render();overlay.targetTexture=null;
 } 
}
