using UnityEngine;
using System.Collections;
using System.IO;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// Films with their own sound list: -numaF1 waking the machine, F2 a near miss, F3 a jackpot while opening, F4 the floor comes back.
public partial class PeelStudio {
 IEnumerator NumaFilm(){
  yield return null;var end=new WaitForEndOfFrame();yield return end;string dir=Path.Combine(Folder,"Film");Directory.CreateDirectory(dir);saveFile=Path.Combine(dir,"film.json");
  RoofVisit(false);titleClock=news=0;BuildPile();film63=true;muted=false;int f=0;const float dt=1f/60;
  Hear63Note(theme,0,1);Hear63Note(Clip63("roll"),0,1);
  void Tick(){
   filmAt63=f/60f;NumaStep(dt);if(AtDesk)Desk63(dt,false);Feedback(dt);if(menu==Page.None)SlideDoor(dt);
   if(Pip63)pipOpen63=Min(1,pipOpen63+dt*5);
   float want=0,pitch=1;if(star63!=null&&star63.on&&star63.phase==3){float u=star63.u;want=(star63.bowl==2?.8f:.45f)*(WatchBig63?1:.6f)*(u>.6f?1-Smooth((u-.6f)/.28f):1);pitch=1.25f-.6f*u;}
   float hush=jackpot63>=0&&jackpot63<6.5f?.12f:star63!=null&&star63.on&&star63.phase==3&&star63.bowl==2?Lerp(1,.06f,Smooth(star63.u*2.2f)):1;hush63=MoveTowards(hush63,hush,dt*(hush<hush63?1.6f:.35f));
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
  if(F(5)){ // a golden one
   d.up63[0]=6;d.opens63=20;d.done=Skip63+31;BuildPile();d.salt63=0;for(int k=1;k<4000;k++){d.salt63=k;if(GoldAt63(Opened63+2))break;}for(int i=0;i<3;i++)d.bag.Add(new[]{3,0,2}[i]);Stand(P(-1.2f,1.64f,-2.2f),desk);EnterDesk();
   for(int g=0;g<900&&AtDesk;g++){if(prize<0&&leave63<0&&enter63>.24f){if(state==PeelStudio.Step.Turn){Turn(.427f);Turn(4);}if(state==PeelStudio.Step.Peel)Pull(dt*2.4f);else{dragging=true;float p=state==PeelStudio.Step.Reveal?age/Unlatch:0;Strain((state==PeelStudio.Step.Open?0:age)+(p>.36f&&p<.55f||p>.75f&&p<.8f?.45f:1.6f)*dt);}}Tick();if(f%40==0)yield return null;}yield return Hold(.5f);
  }
  if(F(8)){ // open, close, carry them over, and up they go
   d.returns63=9;wake63=9;d.up63[0]=5;d.item63[0]=1;d.item63[6]=1;d.up63[4]=1;d.opens63=9;d.done=Skip63+40;d.sent64=37;d.stored=4;d.empty64="3014";d.pot63=30;d.potCoin63=980;lean63=Tilt63;BuildPile();foreach(int c in new[]{3,0,2,1,5,4})d.bag.Add(c);d.dry=0;
   Stand(P(-1.2f,1.64f,-2.2f),desk);yield return Hold(.2f);EnterDesk();
   for(int g=0;g<1500&&AtDesk;g++){if(prize<0&&leave63<0&&enter63>.3f){if(state==PeelStudio.Step.Turn){Turn(.427f);Turn(4);}if(state==PeelStudio.Step.Peel)Pull(dt*2.2f);else{dragging=true;float p=state==PeelStudio.Step.Reveal?age/Unlatch:0;Strain((state==PeelStudio.Step.Open?0:age)+(p>.36f&&p<.42f||p>.75f&&p<.8f?.6f:1.9f)*dt);}}Tick();if(f%40==0)yield return null;}
   V from=P(.45f,1.64f,-1.25f),stop=Stand64(3.25f);Stand(from,desk);yield return Go(from,RigAt+V.up*1.5f,stop,Mouth64,1.7f);LookFor();yield return Hold(.7f);int toss=0;while(Loose>0){toss++;Throw64(false);yield return Hold(toss==2?.17f:toss==3?1.0f:.42f);}yield return Hold(.75f);
   V low=Rig64Point(P(0,1.15f,-.5f)),side=Rig64Point(P(-.4f,1.64f,-3.5f)),mid8=Rig64Point(P(0,2.6f,0)),near8=Rig64Point(P(-.5f,1.64f,-2.35f)),sky=Rig64Point(P(0,4.5f,.1f));
   V bars=Rig64Point(Ring64(66,RailR,1.25f));yield return Go(stop,Mouth64,stop,bars,.5f);yield return Hold(1.0f);V tiles=Rig64Point(Ring64(-12,1.70f,.60f)),by=Rig64Point(Ring64(8,3.0f,1.55f));yield return Go(stop,bars,by,tiles,.6f);yield return Hold(1.7f);stop=by;bars=tiles;V front=Rig64Point(P(.35f,1.64f,-3.3f));yield return Go(stop,bars,front,low,1.0f);stop=front;yield return Hold(1.4f);yield return Go(stop,low,side,mid8,2.4f);yield return Hold(2.2f);yield return Go(side,mid8,near8,sky,2.2f);yield return Hold(3.6f);Show(Page.Bingo);yield return Hold(4.0f);Show(Page.None);
  }
  if(F(9)){ // the 7th floor: the same spiral goes on through the floor above
   trial=false;StageTower(Goal(7)+260,6);trial=true;d.returns63=9;wake63=9;d.bottom=6;d.rooftop=false;RoofVisit(false);UpdateGates();BuildPile();SyncDeck();Era();titleClock=news=0;d.bag.Clear();d.stored=30;d.empty64="301265413042510362415302146502";
   V a9=Stand64(3.1f),l9=Rig64Point(P(0,1.3f,0)),b9=Rig64Point(P(-.5f,1.64f,-2.3f)),u9=Rig64Point(P(0,4.6f,.1f)),w9=Rig64Point(P(1.4f,1.64f,-4.4f));Stand(a9,l9);yield return Hold(.1f);SendShells63();for(int i=0;i<60*5;i++)Climb64(1f/60);
   yield return Go(w9,Rig64Point(P(0,2.1f,0)),a9,l9,2.2f);yield return Go(a9,l9,b9,u9,2.0f);yield return Hold(4.0f);
  }
  if(F(10)){ // the station master, one floor after another
   d.returns63=9;wake63=9;d.up63[0]=5;d.coins=240;d.sent64=412;d.pot63=30;d.potCoin63=980;d.bag.Clear();V stand=Stand64(2.75f),close=Mouth64+(stand-Mouth64).normalized*1.62f;close.y=1.88f;V see=Mouth64+V.up*.13f;
   for(int k=7;k>=0;k--){
    if(k==6){trial=false;StageTower(Goal(7)+260,6);trial=true;d.returns63=9;wake63=9;d.bottom=6;d.rooftop=false;RoofVisit(false);UpdateGates();BuildPile();SyncDeck();Era();titleClock=news=0;d.bag.Clear();d.sent64=530;}
    if(k==5){d.ended63=true;d.bottom=5;UpdateGates();Era();titleClock=news=0;test65=.92f;}
    show65=k;d.nice64=0;d.stored=0;d.empty64="";sayAge64=99;greeted65=k==7?255:0;Stand(close,see);LookFor();muted=true;for(int i=0;i<60*(k==7?9:1);i++){sayAge64=99;if(k!=7)greeted65=255;Climb64(1f/60);}if(k!=7)greeted65=0;muted=false;Debug.Log("MASTER "+(k+1)+" "+f);
    yield return Hold(k==7?1.5f:1.15f);d.stored=2;d.empty64=(k%6)+""+((k+3)%6);yield return Hold(k==7?1.1f:.5f);Throw64(false);yield return Hold(.62f);Throw64(false);yield return Hold(k==7?2.1f:1.55f);
    if(k==7){muted=true;for(int i=0;i<60*9;i++)Climb64(1f/60);muted=false;Debug.Log("MASTER lit "+f);yield return Hold(.5f);d.bottom=6;Era();greeted65=255;sayAge64=99;yield return Hold(2.6f);}
    muted=true;for(int i=0;i<60*12;i++)Climb64(1f/60);muted=false;
   }
   Debug.Log("MASTER end "+f);show65=-1;test65=-1;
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
