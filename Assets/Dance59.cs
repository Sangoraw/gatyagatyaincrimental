using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using System.Collections.Generic;
public partial class PeelStudio {
 Camera bonCam59;Mesh dance59;float lastBon59=-10;
 readonly List<V> dv59=new List<V>(44000);
 readonly List<Color32> dc59=new List<Color32>(44000);
 readonly List<int> di59=new List<int>(240000);
 V[] unit59;int[] tris59;
 Color[] cloth59;
 void Summer59(){
  var root=Group(transform,"盆踊り");root.gameObject.layer=14;
  root.position=P(0,-500,0);
  bonCam59=Group(root,"夜店").gameObject.AddComponent<Camera>();
  bonCam59.enabled=false;bonCam59.cullingMask=1<<14;bonCam59.clearFlags=CameraClearFlags.SolidColor;
  bonCam59.backgroundColor=Color.clear;bonCam59.orthographic=true;bonCam59.orthographicSize=26f/6;
  bonCam59.transform.rotation=Q.Euler(9.6f,0,0);
  bonCam59.transform.localPosition=P(0,1.93f)-bonCam59.transform.forward*25;
  bonCam59.nearClipPlane=1;bonCam59.farClipPlane=45;bonCam59.allowHDR=false;
  var rt=new RenderTexture(1536,512,16,RenderTextureFormat.ARGB32){antiAliasing=2,wrapMode=TextureWrapMode.Clamp};
  bonCam59.targetTexture=rt;Shader.SetGlobalTexture("_Odori59",rt);
  dance59=new Mesh{name="八月の輪",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};dance59.MarkDynamic();
  Form(root,dance59,new Material(Resources.Load<Shader>("Yukata59")),V.zero,V.one);
  cloth59=System.Array.ConvertAll(new[]{"31375C","BF4340","DEC395","45546B","933345","E49D79","473257","A7A8A9","E6A44B","272038","E6AE80","241817","77452C","EDCB88"},C);
  var vs=new List<V>();var ix=new List<int>();
  for(int j=0;j<=5;j++)for(int k=0;k<8;k++){
   float a=k*PI/4,b=j*PI/5;
   vs.Add(P(Sin(b)*Cos(a),Cos(b),Sin(b)*Sin(a)));
   if(j==5)continue;
   int t=j*8+k,n=j*8+(k+1)%8;
   ix.AddRange(new[]{t,n,t+8,n,n+8,t+8});
  }
  unit59=vs.ToArray();tris59=ix.ToArray();
 }
 void Piece59(V pos,Q rot,V size,int shade){
  int n=dv59.Count;
  Color tint=cloth59[shade];
  foreach(V v in unit59){
   var normal=rot*v;dv59.Add(pos+rot*V.Scale(size,v));
   float l=.52f+.38f*Max(0,V.Dot(normal,P(-.45f,.74f,.48f)))+.16f*normal.y;
   Color c=tint*l;c.a=1;dc59.Add(c);
  }
  if(di59.Count<=n/unit59.Length*tris59.Length)foreach(int i in tris59)di59.Add(n+i);
 }
 void Dance59(float t){
  if(weather62!=4||Abs(t-lastBon59)<.032f)return;
  if(!bonCam59)Summer59();
  lastBon59=t;dv59.Clear();dc59.Clear();
  const int count=30;
  for(int i=0;i<count;i++){
   float beat=t*1.78f+.12f*Sin(i*19),u=beat*PI;
   float a=i*2*PI/count+.028f*(beat-.15f*Sin(2*u));
   float r=10.1f+.38f*Sin(i*41);
   V foot=P(.21f+r*Cos(a),0,r*Sin(a));
   Q rot=Q.Euler(0,-a*Rad2Deg+12*Sin(u*.5f),0);
   float h=((i%7==0?.8f:1)+.05f*Sin(i*13))*(1-.18f*Sin(a));
   V Local(float x,float y,float z)=>foot+rot*P(x,y,z)*h;
   int fabric=(i*5+i/7)%8,obi=8+i%2;
   float bob=.042f*Cos(2*u),sway=.07f*Sin(u);
   V waist=Local(sway,.89f+bob,0);
   V shoulder=Local(sway,1.33f+bob,.01f);
   V head=Local(sway,1.54f+bob,.02f);
   Piece59(foot+P(.22f,.008f,-.19f),Q.Euler(0,36,0),P(.74f,.012f,.2f),12);
   Piece59(waist+rot*V.up*.22f*h,rot,P(.218f,.386f,.155f)*h,fabric);
   Piece59(waist,rot,P(.24f,.146f,.18f)*h,obi);
   Piece59(waist-rot*V.forward*.19f*h,rot,P(.18f,.115f,.104f)*h,obi);
   Piece59(head,rot,P(.125f,.159f,.127f)*h,10);
   Piece59(head+rot*P(0,.061f,-.037f)*h,rot,P(.145f,.137f,.124f)*h,11);
   Piece59(head+rot*P(0,.135f,-.127f)*h,rot,V.one*.084f*h,11);
   Piece59(head+rot*P(-.087f,.126f,-.122f)*h,rot,V.one*.047f*h,13);
   void Segment(V x,V y,float radius,int dye){
    Piece59((x+y)*.5f,Q.FromToRotation(V.up,y-x),P(radius,(x-y).magnitude*.58f,radius)*h,dye);
   }
   float clap=Pow(Max(0,Cos(2*u)),3)*SmoothStep(0,1,Clamp01((-Cos(u*.25f)-.1f)*3));
   for(int s=-1;s<=1;s+=2){
    float stride=s*Sin(u),lift=Max(0,s*Cos(u));
    V toe=Local(.105f*s,.054f+.105f*lift,.15f*stride+.04f);
    Piece59(toe,rot,P(.071f,.054f,.141f)*h,11);
    Segment(waist+rot*P(.074f*s,.026f,0)*h,toe+V.up*.064f*h,.151f,fabric);
    V joint=shoulder+rot*P(.168f*s,0,0)*h;
    float rise=.5f+.5f*Sin(.5f*u+s*.84f);
    V wrist=shoulder+rot*V.Lerp(P(s*(.42f+.08f*Cos(u)),.68f*rise-.167f,.32f),P(.049f,.1f,.49f),clap)*h;
    V mid=(joint+wrist)*.5f+rot*P(.1f*s,-.122f,0)*h;
    Segment(joint,mid,.122f,fabric);Segment(mid,wrist,.066f,10);
    Segment(mid+V.up*.072f*h,mid-V.up*.232f*h,.118f,fabric);
    Piece59(mid+rot*P(.075f*s,-.07f,-.07f)*h,rot,V.one*.045f*h,13);
    Piece59(wrist,rot,P(.05f,.082f,.055f)*h,10);
   }
  }
  dance59.SetVertices(dv59);dance59.SetColors(dc59);
  if(dance59.subMeshCount==0||dance59.GetIndexCount(0)==0)dance59.SetTriangles(di59,0);
  dance59.RecalculateBounds();bonCam59.Render();
 }
}