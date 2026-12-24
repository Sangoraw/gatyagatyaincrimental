using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 const int Count=10000,Cols=50,Rows=40,Cells=Cols*Rows;
 static readonly string[] colors={"EE2D49","26CDBF","FF962C","9674E4","F96BA6","35A4F2"};
 static readonly string[] colorNames={"いちご","ミント","オレンジ","すみれ","ピーチ","ラムネ"};
 static readonly string[] classes={"ノーマル","レア","スーパーレア","エピック","伝説","シークレット"};
 static readonly string[] effects={"フリック","スター増量","まとめ取り","回収ボーナス","ライン加速","お宝センサー"};
 static readonly string[] benefits={"開封速度 +8%","コイン +1","一度に拾う数 +1","回収メダル +1","自動処理 +10%","収集率 +1%"};
 static readonly string[] skillNames={"指先のコツ","大きなカゴ","マグネット","連動オープン","返却レール","自動ライン","ロングリーチ","白玉増量","コイン増量","お宝探し",
   "軽い足取り","テープのコツ","あと一歩","指ならし","手を伸ばす","早足","殻のコツ","駆け足","遠くへ","仕上げ","引き寄せ","小走り","素早い開封"};
 static readonly int[] cap={5,5,4,5,1,5,3,2,3,3,1,1,1,1,1,1,1,1,1,1,1,1,1};
 static readonly int[] price={16,8,25,36,120,128,45,160,35,90,4,6,10,6,8,18,12,14,8,16,10,6,8};
 static readonly int[] oldNeeds={11,-1,14,13,16,15,12,19,18,17,1,10,0,1,3,2,3,4,2,8};
 static readonly float[] lineRate={0,.075f,.125f,.19f,.26f,.34f};
 static readonly int[] toyIds={0,1,2,3,5,6,7,8,9,10};
 static readonly int[] grades={0,0,1,1,-1,0,1,2,2,3,4};
 static readonly int[] chances={24,16,11,12,0,14,9,6,5,2,1};
 [Serializable] class Ledger{public System.Collections.Generic.List<Load60> rail60=new System.Collections.Generic.List<Load60>();public bool natural58;public int[] held58=new int[8];public int shellColor57;public string empty64="";public int sent64,nice64; public bool orbit57;public float intake57;public bool rooftop;public int[] swept=new int[8];
  public string[] stack=new string[Cells];
  public int memories,visited=7;public bool history;public int floor,bottom; public bool towerVersion,locks;
  public int rushCoins,tempo,marked,ticketSeed=101;
  public string tickets="";
  public int[] extra=new int[46];
  public int feverCount49;
  public int bonusBalls,wave48,clock48,take48,hit48,lost48,lines48; public Marble48[] balls48;
  public int stored,sent,reserved,boardSeed,hole,stakePay,stopSlot,runPay,runLines;
  public float px,py,vx,vy; public int pinSteps,missed;
  public float motion;
  public bool special;
  public long coins;public int version=15,medals,done,pending,dry,rolls,autoDone,skin;
  public int[] heights=new int[Cells],owned=new int[33],skill=new int[cap.Length],powers=new int[6];
  public List<int> bag=new List<int>();
  public bool music=true,sound=true,auto=true,finish,annex;
  public float volume=.14f,sense=1,lineElapsed;
  public int seed=81917;
  public int rush67,rushes67,rushBest67,rule67;public int[] up63=new int[Ups63],item63=new int[ItemKinds63],home68=new int[ItemKinds63],back70=new int[8];public int era70,pulls68,orderTone68,orderNeed68,orderHave68,orderAt68,orders68,lap68,card69,lapItems68,core68,big68,lost68,cap68,mailAt68,helper68,helperMet68,fuku68,chain68;public long board63,earned63;public int opens63,buys63,returns63;public float play63,lastWin68;public bool calm63,plain63,ended63;public int salt63,gold63;public int motion63=1;public int queue63,pot63,dryReach63,reaches63,jackpots63;public float potCoin63,sfx63=1;public int fps63=60;public bool bigText63;
 }
 Ledger d;
 bool dirty,saveError,readOnly;
 string saveFile;
 int Left=>Count-d.done;
 int Piled=>Left-d.bag.Count;
 static readonly int[] bagSizes={3,6,12,18,26,36};
 int BagMax=>trial?BagAt63(d.up63[1]):bagSizes[d.skill[1]];
 string BagUpgrade=>d.skill[1]==cap[1]?"容量 "+BagMax+" 個（最大）":"容量 "+BagMax+" 個 → "+bagSizes[d.skill[1]+1]+" 個";
 int Types{get{int n=0;foreach(int v in d.owned)if(v>0)n++;return n;}}
 static readonly int[] perk={0,1,2,1,2,0,1,0,2,1,2,0,1};
 int BonusSteps(int type){
  int count=0;for(int j=0;j<perk.Length;j++)if(perk[j]==type)count+=d.skill[j+10];return count;
 }
 bool Master(int book){
  var row=book==0?d.skill:d.extra;
  int start=book==2?23:0;
  for(int i=0;i<23;i++)if(row[start+i]==0)return false;
  return true;
 }
 float WalkFactor=>trial?(1+.02f*d.up63[2])*(Core63(2)>0?1.25f:1):1+(Master(0)?.1f:0)+.05f*(BonusSteps(0)+ExtraSteps(0,0));
 float Speed=>trial?Speed63:1+(Master(1)?.2f:0)+.25f*Hand(0)+ .04f*(BonusSteps(1)+ExtraSteps(0,1)+ExtraSteps(1,1))+.16f*d.skill[0]+.08f*d.powers[0]+.015f*Types+.01f*MemoryCount;
 bool Fever=>!trial&&d.tempo>=10;
 int Batch=>trial?Batch63:1+d.skill[3]+3*Hand(3)+(Fever?2:0);
 int Scoop=>trial?Scoop63:1+d.skill[2]+d.powers[2]+3*Hand(2)+(Fever?2:0);
 float Rate=>PlantRate(d.skill[5]);
 int Fee=>RoundToInt(15*Pow(1.25f,d.rolls)*(1-.1f*Plant(8)));
 int MedalFee=>CeilToInt(Fee*.75f);
 float Reach=>5.1f+2*Hand(6)+.3f*(BonusSteps(2)+ExtraSteps(0,2)+ExtraSteps(1,2))+d.skill[6]*1.5f;
 int PerShell=>1+d.skill[7];
 int Back=>2+d.powers[3]+d.skill[7];
 int Chance=>8+2*Hand(9)+d.powers[5]+2*d.skill[9];
 int Next(int limit){
  uint x=(uint)d.seed;x^=x<<13;x^=x>>17;x^=x<<5;d.seed=(int)x;
  return (int)(x%(uint)limit);
 }
 Ledger Fresh(){
  var a=new Ledger{era70=1};if(!proof)a.seed=Guid.NewGuid().GetHashCode()|1;
  a.boardSeed=a.seed;a.history=true;a.floor=a.bottom=7;a.towerVersion=a.locks=true;
  for(int i=0;i<Count;i++)a.heights[Slots[i]]++;
  var rng=new System.Random(41);
  for(int i=0;i<Cells;i++){
   char[] arr=new char[a.heights[i]];for(int j=0;j<arr.Length;j++)arr[j]=(char)('0'+rng.Next(6));
   a.stack[i]=new string(arr);
  }
  if(trial)Begin63(a);
  return a;
 }
 bool SoundSave(Ledger a){
  if(a==null||a.version!=15||a.heights==null||a.heights.Length!=Cells||a.skill==null||a.skill.Length!=cap.Length||a.powers==null||a.powers.Length!=6||a.owned==null||a.owned.Length!=33||a.bag==null||a.done<0||a.pending<0||a.pending>a.done||a.medals<0||a.coins<0||a.seed==0)return false;
  if(!Valid48(a))return false;
  if(a.tickets==null||a.tickets.Length>Count||a.marked<0||a.marked>Full)return false;
  if(a.stored<0||a.sent<0||a.stored>Count||a.sent>Count||a.stored+a.sent+a.pending>a.done||a.reserved<0||a.reserved>a.tickets.Length)return false;
  if(!Valid60(a))return false;
  if(!(a.intake57>=0&&a.intake57<=.5f)||a.orbit57&&(a.hole!=26||a.special))return false;
  if(a.hole<0||a.hole>26||a.stakePay<0||a.stakePay>124||a.stopSlot<0||a.stopSlot>=8||!(a.motion>=0&&a.motion<=1))return false;
  if(a.hole==26&&(!(Abs(a.px)<1&&a.py>0&&a.py<2.1f&&Abs(a.vx)<50&&Abs(a.vy)<50)||a.pinSteps<0||a.pinSteps>1800))return false;
  if(a.hole>0&&(a.stakePay!=0||(a.special?a.reserved:a.sent+a.bonusBalls)==0))return false;
  foreach(char t in a.tickets)if(t<'0'||t>'4')return false;
  if(a.tempo<0||a.tempo>=13||a.rushCoins<0)return false;
  if(a.extra==null||a.extra.Length!=46)return false;
  foreach(int rank in a.extra)if(rank<0||rank>1)return false;
  if(a.stack==null||a.stack.Length!=Cells)return false;
  for(int i=0;i<Cells;i++)if(a.heights[i]>0&&(string.IsNullOrEmpty(a.stack[i])||a.stack[i].Length<a.heights[i]))return false;
  int sum=a.done+a.bag.Count;
  foreach(int h in a.heights){if(h<0||h>50)return false;sum+=h;}
  foreach(int c in a.bag)if(c<0||c>=6)return false;
  for(int i=0;i<cap.Length;i++)if(a.skill[i]<0||a.skill[i]>cap[i])return false;
  for(int i=0;i<6;i++)if(a.powers[i]<0||a.powers[i]>5)return false;
  if(a.memories<0||a.memories>255||a.visited<0||a.visited>7)return false;
  if(sum!=Count)return false;
  if(a.towerVersion){
   if(a.locks&&(a.bottom<Lowest(a.done+a.bag.Count)&&!(trial&&a.bottom==-1&&a.done+a.bag.Count==Count)||a.bottom>a.floor))return false;
   if(a.floor<Lowest(a.done+a.bag.Count)||a.floor>7)return false;
   int[] expected=a.natural58?a.heights:new int[Cells];
   if(!a.natural58)for(int i=0;i<Count-a.done-a.bag.Count;i++)expected[Slots[i]]++;
   for(int i=0;i<Cells;i++){
    if(a.heights[i]!=expected[i]||a.heights[i]>0&&(!Inside58(i)||a.heights[i]>48||a.stack[i].Length!=a.heights[i]))return false;
    for(int j=0;j<expected[i];j++)if(a.stack[i][j]<'0'||a.stack[i][j]>'5')return false;
   }
  }
  return true;
 }
 // Keep the original save untouched and redistribute unopened colours onto one mound.
 void ImportOld(Ledger a){
  int PerBay=a.version==7?500:Cells;
  if(a.heights.Length!=PerBay||a.stack.Length!=PerBay)throw new InvalidDataException();
  var q=new Queue<char>();
  for(int i=0;i<PerBay;i++)for(int j=0;j<a.heights[i];j++)q.Enqueue(a.stack[i][j]);
  if(q.Count+a.done+a.bag.Count!=Count)throw new InvalidDataException();
  a.heights=new int[Cells];a.stack=new string[Cells];a.version=15;
  for(int i=0;i<Cells;i++)a.stack[i]="";
  int remaining=q.Count;
  for(int j=0;j<remaining;j++){
   int k=Slots[j];a.stack[k]+=q.Dequeue();a.heights[k]++;
  }
  a.floor=a.bottom=Lowest(Count-remaining);a.towerVersion=a.locks=true;
 }
 void UpgradeTree(Ledger a){
  a.extra=new int[46];
  if(a.version==13||a.version==14){
   if(a.skill.Length!=(a.version==14?23:20))throw new InvalidDataException();
   Array.Resize(ref a.skill,cap.Length);a.version=15;return;
  }
  if(a.version!=7&&a.version!=8&&a.version!=9&&a.version!=11)throw new InvalidDataException();
  if(a.skill.Length!=(a.version==11?10:6))throw new InvalidDataException();
  if(a.version<9)ImportOld(a);
  Array.Resize(ref a.skill,cap.Length);a.version=15;
  // Preserve previously owned branches without requiring a second purchase.
  for(int i=0;i<10;i++)if(a.skill[i]>0)
   for(int p=oldNeeds[i];p>=0;p=oldNeeds[p])a.skill[p]=Max(1,a.skill[p]);
 }
 void LoadData(){
  saveFile=Path.Combine(Application.persistentDataPath,"summer62.json");
  string v61=Path.Combine(Application.persistentDataPath,"summer61.json");
  string v60=Path.Combine(Application.persistentDataPath,"summer60.json");
  string v59=Path.Combine(Application.persistentDataPath,"summer59.json");
  string v58=Path.Combine(Application.persistentDataPath,"summer58.json");
  string v57=Path.Combine(Application.persistentDataPath,"summer57.json");
  string v56=Path.Combine(Application.persistentDataPath,"summer56.json");
  string v55=Path.Combine(Application.persistentDataPath,"summer55.json");
  string v54=Path.Combine(Application.persistentDataPath,"summer54.json");
  string v53=Path.Combine(Application.persistentDataPath,"summer53.json");
  string v52=Path.Combine(Application.persistentDataPath,"summer52.json");
  string v51=Path.Combine(Application.persistentDataPath,"summer51.json");
  string v50=Path.Combine(Application.persistentDataPath,"summer50.json");
  string v49=Path.Combine(Application.persistentDataPath,"summer49.json");
  string v48=Path.Combine(Application.persistentDataPath,"summer48.json");
  string v47=Path.Combine(Application.persistentDataPath,"summer47.json");
  string v46=Path.Combine(Application.persistentDataPath,"summer46.json");
  string v45=Path.Combine(Application.persistentDataPath,"summer45.json");
  string v44=Path.Combine(Application.persistentDataPath,"summer32.json");
  string v24=Path.Combine(Application.persistentDataPath,"arcade24.json");
  string v23=Path.Combine(Application.persistentDataPath,"arcade23.json");
  string v21=Path.Combine(Application.persistentDataPath,"arcade21.json");
  string v19=Path.Combine(Application.persistentDataPath,"arcade19.json");
  string v18=Path.Combine(Application.persistentDataPath,"arcade18.json");
  string v17=Path.Combine(Application.persistentDataPath,"arcade17.json");
  string v16=Path.Combine(Application.persistentDataPath,"arcade16.json");
  string v15=Path.Combine(Application.persistentDataPath,"arcade15.json");
  string v14=Path.Combine(Application.persistentDataPath,"arcade14.json");
  string v13=Path.Combine(Application.persistentDataPath,"arcade13.json");
  string v12=Path.Combine(Application.persistentDataPath,"arcade11.json");
  string last=Path.Combine(Application.persistentDataPath,"arcade09.json");
  d=Fresh();d.rooftop=true;
  if(proof)return;
  if(trial){Load63();return;}
  string prior=Path.Combine(Application.persistentDataPath,"arcade08.json");
  string oldFile=Path.Combine(Application.persistentDataPath,"arcade07.json");
  foreach(string path in new[]{saveFile,saveFile+".tmp",saveFile+".bak",v61,v61+".tmp",v61+".bak",v60,v60+".tmp",v60+".bak",v59,v59+".tmp",v59+".bak",v58,v58+".tmp",v58+".bak",v57,v57+".tmp",v57+".bak",v56,v56+".tmp",v56+".bak",v55,v55+".tmp",v55+".bak",v54,v54+".tmp",v54+".bak",v53,v53+".tmp",v53+".bak",v52,v52+".tmp",v52+".bak",v51,v51+".tmp",v51+".bak",v50,v50+".tmp",v50+".bak",v49,v49+".tmp",v49+".bak",v48,v48+".tmp",v48+".bak",v47,v47+".tmp",v47+".bak",v46,v46+".tmp",v46+".bak",v45,v45+".tmp",v45+".bak",v44,v44+".tmp",v44+".bak",v24,v24+".tmp",v24+".bak",v23,v23+".tmp",v23+".bak",v21,v21+".tmp",v21+".bak",v19,v19+".tmp",v19+".bak",v18,v18+".tmp",v18+".bak",v17,v17+".tmp",v17+".bak",v16,v16+".tmp",v16+".bak",v15,v15+".tmp",v15+".bak",v14,v14+".tmp",v14+".bak",v13,v13+".tmp",v13+".bak",v12,v12+".tmp",v12+".bak",last,last+".tmp",last+".bak",prior,prior+".tmp",prior+".bak",oldFile,oldFile+".bak"}){
   if(!File.Exists(path))continue;
   try{
    var a=JsonUtility.FromJson<Ledger>(File.ReadAllText(path));
    if(a.held58==null||a.held58.Length!=8)a.held58=new int[8];
    if(a.swept==null||a.swept.Length!=8)a.swept=new int[8];
    if(a.tickets==null)a.tickets="";
    if(a.version!=15){bool reshape=a.version>=9;UpgradeTree(a);if(reshape&&SoundSave(a))ImportOld(a);dirty=true;}
    if(!SoundSave(a))throw new InvalidDataException();
    if(!a.towerVersion){ImportOld(a);dirty=true;}
    if(!a.locks){a.locks=true;a.bottom=Lowest(a.done+a.bag.Count);dirty=true;}
    if(!a.history){a.history=true;a.visited=a.bottom;dirty=true;}
    a.rooftop=a.rooftop&&a.floor==7;d=a;lineClock=Clamp01(a.lineElapsed);readOnly=false;return;
   }catch(Exception e){Debug.LogWarning(e.Message);readOnly=true;}
  }
 }
 bool Store(string path){
  try{
   d.lineElapsed=lineClock;
   if(!SoundSave(d))throw new InvalidDataException("Inventory mismatch");
   File.WriteAllText(path+".tmp",JsonUtility.ToJson(d));
   if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");else File.Move(path+".tmp",path);
   return true;
  }catch(Exception e){Debug.LogWarning(e.Message);return false;}
 }
 void Save(){
  if(tour||proof||d==null||!dirty||readOnly)return;
  saveError=!Store(saveFile);dirty=saveError;
 }
 void OnApplicationQuit(){Save();}
 void OnApplicationFocus(bool focus){if(tour){if(!focus&&!proof)TourPause(true);return;}if(!focus){dragging=holding=false;Save();if(!proof&&!robot&&d!=null&&menu==Page.None)Show(Page.Options);}}
 string FullName(int code)=>new[]{"","ソーダ色の","純金の"}[code/11]+names[code%11];
 int Grade(int code)=>code/11==2?5:Min(4,grades[code%11]+code/11);
 int Draw(out int value){
  value=0;
  if(Next(100)>=Chance&&d.dry<15){d.dry++;value=2+Next(4)+d.powers[1]+d.skill[8];d.coins+=value;return 4;}
  d.dry=0;int p=Next(100),id=0;
  foreach(int t in toyIds){p-=chances[t];if(p<0){id=t;break;}}
  int rarity=Next(100);
  int code=id+11*(rarity<3+3*Plant(9)?2:rarity<18?1:0);
  // Late discoveries fill the album without changing the chance of a toy.
  if(Left<=500&&d.owned[code]>0&&Types<30){
   int offset=Next(30);
   for(int j=0;j<30;j++){
    int k=(j+offset)%30,missing=11*(k/10)+toyIds[k%10];
    if(d.owned[missing]==0){code=missing;break;}
   }
  }
  d.owned[code]++;return code;
 }
 int take,earn,prizeCode,bonusToys;
 string found="";
 int ChooseVariant(int code){
  int id=code%11;
  foreach(var mr in toys[id].GetComponentsInChildren<MeshRenderer>(true)){
   if(!originalColors.TryGetValue(mr,out var mat)){mat=mr.sharedMaterial;originalColors[mr]=mat;}
   Color tint=mat.GetColor("_Tint");
   bool use=tint.maxColorComponent>.56f&&Min(tint.r,tint.b,tint.g)<.81f;
   mr.sharedMaterial=!use||code<11?mat:code>=22?Paint("FFBB29",1):Paint("63D9F5",.8f);
  }
  return id;
 }
 Dictionary<MeshRenderer,Material> originalColors=new Dictionary<MeshRenderer,Material>();
 void OpenReward(){
  if(trial){OpenReward63();return;}
  take=Min(Batch,d.bag.Count);if(take<1)throw new InvalidOperationException();
  d.bag.CopyTo(0,openingColors,0,take);d.shellColor57=openingColors[0];
  d.bag.RemoveRange(0,take);d.done+=take;d.pending+=take;
  PulseProgress(take);Discover();
  earn=bonusToys=featured=0;found="";prizeCode=4;
  for(int i=0;i<take;i++){
   int code=Draw(out int value);EarnChip();prizeDye[i]=latest;results[i]=code;earn+=value;
   if(code==4)continue;
   bonusToys++;
   if(prizeCode==4||Grade(code)>Grade(prizeCode)){featured=i;prizeCode=code;found=(d.owned[code]==1?"NEW  ":"")+FullName(code);}
  }
  int extraCoins=2*take*Hand(8)+d.rushCoins;d.rushCoins=0;earn+=extraCoins;d.coins+=extraCoins;
  bool hot=Fever;d.tempo=(d.tempo+1)%13;
  if(hot){d.coins+=earn;earn*=2;}
  if(d.tempo==10){earn+=10;d.coins+=10;Celebrate("大当たり！ ＋"+earn,earn);}
  else Celebrate(earn>0?(hot?"２倍！ ＋":"＋")+earn+" コイン":bonusToys>0?"おもちゃ発見！":"",earn);
  SidePrizes();prize=ChooseVariant(prizeCode);cat=toys[prize];if(prize==4)MedalTint(cat,prizeDye[featured]);dirty=true;
  bonusAge=-ReleaseDelay-.13f;
 }

 const int AnnexCost=500;
 Transform annexRoot;
 bool confirmAnnex;
 void UpdateAnnex(){
  annexRoot.gameObject.SetActive(d.annex);
  Shader.SetGlobalFloat("_Annex",d.annex?1:0);
 }
 bool BuyAnnex(){
  if(d.annex||d.coins<AnnexCost)return false;
  d.coins-=AnnexCost;d.annex=true;UpdateAnnex();
  if(Abs(eye.x-.67f)<1.82f&&Abs(eye.z-Far-.61f)<.91f)eye.z=Far-1.45f;
  dirty=true;Save();Play(bell,.5f);Tell("山の奥に開封台が増えました");return true;
 }
 void NewShift(){
  if(!d.finish)return;
  opening=0;var old=d;d=Fresh();course=0;focusSkill=1;d.owned=old.owned;d.memories=old.memories;titleClock=5;openingDay=news=0;Era();d.volume=old.volume;d.music=old.music;d.sound=old.sound;d.sense=old.sense;d.skin=old.skin;
  RefreshBingo();latest=-1;HideCatch();bonusAge=3;lineClock=0;lastRoll=-1;dirty=true;BuildPile();RepaintLine();eye=Spawn;pitch=StartPitch;yaw=StartYaw;UpdateAnnex();
  Show(Page.None);RoofVisit(true);Tell("新しいシフト   図鑑と収集ボーナスを引き継ぎました");
 }
 void CheckFinish(){
  if(Left==0&&Loose==0&&!d.finish){Tell("片付け完了！   1階の正面玄関へ");Play(bell,.6f);}
 }
 // Initial routes stay affordable. The last ranks are priced separately
 // because bag size, batch size and automatic throughput have different yields.
 static readonly int[][] rankFees51={
  new[]{16,48,380,3400,15200},new[]{6,24,220,1900,8800},
  new[]{25,75,850,5200},new[]{36,108,1200,6500,21400},new[]{120},
  new[]{128,384,3900,15100,39500},new[]{45,135,4000},new[]{160,2900},
  new[]{35,105,6100},new[]{90,270,11300}
 };
 int Cost(int i)=>d.skill[i]>=cap[i]?0:i>=10?price[i]:rankFees51[i][d.skill[i]];
 bool Ready(int i){
  if(i==1||d.skill[i]>0)return true;
  foreach(int adjacent in links[i])if(d.skill[adjacent]>0)return true;
  return false;
 }
 bool Buy(int i){
  if(!Ready(i)||d.skill[i]>=cap[i]||d.medals<Cost(i))return false;
  if(i==1){previousSlots=BagMax;basketGlow=1.55f;}
  d.medals-=Cost(i);d.skill[i]++;dirty=true;Play(bell,.4f);
  if(i==4){if(!AtDesk)Stow();FeedShells(d.stored);}
  if(i==5)RepaintLine();
  Tell(i==1?"カゴ拡張！   "+BagMax+" 個まで持てます":skillNames[i]+"    Lv."+d.skill[i]);return true;
 }
 int Spin(bool medals=false){
  if(medals?d.medals<MedalFee:d.coins<Fee)return -1;
  List<int> possible=new List<int>();for(int i=0;i<6;i++)if(d.powers[i]<5)possible.Add(i);
  if(possible.Count==0)return -1;
  if(medals)d.medals-=MedalFee;else d.coins-=Fee;d.rolls++;int a=possible[Next(possible.Count)];d.powers[a]++;dirty=true;
  Play(pop,.72f);return a;
 }
 float lineClock;
 void TickLine(float dt){
  if(!d.auto||Rate==0||Piled==0)return;
  if(dt>0)dirty=true;
  lineClock+=dt*Rate;
  if(lineClock<1)return;
  Automatic58();lineClock--;d.done++;GateNotice58();d.autoDone++;StartRun();LoadRail60(1);d.sent++;d.bonusBalls+=PerShell-1;d.runPay+=Back+Plant(7);d.medals+=Back+Plant(7);d.coins+=Plant(4);dirty=true;
  PulseProgress(1);Discover();int code=Draw(out int money);EarnChip();
  if(!AtDesk&&d.autoDone%10==0)Celebrate("自動  "+d.autoDone+" 個",0);
  if(code!=4&&d.owned[code]==1)Tell("自動ラインで発見   "+FullName(code));
  pileDirty=true;CheckFinish();
 }
}
