using UnityEngine;
using static UnityEngine.Mathf;
using System.IO;
public partial class PeelStudio {
 void Film59(){
  bool video=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-record59");
  string path=Path.Combine(Folder,"Scene60Walk");Directory.CreateDirectory(path);
  StageTower(240,6);SyncDeck();Era();titleClock=0;d.stored=14;
  Check(BoardBlock59(big59.position)&&!Blocked(Spawn),"board collision and entrance");
  eye=bingoPos+P(0,1.64f,-2.79f);Face(bingoPos+P(0,1.3f,0));
  Check(target==7,"reach shell intake");Show(Page.Bingo);CabinetCamera();
  Check(bed59.parent==big59&&queued==0,"idle before deposit");Snap("close");
  FeedShells(14);BingoTick(.16f);Show(Page.None);
  Check(bed59.parent==big59&&queued==14&&d.hole==0,"switch view during feed");
  int live=0;
  for(int i=0;i<240;i++){
   float t=i/30f;
   BingoTick(1f/30);
   if(falling.gameObject.activeInHierarchy)live++;
   eye=P(-2.6f-4.95f*SmoothStep(0,1,t/6),1.64f,-2.79f-1.83f*SmoothStep(0,1,t/3));
   Face(P(-2.6f-3.92f*SmoothStep(0,1,t/2.1f),1.28f+.58f*SmoothStep(0,1,t/2),0));
   if(i==94)Check(target==0&&hint=="","no prompt through board");
   if(Blocked(eye))Check(false,"clear walk by board "+i);
   if(i==0||i==94||i==204)Snap("walk"+i);
   if(video){Capture();File.WriteAllBytes(Path.Combine(path,i.ToString("D4")+".jpg"),capture.EncodeToJPG(91));}
  }
  Check(live>60&&d.stored==0&&queued<14,"live drops while walking");
  StageTower(2960,4);SyncDeck();archive61=true;Era();Vista();titleClock=toastTime=0;
  Check(riverIndex==4&&bonCam59&&bonCam59.targetTexture.IsCreated(),"festival 5F");
  var start=dv59[200];
  for(int i=0;i<240;i++){
   RiverFrame(i/30f);WalkCamera();
   if(i==0||i==60)Snap("dance"+i);
   if(video){roomCam.fieldOfView=69-32*SmoothStep(0,1,i/92f);pitch=3+.75f*SmoothStep(0,1,i/92f);roomCam.transform.rotation=Quaternion.Euler(pitch,yaw,0);Capture();File.WriteAllBytes(Path.Combine(path,(240+i).ToString("D4")+".jpg"),capture.EncodeToJPG(91));}
  }
  Check((dv59[200]-start).magnitude>1,"dance progresses");
  Debug.Log("SCENE59 PASS");
 }
}