using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 Transform cityShell,townBlocks;
 readonly Texture2D[] riverViews=new Texture2D[8];
 int riverIndex=-1;
 void SetRiverView(int index){
  if(index==riverIndex)return;
  riverIndex=index;
  Shader.SetGlobalFloat("_RiverEra",index);
  Shader.SetGlobalTexture("_RiverView",riverViews[index]);
  Shader.SetGlobalFloat("_LowWindow",index==1?.105f:index==2?.04f:index==4?.178f:index==6?.115f:0);
  Shader.SetGlobalFloat("_RiverScale",index==4?1.62f:index==5?1.13f:index==6?1.15f:1);
  Shader.SetGlobalFloat("_RiverShift",index==5?-.066f:index==4?.028f:0);
  Shader.SetGlobalFloat("_FestivalView",index==4?1:0);
 }
 void Outside(){
  string[] views={"Country1965","Bridge1970","Bridge1980","Bridge1985","Bridge1990","Bridge2000","Bridge2010","Bridge2026"};
  for(int i=0;i<views.Length;i++){
   riverViews[i]=Resources.Load<Texture2D>(views[i]);
   if(!riverViews[i])throw new System.InvalidOperationException(views[i]+" missing");
  }
  SetRiverView(7);
  townBlocks=Group(tower,"Later buildings",V.zero);
  var high=Paint("FFFFFF",0,89);
  high.SetFloat("_Sides",0);
  cityShell=Box(tower,high,0,30,11,185,156,185);
  cityShell.gameObject.SetActive(false);
  StreetLife();MakeRiver();
  var fronts=new Material[4];
  for(int i=0;i<4;i++){fronts[i]=Paint("FFFFFF",0,81+i);fronts[i].mainTexture=Resources.Load<Texture2D>("Shoten");}
  var backdropMat=Paint("FFFFFF",0,26);
  backdropMat.mainTexture=Resources.Load<Texture2D>("SummerTown");
  var asphalt=Paint("535B65",.09f);var concrete=Paint("BEB9AE",.13f);
  var roof=Paint("50566C",.15f);
  string[] shops={"みどり薬局","喫茶  なぎさ","山田写真館","まるや書店","朝日堂","さくら洋品店","松田時計店"};
  string[] tones={"A7553B","D8C6AC","9BAEAD","EBE0C7","BDC2BA","988376","9096A0"};
  for(int side=0;side<2;side++){
   var street=Group(tower,"Street",P(0,0,11));
   street.localEulerAngles=P(0,side==0?-90:180);
   float edge=side==0?18:19;
   Form(street,quad,backdropMat,P(0,18,110),P(342,114,1));
   BaseAt(street,0,0,edge);
   D(asphalt,0,-.43f,39,204,.28f,79);
   D(concrete,0,-.22f,2,120,.14f,4.2f);
   D(concrete,0,-.22f,17,120,.14f,5.7f);
   for(int i=-12;i<=12;i++){
    D(milk,i*4,-.281f,9,2.15f,.01f,.106f);
    if(Abs(i)<6)D(cream,0,-.28f,9+i*.85f,3.55f,.013f,.41f);
   }
   for(int i=-7;i<=7;i++){
    float x=8.7f*i+(side==1?1:0);
    int id=(i+14+side*3)%7;
    bool traditional=i%3!=1;
    int stories=traditional?2:2+(id*5+side)%3;
    float h=stories*3.12f;
    Material signColor=id%3==0?green:id%3==1?clay:slate;
    var wall=Paint(tones[id],.07f);
    D(wall,x,h/2-.12f,24,8.46f,h,10);
    D(roof,x,h,24,8.72f,.26f,10.2f);
    D(concrete,x+1.6f,h+.82f,25,3.2f,1.6f,3);
    D(steel,x-1.71f,h+1.34f,22.5f,.06f,2.75f,.06f);
    for(int j=0;j<4;j++)D(steel,x-1.71f,h+2.15f+j*.17f,22.5f,1.29f,.028f,.04f);
    if(traditional){
     int motif=(i+8+side)%4;
     Detail(quad,fronts[motif],P(x,3.03f,18.935f),P(8.46f,6.38f,1));
     D(roof,x,h+.07f,18.75f,8.63f,.16f,.8f);
     for(int k=0;k<2;k++){D(timber,x+(k-.5f)*8.34f,3,18.88f,.11f,6.27f,.14f);}
    }else{
    for(int j=0;j<stories;j++){
     for(int k=-1;k<=1;k++){
      D(cream,x+2.56f*k,1.26f+3.12f*j,18.94f,2.27f,1.86f,.16f);
      D(slate,x+2.56f*k,1.26f+3.12f*j,18.844f,2.09f,1.67f,.055f);
      D(steel,x+2.56f*k,1.26f+3.12f*j,18.79f,.059f,1.74f,.04f);
     }
     D(concrete,x,2.37f+j*3.12f,18.84f,8.44f,.13f,.67f);
    }
    D(signColor,x,3.16f,18.52f,8.27f,1.04f,.4f);
    Word(street,shops[id],P(x,3.16f,edge+18.305f),.62f);
    for(int k=-7;k<=7;k++)Detail(cube,k%2==0?signColor:cream,P(x+k*.533f,2.314f,18.04f),P(.533f,.137f,1.519f),-16);
    }
    if(i%2==0){
     D(timber,x+3.26f,1.84f,15.2f,.23f,4.17f,.26f);
     for(int j=0;j<7;j++){
      float a=j*2.4f,bx=x+3.26f+.94f*Sin(a),bz=15.2f+.94f*Cos(a);
      D(timber,bx*.5f+(x+3.26f)*.5f,3.06f,15.2f,.062f,1.84f,.062f,-31*Sin(a));
      for(int n=0;n<13;n++)Oval(n%3==0?leaf:Paint(n%2==0?"66883B":"415E2E"),bx+.52f*Sin(n*3.91f),4.17f+.88f*Cos(j*1.6f)+.62f*Cos(n*1.73f),bz+.57f*Cos(n*2.43f),.52f,.42f,.48f);
     }
     Contact(x+3.42f,15.2f,5.96f,4.83f);
    }
    if(i%3==1||i==-2){
     D(steel,x,3.7f,3.6f,.15f,8,.15f);D(steel,x,7.35f,4.25f,.11f,.115f,1.44f);
     D(cream,x,7.21f,4.9f,.46f,.21f,.73f);
    }
   }
   FinishShop();int first=tower.childCount;
   for(int k=0;k<2;k++)for(int i=-8;i<=8;i++){
    if(side==0&&i>=-1&&i<=6)continue;
    float x=i*9.7f+3*k,h=4+11*Abs(Sin(i*3.85f+k*4));
    float z=39+k*13;
    D(Paint(tones[(i+14+k)%7]),x,h/2,z,9.3f,h,9.4f);
    D(roof,x,h,z,9.51f,.34f,9.65f);
    for(int b=0;b<3;b++)D(steel,x+2.58f*(b-1),h-1.42f,z-4.73f,1.76f,1.53f,.08f);
    D(concrete,x-1.88f,h+.65f,z,2.46f,1.35f,3.22f);
   }
   FinishShop();
   while(tower.childCount>first)tower.GetChild(first).SetParent(townBlocks,false);
  }
 }
 void Vista(){
  if(d.rooftop){eye=P(-16.62f,7.64f,11);pitch=2;yaw=-70;}
  else {eye=P(-16.06f,1.59f,25.42f);pitch=d.floor==1?-3:1;yaw=-73;
   if(d.floor==6){yaw=-86;pitch=5;}
   if(d.floor==5){yaw=-55;pitch=0;}
   if(d.floor==4){eye.y=1.73f;yaw=-69;pitch=3;}}walkBob=0;WalkCamera();
 }
}
