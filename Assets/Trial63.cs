using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// Trial of the 8th and 7th floors: one currency, endless upgrades, a new opening and things people remember.
// Everything here runs only while "trial" is on; the original rules stay as they were for the old checks.
public partial class PeelStudio {
 static bool trial;
 const int Skip63=120;                 // the 8th floor starts with 120 capsules above it instead of 240
 // how many are gone from the start of the trial until each floor is clear; a save from before keeps its own count
 static readonly int[] floorCap63={400,1500},floorCap62={120,470};static bool old67;
 static bool Arg63(string s)=>System.Array.Exists(System.Environment.GetCommandLineArgs(),x=>x==s);

 // ---------------------------------------------------------------- economy
 static readonly string[] upName63={"もらえるコイン","大きなカゴ","手ぎわ","ひとつかみ","まとめ開封",Bingo69?"大台の賞金":"沼の賞金","タイムサービス","お手伝いロボット","金のカプセル"};
 static readonly float[] upBase63={60,55,72,900,260,180,340,26000,600000},upGrow63={1.32f,1.62f,1.36f,5,4.2f,1.6f,1.85f,2.6f,2.1f};
 static readonly int[] upMax63={999,25,60,7,8,60,14,5,9},upIcon63={8,1,0,2,3,4,5,6,7};
 const int Ups63=9;
 int Core63(int f)=>d.item63[First63(f)];
 int Items63{get{int n=0;foreach(int v in d.item63)n+=v;return n;}}
 int Kinds63{get{int n=0;foreach(int v in d.item63)if(v>0)n++;return n;}}
 float Mult63=>Pow(1.07f,d.up63[0])*(1+.01f*ShelfPlus68)*Lap68*(Core63(0)>0?2:1);
 // what a capsule holds on each floor: twice as much per floor at first, then less steeply, so that the purse never reaches its limit
 static readonly int[] base63={560,380,250,160,100,52,26,13};
 int Base63=>base63[Depth68];
 int Star63=>Max(1,RoundToInt(Base63*Mult63*.055f));   // what one point on the board is worth
 static int BagAt63(int l)=>l<4?3+l:l<=15?6+(l-3)*2:30+(l-15)*4;
 int Scoop63=>1+(Core63(7)>0?1:0)+d.up63[3];
 int Batch63=>reelBatch63>0?reelBatch63:rush67?RushRow67:1+d.up63[4]+(Core63(6)>0?1:0);
 float Speed63=>(1+.06f*d.up63[2])*(rush67?1.4f+.3f*RushHeat67:1);
 long Price63(int i)=>(long)System.Math.Round(System.Math.Min(9e15,upBase63[i]*System.Math.Pow((double)(decimal)upGrow63[i],d.up63[i])));
 // long numbers are written with 万 and 億, and no purse can run over
 static string Coin68(long n)=>n<10000000?n.ToString("N0"):n<100000000?(n/10000).ToString("N0")+"万":n<1000000000000?(n/1000000/100.0).ToString(n<100000000000?"0.00":"N0")+"億":(n/10000000000/100.0).ToString("0.00")+"兆";
 void Earn68(int v,bool board){d.coins=System.Math.Min(9000000000000000L,d.coins+v);if(board)d.board63+=v;else d.earned63+=v;}
 bool Open63(int i)=>i==4?d.opens63>0:i==6?d.rushes67>0:i==7?d.item63[12]>0:i==8?d.bottom<=3||d.up63[8]>0:i!=5||d.jackpots63>0||d.up63[5]>0;
 float Pot63=>1+.12f*d.up63[5];
 bool Full63(int i)=>d.up63[i]>=upMax63[i];
 string Effect63(int i){
  int l=d.up63[i];
  switch(i){
   case 0:return "＋"+RoundToInt(100*(Pow(1.07f,l)-1))+"%"+(Full63(i)?"":"　→　＋"+RoundToInt(100*(Pow(1.07f,l+1)-1))+"%");
   case 1:return BagAt63(l)+" 個"+(Full63(i)?"":"　→　"+BagAt63(l+1)+" 個");
   case 2:return "開ける速さ ＋"+6*l+"%"+(Full63(i)?"":"　→　＋"+6*(l+1)+"%");
   case 3:return "一度に "+Scoop63+" 個"+(Full63(i)?"":"　→　"+(Scoop63+1)+" 個");
   case 5:return Open63(5)?"貯まる賞金 ＋"+12*l+"%"+(Full63(i)?"":"　→　＋"+12*(l+1)+"%"):"屋上の台で大当たりを出すと使えます";
   case 7:return Open63(7)?HelperText68(l)+(Full63(i)?"":"　→　"+HelperText68(l+1)):"6階で見つかる、青い腕のロボットが手伝います";
   case 8:return Open63(8)?(GoldEvery63)+" 個に 1 個"+(Full63(i)?"":"　→　"+(GoldEvery63-2)+" 個に 1 個"):"4階から、出る回数をふやせます";
   case 6:return Open63(6)?RushText67(d.up63[6])+(Full63(i)?"":"　→　"+RushText67(d.up63[6]+1)):"一度タイムサービスを迎えると使えます";
   default:return Open63(4)?"一度に "+Batch63+" 個"+(Full63(i)?"":"　→　"+(Batch63+1)+" 個"):"一つ開けると使えます";
  }
 }
 bool Buy63(int i){
  long cost=Price63(i);
  if(Full63(i)||!Open63(i)||d.coins<cost)return false;
  if(i==1){previousSlots=BagMax;basketGlow=1.55f;}
  d.coins-=cost;d.up63[i]++;d.buys63++;dirty=true;Pitch63(bell,.4f,1+.03f*(d.up63[i]%8));return true;
 }
 long Cheapest63(){long n=long.MaxValue;for(int i=0;i<Ups63;i++)if(!Full63(i)&&Open63(i))n=System.Math.Min(n,Price63(i));return n;}
 void Convert63(){
  if(!trial||d==null||d.medals<=0)return;
  int got=d.medals*Star63;d.medals=0;Earn68(got,true);dirty=true;
 }
 void Begin63(Ledger a){
  for(int k=Count-1;k>=Count-Skip63;k--)a.heights[Slots[k]]--;
  for(int k=0;k<Cells;k++)a.stack[k]=a.stack[k].Substring(0,a.heights[k]);
  a.done=Skip63;a.auto=false;a.rule67=1;old67=false;
 }
 bool Valid63(Ledger a)=>a.back70!=null&&a.back70.Length==8&&System.Array.TrueForAll(a.back70,b=>b>=0&&b<64)&&a.card69>=0&&a.card69<=Full&&a.up63!=null&&a.up63.Length==Ups63&&a.helper68>=0&&a.helper68<=60&&a.cap68>=0&&a.big68>=0&&a.pulls68>=0&&a.pulls68<1<<24&&a.orderTone68>=0&&a.orderTone68<6&&a.orderNeed68>=0&&a.orderNeed68<=60&&a.orderHave68>=0&&a.orderHave68<=a.orderNeed68&&a.lap68>=0&&a.lap68<100&&a.lapItems68>=0&&a.core68>=0&&a.core68<256&&a.big68<256&&a.lost68>=0&&a.lost68<1<<24&&a.fuku68>=0&&a.fuku68<=5&&a.chain68>=0&&a.lastWin68>=0&&a.rush67>=0&&a.rush67<=Count&&a.rushes67>=0&&a.item63!=null&&a.item63.Length==ItemKinds63&&a.home68!=null&&a.home68.Length==ItemKinds63&&System.Array.TrueForAll(a.home68,h=>h>=0&&h<=2)&&a.coins>=0&&a.queue63>=0&&a.queue63<=Count&&a.pot63>=0&&a.pot63<=Count&&a.potCoin63>=0&&a.potCoin63<1e9f&&a.sfx63>=0&&a.sfx63<=1&&a.fps63>=0;
 string notice63="";float noticeTime63;
 void Load63(string where=null){
  saveFile=where??(robot?Path.Combine(Folder,"robot63.json"):Path.Combine(Application.persistentDataPath,"trial63.json"));
  bool broken=false;
  foreach(string path in new[]{saveFile,saveFile+".tmp",saveFile+".bak"}){
   if(!File.Exists(path))continue;
   try{
    var a=JsonUtility.FromJson<Ledger>(File.ReadAllText(path));Carry68(a);
    if(!SoundSave(a)||!Valid63(a))throw new InvalidDataException();
    d=a;d.rooftop=d.rooftop&&d.floor==7;lineClock=0;
    if(broken){notice63="保存が壊れていたため、ひとつ前の記録から再開しました";noticeTime63=9;dirty=true;}
    return;
   }catch(System.Exception e){Debug.LogWarning(e.Message);broken=true;try{File.Copy(path,path+".broken",true);}catch{}}
  }
  old67=d!=null&&d.rule67==0;
  if(broken){notice63="保存を読めなかったため、最初から始めます（壊れた記録は残してあります）";noticeTime63=12;}
 }

