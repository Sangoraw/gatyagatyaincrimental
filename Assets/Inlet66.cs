using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using V2=UnityEngine.Vector2;
using Q=UnityEngine.Quaternion;
// Where the empties go in, and the first stretch of their way. An ordinary wooden box at the height of a table: they are tipped
// in all together and lie there in a heap. From the hole at its end they roll out one by one to a bucket lift, ride up in its
// cups, hop onto a short chute and run round and round a wide glass funnel; what drops out of it slides to the coloured bars.
// All of it takes Pre66, a whole number of beats, so the rest of the machine never has to know.
public partial class PeelStudio {
 // ---------------------------------------------------------------- measures, in the machine's own space
 const float BoxX=1.60f,BoxZ=-2.02f,BoxYaw=14.5f,BoxFloor=.60f,BoxW=.70f,BoxL=.94f,BoxTop=.98f;
 const float LiftX=2.06f,LiftZ=-.02f,LiftLow=.50f,LiftHigh=2.43f,BeltR=.10f,BeltOut=.13f,LiftH=LiftHigh-LiftLow,Belt66L=2*LiftH+2*PI*BeltR;const int Cups66=16;
 const float LiftV=Belt66L/Cups66/Tick64,Let66=1.75f;
 const float RimY=2.30f,BowlR=.48f,ThroatR=.125f,BowlH=.44f,SlideA=99,SlideY=1.625f,DropY=1.72f;
 const float RollT=1.25f,RideT=LiftH/LiftV+Let66*BeltR/LiftV,HopT=.24f,ChuteT=.17f,DropT=.17f,SlideT=.42f,Pre66=18*Tick64,SwirlT=Pre66-RollT-RideT-HopT-ChuteT-DropT-SlideT;
 static V Box66(V local)=>P(BoxX,0,BoxZ)+Q.Euler(0,BoxYaw,0)*local;
 static readonly V Chute66=P(LiftX-.02f,LiftHigh+.03f,LiftZ+.38f);
 static readonly V[] seat66=Seats66();static V Pick66=>P(LiftX,LiftLow,LiftZ-BeltR-BeltOut);
 // the heap: whole layers and the hollows between them, those nearest the hole first
 static V[] Seats66(){
  var all=new System.Collections.Generic.List<V>();
  for(int layer=0;layer<5;layer++){int nx=layer%2==0?3:2,nz=layer%2==0?4:3;if(layer==4){nx=1;nz=2;}var row=new System.Collections.Generic.List<V>();
   for(int i=0;i<nx;i++)for(int k=0;k<nz;k++){float wave=Sin(i*5.1f+k*3.7f+layer*2.3f);row.Add(P((i-(nx-1)*.5f)*.226f+.006f*wave,BoxFloor+CapR+.158f*layer+(layer>0?.010f*wave:0),(k-(nz-1)*.5f)*.227f));}
   if(layer==0){int best=0;for(int i=0;i<row.Count;i++)if(new V2(row[i].x,row[i].z-.34f).sqrMagnitude<new V2(row[best].x,row[best].z-.34f).sqrMagnitude)best=i;row[best]=P(0,BoxFloor+CapR,.34f);}
   row.Sort((a,b)=>new V2(a.x,a.z-.34f).sqrMagnitude.CompareTo(new V2(b.x,b.z-.34f).sqrMagnitude));all.AddRange(row);}
  return all.ToArray();
 }
 V Mouth64=>Rig64Point(Box66(P(0,BoxTop,0)));
 // the belt of the lift: a point on it, which way is out, and which way it runs
 static V Belt66(float s,out V up,out V way){
  s=Repeat(s,Belt66L);float half=PI*BeltR;
  if(s<LiftH){up=P(0,0,-1);way=P(0,1,0);return P(LiftX,LiftLow+s,LiftZ-BeltR);}s-=LiftH;
  if(s<half){float a=s/BeltR;up=P(0,Sin(a),-Cos(a));way=P(0,Cos(a),Sin(a));return P(LiftX,LiftHigh,LiftZ)+up*BeltR;}s-=half;
  if(s<LiftH){up=P(0,0,1);way=P(0,-1,0);return P(LiftX,LiftHigh-s,LiftZ+BeltR);}s-=LiftH;
  {float a=s/BeltR;up=P(0,-Sin(a),Cos(a));way=P(0,-Cos(a),-Sin(a));return P(LiftX,LiftLow,LiftZ)+up*BeltR;}
 }
 // the glass: nearly level at the rim, steep at the throat
 static float BowlY(float r){r=Clamp(r,ThroatR,BowlR);return RimY-BowlH*(ThroatR/r-ThroatR/BowlR)/(1-ThroatR/BowlR);}
 static V OnGlass66(float touch,float angle){float lean=Atan(BowlH*ThroatR/(touch*touch*(1-ThroatR/BowlR))),r=Max(0,touch-CapR*Sin(lean));return Ring64(HeadA,HeadR)+P(r*Sin(angle),BowlY(touch)+CapR*Cos(lean),-r*Cos(angle));}
 static V Swirl66(float u)=>OnGlass66(Lerp(.45f,ThroatR,Pow(u,1.7f)),PI/2+2*PI*(1.35f*u+1.5f*Pow(u,2.6f)));
 static V Slide66(float u)=>Ring64(Lerp(HeadA,SlideA,u),Lerp(HeadR,RailR,u),Lerp(DropY,SlideY,u));
 // t seconds after it left the box, up to Pre66
 V Start66(float t){
  if(t<RollT){float u=Clamp01(t/RollT);return V.Lerp(Box66(seat66[0]),Pick66,u*(.5f+.5f*u));}t-=RollT;
  if(t<RideT){V on=Belt66(LiftV*t,out V up,out _);return on+up*BeltOut;}t-=RideT;
  if(t<HopT){V on=Belt66(LiftV*RideT,out V up,out _);float u=t/HopT;return V.Lerp(on+up*BeltOut,Chute66,u)+V.up*.10f*4*u*(1-u);}t-=HopT;
  if(t<ChuteT)return V.Lerp(Chute66,Swirl66(0),t/ChuteT);t-=ChuteT;
  if(t<SwirlT)return Swirl66(t/SwirlT);t-=SwirlT;
  if(t<DropT){float u=t/DropT;V a=Swirl66(1),b=Slide66(0);return P(Lerp(a.x,b.x,u),Lerp(a.y,b.y,u*u),Lerp(a.z,b.z,u));}t-=DropT;
  {float u=Clamp01(t/SlideT);return Slide66(u*(.55f+.45f*u));}
 }

