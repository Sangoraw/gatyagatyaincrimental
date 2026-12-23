using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using V2=UnityEngine.Vector2;
using Q=UnityEngine.Quaternion;
// The first half of the contraption: down the wooden bars, over the bamboo tipper, which knocks over a row of dominoes, which
// drops the signal. How the empties get to the bars is in Inlet66.
public partial class PeelStudio {
 // ---------------------------------------------------------------- where things are
 const float HeadA=112,HeadR=1.72f,Key0=91,KeyStep=6,RailA=41,TipA=49,TipY=1.0f,DomR=1.765f,DomH=.145f,DomPace=.044f,ThrowA=23;
 const int Keys=7,Doms=35;
 static float KeyA(int i)=>Key0-KeyStep*i;static float KeyY(int i)=>1.42f-.06f*i;static float DomA(int i)=>38.6f-2.72f*i;
 // the first two parts of the way: hopping from bar to bar, and through the tipper
 V Stairs64(float u){
  float s=Min(6.9999f,u*Keys);int k=(int)s;float f=s-k;V At(int i)=>i==0?Slide66(1):Ring64(KeyA(i-1),RailR,KeyY(i-1)+CapR);V a=At(k),b=At(k+1);
  if(k==0){float r=Clamp01(f/.62f),q=Clamp01((f-.62f)/.38f);V lip=Ring64(KeyA(0)+4.2f,RailR,KeyY(0)+CapR+.075f);return f<.62f?V.Lerp(a,lip,r*r*.55f+.45f*r):P(Lerp(lip.x,b.x,q),Lerp(lip.y,b.y,q*q),Lerp(lip.z,b.z,q));}
  V on=V.Lerp(Ring64(Lerp(KeyA(k-1),KeyA(k),f),RailR),V.zero,0);return P(on.x,Lerp(a.y,b.y,f)+.085f*4*f*(1-f),on.z);
 }
 const float TipLand=.147f,TipOff=.46f;
 float Tip64(float t)=>t<TipLand?-12:t<.27f?Lerp(-12,20,Smooth((t-TipLand)/.12f)):t<TipOff?20:t<.555f?Lerp(20,-12,Pow((t-TipOff)/.095f,2)):-12-3.5f*Exp(-(t-.555f)*16)*Cos((t-.555f)*70);
 V Tipper64(float u){
  float t=u*part64[1];V land=Ring64(TipA,RailR,TipY)+Along64(TipA,-.06f,-12);
  if(t<TipLand){float f=t/TipLand;V a=Ring64(KeyA(Keys-1),RailR,KeyY(Keys-1)+CapR);return V.Lerp(a,land,f)+V.up*.045f*4*f*(1-f);}
  float q=Clamp01((t-.20f)/(TipOff-.20f));return Ring64(TipA,RailR,TipY)+Along64(TipA,-.06f-.17f*q*q,Tip64(t));
 }
 // x along the trough (to the right is positive), leaning by "lean" degrees
 V Along64(float a,float x,float lean){float r=a*Deg2Rad;return P(Cos(r),0,Sin(r))*(x*Cos(lean*Deg2Rad))+V.up*(x*Sin(lean*Deg2Rad));}

