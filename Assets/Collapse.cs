using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio {
 // Slots covers a 16 by 16 footprint and up to 48 layers. Reuse the
 // resulting sparse keys for all layers on every floor.
 const int MotionWidth=256,MotionHeight=64;
 static int MotionCol(int col)=>(col/Cols-12)*16+col%Cols-17;
 static int MotionKey(int col,int layer)=>MotionCol(col)+layer*MotionWidth;
 static Vector2 MotionUV(int col,int layer)=>new Vector2((MotionCol(col)+.5f)/MotionWidth,(layer+.5f)/MotionHeight);
 readonly List<Vector2> mapUV=new List<Vector2>(48000);
 readonly Vector4[] displacement=new Vector4[MotionWidth*MotionHeight];
 readonly V[] fallFrom=new V[MotionWidth*MotionHeight];
 Texture2D dropMap;
 Material stockPlastic;
 Ledger lastPile;
 float collapseAge=1;
 bool movingPile=>collapseAge<.68f;
 void SetupFall(){
  dropMap=new Texture2D(MotionWidth,MotionHeight,TextureFormat.RGBAFloat,false,true){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
  stockPlastic.mainTexture=dropMap;PushFall();
 }
 void PushFall(){
  dropMap.SetPixelData(displacement,0);
  dropMap.Apply(false,false);
  stockPlastic.SetFloat("_MovingPile",movingPile?1:0);
 }
 void ClearFall(){
  if(!movingPile)return;
  collapseAge=1;
  System.Array.Clear(displacement,0,displacement.Length);
  PushFall();
 }
 V Shift50(int col,int layer)=>movingPile?(V)displacement[MotionKey(col,layer)]:V.zero;
 V Rest50(int col,int layer){
  int slot=layer==d.heights[col]-1?SpillSlot(col,d.heights[col]):-1;
  return slot>=0?spill[slot]+V.up*(deckY+Radius):BallPosition(col,layer);
 }
 void BeginFall50(){
  for(int i=0;i<displacement.Length;i++)fallFrom[i]=displacement[i];
 }
 void StartFall50(){
  collapseAge=0;
  FallTick50(0);
 }
 void FallTick50(float dt){
  if(!movingPile)return;
  if(collapseAge+dt>=.68f){ClearFall();return;}
  collapseAge+=dt;
  System.Array.Clear(displacement,0,displacement.Length);
  foreach(var o in exposed){
   int id=MotionKey(o.col,o.key/Cells);
   V offset=fallFrom[id];
   if(offset.sqrMagnitude<.0000001f)continue;
   float duration=Clamp(.26f*Sqrt(Max(.35f,offset.y)/.75f),.19f,.62f);
   float t=Clamp01(collapseAge/duration);
   V shift=offset*(1-Smooth(t));
   shift.y=offset.y*(1-t*t);
   displacement[id]=shift;
  }
  PushFall();
 }
 void CollapseProof50(){
  RoofVisit(false);StageTower(240,6);d.skill[2]=0;d.skill[1]=3;titleClock=0;toastTime=0;HideCatch();
  eye=P(-3.3f,1.64f,1.95f);
  bool found=false;
  foreach(var orb in exposed){
   V p=Visible(orb);
   if(p.z<4||p.z>6.5f||Abs(p.x-eye.x)>1.9f||p.y<.85f||p.y>2.35f||orb.key/Cells+1>=d.heights[orb.col])continue;
   Face(p);
   if(target==6&&exposed[pickId].key==orb.key){found=true;break;}
  }
  Check(found,"select side of tower for collapse");
  var chosen=exposed[pickId];int layer=chosen.key/Cells;
  V old=Rest50(chosen.col,layer+1)-V.up*deckY;
  int upperColor=d.stack[chosen.col][layer+1]-'0';
  string dir=System.IO.Path.Combine(Folder,"Mountain58");System.IO.Directory.CreateDirectory(dir);
  int picked=0;bool movingTarget=false;
  for(int frame=0;frame<120;frame++){
   Carry(1f/30);AnimatePick(1f/30);LookFor();toastTime-=1f/30;
   if(frame==20)Face(Visible(exposed.Find(o=>o.key==chosen.key)));
   if(frame==14||frame==20||frame==32||frame==47||frame==60||frame==70||frame==84||frame==95){
    if(target!=6)Face(Visible(exposed.Find(o=>o.key==chosen.key)));
    if(target==6){
     Orb selected=exposed[pickId];V start=Visible(selected);
     if(Shift50(selected.col,selected.key/Cells).sqrMagnitude>.001f)movingTarget=true;
     int slot=cursorBall%catches.Length;
     Pick(pickId);BuildPile();LookFor();
     Check(d.bag[picked++]==selected.tone&&V.Distance(catches[slot].start,start)<.001f&&SoundSave(d),"pick rendered colour and position "+frame);
    }
   }
   if(frame==14){
    var dest=exposed.Find(o=>o.key==chosen.key);
    Check(dest.tone==upperColor&&V.Distance(Visible(dest),old)<.002f,"upper capsule starts at its original centre");
   }
   if(frame==18){
    var dest=exposed.Find(o=>o.key==chosen.key);int idx=MotionKey(dest.col,layer);
    V delta=(Vector4)dropMap.GetPixel(idx%MotionWidth,idx/MotionWidth);
    Check(delta.magnitude>.15f&&V.Distance(delta,Visible(dest)-dest.pos+V.up*deckY)<.001f,"shader lookup equals aim during slide");
    Face(Visible(dest));
    Check(target==6&&V.Distance(halo.position,Visible(exposed[pickId]))<.001f,"aim ring follows moving centre");
    Snap("settle");
   }
   if(System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-cabinet")){
    Capture();System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir,frame.ToString("D4")+".jpg"),capture.EncodeToJPG(90));
   }
  }
  Check(picked>=5&&movingTarget&&!movingPile&&Piled+picked==Count-240&&SoundSave(d),"chain picks settle and conserve count");
 }
}