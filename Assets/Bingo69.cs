using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// The machine on the roof with one great plate and a bingo card (the user, 2026-12-24). A shell that gets through the nails runs
// round the plate: five coloured holes lead to the five columns of the card, the hole in the middle leads nowhere. The shell stays
// in its square. When one square is missing from a line, the hole above it shines, and a ball in a shining hole always finds it.
// The draws are honest: half the balls go down the middle, the rest share the five holes evenly.
// Bingo69=false brings back the three plates.
public partial class PeelStudio {
 const bool Bingo69=true;
 const int Drain69=5;                          // the "hole" number of the middle
 const float Entries69=26;                     // plates run while the pot goes from empty to full (then a line is certain)
 static readonly string[] column69={"FF8DB6","2F7FD0","E9A92C","2F9E6E","8658C4"};
 static readonly int[] holeColumn69={2,4,3,1,0},columnHole69={4,3,0,2,1};   // hole 0 faces the viewer; the holes round the plate, seen from left to right
 static V Square69(int s)=>P(-2.5f+1.25f*(s%5),8.03f-.71f*(s/5),-.42f);
 static bool Plate69(int k)=>!Bingo69||k==2;
 int Card69=>d.card69|Free;
 // the square that a ball in this column would finish a line with, or -1
 int Finish69(int column){
  int best=-1,most=0;for(int r=0;r<5;r++){int s=r*5+column;if((Card69>>s&1)!=0)continue;int n=0;foreach(int l in bingoPaths)if((l>>s&1)!=0&&((Card69|1<<s)&l)==l)n++;if(n>most){most=n;best=s;}}
  return best;}
 int Missing69{get{int least=5;foreach(int l in bingoPaths){int n=0;for(int s=0;s<25;s++)if((l>>s&1)!=0&&(Card69>>s&1)==0)n++;least=Min(least,n);}return least;}}
 bool Shines69(int hole)=>hole<5&&Finish69(holeColumn69[hole])>=0;
 bool Reach69{get{for(int c=0;c<5;c++)if(Finish69(c)>=0)return true;return false;}}
 // after a jackpot the next card begins one square short of a line through the middle
 int NewCard69(){int l=new[]{31<<10,1082401<<2,17043521,1118480}[DrawBoard(4)],skip=DrawBoard(4),n=0,card=0;for(int s=0;s<25;s++)if((l>>s&1)!=0&&s!=12){if(n++!=skip)card|=1<<s;}return card;}

