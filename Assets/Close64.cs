using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// Putting the capsules together again, one at a time by hand. The lids that flew off come back over their bowls and wait.
// Take one and push it down: it slips over the rim, resists, and clicks. Each whole empty capsule hops into the crate at once.
public partial class PeelStudio {
 readonly float[] press64=new float[11],click63=new float[11],doneAge64=new float[11],over64=new float[11];readonly bool[] shut64=new bool[11],gone64=new bool[11];
 int grab64=-1,near64=-1,closed64;float grabY64,top64=-1,push64,autoWait64;bool hand64;
 const float PushTime=.24f;
 float LidTime63=>rush67?.26f:Max(.36f,.60f/Sqrt(Speed63));
 float LastPop63{get{float t=0;for(int i=0;i<laidOut;i++)t=Max(t,at63[i]);return t;}}
 void Lids64Clear(){grab64=near64=-1;closed64=0;top64=-1;push64=autoWait64=0;hand64=toned64=false;for(int i=0;i<11;i++){press64[i]=click63[i]=doneAge64[i]=over64[i]=0;shut64[i]=gone64[i]=false;}}
 // this lid is back and may be taken; a memory is looked at first
 bool Ready64(int i)=>i<laidOut&&popped63[i]&&!shut64[i]&&press64[i]<=0&&Side63>=at63[i]+(i==0&&memory63>=0?.9f:LidTime63*.72f);
 bool Waiting63{get{if(!AtDesk||d.motion63==0||prize<0||leave63>=0)return false;for(int i=0;i<laidOut;i++)if(Ready64(i))return true;return false;}}
 int Open64{get{int n=0;for(int i=0;i<laidOut;i++)if(press64[i]<=0)n++;return n;}}
 float Shut63Of(int i)=>shut64[i]?1:press64[i];
 V Lid64View(int i)=>cam.WorldToViewportPoint(transform.TransformPoint(Seat63(i)+V.up*Size63*.75f));
 // the lid nearest to a point of the screen (0..1), or -1 when none is within reach
 int Lid64At(float x,float y,float reach){
  int id=-1;float best=reach*reach;for(int i=0;i<laidOut;i++){if(!Ready64(i))continue;V v=Lid64View(i);float dx=(v.x-x)*cam.aspect,dy=(v.y-y)*.55f,q=dx*dx+dy*dy;if(q<best){best=q;id=i;}}return id;
 }
 int Next64{get{int id=-1;float x=9;for(int i=0;i<laidOut;i++)if(Ready64(i)&&Seat63(i).x<x){x=Seat63(i).x;id=i;}return id;}}
 void Take64(int i,float y){if(i<0)return;grab64=i;grabY64=y;press64[i]=.001f;Pitch63(tap,.32f,.75f+.06f*closed64);}
 void Shut63Input(float dt,bool real){
  if(rush67){RushLids67(dt,!real||Input.GetMouseButton(0)||Input.GetKey(KeyCode.Space));if(real&&Input.GetMouseButton(0)){V m=Input.mousePosition;rushWave67=Min(1.5f,rushWave67+(m-rushMouse67).magnitude/Max(1,Screen.height)*4);rushMouse67=m;}return;}
  if(!real){autoWait64-=dt;if(autoWait64<=0&&Side63>LastPop63+LidTime63+(memory63>=0?1.4f:goldOpen63?.7f:.16f)){int n=Next64;if(n>=0){Take64(n,0);autoWait64=film63?.30f:.17f;}}return;}
  float x=Input.mousePosition.x/Max(1,Screen.width),y=Input.mousePosition.y/Max(1,Screen.height),radius=Size63/(5.05f*Tan(cam.fieldOfView*Deg2Rad/2)*2)*1.05f;bool held=Input.GetMouseButton(0),down=Input.GetMouseButtonDown(0);
  // a button still held from the pull counts again only after a stroke downwards
  if(!held){hand64=false;top64=-1;}else if(!hand64){top64=Max(top64,y);if(down||top64-y>.045f)hand64=true;}
  near64=Lid64At(x,y,9);
  if(down)Take64(Lid64At(x,y,9),y);
  else if(held&&hand64&&(grab64<0||shut64[grab64])){int n=Lid64At(x,y,radius);if(n>=0)Take64(n,y);}
  if(!held)grab64=-1;
  bool key=Input.GetKeyDown(KeyCode.Space),keep=Input.GetKey(KeyCode.Space);autoWait64-=dt;
  if(key||keep&&autoWait64<=0){int n=Next64;if(n>=0){Take64(n,y);grab64=-1;autoWait64=.21f/Min(1.7f,Sqrt(Speed63));}}
  if(grab64>=0&&held&&!shut64[grab64])press64[grab64]=Max(press64[grab64],Clamp01((grabY64-y)/.10f));
 }
 // true when every capsule of this round is whole and on its way to the crate
 bool Shut63(float dt,bool real){
  Shut63Input(dt,real);bool all=true;
  for(int i=0;i<laidOut;i++){
   over64[i]=Lerp(over64[i],real&&i==near64&&press64[i]<=0&&Ready64(i)?1:0,1-Exp(-dt*16));
   if(!shut64[i]&&press64[i]>0){press64[i]+=dt*(rush67?2.6f:Min(1.7f,Sqrt(Speed63)))/PushTime;if(press64[i]>=1)Click64(i);}
   if(shut64[i]&&!gone64[i]){doneAge64[i]+=dt;if(doneAge64[i]>=(rush67?.05f:.13f))Hop64Go(i);}
   if(!gone64[i])all=false;
  }
  if(!all)return false;
  Tones64();return true;
 }
 // the colours of this round go with the empties, also when the player gets up half way
 bool toned64;
 void Tones64(){
  if(toned64||laidOut<1||take<1)return;toned64=true;string s="";for(int i=0;i<laidOut;i++)s+=(char)('0'+Tone64Of(i));d.empty64=(d.empty64??"")+s;if(d.empty64.Length>400)d.empty64=d.empty64.Substring(d.empty64.Length-400);
 }
 void Click64(int i){
  press64[i]=1;shut64[i]=true;doneAge64[i]=0;click63[i]=1;flare63[i]=Max(flare63[i],.42f);hitV63-=laidOut==1?1.5f:1.0f;kick63=Max(kick63,.20f);
  int[] scale={0,2,4,7,9,12,14,16,19,21,24};float up=Pow(2,scale[Min(closed64,10)]/24f);closed64++;
  Pitch63(shellSnap,.66f,1.10f*up);Open63Voice("close",.8f,up);
 }
 // where the lid is: thrown up and turning, back over the bowl, then down onto it
 void Lid63Pose(int i,float after,bool quiet,ref float up,ref float side,ref V turn){
  float s=Size63,e=Shut63Of(i),home=Max(1.02f,.62f/s);
  if(quiet){float o=Smooth(after/.5f);up=.12f+1.15f*o;side=.62f*o;turn=P(-20*o,0,-38*o);}
  else{
   float p=Clamp01(after/LidTime63),way=i%2==0?1:-1;
   up=Lerp(.36f,home,Smooth(p))+2.2f/s*4*p*(1-p);side=.10f*way*Sin(PI*p);
   float whole=360*(1-Pow(1-p,1.35f))*2;
   turn=d.motion63==2?P(0,0,-whole*way):d.motion63==3?P(0,whole*2*way,0):P(-whole,0,0);
   if(p>=1){float t=after-LidTime63,land=Exp(-t*9)*Sin(t*26);up+=-.10f*land+.035f*Sin(Time.time*3.4f+i);turn=P(4*land,0,2.2f*Sin(Time.time*2.6f+i*1.7f));}
  }
  up+=.10f*over64[i];turn*=1-.7f*over64[i];
  // down onto the rim, a moment of resistance, and shut
  if(e>0){float a=Smooth(Clamp01(e/.55f)),b=Clamp01((e-.55f)/.45f);up=Lerp(up,.085f,a)*(1-b*b*b);side*=1-a;turn=turn*(1-a)+P(0,0,(i%2==0?5:-5)*a*(1-b));}
 }

