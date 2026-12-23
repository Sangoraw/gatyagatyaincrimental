using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class PeelStudio : MonoBehaviour {
 const string Red="F12C3D",Teal="16C6C2",Gold="FFB82B",Cream="FFF5DE",Ink="302036",Rose="FF5087";
 static V P(float x,float y,float z=0)=>new V(x,y,z);
 static Color C(string hex){ ColorUtility.TryParseHtmlString("#"+hex,out Color c);return c; }
 Transform Group(Transform p,string name,V pos=default){
  Transform t=new GameObject(name).transform;t.SetParent(p,false);t.localPosition=pos;
  if(p)t.gameObject.layer=p.gameObject.layer;
  return t;
 }
 Dictionary<string,Material> cache=new Dictionary<string,Material>();
 Material Paint(string color,float gloss=.35f,int kind=0,float alpha=1){
  string key=color+"-"+gloss+"-"+kind+"-"+alpha;
  if(cache.TryGetValue(key,out Material m))return m;
  m=new Material(Resources.Load<Shader>("Glaze")); Color c=C(color);c.a=alpha;m.SetColor("_Tint",c);
  m.SetFloat("_Gloss",gloss);m.SetFloat("_Kind",kind);
  if(alpha<1){m.SetFloat("_Depth",0);m.renderQueue=kind==2?3030:kind==1?3010:3000;}
  if(kind==2||kind==4)m.SetFloat("_Sides",0);
  cache.Add(key,m);return m;
 }
 Mesh sphere,cube,drum,quad;
 Mesh GetShape(PrimitiveType type){GameObject obj=GameObject.CreatePrimitive(type);Mesh result=obj.GetComponent<MeshFilter>().sharedMesh;obj.SetActive(false);Destroy(obj);return result;}
 Transform Form(Transform p,Mesh mesh,Material m,V pos,V scale,string title="Part"){
  Transform t=Group(p,title,pos);t.localScale=scale;
  t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=m;return t;
 }
 Transform Ball(Transform p,Material m,float x,float y,float z,float rx,float ry=0,float rz=0){
  return Form(p,sphere,m,P(x,y,z),P(rx,ry>0?ry:rx,rz>0?rz:rx)*2);
 }
 Transform Box(Transform p,Material m,float x,float y,float z,float w,float h,float d){
  return Form(p,cube,m,P(x,y,z),P(w,h,d));
 }
 Transform Cyl(Transform p,Material m,float x,float y,float z,float r,float h,bool front=false){
  Transform t=Form(p,drum,m,P(x,y,z),P(2*r,h/2,2*r));if(front)t.localEulerAngles=P(90,0);return t;
 }
 Mesh Grid(int columns,int rows,Func<float,float,V> fn,bool flip=false){
  List<V> v=new List<V>();List<Vector2> uv=new List<Vector2>();List<int> idx=new List<int>();
  for(int y=0;y<=rows;y++)for(int x=0;x<=columns;x++){
   float u=(float)x/columns,b=(float)y/rows;v.Add(fn(u,b));uv.Add(new Vector2(u,b));
   if(x==columns||y==rows)continue;
   int i=y*(columns+1)+x,j=i+columns+1;
   if(flip)idx.AddRange(new int[]{i,j,i+1,i+1,j,j+1});else idx.AddRange(new int[]{i,i+1,j,i+1,j+1,j});
  }
  Mesh m=new Mesh();m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(idx,0);m.RecalculateNormals();m.RecalculateBounds();return m;
 }
 Mesh Dome(int side,int n=96){
  return Grid(n,n/3,(u,t)=>{float a=2*PI*u,b=t*PI/2;return P(Sin(a)*Cos(b),side*Sin(b),-Cos(a)*Cos(b));},side>0);
 }

 Transform Rim(Transform p,Material m,float radius,float y,float width){
  Mesh ring=Grid(96,10,(u,v)=>{float a=u*PI*2,b=v*PI*2,r=radius+width*Cos(b);return P(r*Sin(a),width*Sin(b),-r*Cos(a));},true);
  return Form(p,ring,m,P(0,y),V.one);
 }
 void Line(Transform p,Material m,float radius,params V[] points){
  var t=Group(p,"Contour");var l=t.gameObject.AddComponent<LineRenderer>();l.useWorldSpace=false;l.sharedMaterial=m;l.startWidth=l.endWidth=radius*2;l.numCapVertices=5;l.numCornerVertices=4;l.positionCount=points.Length;l.SetPositions(points);
 }
 Transform Kitty(Transform parent,float scale,V pos,string fur="FF9525"){
  var p=Group(parent,"Mikan",pos);p.localScale=V.one*scale;
  var coat=Paint(fur,.32f);var stripe=Paint("E96923",.15f);var dark=Paint("341B25",.8f);var white=Paint("FFFFFF",0,3);
  Ball(p,coat,0,-.18f,0,.31f,.33f,.25f);
  Ball(p,Paint("FFE0AE"),0,-.21f,-.14f,.2f,.23f,.14f);
  Ball(p,coat,0,.105f,0,.435f,.353f,.324f);
  for(int j=-1;j<=1;j+=2){
   var ear=Group(p,"Ear",P(.264f*j,.36f,.016f));ear.localEulerAngles=P(0,0,-j*21);
   Ball(ear,coat,0,0,0,.127f,.218f,.113f);
   Ball(ear,Paint("FF8C7F"),0,.025f,-.054f,.083f,.135f,.074f);
   Ball(p,dark,j*.156f,.104f,-.299f,.045f,.053f,.031f);Ball(p,white,j*.156f-.012f,.122f,-.33f,.012f);
   Ball(p,Paint("FF8570"),j*.24f,.033f,-.259f,.055f,.025f,.012f).localEulerAngles=P(0,-j*26);
   for(int k=0;k<3;k++)Line(p,dark,.004f,P(.255f*j,.04f-k*.032f,-.258f),P(.36f*j,.054f-k*.044f,-.19f));
   Ball(p,coat,j*.215f,-.157f,-.243f,.101f,.103f,.113f);
   Ball(p,coat,j*.185f,-.423f,-.085f,.13f,.091f,.166f);
   for(int i=0;i<2;i++)Line(p,stripe,.004f,P(j*.215f-.024f+i*.046f,-.218f,-.335f),P(j*.215f-.024f+i*.046f,-.177f,-.354f));
   Line(p,dark,.009f,P(0,.038f,-.331f),P(.024f*j,.011f,-.326f),P(.045f*j,.01f,-.323f),P(.067f*j,.031f,-.32f));
  }
  Ball(p,dark,0,.053f,-.332f,.03f,.02f,.018f);
  for(int j=-1;j<=1;j++){
   var mark=Ball(p,stripe,j*.093f,.387f-Abs(j)*.008f,-.156f,.024f,.083f,.018f);
   mark.localEulerAngles=P(51,0,j*7);
  }
  return p;
 }


 Camera cam,roomCam;RenderTexture backdrop;Material blur; Transform screen;
 int sw,sh;
 Transform catRoll,cardRoll,stage,baseShell,lid,cat,body,tab,loose,flash,band,glitter;
 Mesh freeMesh,wrapMesh;
 Material selectedPlastic,selectedInside;
 void MakeCapsule(){
  stage=Group(transform,"Desk",P(-.32f,.011f,0));
  body=Group(stage,"Capsule");
  baseShell=Group(body,"Red shell");lid=Group(body,"Mystery lid");
  var plastic=selectedPlastic=new Material(Paint(Red,1));var clear=Paint("F0EBDC",.8f);var rim=Paint("FFF3EC",.95f,1,.22f);
  Form(baseShell,Dome(-1),plastic,V.zero,V.one);
  var inner=selectedInside=new Material(Paint("932334",.51f));
  Form(baseShell,Grid(96,1,(u,v)=>P(.963f*Sin(2*PI*u),-.02f+.13f*v,-.963f*Cos(2*PI*u)),true),inner,V.zero,V.one);
  Form(baseShell,Grid(96,28,(u,v)=>{
   float r=.94f*Cos(v*PI*.5f);
   return P(r*Sin(2*PI*u),.11f-.99f*Sin(v*PI*.5f),-r*Cos(2*PI*u));
  },true),inner,V.zero,V.one);
  Rim(baseShell,plastic,.953f,.104f,.014f);
  Rim(baseShell,plastic,.981f,-.006f,.027f);
  
  Rim(baseShell,plastic,1,-.033f,.034f);Rim(baseShell,plastic,1,-.095f,.009f);
  Form(lid,Dome(1),clear,V.zero,V.one);Stamp();
  var liner=Paint("AB9D83",.37f);
  Form(lid,Grid(96,32,(u,t)=>{
   float a=2*PI*u,b=t*PI/2;return P(.968f*Sin(a)*Cos(b),.012f+.955f*Sin(b),-.968f*Cos(a)*Cos(b));
  }),liner,V.zero,V.one);
  Rim(lid,Paint("D3C6AE",.54f),.982f,.012f,.017f);
  Rim(lid,liner,.821f,.50f,.01f);
  Rim(lid,liner,.276f,.919f,.012f);
  for(int j=0;j<12;j++){
   var rib=Group(lid,"Moulding rib");rib.localRotation=Q.Euler(0,30*j,0);
   Box(rib,liner,0,.19f,-.924f,.012f,.29f,.02f).localRotation=Q.Euler(12,0,0);
  }
  Rim(lid,rim,1,.022f,.021f);Rim(lid,rim,.982f,.048f,.009f);
  for(int i=0;i<6;i++){
   float a=i*PI/3+.48f;
   // Recess the catches above the underside of the lid, inside the red collar.
   var latch=Group(lid,"Inner latch",P(Sin(a)*.905f,.066f,-Cos(a)*.905f));latch.localEulerAngles=P(0,-a*Rad2Deg);
   Box(latch,clear,0,0,0,.111f,.1f,.034f);
   Box(latch,clear,0,-.038f,-.015f,.104f,.019f,.033f);
   var vent=Group(lid,"Vent",P(.302f*Sin(a),.955f,-.302f*Cos(a)));
   vent.up=vent.localPosition.normalized;
   Rim(vent,rim,.053f,0,.009f);Cyl(vent,Paint("743533",.32f,0,.5f),0,.001f,0,.045f,.004f);
  }
  catRoll=Group(body,"Cat holder");cat=Kitty(catRoll,.862f,P(-.088f,.238f,-.095f));
  cardRoll=Group(baseShell,"Insert");Transform card=Group(cardRoll,"Paper insert",P(.495f,.097f,.101f));card.localEulerAngles=P(0,-13,-12);
  Cyl(card,Paint("FFE8AD"),0,0,0,.182f,.537f);
  Cyl(card,Paint("BE814A"),0,.27f,0,.166f,.007f);
  var apricot=Paint("FF7F19");Ball(card,apricot,0,.11f,-.18f,.052f,.039f,.009f);
  for(int i=0;i<3;i++)Ball(card,apricot,(i-1)*.045f,.173f-.014f*Abs(i-1),-.18f,.018f,.026f,.009f);
  for(int i=0;i<3;i++)Box(card,Paint(Teal),0,.009f-i*.039f,-.183f,.173f-i*.018f,.019f,.008f);
  var tape=Paint("FFFAEE",.5f,2,.36f);
  tab=Group(stage,"Fold"); Box(tab,Paint("FFC32C",.9f),0,0,0,.182f,.124f,.02f);
  Box(tab,Paint("FFF6BF",0,3),-.044f,0,-.012f,.027f,.1f,.003f);
  wrapMesh=Grid(128,1,(u,v)=>P(u,v));
  band=Form(stage,wrapMesh,tape,V.zero,V.one,"Seal");
  freeMesh=Grid(68,1,(u,v)=>P(u,v));loose=Form(stage,freeMesh,tape,V.zero,V.one,"Tape");
  MakePrizes();MakeOpeningBeat();
  flash=Group(stage,"Snap lines");
  var spark=Paint("FFF9CA",0,3);
  for(int i=0;i<12;i++)Ball(flash,spark,0,0,0,1,1,1);
  glitter=Group(stage,"Sparkles");
  for(int i=0;i<18;i++){
   var t=Group(glitter,"Glint");var m=Paint(i%2==0?"FFCE44":"FFF3B0",0,3);
   Ball(t,m,0,0,0,.021f,.109f,.021f); Ball(t,m,0,0,0,.079f,.021f,.021f);
  }
 }
 V[] sealedStrip=new V[258],free=new V[138];
 void Tape(float angle,float f,V end){
  float radius=1.038f;
  V edge=P(Sin(angle)*radius,-.026f,-Cos(angle)*radius);
  tab.localPosition=edge;tab.localEulerAngles=P(0,-angle*Rad2Deg,-8);
  for(int i=0;i<=128;i++){
   float a=angle-(1-f)*PI*2*i/128;
   V v=P(Sin(a)*radius,-.02f,-Cos(a)*radius);
   sealedStrip[i]=v-V.up*(.062f+.001f*Sin(i*2.7f));sealedStrip[i+129]=v+V.up*(.063f+.001f*Sin(i*1.7f));
  }
  wrapMesh.vertices=sealedStrip;wrapMesh.RecalculateNormals();wrapMesh.RecalculateBounds();
  for(int i=0;i<=68;i++){
   float u=i/68f;
   float wave=Sin(PI*u); V v=V.Lerp(edge,end,u)+P(0,(-.115f+.106f*tension)*wave+(.023f+.044f*kick)*Sin(PI*u*2)+.021f*kick*Sin(PI*7*u),-.128f*wave);if(f>=1){float q=Smooth(age/.23f);v=V.Lerp(v,end+P(-.06f*Cos(u*12),-.08f*Sin(u*12),0),q);}
   V width=P(-.016f*u,.078f,.045f*Sin(PI*u)+.016f*kick*Sin(PI*u*8));
   free[i]=v-width;free[i+69]=v+width;
  }
  freeMesh.vertices=free;freeMesh.RecalculateNormals();freeMesh.RecalculateBounds();
 }


 enum Step { Turn,Peel,Open,Reveal }
 Step state;
 float angle,amount,age,mouseX,clickTime,dragDist,clink,turnTravel;
 bool dragging,muted,hideUI;
 
 AudioSource audioOut;
 AudioClip tap,pop,bell;
 AudioClip MakeSound(string title,float seconds,float freq,float noise,float lift){
  const int sampleRate=44100;
  float[] buffer=new float[(int)(sampleRate*seconds)];var rng=new System.Random(18);
  float prev=0,phi=0;
  for(int i=0;i<buffer.Length;i++){
   float u=(float)i/buffer.Length;
   float random=(float)rng.NextDouble()-.5f;
   float hiss=(random-prev)*(.48f+.36f*Sin(149*u)+.15f*Sin(367*u));prev=random;
   phi+=PI*2*freq*(1+lift*u)/sampleRate;
   buffer[i]=(noise*hiss+(1-noise)*(.5f*Sin(phi)+.23f*Sin(phi*2.003f)))*Exp(-5.5f*u)*Min(1,300*u);
  }
  var clip=AudioClip.Create(title,buffer.Length,1,sampleRate,false);clip.SetData(buffer,0);return clip;
 }
 void Play(AudioClip clip,float volume=1){if(film63){Hear63Note(clip,volume,1);return;}if(movie){Mix(clip,volume,stamp);return;}if(!muted)audioOut.PlayOneShot(clip,volume*Loud63);}
 Font font;
 bool proof;
 void Start(){
  Application.targetFrameRate=60;QualitySettings.vSyncCount=0;
  cam=Group(transform,"Main Lens",P(0,.55f,-5)).gameObject.AddComponent<Camera>();cam.transform.LookAt(V.zero);
  cam.clearFlags=CameraClearFlags.SolidColor;cam.cullingMask=1;cam.allowHDR=false;cam.nearClipPlane=.03f;
  cam.gameObject.AddComponent<AudioListener>();
  audioOut=gameObject.AddComponent<AudioSource>();audioOut.spatialBlend=0;
  tap=MakeSound("Catch",.096f,925,.24f,-.27f);for(int i=0;i<tears.Length;i++)tears[i]=Tear(i);release=Tear(15,true);for(int i=0;i<creaks.Length;i++)creaks[i]=Friction(i);shellSnap=ClickOpen();swiftLatch=FastLatch();
  pop=MakeSound("Snap",.19f,540,.39f,-.77f);bell=MakeSound("Mikan",.58f,987,.012f,.007f);
  LoadLetters();font=bodyFace;
  sphere=GetShape(PrimitiveType.Sphere);cube=GetShape(PrimitiveType.Cube);quad=GetShape(PrimitiveType.Quad);drum=GetShape(PrimitiveType.Cylinder);
  Boot();
 }
 void ResetRound(){stage.localScale=cardRoll.localScale=V.one;secondSlip=recentPull=throwPower=slip=0;foreach(var obj in toys)obj.gameObject.SetActive(false);prize=-1;inputPath=tension=kick=0;part=bursts=0;state=Step.Turn;age=amount=turnTravel=0;angle=.013f;dragging=false;clink=0;}
 const float anchor=.44f;
 void Turn(float d){
  if(state!=Step.Turn)return;
  angle+=d;turnTravel+=Abs(d);
  if((d>0&&angle>=anchor-.17f)||Abs(angle-anchor)<.17f||turnTravel>=3.5f){angle=anchor;state=Step.Peel;age=0;Play(tap,.67f);}
 }
 readonly string[] names={"ミカン猫","ソーダペンギン","いちごウサギ","はちみつクマ","スターコイン","レトロソーダ","朝のトースト","ちび筐体","空飛ぶタコ","宇宙プリン","王冠たまご"};
 Transform[] toys;
 int prize=-1;
 void MakePrizes(){
  toys=new Transform[11];toys[0]=cat;
  for(int i=1;i<4;i++){
   var t=Group(catRoll,names[i]);toys[i]=t;
   var fur=Paint(i==1?"31B8D1":i==2?"FF90AD":"D48136",.29f);
   var white=Paint("FFF4CF",.19f);var dark=Paint("351C31",.62f);var beak=Paint("FF9919",.49f);
   Ball(t,fur,0,-.164f,0,.316f,.339f,.264f);
   Ball(t,white,0,-.206f,-.086f,.235f,.255f,.2f);
   Ball(t,fur,0,.12f,0,.409f,.355f,.32f);
   if(i==1)Ball(t,white,0,.063f,-.106f,.351f,.275f,.25f);
   if(i==3)Ball(t,white,0,.032f,-.265f,.17f,.104f,.078f);
   for(int j=-1;j<=1;j+=2){
    if(i==2){
     var e=Group(t,"Ear",P(.166f*j,.46f,.028f));e.localEulerAngles=P(0,0,-j*12);
     Ball(e,fur,0,0,0,.108f,.247f,.094f);Ball(e,Paint("FFE6DE"),0,.041f,-.057f,.065f,.158f,.044f);
    }
    if(i==3){Ball(t,fur,.292f*j,.374f,0,.151f);Ball(t,white,.292f*j,.374f,-.076f,.099f,.095f,.073f);}
    float z=i==1?-.337f:-.294f;
    Ball(t,dark,j*.148f,.125f,z,.044f,.05f,.034f);
    Ball(t,Paint("FFFDFB",0,3),j*.148f-.01f,.144f,z-.03f,.011f);
    Ball(t,Paint("FF778F"),j*.228f,.065f,z+.036f,.05f,.025f,.018f);
    Ball(t,fur,j*.291f,-.188f,-.112f,.095f,.17f,.109f).localEulerAngles=P(0,0,j*28);
    Ball(t,i==1?beak:fur,j*.155f,-.444f,-.081f,.132f,.084f,.173f);
   }
   if(i==1){Ball(t,beak,0,.044f,-.361f,.117f,.046f,.089f);
    Ball(t,beak,0,.006f,-.36f,.075f,.021f,.06f);}
   else{
    Ball(t,dark,0,.064f,-.345f,.043f,.028f,.023f);
    Line(t,dark,.009f,P(-.057f,.025f,-.34f),P(-.028f,.001f,-.342f),P(0,.031f,-.35f),P(.028f,.001f,-.342f),P(.057f,.025f,-.34f));
   }
   var collar=Group(t,"Bow",P(0,-.152f,-.298f));var satin=Paint(i==1?Rose:i==2?"A74EDF":Teal,.61f);
   for(int j=-1;j<=1;j+=2)Ball(collar,satin,j*.072f,0,0,.064f,.047f,.025f).localEulerAngles=P(0,0,j*23);
   Ball(collar,satin,0,0,-.025f,.033f);
  }
  MoreToys();foreach(var item in toys)item.gameObject.SetActive(false);
 }
 void Stamp(){
  var lip=Paint("C9BFA5",.61f);
  Rim(lid,lip,.998f,.073f,.006f);
  Rim(lid,lip,.987f,.155f,.003f);
  Rim(lid,lip,.121f,.992f,.004f);
  Cyl(lid,lip,0,1,0,.027f,.003f);
  for(int j=0;j<4;j++){
   float a=(j+.5f)*PI*.5f;
   var slot=Group(lid,"Air vent",P(.78f*Sin(a),.626f,-.78f*Cos(a)));
   slot.localRotation=Q.FromToRotation(V.up,slot.localPosition.normalized);
   Rim(slot,lip,.032f,.002f,.006f);
   Cyl(slot,Paint("29221B",.2f),0,.001f,0,.027f,.003f);
  }
 }
 readonly float[] joints={0,.042f,.093f,.125f,.204f,.246f,.3f,.37f,.413f,.45f,.552f,.598f,.649f,.728f,.777f,.853f,.9f,.942f,1};
 int part,bursts;
 float tension,kick,inputPath;
 AudioClip[] tears=new AudioClip[10];AudioClip release,shellSnap;AudioClip[] creaks=new AudioClip[18];
 const float Wind1=.16f, Wind2=.79f, Unlatch=1.50f, Again=Unlatch+.86f;
 int pulls;
 // Recent upward travel over an approximately 80 ms window.
 float recentPull,throwPower,slip;
 const float CatchPoint=.58f;
 float ReleaseDelay=>Lerp(.098f,.066f,throwPower);
 float Load(float t){
  float first=Smooth((t-Wind1)/.41f);
  float relax=Smooth((t-.58f)/.18f);
  float second=Smooth((t-Wind2)/.49f);
  float friction=Sin(86*t)*.014f+Sin(139*t)*.009f;
  return .62f*first-.49f*relax+.87f*second+friction*(first*(1-relax)+second*(1-Smooth((t-1.24f)/.08f)));
 }
 AudioClip Friction(int tooth){
  const int hz=44100,n=3460;
  var b=new float[n];var random=new System.Random(41+tooth);
  float phase=0,low=0;
  for(int i=0;i<n;i++){
   float t=(float)i/hz,u=(float)i/n;
   float noise=(float)random.NextDouble()*2-1;
   low+=.26f*(noise-low);
   phase+=2*PI*(177+tooth*10+49*Sin(4*u)+12*noise)/hz;
   float rasp=Exp(-4*Repeat(t*(28+tooth),1));
   float envelope=Smooth(u/.024f)*Smooth((1-u)/.56f)*(.44f+.56f*rasp);
   b[i]=envelope*(.38f*Sin(phase)+.22f*Sin(phase*2.02f)+.12f*Sin(phase*4.9f)+.66f*low+.18f*noise);
  }
  var clip=AudioClip.Create("Plastic creak",n,1,hz,false);clip.SetData(b,0);return clip;
 }
 AudioClip ClickOpen(){
  var b=new float[11025];var rng=new System.Random(123);
  for(int i=0;i<b.Length;i++){
   float t=i/44100f,noise=(float)rng.NextDouble()*2-1;
   b[i]=(.49f*noise+.25f*Sin(2*PI*1680*t))*Exp(-210*t);
   b[i]+=.36f*Sin(2*PI*(156-290*t)*t)*Exp(-21*t);
   // Short hard lip strike and two decaying cavity modes.
   b[i]+=(.21f*Sin(2*PI*2380*t)+.12f*Sin(2*PI*3240*t))*Exp(-105*t);
   float edge=t-.014f;
   if(edge>0)b[i]+=(.29f*noise+.38f*Sin(2*PI*735*edge))*Exp(-128*edge);
   t-=.043f;
   if(t>0)b[i]+=(.54f*Sin(2*PI*(418-630*t)*t)+.23f*Sin(2*PI*897*t)+.18f*noise)*Exp(-26*t)*Min(1,t*2300);
  }
  var clip=AudioClip.Create("Shell snap",b.Length,1,44100,false);clip.SetData(b,0);return clip;
 }
 AudioClip Tear(int seed,bool last=false){
  var rng=new System.Random(199+seed*17);
  float Unit()=> (float)rng.NextDouble();
  int length=last?7500:2500+(int)(Unit()*1350);
  float[] b=new float[length];int pos=0;
  for(int j=0;j<(last?32:15);j++){
   float strength=(.25f+.75f*Unit())*Exp(-.071f*j);
   float hz=850+Unit()*3200+42*j;float phase=0,lp=0;float decay=105+Unit()*195;
   if(j==0)strength=1;
   for(int k=0;k<1200&&pos+k<length;k++){
    float u=k/44100f;
    phase+=2*PI*hz/44100f*(1+.48f*Sin(u*123)+.22f*Unit());
    float white=Unit()*2-1;
    lp+=.38f*(white-lp);
    float click=.26f*Sin(phase)+.19f*Sin(phase*1.91f)+.71f*lp+.12f*white;
    b[pos+k]+=strength*Min(1,k/6f)*Exp(-k/decay)*click;
   }
   pos+=37+(int)(Unit()*(last?300:221));
  }
  float max=.01f;
  for(int k=0;k<length;k++){float u=k/44100f;b[k]+=(last?.48f:.22f)*Sin(2*PI*(last?450:620)*u*(1+6*u))*Exp(-100*u);max=Max(max,Abs(b[k]));}
  for(int k=0;k<length;k++)b[k]=b[k]/max*.8f;
  var clip=AudioClip.Create("Adhesive "+seed,length,1,44100,false);clip.SetData(b,0);return clip;
 }
 void Pull(float distance){
  if(state!=Step.Peel||distance<=0)return;
  inputPath=Clamp01(inputPath+distance);
  if(inputPath>.9999f)inputPath=1;
  bool slipped=false;
  while(part<joints.Length-2&&inputPath>=joints[part+1]){part++;slipped=true;}
  float lo=joints[part],hi=joints[part+1],t=InverseLerp(lo,hi,inputPath);
  float breakPoint=.34f+.08f*(part%4);
  float stretch=Clamp01(t/breakPoint);
  float slide=Smooth((t-breakPoint)/(1-breakPoint));
  tension=stretch*(1-slide);
  amount=Lerp(lo,hi,.145f*stretch+.855f*slide);
  if((t>=breakPoint&&bursts<=part)||slipped&&bursts<part){
   int id=t>=breakPoint?part:part-1;
   bursts=id+1;
   float force=Clamp01((joints[id+1]-joints[id])*10+.07f);
   kick=force;Play(tears[(id*7)%tears.Length],.55f+.37f*force);
  }
  if(inputPath>=1){amount=1;tension=0;kick=1;state=Step.Open;age=0;Play(release,.8f);dragging=false;}
 }
 // Before the latch releases, age in Reveal measures drag distance, not time.
 float startY,heldAtGrab;int tooth;
 float Stroke=>Clamp(Screen.height*.29f,100,330)/Speed;
 void Grab(float y){
  startY=y;heldAtGrab=state==Step.Open?0:age;
 }
 void DragY(float y){
  float dy=y-startY;
  if(dy<=3)return;
  Strain(heldAtGrab+(dy-3)*Unlatch/Stroke);
 }
 void Strain(float target){
  if(state==Step.Open){state=Step.Reveal;age=0;pulls=0;tooth=-1;if(trial)ToughStart68();}
  if(state!=Step.Reveal||prize>=0||target<=age||ToughHolds68(target))return;
  float prev=age;
  age=Min(target,Unlatch);
  recentPull+= (age-prev)/Unlatch;
  if(prev<CatchPoint&&age>=CatchPoint&&age<Unlatch){
   slip=1;Play(tap,.38f);Play(pop,.29f);
  }
  if(prev<SecondStop&&age>=SecondStop&&age<Unlatch){
   secondSlip=1;Play(catchTwo,.74f);
  }
  if(age>=Unlatch){
   dragging=false;
   throwPower=Smooth((recentPull-.04f)/.23f);
   OpenReward();
   if(prev<SecondStop)Play(swiftLatch,.52f+.12f*throwPower);else Play(creaks[17],.36f);clink=.34f+ReleaseDelay;
  }else if(age>=Wind1){
   pulls=age<Wind2?1:2;
   int step=Min(17,FloorToInt((age-Wind1)*18/(Unlatch-Wind1)));
   if(step>tooth){
    tooth=step;
    if(step!=6&&step!=7)Play(creaks[step],.49f+step*.016f);
   }
  }
 }
 void Advance(float dt){
  recentPull*=Exp(-dt*12);
  slip*=Exp(-dt*19);secondSlip*=Exp(-dt*17);
  kick*=Exp(-dt*21);
  if(state==Step.Reveal&&prize<0)return;
  float before=age;
  age+=dt;
  if(state==Step.Reveal&&before<Unlatch+ReleaseDelay&&age>=Unlatch+ReleaseDelay)
   {Play(shellSnap,.76f+.12f*throwPower);Play(airPop,.62f+.27f*throwPower);}
  if(state==Step.Reveal&&before<Unlatch+ReleaseDelay+.295f&&age>=Unlatch+ReleaseDelay+.295f)Play(tableHit,.35f+.23f*throwPower);
  if(state==Step.Reveal&&before<Unlatch+ReleaseDelay+.13f&&age>=Unlatch+ReleaseDelay+.13f){
   if(d.tempo==10)Play(fanfare,.52f);
   if(trial){}else if(prizeCode!=4)Play(sparkle,.58f);else Play(chink[take>=5||Fever?2:take>1?1:0],.69f);
  }
  if(clink>0&&(clink-=dt)<=0)Play(bell,.53f);
 }
 // Only movement after the strip leaves the shell counts toward the pull.
 void Handoff52(bool held,float y){
  if(!held||state!=Step.Open||prize>=0)return;
  dragging=true;dragDist=1;Grab(y);
 }
 void DeskInput52(float dt,bool down,bool held,bool up,float x,float y,bool assist){
  Step before=state;
  if(down){
   mouseX=x;clickTime=Time.time;dragDist=0;dragging=true;
   if(state==Step.Open||state==Step.Reveal)Grab(y);
  }
  if(dragging&&(held||up)){
   float dx=(x-mouseX)/Screen.height;
   mouseX=x;dragDist+=Abs(dx);
   if(state==Step.Turn)Turn(dx*7.4f*Speed);
   else if(state==Step.Peel)Pull(Abs(dx)*2.02f*Speed);
   else DragY(y);
  }
  if(up){
   if(dragging&&dragDist<.008f&&Time.time-clickTime<.4f){
    if(state==Step.Turn)Turn(.48f);else if(state==Step.Peel)Pull(.2f);
   }
   dragging=false;
  }
  if(assist&&!dragging&&!up&&prize<0){
   if(state==Step.Turn)Turn(dt*2.25f*Speed);
   else if(state==Step.Peel)Pull(dt*.61f*Speed);
   else if(state==Step.Open&&age>.32f)Strain(dt);
   else if(state==Step.Reveal)Strain(age+dt*Speed);
  }
  if(before==Step.Peel)Handoff52(held&&!up,y);
 }
 void InputStep(float dt){
  var p=Input.mousePosition;
  DeskInput52(dt,Input.GetMouseButtonDown(0),Input.GetMouseButton(0),Input.GetMouseButtonUp(0),p.x,p.y,Input.GetKey(KeyCode.Space));
 }
 // The two clips gather tension, then slip. Keep the stored progress
 // linear so that letting go and grabbing again cannot skip a clip.
 float LatchPose52(float a){
  float LoadClip(float point)=>Smooth((a-point+.22f)/.22f)*(1-Smooth((a-point)/.064f));
  return a-.086f*LoadClip(CatchPoint)-.086f*LoadClip(SecondStop);
 }
 float Smooth(float t)=>SmoothStep(0,1,Clamp01(t));
 void Pose(){
  bool show=state==Step.Reveal;
  float poseAge=show?LatchPose52(age):age;
  float travelUp=show?Clamp01(poseAge/Unlatch):0;
  float tighten=show?Load(poseAge):0;
  float latchTime=show?Max(0,age-Unlatch):0;
  float openTime=Max(0,latchTime-ReleaseDelay);
  float recoil=Sin(PI*Clamp01(latchTime/ReleaseDelay));
  float split=1-Pow(1-Clamp01(openTime/Lerp(.123f,.087f,throwPower)),2);
  float swing=Smooth((openTime-.012f)/Lerp(.32f,.246f,throwPower));
  float bounce=Sin(openTime*28)*Exp(-openTime*7.5f);
  float reveal=Smooth((openTime-.088f)/.355f);
  float twist=tighten*(1-.78f*split-.17f*swing);
  float detach=state==Step.Open?Smooth(age/.23f):show?1:0;
  float reach=state==Step.Turn?0:state==Step.Peel?Smooth(age/.2f):1;
  float spin=angle-anchor+amount*2*PI;
  float pulse=(tension*.061f-kick*.088f)*(1-detach);
  float pressure=travelUp*(1-split);
  float firstCatch=show?Smooth((poseAge-.18f)/.35f)*(1-Smooth((poseAge-CatchPoint)/.10f)):0;
  float secondCatch=show?Smooth((poseAge-Wind2)/.36f)*(1-split):0;
  float seated=show?Smooth((age-CatchPoint)/.07f)*(1-split):0;
  float releaseTwo=show?Smooth((poseAge-SecondStop)/.068f)*(1-split):0;
  secondCatch*=1-.7f*releaseTwo;
  float lastLoad=show?Smooth((age-1.24f)/.26f)*(1-split):0;
  float strain=firstCatch+secondCatch+lastLoad;
  float spring=Sin(openTime*22)*Exp(-openTime*6)*throwPower;
  float flex=.015f*strain+.022f*recoil;
  lid.localScale=P(1-flex,1+flex,1-flex);
  baseShell.localScale=P(1+.5f*flex,1-flex,1+.5f*flex);
  float bite=show?Smooth((age-1.15f)/.35f)*(1-split):0;
  float judder=(.32f+1.02f*strain)*pressure*(Sin(117*age)+.55f*Sin(173*age));
  float snapBack=Sin(PI*Clamp01(openTime/.185f))*(.82f+.28f*throwPower);
  float latchKick=Sin(PI*Clamp01((openTime-.014f)/.122f));
  float impact=Sin(openTime*87)*Exp(-openTime*17)*(.72f+.55f*throwPower);
  stage.localEulerAngles=P(0,0,1.3f*Sin(amount*PI*6)+pulse*22+impact*2.3f+1.65f*slip-2.1f*secondSlip);
  stage.localPosition=P(.7f*pulse+.048f*impact,(.221f-.146f*split)-.05f*pressure+.055f*impact,-.125f*detach-.28f*pressure-.12f*strain-.16f*bite-.105f*recoil+.48f*split);
  body.localRotation=Q.Euler(0,-spin*Rad2Deg,0);
  // Rock around one edge, let the first catch slip, then load the opposite edge.
  float tilt=10.5f*firstCatch-11.4f*secondCatch-5.7f*slip+5.3f*secondSlip+11.3f*lastLoad;
  // Keep the low edge of the lid on the lip until the final catch gives way.
  float lift=Max(0,Abs(Sin(tilt*Deg2Rad))*.98f-.027f*pressure+.014f*seated+.012f*releaseTwo+.009f*judder-.028f*recoil);
  float settle=Smooth((openTime-.265f)/.18f);
  float skid=Sin(PI*Clamp01((openTime-.241f)/.257f));
  float arc=Sin(PI*swing);
  lid.localPosition=P(.012f*judder+1.92f*swing+.20f*spring+.64f*snapBack+.16f*arc-.22f*settle,
    lift+1.1f*split-1.44f*swing+.17f*bounce+.15f*spring+.41f*snapBack+.22f*skid+.14f*latchKick,.45f*swing-.19f*latchKick);
  lid.localRotation=Q.Euler(-22*split-15*arc,-24*twist+judder,tilt-13*split-86*swing-38*snapBack-9*latchKick-12*bounce-19*spring+18*settle);
  baseShell.localPosition=P(-1.48f*swing-.31f*snapBack+.12f*settle,-.035f*pressure-.92f*split+.38f*swing-.18f*bounce-.13f*spring-.19f*snapBack+.14f*skid,.22f*split);
  baseShell.localRotation=Q.Euler(-12*split,11*twist,42*swing+18*snapBack-8*settle);
  // Deflect the lid out to the side as the latch releases. Pull the
  // single-cup view back through the recoil and return before the prize settles.
  if(laidOut==1){
   Single57(openTime,pressure,lift,tilt,judder,recoil,twist,pulse,impact);
  }else if(openTime>0){
   V pos=lid.localPosition;
   float high=Max(0,pos.y-.72f);
   pos.y-=high*.83f;
   pos.x+=high*.43f;
   lid.localPosition=pos;
  }
  flash.gameObject.SetActive(openTime>0&&openTime<.22f);
  if(flash.gameObject.activeSelf){
   float f=openTime/.22f;
   for(int i=0;i<12;i++){
    float a=(i%6-2.5f)*.24f+(i>=6?PI:0);
    var t=flash.GetChild(i);
    float r=1.06f+(.76f+.23f*throwPower)*(1-Pow(1-f,2))+.08f*(i%2);
    t.localPosition=P(r*Cos(a),.12f+r*Sin(a),-.83f);
    t.localEulerAngles=P(0,0,a*Rad2Deg);
    t.localScale=P((i%2==0?.31f:.17f)*Sin(PI*f),.017f*(1-f),.012f);
   }
  }
  catRoll.localRotation=Q.Euler(0,spin*Rad2Deg,0);
  cardRoll.localRotation=Q.Euler(0,spin*Rad2Deg,0);
  bool visible=prize>=0&&openTime>.092f;
  OpeningLight(.45f*pressure+.48f*strain+.17f*recoil,openTime,visible);
  cardRoll.gameObject.SetActive(visible&&prize!=4);
  catRoll.gameObject.SetActive(visible);
  cat.gameObject.SetActive(visible);
  cat.localRotation=Q.Euler(0,prize==4?360*Smooth(reveal*1.35f)+Sin(age*4)*18:reveal*Sin(age*2)*16,0);
  cat.localPosition=P(-.083f*(1-reveal),-.034f+reveal*.21f+Sin(reveal*PI)*(.23f+.16f*throwPower),-.093f-reveal*.73f);
  float hop=Sin(PI*Clamp01((openTime-.32f)/.18f));
  cat.localScale=V.one*(Lerp(.46f,prize==4?1.46f:1.28f,reveal)+.14f*hop);
  cat.localPosition+=P(0,.105f*hop-(prize==4?0:.08f*reveal),-.07f*hop);
  if(laidOut==1&&visible)Prize57(openTime);
  float travel=Smooth(amount*.94f+.06f);
  V end=P(.51f+.39f*Smooth(amount*5)+.76f*travel+.11f*tension-.043f*kick,.025f+.36f*Sin(amount*PI*.76f)+.095f*tension+.034f*kick,-.982f);
  end=V.Lerp(P(1.21f,.14f,-.55f),end,reach);
  end=V.Lerp(end,P(1.105f,.29f,-.389f),detach);
  band.gameObject.SetActive(amount<1);loose.gameObject.SetActive(amount>0&&(amount<1||detach<.83f));
  tab.gameObject.SetActive(amount==0);Tape(angle,amount,end);
  blur.SetFloat("_Radius",3.65f+pressure*2.4f+reveal*3.65f);
  glitter.gameObject.SetActive(visible&&openTime<1.47f);
  if(visible)for(int i=0;i<glitter.childCount;i++){
   float a=2*PI*i/glitter.childCount;var t=glitter.GetChild(i);float r=(.44f+1.18f*reveal)*(1+.115f*Sin(i*4));
   t.localPosition=P(r*Cos(a),.2f+r*.69f*Sin(a)-.37f*openTime*openTime,-.97f);
   t.localScale=V.one*Sin(Clamp01(openTime/1.47f)*PI);t.localEulerAngles=P(0,0,i*31+openTime*90);
  }
 }


 void Panel(Rect r,string color,float a,int radius=15){
  if(filmingUI){FilmPanel(r,color,a,radius);return;}
  Color col=C(color);col.a=a;
  GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,col,0,radius);
 }
 void Label(string msg,Rect rect,int size,string color,TextAnchor align=TextAnchor.MiddleCenter){
  msg=Say63(msg);
  if(filmingUI){FilmText(msg,rect,size,color,align);return;}
  var plain=GUI.matrix;if(swell63!=1)GUI.matrix=plain*Matrix4x4.Translate(rect.center)*Matrix4x4.Scale(new V(swell63,swell63,1))*Matrix4x4.Translate(-rect.center);
  LabelAt63(msg,rect,size,color,align);if(swell63!=1)GUI.matrix=plain;
 }
 // letters that grow and shrink are drawn at one size and stretched: a new size each frame would rebuild the whole letter sheet
 float swell63=1;GUIStyle style63;
 void Swell63(string s,float cx,float cy,float size,int drawn,string color){swell63=size/drawn;Txt(s,cx-500,cy-60,1000,120,drawn,color);swell63=1;}
 void LabelAt63(string msg,Rect rect,int size,string color,TextAnchor align){
  GUIStyle style=style63??=new GUIStyle(GUI.skin.label);style.font=FaceFor(size);style.fontSize=size;style.fontStyle=FontStyle.Normal;style.padding=new RectOffset();style.wordWrap=false;style.alignment=align;style.normal.textColor=C(color);var old=GUI.matrix;if(slant!=0)GUIUtility.RotateAroundPivot(slant,rect.center);GUI.Label(rect,msg,style);GUI.matrix=old;
 }
 bool movie;float stamp;float[] mix;
 void Mix(AudioClip clip,float volume,float at){
  var samples=new float[clip.samples];clip.GetData(samples,0);
  int start=RoundToInt(at*44100);
  for(int i=0;i<samples.Length&&start+i<mix.Length;i++)mix[start+i]+=samples[i]*volume;
 }
}

