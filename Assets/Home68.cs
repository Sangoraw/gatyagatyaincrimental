using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// What was found twice can go home. One of the two stays on the shelf, the other is posted to the one who put it in a capsule;
// some capsules later a postcard comes back, with a line, some coins, and it is pinned on the board at the back of the shelf.
// The lines are provisional: change them here. The first of every six belongs to the story and stays.
public partial class PeelStudio {
 static readonly string[] reply68={
  "","もう使えないコインを、孫が貯金箱に入れました。","あれから四十年。的は、まだ倒れていません。","何の鍵か、思い出せません。それでも、うれしい。","のぞいたら、店の明かりが、まだ中にありました。","迷子だった子は、おまわりさんになりました。",
  "","曲がったまま、今朝のコーヒーに使いました。","カレー一枚、まだ出してもらえますか。","舌で結べました。六十二歳です。","広げずに、仏壇に置きました。","孫と作りました。やっぱり、少し焦げました。",
  "","畳はもうないので、廊下を走らせました。","ひもの巻き方を、手が覚えていました。","はなちゃん、おかえり。","巻く物はないけれど、朝いちばんに巻いています。","夕焼けの続きを描きました。",
  "","つまみだけ回しています。あの歌が、聞こえる気がして。","つきました。まだ、つくんですね。","もちろん空っぽです。でも、宝物です。","今度は、好きな人と聞きました。妻です。","三十秒待つ時間が、好きでした。",
  "","吊るして揺らしたら、家の時計まで動きました。","あのとき足が見えていたのは、私です。","引き出しが、三十年ぶりに開きました。","猫は代わりましたが、また同じところで寝ています。","まだ写真がなかったので、今日、撮りました。",
  "","母の服に、付け直しました。よく似合います。","今年の夏は、これで帽子をかぶります。","指に入りませんでした。祖母は、小さな人でした。","測ったら、父より二センチ、高くなっていました。","編みかけの続きを始めました。三月までに。",
  "","欠けたところが、ぴったり口に合いました。","祖母の字の隣に、私の名前も書きました。","汽車の、いちばん後ろにつなぎました。","名前を思い出しました。「かめきち」です。","三分が、短くなっていました。",
  "","ふうっと吹いたら、ちゃんと回りました。","ふたを開けたら、母が立っていました。","今度は、渡せました。","「着きました」とだけ、書いて出します。","一度だけ鳴らしました。妻が「はい」と返事をしました。"};
 const int MailAfter68=18,Homes68=ItemKinds63-ItemKinds63/6;   // capsules until the postcard comes; how many kinds can go home
 bool CanHome68(int id)=>id%6!=0&&d.item63[id]>1&&d.home68[id]==0;
 int Waiting68{get{int n=0;for(int i=0;i<ItemKinds63;i++)if(CanHome68(i))n++;return n;}}
 int Posted68{get{int n=0;foreach(int v in d.home68)if(v==1)n++;return n;}}
 int Replied68{get{int n=0;foreach(int v in d.home68)if(v==2)n++;return n;}}
 int Kept68(int id)=>d.item63[id]-(d.home68[id]>0?1:0);
 int Thanks68=>Max(1,(int)Min(1.2e9f,30*Base63*Mult63));
 readonly Transform[] pinned68=new Transform[ItemKinds63];
 int mail68=-1,mailPay68;float mailAge68,mailRest68;bool hinted68;
 bool SendHome68(int id){
  if(!CanHome68(id))return false;
  if(Posted68==0)d.mailAt68=d.opens63+MailAfter68;
  d.home68[id]=1;dirty=true;Voice63("swap",.45f,1.25f);return true;
 }
 void SendAll68(){int n=0;for(int i=0;i<ItemKinds63;i++)if(SendHome68(i))n++;if(n>0)Save();}
 void PinRefresh68(){for(int i=0;i<ItemKinds63;i++)if(pinned68[i])pinned68[i].gameObject.SetActive(d.home68[i]==2);}
 int later68=-1;   // a memory waiting until the player stands up from the counter
 string NoGate68=>Lit63?"正面玄関へ　　二枚の半券を、合わせてみよう":Needed>0?"山からあと "+Needed+" 個取り出そう":d.bag.Count>0?"カゴに残ったカプセルを、開封台で開けよう":Loose>0?"空カプセルを「屋上ゆき」の木箱に入れよう":"L で明かりを戻そう";
 // the postcard: comes while the hands are at work, never over a page, a memory or the great prize
 void Mail68Tick(float dt){
  if(!trial||d==null||d.home68==null)return;
  if(later68>=0&&!AtDesk&&menu==Page.None&&opening==0&&!riding){int f=later68;later68=-1;if(!d.rooftop&&f==d.floor)StartRecall68(f);return;}
  if(mail68>=0){if((rushOver67>=2.6f||rush67)&&giantSay68>=3.4f&&show70<0)mailAge68+=dt;if(mailAge68>8.5f)mail68=-1;return;}
  if(menu!=Page.None||opening!=0||recall68>=0||letter>=0||riding||aboard||jackpot63>=0||rush67||AtDesk&&prize>=0&&memory63>=0)return;
  mailRest68+=dt;
  if(!hinted68&&Waiting68>0&&Posted68==0&&Replied68==0&&!AtDesk&&toastTime<=0){hinted68=true;Tell("重なった品は、棚から持ち主に返せる　（B）");}
  if(Posted68==0||mailRest68<(d.done>=Count?5:2)||d.done<Count&&d.opens63<d.mailAt68)return;
  int id=-1;for(int i=0;i<ItemKinds63&&id<0;i++)if(d.home68[i]==1)id=i;
  d.home68[id]=2;d.mailAt68=d.opens63+MailAfter68;mailRest68=0;mailPay68=Thanks68;Earn68(mailPay68,false);mail68=id;mailAge68=0;PinRefresh68();dirty=true;Save();Voice63("ding",.7f,.9f);
 }
 // under whatever stands at the top right, and clear of the cards in the middle
 float Mail68Top=>Max(Order68&&d.floor<=d.bottom?OrderTop68+58:ShownLoose>0?168:132,!AtDesk&&(orderDone68<3.4f||Order68&&orderSay68<5.2f||giantSay68<3.4f&&giantIn68||giantBurst68>1.7f||lostAge68<4.6f)?206:0);
 void Mail68Hud(){
  if(mail68<0||show70>=0||giantSay68<3.4f||rushOver67<2.6f&&!rush67||menu!=Page.None||opening!=0||recall68>=0||letter>=0||d.rooftop&&!Restored)return;
  float a=Smooth(mailAge68/.3f)*Smooth((8.5f-mailAge68)/.4f),w=452,h=158,x=W-w-18+40*(1-a),y=Mail68Top;if(a<=.02f)return;
  Pad(x+4,y+6,w,h,"2A1410",.4f*a,4);Pad(x,y,w,h,"FBF4DF",a,4);Pad(x,y,w,30,"B3261E",.92f*a,4);
  if(a<.6f)return;
  Txt("町から、はがきが届いた",x+14,y,w-28,30,16,"FFF3C4",true);
  Pad(x+w-52,y+36,36,42,"FFFFFF",1,2);Pad(x+w-50,y+38,32,38,giantTint68[7-mail68/6],1,1);Txt("八花",x+w-52,y+36,36,30,13,"FFF6D9");Txt((8-mail68/6)+"階",x+w-52,y+55,36,20,11,"FFF6D9");
  Txt(itemName63[mail68]+"の持ち主より",x+18,y+40,w-96,26,15,"7A5A48",true);
  Txt(reply68[mail68],x+18,y+80,w-36,30,Min(19,FloorToInt((w-40f)/reply68[mail68].Length)),"412D22",true);
  Txt("＋"+Coin68(mailPay68)+" コイン　　もらえるコイン ＋10%",x+18,y+h-34,w-36,28,16,"1F6B66",true);
 }
 // the board at the back of the shelf: a column for each floor
 void Board68(Transform p,Material wood){
  Material cork=Paint("B98A55",.06f),card=Paint("FBF1D8",.05f),pin=Paint("C5342B",.45f);
  Box(p,wood,0,1.36f,.315f,2.28f,2.42f,.03f);Box(p,cork,0,1.36f,.332f,2.16f,2.3f,.02f);
  Word(p,"町 か ら の は が き",P(0,2.79f,.145f),.21f,"FFF6D9",180);
  string[] tint={"D7604A","E0A23C","4F9C8E","4B76A8","8A5C92","D98BA0","6E8F4A","C24A3C"};
  for(int id=0;id<ItemKinds63;id++)if(id%6!=0){
   int c=id/6,r=id%6-1;var g=Group(p,"Postcard "+id,P(.91f-.26f*c,2.27f-.435f*r,.345f));g.localRotation=Quaternion.Euler(0,180,((id*37)%11-5)*1.1f);
   Box(g,card,0,0,0,.215f,.33f,.006f);Box(g,Paint(tint[c],.08f),0,.075f,-.004f,.18f,.13f,.004f);Box(g,Paint("9A8468",.05f),-.01f,-.045f,-.004f,.15f,.010f,.003f);Box(g,Paint("9A8468",.05f),-.02f,-.080f,-.004f,.13f,.010f,.003f);Box(g,Paint("9A8468",.05f),-.035f,-.115f,-.004f,.10f,.010f,.003f);
   Cyl(g,pin,0,.145f,-.012f,.022f,.012f);pinned68[id]=g;}
  PinRefresh68();
 }
}
