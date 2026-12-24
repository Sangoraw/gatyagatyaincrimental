using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// The shop has two ages. Closed: machines under dust sheets, shutters down, posters bleached and torn, litter, dead lamps.
// When the ring of light passes, each of these gives way, right where the ring is, to what stood there while the shop was open
// (the user, 2026-12-24: "あかりが戻ったら当時のものに変えたい"). Things drawn with age67=1 belong to the open shop, 2 to the closed one.
public partial class PeelStudio {
 bool Ages67=>trial&&!tour;
 int age67,built67,sheets67;                                             // built67: the floor being built; 8 = what stands beside the player on any floor
 readonly Transform[,] ages67=new Transform[3,9];
 readonly Dictionary<Material,List<CombineInstance>>[] parts67={null,new Dictionary<Material,List<CombineInstance>>(),new Dictionary<Material,List<CombineInstance>>()};
 readonly Dictionary<Material,Material>[] mats67={null,new Dictionary<Material,Material>(),new Dictionary<Material,Material>()};
 readonly List<(Transform t,int f,int age)> words67=new List<(Transform,int,int)>();
 Material Aged67(Material m,int age){if(!mats67[age].TryGetValue(m,out var a)){a=new Material(m);a.SetFloat("_Era",age);mats67[age][m]=a;}return a;}
 void Ages67Set(Transform holder,int f){for(int a=1;a<3;a++){ages67[a,f]=Group(holder,(a==1?"Open shop ":"Closed shop ")+(f+1));}}
 void FlushAges67(){
  for(int a=1;a<3;a++){
   foreach(var pair in parts67[a]){var m=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};m.CombineMeshes(pair.Value.ToArray(),true,true,false);Form(ages67[a,built67],m,Aged67(pair.Key,a),V.zero,V.one,"Things");}
   parts67[a].Clear();
  }
 }
 // parts made as objects of their own are baked and handed to one age
 void BakeAge67(Transform g,int age,int f){
  var was=still;still=g;int had=g.childCount;BakeFixtures();still=was;for(int i=had;i<g.childCount;i++)g.GetChild(i).SetPositionAndRotation(V.zero,Q.identity);
  foreach(var w in g.GetComponentsInChildren<TextMesh>())words67.Add((w.transform,f,age));
  foreach(Transform t in g.GetComponentsInChildren<Transform>(true))if(t.TryGetComponent<MeshRenderer>(out var r)&&!t.GetComponent<TextMesh>()){if(!r.enabled)Destroy(t.gameObject);else r.sharedMaterial=Aged67(r.sharedMaterial,age);}
 }
 void Word67(int age,string msg,V pos,float size,string color="FFF6D9",float yaw=0){
  if(!Ages67)return;var p=ages67[age,built67];Word(p,msg,P(0,0,0),size,color,yaw);var t=p.GetChild(p.childCount-1);
  t.SetPositionAndRotation(origin.MultiplyPoint3x4(pos),origin.rotation*Q.Euler(0,yaw,0));words67.Add((t,built67,age));
 }
 // a poster: as printed, and bleached and torn (the shader tears it)
 void Print67(Material m,V pos,V scale,float pitch=0,float yaw=0){
  if(!Ages67||age67!=0){Detail(quad,m,pos,scale,pitch,yaw);return;}
  age67=1;Detail(quad,m,pos,scale,pitch,yaw);age67=2;Detail(quad,m,pos,scale,pitch,yaw);age67=0;
 }
 Mesh sheetMesh67,drapeMesh67;Material sheet67;
 void Sheet67(float x,float z,float w,float h,float l,int seed){
  if(!sheetMesh67){
   sheetMesh67=Grid(72,16,(u,t)=>{
    float a=2*PI*u,c=Cos(a),s=Sin(a),k=t<.80f?1:Sqrt(Max(0,1-Pow((t-.80f)/.20f,2))),hang=Pow(1-Min(1,t/.80f),1.3f);
    float fold=1+hang*(.05f*Cos(11*a+1)+.035f*Cos(17*a+2.3f)+.05f)+.012f*Cos(5*a+7*t);
    return P(.5f*Sign(c)*Pow(Abs(c),.38f)*k*fold,t<.80f?t/.80f*.955f+hang*.016f*Sin(7*a):.955f+.045f*(1-k*k)+.012f*Sin(3*a)*k,.5f*Sign(s)*Pow(Abs(s),.38f)*k*fold);});
   // over a machine: it lies on the counter in front and climbs the back
   drapeMesh67=Grid(96,26,(u,t)=>{
    float a=2*PI*u,c=Cos(a),s=Sin(a),k=t<.86f?1:Sqrt(Max(0,1-Pow((t-.86f)/.14f,2))),h=t<.86f?t/.86f*.965f:.965f+.035f*(1-k*k),hang=Pow(1-Min(1,t/.86f),.8f);
    float front=Lerp(.52f,.185f,Smooth((h-.40f)/.13f))+.035f*Sin(3*a+h*5)*(1-hang),z=Sign(s)*Pow(Abs(s),.34f),x=Sign(c)*Pow(Abs(c),.34f);
    float fold=.030f*hang*(Cos(13*a+1)+.7f*Cos(23*a+2.1f+h*2))+.012f*Cos(7*a+9*h);
    return P((.492f+.6f*fold)*x*k,h+hang*.012f*Sin(9*a),(z<0?z*(front+fold):z*(.40f+.4f*fold))*k);});
   foreach(var m in new[]{sheetMesh67,drapeMesh67}){var uv=m.uv;for(int i=0;i<uv.Length;i++)uv[i]*=3.2f;m.uv=uv;}
   sheet67=new Material(Paint("C6BCA6",.04f,24));sheet67.SetFloat("_Sides",0);
  }
  int was=age67;age67=2;Detail(seed>=100?drapeMesh67:sheetMesh67,sheet67,P(x,.03f,z),P(w,h,l),0,seed>=100?0:seed%2*180);age67=was;
 }
 // a paper stuck on, a little askew
 void Paper67(float x,float y,float z,float w,float h,string msg,float size,float roll=2){
  int was=age67;age67=2;D(Paint("D9CDB2",.05f),x,y,z,w,h,.006f,roll);for(int s=-1;s<=1;s+=2)D(Paint("B79B5C",.2f),x+s*w*.44f,y+h*.47f,z-.004f,.09f,.035f,.006f,roll+s*24);age67=was;Word67(2,msg,P(x,y,z-.012f),size,"5A3A2C");
 }
 void Shutter67(float w,float h){
  int was=age67;age67=2;var slat=Paint("8E9089",.35f);D(Paint("5C5E5A",.2f),0,h/2,-.105f,w,h,.03f);int n=RoundToInt(h/.135f);for(int i=0;i<n;i++)D(slat,0,(i+.5f)*h/n,-.135f,w,h/n*.80f,.028f);
  D(Paint("6D6A60",.3f),0,.05f,-.15f,w,.1f,.06f);D(jet,0,.62f,-.158f,.24f,.05f,.03f);age67=was;
 }
 // ---- things of those days, each under a sheet until its floor is alight
 static readonly V[] spots67={P(12,0,-.95f),P(7,0,-6.35f),P(10.9f,0,-6.35f),P(-6.4f,180,-6.35f),P(-12.9f,0,-6.35f),P(-12,0,19.1f),P(12,0,19.1f)};
 static readonly V NoteAt68=P(-12.7f,0,-1.5f);
 // a letter on a stand: it is only there once the lights are back
 void Note68(Transform p,int f){
  BaseAt(p,NoteAt68.x,0,NoteAt68.z,-62);age67=1;Contact(0,0,1.1f,.8f);Disc(gold,0,.03f,0,.24f,.05f);Disc(gold,0,.55f,0,.022f,1.05f);
  D(timber,0,1.32f,.02f,.92f,.66f,.05f);D(Paint("C79A5B",.1f,24),0,1.32f,-.008f,.84f,.58f,.02f);D(Paint("FFFBEF",.1f),.17f,1.32f,-.024f,.36f,.48f,.008f,-3);for(int i=0;i<7;i++)D(Paint("8A7A6A",.1f),.17f+(i==6?-.06f:0),1.48f-.052f*i,-.030f,i==6?.16f:.28f,.010f,.003f,-3);
  D(Paint("FFFFFF",.2f),-.20f,1.36f,-.024f,.36f,.29f,.008f,4);D(Paint(f==7?"8FB6C8":f==6?"E3B26A":f==5?"C9543F":f==4?"3F3A78":f==3?"8A6A3E":f==2?"D63B2A":f==1?"6FA8DC":"E9B44C",.2f),-.20f,1.37f,-.030f,.31f,.20f,.004f,4);Oval(Paint("D63B2A",.6f),.17f,1.545f,-.04f,.022f,.022f,.022f);Oval(Paint("3E8FC4",.6f),-.20f,1.49f,-.04f,.022f,.022f,.022f);
  D(Paint("9C3A2A",.3f),0,.885f,-.01f,.80f,.13f,.04f);
  D(gold,0,1.74f,-.10f,.44f,.035f,.09f);D(lightBox,0,1.718f,-.10f,.40f,.014f,.07f);Disc(gold,0,1.68f,.02f,.012f,.16f);Word67(1,"の こ っ て い た 手 紙",P(0,.885f,-.040f),.050f,"FFF1C4");age67=0;
 }
 bool Spot67(V p){if(!Ages67)return false;if(Restored&&Abs(p.x-NoteAt68.x)<.62f&&Abs(p.z-NoteAt68.z)<.42f&&!(Abs(eye.x-NoteAt68.x)<.62f&&Abs(eye.z-NoteAt68.z)<.42f))return true;for(int i=0;i<spots67.Length;i++){V s=spots67[i];if(d.floor==0&&(i==1||i==2))continue;if(Abs(p.x-s.x)<1.06f&&Abs(p.z-s.z)<.98f)return true;}return false;}
 int Thing67(int f,int i)=>f==7?new[]{0,3,1,2,4,1,3}[i]:f==6?new[]{5,6,9,8,7,8,5}[i]:f==5?new[]{12,10,11,13,0,11,10}[i]:f==4?new[]{14,16,17,15,16,17,15}[i]:f==3?new[]{18,20,19,22,21,20,18}[i]:f==2?new[]{24,23,25,26,27,23,25}[i]:f==1?new[]{28,31,30,29,32,30,29}[i]:f==0?new[]{35,34,33,37,36,34,33}[i]:(i*3+(7-f)*4)%10;
 void Things67(Transform p,int f){
  if(f>=Last63)Note68(p,f);
  for(int i=0;i<spots67.Length;i++){
   if(f==0&&(i==1||i==2))continue;   // the photographer's window stands there
   V s=spots67[i];float yaw=s.z<-5?180:0;BaseAt(p,s.x,0,s.z,yaw);age67=1;Contact(0,0,2.1f,1.8f);if(!Live70(f,i,p,s,yaw))Thing(Thing67(f,i));
   Sheet67(0,0,1.45f+.12f*(i%2),1.62f+.16f*(i%3),1.18f,i+f);age67=2;Contact(0,0,2.2f,1.9f);age67=0;
  }
 }
 void Thing(int k){
  if(k>=28){Hall68(k);return;}if(k>=18){Rooms68(k);return;}
  Material red=Paint("D63B2A",.55f),white=Paint("FFF6E4",.4f),blue=Paint("3E8FC4",.5f),pink=Paint("FF9DB8",.35f),yellow=Paint("FFC93C",.5f),sky=Paint("93C8E4",.4f),brown=Paint("7A4526",.4f),lime=Paint("58B368",.6f),glow=lightBox;
  void Coin(float x){D(red,x,.48f,-.42f,.25f,.9f,.25f);D(gold,x,.95f,-.42f,.29f,.06f,.29f);D(jet,x,.78f,-.553f,.04f,.11f,.015f);D(white,x,.60f,-.552f,.17f,.13f,.012f);Word67(1,"10円",P(x,.60f,-.566f),.075f,"B3261E");}
  void Board(string msg,float y,float w,Material back,float size=.17f){for(int s=-1;s<=1;s+=2)Disc(gold,s*w*.42f,y/2,.42f,.022f,y);D(gold,0,y,.40f,w+.07f,.37f,.05f);D(back,0,y,.372f,w,.30f,.03f);for(int j=0;j<9;j++)Oval(glow,(j-4)*w/8.6f,y+.215f,.385f,.028f,.028f,.028f);Word67(1,msg,P(0,y,.35f),size);}
  void Base(Material m){Disc(steel,0,.05f,0,.62f,.1f);Disc(m,0,.15f,0,.55f,.12f);Disc(chrome,0,.38f,0,.075f,.4f);}
  switch(k){
   case 0: // a rocket to ride
    Base(blue);Oval(white,0,1.02f,0,.74f,.31f,.31f);Oval(red,-.60f,1.02f,0,.27f,.215f,.215f);Disc(gold,-.02f,.70f,0,.2f,.08f);
    D(red,.60f,1.32f,0,.30f,.46f,.05f,-24);for(int s=-1;s<=1;s+=2){D(red,.58f,.98f,s*.29f,.34f,.05f,.30f);Oval(sky,-.27f,1.13f,s*.265f,.095f,.095f,.05f);Oval(yellow,.12f,1.04f,s*.305f,.075f,.075f,.03f);}
    Oval(yellow,.80f,1.02f,0,.13f,.15f,.15f);Oval(red,.88f,1.02f,0,.09f,.10f,.10f);D(jet,.10f,1.31f,0,.36f,.07f,.32f);D(chrome,-.16f,1.42f,0,.03f,.16f,.36f);Coin(.74f);Board("う ち ゅ う 号",1.93f,1.42f,blue);break;
   case 1: // an elephant to ride
    Base(yellow);Oval(sky,.06f,.93f,0,.50f,.40f,.36f);Oval(sky,-.50f,1.16f,0,.29f,.29f,.27f);for(int s=-1;s<=1;s+=2){Oval(blue,-.40f,1.20f,s*.30f,.20f,.25f,.045f);Oval(jet,-.70f,1.24f,s*.145f,.035f,.045f,.03f);for(int q=-1;q<=1;q+=2)Disc(sky,.06f+q*.30f,.54f,s*.20f,.10f,.36f);}
    for(int j=0;j<6;j++)Oval(sky,-.76f-.05f*Sin(j*.6f),1.10f-.085f*j,0,.092f-.007f*j,.085f,.085f);
    D(red,.10f,1.28f,0,.52f,.05f,.52f);D(gold,.10f,1.25f,0,.56f,.03f,.56f);D(jet,.12f,1.34f,0,.34f,.07f,.30f);Coin(.76f);Board("ぞ う さ ん",1.93f,1.3f,red);break;
   case 2: // cotton candy
    D(pink,0,.50f,0,1.16f,.86f,.72f);for(int j=-4;j<=4;j++)D(white,j*.128f,.50f,-.365f,.062f,.84f,.02f);Disc(chrome,0,1.0f,0,.40f,.17f);
    for(int j=0;j<7;j++)Oval(j%2==0?pink:white,.22f*Cos(j*.9f),1.13f+.05f*(j%3),.22f*Sin(j*.9f),.17f,.12f,.17f);for(int s=-1;s<=1;s+=2){Disc(white,s*.47f,1.13f,-.2f,.012f,.42f);Oval(s<0?pink:sky,s*.47f,1.42f,-.2f,.17f,.20f,.16f);}
    Board("わ た が し",1.93f,1.34f,red);break;
   case 3: // balloons
    Disc(red,0,.13f,0,.34f,.26f);Disc(white,0,.28f,0,.36f,.05f);Disc(gold,0,.95f,0,.022f,1.35f);D(white,0,.80f,-.05f,.62f,.32f,.03f);Word67(1,"ふうせん",P(0,.80f,-.075f),.125f,"B3261E");
    for(int j=0;j<15;j++){float a=j*2.4f,r=.13f+.115f*Sqrt(j);V at=P(r*Cos(a),1.94f-.05f*Sqrt(j)*(j%3-.2f),r*Sin(a)*.8f);Oval(Paint(colors[j%6],.85f),at.x,at.y,at.z,.165f,.20f,.165f);Disc(cream,at.x*.5f,1.48f,at.z*.5f,.004f,.5f);}break;
   case 4: // ring toss
    for(int t=0;t<3;t++){D(t%2==0?red:white,0,.20f+.21f*t,-.28f+.30f*t,1.36f,.40f+.42f*t,.30f);D(gold,0,.41f+.42f*t,-.28f+.30f*t,1.40f,.025f,.32f);
     for(int j=0;j<4;j++){float x=(j-1.5f)*.33f,y=.42f+.42f*t;var m=Paint(colors[(j+t*2)%6],.6f);if((j+t)%3==0){Oval(m,x,y+.11f,-.28f+.30f*t,.10f,.11f,.10f);Oval(m,x,y+.27f,-.28f+.30f*t,.075f,.075f,.075f);}else if((j+t)%3==1){Disc(m,x,y+.10f,-.28f+.30f*t,.075f,.20f);Disc(cream,x,y+.215f,-.28f+.30f*t,.05f,.03f);}else{D(m,x,y+.10f,-.28f+.30f*t,.18f,.20f,.13f);D(cream,x,y+.10f,-.352f+.30f*t,.13f,.12f,.01f);}}}
    Board("わ な げ",2.02f,1.3f,blue);break;
   case 5: // the giant soft ice
    Disc(red,0,.10f,0,.50f,.2f);for(int j=0;j<7;j++)Disc(j%2==0?Paint("D9A25A",.3f):Paint("C48B45",.3f),0,.27f+.105f*j,0,.15f+.033f*j,.105f);Disc(Paint("D9A25A",.3f),0,1.01f,0,.42f,.09f);
    for(int j=0;j<5;j++)Oval(white,.03f*Cos(j*2.1f),1.17f+.17f*j,.03f*Sin(j*2.1f),.41f-.082f*j,.135f,.41f-.082f*j);Oval(white,.03f,1.97f,0,.05f,.12f,.05f);
    D(red,0,.47f,-.45f,.86f,.24f,.03f);Word67(1,"ソフトクリーム",P(0,.47f,-.475f),.086f);break;
   case 6: // the window of wax dishes
    D(timber,0,.40f,.05f,1.44f,.80f,.70f);D(gold,0,.81f,.05f,1.48f,.03f,.74f);D(red,0,1.30f,.36f,1.44f,1.0f,.06f);D(timber,0,1.83f,.10f,1.50f,.14f,.72f);D(glow,0,1.75f,-.10f,1.30f,.03f,.10f);for(int s=-1;s<=1;s+=2)D(gold,s*.72f,1.30f,-.27f,.03f,.98f,.03f);D(cream,0,1.27f,.14f,1.40f,.025f,.34f);
    for(int t=0;t<2;t++)for(int j=0;j<4;j++){float x=(j-1.5f)*.33f,y=t==0?.83f:1.29f,z=t==0?-.10f:.13f;Disc(white,x,y+.012f,z,.135f,.02f);int dish=(j+t*2)%4;
     if(dish==0){Oval(yellow,x,y+.055f,z,.105f,.055f,.075f);D(red,x,y+.105f,z,.12f,.015f,.03f,12);}else if(dish==1){Disc(lime,x,y+.12f,z,.055f,.20f);Oval(white,x,y+.24f,z,.052f,.04f,.052f);Oval(red,x+.02f,y+.285f,z,.018f,.018f,.018f);}
     else if(dish==2){Disc(yellow,x,y+.065f,z,.062f,.09f);Disc(brown,x,y+.115f,z,.056f,.02f);Oval(white,x,y+.14f,z,.03f,.025f,.03f);}else{Oval(white,x-.04f,y+.05f,z,.06f,.05f,.06f);Oval(brown,x+.05f,y+.045f,z,.06f,.035f,.05f);D(red,x-.04f,y+.14f,z,.06f,.035f,.004f);Disc(cream,x-.07f,y+.115f,z,.003f,.10f);}}
    Word67(1,"お 食 事 見 本",P(0,1.83f,-.275f),.105f);break;
   case 7: // juice
    D(steel,0,.45f,.05f,1.10f,.88f,.62f);D(chrome,0,.90f,.05f,1.16f,.05f,.68f);D(white,0,.52f,-.27f,.90f,.42f,.02f);Word67(1,"つめたい\nジュース",P(0,.52f,-.29f),.135f,"C4281C");
    for(int s=-1;s<=1;s+=2){Disc(chrome,s*.28f,.98f,.05f,.215f,.12f);Oval(s<0?Paint("FF9A2E",.9f):Paint("8E4FB8",.9f),s*.28f,1.24f,.05f,.215f,.25f,.215f);Disc(chrome,s*.28f,1.49f,.05f,.12f,.05f);Oval(white,s*.28f-.07f,1.36f,-.10f,.03f,.05f,.02f);D(chrome,s*.28f,.985f,-.24f,.05f,.05f,.12f);}Board("オ レ ン ジ ・ グ レ ー プ",1.95f,1.4f,lime,.092f);break;
   case 8: // shaved ice
    D(sky,0,.42f,.05f,.96f,.84f,.66f);D(white,0,.86f,.05f,1.02f,.05f,.72f);D(blue,0,1.42f,.12f,.44f,.18f,.36f);Disc(blue,0,1.14f,.26f,.05f,.56f);Disc(chrome,.32f,1.42f,.12f,.19f,.03f,true);Disc(chrome,0,1.29f,.10f,.12f,.16f);
    Disc(Paint("BFE6EA",.9f),0,.95f,.02f,.15f,.12f);Oval(white,0,1.05f,.02f,.15f,.13f,.15f);Oval(red,0,1.13f,.02f,.10f,.06f,.10f);for(int j=0;j<3;j++){Disc(j==0?red:j==1?lime:yellow,-.36f+.13f*j,.99f,-.18f,.042f,.22f);Disc(white,-.36f+.13f*j,1.12f,-.18f,.02f,.05f);}
    D(white,0,1.97f,.30f,.92f,.52f,.02f);D(sky,0,1.74f,.285f,.92f,.08f,.02f);Word67(1,"氷",P(0,1.98f,.27f),.42f,"D8301F");for(int s=-1;s<=1;s+=2)Disc(gold,s*.47f,1.1f,.32f,.018f,2.2f);break;
   case 9: // the plate for children
    for(int s=-1;s<=1;s+=2)Disc(timber,s*.42f,.55f,.10f,.03f,1.1f);D(timber,0,1.08f,0,1.24f,.07f,.86f);Oval(white,0,1.14f,0,.55f,.05f,.38f);Oval(Paint("F2A15E",.3f),-.20f,1.24f,.02f,.17f,.15f,.16f);Disc(cream,-.20f,1.47f,.02f,.007f,.30f);D(white,-.105f,1.56f,.02f,.18f,.12f,.008f);Oval(red,-.105f,1.56f,.02f,.04f,.04f,.008f);
    Oval(brown,.16f,1.20f,.08f,.13f,.06f,.09f);Oval(yellow,.18f,1.20f,-.14f,.13f,.05f,.08f);Oval(red,.34f,1.20f,-.02f,.05f,.05f,.05f);Oval(lime,.05f,1.19f,-.22f,.09f,.04f,.05f);Board("お 子 様 ラ ン チ",1.99f,1.44f,red,.15f);break;
   case 10: // the electric train on its table
    D(timber,0,.36f,0,1.46f,.72f,.94f);D(Paint("6FAE5C",.15f),0,.735f,0,1.42f,.04f,.90f);D(gold,0,.70f,0,1.50f,.03f,.98f);
    for(int j=0;j<30;j++){float a=j*2*PI/30;Detail(cube,Paint("6B4A30",.2f),P(.54f*Cos(a),.762f,.31f*Sin(a)),P(.028f,.012f,.115f),0,90-a*Rad2Deg);}for(int s=-1;s<=1;s+=2)for(int j=0;j<40;j++){float a=(j+.5f)*2*PI/40,rx=.54f+.028f*s,rz=.31f+.028f*s;V q=P(-rx*Sin(a),0,rz*Cos(a));Detail(cube,chrome,P(rx*Cos(a),.775f,rz*Sin(a)),P(.012f,.012f,q.magnitude*2*PI/40*1.08f),0,Atan2(q.x,q.z)*Rad2Deg);}
    D(jet,-.06f,.815f,-.31f,.30f,.05f,.10f);Disc(jet,-.03f,.885f,-.31f,.055f,.001f);Oval(jet,-.10f,.875f,-.31f,.15f,.055f,.052f);D(red,.07f,.90f,-.31f,.12f,.14f,.115f);Disc(gold,-.19f,.945f,-.31f,.018f,.07f);for(int c=0;c<2;c++)D(c==0?blue:Paint("8E3B2A",.5f),.29f+.24f*c,.87f,-.29f+.05f*c,.20f,.13f,.105f);
    D(Paint("4E8F48",.1f),.30f,.86f,.28f,.42f,.24f,.22f);Oval(Paint("4E8F48",.1f),.30f,.97f,.28f,.21f,.09f,.11f);for(int j=0;j<4;j++){Disc(brown,-.22f+.13f*j,.80f,.02f+.05f*(j%2),.012f,.09f);Oval(lime,-.22f+.13f*j,.90f,.02f+.05f*(j%2),.055f,.09f,.055f);}
    D(white,-.42f,.86f,.05f,.15f,.18f,.12f);D(red,-.42f,.97f,.05f,.19f,.05f,.16f);Board("で ん ど う き か ん し ゃ",1.93f,1.6f,blue,.098f);break;
   case 11: // a bear as big as a child, and two friends
    D(red,0,.17f,0,1.36f,.34f,.92f);D(gold,0,.35f,0,1.40f,.03f,.96f);{var fur=Paint("B9824A",.05f,24);var pale=Paint("EBCB97",.05f,24);
    Oval(fur,0,.80f,.05f,.34f,.40f,.28f);Oval(pale,0,.78f,-.12f,.22f,.27f,.14f);Oval(fur,0,1.36f,.02f,.27f,.25f,.24f);for(int s=-1;s<=1;s+=2){Oval(fur,.20f*s,1.56f,.04f,.095f,.095f,.06f);Oval(pale,.20f*s,1.56f,-.005f,.055f,.055f,.04f);Oval(fur,.33f*s,.92f,-.08f,.11f,.21f,.12f,28*s);Oval(fur,.20f*s,.47f,-.24f,.12f,.12f,.21f);Oval(pale,.20f*s,.47f,-.43f,.085f,.085f,.03f);Oval(jet,.095f*s,1.40f,-.205f,.026f,.030f,.02f);Oval(red,.09f*s,1.12f,-.19f,.085f,.055f,.035f,18*s);}
    Oval(pale,0,1.29f,-.19f,.115f,.085f,.08f);Oval(jet,0,1.325f,-.265f,.034f,.024f,.02f);Oval(red,0,1.12f,-.20f,.04f,.04f,.04f);
    for(int s=-1;s<=1;s+=2){var f=s<0?white:pink;Oval(f,.53f*s,.55f,-.16f,.13f,.17f,.12f);Oval(f,.53f*s,.79f,-.18f,.115f,.105f,.105f);for(int q=-1;q<=1;q+=2){Oval(f,.53f*s+.05f*q,.97f,-.16f,.030f,.12f,.025f,-7*q);Oval(jet,.53f*s+.045f*q,.81f,-.277f,.014f,.018f,.012f);}Oval(red,.53f*s,.775f,-.285f,.016f,.012f,.012f);}}
    Board("ぬ い ぐ る み",1.96f,1.34f,red);break;
   case 12: // the robot of the season, taller than the children who came for him
    D(white,0,.13f,0,1.20f,.26f,.90f);D(red,0,.27f,0,1.24f,.03f,.94f);for(int s=-1;s<=1;s+=2){D(red,.17f*s,.50f,0,.21f,.42f,.24f);D(brown,.17f*s,.33f,-.05f,.25f,.11f,.34f);D(s<0?red:blue,.44f*s,.93f,-.04f,.14f,.34f,.17f,7*s);D(s<0?red:blue,.47f*s,.68f,-.09f,.12f,.22f,.15f);Oval(gold,.40f*s,1.10f,0,.085f,.085f,.085f);D(steel,.47f*s-.035f,.53f,-.12f,.03f,.11f,.08f,14);D(steel,.47f*s+.035f,.53f,-.12f,.03f,.11f,.08f,-14);Disc(gold,.13f*s,.86f,-.215f,.075f,.03f,true);Disc(white,.13f*s,.86f,-.233f,.058f,.02f,true);D(jet,.13f*s+.012f,.875f,-.248f,.012f,.055f,.008f,-35*s);Disc(gold,.12f*s,1.46f,-.205f,.092f,.03f,true);Disc(white,.12f*s,1.46f,-.224f,.076f,.02f,true);Disc(jet,.12f*s,1.46f,-.238f,.034f,.02f,true);Disc(gold,.27f*s,1.42f,0,.07f,.08f);}
    D(red,0,.95f,0,.66f,.54f,.40f);D(white,0,1.08f,-.205f,.46f,.22f,.02f);for(int j=0;j<8;j++)Oval(red,.055f*Sin(j*PI/4),1.08f+.055f*Cos(j*PI/4),-.22f,.028f,.028f,.008f);Oval(gold,0,1.08f,-.224f,.025f,.025f,.008f);D(steel,0,1.25f,0,.20f,.07f,.20f);D(red,0,1.42f,0,.48f,.33f,.37f);D(white,0,1.315f,-.19f,.28f,.065f,.02f);for(int j=0;j<7;j++)D(jet,-.12f+.04f*j,1.315f,-.203f,.012f,.052f,.008f);Disc(chrome,0,1.64f,0,.014f,.12f);Oval(glow,0,1.72f,0,.045f,.045f,.045f);
    Board("ロ ボ ッ ト く ん",2.02f,1.44f,blue,.15f);break;
   case 13: // a castle of building blocks
    D(timber,0,.20f,0,1.44f,.40f,.90f);D(gold,0,.41f,0,1.48f,.03f,.94f);for(int j=0;j<4;j++){var m=Paint(colors[j],.35f);float x=(j-1.5f)*.34f,z=j%2==0?.08f:-.10f;D(m,x,.56f,z,.22f,.28f,.22f);D(Paint(colors[(j+2)%6],.35f),x,.80f,z,.20f,.18f,.20f);if(j%3==0){D(Paint(colors[(j+4)%6],.35f),x,.98f,z,.22f,.18f,.22f);Disc(red,x,1.10f,z,.12f,.06f);Oval(red,x,1.16f,z,.10f,.10f,.10f);}}
    D(yellow,0,.97f,-.01f,.78f,.13f,.22f);D(blue,-.17f,1.15f,0,.16f,.22f,.16f);D(lime,.17f,1.15f,0,.16f,.22f,.16f);D(red,0,1.32f,0,.56f,.11f,.20f);Disc(yellow,0,1.44f,0,.10f,.14f);Oval(blue,0,1.55f,0,.10f,.10f,.10f);for(int j=0;j<5;j++)D(Paint(colors[(j*2+1)%6],.35f),-.58f+.29f*j,.48f,-.36f+.03f*(j%2),.13f,.13f,.10f,j*17);
    Board("つ み き",1.93f,1.2f,yellow);break;
   case 14: // the televisions everybody stopped at
    for(int t=0;t<3;t++)for(int j=0;j<(t==2?1:2);j++){float x=t==2?0:(j-.5f)*.72f,y=.36f+.60f*t,w=t==2?.78f:.68f;D(timber,x,y,.06f,w,.56f,.62f);D(gold,x,y,-.252f,w-.03f,.53f,.012f);D(timber,x,y,-.258f,w-.06f,.50f,.012f);D(jet,x-.08f,y+.01f,-.266f,w*.66f,.42f,.012f);D(sky,x-.08f,y+.01f,-.272f,w*.60f,.36f,.010f);D(glow,x-.08f,y-.08f,-.276f,w*.60f,.15f,.008f);Oval(j+t==1?red:yellow,x-.08f+.05f*(j-t),y+.03f,-.280f,.07f,.07f,.006f);Oval(white,x-.20f,y+.10f,-.280f,.06f,.025f,.006f);
     for(int q=0;q<2;q++)Disc(gold,x+w*.38f,y+.12f-.15f*q,-.275f,.036f,.03f,true);for(int q=0;q<4;q++)D(jet,x+w*.38f,y-.13f-.028f*q,-.268f,.09f,.010f,.006f);}
    for(int s=-1;s<=1;s+=2)D(chrome,.10f*s,2.02f,.05f,.012f,.36f,.012f,-24*s);Board("カ ラ ー テ レ ビ",2.22f,1.5f,red,.135f);break;
   case 15: // the big stereo
    D(timber,0,.42f,.06f,1.46f,.56f,.60f);for(int s=-1;s<=1;s+=2){for(int q=-1;q<=1;q+=2)Disc(timber,.62f*s,.07f,.06f+.22f*q,.028f,.14f);D(Paint("C9B089",.05f,24),.50f*s,.42f,-.245f,.40f,.48f,.012f);D(gold,.50f*s,.42f,-.241f,.42f,.50f,.010f);}
    D(jet,0,.50f,-.245f,.50f,.20f,.012f);D(glow,0,.55f,-.254f,.44f,.055f,.008f);for(int j=0;j<4;j++)Disc(chrome,-.165f+.11f*j,.44f,-.262f,.026f,.03f,true);D(timber,0,.72f,.06f,1.50f,.04f,.64f);D(timber,0,1.00f,.36f,1.46f,.54f,.03f);
    Disc(steel,-.25f,.755f,.04f,.235f,.03f);Disc(jet,-.25f,.778f,.04f,.215f,.016f);Disc(red,-.25f,.788f,.04f,.075f,.008f);D(chrome,.02f,.80f,.06f,.018f,.018f,.30f,0);for(int j=0;j<4;j++)D(Paint(colors[j],.3f),.32f+.085f*j,.90f,.10f,.012f+.05f,.31f,.31f,6);Board("ス テ レ オ",1.93f,1.36f,blue);break;
   case 16: // fans with ribbons
    D(white,0,.22f,.08f,1.40f,.44f,.80f);D(sky,0,.45f,.08f,1.44f,.03f,.84f);for(int j=0;j<3;j++){float x=(j-1)*.44f,z=j==1?.18f:-.06f,y=j==1?1.40f:1.10f;var m=j==0?sky:j==1?blue:Paint("8FD0B0",.5f);Disc(m,x,.50f,z,.16f,.07f);Disc(chrome,x,(.5f+y)/2,z,.020f,y-.5f);Oval(m,x,y,z+.06f,.075f,.075f,.13f);Disc(chrome,x,y,z-.10f,.205f,.012f,true);Disc(white,x,y,z-.092f,.195f,.020f,true);for(int b=0;b<4;b++)Oval(m,x+.085f*Cos(b*PI/2+j),y+.085f*Sin(b*PI/2+j),z-.112f,.080f,.042f,.008f,b*90+j*57+20);for(int b=0;b<12;b++)D(chrome,x+.10f*Cos(b*PI/6),y+.10f*Sin(b*PI/6),z-.126f,.19f,.004f,.004f,b*30);Disc(gold,x,y,z-.128f,.028f,.014f,true);
     for(int s=-1;s<=1;s+=2)D(s<0?red:yellow,x+.035f*s,y-.12f,z-.20f,.018f,.012f,.16f);}
    Board("す ず し い 風",1.96f,1.36f,blue,.15f);break;
   case 17: // refrigerators
    for(int j=0;j<3;j++){float x=(j-1)*.50f,h=j==1?1.62f:1.36f;var m=j==0?Paint("BFE3DA",.75f):j==1?Paint("FFF8EA",.75f):Paint("F6C6C0",.75f);D(m,x,.06f+h/2,.10f,.45f,h,.56f);D(chrome,x,.06f+h*.70f,-.184f,.44f,.014f,.008f);D(chrome,x-.17f,.06f+h*.82f,-.205f,.022f,.16f,.03f);D(chrome,x-.17f,.06f+h*.52f,-.205f,.022f,.24f,.03f);D(gold,x+.08f,.06f+h*.88f,-.186f,.13f,.026f,.008f);D(jet,x,.03f,.10f,.40f,.06f,.50f);Oval(red,x+.12f,.06f+h*.56f,-.188f,.035f,.035f,.008f);}
    Word67(1,"新 発 売",P(0,.88f,-.20f),.12f,"C4281C");Board("れ い ぞ う こ",1.98f,1.4f,blue);break;
  }
 }
 // ---- the rest of a closed floor: litter, a gap or two in the ceiling, cartons, notices
 void Closed67(Transform p,int f){
  BaseAt(p,0,0,0);float top=f==7?5.43f:3.728f;var card=Paint("9A744A",.08f,24);var grime=Paint("1A1512",.05f);
  age67=2;
  for(int i=0;i<34;i++){
   float x=16*Sin(i*54.19f+f*2.1f),z=i<22?-2.9f+3.0f*Sin(i*23.7f+f):23+3.2f*Sin(i*13.37f),y=.026f+i*.0004f,turn=i*47;
   if(i%3==0)Detail(quad,shopPrints[(i*5+f)%12],P(x,y,z),P(.30f,.40f,1),90,turn);else Detail(cube,Paint(i%3==1?"BFB295":"A79A7E",.05f),P(x,y,z),P(.24f+.1f*(i%2),.004f,.33f),0,turn);
  }
  for(int i=0;i<5;i++){float x=new[]{-3.4f,4.6f,9.6f,-13.2f,-1.2f}[i],z=new[]{-3.4f,-4.4f,-1.6f,-2.2f,24.4f}[i];D(grime,x,top,z,1.16f,.012f,1.03f);D(Paint("C9C1AE",.05f,22),x+.52f,top-.17f,z,.05f,.36f,1.0f,14);Disc(jet,x-.25f,top-.32f,z+.2f,.010f,.62f);
   Detail(cube,Paint("C9C1AE",.05f,22),P(x+.7f,.035f,z+.5f),P(1.05f,.03f,.72f),0,24+i*50);}
  for(int s=-1;s<=1;s+=2)for(int j=-1;j<=1;j++){float x=12*s,z=11+10*j;
   for(int k=0;k<3;k++){float h=.30f+.05f*k;Detail(cube,card,P(x-s*.66f,.155f+.31f*k,z+.10f*k),P(.42f-.05f*k,h-.01f,.44f-.06f*k),0,k*9-6);Detail(cube,Paint("C9B27A",.3f),P(x-s*.66f,.155f+.31f*k+h*.5f,z+.10f*k),P(.07f,.006f,.45f-.06f*k),0,k*9-6);}}
  age67=0;
  for(int s=-1;s<=1;s+=2)for(int j=-1;j<=1;j++){
   BaseAt(p,12*s,0,11+10*j);Paper67(0,1.72f,-.44f,.56f,.42f,"閉店のお知らせ",.066f,-2);
   for(int side=-1;side<=1;side+=2){BaseAt(p,12*s,0,11+10*j,90*side);age67=1;D(gold,0,1.62f,-.440f,.70f,.90f,.02f);age67=0;Print67(shopPrints[(j+s+f+8)%3==0?10:8+(j+2+(side+1)/2)%4],P(0,1.62f,-.456f),P(.64f,.84f,1));}
  }
  BaseAt(p,0,0,0);
 }
 // ---- what stands beside the player on every floor: the opening counter and the television
 void Service67(){
  built67=8;Ages67Set(world,8);
  Material red=Paint("D63B2A",.5f),white=Paint("FFF6E4",.4f),pink=Paint("FF9DB8",.3f),tape=Paint("B59A62",.25f),card=Paint("9A744A",.08f,24);
  BaseAt(world,0,0,0);age67=1;
  for(int k=0;k<17;k++){float x=.68f+(k-8)*.196f;D(k%2==0?red:white,x,2.90f,1.08f,.196f,.20f,.03f);Oval(k%2==0?red:white,x,2.80f,1.08f,.098f,.075f,.016f);}
  for(int s=-1;s<=1;s+=2)for(int k=0;k<9;k++)Oval(lightBox,.68f+s*1.49f,1.62f+k*.15f,1.155f,.030f,.030f,.030f);
  D(gold,.67f,.72f,-.075f,3.0f,.035f,.02f);D(gold,.67f,.17f,-.03f,3.0f,.035f,.02f);D(white,1.62f,.44f,-.03f,.92f,.32f,.02f);Word67(1,"ようこそ",P(1.62f,.44f,-.05f),.16f,"C4281C");
  Disc(Paint("3E8FC4",.8f),-.66f,.96f,.86f,.075f,.20f);for(int k=0;k<9;k++){float a=k*2.4f;Oval(k%3==0?white:k%3==1?red:pink,-.66f+.12f*Cos(a),1.16f+.035f*(k%4),.86f+.10f*Sin(a),.055f,.05f,.055f);Oval(leaf,-.66f+.14f*Cos(a+1),1.09f,.86f+.11f*Sin(a+1),.05f,.03f,.05f);}
  age67=2;
  for(int s=-1;s<=1;s+=2)D(tape,1.62f,.44f,-.028f,.62f,.055f,.008f,s*38);
  for(int k=0;k<3;k++)Detail(cube,card,P(-1.22f+.05f*k,.17f+.33f*k,.72f),P(.46f-.05f*k,.32f,.46f-.05f*k),0,k*11-8);
  D(tape,-.2f,3.34f,1.105f,.60f,.06f,.008f,-64);age67=0;Paper67(1.62f,3.02f,1.09f,.62f,.30f,"休 業 中",.105f,4);
  BaseAt(world,HutAt.x,0,HutAt.z);const float y=1.92f;age67=1;
  for(int s=-1;s<=1;s+=2){Detail(drum,chrome,P(s*.27f,y+1.56f,.06f),P(.018f,.17f,.018f),0,0,-s*38);Oval(red,s*.375f,y+1.695f,.06f,.03f,.03f,.03f);D(gold,-.20f+s*.985f,y,-.437f,.035f,1.46f,.02f);D(gold,-.20f,y+s*.735f,-.437f,2.0f,.035f,.02f);
   Disc(white,s*1.42f,.16f,-.30f,.16f,.32f);D(red,s*1.42f,.20f,-.30f,.33f,.05f,.33f);for(int k=0;k<11;k++){float a=k*2.4f;Oval(k%3==0?white:k%3==1?red:pink,s*1.42f+.14f*Cos(a),.44f+.055f*(k%4),-.30f+.14f*Sin(a),.07f,.065f,.07f);Oval(leaf,s*1.42f+.17f*Cos(a+1),.37f,-.30f+.17f*Sin(a+1),.07f,.045f,.07f);}}
  for(int k=0;k<13;k++)Oval(k%2==0?red:white,(k-6)*.19f,y+.885f-.05f*Cos((k%4-1.5f)),-.30f,.10f,.075f,.02f);
  age67=2;for(int s=-1;s<=1;s+=2)D(tape,.86f,.55f,-.588f,.40f,.05f,.006f,s*40);
  Detail(sheetMesh67,sheet67,P(-.62f,y+.62f,.05f),P(1.42f,.78f,1.12f));age67=0;
  FlushAges67();
 }
 // which age is to be seen where
 void Show67(){
  if(!Ages67||!ages67[1,0])return;
  float r=healR67;
  for(int f=0;f<9;f++){
   int g=f==8?d.floor:f;bool near=!d.rooftop&&Abs(g-d.floor)<=1,turning=HealsHere68(g),lit=g>d.bottom&&!turning||d.finish,isle=!lit&&!turning&&Isles70(g);
   for(int a=1;a<3;a++){var t=ages67[a,f];if(!t)continue;bool on=near&&(turning||isle||lit==(a==1));if(t.gameObject.activeSelf!=on)t.gameObject.SetActive(on);}
  }
  foreach(var w in words67){int g=w.f==8?d.floor:w.f;bool on=true;if(HealsHere68(g)){V at=w.t.position;bool passed=new Vector2(at.x-healAt63.x,at.z-healAt63.z).magnitude+.35f*at.y<r;on=passed==(w.age==1);}else if(g<=d.bottom&&!d.finish&&Isles70(g))on=Inside70(g,w.t.position)==(w.age==1);if(w.t.gameObject.activeSelf!=on)w.t.gameObject.SetActive(on);}
 }
}
