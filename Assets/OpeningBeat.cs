using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 Transform ribbons;
 AudioClip catchTwo,airPop,tableHit;
 float secondSlip;
 const float SecondStop=1.16f;
 AudioClip[] chink=new AudioClip[3];
 AudioClip CoinCascade(int tier){
  var samples=new float[28500];
  for(int n=0;n<2+tier*2;n++){
   float f=new float[]{1318.51f,1567.98f,1975.53f,2349.32f,2637.02f,3135.96f}[n];
   for(int i=n*3200;i<samples.Length;i++){
    float t=(i-n*3200)/44100f,a=2*PI*f*t;
    samples[i]+=.137f*(Sin(a)+.49f*Sin(a*2.43f)*Exp(-43*t)+.28f*Sin(a*.5f))*Exp(-19*t)*Min(1,t*4400);
   }
  }
  var sound=AudioClip.Create("Falling medals",samples.Length,1,44100,false);
  sound.SetData(samples,0);return sound;
 }
 void MakeOpeningBeat(){
  for(int j=0;j<3;j++)chink[j]=CoinCascade(j);
  ribbons=Group(stage,"Foil strips");
  string[] palette={"FFB51B","ED4458","FFE489","53D6C9","FFFAE7","F48638"};
  for(int i=0;i<48;i++)Box(ribbons,Paint(palette[i%6],.86f),0,0,0,.036f,.101f,.007f);
  ribbons.gameObject.SetActive(false);
  catchTwo=ShellSound(0);airPop=ShellSound(1);tableHit=ShellSound(2);
 }
 AudioClip ShellSound(int kind){
  int length=kind==1?13230:7938;
  float[] data=new float[length];float slow=0,mid=0;
  var rng=new System.Random(170+kind);
  for(int i=0;i<length;i++){
   float t=i/44100f;
   float n=(float)rng.NextDouble()*2-1;
   slow+=.073f*(n-slow);mid+=.38f*(n-mid);
   float Tone(float f,float fall)=>Sin(2*PI*f*t)*Exp(-fall*t);
   float sound=kind==0?
    .36f*Tone(931,47)+.21f*Tone(1785,63)+.42f*(n-mid)*Exp(-190*t)+.32f*Tone(331,55):
    kind==1?.51f*Sin(2*PI*(81*t+.84f*(1-Exp(-32*t))))*Exp(-18*t)+1.16f*slow*Exp(-21*t)+.22f*mid*Exp(-32*t):
    .31f*Tone(416,39)+.21f*Tone(732,52)+.14f*Tone(1264,51)+.49f*mid*Exp(-99*t);
   data[i]=Clamp(sound,-.96f,.96f)*Smooth(t/.001f)*Smooth((length-i)/800f);
  }
  AudioClip clip=AudioClip.Create("Shell "+kind,length,1,44100,false);clip.SetData(data,0);return clip;
 }
 void OpeningLight(float strain,float openTime,bool visible){
  float after=Max(0,openTime-.092f);
  bool special=visible&&(trial?memory63>=0:prizeCode!=4||d.tempo==10);
  float fade=1-Smooth((openTime-.46f)/.24f);
  float flare=Sin(PI*Clamp01(openTime/.176f));
  float beam=visible?Smooth(after/.105f)*fade:0;
  blur.SetVector("_Beat",new Vector4(strain*fade,.48f*flare,.57f*beam,after));
  blur.SetColor("_Glow",special?C("FFB53F"):C("FFE6AE"));
  bool active=visible&&after<.61f;
  ribbons.gameObject.SetActive(active);
  if(!active)return;
  for(int i=0;i<ribbons.childCount;i++){
   float t=after-.012f*(i%5);
   var bit=ribbons.GetChild(i);
   bool on=t>0&&i<(trial&&d.calm63?6:special&&!trial?48:laidOut>1?trial?40:18:trial?26:12);
   bit.gameObject.SetActive(on);if(!on)continue;
   float sign=i%2==0?1:-1;
   float u=Repeat(i*.61803f+.29f,1),v=Repeat(i*.387f+.47f,1);
   float x=sign*(.23f+(1-Exp(-t*5))*(.9f+u*1.96f));
   float y=.11f+t*(2.6f+v*5.25f)-10.4f*t*t;
   bit.localPosition=P(x,y,-.31f-.54f*u+.11f*Sin(17*t+i));
   bit.localEulerAngles=P(450*t+90*i,56*i+603*t,sign*(322*t+41*i));
   bit.localScale=P(.043f,.118f,.007f)*Smooth(t/.06f)*(1-Smooth((t-.36f)/.18f));
  }
 }
}
