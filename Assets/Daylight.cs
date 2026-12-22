using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class PeelStudio {
 Camera sunLens;
 Shader sunlight;
 RenderTexture sunMap;
 Mesh[] castBench;
 void OakSeat(Transform b,bool damaged){
  if(castBench==null){
   castBench=new Mesh[5];
   using(var br=new System.IO.BinaryReader(new System.IO.MemoryStream(Resources.Load<TextAsset>("OakBench").bytes))){
    for(int part=0;part<5;part++){
     int count=br.ReadInt32();var vs=new V[count];var normals=new V[count];var ids=new int[count];var uv=new Vector2[count];
     for(int i=0;i<count;i++){
      V v=vs[i]=P(br.ReadSingle(),br.ReadSingle(),br.ReadSingle());
      V n=normals[i]=P(br.ReadSingle(),br.ReadSingle(),br.ReadSingle());
      ids[i]=i;uv[i]=new Vector2(v.x*.39f+.5f,(v.y>.55f?v.y-.24f:v.z+.32f));
     }
     castBench[part]=new Mesh{vertices=vs,normals=normals,uv=uv,triangles=ids};
    }
   }
  }
  Material wood=Paint("996035",.24f,50);
  Form(b,castBench[0],wood,V.zero,V.one);
  Form(b,castBench[1],Paint("1D423D",.57f),V.zero,V.one);
  Form(b,castBench[2],brass,V.zero,V.one);
  Form(damaged?Seasonal(b,false):b,castBench[3],wood,V.zero,V.one);
  if(damaged)Form(Seasonal(b,true),castBench[4],wood,V.zero,V.one);
  Shadow(b,0,.016f,0,3.1f,1.42f);
 }
 void Glazing(Transform t,bool entry){
  Material window=Paint("FFFFFF",0,entry?58:57);
  window.mainTexture=Resources.Load<Texture2D>("DeckWindows");
  Form(t,quad,window,P(0,1.6f,-2.095f),P(5.46f,1.257f,1));
  for(int s=-1;s<=1;s+=2){
   Box(t,timber,0,1.6f+s*.649f,-2.109f,5.59f,.068f,.104f);
   Box(t,timber,s*2.76f,1.6f,-2.11f,.065f,1.29f,.104f);
   for(int j=0;j<10;j++)Box(t,timber,s*3.014f,1.68f,-1.8f+j*.4f,.035f,3.16f,.014f);
   if(entry){
    var panel=Paint("FFFFFF",0,s<0?59:60);panel.mainTexture=window.mainTexture;
    Form(t,quad,panel,P(s*.62f,1.57f,-2.289f),P(1.099f,1.23f,1));
    Box(t,brass,s*.62f,.224f,-2.292f,1.06f,.219f,.022f);
   }
  }
  for(int j=0;j<31;j++){
   float x=(j-15)*.19f;
   Box(t,Paint("493B2C"),x,.482f,-2.022f,.009f,.773f,.006f);
   for(int s=-1;s<=1;s+=2)Form(t,bead,iron27,P(x+.023f,.485f+s*.32f,-2.028f),V.one*.009f);
  }
  Box(t,iron27,0,3.24f,-2.157f,6.437f,.043f,.102f);
  Box(t,cream,0,3.414f,-2.162f,6.434f,.027f,.096f);
  for(int j=-3;j<=3;j++){
   Box(t,timber,j*.865f,1.99f,-2.133f,.857f,.034f,.039f);
   if(Abs(j)<3)Box(t,timber,j*.865f+.429f,1.607f,-2.118f,.039f,1.244f,.054f);
  }
 }
 void ClothEdge(Transform awning,Material m,int j){
  m.SetFloat("_Sides",0);
  var canvas=Grid(16,8,(u,v)=>P((j+u-.5f)*.42f,2.866f-.351f*v-.039f*Sin(v*PI)*Sin(u*PI),-1.955f-1.146f*v),true);
  Form(awning,canvas,m,V.zero,V.one);
  var hem=Grid(20,5,(u,v)=>P((j+u-.5f)*.42f,2.516f-(.145f+.095f*Pow(Max(0,Sin(PI*u)),.57f))*v,-3.102f-.027f*Sin(u*2*PI)*v));
  Form(awning,hem,m,V.zero,V.one);
 }
 void RoofLight(){
  if(!sunLens){
   Shader.SetGlobalTexture("_DeckSky",Resources.Load<Texture2D>("SummerTown"));
   Shader.SetGlobalTexture("_Surfaces",Resources.Load<Texture2D>("DeckSurfaces"));
   foreach(var t in roofRoot.GetComponentsInChildren<Transform>(true))t.gameObject.layer=11;
   roomCam.cullingMask|=1<<11;
   sunLens=Group(transform,"August sunlight").gameObject.AddComponent<Camera>();
   sunLens.enabled=false;sunLens.cullingMask=1<<11;sunLens.orthographic=true;sunLens.orthographicSize=28;
   sunLens.aspect=1;sunLens.nearClipPlane=.1f;sunLens.farClipPlane=83;
   sunLens.clearFlags=CameraClearFlags.SolidColor;sunLens.backgroundColor=new Color(90,90,90,1);
   sunMap=new RenderTexture(4096,4096,24,RenderTextureFormat.RFloat,RenderTextureReadWrite.Linear){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
   sunLens.targetTexture=sunMap;sunlight=Resources.Load<Shader>("DeckSun");
   Shader.SetGlobalTexture("_DeckMap",sunMap);
  }
  var dir=P(-.81f,1,-.46f).normalized;
  var tr=sunLens.transform;tr.position=P(0,9,10)+dir*42;tr.rotation=Quaternion.LookRotation(-dir);
  Shader.SetGlobalMatrix("_SunLocal",tr.worldToLocalMatrix);
  sunLens.RenderWithShader(sunlight,"");
 }
}