 void Shut63Hud(){
  if(rush67||prize<0||d.motion63==0||leave63>=0||jackpot63>.9f&&jackpot63<7.4f)return;
  int open=Open64;
  if(open>0&&Side63>LastPop63+LidTime63*.8f){float y=memory63>=0?H-66:14;float wide=open>1?270:215;PatchAt(ticketBlue,new Rect(W/2-wide,y,wide*2,50));Txt(open>1?"ふたを 1個ずつ 押し込んで閉める　　あと "+open+" 個":"ふたを下へ押し込んで閉める",W/2-wide+5,y+3,wide*2-10,42,20,Paper);
   int n=memory63>=0&&prize>=0?-1:near64>=0&&Ready64(near64)?near64:Next64;if(n>=0){V v=Lid64View(n);float up=Size63*.95f/(5.05f*Tan(cam.fieldOfView*Deg2Rad/2)*2),bob=9*Abs(Sin(Time.time*5));Txt("▼",v.x*W-30,(1-v.y-up)*H-88+bob,60,50,34,Sun);}}
  if(crateCount64>0){V at=cam.WorldToViewportPoint(crate64.position-V.up*.10f);Pad(at.x*W-52,(1-at.y)*H-17,104,34,"102B2C",.86f,8);Txt(crateCount64+" 個",at.x*W-52,(1-at.y)*H-17,104,34,20,Sun);}
 }