 // ---------------------------------------------------------------- what people left behind
 readonly Transform[] item63=new Transform[ItemKinds63],shelfItem63=new Transform[ItemKinds63];
 int memory63=-1,selected63;bool new63;
 int Entry63(int id)=>Max(0,d.item63[id]-1)%itemDate63[id].Length;
 // Decide one capsule. Never two in one pull, so that each gets its own moment.
 int Find63(int number,bool already){
  if(already){d.dry++;return -1;}
  bool top=d.floor==7;int first=First63(d.floor),n=number-(top?Skip63:Goal(d.floor+1));
  int id=-1;
  if(CoreDue68(first)&&n>=(top?45:25))id=first;
  else if(top&&n>=3&&Items63==0||Next(1000)<(top?62:d.floor==6?40:34)||d.dry>=(top?18:d.floor==6?30:36)){
   id=first+1+Next(5);
   int due70=New70(first,n);if(due70>=0)id=due70;else{for(int k=0;k<5&&d.item63[id]>0&&Next(100)<70;k++)id=first+1+(id-first)%5;id=Old70(first,Unread68(first,id));}
  }
  if(id<0){d.dry++;return -1;}
  d.dry=0;new63=d.item63[id]==0;d.item63[id]++;Bring70(id);
  if(id==first){d.core68|=1<<d.floor;d.memories|=1<<d.floor;pageIndex=notice=d.floor;}
  return id;
 }
 void Shelf63(Transform hall){
  var p=Group(hall,"思い出の棚",wheel-P(0,1.35f,0));
  Material wood=Paint("7A4A2A",.3f),back=Paint("164D49",.2f);
  Round(p,wood,0,1.35f,.22f,2.5f,2.7f,.16f,.08f);Box(p,back,0,1.3f,.12f,2.3f,2.44f,.03f);
  for(int s=-1;s<=1;s+=2)Box(p,wood,1.2f*s,1.3f,-.1f,.1f,2.6f,.62f);
  for(int i=0;i<9;i++)Box(p,wood,0,.13f+.302f*i,-.1f,2.4f,.04f,.62f);
  Round(p,aqua,0,2.79f,-.12f,2.6f,.4f,.5f,.1f);Word(p,"思 い 出 の 棚",P(0,2.79f,-.385f),.25f);
  Shadow(p,0,.014f,0,3.3f,1.9f);
  for(int i=0;i<ItemKinds63;i++){
   float x=-.86f+.385f*(i%6),y=.13f+.302f*(7-i/6)+.15f;
   Cyl(p,brass,x,y-.124f,-.12f,.12f,.010f);if(i%6==0)Word(p,(8-i/6)+"階",P(-1.075f,y-.08f,-.40f),.074f,"FFE9A8");
   shelfItem63[i]=MakeItem63(Group(p,"spot",P(x,y,-.12f)),i);shelfItem63[i].localScale=V.one*.27f;
  }
  Board68(p,wood);MakeFullShelf68(p);RefreshShelf63();
 }
 void RefreshShelf63(){PinRefresh68();for(int i=0;i<ItemKinds63;i++)if(shelfItem63[i])shelfItem63[i].gameObject.SetActive(d.item63[i]>0);}

