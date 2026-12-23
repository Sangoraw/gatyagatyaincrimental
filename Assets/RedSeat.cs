using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio {
 bool aboard;
 float orbit,oldYaw,oldPitch;
 V returnSpot;
 Transform insideCar;
 void MakeWindow(){
  insideCar=Group(roofRoot,"Seat 1");
  var red=Paint("B33121",.56f);
  for(int s=-1;s<=1;s+=2){
   Cyl(insideCar,cream,.597f*s,.044f,-.653f,.026f,1.11f);
   Box(insideCar,chrome,.597f*s,.044f,-.676f,.013f,.98f,.014f);
  }
  Round(insideCar,red,0,-.59f,-.69f,2.14f,.382f,.15f,.055f);
  Round(insideCar,cream,0,-.393f,-.68f,2.18f,.075f,.166f,.041f);
  Box(insideCar,red,0,.634f,-.69f,2.16f,.255f,.21f);
  for(int i=-4;i<=4;i++)if(Abs(i)>1)Cyl(insideCar,chrome,.184f*i,-.476f,-.611f,.013f,.009f,true);
  Word(insideCar,"八 花　 1 号 車",P(0,-.478f,-.608f),.057f,"FFFFE0",180);
  insideCar.gameObject.SetActive(false);
 }
 void BoardWheel(){
  returnSpot=eye;oldYaw=yaw;oldPitch=pitch;aboard=true;
  orbit=0;yaw=180;pitch=8;
  gondolas[0].gameObject.SetActive(false);insideCar.gameObject.SetActive(true);
  WheelView(0);Play(bell,.37f);
 }
 void WheelView(float dt){
  orbit=Min(1,orbit+dt/36f);
  wheelAngle=270+360*(orbit-.8f*Sin(orbit*PI*2)/(PI*2));
  rotor.localRotation=Quaternion.Euler(0,0,wheelAngle);
  foreach(var car in gondolas)car.localRotation=Quaternion.Euler(0,0,-wheelAngle);
  eye=gondolas[0].position+P(0,-.75f,-1.28f);
  insideCar.position=eye;
  walkBob=0;WalkCamera();
 }
 void StepOff(){
  aboard=false;insideCar.gameObject.SetActive(false);gondolas[0].gameObject.SetActive(true);
  eye=returnSpot;pitch=oldPitch;yaw=oldYaw;WalkCamera();
  Play(tap,.45f);
 }
 bool CabinInput(float dt){
  if(!d.rooftop||!Restored||paused||menu!=Page.None||album||letter>=0)return false;
  bool trigger=Input.GetKeyDown(KeyCode.F);
  if(!aboard){if(!trigger)return false;BoardWheel();return true;}
  if(trigger||Input.GetKeyDown(KeyCode.Escape)){StepOff();return true;}
  yaw=Clamp(yaw+Input.GetAxisRaw("Mouse X")*1.4f,149,211);
  pitch=Clamp(pitch-Input.GetAxisRaw("Mouse Y")*1.4f,-17,27);
  TownTick(dt);SummerTick(dt);WheelView(dt);
  if(orbit>=1){StepOff();if(tour||d.finish)TurnLetter(1);}
  return true;
 }
 void CabinHUD(){
  if(clean)return;
  Pad(W/2-253,H-78,506,48,"153F3A",.91f,5);
  Txt(orbit<.3f?"１号車　　マウスで見回す　　F で降りる":orbit<.69f?"「あの赤い屋根、うち。白いの、あなたんち」":"あと少しで、一周。　　F で降りる",W/2-253,H-78,506,48,18,Paper);
 }
}
