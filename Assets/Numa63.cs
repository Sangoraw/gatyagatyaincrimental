using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// The great machine on the roof. Every empty shell becomes a ball: nails, then three bowls. What is lost gathers in the
// swamp at the foot, its weight leans the machine toward the winning hole, and one ball through all three empties it.
public partial class PeelStudio {
 static readonly V NumaAt=P(9.6f,0,25.4f);
 const float BallR=Bingo69?.30f:.27f,NailTop=17.35f,NailRow=.46f,GateY=13.75f;
 const int NailRows=8,SwampMax=132;
 static readonly V[] bowlAt={P(-1.75f,11.75f,-1.25f),P(1.75f,8.95f,-1.35f),Bingo69?P(0,11.15f,-2.35f):P(0,5.95f,-1.55f)};
 static readonly float[] bowlR={1.72f,1.72f,Bingo69?3.0f:2.15f};
 static readonly int[] bowlHoles={3,4,5};
 const float BowlLean=Bingo69?48:40,HoleR=Bingo69?.50f:.40f,BowlDeep=Bingo69?.62f:.34f,HoleOut=Bingo69?.64f:.53f,SwampR=.27f;
 Transform numa,numaBody;readonly Transform[] bowl63=new Transform[3];Transform gate63,potWord63;
 Mesh swampMesh;MeshFilter swamp63;int swampShown=-1;Material ballPaint63;readonly Mesh[] ballMesh63=new Mesh[6];
 readonly Material[] lamps63=new Material[3];Material fuku63,reachLamp63;
 class Roll63{public Transform t;public int phase,bowl,tone,lip,hole,slot,goal;public float u,len,turn0,span,late;public V a,b,c;public float[] path;public bool win,prize,on,hope,back;public int heat;public float spin;}
 readonly List<Roll63> rolls63=new List<Roll63>();readonly Stack<Transform> spare63=new Stack<Transform>();
 float launch63,lean63,swampKick;int flying63;
 // what the floors below should be told
 int reach63=-1;float reachAge63,sinceEnd63=99;string call63="";float callAge63=99;Roll63 star63;
 float jackpot63=-1;int jackpotPay63,jackpotShown63;
 struct Fly63{public Transform t;public V p,v,s;public float life;}
 readonly Fly63[] spill63=new Fly63[260];
 int SwampFull63=>old67?Depth68==7?75:130:Full68;
 float Tilt63=>Clamp01((float)d.pot63/SwampFull63);
 float Chance63=>d.pot63>=SwampFull63?1:Max(Fever68?.17f:0,Tilt63<Lean63Start?0:.03f+.17f*Pow(Tilt63,2));
 const float Lean63Start=.35f;    // a machine that still stands straight never pays, and says so
 float Shell63Worth=>Base63*Mult63;

