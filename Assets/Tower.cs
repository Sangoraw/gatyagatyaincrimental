using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 Transform tower;
 const float Lift=-9.5f;
 float deckY,rideTime;
 bool riding;
 int direction;
 V rideStart;
 Q rideView;
 static readonly string[] departments={"中央玄関","暮らしの道具","婦人服","家具と照明","電気製品","おもちゃ","ファミリー食堂","こどもゲームコーナー"};
 static int Goal(int f)=>trial?f>=6?Skip63+(old67?floorCap62:floorCap63)[7-f]:f==0&&Last63==0?Count:240+(7-f)*1360:240+(7-f)*1360;
 static int Lowest(int taken){int f=7;while(f>0&&taken>=Goal(f))f--;return f;}
 int Needed=>Max(0,Goal(d.floor)-Count+Piled);
 bool CanDown=>d.floor>0&&Unlatched(d.floor)&&opening!=d.floor;
 V Visible(Orb o)=>o.pos+Shift50(o.col,o.key/Cells)-V.up*deckY;
 void Place(float h){deckY=h;tower.localPosition=V.down*h;}
 void SyncDeck(){if(!riding)Place(4*d.floor);}
 bool MallBlock(V p){
  float x=Abs(p.x),z=Abs(p.z-11);
  if(d.floor==0&&(Abs(x-4.67f)<.962f&&Abs(p.z+5.87f)<.973f||Abs(p.x-9.23f)<2.71f&&Abs(p.z+5.92f)<.78f))return true;
  if(LobbyBlock(p)||Spot67(p))return true;
  if(p.x>=14.35f)return EastBlock(p);
  if(x>17.05f||z>18.02f)return true;
  if(z>16.26f&&x<3.34f&&(p.z>11||d.floor!=0))return true;
  if(z>17.38f&&x>3.41f)return true;
  if(d.floor==0&&p.z< -6.18f&&x<3.9f&&x>2.55f)return true;
  if(x>15.39f&&z<3.38f)return true;
  if(d.floor>0&&x<7.52f&&z<7.52f)return true;
  if(Abs(p.x-Lift)<1.56f&&p.z>2.58f&&p.z<12.42f)return true;
  if(Abs(x-12)<.77f&&(Abs(z-10)<.77f||z<.77f))return true;
  return x>14.75f&&z<13.5f;
 }
 void StartRide(int dir){
  if(opening!=0||Lit63&&dir<0&&d.floor==Last63&&!d.finish)return;
  if(riding||dir>0&&d.floor==7||dir<0&&!CanDown){Tell("山からあと "+Needed+" 個取り出そう");return;}
  archive61=false;direction=dir;rideTime=0;riding=true;rideStart=eye;rideView=roomCam.transform.rotation;
  if(!tour){halo.gameObject.SetActive(false);HideCatch();}gathering=false;target=0;hint="";toastTime=0;Play(tap,.54f);
 }
 void Ride(float dt){
  rideTime+=dt;
  bool down=direction<0;
  float join=Smooth(rideTime/.62f),t=Smooth((rideTime-.44f)/3.1f);
  float u=down?t:1-t;
  Place(4*(d.floor+direction*t));Era();
  eye=V.Lerp(rideStart,P(Lift,1.64f,Lerp(2.22f,12.78f,u)),join);
  Q travel=Q.Euler(down?18:-13,down?0:180,0);
  var a=Q.Slerp(rideView,Q.Slerp(travel,Q.Euler(1,down?50:132,0),Smooth((t-.67f)/.33f)),join).eulerAngles;
  yaw=a.y;pitch=DeltaAngle(0,a.x);walkBob=0;WalkCamera();
  if(rideTime<3.54f)return;
  d.floor+=direction;riding=false;titleClock=3;Era();
  if(!tour){d.visited=Min(d.visited,d.floor);Discover();}
  if(tour){SyncDeck();Play(bell,.36f);return;}
  BuildPile();dirty=true;Save();Play(bell,.48f);LookFor();
  Tell((d.floor+1)+"階    "+departments[d.floor]);
 }
 void FloorHud(){
  if(trial){Floor63Hud();if(!AtDesk)Rush67Hud();return;}
  int f=d.floor;
  string title=(f+1)+"F   "+times62[f]+"   M 思い出"+(f==7?"  9 屋上":"");
  string action=f==0?LastAction55():"L  解錠まで あと "+Needed+" 個";
  if(opening!=0)action="シャッター開放中";
  else if(ReadyGate)action="L  "+f+"階のロック解除";
  else if(riding){title=(f+1)+"F    →    "+(f+1+direction)+"F";action=departments[f+direction];}
  else if(CanDown||f==0&&Left==0&&Loose==0&&!d.finish){
   V delta=(CanDown?P(Lift,eye.y,2.25f):P(0,eye.y,-7.2f))-eye;
   float angle=DeltaAngle(yaw,Atan2(delta.x,delta.z)*Rad2Deg);
   string arrow=Abs(angle)<24?"↑":Abs(angle)>152?"↓":angle<0?"←":"→";
   action=arrow+"  "+(CanDown?f+"階へ":"正面玄関")+"   "+CeilToInt(delta.magnitude)+" m";
  }
  float y=(Left<=100?197:87)+(Fever?34:0);
  PatchAt(ticketBlue,new Rect(20,y,228,69));
  Txt(title,23,y+5,222,28,16,Paper);
  Txt(action,23,y+31,222,30,15,BoardLemon);
 }
 readonly Transform[] gates=new Transform[8], signals=new Transform[8];
 void UpdateGates(){
  for(int i=1;i<8;i++){
   if(i!=opening)PlaceShutter(i,Unlatched(i)?1:0);
  }
 }
 // the user, 2026-12-23: every floor looks like the 8th, and grows more beautiful on the way down
 int Look67(int f)=>trial&&!tour?7:f;
 void BuildMall(){
  Material ivory=Paint("F4F1E7",.11f),trim=Paint("317F78"),white=Paint("FCFFFF",0,3),step=Paint("545964"),wood=Paint("7C4233");
  Shader.SetGlobalFloat("_Tour",tour?1:0);
  var art=Resources.Load<Texture2D>("Showa");
  var panels=new Material[8];
  for(int i=0;i<8;i++){panels[i]=Paint("FFFFFF",0,14+i);panels[i].mainTexture=art;}
  var shades=new[]{"397469","377E97","AB536E","A26140","416797","B73839","98704B","248779"};
  Shader.SetGlobalTexture("_Surfaces",Resources.Load<Texture2D>("DeckSurfaces"));ShopMaterials();HolidayArt();Outside();StorySet();
  for(int f=0;f<8;f++){
   var p=Group(still,departments[f],V.up*4*f);
   int g=Look67(f);var band=Paint(shades[g]);built67=f;
   var floor=Paint(g==7?"AB3240":shades[f],0,7);
   void Slab(float x,float z,float w,float l){
    Box(p,floor,x,-.015f,z,w,.03f,l);
    Box(p,Paint("E9E4D7",0,22),x,-.146f,z,w,.23f,l);
   }
   if(trial&&f>Floors64)Holed64(p,floor,Paint("E9E4D7",0,22),0,-2.1f,36,11.8f,-.261f,0);else Slab(0,-2.1f,36,11.8f);
   Slab(0,24.1f,36,11.8f);if(trial)Well64(p,f);
   Slab(12.6f,11,10.8f,14.4f);
   Slab(-14.4f,11,7.2f,14.4f);Slab(-7.7f,11,1,14.4f);
   Slab(Lift,15.1f,2.6f,6.2f);
   if(f==0){Slab(0,11,14.4f,14.4f);Slab(Lift,7.9f,2.6f,8.2f);}
   float ceiling=f==7?5.36f:3.68f;
   if(f==7){
    if(trial){Holed64(p,null,Paint("E9E4D7",0,22),0,11,36,38,5.445f,5.785f);Spiral64(still);}else Box(p,Paint("E9E4D7",0,22),0,5.6f,11,36,.31f,38);
    Box(p,Paint("DDF6FF",0,3),0,5.41f,11,14.6f,.07f,14.6f);
    for(int i=-4;i<=4;i++){
     Box(p,ivory,i*1.8f,5.32f,11,.092f,.16f,14.6f);
     Box(p,ivory,0,5.32f,11+i*1.8f,14.6f,.16f,.092f);
    }
   }
   for(int side=0;side<4;side++){
    if(side==1)continue;
    var wall=Group(p,"Gallery",P(0,0,11));wall.localEulerAngles=P(0,side*90);
    float depth=side%2==0?19:18;
    bool streetWall=side==3||f==0&&side==2;
    if(streetWall){
     Box(wall,ivory,0,1.55f+(ceiling+.2f)/2,depth+.09f,38,ceiling+.2f-3.1f,.18f);
     Box(wall,ivory,0,.082f,depth+.09f,38,.164f,.18f);
     for(int s=-1;s<=1;s+=2)Box(wall,ivory,s*18.4f,1.58f,depth+.09f,1.16f,3.16f,.18f);
    }else Box(wall,ivory,0,ceiling/2,depth+.09f,38,ceiling+.24f,.18f);
    Box(wall,band,0,3.37f,depth-.12f,37,.56f,.32f);
    Box(wall,brass,0,3.06f,depth-.21f,37,.046f,.18f);
    Box(wall,wood,0,.13f,depth-.1f,37,.26f,.24f);
    for(int j=-2;j<=2;j++){
     bool window=side==3||f==0&&side==2;
     Material pic=panels[window?7:g==0?6:7-g];
     float x=j*7.16f;
     if(side!=1||f==0)ShopFront(wall,f==0&&side==2?0:g,j,x,depth,window,band);
     if(g==0&&!window&&(Abs(j)!=1||side==1)){BaseAt(wall,x,0,depth);D(timber,0,1.485f,-.129f,7.07f,2.94f,.085f);for(int n=-17;n<=17;n++)D(band,n*.2f,1.528f,-.19f,.176f,2.81f,.055f);for(int n=-1;n<=1;n++){D(brass,2.03f*n,1.796f,-.263f,1.49f,1.49f,.041f);LabelArt(12+(n+j+4)%4,n*2.03f,1.796f,-.292f,1.41f,1.41f);}}
     else if(!window&&(Abs(j)!=1||side==1))Form(wall,quad,pic,P(x,1.61f,depth-.08f),P(7.1f,2.88f,1));
     if(Ages67&&!window&&Abs(j)!=1){BaseAt(wall,x,0,depth);if(!Shutter70(f,side,j,wall,x,depth))Shutter67(6.62f,2.84f);if(j!=0)Paper67(.2f*j,1.62f,-.17f,1.3f,.62f,j<0?"長らくのご愛顧\nありがとうございました":"閉 店 い た し ま し た",.125f,j);}
     for(int k=-1;k<=1;k+=2)Box(wall,ivory,x+k*3.53f,1.53f,depth-.19f,.19f,3.06f,.38f);
     if(f==0&&side==2&&j==0){
      for(int s=-1;s<=1;s+=2){
       Box(wall,brass,2.6f*s,1.52f,depth-.36f,.19f,3.04f,.41f);
       entrance[s<0?0:1]=Group(tower,"Entry",P(0,0,11));entrance[s<0?0:1].localEulerAngles=P(0,180);
       Box(entrance[s<0?0:1],brass,.28f*s,1.18f,depth-.34f,.061f,.52f,.09f);
       Box(entrance[s<0?0:1],band,1.29f*s,1.55f,depth-.29f,2.53f,.27f,.044f);
       Word(entrance[s<0?0:1],"八 花 百 貨 店",P(1.29f*s,1.55f,depth-.32f),.157f);
      }
      Box(wall,peach,0,.013f,depth-1.42f,5.4f,.025f,2.74f);
      Box(entrance[0],brass,0,1.5f,depth-.25f,.14f,3,.14f);
     }
     if(window&&!(f==0&&side==2&&j==0)){
      for(int k=-1;k<=1;k++)Box(wall,steel,x+k*1.75f,1.56f,depth-.17f,.073f,3,.11f);
      Box(wall,steel,x,2.43f,depth-.15f,7,.08f,.16f);
      Box(wall,chrome,x,1,depth-.21f,7,.062f,.13f);
     }
    }
    Word(wall,f==0&&side==2?"正 面 玄 関     出 口":(f+1)+" F     "+departments[f],P(0,3.37f,depth-.3f),.33f);
    if(f>0){
     Box(wall,band,0,-.28f,7.24f,14.46f,.54f,.13f);
     Box(wall,ivory,0,-.43f,7.16f,14.46f,.046f,.04f);
     Box(wall,wood,0,.856f,7.28f,14.55f,.078f,.092f);
     Box(wall,brass,0,.16f,7.28f,14.54f,.05f,.057f);
     for(int k=-9;k<=9;k++)Box(wall,chrome,k*.8f,.44f,7.28f,.032f,.88f,.032f);
     Word(wall,(f+1)+" F",P(0,-.247f,7.16f),.26f);
    }
   }
   for(int s=-1;s<=1;s+=2){
    for(int j=-1;j<=1;j++){
     float x=s*12,z=11+10*j;
     Box(p,ivory,x,ceiling/2,z,.85f,ceiling+.21f,.85f);
     Box(p,band,x,2.65f,z,.88f,.91f,.88f);
     Box(p,brass,x,.15f,z,.9f,.3f,.9f);
     for(int a=0;a<4;a++)Word(p,(f+1)+"F",P(x,2.65f,z)+Q.Euler(0,90*a,0)*V.back*.45f,.43f,"FFFFFF",a*90);
    }
    for(int k=-3;k<=3;k++){
     if(s==1&&Abs(k)>1)continue;
     float x=15.97f*s,z=11+k*3.82f;
     if(k==0&&s==1)Cabinet29(p,f,x,z,band);
     else if(Abs(k)==2){BaseAt(p,x,0,z);Foliage(0,0);}
     else Merchandise(p,g,x,z,90*s,k+3);
    }
   }
   if(f==0)Exhibition(p,false);WaitingRoom(p,f);if(Ages67){Things67(p,f);Closed67(p,f);}Trim(p,f,ceiling,band);EastHall(p,f,ceiling,band);
   for(int i=-3;i<=3;i++)for(int j=-4;j<=4;j++){
    float x=i*4.76f,z=11+4.23f*j;
    if(f==7&&Abs(z-11)<7.3f&&Abs(x)<7.3f)continue;
    if(f<7&&Abs(z-11)<8&&(Abs(x)<8||i==-2&&z<=12))continue;
    Box(p,steel,x,ceiling,z,2.47f,.105f,.53f);
    for(int side29=-1;side29<=1;side29+=2)Box(p,ivory,x+side29*1.204f,ceiling-.063f,z,.061f,.112f,.534f);
    for(int k=-1;k<=1;k+=2)Box(p,white,x,ceiling-.065f,z+.127f*k,2.39f,.08f,.16f);
   }
   if(f>0){
    MakeShutter(f);
    var gate=gates[f]=Group(tower,"Closed",P(Lift,4*f,2.94f));
    Box(gate,peach,0,.86f,0,2.29f,.24f,.058f);
    for(int k=-5;k<=5;k++)Box(gate,white,k*.2f,.86f,-.035f,.081f,.24f,.012f).localEulerAngles=P(0,0,-23);
    Box(gate,navy,0,1.05f,-.062f,1.08f,.37f,.056f);
    Word(gate,"施 錠 中",P(0,1.05f,-.097f),.175f);
    var signal=signals[f]=Group(tower,"Passage open",P(Lift,4*f,2.94f));
    for(int s=-1;s<=1;s+=2){
     if(trial){Round(signal,steel,s*1.15f,1.01f,0,.21f,.07f,.21f,.03f);Ball(signal,Paint("3FC98E",0,3),s*1.15f,1.045f,0,.062f,.045f,.062f);}else Box(signal,Paint("63FFC3",0,3),s*1.15f,1.044f,0,.198f,.15f,.19f);
     Box(p,steel,s*1.15f+Lift,.49f,2.95f,.187f,.98f,.19f);
    }
    for(int i=0;i<28;i++){
     float y=-4*(i+.5f)/28,z=3+9*(i+.5f)/28;
     Box(p,step,Lift,y-.135f,z,2.22f,.27f,.325f);
     Box(p,lemon,Lift,y,z+.143f,2.22f,.014f,.035f);
    }
    for(int s=-1;s<=1;s+=2){
     float x=Lift+s*1.15f;
     Box(p,steel,x,-1.71f,7.5f,.19f,1.15f,9.88f).localEulerAngles=P(23.96f,0);
     Box(p,coal,x,-1.05f,7.5f,.215f,.134f,9.99f).localEulerAngles=P(23.96f,0);
     Box(p,brass,x,-.97f,7.5f,.135f,.032f,10).localEulerAngles=P(23.96f,0);
     Box(p,wood,x,.85f,7.56f,.075f,.078f,8.96f);
     for(int k=0;k<=9;k++)Box(p,chrome,x,.42f,3+k,.055f,.84f,.055f);
    }
    Box(p,band,Lift,2.98f,2.92f,2.65f,.68f,.14f);
    Word(p,"↓  "+f+" F   "+departments[f-1],P(Lift,2.98f,2.837f),.192f);
    for(int s=-1;s<=1;s+=2)Box(p,steel,Lift+s,1.62f+ceiling/2,2.92f,.026f,ceiling-3.15f,.026f);
   }
   if(f<7){
    Box(p,band,Lift,3.33f,12.14f,2.62f,.48f,.14f);
    Word(p,"↑  "+(f+2)+" F   "+departments[f+1],P(Lift,3.33f,12.22f),.179f,"FFFFFF",180);
    if(trial)Word(p,(f+1)+" F   "+departments[f],P(Lift,3.33f,12.06f),.179f);
   }
  }
  Festival(28);
  for(int f=0;f<7;f++){
   var p=Group(still,"Banners",P(0,f*4,0));
   for(int s=trial?1:-1;s<=1;s+=2){
    float x=s*5.21f;
    Box(p,Paint(shades[Look67(f)]),x,2.8f,1.11f,1.06f,1.92f,.043f);
    Box(p,brass,x,1.88f,1.11f,1.07f,.07f,.05f);
    Word(p,(f+1)+"F",P(x,3.14f,1.08f),.41f);
    Word(p,(f+1)+"F",P(x,3.14f,1.145f),.41f,"FFF9DD",180);
    Word(p,f==0?"出 口":"特 売",P(x,2.42f,1.145f),.23f,"FFF9DD",180);
    Word(p,f==0?"出 口":"特 売",P(x,2.42f,1.08f),.23f);
   }
  }
 }

 void Festival(float y){
  var p=Group(still,"Summer fair",P(0,y,0));
  var rope=Paint("F9F3E3");
  var flag=new Mesh();
  flag.vertices=new[]{P(-.217f,0),P(.217f,0),P(0,-.446f)};
  flag.triangles=new[]{0,1,2,2,1,0};flag.normals=new[]{V.back,V.back,V.back};
  flag.uv=new[]{Vector2.up,Vector2.one,Vector2.right*.5f};
  for(int j=0;j<4;j++){
   if(Ages67)break;   // they come back with the lights: Deco67.cs
   float z=2.52f+j*5.87f;
   for(int i=-23;i<=23;i++){
    float x=i*.56f,h=4.22f+.0035f*x*x;
    Box(p,rope,x,h,z,.59f,.023f,.023f).localEulerAngles=P(0,0,.4f*x);
    Form(p,flag,Paint(colors[(i+j+24)%6]),P(x,h,z),V.one).localEulerAngles=P(4*Sin(i),8*Cos(i+j),.4f*x);
   }
  }
  if(Ages67){built67=7;p=Group(ages67[1,7],"Summer fair",P(0,y,0));}
  for(int s=trial?1:-1;s<=1;s+=2){   // in the trial the contraption stands under the left one
   float x=s<0&&!tour?-8.54f:s*6.87f;
   Box(p,peach,x,3.27f,.13f,1.07f,2.09f,.055f);
   Box(p,lemon,x,2.26f,.092f,1.07f,.078f,.024f);
   Word(p,"夏 の\n大 市",P(x,3.27f,.09f),.302f);
   Ball(p,lemon,x,4.48f,.13f,.41f);
   for(int k=0;k<9;k++)Box(p,Paint(colors[k%6]),x+.071f*(k-4),4.74f,.1f,.039f,1.16f,.03f);
  }
  if(Ages67)BakeAge67(p,1,7);
 }
}
