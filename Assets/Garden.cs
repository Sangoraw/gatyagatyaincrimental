using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 void Rod27(Transform p,Material m,V a,V b,float r){
  V c=(a+b)*.5f;Cyl(p,m,c.x,c.y,c.z,r,(a-b).magnitude).localRotation=Q.FromToRotation(V.up,b-a);
 }
 void SummerGarden(Transform p,Transform bench){
  var rng=new System.Random(831);
  float U()=> (float)rng.NextDouble();
  var bark=Paint("644031",.07f,53);
  var tree=Group(p,"Shade tree",P(-5.23f,0,-1.93f));
  Cyl(tree,cream,0,.334f,0,1.04f,.65f);
  for(int k=0;k<4;k++)for(int j=0;j<44;j++){
   float a=j*2*PI/44;
   Box(tree,Paint(U()<.55f?"498787":"5D9B9C",.4f,52),1.04f*Sin(a),.11f+k*.146f,1.04f*Cos(a),.142f,.14f,.044f).localEulerAngles=P(0,j*360f/44);
  }
  Cyl(tree,timber,0,.667f,0,1,.049f);Rim(tree,cream,1.04f,.667f,.055f);
  var fork=P(.2f,2.93f,.05f);
  Rod27(tree,bark,V.zero,fork,.267f);
  var blades=new System.Collections.Generic.List<CombineInstance>();
  Mesh blade=Grid(4,2,(u,v)=>P((v-.5f)*Sin(PI*u)*.92f,.16f*Sin(u*PI)-.18f*u*u+.135f*Abs(v-.5f),u));
  for(int j=0;j<13;j++){
   float a=j*2.4f;V dir=P(Cos(a),0,Sin(a));
   V node=fork+dir*(.84f+U()*.54f)+V.up*(.57f+U()*.62f);
   Rod27(tree,bark,fork,node,.115f);
   for(int k=0;k<6;k++){
    float b=a+U()-.5f;
    V tip=node+P(Cos(b),0,Sin(b))*(1.08f+1.21f*U())+V.up*(.47f+U()*1.3f);
    Rod27(tree,bark,node,tip,.038f);
    for(int l=0;l<5;l++){
     V twig=tip+P(U()-.5f,U()-.52f,U()-.5f)*1.53f;
     Rod27(tree,bark,tip,twig,.013f);
     for(int n=0;n<22;n++){
      V pos=twig+P(U()-.5f,(U()-.5f)*.5f,U()-.5f)*1.05f;
      blades.Add(new CombineInstance{mesh=blade,transform=Matrix4x4.TRS(pos,Q.Euler(U()*77-22,U()*360,U()*117-54),V.one*(.106f+U()*.176f))});
     }
    }
   }
  }
  var crown=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
  crown.CombineMeshes(blades.ToArray());var foliage=Paint("588936",.08f,54);foliage.SetFloat("_Sides",0);
  Form(tree,crown,foliage,V.zero,V.one);
  Vines(tree);
  var memories=Seasonal(bench,false);
  var straw=Paint("DFB76D",.13f,55);var ribbon=Paint("254E87",.18f,24);
  var hat=Group(memories,"Straw hat",P(.37f,.503f,-.066f));
  Ball(hat,straw,0,0,0,.261f,.024f,.219f);
  Ball(hat,straw,0,.055f,0,.143f,.113f,.133f);
  Cyl(hat,ribbon,0,.053f,0,.144f,.045f);
  for(int s=-1;s<=1;s+=2)Ball(hat,ribbon,s*.041f,.054f,-.142f,.044f,.029f,.023f).localEulerAngles=P(0,0,s*18);
  Soda27(memories,.81f,.49f,.004f);
  IceShop27(p);
  Rides27(p);

 }
 void Soda27(Transform p,float x,float y,float z){
  var bottle=Group(p,"Ramune",P(x,y,z));
  var sea=Paint("5CA7AD",.85f,56);
  Cyl(bottle,sea,0,.075f,0,.043f,.15f);
  Ball(bottle,sea,0,.147f,0,.043f,.042f,.043f);
  Cyl(bottle,sea,0,.203f,0,.026f,.083f);
  Cyl(bottle,cream,0,.249f,0,.035f,.021f);
  Rim(bottle,sea,.039f,.018f,.005f);
  Cyl(bottle,led,0,.224f,0,.029f,.007f);
  Cyl(bottle,milk,0,.081f,0,.044f,.054f);Word(bottle,"ラムネ",P(0,.081f,-.046f),.02f,"185496");
 }
 void IceShop27(Transform p){
  Material scarlet=Paint("B92F24",.17f,52),iv=Paint("F8E8C0",.2f,51);
  var cafe=Group(p,"Summer terrace",P(-7.72f,0,.1f));
  Cyl(cafe,iron27,0,1.31f,0,.03f,2.62f);Cyl(cafe,iron27,0,.06f,0,.34f,.11f);
  for(int j=0;j<12;j++){
   var cotton=j%2==0?scarlet:iv;cotton.SetFloat("_Sides",0);
   var wedge=Grid(10,6,(u,v)=>{
    float a=(j+u)*PI/6,r=Min(1,v*1.2f);
    return P(Sin(a)*r*1.72f,2.86f-.54f*r*r-(v>.9f?.143f+.086f*Sin(PI*u):0),Cos(a)*r*1.72f);
   });
   Form(cafe,wedge,cotton,V.zero,V.one);
   Rod27(cafe,iron27,P(0,2.74f),P(1.71f*Sin(j*PI/6),2.31f,1.71f*Cos(j*PI/6)),.013f);
  }
  Cyl(cafe,iron27,0,.83f,0,.702f,.068f);Cyl(cafe,iv,0,.872f,0,.68f,.018f);
  for(int j=0;j<3;j++){
   float x=Sin(j*2.094f)*1.03f,z=Cos(j*2.094f)*1.03f;
   Cyl(cafe,scarlet,x,.473f,z,.218f,.078f);Cyl(cafe,iron27,x,.23f,z,.036f,.46f);Cyl(cafe,iron27,x,.04f,z,.192f,.044f);
  }
  var lunch=Seasonal(cafe,false);
  Soda27(lunch,.27f,.882f,-.28f);Soda27(lunch,.39f,.882f,-.22f);
  Cyl(lunch,iron27,.44f,.958f,.16f,.028f,.145f);Cyl(lunch,iron27,.44f,.905f,.16f,.094f,.028f);
  Ball(lunch,sea27,.44f,1.05f,.16f,.14f,.086f,.14f);
  Ball(lunch,milk,.44f,1.108f,.16f,.124f,.097f,.124f);
  for(int i=0;i<85;i++){
   float a=i*2.4f,h=i/85f,r=.113f*Sqrt(1-h*h);
   Form(lunch,bead,Paint(i<19?"FC9B92":"E73937",.22f,49),P(.44f+r*Cos(a),1.139f+.128f*h,.16f+r*Sin(a)),V.one*(.019f+.014f*Abs(Sin(i*43))));
  }
  Rod27(lunch,iron27,P(.46f,1.11f,.15f),P(.584f,1.359f,.12f),.009f);
  Shadow(cafe,0,.02f,0,3.64f,3.66f);
  var booth=Group(p,"Syrup stand",P(-2.05f,0,4.26f));
  for(int s=-1;s<=1;s+=2)Cyl(booth,timber,s*.71f,1.18f,-.32f,.028f,2.36f);
  for(int j=-4;j<=4;j++){
   Box(booth,j%2==0?iv:scarlet,j*.193f,2.25f,-.24f,.194f,.055f,1.04f).localEulerAngles=P(-12,0);
   Box(booth,j%2==0?iv:scarlet,j*.193f,2.059f,-.748f,.194f,.17f,.034f);
  }
  for(int k=0;k<3;k++){
   Box(booth,iv,-.53f+.221f*k,1.688f,-.667f,.191f,.574f,.018f);
   Word(booth,new[]{"い\nち\nご","レ\nモ\nン","み\nぞ\nれ"}[k],P(-.53f+.221f*k,1.705f,-.68f),.105f,"68321D");
   var syrup=new[]{rose,lemon,green}[k];
   Cyl(renewed,syrup,-2.56f+.18f*k,1.217f,4.12f,.068f,.274f);
   Cyl(renewed,milk,-2.56f+.18f*k,1.39f,4.12f,.037f,.086f);
  }
 }
 Material iron27=>Paint("8D9591",.7f);
 Material sea27=>Paint("73B7C6",.84f,56);
 void Rides27(Transform p){
  Material red=Paint("CE4332",.41f),azure=Paint("397D98",.46f),iv=Paint("FFE1AC",.38f);
  for(int i=0;i<2;i++){
   var ride=Group(p,i==0?"Comet":"Racer",P(i==0?6.97f:9.63f,0,i==0?.82f:3.63f));
   ride.localEulerAngles=P(0,i==0?17:8);
   Shadow(ride,0,.019f,0,3.46f,2.01f);
   Round(ride,i==0?azure:red,0,.22f,0,1.92f,.39f,.844f,.112f);
   Round(ride,iv,0,.417f,0,1.94f,.06f,.876f,.027f);
   for(int j=-3;j<=3;j++)Cyl(ride,lemon,j*.234f,.212f,-.426f,.043f,.016f,true);
   Cyl(ride,iron27,0,.564f,0,.156f,.29f);
   if(i==0){
    var body=Group(ride,"Rocket",P(0,1.038f,0));body.localEulerAngles=P(0,0,-12);
    Ball(body,iv,0,0,0,1.01f,.412f,.395f);
    Ball(body,red,-.773f,0,0,.308f,.259f,.266f);
    Ball(body,iron27,-1.027f,0,0,.112f,.155f,.147f);
    for(int j=0;j<12;j++){
     float a=j*PI/6;
     Ball(body,iron27,-.67f,.309f*Cos(a),.297f*Sin(a),.018f);
    }
    Ball(body,navy,.23f,.331f,0,.341f,.126f,.28f);
    Round(body,red,.525f,.411f,0,.127f,.32f,.474f,.058f);
    for(int s=-1;s<=1;s+=2){
     Box(body,red,.789f,-.177f,s*.3f,.502f,.496f,.075f).localEulerAngles=P(0,s*23,-21);
     for(int j=0;j<3;j++){
      float x=-.462f+.302f*j,z=.384f*Sqrt(1-x*x);
      Cyl(body,iron27,x,.013f,s*z,.132f,.071f,true);
      Cyl(body,slate,x,.013f,s*(z+.042f),.097f,.03f,true);
     }
    }
    Box(body,red,.837f,.244f,0,.324f,.6f,.091f).localEulerAngles=P(0,0,-24);
   }else{
    Rod27(ride,iron27,P(-.2f,1.01f,0),P(-.04f,1.24f,0),.022f);
    Rim(ride,jet,.146f,0,.017f).localPosition=P(-.04f,1.24f,0);
    for(int k=-3;k<=3;k++)Box(ride,iron27,-1.001f,.84f,k*.04f,.032f,.183f-.012f*Abs(k),.024f);
    Ball(ride,azure,0,.837f,0,1.014f,.356f,.417f);
    Round(ride,red,.263f,1.126f,0,.654f,.152f,.579f,.069f);
    Round(ride,red,.541f,1.223f,0,.173f,.373f,.591f,.076f);
    for(int s=-1;s<=1;s+=2){
     for(int j=-1;j<=1;j+=2){
      Cyl(ride,jet,j*.614f,.687f,s*.38f,.242f,.153f,true);
      Cyl(ride,iron27,j*.614f,.687f,s*.469f,.132f,.036f,true);
     }
     Ball(ride,led,-.847f,.889f,.209f*s,.094f);
     Cyl(ride,milk,0,.852f,s*.417f,.18f,.019f,true);
     Word(ride,"5",P(0,.852f,s*.434f),.227f,"1B4148",s<0?0:180);
    }
   }
  }
 }
 bool GardenBlock(float x,float z){
  bool Near(float a,float b,float r)=>(x-a)*(x-a)+(z-b)*(z-b)<r*r;
  if(Near(-5.23f,-1.93f,1.36f)||Near(-7.72f,.1f,1.49f))return true;
  if(Abs(x-6.97f)<1.42f&&Abs(z-.82f)<1.15f||Abs(x-9.63f)<1.29f&&Abs(z-3.63f)<1.37f)return true;
  return false;
 }
}
