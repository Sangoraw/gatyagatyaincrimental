using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// The twelve things people left in the capsules, made as things rather than as boxes and balls.
public partial class PeelStudio {
 // ---- small tools: a shape turned on a wheel, a sheet cut to an outline, a bent wire, folded paper
 // profile: x = radius, y = height, from the bottom up; ribs>0 presses flutes into it
 Mesh Turn63(Vector2[] line,int seg=40,int ribs=0,float deep=0,float from=-99,float to=99){
  var vs=new List<V>();var ns=new List<V>();var us=new List<Vector2>();var ts=new List<int>();
  V At(int k,int i){float a=i*2*PI/seg,r=line[k].x;if(ribs>0&&line[k].y>from&&line[k].y<to)r*=1+deep*Abs(Cos(a*ribs*.5f))-deep*.5f;return P(r*Sin(a),line[k].y,r*Cos(a));}
  for(int k=0;k<line.Length-1;k++)for(int i=0;i<seg;i++){
   V a=At(k,i),b=At(k,i+1),c=At(k+1,i+1),d2=At(k+1,i);if((a-d2).sqrMagnitude<1e-8f)continue;
   // each band is smooth round the wheel; bands that bend sharply keep their edge
   V N(int kk,int ii){V n=V.zero;for(int s=-1;s<=0;s++){int q=kk+s;if(q<0||q>=line.Length-1)continue;Vector2 e=line[q+1]-line[q],mine=line[k+1]-line[k];if(e.sqrMagnitude<1e-8f)continue;if(q!=k&&Vector2.Dot(e.normalized,mine.normalized)<.72f)continue;V p0=At(q,ii-1),p1=At(q,ii+1),up=At(q+1,ii)-At(q,ii);V t=(p1-p0).sqrMagnitude>1e-9f?p1-p0:At(q+1,ii+1)-At(q+1,ii-1);n+=V.Cross(t,up).normalized;}return n.sqrMagnitude<1e-8f?V.up:n.normalized;}
   int o=vs.Count;vs.Add(a);vs.Add(b);vs.Add(c);vs.Add(d2);ns.Add(N(k,i));ns.Add(N(k,i+1));ns.Add(N(k+1,i+1));ns.Add(N(k+1,i));for(int j=0;j<4;j++)us.Add(new Vector2((i+(j==1||j==2?1:0))/(float)seg,line[k+(j>1?1:0)].y));
   ts.AddRange(new[]{o,o+1,o+2,o,o+2,o+3});}
  return Done63(vs,ns,us,ts);
 }
 Mesh Done63(List<V> vs,List<V> ns,List<Vector2> us,List<int> ts){
  // make every face look the way its normal does
  for(int i=0;i<ts.Count;i+=3){V n=V.Cross(vs[ts[i+1]]-vs[ts[i]],vs[ts[i+2]]-vs[ts[i]]);if(V.Dot(n,ns[ts[i]]+ns[ts[i+1]]+ns[ts[i+2]])<0){int t=ts[i+1];ts[i+1]=ts[i+2];ts[i+2]=t;}}
  var m=new Mesh{name="Keepsake"};m.SetVertices(vs);m.SetNormals(ns);m.SetUVs(0,us);m.SetUVs(1,new Vector2[vs.Count]);var white=new Color[vs.Count];System.Array.Fill(white,Color.white);m.SetColors(white);m.SetTriangles(ts,0);m.RecalculateBounds();return m;
 }
 // a sheet with a rounded edge; the outline goes round once and can be seen whole from the middle point
 Mesh Cut63(Vector2[] o,float thick,float round,Vector2 mid=default){
  var vs=new List<V>();var ns=new List<V>();var us=new List<Vector2>();var ts=new List<int>();int n=o.Length;float h=thick*.5f;round=Min(round,h);
  Vector2 Out(int i){Vector2 a=(o[(i+1)%n]-o[(i+n-1)%n]).normalized;Vector2 r=new Vector2(a.y,-a.x);return Vector2.Dot(r,o[i]-mid)<0?-r:r;}
  for(int s=-1;s<=1;s+=2){int c=vs.Count;vs.Add(P(mid.x,mid.y,h*s));ns.Add(V.forward*s);us.Add(new Vector2(.5f,.5f));for(int i=0;i<n;i++){Vector2 q=o[i]-Out(i)*round;vs.Add(P(q.x,q.y,h*s));ns.Add(V.forward*s);us.Add(q+Vector2.one*.5f);}for(int i=0;i<n;i++)ts.AddRange(new[]{c,c+1+i,c+1+(i+1)%n});}
  float[] zs={-h,-h+round,h-round,h};for(int k=0;k<3;k++){if(zs[k+1]-zs[k]<1e-5f)continue;for(int i=0;i<n;i++){int j=(i+1)%n;int c=vs.Count;for(int m=0;m<4;m++){int id=m==0||m==3?i:j,z=m<2?k:k+1;Vector2 r=Out(id),q=o[id]-r*(z==0||z==3?round:0);vs.Add(P(q.x,q.y,zs[z]));ns.Add((P(r.x,r.y,0)+V.forward*(k==0?-.8f:k==2?.8f:0)).normalized);us.Add(Vector2.one*.5f);}ts.AddRange(new[]{c,c+1,c+2,c,c+2,c+3});}}
  return Done63(vs,ns,us,ts);
 }
 Mesh Wire63(V[] path,float[] thick,int seg=10){
  var vs=new List<V>();var ns=new List<V>();var us=new List<Vector2>();var ts=new List<int>();V side=V.zero;
  for(int k=0;k<path.Length;k++){V dir=(path[Min(k+1,path.Length-1)]-path[Max(k-1,0)]).normalized;if(k==0)side=Abs(dir.z)<.9f?V.Cross(dir,V.forward).normalized:V.right;side=(side-dir*V.Dot(side,dir)).normalized;V up=V.Cross(dir,side);for(int i=0;i<=seg;i++){float a=i*2*PI/seg;V n=side*Cos(a)+up*Sin(a);vs.Add(path[k]+n*thick[Min(k,thick.Length-1)]);ns.Add(n);us.Add(new Vector2(i/(float)seg,k));}}
  for(int k=0;k<path.Length-1;k++)for(int i=0;i<seg;i++){int a=k*(seg+1)+i;ts.AddRange(new[]{a,a+1,a+seg+2,a,a+seg+2,a+seg+1});}
  return Done63(vs,ns,us,ts);
 }
 // folded paper: flat faces that can be seen from both sides
 Mesh Fold63(params V[] tri){
  var vs=new List<V>();var ns=new List<V>();var us=new List<Vector2>();var ts=new List<int>();
  for(int i=0;i<tri.Length;i+=3){V n=V.Cross(tri[i+1]-tri[i],tri[i+2]-tri[i]).normalized;for(int s=-1;s<=1;s+=2)for(int j=0;j<3;j++){ts.Add(vs.Count);vs.Add(tri[i+j]+n*s*.004f);ns.Add(n*s);us.Add(new Vector2(j*.5f,j%2));}}
  return Done63(vs,ns,us,ts);
 }
 // a thin skin over a grid, seen from both sides
 Mesh Skin63(int nu,int nv,System.Func<float,float,V> at,float thick=.012f){
  var vs=new List<V>();var ns=new List<V>();var us=new List<Vector2>();var ts=new List<int>();
  for(int s=-1;s<=1;s+=2){int o=vs.Count;for(int j=0;j<=nv;j++)for(int i=0;i<=nu;i++){float u=i/(float)nu,v=j/(float)nv,e=.012f;V p=at(u,v),n=V.Cross(at(Min(1,u+e),v)-at(Max(0,u-e),v),at(u,Min(1,v+e))-at(u,Max(0,v-e)));n=n.sqrMagnitude<1e-10f?V.forward:n.normalized;vs.Add(p+n*s*thick*.5f);ns.Add(n*s);us.Add(new Vector2(u,v));}
   for(int j=0;j<nv;j++)for(int i=0;i<nu;i++){int a=o+j*(nu+1)+i;ts.AddRange(new[]{a,a+1,a+nu+2,a,a+nu+2,a+nu+1});}}
  return Done63(vs,ns,us,ts);
 }
 static Vector2[] Pts63(params float[] f){var r=new Vector2[f.Length/2];for(int i=0;i<r.Length;i++)r[i]=new Vector2(f[2*i],f[2*i+1]);return r;}
 static Vector2[] RoundRect63(float w,float h,float r,int k=6){var l=new List<Vector2>();for(int c=0;c<4;c++){float cx=(c==0||c==3?1:-1)*(w/2-r),cy=(c<2?1:-1)*(h/2-r);for(int i=0;i<=k;i++){float a=(c+i/(float)k)*PI/2;l.Add(new Vector2(cx+r*Cos(a),cy+r*Sin(a)));}}return l.ToArray();}
 // paper torn along the right side
 static Vector2[] Ticket63(float w,float h,int seed,bool torn){var l=new List<Vector2>();float x=w/2,y=h/2;l.Add(new Vector2(-x,-y));
  if(torn)for(int i=0;i<=14;i++){float t=i/14f,q=((i*37+seed*13)%11)/11f-.5f;l.Add(new Vector2(x+.035f*q+.03f*Sin(t*5+seed),-y+h*t));}else{l.Add(new Vector2(x,-y));l.Add(new Vector2(x,y));}
  l.Add(new Vector2(-x,y));for(int i=5;i>=1;i--){float cy=-y+h*i/6f,r=h*.042f;l.Add(new Vector2(-x,cy+r));l.Add(new Vector2(-x+r,cy+r*.5f));l.Add(new Vector2(-x+r,cy-r*.5f));l.Add(new Vector2(-x,cy-r));}return l.ToArray();}
 readonly Dictionary<int,Mesh> itemMesh63=new Dictionary<int,Mesh>();
 Transform Part63(Transform g,int key,System.Func<Mesh> make,Material m,V at=default,V turn=default,float size=1){if(!itemMesh63.TryGetValue(key,out var mesh))itemMesh63[key]=mesh=make();var t=Form(g,mesh,m,at,V.one*size);t.localEulerAngles=turn;return t;}

