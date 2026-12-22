using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// The relay: the roof as every floor's television shows it, the pipe the shells go up through, and the flood of coins.
public partial class PeelStudio {
 // ---- the roof has to be there, unseen by the visitor's own eyes, while a floor below watches it
 Camera lens63;RenderTexture tvPicture63,bigPicture63;Material tvGlass63;float relayWait63;int relayFrame63;
 Transform hut63,mouth63,mirrorBall63;readonly Material[] hutLamp63=new Material[3];Material hutSign63;TextMesh potText63,potText64;
 V HutAt=>bingoPos+P(-.18f,0,.30f);
 V Mouth63=>HutAt+P(-.42f,.62f,-.78f);
 V Intake63=>HutAt+P(1.52f,.80f,-.42f);
 bool WatchBig63=>menu==Page.Bingo;
 bool HutSeen63{get{
  if(d.rooftop||AtDesk||menu!=Page.None||riding)return false;V to=HutAt+V.up*1.7f-eye;
  return to.magnitude<16&&V.Dot(to.normalized,roomCam.transform.forward)>.25f;}}
 bool Pip63=>!d.rooftop&&!riding&&menu==Page.None&&(reach63>=1||jackpot63>=0&&jackpot63<7||sinceEnd63<1.6f)&&(AtDesk||!HutSeen63||(HutAt-eye).magnitude>6.5f);
 void SyncRoof63(){
  if(!trial||numa==null||tour)return;
  if(d.rooftop){roomCam.cullingMask|=1<<11;return;}
  roomCam.cullingMask&=~(1<<11);
  if(!roofRoot.gameObject.activeSelf)roofRoot.gameObject.SetActive(true);
  V at=P(0,6+deckY,0);if((roofRoot.localPosition-at).sqrMagnitude>1e-6f)roofRoot.localPosition=at;
 }
 void HomeRoof63(){if(numa!=null)roofRoot.localPosition=P(0,34,0);}
 void BuildRelay63(){
  tvPicture63=new RenderTexture(640,480,24){antiAliasing=2};bigPicture63=new RenderTexture(1280,720,24){antiAliasing=2};
  Finish63Set();lens63=Group(transform,"Relay lens").gameObject.AddComponent<Camera>();lens63.enabled=false;lens63.allowHDR=false;lens63.cullingMask=1<<11;lens63.nearClipPlane=.1f;lens63.farClipPlane=330;
  lens63.clearFlags=CameraClearFlags.SolidColor;lens63.backgroundColor=C("3E93E6");
  tvGlass63=Relay63(tvPicture63,150);
  var oldStill=still;still=Group(null,"Relay hut parts");still.gameObject.layer=8;var p=still;
  Material red=Paint("A62A19",.65f,12),cream=Paint("FFE1A0",.45f,12),wood=Paint("7A4A2A",.45f,12),dark=Paint("201612",.2f),gold=Paint("E8A93A",.85f,10),glass=Paint("BFE6EA",.9f,1,.24f);
  // cabinet with the coin mouth
  Round(p,red,0,.52f,0,2.36f,1.0f,1.12f,.07f);Round(p,cream,0,.52f,-.55f,2.2f,.84f,.06f,.06f);
  Round(p,gold,-.24f,.56f,-.60f,1.26f,.46f,.10f,.08f);Round(p,dark,-.24f,.56f,-.645f,1.12f,.33f,.05f,.06f);
  Box(p,gold,-.24f,.33f,-.78f,1.40f,.05f,.42f);for(int s=-1;s<=1;s+=2)Box(p,gold,-.24f+s*.69f,.39f,-.78f,.04f,.14f,.42f);Box(p,gold,-.24f,.39f,-.98f,1.42f,.14f,.04f);
  Word(p,"コイン出口",P(-.24f,.865f,-.60f),.10f,"A62A19");
  // the set on top
  const float w=2.0f,h=1.44f,y=1.02f+.9f;
  Round(p,wood,0,y,.05f,w*1.24f,h*1.24f,.92f,.07f);Round(p,dark,-.20f,y,-.40f,w*.99f,h*1.05f,.06f,.06f);
  Round(p,cream,1.03f,y,-.40f,.34f,h*1.0f,.05f,.03f);for(int i=0;i<2;i++)Cyl(p,brass,1.03f,y+.45f-.3f*i,-.445f,.10f,.07f,true);for(int i=0;i<7;i++)Box(p,dark,1.03f,y-.16f-.07f*i,-.43f,.22f,.024f,.012f);
  Round(p,red,0,y+1.18f,-.10f,2.62f,.46f,.34f,.09f);Round(p,cream,0,y+1.18f,-.27f,2.46f,.33f,.04f,.07f);
  // the pipe
  const float px=1.52f;
  Round(p,red,px,.60f,-.02f,.58f,1.2f,.74f,.08f);Round(p,gold,px,.80f,-.40f,.48f,.46f,.08f,.10f);Round(p,dark,px,.80f,-.44f,.36f,.34f,.05f,.10f);Word(p,"殻　入口",P(px,.44f,-.41f),.10f,"FFF0B8");
  Cyl(p,brass,px,1.25f,0,.27f,.12f);Cyl(p,glass,px,4.3f,0,.225f,6.0f);for(int i=0;i<4;i++)Cyl(p,brass,px,2.6f+i*1.45f,0,.25f,.08f);
  Shadow(p,.2f,.015f,-.1f,3.9f,2.1f);
  BakeFixtures();hut63=Group(world,"屋上中継",HutAt);still.SetParent(hut63,false);still=oldStill;
  Form(hut63,quad,tvGlass63,P(-.20f,y,-.435f),P(w*.92f,h*.95f,1)).name="Screen";
  for(int i=0;i<3;i++)hutLamp63[i]=new Material(Paint("FFE7A0",0,3));
  for(int i=0;i<17;i++)Ball(hut63,hutLamp63[i%3],-1.2f+i*.15f,y+1.43f,-.12f,.036f);
  for(int s=-1;s<=1;s+=2)for(int i=0;i<6;i++)Ball(hut63,hutLamp63[i%3],s*1.125f,.18f+i*.135f,-.565f,.026f);
  Word(hut63,"屋上 大当り中継",P(0,y+1.18f,-.31f),.215f,"A62A19");
  Text63(hut63,P(-.24f,.12f,-.59f),.115f,"A62A19",out potText63);
  Text63(numaBody,P(0,18.02f,-1.04f),.42f,"FFE45A",out potText64);
  foreach(var t in numaBody.GetComponentsInChildren<Transform>(true))t.gameObject.layer=11;
  var gold2=Paint("FFC93C",.6f,12);var rim=Paint("F0A326",.5f,12);
  for(int i=0;i<floor63.Length;i++){var t=Group(world,"Floor coin");Form(t,drum,rim,V.zero,P(.23f,.0145f,.23f));Form(t,drum,gold2,V.zero,P(.176f,.017f,.176f));t.gameObject.SetActive(false);floor63[i].t=t;}
  for(int i=0;i<roofCoin63.Length;i++){var t=Group(roofRoot,"Roof coin");Form(t,drum,rim,V.zero,P(.55f,.04f,.55f));Form(t,drum,gold2,V.zero,P(.42f,.045f,.42f));foreach(var q in t.GetComponentsInChildren<Transform>(true))q.gameObject.layer=11;t.gameObject.SetActive(false);roofCoin63[i].t=t;}
  for(int i=0;i<lift63.Length;i++){var t=Form(world,ballMesh63[i%6],ballPaint63,V.zero,V.one*.155f);t.gameObject.SetActive(false);lift63[i].t=t;lift63[i].u=-1;}
  foreach(string s in new[]{"jackpot","flood","suck","reach2","reach3","miss","coins","nail","launch","pocket","pass","swallow","ding","open","spill","roll","wake","heal","gold"}){var c=Clip63(s);if(c)c.LoadAudioData();}
  // the boards these replace
  world.Find("八花 スマートボール").gameObject.SetActive(false);big59.gameObject.SetActive(false);
 }
 void Text63(Transform p,V at,float size,string color,out TextMesh mesh){Word(p,"0",at,size,color);mesh=p.GetChild(p.childCount-1).GetComponent<TextMesh>();}

