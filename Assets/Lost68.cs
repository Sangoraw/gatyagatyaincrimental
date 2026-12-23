using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// Three small bundles lie about every floor, tied up in cloth with the tag of the lost-property office. Each holds something people left
// for certain, and one that has not been found yet if there is any. Once the lights are back the sign shows the way to the next one.
public partial class PeelStudio {
 const int LostEach68=3;
 static readonly V[] lostAt68={
  P(.5f,0,27.4f),P(20.6f,0,5f),P(-16.4f,0,-4.6f),            // 1st floor
  P(-16f,0,26.8f),P(20.4f,0,18.6f),P(-9.3f,0,1.4f),          // 2nd
  P(10.4f,0,22.8f),P(-16.4f,0,-3f),P(14.2f,0,9.4f),          // 3rd
  P(20.8f,0,28.2f),P(-14.2f,0,20.2f),P(20f,0,-4.4f),         // 4th
  P(12.4f,0,27.2f),P(13.9f,0,.2f),P(-11.6f,0,5.6f),          // 5th
  P(-5.9f,0,20.4f),P(20.5f,0,11.8f),P(-16.4f,0,-4.8f),       // 6th
  P(-16f,0,26.9f),P(13.9f,0,16f),P(-9.6f,0,-5.8f),           // 7th
  P(-14f,0,8f),P(.4f,0,27.4f),P(9f,0,-5.5f)};                // 8th
 readonly Transform[] lost68=new Transform[LostEach68];readonly Transform[] lostGlow68=new Transform[LostEach68];
 int lostFloor68=-1,lostMask68=-1,lostItem68=-1,lostPay68;bool lostNew68,lostAim68;float lostAge68=99;Transform lostShow68;V lostFrom68;
 bool Lost68Here(int i)=>(d.lost68&(1<<(d.floor*LostEach68+i)))==0;
 int LostFound68(int f){int n=0;for(int i=0;i<LostEach68;i++)if((d.lost68&(1<<(f*LostEach68+i)))!=0)n++;return n;}
 int LostAll68{get{int n=0;for(int f=0;f<8;f++)n+=LostFound68(f);return n;}}
 void MakeLost68(){
  string[] cloth={"C4413A","3E7F9A","8A5A9E"},spot={"F7E6B8","F4F0DC","F0C95A"};
  for(int i=0;i<LostEach68;i++){
   var p=lost68[i]=Group(world,"Lost property "+i);var g=Group(p,"Bundle");g.localRotation=Quaternion.Euler(0,-24+31*i,0);g.localScale=V.one*1.28f;Shadow(p,0,.012f,0,.95f,.8f);
   Material c=Paint(cloth[i],.12f),s=Paint(spot[i],.12f);
   Ball(g,c,0,.19f,0,.27f,.20f,.25f);Ball(g,c,0,.36f,0,.10f,.075f,.09f);
   for(int k=-1;k<=1;k+=2){var ear=Ball(g,c,k*.15f,.445f,0,.145f,.050f,.075f);ear.localRotation=Quaternion.Euler(0,0,k*24);var tip=Ball(g,s,k*.245f,.485f,0,.055f,.028f,.045f);tip.localRotation=Quaternion.Euler(0,0,k*24);}
   for(int k=0;k<9;k++){float a=k*2.399f,up=.35f-.8f*((k+.5f)/9f);V n=P(Sin(a)*Sqrt(1-up*up),up,Cos(a)*Sqrt(1-up*up));var dot=Ball(g,s,n.x*.262f,.19f+n.y*.194f,n.z*.243f,.026f,.026f,.026f);dot.localScale=V.Scale(dot.localScale,P(1,1,1));}
   var tag=Group(g,"Tag",P(.05f,.235f,-.275f));tag.localRotation=Quaternion.Euler(-12,0,-7);Box(tag,Paint("F6EBCB",.08f),0,0,0,.30f,.13f,.008f);Box(tag,Paint("C5342B",.2f),0,.052f,-.002f,.30f,.022f,.008f);Word(tag,"落とし物",P(0,-.010f,-.008f),.062f,"5A2A1E");
   lostGlow68[i]=Form(p,quad,new Material(Paint("FFE08A",0,4,.6f)),P(0,.34f,0),V.one*1.2f,"Glow");
  }
 }
 void Lost68Tick(float dt){
  if(!trial||lost68[0]==null)return;
  if(lostFloor68!=d.floor||lostMask68!=d.lost68){lostFloor68=d.floor;lostMask68=d.lost68;}
  bool lit=d.floor>d.bottom&&!HealsHere68(d.floor);
  for(int i=0;i<LostEach68;i++){
   bool on=!d.rooftop&&!riding&&recall68<0&&Lost68Here(i);if(lost68[i].gameObject.activeSelf!=on)lost68[i].gameObject.SetActive(on);if(!on)continue;
   lost68[i].localPosition=lostAt68[d.floor*LostEach68+i];
   float beat=Pow(.5f+.5f*Sin(Time.time*2.1f+i*1.9f),3);var h=lostGlow68[i];h.rotation=roomCam.transform.rotation;h.localScale=V.one*(lit?.9f+.75f*beat:.45f+.45f*beat);
  }
  lostAge68+=dt;
  if(lostShow68){
   if(lostAge68>3.6f||AtDesk||riding||menu!=Page.None||d.rooftop){Destroy(lostShow68.gameObject);lostShow68=null;return;}
   var c=roomCam.transform;float u=Smooth(lostAge68/.55f),bye=Smooth((3.6f-lostAge68)/.35f);V to=c.position+c.forward*1.25f-c.up*.04f;
   lostShow68.position=V.Lerp(lostFrom68,to,u)+V.up*.35f*Sin(PI*u);lostShow68.rotation=Quaternion.Euler(0,c.eulerAngles.y+180+Lerp(0,430,Smooth(lostAge68/1.5f))+Max(0,lostAge68-1.5f)*22,0);lostShow68.localScale=V.one*.42f*u*bye;
  }
 }
 bool PickLost68(int i){
  if(i<0||i>=LostEach68||!Lost68Here(i))return false;
  int first=First63(d.floor),id=-1,least=99;int start=Next(5);for(int k=0;k<5;k++){int c=first+1+(start+k)%5;if(d.item63[c]<least){least=d.item63[c];id=c;}}
  d.lost68|=1<<(d.floor*LostEach68+i);lostNew68=d.item63[id]==0;d.item63[id]++;lostItem68=id;selected63=id;lostPay68=Max(1,(int)Min(1.2e9f,25*Base63*Mult63));Earn68(lostPay68,false);
  lostAge68=0;lostFrom68=lost68[i].position+V.up*.3f;if(lostShow68)Destroy(lostShow68.gameObject);lostShow68=Instantiate(shelfItem63[id],world);lostShow68.gameObject.SetActive(true);lostShow68.localScale=V.zero;
  RefreshShelf63();dirty=true;Save();target=0;hint="";Voice63("swap",.6f,1.1f);Voice63("ding",.5f,1.15f);return true;
 }
 void Lost68Hud(){
  if(d.rooftop||riding||opening!=0||AtDesk||menu!=Page.None)return;
  if(lostAge68<4.6f&&lostItem68>=0){
   float a=Smooth(lostAge68/.3f)*Smooth((4.6f-lostAge68)/.35f),w=CardW68,h=118,x=CardX68(w),y=76;int id=lostItem68,e=Entry63(id);
   Pad(x+4,y+6,w,h,"2A1410",.45f*a,6);Pad(x,y,w,h,"F7EBCD",a,6);Pad(x,y,9,h,"C5342B",a,3);
   if(a>.6f){Txt(itemName63[id]+(lostNew68?"":"　 "+d.item63[id]+"つ目"),x+26,y+9,w-190,38,24,"843428",true);Txt(itemDate63[id][e],x+w-176,y+12,160,32,16,"7A5A48");Txt(itemLine63[id][e],x+26,y+48,w-46,34,19,"412D22",true);
    Txt("落とし物の中から　　もらえるコイン ＋5%　　＋"+Coin68(lostPay68)+" コイン",x+26,y+h-34,w-46,28,16,"1F6B66",true);}
  }
  int have=LostFound68(d.floor);if(have>=LostEach68)return;bool lit=d.floor>d.bottom;if(!lit&&have==0&&LostAll68==0)return;
  string way="";if(lit){int near=-1;float best=1e9f;for(int i=0;i<LostEach68;i++)if(Lost68Here(i)){V g=lostAt68[d.floor*LostEach68+i]-eye;g.y=0;if(g.magnitude<best){best=g.magnitude;near=i;}}if(near>=0){V g=lostAt68[d.floor*LostEach68+near]-eye;float a=DeltaAngle(yaw,Atan2(g.x,g.z)*Rad2Deg);way="　　"+(Abs(a)<24?"↑":Abs(a)>152?"↓":a<0?"←":"→")+" "+CeilToInt(best)+" m";}}
  PatchAt(ticketBlue,new Rect(20,148,lit?262:176,34));Txt("落とし物　"+have+" / "+LostEach68+way,30,148,lit?242:156,34,16,lit?BoardLemon:Paper);
 }
}
