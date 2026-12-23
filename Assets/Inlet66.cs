using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// Where the empties go in: a capsule the size of a washtub. Its red lid is worked by a crank, up and down, up and down; its lower
// half is a clear funnel, and what falls in runs round and round down the glass before it drops into the tank. Thrown while the
// lid is up it goes straight in; thrown while it is down it knocks on the lid, hops, and goes in all the same.
public partial class PeelStudio {
 const float RimY=2.36f,BowlR=.42f,ThroatR=.10f,BowlH=.42f,LidR=.445f,LidDome=.30f,LidBeat=1.30f,LidUp=.36f,Lever=.20f,PinR=.0745f,RodLen=.30f,HingeX=.43f,WheelX=.585f;
 Transform bowl66,lid66,wheel66,rod66,lever66;Material lamp66;float crank66,crankV66,shake66,swirl66;
 readonly Transform[] puff66=new Transform[8];readonly float[] puffAge66=new float[8];readonly V[] puffGo66=new V[8];Material puffInk66;float guru66=9;
 static readonly V Whistle66=P(-.43f,2.10f,-.13f);
 // height of the glass at a distance from its middle: nearly level at the rim, steep at the throat
 static float BowlY(float r){r=Clamp(r,ThroatR,BowlR);return RimY-BowlH*(ThroatR/r-ThroatR/BowlR)/(1-ThroatR/BowlR);}
 static V InBowl66(float r,float angle)=>Ring64(HeadA,HeadR)+P(r*Sin(angle),BowlY(r)+.075f,-r*Cos(angle));
 V In66(V local)=>Ring64(HeadA,HeadR)+Quaternion.Euler(0,-14,0)*local;
 // how far the lid is up, 0 to 1, for a place of the crank
 static float LidAt66(float crank)=>(1-Cos(crank))*.5f;float Lid66=>LidAt66(crank66);
 float LidDegrees66(float crank)=>Asin(Clamp((.021f+PinR*(1-Cos(crank)))/Lever,-1,1))*Rad2Deg;
 bool Ready66=>LidAt66(crank66+crankV66*.42f)>LidUp;   // thrown now, it arrives while the lid is up
 // the way down the glass, u from 0 to 1, for one that comes in at angle a
 V Swirl66(float u,float a){float r=Lerp(BowlR-.075f,.03f,Pow(u,1.25f));return InBowl66(r,a+2*PI*(1.15f*u+1.65f*Pow(u,2.6f)));}