 // ---- camera work: far, then the ball, then the rim of the hole
 V shotAt63,shotTo63;float shotFov63=50,cutAge63;int shot63=-1;Roll63 lead63;
 void Director63(float dt){
  int want=0;Roll63 b=null;
  foreach(var r in rolls63)if(r.on&&r.phase!=5&&(b==null||Rank63(r)>Rank63(b)+(b==lead63?.6f:0)))b=r;
  lead63=b;V ball=b!=null?b.t.localPosition:P(0,9,0);float side=1;
  if(jackpot63>=0&&jackpot63<8)want=jackpot63<.8f?8:9;
  else if(star63!=null&&star63.on&&star63.phase==5&&star63.bowl==2)want=7;
  else if(b==null)want=0;
  else if(b.phase<=1)want=1;
  else{int k=b.bowl;want=k==2?(b.phase==3&&b.u>.58f&&b.hope?6:5):2+k;}
  V at,to;float fov;
  switch(want){
   case 1:at=P(ball.x*.35f-.5f,Lerp(14.6f,ball.y,.5f)-.4f,-9.8f);to=P(ball.x*.55f,Lerp(14.4f,ball.y,.55f)-.2f,0);fov=44;break;
   case 2:side=-1;at=bowlAt[0]+P(-1.2f,3.5f,-7.2f);to=V.Lerp(bowlAt[0],ball,.3f);fov=40;break;
   case 3:at=bowlAt[1]+P(2.7f,3.4f,-6.0f);to=V.Lerp(bowlAt[1],ball,.3f);fov=40;break;
   case 5:at=bowlAt[2]+P(2.6f*Cos(cutAge63*.22f),4.0f-.12f*cutAge63,-7.0f+.18f*cutAge63);to=V.Lerp(bowlAt[2],ball,.35f);fov=42;break;
   case 6:{V hole=BowlPoint(2,HoleRing(2),HoleAngle(2,0),0);at=hole+P(.55f-.08f*cutAge63,1.75f,-2.6f+.16f*cutAge63);to=V.Lerp(hole,ball,.45f);fov=44-2.2f*Min(4,cutAge63);break;}
   case 7:at=shotAt63+P(0,-dt*.5f,-dt);to=V.Lerp(shotTo63,ball,.12f);fov=52;break;
   case 8:{V hole=BowlPoint(2,HoleRing(2),0,0);at=hole+P(0,1.4f,-2.0f);to=hole;fov=40-10*jackpot63;break;}
   case 9:{float s=jackpot63-.8f;at=P(1.1f*Sin(s*.6f),2.5f+.10f*s,-9.4f-.25f*s);to=P(0,3.9f+.25f*s,0);fov=68;break;}
   default:{float t=Time.time*.07f;at=P(-3.4f+1.6f*Sin(t),6.4f+.5f*Sin(t*1.7f),-18.5f);to=P(.3f,9.9f,0);fov=56;break;}
  }
  cutAge63+=dt;bool cut=want!=shot63;if(cut){shot63=want;cutAge63=0;}
  float e=cut&&want!=7?1:1-Exp(-dt*(want==1?3.2f:want==6?4.5f:5.5f));shotAt63=V.Lerp(shotAt63,at,e);shotTo63=V.Lerp(shotTo63,to,e);shotFov63=Lerp(shotFov63,fov,e);
  if(want==9&&jackpot63<5&&!d.calm63)shotAt63+=P(.05f*Sin(Time.time*37),.05f*Sin(Time.time*43),0);
 }
 static float Rank63(Roll63 r)=>r.phase<=0?0:r.phase==1?1+r.late*.05f:10+r.bowl*10+(r.phase==3?3+r.u*3:0);
 void Lens63(RenderTexture rt){
  var tr=lens63.transform;tr.position=numaBody.TransformPoint(shotAt63);tr.rotation=Q.LookRotation(numaBody.TransformPoint(shotTo63)-tr.position,V.up);
  lens63.fieldOfView=shotFov63;lens63.aspect=(float)rt.width/rt.height;lens63.targetTexture=rt;
 }
 // Draw one picture of the roof with the roof's own sun, then hand every shared setting back to the shop.
 void Relay63Draw(RenderTexture rt){
  V keep=roofRoot.localPosition;if(!d.rooftop)roofRoot.localPosition=P(0,6+deckY,0);
  float deck=Shader.GetGlobalFloat("_SummerDeck"),age=Shader.GetGlobalFloat("_RoofAge"),summer=Shader.GetGlobalFloat("_Summer62");Vector4 years=Shader.GetGlobalVector("_Years");
  if(!d.rooftop){
   float worn=d.floor==7?.45f:.15f;
   Shader.SetGlobalFloat("_SummerDeck",1);Shader.SetGlobalFloat("_RoofAge",worn);Shader.SetGlobalFloat("_Summer62",8);Shader.SetGlobalVector("_Years",new Vector4(8,0,34,0));
   if(relayFrame63%(WatchBig63?4:10)==0||!sunLens)RoofLight();
  }
  relayFrame63++;Lens63(rt);lens63.Render();
  Shader.SetGlobalFloat("_SummerDeck",deck);Shader.SetGlobalFloat("_RoofAge",age);Shader.SetGlobalFloat("_Summer62",summer);Shader.SetGlobalVector("_Years",years);
  if(!d.rooftop)roofRoot.localPosition=keep;
 }
 void Relay63Tick(float dt){
  if(!trial||numa==null)return;
  SyncRoof63();Director63(dt);
  float far=(HutAt+V.up*1.6f-eye).magnitude;relayNear63=d.rooftop?0:AtDesk?.42f:Clamp01(1.15f-far/11);
  relayWait63-=dt;bool big=WatchBig63&&!d.rooftop;
  if(!d.rooftop&&(big||relayWait63<=0&&(HutSeen63||Pip63))){relayWait63=1f/24;Relay63Draw(big?bigPicture63:tvPicture63);}
  if(big&&!proof)roomCam.enabled=false;
  Lift63Tick(dt);Floor63Tick(dt);RoofCoins63(dt);Hut63Look();
 }
 void Hut63Look(){
  float beat=jackpot63>=0?13:reach63==2?7:reach63==1?4:1.5f;
  for(int i=0;i<3;i++){bool lit=wake63>.5f&&((int)(Time.time*beat)+i)%3==0||jackpot63>=0&&(int)(Time.time*15)%2==0;hutLamp63[i].SetColor("_Tint",C(lit?reach63==2||jackpot63>=0?"FFE34A":"FFE7A0":"7A4B22"));}
  LeftSign63();string pot="貯まった賞金　"+PotShown63.ToString("N0")+" コイン";if(potText63.text!=pot){potText63.text=pot;potText64.text=pot;}
 }
 int PotShown63=>jackpot63>=0&&jackpot63<6?jackpotPay63-jackpotShown63:RoundToInt(d.potCoin63);

