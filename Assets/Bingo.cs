using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 const int Free=1<<12, Full=(1<<25)-1;
 static readonly int[] bingoPaths={31,31<<5,31<<10,31<<15,31<<20,1082401,1082401<<1,1082401<<2,1082401<<3,1082401<<4,17043521,1118480};
 static readonly string[] labels={"赤","青","黄","緑","紫"};
 static readonly int[] multipliers={1,2,1,3,1,2,1,5};
 int latest=-1,stake=1;
 int queued=>d.sent+d.bonusBalls+d.reserved;
 int Chips=>d.tickets.Length-d.reserved;
 int Loose=>d.stored+d.pending;
 bool spinning=>d.stakePay>0;
 bool Running=>queued>0||spinning||Carnival;
 float leverTime,winTime;
 string resultText="";
 int CardLines(int mask){
  int count=0;
  foreach(int row in bingoPaths)if(((mask|Free)&row)==row)count++;
  return count;
 }
 void EarnChip(){
  if(trial)return;
  d.ticketSeed=unchecked(d.ticketSeed*1664525+1013904223);
  int color=(int)((uint)d.ticketSeed>>8)%5;
  d.tickets+=(char)('0'+color);latest=color;dirty=true;
 }
 void Stow(){
  if(d.pending<=0)return;
  d.stored+=d.pending;d.pending=0;dirty=true;
  if(d.skill[4]>0)FeedShells(d.stored);
 }
 void StartRun(){
  if(!Running){shine47=0;d.feverCount49=0;d.missed=d.runPay=d.runLines=0;winTime=0;resultText="";}
  leverTime=.43f;dirty=true;
 }
 void FeedShells(int n){
  n=Clamp(n,0,d.stored);if(n==0)return;
  LoadRail60(n);
  StartRun();d.stored-=n;d.sent+=n;d.bonusBalls+=n*(PerShell-1);
  int paid=n*(Back+Hand(7));d.runPay+=paid;d.medals+=paid;
  if(menu==Page.Bingo){Play(chute,.6f);Save();}
  CheckFinish();
 }
 void BeginPull(int n){
  n=Clamp(n,0,Chips);if(n==0)return;
  StartRun();d.reserved+=n;Play(chute,.62f);Save();
 }
 int DrawBoard(int size){
  d.boardSeed=unchecked(1664525*d.boardSeed+1013904223);
  return (int)(((uint)d.boardSeed>>8)%(uint)size);
 }
 void DropBall(){
  if(d.marked==Full){d.marked=0;RefreshBingo();}
  Release46();
 }
 void LandBall(int cup){
  if(d.orbit57){
   gain57=PrizeRing57();d.runPay+=gain57;d.medals+=gain57;d.orbit57=false;jackpot57=1.17f;
  }
  int hole=cup==-3?d.hole-1:cup<0?-1:Award46(cup),old=CardLines(d.marked);
  eventLife46=.58f;award46=cup;square46=hole;
  if(d.special){d.reserved--;d.tickets=d.tickets.Substring(1);}else if(d.sent>0)d.sent--;else d.bonusBalls--;
  d.hole=0;d.motion=0;dirty=true;
  if(hole<0){d.missed++;return;}
  if(cup>=0){d.runPay+=value47[cup];d.medals+=value47[cup];}
  d.marked|=Free|(1<<hole);
  if(menu==Page.Bingo&&queued<40)Play(chimes[hole%5],.23f);
  int made=CardLines(d.marked)-old;
  if(made==0)return;
  shine47=0;foreach(int row in bingoPaths)if((row&(1<<hole))!=0&&(row&d.marked)==row)shine47|=row;
  d.runLines+=made;d.stakePay=4*(1<<made)+(d.marked==Full?60:0);
  d.stopSlot=DrawBoard(8);
  if(menu==Page.Bingo&&queued<40)Play(tap,.42f);
 }
 void Payout(){
  int mult=multipliers[d.stopSlot],pay=d.stakePay*mult;
  d.medals+=pay;d.runPay+=pay;d.stakePay=0;d.motion=0;dirty=true;
  resultText=(d.marked==Full?"全点灯":"ビンゴ")+"  ×"+mult+"    ＋"+pay+" 枚";
  paid47=pay;winTime=ShowSpin49?1.1f:0;
  Start48(false);
  if(menu==Page.Bingo&&queued<40)Play(mult>=3?fanfare:bell,.48f);
 }
 // Keep the first show visible, even when several hundred shells arrive at once.
 bool ShowSpin49=>queued<=24||d.feverCount49==0;
 // Advance more physics steps for a long queue. Never skip a launch or change the draw.
 float BallRate54(int n){
  if(compare53)return n>150?Min(240,n/7f):n>24?10:n>6?2.8f:1;
  if(n<=6)return 1;
  if(n<=24)return 2.8f+.29f*(n-7);
  return Min(240,10+(n-25)*.32f);
 }
 float RushRate49=>queued<=6?1f:d.feverCount49<=1?1.36f:
  compare53?(queued<=24?1.8f:queued<=150?6f:Min(95f,queued/10f)):
  queued<=24?1.8f+.16f*(queued-7):Min(95,6+(queued-25)*.19f);
 void BingoTick(float dt){
  if(tour)return;
  jackpot57=Max(0,jackpot57-dt);
  bool animating49=winTime>0||eventLife46>0||leverTime>0;
  for(int n=0;n<5;n++)glow48[n]=Max(0,glow48[n]-dt);
  eventLife46=Max(0,eventLife46-dt);
  leverTime=Max(0,leverTime-dt);winTime=Max(0,winTime-dt);
  bool watching=menu==Page.Bingo;
  if(!Running&&winTime<=0&&eventLife46<=0)pan60=Max(0,pan60-dt*1.7f);
  if(!Running&&!watching&&!animating49&&!falling.gameObject.activeSelf&&leverTime==0&&!wheelFace.gameObject.activeSelf)return;
  handle.localEulerAngles=P(-67*Sin(PI*leverTime/.43f),0,0);
  bool working=Running;
  if(working&&dt>0)dirty=true;
  Advance60(ref dt);
  if(winTime>.68f&&!spinning&&d.hole==0){BoardMotion();if(watching)CabinetCamera();return;}
  if(d.intake57>0&&!Carnival&&!spinning){
   float used=Min(dt,d.intake57);d.intake57-=used;dt-=used;
  }
  for(int i=0;i<4096&&dt>.000001f&&Running;i++){
   if(Carnival){
    float tick=Step46/RushRate49/(d.clock48>680?3:1);
    float need48=tick*(1-d.motion);
    if(dt<need48){d.motion+=dt/tick;break;}
    dt-=need48;d.motion=0;Step48();if(!Carnival&&winTime>0)break;continue;
   }
   if(!spinning&&d.hole==0){if(queued<=Pending60())break;DropBall();}
   float rate=BallRate54(queued);
   if(d.orbit57){
    float duration57=3.12f/rate;
    float left57=(1-d.motion)*duration57;
    if(dt<left57){d.motion+=dt/duration57;break;}
    dt-=left57;LandBall(2);continue;
   }
   if(d.hole==Moving46){
    float step=Step46/(rate*(d.pinSteps>540?2:1));
    float left=step*(1-d.motion);
    if(dt<left){d.motion+=dt/step;break;}
    dt-=left;d.motion=0;
    int hit=Physics46();
    if(hit==2&&!d.special){d.orbit57=true;d.motion=0;}
    else if(hit!=-2)LandBall(hit);
    continue;
   }
   float duration=spinning?1.16f/(ShowSpin49?Min(1.6f,rate):rate):.64f/rate;
   float need=(1-d.motion)*duration;
   if(dt<need){d.motion+=dt/duration;break;}
   dt-=need;
   if(spinning){Payout();if(winTime>0)break;}else LandBall(-3);
  }
  if(working&&!Running){Save();if(!watching&&d.runLines>0)Tell("回収完了　"+d.runLines+" 列　合計 ＋"+d.runPay+" 枚");}
  BoardMotion();
  if(watching)CabinetCamera();
 }
 void CabinetCamera(){View60();}
 void QuickDeposit(){
  if(target!=7||Loose==0||menu!=Page.None||AtDesk)return;
  if(trial){Stow();SendShells63();if(d.returns63==1)Show(Page.Bingo);return;}
  int count=Loose,prev=d.medals;Stow();FeedShells(d.stored);
  int stars=d.medals-prev;
  if(trial){int before=d.coins;Convert63();d.returns63++;Tell("殻 "+count+" 個で ＋"+(d.coins-before).ToString("N0")+" コイン　　大台で抽選中");if(d.returns63==1)Show(Page.Bingo);}
  else Tell("殻 "+count+" 個　★ ＋"+stars+" 枚　抽選中");Save();
 }
 void CabinetFilm(){
  if(!System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-cabinet"))return;
  string dir=System.IO.Path.Combine(Folder,"Cabinet60");
  System.IO.Directory.CreateDirectory(dir);
  StageTower(15,7);d.stored=8;d.tickets="4312034213";d.marked=Full^1;// Choose a reproducible example for the proof recording only.
  int demo=283;
  for(;demo<5000;demo++){
   d.boardSeed=demo;d.reserved=0;Release46();int hit=-2;while(hit==-2)hit=Physics46();
   if(hit==2&&PrizeRing57()==30&&d.pinSteps>130&&d.pinSteps<340)break;
  }
  d.hole=d.reserved=0;d.boardSeed=demo;
  eye=bingoPos+P(0,1.64f,-2.66f);Face(bingoPos+P(0,1.3f,0));titleClock=0;Use();
  Check(menu==Page.Bingo,"demonstration cabinet");stake=3;
  for(int i=0;i<384;i++){
   if(i>=3&&i<18){
    drag57=true;origin57=new Vector2(70,H*.5f-102);
    recordPointer57=Vector2.Lerp(origin57,Mouth57(),Smooth((i-3)/14f));
   }
   if(i==18)Check(Release57(recordPointer57,new Rect()),"recorded drag enters slot");
   if(i==30)Check(d.sent==3,"recording starts from shells only");
   BingoTick(1f/24);toastTime-=1f/24;
   Capture();
   System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir,i.ToString("D4")+".jpg"),capture.EncodeToJPG(89));
  }
  Show(Page.None);
 }
 void BingoUI(){
  Cash();Signal48();if(winTime<=0&&!Carnival)Banner57();
  if(winTime>(Carnival?.41f:0)&&paid47>0){float r=Clamp01((1.1f-winTime)*7)*Clamp01(winTime*5);Pad(W*.5f-284,H*.156f-53,568,106,"931E16",.92f*r,36);if(r>.45f)Txt(resultText,W*.5f-284,H*.156f-53,568,106,RoundToInt(43*r),Sun);}
  float y=H*.5f-347, left=23, right=W-277;
  PrintAt(stockPaper,new Rect(left,y,256,359));
  InkLabel("空カプセル",left,y+12,256,45,24,RedInk,-2);
  Txt("手持ち  "+d.stored+" 個",left,y+58,256,34,19,BoardInk);
  stake=Clamp(stake,1,Max(1,d.stored));
  if(Btn("－",left+14,y+107,54,44,stake>1))stake--;
  if(Btn("＋",left+188,y+107,54,44,stake<d.stored))stake++;
  Txt((d.stored==0?0:stake)+" 個",left+68,y+106,120,45,24,BoardInk);
  if(Btn("１個",left+14,y+165,70,39,d.stored>0))stake=1;
  if(Btn("＋10",left+92,y+165,72,39,stake<d.stored))stake=Min(stake+10,d.stored);
  if(Btn("全部",left+172,y+165,70,39,d.stored>0))stake=d.stored;
  var grip=roomCam.WorldToViewportPoint(port57.position);
  bool InView(Vector3 v)=>v.z>0&&v.x*W>left+272&&v.x*W<right-16&&GUI.Button(new Rect(v.x*W-32,(1-v.y)*H-30,64,72),GUIContent.none,GUIStyle.none);
  if(!filmingUI&&d.stored>0&&(InView(grip)||InView(roomCam.WorldToViewportPoint(handle.TransformPoint(P(0,.112f,0))))))FeedShells(stake);
  IntakeUI57(left,y);
  stake=Min(stake,Max(1,d.stored));
  Txt(d.stored>0?"クリックか投入口へドラッグ":"１個で "+PerShell+" 球　★ "+(Back+Hand(7))+" 枚",left,y+281,256,35,17,BoardInk);
  Txt(d.stored>0?"投入で ★ "+(stake*(Back+Hand(7))).ToString("N0")+" 枚　"+(stake*PerShell).ToString("N0")+" 球":queued>6?"まとめて抽選中　残り "+queued+" 球":"中央の福で二重の輪へ",left,y+320,256,33,15,RedInk);
  Card46(left,y+371);y=H*.5f-195;
  if(!trial){
  PrintAt(stockPaper,new Rect(right,y,254,383));
  InkLabel("カラーコイン",right,y+12,254,45,22,RedInk,1);
  Txt("特殊玉　残り "+Chips+" 枚",right,y+56,254,34,18,BoardInk);
  for(int j=0;j<5;j++){
   float x=right+17+j*46;
   Pad(x,y+104,32,32,dyes[j],1,16);Txt(labels[j],x,y+104,32,32,15,j==2?BoardInk:Paper);
   int num=0;for(int k=d.reserved;k<d.tickets.Length;k++)if(d.tickets[k]=='0'+j)num++;
   Txt(num.ToString(),x-7,y+138,46,26,14,BoardInk);
  }
  Txt("入賞時に自分の色を優先",right,y+169,254,30,15,BoardInk);
  if(Btn("特殊玉　１枚",right+12,y+210,230,46,Chips>0))BeginPull(1);
  if(Btn("10 枚",right+12,y+266,110,43,Chips>0))BeginPull(10);
  if(Btn("全部",right+132,y+266,110,43,Chips>0))BeginPull(Chips);
  Txt("特殊玉も OUT で失敗",right,y+320,254,33,15,RedInk);
  }
  if(Btn("台を離れる   Esc",right,H-92,250,54))Show(Page.None);
  float status=H*.5f+281;PatchAt(ticketBlue,new Rect(left,status,256,78));
  string msg=Carnival?"白玉　残り "+(15*d.wave48-d.hit48-d.lost48)+" 球":spinning?"ルーレット　★ "+d.stakePay+" 枚 × ？":winTime>0?resultText:eventLife46>0?(square46<0?"OUT　残念！":labels[(square46%5+square46/5*2)%5]+"　点灯！"+(award46>=0?"　＋"+value47[award46]+" 枚":"")):Running?"抽選中　残り "+queued+" 玉":"台を離れても抽選は続きます";
  Txt(msg,left,status+3,256,34,15,Sun);
  Txt("OUT "+d.missed+"　／　"+d.runLines+" 列　★ "+d.runPay+" 枚",left,status+37,256,32,15,Paper);
 }
}