using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio{
 void Vines(Transform tree){
  var leaves=Paint("427237",.09f,54);leaves.SetFloat("_Sides",0);
  var blossom=Grid(40,7,(u,v)=>{
   float a=u*PI*2,r=.011f+.074f*v*(1+.073f*Cos(a*5));
   return P(r*Sin(a),r*Cos(a),.097f*Pow(1-v,3)+.009f*Sin(a*5)*v);
  });
  var heart=Grid(10,6,(u,v)=>{
   float d=v*2-1;
   return P(.093f*d*Pow(Max(.001f,Sin(PI*u)),.66f),.13f*(1-2*u)+.04f*Abs(d),.038f*d*d+.026f*u*u);
  });
  for(int j=0;j<5;j++){
   V post=P(.29f+j*.156f,.66f,.31f);
   Rod27(tree,timber,post,post+P(.037f,1.81f,.021f),.011f);
   V prev=post;
   for(int k=0;k<17;k++){
    float a=j*11.3f+k*2.45f;
    V tip=post+P(.055f*Sin(a),.107f*(k+1),.047f*Cos(a)-.079f);
    Rod27(tree,leaf,prev,tip,.004f);prev=tip;
    var leaf28=Form(tree,heart,leaves,tip+P(.069f*Cos(a),-.035f,-.05f),V.one*(.52f+.393f*Abs(Sin(a*7))));
    leaf28.localEulerAngles=P(Sin(a)*37,21+Cos(a)*41,80*Sin(a));
    if(Sin(a*31)>.68f){
     var pigment=Paint(j%2==0?"8945BF":"4B6EE7",.07f,61);pigment.SetFloat("_Sides",0);
     var pos=tip+P(.056f*Cos(a),0,-.179f);
     Form(tree,blossom,pigment,pos,V.one*(.86f+.2f*Cos(a))).localEulerAngles=P(15+Sin(a)*31,-21+23*Cos(a),j*25);
    }
   }
  }
  for(int j=0;j<130;j++){
   float a=j*2.4f,r=.28f+.69f*Abs(Sin(j*79));
   Form(tree,heart,leaves,P(r*Cos(a),.756f+.073f*Sin(j),r*Sin(a)),V.one*.88f).localEulerAngles=P(57+Sin(j)*27,j*63,32*Cos(j));
  }
  for(int j=0;j<2;j++){
   float x=1.47f+.54f*j,y=2.53f+.23f*j,z=-.57f;
   Rod27(tree,timber,P(0,2.77f,0),P(2.13f,3.31f,z),.029f);
   Rod27(tree,jet,P(x,2.77f+.54f*x/2.13f,z*x/2.13f),P(x,y,z),.003f);
   Ball(tree,Paint("8AD7E7",.91f,27,.65f),x,y,z,.098f);
   Rim(tree,green,.094f,0,.005f).localPosition=P(x,y-.03f,z);
   Rod27(tree,jet,P(x,y,z),P(x,y-.177f,z),.004f);
   Ball(tree,rose,x,y-.083f,z,.021f);
   Box(tree,cream,x,y-.32f,z,.078f,.293f,.005f);
   Word(tree,"八\n花",P(x,y-.32f,z-.004f),.061f,"1C668A");
  }
 }
 Transform SummerGuest(int j,Transform parent=null){
  var p=Group(parent?parent:renewed,"August guest");
  bool kid=j==1||j==3||j==6,dress=j==0||j==3||j==4;
  p.localScale=V.one*(kid?.69f:1+.032f*Sin(j));
  Material skin=Paint("E5AD84"),shoe=Paint("3B2B22"),cloth=Paint(new[]{"8BACC5","FCF1DA","FFF3D9","E79985","EFE0A2","7EABBA","F8D5A4"}[j],.16f,24);
  Material pants=Paint(j==2?"987754":"344454",.16f,24);
  void Limb(Material m,V a,V b,float r){
   var part=Form(p,bead,m,(a+b)*.5f,P(r,(a-b).magnitude*.612f,r));
   part.localRotation=Quaternion.FromToRotation(V.up,b-a);
  }
  for(int s=-1;s<=1;s+=2){
   var leg=Group(p,"Step",P(s*.09f,.847f,0));
   if(parent==visitors)entrants.Add(leg);
   V foot=P(s*.098f,.092f,s*.076f),knee=P(s*.085f,.479f,.047f+s*.052f),hip=P(s*.091f,.874f,0);
   Limb(kid||dress?skin:pants,foot,knee,kid||dress?.057f:.086f);
   Limb(dress?skin:pants,knee,hip,.094f);
   Ball(p,shoe,foot.x,.06f,foot.z+.041f,.062f,.054f,.134f);
   // Preserve the rest pose while giving each leg a pivot at the hip.
   for(int i=p.childCount-1;i>=0;i--){
    var part=p.GetChild(i);if(part==leg)break;
    part.SetParent(leg,false);part.localPosition-=leg.localPosition;
   }
   V shoulder=P(.191f*s,1.338f,0),elbow=P(s*.248f,1.08f,.048f*s),wrist=P(s*.232f,.857f,.106f);
   Limb(cloth,shoulder,elbow,.073f);Limb(skin,elbow,wrist,.047f);Ball(p,skin,wrist.x,wrist.y,wrist.z,.041f,.076f,.044f);
  }
  var blouse=Grid(24,14,(u,v)=>{
   float a=u*2*PI,w=.155f+.054f*v+.016f*Cos(v*2*PI)-.103f*Pow(v,10);
   return P(w*Sin(a),.854f+.564f*v,.628f*w*Cos(a));
  },true);
  cloth.SetFloat("_Sides",0);Form(p,blouse,cloth,V.zero,V.one);
  if(dress){
   var skirt=Grid(48,12,(u,v)=>{
    float a=u*2*PI,w=.177f+.129f*(1-v)+.019f*Sin(a*12)*(1-v);
    return P(Sin(a)*w,.407f+.594f*v+.008f*Sin(a*9),.82f*w*Cos(a));
   });
   Form(p,skirt,cloth,V.zero,V.one);
  }else Ball(p,pants,0,.839f,0,.181f,.142f,.118f);
  Cyl(p,skin,0,1.432f,0,.064f,.147f);
  Ball(p,skin,0,1.577f,0,.114f,.15f,.128f);
  Ball(p,shoe,0,1.633f,-.025f,.123f,.116f,.137f);
  for(int s=-1;s<=1;s+=2)Ball(p,shoe,s*.045f,1.576f,.118f,.009f,.007f,.008f);
  if(dress||kid){
   var straw=Paint("E3BD75",.1f,55);Ball(p,straw,0,1.672f,0,.234f,.022f,.242f);
   Ball(p,straw,0,1.701f,0,.139f,.093f,.148f);Cyl(p,navy,0,1.705f,0,.146f,.028f);
  }
  for(int side=-1;side<=1;side+=2){
   Ball(p,skin,.113f*side,1.568f,.005f,.019f,.034f,.023f);
   Ball(p,shoe,.087f*side,1.633f,.068f,.032f,.052f,.043f);
   if(dress)Ball(p,shoe,.097f*side,1.534f,-.061f,.053f,.123f,.083f);
  }
  Ball(p,skin,0,1.547f,.127f,.015f,.023f,.018f);
  for(int mouth=-2;mouth<=2;mouth++)Ball(p,Paint("A25244"),.011f*mouth,1.511f+.0016f*mouth*mouth,.115f,.007f,.0035f,.004f);
  for(int button=0;button<4;button++)Ball(p,cream,0,1.289f-.076f*button,.122f,.009f);
  if(!dress)Cyl(p,pants,0,.974f,0,.171f,.047f).localScale=P(.357f,.024f,.241f);
  return p;
 }
}