 void Inlet66Make(){
  Material red=red64,gold=gold64,cream=cream64,ink=Own64("2A2230",.4f);
  bowl66=Group(rig64,"Inlet",Ring64(HeadA,HeadR));bowl66.localEulerAngles=P(0,-14,0);
  // the glass and its brass
  V Glass(float u,float v){float r=Lerp(ThroatR-.01f,BowlR,Pow(v,1.35f));return P(r*Sin(2*PI*u),BowlY(r),-r*Cos(2*PI*u));}
  Form(bowl66,Grid(48,16,Glass),glass64,V.zero,V.one);Form(bowl66,Grid(48,16,Glass,true),glass64,V.zero,V.one);
  Rim(bowl66,gold,BowlR+.006f,0,.022f).localPosition=P(0,RimY,0);Rim(bowl66,gold,ThroatR+.012f,0,.018f).localPosition=P(0,RimY-BowlH+.004f,0);
  Tube64(bowl66,gold,v=>{float r=Lerp(BowlR,ThroatR,Pow(v,.75f)),a=2*PI*2.6f*v;return P(r*Sin(a),BowlY(r)-.004f,-r*Cos(a));},120,.0075f,V.up);
  for(int i=0;i<4;i++){float a=(45+90*i)*Deg2Rad;V low=P(.215f*Sin(a),1.92f,-.215f*Cos(a)),high=P((BowlR+.01f)*Sin(a),RimY-.012f,-(BowlR+.01f)*Cos(a));Tube64(bowl66,gold,v=>V.Lerp(low,high,v)+P(Sin(a),0,-Cos(a))*(.055f*Sin(PI*v)),14,.0115f,V.up);}
  // the lid and the lever that lifts it
  lid66=Group(bowl66,"Lid",P(HingeX,RimY+.012f,0));var l=Group(lid66,"Lid parts",P(-HingeX,0,0));
  Form(l,Shell64(1,false),red,V.zero,P(LidR,LidDome,LidR));Form(l,Shell64(1,true),cream,V.zero,P(LidR*.95f,LidDome*.93f,LidR*.95f));Rim(l,gold,LidR-.006f,0,.020f);
  for(int i=0;i<3;i++){float a=i*60*Deg2Rad;Form(l,Grid(24,2,(u,v)=>{float b=PI*u,w=(v-.5f)*.055f;V at=P(Cos(b)*Sin(a),0,Cos(b)*Cos(a))*LidR*1.006f+V.up*Sin(b)*LidDome*1.012f;return at+P(Cos(a),0,-Sin(a))*w;}),cream,V.zero,V.one);Form(l,Grid(24,2,(u,v)=>{float b=PI*u,w=(v-.5f)*.055f;V at=P(Cos(b)*Sin(a),0,Cos(b)*Cos(a))*LidR*1.006f+V.up*Sin(b)*LidDome*1.012f;return at+P(Cos(a),0,-Sin(a))*w;},true),cream,V.zero,V.one);}
  Cyl(l,gold,0,LidDome+.004f,0,.060f,.018f);Ball(l,gold,0,LidDome+.045f,0,.044f);
  Cyl(bowl66,gold,HingeX,RimY+.012f,-.13f,.020f,.44f,true);for(int s=-1;s<=1;s+=2)Ball(bowl66,gold,HingeX,RimY+.012f,-.13f+s*.215f,.028f);
  lever66=Group(bowl66,"Lever",P(HingeX,RimY+.012f,-.30f));Box(lever66,red,Lever/2,0,0,Lever+.03f,.034f,.022f);Ball(lever66,gold,Lever,0,-.012f,.024f,.024f,.016f);
  // the wheel that turns, on its bracket
  float wy=RimY+.012f-.021f-RodLen-PinR;Tube64(bowl66,red,v=>V.Lerp(P(.24f,1.93f,-.06f),P(WheelX,wy,-.20f),v)+V.down*.07f*Sin(PI*v),16,.021f,V.up);Cyl(bowl66,gold,WheelX,wy,-.25f,.026f,.13f,true);
  wheel66=Group(bowl66,"Wheel",P(WheelX,wy,-.285f));Cyl(wheel66,red,0,0,0,.132f,.026f,true);Cyl(wheel66,cream,0,0,-.004f,.112f,.026f,true);for(int i=0;i<6;i++){float a=i*PI/3;Cyl(wheel66,i%2==0?red:gold,.076f*Sin(a),.076f*Cos(a),-.008f,.025f,.026f,true);}Cyl(wheel66,gold,0,0,-.010f,.030f,.030f,true);for(int i=0;i<14;i++){float a=i*2*PI/14;Box(wheel66,red,.139f*Sin(a),.139f*Cos(a),0,.026f,.022f,.026f).localEulerAngles=P(0,0,-a*Rad2Deg);}Ball(wheel66,ink,0,PinR,-.024f,.018f,.018f,.014f);
  rod66=Group(bowl66,"Rod");Box(rod66,gold,0,0,0,.020f,1,.012f);
  // the lamp that says when, and the whistle
  lamp66=new Material(Paint("FF4A32",0,3));Cyl(bowl66,gold,0,RimY-.045f,-BowlR-.022f,.040f,.03f,true);Ball(bowl66,lamp66,0,RimY-.045f,-BowlR-.040f,.034f,.034f,.022f);
  {var w=Group(bowl66,"Whistle",Whistle66);Tube64(w,gold,v=>V.Lerp(P(.24f,-.17f,.06f),P(0,-.08f,0),v)+V.down*.05f*Sin(PI*v),10,.012f,V.forward);Cyl(w,gold,0,-.045f,0,.034f,.08f);Cyl(w,ink,0,.004f,0,.027f,.026f);Cyl(w,gold,0,.060f,0,.036f,.09f);Ball(w,gold,0,.105f,0,.036f,.024f,.036f);Ball(w,red,0,.140f,0,.016f);}
  puffInk66=new Material(Paint("FFFFFF",0,3));for(int i=0;i<puff66.Length;i++){puff66[i]=Ball(bowl66,puffInk66,0,0,0,.05f);puffAge66[i]=9;puff66[i].gameObject.SetActive(false);}
 }
 // the crank, in step with everything else; it runs while there is something to throw, and waits with the lid down
 void Crank66(float dt){
  guru66+=dt;bool air=false,hop=false,many=false;int going=0;foreach(var c in cap64){if(c.way!=Way64.Air)continue;going++;air=true;if(c.stage==1)hop=true;if(c.pour&&c.stage==0)many=true;}
  bool wanted=!d.rooftop&&!riding&&Loose>0&&d.bag.Count==0&&(RigAt+V.up*1.6f-eye).magnitude<5.4f;bool pour=many||throwing64&&hold64>.4f&&Loose>0;
  if(pour||hop){ // held up while they stream in, and pushed up by one that knocked
   float to=PI-Repeat(crank66,2*PI);if(to<0&&LidAt66(crank66)<.6f)to+=2*PI;crank66+=Clamp(to,-dt*9,dt*13);crankV66=pour?0:2*PI/LidBeat*.5f;
  }else{
   float turn=2*PI/LidBeat;bool rest=!wanted&&!air;float here=Repeat(crank66,2*PI);
   if(rest){if(here<.02f||here>2*PI-.02f){crankV66=0;crank66=0;}else{crankV66=MoveTowards(crankV66,turn*.8f,dt*14);crank66+=Min(crankV66*dt,2*PI-here);}}
   else{crankV66=MoveTowards(crankV66,turn,dt*16);crank66+=crankV66*dt;}
  }
  if(crank66>1000)crank66=Repeat(crank66,2*PI);swirl66=Lerp(swirl66,Min(going,8),1-Exp(-dt*5));
 }
 void Toot66(){for(int i=0;i<puff66.Length;i++){puffAge66[i]=-.055f*i-(i>2?.12f:0);puffGo66[i]=P(-.18f+.30f*(R63-.5f),.55f+.45f*R63,-.10f+.30f*(R63-.5f));}}
 void Inlet66Look(float dt){
  float deg=LidDegrees66(crank66);shake66*=Exp(-dt*7);float ring=shake66*Cos(clock64*34);
  lid66.localEulerAngles=P(0,0,-deg-2.5f*ring);lever66.localEulerAngles=P(0,0,-deg);wheel66.localEulerAngles=P(0,0,-crank66*Rad2Deg);
  V pin=wheel66.localPosition+P(PinR*Sin(crank66),PinR*Cos(crank66),-.024f),lug=lever66.localPosition+P(Lever*Cos(deg*Deg2Rad),-Lever*Sin(deg*Deg2Rad),-.014f),way=lug-pin;pin.z=lug.z=-.314f;way=lug-pin;rod66.localPosition=(pin+lug)/2;rod66.localEulerAngles=P(0,0,-Atan2(way.x,way.y)*Rad2Deg);rod66.localScale=P(1,way.magnitude,1);
  // it leans a little after what runs round in it
  float lean=d.calm63?0:.28f*swirl66;bowl66.localEulerAngles=P(lean*Sin(clock64*7.5f)+1.2f*ring,-14,lean*Cos(clock64*7.5f));
  bool on=Lid66>LidUp;lamp66.SetColor("_Tint",C(Loose==0&&swirl66<.05f?"6A3A2E":on?"59FF93":"FF4A32"));
  for(int i=0;i<puff66.Length;i++){if(puffAge66[i]>=.9f)continue;puffAge66[i]+=dt;float a=puffAge66[i];bool show=a>=0&&a<.9f;if(puff66[i].gameObject.activeSelf!=show)puff66[i].gameObject.SetActive(show);if(!show)continue;puff66[i].localPosition=Whistle66+V.up*.05f+puffGo66[i]*(1-Exp(-a*2.6f))*.62f;puff66[i].localScale=V.one*(.19f*Sin(PI*Pow(a/.9f,.55f)));}
 }
}
