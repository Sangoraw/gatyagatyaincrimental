using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio{
 readonly Transform[] coaches=new Transform[5];
 readonly float[] distance30=new float[361];
 float trainPosition;
 V OvalTrack(float a)=>P(2.84f*Cos(a),0,1.31f*Sin(a));
 V RailPoint(float meters){
  meters=Repeat(meters,distance30[360]);int a=0,b=360;
  while(b-a>1){int i=(a+b)/2;if(distance30[i]<meters)a=i;else b=i;}
  return OvalTrack((a+InverseLerp(distance30[a],distance30[b],meters))*Deg2Rad);
 }
 void RunTrain(float dt){
  if(!coaches[0])return;
  trainPosition=Repeat(trainPosition+dt*.91f,distance30[360]);
  for(int i=0;i<coaches.Length;i++){
   float d0=trainPosition-.618f*i;
   V left=RailPoint(d0-.187f),right=RailPoint(d0+.187f);
   coaches[i].localPosition=(left+right)*.5f;
   coaches[i].localRotation=Quaternion.LookRotation(right-left,V.up);
  }
 }
 void MakeTrain(){
  for(int i=1;i<=360;i++)distance30[i]=distance30[i-1]+V.Distance(OvalTrack(i*Deg2Rad),OvalTrack((i-1)*Deg2Rad));
  var root=Group(tower,"Tin railway",P(27.3f,20,11));var old=still;
  for(int i=0;i<coaches.Length;i++){
   var car=coaches[i]=Group(root,"Carriage");var body=i==0?clay:green;
   Box(car,jet,0,1.054f,0,.247f,.071f,.564f);
   Box(car,body,0,1.195f,0,.28f,.239f,.542f);
   Box(car,cream,0,1.166f,0,.284f,.04f,.547f);
   Box(car,steel,0,1.333f,0,.304f,.041f,.571f);
   for(int s=-1;s<=1;s+=2){
    for(int k=-1;k<=1;k+=2){
     Cyl(car,jet,s*.104f,1.02f,k*.187f,.058f,.052f).localEulerAngles=P(0,0,90);
     Cyl(car,brass,s*.133f,1.02f,k*.187f,.032f,.012f).localEulerAngles=P(0,0,90);
    }
    for(int k=-1;k<=1;k++)Box(car,slate,s*.142f,1.25f,k*.156f,.011f,.091f,.131f);
    Box(car,slate,s*.066f,1.25f,.274f,.107f,.097f,.014f);
    if(i==0)Cyl(car,lightBox,s*.088f,1.143f,.28f,.031f,.021f,true);
   }
  }
  trainPosition=distance30[360]*.786f;RunTrain(0);
 }
 void TrackBed(){
  for(int i=0;i<128;i++){
   float a=i*PI/64;
   V mid=OvalTrack(a),t=(OvalTrack(a+.001f)-OvalTrack(a-.001f)).normalized;
   V side=V.Cross(V.up,t);
   float yaw=Atan2(t.x,t.z)*Rad2Deg;
   Detail(cube,timber,mid+V.up*.892f,P(.389f,.043f,.052f),0,yaw);
   for(int s=-1;s<=1;s+=2)Detail(cube,steel,mid+V.up*.937f+side*.104f*s,P(.032f,.053f,.167f),0,yaw);
  }
  for(int i=-2;i<=2;i++){
   float x=i*.703f;
   D(cream,x,1.102f,.067f,.613f,.449f,.537f);D(i%2==0?peach:green,x,1.36f,.067f,.697f,.093f,.638f);
   for(int j=-1;j<=1;j++)for(int s=-1;s<=1;s+=2)D(slate,x+j*.16f,1.131f,.067f+s*.275f,.111f,.173f,.024f);
   for(int s=-1;s<=1;s+=2){
    float z=s*.496f;
    Disc(timber,x+.18f,1.01f,z,.034f,.264f);
    Oval(leaf,x+.18f,1.266f,z,.136f,.241f,.132f);
   }
  }
  MakeTrain();
 }
}
