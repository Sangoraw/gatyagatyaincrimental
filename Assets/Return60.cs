using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 const float Roll60=3.34f,Trip60=3.82f,Gap60=.42f;
 [System.Serializable] class Load60 { public float left; public int balls,tone; }
 bool Valid60(Ledger a){
  if(a.rail60==null)return true;
  int owed=0;float prior=0;
  if(a.rail60.Count>24)return false;
  foreach(var packet in a.rail60){
   if(packet==null||packet.balls<1||packet.balls>Count*3||packet.tone<0||packet.tone>5||!(packet.left>prior&&packet.left<15))return false;
   prior=packet.left;owed+=packet.balls;
  }
  return owed+(a.hole!=0&&!a.special?1:0)<=a.sent+a.bonusBalls;
 }
 int Pending60(){
  int n=0;if(d.rail60!=null)foreach(var packet in d.rail60)n+=packet.balls;
  return n;
 }
 void LoadRail60(int n){
  if(d.rail60==null)d.rail60=new System.Collections.Generic.List<Load60>();
  var list=d.rail60;
  // Long deposits travel as grouped loads. Their full ball count stays reserved.
  int groups=Min(n,14);
  for(int k=0;k<groups;k++){
   int shots=((k+1)*n/groups-k*n/groups)*PerShell;
   float arrive=list.Count==0?Trip60:Max(Trip60,list[list.Count-1].left+Gap60);
   if(arrive>Trip60+14*Gap60){list[list.Count-1].balls+=shots;continue;}
   list.Add(new Load60{left=arrive,balls=shots,tone=Clamp(d.shellColor57,0,5)});
  }
 }
 void Advance60(ref float dt){
  if(d.rail60==null||d.rail60.Count==0)return;
  bool waiting=d.hole==0&&!spinning&&!Carnival&&queued==Pending60();
  float used=waiting?Min(dt,d.rail60[0].left):0;
  foreach(var packet in d.rail60)packet.left-=dt;
  while(d.rail60.Count>0&&d.rail60[0].left<=0)d.rail60.RemoveAt(0);
  dt-=used;
 }
 readonly Transform[] shells60=new Transform[10],rotors60=new Transform[2];
 readonly MeshRenderer[] paint60=new MeshRenderer[10],lights60=new MeshRenderer[8];
 Transform gate60,lever60;float pan60;
 const float Slot60=-1.18f;
 V Lane60(int lane,float a){
  float s=lane==1?-1:1;
  return P(s*(.545f-1.09f*a),2.155f-.548f*lane-.188f*a,Slot60);
 }
 V Turn60(int lane,float a){
  float s=lane==1?-1:1;
  return Lane60(lane,1)+P(-s*.181f*Sin(PI*a),-.18f*(1-Cos(PI*a)),0);
 }
 V Route60(float t,out float roll){
  roll=0;
  if(t<.25f)return Lane60(0,0)+V.up*.229f*(1-t*t/.0625f);
  t-=.25f;
  for(int i=0;i<3;i++){
   float f=Clamp01(t/.74f);float a=f*(.64f+.36f*f);
   roll+=(i==1?-1:1)*a*632f;
   if(t<.74f)return Lane60(i,a);
   t-=.74f;
   if(i==2)break;
   if(t<.28f)return Turn60(i,t/.28f);
   t-=.28f;
  }
  float v=Clamp01(t/.31f);
  return Lane60(2,1)+P(-.118f*Sin(v*PI*.66f),-.392f*v*v,0);
 }
 void Rail60(Transform p,V a,V b,Material m,float w){
  var t=Box(p,m,0,0,0,w,(b-a).magnitude+.006f,w);
  t.localPosition=(a+b)*.5f;t.localRotation=Q.FromToRotation(V.up,b-a);
 }
 void MakeReturn60(Transform p){

  var lacquer=Paint("AD291B",.58f,12);var ivory=Paint("FFE4A6",.47f,12);
  var sea=Paint("154443",.38f,12);var gold=Paint("F4AC3C",.74f,12);
  Round(p,coal,0,.105f,-.63f,1.84f,.21f,1.97f,.07f);
  Round(p,lacquer,0,1.4f,-.29f,1.96f,2.62f,1.32f,.105f);
  Round(p,brass,0,1.55f,-.95f,1.87f,2.21f,.065f,.08f);
  Round(p,sea,0,1.55f,-.99f,1.79f,2.15f,.06f,.07f);
  Round(p,ivory,0,2.595f,-1.01f,1.97f,.367f,.156f,.08f);
  Word(p,"★  空カプセル回収  ★",P(0,2.603f,-1.101f),.161f,"A92614");
  Round(p,ivory,0,.347f,-1.25f,1.94f,.441f,.735f,.067f);
  Round(p,lacquer,0,.349f,-1.628f,1.77f,.306f,.035f,.05f);
  Word(p,"◀　八 花　福 の 輪",P(0,.353f,-1.658f),.149f,"FFF5D3");
  for(int s=-1;s<=1;s+=2){
   Box(p,brass,s*.904f,1.47f,-1.063f,.038f,1.864f,.144f);
   for(int j=0;j<7;j++)Ball(p,j%2==0?on47:gold,s*.904f,.69f+j*.254f,-1.155f,.031f);
  }
  port57=Group(p,"投入口",P(.545f,2.335f,Slot60));
  Round(port57,brass,0,0,.013f,.55f,.181f,.33f,.046f);
  Round(port57,coal,0,0,-.161f,.49f,.131f,.029f,.035f);
  Word(p,"こ こ か ら　▶",P(-.104f,2.33f,-1.067f),.095f,"FFD688");
  for(int i=0;i<3;i++){
   for(int s=-1;s<=1;s+=2){
    var offset=P(0,-.086f,.062f*s);
    Rail60(p,Lane60(i,0)+offset,Lane60(i,1)+offset,s>0?chrome:gold,.031f);
    if(i<2)for(int j=0;j<14;j++){
     V Edge(float a)=>Turn60(i,a)+P((i==0?-1:1)*.085f*Sin(a*PI),.085f*Cos(a*PI),s*.062f);
     Rail60(p,Edge(j/14f),Edge((j+1)/14f),brass,.024f);
    }
   }
   for(int j=0;j<4;j++){
    V pos=Lane60(i,.08f+j*.28f);
    Cyl(p,chrome,pos.x,pos.y-.094f,Slot60+.045f,.019f,.24f,true);
    Ball(p,lacquer,pos.x,pos.y-.094f,Slot60-.085f,.024f);
   }
   if(i==2)continue;
   var hub=rotors60[i]=Group(p,"風車",Lane60(i,.52f)+P(0,-.264f,.09f));
   for(int j=0;j<6;j++){
    Transform arm=Group(hub,"羽根");arm.localRotation=Q.Euler(0,0,j*60);
    Round(arm,j%2==0?lacquer:ivory,0,.091f,0,.053f,.132f,.042f,.016f);
   }
   Cyl(hub,brass,0,0,-.03f,.052f,.068f,true);Ball(hub,on47,0,0,-.076f,.029f);
  }
  lever60=Group(p,"発射てこ",P(-.368f,.628f,-1.34f));
  Round(lever60,ivory,.032f,0,0,.49f,.044f,.036f,.02f);
  Cyl(lever60,brass,0,0,-.026f,.052f,.044f,true);
  Ball(lever60,lacquer,.27f,0,-.028f,.063f);
  for(int j=0;j<2;j++){
   V axle=Lane60(j,1)-V.up*.18f;
   Cyl(p,brass,axle.x,axle.y,-1.058f,.1f,.04f,true);
   Cyl(p,lacquer,axle.x,axle.y,-1.091f,.085f,.031f,true);
   Word(p,"★",P(axle.x,axle.y,-1.12f),.099f,"FFE48B");
  }
  gate60=Group(p,"受け皿",P(-.643f,.58f,Slot60));
  Cyl(gate60,lacquer,0,0,0,.193f,.14f);Cyl(gate60,coal,0,.071f,0,.162f,.006f);
  Rim(gate60,brass,.192f,.073f,.019f);
  for(int j=0;j<8;j++)lights60[j]=Ball(p,brass,.696f-j*.09f,.683f,-1.078f,.037f).GetComponent<MeshRenderer>();
  for(int i=0;i<shells60.Length;i++){
   var t=shells60[i]=Group(p,"空カプセル");t.localScale=V.one*.098f;
   paint60[i]=Form57(t,-1,lacquer);Form57(t,1,milk);Rim(t,brass,1,0,.033f);
   Ball(t,lacquer,.31f,.42f,-.825f,.088f);
   t.gameObject.SetActive(false);
  }
  Shadow(p,0,.012f,-.58f,3.15f,3.2f);
 }
 void Motion60(){
  int count=0;float twist0=0,twist1=0,kick=0;int shine=0;
  if(d.rail60!=null)foreach(var packet in d.rail60){
   float t=Trip60-packet.left;if(t<0)break;
   if(t>=Roll60){
    float u=(t-Roll60)/.48f;kick=Max(kick,Sin(PI*Clamp01(u*2.3f)));
    shine|=1<<FloorToInt(u*8);continue;
   }
   if(count==shells60.Length)break;
   var shell=shells60[count];shell.gameObject.SetActive(true);
   shell.localPosition=Route60(t,out float spin);
   shell.localRotation=Q.Euler(19,8,spin);
   paint60[count++].sharedMaterial=Paint(colors[packet.tone],.69f,12);
   twist0+=360*Smooth((t-.49f)/.69f);twist1+=360*Smooth((t-1.51f)/.69f);
  }
  for(int i=count;i<shells60.Length;i++)shells60[i].gameObject.SetActive(false);
  rotors60[0].localEulerAngles=P(0,0,twist0);rotors60[1].localEulerAngles=P(0,0,-twist1);
  lever60.localEulerAngles=P(0,0,24*kick);
  gate60.localPosition=P(-.643f,.58f-.047f*kick,Slot60);
  for(int j=0;j<8;j++)lights60[j].sharedMaterial=(shine&(1<<j))!=0?on47:brass;
 }
 void View60(){
  bool has=d.rail60!=null&&d.rail60.Count>0;
  float mix=Running||winTime>0||eventLife46>0?1:Smooth(pan60);
  if(has&&queued==Pending60()&&!spinning&&!Carnival&&d.hole==0)
    mix=Smooth((.48f-d.rail60[0].left)/.48f);
  if(drag57)mix=0;
  if(Running||drag57)pan60=mix;
  var t=roomCam.transform;
  V first=bingoPos+P(0,1.41f,-4.32f);
  V last=big59.TransformPoint(P(0,1.9f,-4.52f));
  t.position=V.Lerp(first,last,mix)-V.forward*.64f*Sin(PI*mix);
  t.LookAt(V.Lerp(bingoPos+P(0,1.41f,-1),big59.TransformPoint(P(0,1.9f,-.49f)),mix));
  roomCam.fieldOfView=53;halo.gameObject.SetActive(false);
 }
}