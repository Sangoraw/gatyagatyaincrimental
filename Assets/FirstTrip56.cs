using UnityEngine;
using static UnityEngine.Mathf;

public partial class PeelStudio {
 // Only while learning the first basket. Never cover a gate or the ending.
 string FirstTrip56(string normal){
  if(d.floor!=7||d.skill[1]!=0||CanDown||ReadyGate||Piled==0||d.finish)return normal;
  if(d.bag.Count>=BagMax)return "カゴがいっぱい！　開封台に近づいて E";
  if(d.bag.Count>0)return "あと "+(BagMax-d.bag.Count)+" 個持てます　　今すぐ開けるなら開封台で E";
  if(Loose>0)return target==7?"E で個数を選ぶ　／　F で殻を全部入れる":
   "開封台の左の回収機へ　　殻 "+Loose+" 個で ★ "+(Loose*(Back+Hand(7)))+" 枚";
  if(d.medals>=Cost(1))return "U で強化ラボへ　　★ "+Cost(1)+" 枚でカゴを 3 個から 6 個に";
  return d.done==0?"山に近づいて好きなカプセルをクリック　　3 個まで持てます":
   "カゴを大きくするまで あと ★ "+(Cost(1)-d.medals)+" 枚　　好きなカプセルを拾おう";
 }
 string ReturnLabel56(){
  bool rail=d.skill[4]>0;
  if(flight)return rail?"返却レールで回収機へ":"殻をカゴに収納中";
  return rail?"殻はレールで自動返却":d.bag.Count>0?"殻はカゴへ　　次のカプセルを準備中":"殻は自動でカゴへ　／　左の回収機でメダルに交換";
 }
}