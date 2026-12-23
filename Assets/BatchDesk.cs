using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class PeelStudio {
 // The centre capsule remains the handle for the whole opening operation.
 sealed class SideCup {
  public Transform pivot,spin,top,bottom,seal,strip,fold,loot;
  public Material tint,inside;
  public int code=-1;
  public bool sounded;
 }
 readonly SideCup[] cups=new SideCup[10];
 readonly int[] results=new int[11];
 readonly int[] prizeDye=new int[11];
 void MedalTint(Transform med,int dye){
  foreach(Transform piece in med)if(piece.name=="Enamel")piece.GetComponent<MeshRenderer>().sharedMaterial=Paint(dyes[dye],.68f);
 }
 int laidOut,featured;
 AudioClip chute;
 SideCup NewCup(){
  var c=new SideCup();
  c.pivot=Group(transform,"Batch cup");
  c.spin=Group(c.pivot,"Turn");
  c.top=Instantiate(lid,c.spin,false);
  c.bottom=Instantiate(baseShell,c.spin,false);
  c.bottom.Find("Insert").gameObject.SetActive(false);
  c.tint=new Material(selectedPlastic);c.inside=new Material(selectedInside);
  foreach(var mr in c.bottom.GetComponentsInChildren<MeshRenderer>(true))
   if(mr.sharedMaterial==selectedPlastic)mr.sharedMaterial=c.tint;else if(mr.sharedMaterial==selectedInside)mr.sharedMaterial=c.inside;
  c.seal=Instantiate(band,c.pivot,false);c.strip=Instantiate(loose,c.pivot,false);
  c.fold=Instantiate(tab,c.pivot,false);
  return c;
 }
 void SetBatch(){
  laidOut=d.pending>0?1:Min(Batch,d.bag.Count);
  for(int i=0;i<cups.Length;i++){
   if(i+1>=laidOut){if(cups[i]!=null)cups[i].pivot.gameObject.SetActive(false);continue;}
   var c=cups[i]??(cups[i]=NewCup());
   c.tint.SetColor("_Tint",C(colors[d.bag[i+1]]));c.inside.SetColor("_Tint",C(colors[d.bag[i+1]])*.59f+Color.black*.41f);c.sounded=false;
   if(c.loot)c.loot.gameObject.SetActive(false);
  }
 }
 void SidePrizes(){
  if(laidOut<=1)return;
  for(int i=1;i<laidOut;i++){
   var c=cups[i-1];
   int code=results[i==featured?0:i];
   if(c.code==code){if(code==4)MedalTint(c.loot,prizeDye[i==featured?0:i]);continue;}
   if(c.loot){c.loot.gameObject.SetActive(false);Destroy(c.loot.gameObject);}
   c.code=code;c.loot=Instantiate(toys[ChooseVariant(code)],c.pivot,false);if(code==4)MedalTint(c.loot,prizeDye[i==featured?0:i]);
   c.loot.gameObject.SetActive(false);
  }
 }
 static void MirrorStrip(Transform dst,Transform src){
  dst.localPosition=src.localPosition;dst.localRotation=src.localRotation;
  dst.gameObject.SetActive(src.gameObject.activeSelf);
 }
 void BatchPose(){
  if(laidOut<=1)return;
  float t=prize<0?-1:age-Unlatch-ReleaseDelay,t0=t;
  float join=trial?0:Smooth((t-.455f)/.163f);
  bool pair=laidOut==2;
  float main=pair?.73f:laidOut<=5?.69f:.60f;
  float fit=Min(1,cam.aspect/1.56f);
  float k=Lerp(main*fit,1,join);
  if(t>0){
   // Keep the main lid over its own cup instead of covering another prize.
   var v=lid.localPosition;
   float up=Smooth((t-.025f)/.24f)*(1-join);
   var bottom=baseShell.localPosition;bottom.x*=1-.9f*up;baseShell.localPosition=bottom;
   lid.localPosition=P(v.x*(1-.91f*up),v.y+.92f*up,v.z+.46f*up);
   lid.localRotation=Q.Slerp(lid.localRotation,Q.Euler(-34,0,-21),up);
  }
  stage.localScale=V.one*k;
  stage.localPosition=V.Lerp(P(pair?-.95f*fit:0,.05f,0)+stage.localPosition*k,stage.localPosition,join);
  if(trial&&prize>=0)t=Side63;
  for(int i=1;i<laidOut;i++){
   var c=cups[i-1];
   c.pivot.gameObject.SetActive(join<1);
   if(join>=1)continue;
   int side=pair?1:i%2==1?-1:1;
   int n=pair?1:(laidOut-1+(side<0?1:0))/2,slot=(i-1)/2;
   int cols=n>2?2:1;
   float size=(pair?.73f:n==1?.56f:n==2?.46f:n==5?.305f:.36f)*fit;
   float x=pair?.95f*fit:side*((n>2?1.14f:1.53f)*fit+(slot%cols)*size*2.19f);
   float y=(n==1?0:slot/cols==0?1:-1)*size*1.23f+.16f;
   if(n==3&&slot==2)x+=side*size;
   if(n==5)y=(1-slot/2)*size*2.48f+.11f;
   float delay=trial?at63[i]:(i-1)*.015f,local=t-delay;
   float foldBack=n==1?0:Smooth((local-.06f)/.13f);
   float clipBounce=Sin(PI*Clamp01(local/.167f));
   float popOut=1-Pow(1-Clamp01(local/.118f),2);
   float fall=Smooth((local-.08f)/.19f);
   float squeeze=prize<0?0:Smooth((trial?wait63:age-Unlatch)/ReleaseDelay)*(1-popOut);
   c.pivot.localPosition=V.Lerp(P(x,y,.04f),P(0,.08f,-.35f),join);
   c.pivot.localScale=V.one*(size*(1-join));
   c.pivot.localRotation=Q.Euler(0,0,side*(3+4*Sin(i*7f)));
   c.spin.localRotation=body.localRotation;
   MirrorStrip(c.seal,band);MirrorStrip(c.fold,tab);MirrorStrip(c.strip,loose);
   c.top.localScale=lid.localScale*(1-.42f*foldBack);
   c.bottom.localScale=baseShell.localScale*(1-.34f*foldBack);
   if(local<0){
    c.top.localPosition=t<0?lid.localPosition:P(0,.03f*squeeze,0);c.top.localRotation=t<0?lid.localRotation:Q.identity;
    c.bottom.localPosition=t<0?baseShell.localPosition:V.zero;c.bottom.localRotation=t<0?baseShell.localRotation:Q.identity;
   }else{
    c.top.localPosition=P(side*(.34f*popOut+.14f*clipBounce),.035f*squeeze+.89f*popOut-.28f*fall+.095f*clipBounce,.46f*foldBack);
    c.top.localRotation=Q.Euler(-21*popOut,0,side*(26*popOut+40*fall));
    c.bottom.localPosition=P(-side*.1f*popOut,-.47f*popOut-.09f*clipBounce,.26f*foldBack);
    c.bottom.localRotation=Q.Euler(-15*popOut,0,-side*12*popOut);
    if(!trial&&local>=0&&!c.sounded){c.sounded=true;Play(i%2==1?pop:tap,.38f/Sqrt(laidOut));}
   }
   if(trial||!c.loot)continue;
   bool show=local>.078f;
   c.loot.gameObject.SetActive(show);
   if(!show)continue;
   float jump=Smooth((local-.078f)/.132f);
   c.loot.localPosition=P(0,.06f+.36f*Sin(jump*PI),-.33f-jump*.86f);
   c.loot.localScale=V.one*((1.34f+.12f*Sin(PI*jump))*jump);
   c.loot.localRotation=Q.Euler(0,c.code==4?360*Smooth((local-.078f)/.098f):side*13,0);
  }
 }
 // Delay only the displayed balance. The transaction itself is atomic.
 int previousSlots;
 float basketGlow;
 void DrawBasket(){
  int slots=Max(BagMax,ShownBag);
  int rows=slots<=8?1:slots<=26?2:3;
  int cols=(slots+rows-1)/rows;
  float step=Min(26,208f/cols),r=Min(step*.39f,rows==1?10:6);
  float top=H-39-(rows-1)*7;
  for(int i=0;i<slots;i++){
   float x=46+(i%cols)*step,y=top+(i/cols)*14;
   bool filled=i<ShownBag;
   float glint=i>=previousSlots?Clamp01((basketGlow-.04f*(i-previousSlots))/.32f):0;
   if(glint>0)Pad(x-r-2,y-r-2,2*r+4,2*r+4,Sun,glint,12);
   Pad(x-r,y-r,r*2,r*2,filled?colors[ShownColor(i)]:"514E63",1,12);
   if(i==0&&filled)Pad(x-r-2,y-r-2,2*r+4,2*r+4,Sun,1,12);
   if(i==0&&filled)Pad(x-r,y-r,r*2,r*2,colors[ShownColor(0)],1,12);
   if(filled){
    Pad(x-r*.86f,y-r*.83f,r*1.72f,r*.85f,"FFEED2",1,9);
    Pad(x-r*.45f,y-r*.67f,r*.5f,r*.27f,Paper,1,3);
   }
  }
 }
 long ShownCoins=>trial?Shown63:AtDesk&&prize>=0&&earn>0?System.Math.Max(0L,d.coins-RoundToInt(earn*(1-Smooth((age-Unlatch-ReleaseDelay-.24f)/.42f)))):d.coins;
 AudioClip ChuteKnock(){
  var b=new float[13230];var random=new System.Random(282);
  for(int i=0;i<b.Length;i++){
   float t=i/44100f;
   for(int j=0;j<3;j++){
    float u=t-(j==0?0:j==1?.056f:.139f);if(u<0)continue;
    b[i]+=(.62f-.13f*j)*(.43f*Sin(2*PI*(271+55*j)*u)+.26f*Sin(2*PI*(1033+74*j)*u)+.4f*((float)random.NextDouble()*2-1))*Exp(-39*u);
   }
  }
  var clip=AudioClip.Create("Hollow return",b.Length,1,44100,false);clip.SetData(b,0);return clip;
 }
}
