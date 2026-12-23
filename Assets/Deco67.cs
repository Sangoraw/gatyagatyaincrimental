using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
// What hung in the shop while it was open: flags, lanterns, rosettes, flowers, chandeliers. They come back with the lights (Then67.cs),
// a modest corner on the 8th floor, more on every floor below it.
public partial class PeelStudio {
 static int DecoHas67(int f,int c){int n=7-f;return c==0?Min(6,2+n):c==1?Min(5,1+n):c==2?Min(5,1+(n+1)/2):Clamp(n-3,0,3);}
 static float Ceiling67(int f)=>f==7?4.9f:3.52f;
 // everything hangs from the ceiling or sits on a pillar, so nobody can bump into it
 void Finery67(){
  if(!trial||tour)return;
  var was=still;var holder=tower;var rope=Paint("F9F3E3");
  Material red=(Paint("E2412F",.35f)),white=(Paint("FFF3DC",.3f)),lamp=(Paint("FFD2A0",0,3)),rosy=(Paint("FF8A66",0,3)),gilt=(Paint("EDB64A",.9f)),pink=(Paint("FF9FB0",.2f)),green=(leaf),glow=(Paint("FFF6DC",0,3)),glass=(Paint("EAF6FF",.95f));rope=(rope);
  var cloth=System.Array.ConvertAll(colors,c=>(Paint(c)));
  var flag=new Mesh{vertices=new[]{P(-.20f,0),P(.20f,0),P(0,-.40f)},triangles=new[]{0,1,2,2,1,0},normals=new[]{V.back,V.back,V.back},uv=new[]{Vector2.up,Vector2.one,Vector2.right*.5f}};
  for(int f=0;f<8;f++){
   float top=Ceiling67(f);var g=Group(ages67[1,f],"Hung",V.up*4*f);still=g;
   void Put(int c,int l,System.Action make){if(l<DecoHas67(f,c))make();}
   // strings of little flags over the aisles
   void String(V a,V b,float sag,int tint){
    int k=Max(4,RoundToInt((b-a).magnitude/.52f));V was67=a;
    for(int i=0;i<=k;i++){float u=(float)i/k;V p=V.Lerp(a,b,u)-V.up*sag*4*u*(1-u);if(i>0){V mid=(p+was67)*.5f,way=p-was67;var r=Box(still,rope,mid.x,mid.y,mid.z,.02f,.02f,way.magnitude);r.localRotation=Q.LookRotation(way);
      if(i<k){var q=Form(still,flag,cloth[(i+tint)%6],p,V.one);q.localRotation=Q.LookRotation(V.Cross(way,V.up));}}was67=p;}
   }
   for(int l=0;l<4;l++){int i=l;Put(0,l,()=>{float z=2.2f-1.9f*i;String(P(-14,top,z),P(0,top,z-.2f),.15f,i);String(P(0,top,z-.2f),P(14,top,z),.15f,i+3);});}
   for(int l=4;l<6;l++){int i=l-4;Put(0,l,()=>{for(int s=-1;s<=1;s+=2)String(P(s*(9.2f+1.9f*i),top,3.4f),P(s*(9.2f+1.9f*i),top,18.6f),.30f,i+s+2);});}
   // lanterns round the well: every other place first, the ones between later
   void Lantern(int s,int i){
    float u=((i+.5f)/8-.5f)*13.4f,r=7.75f;V at=s==0?P(u,0,11-r):s==1?P(u,0,11+r):s==2?P(-r,0,11+u):P(r,0,11+u);if(s==0&&u<-3.2f&&u>-11||s==2&&at.z<13)return;   // the contraption stands there
    float y=top-.52f;Cyl(still,rope,at.x,top-.12f,at.z,.012f,.3f);Form(still,bead,i%4<2?rosy:lamp,P(at.x,y,at.z),P(.25f,.27f,.25f));Cyl(still,red,at.x,y+.26f,at.z,.11f,.05f);Cyl(still,red,at.x,y-.26f,at.z,.11f,.05f);Cyl(still,gilt,at.x,y-.36f,at.z,.02f,.16f);
   }
   void Side(int s,int odd){for(int i=odd;i<8;i+=2)Lantern(s,i);}
   Put(1,0,()=>Side(0,1));Put(1,1,()=>Side(1,1));Put(1,2,()=>{Side(2,1);Side(3,1);});Put(1,3,()=>{Side(0,0);Side(1,0);});Put(1,4,()=>{Side(2,0);Side(3,0);});
   // rosettes on the pillars, and then baskets of flowers
   void Pillars(int j,System.Action<Transform> make){for(int s=-1;s<=1;s+=2)for(int side=0;side<4;side+=2){var w=Group(still,"Pillar",P(s*12,0,11+10*j));w.localEulerAngles=P(0,90*side,0);make(w);}}
   void Rosette(Transform w){
    for(int k=0;k<12;k++){float a=k*PI/6;Box(w,k%2==0?red:white,.21f*Sin(a),1.92f+.21f*Cos(a),-.47f,.11f,.19f,.02f).localEulerAngles=P(0,0,-a*Rad2Deg);}
    Cyl(w,gilt,0,1.92f,-.485f,.12f,.03f,true);for(int k=-1;k<=1;k+=2)Box(w,red,.10f*k,1.56f,-.465f,.10f,.38f,.012f).localEulerAngles=P(0,0,8*k);
   }
   void Basket(Transform w){
    for(int k=0;k<9;k++){float a=k*2.4f,x=.30f*Cos(a)*(.4f+.07f*k),y=1.18f+.13f*Sin(a);Ball(w,k%3==0?white:k%3==1?red:pink,x,y,-.56f-.05f*(k%2),.085f);Ball(w,green,x*1.15f,y-.08f,-.52f,.075f);}
    Box(w,gilt,0,1.42f,-.465f,.86f,.035f,.02f);Box(w,gilt,0,2.42f,-.465f,.86f,.035f,.02f);
   }
   for(int l=0;l<3;l++){int j=l-1;Put(2,l,()=>Pillars(j,Rosette));}
   Put(2,3,()=>Pillars(-1,Basket));Put(2,4,()=>{Pillars(0,Basket);Pillars(1,Basket);});
   // the great chandeliers
   // two tiers of bulbs hung with beads, a bowl of light under them; later a wide outer ring
   void Ring(float x,float r,float y,int n,float size){
    float z=-2.6f;Rim(still,gilt,r,0,.035f).localPosition=P(x,y,z);
    for(int k=0;k<n;k++){float a=k*2*PI/n;V at=P(x+r*Sin(a),y,z+r*Cos(a));Cyl(still,gilt,at.x,y+.05f,at.z,size*.55f,.07f);Ball(still,glow,at.x,y+.09f+size*.8f,at.z,size);
     float b=(k+.5f)*2*PI/n;for(int m=0;m<3;m++)Ball(still,m==1?lamp:glass,x+r*Sin(b),y-.07f-.075f*m,z+r*Cos(b),m==1?.038f:.028f);}
   }
   void Spokes(float x,float y0,float r0,float y1,float r1,int n){for(int k=0;k<n;k++){float a=(k+.5f)*2*PI/n;V p=P(x+r0*Sin(a),y0,-2.6f+r0*Cos(a)),q=P(x+r1*Sin(a),y1,-2.6f+r1*Cos(a)),way=q-p,mid=(p+q)*.5f;Box(still,gilt,mid.x,mid.y,mid.z,.022f,.022f,way.magnitude).localRotation=Q.LookRotation(way);}}
   for(int l=0;l<2;l++){float x=l==0?-4.4f:4.4f;Put(3,l,()=>{
    Cyl(still,gilt,x,top-.05f,-2.6f,.16f,.07f);Cyl(still,gilt,x,top-.40f,-2.6f,.03f,.75f);
    Ring(x,.74f,top-.50f,12,.085f);Ring(x,.42f,top-.80f,8,.075f);Spokes(x,top-.20f,.03f,top-.50f,.74f,6);Spokes(x,top-.52f,.70f,top-.80f,.42f,6);
    Form(still,bead,glow,P(x,top-.92f,-2.6f),P(.40f,.22f,.40f));Ball(still,gilt,x,top-1.06f,-2.6f,.05f);});}
   Put(3,2,()=>{for(int s=-1;s<=1;s+=2){Ring(s*4.4f,1.12f,top-.32f,18,.08f);Spokes(s*4.4f,top-.12f,.03f,top-.32f,1.12f,9);}});
   BakeAge67(g,1,f);
  }
  still=was;
 }
}
