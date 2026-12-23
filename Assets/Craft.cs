using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 Mesh porcelain,goblet,melon,omelet,scoop22,bolster,plush,leafBlade,pot22,pan22,top22,spoon22,hook22;
 Material porcelainMat,glass22,berry,sauce,ivory22;
 float SignedPow(float v,float p)=>Sign(v)*Pow(Abs(v),p);
 Mesh Pottery(params float[] profile){
  int rows=profile.Length/2-1;
  return Grid(32,rows,(u,t)=>{
   int i=RoundToInt(t*rows)*2;float a=u*PI*2;
   return P(profile[i]*Sin(a),profile[i+1],-profile[i]*Cos(a));
  },true);
 }
 Mesh Pillow(float p){
  var cushion=Grid(28,16,(u,t)=>{
   float a=(u-.5f)*2*PI,b=(t-.5f)*PI;
   float r=SignedPow(Cos(b),p);
   return .5f*P(r*SignedPow(Sin(a),p),SignedPow(Sin(b),p),-r*SignedPow(Cos(a),p));
  },true);
  var uv=cushion.uv;var vertices=cushion.vertices;
  for(int i=0;i<uv.Length;i++)uv[i]=new Vector2(.5f+.49f*vertices[i].x,.5f+.323f*vertices[i].y);
  cushion.uv=uv;return cushion;
 }
 Mesh sauceLine,plateRim;
 void FineShapes(){
  sauceLine=Grid(66,9,(u,t)=>{
   float a=t*2*PI,k=u*2-1,dx=.085f*k,dz=.028f*Sin(k*8)+.021f*dx*dx/.018f;
   float v=dx/.132f, r=Pow(1-v*v,.71f);
   float y=.879f+.049f*Sqrt(Max(0,r*r-Pow((dz-.021f*v*v)/.078f,2)));
   float rad=.009f*Min(1,15*Min(1-u,u));
   return P(dx,y+.001f+.006f*Sin(a),dz+rad*Cos(a));
  });
  plateRim=Pottery(.154f,.0325f,.154f,.0354f,.151f,.0354f,.151f,.0325f);
  porcelainMat=Paint("FFFAEC",.81f);glass22=Paint("CEF1FF",.9f,27,.21f);
  berry=Paint("BF1117",.96f);sauce=Paint("C6270D",.89f);ivory22=Paint("FFF1CA",.33f,28);
  porcelain=Pottery(.001f,0,.083f,0,.092f,.005f,.125f,.011f,.157f,.026f,.17f,.029f,.171f,.034f,.162f,.036f,.126f,.022f,.103f,.013f,.001f,.012f);
  goblet=Pottery(.001f,0,.052f,0,.056f,.004f,.05f,.009f,.02f,.014f,.014f,.025f,.013f,.067f,.019f,.076f,.043f,.088f,.052f,.108f,.058f,.181f,.064f,.216f,.062f,.219f,.06f,.213f,.052f,.177f,.048f,.112f,.037f,.095f,.001f,.09f);
  melon=Pottery(.001f,.091f,.038f,.094f,.048f,.109f,.053f,.18f,.057f,.202f,.001f,.203f);
  omelet=Grid(42,22,(u,t)=>{
   float a=2*PI*u,b=(t-.5f)*PI,x=Sin(b),r=Pow(Max(0,Cos(b)),1.42f);
   float fold=.0023f*Sin(16*a+7*x)*Sin(18*x)+.0027f*Sin(a*9+3*x);
   return P(.132f*x,(.049f+fold)*r*Cos(a),(.078f+fold)*r*Sin(a)+.021f*x*x);
  });
  scoop22=Grid(32,18,(u,t)=>{
   float a=u*PI*2,b=(t-.5f)*PI;
   return P(Sin(a)*Cos(b),Sin(b),-Cos(a)*Cos(b))*(1+.036f*Sin(13*a+4*b)*Cos(b*9)+.044f*Cos(18*b));
  },true);
  bolster=Pillow(.32f);plush=Pillow(.49f);
  spoon22=Grid(24,6,(u,t)=>P(.017f*t*Sin(u*PI*2),.009f*t*t,-.027f*t*Cos(2*PI*u)));
  leafBlade=Grid(6,12,(u,t)=>{
   float s=u*2-1,blade=Pow(Max(0,Sin(t*PI)),.72f);
   return P(.117f*blade*s,.96f*t-.51f*t*t*t+.036f*Abs(s)*blade+.016f*Sin(15*t)*s,.67f*Pow(t,1.35f));
  },true);
  pot22=Pottery(.001f,0,.213f,0,.23f,.051f,.281f,.403f,.302f,.414f,.303f,.468f,.27f,.468f,.27f,.421f,.001f,.418f);
  pan22=Pottery(.001f,0,.106f,0,.119f,.005f,.133f,.018f,.137f,.038f,.137f,.159f,.142f,.166f,.142f,.174f,.13f,.18f,.001f,.18f);
  top22=Pottery(.001f,0,.14f,0,.138f,.009f,.12f,.023f,.076f,.038f,.04f,.043f,.001f,.043f);
  hook22=Grid(16,6,(u,t)=>{float a=u*4.42f-.4f,b=t*2*PI,r=.045f+.005f*Cos(b);return P(.005f*Sin(b),r*Sin(a),r*Cos(a));});
 }
 void Shadow22(float x,float h,float z,float w,float l)=>Detail(quad,shade,P(x,h,z),P(w,l,1),90);
 void Food(float x){
  const float h=.824f,z=-.89f;
  Shadow22(x,h+.001f,z,.51f,.43f);
  Detail(porcelain,porcelainMat,P(x,h,z),P(1.15f,1,.95f));
  
  Detail(plateRim,green,P(x,h,z),P(1.15f,1,.95f));
  Shadow22(x,h+.014f,z,.316f,.181f);
  Detail(omelet,Paint("FFB526",.35f,28),P(x,.879f,z),V.one);
  Detail(sauceLine,sauce,P(x,0,z),V.one);
  for(int j=0;j<24;j++){
   float a=2*PI*j/24;
   Oval(Paint("EFA755"),x+.106f*Cos(a),.848f,z+.062f*Sin(a)+.01f,.009f,.007f,.007f);
  }
  for(int j=0;j<10;j++){
   float a=j*2.4f;
   Oval(j%2==0?leaf:Paint("70962D"),x+.091f+.02f*Cos(a),.867f+.009f*Sin(j*7),z+.076f+.014f*Sin(a),.018f,.015f,.013f);
  }
  Oval(berry,x+.129f,.874f,z+.049f,.02f,.021f,.021f);
  Shadow22(x+.008f,h+.001f,-1.104f,.287f,.045f);
  Detail(spoon22,Paint("DCD7BE",.71f),P(x-.081f,.827f,-1.104f),V.one,0,90);
  Detail(plush,Paint("CDCBC7",.8f),P(x+.029f,.833f,-1.104f),P(.181f,.008f,.014f));
  Oval(chrome,x+.106f,.833f,-1.104f,.023f,.004f,.011f);
  float g=x+.218f;
  Shadow22(g,h+.001f,-.689f,.193f,.156f);
  Disc(cream,g,h+.003f,-.69f,.069f,.003f);
  Detail(goblet,glass22,P(g,h+.004f,-.69f),V.one);
  Detail(melon,Paint("128654",.9f,29),P(g,h+.004f,-.69f),V.one);
  for(int j=0;j<13;j++){
   float a=j*2.4f;
   Oval(milk,g+.046f*Cos(a),1.034f,-.69f+.046f*Sin(a),.011f,.007f,.011f);
  }
  Detail(scoop22,ivory22,P(g-.009f,1.064f,-.69f),P(.053f,.052f,.052f));
  Oval(berry,g-.029f,1.111f,-.71f,.016f,.015f,.016f);
  D(timber,g-.036f,1.136f,-.713f,.002f,.036f,.002f,22);
  D(milk,g+.059f,1.079f,-.672f,.007f,.228f,.007f,-12);
  for(int j=0;j<7;j++)D(peach,g+.057f+j*.0036f,1.071f+j*.017f,-.672f,.0078f,.006f,.008f,-12);
 }
 void Plant22(float x,float z){
  Contact(x,z,1.44f,1.23f);Detail(pot22,Paint("AC6140",.17f),P(x,.016f,z),V.one);
  Disc(soil22,x,.446f,z,.266f,.034f);
  Disc(gold,x,.436f,z,.304f,.009f);
  int was67=age67;if(Ages67){age67=2;for(int j=0;j<8;j++)Detail(leafBlade,Paint("6B4E2C",.05f,46),P(x,.44f,z),P(.42f,.86f+.12f*Sin(j*5),.36f),52+j*4,j*137.5f,14*Sin(j));age67=1;}
  for(int j=0;j<17;j++){
   float a=j*137.508f;
   var m=Paint(new[]{"385C32","497633","254D32","6B913D"}[j%4],.27f,46);
   m.SetFloat("_Sides",0);
   Detail(leafBlade,m,P(x,.453f,z),P(.76f+.2f*Sin(j),1.22f+.38f*Sin(j*5),.65f+.31f*Cos(j*4)),j*3.2f-44,a,9*Sin(j));
  }
  age67=was67;
 }
 Material soil22=>Paint("322319",.07f);
 void Garment(float x,int i,int k){
  var old=origin;
  origin*=Matrix4x4.TRS(P(x,.598f,0),Q.Euler(0,16+7*Sin(i*17),0),P(.81f,1.222f,1));
  var fabric=shopPrints[12+(k+i)%4];fabric.SetFloat("_Sides",0);
  Detail(dress,fabric,V.zero,V.one);
  for(int s=-1;s<=1;s+=2){
   Detail(plush,fabric,P(s*.195f,.853f,0),P(.123f,.18f,.147f),0,0,s*29);
   Detail(bolster,cream,P(s*.222f,.797f,0),P(.128f,.019f,.155f),0,0,s*29);
   Detail(bolster,cream,P(s*.051f,.933f,-.088f),P(.086f,.105f,.02f),-4,0,-s*34);
   D(timber,s*.108f,.987f,0,.234f,.014f,.021f,-s*16);
  }
  Detail(hook22,brass,P(0,1.145f,0),V.one);
  Disc(brass,0,1.066f,0,.0045f,.104f);
  Detail(bolster,timber,P(0,.624f,0),P(.309f,.049f,.183f));
  D(gold,0,.624f,-.099f,.054f,.037f,.012f);D(timber,0,.624f,-.107f,.038f,.023f,.007f);
  for(int j=0;j<4;j++)Oval(cream,0,.691f+j*.056f,-.096f-j*.006f,.009f,.007f,.007f);
  origin=old;
 }
 void Enamel22(float x,float h,int id,int variant){
  var old=origin;
  origin*=Matrix4x4.TRS(P(x,h+.027f,-.109f),Q.identity,P(1,.89f+.126f*(variant%3),1));
  var color=Paint(new[]{"B34228","317572","D7992C","F5E4BD","97AB82","538393"}[id],.88f);
  Detail(pan22,color,V.zero,V.one);
  Detail(top22,color,P(0,.179f,0),V.one);
  Disc(steel,0,.178f,0,.143f,.008f);
  Disc(jet,0,.236f,0,.023f,.03f);Oval(jet,0,.252f,0,.037f,.013f,.037f);
  for(int s=-1;s<=1;s+=2){
   Detail(bolster,steel,P(s*.144f,.129f,0),P(.03f,.028f,.077f));
   Detail(bolster,jet,P(s*.168f,.134f,0),P(.056f,.028f,.085f));
  }
  for(int i=-1;i<=1;i++){
   origin*=Matrix4x4.Rotate(Q.Euler(0,i== -1?-32:32,0));
   for(int j=0;j<6;j++){
    float a=j*PI/3;
    Oval(id==3?clay:cream,.021f*Sin(a),.09f+.021f*Cos(a),-.1366f,.011f,.015f,.002f,-j*60);
   }
   Oval(gold,0,.09f,-.137f,.009f,.009f,.002f);
  }
  origin=old;
 }
}

