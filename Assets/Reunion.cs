using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio {
 float wearPreview=-1;
 Transform shuttle;
 Transform[] swallows=new Transform[5];
 float townTime;
 void StreetLife(){
  shuttle=Group(tower,"Hachihana local");
  var jade=Paint("146D63",.58f);var paint=Paint("F6E5BD",.56f);
  Round(shuttle,paint,0,1.52f,0,8.36f,2.32f,2.33f,.24f);
  Round(shuttle,jade,0,.69f,0,8.38f,.66f,2.36f,.11f);
  Round(shuttle,paint,0,2.67f,0,8.09f,.27f,2.22f,.12f);
  Shadow(shuttle,0,.04f,0,12,4);
  for(int s=-1;s<=1;s+=2){
   Box(shuttle,jade,0,1.24f,s*1.168f,8.14f,.102f,.04f);
   for(int j=-4;j<=4;j++){
    Round(shuttle,steel,j*.88f,1.99f,s*1.165f,.84f,1,.042f,.072f);
    Round(shuttle,slate,j*.88f,1.99f,s*1.195f,.76f,.88f,.032f,.062f);
    Box(shuttle,chrome,j*.88f,2.187f,s*1.22f,.78f,.034f,.021f);
   }
   for(int j=-1;j<=1;j+=2){
    Cyl(shuttle,coal,j*2.59f,.49f,s*1.15f,.49f,.31f,true);
    Cyl(shuttle,chrome,j*2.59f,.49f,s*1.315f,.28f,.03f,true);
    Ball(shuttle,led,j*4.18f,.98f,s*.91f,.045f,.118f,.118f);
   }
   Box(shuttle,slate,s*4.19f,1.91f,0,.036f,1,2.02f);
   Box(shuttle,chrome,s*4.2f,.51f,0,.19f,.126f,2.37f);
  }
  Word(shuttle,"八 花 乗 合",P(0,.727f,1.218f),.21f,"FFFFDB",180);
  for(int i=0;i<swallows.Length;i++){
   Transform bird=swallows[i]=Group(tower,"Swift");
   for(int j=-1;j<=1;j+=2)Ball(bird,coal,j*.238f,0,0,.286f,.023f,.067f).localEulerAngles=P(0,j*18,j*19);
   Ball(bird,coal,0,0,0,.066f,.046f,.165f);
  }
 }
 void TownTick(float dt){
  if(paused||!shuttle)return;
  townTime+=dt;OutsideWalk62(townTime);
  shuttle.gameObject.SetActive(weather62<5&&!d.rooftop);
  shuttle.localPosition=P(44-Repeat(townTime*5.6f+25,101),-.28f,-16.5f);
  for(int i=0;i<swallows.Length;i++){
   float t=townTime*.133f+i*.081f;
   var bird=swallows[i];
   bird.localPosition=P(26*Cos(t)-5,38+Sin(t*4)+i*.48f,11+26*Sin(t)-i*1.19f);
   bird.localEulerAngles=P(8*Sin(t*4),-t*Rad2Deg,17+10*Cos(t*6));
   bird.localScale=P(1,.62f+.52f*Sin(t*57+i),1);
  }
 }
 void ClockFace(Transform p,float x,float y,float z,float r){
  var clock=Group(p,"Ten o'clock",P(x,y,z));clock.localScale=V.one*r;
  Cyl(clock,brass,0,0,0,1,.22f,true);
  Cyl(clock,Paint("FCF2DB"),0,0,-.122f,.916f,.043f,true);
  for(int j=0;j<60;j++){
   float a=j*PI/30;
   Box(clock,navy,.792f*Sin(a),.792f*Cos(a),-.156f,j%5==0?.044f:.014f,j%5==0?.162f:.062f,.02f).localEulerAngles=P(0,0,-j*6);
  }
  Box(clock,navy,0,.288f,-.18f,.049f,.69f,.03f);
  Box(clock,navy,-.19f,.11f,-.207f,.085f,.54f,.03f).localEulerAngles=P(0,0,60);
  Cyl(clock,peach,0,0,-.241f,.061f,.02f,true);
 }
 void WaitingRoom(Transform p,int f){
  var bay=Group(p,"West lobby",P(-13.33f,0,29));
  var wall=Paint("F2E7CD",.21f);var enamel=Paint("719989",.41f);
  Box(bay,wall,0,1.74f,.44f,8.65f,3.52f,.49f);
  for(int i=0;i<2;i++){
   float x=-.95f+2.73f*i;
   Box(bay,steel,x,1.23f,.11f,2.29f,2.53f,.21f);
   for(int s=-1;s<=1;s+=2){
    Box(bay,enamel,x+s*.532f,1.217f,-.012f,1.056f,2.41f,.08f);
    Box(bay,chrome,x+s*1.082f,1.216f,-.059f,.041f,2.443f,.08f);
   }
   Box(bay,navy,x,1.217f,-.059f,.015f,2.41f,.012f);
   for(int j=0;j<3;j++)Box(bay,chrome,x,.026f,-.03f-.065f*j,2.276f,.02f,.015f);
   Box(bay,navy,x,2.75f,.063f,1.33f,.26f,.12f);
   Word(bay,"1  2  3  4  5  6  7  8",P(x,2.75f,-.012f),.105f,"FFD08B");
   Box(bay,brass,x, .023f,-.074f,2.28f,.04f,.13f);
  }
  Box(bay,brass,.41f,1.24f,.069f,.185f,.51f,.13f);
  for(int j=-1;j<=1;j+=2)Cyl(bay,led,.41f,1.24f+j*.103f,-.013f,.047f,.045f,true);
  Box(bay,wall,-2.96f,1.84f,-.46f,1.19f,3.7f,1.63f);
  Box(bay,steel,-2.96f,.103f,-.46f,1.23f,.206f,1.68f);
  ClockFace(bay,-2.96f,2.63f,-1.32f,.41f);
  Round(bay,Paint("184B75"),-2.96f,1.74f,-1.316f,.864f,.456f,.045f,.041f);
  Word(bay,"待 合 所",P(-2.96f,1.74f,-1.348f),.154f);
  for(int k=0;k<3;k++){
   var edge=Paint("9B702A",.64f);
   Box(bay,edge,3.57f,1.65f+k*.23f,.12f,.648f,.207f,.12f);
   Word(bay,new[]{"屋上 遊園地","七階 食堂","一階 案内"}[k],P(3.57f,1.65f+k*.23f,.051f),.09f);
  }
  var seat=Group(p,"Red seats",P(-17.24f,0,25.57f));seat.localEulerAngles=P(0,-90);
  Shadow(seat,0,.019f,0,4.68f,1.56f);
  for(int i=-1;i<=1;i++){
   float x=i*.87f;
   Round(seat,aqua,x,.474f,0,.863f,.174f,.697f,.074f);
   Round(seat,aqua,x,.806f,.278f,.863f,.568f,.147f,.074f);
   for(int s=-1;s<=1;s+=2){
    Cyl(seat,chrome,x+s*.35f,.2f,-.155f,.026f,.404f);
    Cyl(seat,chrome,x+s*.35f,.2f,.228f,.026f,.404f);
    Cyl(seat,coal,x+s*.35f,.029f,-.155f,.037f,.056f);
   }
  }
  if(f!=0)return;
  // Handwritten reunion messages, each one pinned to the same corkboard.
  var cork=Group(p,"Town messages",P(-10.48f,0,25.34f));cork.localEulerAngles=P(0,-26);
  for(int s=-1;s<=1;s+=2){
   Box(cork,timber,s*1.08f,1.04f,0,.077f,2.08f,.082f);
   Box(cork,timber,s*1.08f,.068f,0,.143f,.12f,.76f);
  }
  Shadow(cork,0,.021f,0,3.71f,1.31f);
  Box(cork,timber,0,1.46f,0,2.47f,1.45f,.11f);
  Box(cork,Paint("AF7844",.14f,23),0,1.46f,-.059f,2.33f,1.31f,.035f);
  Word(cork,"八花とわたし　　町の伝言板",P(0,1.933f,-.09f),.139f);
  string[] letters={"七歩あるいた日","お直しありがとう","また旗ちょうだい","初めてのお給料","十時に、ここで","迷子は卒業！"};
  for(int i=0;i<6;i++){
   var note=Group(cork,"Card",P((i%3-1)*.742f,1.576f-i/3*.444f,-.096f));
   note.localEulerAngles=P(0,0,5*Sin(i*3.68f));
   Box(note,Paint(new[]{"FFF6DB","BEE4DA","F3CCA9"}[(i+i/3)%3]),0,0,0,.661f,.349f,.012f);
   Word(note,letters[i],P(0,-.016f,-.01f),.069f,"573527");
   Ball(note,peach,0,.129f,-.02f,.019f);
  }
 }
 bool LobbyBlock(V v)=>v.x< -9&&v.z>28.56f || Abs(v.x+16.29f)<.91f&&v.z>27.37f ||
  v.x< -16.565f&&Abs(v.z-25.57f)<1.61f ||
  d.floor==0&&Abs(v.x+10.48f)<1.55f&&Abs(v.z-25.34f+(v.x+10.48f)*-.488f)<.76f;
 void RoofPost(Transform p){
  ClockFace(p,-6,2.535f,4.719f,.264f);
  var box=Group(p,"Letters to the future",P(-3.98f,0,4.04f));
  Shadow(box,0,.022f,0,1.53f,1.23f);
  Cyl(box,coal,0,.417f,0,.082f,.83f);
  Cyl(box,green,0,.066f,0,.259f,.103f);
  Round(box,Paint("B12B18",.48f,52),0,1.094f,0,.724f,.68f,.529f,.073f);
  Round(box,brass,0,1.249f,-.274f,.486f,.09f,.047f,.024f);
  Box(box,coal,0,1.249f,-.305f,.393f,.046f,.02f);
  Word(box,"お便り",P(0,1.064f,-.273f),.111f);
  Word(box,"八花百貨店",P(0,.921f,-.273f),.063f);
  for(int i=0;i<2;i++){
   Box(box,milk,.038f*i,1.228f,-.356f-i*.038f,.232f,.009f,.173f).localEulerAngles=P(-22,i*12);
  }
 }
 void BenchView(){
  TourFloor(0);eye=P(-14.73f,1.53f,22.78f);yaw=8;pitch=5;WalkCamera();
 }
}
