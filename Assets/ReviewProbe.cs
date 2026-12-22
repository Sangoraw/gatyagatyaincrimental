using UnityEngine;
using System.IO;
using System.Collections;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// Review only: added to a scratch copy, never to the project.
public partial class PeelStudio {
 void Say(string s){Debug.Log("REVIEW "+s);}
 void Frame(string dir,int i){Capture();File.WriteAllBytes(Path.Combine(dir,i.ToString("D3")+".jpg"),capture.EncodeToJPG(85));}
 IEnumerator Review(){
  yield return null;RoofVisit(false);
  // 1. thirty seconds of the ordinary Update on the 8th floor, then the same on the roof
  foreach(bool roof in new[]{false,true}){
   StageTower(100,7);d.skill[5]=5;d.auto=true;d.stored=12;titleClock=0;
   if(roof){RoofVisit(true);}
   FeedShells(12);
   int a0=d.autoDone,p0=Piled,m0=d.medals,q0=queued;float ran=0;
   proof=false;readOnly=true;
   for(int f=0;f<600&&ran<30;f++){for(int k=0;k<6;k++){Update();ran+=Min(.06f,Time.deltaTime);}if(menu!=Page.None){proof=true;Show(Page.None);proof=false;}yield return null;}
   proof=true;readOnly=false;
   Say("line roof="+roof+" seconds "+ran.ToString("0.0")+" rate/min "+(Rate*60).ToString("0.0")+" auto "+(d.autoDone-a0)+" pile "+p0+"->"+Piled+" balls "+q0+"->"+queued+" medals "+m0+"->"+d.medals);
   if(roof)RoofVisit(false);
  }
  // 2. recovery order, in this copy's own save folder
  string dir=Application.persistentDataPath;Say("folder "+dir);
  string main=Path.Combine(dir,"summer62.json"),old=Path.Combine(dir,"summer61.json");
  string Make(int done,int medals){StageTower(done,7);d.medals=medals;return JsonUtility.ToJson(d);}
  string good=Make(200,777),bak=Make(190,700),v61=Make(40,55);
  void Case(string name,string m,string t,string b,string o){
   foreach(string f in Directory.GetFiles(dir,"summer6*"))File.Delete(f);
   if(m!=null)File.WriteAllText(main,m);if(t!=null)File.WriteAllText(main+".tmp",t);if(b!=null)File.WriteAllText(main+".bak",b);if(o!=null)File.WriteAllText(old,o);
   proof=false;readOnly=false;dirty=false;saveError=false;LoadData();bool ro=readOnly;
   int done=d.done,med=d.medals;dirty=true;Save();proof=true;
   string now=File.Exists(main)?File.ReadAllText(main):"";int len=now.Length;
   Say("case "+name+": loaded done "+done+" medals "+med+" readOnly "+ro+" warning "+(saveError||readOnly)+" | after save main="+(len==0?"none":now==m?"unchanged":"rewritten")+" bak="+(File.Exists(main+".bak")?(File.ReadAllText(main+".bak")==m?"the broken/previous main":"other"):"none"));
  }
  string broken=good.Substring(0,good.Length/2);
  Case("good",good,null,bak,v61);Case("main broken, bak good",broken,null,bak,v61);
  Case("main+bak broken, 61 there",broken,null,broken,v61);Case("main+bak broken, no older",broken,null,broken,null);
  foreach(string f in Directory.GetFiles(dir,"summer6*"))File.Delete(f);
  // 3. frame by frame openings at 60 steps a second
  IEnumerator Film(string name,int batch,int wantToy){
   string path=Path.Combine(Folder,name);Directory.CreateDirectory(path);
   d=Fresh();d.skill[1]=5;d.skill[3]=5;d.extra[3]=1;if(batch==1){d.skill[3]=0;d.extra[3]=0;}d.tempo=batch==1?0:3;titleClock=0;
   for(int s=1;s<400;s++){d.seed=s*7919;d.boardSeed=s;
    BuildPile();AtPool();for(int k=0;k<batch;k++){Nearest();Pick(pickId);BuildPile();}
    string before=JsonUtility.ToJson(d);EnterDesk();PeelNow();Strain(Unlatch);
    if((prize!=4)==(wantToy==1)||wantToy<0){d=JsonUtility.FromJson<Ledger>(before);Leave();break;}
    d=JsonUtility.FromJson<Ledger>(before);Leave();d.bag.Clear();d=Fresh();d.skill[1]=5;d.skill[3]=batch==1?0:5;d.extra[3]=batch==1?0:1;d.tempo=batch==1?0:3;
   }
   news=0;toastTime=0;EnterDesk();PeelNow();int i=0;
   for(int k=0;k<12;k++){Strain(Unlatch*(k+1)/13f);DeskTick(1f/60,false);Frame(path,i++);}
   Strain(Unlatch);
   for(int k=0;k<96;k++){DeskTick(1f/60,false);news=0;Frame(path,i++);if(k%20==0)yield return null;if(!AtDesk)break;}
   Say("film "+name+" frames "+i+" batch "+batch+" prize "+prize+" code "+prizeCode+" done "+d.done);
   if(AtDesk)Leave();
  }
  yield return Film("coin1",1,0);yield return Film("toy1",1,1);yield return Film("row9",9,-1);
  // 4. letting go half way
  d=Fresh();d.skill[1]=5;titleClock=0;BuildPile();AtPool();Pick(pickId);EnterDesk();PeelNow();
  Strain(1f);DeskPose();float held=lid.localPosition.y-baseShell.localPosition.y,g=age;
  dragging=false;for(int k=0;k<120;k++)DeskTick(1f/60,false);
  Say("let go: age "+g+" -> "+age+" gap "+held.ToString("0.0000")+" -> "+(lid.localPosition.y-baseShell.localPosition.y).ToString("0.0000"));Leave();
  Debug.Log("REVIEW DONE");Application.Quit(0);
 }
}
