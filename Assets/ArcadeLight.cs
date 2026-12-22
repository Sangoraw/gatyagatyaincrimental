using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 Camera mirrorCam;
 RenderTexture reflection;
 Material chrome,steel,coal,brass;
 void ReflectFloor(){
  if(d.rooftop){RoofLight();return;}
  if(!mirrorCam){
   mirrorCam=Group(transform,"Floor reflection").gameObject.AddComponent<Camera>();
   mirrorCam.enabled=false;
   reflection=new RenderTexture(512,288,16){useMipMap=true,autoGenerateMips=true,filterMode=FilterMode.Trilinear};
   Shader.SetGlobalTexture("_Polish",reflection);
   mirrorCam.targetTexture=reflection;mirrorCam.allowHDR=false;mirrorCam.cullingMask=1<<8;
   mirrorCam.clearFlags=CameraClearFlags.SolidColor;mirrorCam.backgroundColor=C("211D1F");
  }
  V Flip(V a)=>new V(a.x,-a.y,a.z);
  var t=roomCam.transform;
  mirrorCam.aspect=roomCam.aspect;mirrorCam.fieldOfView=roomCam.fieldOfView;
  mirrorCam.transform.SetPositionAndRotation(Flip(t.position),Q.LookRotation(Flip(t.forward),-Flip(t.up)));
  mirrorCam.ResetProjectionMatrix();
  V normal=mirrorCam.transform.InverseTransformDirection(V.up);
  V origin=mirrorCam.transform.InverseTransformPoint(V.up*.034f);
  mirrorCam.projectionMatrix=mirrorCam.CalculateObliqueMatrix(new Vector4(normal.x,normal.y,normal.z,-V.Dot(normal,origin)));
  Shader.SetGlobalMatrix("_FloorVP",mirrorCam.projectionMatrix*mirrorCam.worldToCameraMatrix);
  mirrorCam.Render();
 }
 void LateUpdate(){Finish63.Mark("late");if(!proof&&handCart)Carry(0);if(!proof&&townTracks[0])ListenToTown(Time.unscaledDeltaTime);if(!proof&&roomCam.enabled&&(menu==Page.None||menu==Page.Bingo))ReflectFloor();}
 void OnDestroy(){foreach(var image in snapshots)if(image)image.Release();if(sunMap)sunMap.Release();foreach(var photo in prints)if(photo)photo.Release();if(reflection)reflection.Release();if(backdrop)backdrop.Release();}
 void SetSurfaces(){
  Shader.SetGlobalTexture("_ArcadeRoom",Resources.Load<Texture2D>("Room"));
  chrome=Paint("E2E7E6",.96f,10);steel=Paint("80858C",.72f,10);
  coal=Paint("201F21",.24f);brass=Paint("FCBF56",.84f,10);
 }
 void Canopy(){
  var tube=Paint("FFFCE9",0,3);
  var grille=Paint("56555A",.39f);
  for(int z=-8;z<=48;z+=7){
   Box(still,coal,0,16.36f,z,64,.39f,.28f);
   for(int s=-1;s<=1;s+=2)Box(still,grille,0,16.36f+.18f*s,z,64,.04f,.56f);
   for(int x=-28;x<=28;x+=7){
    Box(still,coal,x,16.67f,z,.16f,.27f,7);
    Box(still,grille,x,15.53f,z,3.22f,.19f,.71f);
    for(int j=-1;j<=1;j+=2)Box(still,steel,x+j*1.28f,15.94f,z,.034f,.93f,.034f);
    Box(still,coal,x,15.43f,z,3.12f,.07f,.64f);
    for(int j=-1;j<=1;j++)Box(still,tube,x,15.38f,z+j*.20f,3,.066f,.108f);
    var halo=Form(still,quad,Paint("FFF6DA",0,4,.15f),P(x,15.32f,z),P(6,2.3f,1));
    halo.localEulerAngles=P(-90,0);
   }
  }
  for(int x=-24;x<=24;x+=12){
   Box(still,steel,x+1.78f,16.3f,20,1.04f,.58f,64);
   for(int j=0;j<20;j++)Box(still,coal,x+1.78f,16.3f,-11+j*3.25f,1.08f,.64f,.046f);
  }
 }
 void Fastener(Transform p,float x,float y,float z){
  Cyl(p,chrome,x,y,z,.018f,.009f,true);
  Box(p,coal,x,y,z-.005f,.024f,.004f,.002f).localEulerAngles=P(0,0,17);
 }
 void DetailStation(){
  for(int s=-1;s<=1;s+=2){
   Box(still,coal,.67f+s*1.42f,.063f,.6f,.21f,.11f,1.08f);
   Box(still,chrome,.67f+s*1.47f,.43f,-.015f,.038f,.66f,.046f);
   for(int k=0;k<5;k++)Box(still,coal,.67f+s*1.22f,.23f+k*.044f,-.014f,.25f,.019f,.019f);
   for(int j=0;j<2;j++)Fastener(still,.67f+s*1.35f,.12f+j*.53f,-.026f);
   for(int k=0;k<8;k++)Ball(still,Paint("FBCA67",.75f,9),.68f+s*(.097f+k*.185f),3.09f,1.105f,.032f);
  }
  Box(still,chrome,.67f,.781f,-.052f,3.09f,.028f,.032f);
  Box(still,chrome,.67f,.085f,-.01f,2.97f,.021f,.023f);
  for(int j=0;j<12;j++){
   float a=PI*j/6;
   Cyl(still,steel,DeskX+.449f*Sin(a),.911f,.44f+.449f*Cos(a),.009f,.004f);
  }
 }
}
