using UnityEngine;
using System.Collections;
using System.IO;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// Checks and pictures of the great machine: -numa1 the odds, -numa2 pictures, -numa3 film frames.
public partial class PeelStudio {
 void NumaStep(float dt){toastTime-=dt;TimeTick(dt);Update63(dt);if(menu==Page.None&&!AtDesk&&!d.rooftop)WalkCamera();}
 IEnumerator NumaProof(){
  if(System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s.StartsWith("-numaF"))){yield return NumaFilm();yield break;}
  yield return null;var end=new WaitForEndOfFrame();yield return end;string dir=Path.Combine(Folder,"Numa");Directory.CreateDirectory(dir);saveFile=Path.Combine(dir,"speed.json");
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
  if(Arg63("-numa4")){
   Font.textureRebuilt+=f=>Debug.Log("NUMA sheet "+f.name+" "+f.material.mainTexture.width+"x"+f.material.mainTexture.height+" at jackpot "+jackpot63.ToString("0.00"));
   var shots=new[]{"shop, set in view","shop, looking away","whole screen","desk with the little picture","jackpot in the shop"};string all="";
   for(int k=0;k<5;k++){
    menu=Page.None;View();if(k==0){d.stored=30;SendShells63();}Stand(k==1?P(-3f,1.64f,2.5f):HutAt+P(k==0?-2.5f:-.5f,1.64f,-4f),k==1?P(-3,1.6f,8):HutAt+P(k==0?-2.5f:0,1.5f,0));if(k==2)Show(Page.Bingo);if(k==3){for(int i=0;i<4;i++)d.bag.Add(i);d.opens63=9;EnterDesk();}if(k==4){if(AtDesk)Leave();d.bag.Clear();Stand(HutAt+P(-.5f,1.64f,-4f),HutAt+P(0,1.5f,0));StartJackpot63();}
    d.stored=30;Send63(30);if(k==3){reach63=2;sinceEnd63=0;}proof=false;Application.targetFrameRate=-1;QualitySettings.vSyncCount=0;float sum=0,worst=0;int n=0;
    for(int i=0;i<(k==4?900:260);i++){Finish63.probe=k==4;yield return null;string seen=Finish63.marks;Finish63.marks="";Finish63.Mark("after update");if(i>40){sum+=Time.unscaledDeltaTime;worst=Max(worst,Time.unscaledDeltaTime);n++;if(Time.unscaledDeltaTime>.016f)Debug.Log(seen+"\nNUMA slow "+shots[k]+" frame "+i+" "+(Time.unscaledDeltaTime*1000).ToString("0")+" ms at jackpot "+jackpot63.ToString("0.00")+" gc "+System.GC.CollectionCount(0));}}proof=true;all+=" | "+shots[k]+" "+(n/sum).ToString("0")+" fps, slowest "+(worst*1000).ToString("0.0")+" ms";
   }
   Debug.Log("NUMA speed"+all);
  }
  if(Arg63("-numa3")){
   d.done=Goal(7);BuildPile();eye=P(-7.49f,1.64f,-4.85f);yaw=21;pitch=2;WalkCamera();for(int i=0;i<10;i++)NumaStep(.05f);Shot("w00");d.item63[0]=1;Check(Gate63()&&opening==7,"opens");
   for(int i=0;i<175;i++){SlideDoor(1f/30);NumaStep(1f/30);if(i%12==0)Shot("w"+(i+1).ToString("000"));}
   for(int i=0;i<60;i++)NumaStep(1f/30);Shot("w999");
  }
  if(Arg63("-numa7")){
   for(int i=0;i<12;i++){d.bag.Clear();d.bag.Add(i%6);d.opens63=9;EnterDesk();for(int k=0;k<12;k++){NumaStep(1f/30);Desk63(1f/30,false);}foreach(var q in cups)if(q!=null&&q.pivot)q.pivot.gameObject.SetActive(false);for(var q=catRoll;q;q=q.parent)q.gameObject.SetActive(true);var t=item63[i];t.gameObject.SetActive(true);t.position=cam.transform.position+cam.transform.forward*2.2f+V.up*.36f;t.localScale=V.one*1.1f;Shot("i"+i.ToString("00"));t.gameObject.SetActive(false);Leave();}d.bag.Add(1);EnterDesk();for(int k=0;k<12;k++){NumaStep(1f/30);Desk63(1f/30,false);}int nn=0;foreach(var turn in new[]{P(18,-62,0),P(20,-40,0),P(28,-75,0),P(12,25,0),P(24,40,6),P(24,140,0),P(30,-110,0),P(10,-90,0)}){for(var q=catRoll;q;q=q.parent)q.gameObject.SetActive(true);var t=item63[10];t.gameObject.SetActive(true);t.localEulerAngles=turn;t.position=cam.transform.position+cam.transform.forward*2.2f+V.up*.36f;t.localScale=V.one*1.1f;Shot("k"+nn++);}item63[10].gameObject.SetActive(false);Leave();d.bag.Clear();for(int i=0;i<12;i++)d.item63[i]=1;RefreshShelf63();
  }
  if(Arg63("-numa6")){
   void Both(string n){d.plain63=true;Finish63Set();Shot(n+"0");d.plain63=false;Finish63Set();Shot(n+"1");float l0=finishRoom.look,l1=finishDesk.look;finishRoom.look=finishDesk.look=9;Shot(n+"2");finishRoom.look=l0;finishDesk.look=l1;}
   Stand(P(-7.49f,1.64f,-4.85f),P(-2,1.2f,6));Both("a");Stand(P(-3f,1.64f,2.5f),P(-3,1.2f,8));Both("b");Stand(HutAt+P(-.6f,1.64f,-3.7f),HutAt+P(.6f,1.4f,0));Both("c");
   for(int i=0;i<3;i++)d.bag.Add(i);d.opens63=9;EnterDesk();for(int i=0;i<30;i++){NumaStep(1f/30);Desk63(1f/30,false);}Both("d");for(int i=0;i<150&&state!=Step.Reveal;i++){NumaStep(1f/30);Desk63(1f/30,true);}for(int i=0;i<34;i++){NumaStep(1f/30);Desk63(1f/30,true);}Both("e");Leave();d.bag.Clear();
   RoofVisit(true);d.pot63=60;Stand(P(6.2f,7.64f,10),P(9.5f,14,25));for(int i=0;i<20;i++)NumaStep(1f/30);Both("f");
  }
  if(Arg63("-numa5")){
   Stand(P(-3f,1.64f,2.5f),P(-3,1.6f,8));LookFor();Shot("p-walk");Show(Page.Options);Shot("p-options");Show(Page.Up);Shot("p-up");d.bigText63=true;Shot("p-up-big");Show(Page.Options);Shot("p-options-big");Show(Page.None);Shot("p-walk-big");Show(Page.Bag);Shot("p-bag-big");Show(Page.Bingo);NumaStep(.05f);Shot("p-relay-big");Show(Page.Book);Shot("p-book-big");Show(Page.None);
   d.bigText63=false;d.play63=300;Shot("p-walk-late");for(int i=0;i<3;i++)d.bag.Add(i);BuildPile();EnterDesk();for(int i=0;i<30;i++){NumaStep(1f/30);Desk63(1f/30,false);}Shot("p-desk");Leave();d.bag.Clear();
  }
  if(Arg63("-numaA")){
   for(int f2=7;f2>=6;f2--){trial=false;StageTower(f2==7?300:Goal(7)+900,f2);trial=true;d.returns63=5;d.bottom=f2;d.rooftop=false;RoofVisit(false);UpdateGates();BuildPile();SyncDeck();Era();titleClock=news=0;yield return end;for(int i=0;i<5;i++)NumaStep(.05f);
    Stand(P(-7.49f,1.64f,-4.85f),P(-5,1.5f,3));d.bag.Clear();d.stored=4;d.empty64="3614";Carry(.02f);Shot("A"+f2+"-front");d.stored=0;Carry(.02f);Stand(Stand64(3.0f),Rig64Point(P(0,1.75f,0)));Shot("A"+f2+"-near");d.stored=3;d.empty64="301";for(int i=0;i<60;i++)NumaStep(1f/30);Stand(Stand64(2.75f),Mouth64);for(int i=0;i<40;i++)NumaStep(1f/30);Shot("A"+f2+"-ask");d.stored=0;for(int i=0;i<60;i++)NumaStep(1f/30);Shot("A"+f2+"-wait");Stand(Stand64(3.0f),Rig64Point(P(0,1.75f,0)));Stand(Rig64Point(P(-.3f,1.64f,-2.25f)),Rig64Point(P(0,6f,0)));Shot("A"+f2+"-up");Stand(Rig64Point(P(-.9f,1.64f,-2.0f)),Rig64Point(P(0,-2f,0)));Shot("A"+f2+"-down");Stand(P(-9.5f,1.64f,-2.6f),P(-9.5f,1.2f,3));Shot("A"+f2+"-stairs");Stand(P(-4.7f,1.64f,-2.5f),P(-4.7f,1.5f,3));Shot("A"+f2+"-aisle");}
  }
  if(Arg63("-numa9")){
   d.returns63=5;V from=Stand64(3.1f),mid=Rig64Point(P(0,1.75f,0));
   Stand(P(-7.49f,1.64f,-4.85f),P(-2,1.2f,6));Shot("a-walk");Stand(P(-.6f,1.64f,-3.2f),RigAt+V.up*1.5f);Shot("a-desk");Stand(P(-4.8f,1.64f,3.6f),RigAt+V.up*1.5f);Shot("a-back");Stand(from,mid);Shot("a-near");
   d.stored=9;d.empty64="301265410";LookFor();SendShells63();for(int i=0;i<380;i++){NumaStep(1f/30);if(i<30?i%5==0:i%19==0)Shot("t"+i.ToString("000"));}
   V[] eyes={P(.3f,1.64f,-2.6f),P(-2.0f,1.5f,-2.0f),P(-.5f,1.64f,-2.2f),P(-1.2f,1.64f,-1.9f),P(2.4f,1.7f,-2.0f)},looks={P(-.2f,.95f,0),P(-1.1f,.8f,-.7f),P(0,5.4f,.2f),P(.1f,-1.5f,0),P(1.1f,1.35f,-1.1f)};d.stored=16;SendShells63();for(int i=0;i<150;i++)NumaStep(1f/30);
   for(int q=0;q<3;q++){for(int k=0;k<5;k++){Stand(Rig64Point(eyes[k]),Rig64Point(looks[k]));hint="";Shot("u"+k+"-"+q);}for(int i=0;i<34;i++)NumaStep(1f/30);}
  }
  if(Arg63("-numaB")){
   d.returns63=5;d.sent64=126;void Step1(int n,float q=1f/60){for(int i=0;i<n;i++)NumaStep(q);}
   V[] eyes={Stand64(2.75f)-RigAt,Ring64(30,3.6f,1.64f),P(-.2f,1.64f,-4.6f),Ring64(70,2.3f,1.64f),Ring64(5,2.6f,1.64f)},looks={Mouth64-RigAt,Ring64(70,1.5f,1.5f),P(0,1.9f,0),Ring64(56,1.66f,1.05f),Ring64(-10,1.66f,.75f)};
   void All(string n){for(int k=0;k<5;k++){Stand(Rig64Point(eyes[k]),Rig64Point(looks[k]));LookFor();NumaStep(.0001f);Shot("B"+k+"-"+n);}}
   d.bag.Clear();d.stored=0;d.empty64="";All("rest");d.stored=5;d.empty64="30142";Stand(Rig64Point(eyes[0]),Rig64Point(looks[0]));LookFor();Step1(40);Shot("C00");Check(target==11,"he is in reach");Check(Aim64,"aimed at his mouth");
   int m=1;for(int t=0;t<5;t++){Throw64(false);for(int q=0;q<4;q++){Step1(q==3?9:6);Shot("C"+(m++).ToString("00"));}}{V face=Mouth64+(eye-Mouth64).normalized*1.15f;V keep=eye;Stand(face,Mouth64);Shot("E0");Step1(9);Shot("E1");Step1(30);Shot("E2");Step1(6);Shot("E3");Stand(keep,Mouth64);}Check(d.nice64==0&&bonus64==1,"five in a row bring a golden one: "+d.nice64+" "+bonus64);
   for(int q=0;q<4;q++){Step1(12);Shot("C"+(m++).ToString("00"));}
   int[] who={1,1,3,1,3,4,4,2,4,2,2,2};for(int q=0;q<24;q++){int k=who[q/2];Stand(Rig64Point(eyes[k]),Rig64Point(looks[k]));Step1(12);Shot("D"+q.ToString("00")+"-"+k);}
   Stand(Rig64Point(Ring64(-50,2.7f,1.5f)),Rig64Point(Ring64(-72,1.72f,1.3f)));Shot("E4");Stand(Rig64Point(Ring64(88,2.75f,1.5f)),Rig64Point(Ring64(HeadA,HeadR,1.4f)));Shot("E5");Step1(60*14);All("done");d.stored=20;d.empty64="30142530142533014253";Stand(Rig64Point(eyes[0]),Rig64Point(looks[0]));LookFor();SendShells63();for(int q=0;q<8;q++){Step1(11);Shot("F"+q);}
  }
  if(Arg63("-numaG")){ // the station master of every floor: resting, hungry, biting, blowing his whistle; then with the lights back
   d.returns63=5;d.bag.Clear();void Step1(int n,float q=1f/60){for(int i=0;i<n;i++)NumaStep(q);}
   V stand=Rig64Point(Stand64(2.75f)-RigAt),close=Mouth64+(stand-Mouth64).normalized*1.45f;close.y=Mouth64.y-.02f;V see=Mouth64+V.up*.06f;var seen=new System.Collections.Generic.HashSet<string>();
   for(int lit=0;lit<2;lit++){d.bottom=lit==0?7:6;for(int k=7;k>=0;k--){show65=k;d.stored=0;d.empty64="";Stand(close,see);LookFor();Step1(lit==0&&k==7?420:100);Shot("G"+lit+k+"-a");Check(shown65==k&&hat65[k].gameObject.activeSelf,"master "+(k+1)+"F dressed");seen.Add(say64);if(lit==1)continue;
     d.stored=3;d.empty64="301";Step1(50);Shot("G"+lit+k+"-b");Stand(stand,Mouth64);LookFor();Step1(8);Shot("G"+lit+k+"-p");Stand(close,see);LookFor();Throw64(false);Step1(27);Shot("G"+lit+k+"-c");Step1(26);Throw64(false);Step1(60);Throw64(false);for(int i=0;i<400&&depart64>.3f;i++)Step1(1);Step1(16);Shot("G"+lit+k+"-d");Step1(500);}}
   Check(seen.Count>=8,"each says his own words "+seen.Count);show65=-1;d.bottom=7;
  }
  if(Arg63("-numa8")){
   foreach(int n in new[]{1,4}){
    d.stored=n==1?2:15;d.empty64=n==1?"30":"301245103254160";d.item63[0]=1;d.item63[6]=n==1?0:1;d.up63[4]=2;d.opens63=9;d.dry=0;for(int i=0;i<2*n;i++)d.bag.Add((i*3+3)%6);reelBatch63=n;EnterDesk();int f=0,k=0;
    for(;f<900&&AtDesk&&k<26;f++){
     if(prize<0&&leave63<0&&enter63>.24f){if(state==Step.Turn){Turn(.427f);Turn(4);}if(state==Step.Peel)Pull(.08f);else{dragging=true;Strain((state==Step.Open?0:age)+2.2f/60);}}
     NumaStep(1f/60);Desk63(1f/60,false);Feedback(1f/60);if((prize>=0||leave63>=0)&&f%4==0)Shot("s"+n+"-"+(k++).ToString("00"));}
    if(AtDesk)Leave();d.bag.Clear();
   }
  }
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
   RoofVisit(true);d.pot63=60;Stand(P(6.2f,7.64f,10),P(9.5f,14,25));for(int i=0;i<40;i++)NumaStep(1f/30);Shot("k-roof");Stand(P(8.4f,7.64f,18.6f),P(9.6f,12f,25));NumaStep(.03f);Shot("k-roofnear");Stand(P(9.2f,7.64f,16.4f),P(9.6f,14f,25));StartJackpot63();for(int i=0;i<4;i++){for(int k=0;k<34;k++)NumaStep(1f/30);Shot("l-roofwin"+i);}
  }
  Debug.Log("NUMA COMPLETE");Application.Quit(0);
 }
}
