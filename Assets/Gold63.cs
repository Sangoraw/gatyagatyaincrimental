using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// One capsule in every thirty is a golden one. It looks like any other in the basket; the shell turns while it is being pulled.
public partial class PeelStudio {
 const int GoldTimes63=10;int GoldEvery63=>30-2*(d.up63!=null&&d.up63.Length>8?d.up63[8]:0);const string GoldInk63="F4B52E";
 readonly bool[] goldCup63=new bool[11];readonly float[] goldTurn63=new float[11];bool goldOpen63;float goldAge63=99,goldShow63=99;
 // exactly one in each thirty, at a place nobody can count to; the first comes early so that everybody learns of it
 bool GoldAt63(int number){
  if(number<1)return false;if(d.salt63==0)d.salt63=1+(int)(UnityEngine.Random.value*1000000);
  int block=(number-1)/GoldEvery63,at=(number-1)%GoldEvery63;uint h=unchecked((uint)(d.salt63*7919+block*104729));h^=h>>13;h=unchecked(h*2654435761u);h^=h>>16;
  return at==(block==0?8+(int)(h%9):(int)(h%GoldEvery63));
 }
 int Opened63=>d.done-Skip63;
 // while the capsules stand on the tray they are not opened yet
 void Look63Gold(){if(prize>=0)return;for(int i=0;i<11;i++)goldCup63[i]=d.motion63>0&&i<laidOut&&GoldAt63(Opened63+i+1);}
 float Gold63Turn(int i,float pull){
  if(!goldCup63[i]){goldTurn63[i]=0;return 0;}
  float was=goldTurn63[i],now=prize>=0?1:Smooth((pull-.34f)/.10f);goldTurn63[i]=now;
  if(was<=.02f&&now>.02f&&prize<0){goldShow63=0;kick63=.8f;hitV63-=1.2f;Pitch63(sparkle,.9f,.8f);Open63Voice("reach2",.7f,1.12f);}
  return now;
 }
 void Gold63Dye(int i,float turn){
  if(!goldCup63[i]&&!goldDyed63[i])return;goldDyed63[i]=goldCup63[i];
  Color own=C(colors[Clamp(i<HiddenBatch||i-HiddenBatch<d.bag.Count?ShownColor(i):0,0,5)]),c=Color.Lerp(own,C(GoldInk63),turn);
  Material shell=i==0?selectedPlastic:cups[i-1]?.tint,inner=i==0?selectedInside:cups[i-1]?.inside;
  if(shell)shell.SetColor("_Tint",c);if(inner)inner.SetColor("_Tint",c*.59f+Color.black*.41f);
 }
 readonly bool[] goldDyed63=new bool[11];
 void Gold63Hud(){
  if(goldOpen63&&goldAge63<2.2f&&prize>=0&&(jackpot63<0||jackpot63>7.4f)){
   float a=goldAge63,s=1+1.2f*Exp(-a*13),fade=Clamp01((a-1.8f)/.4f);if(fade<1){float gy=rush67?H*.385f:H*.13f;Swell63("金のカプセル！",W/2+3,gy+4,46*s*(1-fade),54,"5A2608");Swell63("金のカプセル！",W/2,gy,46*s*(1-fade),54,"FFE45A");}
  }else if(prize<0&&goldShow63<1.6f){float a=goldShow63,s=1+.8f*Exp(-a*14);Swell63("おや……？",W/2+3,H*.17f+3,34*s,54,"5A2608");Swell63("おや……？",W/2,H*.17f,34*s,54,"FFF0B0");}
 }
}
