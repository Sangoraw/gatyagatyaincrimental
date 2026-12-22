using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio {
 // The roof looks back from 2026, while the lobby in 1965 only shows the opening facade.
 void Exhibition(Transform root,bool terrace){
  var p=Group(root,"Photographer's window",terrace?P(trial?.6f:6.74f,0,21.5f):P(9.23f,0,-5.92f));
  if(!terrace)p.localEulerAngles=P(0,180);
  var frame=Paint("62371F",.27f,50);
  var teal=Paint("22665F",.38f,52);
  var roof=Paint("C3452D",.49f,52);
  var linen=Paint("FFF2D2",.2f,51);
  var film=Resources.Load<Texture2D>("Family32");
  for(int s=-1;s<=1;s+=2){
   Box(p,teal,s*2.22f,1.34f,0,.124f,2.68f,.15f);
   Box(p,steel,s*2.22f,.102f,0,.36f,.204f,.751f);
   for(int j=0;j<4;j++)Cyl(p,chrome,s*2.22f,.62f+.53f*j,-.101f,.024f,.04f,true);
  }
  Shadow(p,0,.026f,0,6.55f,1.89f);
  Box(p,frame,0,1.425f,.007f,4.356f,1.976f,.105f);
  Box(p,linen,0,1.427f,-.058f,4.231f,1.866f,.043f);
  Box(p,teal,0,2.094f,-.091f,4.28f,.41f,.032f);
  Word(p,terrace?"わたしの八花　　夏の写真展":"八 花 百 貨 店　　開 業 記 念",P(0,2.094f,-.12f),.196f);
  for(int j=-7;j<=7;j++){
   var cloth=j%2==0?roof:linen;
   Box(p,cloth,j*.332f,2.599f,-.217f,.333f,.071f,1.08f).localEulerAngles=P(-11,0);
   Box(p,cloth,j*.332f,2.411f,-.738f,.332f,.179f,.026f);
   Ball(p,cloth,j*.332f,2.334f,-.737f,.166f,.071f,.015f);
  }
  for(int j=0;j<4;j++){
   int id=new[]{1,0,2,3}[j];
   if(!terrace&&j>0)continue;
   float x=terrace?(j-1.5f)*1.02f:1.26f;
   Material art=Paint("FFFFFF",0,85+id);art.mainTexture=film;
   Box(p,brass,x,1.274f,-.116f,.967f,.967f,.052f);
   Box(p,milk,x,1.274f,-.151f,.942f,.942f,.022f);
   Form(p,quad,art,P(x,1.274f,-.166f),P(.873f,.873f,1));
   Word(p,new[]{"八月三十一日","赤いかご","はじめの一歩","最後のランチ"}[j],P(x,.667f,-.123f),.089f,"67391E");
  }
  if(!terrace){
   Word(p,"午前 十時　開店",P(-.66f,1.521f,-.103f),.264f,"AB3121");
   Word(p,"屋上遊園地　観覧車ご招待",P(-.66f,1.125f,-.103f),.186f,"155A4B");
   Word(p,"先着 百名様　　正面玄関にて",P(-.66f,.791f,-.103f),.127f,"5C342B");
   for(int s=-1;s<=1;s+=2){
    float x=s*4.67f;
    var flower=Group(root,"Florist",P(x,0,-5.87f));
    Shadow(flower,0,.02f,0,1.73f,1.65f);
    Cyl(flower,green,0,.38f,0,.374f,.76f);Cyl(flower,brass,0,.752f,0,.407f,.05f);
    for(int i=0;i<32;i++){
     float a=i*2.4f,r=.523f*Sqrt(i/32f);
     var tip=P(r*Cos(a),1.59f-.57f*r+.083f*Sin(i*5),r*Sin(a));
     Rod27(flower,leaf,P(0,.713f,0),tip,.012f);
     Form(flower,bead,leaf,tip*.84f,P(.081f,.189f,.05f)).localEulerAngles=P(i*18,i*4,48);
     for(int n=0;n<5;n++)Form(flower,bead,i%4==0?rose:i%4==1?peach:milk,tip+P(.047f*Sin(n*1.257f),.047f*Cos(n*1.257f),0),P(.048f,.047f,.045f));
     Form(flower,bead,lemon,tip+V.forward*.047f,V.one*.033f);
    }
    Box(flower,timber,0,1.51f,-.12f,.038f,1.14f,.028f);
    Box(flower,milk,0,1.965f,0,.861f,.428f,.037f);
    Word(flower,"祝　開 店",P(0,2.039f,.024f),.132f,"AB2F21",180);
    Word(flower,s<0?"八花商店会":"山田写真館",P(0,1.874f,.024f),.081f,"3D2317",180);
   }
  }
 }
}
