using V=UnityEngine.Vector3;
using UnityEngine;
using static UnityEngine.Mathf;
public partial class PeelStudio {
 readonly RenderTexture[] snapshots=new RenderTexture[4];
 const int FinalTicket=6,FinalNote=7;
 int letter=-1;
 readonly string[][] messages={
  new[]{"八月三十一日　取り壊しの前日","妻が亡くなって、家を片づけていたら、","財布の小銭入れから観覧車の半券が出てきた。","裏には、春子の字で「十時に、いつもの席」。","","明日、八花百貨店は取り壊される。","頼まれたのは、売り場を埋めたガチャの片づけ。","ひとつずつ開けて、中身と殻を分けるだけだ。"},
  new[]{"八月三十一日　午前十時","赤いかごが下りてくる。隣の席には麦わら帽子。","帽子の下に、小さく畳んだ手紙があった。","","『もし私が先に来てても、探さないでね。","  あなた、すぐ迷子になるから。","  今度はあの子を乗せてあげて。　春子』",""},
  new[]{"九月一日　町の写真館","孫が僕の袖を引いた。「ばあば、どっち？」","「帽子の子。隣で泣いてるのが、じいじ」","","町のみんなの写真でいっぱいの店先に、ガチャが一台。","帰りぎわ、僕は孫の目の高さまでしゃがんだ。","「ねえ、これ、一緒に回さない？」","来年の八月三十一日も、十時に、ここで。"},
  new[]{"一階　伝言板の裏書き","迷子を預かると、いつもこの時計を指さした。","ここで待っていれば、きっと会えるから、と。","","今日、板を裏返したら小さな鉛筆の字があった。","「まいごのおじさんへ。あのとき、ありがとう」","","僕はこの仕事が、ほんとうに好きだった。"},
  new[]{"三階　写真に写らなかった人","写真を撮ったのは、隣の帽子売り場の青年だった。","翌週、焼き増しした写真を取りに行くと、","靴売り場のレジの横にも一枚、飾ってあった。","","「七歩も歩いた子ですよ」と青年は、","僕らの娘のことを、来る人みんなに話していた。",""},
  new[]{"七階　もう一本の旗","閉店の日、料理長が僕らに旗を二本くれた。","夕飯のあと、春子はその日の旗を弁当箱にしまった。","","台所の戸棚を開けたら、輪ゴムで束ねた旗の中に","見覚えのない国がひとつ。","","黄色い紙に、娘が描いた家族三人の顔。"},
  new[]{"正面玄関　開店一分前","「ねえ、これ、一緒に回さない？」","迷子の僕に、春子が初めてかけてくれた言葉だ。","あのときのガチャは、小さな赤い観覧車だった。","","妻の財布の半券と、僕の引き出しの半券。","折り目を伸ばして合わせると、裏に春子の字。","「忘れ物係さんへ」"},
  new[]{"春子の字","『同じのが出ても、日付は違うでしょ。","　だから私、ひとつも捨てられなかったの。","　閉店の日、みんなにもひとつずつお願いしたよ。","　いつか、ここを片づける人のために。』","","あれは、町のみんなが僕に残してくれた、","一万個のタイムカプセルだった。"},
  // the letters of the trial, one a floor (provisional words)
  new[]{"八階　忘れ物係の日誌","忘れ物は、今日も三つ。","コルク玉、ビー玉、片方だけの手袋。","取りに来る人は、たいてい物より先に話をする。","だから札には、その話も書いておく。","","いちばん古い札は、昭和四十年。","「観覧車の半券。持ち主は、僕」"},
  new[]{"六階　柱の絵","修理代の絵は、いつも柱に貼った。","猫、ロケット、知らないおじさん。どれも上手い。","青い腕のロボットの絵だけは、二枚ある。","一枚は、直した年。もう一枚は、閉店の日。","","二枚目のロボットは、花束を持っていた。","裏に「右手、まだ動いています」。"},
  new[]{"五階　ビデオの続き","床と靴のビデオには、続きがあった。","カメラを止め忘れて、三分間。","花火の音。誰かの笑い声。傘のしずく。","","「来年も来ようね」と、春子の声。","僕の返事は、花火に負けて聞こえない。","たぶん、いつもの「うん」だ。"},
  new[]{"四階　配達のおじさん","ソファを運んできた人の名前は、配達票で知った。","二十年前、迷子の僕をおぶって","一階の時計まで下りてくれた人だ。","","「重くなったねえ」と、おじさんは笑った。","帰りぎわ、春子は麦茶を二杯出した。","一杯は、あの日の僕の分だという。"},
  new[]{"二階　窓のふたつの跡","掃除の人は、窓の丸い跡を拭かずにいた。","「子供さんの鼻の高さでしょう。","　毎年、ちがう跡がつくんです」","","五十年あまりたって、同じ窓に立ってみた。","赤い屋根も、白い家も、もう見えない。","それでも、指は同じところをさした。"},
  // after her letter, from the second summer on: the last page of the journal, the answer to the one on the 8th floor (provisional words)
  new[]{"忘れ物係の日誌　最後の頁","忘れ物は、今日でおしまい。","棚の札を、はじめからもう一度読んだ。","コルク玉にも、小さな鍵にも、短いクレヨンにも、","だれかの夏が、ひとつずつ入っていた。","","いちばん古い札だけ、書き直しておく。","「観覧車の半券。持ち主は、ふたり」"}
 };
 const int LastPage68=13;
 void FamilyPrints(){
  var src=Resources.Load<Texture2D>("Family32");
  var target=RenderTexture.active;
  for(int i=0;i<4;i++){
   snapshots[i]=new RenderTexture(612,612,0);
   Graphics.Blit(src,snapshots[i],new Vector2(.49f,.49f),new Vector2(i%2*.5f+.005f,(1-i/2)*.5f+.005f));
  }
  RenderTexture.active=target;
 }
 int NearbyLetter(){
  if(AtDesk||menu!=Page.None||album||paused||riding||opening!=0||recall68>=0)return -1;
  if(d.rooftop)return (tour?previewDay:d.finish)?1:0;
  if(trial&&!tour){V gap=NoteAt68-eye;gap.y=0;return Restored&&d.floor>=Last63&&gap.magnitude<2.7f&&V.Dot(gap.normalized,Quaternion.Euler(0,yaw,0)*V.forward)>.72f?d.floor==7?8:d.floor==6?5:d.floor==5?9:d.floor==4?10:d.floor==3?11:d.floor==2?4:d.floor==1?12:3:-1;}
  if(d.floor==0&&Abs(eye.x+12)<5.8f&&eye.z>20)return 3;
  if(eye.x>18&&d.floor==2)return 4;
  if(eye.x>18&&d.floor==6)return 5;
  return -1;
 }
 void TurnLetter(int id){
  letter=id;
  if(id>=0)Play(id==2?grandChime:tears[4],.42f);
 }
 void NextLetter(){
  if(letter==FinalTicket){TurnLetter(FinalNote);return;}
  if(letter==FinalNote){
   TurnLetter(-1);
   if(!tour){
    d.finish=true;d.visited=0;Discover(false);dirty=true;
    Show(Page.Clear);BeginDay();Save();
   }
   return;
  }
  bool last=trial&&!tour&&d.finish,more=last&&letter==2&&d.lap68>0,over=last&&(letter==2&&!more||letter==LastPage68);TurnLetter(letter==1?2:more?LastPage68:-1);if(over){d.ended63=true;dirty=true;Save();Show(Page.Gate);}
 }
 bool StandNote68=>trial&&!tour&&!d.rooftop;   // the letters on the floors are read with the key for everything else
 bool LetterInput(){
  if(letter>=0){
   if(Input.GetKeyDown(KeyCode.Escape))TurnLetter(-1);
   else if(Input.GetKeyDown(KeyCode.T)||trial&&Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Space)||Input.GetMouseButtonDown(0))NextLetter();
   return true;
  }
  if(StandNote68){if(!Input.GetKeyDown(KeyCode.E)||menu!=Page.None||target!=0||AtDesk||riding||opening!=0)return false;}
  else if(!Input.GetKeyDown(KeyCode.T)||trial&&(menu!=Page.None||Pip63))return false;
  int id=NearbyLetter();if(id<0)return false;
  TurnLetter(id);return true;
 }
 void LetterHUD(){
  if(letter<0){
   int id=NearbyLetter();if(id<0||clean||StandNote68&&(target!=0||riding||opening!=0))return;
   float y=d.rooftop?H-136:H-176;
   Pad(W/2-151,y,302,37,"432A21",.9f,4);
   Txt((StandNote68?"E　":"T　")+(id==0?"ポケットの半券を見る":id==1?"帽子の下の手紙を読む":id==3?"町の伝言板を読む":trial?"残っていた手紙を読む":"売り場の写真を見る"),W/2-151,y,302,37,17,Sun);
   return;
  }
  float x=W/2-541,y0=H/2-244;
  Pad(0,0,W,H,"18100A",.68f);
  Pad(x,y0,1082,488,"F7EBCD",1,6);
  Pad(x+25,y0+26,432,436,"FFFDF4");
  if(letter==FinalTicket){
   PrintAt(prints[7],new Rect(x+38,y0+127,406,203));
   Txt("十時に、いつもの席",x+26,y0+342,430,45,21,"673E29");
  }else if(letter>=8)PrintAt(prints[letter==8?7:letter==9?5:letter==11?3:letter==12?1:letter==LastPage68?7:4],new Rect(x+38,y0+142,406,203));
  else PrintAt(snapshots[letter==FinalNote?0:letter==0?1:letter==1?0:letter==4?2:letter==3?1:3],new Rect(x+38,y0+38,406,406));
  var msg=messages[letter];
  Txt(msg[0],x+488,y0+28,575,60,27,"843428",true);
  for(int i=1;i<8;i++)Txt(msg[i],x+488,y0+70+40*i,580,38,19,"412D22",true);
  string next=trial&&!tour?"E　":"T　";Txt(letter==FinalTicket?next+"裏を読む":letter==FinalNote?next+"扉を開ける":letter==1?next+"翌日へ":letter==2&&trial&&!tour&&d.finish&&d.lap68>0?next+"日誌の最後の頁へ":next+"しまう",x+786,y0+407,269,53,18,"8A3827");
 }
}
