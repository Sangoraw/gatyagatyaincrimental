using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using System.Collections.Generic;
// The station master goes back in time with the building. On the 8th floor (2026) he is an old man with a white moustache whose
// paint has come off; on every floor below he is younger, and dressed for what is sold there; on the 1st (1965) it is his first
// day. On each floor his paint comes back as the floor is cleared, whole when its lights are on again.
public partial class PeelStudio {
 //                                           1F    2F    3F    4F    5F    6F    7F    8F
 static readonly float[] Old65={              0f,  .10f, .22f, .36f, .50f, .62f, .80f, 1f};
 static readonly float[] Voice65={          1.42f,1.28f,1.20f,1.06f,1.10f,1.00f, .88f, .74f};
 static readonly string[] Greet65={"きょ、今日からの駅長です！","お湯、わいてます。一杯どうぞ","いらっしゃいませ。すそ上げもどうぞ","お届けもの？ はい、こっちこっち！","祭りだ祭りだ！ じゃんじゃん入れな！","ピピッ。ミギウデ、ナオリマシタ","……おや？ ひげが黒くなっとる","……ん、忘れ物係さんか。よう来たね"};
 static readonly string[] Hungry65={"あ、あーん！","あーん！","お口、あーん","ここへ、どうぞ！","どんと来い！","クチ、ヒラキマス","あーん！","……あーん"};
 static readonly string[] Bump65={"わわっ","カンッ","あらっ","おっと","いてっ","ゴツン","おっとっと","あいたっ"};
 static readonly string[] Bite65={"ぱくっ！","ごくん","ぱくっ","パクッ","ガブッ","ガシャン","ぱくり","もぐ…"};
 static readonly string[] Leave65={"しゅ、しゅっぱつ しんこう！","ピーッ！　しゅっぱつ！","しゅっぱつ。いってらっしゃい","しゅっぱつ！　お届けします！","しゅっぱつ！　わっしょい！","シュッパツ、シンコウ","しゅっぱつ しんこう！","しゅっぱつ……　しんこう"};
 int show65=-1;int Floor65=>show65>=0?show65:Clamp(d.floor,0,7);
 readonly Transform[] hat65=new Transform[8],wear65=new Transform[8],lid65=new Transform[2],lash65=new Transform[2],limb65=new Transform[2],puff65=new Transform[8];readonly float[] puffAge65=new float[8];readonly V[] puffAt65=new V[8],puffGo65=new V[8];
 Transform look65,fan65;readonly Transform[] chip65=new Transform[3];readonly Transform[] chipLow65=new Transform[3];Transform cheek65;
 readonly Dictionary<string,Material> dye65=new Dictionary<string,Material>();Material red65,cream65,gold65,cloth65,puffInk65;
 int shown65=-1,greeted65,cheered65;float fade65=-1,doze65,doze65Age,lids65,lean65,test65=-1,bright65=1;readonly Dictionary<Material,Color> base65=new Dictionary<Material,Color>();
 Material Dye65(string c,float gloss=.4f){string k=c+gloss;if(!dye65.TryGetValue(k,out var m)){dye65[k]=m=Own64(c,gloss);base65[m]=C(c);}return m;}

