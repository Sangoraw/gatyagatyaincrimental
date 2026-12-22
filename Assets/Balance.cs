using UnityEngine;
using static UnityEngine.Mathf;
public partial class PeelStudio {
 // Test-only. Use the same launch, collisions, awards and timer steps as the player.
 void Resolve51(){
  if(d.rail60!=null)d.rail60.Clear();
  int limit=0;
  while(Running){
   if(limit++>1000000)throw new System.Exception("Unfinished ledger");
   if(Carnival){Step48();continue;}
   if(spinning){Payout();continue;}
   DropBall();int result=-2;
   while(result==-2)result=Physics46();
   if(result==2&&!d.special)d.orbit57=true;
   LandBall(result);
  }
 }
 void Setup51(int tier){
  if(tier==0)return;
  d.skill[1]=2;d.skill[2]=1;d.skill[3]=1;d.skill[4]=1;d.skill[5]=1;d.skill[7]=1;
  if(tier==1)return;
  System.Array.Copy(cap,d.skill,cap.Length);
  for(int i=0;i<d.extra.Length;i++)d.extra[i]=1;
  for(int i=0;i<d.powers.Length;i++)d.powers[i]=5;
 }
 void Measure51(){
  int oldCourse=course;
  d=Fresh();int cost=0;
  for(int i=0;i<cap.Length;i++){
   for(int j=0;j<cap[i];j++){d.skill[i]=j;cost+=Cost(i);}
  }
  for(course=1;course<=2;course++)for(int i=0;i<23;i++)cost+=Ticket(i);
  course=oldCourse;
  int spins=0;for(int j=0;j<30;j++){d.rolls=j;spins+=MedalFee;}
  Debug.Log("ECON51 costs tree "+cost+" 30 gacha "+spins);
  for(int lv=0;lv<=2;lv++){
   int unit=0,all=0,milestone=0;
   for(int k=0;k<6;k++){
    d=Fresh();d.boardSeed=81917+k*12013;d.skill[7]=lv;
    for(int batch=0;batch<10;batch++){
     d.stored=30;FeedShells(30);Resolve51();
     if(batch==0)milestone+=d.medals;
    }
    unit+=d.medals;
    for(int j=0;j<300;j++)EarnChip();
    d.reserved=300;Resolve51();all+=d.medals;
   }
   Debug.Log("ECON51 level "+lv+" first30 "+milestone/6f+" shells300 "+unit/6f+" plus300chips "+all/6f);
  }
  for(int tier=0;tier<3;tier++){
   StageTower(0,7);Setup51(tier);d.auto=true;lineClock=0;
   for(int j=0;j<2400;j++)TickLine(.05f);
   int auto=d.autoDone;Resolve51();
   Check(SoundSave(d)&&Abs(auto-Rate*120)<1.1f,"auto two minutes tier "+tier);
   int autoPay=d.medals;
   int items=BagMax;
   StageTower(items,7);System.Array.Clear(d.skill,0,d.skill.Length);Setup51(tier);d.medals=0;d.done=0;d.auto=false;
   for(int i=0;i<items;i++)d.bag.Add(i%6);
   EnterDesk();
   int frames=0;
   while(AtDesk&&frames<2400){
    const float dt=1f/30;
    DeskTick(dt,false);
    if(AtDesk&&prize<0){
     if(state==Step.Turn&&Hand(5)==0)Turn(dt*2.25f*Speed);
     else if(state==Step.Peel&&Hand(5)==0)Pull(dt*.61f*Speed);
     else if(state==Step.Open&&age>.32f)Strain(dt);
     else if(state==Step.Reveal)Strain(age+dt*Speed);
    }
    frames++;
   }
   FeedShells(d.stored);Resolve51();
   float deskTime=frames/30f;
   float outside=6+Ceil(items/(float)Scoop)*.35f;
   float perMinute=60*items/(outside+deskTime);
   Debug.Log("ECON51 tier "+tier+" auto120s "+auto+" pay "+autoPay+" bag "+items+" deskSec "+deskTime+" travelPick "+outside+" manualPerMin "+perMinute+" manualPay "+d.medals);
   Check(!AtDesk&&SoundSave(d)&&d.done==items&&perMinute>auto*.5f,"manual lead tier "+tier);
  }
  Check(MeasureGrowth51(false)&&MeasureGrowth51(true),"both play styles can complete the board");
  Debug.Log("ECON51 COMPLETE");
 }
 bool MeasureGrowth51(bool chips){
  d=Fresh();course=0;
  int done=0,firstAuto=0,second=0,third=0,total=0;

  for(int batch=0;batch<3334;batch++){
   int size=Min(3,Count-done);done+=size;
   d.stored=size;FeedShells(size);Resolve51();
   if(chips){for(int j=0;j<size;j++)EarnChip();d.reserved=size;Resolve51();}
   // One affordable purchase at a time, choose the lowest price across all three sheets.
   while(true){
    int best=-1,book=-1,min=int.MaxValue;
    for(course=0;course<3;course++)foreach(int i in treeOrder)
     if(Rank(i)<MaxRank(i)&&Accessible(i)&&Ticket(i)<min){min=Ticket(i);best=i;book=course;}
    course=0;
    if(best<0){
     Debug.Log("ECON51 progress chips="+chips+" firstAuto "+firstAuto+" secondBall "+second+" thirdBall "+third+" allRanks "+done+" total "+total);
     return firstAuto>0&&second>0&&third>second&&done<Count&&Master(0)&&Master(1)&&Master(2);
    }
    if(min>d.medals)break;
    d.medals-=min;total+=min;
    if(book==0)d.skill[best]++;else d.extra[(book-1)*23+best]=1;
    if(firstAuto==0&&Rate>0)firstAuto=done;
    if(second==0&&PerShell==2)second=done;
    if(third==0&&PerShell==3)third=done;
   }
  }
  return false;
 }
}