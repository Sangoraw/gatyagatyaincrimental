using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio {
 // Use the rendered position, including aisle spills and falling capsules.
 int Nearest55(){
  if(AtDesk||riding||d.floor!=0||d.rooftop||Piled<=0||Piled>100||d.bag.Count>=BagMax||pileDirty)return -1;
  if(target==6&&pickId>=0&&pickId<exposed.Count)return pickId;
  int id=-1;float best=float.MaxValue;
  for(int i=0;i<exposed.Count;i++){
   float sq=(Visible(exposed[i])-eye).sqrMagnitude;
   if(sq<best){best=sq;id=i;}
  }
  return id;
 }
 string Bearing55(V delta){
  float a=DeltaAngle(yaw,Atan2(delta.x,delta.z)*Rad2Deg);
  if(Abs(a)>155)return "後ろ";
  if(Abs(a)>16)return a<0?"左":"右";
  float dip=Atan2(-delta.y,Sqrt(delta.x*delta.x+delta.z*delta.z))*Rad2Deg;
  return dip-pitch>13?"下を見る":pitch-dip>13?"上を見る":"正面";
 }
 string LastAction55(){
  if(d.finish)return "復元した館内";
  if(Piled==0)return d.bag.Count>0?"カゴを開封台へ":"空の殻を回収機へ";
  if(d.bag.Count>=BagMax)return "満杯　開封台へ";
  return "売り場に "+Piled+" 個　カゴに "+d.bag.Count+" 個";
 }
 void LastHint55(){
  int id=Nearest55();
  if(id<0)return;
  V at=Visible(exposed[id]),delta=at-eye;
  bool aimed=target==6&&id==pickId;
  string label=aimed?"拾えます":Bearing55(delta);
  Pad(21,79,189,38);
  Txt(label+"　"+delta.magnitude.ToString("0.0")+" m",21,79,189,38,16,Mint);
  if(aimed||Piled>20)return;
  var uv=roomCam.WorldToViewportPoint(at+V.up*Radius);
  if(uv.z<=0)return;
  float x=uv.x*W,y=H*(1-uv.y)-14;
  if(x<255||x>W-40||y<95||y>H-132||x>W-344&&y<146)return;
  if(Abs(x-W*.5f)<48&&Abs(y-H*.5f)<55)return;
  Txt("▼",x-17,y-15,34,34,23,Dark);
  Txt("▼",x-16,y-16,32,32,19,Sun);
 }
 void TrailProof55(){
  Show(Page.None);StageTower(9980,0);
  eye=P(-1,1.64f,2);Face(P(0,.5f,11));
  int i=Nearest55();Check(i>=0,"last twenty locator");
  V to=Visible(exposed[i])-eye;
  foreach(var o in exposed)if((Visible(o)-eye).sqrMagnitude<to.sqrMagnitude-.0001f)Check(false,"wrong nearest");
  float keepYaw=yaw,keepPitch=pitch;
  yaw=0;pitch=72;Check(Bearing55(V.back)=="後ろ"&&Bearing55(V.left)=="左"&&Bearing55(V.right)=="右","horizontal bearing ignores pitch");
  pitch=0;Check(Bearing55(V.forward-V.up)=="下を見る","look down for close shells");
  yaw=keepYaw;pitch=keepPitch;
  StageTower(9999,0);titleClock=news=0;eye=P(-1,1.64f,2);Face(P(3,.58f,11));
  Check(Nearest55()==0,"last one from aisle");Snap("lastwalk");
  eye=P(-1,1.64f,8);Face(Visible(exposed[0]));
  Check(target==6&&Nearest55()==pickId,"locator matches click");
  Pick(pickId);BuildPile();AnimatePick(.51f);Carry(.32f);LookFor();
  Check(Nearest55()<0&&LastAction55()=="カゴを開封台へ"&&SoundSave(d),"empty floor returns to desk");Snap("lastbag");
  StageTower(9998,0);d.skill[2]=0;eye=P(-1,1.64f,8);Face(Visible(exposed[0]));
  Pick(pickId);BuildPile();LookFor();
  Check(d.bag.Count==1&&Piled==1&&Nearest55()>=0,"one carried and one visible");
  d.skill[5]=1;lineClock=1;TickLine(.01f);BuildPile();
  Check(Nearest55()<0&&Piled==0&&Left==1&&LastAction55()=="カゴを開封台へ","automatic last pickup keeps bag objective");
  lineClock=0;
 }
}