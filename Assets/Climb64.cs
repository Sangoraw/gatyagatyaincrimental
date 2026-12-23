using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using V2=UnityEngine.Vector2;
using Q=UnityEngine.Quaternion;
// The contraption that takes empty capsules up to the roof, standing in a round well cut through every floor. A glass hopper,
// a wavy rail round the front with a windmill, one loop, and then the long spiral: a turning cage pushes the capsules round
// and round, up through the ceiling. The lower the floor, the longer the climb. Everything runs on one clock (gear64), and
// capsules are let go only on its beat, so that each one meets a bar of the cage at the right moment.
public partial class PeelStudio {
 static readonly V RigAt=P(-7.2f,0,.9f);const float CapR=.112f;
 // angles are in degrees round the well: 0 is the front, more is to the right
 const float WellR=1.40f,WallR=1.84f,WallH=.44f,RailR=1.66f,HopA=44,LoopA=-58,LoopR=.24f,LoopY=.66f,LaneR=1.47f;
 const float SpinR=.90f,EnterA=-190,Pitch64=.80f,Turn64=1.70f,EnterY=.56f,RoofY=5.93f,BellA=-75;const int Bars64=4,Floors64=6;
 static readonly float[] part64={.16f,1.55f,.62f,.80f};
 static readonly float[] from64=Sums64();static float[] Sums64(){var a=new float[part64.Length+1];for(int i=0;i<part64.Length;i++)a[i+1]=a[i]+part64[i];return a;}
 static float Trip64Of(int floor)=>from64[4]+(RoofY+4*(7-Clamp(floor,Floors64,7))-EnterY+.16f)/Pitch64*Turn64;
 static V Ring64(float a,float r,float y=0)=>P(r*Sin(a*Deg2Rad),y,-r*Cos(a*Deg2Rad));
 static readonly float HopX=RailR*Sin(HopA*Deg2Rad),FrontZ=-RailR*Cos(HopA*Deg2Rad);
 static float Wave64(float s)=>.86f-.20f*s+.045f*Sin(s*PI*6-.6f)*Clamp01(s*8)*Clamp01((1-s)*7);
 V Rig64Point(V local)=>RigAt+local;
 V Stand64(float r)=>RigAt+Ring64(HopA,r,1.64f);

 // where a capsule is t seconds after it was let go, on the floor where that happened
 V Way64Of(int k,float u){
  switch(k){
   case 0:return Ring64(HopA,RailR,Lerp(1.02f,.86f,u*u));
   case 1:return Ring64(Lerp(HopA,LoopA,u),RailR,Wave64(u));
   case 2:{float a=2*PI*u;V on=P(-Cos(LoopA*Deg2Rad),0,-Sin(LoopA*Deg2Rad));return Ring64(LoopA,Lerp(RailR,LaneR,Smooth(u)),LoopY+LoopR*(1-Cos(a)))+on*(LoopR*Sin(a));}
   case 3:return Ring64(Lerp(LoopA,EnterA,u),Lerp(LaneR,SpinR,Smooth(u)),Lerp(LoopY,EnterY,u));
   default:return Ring64(EnterA-360*u,SpinR,EnterY+Pitch64*u);   // u counts turns
  }
 }
 V Path64(float t){
  if(t>=from64[4])return Way64Of(4,(t-from64[4])/Turn64);
  int k=0;while(k<3&&t>=from64[k+1])k++;float u=Clamp01((t-from64[k])/part64[k]);
  return Way64Of(k,k==1?.62f*u+.38f*u*u:k==2?u+.066f*Sin(2*PI*u):k==3?.65f*u+.35f*u*u:u);
 }

