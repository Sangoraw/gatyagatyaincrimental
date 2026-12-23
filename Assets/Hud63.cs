using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// What the trial writes on the screen: how far this floor has come, the quiet moment when it comes back, and the settings.
public partial class PeelStudio {
 float Loud63=>trial&&d!=null?d.sfx63:1;
 float Ui63=>trial&&d!=null&&d.bigText63&&(menu==Page.None||menu==Page.Bingo)?1.15f:1;
 int seenDone63=-1;float doneBump63,keysAge63;
 void Floor63Hud(){
  if(opening!=0||d.rooftop)return;int f=d.floor;float x=20,y=17,w=330;
  int first=f==7?Skip63:Goal(f+1),all=Goal(f)-first,now=Clamp(all-Needed,0,all);
  if(seenDone63!=now){if(seenDone63>=0&&now>seenDone63)doneBump63=1;seenDone63=now;}
  PatchAt(ticketBlue,new Rect(x,y,w,riding?48:84));
  if(riding){Txt((f+1)+"階　→　"+(f+1+direction)+"階　"+departments[f+direction],x+6,y,w-12,48,17,Paper);return;}
  Txt((f+1)+"階　"+departments[f],x+16,y+6,w-90,28,17,Paper,true);Txt(times62[f],x+w-82,y+6,68,28,15,Dim);
  float u=all>0?(float)now/all:1;Pad(x+16,y+40,w-32,13,"0C1B33",1,6);if(u>.03f)Pad(x+18,y+42,(w-36)*u,9,ReadyGate||CanDown?"FF6A45":"FFCB33",1,4);
  string s;
  if(Ended68&&!d.finish&&f==0){V to=P(0,eye.y,-7.2f)-eye;float a=DeltaAngle(yaw,Atan2(to.x,to.z)*Rad2Deg);s=(Abs(a)<24?"↑":Abs(a)>152?"↓":a<0?"←":"→")+"　正面玄関　"+CeilToInt(to.magnitude)+" m";}
  else if(Lit63&&f==Last63||d.finish)s=d.ended63?"L　結果を見る":"9　屋上へ";
  else if(CanDown){V to=P(Lift,eye.y,2.25f)-eye;float a=DeltaAngle(yaw,Atan2(to.x,to.z)*Rad2Deg);s=(Abs(a)<24?"↑":Abs(a)>152?"↓":a<0?"←":"→")+"　"+f+"階への階段　"+CeilToInt(to.magnitude)+" m";}
  else if(ReadyGate)s=f==Last63?"L　明かりを戻す":"L　シャッターを開ける";
  else s="片付け　"+now+" / "+all+" 個";
  Txt(s,x+16,y+55,w-32,26,RoundToInt(15+3*doneBump63),ReadyGate||CanDown?BoardLemon:Paper,true);
  if(!ReadyGate&&!CanDown)Txt(f==7?"9 屋上へ":"M 思い出帳",x+w-114,y+55,108,26,14,Dim);
 }
 // While the ring runs over the floor nothing covers it; the words come when the lights are back.
 bool Healing63Hud(){
  if(!trial||opening==0||menu!=Page.None)return false;
  float a=Smooth((slide-.66f)/.12f);if(a<=.02f)return true;
  Pad(0,H*.40f,W,118,"122625",.62f*a,0);Pad(0,H*.40f-4,W,2,"FFD978",a,0);Pad(0,H*.40f+120,W,2,"FFD978",a,0);
  if(a>.5f){Txt(opening==7?"8階と屋上に、明かりが戻った":(Healing68+1)+"階に、明かりが戻った",0,H*.40f+12,W,56,36,"FFE9A8");Txt("あの夏の日の、"+departments[Healing68],0,H*.40f+70,W,34,18,Paper);}
  return true;
 }
 string Keys63(){
  bool learned=d.play63>240;if(learned&&hint==""&&d.bag.Count==0&&Loose==0)return "Esc 設定と操作";
  int home=Waiting68;return "WASD 歩く　　Shift 走る　　U 強化　　B "+(home>0?"返せる品 "+home:"思い出の棚")+"　　Tab カゴ　　Esc 設定";
 }
 static readonly int[] wide63={1280,1600,1920,2560,3840},high63={720,900,1080,1440,2160},rate63={60,120,144,0};
 Finish63 finishRoom,finishDesk;Material finishMat;
 void Finish63Set(){
  if(!trial||noFinish63)return;
  if(!finishRoom){finishMat=new Material(Resources.Load<Shader>("Finish"));finishRoom=roomCam.gameObject.AddComponent<Finish63>();finishRoom.m=finishMat;finishDesk=cam.gameObject.AddComponent<Finish63>();finishDesk.m=new Material(finishMat);finishDesk.shade=.55f;finishDesk.glow=.6f;finishDesk.look=.6f;}
  finishRoom.enabled=finishDesk.enabled=!d.plain63;
 }
 float slow63,quick63;
 // a machine that cannot keep up gets the light picture by itself, once, and is told so
 void EasePicture63(float real){
  if(proof||robot||d.plain63||menu!=Page.None||AtDesk||real>.5f)return;
  quick63=Lerp(quick63,real,.04f);slow63=quick63>1f/27?slow63+real:Max(0,slow63-real*2);
  if(slow63>7){slow63=0;d.plain63=true;dirty=true;Finish63Set();Tell("動きを軽くするため、絵の仕上げを「軽い」にしました　（設定で戻せます）");}
 }
 static bool noFinish63;
 void Options63(float x,float y){
  void Row(int i,string name,string value,System.Action less,System.Action more){
   float Y=y+4+i*47;Txt(name,x+4,Y,150,42,17,BoardInk,true);
   if(Btn("−",x+160,Y+1,52,40))less();Txt(value,x+214,Y,150,42,17,RedInk);if(Btn("＋",x+366,Y+1,52,40))more();
  }
  void Turn(int i,string name,string value,System.Action go){float Y=y+4+i*47;Txt(name,x+478,Y,170,42,17,BoardInk,true);if(Btn(value,x+650,Y+1,286,40)){go();dirty=true;}}
  Row(0,"音楽",d.music?RoundToInt(d.volume/.6f*100)+"%":"なし",()=>{d.volume=Max(0,d.volume-.06f);d.music=d.volume>.001f;dirty=true;},()=>{d.volume=Min(.6f,d.volume+.06f);d.music=true;dirty=true;});
  Row(1,"効果音",d.sound?RoundToInt(d.sfx63*100)+"%":"なし",()=>{d.sfx63=Max(0,d.sfx63-.1f);d.sound=d.sfx63>.01f;muted=!d.sound;dirty=true;Play(tap,.5f);},()=>{d.sfx63=Min(1,d.sfx63+.1f);d.sound=true;muted=false;dirty=true;Play(tap,.5f);});
  Row(2,"視点の速さ",d.sense.ToString("0.0"),()=>{d.sense=Max(.2f,d.sense-.2f);dirty=true;},()=>{d.sense=Min(3,d.sense+.2f);dirty=true;});
  int at=0;for(int i=0;i<wide63.Length;i++)if(Screen.width>=wide63[i])at=i;
  Row(3,"画面の大きさ",Screen.width+" × "+Screen.height,()=>Size(at-1),()=>Size(at+1));
  void Size(int i){i=Clamp(i,0,wide63.Length-1);if(wide63[i]<=Display.main.systemWidth&&high63[i]<=Display.main.systemHeight)Screen.SetResolution(wide63[i],high63[i],Screen.fullScreenMode);}
  Turn(0,"表示",Screen.fullScreen?"全画面":"ウィンドウ",()=>Screen.fullScreenMode=Screen.fullScreen?FullScreenMode.Windowed:FullScreenMode.FullScreenWindow);
  Turn(1,"なめらかさ",d.fps63==0?"上限なし":"1秒に "+d.fps63+" コマまで",()=>{int k=System.Array.IndexOf(rate63,d.fps63);d.fps63=rate63[(k+1)%rate63.Length];Application.targetFrameRate=d.fps63==0?-1:d.fps63;});
  Turn(2,"演出",d.calm63?"ひかえめ（光と揺れを弱く）":"ふつう",()=>d.calm63=!d.calm63);
  Turn(3,"文字と表示",d.bigText63?"大きめ":"ふつう",()=>d.bigText63=!d.bigText63);
  music.volume=d.music?d.volume:0;
  Pad(x,y+202,940,132,"FFF7DF",.8f,8);
  Txt("操作",x+16,y+206,120,30,17,RedInk,true);
  string[] keys={"WASD　歩く","マウス　見回す","Shift　走る","E・クリック　拾う・使う","長押し　続けて拾う","ホイール　開ける順番","U　強化","B　思い出の棚","M　思い出帳","L　シャッターを開ける","T　屋上の中継を大きく","Esc　台を離れる・設定"};
  for(int i=0;i<keys.Length;i++)Txt(keys[i],x+20+i%4*231,y+236+i/4*31,226,30,16,BoardInk,true);
  Txt("開封台では　テープを横に引く　→　ふたを上へ引き抜く　（Space を押し続けても開く）",x+150,y+206,780,30,16,BoardInk,true);
  Txt("進み具合は自動で保存されます　　　開け方："+motionName63[d.motion63]+"（開封台で 1〜4）",x+4,y+331,720,28,15,BoardInk,true);
  if(Btn("ゲームに戻る",x,y+360,300,46)){Show(Page.None);return;}
  if(Btn("絵の仕上げ　"+(d.plain63?"軽い":"きれい"),x+320,y+360,300,46)){d.plain63=!d.plain63;Finish63Set();dirty=true;}
  if(Btn("保存して終わる",x+640,y+360,300,46,true,true)){Save();Application.Quit();}
 }
}
