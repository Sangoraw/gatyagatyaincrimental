using UnityEngine;
using System.IO;
public partial class PeelStudio {
 void SummerProof62(){
  string dest=Path.Combine(Folder,"Reel62");
  bool film=System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-film62");
  if(film)Directory.CreateDirectory(dest);
  int frames=0;
  void Record(){
   if(!film)return;
   Capture();File.WriteAllBytes(Path.Combine(dest,(frames++).ToString("D4")+".jpg"),capture.EncodeToJPG(92));
  }
  clean=true;
  for(int f=8;f>=0;f--){
   TourFloor(Mathf.Min(f,7));if(f==8)RoofVisit(true);
   townTime=f==6?7.5f:f==4?.16f:0;TimeTick(.02f);Vista();
   Check(weather62==f&&riverIndex==7&&Shader.GetGlobalFloat("_Summer62")==f,"summer "+f);
   Check(burstRoot.gameObject.activeSelf==(f==4)&&rain62.gameObject.activeSelf==(f==6),"weather effects "+f);
   TourPhoto("aug"+f);
   previewDay=true;Era();
   Check(weather62==f&&Wear61()==0&&!visitors.gameObject.activeSelf,"weather stays "+f);
   previewDay=false;Era();
   for(int i=0;i<(film?60:0);i++){
    TimeTick(1f/24);walkBob=0;WalkCamera();Record();
   }
   if(f==8)continue;
   TourShot(f,.45f);TimeTick(.03f);TourPhoto("shop62-"+f);
  }
  TourFloor(5);eye=P(Lift,1.64f,2.28f);yaw=0;pitch=8;WalkCamera();
  foreach(int step in new[]{-1,1}){
   int start=d.floor;
   StartRide(step);
   for(int i=0;i<86;i++){
    TimeTick(1f/24);if(riding)Ride(1f/24);
    if(i==47)Check(Veil62>.94f,"light covers boundary "+step);
    Record();
   }
   Check(d.floor==start+step&&weather62==d.floor&&!riding&&Veil62==0,"ride "+step);
  }
  Debug.Log("AUGUST62 PASS "+frames);
 }
}