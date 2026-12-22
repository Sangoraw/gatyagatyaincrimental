using UnityEngine;
using System.Collections;
using System.IO;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// Stills only: the great machine on the roof, and its relay on the floors below.
public partial class PeelStudio {
 Material Relay63(RenderTexture picture,float lines){var m=new Material(Resources.Load<Shader>("Relay")){mainTexture=picture};m.SetFloat("_Lines",lines);return m;}
 // a street television: a wooden box on legs with doors
 Transform Set63(Transform home,V at,float yaw,float w,Material picture,bool legs){
  var p=Group(home,"Relay set",at);p.localEulerAngles=P(0,yaw,0);float h=w*.72f;
  Material wood=Paint("7A4A2A",.45f,12),dark=Paint("2A1A12",.3f),cream=Paint("FFE1A0",.45f,12);
  float y=legs?1.02f+h*.5f:h*.5f;
  Round(p,wood,0,y,0,w*1.28f,h*1.26f,w*.5f,.06f);Round(p,dark,-w*.10f,y,-w*.235f,w*1.02f,h*1.06f,.05f,.05f);
  var glass=Form(p,quad,picture,P(-w*.10f,y,-w*.27f),P(w*.94f,h*.95f,1));glass.name="Screen";
  Round(p,cream,w*.53f,y,-w*.25f,w*.17f,h*.98f,.03f,.02f);for(int i=0;i<2;i++)Cyl(p,brass,w*.53f,y+h*(.3f-.2f*i),-w*.275f,w*.055f,.05f,true);for(int i=0;i<6;i++)Box(p,dark,w*.53f,y-h*(.12f+.05f*i),-w*.268f,w*.12f,h*.016f,.01f);
  if(legs){for(int s=-1;s<=1;s+=2)for(int k=-1;k<=1;k+=2)Cyl(p,wood,s*w*.52f,.5f,k*w*.16f,.045f,1.0f);
   Round(p,Paint("A62A19",.65f,12),0,y+h*.86f,-.05f,w*1.2f,h*.3f,.16f,.05f);Word(p,"屋上 大当り中継",P(0,y+h*.86f,-.145f),w*.105f,"FFF0B8");
   for(int i=0;i<11;i++)Ball(p,i%2==0?brass:Paint("FFE7A0",0,3),(i-5)*w*.115f,y+h*1.05f,-.14f,.026f);Shadow(p,0,.015f,0,w*1.8f,w*1.1f);}
  return p;
 }
 // shells go up to the roof through a glass pipe
 void Pipe63(Transform home,V at,float high){
  var p=Group(home,"Shell pipe",at);Material glass=Paint("BFE6EA",.9f,1,.24f),red=Paint("A62A19",.65f,12);
  Cyl(p,glass,0,high*.5f+1.1f,0,.21f,high-1.1f);for(int i=0;i<5;i++)Cyl(p,brass,0,1.12f+i*(high-1.1f)/4.2f,0,.235f,.07f);
  Round(p,red,0,.55f,0,.86f,1.1f,.8f,.1f);Round(p,Paint("0D1716",.2f),0,.72f,-.4f,.52f,.34f,.04f,.05f);Word(p,"殻を屋上へ",P(0,.3f,-.415f),.1f,"FFF0B8");
  for(int i=0;i<5;i++)Shell63(p,i+1,P(0,1.35f+i*.47f,0),.155f,i);
 }
 IEnumerator Mock64(){
  yield return null;var end=new WaitForEndOfFrame();yield return end;string dir=Path.Combine(Folder,"Mock");Directory.CreateDirectory(dir);
  void Take(Camera c,RenderTexture rt,string name){c.targetTexture=rt;c.Render();c.targetTexture=null;if(name=="")return;var shot=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);RenderTexture.active=rt;shot.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0,false);RenderTexture.active=null;File.WriteAllBytes(Path.Combine(dir,name+".jpg"),shot.EncodeToJPG(93));}
  var full=new RenderTexture(sw,sh,24){antiAliasing=2};
  void Look(string name,V from,V to){eye=from;Face(to);titleClock=news=toastTime=0;hint="";target=0;halo.gameObject.SetActive(false);WalkCamera();ReflectFloor();Take(roomCam,full,name);}
  RenderTexture Picture()=>new RenderTexture(640,480,24){antiAliasing=2};
  V place=P(9.6f,0,25.5f);
  void Roof(int bottom){trial=false;StageTower(300,7);trial=true;d.bottom=bottom;UpdateGates();SyncDeck();RoofVisit(true);Era();RoofTick(.01f);}
  Roof(7);var great=Board63(roofRoot,place,3);foreach(var t in great.GetComponentsInChildren<Transform>(true))t.gameObject.layer=11;
  yield return end;Look("a-roof-start",P(0,7.64f,-5.6f),P(2.9f,11.8f,20));
  Roof(6);yield return end;Look("a-roof-later",P(.6f,7.64f,1.5f),P(5.2f,12.2f,24));Look("a-roof-near",P(6.2f,7.64f,14.2f),P(9.5f,12.6f,25));
  // three shots a relay would cut between
  var wide=Picture();var ball=Picture();var close=Picture();float fov=0;
  void Shoot(RenderTexture rt,string name,V from,V to,float f){eye=from;Face(to);WalkCamera();fov=roomCam.fieldOfView;roomCam.fieldOfView=f;roomCam.aspect=4f/3;ReflectFloor();Take(roomCam,rt,name);roomCam.fieldOfView=fov;roomCam.aspect=(float)sw/sh;}
  Shell63(great,0,P(-.55f,7.35f,-.62f),.3f,4);foreach(var t in great.GetComponentsInChildren<Transform>(true))t.gameObject.layer=11;
  V g=place+V.up*6;Shoot(wide,"b-wide",g+P(-2.5f,5.2f,-12.5f),g+P(0,6.6f,0),58);Shoot(ball,"b-ball",g+P(-2.3f,6.6f,-5.2f),g+P(-.1f,6.5f,-.3f),46);Shoot(close,"b-close",g+P(-1.0f,7.9f,-2.5f),g+P(-.3f,6.9f,-.4f),44);
  // the same relay standing in the shop, by day and on the festival night
  Material on=Relay63(wide,150),near=Relay63(ball,150),tight=Relay63(close,150);
  foreach(var set in new[]{new[]{7,6},new[]{4,3}}){
   trial=false;StageTower(set[0]==7?300:4300,set[0]);trial=true;d.bottom=set[1];d.rooftop=false;roofRoot.gameObject.SetActive(false);UpdateGates();BuildPile();SyncDeck();RoofVisit(false);Era();
   world.Find("八花 スマートボール").gameObject.SetActive(false);big59.gameObject.SetActive(false);yield return end;
   if(set[0]==7){
    var tv=Set63(world,bingoPos+P(-.9f,0,.55f),0,2.1f,near,true);Pipe63(world,bingoPos+P(1.15f,0,.35f),4.3f);yield return end;
    Look("c-8F",P(-2.9f,1.64f,-3.9f),P(-2.45f,1.75f,.5f));Look("c-8F-near",P(-3.45f,1.72f,-1.75f),P(-3.55f,1.78f,.3f));tv.gameObject.SetActive(false);
   }else{
    Material[] cut={near,on,tight,tight,near,on};
    for(int i=0;i<6;i++)Set63(world,P(-4.75f+(i%3)*1.36f,.35f+(i/3)*.96f,.75f),0,1.0f,cut[i],false);Box(world,Paint("5A3A24",.35f,12),-3.39f,.17f,.75f,4.3f,.34f,.75f);yield return end;
    Look("d-5F",P(-3.1f,1.64f,-3.2f),P(-3.3f,1.35f,.6f));
   }
  }
  Debug.Log("MOCK COMPLETE");Application.Quit(0);
 }
}
