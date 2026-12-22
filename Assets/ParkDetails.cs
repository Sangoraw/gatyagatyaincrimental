using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio {
 Transform weathered,renewed;
 Transform Seasonal(Transform obj,bool old){
  var part=Group(old?weathered:renewed,"Fitting");
  part.SetPositionAndRotation(obj.position,obj.rotation);
  return part;
 }
 void ParkBench(Transform b,bool damaged){
  OakSeat(b,damaged);
  Round(b,Paint("FBECD5",.1f,51),0,1.034f,.254f,.52f,.099f,.025f,.01f);
  Word(b,"八 花 百 貨 店",P(0,1.034f,.238f),.057f,"245048");
 }
 void ParkPlanter(Transform p,float x,float z){
  var pot=Group(p,"Planter",P(x,0,z));
  Material rim=Paint("C28565"),soil=Paint("523E28",.05f,49);
  Shadow(pot,0,.014f,0,2.77f,1.39f);
  Box(pot,clay,0,.227f,0,1.74f,.412f,.68f);
  Box(pot,rim,0,.409f,0,1.84f,.106f,.774f);
  Box(pot,soil,0,.465f,0,1.69f,.023f,.657f);
  for(int j=-7;j<=7;j++)Box(pot,rim,j*.113f,.221f,-.344f,.042f,.263f,.023f);
  for(int i=0;i<2;i++){
   var sprig=Seasonal(pot,i==0);
   for(int j=0;j<38;j++){
    float u=.776f*Sin(j*5.32f),v=.25f*Cos(j*2.325f),h=.17f+.27f*Abs(Sin(43*j));
    var m=i==0?Paint(j%3==0?"97804A":"798044",.1f,49):leaf;
    Form(sprig,bead,m,P(u,.47f+h*.35f,v),P(.038f,h*.61f,.022f)).localEulerAngles=P(32*Sin(j),j*39,48*Cos(j));
    if(i==1&&j%2==0)Form(sprig,bead,j%4==0?rose:lemon,P(u,.47f+h*.78f,v),P(.068f,.06f,.066f));
   }
  }
 }
 void BoothDetails(Transform t,bool entry){
  Material metal=Paint("626962"),trim=Paint("DED2B7",.12f,51);
  for(int s=-1;s<=1;s+=2){
   Box(t,metal,2.93f*s,1.62f,-2.061f,.083f,3.22f,.087f);
   Box(t,trim,2.72f*s,2.647f,-2.51f,.034f,.038f,1.33f).localEulerAngles=P(-17,0);
   Box(t,metal,2.85f*s,1.56f,2.11f,.094f,3.19f,.112f);
   for(int j=0;j<3;j++)Box(t,trim,2.85f*s,.39f+j,2.115f,.135f,.073f,.135f);
   Box(t,metal,s*3.026f,1.66f,.32f,.063f,1.24f,1.55f);
   for(int j=0;j<13;j++)Box(t,trim,s*3.08f,1.12f+j*.09f,.32f,.142f,.052f,1.47f).localEulerAngles=P(0,0,-19*s);
  }
  for(int i=-9;i<=9;i++)for(int s=-1;s<=1;s+=2)Form(t,bead,cream,P(.29f*i,3.68f+.382f*s,-2.056f),V.one*.031f);
  Box(t,metal,0,.09f,-2.066f,6.11f,.18f,.095f);
  if(entry){
   for(int k=0;k<3;k++)Box(t,metal,0,.024f,-2.38f-k*.071f,2.53f,.041f,.057f);
   Round(t,Paint("FBECD5",.1f,51),1.92f,1.62f,-2.17f,.89f,.37f,.058f,.033f);
   Word(t,"店内入口",P(1.92f,1.62f,-2.21f),.147f,"A43223");return;
  }
  for(int s=-1;s<=1;s+=2){
   Box(t,metal,s*1.95f,.78f,-2.195f,.052f,.355f,.055f).localEulerAngles=P(-45,0);
   Box(t,trim,s*1.73f,1.58f,-2.144f,1.03f,.81f,.05f);
   Box(t,Paint("943421",.15f,52),s*1.73f,1.829f,-2.18f,.94f,.197f,.03f);
   Word(t,s<0?"観覧車":"営業時間",P(s*1.73f,1.83f,-2.205f),.11f);
   Word(t,s<0?"おとな   30円\nこども   10円":"午前 10 時\n午後   5 時",P(s*1.73f,1.455f,-2.185f),.102f,"493A2D");
  }
  Box(t,metal,0,1.133f,-2.147f,.852f,.349f,.049f);
  Box(t,jet,0,1.112f,-2.18f,.76f,.261f,.03f);
  Round(t,green,0,1,-2.294f,.45f,.04f,.221f,.017f);
  var closed=Seasonal(t,true);
  Box(closed,Paint("FBECD5",.1f,51),0,1.637f,-2.209f,1.18f,.424f,.043f).localEulerAngles=P(0,0,-5);
  var sign=Group(closed,"Closed",P(0,1.637f,-2.242f));sign.localEulerAngles=P(0,0,-5);
  Word(sign,"運 休 中",V.zero,.207f,"A33424");
 }
}
