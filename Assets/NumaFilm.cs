using UnityEngine;
using System.Collections;
using System.IO;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// Films with their own sound list: -numaF1 waking the machine, F2 a near miss, F3 a jackpot while opening, F4 the floor comes back.
public partial class PeelStudio {
 IEnumerator NumaFilm(){
  yield return null;var end=new WaitForEndOfFrame();yield return end;string dir=Path.Combine(Folder,"Film");Directory.CreateDirectory(dir);saveFile=Path.Combine(dir,"film.json");
  RoofVisit(false);titleClock=news=0;BuildPile();film63=true;muted=false;int f=0;const float dt=1f/60;bool rushNoted=false,tenseNoted=false;
  Hear63Note(theme,0,1);Hear63Note(Clip63("roll"),0,1);
  void Tick(){
   filmAt63=f/60f;NumaStep(dt);if(Arg63("-numaFO"))AnimatePick(dt);if(AtDesk)Desk63(dt,false);Feedback(dt);if(menu==Page.None)SlideDoor(dt);
   if(Pip63)pipOpen63=Min(1,pipOpen63+dt*5);
   float want=0,pitch=1;if(star63!=null&&star63.on&&star63.phase==3){float u=star63.u;want=(star63.bowl==2?.8f:.45f)*(WatchBig63?1:.6f)*(u>.6f?1-Smooth((u-.6f)/.28f):1);pitch=1.25f-.6f*u;}
   float hush=jackpot63>=0&&jackpot63<6.5f?.12f:star63!=null&&star63.on&&star63.phase==3&&star63.bowl==2&&(!Bingo69||star63.hope)?Lerp(1,.06f,Smooth(star63.u*2.2f)):recall68>=0?.10f:rush67?0:1;if(rush67&&!rushNoted){Hear63Note(Clip63("rush"),.34f,1);}rushNoted=rush67;bool tense68=star63!=null&&star63.on&&star63.bowl==2&&star63.phase==3&&star63.u>.30f&&star63.hope;if(tense68&&!tenseNoted){Hear63Note(Clip63("doki"),.8f,1.15f);}tenseNoted=tense68;if(recall68>=0)Recall68Tick(dt);hush63=MoveTowards(hush63,hush,dt*(hush<hush63?1.6f:.35f));
   heard63.Append(filmAt63.ToString("0.0000")+" ROLL "+want.ToString("0.000")+" "+pitch.ToString("0.000")+" "+hush63.ToString("0.000")+"\n");
   Capture();File.WriteAllBytes(Path.Combine(dir,(f++).ToString("00000")+".jpg"),capture.EncodeToJPG(91));
  }
  void Stand(V at,V to){eye=at;Face(to);WalkCamera();}
  // walk the eye and the look from one place to another
  IEnumerator Go(V from,V fromAt,V to,V toAt,float t){for(float k=0;k<t;k+=dt){float u=Smooth(k/t);walkBob+=dt*8;Stand(V.Lerp(from,to,u),V.Lerp(fromAt,toAt,u));Tick();if(f%40==0)yield return null;}}
  IEnumerator Hold(float t){for(float k=0;k<t;k+=dt){Tick();if(f%40==0)yield return null;}}
  V tv=HutAt+P(-.1f,1.55f,0),near=HutAt+P(-.25f,1.64f,-3.0f);
  bool F(int n)=>Arg63("-numaF"+n);
  if(F(1)){ // the first shells wake it
   d.stored=3;d.opens63=3;d.done=Skip63+3;d.returns63=0;d.boardSeed=77;BuildPile();Stand(P(-5.2f,1.64f,-5.2f),tv);yield return Hold(.4f);
   yield return Go(P(-5.2f,1.64f,-5.2f),tv,near,tv,2.0f);LookFor();yield return Hold(.5f);SendShells63();yield return Hold(1.5f);Show(Page.Bingo);
   for(int g=0;g<1500&&(f<1500);g++){Tick();if(f%40==0)yield return null;if(rolls63.Count==0&&d.queue63==0&&f>700)break;}
   yield return Hold(.6f);
  }
  if(F(2)||F(3)){d.returns63=9;wake63=9;d.up63[0]=8;d.pot63=F(2)?48:69;d.potCoin63=F(2)?2260:4380;d.jackpots63=0;lean63=Tilt63;d.coins=F(2)?310:640;d.opens63=20;}
  if(F(2)){ // a ball that all but went in
   d.stored=14;Stand(near,tv);LookFor();yield return Hold(.5f);SendShells63();yield return Hold(1.7f);Show(Page.Bingo);
   for(int g=0;g<1400&&!(star63!=null&&star63.bowl==2&&star63.phase==3);g++){if(lead63!=null&&lead63.phase==1&&lead63.slot==0)lead63.slot=1;Tick();if(f%40==0)yield return null;}
   if(star63!=null){var b=star63;float whole=b.span;b.win=false;b.hole=1;b.lip=0;b.turn0=PI*.75f;float lip=HoleAngle(2,0)-(HoleR*.92f/HoleRing(2));b.span=Repeat(lip-b.turn0,2*PI)+6*PI;b.spin=1;while(b.on&&b.phase==3){Tick();if(f%40==0)yield return null;}}
   yield return Hold(1.8f);
  }
  if(F(3)){ // opening at the desk; the picture comes up; everything pours out
   for(int i=0;i<4;i++)d.bag.Add(new[]{3,0,2,5}[i]);d.queue63=5;Stand(P(-1.2f,1.64f,-2.2f),desk);yield return Hold(.3f);EnterDesk();bool big=false;
   for(int g=0;g<2400;g++){
    foreach(var b in rolls63)if(b.phase<3&&reach63<1)b.slot=1;
    if(AtDesk&&menu==Page.None&&prize<0&&leave63<0&&enter63>.24f){
     if(state==PeelStudio.Step.Turn){Turn(.427f);Turn(4);}
     if(state==PeelStudio.Step.Peel)Pull(dt*2.4f);else{dragging=true;float p=state==PeelStudio.Step.Reveal?age/Unlatch:0;Strain((state==PeelStudio.Step.Open?0:age)+(p>.36f&&p<.42f||p>.75f&&p<.8f?.6f:2.2f)*dt);}
    }
    if(star63!=null&&star63.bowl==2&&star63.phase==3){var b=star63;if(b.u<.02f){b.win=true;b.hole=0;b.lip=0;b.spin=1;b.turn0=PI*.75f;float lip=HoleAngle(2,0)-(HoleR*.92f/HoleRing(2));b.span=Repeat(lip-b.turn0,2*PI)+6*PI;}if(b.u>.30f&&!big){big=true;Show(Page.Bingo);}}
    Tick();if(f%40==0)yield return null;
    if(big&&jackpot63>3.4f&&menu==Page.Bingo){Show(Page.None);if(AtDesk)Leave();d.bag.Clear();Stand(HutAt+P(-.7f,1.64f,-3.9f),HutAt+P(-.1f,1.2f,0));}
    if(big&&jackpot63<0&&menu==Page.None)break;
   }
   yield return Hold(.8f);
  }
  if(Arg63("-numaFA")){
   if(Arg63("-first")){d.floor=7;} // the bell of タイムサービス
   d.returns63=9;wake63=9;d.up63[0]=8;d.up63[2]=6;d.up63[4]=1;d.opens63=20;d.rushes67=2;if(Arg63("-first")){d.up63[0]=4;d.up63[2]=2;d.up63[4]=0;d.rushes67=0;}else if(Arg63("-late")){d.up63[4]=3;d.up63[6]=8;}BuildPile();foreach(int c in new[]{3,0,2,1})d.bag.Add(c);d.done+=0;d.dry=0;d.rush67=RushNeed67-4;Stand(P(-1.2f,1.64f,-2.2f),desk);yield return Hold(.3f);EnterDesk();
   for(int g=0;g<60*34&&AtDesk;g++){if(prize<0&&leave63<0&&enter63>.1f){if(state==PeelStudio.Step.Turn){Turn(.427f);Turn(4);}if(state==PeelStudio.Step.Peel)Pull(dt*3f);else{dragging=true;rushWave67=rush67?.6f:0;Strain((state==PeelStudio.Step.Open?0:age)+(rush67?2.0f*Speed:2.4f)*dt);}}Tick();if(f%40==0)yield return null;}
   Stand(P(-4.4f,1.64f,-3.2f),P(1.5f,1.5f,9));yield return Hold(.8f);
  }
  if(Arg63("-numaFR")){ // one floor comes back, and then that day comes up
   d.helperMet68=1;int g=Arg63("-on1")?0:Arg63("-on2")?1:Arg63("-on3")?2:Arg63("-on4")?3:Arg63("-on5")?4:Arg63("-on6")?5:Arg63("-on7")?6:7;d.floor=g;d.bottom=g;d.visited=g;SyncDeck();BuildPile();UpdateGates();Era();titleClock=toastTime=news=0;eye=P(-7.49f,1.64f,-4.85f);yaw=24;pitch=0;WalkCamera();yield return Hold(.9f);
   d.bottom--;OpenPartition(g);Voice63("heal",1);Voice63("swap",.9f);healAt63=eye+P(1.2f,0,1.6f);float y0=yaw;for(float k=0;k<4.9f&&recall68<0;k+=dt){titleClock=news=0;yaw=y0+30*Smooth(k/4.9f);WalkCamera();Tick();if(f%30==0)yield return null;}
   while(recall68>=0){Tick();if(f%30==0)yield return null;}for(float k=0;k<1.2f;k+=dt){titleClock=news=toastTime=0;yaw=y0+30+8*Smooth(k/1.2f);WalkCamera();Tick();}
  }
  if(Arg63("-numaFK")){ // a tray that is shut tight
   trial=false;StageTower(Goal(4)+300,3);trial=true;d.floor=d.bottom=d.visited=3;d.rooftop=false;d.up63[0]=30;d.up63[4]=4;for(int i=0;i<25;i++)d.item63[i]=1+i%2;SyncDeck();BuildPile();UpdateGates();Era();titleClock=toastTime=news=0;for(int n=20;n<80;n++)if(ToughAt68(n)){d.opens63=n;break;}d.dry=0;d.rush67=0;d.helperMet68=1;toastTime=0;for(int i=0;i<6;i++)d.bag.Add(new[]{3,0,2,1,5,4}[i]);Stand(P(-1.2f,1.64f,-2.2f),desk);EnterDesk();
   for(int g=0;g<1100&&AtDesk;g++){if(prize<0&&leave63<0&&enter63>.24f){if(state==PeelStudio.Step.Turn){Turn(.427f);Turn(4);}if(state==PeelStudio.Step.Peel)Pull(dt*2.4f);else if(toughAge68>.55f){dragging=true;Strain((state==PeelStudio.Step.Open?0:age)+1.25f*dt);}}Tick();if(f%40==0)yield return null;}yield return Hold(.3f);
  }
  if(Arg63("-numaFE")){ // the last door, ten o'clock, the wheel and her letter
   trial=false;StageTower(Count,0);trial=true;d.done=Count;d.pending=d.stored=d.sent=0;d.floor=0;d.bottom=-1;d.visited=0;d.memories=255;d.rooftop=false;d.returns63=9;wake63=9;for(int i=0;i<ItemKinds63;i++)d.item63[i]=1;d.opens63=1500;d.earned63=929442367;d.board63=824481285;d.buys63=203;d.gold63=467;d.big68=255;d.lost68=(1<<24)-1;d.up63[1]=25;d.play63=7560;SyncDeck();BuildPile();UpdateGates();Era();titleClock=toastTime=news=0;
   d.helperMet68=1;toastTime=0;yield return Go(P(.9f,1.64f,-1.5f),P(.4f,1.5f,-7.8f),P(0,1.64f,-5.3f),P(0,1.45f,-7.8f),2.6f);LookFor();yield return Hold(.5f);TurnLetter(FinalTicket);yield return Hold(3.2f);NextLetter();yield return Hold(4.2f);NextLetter();yield return Hold(5.6f);
   OpeningRoof();titleClock=toastTime=0;yaw=-9;WalkCamera();yield return Hold(1.9f);BoardWheel();orbit=.16f;for(float k=0;k<6.4f;k+=dt){WheelView(dt*2.2f);Tick();if(f%40==0)yield return null;}StepOff();TurnLetter(1);yield return Hold(4.4f);NextLetter();yield return Hold(4.6f);NextLetter();yield return Hold(1.8f);Show(Page.None);
  }
  if(Arg63("-numaFN")){ // what the night added: -n<level> the tray, -nl a bundle, -nh something goes home
   int lv=-1;for(int i=0;i<=8;i++)if(Arg63("-n"+i))lv=i;int fl=lv>=0?Max(0,7-lv):Arg63("-nl")?4:3;
   trial=false;StageTower(Goal(Min(7,fl+1))+(fl==7?40:300),fl);trial=true;d.floor=d.visited=fl;d.bottom=lv>=0?7-lv:Arg63("-nl")?fl-1:fl;d.rooftop=false;d.helperMet68=1;for(int i=0;i<ItemKinds63;i++)d.item63[i]=7-i/6>=fl?i%6==0?1:(i*7)%3:0;
   d.up63[1]=25;d.up63[0]=lv<0?20:lv*7;d.up63[4]=lv>=0?new[]{2,3,3,4,5,5,6,8,8}[lv]:5;d.up63[2]=10;d.opens63=lv==0?20:200;d.jackpots63=2;d.returns63=9;wake63=9;SyncDeck();BuildPile();RefreshShelf63();UpdateGates();Era();titleClock=toastTime=news=0;d.dry=0;d.rush67=0;for(int i=0;i<12;i++)NumaStep(1f/30);
   IEnumerator Open(float t){for(float k=0;k<t&&AtDesk;k+=dt){while(ToughAt68(d.opens63)||GoldAt63(d.opens63)&&false)d.opens63++;d.dry=0;if(prize<0&&leave63<0&&enter63>.24f){if(state==PeelStudio.Step.Turn){Turn(.427f);Turn(4);}if(state==PeelStudio.Step.Peel)Pull(dt*2.4f);else{dragging=true;Strain((state==PeelStudio.Step.Open?0:age)+1.7f*dt);}}Tick();if(f%40==0)yield return null;}}
   if(lv>=0){for(int i=0;i<30;i++)d.bag.Add((i*5+lv)%6);EnterDesk();yield return Open(lv==0?3.4f:lv>6?5.2f:3.0f);}
   if(Arg63("-nl")){int k=LostEach68*fl;V at=lostAt68[k],off=P(-3.4f,1.64f,-4.6f);Stand(at+off,at+P(1.5f,1.2f,3));yield return Go(at+off,at+P(1.5f,1.2f,3),at+P(-.7f,1.64f,-1.9f),at+V.up*.45f,2.4f);LookFor();yield return Hold(.5f);PickLost68(0);yield return Hold(3.4f);}
   if(Arg63("-nh")){Stand(wheel+P(-.6f,.29f,-3.6f),wheel);yield return Hold(.7f);shelfTop68=-1;Show(Page.Book);selected63=26;Gallery();yield return null;yield return end;yield return Hold(1.9f);SendAll68();yield return Hold(1.1f);Show(Page.None);for(int i=0;i<12;i++)d.bag.Add(i%6);EnterDesk();yield return Open(1.2f);d.home68[26]=1;for(int i=0;i<ItemKinds63;i++)if(d.home68[i]==1&&i!=26)d.home68[i]=i%2==0?2:1;int keep=d.home68[1];for(int i=0;i<26;i++)if(d.home68[i]==1)d.home68[i]=2;d.mailAt68=0;mailRest68=9;yield return Open(3.6f);Leave();d.bag.Clear();mail68=-1;PinRefresh68();
    yield return Go(wheel+P(3.0f,.3f,3.0f),wheel+P(0,.1f,0),wheel+P(.5f,.32f,2.7f),wheel+P(0,.05f,0),2.2f);yield return Hold(1.0f);}
  }
  if(Arg63("-numaFO")){ // the loudspeakers ask for a colour, and three handfuls answer
   orders68On=true;
   int first=Goal(7),cut=first+(Goal(6)-first)*3/10;trial=false;StageTower(cut,6);trial=true;d.floor=d.bottom=d.visited=6;d.rooftop=false;d.up63[0]=14;d.up63[1]=9;d.up63[3]=2;d.item63[0]=1;d.opens63=300;d.returns63=9;wake63=9;d.orderAt68=1<<28;SyncDeck();BuildPile();UpdateGates();Era();V a=P(-4.2f,1.64f,1.2f),la=P(-1.4f,1.25f,8);Stand(a,la);for(int i=0;i<3;i++)NumaStep(1f/60);titleClock=toastTime=news=0;yield return Hold(.5f);
   d.orderAt68=0;yield return Hold(3.4f);
   V look=la;for(int n=0;n<8&&Order68;n++){int id=-1;float best=1e9f;for(int i=0;i<exposed.Count;i++)if(exposed[i].tone==d.orderTone68){V v=Visible(exposed[i]);float q=(v-eye).sqrMagnitude+2*(v-look).sqrMagnitude;if(v.y>.4f&&v.y<2.4f&&v.z>1.5f&&q<best){best=q;id=i;}}if(id<0)break;V to=Visible(exposed[id]);yield return Go(a,look,a,to,.42f);look=to;Pick(id);BuildPile();yield return Hold(.55f);}
   yield return Hold(3.0f);
  }
  if(Arg63("-numaFG")){ // the giant capsule rolls out and is opened: -g<floor index>
   int fl=5;for(int i=0;i<8;i++)if(Arg63("-g"+i))fl=i;int first=fl==7?Skip63:Goal(fl+1),cut=first+(Goal(fl)-first)*52/100;trial=false;StageTower(cut,fl);trial=true;d.floor=d.bottom=d.visited=fl;d.rooftop=false;d.up63[0]=(7-fl)*7+4;for(int i=0;i<ItemKinds63;i++)d.item63[i]=7-i/6>fl?1:0;d.helperMet68=1;d.opens63=300;d.returns63=9;wake63=9;SyncDeck();BuildPile();RefreshShelf63();UpdateGates();Era();
   V a=P(3.9f,1.64f,-5.0f),la=P(8.6f,1.9f,5f),b=GiantAt+P(-1.75f,1.64f,-1.75f),lb=GiantAt+V.up*1.25f;Stand(a,la);giantFloor68=-1;for(int i=0;i<3;i++)NumaStep(1f/60);titleClock=toastTime=news=0;
   for(float k=0;k<2.7f;k+=dt){float u=Smooth(k/2.7f);Stand(a,V.Lerp(la,GiantAt+V.up*1.1f,u));Tick();if(f%40==0)yield return null;}yield return Go(a,GiantAt+V.up*1.1f,b,lb,1.3f);
   int n=0;for(float k=0;giantBurst68<0&&k<5;k+=dt){if(k>.25f+n*.33f){n++;PullGiant68();}Stand(b+P(R63-.5f,R63-.5f,0)*.05f*giantShake68,lb);Tick();if(f%40==0)yield return null;}
   for(float k=0;k<4.6f;k+=dt){float u=Smooth(k/2.6f);Stand(V.Lerp(b,b+P(-.7f,0,-.7f),u),lb+V.up*.25f*Sin(PI*Clamp01(k/2.4f)));Tick();if(f%40==0)yield return null;}
  }
  if(Arg63("-numaFH")){ // the robot at work
   trial=false;StageTower(Goal(6)+200,5);trial=true;d.floor=d.bottom=d.visited=5;d.up63[7]=2;d.item63[12]=1;d.helperMet68=1;SyncDeck();BuildPile();UpdateGates();Era();titleClock=toastTime=news=0;d.returns63=9;wake63=9;for(int i=0;i<60*4;i++)NumaStep(1f/60);
   for(float k=0;k<9.5f;k+=dt){titleClock=news=toastTime=0;float u=Smooth(k/9.5f);Stand(V.Lerp(P(5.9f,1.25f,.2f),P(4.9f,1.15f,-1.0f),u),V.Lerp(P(2.9f,.75f,2.2f),P(3.0f,.70f,1.3f),u));Tick();if(f%40==0)yield return null;}
  }
  if(Arg63("-numaFBack")){ // what the things bring back: -p1 the counter and the stall, -p2 two pictures of the roof, -p3 the restaurant, -p4 the roof itself
   void Set(int fl,int from,int at){trial=false;StageTower(from,fl);trial=true;d.floor=d.bottom=d.visited=fl;d.rooftop=false;d.returns63=9;wake63=9;d.up63[0]=5;d.opens63=30;d.back70=new int[8];d.back70[fl]=at;if(fl<7)d.back70[7]=63;wait70.Clear();show70=-1;d.orderAt68=1<<28;RoofVisit(false);UpdateGates();BuildPile();SyncDeck();Era();titleClock=toastTime=news=0;d.bag.Clear();rushOver67=lostAge68=99;d.bigText63=Arg63("-big");}
   if(Arg63("-p5")){Set(6,Goal(7)+500,1|4);Stand(P(-1.2f,1.64f,-1.9f),P(-7,1.2f,-6.3f));Bring70(9);yield return Hold(4.6f);}
   if(Arg63("-p1")){Set(7,Skip63+120,2|16|1);d.item63[0]=1;d.item63[1]=1;d.item63[4]=1;d.dry=99;force70=2;foreach(int c in new[]{3,0,2})d.bag.Add(c);Stand(P(-1.2f,1.64f,-2.2f),desk);yield return Hold(.2f);EnterDesk();int stop70=0;
    for(int g=0;g<1500&&stop70<8;g++){if(AtDesk&&prize<0&&leave63<0&&enter63>.3f&&!(d.item63[2]>0&&(show70>=0||wait70.Count>0))&&d.item63[2]==0){if(state==PeelStudio.Step.Turn){Turn(.427f);Turn(4);}if(state==PeelStudio.Step.Peel)Pull(dt*2.2f);else{dragging=true;Strain((state==PeelStudio.Step.Open?0:age)+1.9f*dt);}}
     if(d.item63[2]>0&&wait70.Count==0&&show70<0)stop70++;Tick();if(f%40==0)yield return null;}
    if(AtDesk)Leave();V a=P(-3.2f,1.64f,-2.6f),b=P(-11.4f,1.64f,-3.0f),c2=P(-12.6f,1.25f,-6.4f);Stand(a,P(-9,1.4f,-6));yield return Hold(.2f);yield return Go(a,P(-9,1.4f,-6),b,c2,2.6f);yield return Hold(3.4f);}
   if(Arg63("-p2")){Set(7,Skip63+150,2|4|16);Stand(P(2.6f,1.64f,-2.2f),P(6,2.2f,4));Bring70(0);yield return Hold(4.6f);Bring70(5);yield return Hold(4.6f);}
   if(Arg63("-p3")){Set(6,Goal(7)+500,1|4);V a=P(-1.2f,1.64f,-1.9f),b=P(-5.2f,1.64f,-3.1f);Stand(a,P(-7,1.2f,-6.3f));yield return Hold(.2f);Bring70(11);yield return Hold(3.6f);yield return Go(a,P(-7,1.2f,-6.3f),b,P(-6.5f,1.05f,-6.35f),1.6f);yield return Hold(3.0f);
    a=P(7.9f,1.64f,-1.2f);b=P(8.6f,1.64f,-2.6f);yield return Go(a,P(8,1.3f,-6.3f),b,P(9.2f,1.25f,-6.4f),1.8f);yield return Hold(2.6f);Bring70(7);yield return Hold(4.6f);}
   if(Arg63("-p4")){Set(6,Goal(7)+900,63);d.floor=7;d.card69=2|8|64|2048;d.pot63=60;d.potCoin63=23400;SyncDeck();RoofVisit(true);titleClock=0;V a=P(-1.0f,7.64f,-5.6f),b=P(1.6f,7.64f,1.6f);yield return Go(a,P(-1,10.5f,14),b,P(1.5f,12.5f,20),3.4f);a=P(1.2f,7.64f,12.9f);b=P(9.2f,7.64f,15.2f);yield return Go(a,P(5.5f,10.5f,20),b,P(16,8.9f,15.8f),4.2f);yield return Hold(1.6f);}
  }
  if(Arg63("-numaFCard")){ // the one plate and the card: a square, the reach, a miss, and the line
   d.returns63=9;wake63=9;d.up63[0]=8;d.jackpots63=2;d.pot63=150;d.potCoin63=48200;d.opens63=20;Stand(near,tv);d.queue63=60;Show(Page.Bingo);debt69=-99;foreach(int s in new[]{2,8,11,12,20,24}){d.card69|=1<<(s-1);seat69[s-1]=1;tone69[s-1]=s*3%6;}
   int nth=0;Roll63 told=null;for(int i=0;i<240;i++)NumaStep(1f/60);
   int[] when={130,560,1130,1830};int over=0;
   for(int g=0;g<60*62&&over<100;g++){if(nth<3&&g>=when[nth]&&debt69<0){debt69=4;}
    foreach(var q in rolls63)if(q.on&&q.phase==3&&q!=told&&q.u<.05f){told=q;debt69=-99;int c5=columnHole69[4],c4=columnHole69[3];if(nth==0){Aim69(q,c4,c4,0,false);q.goal=13;}else if(nth==1){callHeat68=1;call63="あつい！　リーチ　"+call63.Substring(call63.IndexOf("＋"));Aim69(q,Drain69,c5,1,false);}else if(nth==2){callHeat68=2;call63="激アツ！！　リーチ　"+call63.Substring(call63.IndexOf("＋"));Aim69(q,c5,c5,2,false);}nth++;}
    d.queue63=Max(d.queue63,40);Tick();if(f%40==0)yield return null;if(nth>=3&&jackpot63<0&&told!=null&&!told.on)over++;}
  }
  if(Arg63("-numaFT")){ // hot, all but lost, and back again
   d.returns63=9;wake63=9;d.up63[0]=8;d.jackpots63=2;d.pot63=240;d.potCoin63=8380;lean63=Tilt63;d.opens63=20;Stand(near,tv);d.queue63=9;Show(Page.Bingo);Roll63 b=null;
   for(int g=0;g<900&&b==null;g++){NumaStep(dt);foreach(var q in rolls63)if(q.on&&q.phase==1&&q.late>4)b=q;}foreach(var q in rolls63)if(q!=b&&q.phase<2){q.slot=0;q.win=q.prize=false;}
   b.slot=1;b.phase=2;b.bowl=2;b.u=.45f;b.len=1.2f;b.a=bowlAt[1]+P(.4f,-.6f,-.4f);b.b=BowlPoint(2,bowlR[2]*.90f,PI*.75f,BallR);d.queue63=flying63;bool set=false;
   for(int g=0;g<60*34;g++){if(b.phase==3&&!set){set=true;b.win=b.back=b.hope=true;b.heat=2;b.hole=1;b.lip=0;b.spin=1;b.turn0=PI*.75f;b.len=7.4f;float lip=HoleAngle(2,0)-(HoleR*.92f/HoleRing(2));b.span=Repeat(lip-b.turn0,2*PI)+6*PI;Call63(Third68(2,1240),3);callHeat68=2;Voice63("hot",.9f);reach63=2;star63=b;}
    foreach(var q in rolls63)if(q!=b&&q.phase==3&&q.bowl==2&&q.on)q.win=false;Tick();if(f%40==0)yield return null;if(set&&!b.on&&jackpot63<0&&callAge63>1.6f)break;}
   yield return Hold(.8f);
  }
  if(Arg63("-numaFB")){ // the same shop, floor by floor: worn, and then as it was
   foreach(int g in Arg63("-ground")?new[]{1,0}:Arg63("-deep")?new[]{3,2}:Arg63("-low")?new[]{5,4}:new[]{7,6}){d.floor=g;d.bottom=g;d.visited=g;SyncDeck();BuildPile();UpdateGates();Era();titleClock=toastTime=news=0;eye=P(-7.49f,1.64f,-4.85f);yaw=24;pitch=0;WalkCamera();yield return Hold(1.0f);
    d.bottom--;OpenPartition(g);healAt63=eye+P(1.2f,0,1.6f);float y0=yaw;for(float k=0;k<4.9f;k+=dt){titleClock=news=0;yaw=y0+30*Smooth(k/4.9f);WalkCamera();Tick();if(f%30==0)yield return null;}for(float k=0;k<1.3f;k+=dt){titleClock=news=toastTime=0;Tick();}}
   if(!Arg63("-low")){d.floor=0;d.bottom=-1;d.visited=0;SyncDeck();BuildPile();UpdateGates();Era();for(float k=0;k<4.2f;k+=dt){titleClock=news=toastTime=0;TownTick(dt);float u=Smooth(k/4.2f);eye=P(Lerp(9.5f,-8.2f,u),1.64f,-5.4f);yaw=Lerp(-24,22,u);pitch=-2;WalkCamera();Tick();if(f%30==0)yield return null;}}
  }
  if(F(5)){ // a golden one
   d.up63[0]=6;d.opens63=20;d.done=Skip63+31;BuildPile();d.salt63=0;for(int k=1;k<4000;k++){d.salt63=k;if(GoldAt63(Opened63+2))break;}for(int i=0;i<3;i++)d.bag.Add(new[]{3,0,2}[i]);Stand(P(-1.2f,1.64f,-2.2f),desk);EnterDesk();
   for(int g=0;g<900&&AtDesk;g++){if(prize<0&&leave63<0&&enter63>.24f){if(state==PeelStudio.Step.Turn){Turn(.427f);Turn(4);}if(state==PeelStudio.Step.Peel)Pull(dt*2.4f);else{dragging=true;float p=state==PeelStudio.Step.Reveal?age/Unlatch:0;Strain((state==PeelStudio.Step.Open?0:age)+(p>.36f&&p<.55f||p>.75f&&p<.8f?.45f:1.6f)*dt);}}Tick();if(f%40==0)yield return null;}yield return Hold(.5f);
  }
  if(F(8)){ // open, close, carry them over, and up they go
   d.returns63=9;wake63=9;d.up63[0]=5;d.item63[0]=1;d.item63[6]=1;d.up63[4]=1;d.opens63=9;d.done=Skip63+40;d.sent64=37;d.stored=4;d.empty64="3014";d.pot63=30;d.potCoin63=980;lean63=Tilt63;BuildPile();foreach(int c in new[]{3,0,2,1,5,4})d.bag.Add(c);d.dry=0;
   Stand(P(-1.2f,1.64f,-2.2f),desk);yield return Hold(.2f);EnterDesk();
   for(int g=0;g<1500&&AtDesk;g++){if(prize<0&&leave63<0&&enter63>.3f){if(state==PeelStudio.Step.Turn){Turn(.427f);Turn(4);}if(state==PeelStudio.Step.Peel)Pull(dt*2.2f);else{dragging=true;float p=state==PeelStudio.Step.Reveal?age/Unlatch:0;Strain((state==PeelStudio.Step.Open?0:age)+(p>.36f&&p<.42f||p>.75f&&p<.8f?.6f:1.9f)*dt);}}Tick();if(f%40==0)yield return null;}
   d.stored=16;d.empty64="3014256301425301";V from=P(.45f,1.64f,-1.25f),stop=Stand64(3.4f),box=Mouth64+V.down*.05f;Stand(from,desk);yield return Go(from,RigAt+V.up*1.5f,stop,box,1.7f);LookFor();yield return Hold(.6f);Use();yield return Hold(1.9f);
   V whole=Rig64Point(P(.4f,1.5f,0));yield return Go(stop,box,stop,whole,.7f);LookFor();yield return Hold(.5f);StartWatch66();for(int g=0;g<60*34&&watch66;g++){Tick();Watch66Tick(dt);if(f%40==0)yield return null;}yield return Hold(5.0f);Show(Page.None);
  }
  if(F(9)){ // the 7th floor: the same spiral goes on through the floor above
   trial=false;StageTower(Goal(7)+260,6);trial=true;d.returns63=9;wake63=9;d.bottom=6;d.rooftop=false;RoofVisit(false);UpdateGates();BuildPile();SyncDeck();Era();titleClock=news=0;d.bag.Clear();d.stored=30;d.empty64="301265413042510362415302146502";
   V a9=Stand64(3.1f),l9=Rig64Point(P(0,1.3f,0)),b9=Rig64Point(P(-.5f,1.64f,-2.3f)),u9=Rig64Point(P(0,4.6f,.1f)),w9=Rig64Point(P(1.4f,1.64f,-4.4f));Stand(a9,l9);yield return Hold(.1f);SendShells63();for(int i=0;i<60*5;i++)Climb64(1f/60);
   yield return Go(w9,Rig64Point(P(0,2.1f,0)),a9,l9,2.2f);yield return Go(a9,l9,b9,u9,2.0f);yield return Hold(4.0f);
  }
  if(F(6)){ // the family restaurant gets its lights back
   trial=false;StageTower(Goal(7)+2000,6);trial=true;d.bottom=6;d.done=Goal(6);d.pending=d.stored=d.sent=0;d.memories=1<<7;d.item63[0]=1;d.item63[1]=1;UpdateGates();BuildPile();SyncDeck();Era();
   eye=P(-7.49f,1.64f,-4.85f);yaw=62;pitch=2;WalkCamera();d.returns63=9;wake63=9;yield return Hold(1.2f);Debug.Log("F6 ready "+ReadyGate+" needed "+Needed);Gate63();yield return Hold(5.6f);
   float y1=yaw;for(float k=0;k<3.4f;k+=dt){yaw=y1-46*Smooth(k/3.4f);WalkCamera();Tick();if(f%40==0)yield return null;}yield return Hold(.8f);
  }
  if(F(4)){d.done=Goal(7);d.item63[0]=1;BuildPile();eye=P(-7.49f,1.64f,-4.85f);yaw=21;pitch=2;WalkCamera();d.returns63=9;wake63=9;yield return Hold(.8f);Gate63();yield return Hold(5.6f);
   float y0=yaw;for(float k=0;k<2.6f;k+=dt){yaw=y0+34*Smooth(k/2.6f);WalkCamera();Tick();if(f%40==0)yield return null;}yield return Hold(.7f);}
  File.WriteAllText(Path.Combine(dir,"sound.txt"),heard63.ToString());Debug.Log("NUMA FILM "+f+" frames, jackpots "+d.jackpots63);Debug.Log("NUMA COMPLETE");Application.Quit(0);
 }
}