 // ---------------------------------------------------------------- the opening
 struct Coin63{public Transform t;public V pos,vel,spin,from;public float rest,go;public bool still;public int hops,ca,cb;}
 struct Half63{public Transform t;public MeshRenderer dye;public V vel,spin;public float age,life,size;}
 readonly Coin63[] coin63=new Coin63[380];readonly Half63[] top63=new Half63[24],low63=new Half63[24];
 int coins63,half63;
 readonly float[,] level63=new float[26,12];
 readonly float[] at63=new float[11];readonly bool[] popped63=new bool[11];readonly int[] worth63=new int[11];
 float wait63,hold63,end63,enter63,kick63,shake63,sweep63=-1,leave63=-1;int unswept63,sinceSweep63,best63;
 Transform tray63;
 AudioSource[] voices63;int voice63;
 const float TrayX=1.72f,TrayBack=.8f,TrayFront=-.95f,TrayY=-1.03f;
 void Pitch63(AudioClip clip,float volume,float pitch=1){
  if(movie||voices63==null){Play(clip,volume);return;}
  if(muted)return;if(film63){Hear63Note(clip,volume,pitch);return;}
  var v=Free63Voice();v.Stop();v.clip=clip;v.volume=volume*Loud63;v.pitch=pitch;v.Play();
 }
 // one that is silent; when all are busy the quietest gives way, so that a fanfare is never cut off by a click
 AudioSource Free63Voice(){
  int n=voices63.Length,best=voice63%n;float low=9;
  for(int i=0;i<n;i++){int k=(voice63+i)%n;if(!voices63[k].isPlaying){voice63=k+1;return voices63[k];}if(voices63[k].volume<low){low=voices63[k].volume;best=k;}}
  voice63=best+1;return voices63[best];
 }
 float Calm63=>d.calm63?.3f:1;
 void Make63(){
  voices63=new AudioSource[26];for(int i=0;i<voices63.Length;i++){voices63[i]=gameObject.AddComponent<AudioSource>();voices63[i].spatialBlend=0;voices63[i].playOnAwake=false;}
  tray63=Group(transform,"Counter tray");
  Material edge=Paint("9C2A1E",.6f),inside=Paint("1D5A50",.12f),line=Paint("E0A63A",.9f);
  float mid=(TrayBack+TrayFront)*.5f,deep=TrayBack-TrayFront;
  trayEdge68.Clear();trayLine68.Clear();int first68=tray63.childCount+1;Box(tray63,inside,0,TrayY-.04f,mid,2*TrayX,.05f,deep);
  for(int s=-1;s<=1;s+=2){Box(tray63,edge,s*(TrayX+.05f),TrayY+.02f,mid,.1f,.17f,deep+.1f);Box(tray63,line,s*(TrayX+.05f),TrayY+.108f,mid,.1f,.012f,deep+.1f);}
  Box(tray63,edge,0,TrayY+.02f,TrayBack+.03f,2*TrayX+.2f,.17f,.08f);Box(tray63,line,0,TrayY+.108f,TrayBack+.03f,2*TrayX+.2f,.012f,.08f);
  Box(tray63,edge,0,TrayY-.01f,TrayFront-.03f,2*TrayX+.2f,.12f,.08f);Box(tray63,line,0,TrayY+.054f,TrayFront-.03f,2*TrayX+.2f,.012f,.08f);
  for(int i=first68;i<tray63.childCount;i++){var r=tray63.GetChild(i).GetComponent<MeshRenderer>();(r.sharedMaterial==line?trayLine68:trayEdge68).Add(r);}MakeTray68();
  var gold=Paint("FFC23A",.95f);var rim=Paint("E89A1E",.8f);
  for(int i=0;i<coin63.Length;i++){
   var t=Group(tray63,"Coin");Form(t,drum,rim,V.zero,P(.215f,.0145f,.215f));Form(t,drum,gold,V.zero,P(.166f,.0165f,.166f));
   coin63[i].t=t;t.gameObject.SetActive(false);
  }
  Mesh a=Dome(1,32),b=Dome(-1,32),ina=Grid(32,10,(u,v)=>P(.95f*Sin(2*PI*u)*Cos(v*PI/2),.95f*Sin(v*PI/2),-.95f*Cos(2*PI*u)*Cos(v*PI/2))),
   inb=Grid(32,10,(u,v)=>P(.95f*Sin(2*PI*u)*Cos(v*PI/2),-.95f*Sin(v*PI/2),-.95f*Cos(2*PI*u)*Cos(v*PI/2)),true);
  var shell=Paint("F0EBDC",.8f);var liner=Paint("AB9D83",.37f);
  for(int i=0;i<24;i++){
   var t=Group(transform,"Thrown lid");Form(t,a,shell,V.zero,V.one);Form(t,ina,liner,V.zero,V.one);Rim(t,shell,1,.02f,.024f);top63[i].t=t;t.gameObject.SetActive(false);
   t=Group(transform,"Thrown bowl");low63[i].dye=Form(t,b,shell,V.zero,V.one).GetComponent<MeshRenderer>();Form(t,inb,liner,V.zero,V.one);Rim(t,liner,.99f,0,.024f);low63[i].t=t;t.gameObject.SetActive(false);
  }
  for(int i=0;i<ItemKinds63;i++){item63[i]=MakeItem63(catRoll,i);item63[i].gameObject.SetActive(false);}
  MakeGlow63();RushMake67();MakeCrate64();tray63.gameObject.SetActive(false);
 }
 // The latch has given way: decide everything at once, then only play it back.
 void OpenReward63(){
  take=Min(Batch,d.bag.Count);if(take<1)throw new System.InvalidOperationException();
  d.bag.CopyTo(0,openingColors,0,take);d.shellColor57=openingColors[0];
  d.bag.RemoveRange(0,take);int before=d.done;d.done+=take;d.pending+=take;
  earn=0;found="";prizeCode=4;bonusToys=featured=0;memory63=-1;new63=false;d.tempo=0;toughOpen68=toughOn68&&tough68==0&&ToughAt68(d.opens63);toughOn68=false;if(toughOpen68){goldAge63=0;hitV63-=3;shake63=1.2f;Open63Voice("coins",.9f,1);Open63Voice("reach2",.7f,1.3f);}d.opens63++;best63=Max(best63,take);
  float mult=Mult63;int at=-1;goldOpen63=false;for(int i=0;i<take;i++){goldCup63[i]=d.motion63>0&&GoldAt63(before-Skip63+i+1);goldOpen63|=goldCup63[i];}
  for(int i=0;i<take;i++){
   int id=Find63(before+i+1,memory63>=0||goldOpen63||rush67);results[i]=4;prizeDye[i]=0;worth63[i]=0;
   if(id>=0){memory63=id;at=i;continue;}
   int v=Max(1,RoundToInt(Min(1e8f,Base63*mult*(.5f+Next(81)/100f)*(goldCup63[i]?GoldTimes63:1)*(toughOpen68?ToughTimes68:1))));if(goldCup63[i])d.gold63++;worth63[i]=v;earn+=v;
  }
  if(at>0){worth63[at]=worth63[0];worth63[0]=0;}
  Earn68(earn,false);unswept63=(int)System.Math.Min(2000000000L,(long)unswept63+earn);
  if(memory63>=0){prize=1;cat=item63[memory63];selected63=memory63;RefreshShelf63();}
  else{prize=4;cat=toys[4];}
  Celebrate("",0);if(rush67){rushCount67+=take;rushCoin67=(int)System.Math.Min(2000000000L,(long)rushCoin67+earn);rushRounds67++;}else{gain63=0;gainPops63=0;d.rush67=Min(RushNeed67,d.rush67+take);}gainAge63=99;
  bonusAge=-ReleaseDelay-.05f;
  // The first bursts at once and the rest chase it, faster and faster. A memory waits for silence.
  float t=0,gap=.09f;int order=0;
  for(int i=0;i<11;i++){popped63[i]=i>=laidOut;at63[i]=0;}
  for(int i=memory63>=0?1:0;i<laidOut;i++){if(goldCup63[i])continue;at63[i]=t;t+=gap;gap=Max(.035f,gap*.82f);order++;}
  for(int i=0;i<laidOut&&goldOpen63;i++)if(goldCup63[i]){if(order>0)t+=.30f;at63[i]=t;order++;}   // the golden one goes last, after a breath
  hold63=0;Lids64Clear();
  if(memory63>=0){at63[0]=t+(order>0?.4f:.34f);hold63=at63[0];t=at63[0];}
  else{t=0;for(int i=0;i<laidOut;i++)t=Max(t,at63[i]);}
  end63=ReleaseDelay+t+(memory63>=0?(d.item63[memory63]==1?3.1f:2.1f):laidOut>1?.4f:.27f)+(goldOpen63?1.15f:toughOpen68?.75f:0);
  wait63=0;dirty=true;sinceSweep63++;
 }
 float Side63=>wait63-ReleaseDelay;
 void Pop63(int i,int order){
  popped63[i]=true;
  V at=i==0?stage.TransformPoint(P(0,.1f,0)):cups[i-1].pivot.position;
  bool quiet=i==0&&memory63>=0;
  int[] scale={0,2,4,7,9,12,14,16,19,21,24};
  if(quiet){Pitch63(airPop,.5f,.62f);Pitch63(sparkle,.5f,1);kick63=.25f;return;}
  float pitch=Pow(2,scale[Min(order,10)]/24f);
  Pitch63(pop,.62f+.03f*order,pitch);Pitch63(airPop,.5f+.04f*order,.9f+.05f*order);
  shake63=Max(shake63,.35f+.1f*order);kick63=1;
  int n=laidOut==1?20:laidOut<4?16:13;
  for(int k=0;k<n;k++)Spill63(at,laidOut>1&&i>0?.5f:.8f);
  if(order==(memory63>=0?laidOut-2:laidOut-1)){
   if(laidOut>1){Pitch63(airPop,.95f,.5f);Pitch63(tableHit,.7f,.6f);shake63=1.2f;}
   Pitch63(chink[laidOut>=3?2:laidOut>1?1:0],.62f,1);
  }
 }
 float R63=>UnityEngine.Random.value;
 void Spill63(V at,float wide,int way=0){
  int id=-1;for(int k=0;k<coin63.Length;k++)if(!coin63[k].t.gameObject.activeSelf){id=k;break;}
  if(id<0)return;
  ref Coin63 c=ref coin63[id];
  c.pos=at+P((R63-.5f)*wide,(R63-.3f)*.2f,-.15f-.2f*R63);
  bool low=way>0&&R63<(way==2?.5f:.34f);float vy=low?1.1f+1.4f*R63:way==1?2.8f+3.4f*R63:way==2?2.2f+3f*R63:way==3?2.2f+2.8f*R63:1.3f+2.9f*R63,g=9.4f,fly=(vy+Sqrt(vy*vy+2*g*Max(.1f,c.pos.y-TrayY)))/g;
  float tx=Clamp(at.x*.8f+(R63-.5f)*(low?3.3f:2.7f),-TrayX+.12f,TrayX-.12f),tz=Lerp(TrayFront+.12f,TrayBack-.12f,R63);
  c.vel=P((tx-c.pos.x)/fly,vy,(tz-c.pos.z)/fly);c.spin=P(R63*1400-700,R63*300,R63*1400-700);
  c.still=false;c.hops=0;c.go=-1;c.rest=0;c.t.localEulerAngles=P(R63*360,R63*360,R63*360);c.t.localScale=V.one;c.t.gameObject.SetActive(true);coins63++;
 }
 void StartSweep63(){
  if(sweep63>=0||coins63==0&&unswept63==0)return;
  sweep63=0;sinceSweep63=0;int n=0;
  for(int i=0;i<coin63.Length;i++)if(coin63[i].t.gameObject.activeSelf){coin63[i].go=.02f+.42f*n/Max(1,coins63)+.05f*R63;coin63[i].from=coin63[i].pos;n++;}
  for(int k=0;k<7;k++)StartCoroutine(Later63(.1f+.065f*k,k));
 }
 IEnumerator Later63(float t,int k){if(proof)yield break;yield return new WaitForSeconds(t);Pitch63(chimes[k],.2f,1);}
 void CoinTick63(float dt){
  Tray63(dt);if(d.motion63>0&&prize>=0)Pour63(dt);
  if(sweep63>=0){
   float before=sweep63;sweep63+=dt;
   if(sweep63>=.86f){sweep63=-1;unswept63=0;System.Array.Clear(level63,0,level63.Length);coins63=0;foreach(var c in coin63){if(rush67&&c.go<0){if(c.t.gameObject.activeSelf)coins63++;}else c.t.gameObject.SetActive(false);}Pitch63(bell,.32f,1.2f);return;}
  }
  V goal=cam.ViewportToWorldPoint(P(.80f,.94f,4.1f));
  for(int i=0;i<coin63.Length;i++){
   ref Coin63 c=ref coin63[i];
   if(!c.t.gameObject.activeSelf)continue;
   if(sweep63>=0&&c.go>=0){
    float u=Clamp01((sweep63-c.go)/.34f);if(u<=0)continue;
    c.pos=V.Lerp(c.from,goal,u*u)+V.up*(.55f*Sin(u*PI)*(1-u));
    c.t.localPosition=c.pos;c.t.Rotate(700*dt,0,200*dt);c.t.localScale=V.one*(1-.45f*u);
    if(u>=1){c.t.gameObject.SetActive(false);coins63--;}
    continue;
   }
   if(c.still)continue;
   c.vel.y-=9.4f*dt;c.pos+=c.vel*dt;c.t.Rotate(c.spin*dt);
   if(Abs(c.pos.x)>TrayX-.09f){c.pos.x=Clamp(c.pos.x,-TrayX+.09f,TrayX-.09f);c.vel.x*=-.4f;}
   if(c.pos.z<TrayFront+.09f){c.pos.z=TrayFront+.09f;c.vel.z*=-.4f;}
   int a=Clamp((int)((c.pos.x+TrayX)/(2*TrayX)*26),0,25),b=Clamp((int)((c.pos.z-TrayFront)/(TrayBack-TrayFront)*12),0,11);
   float floor=(c.pos.z<TrayBack?TrayY+level63[a,b]:TrayY)+.015f;
   if(c.pos.y<floor&&c.vel.y<0){
    c.pos.y=floor;
    if(c.hops++<2&&c.vel.y<-1){c.vel=P(c.vel.x*.5f,-c.vel.y*.34f,c.vel.z*.5f);c.spin*=.6f;}
    else{c.still=true;c.ca=a;c.cb=b;level63[a,b]+=.019f;c.t.localEulerAngles=P((R63-.5f)*22,R63*360,(R63-.5f)*22);}
   }
   c.t.localPosition=c.pos;
  }
 }
 bool goldThrow63;
 void Throw63(Transform from,bool lidPart,int color,V? go=null,V? turn=null){
  int i=half63++%24;ref Half63 h=ref (lidPart?ref top63[i]:ref low63[i]);
  h.t.position=from.position;h.t.rotation=from.rotation;h.size=Max(.05f,from.lossyScale.x);h.t.localScale=V.one*h.size;h.age=0;h.life=.8f;
  float side=from.position.x+(lidPart?.2f:-.2f)>0?1:-1;
  h.vel=P(side*(1.5f+1.5f*R63),lidPart?3.6f+R63:1.4f+R63,-.4f+1.6f*R63);h.spin=P(300*(R63-.5f),200*(R63-.5f),-side*(260+260*R63));
  if(go!=null)h.vel=go.Value;if(turn!=null)h.spin=turn.Value;
  if(!lidPart)h.dye.sharedMaterial=Paint(goldThrow63?GoldInk63:colors[color],.89f);
  h.t.gameObject.SetActive(true);
 }
 void HalfTick63(float dt){
  void Run(Half63[] set){for(int i=0;i<set.Length;i++){
   ref Half63 h=ref set[i];if(!h.t.gameObject.activeSelf)continue;
   h.age+=dt;h.vel.y-=9*dt;h.t.position+=h.vel*dt;h.t.Rotate(h.spin*dt,Space.World);h.t.localScale=V.one*h.size*(1-Smooth((h.age-h.life+.3f)/.3f));
   if(h.age>=h.life)h.t.gameObject.SetActive(false);}}
  Run(top63);Run(low63);
 }
 void Clear63(){
  hitY63=hitV63=0;sweep63=leave63=-1;unswept63=coins63=sinceSweep63=0;hold63=0;memory63=-1;System.Array.Clear(level63,0,level63.Length);
  foreach(var c in coin63)c.t.gameObject.SetActive(false);foreach(var h in top63)h.t.gameObject.SetActive(false);foreach(var h in low63)h.t.gameObject.SetActive(false);
  foreach(var t in item63)t.gameObject.SetActive(false);foreach(var g in glow63)g.gameObject.SetActive(false);foreach(var g in halo63)g.gameObject.SetActive(false);foreach(var g in rays63)g.gameObject.SetActive(false);
  RushDrop67();rushRays67.gameObject.SetActive(false);rushBells67=0;tray63.gameObject.SetActive(false);Lids64Clear();crate64.gameObject.SetActive(false);foreach(var h in hop64)h.t.gameObject.SetActive(false);
 }
 // Letting go gives back everything up to the last catch, so holding on means something.
 void Spring63(float dt,bool real){
  if(rush67||state!=Step.Reveal||prize>=0||dragging||real&&Input.GetKey(KeyCode.Space))return;
  float stop=age>=SecondStop?SecondStop:age>=CatchPoint?CatchPoint:0;
  if(age<=stop)return;
  float before=age;age=Max(stop,age-dt*2.6f);
  tooth=Min(tooth,FloorToInt((age-Wind1)*18/(Unlatch-Wind1)));
  if(before>stop+.02f&&age<=stop+.02f)Pitch63(tap,.3f,.8f);
 }
 void Desk63(float dt,bool real){
  enter63+=dt;gainAge63+=dt;goldAge63+=dt;goldShow63+=dt;toughAge68+=dt;Look63Gold();for(int i=0;i<11;i++)flare63[i]=Max(0,flare63[i]-dt*3.6f);kick63*=Exp(-dt*6);shake63*=Exp(-dt*9);
  CoinTick63(dt);HalfTick63(dt);Crate64Tick(dt);RushTick67(dt);
  if(leave63>=0){
   leave63+=dt;
   if(leave63>.5f&&sweep63<0&&(coins63>0||unswept63>0))StartSweep63();
   if(leave63>.62f&&sweep63<0&&coins63==0&&unswept63==0){leave63=-1;Leave();return;}
   Eye63();return;
  }
  if(real&&prize<0&&leave63<0)for(int k=0;k<4;k++)if(Input.GetKeyDown(KeyCode.Alpha1+k)){int m=k==3?0:k+1;if(m!=d.motion63){d.motion63=m;dirty=true;Tell("開け方："+motionName63[m]);EnterDesk();return;}}
  if(prize<0){Spring63(dt,real);Advance(dt);if(real&&enter63>.06f)Input63(dt);DeskPose();return;}
  wait63+=dt;clink=0;
  if(hold63>0){hold63-=dt;if(hold63<=0)age=Unlatch;}else Advance(dt);
  DeskPose();
  int order=0;
  for(int i=memory63>=0?1:0;i<laidOut;i++,order++)if(!popped63[i]&&Side63>=at63[i]){if(d.motion63>0)Burst63(i,order);else Pop63(i,order);}
  if(memory63>=0&&!popped63[0]&&Side63>=at63[0]){if(d.motion63>0)Burst63(0,order);else Pop63(0,order);}
  if(real&&d.motion63==0&&memory63>=0&&Side63>at63[0]+.8f&&(Input.GetMouseButtonDown(0)||Input.GetKeyDown(KeyCode.Space)))end63=Min(end63,wait63);
  for(int i=0;i<11;i++)click63[i]=Max(0,click63[i]-dt*4.2f);
  if(d.motion63>0){if(!Shut63(dt,real))return;}else if(wait63<end63)return;
  if(d.motion63>0){}else{
  Throw63(lid,true,0);Throw63(baseShell,false,openingColors[0]);
  for(int i=1;i<laidOut;i++){Throw63(cups[i-1].top,true,0);Throw63(cups[i-1].bottom,false,openingColors[Min(i,take-1)]);}
  }
  foreach(var t in item63)t.gameObject.SetActive(false);
  Stow();memory63=-1;found="";Between67();
  if(d.bag.Count>0){
   if(sinceSweep63>=6||coins63>(rush67?90:230))StartSweep63();
   EnterDesk();if(d.motion63>0)enter63=RushEnter67();return;
  }
  leave63=0;stage.gameObject.SetActive(false);foreach(var g in halo63)g.gameObject.SetActive(false);foreach(var g in rays63)g.gameObject.SetActive(false);foreach(var g in glow63)g.gameObject.SetActive(false);foreach(var g in under63)g.gameObject.SetActive(false);foreach(var c in cups)if(c!=null)c.pivot.gameObject.SetActive(false);
  Save();
 }
 // Called at the end of every desk pose: lift the scene off the tray and add the push of the burst.
 void Frame63(){
  if(d.motion63>0){Motion63();return;}
  lid.gameObject.SetActive(true);foreach(var g in glow63)g.gameObject.SetActive(false);foreach(var g in under63)g.gameObject.SetActive(false);
  if(!tray63.gameObject.activeSelf)tray63.gameObject.SetActive(true);
  float grow=Smooth(enter63/.15f),fill=state==Step.Reveal&&prize<0?1+.035f*Clamp01(age/Unlatch):1;
  float k=.78f*grow*fill;V up=P(0,.37f,0);
  if(laidOut<=1)stage.localScale=V.one*k;else stage.localScale*=k;
  stage.localPosition=stage.localPosition*.78f+up;
  if(hold63>0&&prize>=0)stage.localPosition+=P(.012f*Sin(wait63*97),.01f*Sin(wait63*131),0)*Calm63;
  for(int i=1;i<laidOut;i++){var c=cups[i-1];if(c==null)continue;c.pivot.localPosition=c.pivot.localPosition*.78f+up;c.pivot.localScale*=k;}
  cardRoll.gameObject.SetActive(false);
  if(memory63>=0&&prize>=0&&popped63[0]){
   float show=Smooth((Side63-at63[0]-.12f)/.45f);
   cat.localScale*=1+.55f*show;cat.localPosition+=P(0,-.34f,-.55f)*show;
  }
  if(memory63<0&&prize>=0){cat.gameObject.SetActive(false);glitter.gameObject.SetActive(false);}
  Eye63();
 }
 void Eye63(){
  float t=Time.time;
  cam.transform.localPosition=P(.018f*shake63*Sin(t*71)*Calm63,.55f+.022f*shake63*Sin(t*93)*Calm63,-5-.2f*kick63*Calm63);
 }
 void Update63(float dt){
  if(!trial)return;
  EasePicture63(Time.unscaledDeltaTime);Watch66Ease(dt);if(!AtDesk&&menu==Page.None)rushOver67+=dt;Rest63(dt);if(menu!=Page.Options&&!paused){Helper68Tick(dt);Mail68Tick(dt);Lost68Tick(dt);Tick70(dt);Giant68Tick(dt);Order68Tick(dt);FullShelf68Tick();}
  if(menu!=Page.Options)d.play63+=dt;
  doneBump63=Max(0,doneBump63-dt*2.6f);noticeTime63-=dt;Convert63();
  if(menu!=Page.Options&&!paused){Numa63(dt);Relay63Tick(dt);}RollSound63();
  tray63.gameObject.SetActive(AtDesk&&menu!=Page.Book);
 }

