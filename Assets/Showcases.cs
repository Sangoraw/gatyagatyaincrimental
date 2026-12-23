using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio {
 static readonly string[] showcaseNames={"ご 案 内","夏 の 食 卓","夏 の お 出 か け","灯 り の あ る 暮 ら し","音 の 広 場","ブ リ キ の 乗 り 物","夏 の 甘 味","カ プ セ ル 横 丁"};
 static readonly string[] shopCard={"館 内 地 図","磁 器 揃 い","麦 わ ら 帽 子","読 書 灯","ス テ レ オ","特 急 列 車","プリン・ア・ラ・モード","一 回　100 円"};
 void Cabinet29(Transform p,int floor,float x,float z,Material band){
  int f=Look67(floor);
  var bay=Group(p,"Window "+f,P(x,0,z));bay.localEulerAngles=P(0,90);
  BaseAt(bay,0,0,0);
  var shade29=Paint("432C23",.16f,23);var glow=Paint("FFE6A7",0,3);
  var accent=Paint(new[]{"104E46","683940","71443D","4F392A","183B4B","174A51","5B3529","843023"}[f],.2f,24);
  Contact(0,0,4.78f,2.68f);
  D(shade29,0,1.49f,1.07f,3.65f,2.98f,.16f);
  D(accent,0,1.48f,.958f,3.44f,2.73f,.072f);
  for(int i=-17;i<=17;i++){
   D(timber,i*.103f,.46f,.87f,.095f,.91f,.12f);
   D(timber,i*.103f,2.64f,.87f,.095f,.69f,.11f);
  }
  for(int s=-1;s<=1;s+=2){
   D(shade29,1.76f*s,1.47f,.44f,.119f,2.94f,1.27f);
   D(gold,s*1.76f,1.47f,-.205f,.028f,2.81f,.022f);
   D(gold,s*1.625f,1.618f,.892f,.023f,1.36f,.028f);
   D(gold,0,1.614f+s*.67f,.896f,3.26f,.023f,.025f);
   D(gold,s*1.31f,2.65f,-.306f,.022f,.283f,.032f);
   for(int i=-1;i<=1;i++)Disc(gold,s*1.76f,1.48f+i*1.28f,-.217f,.025f,.021f,true);
   Disc(chrome,s*1.46f,2.42f,-.086f,.023f,.52f);
   Disc(brass,s*1.46f,2.177f,-.086f,.074f,.119f);
   Oval(glow,s*1.46f,2.039f,-.086f,.128f,.148f,.128f);
   Disc(gold,s*1.46f,2.042f,-.086f,.132f,.014f);
   Shadow22(1.46f*s,.94f,-.05f,.51f,.45f);
  }
  D(timber,0,2.72f,.32f,3.69f,.522f,1.25f);
  D(band,0,2.72f,-.32f,3.53f,.408f,.028f);
  D(brass,0,2.465f,-.319f,3.71f,.038f,.055f);
  D(glow,0,2.448f,.17f,3.18f,.031f,.137f);
  Word(bay,showcaseNames[f],P(0,2.72f,-.345f),.19f);
  Word(bay,(floor+1)+"F",P(-1.516f,2.72f,-.346f),.157f);
  Word(bay,"八花",P(1.52f,2.72f,-.346f),.131f);
  D(shade29,0,.459f,0,3.12f,.834f,1.13f);
  for(int k=-13;k<=13;k++)D(timber,k*.113f,.483f,-.58f,.098f,.644f,.046f);
  D(gold,0,.145f,-.587f,3.15f,.048f,.053f);
  D(gold,0,.806f,-.59f,3.15f,.034f,.037f);
  Detail(bolster,shade29,P(0,.866f,0),P(3.277f,.107f,1.28f));
  D(cream,0,.926f,0,3.21f,.023f,1.22f);
  D(gold,0,.482f,-.617f,1.55f,.31f,.023f);D(accent,0,.482f,-.634f,1.51f,.279f,.017f);
  Word(bay,shopCard[f],P(0,.481f,-.648f),f==6?.094f:.108f);
  if(f==0){
   for(int s=-1;s<=1;s+=2)for(int k=0;k<4;k++){
    float u=s*.78f,h=2.105f-k*.321f;int level=(s<0?7:3)-k;
    D(gold,u,h-.145f,.891f,1.46f,.009f,.019f);
    Word(bay,(level+1)+"階",P(u-.586f,h,.879f),.096f,"FFD18D");
    Word(bay,departments[level],P(u+.139f,h,.877f),level==7?.091f:.109f);
   }
   D(timber,-.68f,1.027f,-.2f,.784f,.17f,.442f);
   for(int j=-1;j<=1;j++){
    D(cream,-.68f+j*.241f,1.127f,-.209f,.223f,.04f,.34f);
    Detail(quad,shopPrints[10+j],P(-.68f+j*.241f,1.15f,-.21f),P(.214f,.317f,1),90);
   }
   Disc(jet,.37f,.954f,-.24f,.144f,.032f);Oval(brass,.37f,1.006f,-.24f,.123f,.093f,.123f);Disc(gold,.37f,1.109f,-.24f,.036f,.032f);
   Flowers29(1.15f);
  }
  if(f==1){
   for(int i=-2;i<=2;i++){
    float u=i*.534f;
    Disc(timber,u,1.018f,.157f,.23f,.161f);
    Detail(porcelain,porcelainMat,P(u,1.103f,.14f),V.one*1.38f);
    Detail(plateRim,band,P(u,1.103f,.14f),V.one*1.38f);
    Disc(porcelainMat,u,1.26f,.14f,.127f,.244f);Disc(i%2==0?green:clay,u,1.38f,.14f,.131f,.024f);Disc(slate,u,1.396f,.14f,.112f,.007f);
    for(int k=0;k<10;k++)Oval(i%2==0?green:clay,u+.122f*Sin(k*.628f),1.25f,.14f+.122f*Cos(k*.628f),.015f,.064f,.015f);
    for(int k=0;k<=15;k++){
     float a=k*PI/15;
     Oval(porcelainMat,u+.116f+.086f*Sin(a),1.249f+.078f*Cos(a),.14f,.017f,.017f,.016f);
    }
    if(i%2==0){
     Disc(porcelainMat,u,1.411f,.14f,.133f,.024f);
     Oval(gold,u,1.445f,.14f,.032f,.026f,.032f);
    }
    for(int k=0;k<4;k++)Detail(porcelain,porcelainMat,P(u,.94f+.022f*k,-.33f),V.one);
    Detail(plateRim,green,P(u,1.006f,-.33f),V.one);
   }
   for(int k=-2;k<=2;k++)LabelArt(12+(k+2)%4,k*.541f,1.89f,.866f,.471f,.472f);
  }
  if(f==2){
   for(int j=-2;j<=2;j++){
    float u=.581f*j,h=1.36f+.17f*Cos(j*2);
    Disc(brass,u,.955f,.08f,.145f,.033f);Disc(brass,u,(h+.95f)*.5f,.08f,.019f,h-.95f);
    Oval(linen,u,h,.08f,.287f,.024f,.254f);Oval(linen,u,h+.064f,.08f,.151f,.129f,.149f);
    Disc(j%2==0?navy:rose,u,h+.056f,.08f,.158f,.061f);
    for(int s=-1;s<=1;s+=2)Oval(j%2==0?navy:rose,u+.039f*s,h+.062f,-.082f,.049f,.032f,.018f,s*19);
    Detail(plush,shopPrints[12+(j+2)%4],P(u,1.001f,-.318f),P(.399f,.121f,.31f));
   }
   D(brass,0,2.086f,.819f,2.87f,.034f,.039f);
   for(int j=-8;j<=8;j++)D(j%2==0?linen:cream,j*.166f,1.899f,.821f,.134f,.356f,.031f);
  }
  if(f==3){
   for(int j=-1;j<=1;j++){
    float u=.916f*j,h=j==0?1.884f:1.61f;
    Disc(timber,u,1.005f,0,.257f,.133f);Disc(gold,u,1.082f,0,.231f,.032f);
    Disc(brass,u,(h+1.04f)*.5f,0,.038f,h-1.04f);
    Oval(green,u,1.232f,0,.121f,.178f,.121f);
    Detail(shadeLamp,j==0?linen:cream,P(u,h,0),V.one*1.31f);
    Disc(glow,u,h,0,.369f,.022f);Disc(gold,u,h+.31f,0,.198f,.023f);
    for(int k=0;k<28;k++){
     float a=k*PI/14;
     Detail(cube,gold,P(u+.283f*Sin(a),h+.159f,.283f*Cos(a)),P(.008f,.36f,.008f),-29,a*Rad2Deg);
    }
   }
  }
  if(f==4){
   for(int s=-1;s<=1;s+=2){
    D(timber,s*1.078f,1.529f,.084f,.683f,1.181f,.65f);
    D(jet,s*1.078f,1.529f,-.259f,.619f,1.108f,.051f);
    for(int j=0;j<2;j++){
     float h=1.324f+j*.55f,r=j==0?.259f:.146f;
     Disc(steel,s*1.078f,h,-.295f,r,.026f,true);Disc(coal,s*1.078f,h,-.311f,r*.91f,.03f,true);
     Oval(slate,s*1.078f,h,-.33f,r*.42f,r*.42f,.047f);
    }
   }
   D(timber,0,1.188f,0,1.29f,.49f,.941f);D(steel,0,1.188f,-.484f,1.23f,.423f,.037f);
   D(jet,0,1.297f,-.511f,1.1f,.11f,.023f);
   for(int k=-24;k<=24;k++)D(k==13?peach:cream,k*.021f,1.297f,-.527f,.006f,k%5==0?.081f:.036f,.006f);
   for(int k=-3;k<=3;k++)Disc(chrome,k*.154f,1.118f,-.53f,.055f,.082f,true);
   Disc(steel,-.099f,1.455f,-.017f,.412f,.051f);Disc(jet,-.099f,1.486f,-.017f,.385f,.019f);Disc(peach,-.099f,1.498f,-.017f,.121f,.011f);
   D(steel,.36f,1.563f,0,.029f,.028f,.689f);D(linen,0,1.869f,.81f,.762f,.762f,.041f);Disc(jet,0,1.87f,.776f,.341f,.034f,true);
   Disc(peach,0,1.87f,.749f,.116f,.023f,true);Disc(cream,0,1.87f,.73f,.018f,.018f,true);
   D(cream,-.01f,1.546f,.743f,.694f,.019f,.024f);
  }
  if(f==5){
   for(int i=-2;i<=2;i++)LabelArt((i+2)%4,i*.578f,1.898f,.834f,.521f,.521f);
   for(int i=-9;i<=9;i++)D(timber,i*.156f,.966f,-.12f,.074f,.052f,.521f);
   for(int s=-1;s<=1;s+=2)D(steel,0,1.014f,-.12f+.165f*s,2.91f,.048f,.033f);
   for(int j=-1;j<=1;j++){
    float u=j*.921f;Material hue=j<0?clay:j==0?green:slate;
    D(jet,u,1.196f,-.12f,.908f,.085f,.45f);
    Detail(bolster,hue,P(u,1.381f,-.12f),P(.864f,.393f,.432f));
    Detail(bolster,cream,P(u,1.577f,-.12f),P(.89f,.095f,.453f));
    for(int k=-2;k<=2;k++){
     D(gold,u+.15f*k,1.439f,-.34f,.127f,.148f,.019f);
     D(slate,u+.15f*k,1.439f,-.355f,.109f,.128f,.014f);
    }
    D(cream,u,1.311f,-.341f,.839f,.033f,.013f);
    for(int k=-1;k<=1;k++){
     Disc(jet,u+.292f*k,1.119f,-.311f,.103f,.074f,true);
     Disc(chrome,u+.292f*k,1.119f,-.354f,.074f,.015f,true);
     Disc(hue,u+.292f*k,1.119f,-.371f,.035f,.015f,true);
    }
   }
  }
  if(f==6){
   for(int j=-1;j<=1;j++){
    float u=.87f*j;
    if(j!=0)LabelArt(j<0?8:9,u,1.87f,.792f,.714f,.711f);else {D(cream,0,1.87f,.791f,.704f,.714f,.029f);Word(bay,"夏季限定\n自家製\nプリン",P(0,1.87f,.767f),.121f,"8B3023");}
    Detail(porcelain,porcelainMat,P(u,.939f,0),V.one*1.87f);
    Detail(plateRim,gold,P(u,.939f,0),V.one*1.87f);
    Disc(ivory22,u,1.084f,0,.121f,.19f);Disc(Paint("873417",.51f),u,1.187f,0,.124f,.019f);
    for(int k=0;k<8;k++){
     float a=k*PI/4;
     Oval(k%2==0?lemon:berry,u+.192f*Sin(a),1.031f,.188f*Cos(a),.053f,.055f,.052f);
    }
    Detail(scoop22,ivory22,P(u+.177f,1.117f,.019f),V.one*.102f);
    Oval(berry,u,1.226f,0,.037f,.036f,.037f);
    D(timber,u+.019f,1.284f,0,.004f,.109f,.004f,-22);
   }
  }
  if(f==7){
   var displayGlass=Paint("D9F0FB",.8f,62,.173f);
   for(int j=-2;j<=2;j++){
    float u=j*.584f;Material color=j%2==0?peach:green;
    Detail(bolster,color,P(u,1.17f,0),P(.558f,.451f,.512f));
    D(cream,u,1.198f,-.256f,.504f,.309f,.039f);
    Disc(chrome,u-.066f,1.217f,-.291f,.119f,.065f,true);
    D(color,u-.066f,1.221f,-.337f,.173f,.044f,.055f,33);
    D(jet,u+.139f,1.234f,-.285f,.029f,.14f,.019f);
    Disc(coal,u,.998f,-.261f,.073f,.019f,true);
    Disc(cream,u,1.401f,0,.263f,.06f);Disc(displayGlass,u,1.738f,0,.255f,.647f);
    Detail(bolster,color,P(u,2.079f,0),P(.541f,.103f,.511f));
    for(int k=0;k<40;k++){
     float a=k*2.4f,r=k%8==0?0:.164f,h=1.501f+.107f*(k/8),cx=u+r*Sin(a),cz=r*Cos(a);
     Oval(Paint(colors[(k+j+3)%6],.64f),cx,h,cz,.069f,.071f,.069f);
     Disc(cream,cx,h,cz,.071f,.007f);
    }
   }
  }
 }
 void Flowers29(float x){
  Disc(green,x,1.11f,.09f,.119f,.347f);Disc(brass,x,1.281f,.09f,.127f,.028f);
  for(int j=0;j<13;j++){
   float a=j*2.4f,h=1.539f+.168f*Sin(3.7f*j),u=x+.163f*Cos(a);
   D(leaf,(u+x)*.5f,(h+1.239f)*.5f,.088f,.009f,h-1.21f,.009f,Atan2(x-u,h-1.239f)*Rad2Deg);
   for(int k=0;k<6;k++)Oval(j%2==0?rose:cream,u+.042f*Sin(k*PI/3),h+.042f*Cos(k*PI/3),.057f,.035f,.04f,.025f);
   Oval(lemon,u,h,.028f,.027f,.026f,.021f);
  }
 }
}
