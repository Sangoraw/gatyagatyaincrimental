using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// Putting the capsule together again. The lid that flew off comes back over its bowl and waits; pushing down closes every
// capsule on the tray one after another, and the empty capsules hop into the basket beside it.
public partial class PeelStudio {
 float shut63=-1;bool want63;float handTop63;int shutCount63;readonly float[] click63=new float[11];
 const float ShutStep=.05f,ShutTime=.10f;
 float LidTime63=>Max(.36f,.60f/Sqrt(Speed63));
 float LastPop63{get{float t=0;for(int i=0;i<laidOut;i++)t=Max(t,at63[i]);return t;}}
 // the lids are back and nothing is left to look at first
 bool Lids63=>AtDesk&&d.motion63>0&&prize>=0&&leave63<0&&Side63>LastPop63+(memory63>=0?.9f:goldOpen63?.75f:0)&&Side63>=LastPop63+(memory63>=0?.5f:LidTime63);
 bool Waiting63=>Lids63&&shut63<0;
 float Shut63Of(int i)=>shut63<0?0:Clamp01((shut63-i*ShutStep)/ShutTime);
 void Shut63Input(bool real){
  float y=Input.mousePosition.y/Max(1,Screen.height);bool held=Input.GetMouseButton(0);
  if(!real){if(Side63>LastPop63+LidTime63+(memory63>=0?1.4f:goldOpen63?.7f:.16f))want63=true;return;}
  // one stroke up and down does both: whoever still holds the button only has to come down again
  if(!held||Input.GetMouseButtonDown(0))handTop63=y;handTop63=Max(handTop63,y);
  if(Side63<LastPop63+(memory63>=0?.8f:.10f))return;
  if(Input.GetMouseButtonDown(0)||Input.GetKey(KeyCode.Space)&&memory63<0||Input.GetKeyDown(KeyCode.Space)||held&&handTop63-y>.045f)want63=true;
 }
 // true when every capsule on the tray is whole again
 bool Shut63(float dt,bool real){
  if(shut63<0){Shut63Input(real);if(want63&&Lids63){shut63=0;Pitch63(tap,.3f,.7f);}return false;}
  float was=shut63;shut63+=dt*Min(1.6f,Sqrt(Speed63));
  for(int i=0;i<laidOut;i++){
   float end=i*ShutStep+ShutTime;if(was>=end||shut63<end)continue;
   click63[i]=1;flare63[i]=Max(flare63[i],.42f);hitV63-=laidOut==1?1.5f:.9f;kick63=Max(kick63,.22f);
   int[] scale={0,2,4,7,9,12,14,16,19,21,24};float up=Pow(2,scale[Min(i,10)]/24f);
   Pitch63(shellSnap,.62f,1.12f*up);Open63Voice("close",.8f,up);
  }
  return shut63>=(laidOut-1)*ShutStep+ShutTime+.15f;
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
  if(e>0){float k=e*e;up*=1-k;side*=1-k;turn*=1-Smooth(e);}
 }

 void Shut63Hud(){
  if(prize<0||d.motion63==0||leave63>=0||jackpot63>.9f&&jackpot63<7.4f)return;
  if(Waiting63&&Side63>LastPop63+LidTime63+.10f||shut63>=0&&d.opens63<4){float y=memory63>=0?H-66:14;PatchAt(ticketBlue,new Rect(W/2-215,y,430,50));Txt("下へ押し込んで、ふたを閉める",W/2-210,y+3,420,42,20,Paper);
   if(shut63<0){float bob=8*Abs(Sin(Time.time*5));Txt("▼",W/2-230,y+4+bob*.5f,40,40,20,Sun);Txt("▼",W/2+190,y+4+bob*.5f,40,40,20,Sun);}}
  if(d.stored>0){V at=cam.WorldToViewportPoint(crate64.position-V.up*.10f);Pad(at.x*W-52,(1-at.y)*H-17,104,34,"102B2C",.86f,8);Txt(d.stored+" 個",at.x*W-52,(1-at.y)*H-17,104,34,20,Sun);}
 }

 // ---- the basket for the empty ones
 struct Hop64{public Transform t;public MeshRenderer dye;public V from;public Q spin;public float u,wait,size;public int seat,tone;}
 const int Seats64=26;readonly Hop64[] hop64=new Hop64[40];Transform crate64;float crateKick64,crateAge64=99;int crateShown64;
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
  crateShown64=Min(Seats64,Loose);string s=d.empty64??"";
  for(int i=0;i<crateShown64;i++){ref Hop64 h=ref hop64[i];h.seat=i;h.u=2;h.size=.155f;h.spin=Q.Euler(i*67%360,i*131%360,i*29%360);Tone64(ref h,i<s.Length?s[i]-'0':i%6);h.t.gameObject.SetActive(true);}
 }
 // every closed capsule leaves the tray
 void Hop64Go(){
  string s="";for(int i=0;i<laidOut;i++){
   int tone=goldCup63[i]?6:openingColors[Min(i,take-1)];s+=(char)('0'+tone);
   int id=-1;for(int k=0;k<hop64.Length;k++)if(hop64[k].u<0){id=k;break;}
   if(id<0)for(int k=0;k<hop64.Length;k++)if(hop64[k].u>=1){id=k;break;}if(id<0)break;
   ref Hop64 h=ref hop64[id];Transform own=i==0?stage:cups[i-1].pivot;h.from=own.localPosition;h.size=Size63;h.spin=Q.Euler(0,0,-90-160*R63);h.u=0;h.wait=i*.025f;h.seat=Min(crateShown64,Seats64-1);if(crateShown64>=Seats64)h.seat=Seats64-1-(int)(R63*7.9f);crateShown64++;
   Tone64(ref h,tone);h.t.localPosition=h.from;h.t.localRotation=Q.identity;h.t.localScale=V.one*h.size;h.t.gameObject.SetActive(true);
  }
  d.empty64=(d.empty64??"")+s;if(d.empty64.Length>400)d.empty64=d.empty64.Substring(d.empty64.Length-400);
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
   if(u>=1){crateKick64=1;crateAge64=0;Pitch63(tap,.34f,.85f+.3f*R63);Open63Voice("pocket",.22f,1.2f+.3f*R63);}
  }
 }
}
