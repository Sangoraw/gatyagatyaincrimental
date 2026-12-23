using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 Transform world,still,belt,bot,sled,sign;
 Material milk,navy,peach,aqua,lemon,led,rose,shade;
 const float DeskX=.18f;
 V inlet=>P(1.61f,1.40f,.74f);
 V pc=>P(.96f,1.12f,.41f);
 V desk=>P(DeskX,.90f,.44f);
 V wheel=>P(5.4f,1.35f,-2.1f);
 Material signage;
 void Word(Transform p,string msg,V pos,float size,string color="FFF6D9",float yaw=0){
  var t=Group(p,msg,pos);var m=t.gameObject.AddComponent<TextMesh>();
  m.font=font;m.fontSize=72;m.characterSize=size/5.8f;m.anchor=TextAnchor.MiddleCenter;m.alignment=TextAlignment.Center;m.color=C(color);m.text=msg;
  var renderer=t.GetComponent<MeshRenderer>();if(!signage){signage=new Material(Resources.Load<Shader>("Sign"));signage.mainTexture=font.material.mainTexture;}
  renderer.sharedMaterial=signage;
  t.localEulerAngles=P(0,yaw);
 }
 void Shadow(Transform p,float x,float y,float z,float w,float depth){
  var t=Form(p,quad,shade,P(x,y,z),P(w,depth,1));t.localEulerAngles=P(90,0);
 }
 void Round(Transform p,Material m,float x,float y,float z,float w,float h,float depth,float r){
  float b=Min(r*.73f,depth*.35f);
  Mesh rounded=Grid(36,11,(u,v)=>{
   int s=RoundToInt(u*36)%36,quadrant=s/9;
   float a=(quadrant+(s%9)/8f)*PI/2;
   int j=RoundToInt(v*11);
   float theta=(j<=5?(j-5)/4f:(j-6)/4f)*PI*.5f;
   if(j==0||j==11)return P(0,0,(j==0?-1:1)*depth*.5f);
   float rad=r-b+b*Cos(theta);
   return P((quadrant==0||quadrant==3?1:-1)*(w*.5f-r)+rad*Cos(a),
    (quadrant<=1?1:-1)*(h*.5f-r)+rad*Sin(a),(j<=5?-1:1)*(depth*.5f-b)+b*Sin(theta));
  });
  Form(p,rounded,m,P(x,y,z),V.one);
 }
 void Hoop(Transform p,Material m,V center,float radius,float width){
  var holder=Group(p,"Edge",center);holder.localEulerAngles=P(90,0);Rim(holder,m,radius,0,width);
 }
 void Machine(Transform p,Material trim,int index){
  Round(p,trim,0,1,0,1.23f,2.02f,.83f,.14f);
  Round(p,milk,0,1,-.062f,1.14f,1.96f,.8f,.12f);
  Round(p,navy,0,1.34f,-.478f,1.02f,.88f,.055f,.1f);
  for(int i=0;i<12;i++){
   float x=(i%4-1.5f)*.226f,y=1.06f+i/4*.226f;
   Ball(p,Paint(colors[(index+i*5)%6],.88f),x,y,-.526f,.123f);
   Ball(p,milk,x-.019f,y+.052f,-.539f,.109f,.079f,.109f);
  }
  Round(p,trim,0,1.94f,-.49f,1.22f,.27f,.18f,.11f);
  Word(p,index%2==0?"★  POP  ★":"C A P S",P(0,1.943f,-.589f),.136f);
  Round(p,navy,0,.34f,-.49f,.7f,.32f,.08f,.11f);
  Cyl(p,trim,0,.698f,-.511f,.165f,.12f,true);
  Round(p,milk,0,.698f,-.608f,.22f,.072f,.114f,.03f);
  for(int i=-1;i<=1;i+=2)Box(p,led,.44f*i,.698f,-.498f,.048f,.128f,.06f);
  Shadow(p,0,.015f,0,2.15f,1.8f);
 }
 void Hall(){
  SetSurfaces();world=Group(transform,"Arcade");world.gameObject.layer=8;still=Group(world,"Fixtures");
  milk=Paint("FFF3DA",.47f);navy=Paint("191D25",.25f);peach=Paint("BC3921",.53f);aqua=Paint("9E3021",.45f);lemon=Paint("FFBF30",.84f);
  led=Paint("FFDA82",0,3);rose=Paint("CA5542",.48f);shade=Paint("160E0A",0,4,.76f);
  var butter=Paint("FFF6A6",0,3);var pink=Paint("FFA362",0,3);var panel=Paint("5A5048",.2f);
  tower=Group(world,"Department store");
  still=Group(tower,"Atrium");if(Ages67)for(int f=0;f<8;f++)Ages67Set(tower,f);BuildMall();BakeFixtures();RoofSet();
  if(tour){PlayerLens();return;}
  still=Group(world,"Service");
  var hallRoot=still;still=Group(hallRoot,"Opening booth");
  // workstation
  Shadow(still,.67f,.014f,.61f,5.5f,2.92f);
  Round(still,aqua,.67f,.442f,.61f,3.11f,.849f,1.24f,.16f);
  Round(still,milk,.67f,.735f,.61f,3.19f,.109f,1.31f,.05f);
  Round(still,Paint("404044",.61f),.67f,.816f,.61f,3.19f,.093f,1.32f,.043f);
  Round(still,navy,DeskX,.438f,-.022f,1.63f,.38f,.061f,.12f);
  Word(still,"★   開 封 台   ★",P(DeskX,.44f,-.057f),.175f);
  Cyl(still,navy,DeskX,.868f,.44f,.538f,.023f);Cyl(still,milk,DeskX,.892f,.44f,.489f,.03f);
  Rim(still,lemon,.478f,.908f,.008f).localPosition=P(DeskX,.908f,.44f);
  Rim(still,led,.512f,.886f,.008f).localPosition=P(DeskX,.886f,.44f);
  Shadow(still,DeskX,.915f,.44f,1.07f,.87f);
  Shadow(still,inlet.x,.87f,.91f,1.68f,1.18f);
  Shadow(still,pc.x,.869f,pc.z,.47f,.42f);
  var rec=Group(still,"Empty shells",inlet);
  Box(rec,navy,0,-.49f,.17f,.85f,.09f,.62f);
  for(int s=-1;s<=1;s+=2){
   Box(rec,aqua,s*.416f,-.26f,.17f,.06f,.48f,.65f);
   Round(rec,aqua,0,-.255f,.17f+s*.30f,.91f,.46f,.06f,.03f);
   Round(rec,milk,0,-.026f,.17f+s*.30f,.93f,.049f,.075f,.02f);
  }
  Word(rec,"空カプセル",P(0,-.25f,-.172f),.12f);
  Cyl(still,lemon,pc.x,.99f,pc.z,.021f,.231f);Cyl(still,aqua,pc.x,.881f,pc.z,.121f,.038f);
  Round(still,milk,pc.x,pc.y,pc.z,.315f,.32f,.077f,.04f);
  Round(still,navy,pc.x,pc.y,pc.z-.046f,.276f,.275f,.02f,.04f);
  Word(still,"残数",pc+P(0,0,-.061f),.081f,"96FFE7");
  for(int j=-1;j<=1;j+=2)Cyl(still,chrome,.68f+j*1.49f,2.15f,1.2f,.035f,2.74f);
  Round(still,aqua,.68f,3.34f,1.2f,3.33f,.67f,.17f,.19f);
  Word(still,"★   開 封 台   ★",P(.68f,3.34f,1.1f),.341f);
  Word(still,"★   開 封 台   ★",P(.68f,3.34f,1.3f),.341f,Paper,180);
  DetailStation();
  annexRoot=Instantiate(still,world,false);annexRoot.localPosition=V.forward*Far;UpdateAnnex();
  still=hallRoot;
  if(!trial){var vendor=Group(still,"Ability gacha",wheel-P(0,1.3f,0));vendor.localScale=V.one*1.38f;
  Machine(vendor,rose,2);
  Round(vendor,navy,0,2.25f,0,1.59f,.37f,.16f,.13f);Word(vendor,"アビリティガチャ",P(0,2.26f,-.088f),.147f);}
  InitPile();LineModel();BuildBingo();
  BakeFixtures();if(trial){Shelf63(world);MakeLost68();MakeGiant68();}
  PlayerLens();
 }
 void PlayerLens(){
  roomCam=Group(transform,"Player").gameObject.AddComponent<Camera>();
  roomCam.cullingMask=(1<<8)|(1<<9);roomCam.clearFlags=CameraClearFlags.SolidColor;roomCam.backgroundColor=C("DBF1FF");roomCam.nearClipPlane=.034f;roomCam.allowHDR=false;
  blur=new Material(Resources.Load<Shader>("Focus"));screen=Form(transform,quad,blur,P(0,0,3),V.one);
 }
 void BakeFixtures(){
  var groups=new Dictionary<Material,List<CombineInstance>>();
  foreach(var mf in still.GetComponentsInChildren<MeshFilter>()){
   var r=mf.GetComponent<MeshRenderer>();if(!r||r.sharedMaterial.renderQueue>2500)continue;
   var m=r.sharedMaterial;
   if(!groups.ContainsKey(m))groups[m]=new List<CombineInstance>();
   groups[m].Add(new CombineInstance{mesh=mf.sharedMesh,transform=mf.transform.localToWorldMatrix});r.enabled=false;
  }
  foreach(var entry in groups){
   Mesh batch=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
   batch.CombineMeshes(entry.Value.ToArray(),true,true,false);Form(still,batch,entry.Key,V.zero,V.one);
  }
 }
 void LineModel(){
  belt=Group(world,"Belt",P(5.4f,0,-5.05f));
  Box(belt,navy,0,.77f,0,3.27f,.22f,.67f);
  for(int i=-1;i<=1;i+=2){Box(belt,lemon,0,.84f,i*.32f,3.27f,.11f,.062f);Box(belt,aqua,1.3f*i,.41f,0,.22f,.83f,.56f);}
  for(int i=-7;i<=7;i++)Cyl(belt,Paint("978BAF"),i*.205f,.87f,0,.094f,.58f,true);
  Round(belt,peach,1.27f,1.21f,0,.70f,.81f,.74f,.09f);
  Word(belt,"AUTO",P(1.26f,1.24f,-.39f),.154f);
  sled=Group(belt,"Loader");
  Ball(sled,milk,0,0,0,.146f);Ball(sled,rose,0,-.044f,0,.15f,.116f,.15f);
  bot=Group(belt,"Helper");
  Round(bot,milk,0,0,0,.64f,.49f,.37f,.114f);
  Round(bot,navy,0,0,-.19f,.552f,.34f,.044f,.11f);
  for(int i=-1;i<=1;i+=2){Ball(bot,led,i*.111f,.017f,-.224f,.033f,.068f,.019f);Ball(bot,rose,i*.34f,0,0,.066f,.142f,.127f);}
  Cyl(bot,lemon,0,.294f,0,.019f,.16f);Ball(bot,rose,0,.37f,0,.067f);
  RepaintLine();
 }
 void RepaintLine(){
  belt.gameObject.SetActive(Rate>0);bot.gameObject.SetActive(d.skin==1);
 }
}
