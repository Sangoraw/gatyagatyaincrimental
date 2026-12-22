using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio {
 Transform[] pennants=new Transform[32];
 Transform windBell,iceCurtain;
 AudioSource chorus,tinkle;
 float breeze,nextRing=2;
 void OpeningRoof(){
  if(!d.finish)return;
  Show(Page.None);d.floor=7;BuildPile();RoofVisit(true);
  Play(grandChime,.56f);
 }
 void AugustSet(Transform p){
  Material enamel=Paint("F9E6B2",.2f,51),scarlet=Paint("CA3925",.18f,52),ocean=Paint("197997",.18f,52);
  Material[] dyes={scarlet,enamel,ocean,Paint("F0A539",.2f,51),Paint("428F71",.18f,51)};
  // Two strings with a clear opening in the direction of the wheel.
  for(int s=-1;s<=1;s+=2){
   var pole=P(s*10.4f,5.48f,-1.2f);
   Cyl(p,green,pole.x,2.74f,pole.z,.052f,5.48f);
   Cyl(p,timber,pole.x,.19f,pole.z,.205f,.38f);
   Ball(p,lemon,pole.x,5.49f,pole.z,.095f);
   V Point(float t)=>V.Lerp(pole,P(s*1.56f,5.15f,12),t)-V.up*(3.38f*t*(1-t));
   Cyl(p,green,s*1.56f,2.59f,12,.045f,5.18f);
   for(int i=0;i<16;i++){
    var a=Point(i/16f);var b=Point((i+1)/16f);
    var line=Box(p,jet,0,0,0,(b-a).magnitude,.018f,.018f);
    line.localPosition=(a+b)*.5f;line.localRotation=Quaternion.FromToRotation(V.right,(b-a).normalized);
    var pivot=Group(roofRoot,"Bunting",(a+b)*.5f);pivot.localRotation=line.localRotation;
    var flag=pennants[i+(s>0?16:0)]=Group(pivot,"Cotton");
    var cloth=Grid(5,8,(u,v)=>P((u-.5f)*.76f*(1-.985f*v),-.71f*v,.075f*v*Sin(7*u+v*4)));
    var dye=dyes[(i+(s+1))%5];dye.SetFloat("_Sides",0);Form(flag,cloth,dye,V.zero,V.one);
   }
  }
  var cart=Group(p,"Ice chest",P(-2.05f,0,4.26f));
  Shadow(cart,0,.018f,0,2.77f,1.6f);
  for(int k=-1;k<=1;k+=2)for(int j=-1;j<=1;j+=2)Cyl(cart,jet,k*.56f,.116f,j*.29f,.103f,.072f,true);
  Round(cart,enamel,0,.581f,0,1.46f,.89f,.85f,.074f);
  Round(cart,scarlet,0,.586f,-.407f,1.4f,.594f,.089f,.041f);
  Word(cart,"アイスキャンデー",P(0,.59f,-.46f),.142f);
  for(int j=-1;j<=1;j+=2){
   Box(cart,green,j*.351f,1.035f,0,.688f,.047f,.756f);
   Box(cart,cream,j*.351f,1.068f,-.232f,.232f,.038f,.043f);
  }
  
  
  iceCurtain=Group(roofRoot,"Shaved ice",P(-1.66f,2.033f,3.475f));
  iceCurtain.localScale=V.one*.74f;Box(iceCurtain,enamel,0,-.48f,0,.894f,.96f,.018f);
  Word(iceCurtain,"氷",P(0,-.401f,-.026f),.56f,"CC3021");
  for(int i=0;i<21;i++)Box(iceCurtain,ocean,(i-10)*.042f,-.813f+.043f*Sin(i*.87f),-.012f,.046f,.115f,.019f);
  for(int k=0;k<2;k++){
   float x=k==0?4.18f:-3.72f,z=k==0?6.89f:3.89f;
   Cyl(p,jet,x,2.255f,z,.006f,.255f);
   Ball(p,Paint("80D5DF",.8f,27,.62f),x,2.072f,z,.114f,.113f,.114f);
   Rim(p,ocean,.112f,0,.008f).localPosition=P(x,2.04f,z);
   var clapper=Group(roofRoot,"Summer bell",P(x,2.084f,z));
   Cyl(clapper,jet,0,-.11f,0,.005f,.215f);Ball(clapper,scarlet,0,-.104f,0,.029f);
   Box(clapper,k==0?ocean:scarlet,0,-.345f,0,.088f,.28f,.006f);
   Word(clapper,"八\n花",P(0,-.337f,-.006f),.059f);
   if(k==0)windBell=clapper;else secondBell=clapper;
  }
  for(int j=0;j<7;j++){
   float x=2.52f+.207f*(j-3),z=4.32f+.19f*Sin(22*j),h=1.18f+.257f*Sin(j*4);
   Cyl(p,leaf,x,(h+.45f)/2,z,.015f,h-.45f);
   for(int i=0;i<4;i++)Form(p,bead,leaf,P(x+.09f*Cos(i*3),.56f+i*.117f,z),P(.148f,.043f,.06f)).localEulerAngles=P(0,18*i,30*Cos(i*3));
   var face=Group(p,"Sunflower",P(x,h,z));face.localEulerAngles=P(15,j*19-45,j*33);
   for(int i=0;i<14;i++){
    float a=i*2*PI/14;
    Form(face,bead,Paint("FFBA21",.08f,49),P(.101f*Cos(a),.101f*Sin(a),0),P(.069f,.029f,.024f)).localEulerAngles=P(0,0,a*Rad2Deg);
   }
   Ball(face,Paint("623B1E",.12f,49),0,0,-.023f,.083f,.083f,.038f);
  }
 }
 Transform secondBell;
 void SummerSounds(){
  const int hz=24000;
  var random=new System.Random(828);
  float[] forest=new float[hz*18],bellWave=new float[hz*3];
  float phase=0,phase2=0,noise=0;
  for(int i=0;i<forest.Length;i++){
   float t=(float)i/hz;
   float raw=(float)random.NextDouble()*2-1;
   noise=.85f*noise+.15f*raw;
   float call=Repeat(t,6);
   float pulse=.5f+.5f*Cos(2*PI*1.36f*call);
   float env=SmoothStep(0,1,call*3)*Clamp01((5.42f-call)*1.6f)*(.33f+.67f*pulse);
   phase=Repeat(phase+2*PI*(3210+185*pulse+24*Sin(t*29)+420*raw)/hz,2*PI);
   phase2=Repeat(phase2+2*PI*(4580+80*Sin(t*9)+840*raw)/hz,2*PI);
   float cicada=Sin(phase)*env*(.58f+.42f*Sin(t*570))+.35f*Sin(phase2)*(.56f+.44f*Sin(t*429));
   float train=Max(0,1-Abs(t-11)*.33f);
   float crossing=Exp(-Repeat(t,.67f)*7)*(Sin(t*2*PI*739)+.42f*Sin(t*2*PI*1004));
   forest[i]=(.23f*cicada+.19f*noise+.045f*raw+train*(.105f*crossing+noise*.34f))*Clamp01(Min(t,18-t)*2);
   if(i<bellWave.Length)bellWave[i]=(.39f*Sin(2*PI*1756*t)+.238f*Sin(2*PI*1761*t)+.158f*Sin(2*PI*3596*t)*Exp(-4*t))*Exp(-2.29f*t)*Clamp01(t*500);
  }
  AudioSource Track(string id,float[] samples,bool loop){
   var a=gameObject.AddComponent<AudioSource>();a.clip=AudioClip.Create(id,samples.Length,1,hz,false);a.clip.SetData(samples,0);
   a.volume=0;a.loop=loop;a.playOnAwake=false;return a;
  }
  chorus=Track("Cicadas",forest,true);tinkle=Track("Glass",bellWave,false);
  if(!proof)chorus.Play();
 }
 void SummerTick(float dt){
  bool outdoors=d.rooftop&&menu==Page.None&&!paused;
  float air=muted||paused||menu!=Page.None||AtDesk?0:d.rooftop?.31f:d.floor==7?.039f:0;
  chorus.volume=MoveTowards(chorus.volume,air,dt*.42f);
  music.volume=MoveTowards(music.volume,d.music&&(!tour||!muted)?d.volume*(d.rooftop?.21f:1)*(1-.91f*Veil62):0,dt*.28f);
  tinkle.volume=outdoors&&!muted?.57f:0;
  if(!outdoors)return;
  breeze+=dt;
  float gust=Sin(breeze*2.3f)+.49f*Sin(breeze*4.1f);
  for(int i=0;i<pennants.Length;i++)pennants[i].localEulerAngles=P((i<16?1:-1)*(17+11*gust+8*Sin(breeze*4-i*.61f)),0,0);
  iceCurtain.localEulerAngles=P(-12-6*gust,0,0);
  windBell.localEulerAngles=P(8*gust,0,14*Sin(4*breeze));secondBell.localEulerAngles=P(11*gust,0,-13*Sin(4*breeze+.8f));
  float x=eye.x<0?-3.72f:4.18f,z=eye.x<0?3.89f:6.89f;
  float distance=Vector2.Distance(new Vector2(x,z),new Vector2(eye.x,eye.z));
  tinkle.volume*=Clamp01(4/(distance+1));
  tinkle.panStereo=Clamp(((x-eye.x)*Cos(yaw*Deg2Rad)-(z-eye.z)*Sin(yaw*Deg2Rad))/Max(1,distance),-.8f,.8f);
  nextRing-=dt;
  if(nextRing<=0){nextRing=4.9f+2*Sin(breeze*3.7f);tinkle.pitch=1+.041f*gust;if(!proof&&!muted)tinkle.Play();}
 }
}
