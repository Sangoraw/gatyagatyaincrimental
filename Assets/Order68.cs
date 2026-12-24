using UnityEngine;
using static UnityEngine.Mathf;
// The loudspeakers of the closed shop still work now and then: a department asks for capsules of one colour. There is no clock and
// nothing to lose; picking the colour that was asked for fills the slip, and a scoop aimed at that colour gathers its own kind first.
// The words are provisional: change them here. {c} is the colour.
public partial class PeelStudio {
 // put away for now (the user, 2026-12-24); true brings the whole thing back
 static bool orders68On=false;
 static readonly string[][] orderLine68={
  new[]{"開店の花かごを、{c}色で作ります","くす玉に、{c}色の紙吹雪を入れます","入口の飾りを、{c}色にします"},
  new[]{"{c}色のコップが、品切れです","おまけの石けんを、{c}色で包みます","食器棚の見本を、{c}色にします"},
  new[]{"{c}色のボタンが、足りません","夏帽子の飾りを、{c}色にします","ショーウインドーを、{c}色で飾ります"},
  new[]{"{c}色のクッションが、あと少しで揃います","子ども部屋の見本を、{c}色にします","窓辺の飾りに、{c}色を使います"},
  new[]{"{c}色の電球が、切れてしまいました","ネオンの看板を、{c}色にともします","テレビ売り場に、{c}色の札を並べます"},
  new[]{"{c}色の風船を、待っている子がいます","積み木のお城に、{c}色が足りません","つるし飾りを、{c}色で縫います"},
  new[]{"クリームソーダが、{c}味だけ売り切れです","お子様ランチのゼリーを、{c}色にします","ショーケースの見本を、{c}色で並べます"},
  new[]{"輪投げの的を、{c}色でそろえます","ボールすくいに、{c}色を浮かべます","{c}色の景品が、足りません"}};
 static readonly string[] orderThanks68={"おかげさまで、そろいました","たしかに、お預かりしました","お客さまも、お喜びです"};
 int pickTone68=-1,orderPay68,orderStep68=99,orderWay68=1;float orderSay68=99,orderDone68=99,orderBump68,orderNote68;string orderText68="";
 bool Order68=>trial&&orders68On&&d.orderNeed68>0;
 int OrderPay68=>Max(4,(int)Min(1.2e9f,(d.floor==7?14:d.floor==6?20:30)*Base63*Mult63));
 // the cards at the top stand between the floor's ticket and the purse
 float CardW68=>Min(640,W-262-350-24);float CardX68(float w)=>(350+W-262)/2-w/2;
 int OrderTop68=>ShownLoose>0?168:122;   // under the slip of the empties when there is one
 // the lights are back: nobody has to ask any more
 void OrderEnd68(){d.orderNeed68=d.orderHave68=0;}
 void Chime68(int way){orderStep68=0;orderWay68=way;orderNote68=0;}
 void Order68Tick(float dt){
  if(!trial||d==null)return;orderSay68+=dt;orderDone68+=dt;orderBump68*=Exp(-dt*9);
  if(!orders68On){if(d.orderNeed68>0){OrderEnd68();dirty=true;}return;}
  if(orderStep68<4){orderNote68-=dt;if(orderNote68<=0){float[] up={1,1.26f,1.498f,2};Pitch63(bell,.42f,up[orderWay68>0?orderStep68:3-orderStep68]);orderStep68++;orderNote68=.27f;}}
  if(Order68||d.rooftop||d.floor>d.bottom||AtDesk||menu!=Page.None||opening!=0||riding||recall68>=0||letter>=0||watch66||giantIn68||giantBurst68>=0||rushOver67<3.2f||titleClock>0||lostAge68<4.7f||orderDone68<6||jackpot63>=0)return;
  int opened=d.done-Skip63;if(opened<30||d.done<d.orderAt68)return;
  int need=Clamp(RoundToInt(BagMax*.45f),4,24);if(Piled<need*10||Needed<need*2){d.orderAt68=d.done+20;return;}
  var seen=new int[6];foreach(var o in exposed)if(o.tone>=0&&o.tone<6)seen[o.tone]++;int all=0;foreach(int n in seen)all+=n;if(all<12)return;
  int r=Next(all),tone=0;while(tone<5&&(r-=seen[tone])>=0)tone++;
  d.orderTone68=tone;d.orderNeed68=need;d.orderHave68=0;orderText68=orderLine68[d.floor][Next(3)].Replace("{c}",colorNames[tone]);orderSay68=0;Chime68(1);dirty=true;
 }
 // called with what went into the basket by hand
 void OrderTake68(int n){
  if(!Order68||n<=0||d.floor>d.bottom)return;d.orderHave68=Min(d.orderNeed68,d.orderHave68+n);orderBump68=1;dirty=true;
  if(d.orderHave68<d.orderNeed68){Pitch63(sparkle,.30f,.9f+.5f*d.orderHave68/d.orderNeed68);return;}
  orderPay68=OrderPay68;Earn68(orderPay68,false);d.orders68++;orderText68=orderThanks68[d.orders68%orderThanks68.Length];d.orderNeed68=d.orderHave68=0;d.orderAt68=d.done+d.bag.Count+(d.floor==7?35:d.floor==6?55:80);orderDone68=0;orderSay68=99;Chime68(-1);Voice63("coins",.6f,1.1f);
 }
 void Order68Hud(){
  if(d.rooftop||riding||opening!=0||AtDesk||rushOver67<2.6f||menu!=Page.None||d.floor>d.bottom&&orderDone68>3.4f)return;
  if(orderSay68<5.2f&&Order68||orderDone68<3.4f){
   bool done=orderDone68<3.4f;float t=done?orderDone68:orderSay68,end=done?3.4f:5.2f,a=Smooth(t/.25f)*Smooth((end-t)/.35f),w=CardW68,h=92,x=CardX68(w),y=78;
   Pad(x+4,y+6,w,h,"0C1514",.4f*a,8);Pad(x,y,w,h,done?"F7EBCD":"14403D",.97f*a,8);Pad(x,y,w,4,"FFCB33",a,2);
   if(a>.6f){Txt("館 内 放 送",x+22,y+10,150,26,15,done?"A5432C":"FFCB33",true);Txt(orderText68,x+22,y+30,w-44,32,22,done?"412D22":"FFF6DC",true);
    Txt(done?"お礼　＋"+Coin68(orderPay68)+" コイン":colorNames[d.orderTone68]+"のカプセルを "+d.orderNeed68+" 個、カゴへお願いします",x+22,y+60,w-44,26,16,done?"1F6B66":"A9DCD0",true);}
  }
  if(Order68&&orderSay68>.6f){
   float x=W-262,y=OrderTop68,b=orderBump68;PatchAt(ticketBlue,new Rect(x,y,245,46));float s=26+7*b,cx=x+27,cy=y+23;
   Pad(cx-s/2-2,cy-s/2-2,s+4,s+4,"0C1B33",1,RoundToInt((s+4)/2));Pad(cx-s/2,cy-s/2,s,s,"F2EDDF",1,RoundToInt(s/2));Pad(cx-s/2,cy,s,s/2,colors[d.orderTone68],1,RoundToInt(s/4));
   Txt(colorNames[d.orderTone68]+"を",x+50,y+4,100,38,17,Paper,true);Txt(d.orderHave68+" / "+d.orderNeed68+" 個",x+130,y+4,108,38,RoundToInt(18+4*b),b>.2f?Sun:BoardLemon);
  }
 }
}
