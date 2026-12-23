using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// Standing back to watch: the eye leaves the player and goes along with one capsule, from the box up to the ceiling; there the
// picture from the roof takes over. Any key gives the player their own eyes back.
public partial class PeelStudio {
 bool watch66;int lead66=-1;float mix66,watchAge66,gone66;V watchAt66,watchTo66;Q watchTurn66=Q.identity;
 void StartWatch66(){
  lead66=-1;float best=-1;
  // the one furthest back that has set out; if none has, whichever comes next
  for(int i=0;i<cap64.Length;i++)if(cap64[i].way==Way64.Run){float t=gear64-cap64[i].go+Pre66;if(t<Pre66+from64[2]&&(best<0||t<best)){best=t;lead66=i;}}
  if(lead66<0)for(int i=0;i<cap64.Length;i++)if(cap64[i].way==Way64.Run){float t=gear64-cap64[i].go;if(best<0||t<best){best=t;lead66=i;}}
  if(who66[0]>=0&&(lead66<0||best>.6f))lead66=who66[0];
  if(lead66<0)return;
  watch66=true;watchAge66=gone66=0;Aim66(out watchAt66,out watchTo66);target=0;hint="";gathering=false;halo.gameObject.SetActive(false);
 }
 void StopWatch66(){watch66=false;lead66=-1;}
 // where to stand and where to look for the capsule that is being followed, in the machine's own space
 void Aim66(out V from,out V to){
  ref Cap64 c=ref cap64[lead66];V at=c.t.localPosition;float t=c.way==Way64.Run?gear64-c.go:-Pre66,pre=t+Pre66;V bowl=Ring64(HeadA,HeadR,RimY-.10f);
  if(c.way!=Way64.Run){from=P(.75f,1.62f,-3.45f);to=Box66(P(0,.80f,0));}
  else if(pre<RollT+RideT){float u=Clamp01(pre/(RollT+RideT));from=V.Lerp(P(.95f,1.45f,-3.05f),P(1.35f,2.55f,-2.05f),Smooth(u));to=V.Lerp(at,P(LiftX,at.y,0),.35f);}
  else if(t<-DropT-SlideT*.5f){from=P(.98f,3.02f,-.62f);to=V.Lerp(bowl,at,.22f);}
  else if(t<from64[1]){from=P(.78f,1.92f,-2.35f);to=at;}
  else if(t<from64[2]){from=P(.62f,1.50f,-2.75f);to=at;}
  else if(t<from64[3]){float u=Clamp01((t-from64[2])/part64[2]);from=V.Lerp(P(.60f,1.32f,-3.05f),P(-1.05f,1.18f,-3.35f),Smooth(u));to=V.Lerp(at,Ring64(-6,RailR,.62f),.25f);}
  else if(t<from64[5]){from=P(-2.45f,1.22f,-2.75f);to=at;}
  else{float a=(-42+9*(t-from64[5]))*Deg2Rad,y=at.y-4*0;from=P(2.85f*Sin(a),Clamp(1.25f+.30f*(y-1),1.25f,1.75f),-2.85f*Cos(a));to=V.Lerp(P(0,y,0),at,.35f);}
 }
 // true while the eye is away
 bool Watch66Tick(float dt){
  if(!watch66)return false;watchAge66+=dt;
  bool key=watchAge66>.3f&&(Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.Space)||Input.GetMouseButtonDown(0)||Abs(Input.GetAxisRaw("Horizontal"))+Abs(Input.GetAxisRaw("Vertical"))>.5f);
  if(key||d.rooftop||AtDesk||riding){StopWatch66();return true;}
  ref Cap64 c=ref cap64[lead66];bool up=c.way==Way64.Off||c.way==Way64.Run&&c.t.localPosition.y>4.5f;if(up)gone66+=dt;
  if(gone66>(c.way==Way64.Off?.15f:1.3f)){StopWatch66();mix66=0;WalkCamera();Show(Page.Bingo);return true;}
  if(c.way!=Way64.Off){Aim66(out V from,out V to);watchAt66=V.Lerp(watchAt66,from,1-Exp(-dt*2.4f));watchTo66=V.Lerp(watchTo66,to,1-Exp(-dt*7));}
  WalkCamera();return true;
 }
 void Watch66Ease(float dt){mix66=d.rooftop||AtDesk||riding?0:MoveTowards(mix66,watch66?1:0,dt*(watch66?1.4f:2.6f));}
 // called when the walking camera has been placed
 void Watch66Blend(){
  if(mix66<=0)return;V at=RigAt+watchAt66;V way=RigAt+watchTo66-at;if(way.sqrMagnitude>.01f)watchTurn66=Q.LookRotation(way);float m=Smooth(mix66);
  var c=roomCam.transform;c.SetPositionAndRotation(V.Lerp(c.position,at,m),Q.Slerp(c.rotation,watchTurn66,m));
 }
 void Watch66Hud(){
  Cash();Pip63Draw();BigWin63();
  PatchAt(ticketBlue,new Rect(W/2-150,H-62,300,42));Txt("E   /   売り場に戻る",W/2-150,H-62,300,42,17,Mint);
 }
}
