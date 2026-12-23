using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// The 4th and the 3rd floor: what lies in their capsules, and what stood in the aisles in those days.
public partial class PeelStudio {
 // the slip of the 4th floor: the empty capsules find the way to the contraption by themselves
 void Post68(){if(d.rooftop||riding||opening!=0||Core63(3)<=0||d.stored<=0)return;SendShells63();}
 void MakeRooms68(Transform g,int id){
  Material red=Paint("D8362A",.45f),cream=Paint("FFF6E0",.3f),wood=Paint("C79A5B",.25f),brown=Paint("7A4526",.4f),gold=Paint("E0A63A",.95f),silver=Paint("CFD6D8",.95f),dark=Paint("2A2422",.35f),blue=Paint("2F6FA8",.5f),paper=Paint("F7EBCB",.12f),pink=Paint("F2A0A8",.2f),white=Paint("FFFFFF",.3f),line=Paint("9A7B5A",.1f);
  switch(id){
   case 24:{ // the slip of the sofa, a corner turned up, the stamp in red
     g.localEulerAngles=P(0,-10,6);
     Part63(g,400,()=>Skin63(14,18,(u,v)=>{float x=-.30f+.60f*u,y=-.40f+.80f*v,k=Max(0,u+v-1.62f);return P(x-.25f*k,y-.25f*k,-.9f*k*k-.012f*Sin(v*5));}),paper);
     Word(g,"配 達 票",P(-.02f,.29f,-.030f),.105f,"8A2A1E");for(int i=0;i<6;i++)Box(g,line,0,.20f-.085f*i,-.018f,.50f,.005f,.003f);
     Word(g,"ソファ　一台",P(-.03f,.155f,-.026f),.066f,"3A2A24");Word(g,"四階　暮らしの部屋",P(0,.070f,-.026f),.046f,"3A2A24");Word(g,"六十年十月十三日",P(0,-.015f,-.026f),.046f,"3A2A24");
     Ball(g,Paint("5A3A2A",.3f),-.17f,-.155f,-.018f,.085f,.055f,.004f);Ball(g,Paint("5A3A2A",.3f),-.10f,-.125f,-.018f,.055f,.06f,.004f);for(int s=-1;s<=1;s+=2)Ball(g,dark,-.135f+.075f*s,-.215f,-.020f,.024f,.024f,.004f);
     Part63(g,401,()=>Turn63(Pts63(.072f,-.004f,.080f,0,.072f,.004f,.064f,0,.072f,-.004f),40),red,P(.15f,-.23f,-.026f),P(-90,0,0));Word(g,"済",P(.15f,-.23f,-.036f),.085f,"C4281C");
     for(int i=0;i<9;i++)Cyl(g,dark,-.24f+.06f*i,.385f,.0f,.006f,.012f,true);}break;
   case 25:{ // the pendulum of the clock
     g.localEulerAngles=P(0,-12,9);
     Box(g,wood,0,.12f,0,.040f,.62f,.022f);Box(g,gold,0,.43f,0,.052f,.05f,.030f);Part63(g,404,()=>Wire63(new[]{P(0,.45f,0),P(.03f,.49f,0),P(0,.53f,0),P(-.03f,.49f,0),P(0,.45f,0)},new[]{.010f},6),silver);
     Part63(g,405,()=>Turn63(Pts63(0,-.030f,.12f,-.034f,.20f,-.022f,.215f,0,.20f,.022f,.12f,.034f,0,.030f),64),gold,P(0,-.25f,0),P(-90,0,0));Part63(g,406,()=>Turn63(Pts63(.15f,-.030f,.158f,-.038f,.166f,-.030f),64),brown,P(0,-.25f,-.0f),P(90,0,0));
     for(int i=0;i<8;i++){float a=i*PI/4;Ball(g,Paint("F6D27A",1),.075f*Sin(a),-.25f+.075f*Cos(a),-.034f,.030f,.030f,.008f);}Ball(g,brown,0,-.25f,-.036f,.028f,.028f,.010f);Cyl(g,silver,0,-.49f,0,.010f,.07f);Cyl(g,gold,0,-.505f,0,.026f,.020f);}break;
   case 26:{ // the tassel of a curtain
     g.localEulerAngles=P(0,0,-7);Material wine=Paint("A62B3A",.25f),deep=Paint("7C1D2B",.2f);
     Part63(g,410,()=>{var l=new V[44];for(int i=0;i<44;i++){float t=i/43f,a=t*2*PI;l[i]=P(.17f*Sin(a),.40f-.13f*Cos(a),.02f*Sin(a*2));}return Wire63(l,new[]{.018f},7);},gold);
     Part63(g,411,()=>Turn63(Pts63(0,.27f,.05f,.26f,.09f,.21f,.10f,.15f,.075f,.10f,.06f,.08f,0,.08f),36,18,.10f,.09f,.25f),wine);Part63(g,412,()=>Turn63(Pts63(.058f,.055f,.085f,.06f,.09f,.075f,.085f,.092f,.06f,.095f),36),gold);
     for(int i=0;i<34;i++){float a=i*2.39996f,r=.028f+.055f*Sqrt(i/34f),w=.055f+.115f*Sqrt(i/34f);V p=P(r*Sin(a),.07f,r*Cos(a)),q=P(w*Sin(a),-.40f-.03f*(i%4),w*Cos(a));int k=i%6;var t=Part63(g,413,()=>Turn63(Pts63(0,-.5f,.0125f,-.5f,.0135f,.0f,.010f,.5f,0,.5f),7),k==0?gold:k<4?wine:deep,(p+q)*.5f);t.localScale=P(1,(p-q).magnitude,1);t.localRotation=Quaternion.FromToRotation(V.up,p-q);}}break;
   case 27:{ // a drawer knob of china, a flower on it
     g.localEulerAngles=P(0,-26,0);
     Box(g,brown,0,0,.10f,.80f,.62f,.05f);Box(g,wood,0,0,.072f,.70f,.52f,.012f);Part63(g,416,()=>Turn63(Pts63(0,0,.17f,0,.18f,.012f,.16f,.03f,.09f,.04f,.05f,.07f,.05f,.12f,0,.12f),48),gold,P(0,0,.070f),P(-90,0,0));
     Part63(g,417,()=>Turn63(Pts63(0,.10f,.07f,.11f,.15f,.15f,.19f,.21f,.18f,.27f,.12f,.31f,0,.325f),56),Paint("FFFDF4",.9f),P(0,0,.070f),P(-90,0,0));
     for(int i=0;i<6;i++){float a=i*PI/3;Ball(g,Paint("4E86C6",.7f),.058f*Sin(a),.058f*Cos(a),-.248f,.034f,.034f,.008f);}Ball(g,Paint("F2C14A",.7f),0,0,-.257f,.026f,.026f,.008f);for(int s=-1;s<=1;s+=2)Ball(g,Paint("5F8F3E",.6f),.105f*s,-.055f,-.232f,.040f,.017f,.008f).localEulerAngles=P(0,24*s,30*s);}break;
   case 28:{ // a cushion small enough for a hand
     g.localEulerAngles=P(-52,16,0);Material cloth=Paint("3F6FA0",.1f),dye=Paint("F4EAD0",.1f);
     Part63(g,420,()=>Skin63(28,28,(u,v)=>{float x=2*u-1,y=2*v-1,e=(1-Pow(Abs(x),4))*(1-Pow(Abs(y),4)),pin=Exp(-(x*x+y*y)*22);return P(.40f*x*(1-.06f*(1-y*y)),.115f*Sqrt(Max(0,e))*(1-.55f*pin),.40f*y*(1-.06f*(1-x*x)));}),cloth);
     Part63(g,421,()=>Skin63(28,28,(u,v)=>{float x=2*u-1,y=2*v-1,e=(1-Pow(Abs(x),4))*(1-Pow(Abs(y),4));return P(.40f*x*(1-.06f*(1-y*y)),-.075f*Sqrt(Max(0,e)),.40f*y*(1-.06f*(1-x*x)));}),Paint("2C5078",.1f));
     for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++)if(i!=0||j!=0)for(int k=0;k<5;k++){float a=k*2*PI/5,x=.23f*i+.034f*Sin(a),z=.23f*j+.034f*Cos(a),q=1-Pow(Abs(x)/.4f,4),w=1-Pow(Abs(z)/.4f,4);Ball(g,dye,x,.117f*Sqrt(Max(0,q*w)),z,.020f,.005f,.020f);}
     Ball(g,dye,0,.060f,0,.022f,.010f,.022f);for(int c=0;c<4;c++){float sx=c%2==0?1:-1,sz=c<2?1:-1;for(int k=0;k<4;k++){var t=Cyl(g,dye,sx*(.400f+.012f*k),-.01f,sz*(.418f-.012f*k),.006f,.10f);t.localEulerAngles=P(62*sz,0,-62*sx);}}}break;
   case 29:{ // a frame, the shop in it on its last week
     g.localEulerAngles=P(-8,-16,0);Box(g,Paint("E9E1CE",.1f),0,0,0,.54f,.42f,.016f);
     for(int s=-1;s<=1;s+=2){Round(g,brown,0,.245f*s,0,.70f,.085f,.06f,.02f);Round(g,brown,.31f*s,0,0,.085f,.56f,.06f,.02f);Box(g,gold,0,.198f*s,-.028f,.56f,.012f,.012f);Box(g,gold,.262f*s,0,-.028f,.012f,.40f,.012f);}
     Box(g,Paint("9CCBE2",.15f),0,.07f,-.012f,.50f,.24f,.006f);Box(g,Paint("B7AE9C",.1f),0,-.13f,-.012f,.50f,.16f,.006f);Box(g,Paint("E9D9B6",.1f),0,.025f,-.018f,.36f,.25f,.008f);Box(g,red,0,.150f,-.024f,.38f,.045f,.008f);Word(g,"八 花",P(0,.150f,-.036f),.040f,"FFF6D9");for(int i=0;i<10;i++)Box(g,Paint("5B7F92",.6f),-.135f+.0675f*(i%5),.085f-.065f*(i/5),-.024f,.042f,.040f,.004f);
     for(int s=-1;s<=1;s++){Ball(g,s==0?Paint("E2574A",.1f):s<0?Paint("41658C",.1f):Paint("F4E4B8",.1f),.085f*s,-.125f+(s==0?-.025f:0),-.028f,.026f,s==0?.045f:.065f,.006f);Ball(g,Paint("F0C49C",.1f),.085f*s,-.040f+(s==0?-.04f:0),-.030f,.022f,.022f,.006f);Ball(g,s>0?Paint("E9C66E",.1f):dark,.085f*s,-.024f+(s==0?-.04f:0),-.030f,s>0?.036f:.024f,.012f,.007f);}
     Box(g,brown,0,-.05f,.12f,.12f,.44f,.02f).localEulerAngles=P(-24,0,0);}break;
   case 30:{ // one red shoe; the other is still in the box
     g.localEulerAngles=P(-10,-38,0);Material leather=Paint("DB2B26",.85f),inside=Paint("F6DDC0",.1f),sole=Paint("8A5A34",.2f);var s=Group(g,"shoe",P(0,-.10f,0));s.localScale=V.one*1.12f;
     float Wide(float t)=>t<.35f?Lerp(.115f,.105f,t/.35f):Lerp(.105f,.150f,Smooth((t-.35f)/.35f));
     Part63(s,430,()=>Skin63(40,16,(u,v)=>{float a=u*2*PI,t=.5f-.5f*Cos(a),w=Wide(t)*Sqrt(Max(0,1-Pow(Abs(2*t-1),3.2f))),side=Sin(a)>=0?1:-1,h=Lerp(.150f,.090f,Smooth(t/.55f));if(t>.60f)h=Lerp(.090f,.115f,Smooth((t-.60f)/.2f));float k=Sin(v*PI*.5f),cover=t>.58f?Smooth((t-.58f)/.18f):0,inw=Lerp(1-.10f*v,Cos(v*PI*.5f),cover);return P(-.34f+.68f*Lerp(t,.70f+(t-.70f)*(1-.55f*v*cover),cover),h*k*(1+.12f*cover*v),side*w*inw);}),leather);
     Part63(s,431,()=>{var o=new Vector2[48];for(int i=0;i<48;i++){float a=i*2*PI/48,t=.5f-.5f*Cos(a),w=Wide(t)*Sqrt(Max(0,1-Pow(Abs(2*t-1),3.2f)))*1.04f;o[i]=new Vector2(-.35f+.70f*t,(Sin(a)>=0?1:-1)*w);}return Cut63(o,.030f,.010f,new Vector2(0,0));},sole,P(0,-.012f,0),P(90,0,0));
     Ball(s,inside,-.12f,.045f,0,.20f,.030f,.085f);for(int q=0;q<5;q++)Box(s,sole,-.225f+.014f*q-.028f,-.042f,0,.10f,.040f,.17f-.012f*Abs(q-2));
     Part63(s,432,()=>{var l=new V[22];for(int i=0;i<22;i++){float a=PI*i/21;l[i]=P(-.045f,.085f+.052f*Pow(Sin(a),.7f),.118f*Cos(a));}return Wire63(l,new[]{.020f},8);},leather);Ball(s,gold,-.045f,.108f,-.128f,.024f,.024f,.012f);
     for(int q=-1;q<=1;q+=2)Ball(s,cream,.205f,.128f,.034f*q,.034f,.016f,.028f);Ball(s,gold,.205f,.136f,0,.016f,.012f,.016f);}break;
   case 31:{ // a button cut from a shell
     g.localEulerAngles=P(-28,-22,0);Material pearl=Paint("EAF2EE",1),gleam=Paint("BFE0E4",1),rose=Paint("F3D3DC",1);
     Part63(g,440,()=>Turn63(Pts63(0,-.035f,.33f,-.045f,.37f,-.02f,.38f,.01f,.36f,.04f,.30f,.045f,.25f,.020f,0,.012f),72),pearl,V.zero,P(-90,0,0));
     for(int i=0;i<14;i++){float a=i*2.4f,r=.08f+.21f*((i*5)%14)/14f;Ball(g,i%2==0?gleam:rose,r*Sin(a),r*Cos(a),-.018f-(r>.24f?.018f:0),.075f,.030f,.006f).localEulerAngles=P(0,0,i*37);}
     for(int i=0;i<4;i++){float a=(i+.5f)*PI/2;Cyl(g,dark,.085f*Sin(a),.085f*Cos(a),-.016f,.032f,.012f,true);}for(int s=-1;s<=1;s+=2)Part63(g,441,()=>Wire63(new[]{P(-.06f,-.06f,-.02f),P(-.03f,-.03f,-.036f),P(.03f,.03f,-.036f),P(.06f,.06f,-.02f)},new[]{.011f},6),blue,V.zero,P(0,0,s>0?0:90));}break;
   case 32:{ // the ribbon of a straw hat, a daisy on it
     g.localEulerAngles=P(0,-8,-4);Material silk=Paint("2E64A8",.45f),back=Paint("234E86",.35f);
     for(int s=-1;s<=1;s+=2){int q=s;Part63(g,450+(s+1)/2,()=>Skin63(26,6,(u,v)=>{float a=u*2*PI,w=.105f*(.45f+.55f*Sin(u*PI));return P(q*(.02f+.17f*(1-Cos(a))),.06f*Sin(a)+.05f*Sin(u*PI)+(v-.5f)*2*w,-.045f*Sin(a)-.01f);}),silk,P(0,.08f,0));
      Part63(g,452+(s+1)/2,()=>Skin63(24,6,(u,v)=>{float w=.070f+.022f*u,cut=u>.94f?.05f*(1-Abs(2*v-1)):0;return P(q*(.02f+.15f*u+.035f*Sin(u*7)+(v-.5f)*2*w),-.02f-.46f*u+cut,.035f*Sin(u*8+q));}),s<0?silk:back,P(0,.07f,0));}
     Round(g,silk,0,.08f,-.03f,.12f,.15f,.09f,.03f);for(int i=0;i<10;i++){float a=i*PI/5;Ball(g,white,.082f*Sin(a),.08f+.082f*Cos(a),-.092f,.024f,.056f,.010f).localEulerAngles=P(0,0,-a*Rad2Deg);}Ball(g,Paint("F2B92E",.3f),0,.08f,-.102f,.042f,.042f,.020f);}break;
   case 33:{ // a thimble
     g.localEulerAngles=P(-14,0,12);Material brass=Paint("E3BC62",1),pit=Paint("8A6A2A",.6f);
     Part63(g,460,()=>Turn63(Pts63(.235f,-.33f,.265f,-.335f,.275f,-.31f,.258f,-.285f,.245f,-.27f,.215f,.08f,.200f,.19f,.165f,.27f,.10f,.315f,0,.33f),56),brass);Part63(g,461,()=>Turn63(Pts63(.250f,-.235f,.256f,-.225f,.248f,-.215f),56),pit);
     for(int row=0;row<8;row++)for(int i=0;i<16;i++){float y=-.13f+.050f*row,a=(i+row*.5f)*PI/8,r=y<.08f?Lerp(.236f,.215f,(y+.27f)/.35f):Lerp(.215f,.200f,(y-.08f)/.11f);if(y>.19f)r=Lerp(.200f,.165f,(y-.19f)/.08f);var b=Ball(g,pit,(r+.001f)*Sin(a),y,(r+.001f)*Cos(a),.012f,.012f,.004f);b.localEulerAngles=P(0,a*Rad2Deg,0);}
     for(int i=0;i<14;i++)Ball(g,pit,.115f*Sqrt(i/14f)*Sin(i*2.4f),.329f-.09f*(i/14f)*.12f,.115f*Sqrt(i/14f)*Cos(i*2.4f),.011f,.004f,.011f);
     Part63(g,462,()=>{var l=new V[70];for(int i=0;i<70;i++){float t=i/69f,a=t*5*PI;l[i]=P((.272f+.012f*t)*Sin(a),-.315f+.03f*t,(.272f+.012f*t)*Cos(a));}return Wire63(l,new[]{.008f},5);},red);}break;
   case 34:{ // a tape measure, half unrolled
     g.localEulerAngles=P(0,-14,0);Material tape=Paint("F6D452",.35f),ink=Paint("2A2422",.1f);
     Part63(g,470,()=>Skin63(150,3,(u,v)=>{float r,a;V p;if(u<.70f){float t=u/.70f;a=-t*9*PI;r=.065f+.165f*t;p=P(-.12f+r*Sin(a),.08f-r*Cos(a),0);}else{float t=(u-.70f)/.30f;p=P(-.12f+.60f*t,.31f-.62f*t*t+.09f*Sin(t*6),0);}return p+P(0,0,(v-.5f)*.15f);}),tape);
     for(int i=0;i<13;i++){float t=(i+1)/14f;V p=P(-.12f+.60f*t,.31f-.62f*t*t+.09f*Sin(t*6),0),n=P(.60f,-1.24f*t+.54f*Cos(t*6),0).normalized;var m=Box(g,ink,p.x,p.y,-.055f+(i%5==0?.018f:0),.006f,.026f,i%5==0?.075f:.038f);m.localRotation=Quaternion.LookRotation(V.forward,V.Cross(V.forward,n));}
     Box(g,silver,.485f,-.255f,0,.045f,.030f,.155f).localEulerAngles=P(0,0,-58);Cyl(g,silver,-.12f,.08f,0,.050f,.17f,true);Ball(g,red,-.12f,.08f,-.088f,.026f,.026f,.008f);}break;
   default:{ // a ball of wool with its needles
     g.localEulerAngles=P(0,-12,0);Material wool=Paint("E07A5F",.05f,24),soft=Paint("EE9A82",.05f,24),stick=Paint("D9B27A",.3f);Ball(g,wool,0,-.05f,0,.262f);
     for(int k=0;k<9;k++){int q=k;Part63(g,480+k,()=>{var l=new V[56];var turn=Quaternion.Euler(q*41,q*67,q*29);for(int i=0;i<56;i++){float a=i/55f*2*PI;l[i]=turn*P(.272f*Cos(a)*Cos(.18f*Sin(a*3+q)),.272f*Sin(.18f*Sin(a*3+q)),.272f*Sin(a)*Cos(.18f*Sin(a*3+q)))+P(0,-.05f,0);}return Wire63(l,new[]{.018f},6);},k%3==0?soft:wool);}
     for(int s=-1;s<=1;s+=2){var n=Group(g,"needle",P(.02f*s,.02f,.02f*s));n.localEulerAngles=P(18*s,0,34*s);Cyl(n,stick,0,.06f,0,.014f,.98f);Ball(n,red,0,.56f,0,.036f);}
     Part63(g,490,()=>{var l=new V[40];for(int i=0;i<40;i++){float t=i/39f;l[i]=P(.10f+.40f*t,-.30f+.03f*Sin(t*9),-.20f-.10f*t+.05f*Sin(t*7));}return Wire63(l,new[]{.015f},6);},wool);}break;
  }
 }
 // ---- the rooms to live in (18-22) and the clothes of the summer (23-27)
 void Rooms68(int k){
  Material red=Paint("D63B2A",.55f),white=Paint("FFF6E4",.4f),blue=Paint("3E8FC4",.5f),pink=Paint("FF9DB8",.35f),yellow=Paint("FFC93C",.5f),sky=Paint("93C8E4",.4f),brown=Paint("7A4526",.4f),lime=Paint("58B368",.6f),glow=lightBox;
  void Board(string msg,float y,float w,Material back,float size=.15f){for(int s=-1;s<=1;s+=2)Disc(gold,s*w*.42f,y/2,.42f,.022f,y);D(gold,0,y,.40f,w+.07f,.37f,.05f);D(back,0,y,.372f,w,.30f,.03f);for(int j=0;j<9;j++)Oval(glow,(j-4)*w/8.6f,y+.215f,.385f,.028f,.028f,.028f);Word67(1,msg,P(0,y,.35f),size);}
  switch(k){
   case 18:{ // the sofa and a lamp to read by
    var cloth=Paint("B8583E",.12f,24);var dark=Paint("96442F",.12f,24);D(brown,0,.12f,.04f,1.34f,.07f,.66f);for(int s=-1;s<=1;s+=2){for(int q=-1;q<=1;q+=2)Disc(gold,s*.60f,.05f,.04f+q*.26f,.028f,.10f);Oval(cloth,s*.63f,.40f,0,.10f,.26f,.36f);Oval(cloth,s*.29f,.40f,-.05f,.30f,.12f,.33f);Oval(cloth,s*.29f,.74f,.24f,.30f,.30f,.13f);for(int b=0;b<3;b++)Oval(dark,s*.29f+(b-1)*.15f,.78f,.115f,.020f,.020f,.012f);}
    D(dark,0,.24f,.02f,1.22f,.18f,.62f);Oval(yellow,-.42f,.63f,-.02f,.17f,.17f,.07f,14);Oval(sky,.44f,.62f,-.02f,.16f,.16f,.07f,-12);Disc(gold,.62f,1.0f,.32f,.016f,1.1f);Disc(white,.62f,1.52f,.32f,.17f,.22f);Oval(glow,.62f,1.50f,.32f,.13f,.09f,.13f);Board("ソ フ ァ",1.95f,1.2f,Paint("2E6F6A",.4f),.17f);break;}
   case 19:{ // the table everybody fell asleep at
    D(Paint("B9A56E",.1f,24),0,.05f,0,1.46f,.10f,1.06f);for(int s=-1;s<=1;s++)D(Paint("5E7044",.1f),s*.48f,.103f,0,.025f,.006f,1.06f);var quilt=Paint("C9483F",.1f,24);D(quilt,0,.27f,0,1.10f,.30f,.80f);for(int j=0;j<14;j++)Oval(j%2==0?quilt:Paint("B53C35",.1f,24),.58f*Cos(j*PI/7),.17f,.43f*Sin(j*PI/7),.15f,.09f,.13f);for(int j=0;j<12;j++)Oval(white,-.45f+.082f*j,.28f+.05f*(j%2),-.405f,.030f,.030f,.006f);
    D(brown,0,.45f,0,.86f,.055f,.62f);Disc(white,-.05f,.50f,-.02f,.15f,.03f);for(int j=0;j<6;j++){float a=j*PI/3;Oval(Paint("F59A2E",.5f),-.05f+(j<5?.075f*Cos(a):0),.545f+(j<5?0:.06f),-.02f+(j<5?.075f*Sin(a):0),.050f,.042f,.050f);}Disc(sky,.27f,.51f,-.14f,.042f,.07f);Disc(lime,.27f,.547f,-.14f,.036f,.006f);
    for(int s=-1;s<=1;s+=2)D(Paint("3F6FA0",.1f),s*.62f,.14f,-.30f,.28f,.07f,.28f);Board("こ た つ",1.78f,1.2f,red,.17f);break;}
   case 20:{ // clocks, all of them at ten
    D(white,0,.30f,.06f,1.40f,.60f,.60f);D(gold,0,.61f,.06f,1.44f,.03f,.64f);void Face(float x,float y,float z,float r){Disc(gold,x,y,z,r*1.12f,.03f,true);Disc(cream,x,y,z-.018f,r,.02f,true);for(int h=0;h<12;h++)D(jet,x+r*.80f*Sin(h*PI/6),y+r*.80f*Cos(h*PI/6),z-.031f,.010f,h%3==0?r*.20f:r*.10f,.004f,-h*30);D(jet,x-r*.22f,y+r*.127f,z-.034f,.018f,r*.50f,.005f,60);D(jet,x,y+r*.33f,z-.037f,.013f,r*.68f,.005f,0);Oval(red,x,y,z-.040f,.018f,.018f,.006f);}
    D(brown,-.44f,1.24f,.10f,.38f,1.24f,.26f);D(Paint("5C3018",.4f),-.44f,1.90f,.10f,.44f,.09f,.32f);D(jet,-.44f,.98f,-.035f,.24f,.56f,.012f);Disc(gold,-.44f,.90f,-.046f,.075f,.02f,true);D(gold,-.44f,1.10f,-.046f,.016f,.34f,.008f);Face(-.44f,1.62f,-.036f,.145f);
    D(brown,.06f,.84f,.02f,.40f,.44f,.22f);Oval(brown,.06f,1.05f,.02f,.20f,.13f,.11f);Face(.06f,.88f,-.098f,.13f);D(Paint("F6E7C4",.2f),.50f,.80f,.02f,.24f,.36f,.18f);D(red,.50f,1.02f,.02f,.32f,.06f,.26f);Oval(red,.50f,1.05f,.02f,.13f,.07f,.11f);Face(.50f,.80f,-.075f,.085f);Disc(jet,.50f,.93f,-.075f,.032f,.012f,true);for(int s=-1;s<=1;s+=2){Disc(chrome,.50f+s*.05f,.56f,-.30f,.004f,.24f);Oval(brown,.50f+s*.05f,.44f+.05f*s,-.30f,.024f,.055f,.024f);}
    Board("と け い",2.18f,1.2f,blue,.16f);break;}
   case 21:{ // a bed made for a photograph
    D(brown,0,.24f,.02f,1.36f,.20f,.92f);for(int s=-1;s<=1;s+=2){Disc(brown,s*.64f,.34f,-.42f,.045f,.68f);Oval(gold,s*.64f,.72f,-.42f,.055f,.055f,.055f);Disc(brown,s*.64f,.55f,.44f,.045f,1.10f);Oval(gold,s*.64f,1.13f,.44f,.055f,.055f,.055f);}D(brown,0,.78f,.44f,1.24f,.52f,.05f);D(Paint("93582F",.4f),0,.78f,.41f,1.04f,.36f,.02f);
    D(white,0,.41f,.02f,1.26f,.16f,.86f);var quilt=Paint("7FB2D6",.12f,24);Oval(quilt,0,.50f,-.14f,.64f,.10f,.33f);for(int j=0;j<18;j++)Oval(j%3==0?yellow:j%3==1?white:pink,-.50f+.20f*(j%6),.585f-.02f*Abs(j%6-2.5f),-.32f+.17f*(j/6),.036f,.012f,.036f);for(int s=-1;s<=1;s+=2)Oval(white,s*.30f,.56f,.27f,.25f,.09f,.13f);
    {var fur=Paint("B9824A",.05f,24);Oval(fur,.30f,.72f,.20f,.085f,.10f,.07f);Oval(fur,.30f,.87f,.19f,.078f,.074f,.068f);for(int s=-1;s<=1;s+=2){Oval(fur,.30f+.058f*s,.935f,.19f,.028f,.028f,.02f);Oval(jet,.30f+.028f*s,.885f,.122f,.009f,.010f,.006f);}}Board("ベ ッ ド",1.93f,1.2f,Paint("6C5AA0",.4f),.17f);break;}
   case 22:{ // the mirror of the bride
    D(brown,0,.42f,.12f,1.10f,.20f,.46f);for(int s=-1;s<=1;s+=2){D(brown,s*.42f,.32f,.12f,.26f,.62f,.44f);for(int q=0;q<3;q++){D(Paint("93582F",.4f),s*.42f,.12f+.19f*q,-.105f,.22f,.16f,.012f);Oval(gold,s*.42f,.12f+.19f*q,-.118f,.018f,.018f,.014f);}}D(Paint("5C3018",.4f),0,.65f,.12f,1.16f,.04f,.50f);
    var glass=Paint("CFE6EA",1);D(gold,0,1.20f,.24f,.50f,.98f,.03f);D(glass,0,1.20f,.220f,.44f,.92f,.012f);Oval(gold,0,1.72f,.24f,.16f,.06f,.03f);for(int s=-1;s<=1;s+=2){Detail(cube,gold,P(s*.42f,1.16f,.16f),P(.32f,.86f,.03f),0,s*32);Detail(cube,glass,P(s*.412f,1.16f,.142f),P(.27f,.80f,.012f),0,s*32);}
    for(int j=0;j<4;j++){Disc(j==0?pink:j==1?sky:j==2?white:Paint("C7A0D8",.7f),-.24f+.13f*j,.73f,.02f,.034f,.11f);Oval(gold,-.24f+.13f*j,.80f,.02f,.022f,.022f,.022f);}Disc(red,0,.36f,-.36f,.20f,.10f);Disc(gold,0,.17f,-.36f,.03f,.30f);Disc(gold,0,.03f,-.36f,.16f,.04f);Board("き ょ う だ い",2.04f,1.34f,pink,.13f);break;}
   case 23:{ // little shoes on steps, one pair with only one shoe in it
    for(int t=0;t<3;t++){D(t%2==0?white:sky,0,.19f+.21f*t,-.26f+.28f*t,1.40f,.38f+.42f*t,.28f);D(gold,0,.39f+.42f*t,-.26f+.28f*t,1.44f,.025f,.30f);for(int j=0;j<4;j++){float x=(j-1.5f)*.34f,y=.42f+.42f*t,z=-.28f+.28f*t;int c=(j*2+t*3)%6;bool one=t==1&&j==1;var m=one?red:Paint(colors[c],.6f);
      for(int s=-1;s<=1;s+=2){if(one&&s>0)continue;Oval(m,x+s*.058f,y+.035f,z-.045f,.046f,.036f,.062f);Oval(m,x+s*.058f,y+.043f,z+.050f,.043f,.046f,.050f);Oval(cream,x+s*.058f,y+.074f,z+.045f,.028f,.012f,.034f);D(jet,x+s*.058f,y+.004f,z,.080f,.012f,.20f);D(m,x+s*.058f,y+.078f,z+.002f,.088f,.014f,.024f);}}}
    D(white,-.17f,.36f+.42f,-.13f,.30f,.09f,.010f);Word67(1,"本日 七歩",P(-.17f,.78f,-.145f),.062f,"B3261E");Board("こ ど も の く つ",2.0f,1.44f,red,.13f);break;}
   case 24:{ // the family of the window, dressed for the sea
    Disc(white,0,.10f,0,.68f,.20f);Disc(gold,0,.205f,0,.70f,.02f);void Dummy(float x,float z,float h,Material cloth,int kind){float u=h/1.6f;Disc(gold,x,.24f+.32f*u,z,.016f,.60f*u);Disc(gold,x,.225f,z,.10f*u,.02f);
      if(kind==1)for(int j=0;j<6;j++)Disc(j%2==0?cloth:white,x,.24f+(.50f+.065f*j)*u,z,(.215f-.018f*j)*u,.066f*u);else for(int s=-1;s<=1;s+=2){Disc(cloth,x+s*.062f*u,.24f+.56f*u,z,.062f*u,.30f*u);}
      Oval(kind==1?cloth:white,x,.24f+1.02f*u,z,.145f*u,.20f*u,.10f*u);if(kind!=1)for(int j=0;j<4;j++)D(blue,x,.24f+(.90f+.075f*j)*u,z,.27f*u,.024f*u,.196f*u);for(int s=-1;s<=1;s+=2)Oval(kind==1?cloth:white,x+s*.17f*u,.24f+1.08f*u,z,.05f*u,.10f*u,.055f*u,s*20);
      Disc(cream,x,.24f+1.24f*u,z,.035f*u,.10f*u);Oval(cream,x,.24f+1.37f*u,z,.075f*u,.095f*u,.080f*u);Disc(yellow,x,.24f+1.44f*u,z,.17f*u,.016f);Oval(yellow,x,.24f+1.47f*u,z,.090f*u,.070f*u,.090f*u);Disc(kind==1?red:blue,x,.24f+1.452f*u,z,.093f*u,.026f);}
    Dummy(-.30f,.10f,1.52f,red,1);Dummy(.30f,.12f,1.60f,Paint("D9C7A0",.2f),0);Dummy(0,-.24f,1.05f,yellow,1);Oval(red,.52f,.36f,-.22f,.13f,.13f,.13f);Oval(white,.52f,.36f,-.24f,.05f,.135f,.12f);Board("な つ ふ く",2.12f,1.34f,sky,.15f);break;}
   case 25:{ // a tree of hats
    Disc(brown,0,.05f,0,.40f,.10f);Disc(brown,0,.95f,0,.035f,1.80f);for(int j=0;j<9;j++){float a=j*2.1f,y=.50f+.155f*j,r=.42f-.022f*j;V at=P(r*Cos(a),y,r*Sin(a));Detail(cube,brown,P(at.x*.5f,y-.05f,at.z*.5f),P(.022f,.022f,r),0,90-a*Rad2Deg);var m=j%3==0?yellow:j%3==1?white:Paint(colors[j%6],.2f);Disc(m,at.x,y,at.z,.205f,.018f);Oval(m,at.x,y+.045f,at.z,.115f,.090f,.115f);Disc(j%3==0?red:j%3==1?blue:cream,at.x,y+.030f,at.z,.120f,.034f);}
    Oval(yellow,0,1.92f,0,.12f,.09f,.12f);Disc(yellow,0,1.875f,0,.21f,.018f);Disc(red,0,1.905f,0,.125f,.034f);D(white,0,.30f,-.36f,.60f,.24f,.03f);Word67(1,"ぼうし",P(0,.30f,-.385f),.12f,"B3261E");break;}
   case 26:{ // the fitting room, the curtain half drawn
    for(int s=-1;s<=1;s+=2)D(white,s*.66f,1.0f,.06f,.05f,1.94f,.86f);D(white,0,1.0f,.47f,1.32f,1.94f,.04f);D(gold,0,1.98f,.06f,1.42f,.06f,.92f);D(Paint("D8C7A8",.1f,24),0,.04f,.06f,1.32f,.08f,.86f);D(gold,.18f,1.02f,.445f,.62f,1.48f,.02f);D(Paint("CFE6EA",1),.18f,1.02f,.430f,.56f,1.42f,.012f);
    Disc(gold,0,1.86f,-.34f,.018f,.001f);D(gold,0,1.86f,-.34f,1.32f,.030f,.030f);var silk=Paint("B23A48",.15f,24);for(int j=0;j<7;j++)Oval(j%2==0?silk:Paint("97303C",.15f,24),-.58f+.072f*j,1.0f,-.34f+.02f*(j%2),.050f,.86f,.045f);D(gold,-.37f,.92f,-.395f,.46f,.035f,.02f);
    Disc(red,.36f,.30f,.10f,.17f,.10f);Disc(gold,.36f,.16f,.10f,.03f,.20f);D(red,0,2.14f,-.36f,1.30f,.26f,.03f);Word67(1,"ご 試 着 室",P(0,2.14f,-.385f),.15f);break;}
   default:{ // rolls of cloth by the yard
    D(timber,0,.36f,-.08f,1.40f,.72f,.62f);D(gold,0,.73f,-.08f,1.44f,.03f,.66f);for(int j=0;j<7;j++){var m=Paint(colors[(j*5)%6],.12f,24);float x=-.54f+.18f*j;Detail(drum,m,P(x,1.18f+.04f*(j%3),.24f),P(.15f,.44f+.03f*(j%3),.15f),8);Detail(drum,cream,P(x,1.18f+.04f*(j%3),.24f),P(.05f,.47f+.03f*(j%3),.05f),8);}
    for(int j=0;j<3;j++){var m=Paint(colors[j*2],.12f,24);float x=-.40f+.40f*j;Detail(drum,m,P(x,.84f,-.06f),P(.19f,.17f,.19f),0,0,90);D(m,x,.755f,-.24f,.34f,.012f,.22f);D(m,x,.62f,-.396f,.34f,.26f,.012f);for(int q=0;q<5;q++)Oval(j==1?white:yellow,x-.13f+.065f*q,.66f-.08f*(q%2),-.405f,.018f,.018f,.004f);}
    D(yellow,.0f,.765f,-.33f,1.2f,.006f,.030f);for(int s=-1;s<=1;s+=2)Disc(chrome,.56f+.03f*s,.765f,-.16f,.026f,.012f);Board("ぬ の じ",1.98f,1.3f,lime,.16f);break;}
  }
 }
}
