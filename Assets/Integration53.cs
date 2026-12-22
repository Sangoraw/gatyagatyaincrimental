using UnityEngine;
using System.IO;
using static UnityEngine.Mathf;

public partial class PeelStudio {
 // Inventory is committed at unlatch. Keep the previous display until the lid clears.
 readonly int[] openingColors=new int[11];
 int HiddenBatch=>AtDesk&&prize>=0&&age<=Unlatch+ReleaseDelay+.092f?d.pending:0;
 int ShownBag=>d.bag.Count+HiddenBatch;
 int ShownColor(int i)=>i<HiddenBatch?openingColors[i]:d.bag[i-HiddenBatch];
 int ShownLoose=>Loose-HiddenBatch;
 int ShownLeft=>Left+HiddenBatch;
 int ShownChips=>Max(0,Chips-HiddenBatch);
 int ShownTempo=>HiddenBatch>0?(d.tempo+12)%13:d.tempo;
 bool ShownFever=>ShownTempo>=10;
 int ShownBatch=>Batch+(ShownFever?2:0)-(Fever?2:0);
 bool MachinesActive=>!tour&&(menu==Page.None||menu==Page.Bingo);

 void Flow53(string path){
  Show(Page.None);StageTower(237,7);d.visited=7;
  d.skill[3]=2;d.skill[4]=1;d.skill[5]=1;d.skill[7]=2;d.tempo=9;
  AtPool();Pick(pickId);BuildPile();
  Check(d.bag.Count==3,"flow collected three");
  int[] tones=d.bag.ToArray();int before=Left;
  EnterDesk();PeelNow();Strain(Unlatch);DeskTick(.04f,false);
  Check(ShownBag==3&&ShownLeft==before&&ShownLoose==0&&ShownChips==0&&ShownTempo==9&&ShownBatch==3,"closed batch masks totals");
  for(int i=0;i<3;i++)Check(ShownColor(i)==tones[i],"closed batch preserves color "+i);
  dirty=false;lineClock=.1f;TickLine(.02f);
  Check(dirty&&lineClock>.1f,"partial line time saved");
  lineClock=.99999f;TickLine(.02f);
  Check(ShownChips==1&&ShownBag==3&&d.sent==1&&d.bonusBalls==2,"automation independent of hidden rewards");
  d.marked=7;d.stakePay=8;d.stopSlot=1;Payout();winTime=0;
  BingoTick(.05f);dirty=false;BingoTick(.02f);
  Check(dirty&&Carnival&&Store(path),"save live fever and unrevealed shells");
  string saved=File.ReadAllText(path);
  DeskTick(.36f,false);
  Check(ShownBag==0&&ShownChips==4&&ShownLoose==3&&ShownFever&&ShownLeft==before-4,"batch totals at reveal");
  Leave();int paid=d.medals;
  Check(d.sent==4&&d.bonusBalls==8&&Loose==0,"four shells queued twelve balls");
  d=JsonUtility.FromJson<Ledger>(saved);lineClock=d.lineElapsed;Stow();Stow();
  Check(d.medals==paid&&d.sent==4&&d.bonusBalls==8&&Loose==0&&Carnival,"reload returns committed shells once");
  Show(Page.Options);Check(!MachinesActive,"pause freezes both machines");
  Show(Page.Bingo);Check(MachinesActive,"view runs both machines");Show(Page.None);
  Check(MachinesActive&&UnlockGate(true),"background active and gate ready");
  SlideDoor(2);StartRide(-1);Ride(4);
  Check(d.floor==6&&Carnival&&Store(path),"live fever survives floor change");
  for(int i=0;i<4000&&Running;i++)BingoTick(.05f);
  Check(!Running&&SoundSave(d)&&d.medals>=paid,"all rewards settle after travel");
 }
}