using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 Transform dial57,outer57,inner57,pearl57,port57;

 readonly MeshRenderer[] chase57=new MeshRenderer[32];
 readonly MeshRenderer[] jewels57=new MeshRenderer[10];
 readonly Transform[] arc57=new Transform[9];
 bool drag57; Vector2 origin57,recordPointer57;float jackpot57;int gain57;
 const float First57=.49f,Second57=.86f;
 // Angular phase comes from the actual incoming shot. No second draw on reload.
 float Phase57(int ring,float u)=>ring==0?Repeat(19*d.pinSteps+117*d.vx,360)+195*u:
   Repeat(27*d.pinSteps+91*d.vy,360)-237*u;
 float Angle57(float u)=>u<First57?90-570*(1-Pow(1-u/First57,1.6f)):
    -480+420*(1-Pow(1-Clamp01((u-.55f)/.31f),1.5f));
 bool Pass57(int level){
  float t=level==0?First57:Second57;
  float step=level==0?90:120;
  float gap=Repeat(Angle57(t)-Phase57(level,t)+step*.5f,step)-step*.5f;
  return Abs(gap)<(level==0?23:19);
 }
 int PrizeRing57()=>!Pass57(0)?0:Pass57(1)?30:3;
 void Install57(Transform bed){
  Material scarlet=Paint("AB2320",.62f,12),black=Paint("102037",.55f,12),gold=Paint("FFC454",.86f,12);
  foreach(int s in new[]{-1,1}){
   for(int j=0;j<3;j++){
    float y=1.463f-j*.051f;
    var stripe=Box(bed,j==1?gold:scarlet,.097f*s,y,-.635f,.115f,.023f,.009f);
    stripe.localEulerAngles=P(0,0,s*28);
   }
   for(int j=0;j<5;j++){
    float x=s*(.196f+.085f*j);
    jewels57[(s+1)/2*5+j]=Ball(bed,brass,x,1.922f-.012f*j*j,-.642f,.017f).GetComponent<MeshRenderer>();
   }
  }
  Hoop(bed,gold,P(0,1.233f,-.648f),.104f,.009f);
  Word(bed,"福",P(0,1.233f,-.682f),.079f,"FFE368");
  dial57=Group(bed,"八花二重輪",P(0,1.367f,-.841f));
  Cyl(dial57,brass,0,0,0,.553f,.04f,true);
  Cyl(dial57,black,0,0,-.026f,.535f,.025f,true);
  Hoop(dial57,gold,P(0,0,-.051f),.496f,.008f);
  for(int i=0;i<32;i++){
   float a=i*PI/16;
   chase57[i]=Ball(dial57,on47,.517f*Cos(a),.517f*Sin(a),-.054f,.014f).GetComponent<MeshRenderer>();
  }
  for(int j=0;j<2;j++){
   float r=j==0?.352f:.175f;
   var t=Group(dial57,"回転門",P(0,0,-.046f-.016f*j));
   if(j==0)outer57=t;else inner57=t;
   Cyl(t,j==0?scarlet:black,0,0,0,r,.017f,true);
   Hoop(t,gold,P(0,0,-.016f),r,.012f);
   int n=j==0?4:3;
   for(int i=0;i<n;i++){
    var arm=Group(t,"金の門");arm.localEulerAngles=P(0,0,360*i/n);
    float size=j==0?.115f:.058f;
    Cyl(arm,coal,r,0,-.03f,size,.009f,true);
    Hoop(arm,on47,P(r,0,-.038f),size,.005f);
    Word(arm,"◆",P(r,0,-.045f),size*.98f,"FFCC49");
    for(int k=0;k<3;k++){
     float a=(i+.5f+.09f*(k-1))*2*PI/n;
     Ball(t,gold,(r-.018f)*Cos(a),(r-.018f)*Sin(a),-.026f,.008f);
    }
   }
  }
  Cyl(dial57,scarlet,0,0,-.103f,.092f,.02f,true);
  Hoop(dial57,gold,P(0,0,-.121f),.093f,.006f);
  Word(dial57,"福",P(0,0,-.128f),.118f,"FFF2A2");
  for(int j=0;j<24;j++){
   var mark=Group(outer57,"目盛");mark.localEulerAngles=P(0,0,j*15);
   if(j%6>=2&&j%6<=4)Box(mark,gold,.308f,0,-.021f,.039f,.008f,.008f);
   var line=Group(dial57,"外周");line.localEulerAngles=P(0,0,j*15+7.5f);
   Box(line,brass,.479f,0,-.047f,.017f,.005f,.008f);
  }
  Hoop(dial57,brass,P(0,0,-.073f),.256f,.004f);
  for(int i=0;i<arc57.Length;i++)arc57[i]=Ball(dial57,i<4?on47:gold,0,0,-.149f,.012f);
  pearl57=Ball(dial57,Paint("FFFFF4",.91f,9),0,0,-.15f,.042f);
  Ball(pearl57,milk,-.131f,.149f,-.449f,.081f);
  dial57.gameObject.SetActive(false);
 }
 MeshRenderer Form57(Transform t,int side,Material m){
  var root=Group(t,"返却殻");Form(root,Dome(side,32),m,V.zero,V.one);
  return root.GetComponentInChildren<MeshRenderer>();
 }
 void Motion57(){
  Motion60();
  for(int i=0;i<10;i++)jewels57[i].sharedMaterial=Running&&((int)(Time.unscaledTime*10)+i%5)%5<2?on47:brass;
  dial57.gameObject.SetActive(d.orbit57);
  if(!d.orbit57)return;
  falling.gameObject.SetActive(false);
  float u=d.motion;
  dial57.localScale=V.one*(.15f+.85f*Smooth(u/.085f))*(1-.8f*Smooth((u-.95f)/.05f));
  outer57.localRotation=Q.Euler(0,0,Phase57(0,u));
  inner57.localRotation=Q.Euler(0,0,Phase57(1,u));
  for(int i=0;i<32;i++)chase57[i].sharedMaterial=(i+FloorToInt(u*75))%8<3?on47:off47;
  float angle=Angle57(u)*Deg2Rad;
  float r=.462f-.11f*Smooth(u/First57)-.177f*Smooth((u-First57)/.37f);
  float lost=!Pass57(0)?Smooth((u-First57)/.115f):!Pass57(1)?Smooth((u-Second57)/.13f):0;
  if(Pass57(0)&&Pass57(1))r*=1-Smooth((u-Second57)/.12f);
  pearl57.localPosition=P(Cos(angle)*r,Sin(angle)*r-.3f*lost,-.162f);
  pearl57.localScale=V.one*.096f*(1-lost);
  for(int i=0;i<arc57.Length;i++){
   float time=Max(0,u-(i+1)*.0065f);
   float v=Angle57(time)*Deg2Rad;
   float radius=.462f-.11f*Smooth(time/First57)-.177f*Smooth((time-First57)/.37f);
   arc57[i].localPosition=P(Cos(v)*radius,Sin(v)*radius,-.145f);
   arc57[i].localScale=V.one*(.036f-.0034f*i)*(1-lost)*(1-Smooth((u-.84f)/.045f));
  }
 }

 Vector2 Mouth57(){
  var v=roomCam.WorldToViewportPoint(port57.position);
  return new Vector2(v.x*W,H-v.y*H);
 }
 bool Deposit57(int count,bool inside){
  if(!inside||menu!=Page.Bingo||count<1||d.stored==0)return false;
  FeedShells(count);return true;
 }
 bool Release57(Vector2 pos,Rect tray){
  if(!drag57)return false;
  drag57=false;
  return Deposit57(stake,(pos-origin57).magnitude<12&&tray.Contains(pos)||(pos-Mouth57()).magnitude<79);
 }
 void IntakeUI57(float left,float y){
  var rect=new Rect(left+14,y+219,228,53);
  PatchAt(ticketRed,rect,0,d.stored==0?.4f:1);
  Txt("殻を入れる",left+63,y+219,159,53,19,Paper);
  var start=rect.position+new Vector2(33,26);
  var mouse=filmingUI?recordPointer57:Event.current.mousePosition;
  if(!filmingUI){
   var e=Event.current;
   if(e.type==EventType.MouseDown&&e.button==0&&rect.Contains(mouse)&&d.stored>0){
    drag57=true;origin57=mouse;CabinetCamera();e.Use();
   }else if(drag57&&e.type==EventType.MouseUp&&e.button==0){
    Release57(mouse,rect);
    e.Use();
   }
  }
  if(d.stored==0)return;
  if(drag57){
   var m=Mouth57();
   bool near=(m-mouse).magnitude<79;
   Pad(m.x-78,m.y-34,156,68,near?"158261":"9F3023",.82f,21);
   Txt(near?"離して投入":"ここに入れる",m.x-76,m.y-34,152,68,17,Paper);
  }
  Vector2 at=drag57?mouse:start;
  float r=drag57?27:17;
  void Dot(Vector2 p,float radius,string color)=>Pad(p.x-radius,p.y-radius,radius*2,radius*2,color,1,CeilToInt(radius));
  Dot(at,r+2,Dark);Dot(at,r,colors[Clamp(d.shellColor57,0,5)]);
  Dot(at+Vector2.up*(-r*.34f),r*.67f,Paper);
  Pad(at.x-r,at.y-1,r*2,3,Sun,1,1);
 }
 void Banner57(){
  if(!d.orbit57&&jackpot57<=0)return;
  string label=d.orbit57?(d.motion<First57?"一の輪　金の門を狙え":d.motion<Second57&&Pass57(0)?"二の輪　福の穴へ！":PrizeRing57()>0?"入賞！":"惜しい！"):
   gain57==30?"大福！　＋30 枚":gain57==3?"一の輪　＋3 枚":"福の輪　あと一歩";
  if(d.orbit57){
   if(d.motion<First57)label="一の輪　突破で ＋3 枚";
   else if(Pass57(0)&&d.motion<Second57)label="二の輪　大福まであと一歩！";
  }
  Pad(W/2-184,H*.071f,368,46,gain57==30&&!d.orbit57?"B92318":"71181F",.98f,12);
  Txt(label,W/2-184,H*.071f,368,46,22,Sun);
 }
 void Proof57(string path){
  StageTower(3,7);d.stored=3;d.skill[7]=1;Show(Page.Bingo);
  int before=d.medals;
  drag57=true;origin57=new Vector2(110,315);stake=2;
  Check(!Running&&!Release57(new Vector2(W-30,20),new Rect())&&d.stored==3&&!Running,"no launch before a valid drop");
  drag57=true;
  Check(Release57(Mouth57(),new Rect())&&!Release57(Mouth57(),new Rect())&&d.stored==1&&queued==4&&d.medals==before+6,"hand deposit 2 shells = 4 balls");
  BingoTick(.18f);Check(shells60[0].gameObject.activeSelf&&d.hole==0,"shell enters before first ball");Snap("insert");
  BingoTick(Trip60-.20f);Check(d.hole==0,"no launch in flight");BingoTick(.04f);Check(d.hole==Moving46,"launch after deposit");
  for(int j=0;j<2500&&Running;j++)BingoTick(.04f);
  Check(!Running&&d.stored==1,"partial run stops with one spare");
  bool miss=false,small=false,big=false;
  for(int i=0;i<180;i++){
   d.pinSteps=100+i;int n=PrizeRing57();miss|=n==0;small|=n==3;big|=n==30;
  }
  Check(miss&&small&&big,"both gates have hit and miss routes");
  FeedShells(1);d.rail60.Clear();d.intake57=0;DropBall();d.orbit57=true;d.motion=.39f;
  for(int i=0;i<250&&PrizeRing57()!=30;i++)d.pinSteps++;
  Check(PrizeRing57()==30&&Store(path),"save rotating gates");BoardMotion();Snap("wheel57");
  var saved=System.IO.File.ReadAllText(path);
  for(int j=0;j<2500&&Running;j++)BingoTick(.04f);
  int result=d.medals,card=d.marked;Show(Page.None);
  d=JsonUtility.FromJson<Ledger>(saved);winTime=0;
  for(int j=0;j<2500&&Running;j++)BingoTick(.033f);
  Check(!Running&&d.medals==result&&d.marked==card&&SoundSave(d),"reload moving gates same return");
 }
}