 // ---- shells fly into the mouth and up the pipe
 struct Lift64{public Transform t;public float u,wait;public V from;}
 readonly Lift64[] lift63=new Lift64[40];
 void Lift63(int n){
  int left=Min(n,lift63.Length);float step=Clamp(1.5f/Max(1,left),.045f,.12f);int k=0;
  V hand=d.rooftop?eye:roomCam.transform.position+roomCam.transform.forward*.75f-V.up*.42f;
  for(int i=0;i<lift63.Length&&k<left;i++){ref Lift64 c=ref lift63[i];if(c.u>=0)continue;c.u=0;c.wait=k*step;c.from=hand+P((R63-.5f)*.4f,(R63-.5f)*.2f,(R63-.5f)*.25f);c.t.localScale=V.zero;c.t.gameObject.SetActive(true);k++;}
  Voice63("suck",.75f);
 }
 void Lift63Tick(float dt){
  V inlet=Intake63,foot=HutAt+P(1.52f,1.0f,0);
  for(int i=0;i<lift63.Length;i++){
   ref Lift64 c=ref lift63[i];if(c.u<0)continue;
   if(c.wait>0){c.wait-=dt;continue;}
   c.u+=dt;V at;float s=.155f;
   if(c.u<.34f){float u=c.u/.34f;at=V.Lerp(c.from,inlet,u*u*(3-2*u))+V.up*.38f*Sin(PI*u);s*=Smooth(u*4);}
   else{float t=c.u-.34f;at=foot+P(.03f*Sin(t*31+i),.15f+1.2f*t+7.5f*t*t,.03f*Cos(t*27+i));if(t<.06f)at=V.Lerp(inlet,at,t/.06f);if(at.y>7){c.u=-1;c.t.gameObject.SetActive(false);continue;}}
   c.t.position=at;c.t.localScale=V.one*s;c.t.Rotate(620*dt,310*dt,0);
  }
 }

