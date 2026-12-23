using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 const float Pitch=.865f,Radius=.45f;
 const int Parts=Cells/10;
 static readonly V Spawn=P(-7.49f,1.64f,-4.85f);
 const float CenterZ=11,HalfX=(Cols-1)*.5f,HalfZ=(Rows-1)*.5f;
 static V Cell(int i)=>P((i%Cols-HalfX)*Pitch,0,CenterZ+(i/Cols-HalfZ)*Pitch);
 // Each spill borrows one real top capsule. No extra loot or count is created.
 static readonly V[] spill={
  P(-2.91f,0,3.08f),P(-2,0,3.01f),P(-1.49f,0,2.17f),P(-.97f,0,3.1f),
  P(3.17f,0,3.04f),P(4.12f,0,2.95f),P(5.07f,0,3.07f),P(4.73f,0,2.16f),P(5.69f,0,1.94f),P(6.57f,0,1.52f),
  P(7.88f,0,5.06f),P(7.96f,0,6.05f),P(8.83f,0,5.62f),P(9.58f,0,4.94f),P(10.62f,0,4.74f),
  P(7.94f,0,14.77f),P(7.96f,0,15.73f),P(8.79f,0,16.17f),P(9.73f,0,16.36f),
  P(3.38f,0,18.94f),P(4.34f,0,18.96f),P(3.81f,0,19.85f),P(-4.11f,0,18.96f),
  P(-5.09f,0,19.18f),P(-5.68f,0,20.03f),P(-6.81f,0,20.65f),
  P(17.78f,0,4.27f),P(18.68f,0,4.07f),P(19.51f,0,3.39f),P(16.81f,0,4.51f)
 };
 int SpillSlot(int col,int h){
  int a=col%Cols-22,b=col/Cols-17;
  if(a<0||a>=6||b<0||b>=5||h<1)return -1;
  int id=b*6+a;
  if(h<3+CeilToInt(deckY/.753f)&&(d.held58[d.floor]&(1<<id))==0)return -1;
  return (d.swept[d.floor]&(1<<id))==0?id:-1;
 }
 bool InStock(V point){
  for(int i=0;i<spill.Length;i++){
   var q=spill[i]-point;
   if(q.x*q.x+q.z*q.z>.41f)continue;
   int c=22+i%6+(17+i/6)*Cols;
   if(SpillSlot(c,d.heights[c])>=0)return true;
  }
  int x=RoundToInt(point.x/Pitch+HalfX),z=RoundToInt((point.z-CenterZ)/Pitch+HalfZ);
  for(int r=Max(0,z-1);r<=Min(Rows-1,z+1);r++)for(int c=Max(0,x-1);c<=Min(Cols-1,x+1);c++){
   int k=r*Cols+c;
   if(d.heights[k]>0&&NearCell(point,k))return true;
  }
  return false;
 }
 bool NearCell(V pt,int i){
  var v=pt-Cell(i);return v.x*v.x+v.z*v.z<.68f*.68f;
 }
 struct Orb{public V pos;public int col,key,tone;}
 List<Orb> exposed=new List<Orb>(3500);
 Mesh little;
 readonly Mesh[] patches=new Mesh[Parts];
 readonly List<Orb>[] visiblePatches=new List<Orb>[Parts];
 readonly bool[] changed=new bool[Parts];
 readonly int[] previousHeight=new int[Cells];
 readonly string[] previousStack=new string[Cells];
 int Patch(int col)=>(col/(2*Cols))*(Cols/5)+(col%Cols)/5;
 Transform halo;
 bool pileDirty=true;
 Color[] swatch=new Color[6];
 readonly List<V> pts=new List<V>(48000),norm=new List<V>(48000);
 readonly List<Vector2> uv=new List<Vector2>(48000);
 readonly List<Color32> paintList=new List<Color32>(48000);
 readonly List<int> ix=new List<int>(240000);
 V[] lv,ln;Vector2[] lu;int[] lt;
 // Used for initial placement and importing old saves only.
 static readonly int[] Slots=MakeSlots();
 static int[] MakeSlots(){
  var slots=new List<int>();var cost=new List<float>();
  for(int z=12;z<28;z++)for(int x=17;x<33;x++){
   float u=(x-HalfX)/8,v=(z-HalfZ)/8;
   for(int j=0;j<48;j++){
    slots.Add(z*Cols+x);cost.Add(j+4.45f*(u*u+v*v)+.47f*Sin(13*x+41*z+j*2.41f)+.33f*Cos(3*x-z));
   }
  }
  var s=slots.ToArray();Array.Sort(cost.ToArray(),s);return s;
 }
 void GateNotice58(){
  d.natural58=true;
  if(d.floor>0&&Count-Piled==Goal(d.floor)){Tell("目標達成！  L で "+d.floor+"階の解錠へ");Play(bell,.7f);}
 }
 void InitPile(){
  InitCatch();
  for(int c=0;c<6;c++)swatch[c]=C(colors[c]);
  little=Grid(24,16,(u,t)=>{float a=(u-.5f)*PI*2,b=(t-.5f)*PI;return P(Sin(a)*Cos(b),Sin(b),-Cos(a)*Cos(b));},true);
  lv=little.vertices;ln=little.normals;lu=little.uv;lt=little.triangles;
  for(int i=0;i<lu.Length;i++)lu[i].y=lv[i].y;
  stockPlastic=Paint("FFFFFF",0,6);SetupFall();
  stockPlastic.renderQueue=2450;
  for(int k=0;k<Parts;k++){
   var patch=new Mesh{name="Pile sector "+k,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};patch.MarkDynamic();
   patches[k]=patch;visiblePatches[k]=new List<Orb>(150);
   Form(tower,patch,stockPlastic,V.zero,V.one);
  }
  halo=Group(world,"Pick");halo.gameObject.layer=9;
  Rim(halo,Paint("FFF693",0,3),.485f,0,.012f).localEulerAngles=P(90,0);
  halo.gameObject.SetActive(false);BuildPile();
 }
 int Height(int x,int z)=>x<0||x>=Cols||z<0||z>=Rows?0:d.heights[x+Cols*z];
 int renderedFloor=-1;
 void BuildPile(){
  if(lastPile!=d){
   Array.Clear(owner58,0,owner58.Length);renderedFloor=-1;
  }
  if(lastPile!=d||renderedFloor!=d.floor){ClearFall();lastPile=d;pending58=false;}
  SyncDeck();UpdateGates();exposed.Clear();
  Array.Clear(changed,0,changed.Length);
  if(renderedFloor!=d.floor){
   for(int p=0;p<Parts;p++)changed[p]=true;
   renderedFloor=d.floor;
  }
  for(int i=0;i<Cells;i++){
   if(previousStack[i]!=d.stack[i])changed[Patch(i)]=true;
   if(previousHeight[i]!=d.heights[i]){
    changed[Patch(i)]=true;
    if(i%Cols!=0)changed[Patch(i-1)]=true;
    if(i%Cols!=Cols-1)changed[Patch(i+1)]=true;
    if(i>=Cols)changed[Patch(i-Cols)]=true;
    if(i<Cells-Cols)changed[Patch(i+Cols)]=true;
   }
   previousStack[i]=d.stack[i];previousHeight[i]=d.heights[i];
  }
  for(int p=0;p<Parts;p++){
   if(changed[p]||shifted58[p])RebuildPatch(p);
   shifted58[p]=false;
   exposed.AddRange(visiblePatches[p]);
  }
  pileDirty=false;
  if(pending58){pending58=false;StartFall50();}
 }
 V BallPosition(int col,int y){
  int x=col%Cols,z=col/Cols,k=y*Cells+col;
  float wobble=y==0?.065f:.096f;
  return Cell(col)+P(wobble*Sin(k*8.23f)+.27f*(y%2)+.11f*Sin(z*1.7f),Radius+.009f+y*.753f+Min(y,1)*.09f*Sin(col+y),wobble*Cos(k*7.17f)+.255f*(y%2)+.075f*Sin(x*1.34f));
 }
 readonly V[] nearSurface=new V[6];
 int FindOccluders(V pos,int col,int x,int z,int y,int h){
  int count=0;
  if(y+1<h)nearSurface[count++]=(BallPosition(col,y+1)-pos).normalized;
  if(y>0)nearSurface[count++]=(BallPosition(col,y-1)-pos).normalized;
  if(Height(x-1,z)>y)nearSurface[count++]=(BallPosition(col-1,y)-pos).normalized;
  if(Height(x+1,z)>y)nearSurface[count++]=(BallPosition(col+1,y)-pos).normalized;
  if(Height(x,z-1)>y)nearSurface[count++]=(BallPosition(col-Cols,y)-pos).normalized;
  if(Height(x,z+1)>y)nearSurface[count++]=(BallPosition(col+Cols,y)-pos).normalized;
  return count;
 }
 void RebuildPatch(int p){
  var heap=patches[p];var list=visiblePatches[p];list.Clear();
  pts.Clear();norm.Clear();uv.Clear();mapUV.Clear();paintList.Clear();ix.Clear();
  for(int local=0;local<10;local++){
   int col=p/(Cols/5)*2*Cols+p%(Cols/5)*5+local/5*Cols+local%5;
   int x=col%Cols,z=col/Cols,h=d.heights[col];
   int lo=Max(0,Min(Min(Height(x-1,z),Height(x+1,z)),Min(Height(x,z-1),Height(x,z+1)))-2);
   if(x==0||z==0||x==Cols-1||z==Rows-1)lo=0;
   // A shaft wall hides the perimeter far below the viewer. Always retain the crown.
   int begin=Max(0,Max(Min(h-2,lo),Min(h-3,FloorToInt((deckY-6)/.753f))));
   for(int y=begin;y<h;y++){
    int k=y*Cells+col;
    uint rand=Roll58(Owner58(col,y));
    int tone=d.stack[col][y]-'0';
    int off=y==h-1?SpillSlot(col,h):-1;
    V pos=off>=0?spill[off]+V.up*(deckY+Radius):BallPosition(col,y);
    int neighborCount=off>=0?0:FindOccluders(pos,col,x,z,y,h);
    Q rot=Angle58(rand);
    Color c=swatch[tone];c.a=.55f+.36f*Clamp01((y+2f)/Max(h,3))+.08f*(rand%5)/4f;
    if(y==0||off>=0){
     int shadow=pts.Count;
     for(int j=0;j<4;j++){
      float dx=j%2==0?-1:1,dz=j<2?-1:1;
      pts.Add(P(pos.x+dx*.592f,off<0?.014f:deckY+.024f,pos.z+dz*.592f));norm.Add(V.up);paintList.Add(Color.white);uv.Add(new Vector2(dx,dz-4));mapUV.Add(Vector2.zero);
     }
     ix.Add(shadow);ix.Add(shadow+2);ix.Add(shadow+1);ix.Add(shadow+1);ix.Add(shadow+2);ix.Add(shadow+3);
    }
    int start=pts.Count;
    float exposure=c.a;Vector2 lookup=MotionUV(col,y);
    for(int j=0;j<lv.Length;j++){
     V v=rot*lv[j];
     float dot=0;
     for(int b=0;b<neighborCount;b++){
      var o=nearSurface[b];float a=v.x*o.x+v.y*o.y+v.z*o.z;if(a>dot)dot=a;
     }
     float occ=Clamp01((dot-.62f)*2.63f);
     c.a=exposure*(1-.74f*occ*occ);
     pts.Add(pos+Radius*v);norm.Add(v);paintList.Add(c);uv.Add(lu[j]);mapUV.Add(lookup);
    }
    foreach(int t in lt)ix.Add(start+t);
    list.Add(new Orb{pos=pos,col=col,key=k,tone=tone});
   }
  }
  heap.Clear();
  if(pts.Count>0){heap.SetVertices(pts);heap.SetNormals(norm);heap.SetUVs(0,uv);heap.SetUVs(1,mapUV);heap.SetColors(paintList);heap.SetTriangles(ix,0);var bounds=heap.bounds;bounds.Expand(P(1.6f,4f,1.6f));heap.bounds=bounds;}
 }
 int Aim(Ray r){
  int best=-1;float dist=Reach;
  for(int i=0;i<exposed.Count;i++){
   V q=Visible(exposed[i])-r.origin;float t=V.Dot(q,r.direction);
   if(t<0||t>dist+Radius)continue;
   float s=Radius*Radius-(q.sqrMagnitude-t*t);
   if(s<0)continue;t-=Sqrt(s);
   if(t<dist){
    V hit=r.GetPoint(t);
    if(d.bottom>0&&hit.y+deckY<4*Deep63-.08f)continue;
    if(hit.y<0&&d.floor>0){
     V cross=r.GetPoint(-r.origin.y/r.direction.y);
     if(Abs(cross.x)>7.2f||Abs(cross.z-11)>7.2f)continue;
    }
    if(hit.y>3.73f&&d.floor<7){
     V cross=r.GetPoint((3.73f-r.origin.y)/r.direction.y);
     if(Abs(cross.x)>7.2f||Abs(cross.z-11)>7.2f)continue;
    }
    best=i;dist=t;
   }
  }
  return best;
 }
 void Pick(int id){
  if(id<0||id>=exposed.Count||pileDirty)return;
  if(d.bag.Count>=BagMax){Tell("カゴがいっぱい   開封台へ移動しよう");return;}
  int n=Min(Scoop,Min(BagMax-d.bag.Count,Piled));
  Orb pick=exposed[id];
  BeginFall50();
  V centre=Current58(pick.col,pick.key/Cells);int asked=0;pickTone68=Order68&&d.floor<=d.bottom&&pick.tone==d.orderTone68?pick.tone:-1;
  for(int j=0;j<n;j++){
   int col=pick.col,layer=pick.key/Cells;
   if(j>0)Near58(centre,out col,out layer);
   V start=Current58(col,layer)-V.up*deckY;
   int tone=d.stack[col][layer]-'0';
   IntoBag(start,tone,j,Angle58(Roll58(Owner58(col,layer))));d.bag.Add(tone);if(tone==d.orderTone68)asked++;
   Remove58(col,layer);
  }
  pickTone68=-1;if(trial)OrderTake68(asked);
  dirty=pileDirty=true;Play(pop,.55f);
  CollectBeat(n,exposed[id].pos);
  if(d.bag.Count>=BagMax)Tell("満杯！   開封台へ");
 }
}