 // ---------------------------------------------------------------- words and pages
 static readonly Regex stars63=new Regex("★\\s*(＋?)\\s*([\\d,]+)\\s*枚"),plus63=new Regex("(＋)\\s*([\\d,]+)\\s*枚");
 readonly Dictionary<string,string> said63=new Dictionary<string,string>();int saidUnit63;
 string Say63(string s){
  if(!trial||string.IsNullOrEmpty(s))return s;
  if(saidUnit63!=Star63||said63.Count>600){said63.Clear();saidUnit63=Star63;}
  if(said63.TryGetValue(s,out var r))return r;
  string Turn(Match m)=>m.Groups[1].Value+(int.Parse(m.Groups[2].Value.Replace(",",""))*Star63).ToString("N0")+" コイン";
  r=stars63.Replace(s,Turn);r=plus63.Replace(r,Turn);r=r.Replace("記念メダル","\u0001").Replace("子がメダル","\u0002").Replace("メダル","コイン").Replace("\u0001","記念メダル").Replace("\u0002","子がメダル");
  said63[s]=r;return r;
 }
 // The floor comes back in a ring that starts where the player stands.
 V healAt63;
 float Progress63{get{int f=d.floor;float first=f==7?Skip63:Goal(f+1),last=Goal(f);return Clamp01((d.done-first)/Max(1,last-first));}}
 float healR67;
 void Heal63Set(){bool on=trial&&opening!=0;float r=on?40*Pow(Clamp01((slide-.10f)/.88f),1.45f):0;healR67=r-.4f;Shader.SetGlobalVector("_Heal",new Vector4(healAt63.x,healAt63.z,r-.4f,on?1:0));}
 float gainAge63=99,gain63;int gainPops63;
 long Shown63=>System.Math.Max(0L,d.coins-(sweep63>=0?RoundToInt(unswept63*(1-Clamp01((sweep63-.25f)/.55f))):unswept63)-(jackpot63>=0&&jackpot63<6?jackpotPay63-jackpotShown63:0));
 void Cash63(){
  if(rush67)return;
  PatchAt(ticketBlue,new Rect(W-262,15,245,61),1);
  float bump=sweep63>.3f?3*Abs(Sin(sweep63*26)):0;
  Pad(W-244,31-bump*.5f,28,28,"B35712",1,14);Pad(W-242,33-bump*.5f,24,24,"FFCB33",1,12);
  Txt(Coin68(Shown63),W-208,22-bump,176,45,24,Paper,true);
  if(!AtDesk&&menu==Page.None&&d.coins>=Cheapest63()){Pad(W-262,82,245,34,"9C2A1E",.95f,8);Txt("U  強化できます",W-262,82,245,34,16,Sun);}
 }
 string Guide63(){
  if(Ended68&&opening==0&&(d.finish||d.bag.Count==0&&Loose==0))return d.finish?d.ended63?"L で結果へ　　もう一度、あの夏へも行けます":"9 で屋上へ　　観覧車が動いています":d.floor>0?"1階の正面玄関へ　　二枚の半券を、合わせてみよう":"正面玄関へ　　二枚の半券を、合わせてみよう";
  if(d.floor==Last63&&Lit63&&opening==0)return d.ended63?"L で試作の結果を見る　　このまま続けてもかまいません":(d.floor+1)+"階にも、あの日の明かりが戻った";
  if(ReadyGate)return d.floor==Last63?(d.floor+1)+"階も片付いた！　 L で明かりを戻そう":"目標達成！　 L でシャッターを開けて、明かりを戻そう";
  if(opening!=0)return "シャッターが開いています";
  if(riding)return departments[d.floor+direction]+"へ移動中";
  if(CanDown&&d.bag.Count==0&&Loose==0)return "通路が開通！　 下り口に近づき、階段に照準を合わせて E";
  if(d.bag.Count>=BagMax)return "カゴがいっぱい！　 開封台に近づいて E";
  if(d.bag.Count>0)return "あと "+(BagMax-d.bag.Count)+" 個持てます　　開けるなら開封台で E";
  if(Loose>0)return "空カプセル "+Loose+" 個　　「屋上ゆき」の木箱に入れよう";
  if(d.coins>=Cheapest63())return "U で強化できます　　次の山へ行く前にどうぞ";
  return d.opens63==0?"山に近づいて、好きなカプセルをクリック　　3 個まで持てます":"好きなカプセルを拾おう　　次の強化まで あと "+Coin68(Cheapest63()-d.coins)+" コイン";
 }
 // The number grows with every capsule that bursts.
 void Gain63Draw(){
  if(gainAge63>1.5f||gain63<1)return;float a=gainAge63,pop=1+.42f*Exp(-a*13)*Cos(a*34),out63=Clamp01((a-1.15f)/.35f);
  int size=RoundToInt(Min(78,38+5*gainPops63+3.2f*Log(1+gain63,2))*pop*(1-.3f*out63));if(size<8||out63>=1)return;
  bool board63=jackpot63>=0&&jackpot63<7.4f;bool card=memory63>=0&&prize>=0;float x=W*(card?.80f:.5f),y=H*(board63?.41f:card?.30f:.255f)-14*Smooth(a*3)-30*out63;if(card)size=Min(size,46);string say="+"+Coin68(RoundToInt(Min(gain63,2e9f)));Swell63(say,x,y,size,68,"3A1610");Swell63(say,x-3,y-5,size,68,gainPops63>=3?"FFE45A":"FFF3C4");
  if(gainPops63>1)InkLabel(gainPops63+" 個",Min(W-110,x+size*(1.1f+.36f*Coin68(RoundToInt(Min(gain63,2e9f))).Length)),y-4,160,44,24,"FF8A5A",-6);
 }
 void DeskHud63(){
  if(!rush67&&rushOver67>2.5f||rush67&&rushAge67>1.1f)Gain63Draw();Gold63Hud();Tough68Hud();Tray68Hud();Rush67Hud();
  if(!rush67&&rushOver67>2.5f&&prize<0&&leave63<0&&(jackpot63<.9f||jackpot63>7.4f)){
   string s=state==Step.Turn?"左右に回して、黄色い端を探す":state==Step.Peel?"横に引いて、テープを剥がす":d.motion63==2?"押したまま、ぎゅっとにぎる":d.motion63==3?"押したまま、左右にひねる":dragging||age>0&&state==Step.Reveal?"そのまま上へ！　離すと少し戻る":"上に引いて開ける";
   PatchAt(ticketBlue,new Rect(W/2-215,14,430,50));Txt(s,W/2-210,17,420,42,20,Paper);
   if(d.opens63<6)Txt("Space を押し続けても、開けて閉じられます　／　1〜4 開け方を変える　／　Esc 台を離れる",W/2-260,H-42,520,28,14,Paper);
  }
  Shut63Hud();
  if(memory63<0||prize<0||Side63<at63[0]+.22f)return;
  int id=memory63,e=Entry63(id);float a=Clamp01((Side63-at63[0]-.22f)/.25f);bool core=id%6==0;
  float w=640,h=core?148:118,x=W/2-w/2,y=16;
  Pad(x+4,y+6,w,h,"2A1410",.45f*a,6);Pad(x,y,w,h,"F7EBCD",a,6);Pad(x,y,9,h,core?"D8362A":"1F8F88",a,3);
  if(a<.6f)return;
  Txt(itemName63[id]+(new63?"":"　 "+d.item63[id]+"つ目"),x+26,y+9,w-190,38,24,"843428",true);
  Txt(itemDate63[id][e],x+w-176,y+12,160,32,16,"7A5A48");
  Txt(itemLine63[id][e],x+26,y+48,w-46,34,19,"412D22",true);
  Txt(core?"思い出帳にのりました　／　"+CoreGift63(id):wait70.Contains(id)?"思い出の棚へ　＋5%　　どこかで、何かが動きだす……":"思い出の棚へ　　もらえるコイン ＋5%",x+26,y+h-34,w-46,28,16,core?"B3261E":"1F6B66",true);
 }
 void Upgrade63(float x,float y){
  Txt("コインで、いつでも何度でも強化できます",x,y-8,700,34,17,BoardInk,true);
  for(int i=0;i<Ups63;i++){
   float Y=y+22+i*43;bool open=Open63(i),full=Full63(i);long cost=Price63(i);bool can=open&&!full&&d.coins>=cost;
   Pad(x,Y,950,40,open?"FFF7DF":"D9CDB4",.9f,6);PrintAt(stickers[upIcon63[i]],new Rect(x+18,Y+1,38,38));
   Txt(upName63[i],x+84,Y-3,250,27,19,open?RedInk:"6A5C52",true);Txt(d.up63[i]>0?"Lv."+d.up63[i]:"",x+84,Y+20,120,20,14,BoardInk,true);
   Txt(Effect63(i),x+300,Y-1,425,42,i==7?16:18,BoardInk,true);
   if(Btn(!open?"まだ使えません":full?"最大":Coin68(cost)+" コイン",x+730,Y+2,206,36,can,can))Buy63(i);
  }
 }
 int shelfTop68=-1;   // the first floor shown on the page
 void Shelf63Page(float x,float y){
  int rows=ItemKinds63/6;if(shelfTop68<0)shelfTop68=Clamp(7-d.floor-1,0,rows-4);
  if(shelfTop68>0&&Btn("▲ 上の階",x+338,y+6,84,30))shelfTop68=Max(0,shelfTop68-2);if(shelfTop68<rows-4&&Btn("▼ 下の階",x+428,y+6,84,30))shelfTop68=Min(rows-4,shelfTop68+2);
  Txt("品 "+Kinds63+" / "+ItemKinds63+"　言葉 "+LineRead68+" / "+LineAll68+"　コイン ＋"+ShelfPlus68+"%",x,y-9,510,32,16,BoardInk,true);
  for(int r=0;r<4;r++){int f=shelfTop68+r;
   Txt((8-f)+"階　"+departments[7-f],x,y+30+r*103,300,24,15,RedInk,true);
   for(int i=0;i<6;i++){
    int id=f*6+i;float X=x+i%3*171,Y=y+55+r*103+i/3*38;bool have=d.item63[id]>0;string own=have?itemName63[id]+(Kept68(id)>1?" ×"+Kept68(id):""):"？";
    PatchAt(have&&selected63==id?ticketRed:ticketBlue,new Rect(X,Y,166,35),0,have?1:.39f);Txt(own,X+2,Y,162,35,own.Length>11?12:14,Paper);if(have&&CanHome68(id))Pad(X+150,Y+3,12,12,"FFD75E",1,6);else if(have&&d.home68[id]==2)Pad(X+150,Y+3,12,12,"57B79B",1,6);if(!filmingUI&&have&&GUI.Button(new Rect(X,Y,166,35),GUIContent.none,GUIStyle.none)){selected63=id;Gallery();}
   }
  }
  int can68=Waiting68;Txt(can68>0?"黄色い点の品は、重なったひとつを持ち主に返せる":Posted68>0?"返事を待っているはがき　"+Posted68:"同じ品でも、日付が違えば別の思い出",x,y+444,can68>0?340:510,28,15,BoardInk,true);
  if(can68>0&&Btn("まとめて返す　"+can68,x+356,y+439,156,36,true,true))SendAll68();
  float px=Min(W-536,Max(W*.704f-262,x+526));PrintAt(stockPaper,new Rect(px,H-196,524,178));
  if(d.item63[selected63]==0){Txt("最初の出会いを待っています",px,H-130,524,48,20,RedInk);return;}
  Txt(itemName63[selected63]+Home70(selected63),px,H-192,524,40,Home70(selected63)==""?22:18,RedInk);
  int n=Min(d.item63[selected63],itemDate63[selected63].Length),fit=d.home68[selected63]>0||CanHome68(selected63)?2:3,from=Max(0,n-fit);if(n>fit)from=(int)(Time.time/5f)%(n-fit+1);n=Min(n,from+fit);
  if(CanHome68(selected63)){if(Btn("ひとつを、持ち主に返す",px+142,H-64,240,36,true,true)&&SendHome68(selected63))Save();}
  else if(d.home68[selected63]==1)Txt("持ち主へ送りました。返事を待っています",px+22,H-60,490,28,16,"1F6B66",true);
  else if(d.home68[selected63]==2)Txt("返事「"+reply68[selected63]+"」",px+22,H-60,490,28,15,RedInk,true);
  for(int q=from;q<n;q++){int k=q-from;Txt(itemDate63[selected63][q],px+22,H-154+k*44,480,21,15,"7A5A48",true);Txt(itemLine63[selected63][q],px+22,H-134+k*44,490,25,16,BoardInk,true);}
 }
 bool Gate63(){
  if(!ReadyGate)return false;
  if(d.bottom==d.floor){int f=d.floor;d.bottom--;OrderEnd68();d.memories|=1<<f;All70(f);d.helper68=0;if(f==6)Settle68(d);dirty=true;OpenPartition(f);Voice63("heal",1);Voice63("swap",.9f);Save();Show(Page.None);return true;}
  Show(Page.Gate);return true;
 }
 // Both floors have their lights back. The page of results waits until the floor has been seen like that.
 bool Lit63=>trial&&d.bottom<Last63;float rest63;
 int Deep63=>trial?Max(Last63,d.bottom):d.bottom;
 void Rest63(float dt){
  if(!Lit63||Last63==0||d.ended63||opening!=0||riding||AtDesk||menu!=Page.None||jackpot63>=0||letter>=0||recall68>=0)return;
  rest63+=dt;if(rest63>25&&NearbyLetter()<0){d.ended63=true;dirty=true;Save();Show(Page.Gate);}
 }
 float sureTill68,againTill68;   // starting again throws the save away: it takes a second press
 void Result63(){
  float x=W/2-330,y=H/2-(d.finish?256:222);
  Pad(0,0,W,H,"122625",.5f,0);Pad(x,y,660,d.finish?512:444,"133F3E",.99f,14);
  Txt(d.lap68>0?(d.lap68+1)+"度めの夏　おつかれさまでした":"8階から"+(Last63+1)+"階まで　おつかれさまでした",x,y+18,660,54,29,Sun);
  Txt(Last63==0?"品の言葉、値段、個数は、まだ仮のものです":Last63+"階から先は、試作の感想を聞いてから作ります",x,y+70,660,32,17,Mint);
  int min=(int)d.play63/60;
  string[] left={"遊んだ時間","開けたカプセル","かせいだコイン","金のカプセル","見つけた品","読んだ言葉","強化した回数"};
  string[] right={min+" 分 "+((int)d.play63%60)+" 秒",((long)d.lap68*(Count-Skip63)+d.done-Skip63).ToString("N0")+" 個",Coin68((long)d.earned63+d.board63),d.gold63+" 個",Kinds63+" / "+ItemKinds63+" 種類、持ち主へ "+Replied68,LineRead68+" / "+LineAll68,d.buys63+" 回"};
  for(int i=0;i<7;i++){Txt(left[i],x+110,y+108+i*35,230,34,19,Paper,true);Txt(right[i],x+330,y+108+i*35,280,34,20,Sun,true);}
  bool sure=Time.unscaledTime<sureTill68;
  if(d.finish){
   bool again=Time.unscaledTime<againTill68;if(Btn(again?"もう一度押すと、8階から始まります":"もう一度、あの夏へ",x+160,y+364,340,50,true,true)){if(again){againTill68=0;NextLap68();return;}againTill68=Time.unscaledTime+6;}
   Txt("棚の品とはがきはそのまま。8階から始まり、もらえるコインは ＋"+50*Min(LapMost68,d.lap68+1)+"%",x,y+417,660,26,16,Mint);
   if(Btn("このまま歩く",x+64,y+452,250,42)){sureTill68=0;Show(Page.None);return;}
   if(Btn(sure?"もう一度押すと消えます":"ぜんぶ消して最初から",x+346,y+452,250,42,true,sure)){if(sure){sureTill68=0;Restart63();}else sureTill68=Time.unscaledTime+5;}
   return;}
  if(Btn("もう少し続ける",x+64,y+360,250,56,true,!sure)){sureTill68=0;Show(Page.None);return;}
  if(Btn(sure?"もう一度押すと消えます":"最初から遊ぶ",x+346,y+360,250,56,true,sure)){if(sure){sureTill68=0;Restart63();}else sureTill68=Time.unscaledTime+5;}
 }
 void Restart63(Ledger lap=null){
  var old=d;d=Fresh();d.rooftop=true;d.volume=old.volume;d.music=old.music;d.sound=old.sound;d.sense=old.sense;d.calm63=old.calm63;d.plain63=old.plain63;d.sfx63=old.sfx63;d.fps63=old.fps63;d.bigText63=old.bigText63;d.motion63=old.motion63;if(lap!=null)KeepLap68(lap);orderSay68=orderDone68=99;orderStep68=99;feverTry68=false;againTill68=0;fullSeen68=-1;later68=-1;trayLevel68=-1;lostAge68=99;giantFloor68=-1;foreach(var c in shower68)if(c.t)c.t.gameObject.SetActive(false);
  mail68=-1;mailRest68=0;hinted68=false;HelperReset68();StopRecall68();Clear63();Reset64();foreach(var b in rolls63){b.t.gameObject.SetActive(false);spare63.Push(b.t);}rolls63.Clear();flying63=swampOnWay=0;jackpot63=reach63=-1;star63=null;foreach(var f in spill63)f.t.gameObject.SetActive(false);gate63.localPosition=P(0,2.62f,-1.58f);RefreshBingo();latest=-1;HideCatch();dirty=true;BuildPile();RefreshShelf63();UpdateGates();Era();Show(Page.None);RoofVisit(true);Save();
 }

