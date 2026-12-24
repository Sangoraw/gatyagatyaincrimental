using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
// A save made while the trial ended on the 7th floor goes on where it was: the new floors, things and upgrades are simply added.
public partial class PeelStudio {
 void Carry68(Ledger a){
  old67=a!=null&&a.rule67==0;if(a==null)return;
  if(a.up63!=null&&a.up63.Length>4&&a.up63.Length<Ups63)System.Array.Resize(ref a.up63,Ups63);
  if(a.item63!=null&&a.item63.Length>=12&&a.item63.Length<ItemKinds63)System.Array.Resize(ref a.item63,ItemKinds63);
  if(a.home68==null)a.home68=new int[ItemKinds63];if(a.home68.Length<ItemKinds63)System.Array.Resize(ref a.home68,ItemKinds63);
  tiltSaid68=-1;if(a.lastWin68==0&&a.jackpots63>0)a.lastWin68=a.play63;
  Carry70(a);if(a.bottom<6)Settle68(a);if(a.bottom>=Last63)a.ended63=false;
 }
 // the first trials had far smaller heaps on the 8th and 7th floors: what they left above the 6th floor is taken away at once
 void Settle68(Ledger a){
  int goal=Skip63+floorCap63[1];if(a.heights==null||a.stack==null)return;var free=new List<int>();
  for(int guard=0;a.done+a.bag.Count<goal&&guard<goal;guard++){int best=-1;for(int i=0;i<Cells;i++)if(a.heights[i]>0&&(best<0||a.heights[i]>a.heights[best]))best=i;if(best<0)break;a.heights[best]--;a.stack[best]=a.stack[best].Substring(0,a.heights[best]);a.done++;}
  a.rule67=1;old67=false;
 }
}
