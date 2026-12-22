using UnityEngine;
using System.IO;
using static UnityEngine.Mathf;

public partial class PeelStudio {
 const int SoundHz=22050;
 const float BridgePeriod=236f/12, BloomPeriod=4.5f, BoomLag=.32f;
 readonly AudioSource[] townTracks=new AudioSource[5];
 readonly float[][] soundBeds=new float[5][];
 static float Gate43(float t,float len,float fade)=>Clamp01(Min(t,len-t)/fade);
 static float SoundGain(int layer,int era){
  switch(layer){
   case 0:return .64f;
   case 1:return era==6?.57f:0;
   case 2:return era==4?.43f:0;
   case 3:return era==4?.82f:0;
   default:return era==5?.33f:0;
  }
 }
 float GlassGain(float x,bool roof)=>roof?.63f:.75f*Smooth(Clamp01((-x-4)/12));
 void CreateTownSound(){
  var random=new System.Random(4317);
  float White()=>2*(float)random.NextDouble()-1;
  string[] ids={"Rail joints","Rain on the bypass","Bon drums","Firework echo","Summer bank"};
  float[] lengths={BridgePeriod,8,8,BloomPeriod,8};
  for(int layer=0;layer<5;layer++){
   float len=lengths[layer];
   float[] pcm=soundBeds[layer]=new float[RoundToInt(len*SoundHz)];
   float bass=0,dust=0,air=0,ring=0;
   for(int i=0;i<pcm.Length;i++){
    float t=i/(float)SoundHz,n=White(),sample=0;
    bass+=.019f*(n-bass);dust+=.21f*(n-dust);air+=.07f*(n-air);
    if(layer==0){
     float offset=Repeat(t-.25f+len*.5f,len)-len*.5f;
     float near=Exp(-.103f*offset*offset);
     float axle=Repeat(offset+.12f,.52f);
     float hit=Exp(-axle*41)+.82f*Exp(-Repeat(axle-.113f,.52f)*41);
     sample=near*(.46f*bass+.16f*air+.035f*dust+.022f*Sin(2*PI*(103*offset-.68f*offset*offset))
      +hit*(.37f*air+.14f*Sin(2*PI*128*axle)+.06f*Sin(2*PI*461*axle)));
    }else if(layer==1){
     float pass=Exp(-1.4f*Pow(t-1.15f,2))+Exp(-.85f*Pow(t-5.6f,2));
     if(White()>.993f)ring=.28f*White();
     ring*=.982f;
     sample=.094f*(dust-air)+.024f*n+.17f*bass+pass*(.22f*air+.08f*dust)+ring*Sin(2*PI*1620*t);
    }else if(layer==2){
     float beat=Repeat(t,.5f),hand=Repeat(t+.19f,1);
     float knock=(FloorToInt(t*2)%4==3?.33f:1)*Exp(-13*beat);
     sample=.22f*knock*(Sin(2*PI*83*beat+2.8f*(1-Exp(-50*beat)))+.49f*Sin(2*PI*167*beat)+.63f*air)
       +.089f*Exp(-hand*23)*(Sin(2*PI*312*hand)+.7f*dust)+.08f*bass;
     if(Repeat(t,2)<.05f)sample+=.16f*dust*Exp(-Repeat(t,2)*65);
    }else if(layer==3){
     // The launch is at -1.5 s and the bloom is at -0.5 s in the visual clock.
     float a=Repeat(t+.5f-BoomLag,len);
     if(a<2.7f){
      float shock=Min(1,a*250)*Exp(-4.9f*a);
      sample=shock*(.37f*Sin(2*PI*54*a+4.6f*(1-Exp(-60*a)))+1.18f*air+.39f*dust)
       +Min(1,a*45)*Exp(-2.15f*a)*(.93f*bass+.23f*air);
      if(a>.15f&&a<1.36f&&White()>.9983f)ring=White()*.36f*(1.4f-a);
      ring*=.986f;sample+=ring*dust;
     }
    }else{
     float pulse=.45f+.22f*Sin(2*PI*.5f*t)+.19f*Sin(2*PI*1.5f*t);
     sample=.18f*air+.06f*dust+.06f*bass+pulse*.041f*Sin(2*PI*3260*t+4*Sin(2*PI*38*t));
    }
    pcm[i]=Clamp(sample*(layer==0||layer==3?1:Gate43(t,len,.12f)),-.93f,.93f);
   }
   var aSource=townTracks[layer]=gameObject.AddComponent<AudioSource>();
   aSource.playOnAwake=false;aSource.loop=true;aSource.volume=0;
   aSource.clip=AudioClip.Create(ids[layer],pcm.Length,1,SoundHz,false);
   aSource.clip.SetData(pcm,0);
  }
 }
 void ListenToTown(float dt){
  float gain=GlassGain(eye.x,d.rooftop);
  for(int i=0;i<townTracks.Length;i++){
   var src=townTracks[i];
   float desired=muted||paused||menu!=Page.None||AtDesk?0:gain*SoundGain(i,weather62)*(1-Veil62);
   src.volume=muted||paused?0:MoveTowards(src.volume,desired,dt*1.65f);
   if(src.volume<=0){if(src.isPlaying)src.Stop();continue;}
   int frames=src.clip.samples;
   int pos=FloorToInt(Repeat(townTime*SoundHz,frames));
   int skew=Abs(src.timeSamples-pos);
   if(!src.isPlaying||Min(skew,frames-skew)>SoundHz*.125f)src.timeSamples=pos;
   if(!src.isPlaying)src.Play();
   src.panStereo=i==0?.54f*Clamp(localExpress.localPosition.x/44,-1,1):0;
  }
 }
 void TownAudioProof(int f){
  Check(GlassGain(-16,false)>GlassGain(-10,false)&&GlassGain(0,false)==0&&SoundGain(3,f)==(f==4?.82f:0),"window gain "+f);
  if(f<4||f>6)return;
  using(var stream=new BinaryWriter(File.Create(Path.Combine(Folder,"street43-"+f+".f32")))){
   float high=0;
   for(int k=0;k<5*SoundHz;k++){
    float s=k/(float)SoundHz,t=s-1.7f;
    float pan=.54f*Clamp((12*t-3)/44,-1,1);
    float left=0,right=0;
    for(int layer=0;layer<5;layer++){
     var pcm=soundBeds[layer];
     int j=(k-RoundToInt(1.7f*SoundHz)+pcm.Length)%pcm.Length;
     float value=pcm[j]*GlassGain(-16.06f,false)*SoundGain(layer,f)*Gate43(s,5,.09f);
     left+=value*(layer==0?Sqrt(1-pan):1);
     right+=value*(layer==0?Sqrt(1+pan):1);
    }
    high=Max(high,Max(Abs(left),Abs(right)));stream.Write(left);stream.Write(right);
   }
   Check(high>.02f&&high<1,"street audio range "+f);
  }
 }
 AudioClip FastLatch(){
  const int rate=44100;
  var data=new float[RoundToInt(.063f*rate)];
  var rng=new System.Random(437);
  for(int i=0;i<data.Length;i++){
   float t=i/(float)rate;
   float u=t<.024f?t:t<.044f?t-.024f:t-.044f;
   float wave=2*PI*(245+2650*t)*u;
   data[i]=(.41f*Sin(wave)+.18f*Sin(2.07f*wave)+.18f*((float)rng.NextDouble()*2-1))*Min(1,u*1700)*Exp(-104*u)*Gate43(t,.063f,.002f);
  }
  var clip=AudioClip.Create("Three plastic stops",data.Length,1,rate,false);clip.SetData(data,0);return clip;
 }
 AudioClip swiftLatch;
}