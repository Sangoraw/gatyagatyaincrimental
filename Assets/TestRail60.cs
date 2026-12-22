using UnityEngine;
using System.IO;
using V=UnityEngine.Vector3;
public partial class PeelStudio{
 void Film60(){
  bool video=System.Array.Exists(System.Environment.GetCommandLineArgs(),x=>x=="-video60");
  string path=Path.Combine(Folder,"Rail60");Directory.CreateDirectory(path);
  StageTower(8,7);d.stored=8;d.shellColor57=0;titleClock=toastTime=0;
  eye=bingoPos+P(0,1.64f,-2.86f);Face(bingoPos+P(0,1.3f,0));Use();stake=3;
  Check(menu==Page.Bingo&&queued==0,"rail idle");
  string checkpoint="";int paid=d.medals;
  for(int i=0;i<360;i++){
   if(i>=5&&i<27){
    drag57=true;origin57=new Vector2(68,H*.5f-102);
    recordPointer57=Vector2.Lerp(origin57,Mouth57(),Smooth((i-5)/21f));
   }
   if(i==27)Check(Release57(recordPointer57,new Rect())&&queued==3&&Pending60()==3,"manual drag queues three");
   if(i==224){
    Show(Page.None);eye=P(-4.1f,1.64f,-4.7f);Face(bingoPos+P(0,1.3f,0));
    d.shellColor57=2;FeedShells(5);
   }
   if(i>=224){eye.x=-4.1f-.92f*Smooth((i-224)/129f);Face(P(-4.47f,1.67f,0));}
   BingoTick(1f/30);
   if(i==72){
    Check(shells60[2].gameObject.activeSelf&&d.hole==0&&SoundSave(d),"three moving before launch");
    checkpoint=JsonUtility.ToJson(d);
   }
   if(i==126)Check(d.hole==0&&d.medals==paid+3*(Back+Hand(7)),"no launch before collection");
   if(i==142)Check(d.hole==Moving46&&Pending60()==2,"first arrives before second");
   if(i==1||i==77||i==123||i==161||i==294)Snap("rail"+i+"-");
   if(i==223)Check(queued<3,"board active after chute");
   if(video){Capture();File.WriteAllBytes(Path.Combine(path,i.ToString("D4")+".jpg"),capture.EncodeToJPG(93));}
  }
  void Finish(){for(int i=0;i<10000&&Running;i++)BingoTick(.033f);Check(!Running&&Pending60()==0&&SoundSave(d),"no stranded shells");}
  Finish();int pay=d.medals,seed=d.boardSeed,marks=d.marked;
  d=JsonUtility.FromJson<Ledger>(checkpoint);winTime=0;
  Check(Pending60()==3&&SoundSave(d),"reload midway");
  for(int j=73;j<224;j++)BingoTick(1f/30);
  FeedShells(5);Finish();
  Check(pay==d.medals&&seed==d.boardSeed&&marks==d.marked,"no double payment or replay");
  Debug.Log("RAIL60 PASS");
 }
}