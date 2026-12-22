using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 static readonly V bingoPos=P(-2.6f,0,.22f);
 Transform handle;
 MeshRenderer[] bulbs=new MeshRenderer[16];
 static readonly string[] dyes={"EC3926","237EEF","FFC022","26C985","A457E9"};
 void BuildBingo(){
  var p=Group(world,"八花 スマートボール",bingoPos);
  var cream=Paint("FFE1A0",.45f,12);var lacquer=Paint("A62A19",.65f,12);
  for(int j=0;j<16;j++)bulbs[j]=Ball(p,brass,(j%8-3.5f)*.218f,j<8?2.746f:2.444f,-1.108f,.022f).GetComponent<MeshRenderer>();
  var bed=Group(p,"傾斜盤");
  Round(bed,lacquer,0,1.29f,-.437f,1.731f,1.60f,.23f,.05f);
  for(int s=-1;s<=1;s+=2){
   Box(bed,cream,.805f*s,1.29f,-.59f,.115f,1.57f,.153f);
   Box(bed,brass,.856f*s,1.29f,-.67f,.014f,1.56f,.022f);
   Box(bed,navy,.795f*s,1.36f,-.671f,.082f,1.31f,.012f);
   for(int k=0;k<15;k++){
    if(s>0)Ball(bed,Paint("FFF6DD",.69f,12),.795f,.76f+k*.079f,-.703f,.036f);
    else lamps47[k]=Ball(bed,brass,-.795f,.76f+k*.079f,-.694f,.027f).GetComponent<MeshRenderer>();
   }

  }
  handle=Group(bed,"発射レバー",P(.79f,.56f,-.661f));
  Cyl(handle,chrome,0,.047f,0,.022f,.13f);
  Ball(handle,Paint("DA231B",.86f,9),0,.112f,0,.063f);

  BuildDrop(bed);
  Effects47(bed);Setup48(bed);Install57(bed);FloorBoard59(bed);MakeReturn60(p);
  RefreshBingo();
 }
 Transform falling,wheelFace,wheelDisk;
 MeshRenderer ballPaint;
 void BuildDrop(Transform p){
  MakePinBoard(p);
  falling=Group(p,"Smart ball");
  ballPaint=Ball(falling,milk,0,0,0,.039f).GetComponent<MeshRenderer>();
  
  falling.gameObject.SetActive(false);
  wheelFace=Group(p,"Medal roulette",P(0,1.405f,-.8f));
  Cyl(wheelFace,brass,0,0,0,.509f,.05f,true);
  wheelDisk=Group(wheelFace,"Eight prizes");
  Cyl(wheelDisk,Paint("182D42",.42f,12),0,0,-.035f,.48f,.03f,true);
  for(int k=0;k<8;k++){
   var socket=Group(wheelDisk,"Multiplier");
   socket.localRotation=Q.Euler(0,0,-45*k);
   Cyl(socket,Paint(k==7?"D79B21":k%2==0?"186257":"B53729"),0,.333f,-.064f,.127f,.033f,true);
   Word(socket,"×"+multipliers[k],P(0,.333f,-.088f),.091f);
  }
  Cyl(wheelFace,peach,0,0,-.102f,.167f,.035f,true);
  Word(wheelFace,"★",P(0,0,-.125f),.164f,"FFDC79");
  Word(wheelFace,"▼",P(0,.492f,-.138f),.125f,"FFDD52");
  wheelFace.gameObject.SetActive(false);
 }
 void BoardMotion(){
  PinDisplay();Update47();
  bool drop=d.hole!=0;
  wheelFace.gameObject.SetActive(spinning&&ShowSpin49&&d.motion>.19f||Carnival&&d.clock48==0&&winTime>.73f&&!drop);
  float ease=spinning?1-Pow(1-d.motion,3):1;
  wheelDisk.localRotation=Q.Euler(0,0,(1080+45*d.stopSlot)*ease);
  for(int i=0;i<16;i++)bulbs[i].sharedMaterial=winTime>.4f||eventLife46>.2f&&award46>=0||(i+(int)(Time.unscaledTime*(spinning?18:5)))%3==0?
    Paint("BF5924",.84f):Paint("FFD477",.8f,9);
  Draw48();Motion57();CardLights59();Follow59();
 }
 void RefreshBingo(){shine47=0;eventLife46=0;square46=award46=-1;}
}