 // ---- the basket for the empty ones
 struct Hop64{public Transform t;public MeshRenderer dye;public V from;public Q spin;public float u,wait,size;public int seat,tone;}
 const int Seats64=26;readonly Hop64[] hop64=new Hop64[48];Transform crate64;float crateKick64,crateAge64=99;int crateShown64,crateCount64;
 string ToneInk64(int tone)=>tone>=6?GoldInk63:colors[Clamp(tone,0,5)];
 V Crate64At{get{float half=5.05f*Tan(cam.fieldOfView*Deg2Rad/2)*cam.aspect;return P(Min(2.30f,half-.52f),-1.14f,.10f);}}
 V Seat64(int i){int layer=i/8,k=i%8;return P((k%4-1.5f)*.215f+(layer%2==0?0:.05f),.43f+layer*.175f,(k/4-.5f)*.30f+.02f*(k%2));}
 void MakeCrate64(){
  crate64=Group(transform,"Empty capsules");var p=crate64;Material red=Paint("9C2A1E",.6f),cream=Paint("F2DFB4",.45f),line=Paint("E0A63A",.9f);
  Box(p,Paint("3A1712",.2f),0,.27f,0,.92f,.05f,.70f);
  for(int s=-1;s<=1;s+=2){
   for(int k=0;k<3;k++)Box(p,red,0,.12f+.15f*k,s*.38f,.98f,.075f,.03f);
   for(int k=0;k<3;k++)Box(p,red,s*.48f,.12f+.15f*k,0,.03f,.075f,.76f);
   Box(p,line,0,.50f,s*.385f,1.04f,.035f,.05f);Box(p,line,s*.495f,.50f,0,.05f,.035f,.80f);
   for(int k=-1;k<=1;k+=2)Box(p,red,s*.48f,.25f,k*.375f,.05f,.50f,.05f);
  }
  Round(p,cream,0,.25f,-.405f,.66f,.21f,.03f,.05f);Word(p,"空カプセル",P(0,.25f,-.428f),.098f,"A62A19");
  Mesh a=Dome(1,28),b=Dome(-1,28);Material white=Paint("F0EBDC",.8f),seam=Paint("D8D0BC",.6f);
  for(int i=0;i<hop64.Length;i++){var t=Group(transform,"Empty capsule");Form(t,a,white,V.zero,V.one);hop64[i].dye=Form(t,b,white,V.zero,V.one).GetComponent<MeshRenderer>();Form(t,drum,seam,V.zero,P(2.05f,.035f,2.05f));hop64[i].t=t;hop64[i].u=-1;t.gameObject.SetActive(false);}
  crate64.gameObject.SetActive(false);
 }
 void Tone64(ref Hop64 h,int tone){h.tone=tone;h.dye.sharedMaterial=Paint(ToneInk64(tone),.89f);}
 // the ones already waiting when the player sits down
 void FillCrate64(){
  for(int i=0;i<hop64.Length;i++){hop64[i].u=-1;hop64[i].t.gameObject.SetActive(false);}
  crateCount64=Loose;crateShown64=Min(Seats64,Loose);string s=d.empty64??"";
  for(int i=0;i<crateShown64;i++){ref Hop64 h=ref hop64[i];h.seat=i;h.u=2;h.size=.155f;h.spin=Q.Euler(i*67%360,i*131%360,i*29%360);Tone64(ref h,i<s.Length?s[i]-'0':i%6);h.t.gameObject.SetActive(true);}
 }
 int Tone64Of(int i)=>goldCup63[i]?6:openingColors[Min(i,take-1)];
 // a closed capsule leaves the tray
 void Hop64Go(int i){
  gone64[i]=true;int id=-1;for(int k=0;k<hop64.Length;k++)if(hop64[k].u<0){id=k;break;}
  if(id<0)for(int k=0;k<hop64.Length;k++)if(hop64[k].u>=1){id=k;break;}if(id<0)return;
  ref Hop64 h=ref hop64[id];Transform own=i==0?stage:cups[i-1].pivot;h.from=own.localPosition;h.size=Size63;h.spin=Q.Euler(0,0,-90-160*R63);h.u=0;h.wait=0;h.seat=Min(crateShown64,Seats64-1);if(crateShown64>=Seats64)h.seat=Seats64-1-(int)(R63*7.9f);crateShown64++;
  Tone64(ref h,Tone64Of(i));h.t.localPosition=h.from;h.t.localRotation=Q.identity;h.t.localScale=V.one*h.size;h.t.gameObject.SetActive(true);
 }
 void Crate64Tick(float dt){
  bool show=AtDesk&&menu!=Page.Book&&d.motion63>0;crateAge64+=dt;crateKick64*=Exp(-dt*9);
  if(crate64.gameObject.activeSelf!=show)crate64.gameObject.SetActive(show);if(!show)return;
  V home=Crate64At+V.up*(-.05f*crateKick64*Sin(crateAge64*42));crate64.localPosition=home;crate64.localEulerAngles=P(0,-9,0);
  for(int i=0;i<hop64.Length;i++){
   ref Hop64 h=ref hop64[i];if(h.u<0)continue;V to=home+crate64.localRotation*Seat64(h.seat);
   if(h.u>=1){h.t.localPosition=to;h.t.localRotation=h.spin;h.t.localScale=V.one*.155f;continue;}
   if(h.wait>0){h.wait-=dt;continue;}
   h.u=Min(1,h.u+dt/.34f);float u=h.u;
   h.t.localPosition=V.Lerp(h.from,to,Lerp(u,Smooth(u),.5f))+V.up*(1.05f*4*u*(1-u))-V.forward*.35f*Sin(PI*u);
   h.t.localRotation=Q.Slerp(Q.identity,h.spin,u)*Q.Euler(0,0,-360*(1-u)*u);h.t.localScale=V.one*Lerp(h.size,.155f,Smooth(u*1.15f));
   if(u>=1){crateCount64++;crateKick64=1;crateAge64=0;Pitch63(tap,.34f,.85f+.3f*R63);Open63Voice("pocket",.22f,1.2f+.3f*R63);}
  }
 }
}
