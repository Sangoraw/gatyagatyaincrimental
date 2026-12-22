using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {

 const string BoardInk="102B69",RedInk="CF3417",BoardLemon="FFCF27",BoardCream="FFEAC6";
 bool boardSettings;
 // Each purchase is explicit. Keep the selected destination until it is reached.
 bool BuyRouteStep(int first){
  if(!UnlockTile(first))return false;
  stamped=first;stampAt=Time.unscaledTime;routeIndex=0;
  Play(tears[3],.49f);Save();return true;
 }
 float stampAt=-10;
 int stamped=-1;
 Texture2D logo,robotPrint,stockPaper;
 Texture2D[] stickers=new Texture2D[30];
 void CatalogArt(){
  if(logo)return;
  var sheet=new Texture2D(2,2);
  sheet.LoadImage(Resources.Load<TextAsset>("Catalog").bytes);
  Texture2D Print(int x,int y,int w,int h,bool round=false){
   var pix=sheet.GetPixels(x,sheet.height-y-h,w,h);
   if(round)for(int j=0;j<h;j++)for(int i=0;i<w;i++){
    float r=Distance2D(i+.5f-w*.5f,j+.5f-h*.5f);
    pix[j*w+i].a=Clamp01(w*.5f-r);
   }
   var t=new Texture2D(w,h,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
   t.SetPixels(pix);t.Apply(true,true);return t;
  }
  logo=Print(0,0,1240,179);
  robotPrint=Print(1061,306,584,299);
  int[,] art={{215,365,65},{134,715,96},{564,461,78},{350,584,81},{516,756,61},{877,318,89},{495,280,64},{884,581,59},{676,614,54},{803,762,69}};
  for(int i=0;i<10;i++){
   int r=art[i,2];stickers[i]=Print(art[i,0]-r,art[i,1]-r,2*r,2*r,true);
  }
  Destroy(sheet);
  sheet=new Texture2D(2,2);
  sheet.LoadImage(Resources.Load<TextAsset>("Skills").bytes);
  int[] cx={164,437,705,970,1238,159,428,697,965,1238,155,426,694,965,1239,151,421,692,960,1240};
  int[] cy={158,439,716,985};
  for(int i=0;i<20;i++){
   int r=i>=15?126:128;
   stickers[10+i]=Print(cx[i]-r,cy[i/5]-r,2*r,2*r,true);
  }
  Destroy(sheet);
  stockPaper=Resources.Load<Texture2D>("Fold");
  ticketRed=InkPatch("B42E19",23);ticketBlue=InkPatch("232831",64);
  ticketGold=InkPatch("FFD22C",87);seal=InkPatch("C92712",17,true);
 }
 void PrintAt(Texture t,Rect r){
  if(filmingUI)FilmPanel(r,"FFFFFF",1,0,t);else GUI.DrawTexture(r,t);
 }
 static readonly Vector2[] route={
  new Vector2(213,267),new Vector2(388,388),new Vector2(557,277),new Vector2(386,207),
  new Vector2(553,509),new Vector2(706,389),new Vector2(720,197),new Vector2(388,574),
  new Vector2(216,514),new Vector2(79,388),
  new Vector2(294,331),new Vector2(289,201),new Vector2(632,221),new Vector2(479,446),
  new Vector2(476,326),new Vector2(659,302),new Vector2(655,478),new Vector2(479,572),
  new Vector2(296,450),new Vector2(297,573),new Vector2(483,204),new Vector2(118,483),
  new Vector2(113,293)
 };
 // Each small step bridges two large capsules. Either end can be the entrance.
 static readonly List<int>[][] courses={CreateLinks(0),CreateLinks(1),CreateLinks(2)};
 List<int>[] links=>courses[course];
 static List<int>[] CreateLinks(int page){
  int[,] pairs={{1,0},{0,3},{2,6},{1,4},{1,2},{2,5},{4,5},{4,7},{1,8},{8,7},{3,2},{8,9},{9,0}};
  if(page==1)pairs=new int[,]{{1,0},{0,3},{9,5},{1,2},{2,3},{3,5},{5,4},{4,6},{6,7},{7,8},{8,9},{8,4},{0,9}};
  if(page==2)pairs=new int[,]{{1,0},{0,3},{9,6},{1,9},{1,2},{3,8},{2,4},{4,7},{6,3},{8,5},{7,5},{6,4},{6,5}};
  var graph=new List<int>[10+pairs.GetLength(0)];
  for(int i=0;i<graph.Length;i++)graph[i]=new List<int>();
  for(int j=0;j<pairs.GetLength(0);j++)for(int k=0;k<2;k++){
   int end=pairs[j,k];graph[10+j].Add(end);graph[end].Add(10+j);
  }
  return graph;
 }
 int routeIndex;
 readonly List<int> starts=new List<int>();
 readonly int[] pathCost=new int[route.Length],toward=new int[route.Length];
 readonly bool[] visited=new bool[route.Length],marked=new bool[route.Length];
 // Search back from the goal. Stop on each currently purchasable tile.
 int PreviewPath(int goal){
  starts.Clear();Array.Clear(marked,0,marked.Length);
  if(Accessible(goal))return goal;
  for(int i=0;i<route.Length;i++){
   pathCost[i]=int.MaxValue;toward[i]=-1;visited[i]=false;
  }
  pathCost[goal]=Ticket(goal);
  while(true){
   int best=-1;
   for(int i=0;i<route.Length;i++)
    if(!visited[i]&&pathCost[i]!=int.MaxValue&&(best<0||pathCost[i]<pathCost[best]))best=i;
   if(best<0)break;
   visited[best]=true;
   if(Accessible(best)){starts.Add(best);continue;}
   foreach(int j in links[best]){
    if(Rank(j)>0)continue;
    int cost=pathCost[best]+Ticket(j);
    if(cost<pathCost[j]){pathCost[j]=cost;toward[j]=best;}
   }
  }
  if(starts.Count==0)return 1;
  routeIndex%=starts.Count;
  int first=starts[routeIndex];
  for(int i=first;i>=0;i=toward[i])marked[i]=true;
  return first;
 }
 static readonly string[] stepText={"歩行とダッシュが速くなる","テープ剥がしと開封が速くなる","少し遠くのカプセルも拾える"};
 static readonly string[] stepEffect={"移動速度 ＋5%","開封速度 ＋4%","拾える距離 ＋0.3 m"};
 static readonly string[] stepMark={"速","開","拾"};
 // Second sheet follows two winding trails, with shortcuts between them.
 static readonly Vector2[] practice={
  new Vector2(233,515),new Vector2(81,523),new Vector2(82,238),new Vector2(245,246),
  new Vector2(550,232),new Vector2(396,244),new Vector2(703,251),new Vector2(704,526),
  new Vector2(546,505),new Vector2(391,528)
 };
 static readonly Vector2[] works={
  new Vector2(260,212),new Vector2(85,383),new Vector2(253,551),new Vector2(472,205),
  new Vector2(476,561),new Vector2(696,382),new Vector2(465,379),new Vector2(703,566),
  new Vector2(693,206),new Vector2(267,385)
 };
 Vector2 TilePosition(int i){
  if(course==2){
   if(i<10)return works[i];
   var mid=(works[links[i][0]]+works[links[i][1]])*.5f;
   return mid+new Vector2(Sin(2*i)*8,Sin(i)*6);
  }
  if(course==1){
   if(i<10)return practice[i];
   int a=links[i][0],b=links[i][1];
   Vector2 start=practice[a],end=practice[b];
   if(Abs(start.x-end.x)<80)return (start+end)*.5f+new Vector2(20*Sin(i),0);
   return (start+end)*.5f+new Vector2(0,42*(i%2==0?-1:1));
  }
  return route[i];
 }
 float TileRadius(int i)=>i>=10?21:course==2?(i==5?55:45):course==1?44:i==1||i==5?63:i==2||i==3?54:46;
 void SkillTree(float x,float y){
  CatalogArt();
  var offset=new Vector2(x,y);
  Pad(0,0,W,H,"151C35",1,0);
  PrintAt(stockPaper,new Rect(x,y,1280,720));
  PrintAt(logo,new Rect(x,y,858,124));
  PatchAt(ticketBlue,new Rect(x+842,y-3,452,119),-1);
  InkLabel("★ メダル   "+d.medals.ToString("N0"),x+866,y+6,386,55,31,Paper,-2);
  int total=0;foreach(int lv in d.skill)if(lv>0)total++;foreach(int lv in d.extra)total+=lv;
  InkLabel("印 "+total+"/69　"+(course==0?"全印で歩行＋10%":course==1?"全印で開封＋20%":"全印で自動＋20%"),x+870,y+57,376,46,20,"FFE066",-2);
  void Dot(Vector2 p,float r,string col,float a=1)=>Pad(p.x-r,p.y-r,2*r,2*r,col,a,CeilToInt(r));
  bool closed=course!=0&&d.skill[1]==0;
  int first=PreviewPath(focusSkill);
  Vector2 Loc(int i)=>offset+TilePosition(i);
  for(int i=10;i<links.Length;i++)foreach(int j in links[i]){
   bool lit=marked[i]&&marked[j]&&(toward[i]==j||toward[j]==i);
   bool owned=Rank(i)>0||Rank(j)>0;
   Vector2 from=Loc(i),to=Loc(j);
   var mid=Vector2.Lerp(from,to,.52f)+new Vector2(Sin(i*11+j)*6,Sin(i+j)*6);
   string hue=lit?RedInk:owned?BoardInk:"B39C81";
   SkillLink(from,mid,hue);SkillLink(mid,to,hue);
  }
  foreach(int i in treeOrder){
   Vector2 p=Loc(i);int lv=Rank(i);
   bool small=i>=10,ready=Accessible(i),picked=focusSkill==i;
   float rad=TileRadius(i);
   bool hover=!filmingUI&&OnOrb(Event.current.mousePosition,p,rad+3);
   float pulse=i==stamped?Clamp01((Time.unscaledTime-stampAt)/.32f):1;
   float r=rad*(hover?1.05f:1)*(1+.13f*Sin(PI*pulse));
   if(!picked&&marked[i])Dot(p,r+6,BoardLemon);
   if(picked||hover){
    Dot(p,r+11,RedInk);Dot(p,r+8,BoardLemon);
   }
   Dot(p,r+2,ready?BoardInk:"8B8073");
   if(small){
    Dot(p,r-1,ready?BoardLemon:BoardCream);
    if(lv>0)PrintSeal(p,2*r+2,"済",-14+i%4*3);
    else InkLabel(course==2&&StepClass(i)==0?"機":stepMark[StepClass(i)],p.x-22,p.y-22,44,44,17,ready?BoardInk:"877669",i%5-2);
   }else{
    PrintAt(stickers[course*10+i],new Rect(p.x-r,p.y-r,2*r,2*r));
    if(!ready)Dot(p,r,BoardCream,.59f);
    if(lv>0){
     var q=p+new Vector2(r*.72f,r*.68f)*(i==2||i==3?-1:1);
     PrintSeal(q,39,lv==MaxRank(i)?"済":lv.ToString(),-10+i%3*4);
    }
   }
   if(!filmingUI&&GUI.Button(new Rect(p.x-rad-3,p.y-rad-3,2*rad+6,2*rad+6),GUIContent.none,GUIStyle.none)&&hover){
    focusSkill=i;routeIndex=0;Play(tap);return;
   }
  }
  int id=focusSkill,level=Rank(id),fee=Ticket(id);
  bool minor=id>=10,full=level==MaxRank(id),open=Accessible(id);
  int category=minor?perk[id-10]:0;
  float a=x+796;
  PatchAt(ticketGold,new Rect(a+11,y+137,454,262),-1,.68f);
  InkLabel(minor?"小マス  /  一度きり":MaxRank(id)>1?"大マス    Lv."+level+" / "+MaxRank(id):"大マス  /  特別な能力",a+13,y+142,450,37,20,BoardInk,-2,true);
  InkLabel(TileName(id),a+10,y+174,459,65,35,BoardInk,-3);
  if(id==5&&course==0){
   PatchAt(robotPrint,new Rect(a+85,y+236,309,156),-2);
  }
  else if(!minor)PrintAt(stickers[course*10+id],new Rect(a+164,y+238,150,150));
  else{
   var center=offset+new Vector2(1035,322);
   Dot(center,68,BoardInk);Dot(center,61,BoardCream);
   Txt(course==2&&category==0?"機":stepMark[category],a+153,y+259,172,123,64,RedInk);
  }
  InkLabel(Detail(id),a+2,y+405,474,45,22,BoardInk,-1,true);
  InkLabel(ResultLabel(id),a+2,y+454,474,48,25,RedInk,-1);
  string status=closed?"まず基本編のカゴを解放":!open?"道 "+(routeIndex+1)+" / "+starts.Count+"      解放まで 合計 "+pathCost[first]+" 枚":full?(course==0&&id==7?"自動ライン　１個で ★ "+(Back+Plant(7))+" 枚":"解放済み"):d.medals<fee?"あと "+(fee-d.medals)+" 枚":"";
  if(!closed&&open&&!full){
   string note=course==2?Production51(id):course==0&&id==7?"自動 ★ "+(Back+Plant(7))+" → "+(Back+Plant(7)+1)+" 枚":"";
   if(note!=""&&status.Length+note.Length<29)status=note+(status==""?"":"　"+status);
   else if(status=="")status="強化後の残り　★ "+(d.medals-fee).ToString("N0")+" 枚";
  }
  Txt(status,a+2,y+504,474,39,17,BoardInk);
  bool can=!full&&open&&d.medals>=fee;
  bool ActionBox(string label,Rect box,string col,bool on=true,int size=19){
   bool over=on&&!filmingUI&&box.Contains(Event.current.mousePosition);
   PatchAt(col==BoardInk&&!over?ticketBlue:ticketRed,box,0,on?1:.49f);
   InkLabel(label,box.x,box.y-2,box.width,box.height,size,over?BoardLemon:Paper,-1);
   return !filmingUI&&on&&GUI.Button(box,GUIContent.none,GUIStyle.none);
  }
  if(closed){
   if(ActionBox("基本編のカゴへ",new Rect(a+14,y+550,448,74),BoardInk)){course=0;focusSkill=1;routeIndex=0;}
  }else if(!open){
   if(ActionBox("別の道",new Rect(a+14,y+550,125,74),starts.Count>1?BoardInk:"817A72",starts.Count>1,19))routeIndex=(routeIndex+1)%starts.Count;
   if(ActionBox("「"+TileName(first)+"」へ",new Rect(a+144,y+550,174,74),BoardInk,true,16)){focusSkill=first;routeIndex=0;}
   if(ActionBox("解放 ★"+Ticket(first),new Rect(a+323,y+550,143,74),RedInk,d.medals>=Ticket(first),17))BuyRouteStep(first);
  }else{
   string caption=full?"★  完了":(level>0?"強化":"解放")+"    ★ "+fee+" 枚";
   if(ActionBox(caption,new Rect(a+14,y+550,448,74),can?RedInk:"817A72",can,26)&&UnlockTile(id)){
    stampAt=Time.unscaledTime;stamped=id;Play(tap,.65f);routeIndex=0;Save();
   }
   for(int k=0;k<2;k++)Dot(new Vector2(a+14+k*448,y+587),10,BoardCream);
  }
  if(ActionBox("← 戻る",new Rect(x+12,y+653,130,57),BoardInk)){Show(Page.None);return;}
  for(int k=0;k<3;k++){
   if(ActionBox((k+1)+"  "+booklet[k],new Rect(x+152+k*235,y+650,224,63),course==k?RedInk:BoardInk)){
    course=k;routeIndex=0;focusSkill=1;stamped=-1;Play(tears[3],.5f);
   }
  }
  PatchAt(stockPaper,new Rect(x,y,1280,720),0,.052f);
  if(ActionBox("メニュー",new Rect(x+871,y+654,145,52),BoardInk))Show(Page.Bag);
  if(ActionBox("設備・開封台",new Rect(x+1031,y+654,229,52),BoardInk))boardSettings=true;
 }
}
