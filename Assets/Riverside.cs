using UnityEngine;
using System.Collections.Generic;
using System.IO;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 Transform railSpan,localExpress,viaduct,burstRoot;
 Transform[] autos=new Transform[10];
 Material cityParts;
 
 // Bake many small components into one vertex-coloured mesh per moving object.
 class StreetMesh {
  List<CombineInstance> pieces=new List<CombineInstance>();
  List<Color32> colors=new List<Color32>();
  PeelStudio game;
  public StreetMesh(PeelStudio owner){game=owner;}
  public void Part(string hex,float x,float y,float z,float w,float h,float d,float tilt=0,int code=0,Mesh shape=null){
   var mesh=shape?shape:game.cube;
   pieces.Add(new CombineInstance{mesh=mesh,transform=Matrix4x4.TRS(P(x,y,z),Q.Euler(0,0,tilt),P(w,h,d))});
   Color32 col=C(hex);col.a=(byte)code;
   for(int i=0;i<mesh.vertexCount;i++)colors.Add(col);
  }
  public Transform Build(Transform parent,string label){
   var m=new Mesh{name=label,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
   m.CombineMeshes(pieces.ToArray(),true,true,false);m.SetColors(colors);
   return game.Form(parent,m,game.cityParts,V.zero,V.one,label);
  }
 }
 void MakeRiver(){
  cityParts=Paint("FFFFFF",0,90);
  var b=new StreetMesh(this);
  b.Part("473E3B",0,-.5f,0,192,.74f,4);
  for(int s=-1;s<=1;s+=2){
   b.Part("6E312B",0,-.42f,s*2,192,.91f,.24f);
   b.Part("A6A7A2",0,.04f,s*.63f,192,.16f,.13f);
   for(int i=-6;i<=6;i++){
    float x=i*4,h=Abs(i)==6?0:5.8f;
    if(h>0)b.Part("98332A",x,h*.5f,s*1.97f,.18f,h,.23f);
    if(i==6)break;
    float tilt=i==-6?55.4f:i==5?-55.4f:i%2==0?55.4f:-55.4f;
    b.Part("AE3E30",x+2,2.9f,s*1.97f,.26f,7.06f,.23f,tilt-90);
    b.Part("762A24",x,.01f,s*1.97f,.62f,.56f,.31f);
    if(i>=-5&&i<5)b.Part("BE4937",x+2,5.8f,s*1.97f,4.1f,.32f,.34f);
   }
  }
  for(int i=-5;i<=5;i++)b.Part("903428",i*4,5.67f,0,.15f,.18f,4);
  for(int i=-5;i<=5;i++){
   float x=i*14;
   b.Part("8A8780",x,-2.95f,0,1.84f,4.2f,3.4f);
   b.Part("655F57",x,-1.24f,0,2.4f,.52f,4.4f);
   b.Part("56575A",x,-4.83f,0,2.32f,.78f,4.1f);
   if(Abs(i)>1){
    b.Part("484A4E",x,2.8f,-1.89f,.115f,5.6f,.115f);
    b.Part("555A61",x,5.3f,-.6f,.12f,.1f,2.8f);
   }
  }
  railSpan=b.Build(tower,"Hachihana | riveted railway");railSpan.localRotation=Q.Euler(0,-90,0);
  b=new StreetMesh(this);
  for(int car=-1;car<=1;car++){
   float x=car*12.65f;
   b.Part("30343A",x,.54f,0,11.6f,.48f,2.31f);
   b.Part("FFE8BB",x,1.92f,0,12.34f,2.49f,2.58f,0,2);
   b.Part("A4A5A3",x,3.23f,0,12.19f,.21f,2.51f);
   for(int j=-1;j<=1;j++)b.Part("7B8384",x+j*3,3.46f,0,1.95f,.26f,1.6f);
   for(int s=-1;s<=1;s+=2){
    b.Part("B74226",x,1.07f,s*1.296f,12.34f,.78f,.055f,0,3);
    b.Part("BE3926",x,2.98f,s*1.30f,12.34f,.13f,.06f,0,3);
    b.Part("344654",x+s*6.18f,2.28f,0,.05f,1.25f,2.31f);
    b.Part("232529",x+s*4,.35f,0,2.5f,.56f,2.46f);
    for(int j=-5;j<=5;j++){
     bool door=Abs(j)==3;
     if(door)b.Part("8E8C83",x+j*1.08f,1.86f,s*1.34f,1,2.22f,.06f);
     b.Part("334453",x+j*1.08f,2.22f,s*1.38f,door?.69f:.87f,1.01f,.03f,0,4);
     b.Part("B6C3C8",x+j*1.08f,2.43f,s*1.401f,.81f,.055f,.02f);
    }
    b.Part("FFE8AE",x+6.22f,1.37f,s*.82f,.08f,.25f,.32f,0,1);
   }
  }
  localExpress=b.Build(railSpan,"Three-car local");
  b=new StreetMesh(this);
  b.Part("575C61",0,-.57f,0,180,1.08f,8);
  for(int i=-10;i<=10;i++){
   if(i%2==0)b.Part("949496",i*8,-7,0,2,12,5);
   b.Part("EAE7DD",i*8,.01f,0,3,.035f,.14f);
   for(int s=-1;s<=1;s+=2){
    b.Part("B4B4B2",i*8,.38f,s*3.9f,8,.74f,.2f);
    b.Part("B6B6B6",i*8,.03f,s*3.32f,8,.035f,.113f);
   }
  }
  viaduct=b.Build(tower,"Rain | expressway");viaduct.localPosition=P(-52,15.6f,26);viaduct.localRotation=Q.Euler(0,-81,0);
  string[] paints={"EAE5DC","8C3131","354B65","A2ACAD","292F35"};
  for(int i=0;i<autos.Length;i++){
   b=new StreetMesh(this);string c=paints[i%5];
   b.Part(c,0,.56f,0,4.24f,.69f,1.71f);
   b.Part("263C49",-.17f,1.16f,0,2.59f,.59f,1.58f);
   b.Part("354554",1.23f,1.16f,0,.12f,.84f,1.56f,42);
   b.Part("354554",-1.52f,1.16f,0,.12f,.81f,1.56f,-40);
   b.Part("2F3031",0,.07f,0,4.35f,.014f,1.85f);
   b.Part(c,-.19f,1.49f,0,2.34f,.09f,1.56f);
   for(int s=-1;s<=1;s+=2){
    b.Part(c,-.36f,1.15f,s*.8f,.095f,.68f,.045f);
    for(int side=-1;side<=1;side+=2){
     b.Part("191A20",s*1.34f,.33f,side*.8f,.34f,.34f,.13f,0,0,bead);
     b.Part("949895",s*1.34f,.33f,side*.921f,.18f,.18f,.02f,0,0,bead);
    }
    b.Part("FFEDD3",2.13f,.65f,s*.57f,.09f,.25f,.34f,0,1);
    b.Part("F12D1A",-2.13f,.66f,s*.57f,.08f,.27f,.34f,0,1);
   }
   autos[i]=b.Build(i<6?viaduct:tower,"Passing car");
   autos[i].localRotation=Q.Euler(0,(i<6?0:-90)+(i%2)*180,0);
  }
  BuildStars();
 }
 void RiverFrame(float t){
  if(!railSpan)return;
  Shader.SetGlobalFloat("_RiverTime",t);
  int f=weather62;
  bool night=f==4;if(night)Dance59(t);
  float h=d.rooftop?34:deckY;
  float elevation=night?11.4f:f==5?-6:f==6?-1:f==1?3:-2.6f;
  railSpan.localPosition=P(-80,h+elevation,night?28:d.rooftop?32:f==5?61:46);
  railSpan.localScale=V.one*(night?.56f:f==6?1.05f:.81f);
  localExpress.localPosition=P(Repeat(t*12+115,236)-118,0,0);
  if(viaduct.gameObject.activeSelf!=(f==6))viaduct.gameObject.SetActive(f==6);
  for(int i=0;i<autos.Length;i++){
   float dir=i%2==0?1:-1;
   if(i<6)autos[i].localPosition=P(dir*(Repeat(t*(i%2==0?11:13)+i*26+75,156)-78),0,dir*1.84f);
   else autos[i].localPosition=P(-27+dir*2,-.28f,11+dir*(Repeat(t*6+i*32+14,128)-64));
  }
  if(burstRoot.gameObject.activeSelf!=night)burstRoot.gameObject.SetActive(night);
 }
 void BuildStars(){
  var vert=new List<V>();var uv=new List<Vector2>();var dirs=new List<V>();var tri=new List<int>();
  for(int i=0;i<145;i++){
   float z=i/72f-1,r=Sqrt(Max(0,1-z*z)),a=i*2.399963f;
   V dir=P(r*Cos(a),z,r*Sin(a))*(.82f+.18f*Sin(i*61));
   for(int j=0;j<12;j++){
    int k=vert.Count;
    for(int n=0;n<4;n++){
     vert.Add(P(n%2-.5f,n/2-.5f));dirs.Add(dir);uv.Add(new Vector2(j/12f,i));
    }
    tri.AddRange(new[]{k,k+1,k+2,k+1,k+3,k+2});
   }
  }
  var mesh=new Mesh{name="Chrysanthemum trails"};mesh.SetVertices(vert);mesh.SetNormals(dirs);mesh.SetUVs(0,uv);mesh.SetTriangles(tri,0);
  mesh.bounds=new Bounds(V.zero,V.one*55);
  burstRoot=Form(tower,mesh,new Material(Resources.Load<Shader>("SummerStars")),P(-89,42,54),V.one,"River fireworks");
 }
 void RiverProof(int f){
  TownAudioProof(f);
  RiverFrame(0);var before=localExpress.position;var road=autos[0].position;
  RiverFrame(1);Check((localExpress.position-before).magnitude>5&&viaduct.gameObject.activeSelf==(f==6)&&burstRoot.gameObject.activeSelf==(f==4)&& (f!=6||(road-autos[0].position).magnitude>8),"moving street "+f);
  RiverFrame(f==4?.12f:.65f);
  if(f<4||f>6||!System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-riverFilm"))return;
  var path=Path.Combine(Folder,"RiverFrames43");Directory.CreateDirectory(path);
  var start=eye;
  for(int i=0;i<120;i++){
   float t=i/24f;
   RiverFrame(t-1.7f);eye=start+V.forward*(.78f*Sin(t*1.256637f));WalkCamera();Capture();
   File.WriteAllBytes(Path.Combine(path,((6-f)*120+i).ToString("D4")+".jpg"),capture.EncodeToJPG(91));
  }
  eye=start;WalkCamera();RiverFrame(f==4?.12f:.65f);
 }
}
