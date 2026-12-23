using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {

 int focusSkill=1;
 static readonly string[] descriptions={
  "テープ剥がしと手動開封を速くする","一度に持ち運べる数を増やす",
  "クリックでまとめて拾う","１回の操作でまとめて開ける",
  "開封後の殻を自動で返す","拾う・開ける・返すを自動化",
  "離れたカプセルにも手が届く","手で開けた殻１個の球数とメダル",
  "コイン入りの獲得額を増やす","収集品が出る確率を上げる"
 };
 static readonly int[] treeOrder={1,10,13,14,18,0,2,4,8,11,12,15,16,17,19,20,21,22,3,5,6,7,9};
 string SkillEffect(int i){
  int step=d.skill[i]<cap[i]?1:0;
  string Change(string before,string after)=>step==0?before:before+"  →  "+after;
  switch(i){
   case 0:return Change("×"+Speed.ToString("0.00"),"×"+(Speed+.16f).ToString("0.00"));
   case 1:return BagUpgrade;
   case 2:return Change(Scoop+" 個",(Scoop+1)+" 個");
   case 3:return Change(Batch+" 個",(Batch+1)+" 個");
   case 4:return step==0?"自動返却中":"手動  →  自動";
   case 5:return Change((Rate*60).ToString("0.#")+" 個/分",(PlantRate(Min(cap[5],d.skill[5]+1))*60).ToString("0.#")+" 個/分");
   case 6:return Change(Reach.ToString("0.0")+" m",(Reach+1.5f).ToString("0.0")+" m");
   case 7:return Change(PerShell+" 球・★ "+(Back+Hand(7)),(PerShell+1)+" 球・★ "+(Back+Hand(7)+1));
   case 8:int n=2+d.skill[8]+d.powers[1];return Change(n+"〜"+(n+3)+" 枚",(n+1)+"〜"+(n+4)+" 枚");
   default:return Change(Chance+"%",(Chance+2)+"%");
  }
 }
}