 // ---- the flood on the shop floor
 struct Coin64{public Transform t;public V p,v,s,from;public float go;public bool still;public int hops;}
 readonly Coin64[] floor63=new Coin64[420],roofCoin63=new Coin64[36];readonly float[,] pile63=new float[24,24];
 int floorCoins63;float floorSweep63=-1,gush63,coinRain63;
 void Gush63(float dt,float rate,float force){
  gush63+=dt*rate;while(gush63>1){gush63--;
   int id=-1;for(int i=0;i<floor63.Length;i++)if(!floor63[i].t.gameObject.activeSelf){id=i;break;}if(id<0)return;
   ref Coin64 c=ref floor63[id];c.p=Mouth63+P((R63-.5f)*.95f,(R63-.5f)*.22f,.05f);float a=(R63-.5f)*1.5f,f=(.7f+2.3f*R63*R63+.5f*R63)*force;
   c.v=P(Sin(a)*f,1.5f+3.4f*R63*force,-Cos(a)*f);c.s=P(R63*1500-750,R63*400,R63*1500-750);c.still=false;c.hops=0;c.go=-1;c.t.localScale=V.one;c.t.gameObject.SetActive(true);floorCoins63++;}
 }
 void Floor63Tick(float dt){
  if(floorCoins63==0&&floorSweep63<0)return;
  dripAge63+=dt;if(dripAge63>3.2f&&jackpot63<0&&floorSweep63<0)SweepFloor63();
  if(floorSweep63>=0)floorSweep63+=dt;V origin=HutAt+P(-3,0,-4.6f);
  V goal=roomCam.transform.position+roomCam.transform.rotation*P(.62f,.42f,1.0f);
  for(int i=0;i<floor63.Length;i++){
   ref Coin64 c=ref floor63[i];if(!c.t.gameObject.activeSelf)continue;
   if(floorSweep63>=0){
    float u=Clamp01((floorSweep63-c.go)/.42f);if(u<=0)continue;
    c.t.position=V.Lerp(c.from,goal,u*u)+V.up*.9f*Sin(PI*u)*(1-u);c.t.localScale=V.one*(1-.72f*u);c.t.Rotate(800*dt,0,260*dt);
    if(u>=1){c.t.gameObject.SetActive(false);floorCoins63--;if(i%9==0)Voice63("ding",.16f,1.1f+.5f*R63);}
    continue;
   }
   if(c.still)continue;
   c.v.y-=11*dt;c.p+=c.v*dt;c.t.Rotate(c.s*dt);
   int a=(int)((c.p.x-origin.x)*4),b=(int)((c.p.z-origin.z)*4);bool on=a>=0&&b>=0&&a<24&&b<24;float ground=.034f+(on?pile63[a,b]:0);
   V off=c.p-roomCam.transform.position;if(off.sqrMagnitude<1.1f&&!d.rooftop){off.Normalize();c.p=roomCam.transform.position+off*1.05f;c.v+=off*2.2f;}
   if(c.p.z>HutAt.z-.60f&&c.v.z>0){c.p.z=HutAt.z-.60f;c.v.z*=-.4f;}
   if(c.p.y<ground&&c.v.y<0){c.p.y=ground;
    if(c.hops++<3&&c.v.y<-1){c.v=P(c.v.x*.62f,-c.v.y*.38f,c.v.z*.62f);c.s*=.6f;}
    else{c.still=true;if(on)pile63[a,b]+=.011f;c.t.localEulerAngles=P((R63-.5f)*16,R63*360,(R63-.5f)*16);}}
   c.t.position=c.p;
  }
  if(floorSweep63>1.7f){floorSweep63=-1;floorCoins63=0;foreach(var c in floor63)c.t.gameObject.SetActive(false);System.Array.Clear(pile63,0,pile63.Length);}
 }
 // small wins fall out of the mouth too, and tidy themselves away
 float dripAge63=99;
 void Drip63(int n){if(d.rooftop||riding||proof&&!film63&&!Arg63("-numa2"))return;gush63=0;Gush63(1,n+.01f,.55f);dripAge63=0;if(relayNear63>.15f)Voice63("pocket",.4f,1.1f);}
 void SweepFloor63(){if(floorSweep63>=0||floorCoins63==0)return;floorSweep63=0;for(int i=0;i<floor63.Length;i++)if(floor63[i].t.gameObject.activeSelf){floor63[i].go=.9f*R63;floor63[i].from=floor63[i].t.position;}}
 void Pop63Coins(V at,int n){for(int i=0;i<roofCoin63.Length&&n>0;i++){ref Coin64 c=ref roofCoin63[i];if(c.t.gameObject.activeSelf)continue;n--;c.p=at-V.forward*.5f;c.v=P((R63-.5f)*5,3+3*R63,-2-2*R63);c.s=P(900*R63,400,900*R63);c.go=1.1f;c.t.localScale=V.one;c.t.gameObject.SetActive(true);}}
 void RoofCoins63(float dt){for(int i=0;i<roofCoin63.Length;i++){ref Coin64 c=ref roofCoin63[i];if(!c.t.gameObject.activeSelf)continue;c.go-=dt;c.v.y-=13*dt;c.p+=c.v*dt;c.t.position=c.p;c.t.Rotate(c.s*dt);if(c.go<.25f)c.t.localScale=V.one*Max(.01f,c.go*4);if(c.go<=0)c.t.gameObject.SetActive(false);}}
 // what a jackpot does to the floor the player stands on
 void JackpotFloor63(float dt,float was){
  if(was<.95f&&jackpot63>=.95f)Voice63("coins",.95f);
  if(was<4.2f&&jackpot63>=4.2f)Voice63("coins",.6f,1.08f);
  if(jackpot63>.95f&&jackpot63<6.0f){
   float k=1-Clamp01((jackpot63-4.4f)/1.6f);
   if(!d.rooftop&&!AtDesk)Gush63(dt,112*k+4,.8f+.5f*k);
   if(AtDesk&&menu==Page.None){coinRain63+=dt*105*k;while(coinRain63>1){coinRain63--;Spill63(P((R63-.5f)*2.4f,2.1f,-.2f+.6f*R63),1.4f,3);}}
   jackpotShown63=RoundToInt(jackpotPay63*Smooth((jackpot63-.95f)/4.6f));
   int step=(int)((jackpot63-.95f)*13);if(step!=(int)((was-.95f)*13)&&jackpot63<5.4f)Voice63("ding",.22f,1+.011f*step);
  }
  if(was<6&&jackpot63>=6){jackpotShown63=jackpotPay63;Voice63("bell",.6f,1);}
  if(was<7.4f&&jackpot63>=7.4f){SweepFloor63();if(AtDesk&&prize<0)StartSweep63();}
 }