 // ---- the plate
 float debt69;bool coming69;
 bool Enters69(){
  foreach(var q in rolls63)if(q.on&&(q.phase<=2&&q.win||q.phase==3||q.phase>=6))return false;
  debt69=Min(2.5f,debt69+(Fever68?.55f:Clamp(Entries69*(Due69?1.4f:.72f)/SwampFull63,.01f,.34f))*(.55f+.9f*R63));if(debt69<1)return false;debt69--;return true;
 }
 // the longer nothing has come, the more surely the next ball finds a square that is wanted; at the end, the one that finishes a line
 bool Due69=>d.pot63>=SwampFull63*(1-.15f*(Missing69-1));
 void Enter69(Roll63 b){
  b.phase=3;b.bowl=2;b.u=0;b.turn0=PI*.75f;b.spin=1;b.back=false;bool reach=Reach69,must=b.slot>0||Due69;FeverBall68();
  bool lost=!feverTry68&&DrawBoard(100)<50;b.hole=lost?Drain69:DrawBoard(5);
  if(must){int best=-1,few=9;for(int h=0;h<5;h++){int c=holeColumn69[h],n=Short69(c);if(n<few||n==few&&R63>.5f){few=n;best=h;}}b.hole=best;}
  b.win=Shines69(b.hole);b.goal=b.hole<5?Target69(holeColumn69[b.hole],must):-1;
  // where it hangs before it makes up its mind: over a shining hole as often as not
  b.lip=b.hole;if(!b.win){var near=new List<int>();for(int h=0;h<5;h++)if(Shines69(h)&&(b.hole==Drain69||(h+1)%5==b.hole||feverTry68))near.Add(h);if(near.Count>0&&R63<.8f)b.lip=near[(int)(R63*.999f*near.Count)];}
  if(b.lip==Drain69)b.lip=(int)(R63*4.99f);
  if(b.win&&R63<.25f){b.back=true;b.lip=b.hole;}
  b.hope=reach;b.heat=reach?Heat68(b.win):0;
  float lip=HoleAngle(2,b.lip)-HoleR*.92f/HoleRing(2);b.span=Repeat(lip-b.turn0,2*PI)+2*PI*(reach?3:2);b.len=reach?7.4f:4.3f;
  reach63=reach?2:1;reachAge63=0;star63=b;d.dryReach63=0;int pay=Max(1,RoundToInt((reach?3.5f:2f)*Shell63Worth));Earn68(pay,true);Drip63(reach?9:5);
  if(reach){d.reaches63++;Call63((b.heat==2?"激アツ！！　リーチ　＋":b.heat==1?"あつい！　リーチ　＋":"リーチ！　＋")+Coin68(pay),3);callHeat68=b.heat;if(b.heat==2)Voice63("hot",.9f);}else Call63("大皿へ　＋"+Coin68(pay),2);
 }
 int Short69(int column){int least=9;foreach(int l in bingoPaths){int n=0;bool here=false;for(int s=0;s<25;s++)if((l>>s&1)!=0&&(Card69>>s&1)==0){n++;here|=s%5==column;}if(here)least=Min(least,n);}return least;}
 // a shining column always gives the missing square; in the others the row is a matter of luck, and the square may be taken
 int Target69(int column,bool must){
  int s=Finish69(column);if(s>=0)return s;if(!must)return DrawBoard(5)*5+column;
  int best=column,few=9;for(int r=0;r<5;r++){int q=r*5+column;if((Card69>>q&1)!=0)continue;foreach(int l in bingoPaths){if((l>>q&1)==0)continue;int n=0;for(int k=0;k<25;k++)if((l>>k&1)!=0&&(Card69>>k&1)==0)n++;if(n<few){few=n;best=q;}}}return best;}
 V OnPlate69(Roll63 b){
  float t=b.u,ring=HoleRing(2),R=bowlR[2],end=b.turn0+b.span;const float A=.60f,B=.90f;
  if(t<A){float s=t/A,e=1-Pow(1-s,1.75f);return BowlPoint(2,Lerp(R*.90f,ring*1.02f,Pow(s,.8f)),b.turn0+b.span*e,BallR);}
  float half=HoleR/ring;
  if(t<B){float s=(t-A)/(B-A),w=Sin(s*PI*5)*(.30f*(1-s)+.06f);return BowlPoint(2,ring*(1+.05f*Sin(s*PI*3)),end+half*(.28f*Smooth(s)+w),BallR-.05f*Smooth(s));}
  {float s=(t-B)/(1-B),from=end+half*.28f;
   if(b.hole==Drain69||b.back){   // it slips off the edge and down the middle
    float drop=Clamp01((s-.62f)/.38f);return BowlPoint(2,ring*(1-Smooth(s/.68f)),from+1.5f*Smooth(s/.7f),BallR-.04f-1.6f*drop*drop);}
   bool here=b.hole==b.lip;float to=HoleAngle(2,b.hole);to=here?from+DeltaAngle(from*Rad2Deg,to*Rad2Deg)*Deg2Rad:from+Repeat(to-from,2*PI);
   float roll=here?Smooth(s/.45f):Smooth(s/.72f),sink=here?Clamp01((s-.25f)/.75f):Clamp01((s-.70f)/.30f),skirt=here?0:.28f*Sin(PI*Clamp01(s/.72f));
   return BowlPoint(2,ring*(1+skirt),Lerp(from,to,roll),BallR-.05f-1.6f*sink*sink);}
 }
 // back up out of the middle and over into the shining hole
 V Again69(Roll63 b){
  float s=Clamp01(b.u);V from=BowlPoint(2,0,0,0),to=BowlPoint(2,HoleRing(2),HoleAngle(2,b.hole),0);
  if(s<.46f)return from+V.down*(1.2f-.28f*Smooth((s-.26f)/.20f)*Abs(Sin(s*70)));
  float u=(s-.46f)/.54f,up=Sin(PI*Min(1,u*1.02f));return V.Lerp(from,to,Smooth(u))+P(0,2.2f*up+BallR*(1-u)-1.2f*Pow(Clamp01((u-.88f)/.12f),2),-1.5f*up);
 }
 // out from under the plate, along its rail, and down the column into the square
 void Fall69(Roll63 b,V at){b.phase=7;b.u=0;b.len=1.25f;b.a=at;b.b=Square69(b.goal);b.late=0;}
 V Down69(Roll63 b){
  V over=P(b.b.x,8.62f,-.62f);float u=Clamp01(b.u);if(u<.42f){float k=u/.42f;V p=V.Lerp(b.a,over,Smooth(k));p.z=Lerp(b.a.z,over.z,Smooth(k*1.6f));return p;}
  bool full=(Card69>>b.goal&1)!=0;float s=(u-.42f)/.58f;
  if(!full){float f=Min(1,s/.62f),h=over.y-b.b.y;float bounce=s>.62f?.16f*Abs(Sin((s-.62f)/.38f*2*PI))*(1-(s-.62f)/.38f):0;return P(b.b.x,over.y-h*f*f+bounce,Lerp(over.z,b.b.z,Smooth(s*2)));}
  float g=Min(1,s/.5f),top=b.b.y+BallR*1.4f;if(s<.5f)return P(b.b.x,over.y-(over.y-top)*g*g,-.86f);   // taken: it knocks on the one that sits there and hops off
  float j=(s-.5f)/.5f;return P(b.b.x+.35f*j*(b.goal%2==0?1:-1),top+1.1f*j-2.4f*j*j,-.86f-1.0f*j);
 }
 readonly List<int> lines69=new List<int>();int line69;
 void Step69(Roll63 b,ref V at,float dt){
  if(b.phase==6){
   float old=b.u-dt/b.len;at=Again69(b);if(old<.20f&&b.u>=.20f)Voice63("gatan",.5f,1.3f);if(old<.46f&&b.u>=.46f){Call63("まだだ！！　復活",3);callHeat68=2;Voice63("back",.62f);}
   if(b.u>=1)Fall69(b,at);return;}
  if(b.phase==7){
   at=Down69(b);bool full=(Card69>>b.goal&1)!=0;if(b.late<1&&b.u>.42f+.58f*(full?.5f:.62f)){b.late=1;Voice63("kakon",full?.35f:.6f,full?1.35f:1);if(full)Pop63Coins(numaBody.TransformPoint(at),5);}
   if(b.u<1)return;
   if(full){int pay=Max(1,RoundToInt(1.5f*Shell63Worth));Earn68(pay,true);Drip63(4);Call63("もう入っている　＋"+Coin68(pay),2);Done69(b,at);return;}
   int had=Card69;bool before=Reach69;lines69.Clear();d.card69=Card69|1<<b.goal;foreach(int l in bingoPaths)if((l&had)!=l&&(l&Card69)==l)lines69.Add(l);dirty=true;seat69[b.goal]=1;tone69[b.goal]=b.tone;
   if(lines69.Count>0){line69=0;foreach(int l in lines69)line69|=l;b.phase=8;b.u=0;b.len=1.5f;b.late=0;b.t.localScale=V.one*.001f;Call63(lines69.Count>1?"ダブルビンゴ！！":"ビンゴ！！",3);callHeat68=2;return;}
   if(!before&&Reach69){Call63("リーチ！　あと 1つ",3);callHeat68=1;}Done69(b,at);return;}
  if(b.phase==8){int n=(int)(b.u*6.5f);if(n>(int)b.late&&n<=5){b.late=n;Voice63("ding",.5f,.8f+.14f*n);}at=b.b;if(b.u>=1){b.t.localScale=V.one*BallR;Settle63(b);StartJackpot63();}}
 }
 bool line69Left(){bool any=false;foreach(int l in bingoPaths)any|=(l&Card69)==l;if(!any)return false;foreach(var q in rolls63)if(q.on&&q.phase==8)return false;return true;}
 // what is lost goes down beside the plate and the card, never in front of them
 V Beside69(Roll63 b,float f){
  float side=4.1f*(b.a.x==0?1:Sign(b.a.x)),x=f<.40f?Lerp(b.a.x,side,Smooth(f/.40f)):f<.80f?side:Lerp(side,b.b.x,Smooth((f-.80f)/.20f));
  return P(x,Lerp(b.a.y,b.b.y,f*f),Lerp(b.a.z,f<.8f?-.62f:b.b.z,Smooth(f*1.6f)));}
 void Done69(Roll63 b,V at){sinceEnd63=0;if(star63==b){reach63=-1;star63=null;}FeverLost68();b.t.localScale=V.one*BallR;Settle63(b);}