 // ---------------------------------------------------------------- the well and the machine
 Transform rig64,mill64,pole64;readonly Material[] rigLamp64=new Material[3];TextMesh count64;
 struct Bell64{public Transform t;public float y,age;public int n;}readonly List<Bell64> bells64=new List<Bell64>();
 readonly List<Material> rigCare64=new List<Material>();float millTurn64,millSpin64,hopperKick64;int countShown64=-1;
 Material Own64(string c,float gloss=.6f){var m=new Material(Paint(c,gloss,12));m.SetFloat("_Care",.72f);rigCare64.Add(m);return m;}
 Material red64,cream64,gold64,blue64,wood64,glass64;
 void Inks64(){if(red64!=null)return;red64=Own64("B32A1C");cream64=Own64("FFE6AE",.45f);gold64=Own64("EBAA36",.85f);blue64=Own64("2B6FB8",.6f);wood64=Own64("7A4A2A",.45f);glass64=Paint("D8F2F4",.9f,3,.13f);
  for(int i=0;i<3;i++)rigLamp64[i]=new Material(Paint("FFE7A0",0,3));}
 void Tube64(Transform p,Material m,System.Func<float,V> way,int n,float r,V up){
  Form(p,Grid(7,n,(u,v)=>{V a=way(v),T=(way(Min(1,v+.002f))-way(Max(0,v-.002f))).normalized,e=V.Cross(T,up).normalized,f=V.Cross(T,e);return a+r*(e*Cos(2*PI*u)+f*Sin(2*PI*u));}),m,V.zero,V.one);
 }
 // two rods under the capsule; "down" is the way it presses on them
 void Track64(Transform p,Material m,System.Func<float,V> way,System.Func<float,V> down,int n,V up){
  for(int s=-1;s<=1;s+=2){int side=s;Tube64(p,m,v=>{V T=(way(Min(1,v+.002f))-way(Max(0,v-.002f))).normalized,d=down(v),w=V.Cross(T,d).normalized;return way(v)+d*(CapR*.80f)+w*(side*CapR*.68f);},n,.0135f,up);}
 }
 // a surface turned round the middle: x is the distance from it, y the height; seen from the left of the line
 void Rev64(Transform p,Material m,float a0,float a1,int n,params V2[] at){
  for(int i=0;i+1<at.Length;i++){V2 s=at[i],e=at[i+1];Form(p,Grid(n,1,(u,v)=>Ring64(Lerp(a0,a1,u),Lerp(s.x,e.x,v),Lerp(s.y,e.y,v)),true),m,V.zero,V.one);}
 }
 // a slab with the round hole of the well in it, w x l about (x,z), between the heights low and top
 void Holed64(Transform p,Material above,Material below,float x,float z,float w,float l,float low,float top){
  const float h=1.55f;float x0=x-w/2,x1=x+w/2,z0=z-l/2,z1=z+l/2,cx=RigAt.x,cz=RigAt.z;
  void Part(float a,float b,float c,float e){if(b-a<.01f||e-c<.01f)return;if(above)Box(p,above,(a+b)/2,top-.015f,(c+e)/2,b-a,.03f,e-c);Box(p,below,(a+b)/2,(low+top-.03f)/2,(c+e)/2,b-a,top-.03f-low,e-c);}
  Part(x0,cx-h,z0,z1);Part(cx+h,x1,z0,z1);Part(cx-h,cx+h,z0,cz-h);Part(cx-h,cx+h,cz+h,z1);
  var g=Group(p,"Round edge",P(cx,0,cz));V Square(float u,float y){float a=2*PI*u,s=Sin(a),c=-Cos(a),k=h/Max(Abs(s),Abs(c));return P(s*k,y,c*k);}
  if(above)Form(g,Grid(64,1,(u,v)=>V.Lerp(Square(u,top),Ring64(360*u,WellR,top),v),true),above,V.zero,V.one);
  Form(g,Grid(64,1,(u,v)=>V.Lerp(Ring64(360*u,WellR,low),Square(u,low),v),true),below,V.zero,V.one);
 }
 // called for each floor of the building while its walls are made; p is that floor
 void Well64(Transform floor,int f){
  if(f<Floors64)return;Inks64();var p=Group(floor,"Well",P(RigAt.x,0,RigAt.z));Material red=red64,cream=cream64,gold=gold64,dark=Paint("201612",.2f);
  // the low round wall; upstairs it stands on the edge of the hole
  Rev64(p,red,0,360,72,new V2(WallR,0),new V2(WallR,WallH-.05f));
  Rev64(p,gold,0,360,72,new V2(WallR+.035f,WallH-.05f),new V2(WallR+.035f,WallH),new V2(WallR-.05f,WallH));Rev64(p,gold,0,360,72,new V2(WellR+.04f,WallH),new V2(WellR-.02f,WallH),new V2(WellR-.02f,WallH-.05f));Rev64(p,red,0,360,72,new V2(WallR-.05f,WallH),new V2(WellR+.04f,WallH));
  Rev64(p,red,0,360,72,new V2(WellR,WallH-.05f),new V2(WellR,f==7?-.27f:.0f));
  Rev64(p,cream,0,360,72,new V2(WallR+.012f,.10f),new V2(WallR+.012f,.33f));foreach(float y in new[]{.085f,.345f})Rim(p,gold,WallR+.006f,y,.012f);
  string words="ここに入れた空カプセルは、ぐるぐるのぼって、屋上の台の玉になります";for(int i=0;i<words.Length;i++){float a=14+(i-(words.Length-1)*.5f)*3.05f;V at=Ring64(a,WallR+.022f,.215f);Word(p,words[i].ToString(),at,.098f,"A62A19",-a);}
  if(f==7){Rim(p,gold,WellR-.01f,-.27f,.03f);for(int i=0;i<24;i++){V at=Ring64(i*15+7,WellR-.03f,-.16f);Ball(p,rigLamp64[i%3],at.x,at.y,at.z,.028f);}}
  else{Rev64(p,dark,0,360,48,new V2(WellR,.012f),new V2(.02f,.012f));Rev64(p,gold,0,360,32,new V2(.42f,.012f),new V2(.42f,.12f),new V2(.20f,.16f));}
  // a thin dark-green glass behind, so that everything in front can be read
  var film=new Material(Paint("0B2A2A",0,3,.80f)){renderQueue=2990};film.SetFloat("_Depth",1);Form(p,Grid(28,1,(u,v)=>Ring64(Lerp(112,248,u),WallR-.05f,Lerp(WallH,3.1f,v))),film,V.zero,V.one);
  Tube64(p,gold,v=>Ring64(Lerp(112,248,v),WallR-.05f,3.1f),28,.022f,V.up);foreach(float a in new[]{112f,180f,248f}){V at=Ring64(a,WallR-.05f);Cyl(p,gold,at.x,(3.1f+WallH)/2,at.z,.022f,3.1f-WallH);}
  // the rail: round the front, one loop, and in to the spiral
  Track64(p,gold,v=>Way64Of(1,v),v=>V.down,56,V.up);
  for(int i=0;i<6;i++){float s=.07f+.172f*i;V at=Way64Of(1,s);float y=at.y-CapR;Cyl(p,red,at.x,(y+WallH)/2-.01f,at.z,.018f,y-WallH);Box(p,red,at.x,y-.012f,at.z,.03f,.022f,.19f).localEulerAngles=P(0,-Lerp(HopA,LoopA,s),0);}
  Track64(p,red,v=>Way64Of(2,v),v=>{float a=2*PI*v;V on=P(-Cos(LoopA*Deg2Rad),0,-Sin(LoopA*Deg2Rad));return on*Sin(a)-V.up*Cos(a);},52,Ring64(LoopA,1));
  Track64(p,red,v=>Way64Of(3,v),v=>V.down,48,V.up);
  foreach(float s in new[]{.0f,.30f}){V at=Way64Of(3,s);float y=at.y-CapR,z0=s==0?WallH:WallH-.06f;V foot=Ring64(Lerp(LoopA,EnterA,s),s==0?LaneR:WellR+.01f);Cyl(p,red,foot.x,(y+z0)/2,foot.z,.016f,Max(.03f,y-z0));V mid=(at+foot)*.5f;if(s>0)Box(p,red,mid.x,y-.012f,mid.z,.03f,.022f,(new V(at.x,0,at.z)-foot).magnitude+.16f).localEulerAngles=P(0,-Lerp(LoopA,EnterA,s),0);}
  // the hopper, looking outwards
  var hop=Group(p,"Hopper",Ring64(HopA,RailR));hop.localEulerAngles=P(0,-HopA,0);
  Round(hop,red,0,.60f,.02f,.44f,.34f,.36f,.06f);Round(hop,cream,0,1.02f,-.292f,.40f,.15f,.02f,.04f);Word(hop,"▲ 入れる",P(0,1.02f,-.306f),.088f,"A62A19");
  for(int s=-1;s<=1;s+=2){Form(hop,cube,glass64,P(.33f*s,1.24f,0),P(.015f,.42f,.56f));Form(hop,cube,glass64,P(0,1.24f,.28f*s),P(.66f,.42f,.015f));Box(hop,gold,.33f*s,1.46f,0,.045f,.035f,.62f);Box(hop,gold,0,1.46f,.28f*s,.70f,.035f,.045f);Box(hop,gold,.33f*s,1.03f,0,.035f,.03f,.60f);Box(hop,gold,0,1.03f,.28f*s,.68f,.03f,.035f);
   for(int k=-1;k<=1;k+=2)Box(hop,gold,.33f*s,k<0?.73f:.95f,.28f*k,.03f,k<0?1.46f:1.02f,.03f);}
  // the tall sign beside it
  var sign=Group(p,"Sign",Ring64(92,1.72f));sign.localEulerAngles=P(0,-42,0);
  Cyl(sign,red,-.20f,1.9f,.05f,.028f,2.95f);Cyl(sign,red,.20f,1.9f,.05f,.028f,2.95f);Round(sign,red,0,2.42f,0,.66f,1.92f,.12f,.09f);Round(sign,cream,0,2.52f,-.065f,.54f,1.62f,.03f,.07f);
  Word(sign,"屋\n上\nゆ\nき",P(.090f,2.535f,-.086f),.245f,"A62A19");Word(sign,"空\nカ\nプ\nセ\nル",P(-.150f,2.60f,-.086f),.140f,"A62A19");
  Round(sign,dark,0,1.59f,-.080f,.54f,.21f,.03f,.03f);Word(sign,"屋上へ",P(-.135f,1.59f,-.099f),.075f,"FFE9A8");
 }
 // the part that belongs to no floor: the spiral, its posts and bells, and the light at the top (h is measured on the lowest one)
 void Spiral64(Transform store){
  Inks64();float top=RoofY+4*(7-Floors64),turns=(top-EnterY+.06f)/Pitch64;var p=Group(store,"Spiral",P(RigAt.x,4*Floors64,RigAt.z));Material gold=gold64,red=red64,cream=cream64;
  int parts=CeilToInt(turns/2);for(int i=0;i<parts;i++){float a=turns*i/parts,b=turns*(i+1)/parts;Track64(p,gold,v=>Way64Of(4,Lerp(a,b,v)),v=>V.down,CeilToInt((b-a)*40),V.up);}
  foreach(float a in new[]{BellA,45f,165f}){
   V at=Ring64(a,1.12f);Cyl(p,red,at.x,(top+.05f)/2,at.z,.022f,top-.05f);
   for(int n=0;n<turns+1;n++){float u=(EnterA-a)/360+n;if(u<0||u>turns)continue;float y=EnterY+Pitch64*u;V mid=Ring64(a,1.0f);Box(p,gold,mid.x,y-CapR-.012f,mid.z,.026f,.022f,.32f).localEulerAngles=P(0,-a,0);
    if(a==BellA){V arm=Ring64(a,1.17f);Box(p,gold,arm.x,y+.27f,arm.z,.014f,.014f,.12f).localEulerAngles=P(0,-a,0);V hang=Ring64(a,1.21f);bells64.Add(new Bell64{y=y,n=bells64.Count,age=99,t=Group(tower,"Bell",P(RigAt.x+hang.x,4*Floors64+y+.26f,RigAt.z+hang.z))});}}
  }
  // the opening in the roof: a short throat with lamps, and the summer sky
  float low=5.44f+4*(7-Floors64);Rev64(p,cream,0,360,64,new V2(WellR,top+.04f),new V2(WellR,low));Rim(p,gold,WellR-.01f,low,.035f);for(int i=0;i<32;i++){V at=Ring64(i*11.25f,WellR-.05f,low+.10f);Ball(p,rigLamp64[i%3],at.x,at.y,at.z,.034f);}
  Rev64(p,Paint("CFEFFF",0,3),0,360,64,new V2(.05f,top+.02f),new V2(WellR,top+.02f));for(int k=0;k<4;k++)Box(p,cream,0,top-.01f,0,.045f,.05f,2*WellR).localEulerAngles=P(0,45*k+22,0);
 }
 void BuildRig64(){
  Inks64();var gold=gold64;var red=red64;var cream=cream64;
  // the cage and its striped pole turn together; the stripes seem to climb with the capsules
  float high=RoofY+4*(7-Floors64);pole64=Group(tower,"Cage",P(RigAt.x,4*Floors64,RigAt.z));
  Material[] stripe={red,cream,blue64,cream};for(int s=0;s<4;s++){int k=s;for(int q=0;q<3;q++){float a=high*q/3,b=high*(q+1)/3;Form(pole64,Grid(3,48,(u,v)=>{float y=Lerp(a,b,v);return Ring64(90*k+90*u+y*300,.145f,y);},true),stripe[s],V.zero,V.one);}}
  for(int j=0;j<Bars64;j++){V at=Ring64(360f/Bars64*j,.785f);Cyl(pole64,gold,at.x,(high+.30f)/2,at.z,.013f,high-.30f);}
  for(int n=0;;n++){float y=.34f+1.6f*n;if(y>high-.1f)break;Rim(pole64,gold,.785f,y,.012f);for(int j=0;j<Bars64;j++){V at=Ring64(360f/Bars64*j,.46f);Box(pole64,red,at.x,y,at.z,.022f,.03f,.64f).localEulerAngles=P(0,-360f/Bars64*j,0);}}
  for(int i=0;i<bells64.Count;i++){var b=bells64[i].t;Form(b,Grid(20,6,(u,v)=>{float r=.022f+.050f*Pow(v,1.7f);return P(r*Sin(2*PI*u),-.02f-.095f*v,-r*Cos(2*PI*u));}),gold,V.zero,V.one);Ball(b,gold,0,-.125f,0,.018f);Cyl(b,red,0,.0f,0,.007f,.06f);}
  // what stands on the floor where the player is, and moves
  rig64=Group(world,"屋上ゆき",RigAt);const float mill=-17;float turn=(HopA-mill)/(HopA-LoopA);V hub=Ring64(mill,RailR,Wave64(turn)+.245f);
  mill64=Group(rig64,"Windmill",hub);
  for(int k=0;k<6;k++){var arm=Group(mill64,"arm");arm.localEulerAngles=P(0,0,60*k);Box(arm,k%2==0?red:cream,0,.105f,0,.075f,.16f,.05f);Box(arm,gold,0,.035f,0,.022f,.12f,.03f);}Cyl(mill64,gold,0,0,0,.040f,.15f,true);
  {V foot=Ring64(mill,LaneR+.02f),mid=(foot+Ring64(mill,RailR))*.5f;Cyl(rig64,gold,foot.x,(hub.y+WallH)/2,foot.z,.016f,hub.y-WallH);Box(rig64,gold,mid.x,hub.y,mid.z,.022f,.022f,.22f).localEulerAngles=P(0,-mill,0);}
  var sign=Group(rig64,"Sign lamps",Ring64(92,1.72f));sign.localEulerAngles=P(0,-42,0);for(int i=0;i<22;i++){float u=i/21f,x=u<.42f?-.345f:u>.58f?.345f:Lerp(-.27f,.27f,(u-.42f)/.16f),y=u<.42f?Lerp(1.52f,3.32f,u/.42f):u>.58f?Lerp(3.32f,1.52f,(u-.58f)/.42f):3.41f;Ball(sign,rigLamp64[i%3],x,y,-.03f,.030f);}
  Text63(sign,P(.115f,1.59f,-.099f),.13f,"FFCB33",out count64);
  foreach(var g in new[]{rig64,pole64})foreach(var t in g.GetComponentsInChildren<Transform>(true))t.gameObject.layer=8;foreach(var b in bells64)foreach(var t in b.t.GetComponentsInChildren<Transform>(true))t.gameObject.layer=8;
  goldBall64=Tinted63Of(C(GoldInk63));var lit=new Material(ballPaint63);lit.SetFloat("_Gloss",2);
  for(int i=0;i<cap64.Length;i++){var t=Form(rig64,ballMesh63[i%6],lit,V.zero,V.one*CapR,"Empty");t.gameObject.SetActive(false);cap64[i].t=t;cap64[i].mesh=t.GetComponent<MeshFilter>();}
 }
 Mesh goldBall64;
 Mesh Tinted63Of(Color ink){var keep=swatch[0];swatch[0]=ink;var m=Tinted63(0);swatch[0]=keep;return m;}