 // ---- sounds: one file per name in Resources/Voice63, so that any of them can be replaced
 readonly Dictionary<string,AudioClip> clips63=new Dictionary<string,AudioClip>();
 AudioClip Clip63(string name){
  if(clips63.TryGetValue(name,out var c))return c;c=OwnSound63.Load(name);if(!c)c=Resources.Load<AudioClip>("Voice63/"+name);
  if(!c)c=name=="nail"||name=="launch"?tap:name=="ding"||name=="pocket"||name=="pass"||name=="bell"?bell:name=="swallow"?pop:null;
  clips63[name]=c;return c;
 }
 bool film63;readonly System.Text.StringBuilder heard63=new System.Text.StringBuilder();float filmAt63;readonly Dictionary<AudioClip,string> cut63=new Dictionary<AudioClip,string>();
 void Hear63Note(AudioClip c,float volume,float pitch){if(!c)return;if(!cut63.TryGetValue(c,out var n)){n=cut63[c]="c"+cut63.Count;var s=new float[c.samples*c.channels];c.GetData(s,0);using(var w=new BinaryWriter(File.Create(Path.Combine(Folder,"Film",n+".f32")))){w.Write(c.frequency);w.Write(c.channels);foreach(float v in s)w.Write(v);}}heard63.Append(filmAt63.ToString("0.0000")+" "+n+" "+volume.ToString("0.000")+" "+pitch.ToString("0.000")+"\n");}
 void Voice63(string name,float volume,float pitch=1){
  if(muted||voices63==null||proof&&!film63)return;var c=Clip63(name);if(!c)return;
  float near=d.rooftop||WatchBig63?1:Pip63?Max(.55f,relayNear63):relayNear63;if(name=="heal"||name=="suck"||name=="jackpot"||name=="coins"||name=="ding"||name=="bell"||name=="reach3")near=Max(near,.8f);
  if(volume*near<.01f)return;if(film63){Hear63Note(c,volume*near,pitch);return;}var v=voices63[voice63++%voices63.Length];v.Stop();v.clip=c;v.volume=volume*near*Loud63;v.pitch=pitch;v.Play();
 }
 AudioSource roll63;float hush63=1;
 void RollSound63(){
  if(!roll63){roll63=gameObject.AddComponent<AudioSource>();roll63.loop=true;roll63.spatialBlend=0;roll63.clip=Clip63("roll");}
  float want=0,pitch=1;if(roll63.clip&&!muted&&!paused&&star63!=null&&star63.on&&star63.phase==3){float u=star63.u,near=d.rooftop||WatchBig63?1:Pip63?.7f:relayNear63;want=(star63.bowl==2?.8f:.45f)*near*(u>.6f?1-Smooth((u-.6f)/.28f):1);pitch=1.25f-.6f*u;}
  if(!movie&&music){float hush=jackpot63>=0&&jackpot63<6.5f?.12f:star63!=null&&star63.on&&star63.phase==3&&star63.bowl==2?Lerp(1,.06f,Smooth(star63.u*2.2f)):1;hush63=MoveTowards(hush63,hush,Time.deltaTime*(hush<hush63?1.6f:.35f));music.volume=d.music?d.volume*hush63:0;}
  roll63.volume=MoveTowards(roll63.volume,want*Loud63,Time.deltaTime*3);roll63.pitch=pitch;if(roll63.volume>0&&!roll63.isPlaying&&roll63.clip)roll63.Play();else if(roll63.volume<=0&&roll63.isPlaying)roll63.Stop();
 }

