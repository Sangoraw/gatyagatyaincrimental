using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 // A slot changes owner when a ball drops. Its orientation and current world
 // position belong to the ball, not to the destination layer.
 readonly int[] owner58=new int[MotionWidth*MotionHeight];
 readonly bool[] shifted58=new bool[Parts];
 bool pending58;
 static readonly int[] steps58={-1,1,-Cols,Cols};
 static bool Inside58(int c)=>c%Cols>=17&&c%Cols<=32&&c/Cols>=12&&c/Cols<=27;
 static int Cell58(int n)=>(12+n/16)*Cols+17+n%16;
 int Owner58(int c,int y){
  int id=owner58[MotionKey(c,y)];
  return id==0?y*Cells+c:id-1;
 }
 static uint Roll58(int key){
  uint rand=(uint)(key*1619+983);rand^=rand<<13;rand^=rand>>17;rand^=rand<<5;
  return rand;
 }
 static Q Angle58(uint rand)=>Q.Euler((rand%101)-50f,(rand>>8)%140-70f,(rand>>14)%137-68f);
 V Current58(int c,int y)=>Rest50(c,y)+fallFrom[MotionKey(c,y)];
 void Copy58(int src,int sy,int dst,int dy,V target){
  int to=MotionKey(dst,dy);
  fallFrom[to]=Current58(src,sy)-target;
  owner58[to]=Owner58(src,sy)+1;
  shifted58[Patch(dst)]=true;
 }
 void Remove58(int c,int y){
  int top=d.heights[c]-1;
  int off=SpillSlot(c,top+1);
  if(off>=0){
   if(y==top)d.swept[d.floor]|=1<<off;
   else d.held58[d.floor]|=1<<off;
  }
  for(int j=y;j<top;j++){
   V pos=j+1==top&&off>=0?spill[off]+V.up*(deckY+Radius):BallPosition(c,j);
   Copy58(c,j+1,c,j,pos);
  }
  d.stack[c]=d.stack[c].Remove(y,1);d.heights[c]--;
  // Follow the vacancy uphill, never borrow from a remote peak. A spill
  // on the walkway is separate from the physical surface of the mound.
  while(off<0&&d.heights[c]>0){
   int h=d.heights[c],src=-1;
   float best=float.MaxValue;
   V dest=BallPosition(c,h);
   foreach(int adj in steps58){
    int n=c+adj;
    if(!Inside58(n)||d.heights[n]<h+2||SpillSlot(n,d.heights[n])>=0)continue;
    V from=Current58(n,d.heights[n]-1);
    if(from.y<=dest.y)continue;
    float sq=(from-dest).sqrMagnitude;
    if(sq<best){src=n;best=sq;}
   }
   if(src<0)break;
   int sy=d.heights[src]-1;
   Copy58(src,sy,c,h,dest);
   d.stack[c]+=d.stack[src][sy];d.heights[c]++;
   d.stack[src]=d.stack[src].Substring(0,sy);d.heights[src]--;
   c=src;
  }
  GateNotice58();
 }
 void Near58(V centre,out int col,out int layer){
  int chosenC=-1,chosenY=-1;float closest=float.MaxValue;
  for(int k=0;k<256;k++){
   int c=Cell58(k),n=d.heights[c];
   if(n==0)continue;
   V delta=Cell(c)-centre;
   if(Abs(delta.x)>Sqrt(closest)+2&&SpillSlot(c,n)<0)continue;
   int at=Clamp(RoundToInt((centre.y-Radius)/.753f),0,n-1);
   for(int j=Min(n-1,at+1);j>=Max(0,at-3);j--)Test(c,j);
   if(n-1>at+1)Test(c,n-1);
  }
  col=chosenC;layer=chosenY;
  void Test(int c,int j){
   float ds=(Current58(c,j)-centre).sqrMagnitude;if(pickTone68>=0&&d.stack[c][j]-'0'!=pickTone68)ds+=7;
   if(ds>=closest)return;
   closest=ds;chosenC=c;chosenY=j;
  }
 }
 // Use actual occupied columns. The initial height template is no longer
 // a valid index for a partially excavated pile.
 void Automatic58(){
  int start=Next(256),step=Next(128)*2+1,best=-1;
  for(int n=0;n<256;n++){
   int c=Cell58((start+step*n)%256);
   if(d.heights[c]>0&&(best<0||d.heights[c]>d.heights[best]))best=c;
  }
  int top=d.heights[best]-1;
  int off=SpillSlot(best,top+1);
  if(off>=0)d.swept[d.floor]|=1<<off;
  d.heights[best]=top;d.stack[best]=d.stack[best].Substring(0,top);
  
 }
 void Proof58(){
  StageTower(240,6);d.skill[2]=0;d.skill[1]=5;
  eye=P(-3.3f,1.64f,1.95f);titleClock=toastTime=0;
  foreach(var o in exposed){
   V p=Visible(o);
   if(p.z<4||p.z>6.5f||Abs(p.x-eye.x)>1.9f||p.y<.85f||p.y>2.35f||o.key/Cells+1>=d.heights[o.col])continue;
   Face(p);if(target==6&&exposed[pickId].key==o.key)break;
  }
  var before=new System.Collections.Generic.Dictionary<int,V>();
  var tones=new System.Collections.Generic.Dictionary<int,int>();
  int monitored=0,actions=0;
  string path=System.IO.Path.Combine(Folder,"Steady58");
  bool record=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-cabinet"||s=="-steady");
  if(record)System.IO.Directory.CreateDirectory(path);
  for(int frame=0;frame<165;frame++){
   Carry(1f/30);AnimatePick(1f/30);LookFor();toastTime-=1f/30;
   if(frame==21||frame==51||frame==56||frame==83||frame==112){
    if(frame==83)d.skill[2]=2;
    if(target==6){
     int nr=d.bag.Count;var selected=exposed[pickId];
     int key=Owner58(selected.col,selected.key/Cells);
     var oldAngle=Angle58(Roll58(key));int slot=cursorBall%catches.Length;
     Pick(pickId);BuildPile();LookFor();actions++;
     Check(d.bag.Count==nr+Scoop&&UnityEngine.Quaternion.Angle(oldAngle,catches[slot].shell.localRotation)<.1f,"carry maintains seam "+frame);
    }
   }
   foreach(var o in exposed){
    int key=Owner58(o.col,o.key/Cells);V at=Visible(o);
    if(before.TryGetValue(key,out var prior)){
     if(at.y>prior.y+.0002f||tones[key]!=o.tone)Check(false,"upward jump or changed colour "+frame+" / "+key+" "+prior+" -> "+at);
     monitored++;
    }
    before[key]=at;tones[key]=o.tone;
   }
   if(record){Capture();System.IO.File.WriteAllBytes(System.IO.Path.Combine(path,frame.ToString("D4")+".jpg"),capture.EncodeToJPG(94));}
  }
  Debug.Log("GRAVITY58 "+actions+" grabs "+monitored+" comparisons "+d.bag.Count+" collected");
  Check(actions>=2&&monitored>5000&&SoundSave(d),"stationary camera no upward warp");
  var clone=JsonUtility.FromJson<Ledger>(JsonUtility.ToJson(d));
  Check(SoundSave(clone)&&clone.natural58,"local pile survives save");
  d=clone;BuildPile();d.skill[5]=5;d.auto=true;lineClock=1;
  int remaining=Piled;TickLine(.01f);BuildPile();
  Check(Piled==remaining-1&&SoundSave(d),"auto follows excavated pile");
 }
}