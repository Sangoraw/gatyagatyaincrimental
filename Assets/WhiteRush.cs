using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio {
 const int MaxBalls48=15;
 [System.Serializable] public struct Marble48 {
  public float x,y,u,v;
  public int age;
  public bool done;
 }
 bool Carnival=>d.wave48>0;
 static bool Valid48(Ledger a){
  if(a.bonusBalls<0||a.bonusBalls>2*a.done||a.wave48<0||a.wave48>2)return false;
  if(a.wave48==0)return true;
  if(a.hole!=0||a.stakePay!=0||a.balls48==null||a.balls48.Length!=MaxBalls48||a.clock48<0||a.clock48>2300||!(a.motion>=0&&a.motion<=1))return false;
  foreach(var b in a.balls48)if(!(Abs(b.x)<1&&b.y>0&&b.y<2.2f&&Abs(b.u)<50&&Abs(b.v)<50)||b.age< -360||b.age>1802)return false;
  return true;
 }
 void Start48(bool extra){
  if(!extra){d.feverCount49++;d.take48=d.hit48=d.lines48=d.lost48=0;}
  d.special=false;d.wave48=extra?2:1;d.clock48=0;d.motion=0;
  if(d.balls48==null||d.balls48.Length!=MaxBalls48)d.balls48=new Marble48[MaxBalls48];
  for(int i=0;i<MaxBalls48;i++){
   int lane=(i*3+2)%5;
   float x=lane==2?0:(lane<2?-1:1)*(lane==0||lane==4?.344f:.213f);
   d.balls48[i]=new Marble48{x=x,y=1.966f,u=(DrawBoard(2001)-1000)*.00085f,v=-.48f-DrawBoard(390)*.001f,
    age=-(i<5?89+i*7:206+(i-5)*6)};
  }
  dirty=true;
 }
 void Touch48(int cup){
  if(cup<0){d.lost48++;d.missed++;return;}
  if(d.marked==Full){d.marked=0;shine47=0;}
  int before=CardLines(d.marked),k=Award46(cup),gain=value47[cup];
  d.marked|=Free|(1<<k);d.hit48++;
  int lines=CardLines(d.marked)-before;
  if(lines>0){
   d.lines48+=lines;d.runLines+=lines;
   gain+=4*(1<<lines)+(d.marked==Full?60:0);
   foreach(int row in bingoPaths)if((row&(1<<k))!=0&&(d.marked&row)==row)shine47|=row;
  }
  d.runPay+=gain;d.medals+=gain;d.take48+=gain;
  award46=cup;square46=k;eventLife46=.58f;
  Flash48(cup,gain,lines);
 }
 void Step48(){
  dirty=true;d.clock48++;
  var balls=d.balls48;
  int remaining=0;
  for(int i=0;i<balls.Length;i++){
   ref Marble48 b=ref balls[i];
   if(b.done)continue;
   if(b.age<0){b.age++;remaining++;continue;}
   int pocket=StepPin48(ref b.x,ref b.y,ref b.u,ref b.v,ref b.age,false);
   if(pocket!=-2){b.done=true;Touch48(pocket);continue;}
   remaining++;
   for(int j=0;j<i;j++){
    ref Marble48 c=ref balls[j];if(c.done||c.age<=0)continue;
    float x=b.x-c.x,y=b.y-c.y,r=x*x+y*y;
    if(r>.073f*.073f||r<.00000001f)continue;
    float length=Sqrt(r);x/=length;y/=length;
    float impulse=(x*(b.u-c.u)+y*(b.v-c.v))*.83f;
    if(impulse<0){b.u-=x*impulse;b.v-=y*impulse;c.u+=x*impulse;c.v+=y*impulse;}
   }
  }
  if(remaining>0)return;
  if(d.wave48==1&&d.lines48>0){Start48(true);return;}
  d.wave48=0;d.motion=0;paid47=d.take48;winTime=queued<=24||d.feverCount49==1?1.1f:0;
  resultText="白玉合計　"+d.hit48+" 球　＋"+d.take48+" 枚";
 }
 readonly Transform[] whites48=new Transform[MaxBalls48],pops48=new Transform[5],rings48=new Transform[5];
 readonly MeshRenderer[] chase48=new MeshRenderer[28];
 readonly int[] sum49=new int[5];
 readonly float[] glow48=new float[5];
 readonly TextMesh[] numbers48=new TextMesh[5];
 Transform gates48;
 void Setup48(Transform p){
  var china=Paint("FFF8E8",.82f,9);
  for(int i=0;i<MaxBalls48;i++){
   var t=whites48[i]=Group(p,"白玉");
   Ball(t,china,0,0,0,.037f);
   Ball(t,Paint("D59125",.68f,12),0,0,.012f,.039f,.039f,.028f);
   t.gameObject.SetActive(false);
  }
  gates48=Group(p,"一斉発射");
  for(int i=-2;i<=2;i++){
   float x=i==0?0:Sign(i)*(Abs(i)==1?.213f:.344f);
   Round(gates48,brass,x,1.986f,-.652f,.119f,.075f,.034f,.026f);
   Round(gates48,coal,x,1.986f,-.676f,.096f,.061f,.031f,.021f);
   Word(gates48,"▼",P(x,1.985f,-.7f),.047f,"FFF2AF");
  }
  for(int i=0;i<28;i++){
   var t=Ball(gates48,on47,i<14?-.718f:.718f,.824f+i%14*.085f,-.71f,.015f);
   chase48[i]=t.GetComponent<MeshRenderer>();
  }
  gates48.gameObject.SetActive(false);
  for(int i=0;i<5;i++){
   var c=cups46[i];
   var pop=pops48[i]=Group(p,"入賞札",P(c.x,c.y,-.805f));
   Round(pop,Paint("AB2519",.6f,12),0,0,0,.207f,.109f,.02f,.032f);
   Word(pop,"＋5",P(0,0,-.015f),.094f,"FFFBAF");
   numbers48[i]=pop.GetComponentInChildren<TextMesh>();
   var edge=rings48[i]=Group(p,"花火",P(c.x,c.y,-.757f));
   Hoop(edge,on47,V.zero,.083f,.004f);
   for(int j=0;j<8;j++){
    var star=Group(edge,"光線");star.localEulerAngles=P(0,0,j*45);
    Box(star,j%2==0?on47:china,0,.105f,0,.009f,.026f,.008f);
   }
   pop.gameObject.SetActive(false);edge.gameObject.SetActive(false);
  }
 }
 void Flash48(int i,int gain,int lines){
  if(glow48[i]<=0)sum49[i]=0;
  sum49[i]+=gain;glow48[i]=.55f;
  numbers48[i].text="＋"+sum49[i];
  if(menu==Page.Bingo&&queued<40)Play(lines>0?bell:chimes[i],.22f);
 }
 void Draw48(){
  gates48.gameObject.SetActive(Carnival);
  for(int i=0;i<MaxBalls48;i++){
   bool live=Carnival&&!d.balls48[i].done&&d.balls48[i].age>0;
   var t=whites48[i];t.gameObject.SetActive(live);
   if(live){var b=d.balls48[i];t.localPosition=P(b.x,b.y,-.707f);}
  }
  if(Carnival){
   for(int i=0;i<28;i++)chase48[i].sharedMaterial=(i+30-d.clock48/9%6)%6<3?on47:glowing46[i%5];
   for(int i=0;i<16;i++)bulbs[i].sharedMaterial=(i+d.clock48/14)%3==0?glowing46[(i+d.wave48)%5]:on47;
  }
  for(int i=0;i<5;i++){
   float u=1-glow48[i]/.55f;
   bool on=glow48[i]>0;
   pops48[i].gameObject.SetActive(on);rings48[i].gameObject.SetActive(on&&u<.65f);
   if(!on)continue;
   mouth46[i].sharedMaterial=on47;
   rings48[i].localScale=V.one*(.62f+1.48f*u);
   float sign=Sign(cups46[i].x);
   float offset=i==2?-.15f:.16f*sign;
   pops48[i].localPosition=P(cups46[i].x+offset,cups46[i].y+.046f+.11f*u,-.83f);
   bool occluded=false;
   if(Carnival)foreach(var b in d.balls48){
    if(b.done||b.age<=0)continue;
    V pos=pops48[i].localPosition;
    if(Abs(pos.x-b.x)<.162f&&Abs(pos.y-b.y)<.106f){occluded=true;break;}
   }
   pops48[i].localScale=V.one*Min(occluded?.46f:.99f,Min(u*16,(1-u)*7));
  }
 }
 void CheckWhite48(string path){
  var original=d;
  for(int lv=0;lv<3;lv++){
   StageTower(2,7);d.skill[7]=lv;d.stored=2;FeedShells(2);
   Check(queued==2*(1+lv)&&d.sent==2&&SoundSave(d),"shell balls level "+lv);
   d.skill[7]=2;
   int quota=queued;float transit=Trip60+Gap60+.01f;Advance60(ref transit);Check(Pending60()==0,"both shells through rail "+lv);
   for(int j=0;j<quota;j++)LandBall(-1);
   Check(!Running&&d.missed==quota&&SoundSave(d),"OUT uses only issued balls "+lv);
   d=Fresh();d.skill[7]=lv;d.skill[5]=1;d.auto=true;lineClock=1;TickLine(.01f);
   Check(queued==1+lv&&SoundSave(d),"automatic balls level "+lv);
  }
  d=Fresh();d.marked=Full^(1<<0);d.stakePay=8;d.stopSlot=0;d.tickets="4321";
  Payout();Check(Carnival,"single bingo starts fever");
  Show(Page.Bingo);winTime=0;
  for(int k=0;k<242;k++)Step48();
  BoardMotion();CabinetCamera();Snap("fever");
  Check(Carnival&&Store(path),"white ball live save");
  string keep=System.IO.File.ReadAllText(path);
  for(int k=0;k<1000&&Running;k++)BingoTick(1f/60);
  int cash=d.medals,card=d.marked,seed=d.boardSeed;
  Check(!Running&&d.hit48+d.lost48==30&&d.hit48>0&&d.lost48>0&&cash==8+d.take48&&d.lines48>=3&&d.tickets=="4321","free balls include one refill, coins intact");
  Show(Page.None);d=JsonUtility.FromJson<Ledger>(keep);winTime=0;
  for(int k=0;k<500&&Running;k++)BingoTick(.047f);
  Check(!Running&&d.medals==cash&&d.boardSeed==seed&&card==d.marked&&SoundSave(d),"white balls reload same offscreen");
  d=Fresh();d.stakePay=8;d.stopSlot=7;Payout();Check(Carnival&&d.medals==40,"bingo x5 also pays");
  int plain=0,bonus=0,won=0,miss=0,late=0;
  Show(Page.None);
  for(int j=0;j<60;j++){
   d=Fresh();d.boardSeed=101+j*2837;d.marked=j%2==0?Free:0x13930f;
   Start48(false);
   for(int k=0;k<4500&&Carnival;k++){
    Step48();if(d.clock48>2000)late++;
   }
   if(Carnival||!SoundSave(d)||d.medals!=d.take48)throw new System.Exception("white ball test "+j);
   if(d.hit48+d.lost48==15)plain++;else if(d.hit48+d.lost48==30)bonus++;
   won+=d.hit48;miss+=d.lost48;
  }
  Debug.Log("WHITE48 rounds "+plain+" refill "+bonus+" hits "+won+" OUT "+miss+" late "+late);
  Check(plain>0&&bonus>0&&plain+bonus==60,"white ball 60 trials");
  StageTower(240,7);d.stored=240;d.skill[7]=2;FeedShells(240);
  d.stakePay=8;d.stopSlot=0;d.marked=15|Free;Payout();
  for(int j=0;j<60;j++)BingoTick(1f/60);
  Check(Carnival&&d.clock48>=100&&d.clock48<200&&!wheelFace.gameObject.activeSelf&&queued==720,"bulk first wave visible without roulette");
  for(int j=0;j<30;j++)BingoTick(1f/60);
  Show(Page.Bingo);BoardMotion();CabinetCamera();Snap("bulk");
  Check(Carnival&&queued==720&&SoundSave(d),"bulk play keeps all paid balls");
  string bulk=JsonUtility.ToJson(d);
  int steps=0;
  for(;steps<20000&&Running;steps++)BingoTick(.025f);
  int final=d.medals,finalSeed=d.boardSeed,finalCard=d.marked;
  Debug.Log("BULK49 720 balls seconds "+steps*.025f+" medals total "+final+" rounds "+d.feverCount49);
  Check(!Running&&SoundSave(d)&&d.feverCount49>1,"bulk 720 drains on screen");
  Show(Page.None);d=JsonUtility.FromJson<Ledger>(bulk);winTime=0;
  for(int j=0;j<11000&&Running;j++)BingoTick(.05f);
  Check(!Running&&SoundSave(d)&&final==d.medals&&finalCard==d.marked&&finalSeed==d.boardSeed,"bulk 720 resume equals watched");
  d=original;winTime=0;RefreshBingo();
 }
 void Signal48(){
  float x=W-277,y=H*.5f-310;
  PatchAt(ticketBlue,new Rect(x,y,254,106));
  string label=Carnival?"入賞 "+d.hit48+" 球　"+d.lines48+" 列":"ビンゴで大放出";
  Txt(label,x,y+6,254,32,18,Sun);
  Txt(Carnival?"白玉　＋"+d.take48+" 枚":"白玉 ５ 球 ＋ １０ 球",x,y+35,254,31,17,Paper);
  Txt(Carnival?(d.wave48==2?"おかわり中":d.lines48>0?"おかわり確定！":"もう１列でおかわり"):"１列でフィーバー",x,y+65,254,28,15,Sun);
  if(!Carnival||winTime>.41f)return;
  string title=d.wave48==2?"おかわり！":"白玉フィーバー";
  if(d.clock48<89)title+="　15 球";
  else title+="　＋"+d.take48+" 枚";
  Pad(W*.5f-295,H*.156f-50,590,100,"A9271C",.97f,22);
  Txt(title,W*.5f-295,H*.156f-50,590,100,39,Sun);
 }
}
