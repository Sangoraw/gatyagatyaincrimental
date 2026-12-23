using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// The contraption that takes empty capsules up to the roof: a glass hopper, a wavy rail with a windmill, a staircase that
// climbs by itself, a loop, a bell, a funnel, and a tube of air through the ceiling. Everything runs on one clock (gear64),
// and capsules are let go only on its beat, so that each one meets every part at the right moment.
public partial class PeelStudio {
 static readonly V RigAt=P(-7.15f,0,.62f);const float RigYaw=-9,CapR=.112f;
 const float Half64=.32f;const int Steps64=9;const float Run64=.225f,Rise64=.235f,StepX0=-1.02f,StepY0=.44f;
 // how long each part takes, in the order a capsule meets them
 static readonly float[] part64={.16f,1.35f,.28f,.20f,Half64*Steps64,.24f,.28f,.52f,.62f,.62f,1.55f,.16f,.36f,.24f,.40f,.35f};
 static readonly float[] from64=Sums64();static float[] Sums64(){var a=new float[part64.Length+1];for(int i=0;i<part64.Length;i++)a[i+1]=a[i]+part64[i];return a;}
 static float Trip64=>from64[part64.Length];
 const float HopX=1.16f,FrontZ=-.30f,BackZ=0,LaneZ=-.47f,LoopX=.30f,LoopY=2.27f,LoopR=.25f,TubeX=-1.44f,TubeZ=-.12f;
 static readonly V Dish64=P(-.93f,2.02f,-.13f);const float DishR=.34f;
 static float RailA64(float x){float s=(HopX-x)/(HopX+1.2f);return 1.08f-.45f*s+.05f*Sin(s*PI*6-.6f)*Clamp01(s*8)*Clamp01((1-s)*7);}
 static float DishY64(float r)=>Dish64.y-.30f*Pow(1-Clamp01(r/DishR),1.5f);
 V Rig64Point(V local)=>RigAt+Q.Euler(0,RigYaw,0)*local;

 // where a capsule is t seconds after it was let go
 V Path64(float t){
  int k=0;while(k<part64.Length-1&&t>=from64[k+1])k++;float u=Clamp01((t-from64[k])/part64[k]);
  switch(k){
   case 0:return P(HopX,Lerp(1.26f,1.08f,u*u),FrontZ);
   case 1:{float x=Lerp(HopX,-1.2f,.62f*u+.38f*u*u);return P(x,RailA64(x),FrontZ);}
   case 2:{float a=PI*u;return P(-1.2f-.15f*Sin(a),.63f-.03f*u,-.15f-.15f*Cos(a));}
   case 3:return P(Lerp(-1.2f,StepX0,u),Lerp(.60f,StepTop64(0,0)+CapR,u*u),BackZ);
   case 4:{
    float g=u*Steps64;int n=Min(Steps64-1,(int)g);float f=g-n,x=StepX0+Run64*n;
    if(f>.78f&&n<Steps64-1)x+=Run64*.5f*Smooth((f-.78f)/.22f);if(f<.22f&&n>0)x-=Run64*.5f*(1-Smooth(f/.22f));
    return P(x,StepTop64(n,(n+f)*Half64)+CapR+.018f*Exp(-f*7)*Abs(Sin(f*20)),BackZ);}
   case 5:{float y=StepY0+Rise64*(Steps64-1)+Rise64*.5f+CapR;return P(Lerp(StepX0+Run64*(Steps64-1),1.02f,u),Lerp(y,2.52f,u*u),BackZ);}
   case 6:{float a=PI*u;return P(1.02f+.15f*Sin(a),2.52f-.02f*u,-.15f+.15f*Cos(a));}
   case 7:return P(Lerp(1.02f,LoopX,.45f*u+.55f*u*u),Lerp(2.50f,LoopY,u*u*.55f+u*.45f),FrontZ);
   case 8:{float a=2*PI*u+.42f*Sin(2*PI*u);return P(LoopX-LoopR*Sin(a),LoopY+LoopR*(1-Cos(a)),Lerp(FrontZ,LaneZ,Smooth(u)));}
   case 9:return P(Lerp(LoopX,Dish64.x,u),Lerp(LoopY,Dish64.y+.05f,u)-.03f*Sin(PI*u),LaneZ);
   case 10:{float a=2*PI*3.1f*(.55f*u+.45f*u*u),r=Lerp(DishR,.05f,Pow(u,1.25f));return P(Dish64.x-r*Sin(a),DishY64(r)+.05f,Dish64.z-r*Cos(a));}
   case 11:return P(Dish64.x,Lerp(DishY64(.05f)+.05f,1.50f,u*u),Dish64.z);
   case 12:return P(Lerp(Dish64.x,TubeX,.5f*u+.5f*u*u),1.50f-.12f*u,Dish64.z);
   case 13:return P(TubeX,1.38f-.05f*Smooth(u),TubeZ);
   case 14:return P(TubeX,1.33f+1.6f*u+5.0f*u*u,TubeZ);
   default:return P(TubeX,9,TubeZ);
  }
 }
 // odd and even steps go up and down against each other
 static float StepTop64(int n,float t)=>StepY0+Rise64*n-Rise64*.5f*Cos(PI*(t/Half64-n));

