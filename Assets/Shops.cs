using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 // Static details are batched by material and floor, so the street-level merchandise can be culled upstairs.
 readonly Dictionary<Material,List<CombineInstance>> fittings=new Dictionary<Material,List<CombineInstance>>();
 readonly Material[] shopPrints=new Material[16];
 Material timber,linen,lightBox,jet,gold,green,cream,clay,leaf,slate;
 Mesh bead,dress,shadeLamp;
 Matrix4x4 origin;
 void ShopMaterials(){
  var tex=Resources.Load<Texture2D>("Prints");
  for(int i=0;i<16;i++){shopPrints[i]=Paint("FFFFFF",0,30+i);shopPrints[i].mainTexture=tex;}
  timber=Paint("79432E",.31f,23);linen=Paint("D7BD93",.1f,24);lightBox=Paint("FFFADE",0,3);
  jet=Paint("272329",.17f);gold=Paint("D99D4D",.57f);green=Paint("206961",.3f);
  cream=Paint("FFEACE",.12f);clay=Paint("AA422F",.25f);leaf=Paint("457645",.18f);slate=Paint("1C4150",.73f);
  bead=Grid(12,8,(u,t)=>{float a=2*PI*u,b=(t-.5f)*PI;return P(Sin(a)*Cos(b),Sin(b),-Cos(a)*Cos(b));},true);
  FineShapes();
  dress=Grid(64,26,(u,t)=>{
   float a=u*PI*2, r=.27f-.14f*Smooth(t/.64f)+.067f*Smooth((t-.64f)/.28f)-.10f*Smooth((t-.92f)/.08f);
   r+=.022f*Cos(12*a+1.9f*t)*(1-t)+.006f*Sin(23*a+t*7)*(1-t);
   return P(Sin(a)*r,t+.025f*Sin(6*a)*(1-t),-Cos(a)*r*.592f);
  },true);
  shadeLamp=Grid(24,1,(u,t)=>P(Sin(PI*2*u)*(.29f-.16f*t),t*.235f,-Cos(PI*2*u)*(.29f-.16f*t)),true);
 }
 void BaseAt(Transform p,float x,float y,float z,float yaw=0){origin=p.localToWorldMatrix*Matrix4x4.TRS(P(x,y,z),Q.Euler(0,yaw,0),V.one);}
 void Detail(Mesh m,Material mat,V position,V scale,float pitch=0,float yaw=0,float roll=0){
  if(age67==2&&!Ages67)return;var fittings=age67!=0&&Ages67?parts67[age67]:this.fittings;
  if(!fittings.TryGetValue(mat,out var parts))fittings[mat]=parts=new List<CombineInstance>();
  parts.Add(new CombineInstance{mesh=m,transform=origin*Matrix4x4.TRS(position,Q.Euler(pitch,yaw,roll),scale)});
 }
 void D(Material m,float x,float y,float z,float w,float h,float l,float roll=0)=>Detail(cube,m,P(x,y,z),P(w,h,l),0,0,roll);
 void Oval(Material m,float x,float y,float z,float w,float h,float l,float roll=0)=>Detail(bead,m,P(x,y,z),P(w,h,l),0,0,roll);
 void Disc(Material m,float x,float y,float z,float r,float h,bool front=false)=>Detail(drum,m,P(x,y,z),P(2*r,h*.5f,2*r),front?90:0);
 void LabelArt(int id,float x,float y,float z,float w,float h)=>Print67(shopPrints[id],P(x,y,z),P(w,h,1));
 void Contact(float x,float z,float w,float l)=>Detail(quad,shade,P(x,.021f,z),P(w,l,1),90);
 void FinishShop(){
  if(Ages67)FlushAges67();
  foreach(var pair in fittings){
   Mesh m=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
   m.CombineMeshes(pair.Value.ToArray(),true,true,false);
   Form(tower,m,pair.Key,V.zero,V.one,"Merchandise");
  }
  fittings.Clear();
 }
 void Foliage(float x,float z){
  Plant22(x,z);
 }
 void Pendant(float x,float y,float z,float top,Material m){
  Disc(jet,x,(y+top)*.5f,z,.012f,top-y);
  Disc(gold,x,y+.26f,z,.058f,.16f);
  Detail(shadeLamp,m,P(x,y,z),V.one);
  Disc(lightBox,x,y,z,.288f,.023f);Oval(lightBox,x,y-.024f,z,.112f,.11f,.112f);
 }
 void Cabinet(float u,int id,bool game){
  D(jet,u,.12f,0,.84f,.24f,.74f);
  D(game?clay:timber,u,.58f,0,.88f,.91f,.79f);
  D(game?clay:timber,u,1.4f,.081f,.9f,1.11f,.64f);
  D(cream,u,1.43f,-.256f,.86f,.91f,.046f);
  D(jet,u,1.43f,-.29f,.816f,.84f,.035f);
  D(chrome,u,.16f,-.401f,.82f,.04f,.023f);
  if(game){
   int was=age67,look=sheets67++%5;age67=1;LabelArt(4+id,u,1.43f,-.314f,.77f,.782f);D(lightBox,u,1.858f,-.318f,.80f,.022f,.02f);
   if(look!=2)Sheet67(u,-.02f,.975f,2.06f+.03f*look,1.42f,100+look);else if(was==0&&Ages67)Paper67(u,1.42f,-.322f,.44f,.30f,"故 障 中",.075f,-4);
   age67=1;for(int j=-4;j<=4;j++)Oval(j%2==0?lightBox:lemon,u+.091f*j,1.94f,-.364f,.030f,.030f,.026f);age67=was;
   D(cream,u,1.934f,.045f,.93f,.13f,.76f);
   D(gold,u,1.94f,-.338f,.87f,.082f,.03f);
   D(jet,u,.9f,-.45f,.92f,.093f,.41f);D(cream,u,.84f,-.45f,.9f,.062f,.38f);
   Disc(chrome,u-.23f,1,-.51f,.018f,.14f);Oval(peach,u-.23f,1.08f,-.51f,.064f,.064f,.064f);
   for(int j=0;j<2;j++){Disc(steel,u+.09f+j*.141f,.949f,-.53f,.063f,.024f);Disc(j==0?lemon:peach,u+.09f+j*.141f,.97f,-.53f,.052f,.034f);}
   for(int s=-1;s<=1;s+=2){
    Disc(jet,u+s*.396f,.902f,-.66f,.017f,.016f,true);
    D(chrome,u+s*.396f,.902f,-.67f,.024f,.004f,.005f,33);
    D(brass,u+s*.412f,1.43f,-.328f,.018f,.846f,.018f);
   }
   for(int j=0;j<2;j++){
    float x=u+.09f+j*.141f;
    Disc(coal,x,.963f,-.53f,.059f,.018f);
    Oval(j==0?lemon:peach,x,.987f,-.53f,.049f,.01f,.049f);
   }
   Disc(coal,u-.23f,.949f,-.51f,.081f,.014f);
   Disc(steel,u-.23f,.965f,-.51f,.054f,.02f);
   Disc(jet,u-.23f,.984f,-.51f,.033f,.023f);
   D(steel,u,.56f,-.41f,.31f,.34f,.045f);D(jet,u,.62f,-.446f,.034f,.126f,.034f);
   D(coal,u,.46f,-.45f,.176f,.06f,.06f);
  }else{
   for(int j=0;j<2;j++){
    float h=.63f+j*.823f;
    D(timber,u,h,-.263f,.885f,.764f,.48f);D(jet,u,h,-.518f,.82f,.691f,.04f);
    D(steel,u-.072f,h,-.542f,.627f,.56f,.024f);
    D(slate,u-.072f,h,-.559f,.592f,.519f,.023f);
    if((id+j)%3==0)for(int n=0;n<6;n++)D(Paint(colors[n],0,3),u-.31f+n*.095f,h,-.576f,.096f,.436f,.012f);
    else D(Paint("35494B",.72f,25),u-.072f,h,-.579f,.587f,.506f,.025f);
    for(int n=0;n<2;n++)Disc(chrome,u+.316f,h+.197f-n*.132f,-.575f,.047f,.049f,true);
    for(int n=0;n<2;n++){
     float y=h+.197f-n*.132f;
     Disc(jet,u+.316f,y,-.605f,.039f,.018f,true);
     D(cream,u+.316f,y,-.616f,.009f,.062f,.009f,26*n-24);
     for(int tick=0;tick<9;tick++){
      float a=(tick-4)*.62f;
      D(cream,u+.316f+.054f*Sin(a),y+.054f*Cos(a),-.554f,.004f,.009f,.009f,-a*Rad2Deg);
     }
    }
    for(int n=0;n<7;n++)D(steel,u+.316f,h-.06f-.024f*n,-.553f,.113f,.011f,.03f);
   }
   for(int s=-1;s<=1;s+=2)D(steel,u+s*.121f,2.127f,0,.012f,.466f,.013f,-s*31);
   D(cream,u,1.904f,-.286f,.51f,.084f,.06f);
  }
 }
 void Seat(float x,Material cloth){
  D(timber,x,.206f,0,2.46f,.215f,1.04f);
  for(int j=-1;j<=1;j++){
   float u=x+.742f*j;
   Detail(bolster,cloth,P(u,.414f,-.037f),P(.742f,.235f,1.017f));
   Detail(bolster,cloth,P(u,.822f,.39f),P(.741f,.826f,.262f),6);
   for(int v=-1;v<=1;v+=2)Oval(timber,u+.164f*v,.887f,.265f,.018f,.018f,.012f);
   Detail(plush,timber,P(u,.445f,-.54f),P(.684f,.005f,.006f));
  }
  for(int side=-1;side<=1;side+=2){
   Detail(bolster,cloth,P(x+side*1.18f,.57f,0),P(.166f,.554f,1.1f));
   Detail(bolster,timber,P(x+side*1.18f,.854f,0),P(.182f,.057f,1.124f));
   for(int k=-1;k<=1;k+=2){
    Disc(gold,x+side*1.06f,.043f,k*.388f,.075f,.065f);
    Disc(gold,x+side*1.18f,.887f,k*.449f,.017f,.008f);
    Detail(plush,linen,P(x+side*1.18f+k*.061f,.61f,-.549f),P(.007f,.397f,.008f));
   }
   for(int k=-1;k<=1;k+=2)D(timber,x+side*1.06f,.086f,k*.388f,.092f,.17f,.093f);
  }
 }
 void Diner(int k){
  Seat(0,Paint("B44531",.25f,24));
  Disc(steel,0,.058f,-.84f,.341f,.085f);Disc(chrome,0,.41f,-.84f,.058f,.706f);
  D(timber,0,.746f,-.84f,1.87f,.102f,.766f);D(cream,0,.808f,-.84f,1.86f,.03f,.76f);
  for(int s=-1;s<=1;s+=2){
   float x=s*.486f;
   Food(x);
  }
  D(timber,0,.964f,-.667f,.239f,.285f,.042f);LabelArt(8+k%2,0,.969f,-.694f,.226f,.254f);
  Pendant(0,2.16f,-.74f,3.71f,k%2==0?clay:green);
 }
 void Rack(int f,int k){
  D(timber,0,.26f,0,2.65f,.39f,.86f);D(gold,0,.16f,-.44f,2.65f,.034f,.04f);
  for(int j=-1;j<=1;j+=2)D(brass,j*1.27f,1.15f,0,.046f,1.9f,.052f);
  if(f==2){
   D(brass,0,2,0,2.62f,.05f,.047f);
   for(int i=0;i<6;i++){
    float x=(i-2.5f)*.404f;
    Garment(x,i,k);
   }
   return;
  }
  D(timber,0,1.263f,.377f,2.6f,1.77f,.09f);
  for(int j=0;j<4;j++){
   float h=.476f+j*.54f;
   D(cream,0,h,0,2.69f,.047f,.892f);
   D(gold,0,h,-.45f,2.69f,.031f,.022f);
   if(j==3)break;
   for(int i=0;i<6;i++){
    float x=(i-2.5f)*.419f;
    Material enamel=Paint(colors[(k+j*2+i)%6],.47f);
    Detail(quad,shade,P(x,h+.025f,-.1f),P(.62f,.56f,1),90);
    if(f==5){
     float height=.382f+.058f*Sin(61*i+j);
     D(timber,x,h+.026f+height/2,-.131f,.388f,height,.374f);
     D(enamel,x,h+.028f+height/2,-.175f,.394f,height,.294f);
     D(cream,x,h+height+.028f,-.173f,.389f,.003f,.279f);
     LabelArt((i+j+k)%4,x,h+.026f+height/2,-.324f,.389f,height);
     D(timber,x,h+height-.004f,-.326f,.391f,.002f,.002f);
     D(cream,x,h+.028f,-.325f,.388f,.006f,.003f);
    }else{
     Enamel22(x,h,(k+j*2+i)%6,i+j);
    }
    D(milk,x,h,-.475f,.172f,.058f,.012f);D(peach,x-.046f,h,-.486f,.045f,.025f,.012f);
    D(jet,x+.032f,h,-.486f,.061f,.009f,.012f);
   }
  }
 }
 void Merchandise(Transform p,int f,float x,float z,float yaw,int k){
  BaseAt(p,x,0,z,yaw);
  Contact(0,-.09f,4.21f,2.57f);
  if(f==7||f==4){
   for(int i=-1;i<=1;i++)Cabinet(i*.929f,(k+i+4)%4,f==7);
  }else if(f==6)Diner(k);
  else if(f==3||f==0){
   Seat(0,f==0?green:Paint(k%2==0?"BA612D":"5B8061",.24f,24));
   if(f==3){
    for(int i=-1;i<=1;i+=2)Detail(plush,shopPrints[12+(k+(i+1)/2)%4],P(i*.741f,.747f,.078f),P(.443f,.436f,.212f),9,0,-i*14);
    Disc(timber,1.51f,.08f,.147f,.176f,.068f);Disc(brass,1.51f,.82f,.147f,.023f,1.52f);
    Detail(shadeLamp,linen,P(1.51f,1.43f,.147f),P(1,1.41f,1));Disc(lightBox,1.51f,1.43f,.147f,.284f,.014f);
   }
  }else Rack(f,k);
 }
 void ShopFront(Transform wall,int f,int j,float x,float depth,bool window,Material band){
  BaseAt(wall,x,0,depth);
  if(window){
   D(timber,0,.211f,-.251f,7.03f,.38f,.28f);
   D(brass,0,.435f,-.272f,7.03f,.062f,.34f);
   if(f>0)for(int k=0;k<4;k++)D(cream,0,2.99f-k*.093f,-.233f,7.02f,.043f,.217f);
   return;
  }
  D(timber,0,2.965f,-.44f,7.16f,.198f,.92f);
  D(lightBox,0,2.849f,-.82f,6.89f,.033f,.082f);
  for(int side=-1;side<=1;side+=2){
   D(timber,side*3.33f,1.48f,-.33f,.294f,2.91f,.54f);
   D(gold,side*3.33f,1.48f,-.607f,.033f,2.91f,.019f);
  }
  if(Abs(j)==1&&!(f==0&&Abs(wall.localEulerAngles.y-90)<1)){
   D(band,0,1.56f,-.147f,6.55f,2.79f,.098f);
   for(int k=-12;k<=12;k++)D(timber,k*.265f,1.52f,-.232f,.17f,2.74f,.108f);
   int id=f==6?8+(j+1)/2:f==2?11:f==7?10:f==5?(j+1):f==4?5:f==0?10:12+(j+1);
   D(gold,0,1.794f,-.31f,1.84f,1.846f,.072f);
   D(milk,0,1.794f,-.356f,1.78f,1.784f,.032f);
   LabelArt(id,0,1.794f,-.38f,1.616f,1.616f);
   Foliage(2.51f,-.647f);Foliage(-2.51f,-.647f);
  }else{
   D(timber,0,.22f,-.29f,6.66f,.399f,.52f);
   D(gold,0,.431f,-.31f,6.66f,.046f,.52f);
   for(int s=-1;s<=1;s+=2)D(steel,s*1.63f,1.54f,-.203f,.041f,2.78f,.134f);
  }
  if(j==0&&Abs(wall.localEulerAngles.y-90)>1)for(int s=-1;s<=1;s+=2)Merchandise(wall,f,x+s*1.635f,depth-1.16f,0,2+s);
 }
 void Trim(Transform p,int f,float ceiling,Material band){
  for(int s=-1;s<=1;s+=2)for(int j=-1;j<=1;j++){
   BaseAt(p,12*s,0,11+j*10);
   D(timber,0,.554f,0,.873f,.81f,.873f);
   D(gold,0,.967f,0,.902f,.054f,.902f);
   D(gold,0,2.203f,0,.9f,.032f,.9f);D(gold,0,3.112f,0,.9f,.032f,.9f);
   D(band,0,ceiling-.105f,0,1.11f,.24f,1.11f);
   D(cream,0,ceiling-.264f,0,.99f,.094f,.99f);
  }
  for(int s=-1;s<=1;s+=2){
   BaseAt(p,s*5.31f,0,24,180);
   D(timber,0,2.849f,0,2.43f,.657f,.14f);
   D(band,0,2.849f,-.08f,2.35f,.579f,.037f);
   for(int k=-1;k<=1;k+=2)D(brass,k*.946f,(3.16f+ceiling)*.5f,0,.028f,ceiling-3.16f,.028f);
   Word(p,(f+1)+"F   "+departments[f],P(s*5.31f,2.85f,24.115f),.172f,"FFF8DD",180);
   Word(p,(f+1)+"F   "+departments[f],P(s*5.31f,2.85f,23.91f),.172f,"FFF8DD");
  }
  for(int side=-1;side<=1;side+=2){
   BaseAt(p,side*15.96f,0,11,90*side);
   for(int j=-3;j<=3;j++){
    if(side>0)continue;
    float u=j*3.82f;
    D(timber,u,2.984f,.881f,3.807f,.124f,1.615f);
    D(gold,u,2.931f,.067f,3.81f,.038f,.044f);
    D(lightBox,u,2.913f,.388f,3.13f,.026f,.101f);
    for(int k=-1;k<=1;k+=2){
     D(timber,u+k*1.847f,1.467f,1.041f,.089f,2.92f,.66f);
     D(gold,u+k*1.847f,1.467f,.697f,.027f,2.72f,.023f);
    }
    if(f!=6&&Abs(j)!=2){
     Contact(u,-.1f,3.62f,2.01f);
     Disc(steel,u,2.776f,.206f,.091f,.263f);
     Disc(lightBox,u,2.634f,.206f,.073f,.024f);
    }
   }
  }
  if(f==7){
   BaseAt(p,0,0,11);
   for(int i=0;i<28;i++){
    float a=i*PI/14;
    Pendant(5.91f*Cos(a),3.74f+.299f*Cos(4*a),5.39f*Sin(a),5.41f,i%2==0?peach:cream);
   }
  }
  if(f==0){
   BaseAt(p,0,0,-7.4f);
   for(int s=-1;s<=1;s+=2)Foliage(3.26f*s,.54f);

   Disc(timber,0,2.51f,.58f,.537f,.186f,true);
   Disc(gold,0,2.51f,.687f,.509f,.06f,true);
   Disc(cream,0,2.51f,.736f,.473f,.044f,true);
   for(int i=0;i<12;i++)D(jet,.4f*Sin(i*PI/6),2.51f+.4f*Cos(i*PI/6),.768f,.025f,.092f,.012f,-i*30);
   D(jet,.094f,2.582f,.78f,.041f,.272f,.012f,-54);
   D(jet,0,2.671f,.795f,.026f,.369f,.012f);Disc(peach,0,2.51f,.81f,.044f,.024f,true);
   D(brass,0,3.23f,.58f,.064f,.53f,.067f);
  }
  FinishShop();
 }
}