 // patches where the paint has come off, laid on the round of a half capsule
 Mesh Chips65(int seed,int n,int side,float size,float lift){
  var rng=new System.Random(seed);float R()=>(float)rng.NextDouble();var v=new List<V>();var normal=new List<V>();var idx=new List<int>();
  for(int i=0;i<n;i++){
   V at;int tries=0;do{float a=R()*2*PI,y=.05f+.80f*R();float q=Sqrt(1-y*y);at=P(Sin(a)*q,side*y,-Cos(a)*q);tries++;}while(tries<60&&(side>0&&at.z<-.35f&&Abs(at.x)<.72f&&at.y>.16f&&at.y<.86f||at.z>.55f&&R()<.7f));
   V e=V.Cross(at,Abs(at.y)>.9f?V.right:V.up).normalized,g=V.Cross(at,e);float s=(.07f+.13f*R()*R()+.03f*R())*size,long1=.7f+.9f*R(),turn=R()*PI;int c=v.Count;const int m=11;
   v.Add(at*HeadSize*lift);normal.Add(at);float phase=R()*6;
   for(int ring=1;ring<=2;ring++)for(int k=0;k<m;k++){float a=2*PI*k/m,w=s*(ring*.5f)*(1+.22f*Sin(a*3+phase)+.16f*Sin(a*5+phase*2));float x=Cos(a)*w*long1,y=Sin(a)*w/long1;V to=(at+e*(x*Cos(turn)-y*Sin(turn))+g*(x*Sin(turn)+y*Cos(turn))).normalized;if(side*to.y<.035f)to=P(to.x,side*.035f,to.z).normalized;v.Add(to*HeadSize*lift);normal.Add(to);}
   void Tri(int a,int b,int q){if(V.Dot(V.Cross(v[b]-v[a],v[q]-v[a]),at)>0)idx.AddRange(new[]{a,b,q});else idx.AddRange(new[]{a,q,b});}
   for(int k=0;k<m;k++){int k1=(k+1)%m;Tri(c,c+1+k,c+1+k1);Tri(c+1+k,c+1+m+k,c+1+m+k1);Tri(c+1+k,c+1+m+k1,c+1+k1);}
  }
  var mesh=new Mesh();mesh.SetVertices(v);mesh.SetNormals(normal);mesh.SetTriangles(idx,0);mesh.RecalculateBounds();return mesh;
 }
 // a railwayman's cap; back is the colour of the cloth, band the ring round it
 void Cap65(Transform h,Material cloth,Material band,Material badge,Material peak,float full){
  Form(h,Grid(32,1,(u,v)=>P(.186f*Sin(2*PI*u),Lerp(.255f,.37f,v),.04f-.186f*Cos(2*PI*u)),true),cloth,V.zero,V.one);
  Form(h,Grid(32,1,(u,v)=>P(.191f*Sin(2*PI*u),Lerp(.262f,.300f,v),.04f-.191f*Cos(2*PI*u)),true),band,V.zero,V.one);
  Cyl(h,cloth,0,.372f+.013f*full,.045f,.225f*full,.045f);Ball(h,cloth,0,.385f+.015f*full,.045f,.215f*full,.035f*full);
  Ball(h,peak,0,.268f,-.135f,.155f,.022f,.115f).localEulerAngles=P(-16,0,0);Ball(h,badge,0,.350f,-.150f,.034f,.034f,.012f);
 }
 void Flower65(Transform p,V at,Material petal,Material heart,float s){var g=Group(p,"Flower",at);V n=P(at.x,0,at.z).normalized;g.localRotation=Quaternion.LookRotation(-n);for(int i=0;i<5;i++){float a=i*2*PI/5;Ball(g,petal,Sin(a)*s,Cos(a)*s,0,s*.72f,s*.72f,s*.3f);}Ball(g,heart,0,0,-s*.12f,s*.55f,s*.55f,s*.34f);}
 void Make65(Transform f,Transform j){
  Material white=Dye65("FBF6EA",.45f),ink=Dye65("2A2230",.3f),navy=Dye65("243A6B",.35f),scarlet=Dye65("D5312A",.55f),brass=Dye65("F2B63A",.9f),silver=Dye65("C9D0D4",.85f),blue=Dye65("2F74D6",.6f),green=Dye65("2F6B4C",.35f),yellow=Dye65("F6CF3C",.45f),wood=Dye65("A8733F",.3f),pink=Dye65("F58FA0",.35f);
  for(int i=0;i<8;i++){hat65[i]=Group(j,"Hat "+(i+1)+"F");wear65[i]=Group(f,"Wear "+(i+1)+"F");}
  look65=Group(j,"Brow");for(int i=0;i<8;i++)Group(look65,"Brow "+(i+1)+"F");Transform Brow(int i)=>look65.GetChild(i);
  void Brows(int i,Material m,float w,float h,float tilt,float up=.292f){for(int s=-1;s<=1;s+=2)Ball(Brow(i),m,.120f*s,up,-.262f,w,h,.030f).localEulerAngles=P(0,0,s*tilt);}
  void Beard(int i,Material m,float w,float h,float tilt,float drop){for(int s=-1;s<=1;s+=2){Ball(Brow(i),m,w*.72f*s,.052f,-.336f,w,h,.030f).localEulerAngles=P(0,s*-14,-s*tilt);if(drop>0)Ball(Brow(i),m,w*1.42f*s,.052f-drop,-.315f,w*.42f,h*.62f,.024f).localEulerAngles=P(0,s*-24,s*30);}}

  // 8F, 2026: the old man of the lost property desk's days
  cloth65=Own64("243A6B",.25f);var old=hat65[7];old.localEulerAngles=P(0,0,-7);Cap65(old,cloth65,gold65,gold65,ink,1);
  Brows(7,white,.092f,.036f,-13);Beard(7,white,.088f,.040f,-16,.030f);for(int s=-1;s<=1;s+=2){int q=s;Tube64(Brow(7),brass,v=>P(.118f*q+.106f*Sin(2*PI*v),.172f+.106f*Cos(2*PI*v),-.322f),30,.0075f,V.forward);Tube64(Brow(7),brass,v=>P(Lerp(.222f,.318f,v)*q,.19f,Lerp(-.318f,-.06f,v)),6,.006f,V.up);}Ball(Brow(7),brass,0,.185f,-.326f,.018f,.007f,.007f);
  Form(wear65[7],Grid(20,12,(u,v)=>{float w=.078f*Pow(Max(0,Cos(v*PI/2)),.75f)*(v<.12f?Sqrt(v/.12f):1)*(1+.05f*Sin(v*9));return P(w*Sin(2*PI*u)+.012f*v*v,-.185f*v,-.42f*w*Cos(2*PI*u));}),white,P(0,-.030f,-.326f),V.one).localEulerAngles=P(17,0,0);for(int s=-1;s<=1;s+=2)Ball(wear65[7],cloth65,.075f*s,-.325f,-.13f,.065f,.036f,.03f).localEulerAngles=P(0,0,-s*16);Ball(wear65[7],gold65,0,-.318f,-.145f,.024f);
  {var g=Group(Brow(7),"Plaster",P(.215f,.045f,-.262f));g.localEulerAngles=P(6,-40,14);Round(g,Dye65("E9BE93",.2f),0,0,0,.125f,.042f,.014f,.02f);Round(g,Dye65("F6E2C8",.2f),0,0,-.006f,.042f,.036f,.012f,.008f);var h=Group(Brow(7),"Plaster 2",P(.215f,.045f,-.262f));h.localEulerAngles=P(6,-40,104);Round(h,Dye65("E9BE93",.2f),0,0,.002f,.125f,.042f,.012f,.02f);}

  // 7F, 2010: the family restaurant
  var cook=hat65[6];Cyl(cook,white,0,.325f,.01f,.190f,.13f);for(int i=0;i<8;i++){float a=i*PI/4;Ball(cook,white,.135f*Sin(a),.455f,.01f+.135f*Cos(a),.105f,.098f);}Ball(cook,white,0,.50f,.01f,.165f,.105f);
  {var g=Group(cook,"Flag",P(.045f,.55f,-.01f));g.localEulerAngles=P(-4,0,-9);Cyl(g,wood,0,.13f,0,.008f,.30f);Box(g,white,.088f,.212f,0,.165f,.110f,.007f);foreach(float z in new[]{-.004f,.004f})Cyl(g,scarlet,.088f,.212f,z,.032f,.004f,true);}
  Material grey=Dye65("4A3F3A",.3f);Brows(6,grey,.080f,.024f,-6);Beard(6,grey,.082f,.028f,8,0);for(int s=-1;s<=1;s+=2)Ball(Brow(6),grey,.142f*s,.078f,-.300f,.022f,.030f,.020f);
  var napkin=wear65[6];Rim(napkin,scarlet,.205f,-.262f,.030f);for(int s=-1;s<=1;s+=2)Ball(napkin,scarlet,.050f*s,-.335f,-.215f,.050f,.075f,.022f).localEulerAngles=P(0,0,s*24);Ball(napkin,scarlet,0,-.285f,-.232f,.034f);

  // 6F, 2000: toys. The robot's right arm is the blue one
  var tin=hat65[5];Cyl(tin,silver,0,.300f,0,.165f,.075f);Cyl(tin,scarlet,0,.342f,0,.120f,.020f);Cyl(tin,silver,0,.42f,0,.012f,.15f);Ball(tin,yellow,0,.51f,0,.042f);for(int s=-1;s<=1;s+=2){Cyl(Brow(5),scarlet,.330f*s,.085f,0,.080f,.06f).localEulerAngles=P(0,0,90);Cyl(Brow(5),silver,.366f*s,.085f,0,.045f,.03f).localEulerAngles=P(0,0,90);}
  foreach(float x in new[]{-.075f,-.025f,.025f,.075f})Ball(Brow(5),brass,x*1.5f,.048f,-.332f+.35f*x*x,.013f);
  {var bolt=Brow(5);for(int s=-1;s<=1;s+=2)Box(bolt,silver,.120f*s,.290f,-.255f,.115f,.022f,.03f).localEulerAngles=P(0,0,s*7);}
  for(int k=0;k<2;k++){float s=k*2-1;var arm=limb65[k]=Group(wear65[5],"Arm",P(.300f*s,-.135f,-.03f));Material m=k==0?blue:silver;Ball(arm,scarlet,0,0,0,.052f);Cyl(arm,m,.065f*s,-.075f,0,.030f,.155f).localEulerAngles=P(0,0,s*42);Ball(arm,scarlet,.120f*s,-.135f,0,.036f);Cyl(arm,m,.135f*s,-.060f,-.03f,.028f,.13f).localEulerAngles=P(-20,0,-s*10);Ball(arm,m,.148f*s,.012f,-.055f,.042f);for(int q=-1;q<=1;q+=2)Box(arm,m,.148f*s+.026f*q,.062f,-.060f,.018f,.072f,.036f).localEulerAngles=P(0,0,-q*10);}
  Rim(wear65[5],silver,.200f,-.262f,.022f);

  // 5F, 1990: the night of the fireworks
  var twist=hat65[4];Tube64(twist,white,v=>P(.252f*Sin(2*PI*v),.250f+.006f*Sin(v*2*PI*13),-.252f*Cos(2*PI*v)),110,.028f,V.up);Tube64(twist,blue,v=>{float a=2*PI*v,b=a*13,q=.252f+.030f*Cos(b);return P(q*Sin(a),.250f+.030f*Sin(b),-q*Cos(a));},260,.0085f,V.up);
  for(int s=-1;s<=1;s+=2)Ball(twist,white,-.135f+.040f*s,.300f,-.232f,.022f,.066f,.018f).localEulerAngles=P(0,0,-s*34);Ball(twist,white,-.135f,.252f,-.240f,.032f);
  Brows(4,ink,.078f,.024f,-13,.305f);var happi=wear65[4];Rim(happi,blue,.212f,-.252f,.034f);for(int s=-1;s<=1;s+=2){var l=Group(happi,"Lapel",P(.062f*s,-.335f,-.195f));l.localEulerAngles=P(-24,0,-s*20);Round(l,blue,0,0,0,.062f,.170f,.026f,.012f);Round(l,white,-.014f*s,0,-.008f,.016f,.160f,.022f,.005f);}
  fan65=Group(happi,"Fan",P(.385f,-.17f,-.13f));Cyl(fan65,wood,0,-.02f,0,.011f,.20f);Cyl(fan65,white,0,.165f,0,.125f,.012f,true);Cyl(fan65,scarlet,0,.165f,.001f,.132f,.007f,true);Word(fan65,"祭",P(0,.165f,-.012f),.170f,"C8261E");

  // 4F, 1985: the man who brings the sofa
  Cap65(hat65[3],green,yellow,brass,Dye65("1E4431",.5f),.93f);Brows(3,ink,.068f,.018f,2);
  {var g=Group(Brow(3),"Pencil",P(.292f,.150f,-.075f));g.localEulerAngles=P(62,-24,0);Cyl(g,yellow,0,0,0,.013f,.19f);Cyl(g,pink,0,-.105f,0,.0135f,.024f);Ball(g,wood,0,.105f,0,.012f,.022f);Ball(g,ink,0,.124f,0,.005f,.009f);}
  {var g=wear65[3];Tube64(g,wood,v=>P(.205f*Sin(2*PI*v),-.250f-.030f*Cos(2*PI*v),-.205f*Cos(2*PI*v)),40,.009f,V.up);var t=Group(g,"Label",P(0,-.318f,-.232f));t.localEulerAngles=P(8,0,-4);Round(t,Dye65("F4DFAE",.15f),0,0,0,.235f,.125f,.014f,.018f);Word(t,"配達中",P(0,-.008f,-.012f),.046f,"8C2E22");Cyl(t,brass,0,.052f,-.006f,.010f,.008f,true);}

  // 2F to 1F come after 3F, 1980: the dressmaker
  {var g=hat65[2];g.localEulerAngles=P(0,0,-9);Material wine=Dye65("B8324F",.25f);Ball(g,wine,.030f,.318f,.01f,.262f,.070f,.250f);Cyl(g,Dye65("8E2039",.25f),0,.268f,.01f,.196f,.045f);Cyl(g,wine,.040f,.395f,.01f,.010f,.05f);Flower65(g,P(-.170f,.300f,-.190f),white,yellow,.038f);
   Brows(2,ink,.052f,.011f,-9,.300f);var w=wear65[2];Tube64(w,yellow,v=>P(.215f*Sin(2*PI*v),-.243f-.020f*Cos(2*PI*v),-.215f*Cos(2*PI*v)),40,.021f,V.up);
   for(int s=-1;s<=1;s+=2){float len=s<0?.30f:.21f;var t=Group(w,"Tape",P(.098f*s,-.262f,-.205f));t.localEulerAngles=P(-7,0,s*5);Box(t,yellow,0,-len/2,0,.046f,len,.008f);for(int i=1;i*.028f<len-.02f;i++)Box(t,ink,(i%5==0?0:-.012f),-.028f*i,-.005f,i%5==0?.044f:.018f,.0045f,.003f);Box(t,silver,0,-len,0,.050f,.014f,.012f);}}

  // 2F, 1970: household goods. The kettle whistles for him
  {var g=hat65[1];Material enamel=Dye65("FFF3DA",.9f),knob=Dye65("3A2A26",.5f),orange=Dye65("F07A2E",.5f);Ball(g,enamel,0,.365f,.01f,.232f,.135f,.232f);Rim(g,scarlet,.196f,.300f,.016f).localPosition=P(0,.300f,.01f);Cyl(g,scarlet,0,.487f,.01f,.112f,.022f);Ball(g,enamel,0,.495f,.01f,.100f,.035f,.100f);Ball(g,knob,0,.545f,.01f,.028f);
   Tube64(g,enamel,v=>P(.200f+.135f*v,.345f+.165f*v*v,-.02f),14,.034f,V.forward);Tube64(g,knob,v=>P(-.185f*Cos(PI*v),.445f+.235f*Sin(PI*v),.01f),26,.016f,V.forward);Flower65(g,P(0,.375f,-.226f),orange,yellow,.034f);Flower65(g,P(-.128f,.352f,-.190f),scarlet,yellow,.026f);Flower65(g,P(.118f,.408f,-.188f),scarlet,yellow,.024f);
   Brows(1,ink,.042f,.010f,-6,.296f);var w=wear65[1];Rim(w,scarlet,.212f,-.250f,.028f);for(int s=-1;s<=1;s+=2)Ball(w,scarlet,.060f*s,-.305f,-.222f,.058f,.040f,.022f).localEulerAngles=P(0,0,s*28);Ball(w,scarlet,0,-.288f,-.236f,.028f);for(int i=0;i<9;i++){float a=(i-4)*.36f;Ball(w,white,.236f*Sin(a),-.245f,-.236f*Cos(a),.010f);}}

  // 1F, 1965: his first day, everything new
  {var g=hat65[0];Cap65(g,scarlet,brass,brass,ink,1.06f);Rim(g,brass,.234f,0,.010f).localPosition=P(0,.372f,.045f);var r=Group(g,"Rosette",P(-.150f,.338f,-.138f));r.localEulerAngles=P(0,40,0);for(int i=0;i<10;i++){float a=i*PI/5;Ball(r,i%2==0?scarlet:white,.050f*Sin(a),.050f*Cos(a),0,.026f,.026f,.012f);}Ball(r,brass,0,0,-.010f,.030f,.030f,.014f);for(int s=-1;s<=1;s+=2)Box(r,s<0?scarlet:white,.022f*s,-.105f,.004f,.030f,.110f,.006f).localEulerAngles=P(0,0,s*9);
   var w=wear65[0];for(int s=-1;s<=1;s+=2)Ball(w,navy,.078f*s,-.300f,-.180f,.070f,.044f,.03f).localEulerAngles=P(0,0,s*12);Ball(w,brass,0,-.300f,-.198f,.026f);var m=Group(w,"Medal",P(.128f,-.110f,-.292f));m.localEulerAngles=P(-22,-23,0);for(int i=-1;i<=1;i++)Box(m,i==0?white:scarlet,.018f*i,-.035f,0,.018f,.080f,.008f);Cyl(m,brass,0,-.100f,0,.044f,.014f,true);Ball(m,scarlet,0,-.100f,-.008f,.016f,.016f,.006f);}

  cheek65=Group(j,"Cheeks");for(int s=-1;s<=1;s+=2)Ball(cheek65,pink,.226f*s,.078f,-.224f,.046f,.030f,.020f).localEulerAngles=P(0,-s*44,0);
  // where the paint is gone: three goes of it, so that it comes back little by little
  Material bare=Own64("CDB48E",.12f),rust=Own64("8A4526",.10f);int[] count={13,14,16};for(int i=0;i<3;i++){chip65[i]=Group(j,"Bare");chipLow65[i]=Group(f,"Bare");float size=1-.18f*i;Form(chip65[i],Chips65(40+i,count[i],1,size,1.007f),bare,V.zero,V.one);Form(chip65[i],Chips65(40+i,count[i],1,size*.62f,1.012f),rust,V.zero,V.one);Form(chipLow65[i],Chips65(80+i,count[i],-1,size,1.007f),bare,V.zero,V.one);Form(chipLow65[i],Chips65(80+i,count[i],-1,size*.62f,1.012f),rust,V.zero,V.one);}
  // eyelids
  for(int k=0;k<2;k++){var g=Group(eye64[k],"Eyelid");g.localScale=P(.101f,.110f,.084f);lid65[k]=Form(g,Shell64(1,false),red65,V.zero,V.one);lash65[k]=Group(lid65[k],"Lash");Tube64(lash65[k],Dye65("4A1E1A",.3f),v=>P(-1.01f*Cos(PI*v),.01f,-1.01f*Sin(PI*v)),18,.060f,V.up);}
  puffInk65=new Material(Paint("F4EEE2",0,3));for(int i=0;i<puff65.Length;i++){puff65[i]=Ball(rig64,puffInk65,0,0,0,.05f);puffAge65[i]=9;puff65[i].gameObject.SetActive(false);}
 }
 void Puff65(V from,V go,float spread,int n,string ink){
  puffInk65.SetColor("_Tint",C(ink));for(int i=0;i<puff65.Length&&n>0;i++){if(puffAge65[i]<.9f)continue;n--;puffAge65[i]=-.05f*n;puffAt65[i]=from;puffGo65[i]=go+P((R63-.5f)*spread,(R63-.5f)*spread*.6f,(R63-.5f)*spread);}
 }
 void Bite65Puff(){if(Floor65>=6&&Wear61()>.35f&&!d.calm63)Puff65(Ring64(HeadA,HeadR,NeckY+HeadUp+.04f)+P(.05f,0,-.30f),P(0,.25f,-.35f),1.7f,5,"B9A58A");}
 void Whistle65(){if(Floor65==1){V s=rig64.InverseTransformPoint(hat65[1].TransformPoint(P(.345f,.53f,-.02f)));Puff65(s,P(.25f,1.1f,-.05f),.35f,8,"FFFFFF");}}
 // clothes, paint and eyelids; true while he is asleep
 void Look65(float dt,bool hungry,float near,bool busy){
  int f=Floor65;float old=Old65[f],worn=test65>=0?test65:Wear61();
  if(shown65!=f){shown65=f;fade65=-1;doze65=0;for(int i=0;i<8;i++){hat65[i].gameObject.SetActive(i==f);wear65[i].gameObject.SetActive(i==f);look65.GetChild(i).gameObject.SetActive(i==f);}cheek65.gameObject.SetActive(f<=2);for(int k=0;k<2;k++)lash65[k].gameObject.SetActive(f==7);}
  // in the dark of a floor still shut he is a little brighter than what stands about him
  float bright=d.floor<7?1+.42f*Wear61():1;if(Abs(bright-bright65)>.01f){bright65=bright;fade65=fade65<0?-1:fade65-.003f;foreach(var m in base65)m.Key.SetColor("_Tint",m.Value*bright);}
  float fade=old*worn;if(Abs(fade-fade65)>.002f&&(near<7||fade65<0)){   // he is painted again only where it can be seen
   fade65=fade65<0?fade:MoveTowards(fade65,fade,dt*.5f);float q=fade65;red65.SetColor("_Tint",bright65*Color.Lerp(C(f==0?"D8332A":"B32A1C"),C("9A5A48"),q*.75f));cream65.SetColor("_Tint",bright65*Color.Lerp(C(f==0?"FFF0CC":"FFE6AE"),C("CDB48A"),q*.8f));gold65.SetColor("_Tint",bright65*Color.Lerp(C("EBAA36"),C("94623A"),q));cloth65.SetColor("_Tint",bright65*Color.Lerp(C("243A6B"),C("5F6A80"),q));
   red65.SetFloat("_Gloss",Lerp(.75f,.12f,q));cream65.SetFloat("_Gloss",Lerp(.6f,.12f,q));gold65.SetFloat("_Gloss",Lerp(.9f,.2f,q));
   // each go sinks under the paint again as he is put right
   for(int i=0;i<3;i++){float at=Clamp01((q-new[]{.08f,.42f,.72f}[i])/.16f);bool on=at>.02f;chip65[i].gameObject.SetActive(on);chipLow65[i].gameObject.SetActive(on);chip65[i].localScale=chipLow65[i].localScale=V.one*Lerp(.982f,1,at);}
  }
  bool lit=Restored&&opening==0&&!tour;int bit=1<<f;
  if(near<5&&menu==Page.None&&sayAge64>1.6f){
   if((greeted65&bit)==0){greeted65|=bit;if(lit)cheered65|=bit;Say64(Greet65[f],true);}
   else if(lit&&(cheered65&bit)==0){cheered65|=bit;nodV64+=3;Rig64Sound("ding",.4f,1.2f);Say64(f==7?"おお……　明かりが、戻った":"明かりだ！　ありがとう！",true);}
  }
  // the old one nods off when there is nothing for him
  bool sleepy=f==7&&!hungry&&!busy&&sayAge64>2.5f;if(!sleepy&&doze65>.6f&&hungry){Say64("……はっ");nodV64+=4;hinted64=false;}
  doze65=MoveTowards(doze65,sleepy?1:0,dt*(sleepy?.45f:5));if(doze65>=1){doze65Age+=dt;if(doze65Age>6){doze65Age=0;if(near<4.5f)Say64("すぴー……");}}else doze65Age=3;
  float rest=f==7?30:f==6?50:74,to=Lerp(rest,-58,Smooth(doze65));if(chomp64<.30f&&f>=6)to=-40;if(hungry||open64>.4f)to=Max(to,rest+18);lids65=Lerp(lids65,to,1-Exp(-dt*(f==7?9:16)));for(int k=0;k<2;k++)lid65[k].localEulerAngles=P(lids65,0,0);
  look65.localPosition=P(0,.03f*open64+.010f*(hungry?1:0),-.03f*open64);
  // the hat hops up when he opens wide, so that it is seen from below
  float pop=f==4?1.25f:1,o=Smooth(open64)*pop;hat65[f].localPosition=P(0,.165f*o+(f==4?.045f:0),-.020f*o);hat65[f].localEulerAngles=P(f==4?-9*o:-27*o,0,f==7?-7:f==2?-9:0);
  if(f==5)for(int k=0;k<2;k++){float s=k*2-1;limb65[k].localEulerAngles=P(-28*open64+Mathf.Round(Sin(clock64*3+k*2)*2)*7,0,s*(12+18*open64));}
  if(f==4)fan65.localEulerAngles=P(0,0,-14+13*Sin(clock64*(hungry?8.5f:3.2f)));
  for(int i=0;i<puff65.Length;i++){if(puffAge65[i]>=.9f)continue;puffAge65[i]+=dt;float a=puffAge65[i];bool on=a>=0&&a<.9f;if(puff65[i].gameObject.activeSelf!=on)puff65[i].gameObject.SetActive(on);if(!on)continue;puff65[i].localPosition=puffAt65[i]+puffGo65[i]*(1-Exp(-a*2.6f))*.62f;puff65[i].localScale=V.one*((f==1?.105f:.075f)*Sin(PI*Pow(a/.9f,.55f)));}
 }
 void Reset65(){greeted65=cheered65=0;shown65=-1;doze65=0;fade65=-1;}
}
