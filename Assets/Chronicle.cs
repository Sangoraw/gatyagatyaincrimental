using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 static readonly int[] Years={1965,1970,1980,1985,1990,2000,2010,2026};
 static readonly int[] Milestones={10000,7160,5800,4440,3080,1720,320,3};
 static readonly string[] chapter={"十時の約束","窓から見える家","靴の音","配達の帰り","花火の晩","修理代","最後の一皿","忘れ物係"};
 static readonly string[] keepsake={"開業記念メダル","花柄のやかん","小さな赤い靴","ソファの配達票","屋上のビデオ","青い腕のロボット","お子様ランチの旗","観覧車の半券"};
 static readonly string[][] notes={
  new[]{"「ねえ、これ、一緒に回さない？」","迷子の僕に、麦わら帽子の子がメダルを見せた。","ふたりで回したガチャから、小さな赤い観覧車。","春子と初めて会った日だ。"},
  new[]{"「あの赤い屋根、うち。白いの、あなたんち」","春子と二人、やかん売り場の窓に鼻をつけた。","学校ではまだ、名字で呼び合っていた頃だ。","ガラスに、丸い跡がふたつ残った。"},
  new[]{"娘が初めて歩いた。片足だけ、売り物の赤い靴。","店じゅうから拍手が起きたのが嬉しくて、","春子はもう片方を履かせるのを忘れた。","靴の箱には、店員さんの字で「本日、七歩」。"},
  new[]{"新しいソファが届いた夕方、配達のおじさんに","春子が「また十時にね」と手を振った。","どうして知り合いなのかと聞いたら、笑われた。","「あの人よ。迷子のあんたを、おぶってくれた人」"},
  new[]{"娘が撮った花火のビデオ。映っているのは床と靴。","音量を上げたら、風の音に混じって、","「ねえ、もうちょっとこっち、入りなよ」","小さな傘の下で、僕を呼ぶ春子の声がした。"},
  new[]{"娘のロボットを直してもらった。右腕だけ青い。","「修理代は、こいつの絵を一枚」","おもちゃ売り場の柱には、そんな子供たちの絵が","天井に届くくらい、貼ってあった。"},
  new[]{"閉店の日。食堂を出ると、春子はガチャの前へ。","ここに来るたび、帰りに一回。それが妻の楽しみだ。","「また同じのが出たらどうするんだよ」","「いいの。今日、ここに来た記念だもん」"},
  new[]{"春子を見送って、初めての夏。解体前の百貨店へ。","妻の財布に、観覧車の半券が一枚あった。","忘れ物係をしていた僕の引き出しに、もう一枚。","二枚とも、同じところで折れている。"}
 };
 readonly RenderTexture[] prints=new RenderTexture[8];
 Transform[] entrance=new Transform[2];
 readonly System.Collections.Generic.List<Transform> entrants=new System.Collections.Generic.List<Transform>();
 static readonly string[] hour={"開店前","午前十一時","午後二時","夕暮れ","夏祭りの夜","正午","雨の午後","午後四時"};
 Transform decay,celebration,visitors,firstFamilies;
 AudioClip grandChime;
 float news,titleClock,openingDay;
 int pageIndex=7,notice=7;
 bool previewDay,album;
 bool archive61;
 bool Restored=>tour?previewDay:d.finish||(!d.rooftop||!trial)&&(d.rooftop?7:d.floor)>d.bottom&&opening==0;   // in the trial the roof comes back thing by thing (Back70.cs), and whole at the end
 bool Reunion61=>openingDay>0&&d.floor==0&&!d.rooftop&&(tour?previewDay:d.finish&&menu==Page.Clear);
 float Wear61(){
  if(tour)return previewDay?0:wearPreview>=0?wearPreview:1;
  if(d.finish)return 0;
  if(d.rooftop)return trial||d.bottom==7?1:0;
  if(trial)return Wear67();
  if(opening!=0)return 1-Smooth((slide-.36f)/.64f);
  float worn=Smooth(1+d.bottom-deckY/4);return worn;
 }
 int MemoryCount{get{int n=0;for(int i=0;i<8;i++)n+=(d.memories>>i)&1;return n;}}
 bool HasPhoto(int f)=>tour||(d.memories&(1<<f))!=0;
 void Discover(bool notify=true){
  if(trial)return;
  for(int f=7;f>=d.visited;f--){
   if(d.done<Milestones[f]||HasPhoto(f))continue;
   d.memories|=1<<f;dirty=true;
   if(notify){notice=pageIndex=f;news=4.4f;}
  }
 }
 AudioClip Strand(bool chime){
  var data=new float[chime?132300:77175];int[] tune={72,76,79,84,81,79,76,84};
  for(int i=0;i<data.Length;i++){
   float t=i/44100f;
   if(chime){
    for(int j=0;j<tune.Length;j++){
     float u=t-j*.235f;if(u<0)continue;
     float a=u*2*PI*440*Pow(2,(tune[j]-69)/12f);
     data[i]+=.24f*Exp(-4.2f*u)*Min(1,200*u)*(Sin(a)+.34f*Sin(a*2.012f)+.17f*Sin(a*3.01f));
    }
   }else{
    float u=t/1.75f;float a=2*PI*(122*t+246*t*t-65*t*t*t);
    data[i]=Sin(u*PI)*(.094f*Sin(a)+.054f*Sin(1.49f*a)+.26f*Exp(-11*Repeat(10*t+t*t*7,1))*Sin(7400*t));
   }
  }
  var clip=AudioClip.Create(chime?"Opening chime":"Rewind",data.Length,1,44100,false);clip.SetData(data,0);return clip;
 }
 void StoryInit(){
  CreateTownSound();
  FamilyPrints();var previousTarget=RenderTexture.active;
  var sheet=Resources.Load<Texture2D>("Keepsakes");
  for(int f=0;f<8;f++){
   prints[f]=new RenderTexture(600,300,0);
   Graphics.Blit(sheet,prints[f],new Vector2(.481f,.239f),new Vector2((1-f%2)*.5f+.0095f,(f/2)*.25f+.0055f));
  }
  RenderTexture.active=previousTarget;
  grandChime=Strand(true);titleClock=5;
  if(!tour){d.visited=Min(d.visited,d.floor);Discover(false);for(int i=7;i>=0;i--)if(HasPhoto(i))pageIndex=i;}
  Era();
 }
 void StorySet(){
  decay=Group(tower,"Closed floors");
  Material ply=Paint("775540",.12f,23),rust=Paint("795549"),paper=Paint("CFBE9E");
  for(int f=0;f<=7;f++){
   var p=Group(decay,"Wear "+f,V.up*4*f);
   for(int i=0;i<6;i++){
    float x=16*Sin(i*54.19f+f),z=11+17*Cos(i*13.37f);
    if(Abs(x)<10.8f&&Abs(z-11)<7.5f)continue;
    Box(p,i%3==0?rust:paper,x,.028f+i*.0001f,z,.21f,.005f,.29f).localEulerAngles=P(0,i*37);
   }
   if(f==6)for(int i=0;i<4;i++){Box(p,ply,11.9f+i*.76f,.402f,26,.73f,.8f,.73f);Box(p,paper,11.9f+i*.76f,.406f,25.62f,.39f,.19f,.012f);}
  }
  Finery67();
  celebration=Group(tower,"Opening ribbons");
  for(int f=0;f<8;f++){
   var p=Group(celebration,"Ribbon "+f,V.up*4*f);if(trial&&!tour&&f>=Last63)continue;
   for(int i=-13;i<=13;i++)Box(p,i%2==0?peach:milk,i*.515f,2.95f,-5.71f,.517f,.78f,.039f);
   Box(p,peach,0,2.96f,-5.645f,4.91f,.66f,.061f);
   Word(p,"祝　八 花 百 貨 店　開 店",P(0,2.97f,-5.598f),.293f,"FFF7CA",180);
  }
  firstFamilies=Group(tower,"Reunion");
  visitors=Group(tower,"First customers");
  for(int i=0;i<11;i++){
   var p=SummerGuest(new[]{0,1,2,4,5,2,6,3,4,0,5}[i],visitors);
   Shadow(p,0,.074f,0,1.29f,1.07f);
   if(i%3==0){
    Box(p,milk,.244f,.62f,.113f,.146f,.29f,.314f);
    for(int j=-1;j<=1;j+=2)Box(p,brass,.244f,.775f,.113f+j*.073f,.021f,.117f,.016f);
   }
  }
 }
 void Era(){
  if(!decay)return;
  bool restored=Restored;
  bool archive=((tour||proof)&&archive61||trial&&recall68>=0)&&!d.rooftop&&!riding;   // a memory looks out on the town of its year
  bool crowd=Reunion61;
  float patina=Wear61();
  Atmosphere62(archive);
  RiverFrame(townTime);
  bool developed=deckY>6;
  if(townBlocks.gameObject.activeSelf!=developed)townBlocks.gameObject.SetActive(developed);
  bool city=!d.rooftop&&deckY>26;
  if(cityShell.gameObject.activeSelf!=city)cityShell.gameObject.SetActive(city);
  if(firstFamilies.gameObject.activeSelf!=crowd)firstFamilies.gameObject.SetActive(crowd);
  Heal63Set();Shine67Set();Shader.SetGlobalFloat("_Lamp63",trial&&!tour?1:0);Shader.SetGlobalFloat("_Patina",patina);
  Shader.SetGlobalFloat("_SummerDeck",d.rooftop?1:0);
  Shader.SetGlobalFloat("_RoofAge",d.rooftop?patina:0);
  bool roofNew=trial?Whole70:restored;if(weathered&&weathered.gameObject.activeSelf==roofNew)weathered.gameObject.SetActive(!roofNew);
  if(renewed&&renewed.gameObject.activeSelf!=(roofNew||RoofIsles70))renewed.gameObject.SetActive(roofNew||RoofIsles70);
  float f=archive?d.floor:weather62;
  if(decay.gameObject.activeSelf==restored)decay.gameObject.SetActive(!restored);
  if(celebration.gameObject.activeSelf!=restored)celebration.gameObject.SetActive(restored);
  if(visitors.gameObject.activeSelf!=crowd)visitors.gameObject.SetActive(crowd);
  float wear=d.rooftop?0:.18f*patina;
  Shader.SetGlobalVector("_Years",new Vector4(f,wear,deckY,0));
  if(music)music.pitch=(.99f-.28f*wear)*(rush67?1.06f+.10f*RushHeat67:1);
  for(int k=0;k<2;k++)entrance[k].localPosition=P((1-2*k)*(restored&&!(Ended68&&!d.finish)?2.48f*Smooth(1-openingDay/4):0),0,11);
  if(crowd){
   visitors.localPosition=V.forward*(2.49f*Smooth(1-openingDay/4));
   for(int i=0;i<visitors.childCount;i++){
    var t=visitors.GetChild(i);float step=Sin(11*openingDay+i)*Sin(PI*openingDay/4);
    t.localPosition=P((i%4-1.5f)*1.08f,.017f+.016f*Abs(step),-8.5f-i/4*1.17f);
    entrants[2*i].localEulerAngles=P(19*step,0);entrants[2*i+1].localEulerAngles=P(-19*step,0);
    t.localEulerAngles=P(0,4*step+12*Sin(i*2.71f),2*step);
   }
  }
 }
 void TimeTick(float dt){RoofTick(dt);TownTick(dt);if(!paused&&menu==Page.None&&!AtDesk&&d.floor==5)RunTrain(dt);
  if((menu==Page.None||menu==Page.Clear)&&!paused){titleClock-=dt;openingDay=Max(0,openingDay-dt);
   if(!AtDesk||prize<0||age>Unlatch+ReleaseDelay+.13f){if(news>=4.4f)Play(sparkle,.64f);news-=dt;}}
  Era();
 }
 void BeginDay(){
  if(!tour){eye=P(0,1.61f,-2.86f);pitch=0;yaw=180;walkBob=0;toastTime=0;target=0;hint="";WalkCamera();}
  openingDay=4;news=0;titleClock=0;Play(grandChime,.95f);Era();
 }
 void ReadAlbum(){
  float x=W*.5f-512,y=H*.5f-298;
  Pad(0,0,W,H,"13191A",.79f,0);Pad(x,y,1024,596,"EDE0C4",1,9);
  Pad(x,y,305,596,"1E423D",1,8);
  Txt("八花百貨店　思い出帳",x+8,y+18,289,44,24);
  Txt(tour?"館内見学　全 8 話":MemoryCount+" / 8"+(trial?"":"　開封速度 ＋"+MemoryCount+"%"),x+8,y+62,289,29,16,Sun);
  for(int i=7;i>=0;i--){
   float top=y+105+(7-i)*56;
   Rect r=new Rect(x+14,top,276,49);
   bool have=HasPhoto(i);
   if(!filmingUI&&GUI.Button(r,GUIContent.none))pageIndex=i;
   Pad(r.x,r.y,r.width,r.height,i==pageIndex?"9C4631":"29564E",1,4);
   Txt((i+1)+"F　"+(have?keepsake[i]:"未発見"),x+29,top,250,49,17,Paper,true);
  }
  int f=pageIndex;bool unlocked=HasPhoto(f);
  Txt(unlocked?Years[f]+" 年　"+chapter[f]:(f+1)+" 階　未発見",x+345,y+13,545,55,25,"583625",true);
  Rect close=new Rect(x+915,y+21,78,39);
  if(!filmingUI&&GUI.Button(close,GUIContent.none)){if(tour){album=false;TourPause(false);}else Show(Page.None);return;}
  Pad(close.x,close.y,78,39,"6D483B",1,5);Txt("閉じる",close.x,close.y,78,39,15);
  Pad(x+351,y+78,630,326,"FFFBEC",1,1);
  if(trial&&unlocked&&f>=Last63&&d.bottom<f&&!d.finish){bool here=d.floor==f&&!d.rooftop&&!riding&&opening==0;if(Btn(here?"もう一度 思い出す":(f+1)+"階で見られます",x+720,y+21,184,39,here)){Show(Page.None);StartRecall68(f);return;}}
  if(unlocked){
   PrintAt(prints[f],new Rect(x+360,y+87,612,307));
   for(int j=0;j<4;j++)Txt(notes[f][j],x+361,y+418+j*36,642,35,20,"432C25",true);
  }else Txt(trial?(f>=Last63?(f+1)+"階の思い出の品を見つけると読めます":"試作は"+(Last63+1)+"階までです"):(f+1)+"階に到着し、累計 "+Milestones[f].ToString("N0")+" 個を開封",x+360,y+176,607,98,20,"5A4034");
 }
 void ChronicleHud(){
  if(tour&&clean)return;
  float x=W/2;
  if(opening>0||riding){
   float u=riding?Smooth(rideTime/3.54f):Smooth(slide);
   if(opening>0){
    int f=Healing68;
    float a=Sin(PI*u);
    Pad(0,0,W,H,"FFF3CA",.24f*a,0);
    Pad(x-211,H*.19f-8,422,256,"FFFAE9",1,2);
    PrintAt(prints[f],new Rect(x-202,H*.19f,404,202));
    Txt(keepsake[f],x-204,H*.19f+201,408,46,22,"533726");
   }else{
    Pad(x-166,H*.28f,332,64,"142D30",.91f,4);
    Txt((d.floor+direction+1)+"階　"+departments[d.floor+direction],x-160,H*.28f,320,64,23,Sun);
   }
  }else if(titleClock>0&&!AtDesk){
   Pad(x-285,88,570,102,"112A2B",.91f,6);
   Txt(!tour&&d.finish?"10,000 TIME CAPSULES":d.lap68>0?(d.lap68+1)+"度めの夏":"CAPSULE DEPARTMENT",x-284,92,568,51,31,Sun);
   Txt("8月31日　"+times62[d.floor]+"　"+scenes62[d.floor]+(Restored?"　復元済み":""),x-280,144,560,38,19);
  }
  if(!tour&&news>0&&(!AtDesk||prize<0||age>Unlatch+ReleaseDelay+.13f)){
   float nx=trial&&!AtDesk&&Pip63?(reach63==2||jackpot63>=0?418:306)*Smooth(pipOpen63):0;Pad(20+nx,H-214,352,105,"173834",.98f,5);PrintAt(prints[notice],new Rect(27+nx,H-196,134,67));
   Txt(keepsake[notice],163+nx,H-203,206,40,17,Sun);Txt("M で思い出帳へ",163+nx,H-161,206,32,15);
  }
 }
}