 V BowlPoint(int k,float r,float angle,float up=0){
  float y=BowlDeep*(r/bowlR[k])*(r/bowlR[k])+up;
  return numaBody.InverseTransformPoint(bowl63[k].TransformPoint(P(r*Sin(angle),y,-r*Cos(angle))));
 }
 static float HoleRing(int k)=>bowlR[k]*HoleOut;
 static float HoleAngle(int k,int h)=>h*2*PI/bowlHoles[k];   // hole 0, the winning one, faces the viewer
 Mesh Tinted63(int tone){
  var m=Instantiate(little);m.SetUVs(0,new List<Vector2>(lu));var c=new Color32[m.vertexCount];Color ink=swatch[tone];ink.a=.92f;for(int i=0;i<c.Length;i++)c[i]=ink;
  m.colors32=c;m.SetUVs(1,new List<Vector2>(new Vector2[c.Length]));return m;
 }
 void BuildNuma(){
  numa=Group(roofRoot,"福の大台",NumaAt);numaBody=Group(numa,"Body");
  ballPaint63=new Material(stockPlastic){mainTexture=Texture2D.blackTexture};ballPaint63.SetFloat("_Care",1);
  for(int i=0;i<6;i++)ballMesh63[i]=Tinted63(i);
  Material red=Paint("A62A19",.65f,12),cream=Paint("FFE1A0",.45f,12),felt=Paint("14524A",.2f,12),deep=Paint("0F3E3A",.2f,12),wood=Paint("7A4A2A",.4f,12),dark=Paint("0D1716",.1f);
  for(int i=0;i<3;i++)lamps63[i]=new Material(Paint("FFE7A0",0,3));fuku63=new Material(Paint("FFD24A",0,3));reachLamp63=new Material(Paint("FF4A32",0,3));
  var pit63=Paint("040706",0,3);var disc63=Grid(56,3,(u,v)=>P(v*Sin(2*PI*u),.10f*v*v*.4f,-v*Cos(2*PI*u)));
  var old=still;still=Group(null,"Numa parts");var p=still;
  const float half=4.9f,high=20.2f;
  Box(p,felt,0,high*.5f+.3f,.2f,2*half,high-.6f,.3f);
  for(int i=0;i<13;i++){float a=(-60+10*i)*Deg2Rad;Box(p,i%2==0?deep:cream,Sin(a)*3.6f,16.2f+Cos(a)*2.4f,.035f,.09f,4.6f,.02f).localEulerAngles=P(0,0,-a*Rad2Deg);}
  for(int s=-1;s<=1;s+=2){
   Box(p,red,(half+.42f)*s,high*.5f,-.3f,.9f,high,1.5f);Box(p,cream,(half-.06f)*s,high*.5f,-.75f,.16f,high-1,.62f);Box(p,brass,(half+.42f)*s,high*.5f,-1.07f,.16f,high,.05f);
  }
  Box(p,red,0,.36f,-.7f,2*half+2.6f,.72f,3.1f);Box(p,brass,0,.735f,-.7f,2*half+2.64f,.04f,3.14f);
  Round(p,red,0,19.15f,-.55f,11.4f,2.1f,.9f,.4f);Round(p,cream,0,19.15f,-.98f,10.6f,1.55f,.2f,.3f);Word(p,"八花　福の大台",P(0,19.13f,-1.12f),1.02f,"A62A19");
  // nails, side pockets and the gate
  for(int r=0;r<NailRows;r++)for(int i=-4;i<=4;i++){
   float x=i*1f+(r%2==0?0:.5f);if(Abs(x)>4.3f)continue;
   Cyl(p,brass,x,NailTop-r*NailRow,-.32f,.04f,.62f,true);Ball(p,brass,x,NailTop-r*NailRow,-.66f,.075f);
  }
  for(int s=-1;s<=1;s+=2){
   Box(p,cream,s*1.02f,GateY+.12f,-.42f,.09f,.62f,.6f).localEulerAngles=P(0,0,s*24);
   Round(p,brass,s*2.7f,GateY-.02f,-.42f,1.2f,.5f,.66f,.1f);Round(p,Paint("2A6FD0",.6f),s*2.7f,GateY-.02f,-.77f,1.04f,.36f,.05f,.08f);Word(p,"コイン",P(s*2.7f,GateY-.02f,-.82f),.24f,"FFF0B8");
  }
  Round(p,brass,0,GateY-.36f,-.4f,1.75f,.3f,.7f,.08f);Word(p,"入　口",P(0,GateY-.36f,-.79f),.27f,"7A1D12");
  // bowls
  string[] label={"一","二","三"};
  for(int k=Bingo69?3:0;k<3;k++){
   float R=bowlR[k];var at=bowlAt[k];
   Box(p,red,at.x,at.y-.75f,-.25f,.5f,1.5f,.9f);Box(p,brass,at.x,at.y-.62f,-.72f,.62f,.12f,.12f);
   Round(p,red,at.x+(k==1?-3.35f:k==0?3.4f:3.45f),at.y+.35f,-.12f,1.15f,1.15f,.3f,.2f);Round(p,cream,at.x+(k==1?-3.35f:k==0?3.4f:3.45f),at.y+.35f,-.29f,.95f,.95f,.06f,.16f);
   Word(p,label[k]+"段目",P(at.x+(k==1?-3.35f:k==0?3.4f:3.45f),at.y+.35f,-.36f),.27f,"A62A19");
  }
  // the swamp
  Box(p,dark,0,2.55f,-.1f,9.1f,3.5f,.12f);for(int s=-1;s<=1;s+=2)Box(p,red,s*4.62f,2.55f,-.85f,.24f,3.6f,1.55f);
  Box(p,red,0,4.42f,-1.56f,9.5f,.22f,.2f);Box(p,brass,0,4.55f,-1.56f,9.5f,.05f,.22f);
  Round(p,red,0,1.02f,-1.62f,4.6f,.62f,.16f,.12f);Round(p,cream,0,1.02f,-1.71f,4.35f,.44f,.05f,.1f);Word(p,Bingo69?"空　カ　プ　セ　ル":"沼　に　貯　ま　っ　た　玉",P(0,1.02f,-1.76f),.2f,"A62A19");
  // sunbursts behind the bowls, channels between them
  for(int k=Bingo69?2:0;k<3;k++){var at=bowlAt[k];float R=bowlR[k];int rays=k==2?28:20;
   for(int i=0;i<rays;i++){float a=i*2*PI/rays,r0=R*.7f,r1=R+(k==2?1.05f:.75f);Box(p,k==2?i%2==0?red:cream:i%2==0?cream:deep,at.x+Sin(a)*(r0+r1)*.5f,at.y+.25f+Cos(a)*(r0+r1)*.5f,.02f,k==2?.40f:.36f,r1-r0,.03f).localEulerAngles=P(0,0,-a*Rad2Deg);}}
  for(int k=Bingo69?2:0;k<2;k++){V a=bowlAt[k]+P(0,-.95f,.35f),b=bowlAt[k+1]+P(k==0?-.95f:.95f,1.15f,.2f);for(int s=-1;s<=1;s+=2)for(int i=0;i<9;i++){V u=V.Lerp(a,b,i/9f),w=V.Lerp(a,b,(i+1)/9f);u.y+=.45f*Sin(i/9f*PI);w.y+=.45f*Sin((i+1)/9f*PI);Rail60(p,u+P(0,0,.22f*s),w+P(0,0,.22f*s),brass,.035f);}}
  if(Bingo69){bowl63[2]=Group(numaBody,"Bowl 3",bowlAt[2]);bowl63[2].localEulerAngles=P(-BowlLean,0,0);Box(p,red,0,10.4f,-1.0f,.7f,1.3f,2.0f);BuildCard69(p,red,cream,dark);}
  // the pipe that brings the shells up from the shop
  Cyl(p,Paint("BFE6EA",.9f,1,.24f),6.1f,9.4f,-.5f,.42f,18.8f);for(int i=0;i<9;i++)Cyl(p,brass,6.1f,.9f+i*2.25f,-.5f,.47f,.13f);
  Cyl(p,brass,5.2f,18.1f,-.5f,.42f,1.9f).localEulerAngles=P(0,0,70);
  BakeFixtures();
  still.SetParent(numaBody,false);still.localPosition=V.zero;still=old;
  for(int i=0;i<66;i++){
   bool top=i>=48;float x=top?(i-56.5f)*.6f:(i%2==0?-1:1)*(half+.75f),y=top?18.02f:.95f+(i/2)*.76f;
   Ball(numaBody,lamps63[top?i%3:(i/2)%3],x,y,top?-1.06f:-1.0f,.095f);
  }
  for(int k=Bingo69?2:0;k<3;k++){
   var b=bowl63[k]=bowl63[k]?bowl63[k]:Group(numaBody,"Bowl "+(k+1),bowlAt[k]);b.localEulerAngles=P(-BowlLean,0,0);float R=bowlR[k];
   Form(b,Grid(72,16,(u,v)=>P(R*v*Sin(2*PI*u),BowlDeep*v*v,-R*v*Cos(2*PI*u))),k==2?Paint("B3261E",.8f,12):Paint("F3E2B8",.75f,12),V.zero,V.one);
   for(int i=0;i<(k==2?26:18);i++){float a=(i+.5f)*2*PI/(k==2?26:18);Ball(b,lamps63[i%3],(R+.16f)*Sin(a),BowlDeep-.04f,-(R+.16f)*Cos(a),.075f);}
   Form(b,Grid(72,4,(u,v)=>P(R*(1-.35f*v)*Sin(2*PI*u),BowlDeep-.75f*v,-R*(1-.35f*v)*Cos(2*PI*u))),red,V.zero,V.one);
   Rim(b,brass,R,BowlDeep+.02f,.075f);Rim(b,Paint("A62A19",.6f),R*(Bingo69?.92f:.80f),BowlDeep*(Bingo69?.846f:.64f)+.022f,.022f);if(Bingo69)Rim(b,Paint("F3E2B8",.6f),R*.40f,BowlDeep*.16f+.012f,.018f);
   for(int h=0;h<bowlHoles[k];h++){
    float a=HoleAngle(k,h),r=HoleRing(k),y=BowlDeep*HoleOut*HoleOut;var hole=Group(b,"Hole",P(r*Sin(a),y+.012f,-r*Cos(a)));float slope=2*BowlDeep*HoleOut/R;hole.localRotation=Q.FromToRotation(V.up,P(-slope*Sin(a),1,slope*Cos(a)).normalized);
    if(Bingo69)shine69[h]=new Material(Paint("FFE7A0",0,3));Form(hole,disc63,Bingo69?shine69[h]:h==0?fuku63:Paint("2B3A44",.6f),P(0,.008f,0),V.one*HoleR*(Bingo69?1.36f:h==0?1.34f:1.2f));Form(hole,disc63,pit63,P(0,.02f,0),V.one*HoleR);if(h==0||Bingo69)Rim(hole,Bingo69?Paint("FFE9BE",.6f):brass,HoleR*1.36f,.02f,Bingo69?.045f:.03f);
    if(h==0&&!Bingo69){var w=Group(hole,"mark",P(0,.07f,-HoleR*1.78f));w.localEulerAngles=P(90,0,0);Word(w,k==2?"福":"当",V.zero,k==2?.44f:.34f,k==2?"FFE45A":"C42A18");}
   }
  }
  if(Bingo69){var mid=Group(bowl63[2],"Drain",P(0,.012f,0));Form(mid,disc63,Paint("2B3A44",.6f),P(0,.008f,0),V.one*HoleR*1.2f);Form(mid,disc63,pit63,P(0,.02f,0),V.one*HoleR);var w=Group(mid,"mark",P(0,.09f,-HoleR*1.75f));w.localEulerAngles=P(90,0,0);Word(w,"はずれ",V.zero,.26f,"FFE9BE");BuildLive69();}
  swampMesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};swamp63=Form(numaBody,swampMesh,ballPaint63,V.zero,V.one,"Swamp").GetComponent<MeshFilter>();
  gate63=Form(numaBody,cube,Paint("BFE6EA",.9f,1,.16f),P(0,2.62f,-1.58f),P(9.05f,3.42f,.05f));
  for(int i=0;i<spill63.Length;i++){var t=Form(roofRoot,ballMesh63[i%6],ballPaint63,V.zero,V.one*BallR);t.gameObject.SetActive(false);spill63[i].t=t;}
  foreach(var t in roofRoot.GetComponentsInChildren<Transform>(true))t.gameObject.layer=11;
  var own=new Dictionary<Material,Material>();
  foreach(var r in numa.GetComponentsInChildren<MeshRenderer>(true)){var m=r.sharedMaterial;if(!m||m==ballPaint63||!m.HasProperty("_Care")||m.GetFloat("_Kind")==3)continue;if(!own.TryGetValue(m,out var c)){c=own[m]=new Material(m);care63.Add(c);}r.sharedMaterial=c;}
  Care63();
 }
 readonly List<Material> care63=new List<Material>();float cared63=-1;
 // Every floor that comes back and every jackpot shakes some of the rust off.
 float Rust63=>(trial?Whole70:Restored)?0:Clamp(.62f-.09f*(7-d.bottom)-.08f*d.jackpots63,.08f,.62f);
 void Care63(){float w=1-Rust63;if(Abs(w-cared63)<.004f)return;cared63=cared63<0?w:MoveTowards(cared63,w,.004f);foreach(var m in care63)m.SetFloat("_Care",cared63);}
 V SwampSeat(int i){
  int row=0,k=i;while(true){int n=row%2==0?16:15;if(k<n)break;k-=n;row++;}
  float j=Sin(i*12.9f)*.05f;return P((k-(row%2==0?7.5f:7))*.555f+j,1.42f+row*.40f,-.78f+.34f*((i*7%5)/4f-.5f)*2);
 }
 void Swamp63(int count){
  // every ball is made once; how many are there is only how much of the mesh is drawn
  count=Clamp(count,0,SwampMax);if(swampShown==count)return;swampShown=count;int shown=count;
  if(swampMesh.vertexCount==0){count=SwampMax;
  int n=lv.Length;var vs=new V[count*n];var ns=new V[count*n];var us=new Vector2[count*n];var cs=new Color32[count*n];var ts=new int[count*lt.Length];
  for(int i=0;i<count;i++){
   V at=SwampSeat(i);Q q=Q.Euler(i*47%360,i*91%360,i*29%360);const float BallR=SwampR;Color c=swatch[(i*5+i/7)%6];c.a=.58f+.34f*Clamp01(i/60f);Color32 ink=c;
   for(int j=0;j<n;j++){int m=i*n+j;vs[m]=at+q*(lv[j]*BallR);ns[m]=q*ln[j];us[m]=lu[j];cs[m]=ink;}
   for(int j=0;j<lt.Length;j++)ts[i*lt.Length+j]=lt[j]+i*n;
  }
  swampMesh.Clear();swampMesh.vertices=vs;swampMesh.normals=ns;swampMesh.uv=us;swampMesh.uv2=new Vector2[vs.Length];swampMesh.colors32=cs;swampMesh.triangles=ts;swampMesh.RecalculateBounds();swampMesh.UploadMeshData(false);}
  swampMesh.SetSubMesh(0,new UnityEngine.Rendering.SubMeshDescriptor(0,shown*lt.Length),UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds|UnityEngine.Rendering.MeshUpdateFlags.DontValidateIndices);
 }

 // ---- play
 void Send63(int n){
  n=Clamp(n,0,d.stored);if(n==0)return;
  d.stored-=n;d.queue63+=n;int paid=Max(1,RoundToInt(n*.12f*Shell63Worth));Earn68(paid,true);lastSend63=n;sendAge63=0;sendPaid63=paid;dirty=true;Save();
 }
 int lastSend63,sendPaid63;float sendAge63=99;
 float Pace63=>1+Clamp01((d.queue63-10)/50f)*.9f;
 Roll63 Launch63(){
  var b=new Roll63{t=spare63.Count>0?spare63.Pop():Form(numaBody,ballMesh63[0],ballPaint63,V.zero,V.one*BallR,"Ball"),tone=R63>.0f?UnityEngine.Random.Range(0,6):0,on=true};
  b.t.gameObject.layer=11;b.t.GetComponent<MeshFilter>().sharedMesh=ballMesh63[b.tone];b.t.gameObject.SetActive(true);
  d.dryReach63++;bool must=d.dryReach63>=(d.pot63>=SwampFull63?6:Dry68);
  int draw=DrawBoard(100);int gate=Fever68?60:34;if(Bingo69){b.win=Enters69();b.prize=!b.win&&draw<26;}else{b.win=must||draw<gate;b.prize=!b.win&&draw<gate+22;if(must){b.slot=1;d.dryReach63=0;}}
  // walk down the nails to the wanted place
  float goal=b.win?(R63-.5f)*.7f:(R63>.5f?1:-1)*(b.prize?2.7f+(R63-.5f)*.3f:R63>.5f?1.75f:4.0f);
  b.path=new float[NailRows+2];b.path[0]=Clamp(goal+(R63-.5f)*3.4f,-3.6f,3.6f);
  for(int r=1;r<=NailRows+1;r++){float left=NailRows+1-r,step=(goal-b.path[r-1])/(left+1);b.path[r]=r==NailRows+1?goal:Clamp(b.path[r-1]+step+(R63>.5f?.42f:-.42f)*Min(1,left*.5f),-4.35f,4.35f);}
  b.a=P(4.7f,18.05f,-.45f);b.b=P(b.path[0],NailTop+.36f,-.45f);b.phase=0;b.len=.55f;flying63++;return b;
 }
 void Enter63(Roll63 b,int k){
  if(Bingo69){Enter69(b);return;}
  b.phase=3;b.bowl=k;b.u=0;b.turn0=PI*(k==1?1.25f:.75f);
  int n=bowlHoles[k];bool pass=b.slot>0&&k<2||DrawBoard(1000)<1000*(k<2?Pass68(k):Chance63);b.win=pass;bool lucky=Chance63>0;if(k==2)FeverBall68();
  int next=k%2==0?1:n-1;               // the hole just past the winning one, the way the ball rolls
  bool scare=pass?DrawBoard(100)<50:DrawBoard(100)<(k==2?82:60);
  if(pass){b.hole=0;b.lip=scare?n-next==0?0:(n-next)%n:0;}else{b.hole=scare?next:1+DrawBoard(n-1);b.lip=scare?0:b.hole;}
  b.hope=k==2&&lucky;b.back=false;b.heat=k==2&&b.hope?Heat68(pass):0;if(k==2&&!pass&&b.heat==2){b.hole=next;b.lip=0;}if(k==2&&pass&&R63<.30f){b.back=true;b.hole=next;b.lip=0;}float dir=k%2==0?1:-1,turns=b.hope?3:2;   // the long look at the hole is kept for a ball that can go inb.spin=dir;
  float lip=HoleAngle(k,b.lip)-dir*(HoleR*.92f/HoleRing(k));float whole=Repeat((lip-b.turn0)*dir,2*PI)+2*PI*turns;b.span=dir*whole;
  b.len=k==0?2.7f:k==1?3.6f:b.hope?7.4f:4.4f;
  if(k>0&&k>=reach63){reach63=k;reachAge63=0;star63=b;d.dryReach63=0;int pay=Max(1,RoundToInt((k==2?3.5f:1.5f)*Shell63Worth));Earn68(pay,true);Drip63(k==2?9:4);if(k==2){d.reaches63++;Call63(Third68(b.heat,pay),3);callHeat68=b.heat;if(b.heat==2)Voice63("hot",.9f);}else Call63("二段目へ　＋"+Coin68(pay),2);}
 }
 void Call63(string words,int level){call63=words;callAge63=0;callLevel63=level;callHeat68=level==3?1:0;Voice63(level==3?"reach3":"reach2",level==3?.9f:.6f);}
 int callLevel63;
 V OnBowl(Roll63 b,out bool sunk){
  int k=b.bowl;float t=b.u,ring=HoleRing(k),R=bowlR[k];sunk=false;
  float A=k==2?.60f:.70f,B=k==2?.90f:.86f;float end=b.turn0+b.span;
  if(t<A){float s=t/A,e=1-Pow(1-s,1.75f);return BowlPoint(k,Lerp(R*.90f,ring*1.02f,Pow(s,.8f)),b.turn0+b.span*e,BallR);}
  float half=HoleR/ring;
  if(t<B){
   float s=(t-A)/(B-A),w=Sin(s*PI*(k==2?5:2))*(.30f*(1-s)+.06f);   // it hangs on the edge
   return BowlPoint(k,ring*(1+.05f*Sin(s*PI*3)),end+b.spin*half*(.28f*Smooth(s)+w),BallR-.05f*Smooth(s));
  }
  {
   float s=(t-B)/(1-B),from=end+b.spin*half*.28f;float to=HoleAngle(k,b.hole);to=from+b.spin*Repeat((to-from)*b.spin,2*PI);if(b.hole==b.lip)to=from+Mathf.DeltaAngle(from*Rad2Deg,HoleAngle(k,b.hole)*Rad2Deg)*Deg2Rad;
   float roll=b.hole==b.lip?Smooth(s/.45f):Smooth(s/.72f),drop=b.hole==b.lip?Clamp01((s-.25f)/.75f):Clamp01((s-.70f)/.30f);sunk=drop>0;
   float skirt=b.hole==b.lip?0:.42f*Sin(PI*Clamp01(s/.72f));
   return BowlPoint(k,ring*(1+skirt),Lerp(from,to,roll),BallR-.05f-1.25f*drop*drop);
  }
 }
 void Settle63(Roll63 b){   // this ball is done
  d.queue63=Max(0,d.queue63-1);flying63--;b.on=false;b.t.gameObject.SetActive(false);spare63.Push(b.t);dirty=true;
 }
 void Lost63(Roll63 b,V at){
  b.phase=5;b.u=0;b.a=at;int seat=Min(SwampSeen68(d.pot63+swampOnWay++),SwampMax-1);b.b=SwampSeat(Max(0,seat));b.len=Clamp(Sqrt(Max(.1f,at.y-b.b.y)*2/22f),.25f,1.1f);
  if(star63==b&&(Bingo69||b.bowl==reach63)){sinceEnd63=0;if(reach63==2||Bingo69&&feverTry68){Voice63("miss",.8f);FeverLost68();}reach63=-1;star63=null;}
 }
 int swampOnWay;
 void Numa63(float dt){
  if(!trial||numa==null||dt<=0||tour)return;
  sendAge63+=dt;reachAge63+=dt;sinceEnd63+=dt;callAge63+=dt;
  if(jackpot63>=0)JackpotTick63(dt);
  bool busy=jackpot63>=0&&jackpot63<5.5f;
  Climb64(dt);launch63-=dt;if(d.returns63>0&&!Asleep64)wake63+=dt;
  if(!busy&&d.queue63-way64>flying63&&launch63<=0&&flying63<34){rolls63.Add(Launch63());launch63=Lerp(.44f,.085f,Clamp01((d.queue63-3)/40f));if(Hear63)Voice63("launch",.16f,.9f+.25f*R63);}
  bool taken=false;foreach(var b in rolls63)if(b.on&&(b.phase==3&&b.bowl==2||b.phase>=6))taken=true;
  for(int i=0;i<rolls63.Count;i++){
   var b=rolls63[i];if(!b.on)continue;
   if(busy&&b.phase!=5)continue;
   float speed=b.phase==3&&b.bowl==2||b.phase>=6?1:Pace63;b.u+=dt*speed/b.len;V at=b.t.localPosition,was=at;
   switch(b.phase){
    case 0:at=V.Lerp(b.a,b.b,b.u)+V.up*.5f*Sin(PI*Clamp01(b.u));if(b.u>=1){b.phase=1;b.u=0;b.late=0;b.len=.235f;}break;
    case 1:{
     int r=(int)b.late;float f=Clamp01(b.u);float x=Lerp(b.path[r],b.path[r+1],f);at=P(x,NailTop+.36f-NailRow*r+.17f*Sin(PI*f)-NailRow*f*f,-.45f);
     if(b.u>=1){b.u=0;b.late++;if(Hear63&&R63<.6f)Voice63("nail",.10f,.8f+.6f*R63);if(b.late>=NailRows+1){
      if(b.win){b.phase=2;b.a=at;if(Bingo69)b.bowl=2;b.b=BowlPoint(b.bowl,bowlR[b.bowl]*.90f,PI*.75f,BallR);b.len=.62f;}
      else if(b.prize){int pay=Max(1,RoundToInt(.9f*Shell63Worth));Earn68(pay,true);Pop63Coins(numaBody.TransformPoint(at),6);Drip63(3);if(Hear63)Voice63("pocket",.42f,1);Settle63(b);}
      else Lost63(b,at);}}
     break;}
    case 2:at=V.Lerp(b.a,b.b,b.u)+V.up*(.55f*Sin(PI*Clamp01(b.u)));at.z-=.35f*Sin(PI*Clamp01(b.u));if(b.u>=1){int k=b.bowl;if(k==2&&taken){b.u=1;at=b.b+P(-.7f,.35f+.05f*Sin(Time.time*6),0);break;}if(k==2)taken=true;Enter63(b,k);at=b.b;}break;
    case 3:{
     bool sunk;at=Bingo69?OnPlate69(b):OnBowl(b,out sunk);
     if(b.u>=1&&Bingo69){if(b.back){b.phase=6;b.u=0;b.len=2.9f;Voice63("miss",.8f);}else if(b.hole<5)Fall69(b,at);else Lost63(b,at);}
     else if(b.u>=1){
      if(b.win&&b.bowl<2){b.phase=2;b.a=at;b.bowl++;int k=b.bowl;b.b=BowlPoint(k,bowlR[k]*.90f,PI*(k==1?1.25f:.75f),BallR);b.u=0;b.len=.8f;if(Hear63)Voice63("pass",.7f,1+.12f*k);}
      else if(b.win&&b.back){b.phase=6;b.u=0;b.len=2.9f;Voice63("miss",.8f);}
      else if(b.win){Settle63(b);StartJackpot63();}
      else Lost63(b,at);
     }
     break;}
    case 6:case 7:case 8:if(Bingo69){Step69(b,ref at,dt*speed);break;}else{
     float old=b.u-dt/b.len;at=Back68(b,out _);if(old<.20f&&b.u>=.20f)Voice63("gatan",.5f,1.3f);if(old<.46f&&b.u>=.46f){Call63("まだだ！！　復活",3);callHeat68=2;Voice63("back",.62f);}
     if(b.u>=1){Settle63(b);StartJackpot63();}
     break;}
    case 5:{
     float f=Clamp01(b.u);at=P(Lerp(b.a.x,b.b.x,Smooth(f)),Lerp(b.a.y,b.b.y,f*f),Lerp(b.a.z,b.b.z,Smooth(f*1.4f)));if(Bingo69&&b.a.y>9)at=Beside69(b,f);
     if(b.u>=1){float tilt=Tilt63;d.pot63++;if(!Bingo69)Tip68(tilt);d.potCoin63=Min(9e8f,d.potCoin63+.40f*Shell63Worth*Pot63);swampOnWay=Max(0,swampOnWay-1);swampKick=1;if(Hear63)Voice63("swallow",.30f,.8f+.35f*R63);Settle63(b);}
     break;}
   }
   if(!b.on)continue;
   V go=at-was;if(go.sqrMagnitude>1e-6f&&go.sqrMagnitude<4)b.t.localRotation=Q.AngleAxis(go.magnitude/BallR*Rad2Deg,V.Cross(V.up,go).normalized+V.right*.001f)*b.t.localRotation;
   b.t.localPosition=at;
  }
  rolls63.RemoveAll(b=>!b.on);if(d.queue63<flying63)d.queue63=flying63;
  if(rolls63.Count==0&&d.queue63>0&&flying63!=0)flying63=0;
  NumaLook(dt);
 }
 bool Hear63=>d.rooftop||menu==Page.Bingo||relayNear63>.05f;
 float relayNear63;
 float wake63;
 void NumaLook(float dt){
  Care63();swampKick*=Exp(-dt*7);if(jackpot63<0||jackpot63>5.4f)Swamp63(SwampSeen68(d.pot63));Aura68();
  lean63=Lerp(lean63,Bingo69?0:Tilt63,1-Exp(-dt*1.6f));if(Bingo69)Look69(dt);numaBody.localEulerAngles=P(0,0,-1.9f*lean63+.16f*swampKick*Sin(Time.time*40));bowl63[2].localEulerAngles=P(-BowlLean-3.5f*lean63,0,0);
  float beat=jackpot63>=0?14:reach63==2?7:Fever68?9:reach63==1?4:1.6f;
  for(int i=0;i<3;i++){bool lit=wake63>.5f+.45f*i&&((int)(Time.time*beat)+i)%3==0||jackpot63>=0&&(int)(Time.time*(d.calm63?3:16))%2==0;lamps63[i].SetColor("_Tint",C(lit?reach63==2||jackpot63>=0?"FFE34A":"FFE7A0":"7A4B22"));}
  float g=(wake63>1.9f?1:.25f)*(.75f+.25f*Sin(Time.time*(reach63==2?15:4)));fuku63.SetColor("_Tint",new Color(1*g,.80f*g,.22f*g));
 }
 // ---- everything pours out
 void StartJackpot63(){
  FeverStart68();jackpot63=0;jackpotPay63=Max(1,RoundToInt(Min(1.5e9f,(Bingo69&&lines69.Count>1?1.5f:1)*d.potCoin63+(d.chain68>1?70+20*Min(10,d.chain68):6)*Shell63Worth*Pot63)));jackpotShown63=0;Earn68(jackpotPay63,true);d.potCoin63=0;full63=Bingo69?lines69.Count>1:d.pot63>=.9f*SwampFull63;jackpotBalls63=Max(30,SwampSeen68(d.pot63));d.pot63=0;d.jackpots63++;d.cap68=CapAt68;d.dryReach63=0;swampOnWay=0;if(Bingo69)d.card69=NewCard69();
  reach63=-1;star63=null;dirty=true;Save();Voice63("jackpot",1);rained63=0;
 }
 bool full63;int jackpotBalls63;float rained63,poured63;
 void JackpotTick63(float dt){
  float was=jackpot63;jackpot63+=dt;
  if(was<.9f&&jackpot63>=.9f){Voice63("flood",.9f);poured63=0;}
  float open=Smooth((jackpot63-.75f)/.35f)*(1-Smooth((jackpot63-5.2f)/.4f));gate63.localPosition=P(0,2.62f-3.1f*open,-1.58f);
  if(jackpot63>.9f&&jackpot63<5.0f){
   float left=1-Clamp01((jackpot63-.9f)/3.6f);Swamp63(RoundToInt(Min(jackpotBalls63,SwampMax)*left));
   poured63+=dt*(d.calm63?42:86);while(poured63>1){poured63--;for(int i=0;i<spill63.Length;i++){ref Fly63 f=ref spill63[i];if(f.t.gameObject.activeSelf)continue;
    f.p=NumaAt+P((R63-.5f)*7.6f,1.5f+2.3f*R63*left,-1.9f);f.v=P((R63-.5f)*4.6f,2.6f+3.4f*R63,-4.4f-4.2f*R63);f.s=P(R63*700,R63*500,R63*700);f.life=2.6f+R63;f.t.gameObject.SetActive(true);f.t.localScale=V.one*BallR;break;}}
  }
  for(int i=0;i<spill63.Length;i++){
   ref Fly63 f=ref spill63[i];if(!f.t.gameObject.activeSelf)continue;
   f.life-=dt;f.v.y-=13*dt;f.p+=f.v*dt;if(f.p.z<NumaAt.z-10.5f){f.p.z=NumaAt.z-10.5f;f.v.z=Abs(f.v.z)*.3f;}if(f.p.y<BallR){f.p.y=BallR;f.v=P(f.v.x*.72f,Abs(f.v.y)*.48f,f.v.z*.72f);}
   f.t.localPosition=f.p;f.t.Rotate(f.s*dt);if(f.life<.3f)f.t.localScale=V.one*BallR*Max(.01f,f.life/.3f);if(f.life<=0)f.t.gameObject.SetActive(false);
  }
  JackpotFloor63(dt,was);
  if(jackpot63>9.5f){jackpot63=-1;if(Fever68){Call63("福タイム　はじまり！",3);callHeat68=2;Voice63("fever",.58f);}foreach(var f in spill63)f.t.gameObject.SetActive(false);}
 }
}
