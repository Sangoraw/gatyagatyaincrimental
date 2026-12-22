using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio {
 static readonly string[] times62={"10:00","06:00","04:30","21:00","19:30","18:00","16:30","15:00","13:00"};
 static readonly string[] scenes62={"夏の朝","朝日と始発電車","夜明け前の朝もや","街の灯り","夏祭りの夜","雨上がりの虹","夕立","夏の午後","入道雲"};
 int weather62=7;
 float roofCut62;
 int phase62=>d.rooftop?8:Clamp(RoundToInt(deckY*.25f),0,7);
 float Veil62=>riding?1-Smooth((Abs(rideTime-1.99f)-.04f)/.49f):0;
 Transform rain62;
 void Atmosphere62(bool archive){
  int now=phase62;
  weather62=archive?d.floor:now;
  if(!rain62){
   var material=new Material(Resources.Load<Shader>("Showers62"));
   rain62=Form(world,quad,material,P(-17.82f,1.98f,11),P(36,3.94f,1),"夕立");
   rain62.localEulerAngles=P(0,90,0);
   Shader.SetGlobalTexture("_Matsuri62",riverViews[4]);
  }
  if(rain62.gameObject.activeSelf!=(weather62==6))rain62.gameObject.SetActive(weather62==6);
  SetRiverView(archive?d.floor:7);
  Shader.SetGlobalFloat("_Summer62",archive?-1:now);
  Shader.SetGlobalFloat("_Cross62",Veil62);
  Shader.SetGlobalFloat("_RiverEra",weather62);
  if(!archive){
   Shader.SetGlobalFloat("_FestivalView",now==4?1:0);
   Shader.SetGlobalFloat("_RiverScale",now==4?1.62f:1);
   Shader.SetGlobalFloat("_RiverShift",now==4?.028f:0);
   Shader.SetGlobalFloat("_LowWindow",now==4?.178f:now==8?.043f:-.013f*(7-now));
  }
  float t=Repeat(townTime+3,11);
  float flash=now==6?Exp(-7*t):now==4?Exp(-3*Repeat(townTime+.5f,4.5f)):0;
  Shader.SetGlobalFloat("_Flash62",flash);
 }
 readonly Transform[] walkers62=new Transform[9],shoes62=new Transform[18];
 Transform promenade62;
 void OutsideWalk62(float t){
  if(!promenade62){
   promenade62=Group(tower,"朝の商店街");
   for(int i=0;i<walkers62.Length;i++){
    var person=walkers62[i]=SummerGuest(new[]{0,1,2,5,4,6,2,0,3}[i],promenade62);
    int leg=0;
    foreach(Transform child in person)if(child.name=="Step")shoes62[i*2+leg++]=child;
    Shadow(person,0,.013f,0,.91f,.57f);
    if(i==2||i==4||i==7){
     Box(person,cream,.264f,.667f,.072f,.153f,.308f,.33f);
     for(int s=-1;s<=1;s+=2)Box(person,brass,.264f,.848f,.072f+.09f*s,.016f,.098f,.013f);
    }
   }
  }
  bool active=weather62==0||weather62==1||weather62==3;
  if(promenade62.gameObject.activeSelf!=active)promenade62.gameObject.SetActive(active);
  if(!active)return;
  for(int i=0;i<walkers62.Length;i++){
   var person=walkers62[i];
   bool visible=weather62==0||i==2||i==3;
   if(person.gameObject.activeSelf!=visible)person.gameObject.SetActive(visible);
   if(!visible)continue;
   float dir=i<2||i>=4&&i<=6?1:-1;
   float speed=i<2?1.06f:i<4?1.31f:i<6?.94f:i==6?1.44f:1.1f;
   float offset=i<2?21+i*.51f:i==2?36:i==3?13:i<6?27+.49f*(i-4):i==6?3:46+.42f*(i-7);
   float phase=t*speed*(person.localScale.y<.8f?7.9f:5.49f)+i*2;
   float z=Repeat(offset+dir*speed*t+16,64)-16;
   float x=(dir>0?-34.55f:-35.78f)+.64f*(i%2);
   person.localPosition=P(x,-.14f+.036f*Abs(Sin(phase)),z);
   person.localEulerAngles=P(0,dir>0?0:180,1.5f*Cos(phase));
   for(int s=0;s<2;s++)shoes62[2*i+s].localEulerAngles=P((s==0?1:-1)*18*Sin(phase),0,0);
  }
 }
 void Crossing62(){
  float v=Veil62;
  if(v<=0)return;
  Pad(0,0,W,H,"FFF6DC",.965f*v,0);
  if(v>.48f){
   int f=d.floor+direction;
   Txt((f+1)+"階　"+times62[f]+"　"+scenes62[f],W/2-304,H*.5f-28,608,56,27,"634A39");
  }
 }
}