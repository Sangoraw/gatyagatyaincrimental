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
   for(int i=0;i<ItemKinds63;i++){d.bag.Clear();d.bag.Add(i%6);d.opens63=9;EnterDesk();for(int k=0;k<12;k++){NumaStep(1f/30);Desk63(1f/30,false);}foreach(var q in cups)if(q!=null&&q.pivot)q.pivot.gameObject.SetActive(false);for(var q=catRoll;q;q=q.parent)q.gameObject.SetActive(true);var t=item63[i];t.gameObject.SetActive(true);t.position=cam.transform.position+cam.transform.forward*2.2f+V.up*.36f;t.localScale=V.one*1.1f;Shot("i"+i.ToString("00"));t.gameObject.SetActive(false);Leave();}d.bag.Add(1);EnterDesk();for(int k=0;k<12;k++){NumaStep(1f/30);Desk63(1f/30,false);}int nn=0;foreach(var turn in new[]{P(18,-62,0),P(20,-40,0),P(28,-75,0),P(12,25,0),P(24,40,6),P(24,140,0),P(30,-110,0),P(10,-90,0)}){for(var q=catRoll;q;q=q.parent)q.gameObject.SetActive(true);var t=item63[10];t.gameObject.SetActive(true);t.localEulerAngles=turn;t.position=cam.transform.position+cam.transform.forward*2.2f+V.up*.36f;t.localScale=V.one*1.1f;Shot("k"+nn++);}item63[10].gameObject.SetActive(false);Leave();d.bag.Clear();for(int i=0;i<12;i++)d.item63[i]=1;RefreshShelf63();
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
    Stand(P(-7.49f,1.64f,-4.85f),P(-5,1.5f,3));d.bag.Clear();d.stored=4;d.empty64="3614";Carry(.02f);Shot("A"+f2+"-front");d.stored=0;Carry(.02f);Stand(Stand64(3.0f),Rig64Point(P(0,1.75f,0)));Shot("A"+f2+"-near");Stand(Rig64Point(P(-.3f,1.64f,-2.25f)),Rig64Point(P(0,6f,0)));Shot("A"+f2+"-up");Stand(Rig64Point(P(-.9f,1.64f,-2.0f)),Rig64Point(P(0,-2f,0)));Shot("A"+f2+"-down");Stand(P(-9.5f,1.64f,-2.6f),P(-9.5f,1.2f,3));Shot("A"+f2+"-stairs");Stand(P(-4.7f,1.64f,-2.5f),P(-4.7f,1.5f,3));Shot("A"+f2+"-aisle");}
  }
  if(Arg63("-numa9")){
   d.returns63=5;V from=Stand64(3.1f),mid=Rig64Point(P(0,1.75f,0));
   Stand(P(-7.49f,1.64f,-4.85f),P(-2,1.2f,6));Shot("a-walk");Stand(P(-.6f,1.64f,-3.2f),RigAt+V.up*1.5f);Shot("a-desk");Stand(P(-4.8f,1.64f,3.6f),RigAt+V.up*1.5f);Shot("a-back");Stand(from,mid);Shot("a-near");
   d.stored=9;d.empty64="301265410";LookFor();SendShells63();for(int i=0;i<380;i++){NumaStep(1f/30);if(i<30?i%5==0:i%19==0)Shot("t"+i.ToString("000"));}
   V[] eyes={P(.3f,1.64f,-2.6f),P(-2.0f,1.5f,-2.0f),P(-.5f,1.64f,-2.2f),P(-1.2f,1.64f,-1.9f),P(2.4f,1.7f,-2.0f)},looks={P(-.2f,.95f,0),P(-1.1f,.8f,-.7f),P(0,5.4f,.2f),P(.1f,-1.5f,0),P(1.1f,1.35f,-1.1f)};d.stored=16;SendShells63();for(int i=0;i<150;i++)NumaStep(1f/30);
   for(int q=0;q<3;q++){for(int k=0;k<5;k++){Stand(Rig64Point(eyes[k]),Rig64Point(looks[k]));hint="";Shot("u"+k+"-"+q);}for(int i=0;i<34;i++)NumaStep(1f/30);}
  }
  if(Arg63("-numaB")){
   {var keep=d;                                                            // what the review of the night found
    trial=false;StageTower(Count,0);trial=true;d.visited=0;d.medals=0;SyncDeck();UpdateGates();d.done--;d.bag.Add(2);menu=Page.None;opening=0;Check(SoundSave(d)&&!ReadyGate&&!Gate63()&&NoGate68.StartsWith("カゴ"),"the ground floor waits for the basket: "+NoGate68);
    d.done++;d.bag.Clear();d.pending=3;d.stored=0;Check(!ReadyGate==Loose>0,"and for the empties "+Loose);d.pending=0;Check(ReadyGate&&Gate63()&&d.bottom==-1&&SoundSave(d),"then its lights come back");target=10;Use();Check(letter<0&&menu==Page.None&&opening>=0,"a second press at the door waits for the lights");opening=0;Check(NoGate68.StartsWith("正面"),"L points to the front door");
    {var hold=d;d=Fresh();d.orderNeed68=6;d.orderHave68=2;Check(!Order68&&Valid63(d),"no slip for a colour");d.done=Skip63+90;Order68Tick(.1f);Check(d.orderNeed68==0&&d.orderHave68==0,"a slip left in an older save is thrown away");for(int i=0;i<200;i++)Order68Tick(.1f);Check(d.orderNeed68==0,"and nobody asks");d=Fresh();d.motion63=1;d.opens63=20;rush67=true;rushAge67=2;rushLeft67=RushTime67*.5f;RushTick67(.01f);Check(d.rush67>RushNeed67*.4f&&d.rush67<RushNeed67*.6f,"half a time service is half a gauge in the save: "+d.rush67);RushDrop67();Check(!rush67&&d.rush67>RushNeed67*.4f,"and getting up keeps it");d.helper68=9;d.floor=7;d.bottom=6;Helper68Tick(.01f);Check(d.helper68==9,"the robot keeps its crate while visiting a lit floor");rushAge67=rushOver67=99;d=hold;}
    d=keep;rushOver67=.3f;rush67=false;for(int i=0;i<90;i++)NumaStep(1f/30);Check(rushOver67>2.6f,"the band of the time service goes away on the floor too");
    d.jackpots63=2;d.cap68=300;d.floor=5;d.bottom=5;int a=Full68;d.floor=7;Check(Full68==a&&Base63==base63[5],"the machine does not care where one stands");d.cap68=0;Check(Full68==CapAt68||Wait68>390,"an older save takes the floor's own size");
    for(int i=0;i<ItemKinds63;i++){d.item63[i]=i%3;d.home68[i]=0;}int can=Waiting68;Check(can>0&&!CanHome68(0)&&!CanHome68(6),"things of the story stay");
    float was=Mult63;d.opens63=100;SendAll68();Check(Waiting68==0&&Posted68==can&&Valid63(d)&&d.mailAt68==100+MailAfter68,"all sent home: "+can);
    menu=Page.None;opening=0;Mail68Tick(3);Check(mail68<0,"no answer before its time");int answers=0;for(int i=0;i<6000&&Posted68>0;i++){d.opens63++;for(int k=0;k<4;k++)Mail68Tick(1);if(mail68>=0&&mailAge68<1.1f){}answers=Replied68;}
    Check(answers==can&&Mult63>was,"every one answered: "+answers);Check(Valid63(JsonUtility.FromJson<Ledger>(JsonUtility.ToJson(d))),"kept in the save");
    for(int i=0;i<ItemKinds63;i++)Check(i%6==0==(reply68[i]=="")&&reply68[i].Length<28,"reply "+i);mail68=-1;for(int i=0;i<ItemKinds63;i++){d.item63[i]=0;d.home68[i]=0;}RefreshShelf63();d.opens63=9;d.jackpots63=0;d.floor=d.bottom=7;}
   d.returns63=5;d.sent64=126;void Step1(int n,float q=1f/60){for(int i=0;i<n;i++)NumaStep(q);}
   // the way has no jumps: no step longer than 6 m/s
   {float far=0,at=0;V last=Start66(0);for(float t=0;t<Pre66+from64[1];t+=1f/600){V p=t<Pre66?Start66(t):Path64(t-Pre66);float m=(p-last).magnitude*600;if(m>far){far=m;at=t;}last=p;}Check(far<6.5f,"the way is smooth: "+far.ToString("0.0")+" m/s at "+at.ToString("0.00")+" of "+Pre66.ToString("0.00"));Check(SwirlT>1.5f&&SwirlT<3,"time in the funnel "+SwirlT.ToString("0.00"));}
   {float near=9,when=0;for(float t=0;t<Pre66+from64[5]+2;t+=.005f){V a=t<Pre66?Start66(t):Path64(t-Pre66),b=t+Tick64<Pre66?Start66(t+Tick64):Path64(t+Tick64-Pre66);float m=(a-b).magnitude;if(m<near){near=m;when=t;}}Debug.Log("NUMA two in a row come as near as "+near.ToString("0.000")+" at "+when.ToString("0.00"));}
   V[] eyes={Stand64(3.3f)-RigAt,P(-.2f,1.64f,-4.6f),P(.98f,3.02f,-.62f),P(2.6f,1.6f,-2.6f),P(1.05f,1.64f,-3.0f),Ring64(5,2.6f,1.64f)},looks={P(.9f,1.45f,0),P(0,1.9f,0),Ring64(HeadA,HeadR,RimY-.1f),P(1.9f,1.5f,0),Box66(P(0,.8f,0)),Ring64(-10,1.66f,.75f)};
   void Look(int k){Stand(Rig64Point(eyes[k]),Rig64Point(looks[k]));LookFor();}
   void All(string n){for(int k=0;k<6;k++){Look(k);NumaStep(.0001f);Shot("B"+k+"-"+n);}}
   void Heap(string n){int inBox=0,seats=0;foreach(int id in line64){inBox++;if(cap64[id].seat>=0){seats++;Check(who66[cap64[id].seat]==id,"a seat belongs to one");}}int held=0;foreach(int id in who66)if(id>=0)held++;Check(held==seats&&seats==Min(inBox,who66.Length),"the heap is in order "+n+": "+inBox+" "+seats+" "+held);}
   d.bag.Clear();d.stored=0;d.empty64="";All("rest");d.stored=7;d.empty64="3014265";Look(0);Step1(20);Shot("C00");Check(target==11,"the box is in reach");long coins=d.coins;Use();Check(d.stored==0&&way64==7&&d.coins>coins,"all go in at one press");Heap("poured");
   for(int q=0;q<8;q++){Step1(7);Shot("C0"+(q+1));}Heap("landed");int[] who={3,3,3,2,2,2,0,0,5,5,1,1};for(int q=0;q<24;q++){Look(who[q/2]);Step1(18);Shot("D"+q.ToString("00")+"-"+who[q/2]);}Heap("later");
   Step1(30*14,1f/30);Check(line64.Count==0,"the box is empty again");All("done");
   d.stored=60;d.empty64="301425301425332530142530142533014253014253325301425301425330";Look(4);Use();for(int q=0;q<6;q++){Step1(22);Shot("F"+q);}Heap("sixty");Look(0);Shot("F6");for(int q=0;q<30;q++){Step1(40);Heap("running "+q);}Look(4);Shot("F7");Look(1);Shot("F8");Step1(30*30,1f/30);Check(line64.Count==0&&way64==0,"all sixty are up: "+line64.Count+" "+way64);
   // it goes on while the player is at the desk
   d.stored=3;d.empty64="301";Look(0);Use();d.bag.Add(1);EnterDesk();for(int q=0;q<60*6;q++)Climb64(1f/60);Check(line64.Count==0,"they set out unseen too: "+line64.Count);Leave();d.bag.Clear();Step1(30*28,1f/30);
   // going along with one
   d.stored=5;d.empty64="36142";Look(0);Use();Step1(110);Look(4);Check(target==12,"it can be watched from the box: "+target);Look(1);Check(target==12,"it can be watched: "+target);Use();Check(watch66,"the eye goes along");int w=0;for(int q=0;q<34&&watch66;q++){for(int n=0;n<40&&watch66;n++){NumaStep(1f/60);Watch66Tick(1f/60);w++;}hideUI=false;if(watch66)Shot("W"+q.ToString("00"));}Check(!watch66&&menu==Page.Bingo,"and ends on the roof after "+(w/60f).ToString("0.0")+" s");Show(Page.None);
  }
  // -numaC: every floor from one place: as the player finds it, half cleared, and with its lights back
  if(Arg63("-numaC")){
   RoofVisit(false);int whole=d.done;
   for(int f=7;f>=0;f--){d.floor=f;d.bottom=f;d.visited=f;SyncDeck();BuildPile();UpdateGates();TownTick(.01f);
    for(int m=0;m<3;m++){d.done=whole;if(m==1)d.done=f==7?Skip63+60:(Goal(f+1)+Goal(f))/2;if(m==2)d.bottom=f-1;titleClock=toastTime=news=0;hint="";target=0;Era();eye=P(-7.49f,1.64f,-4.85f);yaw=30;pitch=0;WalkCamera();ReflectFloor();for(int i=0;i<3;i++)yield return null;yield return end;Shot("c"+(8-f)+"-"+m);
     if(m==2){eye=P(9.5f,1.64f,-5.4f);yaw=-38;pitch=-3;WalkCamera();ReflectFloor();yield return null;yield return end;Shot("d"+(8-f));}}}
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaD: one タイムサービス from the bell to the total
  if(Arg63("-numaD")){
   RoofVisit(false);titleClock=toastTime=news=0;d.up63[0]=6;d.up63[2]=5;d.opens63=20;d.done=Count-Piled;BuildPile();for(int i=0;i<2;i++)d.bag.Add(i);int had=Piled+d.bag.Count+d.done;d.rush67=RushNeed67-1;EnterDesk();int f=0,k=0,slow=0;float worst=0;
   for(;f<2400&&AtDesk;f++){
    if(prize<0&&leave63<0&&enter63>.06f){if(state==Step.Turn){Turn(.427f);Turn(4);}if(state==Step.Peel)Pull(.08f);else{dragging=true;Strain((state==Step.Open?0:age)+1f/60*2.2f*Speed);}}
    var sw=System.Diagnostics.Stopwatch.StartNew();NumaStep(1f/60);Desk63(1f/60,false);float ms=(float)sw.Elapsed.TotalMilliseconds;if(ms>12)slow++;worst=Max(worst,ms);Feedback(1f/60);
    if(rush67&&(rushAge67<4.2f?f%5==0:f%30==0)||rushOver67<2.6f&&f%12==0){Shot("r"+(k++).ToString("000"));}if(f%60==0)yield return null;}
   Debug.Log("RUSH "+rushCount67+" in "+rushRounds67+" rows, coins "+rushCoin67+", steps over 12 ms "+slow+", worst "+worst.ToString("0.0")+" ms, sum "+(Piled+d.bag.Count+d.done-had)+" sound "+SoundSave(d));
   toastTime=0;yield return null;yield return end;Shot("walk");Show(Page.Up);yield return end;Shot("up");
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaN: the things of those days from close by, the counter and the television in both ages
  if(Arg63("-numaN")){
   RoofVisit(false);int whole=d.done;hideUI=true;
   foreach(int f in Arg63("-ground")?new[]{1,0}:Arg63("-deep")?new[]{3,2}:Arg63("-low")?new[]{5,4}:new[]{7,6}){d.floor=f;d.visited=f;d.bottom=f-1;SyncDeck();BuildPile();UpdateGates();TownTick(.01f);
    for(int i=0;i<spots67.Length+3;i++)for(int m=0;m<(i==0||i>=spots67.Length?2:1);m++){d.bottom=f-1+m;titleClock=toastTime=news=0;hint="";target=0;
     if(i<spots67.Length){V s=spots67[i];bool back=s.z<-5;V at=P(s.x,1.0f,s.z);eye=at+P(back?.7f:-.7f,.62f,back?2.5f:-2.5f);Face(at);}else if(i==spots67.Length){eye=P(1.3f,1.64f,-2.6f);Face(P(.68f,1.5f,.4f));}else if(i==spots67.Length+1){eye=HutAt+P(.5f,1.64f,-3.4f);Face(HutAt+V.up*1.6f);}else{eye=P(13.3f,1.64f,15.2f);Face(P(16,1.3f,18.6f));}
     Era();WalkCamera();ReflectFloor();for(int q=0;q<2;q++)yield return null;yield return end;Shot("n"+(f+1)+"-"+i+"-"+m);}}
   hideUI=false;Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaG: the things of the 6th and 5th floors, the robot, the shelf, the pages
  if(Arg63("-numaG")){
   RoofVisit(false);titleClock=toastTime=news=0;for(int i=0;i<ItemKinds63;i++)d.item63[i]=1+i%4;RefreshShelf63();
   eye=wheel+P(-.2f,.29f,-3.3f);Face(wheel+V.down*.1f);yield return null;yield return end;Shot("g-shelf");Show(Page.Up);yield return end;Shot("g-up");Show(Page.Book);selected63=13;Gallery();yield return end;Shot("g-book");Show(Page.None);
   for(int i=Arg63("-ground")?36:Arg63("-deep")?24:12;i<ItemKinds63;i++){d.bag.Clear();d.bag.Add(i%6);d.opens63=9;EnterDesk();for(int k=0;k<12;k++){NumaStep(1f/30);Desk63(1f/30,false);}foreach(var q in cups)if(q!=null&&q.pivot)q.pivot.gameObject.SetActive(false);for(var q=catRoll;q;q=q.parent)q.gameObject.SetActive(true);var t=item63[i];t.gameObject.SetActive(true);for(var q=t.parent;q;q=q.parent)q.gameObject.SetActive(true);t.position=cam.ViewportToWorldPoint(P(.5f,.5f,2.0f));t.rotation=cam.transform.rotation*t.localRotation;yield return null;yield return end;Shot("g-item"+i);t.gameObject.SetActive(false);Leave();d.bag.Clear();}
   d.floor=d.bottom=5;d.visited=5;trial=false;StageTower(Goal(6)+200,5);trial=true;d.bottom=5;d.up63[7]=3;d.item63[12]=1;SyncDeck();BuildPile();UpdateGates();TownTick(.01f);Era();eye=P(5.6f,1.5f,-.4f);Face(P(3.0f,.75f,1.9f));for(int i=0;i<60*26;i++){NumaStep(1f/60);if(i%30==0)yield return null;if(i==90||i==200||i==330||i==430||i==560||i==760||i==1000||i==1500){titleClock=toastTime=news=0;Shot("g-robot"+i);}}
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaT: a tray that is shut tight
  if(Arg63("-numaT")){
   RoofVisit(false);d.floor=3;d.bottom=3;d.visited=3;SyncDeck();BuildPile();UpdateGates();TownTick(.01f);d.up63[4]=3;d.up63[0]=30;int seen=0,shots=0;
   for(int n=1;n<60;n++){d.opens63=n;d.rush67=0;d.bag.Clear();for(int i=0;i<4;i++)d.bag.Add(i);bool due=ToughAt68(n);if(!due&&n>6)continue;long c0=d.earned63;EnterDesk();int held=0,frames=0;
    while(AtDesk&&frames++<3000){if(prize<0&&leave63<0){int was=tough68;if(state==Step.Turn){Turn(.427f);Turn(4);}if(state==Step.Peel)Pull(.08f);else if(state==Step.Open||state==Step.Reveal){dragging=true;Strain((state==Step.Open?0:age)+2.2f/60);}if(toughOn68&&tough68<was&&was<=2&&was>0)held++;}
     NumaStep(1f/60);Desk63(1f/60,false);Feedback(1f/60);if(due&&shots<60&&(toughAge68<1.2f||toughOpen68)&&frames%5==0){yield return end;Shot("t"+(shots++).ToString("00"));}}
    Check(!AtDesk&&d.bag.Count==0&&d.pending==0,"tray "+n+" opens");Check(held==(due?ToughPulls68:0),"tray "+n+" holds "+held+" times"+(due?" (tight)":""));if(due){seen++;Debug.Log("tight tray +"+(d.earned63-c0));}Leave();}
   Check(seen==4||seen==5||seen==3,"tight trays: "+seen);Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaL: saves of the earlier trials go on (the folder is in CAPSAVES)
  if(Arg63("-numaL")){
   foreach(string path in Directory.GetFiles(System.Environment.GetEnvironmentVariable("CAPSAVES"),"*.json")){
    string name=Path.GetFileNameWithoutExtension(path),own=Path.Combine(dir,name+".json");File.Copy(path,own,true);noticeTime63=0;d=Fresh();Load63(own);
    Check(noticeTime63<=0&&SoundSave(d)&&Valid63(d),name+" is read: floor "+(d.floor+1)+" bottom "+(d.bottom+1)+" done "+d.done+" things "+Items63);
    d.rooftop=false;RoofVisit(false);SyncDeck();BuildPile();RefreshShelf63();UpdateGates();Era();HelperReset68();titleClock=toastTime=news=0;for(int i=0;i<20;i++)NumaStep(1f/30);
    if(d.bottom==d.floor-1&&d.bottom>=Last63&&d.floor<7){int up=d.floor;Check(!Lit63&&CanDown,name+": the way down is open");eye=P(Lift,1.64f,2);StartRide(-1);for(int i=0;i<160&&riding;i++)Ride(1f/30);Check(d.floor==up-1&&!riding&&Needed>0,name+": one floor down, "+Needed+" to go");}
    if(d.floor==6&&d.bottom==6&&d.rule67==0){while(Needed>0){d.bag.Clear();for(int g=0;g<60&&Needed>0;g++)RushFill67();d.done+=d.bag.Count;d.bag.Clear();}Check(Gate63(),name+": an old 7th floor is finished");for(int i=0;i<170;i++)SlideDoor(1f/30);Check(d.done==Goal(6)&&SoundSave(d),name+": what was left above is gone, done "+d.done);}
    BuildPile();eye=P(-4.4f,1.64f,2.2f);Face(P(2,1,11));WalkCamera();toastTime=titleClock=news=0;yield return null;yield return end;Shot("L-"+name);Check(Store(own),name+" is stored again");
   }
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaK: the letter of each floor, and the album
  if(Arg63("-numaK")){
   RoofVisit(false);d.memories=255;for(int f=7;f>=Last63;f--){d.floor=f;d.visited=f;d.bottom=Last63-1;SyncDeck();BuildPile();UpdateGates();TownTick(.01f);eye=NoteAt68+P(2.2f,1.64f,-1.0f);Face(NoteAt68+V.up*1.25f);for(int i=0;i<4;i++)NumaStep(1f/30);titleClock=toastTime=news=0;WalkCamera();ReflectFloor();yield return null;yield return end;Shot("k"+(f+1)+"-stand");
    int id=NearbyLetter();Check(target==0,"nothing else is in the way of the key");Check(id>=0&&messages[id].Length==8,"a letter on the "+(f+1)+"th floor: "+id);TurnLetter(id);yield return end;Shot("k"+(f+1)+"-letter");NextLetter();Check(letter<0,"it is put away");eye=P(-5.4f,1.64f,-2.6f);Face(P(Lift,1.3f,2));for(int i=0;i<4;i++)NumaStep(1f/30);titleClock=toastTime=news=0;WalkCamera();ReflectFloor();yield return null;yield return end;Shot("k"+(f+1)+"-way");Check(!Blocked(P(Lift,1.64f,-1.5f))&&!Blocked(P(-11.3f,1.64f,-1.5f)),"the way to the stairs stays open");}
   Show(Page.Diary);yield return end;Shot("k-album");Show(Page.None);Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaW: a slow player is not left waiting (24 balls a minute on the 7th floor)
  if(Arg63("-numaW")){
   string gaps="";float most=0;foreach(bool help in new[]{false,true}){gaps="";most=0;float all=0;int n=0;
    for(int run=0;run<16;run++){d=Fresh();d.boardSeed=71+run*6151;d.floor=d.bottom=6;if(Bingo69){d.card69=run%2==0?NewCard69():0;debt69=0;}d.jackpots63=2;d.returns63=9;wake63=9;rolls63.Clear();flying63=0;reach63=-1;star63=null;jackpot63=-1;swampOnWay=0;tiltSaid68=-1;int balls=0;
     for(int g=0;g<26000&&d.jackpots63==2;g++){d.queue63=30;d.stored=0;int pot=d.pot63;Numa63(.05f);if(d.pot63>pot){balls+=d.pot63-pot;d.play63=help?balls*2.5f:0;}}
     float t=balls*2.5f/60;gaps+=" "+t.ToString("0.0");most=Max(most,t);all+=t;n++;if(run%4==3)yield return null;}
    Debug.Log("SLOW "+(help?"with":"without")+" the help: mean "+(all/n).ToString("0.0")+" longest "+most.ToString("0.0")+" |"+gaps);}
   Check(most<14.5f,"the longest wait of a slow player is "+most.ToString("0.0")+" minutes");Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaX: how fast it draws, floor by floor, closed and healed, with everything there is to see
  if(Arg63("-numaX")){
   Application.targetFrameRate=-1;QualitySettings.vSyncCount=0;float low=9999;
   for(int f=7;f>=Last63;f--)for(int healed=0;healed<2;healed++){
    d.floor=f;d.visited=f;d.bottom=f-healed;d.up63[7]=3;d.item63[12]=1;d.helperMet68=1;d.returns63=9;wake63=9;d.up63[0]=8;d.queue63=60;RoofVisit(false);SyncDeck();BuildPile();UpdateGates();TownTick(.01f);Era();titleClock=toastTime=news=0;
    foreach(int k in new[]{0,1}){Stand(k==0?P(-7.49f,1.64f,-4.85f):P(13.6f,1.64f,3),k==0?P(2,1.2f,11):P(22,1.2f,14));for(int i=0;i<25;i++){NumaStep(1f/60);yield return null;}
     float t=Time.realtimeSinceStartup,was=t,worst=0;int n=0;while(Time.realtimeSinceStartup-t<2f){NumaStep(1f/60);yield return null;float now=Time.realtimeSinceStartup;worst=Max(worst,now-was);was=now;n++;}
     float fps=n/2f;low=Min(low,fps);Debug.Log("SPEED "+(f+1)+"F "+(healed==1?"healed":"closed")+" view "+k+": "+fps.ToString("0")+" fps, slowest frame "+(worst*1000).ToString("0.0")+" ms, "+Screen.width+"x"+Screen.height);}}
   Check(low>60,"every floor draws faster than 60 a second: "+low.ToString("0"));Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaV: the roof camera stays in front of the machine whatever happens, also when one ball after another reaches the third bowl
  if(Arg63("-numaV")){
   d.returns63=9;wake63=9;d.jackpots63=2;d.floor=d.bottom=6;Show(Page.Bingo);float close=99;int seen=0;var used=new System.Collections.Generic.HashSet<int>();string where="";
   for(int run=0;run<4;run++){d.boardSeed=33+run*977;d.pot63=run*200;rolls63.Clear();flying63=0;reach63=-1;star63=null;jackpot63=-1;swampOnWay=0;
    for(int g=0;g<9000;g++){d.queue63=40;d.stored=0;d.fuku68=run>1?Fuku68:d.fuku68;Numa63(1f/30);Director63(1f/30);used.Add(shot63);seen++;
     for(int k=Bingo69?2:0;k<3;k++){V n=Quaternion.Euler(-BowlLean,0,0)*V.up,off=shotAt63-bowlAt[k];float height=V.Dot(off,n);float flat=(off-n*height).magnitude;if(flat<bowlR[k]+.35f&&height<close){close=height;where="shot "+shot63+" bowl "+k+" age "+cutAge63.ToString("0.0");}}}
    yield return null;}
   Debug.Log("ROOF CAMERA "+seen+" moments, shots "+string.Join(",",used)+", nearest over a plate "+close.ToString("0.00")+" ("+where+")");Check(close>.9f,"the roof camera never goes into or behind a plate");Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaZ: the real screen (not the film's) in the size the window was given
  if(Arg63("-numaZ")){
   realGui68=true;
   IEnumerator Real(string n){for(int i=0;i<4;i++)yield return null;yield return end;var t=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(dir,n+".jpg"),t.EncodeToJPG(88));Destroy(t);}
   StageTower(Goal(6)+300,5);trial=true;d.floor=d.bottom=d.visited=5;d.item63[12]=1;d.helperMet68=1;for(int i=0;i<Ups63;i++)d.up63[i]=2;for(int i=0;i<ItemKinds63;i++)d.item63[i]=i%4;d.coins=1234567;d.returns63=9;wake63=9;d.opens63=30;d.rushes67=2;d.memories=224;d.motion63=1;SyncDeck();RoofVisit(false);BuildPile();RefreshShelf63();UpdateGates();Era();roomCam.enabled=true;
   for(int big=0;big<2;big++){d.bigText63=big==1;string z=big==1?"b":"a";titleClock=toastTime=news=0;for(int i=0;i<12;i++)d.bag.Add(i%6);BuildPile();
    Stand(P(-3f,1.64f,2.5f),P(-3,1.6f,8));LookFor();for(int i=0;i<10;i++)NumaStep(1f/30);yield return Real(z+"1-walk");
    Show(Page.Up);yield return Real(z+"2-up");Show(Page.Options);yield return Real(z+"3-options");Show(Page.Book);yield return Real(z+"4-book");Show(Page.Diary);yield return Real(z+"5-diary");Show(Page.None);
    EnterDesk();for(int i=0;i<40;i++){NumaStep(1f/30);Desk63(1f/30,false);}yield return Real(z+"6-desk");Leave();d.bag.Clear();
    d.queue63=12;Show(Page.Bingo);for(int i=0;i<150;i++)NumaStep(1f/30);yield return Real(z+"7-roof");Show(Page.None);
    letter=9;yield return Real(z+"8-letter");letter=-1;Show(Page.Gate);yield return Real(z+"9-gate");Show(Page.None);
    long cc=d.coins;d.coins=1540000000;d.up63[0]=57;d.up63[1]=20;d.up63[2]=50;d.up63[5]=31;d.up63[8]=9;Show(Page.Up);yield return Real(z+"a-rich");Show(Page.None);d.coins=cc;d.up63[0]=d.up63[1]=d.up63[2]=d.up63[5]=d.up63[8]=2;
    letter=FinalTicket;yield return Real(z+"b-ticket");letter=-1;menu=Page.Clear;openingDay=0;yield return Real(z+"c-clear");menu=Page.None;
    foreach(int gift in new[]{24,41}){d.floor=d.bottom=d.visited=gift==24?3:1;SyncDeck();d.item63[gift]=0;d.bag.Clear();for(int i=0;i<4;i++)d.bag.Add(i);d.opens63=31;EnterDesk();OpenReward();memory63=gift;d.item63[gift]=1;prize=1;new63=true;selected63=gift;for(int i=0;i<100;i++){NumaStep(1f/60);Desk63(1f/60,false);}yield return Real(z+"d-item"+gift);Leave();d.pending=0;}d.floor=d.bottom=d.visited=5;SyncDeck();
    Show(Page.Book);selected63=3;Gallery();yield return Real(z+"e-canhome");SendAll68();yield return Real(z+"f-sent");Show(Page.None);d.opens63+=40;mailRest68=9;Mail68Tick(1f/30);for(int i=0;i<24;i++)Mail68Tick(1f/30);Stand(wheel+P(1.6f,.4f,3.1f),wheel+P(0,.1f,0));yield return Real(z+"g-mail");
    mail68=-1;for(int i=0;i<ItemKinds63;i++){if(i%6>0&&i%7!=3)d.home68[i]=2;d.item63[i]=2;}RefreshShelf63();Stand(wheel+P(0,.32f,2.55f),wheel);yield return Real(z+"h-board");Stand(wheel+P(0,.32f,-2.65f),wheel);yield return Real(z+"i-shelf");Show(Page.Book);selected63=26;Gallery();yield return Real(z+"j-answered");Show(Page.None);for(int i=0;i<ItemKinds63;i++){d.item63[i]=i%4;d.home68[i]=0;}RefreshShelf63();
    d.finish=d.ended63=true;Show(Page.Gate);yield return Real(z+"k-again");Show(Page.None);d.finish=d.ended63=false;
    d.orderTone68=1;d.orderNeed68=12;d.orderHave68=5;orderText68=orderLine68[5][0].Replace("{c}",colorNames[1]);orderSay68=1.5f;orderDone68=99;mail68=4;mailAge68=2;mailPay68=123456;d.lost68=1<<15;giantFloor68=5;giantIn68=true;giantAge68=3.5f;giantPull68=3;giantHit68=1;giantGain68=.4f;giantLast68=54321;giantSay68=99;giant68.localPosition=GiantAt+V.up*GiantR;giant68.gameObject.SetActive(true);
    Stand(GiantAt+P(-1.9f,1.64f,-1.7f),GiantAt+V.up*.95f);LookFor();yield return Real(z+"l-tickets");giantIn68=false;giantPull68=0;giantGain68=9;mail68=-1;orderSay68=99;d.orderNeed68=d.orderHave68=0;d.lost68=0;giant68.gameObject.SetActive(false);giantAge68=-1;}
   Debug.Log("NUMA COMPLETE "+Screen.width+"x"+Screen.height);Application.Quit(0);yield break;
  }
  // -numaDesk: the counter tray on every floor
  if(Arg63("-numaDesk")){
   for(int n=0;n<=8;n++){int f=Max(0,7-n);trial=false;StageTower(Goal(Min(7,f+1))+(n==0?0:200),f);trial=true;d.floor=d.visited=f;d.bottom=7-n;d.up63[4]=n==8?8:n==6?6:3;d.item63[6]=1;if(n==8)d.up63[1]=25;SyncDeck();BuildPile();UpdateGates();Era();for(int i=0;i<(n==8?70:14);i++)d.bag.Add(i%6);d.opens63=31+n;
    EnterDesk();for(int i=0;i<60;i++){NumaStep(1f/60);Desk63(1f/60,false);}yield return end;Capture();File.WriteAllBytes(Path.Combine(dir,"t"+n+"a.jpg"),capture.EncodeToJPG(90));
    OpenReward();for(int i=0;i<48;i++){NumaStep(1f/60);Desk63(1f/60,false);}yield return end;Capture();File.WriteAllBytes(Path.Combine(dir,"t"+n+"b.jpg"),capture.EncodeToJPG(90));Leave();}
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaMap: where one can walk on each floor
  if(Arg63("-numaMap")){
   for(int f=7;f>=0;f--){trial=false;StageTower(Goal(Min(7,f+1)),f);trial=true;d.floor=d.visited=d.bottom=f;d.rooftop=false;RoofVisit(false);SyncDeck();BuildPile();UpdateGates();Era();
    const float s=.5f;int nx=88,nz=88;float x0=-22,z0=-14;var seen=new bool[nx,nz];var q=new System.Collections.Generic.Queue<(int,int)>();int sx=RoundToInt((-3-x0)/s),sz=RoundToInt((-4-z0)/s);q.Enqueue((sx,sz));seen[sx,sz]=true;
    while(q.Count>0){var (a,b)=q.Dequeue();foreach(var (i,j) in new[]{(1,0),(-1,0),(0,1),(0,-1)}){int u=a+i,v=b+j;if(u<0||v<0||u>=nx||v>=nz||seen[u,v])continue;if(Blocked(P(x0+u*s,1.64f,z0+v*s)))continue;seen[u,v]=true;q.Enqueue((u,v));}}
    var sb=new System.Text.StringBuilder("MAP "+(f+1)+"\n");for(int b=nz-1;b>=0;b--){sb.Append((z0+b*s).ToString("+00.0;-00.0")+" ");for(int a=0;a<nx;a++)sb.Append(seen[a,b]?'.':'#');sb.Append('\n');}File.WriteAllText(Path.Combine(dir,"map"+(f+1)+".txt"),sb.ToString());
    for(int pass=0;pass<2;pass++){if(pass==1){d.bottom=f-1;opening=0;UpdateGates();Era();}for(int i=0;i<LostEach68;i++){V at=lostAt68[f*LostEach68+i];V from=V.zero;float bd=99;for(int a=0;a<nx;a++)for(int b=0;b<nz;b++)if(seen[a,b]){V c=P(x0+a*s,1.64f,z0+b*s);float q0=new Vector2(c.x-at.x,c.z-at.z).magnitude;if(q0>1.55f&&q0<2.4f){float m=(c-P(0,1.64f,-2)).magnitude;if(m<bd){bd=m;from=c;}}}
      Check(bd<99,"a place to stand by "+(f+1)+"/"+i);if(bd>=99)continue;Stand(from,at+V.up*.3f);lostAge68=99;for(int k=0;k<12;k++){NumaStep(1f/30);Lost68Tick(1f/30);}LookFor();Check(target==13+i,"it can be taken "+(f+1)+"/"+i+" from "+from+" target "+target+hint);if(pass==0||i==0){V back=(from-at);back.y=0;eye=from+back.normalized*(Blocked(from+back.normalized*1.6f)?0:1.6f);Face(at+V.up*.5f);WalkCamera();titleClock=toastTime=news=0;yield return end;Shot("l"+(f+1)+"-"+i+"-"+pass);if(pass==1&&f<7){Stand(from,at+V.up*.3f);LookFor();Shot("n"+(f+1)+"-a");int keep=d.lost68;Check(PickLost68(i)&&Valid63(d),"taken");for(int k=0;k<40;k++){NumaStep(1f/30);Lost68Tick(1f/30);}titleClock=toastTime=news=0;Shot("n"+(f+1)+"-b");d.lost68=keep;for(int k=0;k<120;k++)Lost68Tick(1f/30);}}}}
    }
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaOrder: the loudspeakers ask for a colour
  if(Arg63("-numaOrder")){
   orders68On=true;
   for(int f=7;f>=0;f--){int first=f==7?Skip63:Goal(f+1);trial=false;StageTower(first+(Goal(f)-first)*3/10,f);trial=true;d.floor=d.visited=d.bottom=f;d.rooftop=false;RoofVisit(false);d.up63[1]=(7-f)*3;d.up63[3]=Min(7,7-f);SyncDeck();BuildPile();UpdateGates();Era();titleClock=toastTime=news=0;rushOver67=99;orderDone68=99;Stand(P(-4.2f,1.64f,1.6f),P(-1.2f,1.1f,8));
    for(int i=0;i<30&&!Order68;i++)Order68Tick(.1f);Check(Order68&&Valid63(d),"asked on "+(f+1)+": "+orderText68+" "+d.orderNeed68+" of "+BagMax);orderSay68=1;yield return end;Shot("o"+(f+1)+"-ask");
    long had=d.coins;int clicks=0,other=0,want=d.orderNeed68,piled=Piled;orderSay68=9;
    while(Order68&&clicks++<60){int id=-1;for(int i=0;i<exposed.Count;i++)if(exposed[i].tone==d.orderTone68){id=i;break;}if(id<0){id=0;other++;}if(d.bag.Count>=BagMax){d.done+=d.bag.Count;d.bag.Clear();}Pick(id);BuildPile();if(clicks==1){yield return end;Shot("o"+(f+1)+"-some");}}
    Check(!Order68&&d.orders68==1&&d.coins>had&&d.coins-had==orderPay68&&Valid63(d)&&SoundSave(d),"filled on "+(f+1)+" in "+clicks+" picks, "+(piled-Piled)+" taken for "+want);orderDone68=1;toastTime=0;yield return end;Shot("o"+(f+1)+"-thanks");
    Order68Tick(.1f);Check(!Order68,"not at once again");d.orderNeed68=5;d.orderHave68=1;d.bottom=f-1;Order68Tick(.1f);Check(Order68&&d.orderHave68==1,"a lit floor leaves it alone");OrderEnd68();Check(!Order68&&Valid63(d),"the light ends it");}
   // six pulls, away and back: the rest is still there, and nothing is paid twice
   {trial=false;StageTower(Goal(6)+900,5);trial=true;d.floor=d.visited=d.bottom=5;RoofVisit(false);SyncDeck();BuildPile();UpdateGates();Era();titleClock=toastTime=news=0;orderDone68=99;Stand(GiantAt+P(-3.6f,1.64f,-1.9f),GiantAt);giantFloor68=-1;d.big68=192;d.pulls68=0;long start=d.coins;int worth=GiantWorth68;
    for(int go=0;go<4;go++){titleClock=0;for(int i=0;i<200;i++)Giant68Tick(1f/60);Check(giantIn68,"it rolled out again "+go);for(int i=0;i<2;i++){for(int k=0;k<20;k++)Giant68Tick(1f/60);PullGiant68();}Check(Valid63(d)&&SoundSave(d)&&d.coins-start<=worth+2,"paid so far "+(d.coins-start)+" of "+worth);if(go<3){d.floor=6;Giant68Tick(1f/60);Check(!giantIn68,"left behind");d.floor=5;}}
    Check(GiantGot68(5)&&Abs(d.coins-start-worth)<=2,"the whole once: "+(d.coins-start)+" of "+worth);StartRecall68(5);Giant68Tick(1f/60);Check(!giantStand68.gameObject.activeSelf&&!giantShow68[5].gameObject.activeSelf,"not in the picture of the memory");StopRecall68();Giant68Tick(1f/60);Check(giantStand68.gameObject.activeSelf,"back after it");}
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaMs: what a frame costs on every floor, closed and open, at the giant's burst and in a full time service (a window of any size)
  if(Arg63("-numaMs")){
   Application.targetFrameRate=-1;QualitySettings.vSyncCount=0;realGui68=true;roomCam.enabled=true;string line="";
   IEnumerator Time68(string n,int frames,System.Action<int> each){float sum=0,worst=0;int c=0;for(int i=0;i<frames;i++){each(i);yield return null;float ms=Time.unscaledDeltaTime*1000;if(i>4){sum+=ms;worst=Max(worst,ms);c++;}}line=n+"  "+(sum/c).ToString("0.0")+" ms, worst "+worst.ToString("0.0");Debug.Log("MS "+line);}
   for(int f=7;f>=0;f-=f==7?1:3){trial=true;int first=f==7?Skip63:Goal(f+1);
    foreach(bool lit in new[]{false,true}){trial=true;int taken=lit?Goal(f):first+(Goal(f)-first)*52/100;trial=false;StageTower(taken,f);trial=true;d.floor=d.visited=f;d.bottom=lit?f-1:f;d.rooftop=false;d.up63[0]=(7-f)*7;d.up63[1]=25;d.up63[4]=8;d.up63[6]=14;for(int i=0;i<ItemKinds63;i++)d.item63[i]=7-i/6>f?2:0;d.big68=255&~((1<<f)-1)&~(lit?0:1<<f);d.helperMet68=1;d.opens63=300;d.returns63=9;wake63=9;d.rushes67=9;RoofVisit(false);SyncDeck();BuildPile();RefreshShelf63();UpdateGates();Era();titleClock=toastTime=news=0;orderDone68=lostAge68=rushOver67=99;string at=(f+1)+(lit?"F open  ":"F closed");
     Stand(P(8,1.64f,-7),P(-3,1.4f,8));yield return Time68(at+" wide",90,i=>NumaStep(1f/60));
     if(lit)continue;
     d.queue63=20;Stand(GiantAt+P(-2.6f,1.64f,-1.9f),GiantAt+V.up*1.2f);giantFloor68=-1;for(int i=0;i<900&&!(giantIn68&&giantAge68>3);i++)NumaStep(1f/60);Check(giantIn68,"giant "+at+" due "+GiantDue68(d.floor)+" "+Progress68(f)+" desk "+AtDesk+" menu "+menu+" open "+opening+" ride "+riding+" recall "+recall68+" letter "+letter+" watch "+watch66+" rush "+rushOver67+" title "+titleClock+" lost "+lostAge68+" jack "+jackpot63+" order "+Order68+orderSay68+" "+orderDone68);for(int k=0;k<6;k++){giantHit68=9;PullGiant68();}yield return Time68(at+" giant",200,i=>{if(i==3){giantHit68=9;PullGiant68();}NumaStep(1f/60);});
     d.rush67=RushNeed67;for(int i=0;i<30;i++)d.bag.Add(i%6);Stand(P(-1.2f,1.64f,-2.2f),desk);EnterDesk();yield return Time68(at+" time service",420,i=>{NumaStep(1f/60);if(rush67)RushHand67(1f/60,true,.05f);Desk63(1f/60,true);if(rush67&&prize>=0)RushLids67(1f/60,true);if(pileDirty)BuildPile();});Leave();d.bag.Clear();}}
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaLap: the summer once more
  if(Arg63("-numaLap")){
   trial=false;StageTower(Count,0);trial=true;d.done=Count;d.pending=d.stored=d.sent=0;d.floor=0;d.bottom=-1;d.finish=d.ended63=true;d.memories=255;d.lost68=(1<<24)-1;d.big68=255;d.coins=1900000000;d.play63=5000;d.opens63=4000;d.helperMet68=1;for(int i=0;i<ItemKinds63;i++){d.item63[i]=1+i%4;d.home68[i]=i%6>0&&i%3==0?2:0;}for(int i=0;i<Ups63;i++)d.up63[i]=Min(20,upMax63[i]);RoofVisit(false);SyncDeck();BuildPile();UpdateGates();Era();titleClock=toastTime=news=0;Show(Page.Gate);yield return end;yield return end;Shot("lap-result");
   int things=Items63,back=Replied68;Check(Valid63(d)&&SoundSave(d),"before the second summer: "+Valid63(d)+SoundSave(d)+" pending "+d.pending+" stored "+d.stored);Debug.Log("LINES "+LineAll68);NextLap68();Check(d.lap68==1&&d.rooftop&&d.floor==7&&d.bottom==7&&d.coins==0&&d.done==Skip63&&!d.finish&&!d.ended63&&Items63==things&&Replied68==back&&d.memories==255&&d.big68==0&&d.lost68==0&&LapThings68==0&&Valid63(d)&&SoundSave(d),"the second summer");
   d=JsonUtility.FromJson<Ledger>(JsonUtility.ToJson(d));Carry68(d);Check(Valid63(d)&&SoundSave(d)&&d.lap68==1&&Items63==things&&d.lapItems68==things,"read back");yield return end;Shot("lap-roof");RoofVisit(false);yield return null;yield return end;Shot("lap-8f");
   int core=d.item63[0],got=0;for(int n=1;n<=280;n++)if(Find63(Skip63+n,false)==0)got++;Check(got==1&&d.item63[0]==core+1&&LapThings68>5,"the story comes once a summer");Show(Page.Book);yield return null;yield return end;Shot("lap-shelf");Show(Page.None);
   Check(Hers68,"her side in the second summer");for(int f=7;f>=0;f--){d.floor=d.visited=f;d.bottom=f-1;SyncDeck();BuildPile();UpdateGates();Era();titleClock=toastTime=news=0;StartRecall68(f);int seen=0;for(int i=0;i<700&&recall68>=0;i++){Recall68Tick(1f/60);if(i==105||i==270||i==480){yield return null;yield return end;Shot("her"+(f+1)+"-"+seen++);}}StopRecall68();}d.floor=d.visited=d.bottom=7;SyncDeck();BuildPile();UpdateGates();Era();
   for(int i=0;i<ItemKinds63;i++)d.item63[i]=5;d.item63[2]=4;FullShelf68Tick();Check(!fullShelf68.gameObject.activeSelf,"one line is missing");d.item63[2]=5;FullShelf68Tick();Check(fullShelf68.gameObject.activeSelf&&LineRead68==LineAll68,"every line read");RefreshShelf63();Stand(wheel+P(0,.45f,-2.9f),wheel+P(0,.35f,0));titleClock=news=0;yield return null;yield return end;Shot("lap-full");
   d.lap68=60;d.item63[3]=900;d.up63[0]=300;d.floor=0;d.bottom=0;long c0=d.coins;for(int i=0;i<40;i++)Earn68(1900000000,false);Check(d.coins==c0+40L*1900000000&&Valid63(d)&&Thanks68>0&&Star63>0&&Price63(0)>9000000000000L,"no purse runs over: "+Coin68(d.coins)+", next "+Coin68(Price63(0)));
   trial=false;StageTower(Count,0);trial=true;d.done=Count;d.pending=d.stored=d.sent=0;d.floor=0;d.bottom=-1;d.finish=true;d.ended63=false;d.lap68=1;RoofVisit(true);titleClock=toastTime=news=0;TurnLetter(1);NextLetter();Check(letter==2&&messages[LastPage68].Length==8,"the first of September");yield return null;yield return end;Shot("lap-2");NextLetter();Check(letter==LastPage68&&!d.ended63,"and the last page of the journal");yield return null;yield return end;Shot("lap-page");NextLetter();Check(letter<0&&d.ended63&&menu==Page.Gate,"then the summer is over");Show(Page.None);d.lap68=0;TurnLetter(2);NextLetter();Check(letter<0,"not in the first summer");
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaQ: the giant capsule of every floor
  if(Arg63("-numaGi")){
   for(int f=7;f>=0;f--){trial=true;int first=f==7?Skip63:Goal(f+1),cut=first+(Goal(f)-first)*6/10;trial=false;StageTower(cut,f);trial=true;d.floor=d.visited=d.bottom=f;d.rooftop=false;RoofVisit(false);SyncDeck();
    BuildPile();UpdateGates();Era();titleClock=toastTime=news=0;Stand(GiantAt+P(-3.6f,1.64f,-1.9f),GiantAt+P(0,1.1f,1.2f));Check(GiantDue68(f),"due on "+(f+1)+" at "+Progress68(f));int at=0;long had=d.coins;
    for(int k=0;k<60*9;k++){NumaStep(1f/60);Giant68Tick(1f/60);if(f==7&&(k==30||k==60||k==100)){yield return end;titleClock=toastTime=news=0;Shot("g8-in"+k);}if(giantAge68>3.2f&&giantBurst68<0&&k%14==0){PullGiant68();if(giantPull68==4){yield return end;Shot("g"+(f+1)+"-pull");}at=k;}if(giantBurst68>=0&&k>at){int m=RoundToInt(giantBurst68*60);if(m==20||m==66||m==130){titleClock=toastTime=news=0;yield return end;Shot("g"+(f+1)+"-b"+m);}}}
    Check(GiantGot68(f)&&d.coins>had&&Valid63(d)&&giantBurst68<0,"opened on "+(f+1));Check(Blocked(GiantAt+V.up*1.64f),"the stand is solid");yield return end;titleClock=toastTime=news=0;Shot("g"+(f+1)+"-stand");}
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaCard: the machine with one plate and the card
  if(Arg63("-numaBack")){StartCoroutine(Back70Proof());yield break;}
  if(Arg63("-numaCard")){StartCoroutine(Card69Proof());yield break;}
  // -numaS: how often the great machine pays on each floor, in balls and in minutes at that floor's pace
  if(Arg63("-numaS")){
   float[] pace={0,0,0,0,160,150,115,38};
   for(int f=7;f>=Last63;f--){int first=0,chain=0,reaches=0,backs=0,hot=0,hotWin=0,balls=0,hits=0;string gaps="";int since=0;
    for(int run=0;run<4;run++){d=Fresh();d.boardSeed=501+run*7919+f;d.floor=d.bottom=f;d.jackpots63=f==7&&run==0?0:2;rolls63.Clear();flying63=0;reach63=-1;star63=null;jackpot63=-1;swampOnWay=0;d.returns63=9;wake63=9;since=0;Roll63 seen=null;
     for(int g=0;g<26000;g++){d.queue63=30;d.stored=0;int j=d.jackpots63,q=flying63;if(jackpot63>1)jackpot63=9.4f;int pot=d.pot63,r=d.reaches63,ch=d.chain68;bool fever=Fever68;Numa63(.05f);if(d.pot63>pot){balls+=d.pot63-pot;since+=d.pot63-pot;}
      if(star63!=null&&star63!=seen&&star63.bowl==2){seen=star63;reaches++;if(star63.heat==2){hot++;if(star63.win)hotWin++;}if(star63.back)backs++;}
      if(d.jackpots63>j){hits++;if(d.chain68>1)chain++;else{first++;gaps+=" "+(since*1.28f/pace[f]).ToString("0.0");}since=0;}}yield return null;}
    Debug.Log("PAYS "+(f+1)+"F first "+first+" chained "+chain+" reaches "+reaches+" hot "+hot+" of them right "+hotWin+" back "+backs+" | minutes between first ones"+gaps);}
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaH: the four new thrills, seen on the big picture
  if(Arg63("-numaH")){
   RoofVisit(false);titleClock=toastTime=news=0;d.jackpots63=2;d.returns63=9;wake63=9;d.pot63=60;d.potCoin63=52000;Stand(HutAt+P(-.6f,1.64f,-3.7f),HutAt+P(.1f,1.75f,0));Show(Page.Bingo);
   for(int kind=0;kind<3;kind++){rolls63.Clear();flying63=0;d.queue63=20;for(int i=0;i<60;i++)NumaStep(1f/30);Roll63 b=null;foreach(var q in rolls63)if(q.on&&q.phase<=1)b=q;if(b==null)continue;foreach(var q in rolls63)if(q!=b){q.on=false;q.t.gameObject.SetActive(false);}rolls63.RemoveAll(q=>!q.on);flying63=1;d.queue63=1;
    b.slot=1;b.phase=2;b.bowl=2;b.u=.98f;b.a=bowlAt[2]+P(0,3,0);b.b=BowlPoint(2,bowlR[2]*.90f,PI*.75f,BallR);for(int i=0;i<200&&b.phase!=3;i++)NumaStep(1f/60);int n=bowlHoles[2];b.win=kind>0;b.heat=kind;b.back=kind==2;b.hole=kind==1?0:1;b.lip=0;callAge63=0;callHeat68=kind;call63=Third68(kind,4200);
    int k=0;for(int i=0;i<60*14&&(b.on||jackpot63>=0&&jackpot63<2.2f);i++){NumaStep(1f/60);if(i%55==20){yield return null;yield return end;Shot("h"+kind+"-"+(k++).ToString("00"));}}
    jackpot63=-1;d.fuku68=kind==0?0:2;d.chain68=kind;foreach(var q in spill63)q.t.gameObject.SetActive(false);}
   d.queue63=30;for(int i=0;i<200;i++)NumaStep(1f/30);yield return end;Shot("h9-fever");d.fuku68=0;d.pot63=(int)(Full68*.7f);Tip68(.69f);for(int i=0;i<12;i++)NumaStep(1f/60);yield return end;Shot("h9-tip");
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaR: the memories that come up with the lights
  if(Arg63("-numaR")){
   RoofVisit(false);foreach(int f in Arg63("-ground")?new[]{1,0}:Arg63("-deep")?new[]{3,2}:Arg63("-low")?new[]{5,4}:new[]{7,6}){d.floor=f;d.visited=f;d.bottom=f-1;SyncDeck();BuildPile();UpdateGates();TownTick(.01f);Era();StartRecall68(f);
    foreach(float at in new[]{.12f,.7f,2.4f,3.6f,5.4f,6.4f,8.6f}){recallAge68=at-.001f;Recall68Tick(.001f);titleClock=toastTime=0;ReflectFloor();for(int q=0;q<2;q++)yield return null;yield return end;Shot("r"+(f+1)+"-"+(int)(at*100));}
    recallAge68=99;Recall68Tick(.01f);}
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaM: where one can walk, and the shop from many places
  if(Arg63("-numaM")){
   RoofVisit(false);int whole=d.done;
   foreach(int f in Arg63("-ground")?new[]{1,0}:Arg63("-deep")?new[]{3,2}:Arg63("-low")?new[]{5,4}:new[]{7,6}){d.floor=f;d.bottom=f;d.visited=f;SyncDeck();BuildPile();UpdateGates();TownTick(.01f);
    var map="MAP "+(f+1)+"\n";for(float z=29;z>-8;z-=.5f){map+=z.ToString("00.0").PadLeft(5)+" ";for(float x=-18;x<36;x+=.5f)map+=Blocked(P(x,1.64f,z))?'#':'.';map+="\n";}Debug.Log(map);
    for(int m=0;m<2;m++){d.done=whole;d.bottom=f-m;V[] at={P(-7.5f,1.64f,-4.85f),P(9.5f,1.64f,-5.4f),P(0,1.64f,-6.2f),P(13.6f,1.64f,3),P(10,1.64f,-3),P(-13,1.64f,3),P(20,1.64f,-1),P(0,1.64f,24)};float[] y={30,-30,180,0,60,180,60,0};
     for(int i=0;i<8;i++){titleClock=toastTime=news=0;hint="";target=0;hideUI=true;eye=at[i];yaw=y[i];pitch=0;Era();WalkCamera();ReflectFloor();for(int q=0;q<2;q++)yield return null;yield return end;Shot("m"+(f+1)+"-"+i+"-"+m);}}}
   hideUI=false;Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
  }
  // -numaE: the heap of the 8th floor from close by, as it goes down
  if(Arg63("-numaE")){
   RoofVisit(false);titleClock=toastTime=news=0;for(int k=0;k<5;k++){while(Needed>new[]{400,280,160,60,1}[k]){d.bag.Clear();for(int g=0;g<40&&d.bag.Count<8;g++)RushFill67();d.done+=d.bag.Count;d.bag.Clear();}BuildPile();Era();eye=P(-4.4f,1.64f,2.2f);Face(P(2,1,11));for(int i=0;i<4;i++)yield return null;yield return end;Shot("e"+k);}
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;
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