 // ---------------------------------------------------------------- the machine itself
 Transform rig64,mill64,valve64,bell64,needle64;readonly Transform[] steps64=new Transform[2];readonly Material[] rigLamp64=new Material[3];TextMesh count64;
 readonly List<Material> rigCare64=new List<Material>();readonly Transform[] puff64=new Transform[5];float puffAge64=99,bellAge64=99,valveKick64,millTurn64,millSpin64,hopperKick64;int countShown64=-1;
 Material Own64(string c,float gloss=.6f){var m=new Material(Paint(c,gloss,12));m.SetFloat("_Care",.72f);rigCare64.Add(m);return m;}
 void Tube64(Transform p,Material m,System.Func<float,V> way,int n,float r,V up){
  Form(p,Grid(7,n,(u,v)=>{V a=way(v),T=(way(Min(1,v+.004f))-way(Max(0,v-.004f))).normalized,e=V.Cross(T,up).normalized,f=V.Cross(T,e);return a+r*(e*Cos(2*PI*u)+f*Sin(2*PI*u));}),m,V.zero,V.one);
 }
 // two rods under the capsule; "down" is the way it presses on them
 void Track64(Transform p,Material m,System.Func<float,V> way,System.Func<float,V> down,int n,V up){
  for(int s=-1;s<=1;s+=2){int side=s;Tube64(p,m,v=>{V T=(way(Min(1,v+.004f))-way(Max(0,v-.004f))).normalized,d=down(v),w=V.Cross(T,d).normalized;return way(v)+d*(CapR*.80f)+w*(side*CapR*.68f);},n,.0135f,up);}
 }
 void BuildRig64(){
  var old=still;still=Group(null,"Contraption parts");still.gameObject.layer=8;var p=still;
  Material red=Own64("B32A1C"),cream=Own64("FFE6AE",.45f),gold=Own64("EBAA36",.85f),green=Own64("1C6B5C",.45f),blue=Own64("2B6FB8",.6f),dark=Paint("201612",.2f),wood=Own64("7A4A2A",.45f),glass=Paint("D8F2F4",.9f,3,.13f);
  // plinth, posts and the sign
  Round(p,red,0,.15f,-.10f,3.42f,.30f,1.16f,.08f);Round(p,cream,0,.155f,-.695f,3.22f,.19f,.03f,.05f);Word(p,"ここに入れた空カプセルは、屋上の台の玉になります",P(0,.155f,-.722f),.088f,"A62A19");
  foreach(float x in new[]{-1.62f,1.62f}){foreach(float z in new[]{-.58f,.40f}){Cyl(p,red,x,1.70f,z,.036f,2.82f);Cyl(p,gold,x,.36f,z,.055f,.10f);Cyl(p,gold,x,3.02f,z,.055f,.08f);}Box(p,gold,x,3.07f,-.09f,.05f,.05f,1.05f);}
  for(int s=-1;s<=1;s+=2)Box(p,gold,0,3.07f,-.09f+.49f*s,3.28f,.05f,.05f);
  Round(p,red,0,3.30f,-.56f,3.10f,.48f,.18f,.10f);Round(p,cream,0,3.30f,-.66f,2.92f,.35f,.03f,.07f);Word(p,"空カプセル　屋上ゆき",P(0,3.30f,-.685f),.235f,"A62A19");
  // a thin dark-green glass at the back so that everything in front can be read
  var film=new Material(Paint("0B2A2A",0,3,.82f)){renderQueue=2990};film.SetFloat("_Depth",1);Form(p,cube,film,P(0,1.68f,.42f),P(3.2f,2.70f,.02f));
  // the first rail and its supports
  Track64(p,gold,v=>{float x=Lerp(HopX,-1.2f,v);return P(x,RailA64(x),FrontZ);},v=>V.down,44,V.forward);
  Track64(p,gold,v=>{float a=PI*v;return P(-1.2f-.15f*Sin(a),.63f-.03f*v,-.15f-.15f*Cos(a));},v=>V.down,18,V.up);
  foreach(float x in new[]{.86f,.18f,-.44f,-1.10f}){float y=RailA64(x)-CapR;Cyl(p,red,x,y*.5f+.13f,FrontZ,.018f,y-.27f);Box(p,red,x,y-.012f,FrontZ,.03f,.022f,.19f);}
  // the staircase leans on a slanted board
  for(int s=1;s<=1;s+=2){float len=Sqrt(Pow(Run64*Steps64,2)+Pow(Rise64*Steps64,2))+.10f;var b=Box(p,wood,StepX0+Run64*4,StepY0+Rise64*4-.40f,.165f*s,len,.13f,.03f);b.localEulerAngles=P(0,0,Atan2(Rise64,Run64)*Rad2Deg);var g=Box(p,gold,StepX0+Run64*4-.050f,StepY0+Rise64*4-.35f,.165f*s,len,.02f,.036f);g.localEulerAngles=b.localEulerAngles;}
  Box(p,wood,.72f,1.25f,.14f,.07f,1.95f,.07f);Box(p,wood,-.30f,.62f,.14f,.07f,.7f,.07f);
  // the upper rails and the loop
  Track64(p,red,v=>P(Lerp(StepX0+Run64*(Steps64-1)+.13f,1.02f,v),Lerp(2.545f,2.52f,v),BackZ),v=>V.down,6,V.forward);
  Track64(p,red,v=>{float a=PI*v;return P(1.02f+.15f*Sin(a),2.52f-.02f*v,-.15f+.15f*Cos(a));},v=>V.down,18,V.up);
  Track64(p,red,v=>{float u=v;return P(Lerp(1.02f,LoopX,u),Lerp(2.50f,LoopY,.45f*u+.55f*u*u),FrontZ);},v=>V.down,20,V.forward);
  Track64(p,red,v=>{float a=2*PI*v;return P(LoopX-LoopR*Sin(a),LoopY+LoopR*(1-Cos(a)),Lerp(FrontZ,LaneZ,Smooth(v)));},v=>{float a=2*PI*v;return P(-Sin(a),-Cos(a),0);},52,V.forward);
  Track64(p,red,v=>P(Lerp(LoopX,Dish64.x+.12f,v),Lerp(LoopY,Dish64.y+.055f,v)-.03f*Sin(PI*v),LaneZ),v=>V.down,20,V.forward);
  foreach(float x in new[]{1.02f,.62f,-.18f,-.62f}){float z=x>.4f?FrontZ:LaneZ,y=x>.9f?2.40f:x>.4f?2.22f:2.10f;Cyl(p,gold,x,(y+3.05f)*.5f+.22f,z-.105f,.009f,3.05f-y-.02f);Cyl(p,gold,x,y+.02f,z,.010f,.21f,true);}
  // the funnel
  Rim(p,gold,DishR+.075f,0,.022f).localPosition=Dish64+V.up*.045f;
  Form(p,Grid(40,10,(u,v)=>{float r=Lerp(.115f,DishR+.07f,v);return P(r*Sin(2*PI*u),DishY64(Max(0,r-.07f))-Dish64.y-.055f+.05f*v,-r*Cos(2*PI*u));}),Paint("8FDCEA",.95f,3,.42f),Dish64,V.one);
  foreach(float r in new[]{.20f,.29f})Rim(p,gold,r+.07f,0,.007f).localPosition=P(Dish64.x,DishY64(r)-.055f+.05f*Clamp01((r-.045f)/.295f),Dish64.z);
  Rim(p,gold,.115f,0,.016f).localPosition=P(Dish64.x,DishY64(0)-.06f,Dish64.z);
  for(int k=0;k<3;k++){float a=(k*120+60)*Deg2Rad;Cyl(p,gold,Dish64.x+(DishR+.085f)*Sin(a),(Dish64.y+3.05f)*.5f,Dish64.z-(DishR+.085f)*Cos(a),.008f,3.05f-Dish64.y);}
  Track64(p,gold,v=>P(Lerp(Dish64.x+.05f,TubeX+.12f,v),1.50f-.11f*v,Dish64.z),v=>V.down,8,V.forward);
  // the tube of air
  Round(p,blue,TubeX,1.00f,TubeZ,.44f,.34f,.44f,.07f);Cyl(p,wood,TubeX-.09f,.57f,.07f,.05f,.56f);Cyl(p,gold,TubeX,1.19f,TubeZ,.175f,.07f);
  var air=Paint("BFEAF2",.9f,3,.26f);for(int i=0;i<3;i++){float a=(i*120+30)*Deg2Rad;Cyl(p,gold,TubeX+.158f*Sin(a),2.55f,TubeZ-.158f*Cos(a),.007f,2.7f);}
  Cyl(p,air,TubeX,1.55f,TubeZ,.15f,.66f);Cyl(p,gold,TubeX,1.90f,TubeZ,.172f,.07f);Cyl(p,air,TubeX,4.4f,TubeZ,.15f,5.0f);foreach(float y in new[]{2.62f,3.42f})Cyl(p,gold,TubeX,y,TubeZ,.168f,.05f);
  Cyl(p,cream,TubeX,1.0f,TubeZ-.225f,.125f,.03f,true);Cyl(p,gold,TubeX,1.0f,TubeZ-.222f,.142f,.02f,true);for(int i=0;i<7;i++){float a=(-120+40*i)*Deg2Rad;Box(p,i>4?red:dark,TubeX+.095f*Sin(a),1.0f+.095f*Cos(a),TubeZ-.243f,.011f,.03f,.004f).localEulerAngles=P(0,0,-a*Rad2Deg);}
  // the hopper
  Round(p,red,HopX,.72f,FrontZ,.46f,.62f,.42f,.06f);Round(p,cream,HopX,.70f,FrontZ-.215f,.38f,.30f,.03f,.04f);Word(p,"入れる",P(HopX,.755f,FrontZ-.238f),.095f,"A62A19");Word(p,"▲",P(HopX,.625f,FrontZ-.238f),.085f,"A62A19");
  for(int s=-1;s<=1;s+=2){Form(p,cube,glass,P(HopX+.33f*s,1.50f,FrontZ),P(.015f,.44f,.56f));Form(p,cube,glass,P(HopX,1.50f,FrontZ+.28f*s),P(.66f,.44f,.015f));Box(p,gold,HopX+.33f*s,1.73f,FrontZ,.045f,.035f,.62f);Box(p,gold,HopX,1.73f,FrontZ+.28f*s,.70f,.035f,.045f);Box(p,gold,HopX+.33f*s,1.28f,FrontZ,.035f,.03f,.60f);Box(p,gold,HopX,1.28f,FrontZ+.28f*s,.68f,.03f,.035f);
   for(int k=-1;k<=1;k+=2)Box(p,gold,HopX+.33f*s,1.02f,FrontZ+.28f*k,.03f,1.44f,.03f);}
  Shadow(p,0,.014f,-.10f,4.2f,2.0f);
  BakeFixtures();rig64=Group(world,"屋上ゆき",RigAt);rig64.localEulerAngles=P(0,RigYaw,0);still.SetParent(rig64,false);still=old;
  // moving parts
  for(int e=0;e<2;e++){var g=steps64[e]=Group(rig64,"Steps "+e);for(int n=e;n<Steps64;n+=2){float x=StepX0+Run64*n,y=StepY0+Rise64*n;Box(g,n%2==0?red:cream,x,y-.20f,0,Run64-.012f,.40f,.27f);Box(g,gold,x,y-.012f,0,Run64-.008f,.024f,.285f);}}
  mill64=Group(rig64,"Windmill",P(-.10f,RailA64(-.10f)+.245f,FrontZ-.005f));
  for(int k=0;k<6;k++){var arm=Group(mill64,"arm");arm.localEulerAngles=P(0,0,60*k);Box(arm,k%2==0?red:cream,0,.105f,0,.075f,.16f,.05f);Box(arm,gold,0,.035f,0,.022f,.12f,.03f);}Cyl(mill64,gold,0,0,0,.040f,.15f,true);
  Cyl(rig64,gold,mill64.localPosition.x,mill64.localPosition.y,FrontZ+.36f,.014f,.72f,true);
  bell64=Group(rig64,"Bell",P(-.40f,2.66f,LaneZ));Form(bell64,Grid(28,8,(u,v)=>{float r=.035f+.075f*Pow(v,1.7f);return P(r*Sin(2*PI*u),-.03f-.14f*v,-r*Cos(2*PI*u));}),Paint("FFC93C",.95f,12),V.zero,V.one).GetComponent<MeshRenderer>().sharedMaterial=gold;Ball(bell64,gold,0,-.185f,0,.026f);Cyl(bell64,red,0,.02f,0,.010f,.12f);
  Cyl(rig64,gold,-.40f,2.88f,LaneZ,.009f,.36f);
  valve64=Group(rig64,"Valve",P(TubeX,1.22f,TubeZ));Cyl(valve64,red,0,0,0,.135f,.03f);
  needle64=Group(rig64,"Needle",P(TubeX,1.0f,TubeZ-.250f));Box(needle64,Paint("C42A18"),0,.036f,0,.010f,.085f,.004f);
  for(int i=0;i<3;i++)rigLamp64[i]=new Material(Paint("FFE7A0",0,3));for(int i=0;i<25;i++){Ball(rig64,rigLamp64[i%3],-1.44f+i*.12f,3.585f,-.62f,.030f);}
  Round(rig64,dark,1.16f,2.92f,-.60f,.74f,.25f,.05f,.03f);Word(rig64,"屋上へ",P(.965f,2.92f,-.632f),.085f,"FFE9A8");Text63(rig64,P(1.305f,2.92f,-.632f),.13f,"FFCB33",out count64);
  for(int i=0;i<puff64.Length;i++){puff64[i]=Form(rig64,sphere,new Material(Paint("FFFFFF",.1f,1,.4f)),V.zero,V.one*.1f);puff64[i].gameObject.SetActive(false);}
  foreach(var t in rig64.GetComponentsInChildren<Transform>(true))t.gameObject.layer=8;
  goldBall64=Tinted63Of(C(GoldInk63));
  for(int i=0;i<cap64.Length;i++){var t=Form(rig64,ballMesh63[i%6],ballPaint63,V.zero,V.one*CapR,"Empty");t.gameObject.SetActive(false);cap64[i].t=t;cap64[i].mesh=t.GetComponent<MeshFilter>();}
 }
 Mesh goldBall64;
 Mesh Tinted63Of(Color ink){var keep=swatch[0];swatch[0]=ink;var m=Tinted63(0);swatch[0]=keep;return m;}

