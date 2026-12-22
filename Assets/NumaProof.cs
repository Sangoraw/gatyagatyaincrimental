using UnityEngine;
using System.Collections;
using System.IO;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// Checks and pictures of the great machine: -numa1 the odds, -numa2 pictures, -numa3 film frames.
public partial class PeelStudio {
 void NumaStep(float dt){toastTime-=dt;TimeTick(dt);Update63(dt);if(menu==Page.None&&!AtDesk&&!d.rooftop)WalkCamera();}
 IEnumerator NumaProof(){
  yield return null;var end=new WaitForEndOfFrame();yield return end;string dir=Path.Combine(Folder,"Numa");Directory.CreateDirectory(dir);
  void Shot(string n){Capture();File.WriteAllBytes(Path.Combine(dir,n+".jpg"),capture.EncodeToJPG(90));}
  if(Arg63("-numa1")){
   int wins=0,reaches=0,sentAll=0,runs=24;float coins=0,worth=0;string gaps="";float longest=0;
   for(int run=0;run<runs;run++){
    d=Fresh();d.boardSeed=1000+run*7919;d.floor=run%2==0?7:6;rolls63.Clear();flying63=0;reach63=-1;star63=null;jackpot63=-1;swampOnWay=0;
    int last=0,total=run%2==0?240:450,given=0;
    while(given<total||d.queue63>0){
     if(d.queue63==0&&given<total){int n=run%2==0?6:14;d.stored+=n;worth+=n*Shell63Worth;given+=n;d.returns63++;if(d.returns63==1)d.dryReach63=99;Send63(n);}
     int j=d.jackpots63;Numa63(.05f);Check(d.queue63>=0&&d.pot63>=0&&d.potCoin63>=0&&flying63>=0&&flying63<40,"balls accounted for");
     if(d.jackpots63>j){gaps+=" "+(given-last);longest=Max(longest,given-last);last=given;}
    }
    while(jackpot63>=0)Numa63(.05f);
    Check(d.queue63==0&&rolls63.Count==0&&flying63==0,"every ball came to rest");wins+=d.jackpots63;reaches+=d.reaches63;sentAll+=given;coins+=d.board63+d.potCoin63;
   }
   Debug.Log("NUMA odds: shells "+sentAll+" third bowl "+reaches+" jackpots "+wins+", coins per shell worth "+(coins/worth).ToString("0.00")+", shells between"+gaps+", longest "+longest);
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  d.up63[0]=9;RoofVisit(false);titleClock=news=0;BuildPile();d.returns63=5;d.pot63=34;d.potCoin63=1840;lean63=Tilt63;yield return end;
  void Stand(V at,V to){eye=at;Face(to);WalkCamera();}
  if(Arg63("-numa2")){
   Stand(HutAt+P(-.6f,1.64f,-3.7f),HutAt+P(.1f,1.75f,0));for(int i=0;i<30;i++)NumaStep(1f/30);Shot("a-hut");
   Stand(P(-4.4f,1.64f,-5.4f),HutAt+P(.6f,1.6f,0));NumaStep(.03f);Shot("a-hut-far");
   Stand(HutAt+P(-.2f,1.64f,-2.5f),HutAt+P(.1f,1.6f,0));d.stored=9;SendShells63();for(int i=0;i<13;i++)NumaStep(1f/30);Shot("b-suck");for(int i=0;i<20;i++)NumaStep(1f/30);Shot("b-suck2");
   Show(Page.Bingo);for(int i=0;i<40;i++)NumaStep(1f/30);Shot("c-nails");
   for(int i=0;i<400&&reach63<1;i++)NumaStep(1f/30);
   bool one=false;for(int g=0;g<9000&&reach63<2;g++){foreach(var b in rolls63)if(b.phase<3)b.slot=1;if(d.queue63==0){d.stored=8;Send63(8);}NumaStep(1f/30);if(!one&&lead63!=null&&lead63.phase==3&&lead63.bowl==0&&lead63.u>.4f){Shot("d-bowl1");one=true;}if(lead63!=null&&lead63.phase==3&&lead63.bowl==1&&lead63.u>.4f&&lead63.u<.42f)Shot("d-bowl2");}
   Shot("e-reach");for(int s=0;s<6;s++){for(int g=0;g<400&&star63!=null&&star63.phase==3&&star63.u<.12f+s*.155f;g++)NumaStep(1f/30);Shot("f-third"+s);}
   for(int i=0;i<20;i++)NumaStep(1f/30);Shot("f-third-end");
   if(jackpot63<0)StartJackpot63();for(int i=0;i<8;i++){for(int k=0;k<16;k++)NumaStep(1f/30);Shot("g-win"+i);}
   Show(Page.None);while(jackpot63>=0)NumaStep(.05f);d.pot63=60;d.potCoin63=5200;
   Stand(HutAt+P(-.5f,1.64f,-4.3f),HutAt+P(0,1.2f,0));StartJackpot63();for(int i=0;i<10;i++){for(int k=0;k<26;k++)NumaStep(1f/30);Shot("h-floor"+i);}
   while(jackpot63>=0)NumaStep(.05f);Stand(P(-3f,1.64f,2.5f),P(-3,1.6f,8));Shot("i-hall");
   // the picture that comes up at the desk
   for(int i=0;i<3;i++)d.bag.Add(i);d.opens63=9;d.pot63=48;d.potCoin63=3000;EnterDesk();
   for(int g=0;g<9000&&reach63<2;g++){foreach(var b in rolls63)if(b.phase<3)b.slot=1;if(d.queue63==0){d.stored=8;Send63(8);}NumaStep(1f/30);}for(int i=0;i<60;i++){NumaStep(1f/30);Desk63(1f/30,false);pipOpen63=1;}Shot("j-desk");
   StartJackpot63();for(int i=0;i<4;i++){for(int k=0;k<26;k++){NumaStep(1f/30);Desk63(1f/30,false);}pipOpen63=1;Shot("j-deskwin"+i);}Leave();while(jackpot63>=0)NumaStep(.05f);
   RoofVisit(true);d.pot63=60;Stand(P(6.2f,7.64f,10),P(9.5f,14,25));for(int i=0;i<40;i++)NumaStep(1f/30);Shot("k-roof");Stand(P(8.4f,7.64f,18.6f),P(9.6f,12f,25));NumaStep(.03f);Shot("k-roofnear");
  }
  Debug.Log("NUMA COMPLETE");Application.Quit(0);
 }
}
