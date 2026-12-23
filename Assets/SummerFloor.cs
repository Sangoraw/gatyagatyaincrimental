using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio{
 Material[] summerPrint=new Material[8];
 void HolidayArt(){
  var sheet=Resources.Load<Texture2D>("SummerFair");
  for(int i=0;i<8;i++){summerPrint[i]=Paint("FFFFFF",0,73+i);summerPrint[i].mainTexture=sheet;}
 }
 void FloorShade(int f){
  const int w=360,h=760;
  var map=new Texture2D(w,h,TextureFormat.RGBA32,true,true);
  map.wrapMode=TextureWrapMode.Clamp;
  var values=new Color32[w*h];
  foreach(Rect b in obstacles30[f]){
   var center=b.center;float rx=b.width*.5f-.33f,rz=b.height*.5f-.33f;
   int x0=Max(0,FloorToInt((b.xMin-19)*20)),x1=Min(w,CeilToInt((b.xMax-17)*20));
   int z0=Max(0,FloorToInt((b.yMin+7)*20)),z1=Min(h,CeilToInt((b.yMax+9)*20));
   for(int z=z0;z<z1;z++)for(int x=x0;x<x1;x++){
    float u=Max(0,Abs(18+(x+.5f)/20-center.x)-rx),v=Max(0,Abs(-8+(z+.5f)/20-center.y)-rz);
    float distance=Sqrt(u*u+v*v);int index=z*w+x;
    byte a=(byte)(218*Exp(-distance*4.1f));
    if(a>values[index].r)values[index]=new Color32(a,0,0,255);
   }
  }
  map.SetPixels32(values);map.Apply(true,true);
  Paint(colors30[Look67(f)],.1f,64+Look67(f)).mainTexture=map;
 }
 void SummerFloor(Transform p,int f,float top,Material band){
  int g=Look67(f);
  var cord=Paint("674A32");var bulb=Paint("FFEBAC",0,3);var sign=summerPrint[g];
  void Banner(float x,float z,float bottom,float width,int yaw){
   BaseAt(p,x,0,z,yaw);float height=width*2;
   for(int s=-1;s<=1;s+=2){
    Disc(cord,s*width*.38f,(top+bottom+height)/2,0,.009f,top-bottom-height);
    D(brass,0,bottom+height*.5f+s*height*.5f,0,width+.06f,.024f,.034f);
   }
   Print67(sign,P(0,bottom+height*.5f,-.006f),P(width,height,1));
   Print67(sign,P(0,bottom+height*.5f,.006f),P(width,height,1),0,180);
  }
  void Pot(float x,float z){
   Foot30(f,x,z,.731f,.731f);BaseAt(p,x,0,z);Plant22(0,0);
   for(int i=0;i<6;i++){
    float a=i*2.4f;Detail(leafBlade,leaf,P(0,.496f,0),P(.863f,1.65f,.782f),-25+i*9,60*i,22*Sin(a));
   }
  }
  void Guest(float x,float z,int yaw,int id){
   if(f!=0)return;var person=SummerGuest(id,firstFamilies);person.localPosition=P(x,0,z);person.localEulerAngles=P(0,yaw,0);
   Shadow(person,0,.021f,0,1.09f,.85f);
  }
  void Balloon(float x,float z,int seed){
   BaseAt(p,x,0,z);int was=age67;age67=1;
   for(int i=0;i<5;i++){
    float a=2.4f*i+seed,h=2.09f+.83f*Abs(Sin(i*1.78f+seed));
    float u=.383f*Cos(a),v=.31f*Sin(a);
    var line=P(u,h-.9f,v);var tr=origin;
    origin*=Matrix4x4.TRS(P(u*.5f,.9f+line.y*.5f,v*.5f),Quaternion.FromToRotation(V.up,line),V.one);
    Disc(cream,0,0,0,.006f,line.magnitude);origin=tr;
    var m=Paint(colors[(i+seed)%6],.84f);
    Oval(m,u,h,v,.21f,.259f,.214f);Disc(m,u,h-.255f,v,.027f,.059f);
   }
   age67=was;
  }
  void Wagon(float x,float z,int yaw){
   Foot30(f,x,z,1.39f,.719f,yaw);
   var trolley=Group(p,"Trolley",P(x,0,z));trolley.localEulerAngles=P(0,yaw);BaseAt(trolley,0,0,0);
   Contact(0,0,2.06f,1.292f);
   for(int s=-1;s<=1;s+=2){
    for(int k=-1;k<=1;k+=2){
     Disc(jet,s*.57f,.099f,k*.271f,.085f,.056f,true);
     Disc(steel,s*.57f,.099f,k*.302f,.041f,.012f,true);
     Disc(chrome,s*.573f,.562f,k*.272f,.023f,.899f);
    }
    D(steel,.571f*s,1.003f,0,.041f,.047f,.586f);
   }
   for(int i=0;i<2;i++){
    D(timber,0,.248f+.59f*i,0,1.312f,.062f,.668f);
    D(g==6?steel:gold,0,.265f+.59f*i,-.336f,1.343f,.059f,.019f);
   }
   if(g==6||g==1){
    for(int k=-1;k<=1;k++){
     float u=k*.401f;
     for(int j=0;j<5+(k+1)*2;j++)Detail(porcelain,porcelainMat,P(u,.282f+j*.025f,-.063f),V.one);
     if(g==6){
      for(int j=0;j<3;j++)Disc(cream,u,.891f+.02f*j,-.101f,.145f,.017f);
      Disc(milk,u,1.025f,-.097f,.084f,.175f);Disc(timber,u,1.115f,-.097f,.072f,.009f);
      Disc(glass22,u,1.061f,.167f,.059f,.271f);
     }else Enamel22(u,.855f,k+2,k+1);
    }
    D(cream,.331f,.733f,-.357f,.341f,.381f,.016f);
    D(peach,.331f,.599f,-.369f,.341f,.031f,.013f);
   }else if(g==3){
    for(int j=0;j<7;j++){
     D(cream,-.21f,.316f+j*.058f,0,.491f,.054f,.379f);
     D(j%2==0?leaf:clay,-.21f,.315f+j*.058f,-.196f,.499f,.058f,.016f);
    }
    Disc(brass,.287f,.912f,0,.16f,.076f);Disc(brass,.287f,1.145f,0,.027f,.53f);
    Detail(shadeLamp,linen,P(.287f,1.31f,0),V.one*.96f);Disc(lightBox,.287f,1.304f,0,.249f,.018f);
    Detail(quad,shopPrints[13],P(-.311f,.878f,0),P(.396f,.44f,1),90,17);
   }else if(g==4){
    for(int s=-1;s<=1;s+=2){
     D(timber,s*.409f,1.229f,0,.42f,.71f,.463f);D(jet,s*.409f,1.229f,-.241f,.38f,.665f,.033f);
     for(int j=0;j<2;j++){
      Disc(steel,s*.409f,1.104f+j*.328f,-.269f,.154f-j*.064f,.024f,true);
      Disc(coal,s*.409f,1.104f+j*.328f,-.285f,.141f-j*.064f,.024f,true);
      Oval(slate,s*.409f,1.104f+j*.328f,-.309f,.048f,.048f,.027f);
     }
    }
    D(steel,0,.431f,0,.921f,.29f,.467f);D(jet,0,.486f,-.25f,.763f,.091f,.031f);
    for(int j=-2;j<=2;j++)Disc(chrome,.153f*j,.368f,-.254f,.047f,.04f,true);
   }else{
    for(int i=0;i<6;i++){
     float xx=(i%3-1)*.429f,h=.456f+(i/3)*.598f;
     D(clay,xx,h,0,.401f,.343f,.449f);LabelArt(i%4,xx,h,-.23f,.397f,.336f);
    }
    Balloon(x+.37f,z,3);
   }
  }
  void Counter(float x,float z,int yaw,string label){
   Foot30(f,x,z,2.49f,1.12f,yaw);var t=Group(p,"Service",P(x,0,z));t.localEulerAngles=P(0,yaw);
   BaseAt(t,0,0,0);Contact(0,0,3.41f,1.92f);
   D(timber,0,.477f,0,2.318f,.946f,.922f);
   for(int j=-8;j<=8;j++)D(band,.132f*j,.47f,-.474f,.121f,.787f,.049f);
   D(gold,0,.14f,-.51f,2.36f,.046f,.045f);
   Detail(bolster,cream,P(0,.97f,0),P(2.48f,.098f,1.025f));
   D(gold,0,.556f,-.519f,1.524f,.333f,.03f);D(green,0,.556f,-.541f,1.482f,.295f,.03f);
   Word(t,label,P(0,.557f,-.567f),.137f);
   Detail(bolster,slate,P(-.46f,1.145f,0),P(.679f,.236f,.552f));
   Detail(bolster,green,P(-.46f,1.323f,.084f),P(.617f,.332f,.332f));
   D(jet,-.46f,1.395f,-.089f,.523f,.124f,.03f);Word(t,g==7?"100":"  0",P(-.46f,1.394f,-.108f),.089f,"FFE99B");
   for(int j=-3;j<=3;j++)for(int i=0;i<3;i++)Disc(j==3?peach:ivory22,-.46f+j*.077f,1.28f,-.119f-.056f*i,.022f,.048f);
   D(chrome,-.46f,1.13f,-.289f,.6f,.024f,.032f);
   Detail(bolster,green,P(.166f,1.049f,-.227f),P(.346f,.048f,.228f));
   for(int i=0;i<4;i++)D(cream,.741f,1.054f+i*.049f,.027f,.446f,.048f,.524f);
   Detail(quad,sign,P(.741f,1.226f,.027f),P(.26f,.517f,1),90);
   for(int s=-1;s<=1;s+=2)Disc(gold,s*1.147f,1.681f,.404f,.023f,1.375f);
   D(band,0,2.429f,.404f,2.566f,.407f,.166f);
   D(lightBox,0,2.217f,.409f,2.381f,.028f,.176f);
   Word(t,label,P(0,2.432f,.31f),.191f);
  }
  for(int i=0;i<4;i++){
   if(i==1||i==3)Banner(20.84f+i*4.31f,f==7?4.91f:3.61f,2.13f,f==7?.885f:.66f,90);
   if(i%2==0)Banner(22.6f+i*3.85f,21.84f,2.19f,.645f,-90);
  }
  // Main summer fair display, opposite the lifts.
  Counter(24.97f,18.47f,180,
    new[]{"ご 贈 答 承 り","お 包 み 処","お 会 計","ご 相 談","修 理 受 付","夏 の 福 引","食 券 売 場","メ ダ ル 交 換"}[f]);
  if(g==6){
   for(int i=0;i<3;i++)for(int j=0;j<4;j++){
    var table=Group(p,"Table card",P(22.38f+i*5.162f,0,new[]{-3.91f,5.92f,16.08f,25.91f}[j]));
    BaseAt(table,0,0,0);
    D(timber,-.713f,.929f,-.218f,.206f,.206f,.055f);
    D(cream,-.713f,.931f,-.25f,.183f,.181f,.014f);
    Word(table,(1+i+j*3).ToString(),P(-.713f,.931f,-.262f),.092f,"803321");
    Disc(milk,.16f,.907f,-.25f,.048f,.157f);Disc(steel,.16f,.992f,-.25f,.047f,.02f);
    Disc(sauce,.039f,.934f,-.251f,.044f,.204f);Disc(cream,.039f,1.054f,-.251f,.019f,.053f);
    if((i+j)%3==0){D(cream,.689f,.607f,-.888f,.434f,.277f,.193f);D(clay,.689f,.613f,-.988f,.437f,.048f,.01f);}
   }
   Wagon(21.82f,3.49f,37);Pot(29.334f,7.306f);Pot(23.77f,16.978f);
   Banner(26.226f,8.197f,2.106f,.682f,0);
  }else if(g==7){
   for(int i=0;i<3;i++)for(int k=0;k<4;k++){
    float z=new[]{-2.43f,5.196f,16.83f,24.43f}[k];
    for(int s=-1;s<=1;s++){
     float x=22.3f+i*4.77f+s*.931f+.093f*Sin(i*26+s+k);
     BaseAt(p,x,0,z);Foot30(f,x,z,.441f,.441f);
     Disc(jet,0,.064f,0,.216f,.067f);Disc(chrome,0,.314f,0,.054f,.486f);
     Disc(steel,0,.532f,0,.217f,.054f);Disc(i==1?green:clay,0,.61f,0,.228f,.109f);
     Contact(0,0,.89f,.85f);
    }
   }
   Balloon(23.58f,6.42f,3);Balloon(31.11f,15.537f,2);
  }else if(g==5){
   Balloon(21.97f,5.14f,1);Balloon(27.25f,7.51f,3);Balloon(32.25f,15.07f,4);
   Wagon(24.21f,4.085f,60);
  }else if(g==0){
   Pot(21.673f,8.104f);Pot(31.677f,7.891f);
   Guest(24.83f,4.21f,53,0);Guest(25.45f,4.25f,23,1);
   Guest(29.77f,10.231f,-73,2);Guest(29.96f,10.858f,-92,3);
  }else if(g==1){
   Wagon(24.32f,4.769f,76);Guest(23.41f,6.614f,-94,0);Guest(26.244f,7.341f,12,2);
  }else if(g==2){
   Pot(23.58f,4.436f);Pot(27.41f,15.37f);
   Guest(25.991f,3.98f,6,4);Guest(28.29f,5.11f,40,0);
  }else if(g==3){
   Wagon(21.26f,5.778f,0);Pot(32.189f,3.749f);
   Guest(26.751f,5.496f,-69,2);Guest(26.872f,6.195f,-69,0);
  }else{
   Wagon(23.254f,4.063f,68);Pot(29.526f,7.045f);
   Guest(25.609f,6.338f,92,2);
  }
 }
}