 // ---- the whole screen, and the little picture that comes up while you work
 void GuiCoins63(float strength){
  float t=jackpot63-1;int n=RoundToInt(70*strength);
  for(int i=0;i<n;i++){
   float seed=i*.618034f%1,own=Repeat(t*(.55f+.35f*(i*.37f%1))+i*.271f%1,1),x=W*seed+30*Sin(own*7+i),y=-40+(H+80)*own*own;float spin=Abs(Cos(t*9+i*1.7f)),s=22+14*(i*.53f%1);
   Pad(x-s*spin*.5f,y-s*.5f,Max(3,s*spin),s,"B35712",1,(int)(Max(3,s*spin)*.5f));Pad(x-s*spin*.39f,y-s*.39f,Max(2,s*spin*.78f),s*.78f,"FFCB33",1,(int)(Max(2,s*spin*.78f)*.5f));
  }
 }
 Texture2D wheel63tex;
 // a wheel of gold light that turns behind the number
 Texture2D Wheel63{get{if(wheel63tex)return wheel63tex;const int n=512;wheel63tex=new Texture2D(n,n,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};var px=new Color32[n*n];
  for(int y=0;y<n;y++)for(int x=0;x<n;x++){float u=(x+.5f)/n*2-1,v=(y+.5f)/n*2-1,r=Sqrt(u*u+v*v),a=Atan2(v,u)*18/(2*PI),ray=Smooth((Abs(Repeat(a,1)-.5f)-.20f)*Max(3,r*26)+.5f);px[x+n*y]=new Color(1,.86f-.12f*r,.34f,ray*(1-Smooth((r-.35f)/.62f)));}
  wheel63tex.SetPixels32(px);wheel63tex.Apply(false,true);return wheel63tex;}}
 void BigWin63(){
  if(jackpot63<0)return;float j=jackpot63;
  if(j<.95f){Pad(0,0,W,H,"000000",.55f*Smooth(j/.3f),0);return;}
  float flash=d.calm63?0:Clamp01(1-(j-.95f)/.35f);if(flash>0)Pad(0,0,W,H,"FFF3C8",flash*.85f,0);
  if(!d.calm63)GuiCoins63(Clamp01((j-1)*2)*(1-Clamp01((j-5.6f)/1.2f))*(WatchBig63||d.rooftop?1:.3f));
  float show=Clamp01((j-1.0f)*5)*(1-Clamp01((j-7.4f)/.5f));if(show<=0)return;
  float size=WatchBig63||d.rooftop?1:.72f,pop=size*(1+.35f*Exp(-(j-1)*7)*Cos((j-1)*16)),w=760*pop,h=204*pop,x=W/2-w/2,y=(size<1?H*.17f:H*.24f+50)-h/2;
  if(!d.calm63&&!AtDesk){float r=(WatchBig63||d.rooftop?1500:900)*(1-.4f*Exp(-(j-1)*6));PatchAt(Wheel63,new Rect(W/2-r/2,y+h/2-r/2,r,r),j*26,(WatchBig63||d.rooftop?.40f:.30f)*show);}
  float beat=j<5.6f?.5f+.5f*Sin(j*22):1;Pad(x-9,y-9,w+18,h+18,beat>.5f?"FFD54A":"FFF3B0",show,32);Pad(x,y,w,h,"A3160F",show,26);Pad(x+8,y+8,w-16,h-16,"C4241A",show*.8f,20);if(show<.6f)return;
  // the letters come down one by one like a stamp
  string[] big=full63?new[]{"超","大","当","た","り"}:new[]{"大","当","た","り"};
  for(int i=0;i<big.Length;i++){float a=j-1.05f-.13f*i;if(a<0)break;float s=1+1.5f*Exp(-a*15)+.05f*Sin(j*9-i*.7f)*(d.calm63?0:1);Swell63(big[i],W/2+(i-(big.Length-1)*.5f)*92*size,y+48*size,64*s*size,54,i==0&&full63?"FFFFFF":"FFE98A");}
  float far=jackpotPay63>0?jackpotShown63/(float)jackpotPay63:1,grow=(58+26*far+(j<5.6f&&!d.calm63?3*Sin(j*40):0)+(j>6?16*Exp(-(j-6)*8):0))*size;
  Swell63("+"+jackpotShown63.ToString("N0"),W/2+3,y+136*size+4,grow,68,"4A0A06");Swell63("+"+jackpotShown63.ToString("N0"),W/2,y+136*size,grow,68,"FFFFFF");
 }
 void Reach63Band(float x,float y,float w,float scale){
  if(callAge63>1.7f||jackpot63>=0)return;float t=callAge63,a=Clamp01(t*8)*(1-Clamp01((t-1.35f)/.35f)),slide=(1-Smooth(t/.18f))*w*.5f;
  float h=(callLevel63==3?96:66)*scale;Pad(x,y-h/2,w,h,callLevel63==3?"B3160E":"15524C",.92f*a,0);Pad(x,y-h/2-5*scale,w,3*scale,"FFD54A",a,0);Pad(x,y+h/2+2*scale,w,3*scale,"FFD54A",a,0);
  if(a>.5f)Txt(call63,x+slide,y-h/2,w,h,Max(8,RoundToInt((callLevel63==3?58:38)*scale)),callLevel63==3?"FFE98A":Paper);
 }
 void Numa63Page(){
  if(!d.rooftop)PrintAt(bigPicture63,new Rect(0,0,W,H));
  bool tense=reach63==2&&star63!=null&&star63.phase==3&&star63.hope;float dim=tense?Smooth((star63.u-.42f)/.3f):0;
  if(dim>0){Pad(0,0,W,H*.13f,"000000",.8f*dim,0);Pad(0,H*.87f,W,H*.13f,"000000",.8f*dim,0);}
  if(dim<.5f&&jackpot63<0){
   PatchAt(ticketBlue,new Rect(W/2-205,14,410,72));Txt("沼に貯まった賞金",W/2-200,18,400,26,16,Sun);Txt(RoundToInt(d.potCoin63).ToString("N0")+" コイン",W/2-200,41,400,42,27,Paper);
   float full=Tilt63;Pad(W/2-150,94,300,16,"102B2C",.85f,8);if(full>.02f)Pad(W/2-147,97,294*full,10,full>=1?"FF5A3C":"FFCB33",1,5);
   Pad(W/2-150+300*Lean63Start,92,3,20,"FFFFFF",.9f,0);
   if(full>=1||d.returns63<12||full<Lean63Start){Pad(W/2-300,115,600,27,"102B2C",.72f,6);Txt(full>=1?"台が傾ききった！　次に三段目へ行けば、必ず入る":full<Lean63Start?"台はまだまっすぐ。玉が白い線まで貯まると、福の穴に入りはじめる":"玉が貯まるほど台が傾き、福の穴に入りやすくなる",W/2-300,114,600,28,15,full>=1?Sun:Paper);}
   PatchAt(ticketBlue,new Rect(24,14,230,58));Txt(d.queue63>0?"玉　あと "+d.queue63+" 個":"玉はありません",24,14,230,58,18,Paper);
   if(d.queue63==0&&rolls63.Count==0&&jackpot63<0){Pad(W/2-280,H-140,560,46,"102B2C",.8f,8);Txt("空カプセルを屋上へ送ると、ここを玉になって落ちていく",W/2-280,H-140,560,46,17,Paper);}
  }
  Reach63Band(0,H*.42f,W,1);BigWin63();
  if(dim<.5f&&(jackpot63<0||jackpot63>6)){if(Loose>0&&Btn("殻 "+Loose+" 個を送る",W/2-276,H-76,270,52,true,true)){Stow();SendShells63();}if(Btn("お店に戻る　E",Loose>0?W/2+6:W/2-135,H-76,270,52))Show(Page.None);}
 }
 void Pip63Draw(){
  if(!Pip63){pipOpen63=0;return;}pipOpen63=Min(1,pipOpen63+Time.deltaTime*(Event.current.type==EventType.Repaint?5:0));
  bool high=reach63==2||jackpot63>=0;float w=(high?404:292)*Smooth(pipOpen63),h=w*.75f,x=22,y=AtDesk?memory63>=0&&prize>=0?178:84:H-h-96;if(w<20)return;
  bool blink=high&&(int)(Time.time*6)%2==0;Pad(x-8,y-8,w+16,h+16,blink?"FFD54A":"7A2A1A",1,14);PrintAt(tvPicture63,new Rect(x,y,w,h));
  if(pipOpen63<1)return;Reach63Band(x,y+h*.45f,w,.62f);
  Pad(x,y+h-28,w,28,"102B2C",.82f,0);Txt(jackpot63>=0?"屋上中継　大当たり！":"屋上中継　　賞金 "+PotShown63.ToString("N0"),x+8,y+h-28,w-100,28,15,Sun,true);Txt("T  大きく",x+w-94,y+h-28,88,28,14,Paper);
 }
 // standing in front of it on the roof
 void Roof63Hud(){
  if(!trial)return;V gap=numa.position-eye;gap.y=0;float far=gap.magnitude;
  if(far<17&&jackpot63<0){PatchAt(ticketBlue,new Rect(W/2-205,14,410,72));Txt("沼に貯まった賞金",W/2-200,18,400,26,16,Sun);Txt(RoundToInt(d.potCoin63).ToString("N0")+" コイン",W/2-200,41,400,42,27,Paper);float full=Tilt63;Pad(W/2-150,94,300,16,"102B2C",.85f,8);if(full>.02f)Pad(W/2-147,97,294*full,10,full>=1?"FF5A3C":"FFCB33",1,5);}
  if(far<26)Reach63Band(0,H*.42f,W,1);if(jackpot63>=0&&far<26)BigWin63();
 }
 // the little board by the counter counts down what is left on this floor
 TextMesh leftText63;int leftShown63=-1;
 void LeftSign63(){
  if(!leftText63){
   Transform label=null;foreach(var t in still.GetComponentsInChildren<Transform>(true))if(t.name=="残数")label=t;if(!label)return;
   label.localPosition+=V.up*.082f;label.localScale=V.one*.62f;Word(still,"0",pc+P(0,-.028f,-.061f),.112f,"96FFE7");foreach(Transform t in still)if(t.name=="0"&&(t.localPosition-pc).magnitude<.1f)leftText63=t.GetComponent<TextMesh>();if(!leftText63)return;
  }
  int left=d.finish||Restored&&!d.rooftop?0:Min(9999,Needed);if(left==leftShown63)return;leftShown63=left;leftText63.text=left==0?"済":left.ToString();float size=.112f*(left>999?.62f:left>99?.8f:1);leftText63.characterSize=size/5.8f;
 }
 float pipOpen63;
 void SendShells63(){int n=d.stored;if(n==0)return;Lift63(n);d.returns63++;if(d.returns63==1){d.dryReach63=99;wake63=0;launch63=2.4f;Voice63("wake",.9f);}Send63(n);Tell("殻 "+n+" 個を屋上へ　＋"+sendPaid63.ToString("N0")+" コイン");}
}
