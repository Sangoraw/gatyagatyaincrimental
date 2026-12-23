using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// From the 4th floor down some trays are shut tight: the lid creaks, slips back twice and lets a few coins out,
// and the third pull opens everything at once for five times the coins.
public partial class PeelStudio {
 const int ToughFrom68=3,ToughEvery68=13,ToughTimes68=5,ToughPulls68=2;
 int tough68;bool toughOn68,toughOpen68;float toughAge68=99;
 // one tray in thirteen; where it stands is settled beforehand, so leaving the counter does not change it
 bool ToughAt68(int tray){
  if(!trial||tour||d.motion63==0||d.floor>ToughFrom68||rush67||tray<1)return false;if(d.salt63==0)d.salt63=1+(int)(UnityEngine.Random.value*1000000);
  int block=tray/ToughEvery68;uint h=unchecked((uint)(d.salt63*6151+block*50331653));h^=h>>13;h=unchecked(h*2654435761u);h^=h>>16;return tray%ToughEvery68==(int)(h%ToughEvery68);
 }
 void ToughStart68(){toughOn68=ToughAt68(d.opens63);tough68=ToughAt68(d.opens63)?ToughPulls68:0;toughOpen68=false;}
 // true while the lid still holds
 bool ToughHolds68(float target){
  if(tough68<1||!ToughAt68(d.opens63)||target<Unlatch-.03f)return false;
  tough68--;toughAge68=0;age=CatchPoint;tooth=-1;recentPull=0;dragging=false;slip=1;secondSlip=1;
  int leak=tough68==1?5:12;V at=stage.TransformPoint(P(0,.12f,0));for(int k=0;k<leak;k++)Spill63(at,.7f,1);
  kick63=1.1f;hitV63-=2.4f;shake63=Max(shake63,tough68==1?.5f:.9f);
  Open63Voice("creak",tough68==1?.8f:1f,tough68==1?1:1.22f);Pitch63(tableHit,.55f,tough68==1?.8f:.95f);Pitch63(chink[1],.5f,1.1f);return true;
 }
 void Tough68Hud(){
  if(prize<0&&ToughAt68(d.opens63)&&toughAge68<1.5f&&state==Step.Reveal){
   float a=toughAge68,s=1+.55f*Exp(-a*13);string say=tough68==1?"かたい……！　もう一回！":"ミシッ……　あと少し！";
   Swell63(say,W/2+3,H*.17f+3,36*s,60,"5A2608");Swell63(say,W/2,H*.17f,36*s,60,tough68==1?"FFF0B0":"FFB23A");
  }else if(toughOpen68&&prize>=0&&goldAge63<1.9f&&!goldOpen63&&(jackpot63<0||jackpot63>7.4f)){
   float a=goldAge63,s=1+1.3f*Exp(-a*13),fade=Clamp01((a-1.5f)/.4f);if(fade<1){Swell63("大あふれ！　×"+ToughTimes68,W/2+3,H*.13f+4,48*s*(1-fade),56,"5A2608");Swell63("大あふれ！　×"+ToughTimes68,W/2,H*.13f,48*s*(1-fade),56,"FFE45A");}
  }
 }
}