 // ---------------------------------------------------------------- what stands still, on every floor
 void Inlet66Still(Transform p){
  Material red=red64,gold=gold64,cream=cream64,wood=wood64,plank=Own64("B98552",.3f),pale=Own64("CB9A66",.3f);
  // the box, on a plain little stand
  var b=Group(p,"Box",P(BoxX,0,BoxZ));b.localEulerAngles=P(0,BoxYaw,0);float w=BoxW/2+.03f,l=BoxL/2+.03f,low=BoxFloor-.03f,h=BoxTop-low;
  Box(b,plank,0,BoxFloor-.015f,0,BoxW+.06f,.03f,BoxL+.06f);
  for(int i=0;i<3;i++){float y=low+h*(i+.5f)/3,t=h/3-.018f;Material m=i==1?pale:plank;
   for(int s=-1;s<=1;s+=2)Box(b,m,s*w,y,0,.024f,t,2*l);Box(b,m,0,y,-l,2*w,t,.024f);
   if(i==2)Box(b,m,0,y,l,2*w,t,.024f);else for(int s=-1;s<=1;s+=2)Box(b,m,s*(w+.15f)/2,y,l,w-.15f,t,.024f);}
  for(int s=-1;s<=1;s+=2)for(int q=-1;q<=1;q+=2){Box(b,wood,s*(w-.012f),(low+BoxTop)/2+.006f,q*(l-.012f),.05f,h+.02f,.05f);Box(b,wood,s*(w-.03f),low/2,q*(l-.06f),.05f,low,.05f);}
  for(int s=-1;s<=1;s+=2)Box(b,wood,s*(w-.03f),.17f,0,.03f,.045f,2*l-.16f);Box(b,wood,0,.17f,0,2*w-.06f,.045f,.03f);
  Round(b,cream,0,.775f,-l-.018f,.50f,.17f,.014f,.03f);Word(b,"空カプセル",P(0,.775f,-l-.027f),.098f,"A62A19");
  {var side=Group(b,"side label",P(-w-.018f,.775f,0));side.localEulerAngles=P(0,90,0);Round(side,cream,0,0,0,.50f,.17f,.014f,.03f);Word(side,"空カプセル",P(0,0,-.009f),.098f,"A62A19");}
  // two rods from the hole to the foot of the lift
  V at=Box66(seat66[0]);Track64(p,gold,v=>V.Lerp(at,Pick66,v),v=>V.down,6,V.up);
  foreach(float u in new[]{.30f,.62f,.93f}){V on=V.Lerp(at,Pick66,u);float y=on.y-CapR;Cyl(p,red,on.x,y/2,on.z,.015f,y);Box(p,red,on.x,y-.010f,on.z,.18f,.02f,.028f).localEulerAngles=P(0,BoxYaw,0);}
  // the lift: a post on each side, a belt between
  for(int s=-1;s<=1;s+=2){float x=LiftX+s*.155f;Cyl(p,red,x,(LiftHigh+.05f)/2,LiftZ,.020f,LiftHigh+.05f);Ball(p,gold,x,LiftHigh+.075f,LiftZ,.036f);Cyl(p,gold,x,.02f,LiftZ,.055f,.04f);}
  foreach(float y in new[]{.24f,1.16f,1.80f})Box(p,red,LiftX,y,LiftZ,.31f,.024f,.024f);
  Form(p,Grid(1,64,(u,v)=>Belt66(v*Belt66L,out _,out _)+V.right*(u-.5f)*.13f,true),cream,V.zero,V.one);Form(p,Grid(1,64,(u,v)=>Belt66(v*Belt66L,out _,out _)+V.right*(u-.5f)*.13f),cream,V.zero,V.one);
  Track64(p,gold,v=>V.Lerp(Chute66,Swirl66(0),v),v=>V.down,4,V.up);{V m=V.Lerp(Chute66,Swirl66(0),.12f);Tube64(p,red,v=>V.Lerp(P(LiftX+.155f,LiftHigh-.30f,LiftZ),P(m.x+.075f,m.y-CapR,m.z),v)+V.down*.05f*Sin(PI*v),8,.012f,V.right);}
  // the funnel and its three legs
  V c=Ring64(HeadA,HeadR);V Glass(float u,float v){float r=Lerp(ThroatR,BowlR,Pow(v,1.35f));return c+P(r*Sin(2*PI*u),BowlY(r),-r*Cos(2*PI*u));}
  Form(p,Grid(56,18,Glass),glass64,V.zero,V.one);Form(p,Grid(56,18,Glass,true),glass64,V.zero,V.one);
  Rim(p,gold,BowlR+.004f,0,.022f).localPosition=c+V.up*(RimY+.006f);Rim(p,gold,ThroatR+.012f,0,.018f).localPosition=c+V.up*(RimY-BowlH);Rim(p,gold,.262f,0,.009f).localPosition=c+V.up*(BowlY(.255f)-.008f);
  for(int k=0;k<3;k++){int q=k;Tube64(p,cream,v=>{float r=Lerp(BowlR-.02f,ThroatR+.01f,Pow(v,.8f)),a=2*PI*(q/3f+1.25f*v);return c+P(r*Sin(a),BowlY(r)-.006f,-r*Cos(a));},70,.0065f,V.up);}
  V[] foot={Ring64(HeadA+13,1.60f,WallH),Ring64(HeadA-9,1.455f,WallH),Ring64(HeadA-2,1.795f,WallH)};float[] lean={200,315,60};for(int k=0;k<3;k++){float a=lean[k]*Deg2Rad;V top=c+P((BowlR-.02f)*Sin(a),RimY-.02f,-(BowlR-.02f)*Cos(a)),f=foot[k];Tube64(p,red,v=>P(Lerp(f.x,top.x,Smooth(v)),Lerp(f.y,top.y,v),Lerp(f.z,top.z,Smooth(v))),20,.017f,V.right);Cyl(p,gold,f.x,WallH+.01f,f.z,.034f,.02f);}
  Track64(p,gold,v=>V.Lerp(Slide66(v),v>.98f?Slide66(1):Slide66(v),1),v=>V.down,20,V.up);V end=Slide66(1),lip=Ring64(KeyA(0)+4.2f,RailR,KeyY(0)+CapR+.075f);Track64(p,gold,v=>V.Lerp(end,lip,v),v=>V.down,3,V.up);
 }