 // ---------------------------------------------------------------- what stands still, once for every floor
 void Start64Still(Transform p){
  Material red=red64,gold=gold64,cream=cream64,wood=wood64;
  Inlet66Still(p);
  for(int s=-1;s<=1;s+=2){int q=s;Tube64(p,wood,v=>Ring64(Lerp(Key0+3,KeyA(Keys-1)-2.6f,v),RailR+q*.085f,Lerp(KeyY(0)+.03f,KeyY(Keys-1)-.026f,v)-.036f),26,.016f,V.up);}
  foreach(int i in new[]{0,3,6}){float a=KeyA(i)+(i==0?1.5f:0),y=KeyY(i)-.05f;V m=Ring64(a,RailR);Cyl(p,red,m.x,(y+WallH)/2,m.z,.018f,y-WallH);Box(p,red,m.x,y,m.z,.026f,.024f,.20f).localEulerAngles=P(0,-a,0);}
  // the tipper's stand, and the stone its tail comes down on
  {var g=Group(p,"Tipper stand",Ring64(TipA,RailR));g.localEulerAngles=P(0,-TipA,0);for(int s=-1;s<=1;s+=2){Box(g,wood,0,(TipY-.03f+WallH)/2,s*.155f,.045f,TipY+.03f-WallH,.028f);}Cyl(g,gold,0,TipY-.015f,0,.012f,.36f,true);
   Material stone=Own64("8C8F86",.2f);Ball(g,stone,.105f,WallH+.20f,0,.075f,.235f,.095f);Ball(g,stone,.06f,WallH+.02f,.05f,.10f,.05f,.08f);}
  // the signal's post
  {var g=Group(p,"Signal post",Ring64(-72,1.72f));g.localEulerAngles=P(0,30,0);Cyl(g,cream,0,1.05f,0,.024f,1.25f);for(int i=0;i<3;i++)Cyl(g,red,0,.62f+.34f*i,0,.0255f,.13f);Cyl(g,gold,0,.46f,0,.06f,.04f);Ball(g,gold,0,1.70f,0,.036f);
   Round(g,red,0,1.03f,-.035f,.17f,.36f,.03f,.03f);Round(g,cream,0,1.03f,-.055f,.14f,.33f,.02f,.03f);Word(g,"出\n発",P(0,1.03f,-.069f),.115f,"A62A19");}
  // the button under the last domino
  V last=Ring64(DomA(Doms-1)-3.6f,DomR,WallH);Cyl(p,gold,last.x,last.y+.008f,last.z,.045f,.016f);Ball(p,red,last.x,last.y+.018f,last.z,.032f,.016f);
 }

 // ---------------------------------------------------------------- what moves
 Transform trough64,arm64;readonly Transform[] key64=new Transform[Keys],dom64=new Transform[Doms];Material go64,stop64;
 readonly float[] keyAge64=new float[Keys];
 Mesh Shell64(int side,bool inside){return Grid(40,14,(u,t)=>{float a=2*PI*u,b=t*PI/2;return P(Sin(a)*Cos(b),side*Sin(b),-Cos(a)*Cos(b));},side>0!=inside);}
 void Start64Make(){
  Material red=red64,gold=gold64,cream=cream64,wood=wood64;
  Inlet66Make();
  // the bars
  string[] ink={"E8433A","F28A2E","F2C230","5DB55A","35A0C8","4F6FD0","A062C4"};for(int i=0;i<Keys;i++){var k=key64[i]=Group(rig64,"Bar",Ring64(KeyA(i),RailR,KeyY(i)));k.localEulerAngles=P(0,-KeyA(i),0);Material m=Own64(ink[i],.55f);Box(k,m,0,-.011f,0,.128f,.022f,.29f-.012f*i);for(int s=-1;s<=1;s+=2)Ball(k,gold,0,.002f,s*.105f,.011f,.007f);keyAge64[i]=99;}
  // half a bamboo, on its axle
  trough64=Group(rig64,"Tipper",Ring64(TipA,RailR,TipY));var bamboo=Own64("8FA94A",.4f);var core=Own64("D9CF94",.3f);{var g=Group(trough64,"parts");
   Form(g,Grid(16,10,(u,v)=>{float a=PI*u;return P(Lerp(-.215f,.125f,v),-.128f*Sin(a),.128f*Cos(a));}),core,V.zero,V.one);Form(g,Grid(16,10,(u,v)=>{float a=PI*u;return P(Lerp(-.215f,.125f,v),-.140f*Sin(a),.140f*Cos(a));},true),bamboo,V.zero,V.one);
   for(int s=-1;s<=1;s+=2)Box(g,core,-.045f,0,s*.134f,.34f,.008f,.013f);foreach(float x in new[]{-.09f,.055f})Form(g,Grid(16,3,(u,v)=>{float a=PI*u,q=.140f+.010f*Sin(PI*v);return P(x+Lerp(-.012f,.012f,v),-q*Sin(a),q*Cos(a));},true),wood,V.zero,V.one);Form(g,drum,bamboo,P(.125f,-.03f,0),P(.21f,.010f,.24f)).localEulerAngles=P(0,0,90);}
  // dominoes round the front of the wall
  Material[] tile={Own64("F6EBD0",.5f),Own64("D8412F",.55f),Own64("2F86B8",.55f),Own64("F0B93A",.55f),Own64("4FA567",.55f)};
  for(int i=0;i<Doms;i++){var t=dom64[i]=Group(rig64,"Domino",Ring64(DomA(i)-.45f,DomR,WallH));t.localEulerAngles=P(0,-DomA(i),0);Box(t,tile[i%5],.014f,DomH/2,0,.027f,DomH,.088f);}
  // the arm of the signal
  arm64=Group(rig64,"Signal arm",Ring64(-72,1.72f,1.50f));arm64.localEulerAngles=P(0,30,0);{var g=Group(arm64,"arm");go64=new Material(Paint("52FF9A",0,3));stop64=new Material(Paint("FF4A32",0,3));Round(g,red,-.215f,0,-.045f,.36f,.085f,.022f,.02f);Box(g,cream,-.31f,0,-.060f,.035f,.082f,.006f);Ball(g,stop64,.075f,.045f,-.05f,.036f,.036f,.018f);Ball(g,go64,.075f,-.045f,-.05f,.036f,.036f,.018f);Cyl(g,gold,0,0,-.045f,.026f,.05f,true);}
 }

