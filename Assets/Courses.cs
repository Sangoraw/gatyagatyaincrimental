using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {

 int course;
 int Hand(int i)=>d.extra[i];
 int Plant(int i)=>d.extra[23+i];
 int ExtraSteps(int book,int kind){
  int n=0;
  for(int j=0;j<perk.Length;j++)if(perk[j]==kind)n+=d.extra[book*23+10+j];
  return n;
 }
 static readonly string[] booklet={"基本編","手作業編","自動化編"};
 static readonly string[][] chapterNames={
  new[]{"指先名人","なぞり取り","強力磁石","三連追加","即返却","テープ係","ロングアーム","皆勤賞","おまけ袋","目利き"},
  new[]{"高速ベルト","お手伝いロボ","増設モーター","送り込み","選別レール","夜勤ロボ","特急便","分別上手","両替機","金のセンサー"}
 };
 static readonly string[][] chapterEffects={
  new[]{"手動開封 ＋25%","長押しで連続収集","１回の収集 ＋3個","同時開封 ＋3個","投げた殻の移動時間 半減","回転とテープ剥がしを自動化","拾える距離 ＋2 m","手動返却 １個につき＋1枚","手動開封 １個につき＋2コイン","収集品の確率 ＋2%"},
  new[]{"自動処理 ＋20%","自動処理 毎分＋1.8個","自動処理 毎分＋3個","自動処理 ＋25%","自動処理 １個につき＋1コイン","自動処理 毎分＋6個","自動処理 ＋15%","自動回収 １個につき＋1枚","ガチャ料金 10%引き","純金の抽選率 3% → 6%"}
 };
 static readonly int[][] chapterFees={
  new[]{230,28,480,1800,310,2400,210,2200,540,950},
  new[]{900,80,1800,3600,610,7800,1300,2300,1900,4800}
 };
 static readonly string[][] detailLines={
  new[]{"少しの動きで、すぐ開く。","山をなぞって、次々カゴへ！","近くのカプセルをまとめて吸着","一度のひっぱりで、まとめて開封","次の１個までの待ち時間を短縮","あとは上に引っ張るだけ！","山の奥にある色にも届く","手で開けた分だけ、返却がお得","おもちゃが出た時ももらえる","お気に入りを見つけやすく"},
  new[]{"ベルトを交換して効率アップ","山から直接、拾って開けて回収","小さな助手をもう１台","カプセルを途切れず運ぶ","おもちゃが出てもコインが残る","閉店後も大忙し！","作業台への近道を作る","空の殻もきれいに仕分け","メダルとコインの両方が対象","収集品が出た時に再抽選"}
 };
 string TileName(int i)=>course==0||i>=10?skillNames[i]:chapterNames[course-1][i];
 int Rank(int i)=>course==0?d.skill[i]:d.extra[(course-1)*23+i];
 int MaxRank(int i)=>course==0?cap[i]:1;
 int Ticket(int i)=>course==0?Cost(i):i>=10?price[i]*(course==1?2:4):chapterFees[course-1][i];
 bool Accessible(int i){
  if(course==0)return Ready(i);
  if(Rank(i)>0)return true;
  if(i==1)return d.skill[1]>0;
  foreach(int j in links[i])if(Rank(j)>0)return true;
  return false;
 }
 bool UnlockTile(int i){
  if(course==0)return Buy(i);
  if(Rank(i)>0||!Accessible(i)||d.medals<Ticket(i))return false;
  d.medals-=Ticket(i);d.extra[(course-1)*23+i]=1;dirty=true;
  if(course==2&&i==1)d.skin=1;
  RepaintLine();Play(bell,.46f);return true;
 }
 float PlantRate(int level,int add=-1){
  int Pk(int i)=>i==add?1:Plant(i);
  int lanes=ExtraSteps(1,0)+(add>=10&&StepClass(add)==0&&Plant(add)==0?1:0);
  bool complete=Master(2);
  if(add>=0&&!complete){
   complete=true;
   for(int j=0;j<23;j++)if(Pk(j)==0){complete=false;break;}
  }
  return (lineRate[level]+.03f*Pk(1)+.05f*Pk(2)+.1f*Pk(5))*
   (complete?1.2f:1f)*(1+.1f*d.powers[4]+.2f*Pk(0)+.25f*Pk(3)+.15f*Pk(6)+.04f*lanes);
 }
 string Production51(int id){
  float now=60*Rate,next=60*PlantRate(d.skill[5],id);
  return next>now+.001f?"自動　毎分 "+now.ToString("0.#")+" → "+next.ToString("0.#")+" 個":"";
 }
 int StepClass(int i)=>perk[i-10];
 string SmallEffect(int i){
  int k=StepClass(i);
  if(course==2)return new[]{"自動処理 ＋4%","手動開封 ＋4%","拾える距離 ＋0.3 m"}[k];
  return stepEffect[k];
 }
 string Detail(int i){
  if(i>=10)return course==2&&StepClass(i)==0?"機械の処理速度を上げる":stepText[StepClass(i)];
  return course==0?descriptions[i]:detailLines[course-1][i];
 }
 string ResultLabel(int i)=>i>=10?SmallEffect(i):course==0?SkillEffect(i):chapterEffects[course-1][i];
}
