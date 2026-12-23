using UnityEngine;
using System.Collections;
using System.IO;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// Three ways to open a capsule, to compare. The capsule stands on the tray, follows the hand, and gives way at once.
public partial class PeelStudio {
 static readonly string[] motionName63={"前の開け方","引き抜く","にぎって弾く","ひねって飛ばす"};
 readonly float[] pour63=new float[11];readonly bool[] landed63=new bool[11];readonly Transform[] glow63=new Transform[11],under63=new Transform[11];
 float hitY63,hitV63,owed63;bool thud63;
 float Size63=>laidOut==1?.68f:laidOut==2?.58f:laidOut==3?.52f:laidOut==4?.41f:laidOut==5?.335f:.3f;
 V Seat63(int i){
  int n=laidOut<=5?laidOut:i<(laidOut+1)/2?(laidOut+1)/2:laidOut/2,k=laidOut<=5?i:i<(laidOut+1)/2?i:i-(laidOut+1)/2;
  float off=n%2==1?(k+1)/2*(k%2==1?-1:1):(k/2+.5f)*(k%2==0?-1:1),s=Size63;
  if(laidOut>5&&laidOut%2==0&&i>=laidOut/2)off+=.5f;   // the back row stands in the gaps of the front one
  float z=laidOut<=5?(laidOut>1&&k%2==1?.12f:-.06f):i<(laidOut+1)/2?-.38f:.34f;
  int a=Clamp((int)((off*s*2.03f+TrayX)/(2*TrayX)*26),0,25),b=Clamp((int)((z-TrayFront)/(TrayBack-TrayFront)*12),0,11);
  return P(off*s*2.03f,TrayY+s+Min(.12f,level63[a,b]),z);
 }
 void Ready63(){
  thud63=false;for(int i=0;i<11;i++){landed63[i]=false;pour63[i]=0;}
  if(d.motion63<2&&!rush67)return;
  state=Step.Reveal;angle=anchor;amount=1;age=0;pulls=0;tooth=-1;if(trial)ToughStart68();
 }
 void Input63(float dt){
  if(rush67){bool on=Input.GetMouseButton(0)||Input.GetKey(KeyCode.Space);V m=Input.mousePosition;if(Input.GetMouseButtonDown(0))rushMouse67=m;float way=Input.GetMouseButton(0)?(m-rushMouse67).magnitude/Screen.height:0;rushMouse67=m;RushHand67(dt,on,Min(way,.2f));return;}
  if(d.motion63<2){InputStep(dt);return;}
  bool held=Input.GetMouseButton(0),space=Input.GetKey(KeyCode.Space);float x=Input.mousePosition.x;
  if(Input.GetMouseButtonDown(0))mouseX=x;
  float move=held?Abs(x-mouseX)/Screen.height:0;mouseX=x;
  Hand63(dt,held,move,space);
 }
 V rushMouse67;
 void Hand63(float dt,bool held,float move,bool space){
  dragging=held;
  float p=Clamp01(age/Unlatch),push=space||d.motion63==2&&held?dt*Speed*Lerp(1.5f,2.9f,p):0;
  if(d.motion63==3&&held)push+=move*4.2f*Speed;
  if(push>0)Strain(age+push);
 }
 void Bump63(float f){
  hitV63-=f*1.5f;
  for(int i=0;i<coin63.Length;i++){
   ref Coin63 c=ref coin63[i];if(!c.still||!c.t.gameObject.activeSelf||R63>.75f)continue;
   c.still=false;c.hops=2;c.vel=P((R63-.5f)*.7f*f,f*(.5f+1.1f*R63),(R63-.5f)*.7f*f);c.spin=P(R63*500-250,R63*200,R63*500-250);
   level63[c.ca,c.cb]=Max(0,level63[c.ca,c.cb]-.019f);
  }
 }
 void Burst63(int i,int order){
  popped63[i]=true;
  if(i==0&&memory63>=0){Pitch63(airPop,.5f,.62f);Pitch63(sparkle,.5f,1);return;}
  gain63+=worth63[i];gainPops63++;gainAge63=0;flare63[i]=1;if(goldCup63[i]){goldAge63=0;Open63Voice("coins",.85f,1.1f);Open63Voice("gold",1,1);Pitch63(bell,.7f,1.05f);hitV63-=2.5f;}
  int[] scale={0,2,4,7,9,12,14,16,19,21,24};float pitch=Pow(2,scale[Min(order,10)]/24f);
  Pitch63(pop,.68f+.03f*order,pitch);Pitch63(airPop,.6f+.04f*order,.9f+.05f*order);Open63Voice("open",.75f,Pow(2,scale[Min(order,10)]/36f));
  pour63[i]=goldCup63[i]?120:toughOpen68?46:rush67?9:laidOut==1?30:laidOut<4?21:16;
  kick63=.55f;
  if(d.motion63!=1){Bump63(laidOut==1?1.5f:1);landed63[i]=true;}
  if(order==(memory63>=0?laidOut-2:laidOut-1)){
   if(laidOut>1){Pitch63(airPop,1,.5f);Pitch63(tableHit,.8f,.6f);Bump63(1.6f);}
   Pitch63(chink[laidOut>=3?2:laidOut>1?1:0],.62f,1);Open63Voice("spill",laidOut>1?.8f:.5f,laidOut>1?1:1.12f);
  }
 }
 void Open63Voice(string name,float volume,float pitch){if(proof&&!film63)return;var c=Clip63(name);if(c)Pitch63(c,volume,pitch);}
 readonly float[] flare63=new float[11];readonly Transform[] halo63=new Transform[11],rays63=new Transform[11];readonly Material[] haloMat63=new Material[11],rayMat63=new Material[11];
 // light behind the seam while it is pulled, and one flash with rays when it gives way
 void Flare63(int i,V at,float s,float pull){
  float f=flare63[i];float glow=.50f*pull*pull+1.0f*f*f;var h=halo63[i];h.gameObject.SetActive(glow>.015f);bool rich=goldTurn63[i]>0&&(prize<0||goldAge63<1.5f);rays63[i].gameObject.SetActive((f>.02f||rich)&&!d.calm63);if(rich)glow=Max(glow,.5f*goldTurn63[i]);
  if(glow<=.015f)return;V back=(at-cam.transform.localPosition).normalized;h.localPosition=at+back*s*1.3f;h.localScale=V.one*s*(2.7f+1.5f*pull+3.4f*(1-f)*(f>0?1:0));var c=C("FFD978");if(goldTurn63[i]>0){c=C("FFC02E");glow=Min(1.1f,glow+.55f*goldTurn63[i]);}c.a=Min(.92f,glow)*(d.calm63?.5f:1);haloMat63[i].SetColor("_Tint",c);
  if(rich){var r=rays63[i];float g=prize<0?goldTurn63[i]:1-Smooth((goldAge63-.9f)/.6f);r.localPosition=at+back*s*1.2f;r.localScale=V.one*s*(prize<0?2.3f+.15f*Sin(Time.time*9):3.1f+1.6f*(1-Exp(-goldAge63*5)));r.localEulerAngles=P(0,0,Time.time*38);var q=C("FFD24A");q.a=(prize<0?.55f:.95f)*g;rayMat63[i].SetColor("_Tint",q);}
  else if(f>0){var r=rays63[i];r.localPosition=at+back*s*1.2f;r.localScale=V.one*s*(2.0f+2.7f*(1-f*f));r.localEulerAngles=P(0,0,40*(1-f)+i*17);var q=C("FFF0B4");q.a=Min(1,1.5f*f);rayMat63[i].SetColor("_Tint",q);}
 }
 void Pour63(float dt){
  for(int i=0;i<laidOut;i++){
   if(pour63[i]<=0)continue;
   float before=pour63[i];pour63[i]=Max(0,before-dt*230);
   int n=CeilToInt(before)-CeilToInt(pour63[i]);V seat=Seat63(i);
   float fall=d.motion63==1?Fall63(Side63-at63[i]):0;
   for(int k=0;k<n;k++)Spill63(seat+V.up*(fall+Size63*.15f),Size63*.9f,d.motion63);
  }
 }
 float Fall63(float t)=>Max(0,.62f-3.4f*t-12*t*t);
 // One pose for every capsule on the tray, before, during and after it gives way.
 void Motion63(){
  tray63.gameObject.SetActive(true);
  float real=state==Step.Reveal?Clamp01(age/Unlatch):0;if(prize>=0)real=1;
  float s=Size63,time=Time.time+enter63*.37f,wait=prize>=0?1:0;
  float come=Clamp01(enter63/.16f),land=enter63-.16f,flat=land>0?.17f*Exp(-land*15)*Cos(land*40):0;
  if(land>0&&!thud63){thud63=true;Pitch63(tableHit,.3f,1.25f);Bump63(.55f);}
  for(int i=0;i<Max(laidOut,1);i++){
   if(rush67){float mine=enter63-.024f*((i*5)%Max(1,laidOut));come=Clamp01(mine/.15f);land=mine-.15f;flat=land>0?.17f*Exp(-land*15)*Cos(land*40):0;}
   bool gone=prize>=0&&popped63[i],quiet=gone&&i==0&&memory63>=0;float after=gone?Side63-at63[i]:-1;
   float p=real,wild=p*p*(1+1.3f*wait+(goldCup63[i]?1.4f*goldTurn63[i]:0)),tremble=Sin(time*97+i*2)*wild,shiver=Sin(time*131+i*5)*wild;
   V at=Seat63(i)+V.up*(2.3f*(1-come)*(1-come)*(come<1?1:0));
   float sy=1-flat,sx=1+.5f*flat,up=0,lag=0,lidYaw=0,baseYaw=0,lean=0,lidLean=0,aside=0;V turned=V.zero;
   if(d.motion63==1){
    at.y+=.62f*p+.05f*slip+.07f*secondSlip;lag=.12f*p;up=.05f*p+.24f*p*p*p+.05f*slip+.07f*secondSlip;
    sy*=1+.13f*p+.07f*(slip+secondSlip);sx*=1-.06f*p;lean=5*Sin(p*8.5f)*p+1.8f*tremble;lidLean=2.4f*shiver-5*slip+6*secondSlip;at.x+=.012f*tremble;
   }else if(d.motion63==2){
    float e=Pow(p,.75f);sy*=1-.40f*e+.12f*(slip+secondSlip);sx*=1+.19f*e;up=.05f*(slip+secondSlip)+.03f*p*Abs(tremble);
    at.y-=s*(1-sy);at.x+=.016f*tremble;lean=1.6f*shiver;lidLean=2.2f*tremble;
   }else{
    lidYaw=-300*p-26*(slip+secondSlip);baseYaw=70*p;up=.02f+.15f*p+.05f*(slip+secondSlip);at.y+=.10f*p;
    lean=3.4f*Sin(p*11)*p+1.4f*tremble;lidLean=-3.4f*Sin(p*11)*p+1.6f*shiver;sx*=1-.03f*p;sy*=1+.04f*p;
   }
   if(gone){
    float rock=Exp(-after*7)*Sin(after*24);at=Seat63(i);sx=sy=1;lag=lean=lidLean=lidYaw=0;up=0;
    if(d.motion63==1){
     float y=Fall63(after);at.y+=y;
     if(y<=0){if(!landed63[i]){landed63[i]=true;Bump63(quiet?.4f:laidOut==1?1.9f:1.1f);Pitch63(tableHit,quiet?.2f:.62f,.8f);}
      float t=after-.123f,b=Exp(-t*13)*Cos(t*42);sy=1-.24f*b;sx=1+.13f*b;at.y-=s*(1-sy);lean=5*rock;}
    }else if(d.motion63==2){sy=1+.24f*Exp(-after*12)*Cos(after*40);sx=1-.12f*Exp(-after*12)*Cos(after*40);at.y-=s*(1-sy);lean=7*rock;}
    else{baseYaw=70+520*(1-Exp(-after*3.2f));lean=9*rock;}
    Lid63Pose(i,after,quiet,ref up,ref aside,ref turned);if(d.motion63==3)baseYaw*=1-Shut63Of(i);
    float hit=click63[i],ring=hit*Cos(hit*11);sy*=1-.20f*ring;sx*=1+.11f*ring;at.y-=s*(1-sy);{float q=shut64[i]?0:Clamp01((press64[i]-.45f)/.55f);sy*=1-.13f*q;sx*=1+.07f*q;at.y-=s*.13f*q;}
   }
   Q turn=Q.Euler(0,0,lean);
   Transform pivot,top,bottom,spin;
   if(i==0){pivot=stage;top=lid;bottom=baseShell;spin=body;}else{var c=cups[i-1];if(c==null)continue;c.pivot.gameObject.SetActive(true);pivot=c.pivot;top=c.top;bottom=c.bottom;spin=c.spin;}
   bool away=gone&&gone64[i]||prize<0&&come<=0;pivot.localPosition=at;pivot.localRotation=turn;pivot.localScale=V.one*(away?.0001f:s);
   if(d.motion63>1||state==Step.Reveal)spin.localRotation=Q.identity;
   top.gameObject.SetActive(true);
   top.localPosition=P(aside,up,0);top.localRotation=gone?Q.Euler(turned.x,turned.y,turned.z):Q.Euler(0,lidYaw,lidLean);top.localScale=P(sx,sy,sx);
   bottom.localPosition=P(0,-lag,0);bottom.localRotation=Q.Euler(0,baseYaw,0);bottom.localScale=P(sx,sy,sx);
   float off=Max(0,at.y-s*sy-s*lag-TrayY),dim=1/(1+1.5f*off);under63[i].gameObject.SetActive(!away);under63[i].localPosition=P(at.x,TrayY+.006f+Min(.1f,Seat63(i).y-s-TrayY),at.z);under63[i].localScale=V.one*(s*2.5f*sx*(1+.25f*off)*dim);
   float gold=Gold63Turn(i,real);Gold63Dye(i,gold);Flare63(i,gone&&goldCup63[i]?Seat63(i)+V.up*s*.5f:at,s,gone?0:Clamp01((real-.12f)/.88f));
   float gap=up+lag;var g=glow63[i];g.gameObject.SetActive(gap>.03f&&!gone);
   if(g.gameObject.activeSelf){g.localPosition=at+turn*V.up*(s*(up-lag)*.5f+.03f);g.localRotation=turn;g.localScale=P(s*1.80f*sx,s*(gap*.5f+.04f),s*1.80f*sx);}
  }
  for(int i=Max(laidOut,1);i<11;i++){halo63[i].gameObject.SetActive(false);rays63[i].gameObject.SetActive(false);flare63[i]=0;glow63[i].gameObject.SetActive(false);under63[i].gameObject.SetActive(false);}
  cardRoll.gameObject.SetActive(false);glitter.gameObject.SetActive(false);flash.gameObject.SetActive(false);
  bool show=memory63>=0&&prize>=0&&popped63[0];cat.gameObject.SetActive(show);
  if(show){
   float u=Smooth((Side63-at63[0]-.05f)/.55f),bob=.03f*Sin(Side63*2.4f);V from=Seat63(0)+V.up*.1f,to=P(0,.23f+bob,-.95f);
   cat.position=V.Lerp(from,to,u);cat.localScale=V.one*(Lerp(.35f,1.22f,u)/s*Max(.01f,1-Smooth(Shut63Of(0)*1.4f)));cat.localRotation=Q.Euler(0,18*Sin(Side63*1.6f)+160*(1-u),0);
  }
  if(show&&gone64[0])cat.gameObject.SetActive(false);
  Eye63();
 }
 void Tray63(float dt){
  for(int i=0;i<3;i++){hitV63+=(-420*hitY63-24*hitV63)*dt/3;hitY63+=hitV63*dt/3;}tray63.localPosition=V.up*Clamp(hitY63,-.09f,.05f)*Calm63;TrayTick68(dt);
 }
 void MakeGlow63(){
  var light=Paint("FFE39A",0,3);
  var fan=new Mesh();{var v=new System.Collections.Generic.List<V>();var ix=new System.Collections.Generic.List<int>();for(int k=0;k<14;k++){float a=k*2*PI/14,w=.07f+.05f*(k%3);v.Add(P(.10f*Sin(a),.10f*Cos(a)));v.Add(P((k%2==0?1:.72f)*Sin(a-w),(k%2==0?1:.72f)*Cos(a-w)));v.Add(P((k%2==0?1:.72f)*Sin(a+w),(k%2==0?1:.72f)*Cos(a+w)));ix.Add(k*3);ix.Add(k*3+1);ix.Add(k*3+2);}fan.SetVertices(v);fan.SetUVs(0,v.ConvertAll(q=>new Vector2(.5f+q.x*.5f,.5f+q.y*.5f)));fan.SetTriangles(ix,0);fan.RecalculateNormals();fan.RecalculateBounds();}
  for(int i=0;i<11;i++){haloMat63[i]=new Material(Paint("FFD978",0,4,.5f));halo63[i]=Form(transform,quad,haloMat63[i],V.zero,V.one,"Halo");halo63[i].gameObject.SetActive(false);rayMat63[i]=new Material(Paint("FFF6CC",0,4,.5f));rayMat63[i].SetFloat("_Sides",0);rays63[i]=Form(transform,fan,rayMat63[i],V.zero,V.one,"Rays");rays63[i].gameObject.SetActive(false);
   glow63[i]=Form(transform,drum,light,V.zero,V.one,"Light in the gap");glow63[i].gameObject.SetActive(false);under63[i]=Form(tray63,quad,shade,V.zero,V.one,"Shadow under");under63[i].localEulerAngles=P(90,0);}
 }
 // ---- comparison film: every way opens the same capsules
 IEnumerator Reel63(){
  yield return null;var end=new WaitForEndOfFrame();yield return end;
  string dir=Path.Combine(Folder,"Reel");Directory.CreateDirectory(dir);RoofVisit(false);BuildPile();titleClock=news=0;
  for(int m=1;m<=3;m++){
   if(!Arg63("-only"+m)&&(Arg63("-only1")||Arg63("-only2")||Arg63("-only3")))continue;
   d.motion63=m;d.opens63=6;int f=0;UnityEngine.Random.InitState(5);
   int[] batches={1,1,3,4,4};int colour=m;d.item63[0]=1;d.item63[1]=1;d.item63[6]=1;
   d.bag.Clear();foreach(int n in batches)for(int k=0;k<n;k++)d.bag.Add(colour++*5%6);
   int step=0;reelBatch63=batches[0];d.dry=0;EnterDesk();var was=prize;
   for(int i=0;i<1500&&AtDesk;i++){
    if(prize<0&&was>=0){step=Min(step+1,4);}
    int next=batches[Min(step+(prize>=0?1:0),4)];reelBatch63=next;was=prize;
    if(step==4&&prize<0)d.dry=99;else if(prize<0)d.dry=0;
    if(prize<0&&leave63<0&&enter63>.24f){
     if(state==Step.Turn){Turn(.427f);Turn(4);}
     if(state==Step.Peel)Pull(1f/60*2.6f*Speed);
     else{dragging=true;float p=state==Step.Reveal?age/Unlatch:0;float rate=(p>.36f&&p<.42f||p>.75f&&p<.80f?.55f:2.3f)*(step==0?.75f:1);Strain((state==Step.Open?0:age)+rate/60);}
    }
    Update63(1f/60);Desk63(1f/60,false);Feedback(1f/60);Capture();
    File.WriteAllBytes(Path.Combine(dir,"m"+m+"-"+(f++).ToString("00000")+".jpg"),capture.EncodeToJPG(92));
    if(i%60==0)yield return null;
   }
   if(AtDesk)Leave();
  }
  Debug.Log("REEL COMPLETE");Application.Quit(0);
 }
 int reelBatch63;
}
