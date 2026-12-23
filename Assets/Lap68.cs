using UnityEngine;
using static UnityEngine.Mathf;
// After the end the summer can be had once more. The shelf, the postcards and the memory book stay; the building is as it was on the
// last day of August, the coins and the upgrades start again. Every thing comes with five lines, far more than one summer shows, so
// the second one is there to read the rest. Each summer adds +50 % to what the capsules hold, for good.
public partial class PeelStudio {
 const int LapMost68=10;                                                // the bonus stops growing here, the game does not
 int LineAll68{get{int n=0;foreach(var l in itemLine63)n+=l.Length;return n;}}
 int LineRead68{get{int n=0;for(int i=0;i<ItemKinds63;i++)n+=Min(d.item63[i],itemLine63[i].Length);return n;}}
 int LapThings68=>Max(0,Items63-d.lapItems68);                          // found this summer
 // what the shelf adds to every capsule, in percent: this summer's things count in full, those of the summers before as lines read
 int ShelfPlus68=>5*LapThings68+(d.lap68>0?LineRead68:0)+10*Replied68+25*Giants68;
 float Lap68=>1+.5f*Min(d.lap68,LapMost68);
 bool CoreDue68(int first)=>d.lap68>0?(d.core68&(1<<d.floor))==0:d.item63[first]==0;
 // in a later summer the line that was read least comes first
 int Unread68(int first,int id){if(d.lap68==0||Next(100)>=96)return id;for(int k=0;k<5;k++){int c=first+1+k;if(d.item63[c]<d.item63[id])id=c;}return id;}
 // the shelf when every line has been read: a row of lamps round the sign, a ribbon, and one word about it
 Transform fullShelf68;Material fullLamp68;int fullSeen68=-1;
 void MakeFullShelf68(Transform shelf){
  fullShelf68=Group(shelf,"All read");Material gold=Paint("F0C04A",.9f),red=Paint("C5342B",.5f);fullLamp68=new Material(Paint("FFF1BE",0,3));var glow=new Material(Paint("FFC04A",0,4,.8f));
  for(int i=0;i<23;i++){float x=-1.30f+2.60f*i/22;foreach(float y in new[]{2.605f,2.975f}){Ball(fullShelf68,fullLamp68,x,y,-.375f,.055f,.055f,.055f);Form(fullShelf68,quad,glow,new Vector3(x,y,-.41f),Vector3.one*.24f,"Glow");}}
  for(int s=-1;s<=1;s+=2){var g=Form(fullShelf68,quad,new Material(Paint("FFD98A",0,4,.4f)),new Vector3(.62f*s,2.79f,-.42f),new Vector3(1.6f,.9f,1),"Glow");Ball(fullShelf68,gold,1.36f*s,2.79f,-.40f,.12f,.12f,.03f);var t=Box(fullShelf68,red,1.33f*s,2.60f,-.35f,.07f,.26f,.02f);t.localRotation=Quaternion.Euler(0,0,14*s);t=Box(fullShelf68,red,1.40f*s,2.60f,-.345f,.07f,.24f,.02f);t.localRotation=Quaternion.Euler(0,0,-12*s);}
  fullShelf68.gameObject.SetActive(false);
 }
 void FullShelf68Tick(){
  if(!trial||fullShelf68==null)return;int read=LineRead68;if(read==fullSeen68)return;bool full=read>=LineAll68;bool now=full&&fullSeen68>=0&&fullSeen68<LineAll68;fullSeen68=read;fullShelf68.gameObject.SetActive(full);
  if(now){Tell("品の言葉を、ぜんぶ読んだ！");Voice63("fever",.7f,1);dirty=true;}
 }
 void NextLap68(){
  if(!d.ended63||!d.finish)return;
  var old=d;Restart63(old);
 }
 void KeepLap68(Ledger old){
  d.lap68=Min(99,old.lap68+1);d.item63=(int[])old.item63.Clone();d.home68=(int[])old.home68.Clone();d.memories=old.memories;d.helperMet68=old.helperMet68;
  d.lapItems68=0;foreach(int v in d.item63)d.lapItems68+=v;d.core68=0;
  d.play63=old.play63;d.lastWin68=old.play63;d.earned63=old.earned63;d.board63=old.board63;d.gold63=old.gold63;d.buys63=old.buys63;d.returns63=old.returns63;d.opens63=old.opens63;d.mailAt68=old.mailAt68;d.jackpots63=old.jackpots63;d.rushBest67=old.rushBest67;d.skin=old.skin;
 }
}
