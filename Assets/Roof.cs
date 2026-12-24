using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 Transform roofRoot,rotor;
 Transform[] gondolas=new Transform[12];
 float wheelAngle;
 void RoofSet(){
  roofRoot=Group(tower,"Summer park",P(0,34,0));
  weathered=Group(roofRoot,"Weathering");renewed=Group(roofRoot,"Opening day");var old=still;still=Group(roofRoot,"Promenade");var p=still;
  Material red=Paint("D54534"),iv=Paint("FFF2CD"),blue=Paint("247C94"),green=Paint("278479"),iron=Paint("405D62"),gold=Paint("F7A82E"),glass=Paint("325665",.84f,48);
  Material[] colors={red,gold,blue,green};
  var sky=Paint("FFFFFF",0,47);sky.mainTexture=Resources.Load<Texture2D>("SummerTown");sky.SetFloat("_Sides",0);
  Box(p,sky,0,16,11,246,162,246);
  Box(p,iron,0,-.12f,11,36,.19f,38);
  for(int i=-9;i<9;i++)for(int j=-4;j<15;j++){
   Box(p,Paint((i+j)%2==0?"A49E91":"ACA699",.06f),i*2+1,-.027f,j*2+1,1.99f,.054f,1.99f);
  }
  for(int i=0;i<4;i++){
   var a=Group(p,"Rail",P(0,0,11));a.localEulerAngles=P(0,i*90);
   int l=i%2==0?18:19;float b=29-l+8-.1f;
   Box(a,iv,0,.17f,b,l*2,.34f,.24f);
   for(int k=-l*4;k<=l*4;k++)Box(a,green,k*.25f,.81f,b,.033f,1,.041f);
   Box(a,green,0,1.32f,b,2*l,.076f,.084f);
  }
  for(int s=-1;s<=1;s+=2){
   for(int j=0;j<4;j++){
    var seat=Group(p,"Bench",P(12*s,0,1+j*6));seat.localEulerAngles=P(0,s*90);
    ParkBench(seat,j%2==0);
   }
   for(int j=0;j<5;j++){
    float x=s*14,z=-2+j*7;
    Cyl(p,green,x,1.82f,z,.069f,3.64f);Cyl(p,iron,x,.37f,z,.144f,.74f);
    Ball(p,iv,x,3.8f,z,.32f);Cyl(p,green,x,4.04f,z,.26f,.1f);
   }
  }
  for(int i=0;i<3;i++){
   var stripe=Group(p,"Wayfinding",P(5.6f,0,1));stripe.localEulerAngles=P(0,10);
   Box(stripe,colors[i],(i-1)*.24f,.006f,0,.215f,.01f,13);
  }
  var front=Group(p,"Waiting bench",P(-2.89f,0,-2.09f));front.localEulerAngles=P(0,-17);
  ParkBench(front,true);SummerGarden(p,front);ParkPlanter(p,2.52f,4.32f);ParkPlanter(p,10,5.9f);
  var rng=new System.Random(752);
  for(int i=0;i<166;i++){
   float x=(float)rng.NextDouble()*34-17,z=(float)rng.NextDouble()*36-7;
   if(i<45){z=2*i%12;x=(float)rng.NextDouble()*16-8;}
   if(i%2==0)x=Mathf.Round(x*.5f)*2;else z=Mathf.Round(z*.5f)*2;
   for(int j=0;j<6;j++){
    float h=.048f+.131f*(float)rng.NextDouble();
    Form(weathered,bead,Paint(j%2==0?"777A38":"A0904F",.1f,49),P(x+.061f*Sin(j),h*.47f,z+.046f*Cos(j)),P(.013f,h*.64f,.006f)).localEulerAngles=P(29*Sin(i),i*j,55*Cos(j));
   }
   Form(weathered,bead,Paint("996435",.08f,49),P(x+.41f,.024f,z-.32f),P(.092f,.009f,.042f)).localEulerAngles=P(0,i*37,6);
  }
  void Kiosk(float x,float z,bool entry){
   var t=Group(p,"Pavilion",P(x,0,z));var accent=entry?red:blue;
   Shadow(t,0,.017f,0,10,7);
   BoothDetails(t,entry);Glazing(t,entry);
   Box(t,iv,0,1.65f,0,6,3.3f,4);Box(t,accent,0,.44f,0,6.04f,.82f,4.04f);
   Box(t,accent,0,3.33f,0,6.42f,.18f,4.41f);
   Box(t,glass,0,1.6f,-2.044f,5.47f,1.27f,.09f);
   for(int i=-3;i<=3;i++)Box(t,iv,i*.87f,1.6f,-2.1f,.058f,1.31f,.05f);
   if(entry){
    Box(t,iron,0,1.19f,-2.152f,2.57f,2.38f,.14f);
    for(int s=-1;s<=1;s+=2){
     Box(t,glass,s*.62f,1.21f,-2.24f,1.15f,2.25f,.09f);
     Box(t,iv,s*.62f,.88f,-2.3f,1.19f,.098f,.036f);
     Box(t,gold,s*.14f,1.05f,-2.36f,.05f,.53f,.074f);
    }
    Word(t,"8 F",P(0,.581f,-2.31f),.26f);
   }else Box(t,red,0,.93f,-2.21f,5.65f,.083f,.45f);
   for(int j=-7;j<=7;j++){
    var m=Paint(j%2==0?(entry?"D54534":"247C94"):"FFF2CD",.12f,51);
    bool torn=entry?j==5||j==-6:j==2||j==3||j==-4;
    var awning=torn?Seasonal(t,false):t;
    if(torn){
     var flap=Seasonal(t,true);
     Box(flap,m,j*.42f,2.77f,-2.24f,.405f,.052f,.58f).localEulerAngles=P(-17,0);
     for(int k=-3;k<=3;k++){
      float len=.19f+.41f*Abs(Sin(k*11+j));
      Box(flap,m,j*.42f+k*.058f,2.69f-len*.45f,-2.5f-len*.19f,.058f,len,.022f).localEulerAngles=P(21,0,k*2);
     }
    }
    ClothEdge(awning,m,j);
   }
   Box(t,iv,0,3.68f,-1.87f,5.82f,1.01f,.21f);
   Box(t,Paint(entry?"B03726":"1F6476",.2f,52),0,3.68f,-2,5.7f,.89f,.065f);
   Word(t,entry?"↓  8階   ゲームコーナー":"のりもの きっぷ",P(0,3.68f,-2.05f),.382f);
  }
  Kiosk(6.5f,10,true);Kiosk(-6,7,false);
  var hub=P(-5,8.7f,18);
  Shadow(p,-5,.015f,18,19,11);
  Box(p,green,-5,.4f,18,15,.8f,6);
  Box(p,iv,-5,.83f,18,15.2f,.09f,6.1f);
  for(int s=-1;s<=1;s+=2)for(int k=-1;k<=1;k+=2){
   Box(p,red,-5+s*1.83f,4.64f,18+2*k,.36f,9.12f,.36f).localEulerAngles=P(0,0,s*24);
  }
  Cyl(p,iron,-5,8.7f,18,.32f,4.52f,true);
  rotor=Group(roofRoot,"Wheel",hub);still=rotor;
  for(int i=0;i<24;i++){
   float a=i*15*Deg2Rad;
   V r=P(Cos(a),Sin(a)),mid=P(Cos(a+PI/24),Sin(a+PI/24));
   for(int k=-1;k<=1;k+=2){
    var side=Group(rotor,"Truss",V.forward*k*1.03f);
    for(int b=0;b<2;b++){
     float radius=6.45f-b*.62f;
     Box(side,b==0?red:iv,mid.x*radius,mid.y*radius,0,.117f,radius*.265f,.126f).localEulerAngles=P(0,0,i*15+7.5f);
    }
    Box(side,iv,r.x*3.26f,r.y*3.26f,0,6.52f,.079f,.086f).localEulerAngles=P(0,0,i*15);
    Box(side,gold,mid.x*6.18f,mid.y*6.18f,0,.06f,1.81f,.071f).localEulerAngles=P(0,0,i*15+7.5f+(i%2==0?21:-21));
   }
   if(i%2!=0)continue;
   Cyl(rotor,iron,r.x*6.54f,r.y*6.54f,0,.09f,2.35f,true);
   var t=gondolas[i/2]=Group(rotor,"Car",r*6.54f);var m=colors[i/2%4];
   Cyl(t,m,0,-.28f,0,.83f,.16f);Cyl(t,iv,0,-.37f,0,.79f,.065f);
   Cyl(t,glass,0,-.78f,0,.68f,.83f);Cyl(t,m,0,-1.42f,0,.75f,.56f);
   Cyl(t,iv,0,-1.19f,0,.77f,.087f);Cyl(t,iron,0,-1.72f,0,.59f,.12f);
   for(int j=0;j<8;j++)Box(t,iv,.69f*Cos(j*PI/4),-.77f,.69f*Sin(j*PI/4),.062f,.87f,.065f);
   Cyl(t,m,0,-.14f,0,.17f,.25f);
  }
  Cyl(p,red,-5,8.7f,15.67f,1.26f,.23f,true);Cyl(p,iv,-5,8.7f,15.53f,1.13f,.1f,true);
  Word(p,"八花",P(-5,8.7f,15.44f),.72f,"D74532");
  Exhibition(weathered,true);MakeWindow();RoofPost(p);AugustSet(p);still=p;roofRoot.localPosition=V.zero;BakeFixtures();still=weathered;BakeFixtures();still=renewed;BakeFixtures();Roof70();roofRoot.localPosition=P(0,34,0);still=old;roofRoot.gameObject.SetActive(false);
 }
 bool RoofBlock(V v){
  float x=v.x,z=v.z;
  if(Abs(x+2.05f)<1.05f&&Abs(z-4.26f)<.77f||Abs(Abs(x)-10.4f)<.47f&&Abs(z+1.2f)<.47f||Abs(Abs(x)-1.56f)<.37f&&Abs(z-12)<.37f)return true;
  if(Abs(x+3.98f)<.683f&&Abs(z-4.04f)<.57f)return true;
  if(!Restored&&!(trial&&Has70(0))&&Abs(x-(trial?.6f:6.74f))<2.69f&&Abs(z-21.5f)<.76f)return true;
  if(trial&&numa!=null&&Abs(x-NumaAt.x)<6.6f&&z>NumaAt.z-2.9f&&z<NumaAt.z+1.2f)return true;
  if(GardenBlock(x,z)||RoofBlock70(x,z))return true;
  float dx=x+2.89f,dz=z+2.09f;
  if(Abs(dx*.956f+dz*.292f)<1.53f&&Abs(dz*.956f-dx*.292f)<.72f)return true;
  if(Abs(x-2.52f)<1.22f&&Abs(z-4.32f)<.7f||Abs(x-10)<1.22f&&Abs(z-5.9f)<.7f)return true;
  if(Abs(x)>17.52f||z< -7.52f||z>29.52f||Abs(x+5)<7.94f&&Abs(z-18)<3.4f)return true;
  if(Abs(x-6.5f)<3.35f&&Abs(z-10)<2.68f||Abs(x+6)<3.35f&&Abs(z-7)<2.64f)return true;
  for(int i=0;i<4;i++)if(Abs(Abs(x)-12)<.68f&&Abs(z-1-i*6)<1.54f)return true;
  for(int i=0;i<5;i++)if(Abs(Abs(x)-14)<.45f&&Abs(z+2-i*7)<.45f)return true;
  return false;
 }
 bool AtStairs=>Abs(eye.x-6.5f)<2&&eye.z>5&&eye.z<8;
 void RoofVisit(bool on){
  if(d.rooftop!=on&&!proof)roofCut62=.66f;
  archive61=false;
  d.rooftop=on;if(on)HomeRoof63();roofRoot.gameObject.SetActive(on);if(!on)SyncRoof63();else roomCam.cullingMask|=1<<11;
  eye=on?P(0,7.64f,-5.6f):Spawn;yaw=on?0:StartYaw;pitch=on?-8:StartPitch;
  walkBob=0;target=0;hint="";titleClock=on?0:4;
  WalkCamera();Era();
  if(!tour){dirty=true;Save();}
 }
 bool RoofControls(float dt){
  if(!d.rooftop){
   if(d.floor!=7&&!(trial&&d.finish)||AtDesk||riding||opening!=0||!Input.GetKeyDown(KeyCode.Alpha9))return false;
   if(d.floor!=7){OpeningRoof();return true;}
   RoofVisit(true);return true;
  }
  yaw+=Input.GetAxisRaw("Mouse X")*2*d.sense;
  pitch=Clamp(pitch-Input.GetAxisRaw("Mouse Y")*2*d.sense,-88,88);
  V wish=Q.Euler(0,yaw,0)*P(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical"));
  if(wish.sqrMagnitude>.01f){walkBob+=dt*8;Move(wish.normalized*(Input.GetKey(KeyCode.LeftShift)?8:4.5f)*dt);}
  WalkCamera();
  if(AtStairs&&(Input.GetKeyDown(KeyCode.E)||Input.GetMouseButtonDown(0))){Play(bell,.5f);RoofVisit(false);}
  return true;
 }
 void RoofHUD(){
  Pad(25,24,295,53,"16463F",.94f,4);
  Txt("2026 年　 屋上遊園地",25,24,295,53,21,Paper);
  Pad(25,77,295,36,"16463F",.9f,4);Txt(Restored?"13:00　復元された屋上":"13:00　夏休み最後の日",25,77,295,36,16,Sun);
  if(movie)return;if(!tour)Roof63Hud();
  Pad(W/2-270,H-74,540,48,"16463F",.92f,5);
  if(Restored){Pad(W/2-151,H-179,302,37,"8B3526",.93f,4);Txt("F　赤い観覧車に乗る",W/2-151,H-179,302,37,18,Paper);}
  Txt(AtStairs?"E  ／  クリック　　8階へ降りる":tour?"WASD  歩く　 V  展望　 赤いひさしから 8階へ":"WASD  で歩く　　赤いひさしの入口から 8階へ",W/2-270,H-74,540,48,19,Sun);
 }
 void RoofTick(float dt){SummerTick(dt);roofCut62=Max(0,roofCut62-dt);
  if(!d.rooftop||paused||menu!=Page.None)return;
  wheelAngle=Restored?Repeat(wheelAngle+dt*5,360):0;
  rotor.localRotation=Q.Euler(0,0,wheelAngle);
  foreach(var car in gondolas)car.localRotation=Q.Euler(0,0,-wheelAngle);
 }
}
