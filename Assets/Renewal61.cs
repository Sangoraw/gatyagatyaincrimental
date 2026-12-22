using UnityEngine;
using System.IO;
public partial class PeelStudio {
 void Proof61(){
  var path=Path.Combine(Folder,"Renewal61");Directory.CreateDirectory(path);
  int frame=0;
  void Shot(){
   Capture();
   File.WriteAllBytes(Path.Combine(path,(frame++).ToString("D4")+".jpg"),capture.EncodeToJPG(91));
  }
  StageTower(240,7);SyncDeck();Era();titleClock=toastTime=news=0;
  eye=P(-3.48f,1.64f,-4.58f);Face(P(-.42f,1.49f,1));
  Check(!Restored&&Wear61()==1&&riverIndex==7,"8F closed");
  for(int i=0;i<176;i++){
   if(i==35)Check(UnlockGate(true),"8F starts restoration");
   SlideDoor(1f/30);TimeTick(1f/30);toastTime-=1f/30;
   WalkCamera();Shot();
  }
  Check(Restored&&Wear61()==0&&d.bottom==6&&HasPhoto(7)&&!visitors.gameObject.activeSelf,"8F lit and empty");
  RoofVisit(true);TimeTick(.2f);
  Check(Restored&&wheelAngle>0&&NearbyLetter()==0,"roof moves without ending letter");
  RoofVisit(false);
  d.floor=6;SyncDeck();Era();
  Check(!Restored&&Wear61()==1&&riverIndex==7,"7F still closed");
  d.floor=7;SyncDeck();Era();
  Check(Restored&&Wear61()==0,"8F remains lit");
  StageTower(10000,0);SyncDeck();Era();titleClock=toastTime=news=0;
  TurnLetter(FinalNote);NextLetter();
  for(int i=0;i<166;i++){
   TimeTick(1f/30);
   if(i==45)Check(Reunion61&&visitors.gameObject.activeSelf,"brief reunion");
   if(i==135)Check(!Reunion61&&!visitors.gameObject.activeSelf&&!firstFamilies.gameObject.activeSelf,"empty again");
   Shot();
  }
  Debug.Log("RENEW61 PASS");
 }
}