using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio {
 readonly Transform[,] covers=new Transform[8,2];
 readonly Transform[] stairDoors=new Transform[8];
 int opening,preview;
 float slide;
 int KeyLevel=>Min(7,d.rolls/2);
 int KeyNeed=>8-d.floor;
 int GateFee=>120*KeyNeed;
 int ExtraNeed=>Max(0,Goal(d.floor)+120-Count+Piled);
 bool ReadyGate=>!tour&&(d.floor>0||Last63==0&&trial&&d.bottom==0&&d.bag.Count==0&&Loose==0)&&!CanDown&&Needed==0&&opening==0;
 bool Unlatched(int f)=>f>(tour?preview:d.bottom);
 void MakeShutter(int f){
  var paint=Paint("2B665F",.43f);
  var strip=Paint("AAC1B5",.41f);
  for(int j=0;j<2;j++){
   int s=j==0?-1:1;
   Transform t=covers[f,j]=Group(tower,"Sliding partition",P(s*7.21f,4*f-.146f,11));
   Box(t,paint,-s*3.61f,0,0,7.22f,.12f,14.46f);
   for(int i=0;i<18;i++)Box(t,strip,-s*(.2f+.4f*i),.061f,0,.017f,.005f,14.4f);
   Box(t,brass,-s*7.127f,.064f,0,.134f,.036f,14.42f);
   for(int k=-1;k<=1;k+=2)Box(t,brass,-s*3.56f,.064f,k*6.86f,7.12f,.015f,.049f);
   for(int k=-6;k<=6;k++)Box(t,lemon,-s*6.719f,.084f,k,.32f,.032f,.158f).localEulerAngles=P(0,-s*35);
  }
  var door=stairDoors[f]=Group(tower,"Stair shutter",P(Lift,f*4+.013f,12.04f));
  Box(door,paint,0,0,-4.19f,2.64f,.062f,8.41f);
  for(int i=0;i<22;i++)Box(door,strip,0,.035f,-i*.389f,2.55f,.012f,.041f);
 }
 void PlaceShutter(int f,float open){
  float k=1-open;
  for(int j=0;j<2;j++){
   var cover=covers[f,j];cover.gameObject.SetActive(k>.001f);
   cover.localScale=P(Max(.001f,k),1,1);
  }
  stairDoors[f].gameObject.SetActive(k>.001f);stairDoors[f].localScale=P(1,1,Max(.001f,k));
  gates[f].gameObject.SetActive(k>.001f);
  signals[f].gameObject.SetActive(k<=.001f);
 }
 void OpenPartition(int f){
  opening=f==0?Ground68:f;slide=0;Play(tap,.65f);UpdateGates();if(trial){healAt63=eye;Play(grandChime,.8f);}
 }
 void SlideDoor(float dt){
  if(opening==0)return;
  float before=slide;slide=Min(1,slide+dt/(trial?4.6f:1.75f));
  if(FloorToInt(before*10)!=FloorToInt(slide*10))Play(tap,.09f+.1f*Sin(slide*PI));
  if(opening<Ground68)PlaceShutter(opening,Smooth(trial?slide*1.5f:slide));
  if(slide<1)return;
  int f=Healing68;opening=0;UpdateGates();Play(bell,.62f);
  if(!tour){
   d.memories|=1<<f;notice=pageIndex=f;news=4.4f;dirty=true;
   Tell((f+1)+"階"+(f==7&&!trial?"と屋上":"")+"に明かりが戻った");Save();
  }
  Era();if(trial&&!tour&&(!proof||film63)){if(AtDesk)later68=f;else StartRecall68(f);}
 }
 bool UnlockGate(bool pay){
  if(!ReadyGate||d.bottom!=d.floor)return false;
  if(pay){
   if(d.coins<GateFee||KeyLevel>=KeyNeed||ExtraNeed==0)return false;
   d.coins-=GateFee;
  }else if(KeyLevel<KeyNeed&&ExtraNeed>0)return false;
  d.bottom--;d.memories|=1<<d.floor;dirty=true;OpenPartition(d.floor);Save();return true;
 }
 void GateMenu(){
  if(trial){Result63();return;}
  float x=W/2-300,y=H/2-194;
  Pad(0,0,W,H,"122625",.48f,0);
  Pad(x,y,600,388,"133F3E",.99f,14);
  Pad(x+21,y+78,558,2,"DCBA72",1,0);
  Txt(d.floor+"階へのシャッター",x,y+11,600,60,29,Sun);
  Txt("山から "+(Count-Piled).ToString("N0")+" 個   /   目標 "+Goal(d.floor).ToString("N0")+" 個",x,y+89,600,41,21);
  Txt("所持  "+d.coins.ToString("N0")+" コイン     合鍵 Lv."+KeyLevel+"  /  必要 Lv."+KeyNeed,x,y+137,600,34,18,Mint);
  Txt("ガチャを2回まわすごとに合鍵が1レベル上がります",x,y+176,600,33,16);
  bool free=KeyLevel>=KeyNeed||ExtraNeed==0;
  Txt(Needed>0?"あと "+Needed+" 個取り出すと解錠できます":free?"無料で解錠できます":"さらに "+ExtraNeed+" 個片付けても無料で開きます",x,y+213,600,33,17,Sun);
  string label=free?(ExtraNeed==0?"片付け達成で開ける":"合鍵で開ける"):GateFee+" コインで開ける";
  if(Btn(label,x+44,y+260,306,59,ReadyGate&&(free||d.coins>=GateFee),true)){
   if(UnlockGate(!free)){Show(Page.None);return;}
  }
  if(Btn("戻る",x+365,y+260,190,59)){Show(Page.None);return;}
  Txt("L  解錠の確認     G  アビリティガチャ     Esc  戻る",x,y+337,600,30,15);
 }
 void PreviewGate(){
  if(d.floor==0||riding||opening!=0)return;
  if(preview==d.floor){preview--;OpenPartition(d.floor);}
  else{preview=d.floor;UpdateGates();Play(tap,.55f);}
 }
}
