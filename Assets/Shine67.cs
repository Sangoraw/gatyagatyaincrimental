using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// Every floor is the same shop, a little less worn and, once its lights are back, a little more splendid than the one above.
// The user, 2026-12-24: the beginning quite weak. 8F only gets its lights back and stays an old shop; 1F ends as on opening day.
public partial class PeelStudio {
 static float Deep67(int f)=>(7-f)/7f;                                  // 0 on the 8th floor, 1 on the ground floor
 static float Worn67(int f)=>Lerp(1,.20f,Pow(Deep67(f),.85f));          // the dirt a floor still has when the player arrives
 static float Shine67(int f)=>Pow(Deep67(f),1.25f);          // how it gleams when it is back
 static float Left67(float f)=>.36f*Clamp01(f/7);                      // the age that stays even after the lights are back
 const float Wipe67=.42f;                                               // how much of the dirt goes with the capsules, before the great moment
 float Early67=>.30f*Progress63*Shine67(d.floor);
 float Wear67(){
  if(opening!=0)return Worn67(d.floor)*(1-Wipe67);
  float worn=Smooth(1+d.bottom-deckY/4);return worn*Worn67(d.bottom)*(d.floor==d.bottom?1-Wipe67*Progress63:1)+(1-worn)*Left67(deckY/4);
 }
 // x: the shine a ring of light brings, y: what is there now
 void Shine67Set(){
  if(!trial||tour||d.rooftop){Shader.SetGlobalVector("_Shine67",Vector4.zero);return;}
  float now,full,left=opening!=0?Left67(d.floor)/Max(.01f,Wear67()):0;
  if(opening!=0){full=Shine67(d.floor);now=.30f*full;}
  else if(riding){float at=deckY/4;int low=Clamp(FloorToInt(at),0,7),high=Min(7,low+1);float A(int f)=>f>d.bottom?Shine67(f):0;now=full=Lerp(A(low),A(high),at-low);}
  else now=full=d.floor>d.bottom||d.finish?Shine67(d.floor):Early67;
  Shader.SetGlobalVector("_Shine67",new Vector4(full,now,left,0));
  for(int f=0;f<8;f++){var t=finery67[f];if(!t)continue;bool on=Abs(f-d.floor)<=1&&(f>d.bottom&&(opening==0||opening!=f)||opening!=0&&opening==f&&slide>.40f||d.finish);if(t.gameObject.activeSelf!=on)t.gameObject.SetActive(on);
   if(on){float up=opening!=0&&opening==f?Clamp01((slide-.40f)/.30f):1,k=up>=1?1:1+.25f*Exp(-up*5)*Cos(up*16)-Pow(1-up,3)*1.25f;t.localScale=P(1,Max(.02f,k),1);t.localPosition=V.up*(4*f+(f==7?4.9f:3.6f)*(1-Max(.02f,k)));}}
 }
 readonly Transform[] finery67=new Transform[8];
 // everything hangs from the ceiling or sits on a pillar, so nobody can bump into it
 void Finery67(){
  if(!trial||tour)return;
  var was=still;var holder=tower;var rope=Paint("F9F3E3");Material red=Paint("E2412F",.35f),white=Paint("FFF3DC",.3f),lamp=Paint("FFD9A0",0,3),rosy=Paint("FF9C74",0,3),gilt=Paint("EDB64A",.9f);
  var flag=new Mesh{vertices=new[]{P(-.20f,0),P(.20f,0),P(0,-.40f)},triangles=new[]{0,1,2,2,1,0},normals=new[]{V.back,V.back,V.back},uv=new[]{Vector2.up,Vector2.one,Vector2.right*.5f}};
  for(int f=0;f<8;f++){
   float deep=Deep67(f),top=f==7?4.9f:3.52f;int n=7-f;
   var g=finery67[f]=Group(holder,"Finery "+(f+1));still=Group(g,"Hung");
   // strings of little flags over the aisles
   void String(V a,V b,float sag,int tint){
    int k=Max(4,RoundToInt((b-a).magnitude/.52f));V was67=a;
    for(int i=0;i<=k;i++){float u=(float)i/k;V p=V.Lerp(a,b,u)-V.up*sag*4*u*(1-u);if(i>0){V mid=(p+was67)*.5f,way=p-was67;var r=Box(still,rope,mid.x,mid.y,mid.z,.02f,.02f,way.magnitude);r.localRotation=Quaternion.LookRotation(way);
      if(i<k){var q=Form(still,flag,Paint(colors[(i+tint)%6]),p,V.one);q.localRotation=Quaternion.LookRotation(V.Cross(way,V.up));}}was67=p;}
   }
   int rows=Min(4,(n+1)/2);
   for(int i=0;i<rows;i++){float z=2.2f-1.9f*i;String(P(-14,top,z),P(0,top,z-.2f),.15f,i);String(P(0,top,z-.2f),P(14,top,z),.15f,i+3);}
   if(n>=4)for(int s=-1;s<=1;s+=2)for(int i=0;i<Min(2,n-3);i++)String(P(s*(9.2f+1.9f*i),top,3.4f),P(s*(9.2f+1.9f*i),top,18.6f),.30f,i+s+2);
   // lanterns round the well
   int lamps=n<2?0:1+n;
   for(int s=0;s<4;s++)for(int i=0;i<lamps;i++){
    float u=((i+.5f)/lamps-.5f)*13.4f,r=7.75f;V at=s==0?P(u,0,11-r):s==1?P(u,0,11+r):s==2?P(-r,0,11+u):P(r,0,11+u);if(s==0&&u<-3.2f&&u>-11||s==2&&at.z<13)continue;   // the contraption stands there
    float y=top-.52f;Cyl(still,rope,at.x,top-.12f,at.z,.012f,.3f);Form(still,bead,i%2==0?rosy:lamp,P(at.x,y,at.z),P(.25f,.27f,.25f));Cyl(still,red,at.x,y+.26f,at.z,.11f,.05f);Cyl(still,red,at.x,y-.26f,at.z,.11f,.05f);Cyl(still,gilt,at.x,y-.36f,at.z,.02f,.16f);
   }
   // rosettes and baskets of flowers on the pillars
   for(int s=-1;s<=1;s+=2)for(int j=-1;j<=1;j++){
    V c=P(s*12,0,11+10*j);if(n<3)continue;
    for(int side=0;side<4;side++){
     var w=Group(still,"Pillar",c);w.localEulerAngles=P(0,90*side,0);
     for(int k=0;k<12;k++){float a=k*PI/6;Box(w,k%2==0?red:white,.21f*Sin(a),1.92f+.21f*Cos(a),-.47f,.11f,.19f,.02f).localEulerAngles=P(0,0,-a*Rad2Deg);}
     Cyl(w,gilt,0,1.92f,-.485f,.12f,.03f,true);for(int k=-1;k<=1;k+=2)Box(w,red,.10f*k,1.56f,-.465f,.10f,.38f,.012f).localEulerAngles=P(0,0,8*k);
     if(n>=5)for(int k=0;k<9;k++){float a=k*2.4f,x=.30f*Cos(a)*(.4f+.07f*k),y=1.18f+.13f*Sin(a);Ball(w,k%3==0?white:k%3==1?red:Paint("FF9FB0",.2f),x,y,-.56f-.05f*(k%2),.085f);Ball(w,leaf,x*1.15f,y-.08f,-.52f,.075f);}
     if(n>=5){Box(w,gilt,0,1.42f,-.465f,.86f,.035f,.02f);Box(w,gilt,0,2.42f,-.465f,.86f,.035f,.02f);}
    }
   }
   // the great chandeliers of the lowest floors
   if(n>=6)for(int s=-1;s<=1;s+=2){float x=s*4.4f,z=-2.6f;for(int ring=0;ring<2;ring++){float r=ring==0?.62f:.36f,y=top-.38f-.24f*ring;for(int k=0;k<16;k++){float a=k*PI/8;Ball(still,k%2==0?lamp:gilt,x+r*Sin(a),y,z+r*Cos(a),k%2==0?.075f:.045f);}Rim(still,gilt,r,0,.022f).localPosition=P(x,y+.03f,z);}Cyl(still,gilt,x,top-.12f,z,.03f,.5f);}
   BakeFixtures();foreach(Transform t in g.GetComponentsInChildren<Transform>(true))if(t.TryGetComponent<MeshRenderer>(out var r)&&!r.enabled)Destroy(t.gameObject);
   g.localPosition=V.up*4*f;g.gameObject.SetActive(false);
  }
  still=was;
 }
}