 // ---------------------------------------------------------------- the check: play both floors by itself
 IEnumerator Play63(){
  if(Arg63("-reel")){yield return Reel63();yield break;}
  if(System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s.StartsWith("-numa"))){yield return NumaProof();yield break;}
  if(Arg63("-mock64")){yield return Mock64();yield break;}
  if(Arg63("-mock63")){yield return Mock63();yield break;}
  for(int m=0;m<4;m++)if(Arg63("-motion"+m))d.motion63=m;
  yield return null;var end=new WaitForEndOfFrame();yield return end;
  float clock=0,deskTime=0,walk=0;int frames=0,trips=0,snaps=0;string dir=Path.Combine(Folder,"Trial63");Directory.CreateDirectory(dir);
  void Shot(string n){Capture();File.WriteAllBytes(Path.Combine(dir,n+".jpg"),capture.EncodeToJPG(90));snaps++;}
  float roofClock=0,lastWin=0;string winGaps="";
  void Roof(float t){while(t>0){float s=Min(.05f,t);int j=d.jackpots63;Numa63(s);roofClock+=s;if(d.jackpots63>j){winGaps+=" "+((roofClock-lastWin)/60).ToString("0.0");lastWin=roofClock;}t-=s;}}
  Check(trial&&SoundSave(d)&&Valid63(d)&&d.done==Skip63,"trial start");
  {string own=Path.Combine(OwnSound63.Folder,"proof63.wav");Directory.CreateDirectory(OwnSound63.Folder);
   foreach(int bits in new[]{16,24,32,99}){int size=bits==99?4:bits/8;var m=new MemoryStream();var w=new BinaryWriter(m);w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));w.Write(36+300*size);w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));w.Write(16);w.Write((short)(bits==99?3:1));w.Write((short)1);w.Write(44100);w.Write(44100*size);w.Write((short)size);w.Write((short)(size*8));w.Write(System.Text.Encoding.ASCII.GetBytes("data"));w.Write(300*size);
    for(int i=0;i<300;i++){float v=-.5f;if(bits==99)w.Write(v);else if(bits==16)w.Write((short)(v*32768));else if(bits==24){int q=(int)(v*8388608);w.Write((byte)q);w.Write((byte)(q>>8));w.Write((byte)(q>>16));}else w.Write((int)(v*2147483648f));}
    File.WriteAllBytes(own,m.ToArray());var c=OwnSound63.Load("proof63");var s=new float[300];if(c)c.GetData(s,0);Check(c&&c.samples==300&&c.frequency==44100&&Abs(s[150]+.5f)<.001f,"own sound "+bits);}
   File.WriteAllText(own,"not a sound");Check(OwnSound63.Load("proof63")==null&&OwnSound63.Load("nothing63")==null,"a broken own sound is left alone");File.Delete(own);}
  Shot("00-roof");RoofVisit(false);titleClock=0;BuildPile();yield return end;Shot("01-floor8");
  eye=wheel+P(-.6f,.29f,-3.6f);Face(wheel);Shot("02-shelf-empty");
  bool reel=Arg63("-film63");int reelTrip=0,reelFrames=0;bool filmed=false,filmedBatch=false,filmedMemory=false;string report="";
  float[] doneAt=new float[8];
  while(true){
   Check(SoundSave(d)&&Valid63(d),"sound");
   if(Needed==0&&d.bag.Count==0){
    int f=d.floor;doneAt[7-f]=clock;
    report+=" | "+(f+1)+"F at "+(clock/60).ToString("0.0")+" min, ups "+string.Join("/",d.up63)+", bag "+BagMax+", batch "+Batch+", coins "+d.coins+", items "+Items63;
    while(d.queue63>0||jackpot63>=0)Roof(.05f);
    if(f==Last63)break;
    Check(Core63(f)>0,(f+1)+"th floor memory before the shutter");
    toastTime=0;Shot("20-gate"+(f+1));Check(Gate63()&&opening==f,"shutter opens");for(int i=0;i<170;i++)SlideDoor(1f/30);Check(CanDown,"way down");
    eye=P(-7.49f,1.64f,-4.85f);yaw=21;pitch=0;WalkCamera();news=titleClock=toastTime=0;Shot("21-restored"+(f+1));
    eye=P(Lift,1.64f,2);StartRide(-1);for(int i=0;i<130&&riding;i++)Ride(1f/30);Check(d.floor==f-1&&!riding,f+"th floor");clock+=8;
    eye=P(-7.49f,1.64f,-4.85f);yaw=21;pitch=0;WalkCamera();titleClock=toastTime=0;yield return end;Shot("22-floor"+f);
    continue;
   }
   // one trip
   trips++;int want=Min(BagMax,Max(1,Needed));
   while(d.bag.Count<want){
    if(pileDirty)BuildPile();
    int id=-1;float near=float.MaxValue;for(int i=0;i<exposed.Count;i++){V v=Visible(exposed[i]);if(v.y+deckY<4*d.bottom-.08f)continue;float q=(v-P(-3,1.6f,2)).sqrMagnitude;if(q<near){near=q;id=i;}}
    Check(id>=0,"a capsule is in reach");Pick(id);clock+=.5f;walk+=.5f;Roof(.5f);
   }
   if(pileDirty)BuildPile();HideCatch();clock+=9/(1+.02f*d.up63[2]);walk+=9;Roof(9/(1+.02f*d.up63[2]));
   long owed=d.coins;EnterDesk();Check(AtDesk,"at the desk");
   int guard=0;
   while(AtDesk&&guard++<20000){
    bool film=!filmed&&trips==1||laidOut>=3&&!filmedBatch||memory63>=0&&!filmedMemory&&trips>1;
    if(prize<0&&leave63<0){
     if(state==Step.Turn){Turn(.427f);Turn(4);}
     if(state==Step.Peel)Pull(1f/60*2.4f*Speed);
     else if(state==Step.Open||state==Step.Reveal){dragging=true;Strain((state==Step.Open?0:age)+1f/60*2.1f*Speed);}
    }
    int jj=d.jackpots63;Update63(1f/60);roofClock+=1f/60;if(d.jackpots63>jj){winGaps+=" "+((roofClock-lastWin)/60).ToString("0.0");lastWin=roofClock;}Desk63(1f/60,false);Feedback(1f/60);clock+=1f/60;deskTime+=1f/60;
    if(reel){if(reelTrip==0&&Batch>=4&&d.bag.Count>=12)reelTrip=trips;if((trips==1||trips==reelTrip)&&guard%2==0)Shot("r"+(reelFrames++).ToString("00000"));}
    else if(film&&(prize>=0||leave63>=0)&&frames<700&&frames++%(memory63>=0?9:3)==0)Shot((laidOut>=2?"b":memory63>=0?"m":"a")+frames.ToString("000"));
    if(prize>=0&&wait63>=end63-.02f){if(laidOut>=3)filmedBatch=true;if(memory63>=0&&trips>1)filmedMemory=true;}
    if(leave63>=0&&trips==1)filmed=true;
    if(guard%200==0)yield return null;
   }
   bool post=Core63(3)>0;Check(!AtDesk&&d.pending==0&&(d.stored>0||post)&&unswept63==0&&d.coins>=owed,"trip closes");
   if(post&&d.stored==0){Roof(.6f);Check(d.queue63>0,"the empties went by themselves");}else{eye=Stand64(3.3f);Face(Mouth64);Check(target==11,"the hopper is in reach");long c0=d.coins;QuickDeposit();clock+=.6f;Roof(.6f);Check(d.queue63>0&&way64>0&&d.coins>c0&&d.stored==0,"capsules go into the contraption");}
   if(trips==1){Check(menu==Page.None,"the first ones are watched on their way");for(int i=0;i<900&&menu==Page.None;i++)Roof(1f/30);Check(menu==Page.Bingo&&way64<d.queue63+1,"the first one up shows the board");for(int i=0;i<90;i++){Update63(1f/30);roofClock+=1f/30;}Shot("10-board");Show(Page.None);}
   while(true){int best=-1;for(int i=0;i<Ups63;i++)if(!Full63(i)&&Open63(i)&&d.coins>=Price63(i)&&(best<0||Price63(i)<Price63(best)))best=i;if(best<0)break;
    if(d.buys63==0||d.buys63==20){Show(Page.Up);Shot("11-up"+d.buys63);Show(Page.None);}
    Check(Buy63(best),"buy");clock+=2.5f;}
   if(trips==8){eye=wheel+P(-.6f,.29f,-3.6f);Face(wheel);toastTime=news=0;Shot("12-shelf");Show(Page.Book);Shot("13-shelfpage");Show(Page.None);eye=P(-4.38f,1.64f,3.08f);Nearest();Shot("14-walk");}
   if(trips%6==0)yield return null;
  }
  if(reel){Application.Quit(0);yield break;}
  toastTime=0;Check(Gate63()&&Healing68==Last63,"the last shutter opens");for(int i=0;i<170;i++){SlideDoor(1f/30);if(i==70||i==110)Shot("29-heal7-"+i);}Check(Restored&&Lit63&&HasPhoto(Last63)&&d.bottom==Last63-1,"the last floor lit");Face(P(6,1.4f,6));Shot("29-lit7");if(Last63>0){for(int i=0;i<900&&menu==Page.None;i++)Rest63(1f/30);Check(menu==Page.Gate&&d.ended63,"result page");StartRide(-1);Check(!riding,"the floor below stays shut");Shot("30-result");Show(Page.None);}
  else{
   Check(d.done==Count&&Left==0&&!d.finish&&NearbyLetter()<0,"every capsule is opened");while(d.queue63>0||jackpot63>=0||line64.Count>0||flying63>0)Roof(.05f);
   foreach(var spot in new[]{P(0,1.64f,-5.5f),P(1.6f,1.64f,-5.7f)}){eye=spot;Face(P(0,1.5f,-7.8f));Check(target==10&&!Blocked(eye),"the front door is in reach");}titleClock=toastTime=news=0;Shot("30-door");
   Use();Check(letter==FinalTicket,"the two halves of the ticket");Shot("30-ticket");NextLetter();Check(letter==FinalNote,"her words");Shot("30-note");NextLetter();Check(d.finish&&menu==Page.Clear&&openingDay>0,"ten o'clock");
   for(int i=0;i<160;i++){TimeTick(1f/30);if(i==30||i==70||i==110||i==150){yield return null;yield return end;Shot("30-open"+i);}}
   OpeningRoof();Check(d.rooftop&&menu==Page.None&&Restored,"up to the roof");titleClock=toastTime=0;yield return null;yield return end;Shot("30-roof");Check(NearbyLetter()==1,"the letter under the hat");
   BoardWheel();for(int i=0;i<40*30&&aboard;i++){WheelView(1f/30);if(i==500){yield return end;Shot("30-wheel");}if(orbit>=1){StepOff();TurnLetter(1);}}Check(!aboard&&letter==1,"once round");Shot("30-letter1");NextLetter();Check(letter==2,"the first of September");Shot("30-letter2");NextLetter();Check(letter<0&&menu==Page.Gate&&d.ended63,"result page");Shot("30-result");Show(Page.None);
   Check(SoundSave(d)&&Valid63(d),"the finished save is sound");d.floor=0;RoofVisit(false);SyncDeck();UpdateGates();Era();eye=P(0,1.64f,-5.5f);Face(P(0,1.5f,-7.8f));Check(target==10,"the door again");StartRide(1);Check(riding,"the stairs are open");for(int i=0;i<160&&riding;i++)Ride(1f/30);Check(d.floor==1&&!riding,"the 2nd floor again");eye=P(Lift,1.64f,2);StartRide(-1);for(int i=0;i<160&&riding;i++)Ride(1f/30);Check(d.floor==0,"and down");
  }
  eye=wheel+P(-.6f,.29f,-3.6f);Face(wheel);Shot("31-shelf-end");
  Check(Core63(6)>0&&Core63(7)>0&&Core63(5)>0&&Core63(4)>0&&Core63(3)>0&&Core63(2)>0&&Kinds63>=38,"both memories and most things found: "+Kinds63);
  // saving: a broken main file goes back one step and says so; both broken starts over and keeps the pieces
  saveFile=Path.Combine(dir,"trial63.json");
  Check(Store(saveFile)&&Store(saveFile),"stored twice");
  long keep=d.coins,kept=Items63;
  File.WriteAllText(saveFile,"{broken");Load63(saveFile);
  Check(d.coins==keep&&Items63==kept&&noticeTime63>0&&File.Exists(saveFile+".broken"),"a broken save goes back one step and says so");
  var done=d;noticeTime63=0;File.WriteAllText(saveFile,"{broken");File.WriteAllText(saveFile+".bak","{broken");if(File.Exists(saveFile+".tmp"))File.Delete(saveFile+".tmp");
  d=Fresh();Load63(saveFile);Check(d.done==Skip63&&noticeTime63>0,"nothing readable: a fresh start that says so");
  // the hand: letting go returns to the last catch, Space opens by itself
  BuildPile();int kind=d.motion63=1;for(int i=0;i<3;i++)d.bag.Add(i);d.opens63=5;EnterDesk();
  for(int i=0;i<200&&state==Step.Peel;i++)DeskInput52(1f/60,i==0,true,false,200+i*14,300,false);
  Check(state==Step.Open,"the tape comes off sideways");float y=300;
  for(int i=0;i<400&&age<.95f;i++){y+=3;DeskInput52(1f/60,false,true,false,900,y,false);}
  Check(state==Step.Reveal&&age>=.95f&&prize<0,"pulled past the first catch");DeskInput52(1f/60,false,false,true,900,y,false);
  for(int i=0;i<90;i++)Desk63(1f/60,false);
  Check(Abs(age-CatchPoint)<.01f&&prize<0,"let go: back to the catch, not to the start");
  DeskInput52(1f/60,true,true,false,900,300,false);DeskInput52(1f/60,false,false,true,900,300,false);
  for(int i=0;i<400&&prize<0;i++){DeskInput52(1f/60,false,false,false,900,300,true);Advance(1f/60);}
  Check(prize>=0&&d.bag.Count==2,"Space opens it");for(int i=0;i<900&&prize>=0;i++)Desk63(1f/60,false);
  for(int m=2;m<4;m++){
   d.motion63=m;EnterDesk();Check(state==Step.Reveal&&age==0&&prize<0,motionName63[m]+": ready without the tape");
   for(int i=0;i<600&&age<.9f;i++)Hand63(1f/60,true,.004f,false);Check(age>=.9f&&prize<0,motionName63[m]+": the hand moves it");
   for(int i=0;i<90;i++){Hand63(1f/60,false,0,false);Desk63(1f/60,false);}Check(Abs(age-CatchPoint)<.01f,motionName63[m]+": let go, back to the catch");
   int had=d.bag.Count;for(int i=0;i<900&&prize<0;i++){Hand63(1f/60,true,.004f,false);Desk63(1f/60,false);}Check(prize>=0&&d.bag.Count==had-1,motionName63[m]+": opens by hand");
   for(int i=0;i<900&&prize>=0;i++)Desk63(1f/60,false);if(AtDesk&&d.bag.Count==0)for(int i=0;i<200&&AtDesk;i++)Desk63(1f/60,false);
  }
  d.motion63=1;if(!AtDesk){d.bag.Add(1);EnterDesk();}Leave();d.bag.Clear();
  Check(!AtDesk&&d.pending==0&&!tray63.gameObject.activeSelf,"leaving half way keeps the shells");d=done;
  for(int i=0;i<4;i++)d.bag.Add(i);BuildPile();EnterDesk();tray63.gameObject.SetActive(true);for(int i=0;i<380;i++)Spill63(V.zero,1);
  Application.targetFrameRate=-1;float worst=0,sum=0;for(int i=0;i<200;i++){CoinTick63(1f/60);DeskPose();yield return null;if(i>40){sum+=Time.unscaledDeltaTime;worst=Max(worst,Time.unscaledDeltaTime);}}
  Debug.Log("TRIAL63 380 coins: "+(159/sum).ToString("0")+" fps, slowest frame "+(worst*1000).ToString("0.0")+" ms");
  Debug.Log("TRIAL63 trips "+trips+" opens "+d.opens63+" total "+(clock/60).ToString("0.0")+" min, desk "+(100*deskTime/clock).ToString("0")+"%, jackpots "+d.jackpots63+" (minutes between"+winGaps+") third bowl "+d.reaches63+", coins capsules "+d.earned63+" board "+d.board63+report);
  Debug.Log("TRIAL63 PASS");Application.Quit(0);
 }
}