 // ---------------------------------------------------------------- the capsules in it
 enum Way64{Off,Air,Wait,Run}
 struct Cap64{public Transform t;public MeshFilter mesh;public Way64 way;public float u,wait,go;public V from,last;public int load,seat;}
 readonly Cap64[] cap64=new Cap64[36];readonly List<int> line64=new List<int>();float gear64,nextGear64;int way64;bool firstUp64;
 int Beat64=>(int)(gear64/(2*Half64));
 V Hopper64(int i){int layer=i/6,k=i%6;return P(HopX+(k%3-1)*.195f+(layer%2==0?0:.03f),1.41f+layer*.17f,FrontZ+(k/3-.5f)*.24f+(layer%2==0?.02f:-.02f));}
 void Reset64(){way64=0;line64.Clear();firstUp64=false;for(int i=0;i<cap64.Length;i++){cap64[i].way=Way64.Off;cap64[i].t.gameObject.SetActive(false);}}
 // n capsules leave the hand; a very large number travels as fewer, each standing for several
 void Toss64(int n){
  string s=d.empty64??"";int free=0;foreach(var c in cap64)if(c.way==Way64.Off)free++;int show=Min(n,Min(30,free));way64+=n;
  if(show==0){int last=line64.Count>0?line64[line64.Count-1]:0;cap64[last].load+=n;d.empty64="";return;}
  V hand=rig64.InverseTransformPoint(d.rooftop?rig64.TransformPoint(P(HopX,2.4f,-1.6f)):roomCam.transform.position+roomCam.transform.forward*.6f-V.up*.40f);float step=Clamp(1.1f/show,.03f,.09f);int k=0;
  for(int i=0;i<cap64.Length&&k<show;i++){
   ref Cap64 c=ref cap64[i];if(c.way!=Way64.Off)continue;
   int at=k*n/show,to=(k+1)*n/show,tone=at<s.Length?Clamp(s[at]-'0',0,6):(int)(R63*5.99f);c.load=to-at;c.way=Way64.Air;c.u=0;c.wait=k*step;c.from=hand+P((R63-.5f)*.35f,(R63-.5f)*.15f,(R63-.5f)*.2f);
   c.mesh.sharedMesh=tone==6?goldBall64:ballMesh63[tone];c.t.localScale=V.zero;c.t.gameObject.SetActive(true);line64.Add(i);k++;
  }
  d.empty64=s.Length>n?s.Substring(n):"";
 }
 float Rush64{get{int n=0;foreach(int i in line64)n++;return Lerp(1,2.4f,Clamp01((n-4)/18f));}}
 float rush64=1;
 // the clockwork; it also runs in the checks, where nothing is drawn
 void Climb64(float dt){
  if(rig64==null)return;bool any=false;foreach(var c in cap64)if(c.way!=Way64.Off){any=true;break;}
  if(!any){rush64=Max(0,rush64-dt*1.5f);gear64+=dt*rush64*(rush64>.02f?1:0);way64=0;return;}
  rush64=MoveTowards(rush64,Rush64,dt*1.2f);int beat=Beat64;float was=gear64;gear64+=dt*rush64;
  for(int i=0;i<cap64.Length;i++){
   ref Cap64 c=ref cap64[i];
   if(c.way==Way64.Air){if(c.wait>0){c.wait-=dt;continue;}c.u+=dt/.40f;if(c.u>=1){c.way=Way64.Wait;hopperKick64=1;Rig64Sound("pocket",.34f,1.1f+.5f*R63);}}
   else if(c.way==Way64.Run){
    float a=was-c.go,b=gear64-c.go;Meet64(a,b);
    if(b>=Trip64){c.way=Way64.Off;c.t.gameObject.SetActive(false);way64=Max(0,way64-c.load);Up64();}
   }
  }
  // one is let go on every second half-turn of the steps
  if(Beat64!=beat&&line64.Count>0&&cap64[line64[0]].way==Way64.Wait){ref Cap64 c=ref cap64[line64[0]];c.way=Way64.Run;c.go=Beat64*2*Half64;c.u=0;line64.RemoveAt(0);hopperKick64=Max(hopperKick64,.6f);}
 }
 void Up64(){
  if(d.returns63==1&&!firstUp64){firstUp64=true;wake63=0;launch63=2.4f;Voice63("wake",.9f);if(menu==Page.None&&!AtDesk&&!riding&&!d.rooftop&&opening==0)Show(Page.Bingo);}
 }
 bool Asleep64=>d.returns63==1&&!firstUp64&&way64>0;
 // the noises and the small things a capsule sets off on its way
 void Meet64(float a,float b){
  bool At(float t)=>a<t&&b>=t;
  if(At(from64[1]+.02f))Rig64Sound("launch",.30f,.8f);
  if(b>from64[4]&&b<from64[5]&&(int)((a-from64[4])/Half64)!=(int)((b-from64[4])/Half64))Rig64Sound("nail",.22f,.9f+.05f*(int)((b-from64[4])/Half64));
  if(At(from64[2]))Rig64Sound("nail",.30f,.7f);
  if(At(from64[8]))Rig64Sound("pass",.30f,1.25f);
  if(At(from64[9]+.34f)){bellAge64=0;Rig64Sound("ding",.55f,1.0f);Rig64Sound("bell",.25f,1.3f);}
  if(At(from64[13]))valveKick64=.6f;
  if(At(from64[14])){puffAge64=0;valveKick64=1;Rig64Sound("suck",.40f,1.35f);Rig64Sound("open",.35f,1.5f);}
  float x=mill64.localPosition.x;float t0=0;{float u=(-.62f+Sqrt(.62f*.62f+4*.38f*(HopX-x)/(HopX+1.2f)))/(2*.38f);t0=from64[1]+u*part64[1];}if(At(t0-.10f))millSpin64+=300;
 }
 void Rig64Sound(string name,float volume,float pitch){
  if(proof&&!film63||muted||d.rooftop||tour)return;float near=AtDesk?.16f:Clamp01(1.18f-(rig64.position+V.up*1.5f-eye).magnitude/9);if(volume*near<.012f)return;var c=Clip63(name);if(c)Pitch63(c,volume*near,pitch);
 }
 void Rig64Look(float dt){
  if(rig64==null||d.rooftop||AtDesk||(rig64.position-eye).magnitude>24)return;
  float t=gear64;for(int e=0;e<2;e++)steps64[e].localPosition=V.up*(-Rise64*.5f*Cos(PI*(t/Half64-e)));
  millSpin64*=Exp(-dt*1.9f);millTurn64+=millSpin64*dt;mill64.localEulerAngles=P(0,0,millTurn64);
  bellAge64+=dt;bell64.localEulerAngles=P(0,0,-34*Exp(-bellAge64*3.2f)*Sin(bellAge64*17));
  valveKick64*=Exp(-dt*7);valve64.localPosition=P(TubeX,1.22f+.07f*valveKick64,TubeZ);needle64.localEulerAngles=P(0,0,-(-110+150*Clamp01(valveKick64+.25f+.05f*Sin(Time.time*7)*Min(1,rush64))));
  puffAge64+=dt;for(int i=0;i<puff64.Length;i++){float u=puffAge64/.55f;bool on=u<1&&!d.calm63;if(puff64[i].gameObject.activeSelf!=on)puff64[i].gameObject.SetActive(on);if(!on)continue;float a=i*2*PI/puff64.Length+.4f;puff64[i].localPosition=P(TubeX,1.95f,TubeZ)+P(Sin(a),.35f,-Cos(a))*(.17f+.16f*Sqrt(u));puff64[i].localScale=V.one*(.09f+.12f*u);var c=Color.white;c.a=.42f*(1-u);puff64[i].GetComponent<MeshRenderer>().sharedMaterial.SetColor("_Tint",c);}
  hopperKick64*=Exp(-dt*8);bool run=way64>0;
  for(int i=0;i<3;i++){bool lit=run&&((int)(Time.time*7)+i)%3==0||!run&&(int)(Time.time*.8f)%3==i;rigLamp64[i].SetColor("_Tint",C(lit?"FFE34A":"8A5626"));}
  if(countShown64!=d.sent64){countShown64=d.sent64;count64.text=d.sent64.ToString();}
  for(int q=0;q<line64.Count;q++)cap64[line64[q]].seat=q;
  for(int i=0;i<cap64.Length;i++){
   ref Cap64 c=ref cap64[i];if(c.way==Way64.Off)continue;V at;float s=CapR;
   if(c.way==Way64.Air){if(c.wait>0){c.t.localScale=V.zero;c.last=c.from;continue;}float u=c.u;V to=Hopper64(Min(c.seat,23));at=V.Lerp(c.from,to,Lerp(u,Smooth(u),.6f))+V.up*.62f*4*u*(1-u);s*=Smooth(u*5);}
   else if(c.way==Way64.Wait){V to=Hopper64(Min(c.seat,23))+V.up*.02f*hopperKick64*Abs(Sin(Time.time*37+i*2));at=V.Lerp(c.t.localPosition,to,1-Exp(-dt*11));}
   else{float go=gear64-c.go;at=Path64(go);if(go<.16f)at=V.Lerp(c.t.localPosition,at,.5f+go*3);if(go>=from64[15])s=0;}
   V move=at-c.last;if(move.sqrMagnitude>1e-7f&&move.sqrMagnitude<1)c.t.localRotation=Q.AngleAxis(move.magnitude/CapR*Rad2Deg*.8f,V.Cross(V.up,move).normalized+V.right*.0001f)*c.t.localRotation;
   c.last=at;c.t.localPosition=at;c.t.localScale=V.one*s;
  }
 }
}
