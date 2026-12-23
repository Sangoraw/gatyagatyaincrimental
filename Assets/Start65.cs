using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using V2=UnityEngine.Vector2;
using Q=UnityEngine.Quaternion;
// The first half of the contraption, and the fun of putting capsules in. A station master shaped like a capsule waits with his
// mouth open; the empties are thrown to him one by one. When he has them all he blows his whistle, and off they go: down the
// wooden bars, over the bamboo tipper, which knocks over a row of dominoes, which drops the signal.
public partial class PeelStudio {
 // ---------------------------------------------------------------- where things are
 const float HeadA=104,HeadR=1.70f,NeckY=1.93f,HeadUp=.45f,HeadSize=.33f,Key0=91,KeyStep=6,RailA=41,TipA=49,TipY=1.0f,DomR=1.765f,DomH=.145f,DomPace=.044f,ThrowA=52;
 const int Keys=7,Doms=35;
 static float KeyA(int i)=>Key0-KeyStep*i;static float KeyY(int i)=>1.42f-.06f*i;static float DomA(int i)=>38.6f-2.72f*i;
 V Mouth64=>Rig64Point(Ring64(HeadA,HeadR,NeckY+HeadUp));
 V Tank64(int i){int layer=i/3,k=i%3;float a=(-90+120*k+60*layer)*Deg2Rad;return Ring64(HeadA,HeadR,1.61f+.185f*layer)+Q.Euler(0,-HeadA,0)*P(.142f*Sin(a),0,-.142f*Cos(a));}
 // the first two parts of the way: hopping from bar to bar, and through the tipper
 V Stairs64(float u){
  float s=Min(6.9999f,u*Keys);int k=(int)s;float f=s-k;V At(int i)=>i==0?Tank64(0):Ring64(KeyA(i-1),RailR,KeyY(i-1)+CapR);V a=At(k),b=At(k+1);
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
  // the glass he stands on
  var c=Group(p,"Tank",Ring64(HeadA,HeadR));c.localEulerAngles=P(0,-14,0);
  Cyl(c,red,0,.95f,0,.065f,1.03f);Cyl(c,gold,0,.47f,0,.13f,.05f);Cyl(c,red,0,1.455f,0,.255f,.06f);Cyl(c,gold,0,1.488f,0,.275f,.025f);Cyl(c,glass64,0,1.69f,0,.262f,.38f);Cyl(c,gold,0,1.895f,0,.275f,.03f);Cyl(c,red,0,1.918f,0,.235f,.02f);
  for(int i=0;i<4;i++){float a=(45+90*i)*Deg2Rad;Cyl(c,gold,.265f*Sin(a),1.69f,.265f*Cos(a),.011f,.40f);}
  Round(c,red,0,1.135f,-.085f,.60f,.40f,.04f,.07f);Round(c,cream,0,1.135f,-.112f,.54f,.34f,.025f,.06f);Word(c,"▲ 投げる",P(0,1.215f,-.128f),.092f,"A62A19");Word(c,"5回つづけて 金1個",P(0,1.005f,-.128f),.050f,"A62A19");
  // the little slide out of it, the bars' rails and legs
  V lip=Ring64(KeyA(0)+4.2f,RailR,KeyY(0)+CapR+.075f);V from=Tank64(0);Track64(p,gold,v=>V.Lerp(from,lip,v),v=>V.down,6,V.up);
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
 Transform neck64,face64,jaw64,trough64,arm64;readonly Transform[] key64=new Transform[Keys],dom64=new Transform[Doms],pupil64=new Transform[2],eye64=new Transform[2];readonly Material[] nice64Lamp=new Material[5];Material go64,stop64;
 readonly float[] keyAge64=new float[Keys];
 Mesh Shell64(int side,bool inside){return Grid(40,14,(u,t)=>{float a=2*PI*u,b=t*PI/2;return P(Sin(a)*Cos(b),side*Sin(b),-Cos(a)*Cos(b));},side>0!=inside);}
 void Start64Make(){
  Material red=red64,gold=gold64,cream=cream64,wood=wood64,dark=Paint("1B1416",.9f),white=Own64("FFFFFF",.9f),mouth=Own64("7A1F2A",.25f),pink=Own64("F58FA0",.35f);
  // the station master: a capsule on a spring; what he wears and how old he is on each floor is in Master65
  red65=Own64("B32A1C");cream65=Own64("FFE6AE",.45f);gold65=Own64("EBAA36",.85f);
  neck64=Group(rig64,"駅長",Ring64(HeadA,HeadR,NeckY));Tube64(neck64,gold65,v=>P(.10f*Sin(v*7.4f*PI),.13f*v,-.10f*Cos(v*7.4f*PI)),70,.013f,V.up);
  face64=Group(neck64,"Face",P(0,HeadUp,0));var f=face64;const float r=HeadSize;
  Form(f,Shell64(-1,false),cream65,V.zero,V.one*r);Form(f,Shell64(-1,true),mouth,V.zero,V.one*r*.93f);Rim(f,gold65,r*.985f,0,.018f);
  Ball(f,pink,0,-.11f,-.10f,.15f,.045f,.17f);for(int s=-1;s<=1;s+=2)Ball(f,pink,.235f*s,-.105f,-.20f,.062f,.045f,.04f);
  jaw64=Group(f,"Lid",P(0,.012f,r*.92f));var j=Group(jaw64,"Lid parts",P(0,0,-r*.92f));
  Form(j,Shell64(1,false),red65,V.zero,V.one*r);Form(j,Shell64(1,true),mouth,V.zero,V.one*r*.93f);Rim(j,gold65,r*.985f,0,.016f);
  for(int k=0;k<2;k++){float s=k*2-1;var e=eye64[k]=Group(j,"Eye",P(.118f*s,.175f,-.245f));Ball(e,white,0,0,0,.092f,.100f,.060f);pupil64[k]=Group(e,"Pupil",P(0,0,-.05f));Ball(pupil64[k],dark,0,0,0,.046f,.054f,.020f);Ball(pupil64[k],Paint("FFFFFF",0,3),.015f,.021f,-.017f,.012f);}
  Make65(f,j);
  for(int i=0;i<5;i++){nice64Lamp[i]=new Material(Paint("FFE7A0",0,3));}
  {var c=Group(rig64,"Five lamps",Ring64(HeadA,HeadR));c.localEulerAngles=P(0,-14,0);for(int i=0;i<5;i++)Ball(c,nice64Lamp[i],(i-2)*.095f,1.108f,-.130f,.030f,.030f,.014f);}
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

 // ---------------------------------------------------------------- throwing
 float clock64;bool trip64,going64,throwing64,hinted64;float chomp64=99,idle64,hold64,pour64,share64,open64,gulp64,depart64=99,nod64,nodV64,sway64,domAt64=-99,domUp64=-1,domRest64;int tossed64,paid64,domRung64,tipRung64;float tipAt64=-99;
 string say64="";float sayAge64=99;bool sayBig64,sayGold64;
 void Say64(string s,bool big=false,bool golden=false){say64=s;sayAge64=0;sayBig64=big;sayGold64=golden;}
 void Reset64Start(){trip64=going64=throwing64=false;chomp64=idle64=depart64=sayAge64=99;Reset65();hold64=pour64=share64=0;tossed64=paid64=0;domAt64=tipAt64=-99;domUp64=-1;}
 bool Aim64{get{var c=roomCam.transform;V to=Mouth64-c.position;float f=V.Dot(to,c.forward);return f>.3f&&(to-c.forward*f).magnitude<.36f;}}
 // one capsule leaves the hand
 void Throw64(bool pouring,float wait=0){
  Stow();if(d.stored<1)return;
  if(!trip64){trip64=true;tossed64=paid64=0;share64=0;d.returns63++;if(d.returns63==1){d.dryReach63=99;firstUp64=false;}}
  string s=d.empty64??"";int tone=s.Length>0?Clamp(s[0]-'0',0,6):(int)(R63*5.99f);d.empty64=s.Length>1?s.Substring(1):"";
  bool aimed=!pouring&&!d.rooftop&&Aim64;V hand=d.rooftop?Ring64(ThrowA,3.0f,1.4f):rig64.InverseTransformPoint(roomCam.ViewportToWorldPoint(P(.24f,.20f,.75f)));
  int id=Cap64New(tone);
  if(id<0){int q=line64.Count>0?line64[line64.Count-1]:0;cap64[q].load++;}
  else{ref Cap64 c=ref cap64[id];c.way=Way64.Air;c.wait=wait;c.from=hand+(pouring?P((R63-.5f)*.22f,(R63-.5f)*.12f,(R63-.5f)*.15f):V.zero);c.pour=pouring;c.aimed=aimed;c.side=aimed?0:(R63>.5f?1:-1)*(.10f+.10f*R63);}
  way64++;d.sent64++;d.stored--;d.queue63++;tossed64++;share64+=.12f*Shell63Worth;int pay=(int)share64;share64-=pay;if(d.stored==0&&paid64+pay<1)pay=1;
  paid64+=pay;d.coins+=pay;d.board63+=pay;sendPaid63=paid64;lastSend63=tossed64;sendAge63=0;dirty=true;idle64=0;Rig64Sound("suck",.10f,2.1f+.3f*R63);
  if(d.stored==0){trip64=false;Save();Tell("空カプセル "+tossed64+" 個、屋上へ！　＋"+paid64.ToString("N0")+" コイン");}
 }
 int Cap64New(int tone){
  for(int i=0;i<cap64.Length;i++){ref Cap64 c=ref cap64[i];if(c.way!=Way64.Off)continue;
   c.load=1;c.tone=tone;c.u=c.wait=0;c.stage=0;c.deck=d.floor;c.pour=true;c.aimed=false;c.mesh.sharedMesh=tone==6?goldBall64:ballMesh63[tone];c.t.localScale=V.zero;c.t.gameObject.SetActive(true);line64.Add(i);return i;}
  return -1;
 }
 // everything at once, one after another
 void SendShells63(){Stow();int n=d.stored;if(n==0)return;float step=Clamp(1.4f/n,.028f,.10f);for(int i=0;i<n;i++)Throw64(true,i*step);}
 bool Throw64Input(float dt){
  bool down=Input.GetMouseButtonDown(0)||Input.GetKeyDown(KeyCode.E),held=Input.GetMouseButton(0)||Input.GetKey(KeyCode.E);
  if(down){Throw64(false);throwing64=true;hold64=pour64=0;return true;}
  if(!held){throwing64=false;return false;}
  if(!throwing64)return false;
  hold64+=dt;if(hold64>.40f){pour64+=dt*Lerp(5,16,Clamp01((hold64-.4f)/1.4f));while(pour64>=1&&Loose>0){pour64--;Throw64(true);}}
  return true;
 }
 // it reached his mouth, or his cap
 void Catch64(ref Cap64 c){
  if(c.stage==0&&!c.pour&&!(c.aimed&&chomp64>.24f)){c.stage=1;c.u=0;c.from=c.last;nodV64+=5;d.nice64=0;Rig64Sound("poko",.55f,.95f+.2f*R63);Say64(Bump65[Floor65]);Bite65Puff();return;}
  if(c.stage==0&&!c.pour){
   d.nice64=Clamp(d.nice64,0,4)+1;int n=d.nice64;int[] up={0,0,2,4,7,12};Rig64Sound("ding",.34f,.9f*Pow(2,up[n]/12f));
   if(n>=5){d.nice64=0;Bonus64();}else Say64(n==1?"ナイス！":"ナイス！ "+n,false,true);
  }else if(c.stage==1)Say64(Bite65[Floor65]);
  c.stage=2;c.u=0;c.from=Ring64(HeadA,HeadR,NeckY+HeadUp-.05f);chomp64=0;gulp64=1;nodV64-=c.pour?1.2f:3;if(!c.pour)Bite65Puff();Rig64Sound("paku",c.pour?.26f:.50f,(c.pour?1.1f+.4f*R63:.95f+.12f*R63)*Voice65[Floor65]);
 }
 int bonus64;
 void Bonus64(){
  int id=Cap64New(6);if(id<0)return;ref Cap64 c=ref cap64[id];c.way=Way64.Air;c.stage=2;c.wait=.30f;c.from=Ring64(HeadA,HeadR,NeckY+HeadUp-.05f);way64++;d.sent64++;d.queue63++;bonus64++;dirty=true;idle64=0;Rig64Sound("omake",.6f,1);Say64("5回つづいた！　金の空カプセル ＋1",true,true);
 }
 // he waits until the hand is empty or rests, then blows the whistle
 void Depart64(float dt){
  chomp64+=dt;idle64+=dt;depart64+=dt;
  if(line64.Count==0){going64=false;return;}if(going64)return;
  foreach(int i in line64)if(cap64[i].way!=Way64.Wait)return;
  if(idle64>(Loose==0?.62f:1.25f)||line64.Count>=9){going64=true;depart64=0;nodV64+=2.5f;Rig64Sound("fue",.34f,Lerp(1,Voice65[Floor65],.7f));Say64(Leave65[Floor65],true);Whistle65();}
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
  int floor=Floor65;float old=Old65[floor],near=(neck64.position-eye).magnitude;bool hungry=Loose>0&&d.bag.Count==0&&near<5.2f&&menu==Page.None;sayAge64+=dt;
  // his mouth: open for the next one, shut with a snap
  bool coming=false;V look=neck64.InverseTransformPoint(eye);foreach(int i in line64)if(cap64[i].way==Way64.Air&&cap64[i].wait<=0&&cap64[i].stage<2){coming=true;look=neck64.InverseTransformPoint(rig64.TransformPoint(cap64[i].last));break;}
  bool pouring=throwing64&&hold64>.4f&&Loose>0||coming&&chomp64<.2f&&line64.Count>4;
  float want=depart64<.75f?.10f+.10f*Abs(Sin(depart64*22)):pouring?1:chomp64<.12f?0:hungry||coming?.86f+.10f*Sin(clock64*Lerp(7,3.2f,old)):floor==7?.05f+.05f*Sin(clock64*1.5f)*doze65:.03f;open64=MoveTowards(open64,want,dt*(want<open64?15:Lerp(10,5.5f,old)));
  Look65(dt,hungry,near,line64.Count>0);if(hungry&&!hinted64&&sayAge64>1.5f&&near<4.2f){hinted64=true;Say64(Hungry65[floor]);}if(!hungry&&near>6)hinted64=false;
  clock64+=dt;jaw64.localEulerAngles=P(37*open64,0,0);
  // he turns to whoever is there, rocks on his spring, and swells with what he has eaten
  V flat=eye-neck64.position;flat.y=0;float yaw=near<9?Clamp(DeltaAngle(-14,Atan2(-flat.x,-flat.z)*Rad2Deg),-75,75)-14:-14;float now=neck64.localEulerAngles.y;if(doze65>.5f)yaw=-14;lean65=Lerp(lean65,(hungry||coming?20:near<5?17:0)*(1-doze65),1-Exp(-dt*Lerp(6,2.6f,old)));   // he bends down to whoever is there now=LerpAngle(now,yaw,1-Exp(-dt*Lerp(8,2.8f,old)));
  nodV64+=(-Lerp(210,95,old)*nod64-Lerp(6.5f,12,old)*nodV64)*dt;nod64+=nodV64*dt;gulp64*=Exp(-dt*7);sway64=Lerp(sway64,hungry?1:.25f,1-Exp(-dt*3));
  float roll=sway64*(d.calm63?4:Lerp(9.5f,5.5f,old)+1.2f*d.nice64)*Sin(clock64*Lerp(3.3f,1.35f,old))+(floor==7&&doze65<.3f?.5f*Sin(clock64*29):0)+(floor==5?2*Mathf.Round(2*Sin(clock64*2)):0)*sway64;neck64.localEulerAngles=P(-26*Clamp(nod64,-.8f,.8f)-lean65-Smooth(doze65)*(15+4*Sin(clock64*1.5f)),now,roll+7*Smooth(doze65));
  int eaten=0;foreach(int i in line64)if(cap64[i].way==Way64.Wait)eaten++;float fat=1+.016f*Clamp(eaten-3,0,16),ring=gulp64*Cos(gulp64*9);face64.localScale=P(fat*(1+.10f*ring),fat*(1-.12f*ring),fat*(1+.10f*ring));face64.localPosition=P(0,HeadUp-.05f*Max(0,old-.5f)*2+.03f*(fat-1)*10+Lerp(.058f,.004f,Sqrt(old))*Abs(Sin(clock64*Lerp(4.6f,3,old)))*sway64,0);
  float blink=Repeat(clock64+1,3.7f)<.13f||gulp64>.75f?.12f:1;look=(look-P(0,HeadUp+.1f,0)).normalized;
  for(int k=0;k<2;k++){eye64[k].localEulerAngles=P(-34*open64,0,0);eye64[k].localPosition=P(eye64[k].localPosition.x,.175f+.03f*open64,-.245f-.03f*open64);float wide=Lerp(1.17f,.95f,Clamp01(old*1.4f));eye64[k].localScale=P(wide,Lerp(eye64[k].localScale.y,floor==7?wide:blink*wide,1-Exp(-dt*45)),1);pupil64[k].localPosition=P(Clamp(look.x*.09f,-.040f,.040f),Clamp(look.y*.09f-.4f*open64*.05f,-.042f,.042f),-.050f);}
  // bars, tipper, dominoes, signal
  for(int i=0;i<Keys;i++){if(keyAge64[i]>2)continue;keyAge64[i]+=dt;V at=Ring64(KeyA(i),RailR,KeyY(i));key64[i].localPosition=at-V.up*.020f*Exp(-keyAge64[i]*13)*Cos(keyAge64[i]*30);key64[i].localScale=V.one*(1+.10f*Exp(-keyAge64[i]*11));}
  trough64.localEulerAngles=P(0,-TipA,Tip64(gear64-tipAt64));
  if(domAt64>=0||dom64[0].localEulerAngles.z>.1f)for(int i=0;i<Doms;i++)dom64[i].localEulerAngles=P(0,-DomA(i),Fallen64(i));
  armV64+=((Go64-arm64Now)*170-13*armV64)*dt;arm64Now+=armV64*dt;arm64.GetChild(0).localEulerAngles=P(0,0,46*arm64Now);bool go=Go64>.5f;go64.SetColor("_Tint",C(go?"6BFFA6":"1E4A34"));stop64.SetColor("_Tint",C(go?"4A1A14":"FF4A32"));
  for(int i=0;i<5;i++){bool lit=i<d.nice64||sayGold64&&sayBig64&&sayAge64<1.2f&&(int)(clock64*12+i)%2==0;nice64Lamp[i].SetColor("_Tint",C(lit?"FFD93A":"7A5A40"));}
 }
 void Throw64Hud(){
  if(!trial||AtDesk||d.rooftop||riding||menu!=Page.None||neck64==null||sayAge64>1.5f||say64=="")return;V v=roomCam.WorldToViewportPoint(Mouth64+V.up*.98f);if(v.z<.2f||v.z>9)return;
  float a=sayAge64,s=(1+.8f*Exp(-a*15)*Cos(a*30))*(1-Smooth((a-1.25f)/.25f));int size=sayBig64?44:36;float x=Clamp(v.x*W,sayBig64?330:120,W-(sayBig64?330:120)),y=Clamp((1-v.y)*H-8*Smooth(a*3),150,H-160);
  if(s<.05f)return;Swell63(say64,x+3,y+4,size*s,54,"3A1610");Swell63(say64,x-2,y-2,size*s,54,"3A1610");Swell63(say64,x,y,size*s,54,sayGold64?"FFE45A":"FFFFFF");
 }
}
