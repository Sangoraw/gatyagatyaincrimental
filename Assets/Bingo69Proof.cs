using UnityEngine;
using System.Collections;
using System.IO;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio {
 // one ball by itself, sent to the plate; hole<0: whatever is drawn
 Roll63 Lone69(int hole,int lip,int heat,bool back){
  foreach(var q in rolls63){q.on=false;q.t.gameObject.SetActive(false);}rolls63.Clear();flying63=0;reach63=-1;star63=null;d.queue63=1;debt69=2;
  var b=Launch63();rolls63.Add(b);b.win=true;b.prize=false;b.phase=2;b.bowl=2;b.a=P(0,GateY,-.45f);b.b=BowlPoint(2,bowlR[2]*.90f,PI*.75f,BallR);b.len=.62f;b.u=.9f;
  for(int i=0;i<60&&b.phase!=3;i++)NumaStep(1f/60);
  if(hole>=0)Aim69(b,hole,lip,heat,back);
  return b;}
 void Aim69(Roll63 b,int hole,int lip,int heat,bool back){b.hole=hole;b.lip=lip;b.win=Shines69(hole);b.goal=hole<5?Target69(holeColumn69[hole],false):-1;b.back=back;b.heat=heat;float at=HoleAngle(2,lip)-HoleR*.92f/HoleRing(2);b.span=Repeat(at-b.turn0,2*PI)+2*PI*(b.hope?3:2);}
 IEnumerator Card69Proof(){
  string dir=Path.Combine(Folder,"Numa");Directory.CreateDirectory(dir);void Shot(string n){Capture();File.WriteAllBytes(Path.Combine(dir,n+".jpg"),capture.EncodeToJPG(90));}
  void Stand(V at,V to){eye=at;Face(to);WalkCamera();}
  var end=new WaitForEndOfFrame();d=Fresh();d.floor=d.bottom=6;
  // the rules
  Check(holeColumn69[columnHole69[0]]==0&&holeColumn69[columnHole69[4]]==4&&columnHole69[2]==0,"holes and columns belong together");
  for(int c=0;c<5;c++)Check(c==0||BowlPointX69(columnHole69[c])>BowlPointX69(columnHole69[c-1]),"the holes stand in the order of the columns");
  d.card69=0;Check(!Reach69&&Missing69==4,"an empty card waits for four");d.card69=1<<10|1<<11|1<<13;Check(Reach69&&Finish69(4)==14&&Finish69(0)<0&&Shines69(columnHole69[4])&&!Shines69(Drain69),"three beside the middle shine for the fourth");
  for(int i=0;i<40;i++){int n=NewCard69();d.card69=n;Check(Missing69==1&&!line69Left(),"a new card is one short");}
  d.card69=31;Check(line69Left(),"a finished line is seen");
  d.card69=1<<25;Check(!Valid63(d),"a card out of range is refused");{var hold=d;d=Fresh();Check(SoundSave(d),"a fresh game is sound");d.card69=5;Check(Valid63(d)&&SoundSave(d),"a card is kept");d=hold;}
  Debug.Log("NUMA rules done");
  // what it looks like
  RoofVisit(false);titleClock=toastTime=news=0;d.jackpots63=2;d.returns63=9;wake63=9;d.up63[0]=8;d.pot63=140;d.potCoin63=52000;
  int Set(params int[] squares){int m=0;foreach(int s in squares){m|=1<<(s-1);seat69[s-1]=1;tone69[s-1]=s*3%6;}for(int s=0;s<25;s++)if((m>>s&1)==0)seat69[s]=0;d.card69=m;return m;}
  Set(1,8,16,24);Stand(HutAt+P(-.6f,1.64f,-3.7f),HutAt+P(.1f,1.75f,0));Show(Page.Bingo);d.queue63=30;debt69=-99;for(int i=0;i<150;i++)NumaStep(1f/30);yield return null;yield return end;Shot("c1-wide");
  var b=Lone69(3,3,0,false);for(int i=0;i<60*12&&b.on;i++){NumaStep(1f/60);if(i==60||i==200||b.phase==7&&b.u>.30f&&b.u<.32f||b.phase==7&&b.u>.60f&&b.u<.614f){yield return end;Shot("c2-"+i.ToString("000"));}}
  Set(2,7,8,11,12,14,20,24);b=Lone69(Drain69,columnHole69[4],1,false);for(int i=0;i<60*12&&b.on;i++){NumaStep(1f/60);if(i==90||i==330||i==410||i==436){yield return end;Shot("c3-"+i.ToString("000"));}}
  Set(2,7,8,11,12,14,20,24);b=Lone69(columnHole69[4],columnHole69[4],2,true);int k=0;for(int i=0;i<60*24&&(b.on||jackpot63>=0&&jackpot63<9.6f);i++){NumaStep(1f/60);if(i>420&&i%50==0){yield return end;Shot("c4-"+(k++).ToString("00"));}}
  for(int i=0;i<40;i++)NumaStep(1f/30);yield return null;yield return end;Shot("c5-fever");
  Show(Page.None);Stand(P(-3f,1.64f,2.5f),P(-3,1.6f,8));Set(2,7,8,11,12,14,20,24);d.fuku68=0;b=Lone69(Drain69,columnHole69[4],1,false);pipOpen63=1;for(int i=0;i<230;i++)NumaStep(1f/60);yield return null;yield return end;Shot("c6-pip");
  RoofVisit(true);Stand(P(6.2f,7.64f,10),P(9.5f,14,25));for(int i=0;i<20;i++)NumaStep(1f/30);yield return null;yield return end;Shot("c7-roof");Stand(P(9.2f,7.64f,15.4f),P(9.6f,14f,25));NumaStep(.03f);yield return null;yield return end;Shot("c8-near");
  Debug.Log("NUMA COMPLETE");Application.Quit(0);
 }
 float BowlPointX69(int hole)=>BowlPoint(2,HoleRing(2),HoleAngle(2,hole)).x;
}
