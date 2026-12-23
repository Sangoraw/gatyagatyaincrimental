using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 // Rectangles use physical furniture dimensions. Expand by the player's radius once.
 readonly List<Rect>[] obstacles30=new List<Rect>[8];
 static readonly string[] rooms30={"中 央 サ ロ ン","台 所 道 具 市","夏 服 と 洋 装","暮 ら し の 部 屋","電 気 館","お も ちゃ の 国","大 食 堂","屋 内 遊 園 地"};
 static readonly string[] colors30={"28695F","9A492D","995573","725130","295276","AC3429","823C27","216766"};
 void Foot30(int f,float x,float z,float w,float l,int yaw=0){
  if(Abs(yaw)%180==90){float a=w;w=l;l=a;}
  obstacles30[f].Add(new Rect(x-w*.5f-.31f,z-l*.5f-.31f,w+.62f,l+.62f));
 }
 bool EastBlock(V v){
  if(v.x>35.45f||v.z< -7.12f||v.z>29.12f)return true;
  foreach(var r in obstacles30[d.floor])if(r.Contains(new Vector2(v.x,v.z)))return true;
  return false;
 }
 void EastDoor(int f){
  TourFloor(f);eye=P(18.83f,1.58f,1.77f);yaw=62;pitch=5;WalkCamera();
 }
 void EastHall(Transform p,int f,float top,Material band){
  int g=Look67(f);
  obstacles30[f]=new List<Rect>();
  var dark=Paint("34261D",.13f,23);var accent=Paint(colors30[g],.27f);
  var ivory=Paint("F1E3C4",.23f);
  var light=Paint(g==4?"DBF3FF":g==7?"FFD473":"FFF0CC",0,3);
  var wall=Paint(new[]{"E1D3B8","F5E2C8","E7C6C2","DFC399","668293","EAC98F","D9A370","293453"}[g],.12f,24);
  BaseAt(p,0,0,0);
  D(Paint(colors30[g],.1f,64+g),27,-.025f,11,18,.05f,38);
  D(g==7?navy:Paint("EBDFCD",.08f,22),27,top+.095f,11,18,.19f,38);
  D(wall,36.09f,top*.5f,11,.18f,top,38);
  D(timber,35.95f,.42f,11,.105f,.84f,38);
  D(brass,35.86f,.88f,11,.115f,.056f,38);
  D(accent,35.94f,top-.344f,11,.12f,.69f,38);
  for(int s=-1;s<=1;s+=2){
   float z=11+s*18.99f;
   D(wall,27,top/2,z,18,top,.15f);
   D(timber,27,.473f,z-s*.113f,18,.94f,.128f);
   D(brass,27,.947f,z-s*.184f,18,.041f,.082f);
   D(accent,27,top-.413f,z-s*.123f,18,.803f,.146f);
   for(int j=0;j<5;j++){
    float x=20.5f+j*3.24f;
    var sign=Group(p,"Showcard",P(x,1.95f,z-s*.21f));sign.localEulerAngles=P(0,s<0?180:0);
    BaseAt(sign,0,0,0);D(gold,0,0,0,1.58f,1.58f,.074f);D(cream,0,0,-.047f,1.52f,1.52f,.034f);
    LabelArt(g==7?4+j%4:g==6?8+j%2:g==5?j%4:g==2?11:12+(j+g)%4,0,0,-.074f,1.37f,1.37f);
   }
   BaseAt(p,0,0,0);
  }
  // Real openings on both sides of the old display. The centre is its solid back.
  D(wall,17.94f,top*.5f,11,.19f,top,11.84f);
  D(dark,18.04f,1.49f,11,.13f,2.98f,11.78f);
  Foot30(f,16.52f,11,3.22f,11.84f);
  for(int j=-1;j<=1;j++){
   D(accent,18.141f,1.54f,11+j*3.68f,.092f,2.67f,3.45f);
   Word(p,j==0?"吹抜け":j<0?"入口":"出口",P(18.197f,1.64f,11+j*3.68f),.33f,"FFF1C3",-90);
  }
  for(int s=-1;s<=1;s+=2){
   float z=11+s*11.33f;
   D(accent,17.98f,(top+2.81f)*.5f,z,.46f,top-2.81f,10.86f);
   D(brass,17.98f,2.804f,z,.49f,.043f,10.89f);
   D(light,17.98f,2.759f,z,.12f,.029f,9.8f);
   Word(p,rooms30[f],P(17.73f,3.17f,z),.385f,"FFF4D8",90);
   Word(p,tour?"吹 抜 け":"吹 抜 け　・　開 封 台",P(18.228f,3.17f,z),.273f,"FFF4D8",-90);
   float pier=11+s*17.76f;
   D(wall,18,top*.5f,pier,.35f,top,2.48f);
   Foot30(f,18,pier,.35f,2.48f);
   for(int u=-1;u<=1;u+=2){
    float a=z+u*5.358f;
    D(timber,17.992f,1.476f,a,.49f,2.952f,.298f);
    D(gold,17.735f,1.46f,a,.031f,2.92f,.042f);
    Foot30(f,18,a,.51f,.31f);
   }
  }
  // Window bays and the ceilings set the time and character of the room.
  for(int j=-4;j<=4;j++){
   float z=11+j*4.04f;
   BaseAt(p,35.81f,0,z,90);
   if(g==7||g==4||g==5){
    D(dark,0,1.94f,0,3.88f,1.91f,.1f);
    D(accent,0,1.94f,-.062f,3.76f,1.821f,.037f);
    for(int k=-1;k<=1;k++){
     if(g==4){
      D(jet,k*1.14f,1.931f,-.11f,1.08f,1.047f,.056f);
      D(Paint("364953",.65f,25),k*1.14f,1.931f,-.15f,.985f,.862f,.036f);
     }else LabelArt((g==7?4:0)+(j+5+k)%4,k*1.169f,1.93f,-.09f,1.11f,1.179f);
    }
    D(light,0,2.774f,-.12f,3.62f,.039f,.04f);
   }else{
    var panorama=Paint("FFFFFF",0,72);panorama.mainTexture=Resources.Load<Texture2D>("SummerTown");
    Detail(quad,panorama,P(0,1.964f,-.024f),P(4.06f,2.129f,1));
    for(int m=-1;m<=1;m++)D(timber,m*1.995f,1.962f,-.103f,.073f,2.236f,.117f);
    D(timber,0,.91f,-.158f,4.06f,.091f,.354f);D(timber,0,2.51f,-.109f,4.06f,.061f,.11f);
    if(g==6||g==2)for(int k=-2;k<=2;k++)Detail(plush,k%2==0?band:linen,P(1.818f+k*.089f,1.98f,-.248f),P(.153f,2.256f,.21f));
   }
  }
  BaseAt(p,0,0,0);
  for(int j=-4;j<=4;j++){
   float z=11+j*4.08f;
   D(g==6||g==3?timber:dark,27,top-.073f,z,18,.141f,.167f);
   for(int k=0;k<4;k++){
    float x=20.71f+k*4.27f;
    if(g==7||g==4){
     D(jet,x,top-.236f,z,3.32f,.199f,.382f);
     D(g==4?light:Paint((k+j)%2==0?"F79B48":"74E8E6",0,3),x,top-.357f,z,3.22f,.069f,.192f);
    }else if(g==6||g==0||g==3){
     if(g!=0||k==0||k==3)Pendant(x,2.63f,z,top,g==3?linen:g==6?clay:green);
    }else{
     Disc(brass,x,top-.143f,z,.28f,.139f);
     Disc(light,x,top-.221f,z,.24f,.036f);
    }
   }
  }
  Layout30(p,f,top,accent);SummerFloor(p,f,top,accent);FloorShade(f);
  FinishShop();
 }
 void Layout30(Transform p,int f,float top,Material accent){
  int g=Look67(f);
  // Furniture positions are also the source for walking collisions.
  void Base(float x,float z,float w,float l,int yaw=0){
   Foot30(f,x,z,w,l,yaw);BaseAt(p,x,0,z,yaw);Contact(0,0,w+1.05f,l+.95f);
  }
  void Plant(float x,float z){Base(x,z,.79f,.79f);Plant22(0,0);}
  void Shelf(float x,float z,int yaw,int n){
   Base(x,z,2.79f,1.08f,yaw);
   Rack(g,n);
   if(g!=2){
    D(timber,0,1.31f,.447f,2.683f,1.778f,.091f);
    for(int j=-1;j<=1;j++)Detail(quad,shopPrints[g==5?(j+1+n)%4:12+(j+1+n)%4],P(j*.789f,1.31f,.5f),P(.68f,.74f,1),0,180);
    D(accent,0,2.154f,0,2.761f,.131f,1.01f);
    D(lightBox,0,2.076f,-.424f,2.617f,.034f,.061f);
   }
  }
  void Bank(float x,float z,int yaw,int n){
   Base(x,z,2.823f,1.36f,yaw);
   for(int i=-1;i<=1;i++)Cabinet(i*.929f,(n+i+5)%4,g==7);
   D(timber,0,1.017f,.437f,2.806f,1.974f,.087f);
   D(accent,0,1.101f,.498f,2.676f,1.62f,.062f);
   for(int i=-1;i<=1;i++)Detail(quad,shopPrints[4+(n+i+5)%4],P(i*.85f,1.131f,.539f),P(.782f,.772f,1),0,180);
  }
  void Sofa(float x,float z,int yaw,int color){
   Base(x,z,2.62f,1.17f,yaw);Seat(0,Paint(new[]{"1F6359","9E502C","958047","684641"}[color%4],.23f,24));
   for(int i=-1;i<=1;i+=2)Detail(plush,shopPrints[12+(color+(i+1)/2)%4],P(i*.777f,.75f,.087f),P(.454f,.428f,.192f),6,0,-i*15);
  }
  void Table(float x,float z,int yaw){
   Base(x,z,1.73f,.817f,yaw);
   for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)D(timber,i*.713f,.246f,j*.283f,.064f,.461f,.062f);
   Detail(bolster,timber,P(0,.497f,0),P(1.73f,.096f,.817f));
   D(gold,0,.481f,-.409f,1.64f,.013f,.012f);
   for(int i=0;i<3;i++){D(cream,-.376f,.565f+i*.038f,.018f,.446f,.037f,.346f);D(i==0?green:clay,-.376f,.582f+i*.038f,.018f,.452f,.007f,.352f);}
   Disc(porcelainMat,.414f,.657f,-.067f,.092f,.217f);Disc(timber,.414f,.767f,-.067f,.083f,.011f);
  }
  void Lamp(float x,float z){
   Base(x,z,.52f,.52f);Disc(brass,0,.074f,0,.248f,.089f);Disc(gold,0,.854f,0,.023f,1.489f);
   Detail(shadeLamp,linen,P(0,1.452f,0),V.one*1.38f);Disc(lightBox,0,1.45f,0,.395f,.013f);
  }
  void Board(float x,float z,string title,float w=3.24f){
   BaseAt(p,x,0,z,90);
   D(timber,0,2.816f,0,w,.551f,.181f);D(accent,0,2.816f,-.104f,w-.09f,.476f,.045f);
   for(int m=-1;m<=1;m+=2)Disc(brass,m*w*.41f,(top+3.07f)*.5f,0,.015f,top-3.07f);
   Word(p,title,P(x-.145f,2.818f,z),.206f,"FFF1CA",90);
  }
  if(g==7){
   // Game islands and a bright circular prize display.
   for(int i=0;i<3;i++){
    float x=22.3f+i*4.77f;
    for(int k=0;k<4;k++)Bank(x,new[]{-3.69f,6.46f,15.54f,25.69f}[k],k%2==0?180:0,i+k);
   }
   Base(27,11,3.74f,3.74f);Disc(accent,0,.414f,0,1.851f,.82f);Disc(gold,0,.845f,0,1.925f,.083f);
   Disc(jet,0,1.22f,0,1.239f,.694f);Disc(peach,0,1.579f,0,1.296f,.113f);
   for(int i=0;i<26;i++){
    float a=i*PI/13;
    for(int k=0;k<2;k++){
     float r=k==0?1.54f:.963f;
     if(i%9!=0||k==1)age67=1;Oval(Paint(colors[(i+2*k)%6],.71f),r*Sin(a),1.047f+.759f*k,r*Cos(a),.152f,.154f,.152f);age67=0;
    }
    Disc(lightBox,1.781f*Sin(a),.902f,1.781f*Cos(a),.039f,.033f);
   }
   Oval(lemon,0,2.124f,0,.61f,.61f,.61f);Disc(peach,0,2.124f,0,.632f,.074f);
   Board(26.98f,11,"景 品 見 本");
   for(int j=-2;j<=2;j++)Bank(34.66f,11+j*4.062f,90,j+3);
   for(int j=-1;j<=1;j+=2)Board(24,11+j*9,f==6?"食 後 の ゲ ー ム":f==5?"ゲ ー ム の 国":f==4?"電 子 ゲ ー ム":f==3?"休 憩 ゲ ー ム":f==2?"夏 休 み ゲ ー ム":f==1?"町 の ゲ ー ム":f==0?"は じ め て の ゲ ー ム":"メ ダ ル ゲ ー ム");
  }else if(g==6){
   // Booths face across a shared table. The aisle runs between pairs.
   for(int i=0;i<3;i++)for(int j=0;j<4;j++){
    float x=22.38f+i*5.162f,z=new[]{-3.91f,5.92f,16.08f,25.91f}[j];
    Base(x,z,2.671f,3.01f);BaseAt(p,x,0,z+.858f);Diner(i+j);
    BaseAt(p,x,0,z-.88f,180);Seat(0,Paint("B44531",.25f,24));
    D(timber,0,.562f,.519f,2.53f,1.044f,.047f);
   }
   Base(27.2f,11,6.23f,1.416f);
   D(timber,0,.514f,0,6.2f,1.026f,1.286f);D(cream,0,1.052f,0,6.28f,.081f,1.431f);
   for(int i=-3;i<=3;i++){
    float x=i*.839f;Disc(steel,x,1.106f,.058f,.217f,.034f);
    Detail(goblet,glass22,P(x,1.124f,.061f),V.one*1.54f);Detail(melon,Paint("128654",.9f,29),P(x,1.124f,.061f),V.one*1.54f);
    Oval(ivory22,x,1.513f,.061f,.089f,.089f,.089f);Oval(berry,x+.036f,1.592f,.045f,.029f,.029f,.029f);
    Disc(cream,x,1.127f,.061f,.104f,.018f);Disc(chrome,x,1.191f,.061f,.024f,.137f);
    D(milk,x+.062f,1.486f,.07f,.012f,.396f,.012f,-13);
    D(timber,x,2.339f,.513f,.78f,.816f,.079f);LabelArt(8+(i+3)%2,x,2.339f,.461f,.725f,.742f);
    D(brass,x,3.202f,.513f,.022f,.971f,.026f);
   }
   Board(23.94f,11,"喫 茶　八 花");
   for(int j=-1;j<=1;j+=2)Plant(34.96f,11+j*8);
  }else if(g==5||g==1){
   for(int row=0;row<3;row++){
    float x=22.13f+row*5.11f;
    for(int j=0;j<6;j++){
     float z=new[]{-5.24f,-1.947f,6.26f,15.74f,23.947f,27.24f}[j];
     if(g==1&&row==1&&(j==2||j==3))continue;
     Shelf(x,z,row==1?-90:90,j+row);
    }
   }
   if(g==5){
    Base(27.3f,11,6.52f,3.341f);
    D(timber,0,.414f,0,6.492f,.82f,3.284f);D(green,0,.844f,0,6.55f,.056f,3.371f);
    TrackBed();
    Board(23.97f,11,"鉄 道 模 型");
   }else{
    for(int s=-1;s<=1;s+=2){
     Base(27.36f,11+2.69f*s,4.32f,1.26f);
     D(timber,0,.411f,0,4.277f,.82f,1.23f);D(cream,0,.841f,0,4.33f,.053f,1.28f);
     for(int i=-4;i<=4;i++)Enamel22(i*.439f,.842f,(i+5)%6,i+4);
    }
    Board(25,11,"実 演 販 売");
   }
  }else if(g==4){
   for(int i=0;i<3;i++)for(int k=0;k<4;k++)Bank(22.39f+i*4.89f,new[]{-3.44f,6.41f,15.59f,25.44f}[k],90,i+k);
   for(int s=-1;s<=1;s+=2){
    Sofa(24.71f,11+s*1.656f,s>0?0:180,3);
    Bank(31.46f,11+1.467f*s,90,s+2);
   }
   Table(24.71f,11,0);Board(30,11,"視 聴 コ ー ナ ー");
  }else if(g==3){
   for(int i=0;i<2;i++)for(int j=0;j<4;j++){
    float x=23.274f+i*7.616f,z=new[]{-3.476f,6.74f,15.26f,25.476f}[j];
    int s=j%2==0?-1:1;
    Base(x,z+1.158f*s,5.013f,.153f);D(timber,0,1.211f,0,5.013f,2.42f,.136f);
    for(int k=-1;k<=1;k++)Detail(quad,shopPrints[12+(i+j+k+1)%4],P(k*1.21f,1.72f,-s*.083f),P(.959f,.967f,1),0,s>0?0:180);
    Sofa(x,z+.473f*s,s>0?0:180,i+j);Table(x,z-1.202f*s,0);Lamp(x+1.89f,z+.287f*s);
   }
   Plant(21,11);Plant(33,11);Board(26.41f,11,"居 間 の ご 提 案");
  }else if(g==2){
   for(int i=0;i<4;i++)for(int j=0;j<4;j++){
    float x=21.57f+i*3.89f,z=new[]{-3.9f,6.09f,15.91f,25.9f}[j];
    Shelf(x,z,i%2==0?0:90,i+j);
   }
   for(int s=-1;s<=1;s+=2){
    Sofa(27.12f,11+s*1.26f,s>0?180:0,2);
    Plant(29.18f,11+s*1.26f);
   }
   Board(24.3f,11,"婦 人 夏 物");
  }else{
   for(int j=0;j<4;j++){
    float z=new[]{-3.56f,6.213f,15.787f,25.56f}[j];
    Sofa(22.816f,z,-90,0);Sofa(30.785f,z,90,0);Table(24.509f,z,90);Table(29.14f,z,90);
    Plant(33.81f,z);
   }
   Base(26.89f,11,3.54f,3.54f);
   Disc(timber,0,.364f,0,1.72f,.726f);Disc(brass,0,.732f,0,1.794f,.084f);
   Disc(green,0,.791f,0,1.697f,.082f);
   for(int i=0;i<12;i++){
    float a=i*PI/6;
    Disc(gold,1.417f*Sin(a),2.791f,1.417f*Cos(a),.013f,1.762f);
    Oval(lightBox,1.417f*Sin(a),1.943f,1.417f*Cos(a),.132f,.184f,.132f);
    BaseAt(p,26.89f,0,11,i*30);Flowers29(.82f);
   }
   BaseAt(p,26.89f,0,11);Disc(gold,0,2.624f,0,.038f,2.01f);
   Disc(timber,0,2.028f,0,.65f,.214f,true);
   for(int s=-1;s<=1;s+=2){
    Disc(cream,0,2.028f,s*.12f,.601f,.035f,true);
    for(int i=0;i<12;i++)D(jet,.508f*Sin(i*PI/6),2.028f+.508f*Cos(i*PI/6),s*.151f,.024f,.097f,.01f,-i*30);
    D(jet,.114f*s,2.136f,s*.18f,.038f,.344f,.02f,-s*48);D(jet,0,2.229f,s*.181f,.034f,.448f,.023f);
   }
  }
 }
}
