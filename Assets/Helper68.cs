using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// The tin robot of the 6th floor. Once it has been found it trots between the heap and a crate beside the counter; what it has brought
// is opened together with the next basket. It only carries: opening stays with the player.
public partial class PeelStudio {
 class Robot68{public Transform root,body,head,armL,armR,legL,legR,key,lamp;}
 Robot68 MakeRobot68(Transform p){
  var r=new Robot68{root=p};Material red=Paint("CE3B2C",.6f),dark=Paint("8E241A",.5f),blue=Paint("2F72B0",.6f),cream=Paint("FFF1CF",.35f),gold=Paint("E0A63A",.95f),silver=Paint("CFD6D8",.95f),black=Paint("1B1A1C",.5f),glow=Paint("FFE28A",0,3);
  for(int s=-1;s<=1;s+=2){var leg=Group(p,s<0?"legL":"legR",P(.115f*s,.27f,0));Round(leg,red,0,-.10f,0,.15f,.24f,.16f,.02f);Box(leg,gold,0,-.045f,-.082f,.10f,.015f,.006f);Round(leg,dark,0,-.225f,-.03f,.18f,.085f,.25f,.025f);if(s<0)r.legL=leg;else r.legR=leg;}
  var b=r.body=Group(p,"body",P(0,.27f,0));Round(b,red,0,.175f,0,.44f,.35f,.27f,.03f);Box(b,dark,0,.01f,0,.40f,.03f,.24f);
  Round(b,cream,0,.225f,-.137f,.30f,.17f,.012f,.015f);for(int k=0;k<8;k++)Ball(b,red,.036f*Sin(k*PI/4),.225f+.036f*Cos(k*PI/4),-.146f,.019f,.019f,.005f);Ball(b,gold,0,.225f,-.149f,.016f,.016f,.005f);
  for(int s=-1;s<=1;s+=2){Cyl(b,gold,.085f*s,.075f,-.137f,.046f,.014f,true);Cyl(b,cream,.085f*s,.075f,-.146f,.036f,.012f,true);Box(b,black,.085f*s+.008f,.083f,-.154f,.007f,.036f,.004f).localEulerAngles=P(0,0,-35*s);Ball(b,silver,.195f*s,.32f,-.137f,.012f,.012f,.006f);Ball(b,silver,.195f*s,.045f,-.137f,.012f,.012f,.006f);}
  var h=r.head=Group(b,"head",P(0,.37f,0));Cyl(h,silver,0,.01f,0,.07f,.06f);Round(h,red,0,.145f,0,.32f,.22f,.25f,.03f);for(int s=-1;s<=1;s+=2){Cyl(h,gold,.078f*s,.165f,-.128f,.060f,.016f,true);Cyl(h,cream,.078f*s,.165f,-.138f,.050f,.014f,true);Cyl(h,black,.078f*s,.165f,-.147f,.022f,.010f,true);var ear=Cyl(h,gold,.175f*s,.145f,0,.045f,.05f);ear.localEulerAngles=P(0,0,90);}
  Round(h,cream,0,.070f,-.128f,.18f,.042f,.010f,.01f);for(int i=0;i<7;i++)Box(h,black,-.075f+.025f*i,.070f,-.135f,.008f,.034f,.004f);Cyl(h,silver,0,.28f,0,.010f,.07f);r.lamp=Ball(h,glow,0,.325f,0,.030f);
  for(int s=-1;s<=1;s+=2){var m=s<0?red:blue;var arm=Group(b,s<0?"armL":"armR",P(.255f*s,.285f,0));Ball(arm,gold,0,0,0,.055f);Round(arm,m,.02f*s,-.10f,0,.085f,.17f,.10f,.02f);Ball(arm,silver,.02f*s,-.195f,0,.040f);Round(arm,m,.02f*s,-.265f,-.02f,.075f,.13f,.09f,.02f);for(int q=-1;q<=1;q+=2)Box(arm,silver,.02f*s+.026f*q,-.355f,-.03f,.018f,.07f,.05f).localEulerAngles=P(0,0,-12*q);if(s<0)r.armL=arm;else r.armR=arm;}
  r.key=Group(b,"key",P(0,.20f,.135f));Cyl(r.key,gold,0,0,.045f,.012f,.09f,true);for(int s=-1;s<=1;s+=2)Ball(r.key,gold,.055f*s,0,.09f,.055f,.040f,.010f);
  return r;
 }
 static readonly V Crate68=P(3.12f,0,.42f);
 Robot68 helper68;Transform helperBox68;readonly Transform[] helperBall68=new Transform[32],helperHeld68=new Transform[6];int helperStep68,helperHands68,helperShown68=-1;float helperAge68,helperWalk68,helperYaw68;V helperAt68=P(3.1f,0,1.4f),helperGoal68,helperFrom68;bool helperOut68;
 int Help68=>d.up63[7];
 bool Helper68On=>trial&&!tour&&d.item63[12]>0;
 int HelperCarry68=>1+Help68;
 int HelperCap68=>6+4*Help68;
 float HelperPace68=>.95f*(1+.16f*Help68);
 string HelperText68(int l)=>(1+l)+" 個ずつ運ぶ・箱に "+(6+4*l)+" 個";
 int HelperRoom68=>Max(0,Min(HelperCap68,Needed)-d.helper68);
 void HelperMake68(){
  helperBox68=Group(world,"ロボットの箱",Crate68);Material wood=Paint("C08A4E",.25f,12),dark=Paint("8A5A30",.2f,12);
  for(int s=-1;s<=1;s+=2){for(int i=0;i<3;i++){Box(helperBox68,wood,0,.085f+.135f*i,.33f*s,.80f,.115f,.03f);Box(helperBox68,wood,.39f*s,.085f+.135f*i,0,.03f,.115f,.66f);}for(int q=-1;q<=1;q+=2)Box(helperBox68,dark,.37f*s,.22f,.305f*q,.05f,.44f,.05f);}Box(helperBox68,dark,0,.03f,0,.78f,.03f,.64f);
  Round(helperBox68,Paint("2F72B0",.4f),0,.235f,-.355f,.56f,.17f,.02f,.02f);Word(helperBox68,"ロボット便",P(0,.235f,-.372f),.115f);Shadow(helperBox68,0,.012f,0,1.3f,1.1f);
  for(int i=0;i<helperBall68.Length;i++){int row=i/12,k=i%12;var t=helperBall68[i]=Form(helperBox68,ballMesh63[i%6],stockPlastic,P(-.27f+.18f*(k%4)+.05f*(row%2),.115f+.15f*row,-.20f+.20f*(k/4)),V.one*.115f);t.localEulerAngles=P(i*47,i*91,0);t.gameObject.SetActive(false);}
  var g=Group(world,"青い腕のロボット",helperAt68);helper68=MakeRobot68(g);g.localScale=V.one*.98f;Shadow(g,0,.012f,0,.75f,.62f);
  for(int i=0;i<helperHeld68.Length;i++){helperHeld68[i]=Form(g,ballMesh63[i],stockPlastic,P(0,1.10f+.20f*i,0),V.one*.12f);helperHeld68[i].gameObject.SetActive(false);}
 }
 // the crate comes along when the counter is used
 void HelperPour68(){
  if(!Helper68On||d.helper68<=0||d.floor!=d.bottom)return;int want=Min(d.helper68,Needed);d.helper68=0;
  while(want>0&&d.pending==0){if(pileDirty)BuildPile();if(exposed.Count==0)break;int id=0;float high=-99;for(int i=0;i<exposed.Count;i++){float y=Visible(exposed[i]).y;if(y>high){high=y;id=i;}}
   Orb pick=exposed[id];BeginFall50();V centre=Current58(pick.col,pick.key/Cells);int got=0;for(int j=0;j<want&&Piled>0;j++){int col=pick.col,layer=pick.key/Cells;if(j>0)Near58(centre,out col,out layer);if(col<0)break;d.bag.Add(d.stack[col][layer]-'0');Remove58(col,layer);got++;}
   want-=got;pileDirty=dirty=true;if(got==0)break;}
 }
 bool HelperBlock68(V p)=>Helper68On&&helperOut68&&Abs(p.x-Crate68.x)<.62f&&Abs(p.z-Crate68.z)<.54f&&!(Abs(eye.x-Crate68.x)<.62f&&Abs(eye.z-Crate68.z)<.54f);
 void Helper68Tick(float dt){
  bool on=Helper68On&&!d.rooftop;if(on&&helper68==null)HelperMake68();if(helper68==null)return;
  bool see=on&&!riding;if(helper68.root.gameObject.activeSelf!=see){helper68.root.gameObject.SetActive(see);helperBox68.gameObject.SetActive(see);}if(!see)return;
  if(!helperOut68){helperOut68=true;if(d.helperMet68==0){d.helperMet68=1;dirty=true;Tell("青い腕のロボットが、開封台の横で手伝いはじめた！");}Voice63("robo",.9f);helperStep68=0;helperAge68=0;helperGoal68=P(3.0f,0,1.5f);}
  if(d.floor==d.bottom)d.helper68=Clamp(d.helper68,0,Max(0,Needed));bool work=d.floor==d.bottom&&opening==0&&HelperRoom68>0;
  helperAge68+=dt;float swing=0,reach=0;V to=helperGoal68-helperAt68;to.y=0;bool there=to.magnitude<.05f;
  switch(helperStep68){
   case 0: // on the way to the heap, or waiting beside the crate
    if(!work&&helperHands68==0){helperGoal68=P(3.95f,0,.65f);if(there){float want=Atan2(eye.x-helperAt68.x,eye.z-helperAt68.z)*Rad2Deg+180;helperYaw68=MoveTowardsAngle(helperYaw68,want,dt*140);reach=.30f*Max(0,Sin(helperAge68*2.1f));}else swing=1;break;}
    if(helperGoal68.z<2){float x=Clamp(2.2f+2.4f*Sin(helperAge68*13.7f+d.done),-.4f,5.2f);helperGoal68=P(x,0,3.02f);}
    if(there){helperStep68=1;helperAge68=0;}else swing=1;break;
   case 1: // one after another onto its hands
    helperYaw68=MoveTowardsAngle(helperYaw68,180,dt*400);reach=Abs(Sin(helperAge68*PI/.42f));
    if(helperAge68>.42f){helperAge68=0;if(helperHands68<Min(HelperCarry68,HelperRoom68)){helperHands68++;if((helperAt68-eye).magnitude<7&&!AtDesk)Pitch63(tap,.10f,1.5f+.1f*helperHands68);}if(helperHands68>=Min(HelperCarry68,HelperRoom68)){helperStep68=2;helperGoal68=Crate68+P(0,0,.86f);}}break;
   case 2:if(there){helperStep68=3;helperAge68=0;}else swing=1;break;
   default:helperYaw68=MoveTowardsAngle(helperYaw68,0,dt*400);
    if(helperAge68>.22f){helperAge68=0;if(helperHands68>0){helperHands68--;if(d.floor==d.bottom&&HelperRoom68>0){d.helper68++;dirty=true;}if((helperAt68-eye).magnitude<7&&!AtDesk)Pitch63(tap,.12f,.9f);}else{helperStep68=0;helperGoal68=P(3,0,1.5f);}}break;
  }
  if(swing>0){float pace=HelperPace68*dt;if((flat68(eye)-helperAt68).magnitude<.75f&&!AtDesk)pace*=.25f;helperAt68+=to.normalized*Min(pace,to.magnitude);helperYaw68=MoveTowardsAngle(helperYaw68,Atan2(to.x,to.z)*Rad2Deg+180,dt*320);helperWalk68+=dt*8.5f*(1+.10f*Help68);}
  float s=Sin(helperWalk68)*swing;bool hold=helperHands68>0;var h=helper68;
  h.root.localPosition=helperAt68+V.up*(.018f*Abs(Cos(helperWalk68))*swing);h.root.localEulerAngles=P(0,helperYaw68,5.5f*s);
  h.legL.localEulerAngles=P(24*s,0,0);h.legR.localEulerAngles=P(-24*s,0,0);h.armL.localEulerAngles=P(hold?-172:-26*s-110*reach*(helperStep68==1?1:0),0,hold?-14:0);h.armR.localEulerAngles=P(hold?-172:26*s-(helperStep68==0?150:110)*reach,0,hold?14:0);
  h.head.localEulerAngles=P(0,9*Sin(helperAge68*1.1f)*(1-swing),0);h.key.Rotate(0,0,dt*(swing>0?260:60),Space.Self);
  for(int i=0;i<helperHeld68.Length;i++){bool q=i<helperHands68;if(helperHeld68[i].gameObject.activeSelf!=q)helperHeld68[i].gameObject.SetActive(q);if(q)helperHeld68[i].localPosition=P(.022f*(i+1)*s,1.14f+.205f*i,.010f*(i+1)*Cos(helperWalk68*.5f)*swing);}
  if(helperShown68!=d.helper68){helperShown68=d.helper68;for(int i=0;i<helperBall68.Length;i++)helperBall68[i].gameObject.SetActive(i<d.helper68);}
 }
 static V flat68(V v)=>new V(v.x,0,v.z);
 void HelperReset68(){helperHands68=0;helperStep68=0;helperOut68=false;helperAt68=P(3.1f,0,1.4f);}
}
