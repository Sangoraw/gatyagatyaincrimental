using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using V2=UnityEngine.Vector2;
using System.Collections.Generic;
public partial class PeelStudio {
 const float Rad46=.031f, Step46=1f/180;
 const int Moving46=26;
 // Millwork and collisions are laid out from the same board coordinates.
 readonly V2[] cups46={new V2(-.407f,1.50f),new V2(.407f,1.50f),new V2(0,1.233f),new V2(-.31f,.896f),new V2(.31f,.896f)};
 struct Nail46{public V2 p;public float r,boost;}
 readonly List<Nail46> rails46=new List<Nail46>();
 readonly Transform[] fans46=new Transform[2];
 readonly MeshRenderer[] mouth46=new MeshRenderer[5];
 readonly Material[] glowing46=new Material[5],enamel46=new Material[5];
 float eventLife46;
 int award46=-1,square46=-1;
 void MakePinBoard(Transform p){
  var felt=Paint("12483E",.18f,12);var border=Paint("9E5726",.57f);var red=Paint("A32E23",.49f);
  Round(p,border,0,1.379f,-.576f,1.488f,1.355f,.052f,.063f);
  Round(p,felt,0,1.38f,-.609f,1.415f,1.316f,.028f,.056f);
  Round(p,navy,0,.784f,-.633f,1.336f,.095f,.018f,.033f);
  Word(p,"O U T",P(0,.783f,-.654f),.065f,"FFBA69");
  Round(p,coal,0,1.996f,-.644f,.167f,.081f,.032f,.03f);
  Word(p,"▼",P(0,1.991f,-.675f),.066f,"FFE4A2");
  void Pin(float x,float y,float rad=.011f,float bounce=0){
   rails46.Add(new Nail46{p=new V2(x,y),r=rad,boost=bounce});
   if(bounce>0)return;
   Cyl(p,brass,x,y,-.666f,rad,.079f,true);
   Ball(p,Paint("E7C488",.85f,9),x,y,-.711f,rad*1.2f,rad*1.2f,.009f);
  }
  for(int s=-1;s<=1;s+=2){
   Box(p,chrome,s*.688f,1.412f,-.668f,.021f,1.206f,.059f);
   for(int i=0;i<9;i++){
    float a=i*.1745f;
    Pin(s*(.40f+.25f*Sin(a)),1.699f+.25f*Cos(a),.012f);
   }
   for(int j=0;j<3;j++)Pin(s*(.088f+j*.049f),1.945f-j*.05f);
   for(int j=0;j<5;j++)Pin(s*(.668f-j*.041f),1.088f-j*.043f);
   int f=s>0?1:0;
   var t=fans46[f]=Group(p,"Windmill",P(.236f*s,1.555f,-.652f));
   Pin(.236f*s,1.555f,.074f,.56f);
   Cyl(t,brass,0,0,0,.076f,.04f,true);
   for(int i=0;i<6;i++){
    var w=Group(t,"Blade");w.localEulerAngles=P(0,0,60*i);
    Round(w,i%2==0?milk:red,0,.038f,-.025f,.027f,.067f,.021f,.011f);
   }
   Ball(t,chrome,0,0,-.047f,.021f);
  }
  for(int j=0;j<8;j++)for(int k=-4;k<=4;k++){
   float x=.145f*(k+(j%2==1?.5f:0)),y=1.838f-j*.121f;
   if(Abs(x)>.59f||j==0&&Abs(x)>.3f||j==1&&Abs(x)>.46f||j>=6&&Abs(x)>.423f)continue;
   bool clear=true;
   foreach(var c in cups46)if(Abs(x-c.x)<.141f&&Abs(y-c.y)<.123f)clear=false;
   foreach(var item in rails46)if((item.p-new V2(x,y)).sqrMagnitude<Pow(item.r+.081f,2))clear=false;
   if(clear)Pin(x,y);
  }
  for(int k=0;k<5;k++){
   var c=cups46[k];
   enamel46[k]=Paint(dyes[k],.68f,12);glowing46[k]=Paint(dyes[k],.75f,9);
   Cyl(p,brass,c.x,c.y,-.637f,.084f,.018f,true);
   mouth46[k]=Cyl(p,enamel46[k],c.x,c.y,-.65f,.078f,.012f,true).GetComponent<MeshRenderer>();
   Cyl(p,coal,c.x,c.y,-.661f,.054f,.01f,true);
   Hoop(p,brass,P(c.x,c.y,-.669f),.055f,.004f);
   if(k!=2)Word(p,value47[k].ToString(),P(c.x,c.y,-.674f),.085f,"FFF7D7");
   for(int s=-1;s<=1;s+=2)Pin(c.x+s*.063f,c.y+.018f,.014f);
  }
 }
 int CheckPins46(){
  var keep=d;d=Fresh();int seed=0;
  for(int kind=0;kind<2;kind++){
   d.reserved=kind;d.tickets="4";d.boardSeed=434321;int[] hits=new int[5];int lost=0,slow=0;
   for(int k=0;k<600;k++){
    int seed0=d.boardSeed;Release46();int hit=-2;while(hit==-2)hit=Physics46();
    if(d.pinSteps>=1800)slow++;
    if(hit<0)lost++;else {hits[hit]++;if(kind==1&&seed==0)seed=seed0;}
   }
   Debug.Log("PINS46 "+kind+" "+string.Join(",",hits)+" OUT "+lost+" timeout "+slow+" seed "+seed);Check(System.Array.TrueForAll(hits,n=>n>0)&&lost>0&&lost<600,"pins both outcomes "+kind);
  }
  d=keep;return seed;
 }
 void Release46(){
  d.hole=Moving46;d.motion=0;d.pinSteps=0;
  d.px=0;d.py=1.966f;
  d.vx=(DrawBoard(2001)-1000)*.00103f;
  d.vy=-.36f-DrawBoard(301)*.001f;
  d.special=d.reserved>0;dirty=true;
 }
 // A fixed step keeps collisions independent of camera, time scale and frame rate.
 int Physics46()=>StepPin48(ref d.px,ref d.py,ref d.vx,ref d.vy,ref d.pinSteps,d.special);
 int StepPin48(ref float px,ref float py,ref float vx,ref float vy,ref int pinSteps,bool special){
  pinSteps++;
  var pt=new V2(px,py);var speed=new V2(vx,vy);
  // Shake a stalled ball loose without bypassing the pins.
  if(pinSteps>=360&&pinSteps%45==0&&speed.sqrMagnitude<.19f){
   speed.x=(pt.x>0?-1:1)*(.38f+.05f*(pinSteps/45%4));speed.y=.1f;
  }
  speed.y-=4.9f*Step46;
  if(special)foreach(var cup in cups46){
   V2 to=cup-pt;
   if(to.y<0&&to.y>-.22f&&Abs(to.x)<.136f)speed.x+=to.x*76*Step46;
  }
  pt+=speed*Step46;
  if(Abs(pt.x)>.645f){pt.x=Sign(pt.x)*.645f;speed.x=-Sign(pt.x)*Abs(speed.x)*.64f;}
  if(pt.y>1.97f){pt.y=1.97f;speed.y=-Abs(speed.y)*.55f;}
  {
   foreach(var pin in rails46){
    V2 delta=pt-pin.p;float r=pin.r+Rad46;
    if(delta.sqrMagnitude>=r*r)continue;
    V2 normal=delta.normalized;
    pt=pin.p+normal*r;
    float vn=V2.Dot(speed,normal);
    if(vn<0){
     speed-=(1.59f*vn-pin.boost)*normal;
     if(Abs(speed.x)<.065f)speed.x+=pt.x<0?.11f:-.11f;
    }
   }
   for(int k=0;k<cups46.Length;k++){
    V2 c=cups46[k];
    if(py>=c.y&&pt.y<c.y&&Abs(pt.x-c.x)<.034f)return k;
   }
  }
  px=pt.x;py=pt.y;vx=speed.x;vy=speed.y;
  return pt.y<.794f||pinSteps>1800?-1:-2;
 }
 int Award46(int pocket){
  int color=d.special?d.tickets[0]-'0':pocket;
  int best=-1,score=-1;
  for(int i=0;i<25;i++){
   int bit=1<<i;if(((d.marked|Free)&bit)!=0)continue;
   int value=((i%5+i/5*2)%5==color?150:0)+DrawBoard(9);
   if(d.special)value+=10*CardLines(d.marked|bit);
   if(value>score){best=i;score=value;}
  }
  return best;
 }
 void PinDisplay(){
  for(int j=0;j<2;j++)fans46[j].localEulerAngles=P(0,0,(j==0?1:-1)*Time.time*155);
  for(int k=0;k<5;k++)mouth46[k].sharedMaterial=eventLife46>0&&award46==k?glowing46[k]:enamel46[k];
  falling.gameObject.SetActive(d.hole==Moving46);
  if(d.hole==Moving46){
   falling.localPosition=P(d.px,d.py,-.706f);
   falling.localRotation=Quaternion.Euler(0,0,Time.time*431);
   ballPaint.sharedMaterial=d.special?glowing46[d.tickets[0]-'0']:Paint("FFF5DA",.78f,9);
  }
 }
 void Card46(float x,float y){
  PrintAt(stockPaper,new Rect(x,y,256,247));
  InkLabel("八花　ビンゴ",x,y+4,256,34,19,RedInk,-1);
  for(int k=0;k<25;k++){
   float a=x+36+(k%5)*38,b=y+41+(k/5)*38;
   bool lit=((d.marked|Free)&(1<<k))!=0;
   string dye=dyes[(k%5+k/5*2)%5];
   bool shine=(shine47&(1<<k))!=0&&(spinning||Carnival||winTime>0);
   if(shine)Pad(a-4,b-4,41,41,"B94E12",1,20);
   if(square46==k&&eventLife46>0||shine)Pad(a-3,b-3,39,39,Sun,1,19);
   Pad(a,b,33,33,lit?dye:"CEBDA0",1,17);
   if(!lit)Pad(a+10,b+10,13,13,dye,.7f,7);
   else Txt(shine||k==12?"★":"●",a,b,33,33,shine?22:17,Paper);
  }
 }
}