 // ---- what it looks like
 readonly Transform[] ball69=new Transform[25];readonly float[] seat69=new float[25];readonly int[] tone69=new int[25];readonly Vector4[] fall69=new Vector4[25];
 readonly Material[] shine69=new Material[5],square69=new Material[25];Transform lid69;int shown69;Material lampOn69,lampOff69;readonly MeshRenderer[] ring69=new MeshRenderer[25];
 void BuildCard69(Transform p,Material red,Material cream,Material dark){
  Round(p,red,0,6.62f,-.10f,7.0f,4.35f,.34f,.22f);Round(p,cream,0,6.62f,-.24f,6.7f,4.05f,.10f,.18f);
  for(int c=0;c<5;c++){
   var ink=Paint(column69[c],.6f,12);float x=Square69(c).x;Box(p,ink,x,6.55f,-.295f,1.02f,3.72f,.02f);
   Cyl(p,ink,x,8.60f,-.40f,.30f,.20f,true);Cyl(p,brass,x,8.60f,-.37f,.35f,.16f,true);
   // two rails from under the hole to the head of its column
   V a=BowlPoint(2,HoleRing(2)*1.02f,HoleAngle(2,columnHole69[c]),-.9f),b=P(x,8.72f,-.55f);a.z=Min(a.z+.5f,-.6f);
   for(int s=-1;s<=1;s+=2)for(int i=0;i<8;i++){V u=V.Lerp(a,b,i/8f),w=V.Lerp(a,b,(i+1)/8f);u.y-=.25f*Sin(i/8f*PI);w.y-=.25f*Sin((i+1)/8f*PI);Rail60(p,u+P(.24f*s,0,0),w+P(.24f*s,0,0),ink,.05f);}}
  for(int s=0;s<25;s++){V at=Square69(s);Cyl(p,brass,at.x,at.y,-.31f,.345f,.05f,true);Cyl(p,dark,at.x,at.y,-.33f,.305f,.05f,true);if(s!=12)Word(p,(s+1).ToString(),at+P(0,0,.055f),.26f,"C9B98C");}
  for(int s=-1;s<=1;s+=2){Round(p,cream,s*4.12f,6.62f,-.12f,.86f,4.0f,.12f,.14f);string t=s<0?"たて　よこ　ななめ":"そろえば大当たり";t=t.Replace("　","");for(int i=0;i<t.Length;i++)Word(p,t[i].ToString(),P(s*4.12f,8.36f-.50f*i*(s<0?1:1),-.20f),.36f,"A62A19");}
 }
 void BuildLive69(){
  lampOn69=new Material(Paint("FFE34A",0,3));
  for(int s=0;s<25;s++){
   V at=Square69(s);if(s==12){Form(numaBody,drum,Paint("FFD24A",.5f,12),at+P(0,0,.05f),P(.60f,.03f,.60f)).localEulerAngles=P(90,0);Word(numaBody,"福",at+P(0,0,-.02f),.40f,"B3160E");}
   else{ball69[s]=Form(numaBody,ballMesh63[s%6],ballPaint63,at,V.one*.001f,"Card ball");}
   var r=Rim(numaBody,lampOn69,.335f,0,.032f);r.localPosition=at+P(0,0,-.10f);r.localEulerAngles=P(-90,0,0);ring69[s]=r.GetComponent<MeshRenderer>();ring69[s].enabled=false;}
  var bowl=bowl63[2];lid69=Group(bowl,"Lid",P(0,.05f,0));Form(lid69,Dome(1,40),brass,V.zero,P(HoleR*1.12f,.20f,HoleR*1.12f));lid69.gameObject.SetActive(false);
 }
 void Look69(float dt){
  if(jackpot63<0&&line69Left()){lines69.Clear();StartJackpot63();}   // the game was closed while a finished line was still shining
  bool pour=jackpot63>=.75f&&jackpot63<6.4f;int want=pour?0:jackpot63>=0&&jackpot63<.75f?line69|shown69:Card69;
  if(jackpot63>=0&&jackpot63<.75f)want=shown69;shown69=want;
  float beat=.5f+.5f*Sin(Time.time*11);
  for(int s=0;s<25;s++){if(s==12)continue;var t=ball69[s];bool on=(want>>s&1)!=0;
   if(on){if(seat69[s]<1)seat69[s]=Min(1,seat69[s]+dt*3.2f);var mesh=ballMesh63[tone69[s]%6];var f=t.GetComponent<MeshFilter>();if(f.sharedMesh!=mesh){f.sharedMesh=mesh;}t.localPosition=Square69(s);t.localRotation=Q.Euler(-6+7*(s*7%5-2),s*47%360,13*(s*3%5-2));t.localScale=V.one*.285f*Max(.004f,Smooth(seat69[s])+.25f*Sin(PI*seat69[s])*(1-seat69[s]));fall69[s]=Vector4.zero;}
   else if(seat69[s]>0){ // out it falls, with everything else
    var v=fall69[s];if(v.w==0){v=new Vector4((R63-.5f)*3,1.2f+2*R63,-2-2.4f*R63,.001f+.35f*R63);}
    if(v.w>.002f&&v.w<1){v.w-=dt;if(v.w<=.002f)v.w=2;}else{v.w=2;v.y-=14*dt;t.localPosition+=new V(v.x,v.y,v.z)*dt;t.Rotate(500*dt,300*dt,0);if(t.localPosition.y<.9f){seat69[s]=0;t.localScale=V.one*.001f;v=Vector4.zero;}}fall69[s]=v;}
   }
  int glow=0;if(!pour&&jackpot63<0)for(int c=0;c<5;c++){int q=Finish69(c);if(q>=0)glow|=1<<q;}
  bool line=star63!=null&&star63.phase==8||jackpot63>=0&&jackpot63<.95f;float run=star63!=null&&star63.phase==8?star63.u*7.5f:99;int nth=0;
  for(int s=0;s<25;s++){bool on=line?(line69>>s&1)!=0&&nth++<run:(glow>>s&1)!=0&&(d.calm63||beat>.35f);if(ring69[s].enabled!=on)ring69[s].enabled=on;}
  lampOn69.SetColor("_Tint",line&&!d.calm63&&beat>.5f?Color.white:C("FFE34A"));
  for(int h=0;h<5;h++){bool on=jackpot63<0&&Finish69(holeColumn69[h])>=0;Color c=C(column69[holeColumn69[h]]);shine69[h].SetColor("_Tint",on?Color.Lerp(C("FFE34A"),Color.white,d.calm63?.2f:.55f*beat):c);}
  bool shut=(Fever68||feverTry68)&&jackpot63<0;if(lid69.gameObject.activeSelf!=shut)lid69.gameObject.SetActive(shut);
 }
 // ---- the cameras of the relay
 void Director69(float dt){
  int want=0;Roll63 b=star63!=null&&star63.on?star63:null;V plate=bowlAt[2],ball=b!=null?b.t.localPosition:plate;lead63=b;
  if(jackpot63>=0&&jackpot63<8)want=jackpot63<.85f?8:9;else if(b!=null)want=b.phase==8?8:b.phase==7?7:b.phase==6?10:b.phase==3?b.hope&&b.u>.58f?6:5:0;else if(sinceEnd63<1.1f)want=shot63==7||shot63==6||shot63==5?shot63:0;
  V at,to;float fov;
  switch(want){
   case 5:at=plate+P(2.2f*Cos(cutAge63*.3f),3.6f,-9.6f+.22f*Min(9,cutAge63));to=V.Lerp(plate+P(0,-.3f,0),ball,.18f);fov=43;break;
   case 6:{V hole=BowlPoint(2,HoleRing(2),HoleAngle(2,b!=null?b.lip:0),0);at=hole+P(.5f,3.4f,-3.7f+.10f*Min(6,cutAge63));to=V.Lerp(hole,ball,.45f);fov=46-1.6f*Min(4,cutAge63);break;}
   case 10:at=plate+P(.4f,4.6f,-6.4f);to=V.Lerp(plate,ball,.5f);fov=42;break;
   case 7:at=P(1.3f,7.4f,-9.2f);to=P(ball.x*.25f,Lerp(6.9f,ball.y,.35f),0);fov=44;break;
   case 8:at=P(.5f,6.9f,-7.6f+.5f*Min(2,cutAge63));to=P(0,6.6f,0);fov=43;break;
   case 9:{float s=jackpot63-.8f;at=P(1.1f*Sin(s*.6f),2.5f+.10f*s,-9.4f-.25f*s);to=P(0,3.9f+.25f*s,0);fov=68;break;}
   default:{float t=Time.time*.07f;at=P(-3.0f+1.6f*Sin(t),6.8f+.5f*Sin(t*1.7f),-18.2f);to=P(.2f,9.9f,0);fov=56;break;}
  }
  cutAge63+=dt;bool cut=want!=shot63&&!(want==7&&shot63==10);if(want!=shot63){shot63=want;cutAge63=0;}
  float e=cut?1:1-Exp(-dt*(want==6?4.5f:5.5f));shotAt63=V.Lerp(shotAt63,at,e);shotTo63=V.Lerp(shotTo63,to,e);shotFov63=Lerp(shotFov63,fov,e);
  if(want==9&&jackpot63<5&&!d.calm63)shotAt63+=P(.05f*Sin(Time.time*37),.05f*Sin(Time.time*43),0);
 }
 // ---- the words on the big picture
 void Page69(){
  int left=Missing69;bool reach=left<=1;Pad(W/2-300,94,600,34,reach?"A3160F":"102B2C",.86f,8);Txt(reach?"リーチ！　光っている穴に入れば、大当たり":"あと "+left+" 個で、1列そろう",W/2-300,94,600,34,18,reach?Sun:Paper);
 }
}
