using UnityEngine;
using static UnityEngine.Mathf;

public partial class PeelStudio {
 // Old pacing is only selected by the automated comparison in the test player.
 bool compare53;
 void Throughput54(){
  Show(Page.None);
  for(int n=1;n<=400;n++)if(BallRate54(n)<BallRate54(n-1))Check(false,"rate regression");
  Check(BallRate54(6)==1&&BallRate54(150)>40,"watch individual balls, speed up backlogs");
  foreach(int count in new[]{6,36,108}){
   int oldFrames=0,pay=0,seed=0,card=0,missed=0;
   for(int pass=0;pass<2;pass++){
    compare53=pass==0;StageTower(count/3,7);d.skill[7]=2;d.stored=count/3;d.medals=0;
    FeedShells(d.stored);
    int frames=0;
    while(Running&&frames<18000){BingoTick(.025f);frames++;}
    Check(!Running&&SoundSave(d),"queue settled "+count+" pass "+pass);
    if(compare53){oldFrames=frames;pay=d.medals;seed=d.boardSeed;card=d.marked;missed=d.missed;}
    else {
     Debug.Log("QUEUE54 balls "+count+" oldSec "+oldFrames*.025f+" newSec "+frames*.025f+" pay "+d.medals+" fever "+d.feverCount49);
     Check(count==6?frames==oldFrames:frames<oldFrames,"queue pace "+count);
     Check(pay==d.medals&&seed==d.boardSeed&&card==d.marked&&missed==d.missed,"unchanged payout and OUT "+count);
    }
   }
  }
  for(int tier=1;tier<=3;tier++){
   StageTower(0,7);lineClock=0;Setup51(tier==3?2:1);
   if(tier==2){d.skill[5]=3;d.skill[7]=2;d.extra[24]=1;d.extra[25]=1;}
   int peak=0;
   for(int j=0;j<2400;j++){
    BingoTick(.05f);TickLine(.05f);peak=Max(peak,queued);
   }
   int outstanding=queued,tail=0;
   while(Running&&tail<10000){BingoTick(.05f);tail++;}
   Debug.Log("QUEUE54 auto tier "+tier+" perMinute "+Rate*60+" done120 "+d.autoDone+" peak "+peak+" left "+outstanding+" tailSec "+tail*.05f);
   Check(!Running&&SoundSave(d)&&Chips==d.autoDone&&Abs(d.autoDone-120*Rate)<1.1f,"continuous line settles with chips "+tier);
  }
  lineClock=0;winTime=0;
 }
}
