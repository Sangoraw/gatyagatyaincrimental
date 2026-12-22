using UnityEngine;
using static UnityEngine.Mathf;
public partial class PeelStudio {
 static readonly int[] value47={5,5,1,3,3};
 readonly MeshRenderer[] lamps47=new MeshRenderer[15];
 readonly Transform[] tray47=new Transform[18],rays47=new Transform[12],coins47=new Transform[24];
 readonly Transform[] tags47=new Transform[5];
 Transform burst47,ring47,drain47;
 Material on47,off47;

 int paid47,shine47;
 readonly Transform[] confetti47=new Transform[32];
 void Effects47(Transform p){
  on47=Paint("FFE88F",.72f,9);off47=Paint("A23F16",.48f,12);
  Round(p,brass,0,.616f,-.584f,1.5f,.179f,.151f,.029f);
  Round(p,navy,0,.62f,-.658f,1.43f,.124f,.03f,.036f);
  Box(p,chrome,0,.558f,-.699f,1.43f,.012f,.072f);
  for(int i=0;i<tray47.Length;i++)tray47[i]=Ball(p,Paint("FFFADE",.82f,12),0,0,0,.037f);
  burst47=Group(p,"入賞");
  ring47=Group(burst47,"波紋");
  Hoop(ring47,on47,Vector3.zero,.073f,.004f);
  for(int i=0;i<12;i++)rays47[i]=Box(burst47,i%2==0?on47:Paint("FFF7CD",.7f,9),0,0,0,.009f,.048f,.008f);
  for(int i=0;i<5;i++){
   var t=tags47[i]=Group(burst47,"賞球");
   Round(t,Paint("9C2116",.45f,12),0,0,0,.245f,.118f,.012f,.044f);
   Word(t,"＋"+value47[i],P(0,.003f,-.013f),.11f,"FFF5A9");
  }
  drain47=Ball(p,milk,0,0,0,.04f);
  for(int i=0;i<coins47.Length;i++){
   var t=coins47[i]=Group(p,"メダル");
   Cyl(t,Paint("F3AE2A",.74f,9),0,0,0,.047f,.012f,true);
   Hoop(t,brass,P(0,0,-.008f),.038f,.004f);
   Word(t,"★",P(0,0,-.012f),.055f,"AD5417");
   t.gameObject.SetActive(false);
  }
  for(int i=0;i<32;i++)confetti47[i]=Box(p,Paint(i%3==0?"FFDE62":dyes[i%5],.6f,9),0,0,0,.018f,.049f,.005f);
  Update47();
 }
 void Update47(){
  float a=1-eventLife46/.58f;
  bool hit=!Carnival&&winTime<=0&&award46>=0&&eventLife46>0;
  for(int i=0;i<15;i++){
   bool lit=hit&&Abs(i-a*18)<3||spinning&&(i+FloorToInt(d.motion*32))%4<2||winTime>.44f;
   lamps47[i].sharedMaterial=lit?on47:off47;
  }
  int count=Min(18,queued);
  for(int i=0;i<tray47.Length;i++){
   var t=tray47[i];t.gameObject.SetActive(i<count);
   if(i<count)t.localPosition=P(.645f-i*.076f-(d.hole==Moving46?.07f*Exp(-d.pinSteps*.055f):0),.61f,-.713f);
  }
  burst47.gameObject.SetActive(hit);drain47.gameObject.SetActive(hit&&a<.36f);
  if(hit){
   var c=cups46[award46];
   burst47.localPosition=P(c.x,c.y,-.787f);
   drain47.localPosition=P(c.x,c.y+.015f,-.725f+.09f*a);
   drain47.localScale=Vector3.one*.087f*Max(0,1-a/.36f);
   ring47.localScale=Vector3.one*(1+1.8f*a);ring47.gameObject.SetActive(a<.52f);
   for(int i=0;i<12;i++){
    float angle=i*30*Deg2Rad;
    rays47[i].localPosition=P(Sin(angle),Cos(angle),0)*(.09f+.18f*a);
    rays47[i].localRotation=Quaternion.Euler(0,0,-30*i);
    rays47[i].localScale=P(.009f,.06f,.009f)*Max(0,1-a*1.3f);
   }
   for(int i=0;i<5;i++)tags47[i].gameObject.SetActive(i==award46);
   var tag=tags47[award46];
   tag.localPosition=P(0,.10f+.145f*a,-.018f);
   tag.localScale=Vector3.one*Min(1+Sin(a*PI)*.18f,Min(a*12,(1-a)*8));
  }
  for(int i=0;i<32;i++){
   var t=confetti47[i];
   float u=(1.1f-winTime)*1.13f-(i%5)*.052f;
   bool live=winTime>0&&u>0&&u<1;
   t.gameObject.SetActive(live);if(!live)continue;
   float x=.7f+(.38f-(i%7)*.108f)*u;
   t.localPosition=P(i%2==0?x:-x,.88f+u*(2.6f+.08f*(i%11))-3.54f*u*u,-.94f);
   t.localRotation=Quaternion.Euler(480*u+11*i,200*u,710*u+i*85);
  }
  for(int i=0;i<coins47.Length;i++){
   var t=coins47[i];float u=(1.1f-winTime)*1.22f-(i%6)*.065f;
   bool live=winTime>0&&(!Carnival||d.clock48<70)&&u>=0&&u<1&&i<paid47;
   t.gameObject.SetActive(live);if(!live)continue;
   float vx=(i%2==0?1:-1)*(.22f+.56f*((i*37)%23)/23f);
   t.localPosition=P(vx*Sin(2.16f*u),1.38f+u*(1.33f+.18f*(i%5))-2.88f*u*u,-1.06f-.014f*(i%5));
   t.localRotation=Quaternion.Euler(0,720*u+i*36,330*u);
   t.localScale=Vector3.one*Min(1,Min(u*12,(1-u)*9));
  }
 }
}