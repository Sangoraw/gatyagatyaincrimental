using UnityEngine;
using System.Collections;
using System.IO;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio {
 // -numaBack: what the things bring back.  -b7 / -b6: the pictures of one floor, -br: the roof, otherwise the rules
 IEnumerator Back70Proof(){
  string dir=Path.Combine(Folder,"Numa");Directory.CreateDirectory(dir);void Shot(string n){Capture();File.WriteAllBytes(Path.Combine(dir,n+".jpg"),capture.EncodeToJPG(90));}
  void Stand(V at,V to){eye=at;Face(to);WalkCamera();}
  var end=new WaitForEndOfFrame();
  void Floor(int f){int first=f==7?Skip63:Goal(f+1);trial=false;StageTower(first+(Goal(f)-first)/2,f);trial=true;d.floor=d.visited=d.bottom=f;d.back70=new int[8];if(f<7)d.back70[7]=63;d.returns63=9;wake63=9;wait70.Clear();show70=-1;RoofVisit(false);BuildPile();UpdateGates();SyncDeck();Era();titleClock=toastTime=news=0;rushOver67=sinceEnd63=callAge63=lostAge68=99;}
  if(Arg63("-b7")||Arg63("-b6")){int f=Arg63("-b7")?7:6;Floor(f);Stand(P(-3f,1.64f,2.5f),P(-3,1.6f,8));
   for(int i=0;i<era70.Length;i++){int id=era70[i].id;if(7-id/6!=f)continue;Bring70(id);
    for(int k=0;k<270&&(show70==id||wait70.Count>0);k++){NumaStep(1f/60);if(k==20||k==52||k==80||k==170){titleClock=toastTime=news=0;yield return null;yield return end;Shot("e"+id.ToString("00")+"-"+k.ToString("000"));}}Check(show70<0&&Has70(id),"shown "+id);}
   if(f==7){Stand(P(5.5f,1.64f,-3.2f),P(12,1.2f,-1));for(int k=0;k<5;k++)NumaStep(1f/30);yield return null;yield return end;Shot("w7-a");Stand(P(-7,1.64f,-2),P(-13,1.2f,-6.5f));NumaStep(.02f);yield return null;yield return end;Shot("w7-b");Stand(P(2,1.64f,-1),P(0,1.5f,-8));NumaStep(.02f);yield return null;yield return end;Shot("w7-c");}
   else{Stand(P(7.8f,1.64f,-1.6f),P(9,1.2f,-6.5f));for(int k=0;k<5;k++)NumaStep(1f/30);yield return null;yield return end;Shot("w6-a");Stand(P(-3.6f,1.64f,-2),P(-7,1.0f,-6.5f));NumaStep(.02f);yield return null;yield return end;Shot("w6-b");}
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;}
  if(Arg63("-br")){Floor(7);d.back70[7]=d.back70[6]=0;
   for(int go=0;go<2;go++){if(go==1)d.back70[7]=d.back70[6]=63;RoofVisit(true);
    Stand(P(0,7.64f,-5.6f),P(0,10,11));for(int k=0;k<4;k++)NumaStep(1f/30);yield return null;yield return end;Shot("r"+go+"-spawn");Stand(P(6.2f,12.4f,6.9f),P(7.9f,14.5f,25.4f));NumaStep(.02f);yield return null;yield return end;Shot("r"+go+"-relay");
    Stand(P(-3,16,2),P(6,7,20));NumaStep(.02f);yield return null;yield return end;Shot("r"+go+"-high");Stand(P(8.6f,7.64f,14.6f),P(16,8.4f,16));NumaStep(.02f);yield return null;yield return end;Shot("r"+go+"-soft");}
   Debug.Log("NUMA COMPLETE");Application.Quit(0);yield break;}
  // the rules
  for(int f=7;f>=6;f--){string at="";int late=0;
   for(int run=0;run<40;run++){Floor(f);d.seed=7001+run*977;d.dry=0;d.item63=new int[ItemKinds63];d.core68=0;if(f==6)d.item63[0]=1;d.back70=new int[8];wait70.Clear();int first=f==7?Skip63:Goal(8-1),all=Goal(f)-first,got=0,last=0;
    for(int n=1;n<=all;n++){int was=d.back70[f];Find63(first+n,false);if(d.back70[f]!=was){got++;last=n;if(run==0)at+=" "+n;}}
    Check(got==6&&d.back70[f]==63,"all six come back by themselves on "+(f+1)+": "+got);Check(wait70.Count==6,"each is waiting to be shown "+wait70.Count);late=Max(late,last);Check(Valid63(d),"sound");}
   Check(late<(Goal(f)-(f==7?Skip63:Goal(7)))*92/100,"in time");Debug.Log("BACK floor "+(f+1)+" at"+at+"  latest "+late);}
  Floor(7);Check(!RoofIsles70&&!Isles70(7),"nothing back at first");Bring70(2);Bring70(5);Bring70(5);Check(wait70.Count==2&&Has70(2)&&!Isles70(6),"once each");for(int k=0;k<60*11;k++)NumaStep(1f/60);Check(show70<0&&wait70.Count==0&&Size70(Slot70(2))==2,"both have been shown");
  giantIn68=true;giantSay68=1;giantBurst68=-1;Bring70(3);for(int k=0;k<60;k++)Tick70(1f/60);Check(show70<0&&wait70.Count==1,"the great capsule speaks first");giantSay68=9;mail68=-1;Tick70(1f/60);Check(show70==3,"then the picture");rush67=true;Tick70(1f/60);Check(showAge70>ShowFor70-.4f,"and it makes way");rush67=false;for(int k=0;k<60;k++)Tick70(1f/60);Check(show70<0,"done");giantIn68=false;d.back70[7]=4|32;
  var kept=JsonUtility.FromJson<Ledger>(JsonUtility.ToJson(d));Carry68(kept);Check(Valid63(kept)&&kept.back70[7]==(4|32),"kept in the save "+kept.back70[7]);
  string old=JsonUtility.ToJson(d).Replace("\"back70\"","\"nothing\"").Replace("\"era70\":1","\"era70\":0");var before=JsonUtility.FromJson<Ledger>(old);before.item63=new int[ItemKinds63];before.item63[1]=2;before.item63[4]=1;Carry68(before);Check(Valid63(before)&&before.back70[7]==(2|16),"a save from before "+before.back70[7]);
  before.bottom=6;before.back70=new int[]{0,0,0,0,0,0,0,64};Check(!Valid63(before),"a broken list is refused");before.back70=null;Carry68(before);Check(Valid63(before)&&before.back70[7]==63,"a lit floor has everything");
  Bring70(0);All70(7);Check(d.back70[7]==63&&wait70.Count==0,"the lights bring the rest");d.bottom=6;Era();Tick70(.02f);Check(!Isles70(7)&&RoofIsles70&&balloon70.gameObject.activeSelf&&!soft70.gameObject.activeSelf,"the roof keeps what has come back");
  RoofVisit(true);Tick70(.02f);Check(!Restored&&renewed.gameObject.activeSelf&&weathered.gameObject.activeSelf,"the roof is half and half");d.back70[6]=63;Tick70(.02f);Check(!RoofBlock(eye),"room to stand");int free=0,reach=0;for(float x=-17;x<=17;x+=.5f)for(float z=-7;z<=29;z+=.5f)if(!RoofBlock(P(x,7.64f,z)))free++;
  {var seen=new System.Collections.Generic.HashSet<(int,int)>();var todo=new System.Collections.Generic.Queue<(int,int)>();todo.Enqueue((0,-11));while(todo.Count>0){var c=todo.Dequeue();if(RoofBlock(P(c.Item1*.5f,7.64f,c.Item2*.5f))||!seen.Add(c))continue;foreach(var n in new[]{(1,0),(-1,0),(0,1),(0,-1)})todo.Enqueue((c.Item1+n.Item1,c.Item2+n.Item2));if(seen.Count>9000)break;}reach=seen.Count;}
  Check(reach>free*9/10,"the roof can be walked "+reach+" of "+free);
  d.finish=true;Era();Tick70(.02f);Check(Restored&&!weathered.gameObject.activeSelf&&soft70.gameObject.activeSelf,"at the end the roof is whole");d.finish=false;
  var oldLap=d;oldLap.lap68=0;d=Fresh();KeepLap68(oldLap);Check(d.back70[7]==0&&d.lap68==1,"the next summer starts empty");
  Debug.Log("NUMA COMPLETE");Application.Quit(0);
 }
}
