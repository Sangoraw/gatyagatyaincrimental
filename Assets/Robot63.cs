using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// A stand-in for the player's hands. The game reads every key and the mouse through this class, so with "-robot" a small
// player walks, picks, opens and returns through the ordinary Update, at an ordinary person's speed.
public partial class PeelStudio {
 static class Input {
  public static bool on;public static readonly HashSet<KeyCode> held=new HashSet<KeyCode>(),down=new HashSet<KeyCode>();
  public static bool m0,m0Down,m0Up;public static V pos;public static float lookX,lookY,h,v;public static Vector2 wheel;
  public static bool GetKey(KeyCode k)=>on?held.Contains(k)||down.Contains(k):UnityEngine.Input.GetKey(k);
  public static bool GetKeyDown(KeyCode k)=>on?down.Contains(k):UnityEngine.Input.GetKeyDown(k);
  public static bool GetMouseButton(int b)=>on?b==0&&m0:UnityEngine.Input.GetMouseButton(b);
  public static bool GetMouseButtonDown(int b)=>on?b==0&&m0Down:UnityEngine.Input.GetMouseButtonDown(b);
  public static bool GetMouseButtonUp(int b)=>on?b==0&&m0Up:UnityEngine.Input.GetMouseButtonUp(b);
  public static V mousePosition=>on?pos:UnityEngine.Input.mousePosition;
  public static Vector2 mouseScrollDelta=>on?wheel:UnityEngine.Input.mouseScrollDelta;
  public static float GetAxisRaw(string a)=>!on?UnityEngine.Input.GetAxisRaw(a):a=="Mouse X"?lookX:a=="Mouse Y"?lookY:a=="Horizontal"?h:a=="Vertical"?v:0;
  public static void Clear(){down.Clear();m0Down=m0Up=false;lookX=lookY=h=v=0;wheel=Vector2.zero;}
 }
 static bool robot;
 IEnumerator Robot63(){
  Application.runInBackground=true;Application.targetFrameRate=-1;QualitySettings.vSyncCount=0;Time.captureFramerate=20;Input.on=true;muted=true;
  const float Beat=.05f;string dir=Path.Combine(Folder,"Robot");Directory.CreateDirectory(dir);{int seed=1;foreach(string s in System.Environment.GetCommandLineArgs())if(s.StartsWith("-seed"))int.TryParse(s.Substring(5),out seed);UnityEngine.Random.InitState(seed);}
  int orders0=0;float lostTry=0,giantTry=0;int lostOn=-1;bool look66=false;int watched66=0;float planAge=99,t=0,wait=1.2f,stuck=0,nextShot=0,nextPeek=70,press=0,watch=0,idle=0,lastChange=0;V last=eye;int shots=0,frames=0,buys=0,lastJack=0,lastReach=0,lastOpen=0;string log="";V detour=V.zero;float detourTime=0;long state0=0;
  void Say(string s){log+=(t/60).ToString("0.0")+" min  "+s+"\n";Debug.Log("ROBOT "+(t/60).ToString("0.0")+" min "+s);}
  void Key(KeyCode k){Input.down.Add(k);}
  var avoid=new List<Vector4>();int chase=-1;float chased=0;
  bool Aim63(V at,float speed){V to=at-roomCam.transform.position;float y=Atan2(to.x,to.z)*Rad2Deg,p=-Atan2(to.y,new Vector2(to.x,to.z).magnitude)*Rad2Deg,dy=DeltaAngle(yaw,y),dp=p-pitch,m=speed*Beat;
   Input.lookX=Clamp(dy,-m,m)/(2*d.sense);Input.lookY=-Clamp(dp,-m,m)/(2*d.sense);return Abs(dy)<2.4f&&Abs(dp)<2.4f;}
  // walk to a place; true when there
  // standing in one spot for long: out along the freest way
  V anchor=P(999,0,0);float anchored=0;
  bool Walk(V to,float near){
   V go=to-eye;go.y=0;if(go.magnitude<near)return true;
   if((eye-anchor).magnitude>.6f){anchor=eye;anchored=0;}else anchored+=Beat;
   if(anchored>7){anchored=0;float free=-1;for(int k=0;k<16;k++){V way16=Quaternion.Euler(0,k*22.5f,0)*V.forward;float r=.15f;while(r<5&&!Blocked(eye+way16*r))r+=.15f;r+=UnityEngine.Random.value;if(r>free){free=r;detour=way16*4;}}detourTime=1.4f;planAge=99;}
   if(detourTime>0){detourTime-=Beat;go=detour;}
   Aim63(eye+go.normalized*4+V.down*.25f,300);float off=Abs(DeltaAngle(yaw,Atan2(go.x,go.z)*Rad2Deg));if(off<45)Input.v=1;if(go.magnitude>4)Input.held.Add(KeyCode.LeftShift);else Input.held.Remove(KeyCode.LeftShift);
   if((eye-last).magnitude<.02f&&off<45)stuck+=Beat;else stuck=Max(0,stuck-.03f);last=eye;
   if(stuck>.6f){planAge=99;stuck=0;V side=V.Cross(V.up,go.normalized)*(UnityEngine.Random.value>.5f?1:-1);detour=(side*1.3f-go.normalized*.5f)*4;detourTime=.5f+.5f*UnityEngine.Random.value;}
   return false;}
  // the counter and the machine stand in a row: the way behind them is the aisle on the left
  const float cell=.42f;const int gx=98,gz=112;var from=new int[gx*gz];V planned=P(999,0,0);var way=new List<V>();
  bool Route(V to,float near){
   V flat=eye;flat.y=0;to.y=0;if((to-flat).magnitude<near)return true;planAge+=Beat;
   if((planned-to).sqrMagnitude>.4f||planAge>2.5f||way.Count==0){planned=to;planAge=0;way.Clear();
    int Cell(V p)=>Clamp(RoundToInt((p.x+18)/cell),0,gx-1)+gx*Clamp(RoundToInt((p.z+8)/cell),0,gz-1);V At(int c)=>P(c%gx*cell-18,0,c/gx*cell-8);
    for(int pass=0;pass<2;pass++){float fat=pass==0?.17f:0;way.Clear();
    System.Array.Fill(from,-2);int a=Cell(flat),goal=-1;float bestLeft=float.MaxValue;var line=new Queue<int>();line.Enqueue(a);from[a]=-1;
    while(line.Count>0){int c=line.Dequeue();V p=At(c);float left=(p-to).magnitude;if(left<bestLeft){bestLeft=left;goal=c;if(left<near*.7f||left<cell*.8f)break;}
     for(int k=0;k<4;k++){int x=c%gx+(k==0?1:k==1?-1:0),z=c/gx+(k==2?1:k==3?-1:0);if(x<0||z<0||x>=gx||z>=gz)continue;int n=x+gx*z;if(from[n]!=-2)continue;V q=At(n);q.y=eye.y;if(Blocked(q)||fat>0&&(p-flat).magnitude>1&&(Blocked(q+V.right*fat)||Blocked(q+V.left*fat)||Blocked(q+V.forward*fat)||Blocked(q+V.back*fat))){from[n]=-3;continue;}from[n]=c;line.Enqueue(n);}}
    for(int c=goal;c>=0;c=from[c])way.Add(At(c));way.Reverse();if(way.Count>1&&bestLeft<2.6f)break;}}
   while(way.Count>1&&(way[0]-flat).magnitude<.75f)way.RemoveAt(0);if(way.Count==0)return false;
   if(way.Count==1&&(way[0]-flat).magnitude<.45f){Walk(to,near);return (to-flat).magnitude<near+.25f;}Walk(way[Min(1,way.Count-1)],.1f);return false;}
  bool wild=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-wild");float wildClock=0;string wildKeys="";int wildDone=d.done;
  KeyCode[] all63={KeyCode.W,KeyCode.A,KeyCode.S,KeyCode.D,KeyCode.W,KeyCode.LeftShift,KeyCode.E,KeyCode.E,KeyCode.F,KeyCode.T,KeyCode.L,KeyCode.U,KeyCode.B,KeyCode.M,KeyCode.Tab,KeyCode.Escape,KeyCode.Escape,KeyCode.Space,KeyCode.Return,KeyCode.Q,KeyCode.R,KeyCode.C,KeyCode.V,KeyCode.G,KeyCode.H,KeyCode.P,KeyCode.Alpha1,KeyCode.Alpha2,KeyCode.Alpha3,KeyCode.Alpha7,KeyCode.Alpha8,KeyCode.Alpha9,KeyCode.LeftArrow,KeyCode.RightArrow,KeyCode.UpArrow,KeyCode.DownArrow,KeyCode.J,KeyCode.K,KeyCode.X,KeyCode.Z,KeyCode.Keypad1,KeyCode.F1,KeyCode.F3,KeyCode.F11};
  Say("start on the roof: "+d.rooftop+", done "+d.done);
  while(t<(Arg63("-again")?260:165)*60&&frames<(Arg63("-again")?460000:230000)){
   yield return null;frames++;t+=Beat;Input.Clear();if(press<=0)Input.held.Clear();press-=Beat;
   if(frames%20==0){if(!SoundSave(d)||!Valid63(d)){Say("BROKEN SAVE STATE");Debug.Log("ROBOT FAIL state");break;}
    long now=d.coins*7L+d.done*31L+d.bag.Count*17L+d.stored*13L+d.buys63*101L+d.floor*1009L+(menu==Page.None?0:5)+(AtDesk?3:0)+d.queue63+d.pot63*3L+d.lost68*7L+giantPull68*3L;if(now!=state0){state0=now;lastChange=t;}if(t-lastChange>45){Say("NOTHING CHANGES at "+eye+" menu "+menu+" desk "+AtDesk+" state "+state+" bag "+d.bag.Count+" loose "+Loose+" target "+target+" needed "+Needed);Capture();File.WriteAllBytes(Path.Combine(dir,"stuck.jpg"),capture.EncodeToJPG(88));Debug.Log("ROBOT FAIL stuck");break;}}
   // "-wild": every so often a stretch of pressing anything at all
   if(wild){wildClock+=Beat;if(wildClock>34){if(wildClock>46){wildClock=0;Input.held.Clear();Input.m0=false;}else{
     KeyCode Any()=>all63[(int)(UnityEngine.Random.value*(all63.Length-.01f))];if(UnityEngine.Random.value<.16f){var k=Any();Key(k);wildKeys+=" "+k;}
     if(UnityEngine.Random.value<.10f)Input.held.Add(Any());if(UnityEngine.Random.value<.10f)Input.held.Clear();Input.v=Input.held.Contains(KeyCode.W)?1:Input.held.Contains(KeyCode.S)?-1:0;Input.h=Input.held.Contains(KeyCode.D)?1:Input.held.Contains(KeyCode.A)?-1:0;
     Input.lookX=(UnityEngine.Random.value-.5f)*30;Input.lookY=(UnityEngine.Random.value-.5f)*12;Input.pos=UnityEngine.Random.value<.15f?P(UnityEngine.Random.value*sw,UnityEngine.Random.value*sh,0):Input.pos+P((UnityEngine.Random.value-.4f)*140,(UnityEngine.Random.value-.4f)*140,0);
     if(UnityEngine.Random.value<.12f){bool was=Input.m0;Input.m0=!was;Input.m0Down=!was;Input.m0Up=was;}Input.wheel=new Vector2(0,UnityEngine.Random.value<.05f?1:0);
     if(d.done<wildDone){Say("started over");}wildDone=d.done;lastChange=t;press=wait=0;continue;}}wildDone=d.done;}
   if(t>nextShot){nextShot=t+(t<90?6:25);Capture();File.WriteAllBytes(Path.Combine(dir,(shots++).ToString("000")+"-"+(int)t+"s.jpg"),capture.EncodeToJPG(82));}
   if(d.jackpots63>lastJack){lastJack=d.jackpots63;Say("JACKPOT "+lastJack+": +"+jackpotPay63+" (coins "+d.coins+", shells returned so far "+(d.done-Skip63)+")");}
   if(d.reaches63>lastReach){lastReach=d.reaches63;Say("third bowl "+lastReach);}
   if(d.opens63>0&&lastOpen==0){lastOpen=1;Say("first capsule opened");}
   if(wait>0){wait-=Beat;if(!AtDesk)Input.m0=false;continue;}
   if(letter>=0){Key(letter==1||letter==2||letter==LastPage68||letter==FinalTicket||letter==FinalNote?KeyCode.E:KeyCode.Escape);wait=1.2f;continue;}
   if(menu==Page.Clear){lastChange=t;if(openingDay<=0){Say("ten o'clock: the shop is open");Key(KeyCode.Escape);wait=.6f;}continue;}
   if(aboard){lastChange=t;continue;}
   if(menu==Page.Bingo){watch+=Beat;bool quiet=rolls63.Count==0&&d.queue63==0&&jackpot63<0;if(watch>1.5f&&quiet||watch>(d.returns63<3?40:6)&&reach63<2&&jackpot63<0||jackpot63>6){Key(UnityEngine.Random.value>.5f?KeyCode.E:KeyCode.Escape);watch=0;wait=.3f;}continue;}
   if(menu==Page.Gate){Say("the end of the trial, "+Kinds63+" kinds, "+Items63+" things, upgrades "+string.Join("/",d.up63)+", lines "+LineRead68+" of "+LineAll68+", summer "+(d.lap68+1));if(Arg63("-again")&&d.lap68<1){NextLap68();lastJack=0;orders0=0;lastChange=t;wait=1;continue;}break;}
   if(menu==Page.Up){int best=-1;for(int i=0;i<Ups63;i++)if(!Full63(i)&&Open63(i)&&d.coins>=Price63(i)&&(best<0||Price63(i)<Price63(best)))best=i;if(best>=0){Buy63(best);buys++;wait=.55f;}else{Key(KeyCode.Escape);wait=.3f;}continue;}
   if(menu==Page.Book&&Waiting68>0){Say("sends home "+Waiting68);SendAll68();wait=.8f;continue;}
   if(menu!=Page.None){Key(KeyCode.Escape);wait=.4f;continue;}
   if(recall68>=0){if(wait<=0&&UnityEngine.Random.value<.004f)Key(KeyCode.E);continue;}if(riding||opening!=0||watch66)continue;
   if(Pip63&&reach63==2&&UnityEngine.Random.value<.02f){Key(KeyCode.T);watch=0;continue;}
   if(AtDesk){
    if(rush67){if(!Input.m0)Input.m0Down=true;Input.m0=true;Input.pos=P(sw*(.5f+.10f*Sin(t*7)),sh*(.45f+.20f*Sin(t*15)));if(!rushSaid67){rushSaid67=true;Say("time service "+(d.rushes67+1));}continue;}
    if(rushSaid67){rushSaid67=false;Input.m0=false;Say("  opened "+rushCount67+" in "+rushRounds67+" rows, +"+rushCoin67);}
    if(prize>=0||leave63>=0){Input.m0=Input.m0Down=false;int k=Waiting63?Next64:-1;if(k>=0&&UnityEngine.Random.value<.35f){V v=Lid64View(k);Input.pos=P(v.x*sw,v.y*sh,0);Input.m0=Input.m0Down=true;}continue;}
    if(enter63<.2f){Input.m0=false;Input.pos=P(sw*.42f,sh*.36f);continue;}
    if(!Input.m0){Input.m0=true;Input.m0Down=true;Input.pos=state==PeelStudio.Step.Open||state==PeelStudio.Step.Reveal?P(sw*.5f,sh*.30f):P(sw*.40f,sh*.40f);continue;}
    if(state==PeelStudio.Step.Turn||state==PeelStudio.Step.Peel){Input.pos.x+=sw*1.05f*Beat;if(Input.pos.x>sw*.9f){Input.m0=false;Input.m0Up=true;}}
    else{Input.pos.y+=sh*.62f*Beat;if(Input.pos.y>sh*.97f){Input.m0=false;Input.m0Up=true;}}
    continue;}
   Input.m0=false;
   if(!d.rooftop&&giantIn68&&giantBurst68<0&&giantTry<40){giantTry+=Beat;V g=GiantAt+V.up*.95f;V fl=g-eye;fl.y=0;if(fl.magnitude<2.35f||target==20){if(Aim63(g,200)&&target==20){Key(KeyCode.E);wait=.2f;if(giantPull68==0)Say("giant capsule on floor "+(d.floor+1));}}else Route(P(g.x,eye.y,g.z),2.2f);if(giantTry>=40)Say("GAVE UP on the giant from "+eye);continue;}
   if(d.orders68!=orders0){orders0=d.orders68;Say("order "+orders0+" filled, +"+orderPay68);}
   if(giantBurst68>=0){giantTry=0;continue;}
   if(!d.rooftop&&d.floor>d.bottom&&d.bag.Count==0&&Loose==0&&LostFound68(d.floor)<LostEach68&&lostTry<40){
    if(lostOn!=d.floor){lostOn=d.floor;lostTry=0;}lostTry+=Beat;int near=-1;float nb=1e9f;for(int i=0;i<LostEach68;i++)if(Lost68Here(i)){float m=(lostAt68[d.floor*LostEach68+i]-eye).sqrMagnitude;if(m<nb){nb=m;near=i;}}
    V spot=lostAt68[d.floor*LostEach68+near];V aim=spot+V.up*.36f,flat=aim-eye;flat.y=0;if(flat.magnitude<2.1f||target==13+near){if(Aim63(aim,200)&&target==13+near){Key(KeyCode.E);wait=.4f;lostTry=0;Say("lost property "+(LostAll68+1)+" on floor "+(d.floor+1));}}else Route(P(spot.x,eye.y,spot.z),1.9f);
    if(lostTry>=40)Say("GAVE UP on lost property at "+spot+" from "+eye);continue;}
   if(d.floor!=lostOn&&lostTry>=40)lostTry=0;
   if(d.rooftop&&d.finish){Key(KeyCode.F);wait=.5f;Say("rides the wheel");continue;}
   if(d.rooftop){if(Walk(P(6.5f,eye.y,6.4f),.8f)){Key(KeyCode.E);wait=.8f;Say("down the stairs to the 8th floor");}continue;}
   if(t>nextPeek){nextPeek=t+80+60*UnityEngine.Random.value;KeyCode[] peek={KeyCode.Escape,KeyCode.B,KeyCode.Tab,KeyCode.M};Key(peek[(int)(UnityEngine.Random.value*3.99f)]);wait=1.4f;continue;}
   if(ReadyGate&&d.bag.Count==0&&Loose==0){Key(KeyCode.L);wait=.5f;Say("floor "+(d.floor+1)+" cleared, coins "+d.coins+", things "+Items63+", giants "+Giants68+", replies "+Replied68+", ups "+string.Join("/",d.up63));Say("mem meshes "+Resources.FindObjectsOfTypeAll<Mesh>().Length+" materials "+Resources.FindObjectsOfTypeAll<Material>().Length+" textures "+Resources.FindObjectsOfTypeAll<Texture>().Length+" things "+Resources.FindObjectsOfTypeAll<GameObject>().Length+" clips "+Resources.FindObjectsOfTypeAll<AudioClip>().Length+" managed "+(System.GC.GetTotalMemory(false)>>20)+" native "+(UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()>>20)+" graphics "+(UnityEngine.Profiling.Profiler.GetAllocatedMemoryForGraphicsDriver()>>20));continue;}
   if(Ended68&&d.floor==0){V foot=P(0,eye.y,-5.6f);if(Route(foot,.5f)){if(Aim63(P(0,1.5f,-7.8f),200)&&target==10){Key(KeyCode.E);Say("at the front door");wait=.5f;}}continue;}
   if(Lit63&&d.floor==Last63){if(d.ended63){Key(KeyCode.L);wait=.5f;}continue;}
   if(CanDown&&d.bag.Count==0&&Loose==0){V foot=P(Lift,eye.y,1.0f);if(Route(Abs(eye.x-Lift)>1.2f?P(Lift,0,-2.6f):foot,.5f)&&Abs(eye.x-Lift)<1.2f){if(Aim63(P(Lift,1.2f,3.2f),200)&&target==8){Key(KeyCode.E);Say("walks down");wait=.3f;}}continue;}
   bool full=d.bag.Count>=BagMax||d.bag.Count>0&&Needed==0;
   if(full){V spot=P(.45f,0,-1.25f);if(Route(spot,.35f)){if(Aim63(desk+P(.14f,-.3f,0),260)&&target==1){Key(KeyCode.E);wait=.15f;}}continue;}
   if(Loose>0){V spot=Stand64(3.3f);spot.y=0;V flat=eye;flat.y=0;if((flat-spot).magnitude<.5f||Route(spot,.45f)){if(Aim63(Mouth64,260)&&target==11){
     Key(KeyCode.E);watch=0;wait=.8f;look66=d.returns63<3||UnityEngine.Random.value<.12f;}}continue;}
   if(look66){look66=false;if(target==12){Key(KeyCode.E);wait=.5f;watched66++;Say("watches the machine");continue;}}
   if(d.coins>=Cheapest63()){Key(KeyCode.U);wait=.6f;continue;}
   // the pile: nearest one that can be reached from here
   {if(pileDirty)continue;int id=-1;float best=float.MaxValue;for(int i=0;i<exposed.Count;i++){V v=Visible(exposed[i]);if(v.y+deckY<4*d.bottom-.08f||v.y>2.6f||avoid.Exists(a=>a.w>t&&(new V(a.x,a.y,a.z)-v).sqrMagnitude<3))continue;V origin63=eye.z<.4f?P(-4.8f,1.6f,2.4f):eye;float q=(v-origin63).sqrMagnitude+(v.y-1.2f)*(v.y-1.2f)+(Order68&&d.floor<=d.bottom&&exposed[i].tone!=d.orderTone68?5:0);if(q<best){best=q;id=i;}}
    if(id<0){idle+=Beat;if(idle>8){Say("no capsule can be seen");idle=0;Walk(P(-4.4f,0,3),.4f);}continue;}
    if(exposed[id].key!=chase){chase=exposed[id].key;}chased+=Beat;if(chased>9){V bad=Visible(exposed[id]);avoid.Add(new Vector4(bad.x,bad.y,bad.z,t+60));chased=0;}
    V aim=Visible(exposed[id]);V feet=eye;feet.y=0;V flat=aim;flat.y=0;
    if(target==6&&(aim-eye).magnitude<4.5f){chased=0;Input.m0Down=true;Input.m0=true;wait=.30f;continue;}
    if((aim-eye).magnitude<3.4f&&chased>2){Aim63(aim,320);if(UnityEngine.Random.value<.9f)continue;}
    if(eye.z<.4f&&aim.z>.4f||(aim-eye).magnitude>2.5f){Route(flat,.6f);continue;}
    if(Aim63(aim,320)||target==6){if(target==6){chased=0;Input.m0Down=true;Input.m0=true;wait=.30f;}else{stuck+=Beat;if(stuck>.8f){stuck=0;detour=P(UnityEngine.Random.value-.5f,0,UnityEngine.Random.value-.5f)*6;detourTime=.4f;}if(detourTime>0)Walk(flat,.2f);}}
   }
  }
  Say("played "+(t/60).ToString("0.0")+" min, opened "+(d.done-Skip63)+", jackpots "+d.jackpots63+", third bowl "+d.reaches63+", coins earned "+d.earned63+" + "+d.board63+", bought "+d.buys63);
  File.WriteAllText(Path.Combine(dir,"log.txt"),log);Debug.Log("ROBOT COMPLETE");proof=true;Application.Quit(0);
 }
}
