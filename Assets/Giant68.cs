using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// Half way through every floor a capsule as tall as a person rolls out of the heap. It takes several pulls; the last one opens it, coins
// come down all round, and out of it comes the big display model that stood before that department. The model stays there for good.
public partial class PeelStudio {
 const float GiantR=.95f;const int GiantPulls68=7;
 int GiantTimes68=>d.floor==7?60:d.floor==6?100:150;   // how many capsules it is worth
 static readonly V GiantAt=P(9.7f,0,-2.5f);
 static readonly int[] giantItem68={43,41,35,25,20,13,11,4};                          // from the 1st floor up
 static readonly string[] giantName68={"大きな観覧車","大きな砂時計","大きな毛糸玉","大きな振り子","大きな豆電球","大きなブリキの汽車","大きなプリンの型","大きなビー玉"};
 static readonly string[] giantLine68={"回り出すと、迷子が集まってきた。","ひっくり返すのは、大人二人がかりだった。","「ほどいたら何メートル？」と、聞かれ続けた。","揺れるのを見上げて、待ち合わせの人が並んだ。","夕方になると、売り場でいちばん先に灯った。","汽笛は鳴らない。みんな、口で鳴らしていた。","「これで作って」と、毎年だれかが頼みに来た。","子どもの顔が、中でさかさまに笑っていた。"};
 static readonly string[] giantTint68={"D9A33A","4F9C8E","C6527E","8A5C92","3F6FA8","C5402F","E07B39","2F9C86"};
 Transform giant68,giantLow68,giantLid68,giantStand68,giantGlow68,giantRays68;readonly Transform[] giantShow68=new Transform[8];Material giantDye68;TextMesh giantPlate68;
 struct Coin68_{public Transform t;public V p,v,s;public float life;}
 readonly Coin68_[] shower68=new Coin68_[230];
 int giantPull68,giantPay68,giantPaid68,giantFloor68=-1;float giantAge68=-1,giantHit68=9,giantBurst68=-1,giantPour68,giantHold68,giantGain68=9,giantShake68,giantSay68=99;bool giantIn68;int giantBounce68,giantLast68;
 bool GiantGot68(int f)=>(d.big68&(1<<f))!=0;
 int Giants68{get{int n=0;for(int f=0;f<8;f++)if(GiantGot68(f))n++;return n;}}
 float Progress68(int f){int first=f==7?Skip63:Goal(f+1),all=Goal(f)-first;return all<=0?1:Clamp01((Count-Piled-first)/(float)all);}
 bool GiantDue68(int f)=>trial&&!tour&&!GiantGot68(f)&&Progress68(f)>=.5f;
 bool GiantBlock68(V p){
  if(d.rooftop||giant68==null)return false;float r=giantIn68||giantBurst68>=0?1.22f:GiantGot68(d.floor)?.98f:0;if(r<=0)return false;V q=p-GiantAt,e=eye-GiantAt;q.y=e.y=0;return q.magnitude<r&&(e.magnitude>=r||q.magnitude<e.magnitude);}
 void MakeGiant68(){
  giant68=Group(world,"Giant capsule",GiantAt+V.up*GiantR);giantLow68=Group(giant68,"Lower half");giantLid68=Group(giant68,"Lid");
  giantDye68=new Material(Paint("C5402F",.9f));Material milk=Paint("F0EBDC",.8f),line=Paint("AB9D83",.37f),gold=Paint("E8B23E",.9f),dark=Paint("5A2620",.3f);
  Form(giantLow68,Dome(-1,64),giantDye68,V.zero,V.one*GiantR,"Shell");Form(giantLid68,Dome(1,64),milk,V.zero,V.one*GiantR,"Shell");
  Form(giantLow68,Grid(48,14,(u,v)=>{float r=.94f*Cos(v*PI*.5f);return P(r*Sin(2*PI*u),-.94f*Sin(v*PI*.5f),-r*Cos(2*PI*u));},true),dark,V.zero,V.one*GiantR,"Inside");
  Form(giantLid68,Grid(48,14,(u,v)=>{float r=.95f*Cos(v*PI*.5f);return P(r*Sin(2*PI*u),.95f*Sin(v*PI*.5f),-r*Cos(2*PI*u));}),line,V.zero,V.one*GiantR,"Inside");
  Rim(giantLow68,gold,GiantR*1.005f,-.035f,.030f);Rim(giantLid68,gold,GiantR*1.005f,.030f,.022f);
  for(int k=0;k<26;k++){float a=k*2.399f,up=-.18f-.66f*((k+.5f)/26f),c=Sqrt(1-up*up);V n=P(c*Sin(a),up,c*Cos(a));var s=Ball(giantLow68,milk,n.x*GiantR*.995f,n.y*GiantR*.995f,n.z*GiantR*.995f,.045f,.018f,.045f);s.localRotation=Q.FromToRotation(V.up,n);}
  for(int k=0;k<6;k++){float a=k*PI/3+.3f;V n=P(.55f*Sin(a),Sqrt(1-.3025f),.55f*Cos(a));var s=Ball(giantLid68,Paint("8D8370",.2f),n.x*GiantR,n.y*GiantR,n.z*GiantR,.036f,.012f,.036f);s.localRotation=Q.FromToRotation(V.up,n);}
  giantGlow68=Form(giant68,quad,new Material(Paint("FFD978",0,4,.5f)),V.zero,V.one,"Glow");
  giantStand68=Group(world,"Display stand",GiantAt);Shadow(giantStand68,0,.012f,0,2.3f,2.3f);Material wood=Paint("7A4A2A",.35f),red=Paint("A92D20",.45f);
  Cyl(giantStand68,wood,0,.10f,0,.80f,.20f);Cyl(giantStand68,red,0,.215f,0,.76f,.035f);Cyl(giantStand68,gold,0,.198f,0,.815f,.018f);
  var turn=Group(giantStand68,"Turn");turn.localRotation=Q.Euler(0,48,0);var plate=Group(turn,"Plate",P(0,.20f,-.83f));plate.localRotation=Q.Euler(18,0,0);Box(plate,Paint("F4E6C2",.2f),0,0,0,1.06f,.20f,.02f);Word(plate,"大きなビー玉",P(0,0,-.014f),.098f,"6B2A1C");giantPlate68=plate.GetComponentInChildren<TextMesh>();
  for(int f=0;f<8;f++){var g=giantShow68[f]=MakeItem63(Group(world,"Display model "+(f+1),GiantAt+V.up*GiantY68(f)),giantItem68[f]).parent;g.localScale=V.one;g.localRotation=Q.identity;
   bool any=false;Bounds box=default;foreach(var r in g.GetComponentsInChildren<MeshRenderer>())if(r.enabled){if(any)box.Encapsulate(r.bounds);else{box=r.bounds;any=true;}}
   float wide=Max(box.size.y,2*Max(Max(Abs(box.max.x-g.position.x),Abs(box.min.x-g.position.x)),Max(Abs(box.max.z-g.position.z),Abs(box.min.z-g.position.z)))/1.12f);
   giantScale68[f]=1.42f/Max(.2f,wide);giantLow68_[f]=(g.position.y-box.min.y)*giantScale68[f];g.gameObject.SetActive(false);}
  var coin=Paint("FFC23A",.95f);for(int i=0;i<shower68.Length;i++){var t=Form(world,drum,coin,V.zero,P(.15f,.011f,.15f),"Falling coin");t.gameObject.SetActive(false);shower68[i].t=t;}
  giant68.gameObject.SetActive(false);giantStand68.gameObject.SetActive(false);
 }
 readonly float[] giantScale68=new float[8],giantLow68_=new float[8];
 float GiantScale68(int f)=>giantScale68[f];
 float GiantY68(int f)=>.245f+giantLow68_[f];   // its foot on the stand
 void Coins68(V at,int n,float up,float side){
  if(d.calm63)n=(n+1)/2;for(int i=0;i<shower68.Length&&n>0;i++){ref Coin68_ c=ref shower68[i];if(c.t.gameObject.activeSelf)continue;n--;
   float a=R63*2*PI,s=side*(.35f+.65f*R63);c.p=at+P(Sin(a)*.3f,0,Cos(a)*.3f);c.v=P(Sin(a)*s,up*(.7f+.5f*R63),Cos(a)*s);c.s=P(R63*900-450,R63*500,R63*900-450);c.life=0;c.t.gameObject.SetActive(true);c.t.localScale=P(.15f,.011f,.15f);c.t.localPosition=c.p;}
 }
 void Shower68(float dt){
  int back=0;for(int i=0;i<shower68.Length;i++){ref Coin68_ c=ref shower68[i];if(!c.t.gameObject.activeSelf)continue;c.life+=dt;
   if(c.life>2.3f+.004f*i){V to=eye-V.up*.55f-c.p;float m=to.magnitude;c.v=V.Lerp(c.v,to/Max(.01f,m)*13,dt*7);c.p+=c.v*dt;if(m<.55f||c.life>5){c.t.gameObject.SetActive(false);if(back++==0&&m<.7f)Pitch63(chink[0],.22f,1.1f+.5f*R63);continue;}}
   else{c.v.y-=11*dt;c.p+=c.v*dt;if(c.p.y<.02f&&c.v.y<0){c.p.y=.02f;c.v=P(c.v.x*.55f,Abs(c.v.y)<1.1f?0:Abs(c.v.y)*.38f,c.v.z*.55f);if(c.v.y==0)c.s=V.Lerp(c.s,V.zero,.6f);}}
   c.t.localPosition=c.p;if(c.p.y>.03f||c.life>2.3f)c.t.Rotate(c.s*dt);else c.t.localRotation=Q.Lerp(c.t.localRotation,Q.Euler(0,c.t.localEulerAngles.y,0),dt*14);
  }
 }
 // where the capsule is while it comes: off the heap, two bounces, then it rolls out
 V GiantWay68(float t){
  V a=P(8.2f,3.1f,8.6f),b=P(9.0f,GiantR,4.6f),c=P(9.45f,GiantR,1.2f),e=GiantAt+V.up*GiantR;
  if(t<.75f){float u=t/.75f;return V.Lerp(a,b,u)+V.up*(1.1f*4*u*(1-u)*.5f-(3.1f-GiantR)*(u*u-u));}
  if(t<1.35f){float u=(t-.75f)/.6f;return V.Lerp(b,c,u)+V.up*.75f*4*u*(1-u);}
  {float u=Clamp01((t-1.35f)/1.25f);u=1-(1-u)*(1-u);return V.Lerp(c,e,u)+V.up*.10f*Abs(Sin(u*PI*1.5f))*(1-u);}
 }
 void Giant68Tick(float dt){
  if(!trial||giant68==null)return;Shower68(dt);giantHit68+=dt;giantGain68+=dt;if(show70<0)giantSay68+=dt;giantShake68*=Exp(-dt*7);
  if(giantFloor68!=d.floor){giantFloor68=d.floor;giantIn68=false;giantAge68=-1;giantBurst68=-1;giantPull68=0;for(int f=0;f<8;f++)giantShow68[f].gameObject.SetActive(false);giantDye68.SetColor("_Tint",C(giantTint68[d.floor]));if(giantPlate68)giantPlate68.text=giantName68[d.floor];}
  bool here=!d.rooftop&&!riding&&recall68<0,got=GiantGot68(d.floor);
  if(!here){   // out of sight nothing goes on: the flashback has the hall for itself, and a stair ride ends the show
   giantStand68.gameObject.SetActive(false);giant68.gameObject.SetActive(false);foreach(var g in giantShow68)g.gameObject.SetActive(false);foreach(var c in shower68)if(c.t.gameObject.activeSelf)c.t.gameObject.SetActive(false);
   if(giantBurst68>=0){giantBurst68=-1;giantIn68=false;}return;}
  if(here&&!giantIn68&&giantBurst68<0&&GiantDue68(d.floor)){
   if(AtDesk||menu!=Page.None||opening!=0||riding||recall68>=0||letter>=0||watch66||rushOver67<2.5f||titleClock>0||lostAge68<4.7f||jackpot63>=0||Order68&&orderSay68<5.3f||orderDone68<3.6f)return;
   V away=eye-GiantAt;away.y=0;if(away.magnitude<1.6f)return;giantIn68=true;giantAge68=0;giantBounce68=0;giantPull68=(d.pulls68>>3*d.floor)&7;if(giantPull68>0){giantPay68=GiantWorth68;giantPaid68=giantPull68*Max(1,giantPay68/40);}giantSay68=0;giantLid68.localPosition=V.zero;giantLid68.localRotation=giantLow68.localRotation=Q.identity;giantLow68.localScale=giantLid68.localScale=V.one;Voice63("gatan",.8f,.7f);
  }
  bool stand=here&&got&&giantBurst68<0;giantStand68.gameObject.SetActive(here&&(giantBurst68<0?got:giantBurst68>2.5f));
  giant68.gameObject.SetActive(here&&(giantIn68||giantBurst68>=0&&giantBurst68<4));
  if(stand){var g=giantShow68[d.floor];if(!g.gameObject.activeSelf){g.gameObject.SetActive(true);g.localScale=V.one*GiantScale68(d.floor);g.localPosition=GiantAt+V.up*GiantY68(d.floor);}g.localRotation=Q.Euler(0,g.localEulerAngles.y+dt*9,0);}
  if(giantIn68&&giantBurst68<0){
   float was=giantAge68;giantAge68+=dt;V at=GiantWay68(giantAge68),from=GiantWay68(Max(0,was));giant68.localPosition=at;
   if(giantAge68<2.7f){V m=at-from;m.y=0;if(m.sqrMagnitude>1e-6f)giant68.Rotate(V.Cross(V.up,m.normalized),m.magnitude/GiantR*Rad2Deg,Space.World);foreach(float hit in new[]{.75f,1.35f})if(was<hit&&giantAge68>=hit){Pitch63(tableHit,1,.45f+.1f*giantBounce68);Pitch63(airPop,.6f,.4f);giantShake68=1;giantBounce68++;}}
   else{
    float wob=Exp(-giantHit68*5)*Sin(giantHit68*26);Q rest=Q.Euler(0,180+20,0);giant68.localRotation=Q.Slerp(giant68.localRotation,Q.Euler(0,12,0)*Q.Euler(wob*5,0,wob*7),dt*(giantAge68<3.4f?6:40));
    float lift=.035f*giantPull68+.10f*Exp(-giantHit68*6)*(giantPull68>0?1:0);giantLid68.localPosition=V.up*lift;giantLid68.localRotation=Q.Euler(wob*3,giantPull68*9,wob*4);
    bool hold=target==20&&menu==Page.None&&(Input.GetMouseButton(0)||Input.GetKey(KeyCode.E));giantHold68=hold?giantHold68+dt:0;if(giantHold68>.42f){giantHold68=.05f;PullGiant68();}
   }
   float shine=.25f+.12f*giantPull68+.15f*Sin(Time.time*3);giantGlow68.gameObject.SetActive(giantAge68>2.6f);giantGlow68.rotation=roomCam.transform.rotation;giantGlow68.localPosition=roomCam.transform.forward*.2f;giantGlow68.position=giant68.position+roomCam.transform.forward*GiantR*1.1f;giantGlow68.localScale=V.one*(2.6f+shine*1.6f);
  }
  if(giantBurst68>=0)GiantBurst68Tick(dt);
 }
 int GiantWorth68=>Max(10,(int)Min(1.6e9f,GiantTimes68*Base63*Mult63));   // the pulls are kept in the save: what was paid once is not paid again
 void PullGiant68(){
  if(!giantIn68||giantBurst68>=0||giantAge68<2.6f||giantHit68<.16f)return;
  int f=d.floor;if(giantPull68==0){giantPay68=GiantWorth68;giantPaid68=0;}
  giantPull68++;d.pulls68=d.pulls68&~(7<<3*f)|giantPull68<<3*f;giantHit68=0;giantHold68=0;V seam=giant68.position;
  if(giantPull68<GiantPulls68){int bit=Max(1,giantPay68/40);giantPaid68+=bit;Earn68(bit,false);giantLast68=giantPaid68;giantGain68=0;Coins68(seam+V.up*.1f,5+3*giantPull68,3.0f+.25f*giantPull68,2.6f);Voice63("creak",.55f+.05f*giantPull68,.72f+.09f*giantPull68);Pitch63(tableHit,.5f,.6f+.06f*giantPull68);Pitch63(chink[1],.5f,1);giantShake68=.35f+.07f*giantPull68;dirty=true;return;}
  giantBurst68=0;giantPour68=0;d.big68|=1<<f;int rest=giantPay68-giantPaid68;Earn68(rest,false);giantLast68=giantPay68;giantGain68=0;giantShake68=1.2f;dirty=true;Save();target=0;hint="";
  Pitch63(airPop,1,.38f);Pitch63(pop,1,.5f);Pitch63(tableHit,1,.5f);Voice63("coins",.95f,.9f);Voice63("gold",.9f,1);Coins68(seam,46,5.4f,3.2f);
 }
 void GiantBurst68Tick(float dt){
  float was=giantBurst68;giantBurst68+=dt;float t=giantBurst68;V c=GiantAt+V.up*GiantR;var show=giantShow68[d.floor];
  if(t<2.2f){giantPour68+=dt*62;int n=(int)giantPour68;if(n>0){giantPour68-=n;Coins68(c+V.up*.15f,n,5.0f,2.6f);}if((int)(t*7)!=(int)(was*7))Pitch63(chink[2],.4f,.9f+.35f*R63);}
  giant68.localPosition=c;giant68.localRotation=Q.Euler(0,12,0);
  float up=Min(2.35f,4.6f*t-3.2f*t*t),side=1.5f*t;if(t>.72f)up=Max(-GiantR+.55f,2.35f-Mathf.Pow(t-.72f,2)*5.2f);giantLid68.localPosition=P(Min(side,2.2f),Max(up,-GiantR+.5f),Min(side*.7f,1.4f));giantLid68.localRotation=Q.Euler(150*Min(t,1.35f),0,-120*Min(t,1.35f));
  float gone=Smooth((t-2.5f)/.8f);giantLid68.localScale=V.one*Max(.001f,1-gone);giantLow68.localScale=V.one*Max(.001f,1-Smooth((t-2.4f)/.7f));
  float glow=Exp(-t*1.1f)*1.4f+.5f*(1-Smooth((t-3)/1f));giantGlow68.gameObject.SetActive(true);giantGlow68.rotation=roomCam.transform.rotation;giantGlow68.position=c+V.up*.4f+roomCam.transform.forward*GiantR;giantGlow68.localScale=V.one*(2.6f+3.2f*glow*(d.calm63?.4f:1));
  if(t>.35f){if(!show.gameObject.activeSelf)show.gameObject.SetActive(true);float u=Smooth((t-.35f)/1.1f),low=Smooth((t-2.6f)/.8f);show.localPosition=GiantAt+V.up*Lerp(Lerp(.75f,1.35f+giantLow68_[d.floor]*.6f,u),GiantY68(d.floor),low);show.localScale=V.one*GiantScale68(d.floor)*Lerp(.12f,1,u);show.localRotation=Q.Euler(0,Lerp(-420,0,Smooth((t-.35f)/2.9f)),0);}
  if(was<.42f&&t>=.42f){Voice63("fever",.55f,1.12f);}
  if(t>4.1f){giantBurst68=-1;giantIn68=false;}
 }
 void Giant68Hud(){
  if(d.rooftop||riding||opening!=0||recall68>=0||AtDesk||menu!=Page.None)return;
  if(giantSay68<3.4f&&giantIn68&&giantBurst68<0&&show70<0){float a=Smooth(giantSay68/.25f)*Smooth((3.4f-giantSay68)/.3f);Pad(W/2-290,H*.17f,580,60,"8E2A1E",.94f*a,10);if(a>.6f)Txt("山の奥から、大玉が転がり出てきた！",W/2-290,H*.17f,580,60,27,"FFE9A8");}
  if(giantIn68&&giantBurst68<0&&giantAge68>2.6f){
   int y=LostFound68(d.floor)<LostEach68&&(d.floor>d.bottom||LostFound68(d.floor)>0)?186:148;V g=GiantAt-eye;g.y=0;float a=DeltaAngle(yaw,Atan2(g.x,g.z)*Rad2Deg);PatchAt(ticketRed,new Rect(20,y,262,34));Txt("大玉カプセル　　"+(Abs(a)<24?"↑":Abs(a)>152?"↓":a<0?"←":"→")+" "+CeilToInt(g.magnitude)+" m",30,y,242,34,16,"FFF0C0");
   if(giantPull68>0){float w=360,x=W/2-w/2,yy=H*.70f;Pad(x,yy,w,18,"1A1512",.8f,8);Pad(x+3,yy+3,Max(8,(w-6)*giantPull68/GiantPulls68),12,"FFCB33",1,6);}
  }
  if(giantGain68<1.6f&&(giantPull68>0||giantBurst68>=0)){float a=giantGain68,big=giantBurst68>=0?1.7f:1,s=big*(1+.5f*Exp(-a*12)),fade=1-Smooth((a-(giantBurst68>=0?1.15f:1f))/.3f);string say="+"+Coin68(giantLast68);Swell63(say,W/2+3,H*.24f+4,40*s*Max(.01f,fade),68,"3A1610");Swell63(say,W/2,H*.24f,40*s*Max(.01f,fade),68,"FFE45A");}
  if(giantBurst68>1.7f){float a=Smooth((giantBurst68-1.7f)/.3f);float w=CardW68,h=112,x=W/2-w/2,y=H-128;Pad(x+4,y+6,w,h,"2A1410",.45f*a,6);Pad(x,y,w,h,"F7EBCD",a,6);Pad(x,y,9,h,"D8362A",a,3);if(a>.6f){Txt("店先の見本　"+giantName68[d.floor],x+26,y+8,w-50,38,24,"843428",true);Txt(giantLine68[d.floor],x+26,y+46,w-46,32,19,"412D22",true);Txt("この階に飾りました　　もらえるコイン ＋25%",x+26,y+h-32,w-46,26,16,"1F6B66",true);}}
 }
}
