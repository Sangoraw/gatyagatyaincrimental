using System.Collections;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 bool tour,paused,clean;
 void TourBoot(){
  d=new Ledger{floor=7,done=Count,volume=.105f};
  Hall();UpdateGates();Music();StoryInit();cam.enabled=false;screen.gameObject.SetActive(false);
  Refresh();TourFloor(7);RoofVisit(true);TourPause(false);
  if(movie)StartCoroutine(TourFilm());else if(proof)StartCoroutine(TourProof());
 }
 void TourPause(bool on){
  paused=on;
  if(proof)return;
  Cursor.lockState=on?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=on;
 }
 void TourFloor(int f){archive61=false;wearPreview=-1;d.rooftop=false;roofRoot.gameObject.SetActive(false);
  opening=preview=0;UpdateGates();riding=false;d.floor=f;SyncDeck();eye=P(-3.48f,1.64f,-4.58f);walkBob=0;
  pitch=3;yaw=13;WalkCamera();Era();
 }
 int Landing(){
  if(Abs(eye.x-Lift)>1.65f)return 0;
  if(d.floor>0&&eye.z>=.1f&&eye.z<=2.59f)return -1;
  if(d.floor<7&&eye.z>=12.41f&&eye.z<15)return 1;
  return 0;
 }
 void TourUpdate(float dt){
  Refresh();
  if(album){
   if(Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.J)){album=false;TourPause(false);}
   if(Input.GetKeyDown(KeyCode.RightArrow))pageIndex=(pageIndex+7)%8;
   if(Input.GetKeyDown(KeyCode.LeftArrow))pageIndex=(pageIndex+1)%8;
   return;
  }
  if(Input.GetKeyDown(KeyCode.Escape)){TourPause(!paused);return;}
  if(paused){if(Input.GetKeyDown(KeyCode.Q))Application.Quit();return;}
  if(!riding&&Input.GetKeyDown(KeyCode.J)){album=true;pageIndex=d.floor;TourPause(true);return;}
  if(!riding&&Input.GetKeyDown(KeyCode.R)){wearPreview=-1;archive61=false;previewDay=!previewDay;Era();titleClock=3;return;}
  if(!riding&&Input.GetKeyDown(KeyCode.K)){archive61=false;previewDay=false;BenchView();return;}
  if(!riding&&!d.rooftop&&Input.GetKeyDown(KeyCode.P)){
   archive61=false;previewDay=false;wearPreview=wearPreview<0?1:wearPreview>.9f?.7f:wearPreview>.6f?.4f:wearPreview>.2f?0:-1;Era();return;
  }
  SlideDoor(dt);
  if(!d.rooftop&&Input.GetKeyDown(KeyCode.L)){PreviewGate();return;}
  if(!riding&&Input.GetKeyDown(KeyCode.F)){EastDoor(d.floor);return;}
  if(!riding&&Input.GetKeyDown(KeyCode.V)){archive61=!d.rooftop&&!archive61&&Abs(eye.x+16.06f)<.15f&&Abs(eye.z-25.42f)<.15f;Era();Vista();return;}
  if(Input.GetKeyDown(KeyCode.H))clean=!clean;
  if(Input.GetKeyDown(KeyCode.M)){muted=!muted;music.volume=muted?0:d.volume;}
  for(int i=0;i<8;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))||Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad1+i))){TourFloor(i);return;}
  if(!riding&&Input.GetKeyDown(KeyCode.Alpha9)){TourFloor(7);RoofVisit(true);return;}
  if(RoofControls(dt))return;
  if(riding){Ride(dt);return;}
  int dir=Landing();
  if(dir<0&&!CanDown){if(Input.GetKeyDown(KeyCode.E))PreviewGate();}
  if(dir!=0&&(dir>0||CanDown)&&(Input.GetKeyDown(KeyCode.E)||Input.GetMouseButtonDown(0))){StartRide(dir);return;}
  yaw+=Input.GetAxisRaw("Mouse X")*1.7f;
  pitch=Clamp(pitch-Input.GetAxisRaw("Mouse Y")*1.7f,-88,88);
  V wish=Q.Euler(0,yaw,0)*P(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical"));
  if(wish.sqrMagnitude>.01f){walkBob+=dt*7;Move(wish.normalized*(Input.GetKey(KeyCode.LeftShift)?8:3.65f)*dt);}
  WalkCamera();
 }
 void TourHUD(){
  float x=W/2,y=H/2;
  if(album){ReadAlbum();return;}
  if(paused){
   Pad(x-255,y-169,510,338,"142F32",.97f,8);
   Txt("館 内 見 学",x-232,y-147,464,45,28);
   Txt("数字キー 1 〜 8  各階　　 9  屋上",x-245,y-91,490,34,19,Sun);
   Txt("WASD  歩く      Shift  走る      マウス  見回す",x-245,y-42,490,32);
   Txt("E  エスカレーター      H  案内表示      M  消音",x-245,y-6,490,32);
   if(GUI.Button(new Rect(x-210,y+66,196,58),GUIContent.none))TourPause(false);
   if(GUI.Button(new Rect(x+14,y+66,196,58),GUIContent.none))Application.Quit();
   Pad(x-210,y+66,196,58,"377C6D",1,6);Pad(x+14,y+66,196,58,"823D31",1,6);
   Txt("Esc   見学に戻る",x-210,y+66,196,58);Txt("Q   終了",x+14,y+66,196,58);return;
  }
  if(clean)return;if(d.rooftop){RoofHUD();return;}ChronicleHud();
  int f=d.floor+(riding?direction:0);
  Pad(26,24,298,56,"153F3A",.94f,4);Pad(26,24,5,56,"EEB95A",1,0);
  Txt((f+1)+"F",39,24,63,56,26,Sun);Txt(departments[f],106,24,212,56,18,Paper,true);
  if(d.floor>0&&preview==d.floor&&!riding) {Pad(x-184,26,368,46,"153F3A");Txt("施錠中    L でシャッター開放",x-184,26,368,46,18,Sun);}
  Pad(26,84,298,35,"153F3A",.94f,4);
  Txt(archive61?Years[f]+" 年の記憶　"+hour[f]:times62[f]+"　"+scenes62[f]+(Restored?"　復元後":""),26,84,298,35,16,Paper);
  if(wearPreview>=0)Txt("劣化度  "+RoundToInt(wearPreview*100)+" %",26,127,298,34,19,Sun);
  if(movie)return;
  int dir=Landing();
  if(!riding&&dir!=0&&(dir>0||CanDown)){Pad(x-183,H-140,366,54,"153F3A");Txt("E   "+(d.floor+1+dir)+"階   "+departments[d.floor+dir]+"へ",x-183,H-140,366,54,20,Sun);}
  Pad(x-402,H-59,804,41,"153F3A",.86f,5);
  Txt("1〜9 階移動　F 売場　K 待合所　P 劣化度　J 思い出　R 復元　V 窓辺・記憶　E 乗る　H 表示",x-402,H-59,804,41,16);
 }
 void TourShot(int f,float t){
  float u=Smooth(t);
  V look;
  if(f==7){
   eye=P(-2.5f-6.99f*u,1.64f,-4.85f+6.52f*u);
   look=V.Lerp(P(1,1.79f,9),P(Lift,.74f,3.51f),Smooth((t-.42f)/.58f));
  }else if(f==0){
   eye=P(0,1.64f,15-15*u);look=P(0,1.62f,-7.96f);
  }else if(f==6){
   eye=P(-13.5f,1.64f,15-12*u);look=P(-16.7f,.99f,9-10*u);
  }else{
   eye=P(13.5f,1.57f,9.41f+5.6f*u);look=P(15.93f,1.14f,11+3.81f*u);
  }
  Q a=Q.LookRotation(look-eye);var v=a.eulerAngles;pitch=DeltaAngle(0,v.x);yaw=v.y;WalkCamera();
 }
 void TourPhoto(string name){
  Capture();File.WriteAllBytes(Path.Combine(Folder,"v62-"+name+".png"),capture.EncodeToPNG());
 }
 void WalkEastProof(int f){
  EastDoor(f);clean=true;TourPhoto("entrance"+(f+1));
  eye=P(13.5f,1.64f,2);
  Move(V.right*19.8f);Check(eye.x>33,"walk through front "+f);
  Move(V.left*13.88f);Move(V.forward*18);Move(V.left*5.92f);
  Check(Abs(eye.x-13.5f)<.06f&&Abs(eye.z-20)<.06f,"return through rear "+f);
  // Flood-fill the walkable aisles at 25 cm intervals, including the outer corners.
  var queue=new System.Collections.Generic.Queue<Vector2Int>();
  var seen=new bool[89,149];int traversable=0,visited=0;
  bool Free(int a,int b)=>!Blocked(P(13.5f+a*.25f,1.64f,-7+b*.25f));
  void Visit(int a,int b){
   if(a<0||b<0||a>=89||b>=149||seen[a,b]||!Free(a,b))return;
   seen[a,b]=true;queue.Enqueue(new Vector2Int(a,b));
  }
  Visit(0,36);
  while(queue.Count>0){var spot=queue.Dequeue();int a=spot.x,b=spot.y;visited++;
   Visit(a+1,b);Visit(a-1,b);Visit(a,b+1);Visit(a,b-1);}
  for(int a=0;a<89;a++)for(int b=0;b<149;b++)if(Free(a,b))traversable++;
  Check(seen[85,3]&&seen[85,141]&&seen[25,72]&&visited==traversable,"connected sales floor "+f+" "+visited+"/"+traversable);
  eye=P(19.24f,1.58f,2.53f);yaw=53;pitch=3;WalkCamera();TourPhoto("wing"+(f+1));eye=P(25.04f,1.52f,21.21f);yaw=180;pitch=6;WalkCamera();TourPhoto("service"+(f+1));
  eye=P(22.82f,1.529f,9.17f);yaw=66;pitch=8;WalkCamera();TourPhoto("island"+(f+1));
  if(f==6||f==2){
   int id=NearbyLetter();Check(id==(f==2?4:5),"aisle story "+f);TurnLetter(id);TourPhoto("post"+(f+1));TurnLetter(-1);
  }
  if(f==5){
   var first=coaches[0].position;TimeTick(.57f);
   Check(V.Distance(first,coaches[0].position)>.4f,"rail motion");
   eye=P(27.22f,1.79f,7.74f);yaw=0;pitch=13;WalkCamera();TourPhoto("rail");
  }
  clean=false;
 }
 IEnumerator MeasureScene(string scene){
  var frame=new WaitForEndOfFrame();
  for(int i=0;i<12;i++){TimeTick(.016f);ReflectFloor();yield return frame;}
  var clock=System.Diagnostics.Stopwatch.StartNew();float baseYaw=yaw;
  for(int i=0;i<90;i++){yaw=baseYaw+18*Sin(i*.07f);WalkCamera();TimeTick(.016f);ReflectFloor();yield return frame;}
  clock.Stop();yaw=baseYaw;WalkCamera();
  Debug.Log("VIEW SAMPLE "+scene+" "+sw+"x"+sh+" fps "+(90000/clock.Elapsed.TotalMilliseconds).ToString("0.0")+" "+SystemInfo.graphicsDeviceName);
 }
 IEnumerator TourProof(){
  if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-summer62")){yield return null;SummerProof62();Application.Quit(0);yield break;}
  yield return null;yield return new WaitForEndOfFrame();
  yield return MeasureScene("roof");Check(d.rooftop&&!Blocked(eye),"tour rooftop");clean=true;TimeTick(.47f);TourPhoto("roof");
  Vista();Check(!Blocked(eye)&&!cityShell.gameObject.activeSelf&&Shader.GetGlobalFloat("_RoofAge")==1,"2026 lookout");RiverFrame(0);TourPhoto("roofCity");RoofVisit(true);
  Check(chorus.clip.samples>0&&tinkle.clip.samples>0&&breeze>0,"august ambience");eye=P(-.28f,7.6f,1.28f);yaw=-32;pitch=3;WalkCamera();TourPhoto("ice");TurnLetter(0);TourPhoto("letter");TurnLetter(-1);
  Check(weathered.gameObject.activeSelf&&!renewed.gameObject.activeSelf,"weathered park");
  eye=P(-2.16f,7.38f,-3.88f);yaw=-22;pitch=16;WalkCamera();TourPhoto("bench");
  eye=P(-6,7.64f,2.42f);yaw=0;pitch=5;WalkCamera();TourPhoto("tickets");
  eye=P(6.39f,7.58f,18.16f);yaw=6;pitch=4;WalkCamera();Check(!Blocked(eye)&&Blocked(P(6.74f,7,21.5f)),"photo exhibit");TourPhoto("exhibit");
  RoofVisit(true);previewDay=true;TimeTick(3);Check(wheelAngle>0&&V.Dot(gondolas[0].up,V.up)>.99f,"restored upright gondola");Check(Shader.GetGlobalFloat("_RoofAge")==0,"opening roof skyline");TourPhoto("wheel");Vista();Check(riverIndex==7,"modern rooftop after renewal");TourPhoto("roofCountry");RoofVisit(true);TurnLetter(1);TourPhoto("lastletter");TurnLetter(2);TourPhoto("epilogue");TurnLetter(-1);Check(sunMap&&sunMap.IsCreated()&&castBench[0].vertexCount>0,"sunlight and oak model");
  Check(!Blocked(eye)&&Blocked(P(-5.23f,7,-1.93f))&&Blocked(P(6.97f,7,.82f))&&Blocked(P(9.63f,7,3.63f)),"tree and ride barriers");
  void DetailShot(string label,float x,float z,float angle,float tilt){eye=P(x,7.47f,z);yaw=angle;pitch=tilt;WalkCamera();TourPhoto(label);}
  V beforeRide=eye;BoardWheel();WheelView(18);
  Check(eye.y>20&&aboard&&insideCar.gameObject.activeSelf,"red seat reaches summit");TourPhoto("summit");
  WheelView(18);StepOff();Check(V.Distance(beforeRide,eye)<.01f&&!aboard,"back at boarding point");
  DetailShot("shade",-2.14f,-3.74f,-24,18);
  DetailShot("soda",-5.86f,-.36f,-79,13);
  DetailShot("rocket",5.76f,-1.68f,26,10);
  DetailShot("auto",8.16f,1.43f,34,12);
  DetailShot("stall",-.37f,1.36f,-32,3);
  previewDay=false;TimeTick(.1f);clean=false;Check(saveFile==null&&Piled==0&&exposed.Count==0&&!stage,"isolated visit");
  BenchView();yield return MeasureScene("lounge");clean=true;Check(!Blocked(eye),"west lounge");Check(NearbyLetter()==3,"board discovered");
  foreach(int value in new[]{100,70,40,0}){wearPreview=value*.01f;Era();TourPhoto("wear"+value);}
  TourFloor(0);eye=P(-11.11f,1.49f,23.11f);yaw=14;pitch=4;WalkCamera();TourPhoto("messages");TurnLetter(3);TourPhoto("post1");TurnLetter(-1);
  eye=P(-5.31f,1.57f,-4.76f);yaw=189;pitch=3;WalkCamera();TourPhoto("street");
  eye=P(6.43f,1.51f,-1.83f);yaw=168;pitch=4;WalkCamera();TourPhoto("opening");
  Check(!firstFamilies.gameObject.activeSelf&&!visitors.gameObject.activeSelf,"empty before opening");
  previewDay=true;BeginDay();TimeTick(1.5f);eye=P(0,1.58f,-2.59f);yaw=180;pitch=4;WalkCamera();TourPhoto("crowd");
  Check(firstFamilies.gameObject.activeSelf&&visitors.gameObject.activeSelf,"opening crowds");TimeTick(3);Check(!firstFamilies.gameObject.activeSelf&&!visitors.gameObject.activeSelf,"empty restored interior");previewDay=false;Era();
  clean=false;
  for(int f=7;f>=0;f--){
   WalkEastProof(f);TourFloor(f);Check(!Blocked(eye)&&deckY==4*f,"floor "+(f+1));
   titleClock=0;TourPhoto("hall"+(f+1));pageIndex=f;album=true;TourPhoto("diary"+(f+1));album=false;
   Check(prints[f].IsCreated(),"photo "+f);
   Vista();Check(!Blocked(eye),"window "+f);clean=true;Check(riverIndex==7&&Wear61()==1,"present before repair "+f);archive61=true;Era();RiverProof(f);TourPhoto("vista"+(f+1));
   Check(Shader.GetGlobalFloat("_FestivalView")== (f==4?1:0),"festival framing "+f);
   Check(riverIndex==f&&Shader.GetGlobalTexture("_RiverView")==riverViews[f],"river panorama "+f);
   Check(cityShell.gameObject.activeSelf==(f==7),"skyline era "+f);
   archive61=false;previewDay=true;Era();Check(riverIndex==7&&Wear61()==0&&!visitors.gameObject.activeSelf,"empty present after restoration "+f);previewDay=false;Era();
   if(f==7){
    previewDay=true;Era();Check(riverIndex==7&&cityShell.gameObject.activeSelf,"renewed 8F");TourPhoto("oldVista8");
    previewDay=false;Era();eye=P(-14.12f,1.59f,24.7f);yaw=-72;pitch=2;WalkCamera();TourPhoto("cityBench");
   }
   clean=false;
   if(f>0){
    PreviewGate();Check(!CanDown&&covers[f,0].gameObject.activeSelf&&stairDoors[f].gameObject.activeSelf,"concealed "+f);
    eye=P(0,1.64f,2.84f);pitch=26;yaw=0;WalkCamera();
    if(f==7)TourPhoto("closed");
    PreviewGate();SlideDoor(.85f);if(f==7)TourPhoto("moving");SlideDoor(1);
    Check(CanDown&&!stairDoors[f].gameObject.activeSelf,"opened "+f);
    if(f==7)TourPhoto("opened");
    TourFloor(f);
   }
   eye=P(0,1.64f,0);Move(V.forward*21);
   Check(f>0?eye.z<3.5f:eye.z>20,"atrium collision "+f);
   for(int j=0;j<=30;j++){TourShot(f,j/30f);if(Blocked(eye))Check(false,"route "+f+" at "+j);}
   TourShot(f,.5f);TourPhoto("store"+(f+1));
   clean=true;
   eye=P(12.89f,1.554f,11.12f);yaw=88;pitch=1;WalkCamera();Check(!Blocked(eye),"showcase aisle "+f);TourPhoto("bay"+(f+1));
   eye=P(13.37f,1.53f,13.34f);yaw=60;pitch=9;WalkCamera();TourPhoto("close"+(f+1));
   if(f==7){eye=P(7.94f,1.64f,2.96f);yaw=-42;pitch=14;WalkCamera();TourPhoto("atrium");}
   if(f==0){eye=P(0,1.64f,16.8f);yaw=180;pitch=16;WalkCamera();TourPhoto("lobby");}
   clean=false;
   eye=P(13.42f,1.56f,14.34f);yaw=79;pitch=12;WalkCamera();TourPhoto("detail"+(f+1));
   if(f==0)continue;
   eye=P(Lift,1.64f,2);Check(Landing()==-1,"down "+f);StartRide(-1);Ride(4);
   Check(d.floor==f-1&&Landing()==1,"lower "+f);StartRide(1);Ride(4);
   Check(d.floor==f&&Landing()==-1,"return "+f);
  }
  TourFloor(7);eye=P(0,1.64f,3.43f);pitch=64;yaw=0;WalkCamera();TourPhoto("down");
  TourFloor(0);eye=P(0,1.64f,10);pitch=-83;yaw=0;WalkCamera();TourPhoto("up");
  TourFloor(7);previewDay=true;BeginDay();TimeTick(5);TourPhoto("restored");
  Check(Restored&&celebration.gameObject.activeSelf,"restored all");
  Check(!dirty&&saveFile==null,"no saves");
  Debug.Log("ARCADE TEST PASS");Application.Quit();
 }
 IEnumerator TourFilm(){
  const int frames=1080;
  mix=new float[1470*frames];var wait=new WaitForEndOfFrame();
  var bg=new float[theme.samples];theme.GetData(bg,0);for(int i=0;i<mix.Length;i++)mix[i]=bg[i%bg.Length]*d.volume*Clamp01((mix.Length-i)/44100f);
  yield return null;
  using(var writer=new BinaryWriter(File.Create(Path.Combine(Folder,"arcade.rgb")))){
   for(int i=0;i<frames;i++){
    stamp=i/30f;
    if(i<142){
     if(i==0){TourFloor(7);titleClock=3;}
     eye=P(-3,1.64f,-4.2f+6*Smooth(i/142f));yaw=12-26*Smooth(i/142f);pitch=4;WalkCamera();
    }else if(i<286){
     if(i==142){album=true;pageIndex=7;Play(sparkle,.51f);}
    }else if(i<390){
     if(i==286){album=false;TourFloor(7);PreviewGate();eye=P(0,1.64f,3.16f);pitch=38;yaw=0;WalkCamera();}
     if(i==307)PreviewGate();SlideDoor(1f/30);
    }else if(i<810){
     int j=i-390, f=6-j/70;
     if(j%70==0){TourFloor(f);titleClock=0;Play(tap,.35f);}
     if(f==5||f==2||f==1)TourShot(f,.22f+.46f*Smooth((j%70)/69f));
     else{Vista();yaw=-70-28*Smooth((j%70)/69f);WalkCamera();}
    }else if(i<973){
     if(i==810){TourFloor(0);titleClock=2;}
     eye=P(0,1.62f,1.8f-4.94f*Smooth((i-810)/154f));yaw=180;pitch=2;WalkCamera();
     if(i==842){previewDay=true;BeginDay();}
    }else{
     if(i==973){TourFloor(7);titleClock=4;}
     eye=P(-3,1.64f,-4.2f+6*Smooth((i-973)/107f));yaw=12-26*Smooth((i-973)/107f);pitch=4;WalkCamera();
    }
    TimeTick(1f/30);
    if(i%6==0)yield return wait;
    Capture();writer.Write(capture.GetRawTextureData());
    if(i%120==0)Debug.Log("FRAME "+i);
   }
  }
  using(var writer=new BinaryWriter(File.Create(Path.Combine(Folder,"arcade.f32"))))foreach(float value in mix)writer.Write(Clamp(value,-1,1));
  Debug.Log("FILM COMPLETE");Application.Quit();
 }
}
