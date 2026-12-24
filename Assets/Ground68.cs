using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// The 2nd and the 1st floor: tools for the house, and the front door where it all began.
public partial class PeelStudio {
 // "opening" is the floor whose lights are coming back, and 0 means none: the ground floor is written as 8
 const int Ground68=8;
 int Healing68=>opening==Ground68?0:opening;
 bool HealsHere68(int f)=>opening!=0&&Healing68==f;
 bool Ended68=>trial&&Last63==0&&Lit63;                    // every light is back: only the front door is left
 void MakeGround68(Transform g,int id){
  Material red=Paint("D8362A",.45f),cream=Paint("FFF6E0",.3f),wood=Paint("C79A5B",.25f),brown=Paint("7A4526",.4f),gold=Paint("E0A63A",.95f),silver=Paint("CFD6D8",.95f),dark=Paint("2A2422",.35f),blue=Paint("2F6FA8",.5f),paper=Paint("F7EBCB",.12f),pink=Paint("F2A0A8",.2f),white=Paint("FFFFFF",.3f),line=Paint("9A7B5A",.1f),lime=Paint("6FA650",.4f);
  void Tag(string t,V at,float size,string ink,V turn){var f=Group(g,"tag",at);f.localEulerAngles=turn;Word(f,t,V.zero,size,ink);}
  void Flower(float x,float y,float z,float r,Material m,V turn){var f=Group(g,"flower",P(x,y,z));f.localEulerAngles=turn;for(int i=0;i<5;i++){float a=i*2*PI/5;Ball(f,m,r*.62f*Sin(a),r*.62f*Cos(a),0,r*.44f,r*.44f,.006f);}Ball(f,Paint("F6C644",.4f),0,0,-.004f,r*.30f,r*.30f,.007f);}
  switch(id){
   case 36:{ // the kettle with flowers
     g.localEulerAngles=P(-6,-18,0);Material enamel=Paint("F7F1E2",.9f);Part63(g,500,()=>Turn63(Pts63(0,-.30f,.27f,-.30f,.31f,-.27f,.325f,-.12f,.30f,.03f,.22f,.13f,.17f,.155f),56),enamel);Part63(g,501,()=>Turn63(Pts63(.300f,-.305f,.318f,-.285f,.322f,-.262f),56),red);
     Part63(g,502,()=>Turn63(Pts63(.185f,.150f,.17f,.165f,.10f,.20f,0,.21f),48),red);Ball(g,dark,0,.245f,0,.042f,.036f,.042f);
     Part63(g,503,()=>Wire63(new[]{P(-.27f,-.12f,0),P(-.36f,-.06f,0),P(-.42f,.05f,0),P(-.47f,.12f,0)},new[]{.062f,.050f,.036f,.032f},14),enamel);
     Part63(g,504,()=>{var l=new V[26];for(int i=0;i<26;i++){float a=PI*i/25;l[i]=P(.25f*Cos(a),.10f+.34f*Sin(a),0);}return Wire63(l,new[]{.014f},8);},silver);Part63(g,505,()=>{var l=new V[9];for(int i=0;i<9;i++){float a=PI*(.36f+.28f*i/8);l[i]=P(.25f*Cos(a),.10f+.34f*Sin(a),0);}return Wire63(l,new[]{.030f},10);},dark);
     for(int i=0;i<9;i++){float a=(i-2.0f)*40*Deg2Rad,y=i%2==0?-.10f:-.19f;Flower(.327f*Sin(a),y,-.327f*Cos(a),.066f,i%3==0?red:i%3==1?Paint("F2A53A",.4f):blue,P(0,-a*Rad2Deg,0));Ball(g,lime,.322f*Sin(a+.22f),y-.055f,-.322f*Cos(a+.22f),.030f,.013f,.012f);}}break;
   case 37:{ // an enamel mug, one chip in the rim
     g.localEulerAngles=P(-20,-28,4);Material enamel=Paint("4E86B8",.92f);Part63(g,510,()=>Turn63(Pts63(0,-.27f,.21f,-.27f,.235f,-.245f,.245f,.25f,.262f,.268f,.255f,.285f,.225f,.275f,.222f,-.235f,0,-.245f),56),enamel);Part63(g,511,()=>Turn63(Pts63(.243f,.248f,.264f,.268f,.256f,.288f,.222f,.277f),56),dark);
     Part63(g,512,()=>Turn63(Pts63(0,-.225f,.217f,-.225f,.219f,.262f),48),cream);Part63(g,513,()=>{var l=new V[18];for(int i=0;i<18;i++){float a=PI*i/17;l[i]=P(.235f+.150f*Sin(a),.13f*Cos(a)+.02f,0);}return Wire63(l,new[]{.026f},8);},enamel);
     for(int i=0;i<26;i++){float a=i*2.4f,y=-.20f+.40f*((i*7)%26)/26f;Ball(g,cream,.243f*Sin(a),y,.243f*Cos(a),.012f,.010f,.012f);}Ball(g,dark,-.10f,-.10f,-.224f,.030f,.022f,.010f);Ball(g,Paint("8A5A3A",.1f),-.10f,-.10f,-.231f,.016f,.012f,.006f);}break;
   case 38:{ // a wooden peg
     g.localEulerAngles=P(0,-62,0);g.localEulerAngles=P(8,-62,0);for(int s=-1;s<=1;s+=2){int q=s;var leg=Group(g,"leg",P(0,0,.052f*s));leg.localEulerAngles=P(5.5f*s,0,0);
      Part63(leg,520,()=>Cut63(Pts63(-.075f,-.42f,.075f,-.42f,.080f,.10f,.066f,.30f,.040f,.42f,-.040f,.42f,-.066f,.30f,-.080f,.10f),.062f,.016f),q<0?wood:Paint("B98A4A",.25f));for(int k=0;k<4;k++)Box(leg,line,-.045f+.030f*k,-.10f,-.0325f*1f,.003f,.56f,.002f);}
     Part63(g,521,()=>{var l=new V[90];for(int i=0;i<90;i++){float a=i/89f*6*2*PI;l[i]=P(-.075f+.150f*i/89f,.10f+.052f*Sin(a),.052f*Cos(a));}return Wire63(l,new[]{.011f},6);},silver);for(int s=-1;s<=1;s+=2)Part63(g,522,()=>Wire63(new[]{P(0,.10f,0),P(0,.02f,-.06f),P(0,-.02f,-.085f),P(.03f,-.02f,-.090f)},new[]{.011f},6),silver,P(.078f*s,0,0),P(0,s>0?0:180,0));
     Tag("は る",P(0,-.27f,-.112f),.062f,"5A3A2C",P(0,0,90));}break;
   case 39:{ // a box of matches, two of them out
     g.localEulerAngles=P(-24,-26,5);Box(g,Paint("E9D6AE",.1f),.11f,-.004f,0,.62f,.105f,.33f);Box(g,Paint("F4E8C8",.1f),0,0,0,.56f,.150f,.38f);Box(g,Paint("5A3226",.05f),0,0,-.1915f,.55f,.115f,.004f);
     Box(g,red,0,.0765f,0,.54f,.004f,.36f);Part63(g,530,()=>Turn63(Pts63(0,0,.125f,0,.13f,.002f,0,.004f),40),Paint("FFD24A",.2f),P(-.10f,.078f,0));for(int i=0;i<12;i++){float a=i*PI/6;Box(g,Paint("FFD24A",.2f),-.10f+.155f*Sin(a),.079f,.155f*Cos(a),.014f,.003f,.045f).localEulerAngles=P(0,a*Rad2Deg,0);}
     Tag("八花",P(.150f,.081f,0),.080f,"FFF6D9",P(90,0,0));
     for(int k=0;k<9;k++){Box(g,wood,.30f,.030f,-.13f+.032f*k,.26f,.018f,.018f);Ball(g,red,.425f,.030f,-.13f+.032f*k,.020f,.016f,.016f);}
     for(int k=0;k<2;k++){var m=Group(g,"match",P(-.06f+.22f*k,-.20f-.03f*k,-.16f));m.localEulerAngles=P(0,18-30*k,8-14*k);Box(m,wood,0,0,0,.44f,.020f,.020f);Ball(m,k==0?red:dark,.225f,0,0,.028f,.021f,.021f);}}break;
   case 40:{ // the brush that is called a turtle
     g.localEulerAngles=P(-34,-22,8);Material hair=Paint("9C6A36",.05f,24),hair2=Paint("7E5228",.05f,24);Ball(g,hair2,0,0,0,.30f,.12f,.19f);
     for(int i=0;i<420;i++){float y=1-2*(i+.5f)/420,r=Sqrt(1-y*y),a=i*2.39996f;V n=P(r*Cos(a),y,r*Sin(a));V p=P(n.x*.30f,n.y*.12f,n.z*.19f);var t=Box(g,i%3==0?hair2:hair,p.x+n.x*.03f,p.y+n.y*.03f,p.z+n.z*.03f,.010f,.105f,.010f);t.localRotation=Quaternion.FromToRotation(V.up,(P(n.x*.30f,n.y*1.1f,n.z*.55f)).normalized);}
     Part63(g,540,()=>{var l=new V[40];for(int i=0;i<40;i++){float a=i/39f*2*PI;l[i]=P(.345f*Cos(a),.0f,.235f*Sin(a));}return Wire63(l,new[]{.016f},7);},silver);Part63(g,541,()=>{var l=new V[24];for(int i=0;i<24;i++){float a=PI*i/23;l[i]=P(-.36f-.10f*Sin(a),.055f*Cos(a),0);}return Wire63(l,new[]{.014f},7);},silver);
     Box(g,cream,.02f,.215f,0,.24f,.012f,.13f);Tag("台所用",P(.02f,.223f,0),.042f,"B3261E",P(90,0,0));}break;
   case 41:{ // the hourglass of three minutes
     g.localEulerAngles=P(-6,-18,9);Material sand=Paint("F29BB0",.15f);for(int s=-1;s<=1;s+=2){Part63(g,550,()=>Turn63(Pts63(0,-.03f,.20f,-.03f,.215f,-.015f,.215f,.015f,.20f,.03f,0,.03f),40),wood,P(0,.36f*s,0));}
     for(int k=0;k<3;k++){float a=k*2*PI/3+.5f;Part63(g,551,()=>Turn63(Pts63(.012f,-.34f,.024f,-.24f,.014f,-.12f,.022f,0,.014f,.12f,.024f,.24f,.012f,.34f),14),brown,P(.172f*Sin(a),0,.172f*Cos(a)));}
     Part63(g,552,()=>Turn63(Pts63(.115f,-.325f,.130f,-.29f,.128f,-.20f,.085f,-.09f,.022f,-.015f,.018f,0,.022f,.015f,.085f,.09f,.128f,.20f,.130f,.29f,.115f,.325f),40),Paint("DDEFF2",1),V.zero,V.zero);
     Part63(g,553,()=>Turn63(Pts63(0,-.322f,.118f,-.322f,.1335f,-.285f,.1325f,-.21f,.07f,-.165f,0,-.135f),36),sand);Part63(g,554,()=>Turn63(Pts63(.0245f,.018f,.088f,.092f,.1155f,.150f,.06f,.140f,0,.125f),36),sand);Cyl(g,sand,0,-.06f,0,.007f,.15f);
     Word(g,"三 分",P(0,.36f,-.216f),.045f,"5A3A2C");}break;
   case 42:{ // the medal of the opening day
     g.localEulerAngles=P(0,-14,0);Part63(g,560,()=>Turn63(Pts63(0,-.034f,.29f,-.034f,.30f,-.048f,.335f,-.048f,.345f,-.034f,.345f,.034f,.335f,.048f,.30f,.048f,.29f,.034f,0,.034f),80),gold,P(0,-.06f,0),P(90,0,0));
     for(int i=0;i<48;i++){float a=i*2*PI/48;Ball(g,Paint("FFE08A",1),.318f*Sin(a),-.06f+.318f*Cos(a),-.047f,.011f,.011f,.007f);}
     for(int i=0;i<8;i++){float a=i*PI/4;Ball(g,Paint("FFDF88",1),.115f*Sin(a),-.02f+.115f*Cos(a),-.036f,.060f,.060f,.016f);}Ball(g,Paint("F4C44E",1),0,-.02f,-.044f,.066f,.066f,.018f);
     Word(g,"八 花 百 貨 店",P(0,-.215f,-.042f),.054f,"7A4A12");Word(g,"開業 1965",P(0,-.285f,-.042f),.042f,"7A4A12");Part63(g,561,()=>{var l=new V[24];for(int i=0;i<24;i++){float a=i/23f*2*PI;l[i]=P(.040f*Cos(a),.325f+.040f*Sin(a),0);}return Wire63(l,new[]{.011f},7);},gold);
     for(int s=-1;s<=1;s+=2){Box(g,s<0?red:Paint("B7281E",.3f),.060f*s,.44f,.006f*s,.085f,.24f,.008f).localEulerAngles=P(0,0,-24*s);}Box(g,gold,0,.545f,0,.26f,.035f,.02f);}break;
   case 43:{ // the little red wheel that came out first
     g.localEulerAngles=P(-6,-26,0);var w=Group(g,"wheel",P(0,.05f,0));for(int s=-1;s<=1;s+=2){int q=s;Part63(w,570,()=>{var l=new V[60];for(int i=0;i<60;i++){float a=i/59f*2*PI;l[i]=P(.31f*Sin(a),.31f*Cos(a),0);}return Wire63(l,new[]{.014f},7);},red,P(0,0,.055f*q));Part63(w,571,()=>{var l=new V[60];for(int i=0;i<60;i++){float a=i/59f*2*PI;l[i]=P(.17f*Sin(a),.17f*Cos(a),0);}return Wire63(l,new[]{.009f},6);},cream,P(0,0,.055f*q));
      for(int k=0;k<8;k++)Box(w,red,0,0,.055f*s,.010f,.61f,.010f).localEulerAngles=P(0,0,k*22.5f);for(int k=-1;k<=1;k+=2){var leg=Box(g,cream,.115f*k,-.17f,.095f*s,.026f,.50f,.020f);leg.localEulerAngles=P(0,0,27*k);}}
     for(int k=0;k<8;k++){float a=k*PI/4+.2f;V p=P(.31f*Sin(a),.31f*Cos(a)-.045f,0);var c=k%4==0?Paint("FFC93C",.5f):k%4==1?blue:k%4==2?cream:lime;Ball(w,c,p.x,p.y,0,.046f,.040f,.042f);Box(w,red,p.x,p.y+.032f,0,.088f,.014f,.090f);Cyl(w,gold,.31f*Sin(a),.31f*Cos(a),0,.010f,.13f,true);}
     Cyl(w,gold,0,0,0,.040f,.21f,true);Part63(g,572,()=>Cut63(RoundRect63(.52f,.26f,.05f),.045f,.012f),red,P(0,-.40f,0),P(90,0,0));Box(g,cream,0,-.373f,-.0f,.40f,.006f,.05f);}break;
   case 44:{ // a small bottle of scent
     g.localEulerAngles=P(-8,-24,0);Material glass=Paint("F1C3D6",1),amber=Paint("F0A85C",1);Part63(g,580,()=>Turn63(Pts63(0,-.30f,.20f,-.30f,.235f,-.27f,.245f,-.12f,.20f,.04f,.10f,.10f,.07f,.13f,.07f,.19f,.09f,.20f),10),glass);Part63(g,581,()=>Turn63(Pts63(.247f,-.20f,.253f,-.19f,.251f,-.02f,.215f,.0f),10),gold,P(0,-.02f,0),V.zero,1.0f);
     Part63(g,582,()=>Turn63(Pts63(.085f,.16f,.098f,.17f,.098f,.215f,.085f,.225f),32),gold);Part63(g,583,()=>Turn63(Pts63(0,.215f,.05f,.22f,.10f,.28f,.115f,.345f,.08f,.42f,0,.455f),9),amber);
     Round(g,cream,0,-.13f,-.238f,.24f,.15f,.012f,.03f);Word(g,"夏",P(0,-.125f,-.250f),.095f,"B3465E");Ball(g,gold,0,.10f,-.105f,.05f,.022f,.014f);for(int s=-1;s<=1;s+=2)Ball(g,Paint("E2574A",.4f),.055f*s,.10f,-.105f,.045f,.032f,.014f).localEulerAngles=P(0,0,22*s);}break;
   case 45:{ // a little box in the paper of the shop
     g.localEulerAngles=P(-26,-32,0);Material wrap=Paint("F4EAD2",.2f);Box(g,wrap,0,-.06f,0,.52f,.34f,.42f);for(int i=0;i<4;i++)for(int j=0;j<3;j++){Flower(-.19f+.127f*i,-.17f+.11f*j,-.2125f,.034f,(i+j)%2==0?red:Paint("EE9A3C",.3f),V.zero);if(j<3&&i<3)Flower(-.125f+.127f*i,.112f,-.13f+.13f*j,.034f,(i+j)%2==0?red:Paint("EE9A3C",.3f),P(90,0,0));}
     Material silk=Paint("2F8F86",.55f);Box(g,silk,.06f,-.06f,0,.058f,.348f,.428f);Box(g,silk,0,-.06f,.0f,.528f,.348f,.058f);for(int s=-1;s<=1;s+=2){int q=s;Part63(g,590+(s+1)/2,()=>Skin63(24,5,(u,v)=>{float a=u*2*PI,w=.040f*(.5f+.5f*Sin(u*PI));return P(q*(.09f*(1-Cos(a))),.055f*Sin(a)*.8f+.05f*Sin(u*PI),(v-.5f)*2*w-.02f*q*Sin(a));}),silk,P(.06f,.125f,0),P(0,25*s,0));Part63(g,592+(s+1)/2,()=>Skin63(14,4,(u,v)=>P(q*.17f*u+(v-.5f)*.055f,-.010f+.02f*Sin(u*5),-.13f*u+(v-.5f)*.03f)),silk,P(.06f,.125f,0));}Round(g,silk,.06f,.140f,0,.06f,.05f,.06f,.02f);}break;
   case 46:{ // a postcard of the shop in summer
     g.localEulerAngles=P(0,-10,7);Part63(g,600,()=>Cut63(RoundRect63(.76f,.52f,.02f),.012f,.003f),paper);Box(g,Paint("8FD0E8",.15f),0,.085f,-.009f,.70f,.29f,.003f);Ball(g,Paint("FFF6D8",.1f),.23f,.17f,-.011f,.045f,.045f,.003f);for(int i=0;i<3;i++)for(int j=0;j<3;j++)Ball(g,white,-.25f+.20f*i+.045f*j,.165f-.03f*(i%2),-.011f,.036f,.020f,.003f);
     Box(g,Paint("6FA08C",.1f),0,-.10f,-.010f,.70f,.10f,.003f);Box(g,Paint("F0DDB6",.1f),-.03f,.0f,-.012f,.32f,.25f,.004f);Box(g,red,-.03f,.115f,-.015f,.34f,.040f,.004f);Word(g,"八花",P(-.03f,.115f,-.022f),.036f,"FFF6D9");for(int i=0;i<15;i++)Box(g,Paint("5F88A0",.4f),-.15f+.06f*(i%5),.065f-.055f*(i/5),-.015f,.036f,.034f,.003f);
     {var w=Group(g,"wheel",P(.12f,.165f,-.014f));for(int k=0;k<6;k++)Box(w,red,0,0,0,.006f,.12f,.003f).localEulerAngles=P(0,0,k*30);Part63(w,601,()=>{var l=new V[30];for(int i=0;i<30;i++){float a=i/29f*2*PI;l[i]=P(.060f*Sin(a),.060f*Cos(a),0);}return Wire63(l,new[]{.005f},5);},red);}
     Word(g,"夏の八花より",P(-.10f,-.195f,-.010f),.052f,"3A5A7A");Box(g,Paint("E2574A",.2f),.29f,-.185f,-.009f,.085f,.105f,.004f);Box(g,paper,.29f,-.185f,-.012f,.060f,.080f,.004f);Ball(g,red,.29f,-.185f,-.014f,.020f,.020f,.003f);Part63(g,602,()=>{var l=new V[30];for(int i=0;i<30;i++){float a=i/29f*2*PI;l[i]=P(.055f*Sin(a),.055f*Cos(a),0);}return Wire63(l,new[]{.004f},5);},dark,P(.235f,-.155f,-.016f));}break;
   default:{ // the bell on the desk
     g.localEulerAngles=P(-16,-16,0);Part63(g,610,()=>Turn63(Pts63(0,-.33f,.32f,-.33f,.34f,-.31f,.33f,-.27f,.24f,-.24f,.07f,-.22f,0,-.22f),56),brown);Part63(g,611,()=>Turn63(Pts63(.305f,-.10f,.325f,-.115f,.330f,-.095f,.312f,-.02f,.26f,.09f,.17f,.165f,.07f,.195f,0,.20f),60),gold,P(0,-.085f,0));Cyl(g,dark,0,-.18f,0,.030f,.12f);Part63(g,612,()=>Turn63(Pts63(.332f,-.110f,.338f,-.10f,.330f,-.088f),60),Paint("FFE39A",1),P(0,-.085f,0));
     Cyl(g,silver,0,.140f,0,.030f,.07f);Ball(g,red,0,.190f,0,.062f,.045f,.062f);Box(g,cream,0,-.290f,-.346f,.26f,.055f,.014f);Word(g,"ご案内",P(0,-.290f,-.357f),.042f,"8A2A1E");}break;
  }
 }
 // ---- tools for the house (28-32) and the hall of the opening day (33-37)
 void Hall68(int k){
  Material red=Paint("D63B2A",.55f),white=Paint("FFF6E4",.4f),blue=Paint("3E8FC4",.5f),pink=Paint("FF9DB8",.35f),yellow=Paint("FFC93C",.5f),sky=Paint("93C8E4",.4f),brown=Paint("7A4526",.4f),lime=Paint("58B368",.6f),glow=lightBox,enamel=Paint("FBF4E4",.9f);
  void Board(string msg,float y,float w,Material back,float size=.15f){for(int s=-1;s<=1;s+=2)Disc(gold,s*w*.42f,y/2,.42f,.022f,y);D(gold,0,y,.40f,w+.07f,.37f,.05f);D(back,0,y,.372f,w,.30f,.03f);for(int j=0;j<9;j++)Oval(glow,(j-4)*w/8.6f,y+.215f,.385f,.028f,.028f,.028f);Word67(1,msg,P(0,y,.35f),size);}
  void Kettle(float x,float y,float z,float r,Material m,Material trim){Disc(m,x,y+r*.42f,z,r,r*.84f);Oval(m,x,y+r*.84f,z,r*.98f,r*.42f,r*.98f);Disc(trim,x,y+.012f,z,r*1.03f,.022f);Disc(trim,x,y+r*1.19f,z,r*.52f,.03f);Oval(jet,x,y+r*1.34f,z,r*.13f,r*.13f,r*.13f);D(m,x-r*1.15f,y+r*.80f,z,r*.62f,r*.20f,r*.20f,-38);for(int s=-1;s<=1;s+=2)Disc(chrome,x+s*r*.72f,y+r*1.28f,z,.010f,r*.80f);Oval(jet,x,y+r*1.68f,z,r*.74f,r*.075f,r*.09f);for(int j=0;j<3;j++)Oval(j%2==0?red:yellow,x+(j-1)*r*.52f,y+r*(.52f+.12f*(j%2)),z-r*Sqrt(1-Pow((j-1)*.52f,2))*.985f,r*.13f,r*.13f,.010f);}
  void Clock(float x,float y,float z,float r){Disc(gold,x,y,z,r*1.12f,.04f,true);Disc(cream,x,y,z-.022f,r,.02f,true);for(int h=0;h<12;h++)D(jet,x+r*.80f*Sin(h*PI/6),y+r*.80f*Cos(h*PI/6),z-.035f,.014f,h%3==0?r*.20f:r*.10f,.004f,-h*30);D(jet,x-r*.22f,y+r*.127f,z-.038f,.024f,r*.50f,.005f,60);D(jet,x,y+r*.33f,z-.041f,.018f,r*.68f,.005f);Oval(red,x,y,z-.045f,.024f,.024f,.006f);}
  switch(k){
   case 28:{ // kettles, the one with flowers on top
    for(int t=0;t<2;t++){Disc(white,0,.19f+.34f*t,0,.68f-.24f*t,.38f-.02f*t);Disc(gold,0,.385f+.335f*t,0,.70f-.24f*t,.022f);}for(int j=0;j<6;j++){float a=j*PI/3+.52f;Kettle(.55f*Cos(a),.40f,.55f*Sin(a),.105f,j%3==0?sky:j%3==1?yellow:lime,white);}Kettle(0,.735f,0,.27f,enamel,red);Board("や か ん",1.86f,1.26f,red,.17f);break;}
   case 29:{ // pots of enamel, one in the other
    D(timber,0,.30f,.02f,1.38f,.60f,.66f);D(gold,0,.61f,.02f,1.42f,.03f,.70f);Material[] m={red,blue,yellow,lime,enamel};for(int c=0;c<3;c++){float x=(c-1)*.45f,y=.625f;for(int t=0;t<3-c%2;t++){float r=.195f-.032f*t,h=.17f-.015f*t;var q=m[(c*2+t)%5];Disc(q,x,y+h/2,0,r,h);Disc(jet,x,y+h,0,r*1.03f,.014f);for(int s=-1;s<=1;s+=2)Oval(jet,x+s*(r+.03f),y+h*.68f,0,.042f,.016f,.045f);y+=h;}Disc(m[(c*2+2-c%2)%5],x,y+.012f,0,.125f,.022f);Oval(jet,x,y+.045f,0,.028f,.028f,.028f);}
    for(int j=0;j<5;j++){Disc(steel,-.50f+.25f*j,1.40f,.36f,.006f,.18f);Disc(j%2==0?jet:chrome,-.50f+.25f*j,1.20f,.34f,.095f-.008f*j,.03f,true);D(jet,-.50f+.25f*j,1.325f,.34f,.024f,.17f,.02f);}D(gold,0,1.49f,.36f,1.24f,.025f,.025f);Board("お な べ",1.88f,1.26f,blue,.17f);break;}
   case 30:{ // brooms, pails and feather dusters
    Disc(sky,0,.20f,0,.40f,.40f);Disc(white,0,.40f,0,.42f,.03f);for(int j=0;j<7;j++){float a=j*2*PI/7,x=.24f*Cos(a),z=.24f*Sin(a);Detail(drum,wood67(),P(x*1.3f,.95f,z*1.3f),P(.036f,.62f,.036f),Sin(a)*12,0,-Cos(a)*12);for(int q=-3;q<=3;q++)Detail(cube,Paint(q%2==0?"DDB35E":"C2913F",.1f,24),P(x*(1.92f)-Sin(a)*q*.030f,1.60f-.008f*Abs(q),z*(1.92f)+Cos(a)*q*.030f),P(.032f,.36f,.040f),Sin(a)*12+Cos(a)*q*4,0,-Cos(a)*12+Sin(a)*q*4);for(int q=-1;q<=1;q+=2)Detail(cube,Paint(j%2==0?"D63B2A":"3E8FC4",.2f),P(x*1.86f,1.545f+.05f*q,z*1.86f),P(.17f,.014f,.17f),0,-a*Rad2Deg,0);Detail(drum,red,P(x*1.76f,1.44f,z*1.76f),P(.085f,.030f,.085f),Sin(a)*12,0,-Cos(a)*12);}
    for(int s=-1;s<=1;s+=2){Disc(s<0?red:blue,s*.60f,.14f,-.16f,.16f,.28f);Disc(chrome,s*.60f,.285f,-.16f,.165f,.016f);Disc(jet,s*.60f,.288f,-.16f,.145f,.014f);}D(yellow,-.66f,.025f,.24f,.30f,.03f,.24f);D(yellow,-.66f,.075f,.35f,.30f,.09f,.03f);D(yellow,-.66f,.085f,.46f,.05f,.03f,.22f);D(white,0,.24f,-.415f,.52f,.20f,.02f);Word67(1,"ほうき",P(0,.24f,-.435f),.115f,"B3261E");break;}
   case 31:{ // cups and plates behind glass
    D(brown,0,.90f,.16f,1.36f,1.80f,.34f);D(Paint("F2E2C0",.2f),0,.96f,-.012f,1.24f,1.56f,.010f);D(brown,0,.16f,-.04f,1.36f,.32f,.42f);D(gold,0,1.82f,.10f,1.44f,.05f,.50f);for(int t=0;t<3;t++){D(brown,0,.36f+.47f*t,-.06f,1.28f,.03f,.24f);for(int j=0;j<5;j++){float x=(j-2)*.245f,y=.38f+.47f*t;if((j+t)%2==0){var m=t==1?sky:enamel;Disc(m,x,y+.15f,-.035f,.105f,.016f,true);Disc(t==1?white:blue,x,y+.15f,-.045f,.068f,.012f,true);Oval(red,x,y+.15f,-.055f,.022f,.022f,.006f);}else{var m=Paint(colors[(j+t*2)%6],.6f);Disc(m,x,y+.055f,-.08f,.052f,.09f);Disc(jet,x,y+.101f,-.08f,.045f,.006f);Oval(m,x+.062f,y+.055f,-.08f,.020f,.028f,.010f);}}}
    for(int s=-1;s<=1;s+=2)D(gold,s*.655f,.98f,-.19f,.022f,1.50f,.022f);D(white,0,2.02f,.02f,1.06f,.26f,.03f);Word67(1,"し ょ っ き",P(0,2.02f,-.005f),.13f,"B3261E");break;}
   case 32:{ // baskets on a pole
    Disc(brown,0,.05f,0,.44f,.10f);Disc(brown,0,1.0f,0,.030f,1.94f);var straw=Paint("D9A95A",.12f,24);var dark=Paint("B07C38",.12f,24);for(int t=0;t<4;t++)for(int j=0;j<3;j++){float a=j*2*PI/3+t*.9f,y=.42f+.42f*t,x=.34f*Cos(a),z=.34f*Sin(a);Disc(j%2==0?straw:dark,x,y,z,.18f-.012f*t,.17f);Disc(dark,x,y+.085f,z,.19f-.012f*t,.026f);Disc(jet,x,y+.092f,z,.155f-.012f*t,.018f);for(int s=-1;s<=1;s+=2)Disc(straw,x+s*.13f,y+.16f,z,.012f,.16f);Oval(straw,x,y+.245f,z,.145f,.020f,.020f);}
    D(white,0,.24f,-.40f,.52f,.20f,.02f);Word67(1,"かご",P(0,.24f,-.42f),.12f,"B3261E");Oval(red,0,1.99f,0,.06f,.06f,.06f);break;}
   case 33:{ // the desk where lost things and lost children are brought
    D(timber,0,.48f,.04f,1.42f,.96f,.56f);D(red,0,.98f,.02f,1.50f,.06f,.66f);D(gold,0,.945f,-.29f,1.46f,.02f,.03f);for(int j=-3;j<=3;j++)D(brown,j*.20f,.46f,-.245f,.016f,.80f,.012f);D(white,0,.52f,-.255f,.92f,.34f,.014f);Word67(1,"ご 案 内",P(0,.52f,-.275f),.18f,"B3261E");
    Disc(gold,-.44f,1.03f,-.10f,.085f,.022f);Oval(gold,-.44f,1.075f,-.10f,.078f,.052f,.078f);Oval(red,-.44f,1.135f,-.10f,.020f,.016f,.020f);D(jet,.40f,1.06f,.02f,.24f,.10f,.18f);Oval(jet,.40f,1.15f,.02f,.17f,.035f,.045f);Disc(white,.40f,1.115f,-.03f,.055f,.012f);D(Paint("FFFBEF",.1f),.02f,1.018f,-.08f,.30f,.010f,.20f);Disc(sky,.10f,1.10f,.16f,.05f,.16f);for(int j=0;j<5;j++)Oval(j%2==0?pink:yellow,.10f+.07f*Cos(j*1.3f),1.24f+.03f*(j%2),.16f+.07f*Sin(j*1.3f),.045f,.045f,.045f);Board("あ ん な い じ ょ",2.02f,1.44f,Paint("22665F",.4f),.125f);break;}
   case 34:{ // scent behind glass
    var glass=Paint("CFE6EA",1);D(Paint("C9506E",.3f),0,.36f,.04f,1.40f,.72f,.58f);D(gold,0,.735f,.04f,1.44f,.03f,.62f);D(glass,0,.80f,.04f,1.36f,.10f,.54f);D(gold,0,.86f,.04f,1.42f,.022f,.60f);string[] c={"F1A9C4","F0B45C","A8D0E8","C9A7DC","F2D46A","9FD3AE"};for(int j=0;j<9;j++){var m=Paint(c[j%6],1);float x=-.56f+.14f*j,z=.06f*(j%3)-.02f,h=.15f+.03f*(j*2%3);Disc(m,x,.875f+h/2,z,.050f,h);Disc(gold,x,.885f+h,z,.024f,.03f);Oval(m,x,.925f+h,z,.035f,.035f,.035f);}
    D(gold,0,1.38f,.28f,.62f,.62f,.03f);D(glass,0,1.38f,.262f,.55f,.55f,.012f);Oval(pink,-.46f,.60f,-.262f,.06f,.06f,.01f);D(gold,0,.38f,-.258f,1.20f,.03f,.010f);for(int j=-4;j<=4;j++)Oval(white,j*.14f,.52f,-.256f,.030f,.030f,.008f);Board("こ う す い",2.0f,1.36f,pink,.15f);break;}
   case 35:{ // the first machine: one medal, one turn
    Disc(brown,0,.09f,0,.62f,.18f);Disc(gold,0,.185f,0,.64f,.02f);D(red,0,.62f,0,.92f,.86f,.68f);D(gold,0,1.06f,0,.98f,.04f,.74f);D(white,0,.80f,-.348f,.74f,.22f,.012f);Word67(1,"いっしょに 回そう",P(0,.80f,-.362f),.062f,"B3261E");
    Disc(chrome,-.16f,.52f,-.36f,.125f,.05f,true);D(gold,-.16f,.52f,-.395f,.20f,.050f,.03f,28);D(jet,.24f,.40f,-.345f,.26f,.22f,.02f);D(gold,.24f,.28f,-.40f,.30f,.03f,.14f);Oval(white,.24f,.335f,-.40f,.050f,.050f,.050f);D(jet,.20f,.60f,-.352f,.035f,.10f,.012f);
    var glass=Paint("CFE6EA",1);for(int s=-1;s<=1;s+=2)for(int q=-1;q<=1;q+=2)D(gold,s*.44f,1.40f,q*.32f,.03f,.66f,.03f);D(red,0,1.75f,0,.98f,.08f,.74f);D(glass,0,1.40f,.325f,.86f,.62f,.010f);for(int j=0;j<34;j++){int r=j/14;float x=-.36f+.12f*(j%7),z=-.22f+.22f*((j/7)%2)+.06f*(r%2),y=1.135f+.105f*r;Oval(Paint(colors[(j*5)%6],.7f),x,y,z,.058f,.058f,.058f);}
    {for(int j=0;j<10;j++){float a=j*PI/5;Oval(j%2==0?yellow:white,.17f*Cos(a),2.0f+.17f*Sin(a),-.02f,.030f,.034f,.030f);D(red,.085f*Cos(a),2.0f+.085f*Sin(a),0,.17f,.010f,.012f,a*Rad2Deg);}Disc(gold,0,2.0f,0,.030f,.07f,true);for(int s=-1;s<=1;s+=2)D(white,s*.07f,1.88f,.03f,.020f,.24f,.016f,s*26);}break;}
   case 36:{ // flowers for the opening
    for(int s=-1;s<=1;s++){float x=s*.46f,y=s==0?.62f:.40f;Disc(s==0?sky:white,x,y/2,s==0?.10f:-.04f,.19f,y);Disc(gold,x,y,s==0?.10f:-.04f,.20f,.02f);for(int j=0;j<15;j++){float a=j*2.4f,r=.24f*Sqrt(j/15f);V p=P(x+r*Cos(a),y+.42f-.35f*r+.05f*(j%2),(s==0?.10f:-.04f)+r*Sin(a));Detail(drum,leaf,P(Lerp(x,p.x,.55f),(y+p.y)/2,p.z*.7f),P(.012f,(p.y-y)/2,.012f),0,0,(p.x-x)*-60);var m=(j+s+1)%3==0?red:(j+s+1)%3==1?yellow:pink;Oval(m,p.x,p.y,p.z,.066f,.055f,.066f);Oval((j+s)%2==0?white:gold,p.x,p.y+.045f,p.z,.028f,.020f,.028f);}for(int j=0;j<7;j++)Oval(leaf,x+.20f*Cos(j*.9f),y+.14f,(s==0?.10f:-.04f)+.20f*Sin(j*.9f),.075f,.050f,.075f);}
    Board("お は な",1.90f,1.26f,lime,.17f);break;}
   default:{ // the tall clock: lost children wait here
    Disc(brown,0,.08f,0,.46f,.16f);Disc(gold,0,.17f,0,.48f,.02f);D(Paint("22665F",.5f),0,.80f,0,.24f,1.28f,.24f);for(int s=-1;s<=1;s+=2)D(gold,s*.125f,.80f,-.10f,.016f,1.26f,.05f);Disc(gold,0,1.46f,0,.17f,.05f);Disc(Paint("22665F",.5f),0,1.83f,.02f,.40f,.22f,true);Clock(0,1.83f,-.105f,.33f);Oval(gold,0,2.27f,.02f,.07f,.10f,.07f);
    D(red,.0f,.36f,-.48f,1.24f,.07f,.28f);for(int s=-1;s<=1;s+=2)D(gold,s*.52f,.17f,-.48f,.04f,.34f,.24f);D(white,0,1.08f,-.135f,.56f,.34f,.02f);Word67(1,"まいごは\nここで まってね",P(0,1.08f,-.155f),.050f,"B3261E");Oval(yellow,.36f,.415f,-.48f,.13f,.016f,.13f);Oval(yellow,.36f,.445f,-.48f,.070f,.050f,.070f);Disc(red,.36f,.432f,-.48f,.073f,.018f);break;}
  }
 }
 Material wood67()=>Paint("C79A5B",.25f);
}
