using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 const string Paper="FFF5DE",Dark="142751",Mint="A8F4DE",Sun="FFDC51",Dim="F1E4C8";
 float W,H;
 void Pad(float x,float y,float w,float h,string c=Dark,float a=.94f,int r=16)=>Panel(new Rect(x,y,w,h),c,a,r);
 void Txt(string s,float x,float y,float w,float h,int fs=18,string c=Paper,bool left=false)=>Label(s,new Rect(x,y,w,h),fs,c,left?TextAnchor.MiddleLeft:TextAnchor.MiddleCenter);
 bool Btn(string s,float x,float y,float w,float h,bool on=true,bool special=false){
  Rect r=new Rect(x,y,w,h);
  bool over=!filmingUI&&r.Contains(Event.current.mousePosition)&&on;
  PatchAt(over||special?ticketRed:ticketBlue,r,0,on?1:.39f);
  Txt(s,x,y,w,h,w<=120?15:17,over?BoardLemon:Paper);
  return !filmingUI&&on&&GUI.Button(r,GUIContent.none,GUIStyle.none);
 }
 void Cash(){
  if(trial){Cash63();return;}
  PatchAt(ticketBlue,new Rect(W-332,15,315,61),1);
  InkLabel("C",W-319,20,35,46,21,Sun);
  Txt(ShownCoins.ToString("N0"),W-279,21,96,45,19,Paper,true);
  InkLabel("★",W-179,22,31,46,18,Sun);
  Txt(d.medals.ToString("N0"),W-141,23,113,45,19,Paper,true);
 }
 void Counter(){
  LastHint55();
  if(ShownLeft<=100){
   int bump=RoundToInt(6*Sin(PI*Clamp01(pulseLeft/.49f)));
   Pad(21-bump,19-bump,189+bump*2,53+bump*2,ShownLeft<=10?"9B2439":Dark);
   Txt("残り  "+ShownLeft+" 個",21,19,189,53,24+bump,Sun);
  }
 }
 void Hud(){
  Cash();Counter();DrawRush();if(!AtDesk)FloorHud();
  if(trial){Pip63Draw();BigWin63();}
  if(!(trial&&AtDesk)&&(ShownLoose>0||ShownChips>0||Running||winTime>0)){
   float yy=trial?39:0;PatchAt(ticketBlue,new Rect(W-333,79+yy,317,44));
   string stock=(trial?"空カプセル ":"殻 ")+ShownLoose+" 個"+(trial?"":"　色玉 "+ShownChips+" 枚");
   Txt(stock+(Carnival?"　白玉 ＋"+d.take48+" 枚":Running?"　抽選中 "+queued:winTime>0?"　＋"+d.runPay+"枚":""),W-331,81+yy,313,38,16,Paper);
  }
  if(payTime>0&&AtDesk){
   for(int j=0;j<3;j++){
    float u=Clamp01((.59f-payTime-.065f*j)/.45f);if(u==0||u==1)continue;
    float x=Lerp(W*destination.x,W-165,u)+Sin(u*PI)*(j-1)*55;
    float y=Lerp(H*(1-destination.y+.172f),47,u)-85*Sin(u*PI);
    Pad(x-14,y-14,28,28,"FFC444",1);Txt("★",x-15,y-15,30,30,18,Paper);
   }
  }
  if(AtDesk&&trial)DeskHud63();
  else if(AtDesk){
   string label=Hand(5)>0&&(state==Step.Turn||state==Step.Peel)?"テープ係が準備中　"+FloorToInt(100*amount)+"%":state==Step.Turn?"左右に回して黄色い端を探す":state==Step.Peel?"横に引いてテープを剥がす    "+FloorToInt(100*amount)+"%":state==Step.Open?(dragging?"そのまま上に引く":"左ボタンを押して上に引く"):prize<0?(age<Wind2?"ギリッ…":"ギギギッ…")+"    上に引く    "+FloorToInt(100*age/Unlatch)+"%":age<Unlatch+ReleaseDelay?"ギッ…":Shell?ReturnLabel56():"カパッ！";
   PatchAt(ticketBlue,new Rect(W/2-295,H-104,590,88));
   Txt(label,W/2-284,H-98,568,43,21,Paper);
   Txt("Space  操作補助     /     Esc  台を離れる     /     Tab  設定",W/2-281,H-58,562,29,14,Dim);
   if(prize>=0&&age>=Unlatch+ReleaseDelay+.13f&&(earn>0||found!="")){
    if(found!=""){
     string detail=found+(bonusToys>1?"  ほか "+(bonusToys-1)+"点":"");
     Pad(W/2-246,20,492,51);Txt(detail+"   "+classes[Grade(prizeCode)],W/2-246,20,492,51,18,Sun);
    }
   }
   if(Shell&&!flight&&d.skill[4]==0){
    float x=W*destination.x,y=H*(1-destination.y);
    Pad(x-52,y-17,104,34);Txt("殻カゴ",x-52,y-17,104,34,15,Mint);
   }
  }else{
   if(!(trial&&(rushOver67<2.6f||lostShow68))){Pad(W/2-5,H/2-5,10,10,Dark,.95f,5);Pad(W/2-3,H/2-3,6,6,Paper,1,3);}
   if(!riding&&!(trial&&rushOver67<2.6f)&&(d.bag.Count>0||Loose>0)){
    bool recycle=d.bag.Count==0&&Loose>0;
    var at=roomCam.WorldToViewportPoint(recycle?trial?Mouth64+V.up*.45f:bingoPos+V.up*1.6f:desk+V.forward*Booth+V.up*.49f);
    float spotX=Clamp(at.x*W,91,W-91),spotY=Clamp(H-at.y*H,127,H-137);
    if(at.z<0){spotX=at.x>.5f?82:W-82;spotY=H*.52f;}
    if(target!=(recycle?trial?11:7:1)){
     bool atLeft=spotX<103;if(trial&&pipOpen63>.5f&&spotY>H-420&&spotX<530)spotX=530;
     Pad(spotX-67,spotY-16,134,32,Dark,.9f);
     string dest=recycle?trial?"屋上ゆき":"回収機":"開封台";
     Txt(atLeft?"◀  "+dest:spotX>W-103?dest+"  ▶":dest+"   ▼",spotX-67,spotY-16,134,32,15,Sun);
    }
   }
   if(hint!=""&&!(trial&&rushOver67<2.4f)){float hy=trial&&target==20?H*.70f-52:trial&&target==4?H/2+168:trial&&(target==11||target>=13||lostAim68&&target<0)?H/2+112:H/2+29;PatchAt(ticketBlue,new Rect(W/2-146,hy,292,43));Txt((target>0?"E   /   ":"")+hint,W/2-146,hy,292,43,17,Mint);}
   if(trial&&giantBurst68>1.7f)return;
   string guide=d.pending>0?"開封台の左にある回収機へ":d.bag.Count>0&&d.bag.Count>=BagMax?"カゴ満杯！  開封台へ":Hand(1)>0?"長押しで山をなぞって連続収集":d.bag.Count>0?"開封台へ運ぼう    Tab で開ける順番を変更":Piled>0?"山の好きなカプセルに照準を合わせてクリック":"片づけ完了！";
   if(d.bag.Count>=2&&d.pending==0)guide=(d.bag.Count>=BagMax?"満杯！ 開封台へ　":"")+"次は "+colorNames[d.bag[0]]+"　　ホイールで順番を変更";
   if(d.pending==0&&d.bag.Count==0&&Piled>0&&d.skill[1]>0&&d.tickets.Length>=3&&d.marked==0)guide="開封台の左にあるビンゴでカラーコインを使えます";
   if(d.pending==0&&d.bag.Count==0&&Piled>0&&d.skill[1]==0&&d.medals>=Cost(1))guide="U で強化ラボへ　カゴを 3 個 → 6 個に拡張できます";
   if(CanDown&&d.pending==0&&d.bag.Count==0)guide="通路が開通！   下り口に近づき、階段に照準を合わせて E";
   if(d.floor==0&&ShownLeft==0&&d.pending==0)guide=d.finish?"明かりの戻った館内を歩こう　 M で思い出帳":"正面玄関まで歩いて E で半券を確かめる";
   if(Loose>0&&d.bag.Count==0)guide="回収機で殻をメダルに交換　　投入後はすぐ移動できます";
   if(d.floor==0&&Piled<=100&&Piled>0&&d.bag.Count<BagMax&&Loose==0)
    guide=Piled==1?"最後の１個　左上の案内を頼りに探そう":Piled<=20?"左上の案内を頼りに、黄色い印のカプセルを探そう":"左上の方向と距離を目印に、残りをカゴへ";
   if(Piled==0&&d.bag.Count>0)guide="山は片づいた！　カゴの "+d.bag.Count+" 個を開封台へ";
   guide=trial?Guide63():FirstTrip56(guide);
   if(ReadyGate&&!trial)guide="目標達成！   L でシャッターを開けよう";
   if(opening!=0)guide="シャッター開放中";
   if(riding)guide=departments[d.floor+direction]+"へ移動中";
   PatchAt(ticketBlue,new Rect(W/2-320,H-86,640,73),-.5f);
   Txt(guide,W/2-310,H-85,620,36,18,Paper);
   Txt(trial?Keys63():"WASD 移動    Shift 走る    Tab カゴ    H 表示    U 強化    G ガチャ    B 図鑑    Esc 設定",W/2-309,H-48,618,24,13,Dim);
   if(Rate>0&&Piled>0){Pad(W-259,H-73,235,52);Txt(d.auto?"Q  自動 "+(60*Rate).ToString("0.#")+"個/分　次 "+CeilToInt((1-Clamp01(lineClock))/Rate)+"秒":"Q   自動   停止中",W-259,H-75,235,42,16,Mint);
   Pad(W-245,H-37,207,5,"536071",1,1);
   if(lineClock>0)Pad(W-245,H-37,207*Clamp01(lineClock),5,d.auto?Mint:Dim,1,1);}
  }
  PatchAt(ShownBag>=BagMax?ticketRed:ticketBlue,new Rect(16,H-94,247,80),-1);
  Txt(rush67?"山から　どんどん！":"カゴ    "+(trial&&ShownBag>BagMax?BagMax+" ＋"+(ShownBag-BagMax):ShownBag+" / "+BagMax)+(ShownBatch>1?"     "+(AtDesk&&!Shell?laidOut+"個開封":"最大 ×"+ShownBatch):""),34,H-93,218,31,17,Paper,true);
  DrawBasket();
 }
 bool realGui68;   // the check of other window sizes looks at the real screen
 bool inked63;   // the big letters are cut out once while nothing is happening
 void OnGUI(){if(Finish63.probe)Finish63.Mark("gui "+Event.current.type);
  if(!font||d==null||!cam||proof&&!realGui68)return;
  float k=Min(Screen.width/1280f,Screen.height/720f)*Ui63;GUI.matrix=Matrix4x4.Scale(V.one*k);W=Screen.width/k;H=Screen.height/k;
  if(trial&&!inked63&&Event.current.type==EventType.Repaint&&Time.frameCount>4){inked63=true;var warm=Wheel63;Swell63("超大当たり",W/2,-300,54,54,"FFFFFF");Swell63("+＋0123456789,",W/2,-300,68,68,"FFFFFF");}
  DrawUI();
 }
 void DrawUI(){
  if(roofCut62>0&&menu==Page.None&&!paused){Pad(0,0,W,H,"FFF6DC",Smooth(roofCut62/.66f),0);return;}
  if(riding&&Veil62>.001f&&menu==Page.None&&!paused){Crossing62();return;}
  if(aboard&&menu==Page.None&&!paused){CabinHUD();return;}
  if(letter>=0){LetterHUD();return;}
  if(recall68>=0&&menu==Page.None&&!paused){Recall68Hud();return;}
  if(!tour&&Healing63Hud())return;
  if(trial&&menu==Page.None&&!AtDesk&&!d.rooftop&&!riding&&jackpot63>.95f&&jackpot63<7.3f&&HutSeen63&&(HutAt-eye).magnitude<6.5f){Cash();BigWin63();return;}   // nothing between the eye and the coins
  if(watch66&&menu==Page.None&&!paused){Watch66Hud();return;}
  LetterHUD();if(tour){TourHUD();return;}
  CatalogArt();
  if(menu==Page.Diary){ReadAlbum();return;}
  if(menu==Page.Clear){
   if(openingDay>0){Pad(0,0,W,H,"FFF6D6",.85f*Smooth(1-openingDay/.6f),0);return;}
   Pad(W/2-386,H-201,772,173,"123331",.96f,7);
   Txt("10,000 TIME CAPSULES　　八花百貨店",W/2-366,H-195,732,43,22,Sun);
   Txt("あの日のように、十時の鐘が鳴った。",W/2-386,H-144,772,42,22);
   if(Btn("屋上へ行く",W/2-312,H-87,194,45)){OpeningRoof();return;}
   if(Btn("全館を歩く",W/2-97,H-87,194,45))Show(Page.None);
   if(Btn("思い出帳",W/2+118,H-87,194,45)){pageIndex=0;Show(Page.Diary);}
   return;
  }
  if(menu==Page.None&&d.rooftop){RoofHUD();return;}if(menu==Page.None)ChronicleHud();
  if(menu==Page.Gate){GateMenu();return;}if(menu==Page.Bingo){if(trial)Numa63Page();else BingoUI();return;}if(menu==Page.None){Hud();if(trial){Mail68Hud();Lost68Hud();Hud70();Giant68Hud();Order68Hud();}}else MenuPanel();
  if(toastTime>0&&menu!=Page.Up&&menu!=Page.Book&&menu!=Page.Clear&&!(AtDesk&&prize>=0)&&!(trial&&AtDesk&&goldOpen63&&goldAge63<2.2f)){PatchAt(ticketBlue,new Rect(W/2-238,20,476,45));Txt(toast,W/2-238,20,476,45,17,Sun);}
  if(trial&&noticeTime63>0&&menu==Page.None){Pad(W/2-330,72,660,44,"9C2A1E",.96f,6);Txt(notice63,W/2-325,72,650,44,17,Paper);}
  if(saveError||readOnly){Pad(20,87,309,40);Txt("保存できません　データを確認してください",20,87,309,40,14,Sun);}
 }
 void MenuPanel(){
  if(menu==Page.Up&&!boardSettings&&!trial){SkillTree(W/2-640,H/2-360);return;}
  float x=W/2-509,y=H/2-279;
  bool book=menu==Page.Book;
  if(!book)Pad(0,0,W,H,Dark,.51f,0);
  PrintAt(stockPaper,new Rect(x,y,book?570:1018,573));
  PatchAt(ticketGold,new Rect(x+11,y+9,386,64),-1.3f,.76f);
  string[] titles={"","持ち物","強化ラボ","アビリティガチャ",trial?"思い出の棚":"コレクション","残数モニター","オプション","開店準備完了！"};
  InkLabel(titles[(int)menu],x+16,y+9,366,58,29,RedInk,-3);
  if(Btn("閉じる",x+(book?443:891),y+20,99,38)){Show(Page.None);return;}
  Cash();
  if(!book&&!AtDesk){
   Page[] pages=trial?new[]{Page.Bag,Page.Up,Page.Book,Page.Options}:new[]{Page.Bag,Page.Up,Page.Roll,Page.Book,Page.Options};
   for(int i=0;i<pages.Length;i++)if(Btn(titles[(int)pages[i]],x+26+i*195,y+504,185,44,true,menu==pages[i])){Show(pages[i]);return;}
  }
  x+=30;y+=82;
  switch(menu){
   case Page.Bag:
    Txt("カゴ   "+d.bag.Count+" / "+BagMax+"      好きな色をクリックして、先頭に移動",x,y,946,45,19,BoardInk,true);
    for(int i=0;i<d.bag.Count;i++){
     float X=x+i%9*105,Y=y+59+i/9*78;
     Pad(X,Y,96,71,i==0?Sun:BoardCream,.78f,4);Pad(X+32,Y+6,32,32,colors[d.bag[i]],1);Pad(X+37,Y+8,20,12,Paper,1);
     Txt(colorNames[d.bag[i]],X,Y+39,96,29,15,BoardInk);
     if(!filmingUI&&GUI.Button(new Rect(X,Y,96,71),GUIContent.none,GUIStyle.none)){int c=d.bag[i];d.bag.RemoveAt(i);d.bag.Insert(0,c);dirty=true;Play(tap);}
    }
    Txt((trial?"手持ちの空カプセル  ":"未返却の殻  ")+Loose+" 個    /    "+(trial?"U の強化でカゴを大きくできます":d.bag.Count>BagMax?"容量を超えた分もそのまま開封できます":d.skill[1]<cap[1]?"U  強化ラボでカゴを拡張    "+BagUpgrade+"    メダル "+Cost(1)+" 枚":"カゴは最大容量です"),x,y+366,920,38,17,BoardInk,true);break;
   case Page.Up:
    if(trial){Upgrade63(x,y);break;}
    Txt("設備の設定",x,y,900,50,25,RedInk,true);
    Txt("自動ライン    "+(Rate*60).ToString("0.#")+" 個/分      手動開封    ×"+Speed.ToString("0.00")+"      移動    ×"+WalkFactor.ToString("0.00"),x,y+65,930,52,20,BoardInk,true);
    if(Btn("すごろくに戻る",x,y+166,295,55)){boardSettings=false;confirmAnnex=false;}
    Txt("コイン "+d.coins+" 枚    /    山の奥に開封台を追加できます",x,y+290,930,47,17,BoardInk,true);
    if(Btn(d.auto?"ライン稼働 ON":"ライン稼働 OFF",x,y+351,230,47,Rate>0)){d.auto=!d.auto;dirty=true;}
    if(Btn(d.skin==1?"設備 ＋ ロボット":"設備のみ",x+249,y+351,250,47)){d.skin=1-d.skin;RepaintLine();dirty=true;}
    if(Btn(d.annex?"山の奥の開封台   増設済み":confirmAnnex?AnnexCost+" コインで増設する？   決定":"山の奥に開封台を増設    "+AnnexCost+" コイン",x+515,y+351,414,47,!d.annex&&d.coins>=AnnexCost,true)){
     if(confirmAnnex)BuyAnnex();else confirmAnnex=true;
    }break;
   case Page.Roll:
    for(int i=0;i<6;i++){
     float X=x+i%3*318,Y=y+i/3*106;bool hit=rollTime>0?i==FloorToInt(rollTime*15)%6:lastRoll==i;
     PatchAt(hit?ticketRed:ticketBlue,new Rect(X,Y,303,93),hit?-2:0,hit?1:.91f);
     int icon=new[]{0,8,2,7,5,9}[i];
     PrintAt(stickers[icon],new Rect(X+12,Y+14,64,64));
     Txt(effects[i]+"  Lv."+(d.powers[i]-(rollTime>0&&i==lastRoll?1:0)),X+78,Y+8,215,41,19,hit?Sun:Paper);
     Txt(benefits[i],X+78,Y+43,215,35,15,Paper);
    }
    bool full=d.rolls>=30;
    Txt(rollTime>0?"抽選中…":lastRoll<0?"全6種 ・ 各5段階":effects[lastRoll]+"   Lv."+d.powers[lastRoll]+"    獲得！",x,y+214,955,53,23,RedInk);
    if(Btn(full?"コンプリート":"コイン "+Fee+" で回す",x+130,y+277,334,62,!full&&rollTime<=0&&d.coins>=Fee,true)){lastRoll=Spin();rollTime=.94f;}
    if(Btn(full?"コンプリート":"メダル "+MedalFee+" で回す",x+490,y+277,334,62,!full&&rollTime<=0&&d.medals>=MedalFee)){lastRoll=Spin(true);rollTime=.94f;}
    Txt("合鍵 Lv."+KeyLevel+(KeyLevel==7?"   最大レベル":"   あと "+(2-d.rolls%2)+" 回でレベルアップ   /   下の階の解錠に使えます"),x,y+354,955,44,16,BoardInk);break;
   case Page.Book:
    if(trial){Shelf63Page(x,y);break;}
    Txt("発見 "+Types+" / 30     開封速度 +"+(Types*1.5f).ToString("0.#")+"%",x,y-7,496,42,18,BoardInk,true);
    for(int j=0;j<3;j++){
     Txt(new[]{"オリジナル","色違い","純金  /  シークレット"}[j],x,y+37+j*133,490,28,15,RedInk,true);
     for(int i=0;i<10;i++){
      int code=toyIds[i]+j*11;float X=x+i%5*102,Y=y+70+j*133+i/5*48;
      if(Btn(d.owned[code]>0?names[code%11].Replace("ソーダペンギン","ペンギン").Replace("いちごウサギ","ウサギ").Replace("はちみつクマ","クマ"):"？",X,Y,95,42,d.owned[code]>0,selected==code)){selected=code;Gallery();}
     }
    }
    Txt("初入手ごとに +1.5%    /    ドラッグで回転",x,y+442,500,31,16,BoardInk,true);
    PrintAt(stockPaper,new Rect(W*.704f-213,H-151,426,96));
    Txt(selected<0?"最初の出会いを待っています":FullName(selected),W*.704f-210,H-145,420,48,22,RedInk);
    if(selected>=0)Txt(classes[Grade(selected)]+"    所持 "+d.owned[selected]+" 点",W*.704f-202,H-99,404,32,17,BoardInk);break;
   case Page.Check: case Page.Clear:
    Txt(menu==Page.Clear?"すべてのカプセルを片づけました！":"未開封のカプセル",x,y+18,958,56,28,BoardInk);
    Txt(ShownLeft.ToString("N0")+" 個",x,y+87,958,112,73,RedInk);
    Pad(x+100,y+225,758,13,"584663");if(d.done>0)Pad(x+100,y+225,758*d.done/(float)Count,13,Mint);
    Txt("山  "+Piled.ToString("N0")+"    /    カゴ  "+d.bag.Count+"    /    開封済み  "+d.done.ToString("N0")+"    /    自動  "+d.autoDone.ToString("N0"),x,y+257,957,52,20,BoardInk);
    Txt((trial?"思い出の品 "+Kinds63+" / "+ItemKinds63+" ":"コレクション "+Types+" / 30 ")+(trial?"    ・     空カプセル ":"    ・     空の殻 ")+Loose+" 個"+(trial?"":""),x,y+313,957,52,18,BoardInk);break;
   case Page.Options:
    if(trial){Options63(x,y);break;}
    if(Btn(d.music?"BGM   ON":"BGM   OFF",x,y+11,201,53)){d.music=!d.music;dirty=true;}
    if(Btn("音量 −",x+223,y+11,120,53)){d.volume=Max(0,d.volume-.04f);dirty=true;}
    Txt(RoundToInt(100*d.volume)+"%",x+342,y+11,120,53,18,BoardInk);
    if(Btn("音量 ＋",x+461,y+11,120,53)){d.volume=Min(.6f,d.volume+.04f);dirty=true;}
    music.volume=d.music?d.volume:0;
    if(Btn(d.sound?"効果音 ON":"効果音 OFF",x+609,y+11,178,53)){d.sound=!d.sound;muted=!d.sound;dirty=true;}
    if(Btn("視点 −",x,y+87,201,53)){d.sense=Max(.2f,d.sense-.2f);dirty=true;}
    Txt("感度 "+d.sense.ToString("0.0"),x+209,y+87,156,53,18,BoardInk);
    if(Btn("視点 ＋",x+380,y+87,201,53)){d.sense=Min(3,d.sense+.2f);dirty=true;}
    if(trial&&Btn(d.calm63?"演出 ひかえめ":"演出 ふつう",x+609,y+87,178,53)){d.calm63=!d.calm63;dirty=true;}
    if(trial&&Btn("開け方："+motionName63[d.motion63],x+676,y+266,267,50)){d.motion63=(d.motion63+1)%4;dirty=true;}
    Txt(trial?"拾う、開ける、閉じる、屋上へ送る、強くする。急がなくて大丈夫です。":"自分のペースで手動開封。合計10回で次の３回はフィーバー！",x,y+164,949,46,19,BoardInk,true);
    Txt(trial?"思い出の品は、見つけるほどもらえるコインが増えます。":"コインかメダルでガチャ。メダルで設備を強化。収集品は初入手ごとに速度アップ！",x,y+211,949,46,19,BoardInk,true);
    Txt(confirmNext?"新しいシフトでは所持通貨・能力・設備がリセットされます。":"進行は自動保存。メニュー中は自動ラインも一時停止します。",x,y+266,949,42,16,BoardInk,true);
    if(d.finish&&!AtDesk&&Btn(confirmNext?"図鑑を引き継いで開始":"新しいシフト",x+302,y+337,340,59)){if(confirmNext)NewShift();else confirmNext=true;}
    if(Btn("ゲームに戻る",x,y+337,268,59)){Show(Page.None);return;}
    if(Btn("保存して終了",x+676,y+337,267,59,true,true)){Save();Application.Quit();}break;
  }
 }
}