 // ---------------------------------------------------------------- the capsules in it
 enum Way64{Off,Air,Wait,Run}
 struct Cap64{public Transform t;public MeshFilter mesh;public Way64 way;public float u,wait,go,end;public V from,last;public int load,seat,deck;}
 readonly Cap64[] cap64=new Cap64[72];readonly List<int> line64=new List<int>();float gear64;int way64;bool firstUp64;
 const float Tick64=Turn64/Bars64;int Beat64=>(int)(gear64/Tick64);
 V Hopper64(int i){int layer=i/6,k=i%6;return Ring64(HopA,RailR)+Q.Euler(0,-HopA,0)*P((k%3-1)*.195f+(layer%2==0?0:.03f),1.16f+layer*.17f,(k/3-.5f)*.24f+(layer%2==0?.02f:-.02f));}
 void Reset64(){way64=0;line64.Clear();firstUp64=false;for(int i=0;i<cap64.Length;i++){cap64[i].way=Way64.Off;cap64[i].t.gameObject.SetActive(false);}}
 // n capsules leave the hand; a very large number travels as fewer, each standing for several
 void Toss64(int n){
  string s=d.empty64??"";int free=0;foreach(var c in cap64)if(c.way==Way64.Off)free++;int show=Min(n,Min(30,free));way64+=n;
  if(show==0){int last=line64.Count>0?line64[line64.Count-1]:0;cap64[last].load+=n;d.empty64="";return;}
  V hand=rig64.InverseTransformPoint(d.rooftop?rig64.TransformPoint(Ring64(HopA,3.0f,2.4f)):roomCam.transform.position+roomCam.transform.forward*.6f-V.up*.40f);float step=Clamp(1.1f/show,.03f,.09f);int k=0;
  for(int i=0;i<cap64.Length&&k<show;i++){
   ref Cap64 c=ref cap64[i];if(c.way!=Way64.Off)continue;
   int at=k*n/show,to=(k+1)*n/show,tone=at<s.Length?Clamp(s[at]-'0',0,6):(int)(R63*5.99f);c.load=to-at;c.way=Way64.Air;c.u=0;c.wait=k*step;c.deck=d.floor;c.from=hand+P((R63-.5f)*.35f,(R63-.5f)*.15f,(R63-.5f)*.2f);
   c.mesh.sharedMesh=tone==6?goldBall64:ballMesh63[tone];c.t.localScale=V.zero;c.t.gameObject.SetActive(true);line64.Add(i);k++;
  }
  d.empty64=s.Length>n?s.Substring(n):"";
 }
 float Rush64=>Lerp(1,2.2f,Clamp01((line64.Count-6)/22f));
 float rush64=1;
 // the clockwork; it also runs in the checks, where nothing is drawn
 void Climb64(float dt){
  if(rig64==null)return;bool any=false;foreach(var c in cap64)if(c.way!=Way64.Off){any=true;break;}
  if(!any){rush64=Max(0,rush64-dt*.8f);gear64+=dt*rush64*(rush64>.02f?1:0);way64=0;return;}
  rush64=MoveTowards(rush64,Rush64,dt*1.2f);int beat=Beat64;float was=gear64;gear64+=dt*rush64;
  for(int i=0;i<cap64.Length;i++){
   ref Cap64 c=ref cap64[i];
   if(c.way==Way64.Air){if(c.wait>0){c.wait-=dt;continue;}c.u+=dt/.40f;if(c.u>=1){c.way=Way64.Wait;hopperKick64=1;Rig64Sound("pocket",.34f,1.1f+.5f*R63);}}
   else if(c.way==Way64.Run){
    float a=was-c.go,b=gear64-c.go;Meet64(a,b,c.deck);
    if(b>=c.end){c.way=Way64.Off;c.t.gameObject.SetActive(false);way64=Max(0,way64-c.load);Up64();}
   }
  }
  // one is let go for every bar of the cage
  if(Beat64!=beat&&line64.Count>0&&cap64[line64[0]].way==Way64.Wait){ref Cap64 c=ref cap64[line64[0]];c.way=Way64.Run;c.go=Beat64*Tick64;c.end=Trip64Of(c.deck);c.u=0;line64.RemoveAt(0);hopperKick64=Max(hopperKick64,.6f);}
 }
 void Up64(){
  if(d.returns63==1&&!firstUp64){firstUp64=true;wake63=0;launch63=2.4f;Voice63("wake",.9f);if(menu==Page.None&&!AtDesk&&!riding&&!d.rooftop&&opening==0)Show(Page.Bingo);}
 }
 bool Asleep64=>d.returns63==1&&!firstUp64&&way64>0;
 // the noises and the small things a capsule sets off on its way
 void Meet64(float a,float b,int deck){
  bool At(float t)=>a<t&&b>=t;
  if(At(from64[1]+.02f))Rig64Sound("launch",.30f,.8f);
  if(At(from64[2]))Rig64Sound("pass",.30f,1.25f);
  if(At(from64[4]))Rig64Sound("nail",.32f,.8f);
  {float s=(HopA+17)/(HopA-LoopA),u=(-.62f+Sqrt(.62f*.62f+4*.38f*s))/(2*.38f);if(At(from64[1]+u*part64[1]-.10f))millSpin64+=300;}
  // every turn rings the next bell, one step higher
  if(b<=from64[4])return;float lift=4*(deck-Floors64);
  for(int i=0;i<bells64.Count;i++){var k=bells64[i];float y=k.y-lift;if(y<EnterY||!At(from64[4]+(y-EnterY)/Pitch64*Turn64))continue;k.age=0;bells64[i]=k;
   int[] tune={0,2,4,7,9,12,14,16,19,21,24,26,28,31};float away=Max(0,k.y-4*(d.floor-Floors64)-1.6f);Rig64Sound("ding",.42f/(1+.16f*away),.75f*Pow(2,tune[Min(i,13)]/12f));}
 }
 void Rig64Sound(string name,float volume,float pitch){
  if(proof&&!film63||muted||d.rooftop||tour)return;float near=AtDesk?.16f:Clamp01(1.18f-(rig64.position+V.up*1.5f-eye).magnitude/9);if(volume*near<.012f)return;var c=Clip63(name);if(c)Pitch63(c,volume*near,pitch);
 }
 void Rig64Look(float dt){
  if(rig64==null)return;bool here=!d.rooftop&&!riding;if(rig64.gameObject.activeSelf!=here)rig64.gameObject.SetActive(here);
  if(!here||AtDesk||(rig64.position-eye).magnitude>24)return;
  // the bar stands just behind the capsule it pushes
  pole64.localEulerAngles=P(0,-(EnterA+360*(from64[4]-gear64)/Turn64+4.2f),0);
  millSpin64*=Exp(-dt*1.9f);millTurn64+=millSpin64*dt;mill64.localEulerAngles=P(0,17,millTurn64);
  for(int i=0;i<bells64.Count;i++){var b=bells64[i];if(b.age>4)continue;b.age+=dt;bells64[i]=b;b.t.localEulerAngles=P(30*Exp(-b.age*3.2f)*Sin(b.age*17),0,0);}
  hopperKick64*=Exp(-dt*8);bool run=way64>0;
  for(int i=0;i<3;i++){bool lit=run&&((int)(Time.time*7)+i)%3==0||!run&&(int)(Time.time*.8f)%3==i;rigLamp64[i].SetColor("_Tint",C(lit?"FFE34A":"8A5626"));}
  if(countShown64!=d.sent64){countShown64=d.sent64;count64.text=d.sent64.ToString();}
  for(int q=0;q<line64.Count;q++)cap64[line64[q]].seat=q;
  for(int i=0;i<cap64.Length;i++){
   ref Cap64 c=ref cap64[i];if(c.way==Way64.Off)continue;V at;float s=CapR;
   if(c.way==Way64.Air){if(c.wait>0){c.t.localScale=V.zero;c.last=c.from;continue;}float u=c.u;V to=Hopper64(Min(c.seat,23));at=V.Lerp(c.from,to,Lerp(u,Smooth(u),.6f))+V.up*.62f*4*u*(1-u);s*=Smooth(u*5);}
   else if(c.way==Way64.Wait){V to=Hopper64(Min(c.seat,23))+V.up*.02f*hopperKick64*Abs(Sin(Time.time*37+i*2));at=V.Lerp(c.t.localPosition,to,1-Exp(-dt*11));}
   else{float go=gear64-c.go;at=Path64(go)+V.up*4*(c.deck-d.floor);if(go<.16f)at=V.Lerp(c.t.localPosition,at,.5f+go*3);}
   V move=at-c.last;if(move.sqrMagnitude>1e-7f&&move.sqrMagnitude<1)c.t.localRotation=Q.AngleAxis(move.magnitude/CapR*Rad2Deg*.8f,V.Cross(V.up,move).normalized+V.right*.0001f)*c.t.localRotation;
   c.last=at;c.t.localPosition=at;c.t.localScale=V.one*s;
  }
 }
}
