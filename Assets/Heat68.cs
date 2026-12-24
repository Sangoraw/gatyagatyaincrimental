using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// What makes the heart beat at the great machine, without touching how often it pays:
//  - a ball that reaches the third bowl says how hot it is (three colours; gold is seldom wrong)
//  - a ball that has fallen into the wrong hole may come back up
//  - after a jackpot there is a while in which far more balls get through, so that one can follow another
//  - the machine says aloud when its own weight has tipped it another step
public partial class PeelStudio {
 int Fuku68=>Core63(1)>0?Bingo69?4:5:3;                                   // so many balls may try the third bowl while the good time lasts
 bool Fever68=>d.fuku68>0;
 float Pass68(int k)=>Fever68?.35f:Depth68==7?.25f:Depth68==6?.20f:Depth68==5?.17f:.155f;   // more balls on the way down, so fewer of a hundred get through
 int Dry68=>Depth68==7?26:Depth68==6?44:Depth68==5?64:80;
 // somebody who takes it slowly sends fewer balls: from six and a half minutes after the last jackpot the old machine tips by itself, too
 float Wait68=>Max(0,d.play63-d.lastWin68);
 // what the machine asks for and pays goes with how far down the lights have come, not with where one stands; how much it holds is
 // settled when it was last emptied, so that a tilt once earned is not lost on the stairs
 int Depth68=>Clamp(d.bottom,Last63,7);
 int CapAt68=>Depth68==7?300:Depth68==6?1000:Depth68==5?1350:1550;
 int Full68=>RoundToInt((d.jackpots63==0?75:d.cap68>0?d.cap68:CapAt68)*Lerp(1,.22f,(Wait68-(Bingo69?290:390))/(Bingo69?300:330)));
 float tiltSaid68=-1;
 int SwampSeen68(int balls)=>RoundToInt(balls*Min(1f,(float)SwampMax/SwampFull63));
 static readonly string[] heatInk68={"15524C","B3160E","C98A12"};
 int callHeat68;Material aura68;Transform auraForm68;
 int Heat68(bool win){float r=R63;return win?r<.50f?2:r<.85f?1:0:r<.05f?2:r<.30f?1:0;}
 string Third68(int heat,int pay)=>(heat==2?"激アツ！！　三段目　＋":heat==1?"あつい！　三段目　＋":"三段目！　＋")+Coin68(pay);
 void Tip68(float was){ // the weight has gone up by one ball
  float now=Tilt63;if(tiltSaid68>=0)was=Min(was,tiltSaid68);tiltSaid68=now;if(jackpot63>=0||Fever68)return;
  if(was<1&&now>=1){Call63("台が傾ききった！　次は必ず入る",3);callHeat68=2;Voice63("creak",.62f,.85f);swampKick=5;if(menu==Page.None&&!AtDesk)Tell("屋上の台が傾ききった！　次に三段目へ行けば、必ず入る");}
  else if(was<.7f&&now>=.7f){Call63("台が大きく傾いた",2);Voice63("creak",.55f,1);swampKick=4;}
  else if(was<Lean63Start&&now>=Lean63Start){Call63("台が傾きはじめた",2);Voice63("creak",.48f,1.15f);swampKick=3;}
 }
 void FeverStart68(){d.chain68=feverTry68?d.chain68+1:1;feverTry68=false;d.fuku68=Fuku68;d.lastWin68=d.play63;tiltSaid68=0;}
 bool feverTry68;
 void FeverBall68(){feverTry68=d.fuku68>0;if(feverTry68)d.fuku68--;}
 void FeverLost68(){if(feverTry68&&d.fuku68==0)Call63(d.chain68>1?"福タイム　おわり　　"+d.chain68+" 連でした":"福タイム　おわり",2);feverTry68=false;}
 // out of the wrong hole: a while of nothing, a rattle, up in an arch, and into the right one
 V Back68(Roll63 b,out bool sunk){
  float s=Clamp01(b.u);V from=BowlPoint(2,HoleRing(2),HoleAngle(2,b.hole),0),to=BowlPoint(2,HoleRing(2),0,0);sunk=s<.46f||s>.93f;
  if(s<.46f)return from+V.down*(1.1f-.28f*Smooth((s-.26f)/.20f)*Abs(Sin(s*70)));
  float u=(s-.46f)/.54f,up=Sin(PI*Min(1,u*1.02f));return V.Lerp(from,to,Smooth(u))+P(0,2.1f*up+BallR*(1-u)-1.0f*Pow(Clamp01((u-.88f)/.12f),2),-1.3f*up);
 }
 // the heart, while the ball hangs on the edge; and the march of the time service, which fades with it
 AudioSource beat68,march68;bool rushMusic68=>march68&&march68.clip&&march68.isPlaying;
 void Pulse68(){
  if(!beat68){beat68=gameObject.AddComponent<AudioSource>();march68=gameObject.AddComponent<AudioSource>();foreach(var a in new[]{beat68,march68}){a.spatialBlend=0;a.playOnAwake=false;}beat68.loop=true;beat68.clip=Clip63("doki");march68.clip=Clip63("rush");}
  bool tense=star63!=null&&star63.on&&star63.bowl==2&&star63.hope&&star63.phase==3&&star63.u>.30f&&jackpot63<0&&!paused&&!muted;float near=d.rooftop||WatchBig63?1:Pip63?.75f:relayNear63*.7f;
  beat68.volume=MoveTowards(beat68.volume,tense?.55f*near*Loud63:0,Time.deltaTime*3);if(tense&&!beat68.isPlaying&&beat68.clip)beat68.Play();else if(beat68.volume<=0&&beat68.isPlaying)beat68.Stop();if(star63!=null)beat68.pitch=1+.35f*star63.u;
  bool go=rush67&&!paused&&!muted&&d.music;march68.volume=MoveTowards(march68.volume,go?(.50f+.35f*RushHeat67)*d.volume/.6f*1.2f:0,Time.deltaTime*(go?4:1.6f));if(go&&!march68.isPlaying&&march68.clip){march68.time=0;march68.Play();}else if(march68.volume<=0&&march68.isPlaying&&!go)march68.Stop();
 }
 void Aura68(){ // a ring of light behind the ball that everybody is watching
  if(!auraForm68){aura68=new Material(Paint("FFD54A",0,4,.7f));aura68.SetFloat("_Sides",0);auraForm68=Form(numaBody,rays63[0].GetComponent<MeshFilter>().sharedMesh,aura68,V.zero,V.one,"Heat");auraForm68.gameObject.layer=11;}
  bool on=star63!=null&&star63.on&&star63.bowl==2&&star63.heat>0&&(star63.phase==3||star63.phase==6)&&jackpot63<0;if(auraForm68.gameObject.activeSelf!=on)auraForm68.gameObject.SetActive(on);if(!on)return;
  float beat=.5f+.5f*Sin(Time.time*(star63.heat==2?16:9));auraForm68.localPosition=star63.t.localPosition+P(0,.05f,.10f);auraForm68.rotation=Quaternion.LookRotation(auraForm68.position-numaBody.TransformPoint(shotAt63));auraForm68.Rotate(0,0,Time.time*70,Space.Self);auraForm68.localScale=V.one*(star63.heat==2?1.5f:1.05f)*(1+.18f*beat);
  var c=C(star63.heat==2?"FFD23A":"FF5A3C");c.a=(star63.heat==2?.62f:.42f)*(.65f+.35f*beat);aura68.SetColor("_Tint",c);
 }
 void Fever68Hud(){ // under the prize on the big picture
  if(!Fever68||jackpot63>=0&&jackpot63<8)return;float b=.5f+.5f*Sin(Time.time*9);Pad(0,146,W,46,b>.5f?"C4281C":"A81E14",.94f,0);Pad(0,143,W,3,"FFD54A",1,0);Pad(0,192,W,3,"FFD54A",1,0);
  Txt((Bingo69?"福タイム　　リーチから始まる　あと ":"福タイム　　三段目のチャンス　あと ")+d.fuku68+" 回"+(d.chain68>1?"　　ただいま "+d.chain68+" 連！":""),0,146,W,46,24,"FFF0B8");
 }
}
