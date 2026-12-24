using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// What a thing from a capsule brings back (the user, 2026-12-24: "思い出の品をあけたら復活していくように。そのもの自体によって、
// そのフロアのものだったり、屋上のものだったり"). Long before the lights of a floor are on again, a small round of the old days opens
// where the thing belongs: in the shop a machine loses its sheet and starts to move, on the roof something rusty is as it was.
// Tried on the 8th and the 7th floor; the words are provisional. A floor whose lights are back has everything back.
public partial class PeelStudio {
 struct Era70{public int id;public string what,say;public bool roof;public V at;public float r;public V eye,to;public float fov;}
 static readonly Era70[] era70={
  new Era70{id=0,what="観覧車の明かり",say="観覧車に、明かりがともった",roof=true,at=P(-5,0,18),r=9.6f,eye=P(2.4f,8.0f,2.6f),to=P(-4.4f,7.9f,18),fov=56},
  new Era70{id=1,what="うちゅう号",say="うちゅう号が、また揺れはじめた",at=P(12,0,-.95f),r=2.0f,eye=P(10.6f,1.75f,-5.0f),to=P(12.0f,1.15f,-.95f),fov=40},
  new Era70{id=2,what="射的の店",say="射的の店が、棚を動かしはじめた",at=P(-12.9f,0,-6.35f),r=2.0f,eye=P(-11.5f,1.75f,-2.3f),to=P(-12.9f,1.15f,-6.35f),fov=40},
  new Era70{id=3,what="閉まっていた店",say="閉まっていた店が、一軒ひらいた",at=P(0,0,-7.9f),r=4.0f,eye=P(1.6f,1.8f,-1.7f),to=P(0,1.5f,-8),fov=52},
  new Era70{id=4,what="氷とラムネの店",say="氷とラムネの店が、のれんを出した",roof=true,at=P(-2.05f,0,4.0f),r=2.3f,eye=P(-.3f,1.9f,-.2f),to=P(-2.0f,1.35f,4.2f),fov=42},
  new Era70{id=5,what="ふうせん売り",say="ふうせん売りが、帰ってきた",roof=true,at=P(4.3f,0,16.2f),r=2.4f,eye=P(2.3f,1.6f,11.4f),to=P(4.2f,2.25f,16.2f),fov=48},
  new Era70{id=6,what="大きなお子様ランチ",say="大きなお子様ランチが、回りはじめた",at=P(10.9f,0,-6.35f),r=1.9f,eye=P(12.0f,2.05f,-2.4f),to=P(10.9f,1.25f,-6.35f),fov=38},
  new Era70{id=7,what="ソフトクリームの店",say="ソフトクリームの店が、開いた",roof=true,at=P(15.5f,0,15.6f),r=2.6f,eye=P(9.6f,2.2f,14.1f),to=P(15.4f,2.3f,15.6f),fov=46},
  new Era70{id=8,what="回るお食事見本",say="お食事見本の棚が、回りはじめた",at=P(7,0,-6.35f),r=1.9f,eye=P(5.7f,1.8f,-2.5f),to=P(7.0f,1.15f,-6.35f),fov=38},
  new Era70{id=9,what="パラソルの席",say="パラソルの席に、クリームソーダが届いた",roof=true,at=P(-7.72f,0,.1f),r=2.5f,eye=P(-5.3f,2.1f,-2.9f),to=P(-7.6f,1.25f,.1f),fov=42},
  new Era70{id=10,what="千羽鶴",say="台の両わきに、千羽鶴が下がった",roof=true,at=P(2.5f,0,23.3f),r=1.1f,eye=P(4.6f,7.6f,5.0f),to=P(8.7f,9.0f,24),fov=56},
  new Era70{id=11,what="ジャンボプリン",say="ジャンボプリンが、ぷるんと揺れた",at=P(-6.4f,0,-6.35f),r=2.0f,eye=P(-5.0f,1.8f,-2.3f),to=P(-6.4f,1.05f,-6.35f),fov=40}};
 static int Slot70(int id){for(int i=0;i<era70.Length;i++)if(era70[i].id==id)return i;return -1;}
 bool Whole70=>tour?previewDay:d.finish;                               // the roof as it was, all of it: only at the end
 bool Has70(int id)=>(d.back70[7-id/6]>>(id%6)&1)!=0;
 bool Floor70(int f)=>f>=6;                                             // the floors that have their own list so far
 readonly List<int> wait70=new List<int>();int show70=-1;float showAge70;
 const float ShowFor70=4.4f,Bloom70=.55f;
 // a thing has been taken out of its capsule: what it brings waits until the hands and the eyes are free
 void Bring70(int id){
  if(Has70(id))return;d.back70[7-id/6]|=1<<(id%6);if(Slot70(id)>=0&&d.bottom>=7-id/6)wait70.Add(id);dirty=true;
 }
 void All70(int f){if(Floor70(f)){d.back70[f]=63;wait70.RemoveAll(id=>7-id/6==f);if(show70>=0&&7-show70/6==f)show70=-1;}}
 // a save from before: what lies on the shelf has already brought its share, and a floor that is lit has everything
 void Carry70(Ledger a){
  if(a.back70==null||a.back70.Length!=8)a.back70=new int[8];if(a.era70==0){a.era70=1;if(a.lap68==0&&a.item63!=null)for(int i=0;i<Min(ItemKinds63,a.item63.Length);i++)if(a.item63[i]>0)a.back70[7-i/6]|=1<<(i%6);}
  for(int f=6;f<8;f++)if(a.bottom<f)a.back70[f]=63;wait70.Clear();show70=-1;
 }
 // when a new kind may come up: spread over the floor, so that something comes back again and again and not all at the start
 static readonly int[][] when70={new[]{3,80,125,180,250},new[]{14,130,300,500,730}};
 int force70=-1;
 int New70(int first,int n){
  if(force70>=0){int k=force70;force70=-1;return k;}
  if(!Floor70(d.floor))return -1;int have=0;for(int k=1;k<6;k++)if(Has70(first+k))have++;if(have>=5)return -1;
  if(n<when70[7-d.floor][have])return -1;int start=Next(5);for(int k=0;k<5;k++){int c=first+1+(start+k)%5;if(!Has70(c))return c;}return -1;
 }
 // before its time a new kind steps back for one that has been found
 int Old70(int first,int id){
  if(!Floor70(d.floor)||Has70(id))return id;int best=-1;for(int k=1;k<6;k++)if(Has70(first+k)&&(best<0||d.item63[first+k]<d.item63[best]))best=first+k;return best<0?id:best;
 }
 // ---- the rounds of the old days, for the shader and for the words
 readonly Vector4[] round70=new Vector4[24];
 float Size70(int i){
  int id=era70[i].id;if(!Has70(id)||wait70.Contains(id))return 0;float full=era70[i].r;if(show70!=id)return full;
  float u=Clamp01((showAge70-Bloom70)/1.5f);return full*(1-Pow(1-u,3))*(1+.06f*Sin(u*PI));
 }
 bool Isles70(int f)=>trial&&!tour&&f==d.bottom&&Floor70(f)&&(d.back70[f]!=0);
 bool RoofIsles70{get{if(!trial||tour||Whole70)return false;return d.back70[7]!=0||d.back70[6]!=0;}}
 bool Inside70(int f,V at){V o=tower.TransformPoint(P(0,4*f,0));for(int i=0;i<era70.Length;i++)if(!era70[i].roof&&7-era70[i].id/6==f){float r=Size70(i);if(r>0&&new Vector2(at.x-o.x-era70[i].at.x,at.z-o.z-era70[i].at.z).magnitude+.2f*(at.y-o.y)<r)return true;}return false;}
 void Rounds70(bool roof){
  int n=0;V o=V.zero;
  if(trial&&!tour&&(roof?!Whole70:Isles70(d.bottom)&&opening==0)){
   o=roof?roofRoot.position:tower.TransformPoint(P(0,4*d.bottom,0));
   for(int i=0;i<era70.Length;i++){if(era70[i].roof!=roof||!roof&&7-era70[i].id/6!=d.bottom)continue;float r=Size70(i);if(r<=.02f)continue;V at=o+era70[i].at;round70[n++]=new Vector4(at.x,at.z,r,show70==era70[i].id?1-Smooth((showAge70-Bloom70-.9f)/1.3f):0);}
  }
  Shader.SetGlobalVectorArray("_Round70",round70);Shader.SetGlobalVector("_Rounds70",new Vector4(n,o.y,roof?1:0,0));
 }
 // ---- things that move, made of the same parts as the rest of the shop
 delegate void Draw70();
 readonly Transform[] live70=new Transform[48];
 Transform Own70(Transform parent,V at,float yaw,Draw70 draw,int age=1,int layer=-1){
  var g=Group(parent,"Alive");g.localPosition=at;g.localEulerAngles=P(0,yaw,0);var keep=parts67[1];var was=origin;int a=age67;
  parts67[1]=new Dictionary<Material,List<CombineInstance>>();origin=Matrix4x4.identity;age67=1;draw();
  foreach(var pair in parts67[1]){var m=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};m.CombineMeshes(pair.Value.ToArray(),true,true,false);Form(g,m,age==0?pair.Key:Aged67(pair.Key,age),V.zero,V.one,"Part");}
  parts67[1]=keep;origin=was;age67=a;if(layer>=0)foreach(var t in g.GetComponentsInChildren<Transform>(true))t.gameObject.layer=layer;return g;
 }
 Transform[] row70A,row70B;
 void Board70(string msg,float y,float w,Material back,float size=.17f){for(int s=-1;s<=1;s+=2)Disc(gold,s*w*.42f,y/2,.42f,.022f,y);D(gold,0,y,.40f,w+.07f,.37f,.05f);D(back,0,y,.372f,w,.30f,.03f);for(int j=0;j<9;j++)Oval(lightBox,(j-4)*w/8.6f,y+.215f,.385f,.028f,.028f,.028f);Word67(1,msg,P(0,y,.35f),size);}
 void Prize70(int k){
  Material red=Paint("D63B2A",.55f),white=Paint("FFF6E4",.4f),blue=Paint("3E8FC4",.5f),yellow=Paint("FFC93C",.5f),pink=Paint("FF9DB8",.35f),lime=Paint("58B368",.6f),brown=Paint("9A6238",.3f);
  switch(k%5){
   case 0:D(red,0,.10f,0,.17f,.20f,.10f);D(yellow,0,.10f,-.052f,.12f,.12f,.008f);Oval(red,0,.10f,-.058f,.035f,.035f,.006f);break;                         // a box of caramels
   case 1:Oval(white,0,.09f,0,.085f,.09f,.075f);Oval(red,0,.09f,-.02f,.075f,.06f,.065f);Oval(white,0,.21f,0,.075f,.072f,.07f);for(int s=-1;s<=1;s+=2)Oval(jet,.026f*s,.22f,-.064f,.009f,.012f,.006f);Oval(jet,0,.262f,.008f,.078f,.035f,.074f);break;  // a kokeshi
   case 2:Oval(brown,0,.10f,0,.085f,.10f,.07f);Oval(brown,0,.235f,0,.078f,.072f,.068f);for(int s=-1;s<=1;s+=2){Oval(brown,.058f*s,.29f,0,.030f,.030f,.018f);Oval(jet,.027f*s,.245f,-.062f,.010f,.012f,.006f);}Oval(cream,0,.217f,-.058f,.032f,.024f,.018f);break; // a bear
   case 3:Disc(lime,0,.095f,0,.048f,.19f);Disc(white,0,.10f,0,.0495f,.07f);Disc(lime,0,.215f,0,.020f,.06f);Disc(yellow,0,.25f,0,.024f,.018f);break;           // a bottle of soda
   default:D(blue,0,.045f,0,.22f,.07f,.10f);D(white,.02f,.10f,0,.12f,.055f,.09f);for(int s=-1;s<=1;s+=2)for(int q=-1;q<=1;q+=2)Disc(jet,.07f*s,.022f,.05f*q,.022f,.014f,true);break; // a tin car
  }
 }
 // which of the things under the sheets is one of these: true when it has been built here
 bool Live70(int f,int i,Transform p,V s,float yaw){
  Material red=Paint("D63B2A",.55f),white=Paint("FFF6E4",.4f),blue=Paint("3E8FC4",.5f),pink=Paint("FF9DB8",.35f),yellow=Paint("FFC93C",.5f),sky=Paint("93C8E4",.4f),brown=Paint("7A4526",.4f),lime=Paint("58B368",.6f);
  Transform Own(V at,Draw70 draw)=>Own70(ages67[1,f],p.localPosition+P(s.x,0,s.z)+Q.Euler(0,yaw,0)*at,yaw,draw);
  if(f==7&&i==0){ // the rocket to ride: the foot stands, the rocket sways
   Disc(steel,0,.05f,0,.62f,.1f);Disc(blue,0,.15f,0,.55f,.12f);Disc(chrome,0,.38f,0,.075f,.4f);D(red,.74f,.48f,-.42f,.25f,.9f,.25f);D(gold,.74f,.95f,-.42f,.29f,.06f,.29f);D(jet,.74f,.78f,-.553f,.04f,.11f,.015f);D(white,.74f,.60f,-.552f,.17f,.13f,.012f);Word67(1,"10円",P(.74f,.60f,-.566f),.075f,"B3261E");Board70("う ち ゅ う 号",1.93f,1.42f,blue);
   live70[1]=Own(P(0,.70f,0),()=>{const float o=.70f;Oval(white,0,1.02f-o,0,.74f,.31f,.31f);Oval(red,-.60f,1.02f-o,0,.27f,.215f,.215f);Disc(gold,-.02f,0,0,.2f,.08f);D(red,.60f,1.32f-o,0,.30f,.46f,.05f,-24);
    for(int k=-1;k<=1;k+=2){D(red,.58f,.98f-o,k*.29f,.34f,.05f,.30f);Oval(sky,-.27f,1.13f-o,k*.265f,.095f,.095f,.05f);Oval(yellow,.12f,1.04f-o,k*.305f,.075f,.075f,.03f);}Oval(yellow,.80f,1.02f-o,0,.13f,.15f,.15f);Oval(red,.88f,1.02f-o,0,.09f,.10f,.10f);D(jet,.10f,1.31f-o,0,.36f,.07f,.32f);D(chrome,-.16f,1.42f-o,0,.03f,.16f,.36f);});
   return true;
  }
  if(f==7&&i==4){ // the shooting stall: two shelves of prizes slide against each other, one now and then falls over
   for(int k=-6;k<=6;k++)D(k%2==0?red:white,k*.112f,.40f,-.42f,.112f,.80f,.04f);D(timber,0,.82f,-.36f,1.52f,.05f,.30f);D(blue,0,1.20f,.36f,1.46f,1.7f,.04f);D(timber,0,.42f,.12f,1.44f,.78f,.44f);
   for(int k=0;k<14;k++)Oval(yellow,(k*37%29-14)*.048f,1.05f+(k*53%23)*.042f,.336f,.018f,.018f,.004f);
   for(int t=0;t<2;t++)D(timber,0,.98f+.36f*t,.10f+.13f*t,1.44f,.035f,.20f);for(int k=-1;k<=1;k+=2)Disc(gold,k*.74f,1.02f,-.38f,.022f,2.04f);
   for(int k=-6;k<=6;k++){Detail(cube,k%2==0?red:white,P(k*.118f,2.02f,-.12f),P(.118f,.035f,.62f),-14);Oval(k%2==0?red:white,k*.118f,1.92f,-.425f,.059f,.06f,.014f);}
   for(int k=-1;k<=1;k+=2){Detail(cube,brown,P(.36f*k,.875f,-.36f),P(.05f,.05f,.26f),0,18*k);Detail(drum,jet,P(.36f*k+.05f*k,.895f,-.20f),P(.03f,.16f,.03f),90,18*k);}for(int k=0;k<5;k++)Disc(cream,-.08f+.05f*k,.862f,-.42f+.02f*(k%2),.014f,.035f);
   Board70("し ゃ て き",2.30f,1.3f,red);
   row70A=new Transform[5];row70B=new Transform[5];for(int k=0;k<5;k++){int a=k;row70A[k]=Own(P((k-2)*.25f,.998f,.10f),()=>Prize70(a));row70B[k]=Own(P((k-2)*.25f,1.358f,.23f),()=>Prize70(a*3+1));}
   return true;
  }
  if(f==6&&i==2){ // the plate for children, as big as a table, going round
   for(int k=-1;k<=1;k+=2)Disc(timber,k*.42f,.52f,.10f,.03f,1.04f);D(timber,0,1.02f,0,1.24f,.07f,.86f);Disc(gold,0,1.075f,0,.20f,.05f);Board70("お 子 様 ラ ン チ",2.16f,1.44f,red,.15f);
   live70[6]=Own(P(0,1.10f,0),()=>{Oval(white,0,.03f,0,.52f,.05f,.40f);Oval(sky,0,.045f,0,.49f,.042f,.37f);Oval(white,0,.058f,0,.46f,.04f,.34f);Oval(Paint("F2A15E",.3f),-.17f,.15f,.02f,.17f,.15f,.16f);for(int k=0;k<16;k++)Oval(k%4==0?lime:k%4==1?red:yellow,-.17f+.14f*Sin(k*2.4f)*Sqrt((k+1)/17f),.15f+.145f*Sqrt(1-(k+1)/18f),.02f+.13f*Cos(k*2.4f)*Sqrt((k+1)/17f),.014f,.010f,.014f);
    Oval(brown,.18f,.11f,.10f,.13f,.06f,.09f);Oval(brown,.18f,.15f,.10f,.10f,.03f,.07f);Oval(yellow,.20f,.11f,-.13f,.13f,.05f,.08f);Oval(red,.35f,.11f,-.01f,.05f,.05f,.05f);Oval(lime,.03f,.10f,-.23f,.09f,.04f,.05f);Oval(lime,-.02f,.10f,.25f,.08f,.045f,.05f);Disc(cream,-.17f,.40f,.02f,.007f,.36f);});
   live70[24]=Own70(live70[6],P(-.17f,.50f,.02f),0,()=>{D(white,.11f,0,0,.22f,.15f,.008f);Oval(red,.11f,0,0,.046f,.046f,.008f);});
   return true;
  }
  if(f==6&&i==1){ // wax dishes on a round stand of three floors
   Disc(timber,0,.16f,0,.66f,.32f);Disc(gold,0,.33f,0,.68f,.03f);Disc(red,0,1.80f,0,.66f,.20f);Disc(gold,0,1.69f,0,.68f,.03f);Disc(gold,0,1.91f,0,.68f,.03f);Disc(lightBox,0,1.672f,0,.58f,.012f);for(int k=0;k<4;k++){float a=(k+.5f)*PI/2;Disc(gold,.63f*Sin(a),1.0f,.63f*Cos(a),.018f,1.36f);}
   D(red,0,2.10f,0,1.24f,.32f,.06f);D(gold,0,2.10f,.01f,1.30f,.38f,.045f);Word67(1,"お 食 事 見 本",P(0,2.10f,-.045f),.13f);
   live70[8]=Own(P(0,.36f,0),()=>{Disc(cream,0,.62f,0,.035f,1.24f);
    for(int t=0;t<3;t++){float r=.56f-.05f*t,y=.03f+.43f*t;Disc(cream,0,y,0,r,.03f);Disc(gold,0,y,0,r+.012f,.016f);int n=t==2?5:6;
     for(int k=0;k<n;k++){float a=(k+t*.4f)*2*PI/n,x=(r-.15f)*Sin(a),z=(r-.15f)*Cos(a),b=y+.02f;Disc(white,x,b+.012f,z,.125f,.018f);
      switch((k+t*2)%6){
       case 0:Oval(yellow,x,b+.06f,z,.095f,.055f,.075f);Oval(red,x,b+.108f,z,.05f,.014f,.018f);break;
       case 1:Disc(lime,x,b+.12f,z,.050f,.20f);Oval(white,x,b+.235f,z,.048f,.040f,.048f);Oval(red,x+.015f,b+.285f,z,.017f,.017f,.017f);break;
       case 2:Disc(yellow,x,b+.065f,z,.060f,.09f);Disc(brown,x,b+.113f,z,.054f,.018f);Oval(red,x,b+.135f,z,.017f,.017f,.017f);break;
       case 3:Oval(white,x-.035f*Cos(a),b+.05f,z+.035f*Sin(a),.06f,.045f,.06f);Oval(brown,x+.04f*Cos(a),b+.04f,z-.04f*Sin(a),.065f,.035f,.055f);break;
       case 4:Disc(red,x,b+.05f,z,.085f,.07f);Oval(yellow,x,b+.088f,z,.075f,.02f,.075f);Oval(pink,x+.02f,b+.105f,z,.026f,.012f,.026f);break;
       default:for(int q=0;q<3;q++)Oval(q==0?pink:q==1?white:brown,x+.045f*Sin(q*2.1f),b+.055f,z+.045f*Cos(q*2.1f),.048f,.046f,.048f);break;}}}});
   return true;
  }
  if(f==6&&i==3){ // a pudding as big as a child
   Disc(timber,0,.26f,0,.60f,.52f);for(int k=0;k<18;k++){float a=k*PI/9;Detail(cube,k%2==0?red:white,P(.60f*Sin(a),.26f,.60f*Cos(a)),P(.212f,.50f,.02f),0,a*Rad2Deg);}Disc(gold,0,.53f,0,.64f,.03f);Oval(white,0,.57f,0,.60f,.035f,.60f);Board70("ジ ャ ン ボ プ リ ン",1.96f,1.5f,pink,.115f);
   var body=Turn63(Pts63(0,0,.44f,0,.465f,.03f,.455f,.09f,.335f,.50f,.31f,.545f,.27f,.56f,0,.56f),56);var top=Turn63(Pts63(.352f,.47f,.350f,.52f,.325f,.565f,.27f,.588f,0,.592f),56);
   live70[11]=Own(P(0,.59f,0),()=>{var custard=Paint("FBD466",.5f);var caramel=Paint("7A3512",.6f);Detail(body,custard,V.zero,V.one);Detail(top,caramel,V.zero,V.one);
    for(int k=0;k<11;k++){float a=k*.571f+.2f,l=.06f+.085f*((k*5)%7)/7f,r=.352f+.29f*l*.5f;Detail(bead,caramel,P(r*Sin(a),.49f-l,r*Cos(a)),P(.040f,l,.024f),-16,a*Rad2Deg);}
    for(int k=0;k<4;k++)Oval(white,.02f*Cos(k*2.1f),.63f+.048f*k,.02f*Sin(k*2.1f),.15f-.032f*k,.045f,.15f-.032f*k);Oval(red,0,.85f,0,.055f,.055f,.055f);Detail(drum,lime,P(.03f,.93f,0),P(.010f,.065f,.010f),0,0,-24);
    for(int k=-1;k<=1;k+=2){Oval(jet,.105f*k,.26f,-.418f,.026f,.036f,.014f);Oval(white,.105f*k-.008f,.274f,-.431f,.008f,.010f,.005f);Oval(pink,.185f*k,.205f,-.408f,.036f,.020f,.012f);}for(int k=-2;k<=2;k++)Oval(jet,.018f*k,.205f+.0035f*k*k,-.440f,.011f,.008f,.006f);});
   return true;
  }
  return false;
 }
 // ---- one shutter of the 8th floor is an object of its own, so that a small key can open it
 Transform keyShutter70;
 bool Shutter70(int f,int side,int j,Transform wall,float x,float depth){
  if(f!=7||side!=2||j!=0)return false;
  keyShutter70=Group(tower,"The shop with the key");var mine=Own70(keyShutter70,V.zero,0,()=>Shutter67(6.62f,2.84f),0);
  var foot=origin;V at=foot.MultiplyPoint3x4(P(0,2.84f,0));keyShutter70.SetPositionAndRotation(at,foot.rotation);mine.localPosition=P(0,-2.84f,0);return true;
 }
 // ---- the roof
 Transform wheel70,balloon70,soft70,cone70,soda70,crane70;readonly Material[] bulb70=new Material[3];readonly List<Transform> sway70=new List<Transform>();readonly List<Transform> birds70=new List<Transform>();
 void Roof70(){
  if(!trial)return;Material red=Paint("D63B2A",.45f,49),white=Paint("FFF6E4",.35f,49),blue=Paint("2F86B8",.45f,49),pink=Paint("FF9DB8",.35f,49),yellow=Paint("FFC93C",.5f,49),wood=Paint("8A5230",.25f,49),brass70=Paint("E0A63A",.7f,49),waffle=Paint("D9A25A",.25f,49),lime=Paint("58B368",.6f,49);
  foreach(var r in weathered.GetComponentsInChildren<MeshRenderer>(true))if(r.enabled&&!r.GetComponent<TextMesh>())r.sharedMaterial=Aged67(r.sharedMaterial,2);foreach(var r in renewed.GetComponentsInChildren<MeshRenderer>(true))if(r.enabled&&!r.GetComponent<TextMesh>())r.sharedMaterial=Aged67(r.sharedMaterial,1);
  foreach(var w in weathered.GetComponentsInChildren<TextMesh>(true))roofWords70.Add((w.transform,false));foreach(var w in renewed.GetComponentsInChildren<TextMesh>(true))roofWords70.Add((w.transform,true));
  for(int i=0;i<3;i++)bulb70[i]=new Material(Paint("FFE08A",0,3));
  wheel70=Group(rotor,"Lamps");for(int k=-1;k<=1;k+=2)for(int i=0;i<72;i++){float a=i*2*PI/72;Ball(wheel70,bulb70[i%3],6.47f*Cos(a),6.47f*Sin(a),k*1.16f,.115f);}
  for(int k=-1;k<=1;k+=2)for(int i=0;i<12;i++)for(int q=0;q<5;q++){float a=i*PI/6,r=1.7f+.92f*q;Ball(wheel70,bulb70[(q+2)%3],r*Cos(a),r*Sin(a),k*1.12f,.085f);}
  // the balloon seller
  balloon70=Group(roofRoot,"Balloons",era70[Slot70(5)].at);Shadow(balloon70,0,.02f,0,2.0f,1.8f);
  Own70(balloon70,V.zero,24,()=>{Disc(red,0,.42f,0,.42f,.62f);Disc(white,0,.42f,0,.43f,.16f);Disc(brass70,0,.75f,0,.46f,.05f);for(int k=-1;k<=1;k+=2){Disc(jet,.40f*k,.17f,0,.17f,.05f,true);}Disc(brass70,0,1.55f,0,.022f,1.6f);D(white,0,1.12f,-.40f,.86f,.36f,.03f);D(red,0,1.32f,-.40f,.90f,.05f,.035f);D(red,0,.92f,-.40f,.90f,.05f,.035f);},0);
  {var w=Group(balloon70,"Sign");w.localEulerAngles=P(0,24,0);Word(w,"ふうせん",P(0,1.12f,-.425f),.20f,"C4281C");}
  string[] dye={"E8432F","FFC933","2E9AD0","57B86A","FF8FB0","F28A2E","9A6FD0","FFF3DC"};
  for(int i=0;i<26;i++){float a=i*2.39996f,q=Sqrt((i+.6f)/26f),h=3.55f-.62f*q*q+.34f*Sin(i*3.1f);V top=P(1.12f*q*Sin(a),h,1.12f*q*Cos(a));int c=i;
   var t=Group(balloon70,"Balloon",P(0,1.7f,0));sway70.Add(t);Rod27(t,jet,V.zero,top-P(0,1.7f+.26f,0),.005f);var b=Paint(dye[c%8],.85f,49);Form(t,bead,b,top-P(0,1.7f,0),P(.215f,.265f,.215f));Ball(t,b,top.x,top.y-1.7f-.272f,top.z,.032f);Form(t,bead,Paint("FFFFFF",.9f,3),top+P(-.075f,.10f-1.7f,-.165f),P(.032f,.050f,.014f));}
  // soft ice: a stall with a cone taller than the stall
  soft70=Group(roofRoot,"Soft ice",era70[Slot70(7)].at);soft70.localEulerAngles=P(0,90,0);Shadow(soft70,0,.02f,0,3.6f,2.8f);
  Own70(soft70,V.zero,0,()=>{for(int k=-5;k<=5;k++)D(k%2==0?pink:white,k*.216f,.52f,-.62f,.216f,1.0f,.06f);D(white,0,.52f,.05f,2.38f,1.02f,1.26f);D(wood,0,1.05f,-.55f,2.56f,.07f,.50f);D(white,0,1.62f,.60f,2.38f,1.2f,.08f);for(int k=-1;k<=1;k+=2)D(white,1.15f*k,1.62f,.0f,.10f,1.2f,1.28f);
   D(pink,0,2.26f,.02f,2.66f,.12f,1.56f);for(int k=-6;k<=6;k++){Detail(cube,k%2==0?pink:white,P(k*.205f,2.17f,-.94f),P(.205f,.04f,.62f),-22);Oval(k%2==0?pink:white,k*.205f,2.03f,-1.225f,.102f,.09f,.016f);}
   D(blue,0,2.55f,-.62f,2.0f,.42f,.06f);D(brass70,0,2.55f,-.60f,2.08f,.50f,.05f);D(steel,.55f,1.36f,.05f,.62f,.62f,.52f);for(int k=0;k<3;k++){Disc(waffle,-.72f+.22f*k,1.17f,-.52f,.05f,.18f);Oval(k==1?pink:white,-.72f+.22f*k,1.31f,-.52f,.075f,.08f,.075f);Oval(k==1?pink:white,-.72f+.22f*k,1.40f,-.52f,.045f,.06f,.045f);}},0);
  Word(soft70,"ソフトクリーム",P(0,2.55f,-.66f),.235f,"FFF6D9");Word(soft70,"バニラ　いちご　　50円",P(0,.62f,-.66f),.13f,"C4281C");
  cone70=Group(soft70,"Cone",P(0,2.36f,.15f));
  {var curl=Grid(200,18,(u,v)=>{float a=u*2*PI*3.6f,b=v*2*PI,R=.56f*Pow(1-u,.75f)+.01f,r=.27f*Pow(1-u,.55f)+.012f;return P((R+r*Cos(b))*Sin(a),1.30f+1.42f*u+r*.92f*Sin(b),(R+r*Cos(b))*Cos(a));});
   var cup=Turn63(Pts63(0,0,.20f,0,.24f,.03f,.52f,.90f,.60f,.92f,.62f,1.05f,.60f,1.18f,0,1.18f),48,24,.05f,.04f,.90f);
   Own70(cone70,V.zero,0,()=>{Detail(cup,waffle,V.zero,V.one);for(int k=0;k<7;k++)for(int q=0;q<14;q++){float y=.12f+.115f*k,a=(q+.5f*(k%2))*2*PI/14,r=.215f+.31f*(y/.9f);Detail(cube,Paint("B97E38",.2f,49),P(r*Sin(a),y,r*Cos(a)),P(.030f,.075f,.02f),0,a*Rad2Deg,k%2==0?38:-38);}Disc(white,0,1.36f,0,.55f,.36f);Oval(white,0,1.62f,0,.42f,.5f,.42f);Detail(curl,white,V.zero,V.one);},0);}
  // two glasses of cream soda on the table under the parasol
  soda70=Group(roofRoot,"Cream soda",era70[Slot70(9)].at+P(0,.88f,0));
  for(int i=0;i<3;i++){float a=i*2.09f+.6f;V c=P(.40f*Sin(a),0,.40f*Cos(a));var t=Group(soda70,"Glass",c);t.localScale=V.one*1.5f;var soda=i==1?Paint("FF6F8A",.9f,49):Paint("35C46A",.9f,49);Own70(t,V.zero,0,()=>{Disc(white,0,.008f,0,.055f,.016f);Disc(white,0,.035f,0,.012f,.05f);Disc(soda,0,.135f,0,.052f,.16f);Oval(white,0,.225f,0,.052f,.042f,.052f);Oval(red,.018f,.272f,-.012f,.018f,.018f,.018f);Detail(drum,red,P(-.026f,.29f,.01f),P(.011f,.075f,.011f),0,0,16);},0);}
  // cranes of folded paper from the great machine down to the red awning
  crane70=Group(roofRoot,"Paper cranes");Mesh bird=Crane70();string[] paper={"FF5A44","FFD54A","4DB8EE","6FD488","FFA6C2","FF9E45","B892EA","FFFFFF"};
  for(int side=0;side<2;side++){
   V hang=P(side==0?2.35f:16.85f,15.9f,23.1f);Rod27(crane70,wood,hang+P(-.95f,0,0),hang+P(.95f,0,0),.06f);Rod27(crane70,wood,hang,hang+P(side==0?1.2f:-1.2f,-.1f,1.0f),.05f);for(int k=-1;k<=1;k+=2)Ball(crane70,red,hang.x+.98f*k,hang.y,hang.z,.10f);
   for(int l=0;l<5;l++){int line=l,s=side;var t=Group(crane70,"Strand",hang+P((l-2)*.40f,0,0));birds70.Add(t);int n=17+(l%2==0?3:0);
    Own70(t,V.zero,0,()=>{Detail(cube,jet,P(0,-.29f*n,0),P(.012f,.58f*n,.012f));for(int i=0;i<n;i++)Detail(bird,Paint(paper[(i/3+line+s*3)%8],.1f,49),P(.03f*Sin(i*2),-.55f-.56f*i,.03f*Cos(i*3)),V.one*1.12f,0,i*63+line*40+(i%2)*90);Oval(red,0,-.58f*n-.12f,0,.10f,.13f,.10f);},0);}}
  foreach(var t in new[]{wheel70,balloon70,soft70,soda70,crane70})foreach(var q in t.GetComponentsInChildren<Transform>(true))q.gameObject.layer=11;
 }
 Mesh Crane70(){
  V rf=P(-.15f,.06f,0),rb=P(.17f,.06f,0),bot=P(.0f,-.24f,0),top=P(.01f,.15f,0);var f=new List<V>();
  for(int s=-1;s<=1;s+=2){V bulge=P(.01f,-.05f,.10f*s),a=P(-.13f,.03f,.045f*s),b=P(.15f,.03f,.045f*s),m=P(.005f,.085f,.055f*s),tip=P(.03f,.33f,.56f*s),nt=P(-.42f,.37f,0),bk=P(-.60f,.245f,0),n0=P(-.10f,-.10f,.035f*s),n1=P(-.36f,.27f,.018f*s);
   f.AddRange(new[]{rf,bulge,top,top,bulge,rb,rf,bot,bulge,bulge,bot,rb,a,tip,m,m,tip,b,rf,nt,n0,n0,nt,n1,nt,bk,n1,rb,P(.12f,-.10f,.035f*s),P(.52f,.40f,0)});}
  return Fold63(f.ToArray());
 }
 bool RoofBlock70(float x,float z){
  if(!trial||balloon70==null)return false;V b=balloon70.localPosition,s=soft70.localPosition;
  return balloon70.gameObject.activeSelf&&Abs(x-b.x)<.75f&&Abs(z-b.z)<.75f||soft70.gameObject.activeSelf&&Abs(x-s.x)<1.45f&&Abs(z-s.z)<1.65f;
 }
 float Pop70(int id){if(Whole70)return 1;int i=Slot70(id);if(!Has70(id)||wait70.Contains(id))return 0;if(show70!=id)return 1;float u=Clamp01((showAge70-Bloom70)/.75f);return u<=0?0:1+.9f*Pow(1-u,2)*Sin(u*7.5f)*-1+(-Pow(1-u,3));}
 void Tick70(float dt){
  if(!trial||balloon70==null)return;float t=Time.time;bool calm=d.calm63;
  // whose turn it is to be seen
  if(show70>=0){showAge70+=dt;if((jackpot63>=0||rush67||opening!=0)&&showAge70<ShowFor70-.3f)showAge70=ShowFor70-.3f;if(showAge70>ShowFor70){show70=-1;}}
  else if(wait70.Count>0&&Free70){show70=wait70[0];wait70.RemoveAt(0);showAge70=0;Voice63("recall",.35f,1.3f);}
  if(show70>=0&&showAge70>=Bloom70&&showAge70-dt<Bloom70){Voice63("swap",.75f,1.05f);Voice63("heal",.45f,1.25f);}if(show70>=0&&showAge70>=1.5f&&showAge70-dt<1.5f)Voice63("ding",.5f,1.1f);
  // the shop
  bool mine=!d.rooftop&&d.floor==d.bottom||!d.rooftop&&d.floor<=7&&d.floor>=5;
  if(mine){
   if(live70[1])live70[1].localRotation=Q.Euler(0,0,0)*Q.Euler(3*Sin(t*1.1f),0,8*Sin(t*1.7f));
   if(row70A!=null)for(int k=0;k<5;k++){
    void Put(Transform[] row,float y,float z,int way,int seed){float x=(k-2)*.25f+.07f*way*Sin(t*1.25f);float beat=Repeat(t*.36f+seed*.5f,5);float down=(int)beat==k?Smooth((beat%1)/.10f)*Smooth((1-beat%1)/.16f):0;row[k].localPosition=liveAt70+Q.Euler(0,180,0)*P(x,y,z);row[k].localRotation=Q.Euler(0,180,0)*Q.Euler(86*down,0,0);}
    Put(row70A,.998f,.10f,1,0);Put(row70B,1.358f,.23f,-1,5);}
   if(live70[6]){live70[6].localEulerAngles=P(0,180+t*24,0);live70[24].localEulerAngles=P(0,16*Sin(t*3.1f),4*Sin(t*4.7f));}
   if(live70[8])live70[8].localEulerAngles=P(0,t*20,0);
   if(live70[11]){float beat=Repeat(t,3.2f),w=Exp(-beat*1.5f)*Sin(beat*13)*(calm?.4f:1);live70[11].localScale=P(1-.045f*w,1+.09f*w,1-.045f*w);live70[11].localRotation=Q.Euler(0,180,0)*Q.Euler(0,0,3.4f*Exp(-beat*1.3f)*Sin(beat*9.5f)*(calm?.4f:1));}
  }
  if(keyShutter70){bool here=d.bottom>=7&&!d.finish&&!tour&&(!d.rooftop)&&Abs(d.floor-7)<=1||opening==7;if(keyShutter70.gameObject.activeSelf!=here)keyShutter70.gameObject.SetActive(here);float up=opening==7?Smooth(slide*2.2f):Has70(3)&&!wait70.Contains(3)?show70==3?Smooth((showAge70-Bloom70)/1.7f):1:0;keyShutter70.localScale=P(1,Lerp(1,.035f,up),1);}
  // the roof
  void On(Transform o,float k){bool on=k>.01f;if(o.gameObject.activeSelf!=on)o.gameObject.SetActive(on);if(on)o.localScale=V.one*Max(.01f,k);}
  float lamps=Pop70(0);On(wheel70,lamps>0?1:0);if(lamps>0)for(int i=0;i<3;i++){bool lit=((int)(t*(calm?1.4f:3))+i)%3!=0;bulb70[i].SetColor("_Tint",C(lit?i==1?"FFB257":"FFF0B0":"8A5A2A")*Clamp01(lamps));}
  On(balloon70,Pop70(5));On(soft70,Pop70(7));On(soda70,Pop70(9));float line=Pop70(10);On(crane70,line>0?1:0);
  if(balloon70.gameObject.activeSelf)for(int i=0;i<sway70.Count;i++)sway70[i].localRotation=Q.Euler(3.2f*Sin(t*1.05f+i*.21f)+1.2f*Sin(t*2.3f+i),0,4.2f*Sin(t*.83f+i*.17f));
  if(soft70.gameObject.activeSelf)cone70.localEulerAngles=P(0,t*32,0);
  if(crane70.gameObject.activeSelf)for(int i=0;i<birds70.Count;i++){float k=show70==10?Smooth((showAge70-Bloom70-.16f*(i%5))/.9f):1;birds70[i].localScale=P(1,Max(.001f,k),1);birds70[i].localRotation=Q.Euler(1.3f*Sin(t*1.1f+i*.7f),14*Sin(t*.6f+i),2.0f*Sin(t*.9f+i*.6f));}
  foreach(var w in roofWords70){bool inn=RoofInside70(w.t.position),on=Whole70||!RoofIsles70||inn==w.fresh;if(w.t.gameObject.activeSelf!=on)w.t.gameObject.SetActive(on);}
  Rounds70(d.rooftop);
 }
 readonly List<(Transform t,bool fresh)> roofWords70=new List<(Transform,bool)>();
 bool RoofInside70(V at){V o=at-roofRoot.position;for(int i=0;i<era70.Length;i++)if(era70[i].roof){float r=Size70(i);if(r>0&&new Vector2(o.x-era70[i].at.x,o.z-era70[i].at.z).magnitude<r)return true;}return false;}
 static readonly V liveAt70=P(-12.9f,28,-6.35f);                        // the shooting stall in its floor's own holder
 bool Free70=>!d.rooftop&&!riding&&opening==0&&recall68<0&&menu==Page.None&&!rush67&&rushOver67>2.6f&&jackpot63<0&&reach63<1&&sinceEnd63>1.8f&&callAge63>1.8f&&(!AtDesk||prize<0)&&lostAge68>4.6f&&giantBurst68<0&&(giantSay68>3.4f||!giantIn68)&&(mail68<0||mailAge68<.05f)&&letter<0;
 // ---- the small picture of the place where it happens
 RenderTexture film70;Camera eye70;int filmed70=-1;
 void Film70(){
  if(show70<0||menu!=Page.None||filmed70==Time.frameCount)return;filmed70=Time.frameCount;if(!film70)film70=new RenderTexture(1152,648,24){antiAliasing=2};
  var e=era70[Slot70(show70)];float u=Smooth(showAge70/ShowFor70);V to=e.to,at=V.LerpUnclamped(e.eye,e.to,.02f+.13f*u);at=to+Q.Euler(0,Lerp(-7,7,u),0)*(at-to);
  if(e.roof){V a=shotAt63,b=shotTo63;float f=shotFov63;over70=true;overAt70=at;overTo70=to;overFov70=e.fov;Relay63Draw(film70);over70=false;shotAt63=a;shotTo63=b;shotFov63=f;return;}
  if(!eye70){eye70=Group(transform,"Eye of the old days").gameObject.AddComponent<Camera>();eye70.enabled=false;}
  eye70.CopyFrom(roomCam);eye70.enabled=false;eye70.targetTexture=film70;eye70.rect=new Rect(0,0,1,1);eye70.cullingMask=roomCam.cullingMask&~(1<<11);V o=tower.TransformPoint(P(0,4*(7-show70/6),0));eye70.transform.position=o+at;eye70.transform.rotation=Q.LookRotation(to-at,V.up);eye70.fieldOfView=e.fov;eye70.aspect=16f/9;
  Rounds70(false);eye70.Render();
 }
 bool over70;V overAt70,overTo70;float overFov70;
 void Hud70(){
  if(show70<0||menu!=Page.None)return;var e=era70[Slot70(show70)];float a=Smooth(showAge70/.28f)*Smooth((ShowFor70-showAge70)/.30f);if(a<.02f||!film70)return;
  float w=Min(552,W-728)*Lerp(.86f,1,a),h=w*9/16,x=W/2-w/2,y=16-40*(1-a);Pad(x-3,y+7,w+16,h+66,"2A1410",.42f*a,12);Pad(x-10,y-8,w+20,h+64,"F7EBCD",a,12);Pad(x-10,y-8,w+20,8,"D8362A",a,4);
  if(a<.7f)return;PrintAt(film70,new Rect(x,y+4,w,h));
  if(showAge70>Bloom70+.45f)Txt(e.say,x+4,y+h+8,w-8,40,Min(23,(int)((w-20)/e.say.Length)),"843428");else Txt(itemName63[e.id]+"……",x+4,y+h+8,w-8,40,21,"7A5A48");
  Pad(x+8,y+12,e.roof?74:70,28,"1F6B66",.94f,6);Txt(e.roof?"屋上":(8-e.id/6)+"階",x+8,y+12,e.roof?74:70,28,16,Paper);
 }
 string Home70(int id){int i=Slot70(id);return i<0||!Has70(id)?"":"　→　"+(era70[i].roof?"屋上の":(8-id/6)+"階の")+era70[i].what;}
}
