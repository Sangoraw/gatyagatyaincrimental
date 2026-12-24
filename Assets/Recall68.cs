using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// When the lights of a floor are back, that day comes up for a moment: two glimpses of the shop with people in it, then one photograph.
// It takes ten seconds and any key ends it.
public partial class PeelStudio {
 struct Guest68{public int who;public V at;public float yaw,walk;}
 class Glimpse68{public V from,to,look,look2;public float lens=46;public Guest68[] who;public string line;}
 static Guest68 G68(int who,float x,float z,float yaw,float walk=0,float y=0)=>new Guest68{who=who,at=P(x,y,z),yaw=yaw,walk=walk};
 const float Glimpse68T=2.9f,Photo68T=4.3f;const float Recall68T=2*Glimpse68T+Photo68T;
 // provisional words: one line under each picture
 static readonly string[][] line68={
  new[]{"開店の朝。迷子の僕は、時計の下で泣いていた。","「ねえ、これ、一緒に回さない？」","ころん、と出てきたのは、小さな赤い観覧車。"},
  new[]{"やかん売り場の窓に、ふたりで鼻をつけた。","「あの赤い屋根、うち。白いの、あなたんち」","ガラスに、丸い跡がふたつ残った。"},
  new[]{"新しい服を着ると、だれもが一度、くるりと回った。","「少し大きいほうが、長く履けますよ」","本日、七歩。店じゅうから、拍手がおきた。"},
  new[]{"座り心地をたしかめに来て、日が暮れた。","「まだ早いよ」「見るだけ、見るだけ」","夕方、ソファが届いた。「また十時にね」"},
  new[]{"テレビの前には、いつも知らない人どうしが集まった。","買うものがなくても、冷蔵庫は開けて帰った。","花火の晩のビデオ。床と靴と、春子の声。"},
  new[]{"幼い娘は、ロボットの前から動かなかった。","二十歳の娘が抱えてきた。「右手がないの」","青い右手のロボットは、今も歩く。"},
  new[]{"雨の日のお昼は、見本の前で長いこと迷った。","「おかわりは？」「旗のほう」","最後の日も、同じ席で笑っていた。"},
  new[]{"十円玉をにぎって、階段を駆けあがった。","「もう一回だけ」が、いつも三回つづいた。","忘れ物の引き出しに、半券が一枚あった。"}};
 // the same days as she saw them: shown in every other summer, beginning with the second (provisional words too)
 static readonly string[][] hers68={
  new[]{"泣いている子がいた。だから、声をかけただけ。","メダルは一枚。ふたりで、同じ取っ手をにぎった。","あれから、ずっと一緒に回している。"},
  new[]{"ほんとうは、やかんなんて見ていなかった。","「あそこ、見える？」と言えば、隣に来るから。","低い方の跡が、私。"},
  new[]{"マネキンの前で、あの子が急に立ちあがった。","「これにします」と言う前から、決めていた。","七歩め。あなたの方が、先に泣いた。"},
  new[]{"座ったとたん、あなたが眠そうな顔をした。","「見るだけ」は、買う前の合図。","運んできたのは、昔あなたをおぶってくれた人。"},
  new[]{"知らない人と、同じところで笑った。","扉を開けると、涼しい。ただ、それだけ。","カメラの下手な子でよかった。声が残ったから。"},
  new[]{"欲しいとは、言わなかった。ただ、動かなかった。","青い手しか残っていなかった。それがよかった。","歩くたびに、大きくなった娘が右手を振った。"},
  new[]{"迷うふりをして、いつも同じものを頼んだ。","旗を欲しがるのは、いつもお父さんだった。","この席で屋上の話をするのが、いちばん好きだった。"},
  new[]{"屋上へ行く日は、朝から靴をはいていた。","おまけの一回は、お父さんには内緒。","半券は、半分こ。片方なくしても、もう片方がある。"}};
 bool Hers68=>d.lap68%2==1;
 int recall68=-1;float recallAge68;Glimpse68 now68;int shown68=-1;Transform crowd68;
 readonly Transform[] person68=new Transform[7];readonly Transform[,] step68=new Transform[7,2];
 Glimpse68 Scene68(int f,int k){
  V s=spots67[0];
  if(f==7)return k==0?
   new Glimpse68{from=P(8.7f,1.05f,-2.5f),to=P(9.3f,1.10f,-3.0f),look=P(10.6f,.95f,-6.2f),look2=P(10.8f,.98f,-6.3f),who=new[]{G68(1,9.55f,-3.7f,152,1.05f),G68(3,8.95f,-3.15f,150,1.15f),G68(0,12.25f,-5.0f,-70)}}:
   new Glimpse68{from=P(-4.3f,1.20f,-2.7f),to=P(-4.7f,1.18f,-3.0f),look=P(-6.3f,1.0f,-6.2f),look2=P(-6.4f,1.02f,-6.3f),who=new[]{G68(6,-6.75f,-4.95f,176),G68(3,-6.05f,-4.9f,186),G68(2,-7.9f,-5.0f,150)}};
  if(f==6)return k==0?
   new Glimpse68{from=P(4.9f,1.12f,-2.8f),to=P(5.3f,1.14f,-3.1f),look=P(6.9f,1.0f,-6.2f),look2=P(7,1.0f,-6.3f),who=new[]{G68(3,6.75f,-5.0f,176),G68(0,5.9f,-4.9f,166),G68(2,7.7f,-4.85f,190)}}:
   new Glimpse68{from=P(9.3f,1.15f,-3.6f),to=P(9.7f,1.15f,-3.5f),look=P(11.9f,1.0f,-1.1f),look2=P(12,1.05f,-1),who=new[]{G68(1,11.4f,-2.35f,22),G68(3,12.3f,-2.45f,-6),G68(4,13.4f,-2.0f,-60)}};
  if(f==1)return k==0?
   new Glimpse68{from=P(-10.6f,1.15f,-2.2f),to=P(-11.0f,1.17f,-2.3f),look=P(-14.6f,1.2f,-2.9f),look2=P(-14.7f,1.25f,-2.9f),who=new[]{G68(1,-13.6f,-3.15f,-90),G68(3,-13.6f,-2.45f,-92)}}:
   new Glimpse68{from=P(-12.4f,1.05f,-5.2f),to=P(-12.5f,1.08f,-5.0f),look=P(-14.3f,1.1f,-2.4f),look2=P(-14.4f,1.15f,-2.3f),who=new[]{G68(1,-13.6f,-3.15f,-70),G68(3,-13.6f,-2.45f,-110)}};
  if(f==0)return k==0?
   new Glimpse68{from=P(-4.4f,1.15f,-2.6f),to=P(-4.8f,1.10f,-3.0f),look=P(-6.4f,1.05f,-6.2f),look2=P(-6.4f,1.0f,-6.2f),who=new[]{G68(1,-6.15f,-5.0f,20),G68(4,-3.9f,-6.3f,100,.7f),G68(2,-9.3f,-5.2f,90,.7f)}}:
   new Glimpse68{from=P(9.6f,1.02f,-3.4f),to=P(9.95f,1.05f,-3.3f),look=P(11.9f,.95f,-1.1f),look2=P(12,.95f,-1),who=new[]{G68(1,11.45f,-2.1f,16),G68(3,12.15f,-2.15f,-10)}};
  // any other floor: before the first of its things, then before one by the wall
  return k==0?
   new Glimpse68{from=P(9.0f,1.12f,-3.7f),to=P(9.4f,1.14f,-3.6f),look=P(11.9f,1.05f,-1.1f),look2=P(12,1.05f,-1),who=new[]{G68(1,11.3f,-2.35f,24),G68(3,12.15f,-2.5f,-4),G68(2,13.3f,-2.2f,-50),G68(4,14.2f,-3.0f,-52)}}:
   new Glimpse68{from=P(8.9f,1.12f,-2.9f),to=P(9.3f,1.12f,-3.1f),look=P(10.8f,1.0f,-6.2f),look2=P(10.9f,1.0f,-6.3f),who=new[]{G68(f==5?4:3,10.7f,-4.9f,178),G68(5,11.7f,-4.9f,196)}};
 }
 Texture Photo68(int f)=>f==6?snapshots[3]:prints[f];
 void StartRecall68(int f){
  recall68=f;recallAge68=0;shown68=-1;target=0;hint="";gathering=false;halo.gameObject.SetActive(false);StopWatch66();toastTime=news=0;
  if(!crowd68){crowd68=Group(world,"The people of that day");for(int i=0;i<7;i++){var p=person68[i]=SummerGuest(i,crowd68);Shadow(p,0,.02f,0,1.1f,.9f);int n=0;foreach(Transform c in p)if(c.name=="Step"&&n<2)step68[i,n++]=c;}}
  crowd68.gameObject.SetActive(true);Recall68Show(0);var c68=Clip63("recall");if(c68)Pitch63(c68,.62f);else Play(grandChime,.4f);Era();
 }
 void StopRecall68(){
  if(recall68<0)return;int f=recall68;recall68=-1;if(crowd68)crowd68.gameObject.SetActive(false);Shader.SetGlobalFloat("_Recall",0);
  notice=pageIndex=f;news=4.4f;WalkCamera();Era();
 }
 void Recall68Show(int k){
  shown68=k;now68=k<2?Scene68(recall68,k):now68;if(k>1)return;
  for(int i=0;i<7;i++)person68[i].gameObject.SetActive(false);
  foreach(var g in now68.who){person68[g.who].gameObject.SetActive(true);person68[g.who].localPosition=g.at;person68[g.who].localEulerAngles=P(0,g.yaw,0);}
 }
 bool Recall68Tick(float dt){
  if(recall68<0)return false;recallAge68+=dt;
  bool key=recallAge68>.5f&&(Input.GetMouseButtonDown(0)||Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.Space));
  if(key||recallAge68>=Recall68T||d.rooftop||AtDesk||riding){StopRecall68();return true;}
  int k=recallAge68<Glimpse68T?0:recallAge68<2*Glimpse68T?1:2;if(k!=shown68){Recall68Show(k);if(k==2)Play(tap,.5f);}
  float t=k==0?recallAge68:recallAge68-Glimpse68T;
  if(k<2)foreach(var g in now68.who){var p=person68[g.who];float a=g.yaw*Deg2Rad,sway=g.walk>0?1:0;p.localPosition=g.at+P(Sin(a),0,Cos(a))*(g.walk*t)+P(0,sway*.035f*Abs(Sin(t*9+g.who)),0);
   for(int s=0;s<2;s++)if(step68[g.who,s])step68[g.who,s].localEulerAngles=P(sway*34*Sin(t*9+g.who)*(s==0?1:-1),0,0);
   if(g.walk<=0)p.localEulerAngles=P(0,g.yaw+3*Sin(t*1.3f+g.who*2),1.2f*Sin(t*1.7f+g.who));}
  Shader.SetGlobalFloat("_Recall",1);WalkCamera();return true;
 }
 // after the walking camera has been placed
 void Recall68Blend(){
  if(recall68<0||now68==null)return;float t=shown68==0?recallAge68:recallAge68-Glimpse68T,u=t/(Glimpse68T+(shown68==2?Photo68T:0));
  V at=V.Lerp(now68.from,now68.to,u),to=V.Lerp(now68.look,now68.look2,u);var c=roomCam.transform;c.SetPositionAndRotation(at+P(.010f*Sin(t*2.1f),.008f*Sin(t*2.9f),0),Q.LookRotation(to-at));roomCam.fieldOfView=now68.lens;
 }
 void Recall68Hud(){
  float t=recallAge68,left=Recall68T-t;int f=recall68,k=Max(0,shown68);string light=d.calm63?"3A2C1E":"FFF6DC";
  if(k==2){ // the photograph
   float p=t-2*Glimpse68T,a=Smooth(p/.45f);Pad(0,0,W,H,"2A2118",.50f*a,0);
   var tex=Photo68(f);bool wide=tex==(Texture)prints[f];float w=(wide?620:392)*(1.05f-.05f*a+.012f*p),h=wide?w*.5f:w,turn=-2.2f+.5f*p/Photo68T,cy=H*.44f-26*(1-a);
   PatchAt(Texture2D.blackTexture,new Rect(W/2-w/2-10,cy-h/2-6,w+36,h+60),turn,.28f*a);
   PatchAt(Texture2D.whiteTexture,new Rect(W/2-w/2-18,cy-h/2-18,w+36,h+62),turn,a);PatchAt(tex,new Rect(W/2-w/2,cy-h/2-13,w,h),turn,a);
   if(a>.6f)Txt(keepsake[f],W/2-300,cy+h/2+(wide?-8:-8),600,48,21,"5A3B28");
  }
  Pad(0,0,W,46,"140E09",.96f,0);Pad(0,H-92,W,92,"140E09",.96f,0);
  float age=k<2?t-k*Glimpse68T:t-2*Glimpse68T,end=(k<2?Glimpse68T:Photo68T)-age;if(age>.35f&&end>.2f)Txt((Hers68?hers68:line68)[f][k],0,H-88,W,80,25,"FFEFC9");
  if(Hers68&&k<2)Txt("春子の思い出",22,8,240,30,17,"FFE1A6",true);
  if(t>1.2f)Txt("クリックで進む",W-190,8,170,30,14,"B9A68A");
  // light between the pictures
  float flash=0;foreach(float at in new[]{0,Glimpse68T,2*Glimpse68T}){float x=t-at;flash=Max(flash,x<0?Smooth(1+x/.14f):Smooth(1-x/.42f));}flash=Max(flash,Smooth(1-left/.35f));
  if(flash>.01f)Pad(0,0,W,H,light,flash,0);
 }
}
