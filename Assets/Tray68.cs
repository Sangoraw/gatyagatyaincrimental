using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// The counter tray is the player's own: threadbare on the 8th floor, and with every floor that gets its lights back it gains something.
//  0 worn felt, dull paint | 1 new felt, red and gold | 2 bulbs along the front | 3 bulbs on the other three sides | 4 the crest of the shop on the felt
//  5 two pinwheels | 6 a string of flags | 7 the small red wheel | 8 (all floors lit) golden felt border
// A capsule that bursts lights every bulb; in a time service they run round.
public partial class PeelStudio {
 const int TrayParts68=8;
 readonly Transform[] trayPart68=new Transform[TrayParts68+1];
 readonly List<MeshRenderer> trayEdge68=new List<MeshRenderer>(),trayLine68=new List<MeshRenderer>();
 MeshRenderer felt68;Material bulbOn68,bulbOff68;readonly Material[] feltMat68=new Material[4];
 struct Bulb68{public MeshRenderer glass;public Transform halo;public int row;public float at;}
 readonly List<Bulb68> bulb68=new List<Bulb68>();
 readonly List<Transform> spin68=new List<Transform>();Transform wheel68;readonly List<Transform> car68=new List<Transform>();
 int trayLevel68=-1;float trayLit68,trayRun68,traySay68;
 static readonly string[] trayWords68={"","開封台の布が、新しくなった","開封台に、電球がともった","電球が、ぐるりと一周した","布に、八花の紋が戻った","風車が、回りはじめた","小さな旗が、並んだ","小さな観覧車が、動きはじめた","布に、金の縁取りが戻った"};
 void Tray68Hud(){if(traySay68<=0||rush67||trayLevel68<1)return;float a=Smooth(traySay68/.35f)*Smooth((3.4f-traySay68)/.3f);Pad(W/2-190,70,380,38,"8E2A1E",.94f*a,8);if(a>.6f)Txt(trayWords68[trayLevel68],W/2-190,70,380,38,18,"FFE9A8",true);}
 int TrayLevel68=>Clamp(7-d.bottom,0,TrayParts68);
 // kind 0 worn, 1 new, 2 with the crest, 3 with the crest and a golden border
 Texture2D Felt68(int kind){
  const int w=1024,h=512;var t=new Texture2D(w,h,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp,anisoLevel=8};var px=new Color32[w*h];
  float H(int x,int y){uint n=unchecked((uint)(x*374761393+y*668265263));n=unchecked((n^(n>>13))*1274126177u);return ((n^(n>>16))&1023)/1023f;}
  float N(float x,float y){int a=FloorToInt(x),b=FloorToInt(y);float u=x-a,v=y-b;u=u*u*(3-2*u);v=v*v*(3-2*v);return Lerp(Lerp(H(a,b),H(a+1,b),u),Lerp(H(a,b+1),H(a+1,b+1),u),v);}
  Color felt=C("23705F"),gold=C("E2AE48"),old=C("5E6B57"),bare=C("8F7F62"),stain=C("3E3222"),cloth=C("7C4A3A"),thread=C("E8DCC0");
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){
   float u=(x+.5f)/w*2-1,v=((y+.5f)/h*2-1)*.52f;                          // about metres: the tray is twice as wide as deep
   float fine=.90f+.13f*H(x,y)+.07f*N(x*.35f,y*.08f);Color c;
   if(kind==0){
    float rub=N(x*.012f,y*.02f)*.6f+N(x*.05f,y*.05f)*.4f,mid=Exp(-(u*u*1.6f+v*v*5));
    c=Color.Lerp(felt*.86f,old,.45f+.5f*rub);c=Color.Lerp(c,bare,Smooth((rub*.6f+mid*.62f-.66f)/.16f)*(.55f+.45f*H(x/2,y)));
    float ring=Abs(Sqrt((u+.55f)*(u+.55f)+(v-.16f)*(v-.16f))-.115f);c=Color.Lerp(c,stain,.5f*Smooth((.012f-ring)/.008f)*(.4f+.6f*N(x*.03f,y*.03f)));
    c=Color.Lerp(c,stain,.42f*Smooth((N(x*.006f+7,y*.011f+3)-.62f)/.16f));
    float a=u-.52f,b=v+.10f,pu=a*.97f+b*.24f,pv=-a*.24f+b*.97f;           // a patch that somebody has sewn on
    if(Abs(pu)<.17f&&Abs(pv)<.12f){c=cloth*(.86f+.2f*N(pu*160,pv*160));if((int)((pu+9)*46)%4==0||(int)((pv+9)*46)%4==0)c*=.86f;}
    float seam=Max(Abs(pu)-.155f,Abs(pv)-.105f);if(Abs(seam)<.004f&&((int)((pu+pv+9)*58)&1)==0)c=thread;
    if(Abs(v-.02f-.03f*Sin(u*5))<.0022f&&u>-.75f&&u<-.2f)c=bare*1.1f;
   }else{
    c=felt;float edge=Min(1-Abs(u),.52f-Abs(v));
    if(kind>1){
     float r=Sqrt(u*u+(v+.13f)*(v+.13f)),an=Atan2(v+.13f,u),petal=.135f+.085f*Abs(Cos(an*4));float line=0;   // eight petals
     line=Max(line,Smooth((.015f-Abs(r-petal))/.005f));line=Max(line,Smooth((.013f-Abs(r-.058f))/.005f));line=Max(line,Smooth((.012f-Abs(r-.275f))/.005f));if(r<.026f)line=1;
     line=Max(line,Smooth((.007f-Abs(edge-.055f))/.003f));
     if(kind>2){line=Max(line,Smooth((.016f-Abs(edge-.028f))/.004f));float scal=Abs(edge-.082f-.014f*Abs(Sin(Abs(v)>.52f*Abs(u)?u*26:v*26)));line=Max(line,Smooth((.005f-scal)/.003f));}
     c=Color.Lerp(c,gold,.95f*line);
    }
   }
   c*=fine;c.a=1;px[y*w+x]=c;
  }
  t.SetPixels32(px);t.Apply();return t;
 }
 void MakeTray68(){
  float mid=(TrayBack+TrayFront)*.5f,deep=TrayBack-TrayFront;
  var m=new Mesh();m.SetVertices(new[]{P(-TrayX,0,TrayFront),P(TrayX,0,TrayFront),P(TrayX,0,TrayBack),P(-TrayX,0,TrayBack)});m.SetUVs(0,new[]{new Vector2(0,0),new Vector2(1,0),new Vector2(1,.83f),new Vector2(0,.83f)});m.SetTriangles(new[]{0,2,1,0,3,2},0);m.RecalculateNormals();m.RecalculateBounds();
  for(int k=0;k<4;k++){feltMat68[k]=new Material(Paint("FFFFFF",.05f,8));feltMat68[k].SetTexture("_MainTex",Felt68(k));}
  bulbOn68=Paint("FFE9AE",0,3);bulbOff68=Paint("E3CFA0",.45f);
  felt68=Form(tray63,m,feltMat68[0],P(0,TrayY-.0135f,0),V.one,"Felt").GetComponent<MeshRenderer>();
  for(int i=2;i<=TrayParts68;i++)trayPart68[i]=Group(tray63,"Tray gain "+i);
  var brass=Paint("D9A03C",.92f);
  void Bulb(int part,V at,int row,float where){var g=trayPart68[part];Cyl(g,brass,at.x,at.y-.012f,at.z,.026f,.018f);var b=Ball(g,Paint("C79A55",.9f),at.x,at.y+.022f,at.z,.036f);var h=Form(g,quad,new Material(Paint("FFC966",0,4,.85f)),at+V.up*.025f,V.one*.17f,"Glow");bulb68.Add(new Bulb68{glass=b.GetComponent<MeshRenderer>(),halo=h,row=row,at=where});}
  for(int i=0;i<16;i++)Bulb(2,P(-TrayX+.02f+i*(2*TrayX-.04f)/15,TrayY+.072f,TrayFront-.03f),0,i);
  for(int i=0;i<15;i++)Bulb(3,P(TrayX-.05f-i*(2*TrayX-.1f)/14,TrayY+.125f,TrayBack+.03f),1,24+i);
  for(int i=0;i<8;i++){float z=TrayBack-.17f-i*.205f;Bulb(3,P(-TrayX-.05f,TrayY+.125f,z),1,39+i);Bulb(3,P(TrayX+.05f,TrayY+.125f,z),1,23-i);}
  // two pinwheels on the back corners
  string[] vane={"D8402F","F3C43C","2F9C86","F4EAD2"};
  for(int s=-1;s<=1;s+=2){var p=Group(trayPart68[5],"Pinwheel",P(s*(TrayX+.05f),TrayY+.10f,TrayBack+.05f));Cyl(p,Paint("F4EAD2",.3f),0,.46f,0,.013f,.92f);var hub=Group(p,"Hub",P(0,.94f,-.03f));hub.localScale=V.one*1.35f;spin68.Add(hub);
   for(int k=0;k<4;k++){var leaf=new Mesh();float a=k*PI/2;V D(float r,float q)=>P(r*Cos(a+q),r*Sin(a+q),0);leaf.SetVertices(new[]{V.zero,D(.17f,.0f)-V.forward*.03f,D(.155f,.72f)});leaf.SetTriangles(new[]{0,2,1},0);leaf.RecalculateNormals();leaf.RecalculateBounds();Form(hub,leaf,Paint(vane[k],.3f),V.zero,V.one,"Vane");}
   Ball(hub,brass,0,0,-.02f,.022f);}
  // a string of flags along the back
  {var g=trayPart68[6];V Line(float u)=>P(Lerp(-TrayX,TrayX,u),TrayY+1.34f-.20f*4*u*(1-u),TrayBack+.10f);var cord=Paint("F0E4C4",.2f);
   for(int i=0;i<24;i++)Rod68(g,cord,Line(i/24f),Line((i+1)/24f),.005f);
   for(int i=0;i<15;i++){V a=Line((i+.12f)/15),b=Line((i+.88f)/15);var f=new Mesh();f.SetVertices(new[]{a,b,(a+b)*.5f+P(0,-.145f,.0f)});f.SetTriangles(new[]{0,1,2},0);f.RecalculateNormals();f.RecalculateBounds();Form(g,f,Paint(new[]{"D8402F","F3C43C","2F9C86","4B76A8","E58AA6"}[i%5],.2f),V.zero,V.one,"Flag");}
   for(int s=-1;s<=1;s+=2)Cyl(g,brass,s*TrayX,TrayY+.72f,TrayBack+.10f,.012f,1.26f);}
  // the small red wheel
  {var g=Group(trayPart68[7],"Small wheel",P(.60f,TrayY+.10f,TrayBack+.30f));g.localScale=V.one*1.62f;var red=Paint("CF3A2C",.55f);for(int s=-1;s<=1;s+=2)for(int z=-1;z<=1;z+=2)Rod68(g,red,P(s*.20f,0,z*.07f),P(0,.44f,z*.05f),.013f);Box(g,red,0,0,0,.52f,.035f,.22f);
   wheel68=Group(g,"Turning",P(0,.44f,0));for(int z=-1;z<=1;z+=2){for(int k=0;k<20;k++){float a=k*PI/10,b=(k+1)*PI/10;Rod68(wheel68,red,P(.33f*Cos(a),.33f*Sin(a),z*.045f),P(.33f*Cos(b),.33f*Sin(b),z*.045f),.010f);}for(int k=0;k<8;k++){float a=k*PI/4;Rod68(wheel68,Paint("F4EAD2",.4f),P(0,0,z*.045f),P(.33f*Cos(a),.33f*Sin(a),z*.045f),.006f);}}
   Ball(wheel68,brass,0,0,-.06f,.035f);string[] cars={"D8402F","F3C43C","2F9C86","F4EAD2"};
   for(int k=0;k<8;k++){float a=k*PI/4+PI/8;var c=Group(wheel68,"Car",P(.33f*Cos(a),.33f*Sin(a),0));car68.Add(c);Round(c,Paint(cars[k%4],.45f),0,-.045f,0,.085f,.07f,.075f,.02f);}}
 }
 void Rod68(Transform p,Material m,V a,V b,float r){var t=Form(p,drum,m,(a+b)*.5f,P(2*r,(b-a).magnitude*.5f,2*r),"Rod");t.localRotation=Quaternion.FromToRotation(V.up,(b-a).normalized);}
 void TrayDress68(){
  int n=TrayLevel68;if(n==trayLevel68)return;traySay68=trayLevel68>=0&&n==trayLevel68+1&&!proof?3.4f:0;trayLevel68=n;
  felt68.sharedMaterial=feltMat68[n==0?0:n<4?1:n<8?2:3];
  foreach(var r in trayEdge68)r.sharedMaterial=n==0?Paint("74402F",.14f):Paint("9C2A1E",.6f);
  foreach(var r in trayLine68)r.sharedMaterial=n==0?Paint("8A744A",.22f):n<6?Paint("E0A63A",.9f):Paint("FFC94E",1);
  for(int i=2;i<=TrayParts68;i++)trayPart68[i].gameObject.SetActive(n>=i);
 }
 void TrayTick68(float dt){
  TrayDress68();traySay68=Max(0,traySay68-dt);if(trayLevel68<2)return;
  trayRun68+=dt*(rush67?26:goldAge63<1.6f?20:4.2f);trayLit68=gainAge63<.10f&&!d.calm63?1:Max(0,trayLit68-dt*2.6f);
  foreach(var b in bulb68){if(b.row==1&&trayLevel68<3)break;float where=b.at;
   bool on=trayLit68>.35f||(rush67?((int)(where+trayRun68)%4)<2:((int)(where*1f+trayRun68)%3)==0);
   b.glass.sharedMaterial=on?bulbOn68:bulbOff68;b.halo.gameObject.SetActive(on);
   if(on){float s=.20f+.16f*trayLit68;b.halo.localScale=V.one*s;b.halo.localRotation=Quaternion.LookRotation(b.halo.position-cam.transform.position,V.up);}}
  if(trayLevel68>4){float w=70+520*trayLit68+(rush67?420:0);for(int i=0;i<spin68.Count;i++)spin68[i].Rotate(0,0,(i==0?1:-1)*w*dt,Space.Self);}
  if(trayLevel68>6){wheel68.Rotate(0,0,-(14+(rush67?50:0)+40*trayLit68)*dt,Space.Self);foreach(var c in car68)c.rotation=wheel68.parent.rotation;}
 }
}
