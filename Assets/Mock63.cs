using UnityEngine;
using System.Collections;
using System.IO;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// Still models of three machines, for choosing one. Nothing here plays; it only runs with -mock63.
public partial class PeelStudio {
 Transform Shell63(Transform p,int colour,V at,float r,float roll){
  var t=Group(p,"Shell ball",at);t.localScale=V.one*r;t.localEulerAngles=P(roll*31,roll*77,roll*53);
  Form(t,ballTop63??=Dome(1,20),Paint("F0EBDC",.8f),V.zero,V.one);Form(t,ballLow63??=Dome(-1,20),Paint(colors[colour%6],.89f),V.zero,V.one);return t;
 }
 Mesh ballTop63,ballLow63;
 void Hole63(Transform p,V at,float r,string ring,string text,float word){
  Cyl(p,brass,at.x,at.y,at.z,r*1.22f,.06f,true);Cyl(p,Paint(ring,.6f),at.x,at.y,at.z-.03f,r*1.12f,.05f,true);Cyl(p,Paint("0D1716",.1f),at.x,at.y,at.z-.05f,r*.86f,.05f,true);
  if(text!="")Word(p,text,at+P(0,0,-.09f),word,"FFF0B8");
 }
 // 1: one board through all eight floors, on the far side of the well
 Transform Great63()=>Board63(tower,P(0,0,17.6f),8);
 Transform Board63(Transform home,V place,int floors){
  var p=Group(home,"Great board",place);
  Material red=Paint("A62A19",.65f,12),cream=Paint("FFE1A0",.45f,12),felt=Paint("14524A",.2f,12),bulb=Paint("FFE7A0",0,3);
  const float half=5.7f;float high=floors*4+1.5f;
  Box(p,felt,0,high/2,0,2*half,high,.2f);
  for(int s=-1;s<=1;s+=2){Box(p,red,(half+.35f)*s,high/2,-.1f,.8f,high,.7f);Box(p,cream,(half-.02f)*s,high/2,-.25f,.2f,high,.4f);Box(p,brass,(half+.35f)*s,high/2,-.47f,.12f,high,.05f);
   for(int i=0;i<(int)(high/.76f);i++)Ball(p,i%3==0?brass:bulb,(half+.62f)*s,.5f+i*.72f,-.46f,.075f);}
  var rng=new System.Random(9);V[] holes=new V[32];int n=0;
  string[] ring={"D8362A","2A6FD0","E8B020","26A070","9A55D0","E8B020","D8362A","2A6FD0"};
  for(int f=0;f<floors;f++){
   float y=4*f+1.9f;
   Box(p,red,0,4*f+.05f,-.14f,2*half,.16f,.12f);
   Hole63(p,holes[n++]=P(-3.3f+.5f*(f%3),y,-.12f),.42f,ring[f],(f%3+3).ToString(),.42f);Hole63(p,holes[n++]=P(3.1f-.4f*(f%2),y+.5f,-.12f),.42f,ring[(f+3)%8],(5-f%3).ToString(),.42f);
   if(f%3!=1)Hole63(p,holes[n++]=P(f%2==0?.6f:-.7f,y+1.1f,-.12f),.42f,ring[(f+5)%8],"2",.42f);
   if(f%3==1){var w=Group(p,"wheel",P(0,y+.2f,-.2f));Cyl(w,brass,0,0,0,1.35f,.08f,true);for(int k=0;k<8;k++){var a=Group(w,"spoke");a.localEulerAngles=P(0,0,45*k+12);Box(a,k%2==0?red:cream,0,.68f,-.07f,.62f,1.02f,.06f);}Cyl(w,brass,0,0,-.13f,.5f,.1f,true);Word(w,"福",P(0,0,-.22f),.66f,"8E1F14");holes[n++]=P(0,y+.2f,0);}
  }
  for(int j=0;j<(int)(floors*4.8f);j++)for(int i=0;i<11;i++){
   var at=P((i-5)*.98f+(j%2)*.49f,.7f+j*.82f,-.24f);if(Abs(at.x)>5.4f)continue;bool near=false;
   for(int h=0;h<n;h++){float room=holes[h].x==0&&holes[h].z==0?1.7f:.72f;if((P(at.x,at.y)-P(holes[h].x,holes[h].y)).magnitude<room)near=true;}
   if(!near){Cyl(p,brass,at.x,at.y,at.z,.045f,.3f,true);Ball(p,brass,at.x,at.y,-.4f,.07f);}
  }
  for(int i=0;i<floors*6;i++)Shell63(p,i,P((float)(rng.NextDouble()*10-5),(float)(rng.NextDouble()*(floors*4-2)+1),-.52f),.3f,i);
  Round(p,red,0,high-1.15f,-.5f,9.6f,1.7f,.4f,.3f);Round(p,cream,0,high-1.15f,-.66f,9.1f,1.3f,.2f,.25f);Word(p,"八 花  福 の 大 台",P(0,high-1.15f,-.8f),.98f,"A62A19");for(int i=0;i<27;i++)Ball(p,i%3==0?brass:bulb,(i-13)*.35f,high-2.08f,-.74f,.07f);
  return p;
 }
 // 2: a real smart ball table lies down; the holes themselves are the bingo card
 Transform Table63(){
  var p=Group(world,"Lying table",bingoPos+P(-.35f,0,-.55f));
  Material red=Paint("A62A19",.65f,12),wood=Paint("7A4A2A",.4f,12),felt=Paint("14524A",.2f,12),cream=Paint("FFE1A0",.45f,12),bulb=Paint("FFE7A0",0,3);
  for(int s=-1;s<=1;s+=2){Box(p,red,1.02f*s,.42f,.35f,.16f,.86f,.18f);Box(p,red,1.02f*s,.55f,3.0f,.16f,1.1f,.18f);}
  var t=Group(p,"bed",P(0,.86f,0));t.localEulerAngles=P(80,0,0);   // local y runs up the slope, -z is the face
  Box(t,wood,0,1.62f,.12f,2.35f,3.6f,.24f);Box(t,felt,0,1.62f,-.01f,2.1f,3.4f,.03f);
  for(int s=-1;s<=1;s+=2){Box(t,red,1.13f*s,1.62f,-.05f,.16f,3.6f,.3f);Box(t,brass,1.05f*s,1.62f,-.19f,.03f,3.5f,.03f);for(int i=0;i<16;i++)Ball(t,i%3==0?brass:bulb,1.13f*s,.02f+i*.214f,-.22f,.028f);}
  Box(t,red,0,-.12f,-.05f,2.42f,.2f,.3f);Box(t,red,0,3.38f,-.05f,2.42f,.2f,.3f);
  string[] dye={"D8362A","2A6FD0","E8B020","26A070","9A55D0"};var rng=new System.Random(4);
  for(int r=0;r<5;r++)for(int c=0;c<5;c++){
   var at=P((c-2)*.36f-.07f,.62f+r*.44f,-.03f);Hole63(t,at,.105f,dye[(c+r*2)%5],"",.1f);
   if(r==2||(c==2&&r==1)||rng.Next(6)==0)Shell63(t,(c+r*2)%5,at+P(0,0,-.05f),.10f,r*5+c);
   else if(c==2&&r==4)Word(t,"福",at+P(0,0,-.1f),.13f,"FFF0B8");
   if(r<4)for(int s=-1;s<=1;s+=2)Cyl(t,brass,at.x+.18f*s,at.y+.24f,-.08f,.011f,.13f,true);
   Cyl(t,brass,at.x-.09f,at.y+.17f,-.08f,.011f,.13f,true);Cyl(t,brass,at.x+.09f,at.y+.17f,-.08f,.011f,.13f,true);
  }
  Box(t,cream,.88f,1.35f,-.09f,.035f,2.75f,.14f);for(int i=0;i<9;i++)Shell63(t,i,P(.97f,.1f+i*.205f,-.1f),.085f,i);
  for(int i=0;i<13;i++){float a=PI*i/12;Cyl(t,brass,.93f*Cos(a),2.72f+.5f*Sin(a),-.08f,.012f,.13f,true);}
  Shell63(t,2,P(-.28f,2.95f,-.12f),.10f,3);Shell63(t,4,P(.35f,2.42f,-.12f),.10f,8);
  var back=Group(p,"sign",P(0,1.95f,3.62f));Round(back,red,0,0,0,2.5f,.72f,.2f,.1f);Round(back,cream,0,0,-.08f,2.3f,.54f,.1f,.08f);Word(back,"八花 スマートボール",P(0,0,-.16f),.172f,"A62A19");
  for(int s=-1;s<=1;s+=2)Box(back,wood,1.05f*s,-1,.02f,.09f,1.6f,.09f);
  return p;
 }
 // 3: the shells push the coins; the edge is always about to give
 Transform Pusher63(){
  var p=Group(world,"Coin pusher",bingoPos+P(-.2f,0,.5f));
  Material red=Paint("A62A19",.65f,12),felt=Paint("14524A",.2f,12),cream=Paint("FFE1A0",.45f,12),bulb=Paint("FFE7A0",0,3),gold=Paint("FFC23A",.95f),steelTop=Paint("C9CDD0",.7f);
  Round(p,red,0,.36f,.2f,3.1f,.72f,1.9f,.12f);Box(p,brass,0,.735f,.2f,3.12f,.03f,1.92f);
  for(int s=-1;s<=1;s+=2){Box(p,red,1.47f*s,1.4f,.2f,.14f,1.4f,1.8f);for(int i=0;i<7;i++)Ball(p,i%2==0?brass:bulb,1.47f*s,.85f+i*.19f,-.72f,.035f);}
  Box(p,felt,0,1.4f,1.08f,2.8f,1.4f,.08f);Round(p,red,0,2.42f,.15f,3.2f,.72f,1.9f,.12f);Round(p,cream,0,2.42f,-.79f,2.9f,.5f,.06f,.1f);Word(p,"落ちそうで、落ちない",P(0,2.42f,-.86f),.225f,"A62A19");
  for(int i=0;i<17;i++)Ball(p,i%3==0?brass:bulb,(i-8)*.18f,2.1f,-.8f,.03f);
  Box(p,steelTop,0,.86f,-.02f,2.78f,.12f,1.05f);Box(p,steelTop,0,1.04f,.62f,2.78f,.26f,.9f);Box(p,brass,0,1.12f,.165f,2.78f,.05f,.02f);
  var rng=new System.Random(12);float R(float a,float b)=>a+(b-a)*(float)rng.NextDouble();
  for(int i=0;i<430;i++){bool upper=i%5<2;var c=Cyl(p,gold,R(-1.3f,1.3f),(upper?1.19f:.93f)+(i/430f)*(upper?.05f:.13f),upper?R(.24f,1f):R(-.60f,.12f),.068f,.017f);c.localEulerAngles=P(R(-9,9),0,R(-9,9));}
  for(int i=0;i<13;i++)Shell63(p,i,P(R(-1.15f,1.15f),i<6?1.33f:1.10f,i<6?R(.32f,.9f):R(-.42f,.02f)),.125f,i);
  for(int i=0;i<16;i++){var c=Cyl(p,gold,R(-1.25f,1.25f),.915f,R(-.66f,-.55f),.068f,.017f);c.localEulerAngles=P(R(-26,-8),0,0);}
  Round(p,Paint("0D1716",.2f),0,.42f,-.77f,1.5f,.32f,.05f,.06f);for(int i=0;i<22;i++)Cyl(p,gold,R(-.62f,.62f),.31f,R(-.86f,-.8f),.068f,.017f);
  Shell63(p,1,P(.35f,1.75f,.55f),.125f,5);Shell63(p,3,P(-.62f,1.92f,.62f),.125f,2);
  return p;
 }
 IEnumerator Mock63(){
  yield return null;var end=new WaitForEndOfFrame();yield return end;string dir=Path.Combine(Folder,"Mock");Directory.CreateDirectory(dir);
  void Look(string name,V from,V to){eye=from;Face(to);titleClock=news=toastTime=0;hint="";target=0;halo.gameObject.SetActive(false);hideUI=true;WalkCamera();ReflectFloor();if(!playerView)playerView=new RenderTexture(sw,sh,24){antiAliasing=2};
   roomCam.targetTexture=playerView;roomCam.Render();roomCam.targetTexture=null;var shot=new Texture2D(sw,sh,TextureFormat.RGB24,false);RenderTexture.active=playerView;shot.ReadPixels(new Rect(0,0,sw,sh),0,0,false);RenderTexture.active=null;File.WriteAllBytes(Path.Combine(dir,name+".jpg"),shot.EncodeToJPG(93));}
  RoofVisit(false);var old=world.Find("八花 スマートボール");
  var great=Great63();
  foreach(var set in new[]{new[]{300,7},new[]{3300,5},new[]{9760,0}}){
   trial=false;StageTower(set[0],set[1]);trial=true;d.bottom=set[1];BuildPile();SyncDeck();Era();yield return end;
   Look("1-"+(set[1]+1)+"F",P(set[1]==0?-2.4f:-5.6f,1.64f,set[1]==0?4.2f:2.2f),P(set[1]==7?.6f:0,set[1]==0?9.5f:set[1]==7?2.1f:1.2f,17.4f));
  }
  great.gameObject.SetActive(false);trial=false;StageTower(300,7);trial=true;d.bottom=6;UpdateGates();BuildPile();SyncDeck();Era();foreach(Transform t in world)if((t.position-bingoPos).magnitude<1.6f&&t!=roomCam.transform){Debug.Log("HIDE "+t.name);t.gameObject.SetActive(false);}
  big59.gameObject.SetActive(false);var table=Table63();yield return end;Look("2-stand",table.position+P(-.1f,2.05f,-1.15f),table.position+P(0,.85f,1.35f));Look("2-far",table.position+P(-2.4f,1.64f,-2.6f),table.position+P(.3f,1.1f,1.2f));table.gameObject.SetActive(false);
  var push=Pusher63();yield return end;Look("3-near",push.position+P(-.35f,1.64f,-2.1f),push.position+P(0,1.25f,.2f));Look("3-far",push.position+P(-2.6f,1.64f,-3.2f),push.position+P(.2f,1.35f,.2f));
  Debug.Log("MOCK COMPLETE");Application.Quit(0);
 }
}
