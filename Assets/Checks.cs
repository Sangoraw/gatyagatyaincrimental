using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 string Folder=>Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
 Texture2D capture;
 RenderTexture playerView;
 void Capture(){
  if(!playerView)playerView=new RenderTexture(sw,sh,24){antiAliasing=2};
  if(roomCam.enabled)ReflectFloor();
  var current=RenderTexture.active;
  foreach(var l in new[]{roomCam,cam})if(l.enabled){
   l.targetTexture=playerView;l.Render();l.targetTexture=null;
  }
  if(!capture)capture=new Texture2D(sw,sh,TextureFormat.RGB24,false);
  FrameHUD();RenderTexture.active=playerView;
  capture.ReadPixels(new Rect(0,0,sw,sh),0,0,false);
  RenderTexture.active=current;
 }
 void Snap(string name){
  Capture();

  File.WriteAllBytes(Path.Combine(Folder,name+"62.png"),capture.EncodeToPNG());
 }
 void Check(bool ok,string label){if(!ok){Debug.LogError("FAIL "+label);Application.Quit(3);throw new Exception(label);}Debug.Log("PASS "+label);}
 void Face(V point){Vector3 a=Q.LookRotation(point-eye).eulerAngles;pitch=DeltaAngle(0,a.x);yaw=a.y;WalkCamera();LookFor();}
 void Nearest(){
  // With an actual gap the nearest centre can be under a locked floor.
  // Aim only at capsules selectable by the player's normal ray test.
  V to=V.zero;float dist=float.MaxValue;
  foreach(var orb in exposed){
   V point=Visible(orb),q=point-eye;
   if(q.z<=0||q.sqrMagnitude>=dist||point.y+deckY<4*d.bottom-.08f)continue;
   Face(point);if(target!=6)continue;
   to=point;dist=q.sqrMagnitude;
  }
  Face(to);
 }
 void AtPool(){eye=P(-4.38f,1.64f,3.08f);Nearest();}
 void PeelNow(){Turn(.427f);Pull(1);Advance(.4f);Grab(220);DragY(219);Advance(.6f);}
 void CheckSpacing(int i,int j){
  if(Vector2.Distance(TilePosition(i),TilePosition(j))<TileRadius(i)+TileRadius(j)+11)Check(false,"Overlapping tiles "+i+" and "+j);
 }
 Ledger FreshWithUpgrades(Ledger prior){
  var a=Fresh();a.skill=prior.skill;a.powers=prior.powers;a.extra=prior.extra;a.owned=prior.owned;lineClock=0;return a;
 }
 IEnumerator Verify(){
  if(trial){yield return Play63();yield break;}
  if(System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-review")){yield return Review();yield break;}
  if(System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-ledger51")){yield return null;RoofVisit(false);Measure51();Application.Quit(0);yield break;}
  if(System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-renew61")){yield return null;RoofVisit(false);Proof61();Application.Quit(0);yield break;}
  if(System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-rail60")){yield return null;RoofVisit(false);Film60();Application.Quit(0);yield break;}
  if(System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-show59")){yield return null;RoofVisit(false);Film59();Application.Quit(0);yield break;}
  if(System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-steady")){yield return null;RoofVisit(false);Proof58();Application.Quit(0);yield break;}
  Check(swiftLatch&&swiftLatch.length<.066f,"quick drag creak before snap");
  var end=new WaitForEndOfFrame();
  yield return null;yield return end;Check(d.rooftop&&!Blocked(eye),"roof spawn");Snap("roof");Move(P(6.5f,0,12));Check(AtStairs,"walk to entry");pitch=0;WalkCamera();Snap("entry");Move(V.forward*2);Check(AtStairs&&!Blocked(eye),"door collision");RoofVisit(false);Check(!d.rooftop&&!Blocked(eye),"8F arrival");yield return end;Snap("start");Check(FirstTrip56("").Contains("3 個"),"first visit capacity hint");yield return MeasureScene("pile");V savedWalk=eye;eye=P(13.5f,1.64f,2);Move(V.right*18);Check(eye.x>31,"playable wing");eye=savedWalk;WalkCamera();
  Check(SoundSave(d)&&Piled==Count,"fresh");
  int stray=exposed.FindIndex(o=>V.Distance(Visible(o),spill[0]+V.up*Radius)<.02f);
  Check(stray>=0&&Blocked(spill[0]),"spill is real");
  eye=P(-4.23f,1.6f,1.38f);Check(!Blocked(eye),"clear pickup beside board");Face(Visible(exposed[stray]));Snap("spill");
  Check(target==6&&pickId==stray,"spill hit");Pick(stray);BuildPile();
  Check(Piled==9999&&d.bag.Count==1&&!Blocked(spill[0])&&SoundSave(d),"spill removed once");
  d=JsonUtility.FromJson<Ledger>(JsonUtility.ToJson(d));BuildPile();Check(!Blocked(spill[0]),"spill survives reload");
  d=Fresh();BuildPile();HideCatch();
  Check(OnOrb(Vector2.right*30,Vector2.zero,32)&&!OnOrb(new Vector2(27,27),Vector2.zero,32),"circle hit area");
  AtPool();yield return end;Snap("pile");
  Check(target==6,"ray pick");
  int c=exposed[pickId].tone;
  for(int i=0;i<7;i++){Nearest();Use();if(pileDirty)BuildPile();}
  Check(BagMax==3&&d.bag.Count==3&&d.bag[0]==c&&Left==10000,"capacity");
  Check(!CycleBasket(1),"lock while flying");
  Carry(0);AnimatePick(.51f);Carry(.32f);toastTime=0;titleClock=0;Face(P(-1.5f,1.68f,7.1f));Carry(0);Snap("basket");Check(FirstTrip56("").Contains("開封台"),"full basket direction");
  int second=d.bag[1];Check(handCart.gameObject.activeSelf&&frontRow[2].gameObject.activeSelf&&cartColor[0].sharedMaterial==carryPaint[c],"three carried");
  Check(CycleBasket(1)&&d.bag[0]==second&&SoundSave(d)&&CycleBasket(-1)&&d.bag[0]==c,"wheel roundtrip");
  cartHidden=true;Carry(0);Check(!handCart.gameObject.activeSelf,"basket toggle");cartHidden=false;
  Show(Page.Bag);yield return end;Snap("bag");Show(Page.None);
  eye=P(.18f,1.64f,-1.41f);Face(desk);
  Check(target==1,"station");Face(pc);Check(target==2,"monitor");Use();Check(menu==Page.Check,"check screen");yield return end;Snap("monitor");Show(Page.None);
  Face(inlet);Check(target==3,"return machine");Face(desk);Use();yield return end;Snap("desk");
  Check(AtDesk&&!handCart.gameObject.activeSelf,"enter");PeelNow();Check(state==Step.Open&&prize<0,"no down pull");
  DragY(223+Stroke*.92f);DeskTick(.2f,false);yield return end;Snap("pull");
  Check(Left==Count&&!catRoll.gameObject.activeSelf,"pause hidden");
  DragY(224+Stroke);DeskTick(.50f,false);yield return end;Snap("win");
  Check(d.done==1&&d.pending==1&&prize>=0,"one reward");DeskTick(.6f,false);yield return end;Snap("shell");
  Check(Hit(destination,Vector2.zero)&&Hit(rest,4*(destination-rest))&&!Hit(rest,-Vector2.right*3),"drag flick miss");
  Leave();Check(d.stored==1&&d.pending==0&&d.done==1,"carry on leaving");FeedShells(1);EnterDesk();
  Check(d.medals==2&&d.pending==0&&d.bag.Count==2&&!Buy(1),"return once");
  for(int i=0;i<2;i++){
   PeelNow();Strain(Unlatch);DeskTick(1,false);Launch();DeskTick(.51f,false);
  }
  Check(d.stored==2&&d.medals==2,"two shells retained");FeedShells(1);Check(d.stored==1&&d.medals==4,"partial input");eye=bingoPos+P(0,1.64f,-2.66f);Face(bingoPos+P(0,1.3f,0));string beforeF=d.tickets;
  Check(FirstTrip56("").Contains("F で"),"choose quantity or quick deposit");Snap("firstreturn");
  QuickDeposit();QuickDeposit();
  Check(target==7&&d.stored==0&&d.sent==3&&d.tickets==beforeF&&menu==Page.None,"quick deposit is idempotent and keeps chips");
  Check(!AtDesk&&d.done==3&&d.medals==6,"queue");
  Check(FirstTrip56("").Contains("強化ラボ"),"first upgrade affordable before draw");Snap("firstupgrade");
  Check(MemoryCount==1&&HasPhoto(7)&&!HasPhoto(6),"first ticket in basket");
  Show(Page.Diary);Snap("journal");Show(Page.None);
  Show(Page.Up);yield return end;Snap("expand");Show(Page.None);
  Check(!Buy(3)&&Buy(1)&&BagMax==6&&d.medals==0&&Ready(13)&&!Ready(3),"first basket upgrade");Check(FirstTrip56("normal")=="normal","first help ends after purchase");
  d.medals=500;
  Check(!Buy(0)&&!Buy(11)&&!Buy(3)&&!Buy(5)&&d.medals==500,"no skipping");
  Check(Ready(10)&&Ready(13)&&Ready(14)&&Ready(18),"four starting choices");
  focusSkill=5;routeIndex=0;
  Check(PreviewPath(5)==14&&pathCost[14]==8+25+18+128&&starts.Count==4,"route via magnet");
  Show(Page.Up);yield return end;Snap("routes");Show(Page.None);
  routeIndex=1;int other=PreviewPath(5);
  Check(other!=14&&pathCost[other]>179&&d.medals==500,"alternate route without spending");
  var backup=JsonUtility.ToJson(d);routeIndex=0;
  for(int step=0;step<4;step++){int next=PreviewPath(5);Check(BuyRouteStep(next),"buy selected path step "+step);}
  Check(d.skill[5]==1&&d.medals==321,"exact path total");d=JsonUtility.FromJson<Ledger>(backup);RepaintLine();
  var baseState=JsonUtility.ToJson(d);
  Check(Buy(13)&&Buy(4)&&Buy(16)&&Buy(5)&&d.skill[2]==0&&Rate>0,"automation via return");
  Check(Buy(15)&&Buy(2)&&d.skill[14]==0,"reverse around ring");
  d=JsonUtility.FromJson<Ledger>(baseState);RepaintLine();
  Check(Buy(18)&&Buy(8)&&Buy(21)&&Buy(9)&&Buy(19)&&Buy(7)&&d.skill[0]==0&&d.skill[4]==0,"reward route");
  Check(Cost(7)==2900&&PerShell==2&&!Buy(7),"third ball saved up separately");
  d.medals=2900;focusSkill=7;Show(Page.Up);yield return end;Snap("ballskill");Show(Page.None);
  Check(Buy(7)&&d.medals==0&&Cost(7)==0&&PerShell==3&&!Buy(7),"third ball once at quoted cost");
  d=JsonUtility.FromJson<Ledger>(baseState);
  focusSkill=10;Show(Page.Up);yield return end;Snap("minor");Show(Page.None);
  Check(Buy(10)&&!Buy(10)&&d.medals==496&&Abs(WalkFactor-1.05f)<.001f&&Ready(0),"one use step");
  Check(Buy(0)&&!Buy(3),"manual path");
  float speedBefore=Speed;
  Check(Buy(11)&&Abs(Speed-speedBefore-.04f)<.001f&&Buy(3)&&Batch==2,"open from manual route");
  Check(Buy(20)&&Buy(2)&&!Buy(6)&&Buy(12)&&Buy(6)&&Abs(Reach-7.2f)<.01f,"cross over and reach");
  Check(Buy(15)&&Ready(5)&&!Ready(8),"path to automation");
  var old13=JsonUtility.FromJson<Ledger>(JsonUtility.ToJson(d));old13.version=13;Array.Resize(ref old13.skill,20);
  UpgradeTree(old13);
  Check(SoundSave(old13)&&old13.skill[6]==1&&old13.skill[20]==0&&old13.medals==d.medals,"13 save preserves purchases");
  focusSkill=7;Show(Page.Up);yield return end;Snap("branch");Show(Page.None);
  for(int i=0;i<cap.Length;i++)for(int j=0;j<i;j++)CheckSpacing(i,j);
  Check(true,"board spacing");
  var priorBoard=JsonUtility.FromJson<Ledger>(JsonUtility.ToJson(d));
  priorBoard.version=11;Array.Resize(ref priorBoard.skill,10);priorBoard.skill[5]=2;priorBoard.skill[2]=0;
  UpgradeTree(priorBoard);
  Check(SoundSave(priorBoard)&&priorBoard.skill[5]==2&&priorBoard.skill[2]==1&&priorBoard.skill[15]==1&&priorBoard.medals==d.medals,"12 save grants path");
  focusSkill=5;toastTime=0;Show(Page.Up);yield return end;Snap("tree");Show(Page.None);
  var previous=JsonUtility.FromJson<Ledger>(JsonUtility.ToJson(d));
  previous.version=9;Array.Resize(ref previous.skill,6);previous.skill[1]=0;
  UpgradeTree(previous);
  Check(SoundSave(previous)&&previous.skill[2]==1&&previous.skill[6]==0,"legacy skills preserved");
  d.coins+=80000;lastRoll=Spin();Show(Page.Roll);yield return end;Snap("roll");
  for(int i=0;i<30;i++)Spin();
  Check(d.rolls==30&&Spin()<0,"gacha cap");d.medals+=250000;
  foreach(int size in new[]{12,18,26,36})Check(Buy(1)&&BagMax==size,"basket "+size);
  Check(!Buy(1),"basket cap");
  foreach(int i in treeOrder)while(Buy(i)){}
  Check(Back==9&&Chance==19&&Reach>9&&d.skill[8]==3,"branch bonuses");
  Show(Page.Up);yield return end;Snap("up");Show(Page.None);
  Check(BonusSteps(0)==4&&BonusSteps(1)==5&&BonusSteps(2)==4,"all small steps");
  d.skin=1;RepaintLine();
  for(int i=0;i<1000;i++)TickLine(.5f);
  Check(d.autoDone>100&&Types>0&&SoundSave(d),"auto");
  Show(Page.Book);yield return end;Snap("book");Show(Page.None);
  Check(headline&&scriptFont&&bodyFace&&stockPaper,"print assets loaded");
  var old14=JsonUtility.FromJson<Ledger>(JsonUtility.ToJson(d));old14.version=14;old14.extra=null;
  UpgradeTree(old14);ImportOld(old14);
  Check(SoundSave(old14)&&old14.skill[5]==5&&old14.done==d.done,"14 reshaped");
  var before=Rate;d.medals+=10000;
  for(course=1;course<=2;course++){
   for(int i=0;i<cap.Length;i++)for(int j=0;j<i;j++)CheckSpacing(i,j);
   focusSkill=5;routeIndex=0;
   Check(PreviewPath(5)==1&&!UnlockTile(5),"course starts at basket "+course);
   foreach(int i in treeOrder){
    if(i==6)continue;
    if(i==15){Show(Page.Up);yield return end;Snap(course==1?"manual":"factory");Show(Page.None);}
    if(Accessible(i)){
     float expected=course==2?PlantRate(d.skill[5],i):0;
     Check(UnlockTile(i)&&!UnlockTile(i),"one stamp "+course+"-"+i);
     if(course==2)Check(Abs(expected-Rate)<.00001f,"automatic preview matches "+i);
    }
   }
   for(int step=0;step<4;step++)foreach(int i in treeOrder)UnlockTile(i);
   foreach(int i in treeOrder)if(Rank(i)!=1)Check(false,"unreachable "+i);
  }
  course=0;Check(Master(0)&&Master(1)&&Master(2),"three mastery bonuses");Check(Hand(5)==1&&Scoop==13&&Batch==9&&Rate>before&&SoundSave(d),"all 69 active");

  string path=Path.Combine(Folder,"qa62.json");
  Check(Store(path)&&Store(path)&&SoundSave(JsonUtility.FromJson<Ledger>(File.ReadAllText(path)))&&JsonUtility.FromJson<Ledger>(File.ReadAllText(path)).skill[9]==3&&JsonUtility.FromJson<Ledger>(File.ReadAllText(path)).skill[19]==1,"save reload");
  d=FreshWithUpgrades(d);
  for(int level=7;level>0;level--){
   while(d.done<Goal(level)-1)TickLine(2);
   BuildPile();eye=P(Lift,1.64f,1.46f);Face(P(Lift,1,3.2f));
   Check(target==8&&!CanDown,"closed "+level);Use();Check(!riding&&menu==Page.Gate&&!UnlockGate(true),"no early descent "+level);Show(Page.None);
   while(Needed>0)TickLine(1);
   Check(ReadyGate&&!CanDown,"awaiting key "+level);
   d.rolls=0;d.coins=GateFee;
   BuildPile();LookFor();Use();Check(menu==Page.Gate,"lock panel "+level);
   if(level==7)Snap("lock");
   Check(UnlockGate(true)&&d.coins==0&&!UnlockGate(true),"pay once "+level);Show(Page.None);SlideDoor(2);
   Check(CanDown&&!covers[level,0].gameObject.activeSelf,"opened "+level);
   BuildPile();LookFor();Use();Check(riding,"board "+level);Ride(1.78f);
   if(level==7)Snap("ride");
   Ride(2);Check(d.floor==level-1&&!Blocked(eye)&&SoundSave(d),"arrive "+level);
   Face(P(Lift,.89f,11.82f));Check(target==9,"up sign "+level);Use();Ride(4);
   Check(d.floor==level&&!Blocked(eye),"revisit "+level);
   Face(P(Lift,1,3.2f));Use();Ride(4);
   Check(d.floor==level-1&&Store(path)&&JsonUtility.FromJson<Ledger>(File.ReadAllText(path)).floor==level-1,"floor save "+level);
   eye=P(-6.92f,1.64f,2.43f);Face(P(0,1.65f,9));Snap("deck"+level);
  }
  while(Left>100)TickLine(2);
  eye=P(0,1.64f,5);
  BuildPile();Face(P(0,.53f,12));yield return end;Snap("last");
  Check(Left==100,"countdown");
  while(Left>0)TickLine(2);
  BuildPile();Check(!d.finish,"exit required");eye=P(0,1.64f,-5.6f);Face(P(0,1.5f,-7.8f));Check(target==10,"front door");Use();
  Check(letter==FinalTicket&&!d.finish,"automatic end waits at ticket");Snap("ticket");
  NextLetter();Check(letter==FinalNote&&!Restored,"reveal before doors");Snap("truth");
  NextLetter();Check(letter==-1,"end letter closed");
  Check(d.finish&&SoundSave(d)&&Piled==0&&Types==30,"clear and late drops");
  yield return end;Snap("cleared");
  NewShift();Check(Types==30&&Piled==Count&&d.done==0,"new shift");RoofVisit(false);d=Fresh();Show(Page.None);BuildPile();AtPool();Pick(pickId);EnterDesk();
  PeelNow();Strain(Unlatch);Advance(1);Leave();
  Check(d.stored==1&&Store(path),"pending persist");
  d=JsonUtility.FromJson<Ledger>(File.ReadAllText(path));FeedShells(d.stored);
  Check(!AtDesk&&d.medals==2&&d.done==1&&SoundSave(d),"resume after load");
  d.medals=MedalFee;d.coins=0;Check(Spin(true)>=0&&d.medals==0&&d.coins==0,"medal draw");
  d=Fresh();d.dry=15;Check(Draw(out int value)!=4,"pity");
  d=Fresh();d.skill[1]=1;d.skill[3]=5;d.skill[4]=1;d.skill[2]=4;d.powers[2]=1;
  BuildPile();AtPool();Pick(pickId);EnterDesk();PeelNow();Strain(Unlatch);DeskTick(1,false);DeskTick(.3f,false);
  Check(d.bag.Count==0&&d.done==6&&d.pending==0&&d.medals==12&&SoundSave(d),"batch auto return");
  d=Fresh();BuildPile();AtPool();Pick(pickId);EnterDesk();PeelNow();Grab(330);DragY(330+Stroke*.42f+3);Advance(.5f);Grab(180);DragY(180+Stroke*.60f+3);
  Check(d.done==1&&d.pending==1,"regrip");
  float fast=throwPower;Leave();FeedShells(d.stored);BuildPile();AtPool();Pick(pickId);EnterDesk();PeelNow();
  for(int j=1;j<=120;j++){Advance(1f/60);DragY(223+Stroke*1.001f*j/120);}
  Check(d.done==2&&fast>throwPower+.6f,"slow and fast pulls");
  Leave();FeedShells(d.stored);d=Fresh();d.skill[1]=1;BuildPile();AtPool();
  var timer=System.Diagnostics.Stopwatch.StartNew();
  for(int i=0;i<5;i++){Nearest();Pick(pickId);BuildPile();}
  Debug.Log("PILE REBUILD ms per pick "+timer.Elapsed.TotalMilliseconds/5+" size "+exposed.Count);
  Check(d.bag.Count==5&&SoundSave(d),"consecutive clicks");
  d.skill[1]=0;Check(Store(path),"old overfull basket saves");
  d=JsonUtility.FromJson<Ledger>(File.ReadAllText(path));Nearest();Pick(pickId);
  Check(d.bag.Count==5&&SoundSave(d),"old contents retained and pickups blocked");
  d.skill[1]=1;
  var prior=new List<Orb>(exposed);
  Array.Clear(previousStack,0,Cells);BuildPile();
  bool same=prior.Count==exposed.Count;
  for(int i=0;same&&i<prior.Count;i++)same=prior[i].key==exposed[i].key&&prior[i].tone==exposed[i].tone;
  Check(same,"cached pile matches full rebuild");
  var legacy=Fresh();legacy.version=7;legacy.heights=new int[500];legacy.stack=new string[500];
  for(int i=0;i<500;i++){legacy.heights[i]=20;legacy.stack[i]=new string('3',20);}
  legacy.heights[1]=17;legacy.done=2;legacy.bag.Add(5);
  ImportOld(legacy);Check(SoundSave(legacy)&&legacy.stack[Array.FindIndex(legacy.heights,h=>h>0)][0]=='3'&&legacy.bag[0]==5&&legacy.done==2,"save migration");
  Check(Abs(2*Radius-.9f)<.001f,"half height");
  var old=JsonUtility.FromJson<Ledger>(JsonUtility.ToJson(d));old.version=8;
  ImportOld(old);Check(SoundSave(old)&&old.bag.Count==5&&!old.annex,"08 migration");
  eye=P(-4,1.64f,-6);Check(!Blocked(eye),"clear starting aisle");Move(V.forward*54);Check(eye.z>3&&eye.z<3.5f,"continuous mountain");
  eye=P(-13.7f,1.64f,-6);Move(V.forward*43);Check(eye.z>28,"left aisle");
  Move(V.back*2);Move(V.right*27.4f);Move(V.back*61);Check(eye.z< -6.2f&&eye.x>13,"right aisle");
  var pad=P(.67f,1.64f,.61f+Far);
  Check(!Blocked(pad)&&!annexRoot.gameObject.activeSelf&&Booth==0,"single desk");
  eye=pad;Check(Booth==0&&!BuyAnnex()&&!d.annex,"insufficient coins");
  d.coins=AnnexCost+15;Show(Page.Up);boardSettings=true;yield return end;Snap("shop");Show(Page.None);
  Check(BuyAnnex()&&Blocked(pad)&&!Blocked(eye)&&annexRoot.gameObject.activeSelf&&Booth==Far,"install rear desk");
  Check(!BuyAnnex()&&d.coins==15&&Store(path)&&JsonUtility.FromJson<Ledger>(File.ReadAllText(path)).annex,"pay once and persist");
  eye=P(-3,1.64f,Far-3);Face(P(.67f,1.8f,Far));yield return end;Snap("annex");
  foreach(float z in new[]{0f,Far}){
   eye=P(.18f,1.64f,z-1.46f);Face(desk+V.forward*z);Check(target==1,"booth "+z);Use();
   Check(AtDesk&&destination.x>.55f&&destination.x<1,"return target "+z);Leave();
  }
  var tile=Cell(Cols*18+24);tile.y=1.64f;
  Check(Blocked(tile),"solid stock");
  for(int k=0;k<Cells;k++){d.done+=d.heights[k];d.heights[k]=0;}
  d.floor=d.bottom=0;BuildPile();Check(!Blocked(tile)&&SoundSave(d),"walk cleared space");
  eye=P(-14,1.64f,-2);Move(V.forward*21);Check(eye.z>18,"cross cleared space");
  d=Fresh();BuildPile();AtPool();HideCatch();d.skill[1]=2;
  for(int n=0;n<3;n++){Nearest();Pick(pickId);BuildPile();}
  Check(d.rushCoins==0&&d.bag.Count==3,"no timed pickup reward");
  d.rushCoins=2;EnterDesk();PeelNow();Strain(CatchPoint);DeskTick(.04f,false);
  Check(prize<0&&slip>0&&d.done==0,"first catch holds");
  Strain(SecondStop);DeskTick(.02f,false);Check(secondSlip>0&&prize<0&&!ribbons.gameObject.activeSelf,"second catch hides prize");
  Strain(Unlatch-.01f);DeskTick(.4f,false);Check(prize<0&&d.done==0,"last catch holds");
  Check(lid.localPosition.y-baseShell.localPosition.y<.24f&&Abs(DeltaAngle(0,lid.localEulerAngles.z))>5,"last catch stays on lip");
  Strain(Unlatch);Check(d.rushCoins==0&&earn>=2,"legacy credit once");
  DeskTick(ReleaseDelay*.5f,false);Check(!catRoll.gameObject.activeSelf&&bonusAge<0,"closed during preload");
  DeskTick(ReleaseDelay*.5f+.077f,false);Check(!catRoll.gameObject.activeSelf&&lid.localPosition.y-baseShell.localPosition.y>1.5f,"shells separate before prize");
  DeskTick(.12f,false);Check(catRoll.gameObject.activeSelf&&d.done==1,"single reveal after snap");
  Check(ribbons.gameObject.activeSelf&&blur.GetVector("_Beat").z>0,"foil and spotlight");
  DeskTick(.17f,false);Check(baseShell.localPosition.x<-.8f&&lid.localPosition.x>1,"shells separate laterally");
  DeskTick(.57f,false);Check(!ribbons.gameObject.activeSelf&&Shell,"clear before return");
  Leave();FeedShells(d.stored);d.tempo=9;EnterDesk();PeelNow();Strain(Unlatch);
  Check(Fever&&d.tempo==10&&Batch==3&&Scoop==3&&Store(path),"fever starts");
  Leave();FeedShells(d.stored);Check(JsonUtility.FromJson<Ledger>(File.ReadAllText(path)).tempo==10,"fever persists");
  for(int n=0;n<3;n++){
   BuildPile();AtPool();Pick(pickId);EnterDesk();PeelNow();Strain(Unlatch);
   Check(take==3&&earn%2==0,"fever batch "+n);Leave();FeedShells(d.stored);
  }
  Check(!Fever&&Batch==1&&SoundSave(d),"fever ends after three actions");
  d=Fresh();d.extra[5]=1;BuildPile();AtPool();Pick(pickId);EnterDesk();
  for(int i=0;i<30;i++)DeskTick(.03f,false);
  Check(state==Step.Open&&d.done==0,"automatic peel stops before snap");Leave();
  CheckHandoff52();
  foreach(int count in new[]{2,3,4,5,6,7,8,9,10,11}){
   d=Fresh();d.skill[1]=5;d.skill[3]=5;d.extra[3]=1;d.tempo=10;
   for(int i=0;i<count;i++)d.bag.Add(i%colors.Length);
   EnterDesk();Check(laidOut==count&&cups[count-2].pivot.gameObject.activeSelf,"layout "+count);
   if(count==2||count==9){yield return end;Snap("row"+count);}
   PeelNow();Strain(Unlatch);DeskTick(.04f,false);
   Check(ShownCoins==0&&take==count&&d.pending==count&&!cups[0].loot.gameObject.activeSelf,"hidden batch "+count);
   float pre=ReleaseDelay+.075f-.04f;
   DeskTick(pre,false);
   Check(!catRoll.gameObject.activeSelf&&!cups[0].loot.gameObject.activeSelf,"no prize before separation "+count);
   DeskTick(.33f-pre,false);Check(cups[count-2].loot.gameObject.activeSelf,"final side prize "+count);
   for(int j=0;j<count-1;j++){
    var side=cups[j];Check(side.loot.gameObject.activeInHierarchy&&side.loot.localScale.x>.28f&&side.loot.position.z<side.pivot.position.z,"visible prize "+count+"/"+j);
   }
   if(count==11)Snap("open11");
   if(count==2||count==9){yield return end;Snap("open"+count);}
   DeskTick(.55f,false);Check(ShownCoins==d.coins&&Shell&&!cups[0].pivot.gameObject.activeSelf,"bundle "+count);
   Launch();DeskTick(.5f,false);Check(!AtDesk&&d.pending==0&&d.stored==count&&d.medals==0,"batch return "+count);
  }
  eye=bingoPos+P(1.53f,1.62f,-3.07f);Face(bingoPos+P(0,1.34f,0));d.marked=0x13930f;RefreshBingo();Snap("machine");
  d=Fresh();eye=bingoPos+P(0,1.64f,-2.66f);Face(bingoPos+P(0,1.3f,0));Check(target==7,"bingo target");Use();Check(menu==Page.Bingo,"enter bingo");
  for(int k=0;k<25;k++)EarnChip();int goodSeed=CheckPins46();
  var previous47=d;for(int test=0;test<6;test++){d=Fresh();d.stored=1;int start=d.medals;FeedShells(1);int initial=d.medals;float transit=Trip60+.01f;Advance60(ref transit);LandBall(test-1);Check(d.medals==initial+(test==0?0:test<=2?5:test==3?1:3)&&d.runPay==d.medals-start&&d.sent==0,"smart pocket "+test);}d=previous47;BeginPull(10);
  for(int k=0;k<1300;k++)BingoTick(.05f);
  Check(d.tickets.Length==15&&queued==0,"spend ten");Snap("bingo");
  BeginPull(15);for(int k=0;k<2000;k++)BingoTick(.05f);
  Check(d.tickets.Length==0&&!Running&&d.missed>0&&d.marked!=0&&CardLines(Full)==12,"special hit and miss");
  Check(Store(path)&&JsonUtility.FromJson<Ledger>(File.ReadAllText(path)).marked==d.marked,"bingo save");
  Show(Page.None);Check(menu==Page.None&&queued==0,"exit bingo");
  d=Fresh();BuildPile();AtPool();Pick(pickId);EnterDesk();PeelNow();Strain(Unlatch);DeskTick(.49f,false);
  Check(d.tickets.Length==1&&d.tickets[0]-'0'==prizeDye[0],"dye earned");Snap("prize");Leave();FeedShells(d.stored);
  d.marked=Full^(1<<0);d.boardSeed=goodSeed;Show(Page.Bingo);BeginPull(1);BingoTick(.1f);
  Check(Chips==0&&d.reserved==1&&Store(path),"ball reserved on disk");
  string mid=File.ReadAllText(path);
  for(int z=0;z<550&&!spinning;z++)BingoTick(.01f);Check(d.marked==Full&&d.runPay>=3&&d.stakePay==92&&d.tickets.Length==0,"three lines and jackpot");
  BingoTick(.56f);Snap("jackpot");string spinState=JsonUtility.ToJson(d);
  for(int j=0;j<800;j++)BingoTick(.05f);
  int watched=d.medals,cardEnd=d.marked;
  Check(watched>=94&&!Running,"watched jackpot");
  Show(Page.None);
  d=JsonUtility.FromJson<Ledger>(mid);
  for(int j=0;j<800;j++)BingoTick(.05f);
  Check(menu==Page.None&&!Running&&d.medals==watched&&d.marked==cardEnd&&Chips==0,"background same as watched");
  d=JsonUtility.FromJson<Ledger>(spinState);
  for(int j=0;j<800;j++)BingoTick(.05f);
  Check(d.medals==watched&&!Running&&SoundSave(d),"spin resumes once");
  d=Fresh();for(int j=0;j<40;j++)EarnChip();Show(Page.Bingo);
  BeginPull(6);BingoTick(.16f);BeginPull(8);Show(Page.None);
  for(int j=0;j<1600;j++)BingoTick(.05f);
  Check(Chips==26&&d.reserved==0&&!Running&&d.marked!=0,"leave cabinet while 14 run");
  Show(Page.None);
  StageTower(800,7);d.stored=800;FeedShells(800);
  for(int k=0;k<16000&&Running;k++)BingoTick(.05f);
  Check(!Running&&d.medals>=3200&&SoundSave(d),"large shell load drains");
  CheckWhite48(path);
  CabinetFilm();d=Fresh();d.auto=true;d.skill[5]=1;lineClock=1;TickLine(.02f);Check(d.tickets.Length==1&&d.autoDone==1,"auto earns chip");
  var legacy17=JsonUtility.FromJson<Ledger>(JsonUtility.ToJson(Fresh()).Replace("\"tickets\":\"\",",""));
  if(legacy17.tickets==null)legacy17.tickets="";
  Check(SoundSave(legacy17),"v17 defaults");
  Check(selectedPlastic.shader.isSupported&&reflection.IsCreated()&&Shader.GetGlobalTexture("_ArcadeRoom")!=null,"material and floor render");
  for(int f=7;f>0;f--){
   StageTower(Goal(f)-1,f);Check(ReachSurface(),"manual reach at threshold "+f);
   Pick(pickId);BuildPile();d.rolls=KeyNeed*2;long balance=d.coins;
   Check(ReadyGate&&UnlockGate(false)&&d.coins==balance&&SoundSave(d),"key ability "+f);SlideDoor(2);
   StageTower(Goal(f)+119,f);Check(ReachSurface(),"emergency reach "+f);Pick(pickId);BuildPile();d.coins=0;
   Check(UnlockGate(false)&&SoundSave(d),"free path "+f);SlideDoor(2);
  }
  var v18=Fresh();v18.towerVersion=false;v18.floor=0;
  v18.done=2960;v18.bag.Add(2);v18.bag.Add(3);v18.pending=1;v18.tickets="3410";v18.skill[1]=2;v18.owned[8]=2;
  int stock=Count-v18.done-2;
  for(int k=0;k<Cells;k++){
   v18.heights[k]=Min(stock,5);stock-=v18.heights[k];v18.stack[k]=new string((char)('0'+k%6),v18.heights[k]);
  }
  string raw=JsonUtility.ToJson(v18).Replace("\"floor\":0,","").Replace("\"towerVersion\":false,","");
  var imported=JsonUtility.FromJson<Ledger>(raw);
  Check(!imported.towerVersion&&SoundSave(imported),"old format validation");
  ImportOld(imported);
  Check(SoundSave(imported)&&imported.floor==4&&imported.pending==1&&imported.tickets=="3410"&&imported.bag[1]==3&&imported.owned[8]==2&&imported.skill[1]==2,"18 opening and inventory");
  int[] tally=new int[6];foreach(string stockpile in imported.stack)foreach(char color in stockpile)tally[color-'0']++;
  foreach(string stockpile in v18.stack)foreach(char color in stockpile)tally[color-'0']--;
  Check(Array.TrueForAll(tally,n=>n==0),"18 unopened colours");
  StageTower(239,7);Check(gates[7].gameObject.activeSelf&&!signals[7].gameObject.activeSelf,"barrier");
  StageTower(240,7);d.coins=0;Check(!UnlockGate(true)&&!UnlockGate(false)&&!CanDown,"insufficient money");d.coins=120;UnlockGate(true);SlideDoor(2);Check(!gates[7].gameObject.activeSelf&&signals[7].gameObject.activeSelf,"gate opens");
  Check(Store(path),"lock persisted before descent");
  d=JsonUtility.FromJson<Ledger>(File.ReadAllText(path));BuildPile();
  Era();Check(Restored&&Wear61()==0&&riverIndex==7&&!visitors.gameObject.activeSelf,"restored floor survives save");
  Check(CanDown&&d.coins==0&&!UnlockGate(true)&&!covers[7,0].gameObject.activeSelf,"reloaded gate no double spend");
  StageTower(5200,7);eye=P(0,1.64f,3.43f);Face(P(0,-11,11));Snap("atrium");
  StageTower(10000,0);eye=P(-1.37f,1.64f,8);Face(P(0,15,11));Snap("sky");
  StageTower(9999,0);eye=P(-1,1.64f,8);Face(Visible(exposed[0]));Check(target==6,"reach final capsule");
  Pick(pickId);BuildPile();Check(Piled==0&&SoundSave(d)&&!d.finish,"last pickup");
  EnterDesk();PeelNow();Strain(Unlatch);Advance(1);Launch();DeskTick(.5f,false);
  Check(!AtDesk&&Left==0&&!d.finish&&d.stored==1,"last shell carried");FeedShells(1);
  Check(!AtDesk&&Left==0&&!d.finish&&d.pending==0&&SoundSave(d),"return last shell");
  eye=P(0,1.64f,-5.7f);Face(P(0,1.5f,-7.8f));Use();Check(letter==FinalTicket&&!d.finish,"manual end waits at ticket");
  TurnLetter(-1);Use();Check(letter==FinalTicket,"ticket available after dismiss");NextLetter();NextLetter();Check(d.finish,"close after hand return");
  Check(MemoryCount==8&&Restored&&visitors.gameObject.activeSelf&&!decay.gameObject.activeSelf,"opening day");
  TimeTick(2);Snap("reunion");TimeTick(2);Check(!visitors.gameObject.activeSelf&&!firstFamilies.gameObject.activeSelf&&riverIndex==7,"crowd leaves in four seconds");Snap("finalday");
  OpeningRoof();TimeTick(2);Check(d.rooftop&&Restored&&d.floor==7&&SoundSave(d),"return to opening roof");Snap("summer");RoofVisit(false);Snap("reborn");
  Check(Store(path)&&JsonUtility.FromJson<Ledger>(File.ReadAllText(path)).memories==255,"save full album");
  NewShift();Check(!Restored&&MemoryCount==8&&decay.gameObject.activeSelf,"new shift retains diary");
  StageTower(319,7);d.visited=7;Discover(false);d.skill[5]=1;lineClock=1;TickLine(.02f);
  Check(d.done==320&&d.memories==128,"automatic memory waits until arrival");
  d.visited=6;Discover(false);float newSpeed=Speed;Discover(false);
  Check(d.memories==192&&Speed==newSpeed,"arrival grants only once");
  Flow53(path);
  Throughput54();
  TrailProof55();
  Proof57(path);
  CollapseProof50();Proof58();
  Debug.Log("ARCADE TEST PASS");Application.Quit(0);
 }
 void StageTower(int removed,int f){
  d=Fresh();d.bottom=d.floor=f;d.done=removed;
  for(int k=Count-1;k>=Count-removed;k--)d.heights[Slots[k]]--;
  for(int k=0;k<Cells;k++)d.stack[k]=d.stack[k].Substring(0,d.heights[k]);
  d.medals=removed*2;d.coins=removed*3;
  if(removed>0){d.skill[1]=2;d.skill[2]=2;}
  BuildPile();HideCatch();toastTime=0;bonusAge=4;RepaintLine();
 }
 bool ReachSurface(){
  eye=P(-.48f,1.64f,3.38f);
  foreach(var orb in exposed){
   V v=Visible(orb);
   if(V.Distance(eye,v)>5.5f||v.z<4||Abs(v.x)>2)continue;
   Face(v);if(target==6)return true;
  }
  return false;
 }
 void CheckHandoff52(){
  const float dt=1f/60;
  foreach(bool automatic in new[]{false,true}){
   StageTower(1,7);d.done=0;d.bag.Add(3);d.extra[5]=automatic?1:0;EnterDesk();
   if(automatic){
    for(int i=0;i<180&&state!=Step.Open;i++)DeskTick(dt,false);
    Handoff52(true,250);
   }else{
    DeskInput52(dt,true,true,false,0,90,false);
    DeskInput52(dt,false,true,false,Screen.height*.1f,100,false);
    DeskInput52(dt,false,true,false,Screen.height*.64f,250,false);
   }
   Check(dragging&&state==Step.Open&&prize<0&&Abs(startY-250)<.01f,"held through strip "+automatic);
   DeskInput52(dt,false,true,false,25,212,false);
   Check(state==Step.Open&&d.done==0,"reverse after peel ignored "+automatic);
   DeskInput52(dt,false,true,false,25,253+.43f*Stroke,true);
   Check(Abs(age-.43f*Unlatch)<.0001f&&prize<0,"mouse and assist never count twice "+automatic);
   DeskInput52(dt,false,false,true,25,253+.43f*Stroke,false);
   Advance(.32f);
   DeskInput52(dt,true,true,false,25,190,false);
   DeskInput52(dt,false,true,false,25,193+.58f*Stroke,false);
   Check(d.done==1&&d.pending==1&&!dragging&&SoundSave(d),"resume drag earns exactly once "+automatic);
   float peak=0,edge=0;
   for(int j=0;j<64;j++){
    DeskTick(1f/120,false);
    peak=Max(peak,cam.WorldToViewportPoint(lid.position).y);
    if(age-Unlatch-ReleaseDelay>0&&age-Unlatch-ReleaseDelay<.2f)edge=Max(edge,cam.WorldToViewportPoint(lid.position+cam.transform.up).y);
   }
   Check(peak<.86f&&edge>0&&edge<1,"single lid rim in view "+automatic);
   Leave();
  }
  float last=0;
  for(int i=1;i<=1000;i++){
   float progress=LatchPose52(Unlatch*i/1000f);
   if(progress<last)Check(false,"latch motion reversed");
   last=progress;
  }
  Check(Abs(last-Unlatch)<.0001f,"both clips release at original travel");
 }
 IEnumerator Film(){
  const int frames=540;
  mix=new float[1470*frames];var wait=new WaitForEndOfFrame();
  V spawn=eye,grabSpot=P(-4.38f,1.64f,3.08f),stool=P(.18f,1.64f,-1.41f);
  Q begin=Q.Euler(StartPitch,StartYaw,0),focus=Q.LookRotation(P(-4.4f,1.72f,5.1f)-grabSpot);
  Q spot=Q.LookRotation(desk-stool);
  var bg=new float[theme.samples];theme.GetData(bg,0);for(int i=0;i<mix.Length;i++)mix[i]=bg[i%bg.Length]*d.volume;
  yield return null;
  using(var writer=new BinaryWriter(File.Create(Path.Combine(Folder,"arcade43.rgb")))){
   for(int i=0;i<frames;i++){
    stamp=i/30f;float dt=1f/30;toastTime-=dt;payTime=Max(0,payTime-dt);TickSpin(dt);Feedback(dt);
    int j=i%180,scene=i/180;
    if(j==0){
     if(AtDesk)Leave();
     d=Fresh();d.dry=scene==1?15:0;
     if(scene==2){d.skill[1]=5;d.skill[3]=5;d.extra[3]=1;}
     for(int k=0;k<(scene==2?9:1);k++)d.bag.Add((scene*2+k)%6);
     eye=stool;Face(desk);toastTime=0;EnterDesk();
    }
    if(j>=8&&j<=129){
     float px=90+sh*(.041f*Smooth((j-8)/15f)+.505f*Smooth((j-29)/51f));
     float lifted=scene==1?(j>=128?1.01f:0):Clamp01((j-87-Clamp(j-100,0,4)-Clamp(j-116,0,5))/32f)*1.01f;
     DeskInput52(dt,j==8,j<129,j==129,px,252+(Stroke+3)*lifted,false);
    }
    if(j>=157&&j<=165){holding=true;shellPos=Vector2.Lerp(rest,destination,Smooth((j-156)/13f));}
    if(j==166)Launch();
    if(j==144){Check(d.done==(scene==2?9:1)&&catRoll.gameObject.activeSelf,"opening movie "+scene);Snap("show"+scene);}
    if(AtDesk)DeskTick(dt,false);
    if(i%6==0)yield return wait;
    Capture();writer.Write(capture.GetRawTextureData());
    if(i%90==0)Debug.Log("FRAME "+i);
   }
  }
  using(var writer=new BinaryWriter(File.Create(Path.Combine(Folder,"arcade43.f32"))))foreach(float v in mix)writer.Write(Clamp(v,-1,1));
  Debug.Log("FILM COMPLETE");Application.Quit();
 }
}
