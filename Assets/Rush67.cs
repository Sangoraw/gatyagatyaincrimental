using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// タイムサービス: every so many capsules a hand bell rings at the counter. For a few seconds the capsules come down from
// the top of the heap in whole rows; keep the button down and wave, and row after row flies open and shut again. The first one is a small affair - four at a
// time for six seconds, two strokes of the bell -; まとめ開封 and its own upgrade make it longer, wider and louder.
public partial class PeelStudio {
 bool rush67,rushSaid67,rushOut67;float rushLeft67,rushAge67=99,rushOver67=99,rushWave67,rushRing67;int rushCount67,rushCoin67,rushRounds67,rushBells67;Transform rushRays67;Material rushRayMat67;
 int RushNeed67=>d.rushes67==0?15:RoundToInt(Min(d.floor==7?40:d.floor==6?75:d.floor==5?110:150,22+6*d.rushes67)*(Core63(4)>0?.6f:1));
 float RushTime67=>6+d.up63[6];
 int RushRow67=>RushRowAt67(d.up63[6]);
 int RushRowAt67(int level)=>Min(11,4+d.up63[4]+(Core63(6)>0?1:0)+level/2);
 // 0 for the first ones, 1 once the rows are ten wide
 float RushHeat67=>Clamp01((RushRow67-4)/6f);
 string RushText67(int level)=>RushRowAt67(level)+" 個ずつ "+(6+level)+" 秒";
 bool RushReady67=>d.motion63>0&&!rush67&&d.rush67>=RushNeed67&&Needed+d.bag.Count>=8;
 void RushMake67(){
  rushRayMat67=new Material(Paint("FFD978",0,4,.5f));rushRayMat67.SetFloat("_Sides",0);
  rushRays67=Form(transform,rays63[0].GetComponent<MeshFilter>().sharedMesh,rushRayMat67,P(0,.1f,2.6f),V.one*6,"Rush rays");rushRays67.gameObject.SetActive(false);
 }
 // the ones on top of the heap come first, so the heap shrinks from its peak
 bool RushFill67(){
  int want=Min(RushRow67-d.bag.Count,Needed);
  if(want>0&&d.pending==0){
   if(pileDirty)BuildPile();int id=-1;float high=-99;for(int i=0;i<exposed.Count;i++){float y=Visible(exposed[i]).y;if(y>high){high=y;id=i;}}
   if(id>=0){
    Orb pick=exposed[id];BeginFall50();V centre=Current58(pick.col,pick.key/Cells);
    for(int j=0;j<want&&Piled>0;j++){int col=pick.col,layer=pick.key/Cells;if(j>0)Near58(centre,out col,out layer);if(col<0)break;d.bag.Add(d.stack[col][layer]-'0');Remove58(col,layer);}
    dirty=pileDirty=true;
   }
  }
  return d.bag.Count>0;
 }
 // called between two rounds, while nothing stands on the tray
 void Between67(){
  if(rush67){if(rushLeft67<=0||!RushFill67())RushEnd67();return;}
  if(RushReady67&&(jackpot63<0||jackpot63>7.4f)&&reach63<2)RushStart67();
 }
 void RushStart67(){
  d.rush67=0;rush67=true;rushAge67=0;rushLeft67=RushTime67;rushCount67=rushCoin67=rushRounds67=0;rushWave67=0;rushBells67=3+RoundToInt(4*RushHeat67);rushRing67=0;gain63=0;gainPops63=0;gainAge63=99;
  RushFill67();dirty=true;if(RushHeat67>.3f)Pitch63(grandChime,.35f*RushHeat67,1.5f);
 }
 void RushEnd67(){
  rush67=false;d.rush67=0;rushOver67=0;rushOut67=Needed==0&&d.bag.Count==0;d.rushes67++;d.rushBest67=Max(d.rushBest67,rushCount67);dirty=true;
  float loud=.55f+.45f*RushHeat67;Pitch63(bell,.8f*loud,1);Pitch63(sparkle,.8f*loud,1);Open63Voice("coins",.9f*loud,1);if(RushHeat67>.3f)Open63Voice("omake",.8f*loud,1);StartSweep63();
 }
 // getting up half way keeps what is left of it
 void RushDrop67(){if(!rush67)return;rush67=false;d.rush67=RushRest67;rushOver67=99;}
 // kept in the save all the while, so quitting in the middle of it costs nothing
 int RushRest67=>Clamp(RoundToInt(RushNeed67*Clamp01(rushLeft67/RushTime67)),0,RushNeed67);
 float RushEnter67(){return rushAge67<.05f?-1.0f:rushOver67<.05f?-2.0f:rush67?-.02f:-.13f;}
 void RushTick67(float dt){
  rushAge67+=dt;rushOver67+=dt;rushWave67*=Exp(-dt*7);
  if(rush67&&rushAge67>1.0f)rushLeft67-=dt;if(rush67)d.rush67=RushRest67;
  if(rushBells67>0){rushRing67-=dt;if(rushRing67<=0){rushRing67=.105f;rushBells67--;Pitch63(bell,.62f,rushBells67%2==0?1.62f:1.44f);}}
  float want=rush67&&!d.calm63?1:rushOver67<1.6f&&!d.calm63?1-rushOver67/1.6f:0;
  bool on=want>.01f&&AtDesk;if(rushRays67.gameObject.activeSelf!=on)rushRays67.gameObject.SetActive(on);
  if(on){rushRays67.localEulerAngles=P(0,0,Time.time*26);float beat=1+.05f*Sin(rushAge67*9)+.10f*Clamp01(rushWave67);rushRays67.localScale=V.one*(4.6f+2.6f*RushHeat67)*beat*Smooth(Clamp01(rushAge67/.4f));var c=C("FFC25A");c.a=(.10f+.24f*RushHeat67)*want;rushRayMat67.SetColor("_Tint",c);}
 }
 // hold and wave: the same movement opens a row and shuts it
 void RushHand67(float dt,bool held,float move){
  dragging=held;if(held)rushWave67=Min(1.5f,rushWave67+move*4);
  if(held)Strain((state==Step.Open?0:age)+dt*Speed*1.55f+move*3.4f);
 }
 void RushLids67(float dt,bool held){
  if(!held)return;autoWait64-=dt*(1+1.2f*Clamp01(rushWave67));
  for(int k=0;k<3&&autoWait64<=0;k++){int n=Next64;if(n<0){autoWait64=0;break;}Take64(n,0);autoWait64+=.042f;}
  grab64=-1;
 }
 void Rush67Hud(){
  bool board=jackpot63>.9f&&jackpot63<7.4f;if(board)return;
  if(rush67){
   float a=rushAge67,heat=RushHeat67,big=.62f+.38f*heat,warn=rushLeft67<3?.5f+.5f*Sin(rushLeft67*18):0,slide=Smooth(a/.22f);
   Pad(0,0,W,78*slide,"C4281C",.96f,0);Pad(0,74*slide,W,4,"FFD978",slide,0);
   for(int i=0;i<33;i++){if(heat<.3f&&i%4!=0||heat<.6f&&i%2!=0)continue;bool lit=(i+(int)(a*(4+5*heat)))%3==0;Pad(i*W/32f-8,70*slide-2,14,14,lit?"FFF3B0":"E8883A",slide,7);}
   Txt("タイムサービス",26,8,330,54,31,"FFF0B8",true);
   float bar=Clamp01(rushLeft67/RushTime67);Pad(362,25,W-362-300,24,"5A120C",1,12);Pad(365,28,Max(8,(W-368-300)*bar),18,warn>.5f?"FFFFFF":"FFCB33",1,9);
   Txt(rushCount67+" 個",W-286,8,250,54,33,Paper);
   if(a<1.15f){float s=(1+1.5f*heat*Exp(-a*11))*big,o=Clamp01((a-.85f)/.3f);if(o<1){float X=W/2-W*1.1f*o*o,Yb=H*.34f;Pad(-W*1.1f*o*o,Yb+75-75*big,W,150*big*Smooth(a/.12f),"C4281C",.93f,0);Swell63("タイムサービス！",X+5,Yb+78,84*s,84,"5A120C");Swell63("タイムサービス！",X,Yb+72,84*s,84,"FFF0B8");}}
   else if(d.rushes67<3&&rushRounds67<2||!dragging&&prize<0&&enter63>.8f){float b=6*Sin(Time.time*15);PatchAt(ticketBlue,new Rect(W/2-270+b,H-88,540,62));Txt("押したまま、ぶんぶん振る！",W/2-262+b,H-84,524,52,28,Sun);}
  }else if(rushOver67<2.5f){
   float a=rushOver67,o=Clamp01((a-2.1f)/.4f),s=(1+.9f*RushHeat67*Exp(-a*10))*(.7f+.3f*RushHeat67);
   Pad(0,H*.26f,W,214*Smooth(a/.12f)*(1-o),"C4281C",.93f,0);if(o<.5f){
    Txt(rushOut67?"売 り 切 れ ！":"タイムサービス　終了",0,H*.26f+8,W,50,30,"FFF0B8");
    int coin=RoundToInt(rushCoin67*Smooth(Clamp01(a/.8f)));Swell63("+"+Coin68(coin),W/2+4,H*.26f+104,82*s,82,"5A120C");Swell63("+"+Coin68(coin),W/2,H*.26f+99,82*s,82,"FFE45A");
    Txt(rushCount67+" 個　開封！",0,H*.26f+152,W,46,25,Paper);}
  }else if(!(memory63>=0&&prize>=0&&W<1200))RushGauge67(20,108,330);
 }
 void RushGauge67(float x,float y,float w){
  if(!trial||d.motion63==0||d.opens63<3||d.rooftop||Needed==0)return;int left=RushNeed67-d.rush67;float u=Clamp01((float)d.rush67/RushNeed67);
  Pad(x,y,w,36,"7A1A12",.92f,9);Pad(x+4,y+4,Max(6,(w-8)*u),28,left<=0?"FFB62E":"D8432E",1,7);
  Txt(left<=0?"開封台で　タイムサービス！":"タイムサービスまで　あと "+left+" 個",x+6,y,w-12,36,16,left<=0?"5A120C":Paper);
 }
}