 // ---------------------------------------------------------------- what moves
 readonly Transform[] cup66=new Transform[Cups66],wheel66=new Transform[2];float guru66=9,land66=9,party66=9;
 void Inlet66Make(){
  for(int i=0;i<who66.Length;i++)who66[i]=-1;Material red=red64,gold=gold64,cream=cream64;
  for(int i=0;i<Cups66;i++){var g=cup66[i]=Group(rig64,"Cup");Material m=i%4==0?red:gold;float R=.128f;
   Form(g,Grid(12,1,(u,v)=>{float a=Lerp(-62,62,u)*Deg2Rad;return P(R*Sin(a),CapR*.10f-R*Cos(a),Lerp(.012f,.225f,v));}),m,V.zero,V.one);Form(g,Grid(12,1,(u,v)=>{float a=Lerp(-62,62,u)*Deg2Rad;return P((R+.006f)*Sin(a),CapR*.10f-(R+.006f)*Cos(a),Lerp(.012f,.225f,v));},true),m,V.zero,V.one);Box(g,m,0,-.112f,.226f,.13f,.040f,.010f);}
  for(int k=0;k<2;k++){var g=wheel66[k]=Group(rig64,"Lift wheel",P(LiftX,k==0?LiftLow:LiftHigh,LiftZ));
   for(int s=-1;s<=1;s+=2){Cyl(g,red,s*.082f,0,0,BeltR+.028f,.014f).localEulerAngles=P(0,0,90);for(int i=0;i<5;i++){float a=i*2*PI/5;Cyl(g,cream,s*.092f,.070f*Sin(a),.070f*Cos(a),.020f,.010f).localEulerAngles=P(0,0,90);}Cyl(g,gold,s*.115f,0,0,.026f,.07f).localEulerAngles=P(0,0,90);}}
 }
 void Inlet66Look(float dt){
  guru66+=dt;land66+=dt;party66+=dt;float s=LiftV*(gear64-RollT);
  for(int i=0;i<Cups66;i++){V on=Belt66(s+i*Belt66L/Cups66,out V up,out V way);cup66[i].localPosition=on;cup66[i].localRotation=Q.LookRotation(up,way);}
  for(int k=0;k<2;k++)wheel66[k].localEulerAngles=P(Repeat(s/BeltR*Rad2Deg,360),0,0);
 }
 // the noises of the first stretch; a and b: how long it has been under way, before and now
 void Meet66(float a,float b,int tone){
  bool At(float t)=>a<t&&b>=t;
  if(At(.02f))Rig64Sound("launch",.14f,.9f);
  if(At(RollT))Rig64Sound("nail",.22f,1.15f+.1f*R63);
  if(At(RollT+RideT))Rig64Sound("pass",.20f,1.35f);
  if(At(RollT+RideT+HopT+ChuteT)&&guru66>1.5f){guru66=0;Rig64Sound("guru",.34f,.96f+.08f*R63);}
  if(At(Pre66-SlideT))Rig64Sound("nail",.26f,.7f);
 }

 // ---------------------------------------------------------------- the heap
 readonly int[] who66=new int[seat66.Length];
 // the first free seat; past the last one it waits unseen inside the heap
 int Seat66(int id){for(int i=0;i<who66.Length;i++)if(who66[i]<0){who66[i]=id;return i;}return -1;}
 static V SeatAt66(int seat,int id)=>Box66(seat66[seat>=0?seat:12+id%6]);
 // the one at the hole has gone: one moves up, another into its place, and so on until nothing lies over an empty seat
 void Settle66(int hole){
  while(true){
   int best=-1;float cost=9;V h=seat66[hole];
   for(int i=0;i<who66.Length;i++){if(who66[i]<0||i==hole)continue;V q=seat66[i];bool above=q.y>h.y+.06f,far=Abs(q.y-h.y)<=.06f&&i>hole;if(!above&&!far)continue;float c=(q-h).magnitude-(above?.14f:0);if(c<cost){cost=c;best=i;}}
   if(best<0)break;who66[hole]=who66[best];cap64[who66[hole]].seat=hole;who66[best]=-1;hole=best;
  }
  foreach(int id in line64)if(cap64[id].seat<0){who66[hole]=id;cap64[id].seat=hole;break;}
 }
}