 // ---------------------------------------------------------------- putting them in
 float clock64;bool trip64,going64;float share64,depart64=99,domAt64=-99,domUp64=-1,domRest64;int tossed64,paid64,domRung64;float tipAt64=-99;
 void Reset64Start(){trip64=going64=false;depart64=99;share64=0;tossed64=paid64=0;domAt64=tipAt64=-99;domUp64=-1;for(int i=0;i<who66.Length;i++)who66[i]=-1;StopWatch66();mix66=0;}
 // one capsule leaves the hand
 void Drop64(float wait){
  if(d.stored<1)return;
  if(!trip64){trip64=true;tossed64=paid64=0;share64=0;d.returns63++;if(d.returns63==1){d.dryReach63=99;firstUp64=false;}}
  string s=d.empty64??"";int tone=s.Length>0?Clamp(s[0]-'0',0,6):(int)(R63*5.99f);d.empty64=s.Length>1?s.Substring(1):"";
  V hand=d.rooftop?Ring64(ThrowA,3.3f,1.4f):rig64.InverseTransformPoint(roomCam.ViewportToWorldPoint(P(.24f,.20f,.75f)));int id=Cap64New(tone);
  if(id<0){int q=line64.Count>0?line64[line64.Count-1]:0;cap64[q].load++;}
  else{ref Cap64 c=ref cap64[id];c.way=Way64.Air;c.wait=wait;c.from=hand+P((R63-.5f)*.24f,(R63-.5f)*.12f,(R63-.5f)*.18f);c.side=.38f+.30f*R63;}
  way64++;d.sent64++;d.stored--;d.queue63++;tossed64++;share64+=.12f*Shell63Worth;int pay=(int)share64;share64-=pay;if(d.stored==0&&paid64+pay<1)pay=1;
  paid64+=pay;d.coins+=pay;d.board63+=pay;sendPaid63=paid64;lastSend63=tossed64;sendAge63=0;dirty=true;
  if(d.stored==0){trip64=false;Save();Tell("空カプセル "+tossed64+" 個、屋上へ！　＋"+paid64.ToString("N0")+" コイン");}
 }
 int Cap64New(int tone){
  for(int i=0;i<cap64.Length;i++){ref Cap64 c=ref cap64[i];if(c.way!=Way64.Off)continue;
   c.load=1;c.tone=tone;c.u=c.wait=c.age=0;c.deck=d.floor;c.mesh.sharedMesh=tone==6?goldBall64:ballMesh63[tone];c.t.localScale=V.zero;c.t.gameObject.SetActive(true);line64.Add(i);c.seat=Seat66(i);return i;}
  return -1;
 }
 // the whole armful is tipped into the box
 void SendShells63(){Stow();int n=d.stored;if(n==0)return;Rig64Sound("suck",.12f,1.5f);float step=Clamp(1.5f/n,.025f,.075f);for(int i=0;i<n;i++)Drop64(i*step);}
 // when the first lies at the hole a whistle blows, and they set out
 void Depart64(float dt){
  depart64+=dt;if(line64.Count==0){going64=false;return;}if(going64)return;
  int id=who66[0];if(id>=0&&cap64[id].way==Way64.Wait){going64=true;depart64=0;Rig64Sound("fue",.26f,1);}
 }
 // a and b: how long this capsule has been under way, before and now
 void Meet64Start(float a,float b,int tone){
  bool At(float t)=>a<t&&b>=t;int[] scale={0,2,4,7,9,12,14};
  for(int i=0;i<Keys;i++)if(At((i+1)*part64[0]/Keys)){keyAge64[i]=0;int[] fall={21,19,16,14,12,9,7};Rig64Sound("mokkin",.36f,Pow(2,(fall[i]-5+(tone%2==0?0:-5))/12f));}
  if(At(from64[1]))tipAt64=gear64-(b-from64[1]);
  if(At(from64[1]+TipLand))Rig64Sound("nail",.24f,.75f);
  if(At(from64[1]+.555f))Rig64Sound("kakon",.50f,.97f+.06f*R63);
  if(At(from64[1]+.27f)&&domAt64<0){domAt64=gear64;domRung64=0;domUp64=-1;}
 }
 // the dominoes stand up again when nothing more is coming; a click for each on the way down
 void Domino64(float dt){
  if(domAt64<0)return;float t=gear64-domAt64;
  if(domUp64<0){
   int n=Clamp((int)(t/DomPace),0,Doms);for(;domRung64<n;domRung64++){if(domRung64%2==0)Rig64Sound("domino",.20f,.85f+.012f*domRung64+.06f*R63);if(domRung64==Doms-1){Rig64Sound("gatan",.40f,1);Rig64Sound("ding",.30f,1.5f);}}
   bool near=line64.Count>0;if(!near)foreach(var c in cap64)if(c.way==Way64.Air||c.way==Way64.Wait||c.way==Way64.Run&&gear64-c.go<from64[4]){near=true;break;}
   domRest64=near?0:domRest64+dt;if(domRest64>.8f&&domRung64>=Doms){domUp64=0;domRest64=0;}
  }else{domUp64+=dt;if(domUp64>Doms*.022f+.35f){domAt64=-99;domUp64=-1;}}
 }
 float Fallen64(int i){
  if(domAt64<0)return 0;float end=i==Doms-1?86:68;if(domUp64>=0){float u=Clamp01((domUp64-(Doms-1-i)*.022f)/.30f);return end*(1-Smooth(u))-9*Sin(PI*Clamp01((u-.6f)/.4f))*(u>.6f?1:0);}
  float t=(gear64-domAt64-i*DomPace)/.17f;return t<=0?0:end*Pow(Clamp01(t),1.6f);
 }
 float Go64=>domAt64<0||domUp64>=0?0:Clamp01((gear64-domAt64-Doms*DomPace)/.16f);
 float arm64Now,armV64;

 void Start64Look(float dt){
  clock64+=dt;Inlet66Look(dt);
  // bars, tipper, dominoes, signal
  for(int i=0;i<Keys;i++){if(keyAge64[i]>2)continue;keyAge64[i]+=dt;V at=Ring64(KeyA(i),RailR,KeyY(i));key64[i].localPosition=at-V.up*.020f*Exp(-keyAge64[i]*13)*Cos(keyAge64[i]*30);key64[i].localScale=V.one*(1+.10f*Exp(-keyAge64[i]*11));}
  trough64.localEulerAngles=P(0,-TipA,Tip64(gear64-tipAt64));
  if(domAt64>=0||dom64[0].localEulerAngles.z>.1f)for(int i=0;i<Doms;i++)dom64[i].localEulerAngles=P(0,-DomA(i),Fallen64(i));
  armV64+=((Go64-arm64Now)*170-13*armV64)*dt;arm64Now+=armV64*dt;arm64.GetChild(0).localEulerAngles=P(0,0,46*arm64Now);bool go=Go64>.5f;go64.SetColor("_Tint",C(go?"6BFFA6":"1E4A34"));stop64.SetColor("_Tint",C(go?"4A1A14":"FF4A32"));
 }
}