 Transform MakeItem63(Transform p,int id){
  var g=Group(p,itemName63[id]);
  Material red=Paint("D8362A",.4f),cream=Paint("FFF6E0",.3f),wood=Paint("C79A5B",.25f),gold=Paint("E0A63A",.95f),silver=Paint("CFD6D8",.95f),paper=Paint("F4DFAE",.12f),dark=Paint("6B3A2A",.2f),green=Paint("5F8F3E",.35f);
  switch(id){
   case 0:for(int k=0;k<2;k++){ // two halves of a ticket for the big wheel
     var t=Group(g,"ticket",P(.07f-.12f*k,.13f-.27f*k,.05f*k));t.localEulerAngles=P(0,k*7,8-17*k);int s=k;
     Part63(t,100+k,()=>Cut63(Ticket63(.92f,.44f,3+4*s,true),.022f,.006f),paper);
     Part63(t,102+k,()=>Cut63(RoundRect63(.17f,.36f,.02f),.008f,.003f),red,P(-.32f,0,-.014f));
     Word(t,"大\n人",P(-.32f,0,-.024f),.105f,"FFF6D9");Word(t,"観 覧 車",P(.10f,.10f,-.018f),.112f,"A3261C");Word(t,"八花百貨店 屋上",P(.10f,-.02f,-.018f),.066f,"6B3A2A");Word(t,k==0?"1 枚　300 円":"No. 08310",P(.10f,-.12f,-.018f),.066f,"6B3A2A");}
    break;
   case 1:{ // the silver has gone cloudy, the rim is worn bright
     var t=Group(g,"coin");t.localEulerAngles=P(-90,0,0);Material dull=Paint("AEB6B4",.62f),worn=Paint("E6ECEC",1);
     Part63(t,110,()=>Turn63(Pts63(0,-.035f,.30f,-.035f,.315f,-.05f,.365f,-.05f,.38f,-.036f,.38f,.036f,.365f,.05f,.315f,.05f,.30f,.035f,0,.035f),72),dull);
     Part63(t,111,()=>Turn63(Pts63(.312f,.049f,.340f,.056f,.367f,.049f),72),worn);Part63(t,112,()=>Turn63(Pts63(.381f,-.03f,.386f,0,.381f,.03f),120,60,.012f),worn);
     Part63(g,113,()=>{var o=new Vector2[8*6];for(int i=0;i<48;i++){float a=i*2*PI/48;o[i]=new Vector2(Sin(a),Cos(a))*(.17f+.055f*Cos(8*a));}return Cut63(o,.03f,.014f);},worn,P(0,0,-.04f));
     Part63(g,114,()=>Turn63(Pts63(0,.02f,.05f,.016f,.066f,0),24),dull,P(0,0,-.052f),P(-90,0,0));
     for(int i=0;i<16;i++)Ball(g,dull,.265f*Sin(i*PI/8),.265f*Cos(i*PI/8),-.036f,.012f);}break;
   case 2:{ // a cork from the shooting stall
     Material cork=Paint("D2A266",.12f),end=Paint("E2BB84",.1f),pit=Paint("7A4C26",.1f);g.localEulerAngles=P(-16,0,24);
     Part63(g,120,()=>Turn63(Pts63(0,-.29f,.165f,-.29f,.19f,-.278f,.2f,-.25f,.222f,.0f,.246f,.25f,.24f,.28f,.215f,.294f,0,.294f),40),cork);
     Part63(g,121,()=>Turn63(Pts63(0,.297f,.2f,.297f,.214f,.294f),40),end);
     for(int i=0;i<26;i++){float a=i*2.39996f,y=-.24f+.48f*((i*7)%26)/26f,r=.222f+.046f*y*2*.5f-.004f;var b=Ball(g,pit,r*Sin(a),y,r*Cos(a),.022f,.010f+.008f*(i%3),.012f);b.localEulerAngles=P(0,a*Rad2Deg,0);}
     for(int i=0;i<9;i++)Ball(g,pit,.16f*Sqrt(i/9f)*Sin(i*2.4f),.297f,.16f*Sqrt(i/9f)*Cos(i*2.4f),.016f,.004f,.011f);}break;
   case 3:{ // a small key with a clover head
     g.localEulerAngles=P(0,0,-22);Material old=Paint("B9822C",.9f);
     for(int i=0;i<3;i++){float a=(i-1)*2*PI/3;Hoop(g,gold,P(.115f*Sin(a),.29f+.115f*Cos(a),0),.082f,.027f);}Hoop(g,old,P(0,.29f,0),.05f,.018f);
     Part63(g,130,()=>Turn63(Pts63(0,-.42f,.03f,-.41f,.036f,-.39f,.036f,.03f,.058f,.045f,.062f,.065f,.05f,.085f,.036f,.095f,.05f,.115f,.045f,.14f,.03f,.17f,0,.18f),20),gold);
     Part63(g,131,()=>Cut63(Pts63(0,-.40f,.20f,-.40f,.20f,-.345f,.135f,-.345f,.135f,-.31f,.20f,-.31f,.20f,-.235f,.10f,-.235f,.10f,-.205f,.155f,-.205f,.155f,-.16f,0,-.16f),.045f,.012f,new Vector2(.05f,-.29f)),gold);}break;
   case 4:{ // glass outside, a ribbon of colour twisted inside
     string[] tone={"E8472F","F7F1DC","1E8FA6"};
     for(int i=0;i<3;i++){int s=i;Part63(g,140+i,()=>Skin63(6,30,(u,v)=>{float y=(v-.5f)*.56f,w=.23f*Sqrt(Max(.001f,1-Pow(v*2-1,2)*.96f)),a=v*4.6f+s*2*PI/3;return P(Sin(a)*w*u,y,Cos(a)*w*u);},.022f),Paint(tone[i],.8f),default,P(0,0,24));}
     for(int i=0;i<7;i++)Ball(g,Paint("FFFFFF",.9f),.2f*Sin(i*2.2f),.05f*i-.16f,.16f*Cos(i*2.2f),.008f+.005f*(i%3));
     Ball(g,Paint("9FE0EC",1,0,.42f),0,0,0,.335f);Ball(g,Paint("FFFFFF",1,4,.75f),-.12f,.15f,-.29f,.10f,.07f,.01f);}break;
   case 5:{ // the tag of a child who got lost
     Part63(g,150,()=>Cut63(RoundRect63(.8f,.54f,.12f),.07f,.03f),red,P(0,-.07f,0));Part63(g,151,()=>Cut63(RoundRect63(.70f,.32f,.05f),.02f,.008f),cream,P(0,-.12f,-.036f));
     Word(g,"ま い ご 札",P(0,.105f,-.045f),.10f,"FFF6D9");Word(g,"なまえ",P(-.235f,-.045f,-.055f),.06f,"B3261C");Word(g,"なきむしです",P(.02f,-.175f,-.055f),.088f,"3E3A5A");
     Box(g,Paint("D9C7A0",.1f),.09f,-.075f,-.047f,.40f,.006f,.002f);
     Hoop(g,silver,P(0,.225f,0),.05f,.016f);for(int i=0;i<15;i++){float a=(i-7)*.36f;Ball(g,silver,.19f*Sin(a),.44f+.17f*Cos(a+PI)*-1-.03f,.02f*Sin(i*2),.021f);}}break;
   case 6:{ // still standing in its hill of rice
     Material rice=Paint("E98A3C",.3f);
     Part63(g,160,()=>Turn63(Pts63(0,-.42f,.33f,-.42f,.355f,-.39f,.35f,-.33f,.315f,-.24f,.24f,-.165f,.13f,-.125f,0,-.115f),36),rice);
     Material pale=Paint("F6B565",.35f),pea=Paint("6FA24A",.4f),deep=Paint("D9752B",.3f);var hill=Pts63(0,-.115f,.13f,-.125f,.24f,-.165f,.315f,-.24f,.35f,-.33f,.355f,-.39f);
     for(int i=0;i<150;i++){float a=i*2.39996f,q=Sqrt((i+.5f)/150f)*4.9f;int s=(int)q;Vector2 at=Vector2.Lerp(hill[s],hill[s+1],q-s);var b=Ball(g,i%17==3?pea:i%19==7?red:i%3==0?pale:i%3==1?rice:deep,at.x*Sin(a),at.y,at.x*Cos(a),.036f,.017f,.017f);b.localEulerAngles=P(i*47%180,i*71%360,i*29%180);}
     Part63(g,161,()=>Turn63(Pts63(0,-.3f,.012f,-.24f,.014f,.47f,.03f,.48f,.034f,.505f,.02f,.53f,0,.535f),14),wood);
     float Wave(float x,float y)=>.045f*Sin(x*9.5f+1.0f)*x*1.9f+.012f*Sin(y*8);V Cloth(float x,float y)=>P(.012f+x,.13f+y-.05f*x*x,Wave(x,y));
     Part63(g,162,()=>Skin63(26,8,(u,v)=>Cloth(u*.56f,v*.33f),.012f),cream);
     Part63(g,163,()=>Skin63(20,20,(u,v)=>{float a=u*2-1,b=v*2-1;return Cloth(.28f+.092f*a*Sqrt(1-b*b*.5f),.165f+.092f*b*Sqrt(1-a*a*.5f));},.022f),red);}break;
   case 7:{ // a child's spoon with a little flower pressed in the handle
     g.localEulerAngles=P(-12,18,28);
     float Half(float t)=>t<.36f?.165f*Pow(Max(0,Sin(PI*Clamp01(t/.36f+.0f)*.93f)),.62f)*(1-.12f*t/.36f):Lerp(.030f,.062f,Smooth((t-.45f)/.5f))*(t>.955f?Sqrt(Max(0,1-Pow((t-.955f)/.045f,2))):1);
     Part63(g,170,()=>Skin63(14,70,(u,v)=>{float w=v<.36f?Max(.03f*Smooth((v-.2f)/.16f),Half(v)):Half(v),x=(u*2-1),y=.46f-v*.96f,bowl=v<.37f?Sin(PI*Clamp01(v/.37f)):0;return P(x*w,y,-.055f*Sin(v*PI)+.12f*bowl*(1-x*x)+(v>.34f?.012f*x*x:0));},.022f),Paint("A9B0B4",.55f));
     for(int i=0;i<5;i++)Ball(g,Paint("F0F6F6",1),.022f*Sin(i*1.2566f),-.40f+.022f*Cos(i*1.2566f),-.035f,.013f,.013f,.007f);Ball(g,gold,0,-.40f,-.038f,.010f,.010f,.007f);}break;
   case 8:{ // the last number of the day
     g.localEulerAngles=P(0,0,-8);Material pink=Paint("F3B8A0",.12f);
     Part63(g,180,()=>{var l=new List<Vector2>();for(int i=0;i<=10;i++)l.Add(new Vector2(.25f-.05f*i,.38f-(i%2==0?0:.028f)));for(int i=0;i<=16;i++)l.Add(new Vector2(-.25f+.5f*i/16f,-.36f-.03f*(((i*5)%7)/7f)));return Cut63(l.ToArray(),.02f,.005f);},pink);
     Part63(g,181,()=>Cut63(RoundRect63(.43f,.13f,.01f),.006f,.002f),red,P(0,.255f,-.012f));
     Word(g,"食 券",P(0,.255f,-.022f),.13f,"FFF6D9");Word(g,"ファミリー食堂",P(0,.145f,-.016f),.052f,"8A3326");Word(g,"108",P(-.035f,-.03f,-.016f),.215f,"3E2A2A");Word(g,"番",P(.205f,-.09f,-.016f),.07f,"3E2A2A");Word(g,"お子様ランチ",P(0,-.215f,-.016f),.062f,"8A3326");Word(g,"一枚限り有効",P(0,-.3f,-.016f),.046f,"8A3326");
     }break;
   case 9:{ // one is left; the other has already been eaten
     V a0=P(0,.40f,0),l1=P(-.20f,-.10f,0),r1=P(.19f,-.02f,.02f);
     V[] Bend(V a,V b,float side){var q=new V[14];for(int i=0;i<14;i++){float t=i/13f;q[i]=V.Lerp(a,b,t)+P(side*Sin(PI*t),.02f*Sin(PI*t),0);}return q;}
     Part63(g,190,()=>Wire63(Bend(a0,l1,-.07f),new[]{.022f,.017f,.014f,.012f}),green);Part63(g,191,()=>Wire63(Bend(a0,r1,.09f),new[]{.022f,.017f,.014f,.012f}),green);
     Part63(g,192,()=>Turn63(Pts63(0,-.185f,.05f,-.18f,.115f,-.145f,.165f,-.075f,.18f,.01f,.165f,.085f,.115f,.135f,.055f,.145f,.015f,.115f,0,.10f),36),Paint("C81E2C",1),P(-.205f,-.235f,0),P(0,0,8));
     Ball(g,Paint("FFFFFF",1,4,.7f),-.27f,-.17f,-.16f,.035f,.055f,.01f);
     Ball(g,Paint("7A4A2A",.2f),.19f,-.03f,.02f,.026f,.018f,.026f);
     Part63(g,193,()=>Turn63(Pts63(0,.36f,.03f,.365f,.045f,.39f,.04f,.42f,.02f,.435f,0,.44f),14),Paint("7A5A34",.2f));
     Part63(g,194,()=>Skin63(8,16,(u,v)=>{float x=u*2-1,w=.115f*Pow(Sin(PI*Clamp01(v*.94f+.03f)),.8f);return P(v*.40f,.41f+x*w*.9f+.05f*Sin(v*3),-.05f*(1-x*x)*0+.06f*Abs(x)-.09f*v*v);},.01f),Paint("6FA83E",.45f));}break;
   case 10:{ // folded from a paper napkin while waiting
     g.localEulerAngles=P(24,40,6);Material fold=Paint("FFFFFF",.12f),shade=Paint("FFF3DC",.12f),edge=Paint("D8362A",.15f);
     V rf=P(-.15f,.06f,0),rb=P(.17f,.06f,0),bot=P(.0f,-.24f,0),top=P(.01f,.15f,0);
     var body=new List<V>();for(int s=-1;s<=1;s+=2){V bulge=P(.01f,-.05f,.10f*s);body.AddRange(new[]{rf,bulge,top,top,bulge,rb,rf,bot,bulge,bulge,bot,rb});}
     Part63(g,200,()=>Fold63(body.ToArray()),shade);
     var wing=new List<V>();var tipRed=new List<V>();for(int s=-1;s<=1;s+=2){V a=P(-.13f,.03f,.045f*s),b=P(.15f,.03f,.045f*s),m=P(.005f,.085f,.055f*s),tip=P(.03f,.33f,.56f*s),am=V.Lerp(a,tip,.72f),bm=V.Lerp(b,tip,.72f),mm=V.Lerp(m,tip,.72f)+P(0,.012f,0);wing.AddRange(new[]{a,am,mm,a,mm,m,m,mm,bm,m,bm,b});tipRed.AddRange(new[]{am,tip,mm,mm,tip,bm});}
     Part63(g,201,()=>Fold63(wing.ToArray()),fold);Part63(g,202,()=>Fold63(tipRed.ToArray()),edge);
     var neck=new List<V>();V nt=P(-.42f,.37f,0),bk=P(-.60f,.245f,0),tl=P(.52f,.40f,0);for(int s=-1;s<=1;s+=2){V n0=P(-.10f,-.10f,.035f*s),n1=P(-.36f,.27f,.018f*s),t0=P(.12f,-.10f,.035f*s);neck.AddRange(new[]{rf,nt,n0,n0,nt,n1,nt,bk,n1,rb,t0,tl});}
     Part63(g,203,()=>Fold63(neck.ToArray()),fold);}break;
   case 11:{ // the mould, and what it was for
     Material tin=Paint("C9D0D2",.95f),custard=Paint("F6C95A",.7f),caramel=Paint("6E3210",1),dish=Paint("FFFDF4",.9f);
     Part63(g,210,()=>Turn63(Pts63(0,-.32f,.20f,-.32f,.24f,-.30f,.44f,-.265f,.455f,-.25f,.44f,-.245f,.25f,-.272f,0,-.278f),48),dish,P(-.10f,0,0));Part63(g,211,()=>Turn63(Pts63(.405f,-.262f,.425f,-.253f,.44f,-.25f),48),Paint("2F7FA8",.8f),P(-.10f,.003f,0));
     Part63(g,212,()=>Turn63(Pts63(0,-.275f,.255f,-.275f,.27f,-.26f,.262f,-.22f,.185f,.04f,.17f,.062f,.14f,.07f,0,.07f),64,16,.05f,-.27f,.05f),custard,P(-.10f,0,0));
     Part63(g,213,()=>Turn63(Pts63(.206f,-.03f,.205f,.02f,.19f,.062f,.15f,.084f,.06f,.088f,0,.088f),64),caramel,P(-.10f,0,0));
     for(int i=0;i<9;i++){float a=i*.698f+.3f,l=.045f+.05f*((i*5)%7)/7f,r=.206f+.11f*l;Ball(g,caramel,-.10f+r*Sin(a),-.025f-l*.7f,r*Cos(a),.034f,l,.022f).localEulerAngles=P(0,a*Rad2Deg,0);}
     var t=Group(g,"mould",P(.33f,-.10f,-.10f));t.localEulerAngles=P(0,0,-62);t.localScale=V.one*.74f;
     Part63(t,214,()=>Turn63(Pts63(.0f,.30f,.18f,.30f,.205f,.28f,.30f,-.06f,.345f,-.075f,.352f,-.09f,.342f,-.10f,.29f,-.085f,.195f,.265f,0,.275f),64,16,.06f,-.04f,.27f),tin);}break;
   default:MakeMore63(g,id);break;
  }
  return g;
 }
}
