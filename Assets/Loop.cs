using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 enum Page{None,Bag,Up,Roll,Book,Check,Options,Clear,Bingo,Gate,Diary}
 Page menu;bool AtDesk;
 const float Far=21.5f,StartYaw=21,StartPitch=0;
 float Booth=>d.annex&&eye.z>CenterZ?Far:0;
 V eye=Spawn;
 float pitch=StartPitch,yaw=StartYaw,walkBob;
 string hint="",toast="";float toastTime;
 int target,pickId=-1;
 bool holding,flight;float flightT;
 Vector2 shellPos,launch,velocity,lastCursor;
 float saveTimer,rollTime,galleryYaw;
 int selected=-1,lastRoll=-1;
 bool confirmNext,stationDirty;
 Color tint;
 static readonly Vector2 rest=new Vector2(.5f,.385f);
 Vector2 destination;
 void Tell(string msg){toast=msg;toastTime=2.05f;}
 void Boot(){
  proof=Array.Exists(Environment.GetCommandLineArgs(),s=>s=="-proof");
  movie=Array.Exists(Environment.GetCommandLineArgs(),s=>s=="-movie");
  proof|=movie;Application.runInBackground=proof;
  tour=Arg63("-tour");robot=!proof&&Arg63("-robot");
  trial=!tour&&(!proof||Arg63("-trial"));
  if(tour){TourBoot();return;}
  LoadData();muted=!d.sound;if(trial&&!proof)Application.targetFrameRate=d.fps63==0?-1:d.fps63;
  Hall();MakeCapsule();if(trial){Make63();BuildNuma();BuildRelay63();}chute=ChuteKnock();ResetRound();Music();StoryInit();Stow();Refresh();WalkCamera();View();if(d.rooftop)RoofVisit(true);
  if(movie)StartCoroutine(Array.Exists(Environment.GetCommandLineArgs(),s=>s=="-shopping")?ShoppingFilm():Film());else if(proof)StartCoroutine(Verify());else if(robot)StartCoroutine(Robot63());
 }
 void Refresh(){
  if(sw==Screen.width&&sh==Screen.height)return;
  sw=Screen.width;sh=Screen.height;
  if(backdrop){roomCam.targetTexture=null;backdrop.Release();Destroy(backdrop);}
  backdrop=new RenderTexture(Min(sw,1920),Min(sh,1080),24){antiAliasing=2};
  blur.mainTexture=backdrop;
  cam.aspect=(float)sw/sh;cam.fieldOfView=Max(36,2*Atan(.47f/cam.aspect)*Rad2Deg);
  screen.rotation=cam.transform.rotation;screen.position=cam.transform.position+cam.transform.forward*8;
  float h=16*Tan(cam.fieldOfView*Deg2Rad/2);h*=1.045f;screen.localScale=P(h*cam.aspect,h,1);
  if(AtDesk)Background();
 }
 void Background(){
  signage.mainTexture=font.material.mainTexture;
  roomCam.enabled=false;roomCam.targetTexture=backdrop;
  roomCam.aspect=(float)sw/sh;
  roomCam.transform.position=P(.18f,1.59f,Booth-1.55f);
  roomCam.transform.rotation=Q.Euler(8.7f,0,0);
  roomCam.fieldOfView=Max(44,2*Atan(.84f/roomCam.aspect)*Rad2Deg);
  destination=roomCam.WorldToViewportPoint(inlet+V.forward*Booth);
  halo.gameObject.SetActive(false);ReflectFloor();roomCam.Render();stationDirty=false;
 }
 void WalkCamera(){
  signage.mainTexture=font.material.mainTexture;
  roomCam.targetTexture=null;roomCam.aspect=(float)sw/sh;roomCam.fieldOfView=69;
  roomCam.transform.SetPositionAndRotation(eye+V.up*.023f*Sin(walkBob),Q.Euler(pitch,yaw,0));Watch66Blend();Recall68Blend();
 }
 void View(){
  bool book=menu==Page.Book;
  bool deskView=AtDesk&&!book;
  roomCam.enabled=!deskView;cam.enabled=deskView||book;stage.gameObject.SetActive(deskView);
  if(!deskView)foreach(var cup in cups)if(cup!=null)cup.pivot.gameObject.SetActive(false);
  cam.depth=2;cam.clearFlags=book?CameraClearFlags.Depth:CameraClearFlags.SolidColor;
  screen.gameObject.SetActive(deskView);
  if(book||!AtDesk)WalkCamera();
  else Background();
  Carry(0);
  if(!proof&&!robot){
   bool lockIt=!AtDesk&&menu==Page.None;
   Cursor.lockState=lockIt?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!lockIt;
  }
  halo.gameObject.SetActive(false);
 }
 void Show(Page p){
  if(menu==Page.Bingo&&p!=Page.Bingo&&!trial){handle.localRotation=Q.identity;Save();}
  if(p==Page.Bingo&&trial)toastTime=0;else if(p==Page.Bingo){pan60=0;Stow();stake=Max(1,d.stored);RefreshBingo();BoardMotion();toastTime=0;}
  if(menu==Page.Book&&p!=Page.Book)EndGallery();
  if(p==Page.Book&&menu!=Page.Book)shelfTop68=-1;
  if(p==Page.Up&&menu!=Page.Up){boardSettings=false;routeIndex=0;stampAt=-10;}
  menu=p;dragging=holding=drag57=false;
  confirmAnnex=confirmNext=false;if(p!=Page.Roll)rollTime=0;
  if(menu==Page.Book){selected=trial?d.item63[selected63]>0?selected63:Array.FindIndex(d.item63,c=>c>0):Array.FindIndex(d.owned,c=>c>0);if(trial)selected63=Max(0,selected);Gallery();}
  if(menu!=Page.None)Save();
  View();if(p==Page.Bingo&&!trial)CabinetCamera();
 }
 Transform display;
 void EndGallery(){
  if(display)Destroy(display.gameObject);display=null;
  body.gameObject.SetActive(true);if(AtDesk)Pose();
 }
 void Gallery(){
  if(display)Destroy(display.gameObject);display=null;
  stage.gameObject.SetActive(false);if(trial)selected=d.item63[selected63]>0?selected63:-1;if(selected<0)return;
  var src=trial?item63[selected63]:toys[ChooseVariant(selected)];display=Instantiate(src,transform);
  display.localScale=V.one*1.46f;display.position=cam.ViewportToWorldPoint(P(.704f,.53f,5));display.gameObject.SetActive(true);
  galleryYaw=0;
 }
 bool Blocked(V p){
  if(d.rooftop)return RoofBlock(p);if(tour)return MallBlock(p);
  bool Inside(float x,float z,float w,float depth)=>Abs(p.x-x)<w&&Abs(p.z-z)<depth;
  if(BoardBlock59(p)||MallBlock(p)||(trial?Inside(-2.78f,.40f,1.46f,1.12f)||(P(p.x,0,p.z)-RigAt).sqrMagnitude<4.62f||InBox66(p-RigAt):Inside(-2.6f,-.47f,1.19f,1.53f))||Inside(wheel.x,wheel.z,1.15f,1.18f)||HelperBlock68(p)||GiantBlock68(p)||(Rate>0&&Inside(5.4f,-5.05f,1.92f,.65f)))return true;
  if(Inside(.67f,.61f,1.82f,.91f)||d.annex&&Inside(.67f,.61f+Far,1.82f,.91f))return true;
  return InStock(p);
 }
 // the wooden box, the rods from it, and the lift
 static bool InBox66(V p){V q=Q.Euler(0,-BoxYaw,0)*(P(p.x,0,p.z)-P(BoxX,0,BoxZ));return Abs(q.x)<BoxW/2+.24f&&Abs(q.z)<BoxL/2+.24f||Abs(q.x)<.32f&&q.z>0&&q.z<2.05f;}
 void Move(V delta){
  int steps=Max(1,CeilToInt(delta.magnitude/.15f));
  delta/=steps;
  for(int i=0;i<steps;i++){
   V v=eye+V.right*delta.x;if(!Blocked(v))eye=v;v=eye+V.forward*delta.z;if(!Blocked(v))eye=v;
  }
 }
 void LookFor(){
  Ray r=roomCam.ViewportPointToRay(P(.5f,.5f));target=0;hint="";pickId=-1;
  float best=20;
  void Test(int id,V center,V size,string action){
   if(!new Bounds(center,size).IntersectRay(r,out float f)||f>=best)return;
   best=f;target=f<2.85f?id:-1;hint=target<0?lostShow68?"":"もう少し近づく":action;
  }
  Test(1,desk+V.forward*Booth+P(.14f,-.416f,0),P(2.38f,.93f,1.36f),"開封台を使う");
  Test(2,pc+V.forward*Booth,P(.34f,.39f,.28f),"残数を見る");
  Test(3,inlet+V.forward*Booth+P(0,.02f,.24f),P(1,.99f,.71f),"殻の保管カゴ");
  Test(7,trial?HutAt+P(0,1.45f,-.05f):bingoPos+P(.02f,1.38f,-.68f),trial?P(2.6f,2.9f,1.15f):P(1.97f,2.76f,2.31f),trial?"屋上の中継を大きく見る":Loose>0?"回収機　F  殻を全投入":"回収機・ビンゴ");
  if(trial&&!d.rooftop&&Loose>0){Test(11,RigAt+P(.1f,1.5f,-.2f),P(3.7f,3.0f,3.7f),"空カプセルを入れる");Test(11,RigAt+P(BoxX,.7f,BoxZ),P(1.15f,1.4f,1.25f),"空カプセルを入れる");}
  Test(4,wheel,P(1.9f,3.55f,1.72f),trial?"思い出の棚を見る":"アビリティガチャ");
  if(Rate>0)Test(5,P(5.4f,.94f,-5.05f),P(3.36f,1.78f,.83f),"設備を強化");
  if(d.floor>0)Test(8,P(Lift,1.42f,3.17f),P(2.7f,4,1.35f),Lit63&&d.floor==Last63?Last63+"階は工事中　試作の結果を見る":CanDown?d.floor+"階へ降りる":ReadyGate?"ロックを解除":"あと "+Needed+" 個で解錠");
  if(d.floor<7)Test(9,P(Lift,1.44f,11.84f),P(2.7f,4,1.37f),(d.floor+2)+"階へ戻る");
  lostAim68=false;if(trial&&!d.rooftop)for(int i=0;i<LostEach68;i++)if(Lost68Here(i)&&(lostAt68[d.floor*LostEach68+i]-eye).sqrMagnitude<42){float was=best;Test(13+i,lostAt68[d.floor*LostEach68+i]+V.up*.36f,P(1.05f,1.05f,1.05f),"落とし物をひらく");if(best<was)lostAim68=true;}
  if(trial&&!d.rooftop&&giantIn68&&giantBurst68<0&&giantAge68>2.6f)Test(20,GiantAt+V.up*.95f,V.one*1.8f,"大玉を引っぱる　連打");
  if(d.floor==0)Test(10,P(0,1.5f,-7.8f),P(5,3,.5f),"正面玄関");
  if(big59&&big59.gameObject.activeInHierarchy){
   var localRay=new Ray(big59.InverseTransformPoint(r.origin),big59.InverseTransformDirection(r.direction));
   if(new Bounds(P(0,1.86f,-.105f),P(3.52f,3.64f,.84f)).IntersectRay(localRay,out float distance)&&distance<best){
    best=distance;target=0;hint="";
   }
  }
  if(trial&&!d.rooftop&&Loose==0&&way64>0)Test(12,RigAt+P(BoxX,.7f,BoxZ),P(1.15f,1.4f,1.25f),"眺める");
  if(trial&&!d.rooftop&&Loose==0&&new Bounds(RigAt+V.up*2,P(2.6f,4,2.6f)).IntersectRay(r,out float well)&&well<best){best=well;bool some=way64>0&&well<5;target=some?12:0;hint=some?"眺める":"";}   // the capsules are on their way: go along with one
  int idx=Aim(r);
  if(idx>=0&&(target<8||target==11)&&V.Distance(Visible(exposed[idx]),eye)<best+Radius){
   pickId=idx;var orb=exposed[idx];target=6;
   hint=d.bag.Count>=BagMax?"カゴ満杯   開封台へ":colorNames[orb.tone]+" を拾う";
   halo.position=Visible(orb);halo.rotation=roomCam.transform.rotation;
  }
  halo.gameObject.SetActive(target==6);
 }
 void Use(){
  if(Lit63&&d.floor==Last63&&target==8&&opening==0){Show(Page.Gate);return;}
  if(trial&&target==8&&!CanDown&&opening==0){if(!Gate63())Tell(NoGate68);return;}
  if(target==8&&!CanDown&&opening==0){Show(Page.Gate);return;}
  if(target==8||target==9){StartRide(target==8?-1:1);return;}
  if(target==10){
   if(trial&&(opening!=0||recall68>=0||later68>=0))return;
   if(trial&&!Lit63){if(!Gate63())Tell(NoGate68);}
   else if(trial&&d.finish)OpeningRoof();
   else if(Left>0||Loose>0)Tell("残りを開封し、空の殻を返却しよう");
   else {Save();TurnLetter(FinalTicket);}
   return;
  }
  if(target==20){PullGiant68();return;}
  if(target>=13&&target<13+LostEach68){PickLost68(target-13);return;}
  if(target==7){Show(Page.Bingo);return;}
  if(target==11){SendShells63();return;}
  if(target==12){StartWatch66();return;}
  if(target==1||target==3){
   if(d.pending>0||d.bag.Count>0||trial&&d.helper68>0&&d.floor==d.bottom)EnterDesk();else if(d.stored>0)Tell("空カプセルは開封台の左の回収機へ");else Tell("近くの山から好きなカプセルを拾おう");
  }else if(target==2)Show(Page.Check);else if(target==4)Show(trial?Page.Book:Page.Roll);
  else if(target==5)Show(Page.Up);else if(target==6)Pick(pickId);
 }
 void EnterDesk(){
  if(trial){Stow();if(!AtDesk)HelperPour68();}
  if(d.pending==0&&d.bag.Count==0)return;
  if(!AtDesk){toastTime=0;if(trial){Clear63();FillCrate64();}}enter63=0;
  HideCatch();
  if(handCart)handCart.gameObject.SetActive(false);
  AtDesk=true;menu=Page.None;ResetRound();shellPos=rest;flight=holding=false;
  if(d.pending>0){found="";earn=0;state=Step.Reveal;age=Again+1;prize=4;cat=toys[prize];amount=1;angle=anchor;}
  if(d.bag.Count>0&&d.pending==0){tint=C(colors[d.bag[0]]);selectedPlastic.SetColor("_Tint",tint);selectedInside.SetColor("_Tint",tint*.59f+Color.black*.41f);}
  if(trial&&d.opens63>=2){state=Step.Peel;angle=anchor;}
  if(trial)Ready63();
  SetBatch();View();DeskPose();
 }
 void Leave(){
  if(trial&&d.motion63>0&&prize>=0&&d.pending>0)Tones64();Stow();AtDesk=false;dragging=holding=flight=false;if(trial)Clear63();ResetRound();if(trial)Post68();Save();View();
 }
 bool Shell=>AtDesk&&prize>=0&&age>Again;
 void DeskPose(){
  Pose();BatchPose();
  if(trial){Frame63();return;}
  // Keep the open bowl, lid and reward in view through the start of the pickup window.
  float f=prize<0?0:d.skill[4]>0?Smooth((age-Again+.135f)/.135f):
      holding||flight?1:Smooth((age-Again-.035f)/.255f);
  if(f<=0)return;
  if(f>=.99f){catRoll.gameObject.SetActive(false);cardRoll.gameObject.SetActive(false);glitter.gameObject.SetActive(false);}
  cat.localScale*=1-f;cardRoll.localScale=V.one*(1-f);
  float a=flight?Smooth(flightT):0;
  Vector2 where=flight?Vector2.Lerp(launch,destination,a)+Vector2.up*(.115f*Sin(PI*a)):shellPos;
  stage.position=V.Lerp(stage.position,cam.ViewportToWorldPoint(P(where.x,where.y,5)),f);
  stage.localScale=V.one*Lerp(1,.41f*(1-a*.94f),f);
  stage.localRotation=Q.Slerp(stage.localRotation,Q.Euler(a*340,0,-9+360*a),f);
  float gather=Sin(PI*f);
  lid.localPosition=V.Lerp(lid.localPosition,P(.69f,.13f,0),f)+P(.18f,.38f,-.24f)*gather;
  baseShell.localPosition=V.Lerp(baseShell.localPosition,P(-.59f,-.08f,0),f);
  lid.localRotation=Q.Slerp(lid.localRotation,Q.Euler(-31,0,-57),f);
  baseShell.localRotation=Q.Slerp(baseShell.localRotation,Q.Euler(-20,0,23),f);
 }
 void Launch(){launch=shellPos;flight=true;holding=false;flightT=0;Play(pop,.41f);}
 bool Hit(Vector2 at,Vector2 vel){
  var delta=destination-at;
  Vector2 Flat(Vector2 a)=>new Vector2(a.x*cam.aspect,a.y);
  var v=Flat(vel);var gap=Flat(delta);
  if(gap.magnitude<.158f)return true;
  float dt=Clamp(Vector2.Dot(gap,v)/Max(.001f,v.sqrMagnitude),0,.48f);
  return v.magnitude>.66f&&(gap-v*dt).magnitude<.24f;
 }
 void ShellInput(float dt){
  var p=new Vector2(Input.mousePosition.x/sw,Input.mousePosition.y/sh);
  if(Input.GetMouseButtonDown(0)&&Vector2.Distance(p,shellPos)<.218f){holding=true;lastCursor=p;velocity=Vector2.zero;}
  if(holding){
   var change=p-lastCursor;velocity=Vector2.Lerp(velocity,change/Max(.001f,dt),.46f);lastCursor=p;
   shellPos+=change;shellPos.x=Clamp(shellPos.x,.06f,.94f);shellPos.y=Clamp(shellPos.y,.12f,.91f);
   if(Input.GetMouseButtonUp(0)){
    holding=false;
    if(Hit(shellPos,velocity))Launch();else{Tell("空の殻はカゴにしまいます");Play(tap,.4f);}
   }
  }else shellPos=Vector2.Lerp(shellPos,rest,1-Exp(-dt*13));
  if(Input.GetKeyDown(KeyCode.Space)&&!flight)Launch();
 }
 void DeskTick(float dt,bool real){
  if(trial){Desk63(dt,real);return;}
  Advance(dt);
  if(Shell){
   if(!flight){
    if(d.skill[4]>0||(!holding&&age>Again+.36f))Launch();else if(real)ShellInput(dt);
   }
   if(flight){
    flightT+=dt*(1+Hand(4))/(d.skill[4]>0?.24f:.37f);
    if(flightT>=1){
     Play(chute,.86f);Stow();flight=false;
     if(menu==Page.Clear){AtDesk=false;View();return;}
     if(d.bag.Count>0)EnterDesk();else Leave();return;
    }
   }
  }else if(prize<0){
   if(Hand(5)>0&&state==Step.Turn)Turn(dt*3*Speed);
   else if(Hand(5)>0&&state==Step.Peel){
    Pull(dt*2.3f*Speed);
    if(real)Handoff52(Input.GetMouseButton(0),Input.mousePosition.y);
   }
   else if(real)InputStep(dt);
  }
  DeskPose();
 }
 float pulseLeft,payTime;
 void PulseProgress(int delta){
  if(Left<=100){pulseLeft=.49f;if(Left+delta>100||Left==0)Play(sparkle,.68f);}
 }
 void TickSpin(float dt){
  if(rollTime<=0)return;
  int last=FloorToInt(rollTime*15);rollTime=Max(0,rollTime-dt);
  if(rollTime<=0)Play(bell,.62f);else if(FloorToInt(rollTime*15)!=last)Play(tap,.23f);
 }
 void Update(){Finish63.Mark("update");
  if(proof)return;
  float dt=Min(.06f,Time.deltaTime);Update63(dt);
  if(MachinesActive){
   if(!trial)BingoTick(dt);
   if(menu==Page.Bingo)TickLine(dt);
  }
  if(CabinInput(dt)||LetterInput()){Refresh();return;}
  TimeTick(dt);if(tour){TourUpdate(dt);return;}
  Refresh();if(!(trial&&AtDesk&&goldOpen63&&goldAge63<2.2f))toastTime-=dt;TickSpin(dt);payTime=Max(0,payTime-dt);pulseLeft=Max(0,pulseLeft-dt);
  if(menu==Page.None)SlideDoor(dt);
  if(riding&&menu==Page.None){Ride(dt);return;}
  if(saveTimer<=0){Save();saveTimer=3;}saveTimer-=dt;
  if(menu!=Page.None){
   if(menu==Page.Diary){
    if(Input.GetKeyDown(KeyCode.M)){Show(Page.None);return;}
    if(Input.GetKeyDown(KeyCode.RightArrow))pageIndex=(pageIndex+7)%8;
    if(Input.GetKeyDown(KeyCode.LeftArrow))pageIndex=(pageIndex+1)%8;
   }
   if(menu==Page.Gate){
    if(!trial&&Input.GetKeyDown(KeyCode.G)){Show(Page.Roll);return;}
    if(Input.GetKeyDown(KeyCode.L)){Show(Page.None);return;}
   }
   
   if(menu==Page.Bag&&Input.GetKeyDown(KeyCode.U)){Show(Page.Up);return;}
   if(Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.Tab)||trial&&menu==Page.Bingo&&(Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.T))){Show(Page.None);return;}
   if(display){
    if(Input.GetMouseButton(0))galleryYaw-=Input.GetAxisRaw("Mouse X")*4;
    else galleryYaw+=dt*15;
    display.localRotation=Q.Euler(0,galleryYaw,0);
   }
   return;
  }
  if(recall68>=0&&Recall68Tick(dt)){Feedback(dt);return;}
  if(watch66&&Watch66Tick(dt)){Feedback(dt);return;}
  if(Input.GetKeyDown(KeyCode.M)&&(!AtDesk||!flight&&!dragging&&!holding&&(prize<0||Shell))){Show(Page.Diary);return;}
  if(Input.GetKeyDown(KeyCode.Escape)){if(AtDesk)Leave();else Show(Page.Options);return;}
  if(trial&&Pip63&&Input.GetKeyDown(KeyCode.T)){Show(Page.Bingo);return;}
  if(RoofControls(dt))return;
  if(Input.GetKeyDown(KeyCode.Tab)){Show(AtDesk?Page.Options:Page.Bag);return;}
  if(!AtDesk){
   if(Lit63&&(d.floor==Last63||d.finish)&&(d.finish||!Ended68)&&opening==0&&Input.GetKeyDown(KeyCode.L)){Show(Page.Gate);return;}
   if((d.floor>0||trial)&&!CanDown&&opening==0&&Input.GetKeyDown(KeyCode.L)){if(!trial)Show(Page.Gate);else if(!Gate63())Tell(NoGate68);return;}
   if(Input.GetKeyDown(KeyCode.B)){Show(Page.Book);return;}
   if(Input.GetKeyDown(KeyCode.U)){Show(Page.Up);return;}
   if(!trial&&Input.GetKeyDown(KeyCode.G)){Show(Page.Roll);return;}
  }
  if(menu==Page.None&&!AtDesk&&Rate>0&&Input.GetKeyDown(KeyCode.Q)){
   d.auto=!d.auto;dirty=true;Play(tap,.51f);Tell(d.auto?"自動ライン再開":"自動ライン一時停止");
  }
  if(menu==Page.None){Feedback(dt);TickLine(dt);}
  if(menu!=Page.None)return;
  if(pileDirty){BuildPile();stationDirty=true;}
  sled.gameObject.SetActive(Piled>0);
  if(d.auto&&Rate>0&&Piled>0){
   sled.localPosition=P(-1.39f+2.61f*lineClock,1.12f+.03f*Sin(PI*lineClock*16),0);sled.localEulerAngles=P(0,0,-720*lineClock);
   bot.localPosition=P(-.86f+lineClock,1.63f+.068f*Sin(Time.time*4),0);
  }
  if(AtDesk){if(stationDirty)Background();DeskTick(dt,true);return;}
  yaw+=Input.GetAxisRaw("Mouse X")*2*d.sense;pitch=Clamp(pitch-Input.GetAxisRaw("Mouse Y")*2*d.sense,-78,81);
  V wish=Q.Euler(0,yaw,0)*new V(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical"));
  if(wish.sqrMagnitude>.01f){walkBob+=dt*10;Move(wish.normalized*(Input.GetKey(KeyCode.LeftShift)?8.7f:4.9f)*WalkFactor*dt);}
  WalkCamera();
  if(Input.GetKeyDown(KeyCode.H))cartHidden=!cartHidden;
  float scroll=Input.mouseScrollDelta.y;
  if(scroll!=0)CycleBasket(scroll<0?1:-1);
  Carry(dt);AnimatePick(dt);LookFor();
  if(target==(trial?11:7)&&Input.GetKeyDown(KeyCode.F)){QuickDeposit();return;}
  if(Input.GetMouseButtonDown(0)||Input.GetKeyDown(KeyCode.E)){
   gathering=target==6;Use();
  }else if(!Input.GetMouseButton(0)&&!Input.GetKey(KeyCode.E))gathering=false;
  else if(gathering&&Hand(1)>0&&target==6&&repeatTime<=0&&d.bag.Count<BagMax)Pick(pickId);
  if(pileDirty&&!AtDesk&&menu==Page.None){BuildPile();stationDirty=true;LookFor();}
 }
}
