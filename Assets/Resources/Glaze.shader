Shader "Capsule/Glaze" {
Properties { _MainTex("Label",2D)="white"{}  _Tint("Tint",Color)=(1,1,1,1) _Gloss("Gloss",Float)=0.4 _Kind("Kind",Float)=0 _Depth("Depth",Float)=1 _Sides("Sides",Float)=2 _Care("Care",Float)=0 _Era("Era",Float)=0 }
SubShader {
 Tags { "RenderType"="Opaque" }
 Pass {
 Cull [_Sides] ZWrite [_Depth]
 Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 struct vin { float4 v:POSITION; float2 motion:TEXCOORD1; float3 n:NORMAL; float2 uv:TEXCOORD0; float4 col:COLOR; };
 struct vout { float4 p:SV_POSITION; float3 n:TEXCOORD0; float3 w:TEXCOORD1; float2 uv:TEXCOORD2; float4 col:COLOR; };
 float4 _Tint; float _Gloss,_Kind,_Care,_Era;
 sampler2D _MainTex; float _MovingPile;
 vout vert(vin i) {
 if(_Kind==6 && i.uv.y>-2 && _MovingPile>.5)
   i.v.xyz+=tex2Dlod(_MainTex,float4(i.motion,0,0)).xyz;
 vout o; o.p=UnityObjectToClipPos(i.v);o.w=mul(unity_ObjectToWorld,i.v).xyz;
 o.n=UnityObjectToWorldNormal(i.n);o.uv=i.uv;o.col=i.col;return o;}
 float _Annex,_Tour,_RoofAge,_SummerDeck;
 sampler2D _ArcadeRoom,_Polish;
 float4x4 _FloorVP;
 float hash21(float2 p){float3 t=frac(p.xyx*.1031);t+=dot(t,t.yzx+33.33);return frac((t.x+t.y)*t.z);}
 float grain(float2 p){
  float2 b=floor(p),f=frac(p);f=f*f*(3-2*f);
  return lerp(lerp(hash21(b),hash21(b+float2(1,0)),f.x),lerp(hash21(b+float2(0,1)),hash21(b+1),f.x),f.y);
 }
 float3 room(float3 r,float m){
  float2 uv=float2(.5+atan2(r.x,r.z)*.159155,.5+asin(clamp(r.y,-.999,.999))*.31831);
  return tex2Dlod(_ArcadeRoom,float4(uv,0,m)).rgb;
 }
 sampler2D _Odori59;
 sampler2D _DeckMap,_Surfaces,_DeckSky,_RiverView; float _RiverEra,_RiverTime,_FestivalView,_LowWindow,_RiverScale,_RiverShift;
#include "August62.cginc"
 // One direction-based skyline for the roof, windows and kiosk reflections.
 float3 RiverView(float3 ray){
  float u=.102+atan2(-ray.x,ray.z)*.318309886;
  u=.5+(u-.5)*_RiverScale+_RiverShift;
  float v=.585-_LowWindow+(.85+.31*_FestivalView)*_RiverScale*asin(clamp(ray.y,-1,1));
  float2 st=float2(1-abs(frac(u*.5)*2-1),clamp(v,.004,.996));
  float3 sky=Sky62(tex2D(_RiverView,st).rgb,st,ray);
  if(_Summer62==4){
   float2 townUV=float2(.5+(st.x-.5)*.59,.64+(st.y-.711)*.8);
   float3 farCity=Sky62(tex2D(_RiverView,townUV).rgb,townUV,ray);
   sky=lerp(tex2D(_Matsuri62,st).rgb,farCity,smoothstep(.652,.762,st.y));
  }
  float dx=abs(st.x-.5);
  if(_RiverEra==4 && dx<.26 && v<.52 && v>0){
   float2 q=(st-float2(.24,0))/.52;
   float4 actors=tex2D(_Odori59,q);
   float platform=(1-smoothstep(.044,.05,abs(st.x-.504)))*smoothstep(.125,.145,v);
   float rear=smoothstep(.158,.181,v)*platform;
   float x=st.x-.505;
   float extent=.322+.009*smoothstep(.04,.19,abs(x));
   float erase=(1-smoothstep(.231,.237,abs(x)))*(1-smoothstep(extent,extent+.026,v))*(1-platform);
   float2 soil=float2(.167+.079*abs(frac(st.x*4.6)*2-1),.014+.106*abs(frac(v*3.35)*2-1));
   float3 earth=tex2D(_Matsuri62,soil).rgb*(1.05+.37*(1-smoothstep(.02,.25,abs(x))));
   float stripe=(1-smoothstep(.171,.193,v))*platform;
   sky=lerp(sky,tex2D(_Matsuri62,float2(st.x,.202+v*.025)).rgb,stripe);
   sky=lerp(sky,earth,erase);
   sky=sky*(1-actors.a*(1-rear))+actors.rgb*(1-rear);
  }
  float width=_RiverEra==5?.054+.45*max(0,.47-v):_RiverEra==6?.041+.32*max(0,.47-v):.093;
  float band=1-smoothstep(width*.68,width,dx);
  band*=smoothstep(.02,.07,v)*(1-smoothstep(.426,.471,v));
  if(_RiverEra==4)band=smoothstep(.55,.572,v)*(1-smoothstep(.625,.643,v));
  else if(_RiverEra!=5&&_RiverEra!=6)band=(1-smoothstep(.062,.096,dx))*smoothstep(.475,.51,v)*(1-smoothstep(.525,.55,v));
  if(band>.001){
   float u1=st.x*156;
   float phase=v*480+3*sin(u1*.7+v*42+_RiverTime*1.35);
   float wave=sin(phase+_RiverTime*3.8)+.7*cos(phase*1.81+u1*1.9-_RiverTime*2.9)+.35*sin(u1*4.1+v*800+_RiverTime*5);
   float3 light=_RiverEra==4||_RiverEra==3?float3(1,.59,.15):float3(.65,.86,1);
   sky+=band*(.041*sky*wave+light*.36*smoothstep(1.56,2.1,wave));
  }
  sky=lerp(sky,Sky62(tex2D(_RiverView,float2(.04,.982)).rgb,float2(.04,.982),ray),smoothstep(.89,1.01,v));
  return lerp(sky,lerp(float3(.31,.33,.34),float3(.24,.13,.068),_FestivalView),1-smoothstep(-.04,.065,v));
 }
 float4x4 _SunLocal;
 float4 _Years; float _Patina; float4 _Heal,_Shine67; static float mend=1,edge63=0,era70=0; float4 _Round70[24]; float4 _Rounds70;
 // The day a floor comes back: what the ring has passed is as it used to be.
 void Heal63(float3 w){mend=1;edge63=0;if(_Heal.w<.5||_Heal.w>.5&&_Era>.5&&(w.y<-.5||w.y>5.7))return;float away=length(w.xz-_Heal.xy)+.35*w.y+1.5*(grain(w.xz*1.1+w.y*.7)-.5)-_Heal.z;mend=smoothstep(-.25,.55,away);edge63=exp(-abs(away)*1.9)*(1-smoothstep(24,36,_Heal.z));}
 // The small rounds of the old days that a thing from a capsule opens: on the floor that is still closed, or on the roof.
 void Mend63(float3 w){
  Heal63(w);era70=_Heal.w>.5&&w.y>-.5&&w.y<5.7?1:0;int n=(int)_Rounds70.x;if(n<1)return;float h=w.y-_Rounds70.y;if(h<-.5||_Rounds70.z<.5&&h>5.7)return;
  era70=1;float rough=grain(w.xz*1.7+w.y*.9)-.5;
  [loop]for(int k=0;k<n;k++){float4 b=_Round70[k];float away=length(w.xz-b.xy)+(_Rounds70.z>.5?0:.2*max(0,h))+.5*rough-b.z;mend=min(mend,smoothstep(-.10,.22,away));edge63=max(edge63,b.w*exp(-abs(away)*3.2));}
 }
 float3 PeriodLight(float3 c,float3 w,float2 uv,float nv){
  if(abs(_WorldSpaceCameraPos.z+5.1)<.2 && abs(_WorldSpaceCameraPos.y-.55)<.1)return c;
  float f=_Years.x,age=_Years.y*lerp(_Shine67.z,1,mend);
  float outside=step(18.25,-w.x)+step(36.25,w.x)+step(19.4,abs(w.z-11));
  outside=saturate(outside);
  bool inside67=_Lamp63>.5&&outside<.5&&_SummerDeck<.5;float hour67=f;if(inside67)f=7;
  float dusk=_Summer62>=0?0:saturate(1-abs(f-3));
  float late=(1-_SummerDeck)*saturate(f-6);
  float noon=_Summer62>=0?0:saturate(1-abs(f-5));
  float afternoon=saturate(1-abs(f-2));
  c*=1+late*float3(.07,.009,-.074)+noon*float3(.03,.047,.06)+afternoon*float3(.029,.009,-.025);
  float night=saturate(1-abs(f-4));
  float rain=saturate(1-abs(f-6));
  float bleach=noon;
  float light=dot(c,float3(.299,.587,.114));
  float2 patch=w.xz+w.y*float2(.91,.57);
  float dirt=grain(patch*1.34)*.54+grain(patch*5)*.28+grain(patch*27)*.18;
  float blemish=smoothstep(.48,.72,dirt);
  c=lerp(c,light.xxx,saturate(age*.67+bleach*.19+rain*.14));
  c*=lerp(float3(1,1,1),float3(.48,.562,.59),age);
  if(outside<.5 && _Kind!=6){
    c=lerp(c,c*float3(.43,.333,.259),age*blemish);
    c+=float3(.13,.108,.083)*age*smoothstep(.6,.67,dirt);
    if(_Kind==3)c*=1-age*.9*step(.35,hash21(floor(w.xz)));
  }
  float lamp63=_Lamp63*rain*(1-outside)*(1-smoothstep(.25,.42,_Patina*lerp(_Shine67.z,1,mend)));
  c*=lerp(float3(1,1,1),float3(.87,.965,1.06),rain*(1-lamp63));
  if(lamp63>.001){
   float2 cell=(frac((w.xz-float2(0,11))/float2(5.2,4.6)+.5)-.5)*float2(5.2,4.6);float pool=exp(-dot(cell,cell)*.34),low=smoothstep(3.6,.2,w.y);
   float g63=dot(c,float3(.299,.587,.114));float3 cosy=lerp(c,g63*float3(1.08,1.0,.90),.14)*float3(1.17,1.045,.89);
   cosy*=1.02+.26*pool*low;cosy+=float3(.045,.024,.004)*(.35+pool*low);
   c=lerp(c,cosy,lamp63);
  }
  c*=lerp(float3(1,1,1),float3(1.081,.904,.774),dusk);
  c+=float3(.138,.054,.012)*dusk*(1-smoothstep(-17,4,w.x));
  c*=lerp(float3(1,1,1),float3(.81,.843,.951),night);
  if(outside>.5){
   float3 lit=float3(.98,.662,.281)*step(.52,hash21(floor(w.xy)+floor(w.zy)));
   float3 city=c*float3(.142,.168,.344);
   if(_Kind==26)city+=step(.74,light)*step(.83,hash21(floor(uv*float2(425,160))))*step(uv.y,.48)*float3(1,.74,.397);
   else if(_Gloss>.7)city+=lit;
   c=lerp(c,city,night);
   c=lerp(c,float3(.55,.615,.65),rain*.32);
   if(_Kind>=81&&_Kind<=84){
    c+=night*float3(.87,.55,.24)*smoothstep(.57,.87,light);
    c*=1+float3(.21,.092,.025)*dusk;
   }
   float2 drops=float2(w.z+.08*w.y,w.y+_Time.y*9)*float2(16,.85);
   float drizzle=step(.81,hash21(floor(drops)))*step(.93,frac(drops.x));
   c+=rain*drizzle*.23;
  }
  if(_Kind==3)c=lerp(c,float3(.98,.68,.32),night*.66);
  if(_SummerDeck<.5 && outside<.5 && _Kind!=3 && _Kind!=6 && _Kind!=4 && w.y>-.1 && w.y<5.32){
   float2 aisle=abs(w.xz-float2(0,11));
   float edge=(1-step(18.1,w.x))*smoothstep(13.6,15.6,aisle.x)*(1-smoothstep(12.8,14.1,aisle.y));
   float span=abs(frac((w.z-11)/3.82+.5)-.5)*3.82;
   float beam=exp(-span*span*.68)*exp(-abs(w.y-1.57)*.41);
   float cabinet=exp(-abs(w.y-.89)*6)*smoothstep(15.2,15.57,aisle.x);
   float cornice=exp(-abs(w.y-2.91)*7);
   c*=1+edge*(float3(.48,.333,.162)*beam-.14-.13*cabinet-.19*cornice);
   if(w.x>18.1&&_Kind<64){float2 litArea=frac((w.xz-float2(20.71,11))/float2(4.27,4.08)+.5)-.5;c*=float3(.87,.845,.802)+float3(.31,.266,.211)*exp(-dot(litArea,litArea)*5);}
   c+=edge*float3(.143,.093,.042)*exp(-abs(w.y-2.8)*2.14)*beam;
   float glass=smoothstep(16.85,17.91,aisle.x)*edge;
   c*=1-glass*.315;
   float sunlight=(_Summer62==3||_Summer62==2||_Summer62==5||_Summer62==1?0:1)*saturate((-w.x-9)*.148)*(1-night)*(1-rain*.79)*(inside67&&(hour67==6||hour67==4)?0:1);
   float slit=smoothstep(.038,.089,abs(frac((w.z+(.24+.24*dusk-.13*noon)*w.x+.46*w.y)/1.79)-.5));
   float pane=smoothstep(.018,.035,abs(frac((w.x-.41*w.y)*.36)-.5));
   float sun=sunlight*slit*pane;
   c*=1-.095*sunlight+.27*sun;
   c+=float3(.126,.098,.056)*sun;
   float _PatinaHere=_Patina*lerp(_Shine67.z,1,mend);
   if(_Kind==3&&inside67&&(w.y>3.2||w.x>13.5||w.x<-13.5||w.z>14))c*=1-.72*smoothstep(.02,.30,_PatinaHere)*step(.22,hash21(floor(w.xz*.42)));
   if(_PatinaHere>.001 && (_Kind==0||_Kind==7||_Kind==10||_Kind==22||_Kind==23||_Kind==50)){
    float2 st=w.xz+w.y*float2(.67,1.08);
    float pitted=.51*grain(st*2.1)+.29*grain(st*9)+.14*grain(st*39)+.06*grain(st*104);
    float base=1-smoothstep(0,.42,w.y);
    float runoff=grain(float2((w.x+w.z)*18,w.y*.7));
    float damp=_PatinaHere*(.48+.31*base+.21*step(3.25,w.y)+.14*runoff);
    if(_Kind==7)damp*=.74;
    if(_Gloss>.63)damp+=.09*_PatinaHere;
    float mask=smoothstep(.91-.55*damp,.94-.55*damp,pitted);
    float edge=smoothstep(.87-.55*damp,.91-.55*damp,pitted)-mask;
    float3 ox=_Kind==7?c*.59:(_Gloss>.55?float3(.48,.232,.102)*(.49+runoff):lerp(float3(.29,.174,.093),float3(.68,.61,.53),pitted));
    if(_Kind==7)c*=1-_PatinaHere*.21*smoothstep(.29,.63,pitted);
    c=lerp(c,ox,mask*_PatinaHere*.87)*(1-edge*_PatinaHere*.31);
    c*=1-.23*damp*grain(st*33);
   }
  }
  if(inside67&&w.y>-.2&&w.y<5.6){
   float shine=_Shine67.x*(1-mend)+_Shine67.y*mend;
   if(shine>.001&&_Kind!=4){
    float g67=dot(c,float3(.299,.587,.114));c=lerp(g67.xxx,c,1+.26*shine);
    float3 lift=float3(1.045,1.03,.995);c*=lerp(float3(1,1,1),lift*1.11,shine*(_Kind==6?.35:.8));
    float2 lamp=(frac((w.xz-float2(0,11))/float2(4.76,4.23)+.5)-.5)*float2(4.76,4.23);c+=float3(.075,.062,.040)*shine*exp(-dot(lamp,lamp)*.42)*smoothstep(3.9,.1,w.y);
    if(_Gloss>.5&&(_Kind==0||_Kind==10||_Kind==7)){float2 cell=(w.xz+w.y*float2(1.31,.77))*9;float2 id=floor(cell),at=frac(cell)-.5;float r=hash21(id);float tw=pow(saturate(sin(_Time.y*(1.1+r)+r*40)),24)*step(.93,r);c+=float3(1,.93,.72)*shine*tw*exp(-dot(at,at)*46)*1.1;}
   }
  }
  return Light62(c,w,outside,_Kind)*(1-.56*_Years.w)+float3(1,.70,.28)*edge63*.85;
 }
 // years of sun have taken the colours of a poster, and its lower corner is gone
 float3 Torn67(float3 c,float2 uv,float3 w){
  float s=grain(w.xz*.7+w.y*.3+3.1),x=s>.5?uv.x:1-uv.x,tear=.62*s*x+.16*grain(float2(uv.x*6,s*9))+.05*grain(float2(uv.x*31,s*7))-.06;
  clip(uv.y-tear);float g=dot(c,float3(.299,.587,.114));c=lerp(c,g*float3(.98,.93,.80)+.10,.66);c*=.80+.25*grain(uv*float2(5,9)+s*4);
  return lerp(float3(.86,.81,.68),c,smoothstep(.0,.022,uv.y-tear));}
 half4 frag(vout i, float face:VFACE):SV_Target {
 Mend63(i.w);
 if(_Era>.5&&era70>.5)clip(_Era<1.5?.5-mend:mend-.5);   // the ring of light changes the closed shop for the open one
 float3 n=normalize(i.n)*sign(face),v=normalize(_WorldSpaceCameraPos-i.w),r=reflect(-v,n);
 if(_SummerDeck>.5 && _Kind!=47 && _Kind!=90 && i.w.y < -15 && (abs(i.w.x)>32 || abs(i.w.z-11)>32))discard;
  if(_Kind==90){
  float code=round(i.col.a*255);
  float3 paint=i.col.rgb;
  if((_RiverEra>=6||_Summer62>=0)&&code==2)paint=float3(.73,.76,.78);
  if((_RiverEra>=6||_Summer62>=0)&&code==3)paint=float3(.08,.45,.5);
  float3 sun=_RiverEra==4?float3(.29,.27,.37):_RiverEra==6?float3(.72,.75,.79):_RiverEra==3?float3(1,.79,.58):float3(1,1,1);
  float3 color=paint*sun*(.64+.35*n.y+.11*n.x-.13*n.z);
  if(_RiverEra==4 && i.w.x < -76)color+=float3(.085,.028,.008);
  if(_Summer62==3)color*=float3(.31,.5,.76);if(_Summer62==5)color*=float3(1,.76,.5);
  if(code==1)color=paint;
  if(code==4&&(_RiverEra==4||_RiverEra==6||_RiverEra==3))color=float3(1,.77,.39)*(.78+.21*sin(i.w.y*4));
  float haze=smoothstep(37,118,abs(i.w.z-40));
  float3 air=_RiverEra==4?float3(.12,.13,.19):float3(.62,.69,.75);
  return float4(lerp(color,air,.08+haze*.25),1);
 }
 float nv=saturate(dot(n,v)),fr=pow(1-nv,4);
 float3 L=normalize(float3(-.48,.87,-.38));
 float l=saturate(dot(n,L)*.58+.42);
 float a=_Tint.a;
 float2 surf=i.w.xz+i.w.y*float2(.73,1.3);
 float fleck=hash21(floor(surf*960));
 float pores=grain(surf*146);
 float wear=grain(surf*7);
 float3 sky=room(r,lerp(3.8,1.0,saturate(_Gloss))+.4*wear);
 float3 spec=sky*(.19+.44*sky)+1.16*pow(saturate(sky),float3(7,7,7));
 float3 key=float3(1.0,.99,.98)*(.48+.55*l)+float3(.10,.145,.185)*saturate(n.x+.2);
 float3 c=_Tint.rgb*key;
 float dist=length(i.w-_WorldSpaceCameraPos);
 float grit=(fleck-.5)*.012+(pores-.5)*.021+(wear-.5)*.026;
 c+=grit*smoothstep(0,1,3-dist*.28);
 float spots=sky.g*sky.g;
 float strip=fr;
 if(_Kind==0||_Kind==10||_Kind==50){
   float gl=saturate(_Gloss);
   float3 hue=_Tint.rgb;
   float cut=grain(float2(surf.x*53,surf.y*456+surf.x*120));
   float scratch=smoothstep(.86,.965,cut)*smoothstep(.37,.63,wear)*saturate(2-dist*.17);
   c+=spec*(.07+.49*gl*gl+fr*.53)+fr*(.08+.11*gl);
   c+=float3(.16,.09,.045)*pow(saturate(dot(r,L)),58)*gl;
   c+=grit*.25+scratch*.071;
   if(_Kind==10){
    c=hue*(.12+.14*l+sky*(.74+.39*sky))+spec*.27+grit+scratch*.28;
   }
   if(i.w.z>0&&i.w.y>.85&&i.w.y<.875)c*=1-.46*exp(-2.5*length(i.w.xz-float2(1.61,1)));
 }
 if(_Kind==8){
   float3 printCol=tex2D(_MainTex,i.uv).rgb;
   c=printCol*(.81+.26*smoothstep(.84,.89,i.uv.y))+.13*spec;
 }
 if(_Kind==9){
   
   c=_Tint.rgb*(.39+1.08*nv*nv)+sky*.22+fr*.10+pow(nv,13)*.24;
 }
 if(_Kind==11){
   float2 uv=i.w.xz;
   float2 cell=abs(frac(uv*float2(.42,.21))-.5);
   c=float3(.127,.115,.11)*(.49+.4*grain(uv*2)+.18*grain(uv*27));
   c*=1-.6*smoothstep(.47,.49,max(cell.x,cell.y));
   c+=float3(.14,.13,.12)*exp(-1.4*abs(frac((uv.x+28)/7+.5)-.5)*7);
 }
 if(_Kind==1){
   c=lerp(float3(.91,.71,.84),float3(.6,.87,1),saturate(n.y)) + spec*.75;
   a=saturate(a+fr*.76+spots*.78+strip*.30+pow(saturate(dot(r,L)),7)*.12);
 }
 if(_Kind==2){
   float band=abs(sin(36*i.uv.x-0.45*i.uv.y+1+.1*pores));float s=smoothstep(.965,.998,band);
   float edge=smoothstep(.415,.49,abs(i.uv.y-.5));
   a=saturate(.12+s*.31+edge*.43+fr*.28+spots*.82+grit);c=.55+sky*.78+edge*.15;
 }
 if(_Kind==3){ c=_Tint.rgb; }
 if(_Kind==4){float m=length((i.uv-.5)*2); a*=1-smoothstep(.17,1,m);c=_Tint.rgb;}
 if(_Kind==5){ c=_Tint.rgb*(float3(.55,.46,.47)+l*float3(.44,.53,.5))+.052*fr;
   float2 grid=i.uv*float2(70,68); float w=1-saturate(length(fwidth(grid))); c+=w*.013*sin(grid.x*6.28)*cos(grid.y*6.28);
 }

 if(_Kind==6){
  if(i.uv.y< -2){
   float r=length(i.uv+float2(0,4));clip(.99-r);
   return float4(.035,.012,.047,.84*(1-smoothstep(.12,1,r)));
  }
  float yy=i.uv.y;
  float3 resin=lerp(i.col.rgb,float3(.995,.99,.97),smoothstep(-.006,.006,yy));
  float seam=abs(yy);
  float aa=min(.023,fwidth(yy)*.5);
  float ring=1-smoothstep(.004,.012+aa,seam);
  float lip=1-smoothstep(.004,.011+aa,abs(seam-.024));
  float dark=1-smoothstep(.002,.008+aa,abs(yy+.055));
  float occl=i.col.a*(.50+.49*smoothstep(-.63,.58,n.y));
  if(_Gloss>1.5){occl=i.col.a*(.92+.07*n.y);key=max(key,.86+.14*l);}   // lit from below by the lamps of the spiral
  c=resin*key*(.72+.28*nv)*occl;
  c+=((.42+fr*.48)*spec+fr*.145)*(.18+.82*occl);
  c*=1-.83*ring-.52*dark;c+=lip*(.035+.16*l);
  c+=grit*saturate(2-dist*.19);
  float2 hole=float2(frac(i.uv.x*6)-.5,(yy-.937)*9);
  c*=1-.86*(1-smoothstep(.047,.084,length(hole)))*saturate(2-dist*.25);
 }
 if(_Kind>=73 && _Kind<=80){
   float id=_Kind-73;
   float2 uv=(float2(fmod(id,4),1-floor(id*.25))+.024+.952*i.uv)*float2(.25,.5);
   float3 fair=tex2D(_MainTex,uv).rgb*(.93+.08*nv);if(_Era>1.5)fair=Torn67(fair,i.uv,i.w);
   return float4(PeriodLight(fair,i.w,i.uv,nv),1);
 }
 if(_Kind==72)return float4(RiverView(-v),1);
 if(_Kind>=64&&_Kind<=71){
  float f=_Kind-64;
  float2 q=i.w.xz-float2(27,11);
  float2 p=q;
  float3 base=_Tint.rgb;
  float warm=grain(q*1.46);
  float2 uv=abs(frac(q*float2(.184,.68))*2-1);
  float3 oak=tex2Dlod(_Surfaces,float4(.509+.48*uv,0,clamp(log2(max(.1,dist*.56)),0,5))).rgb;
  float2 grid=abs(frac(p)-.5);
  float seam=smoothstep(.484,.498,max(grid.x,grid.y));
  float lane=abs(abs(q.y)-9);
  if(f==0){
   float ring=length(q);
   c=lerp(float3(.84,.807,.704),float3(.63,.69,.623),.5+.5*cos(floor(q.x)*3.14159+floor(q.y)*3.14159));
   c*=.94+.092*warm-.15*seam;
   if(abs(ring-3.1)<.13||lane<.12||abs(abs(q.x)-7.3)<.11)c=base;
   if(abs(ring-3.36)<.046||abs(lane-.21)<.03)c=float3(.8,.59,.28);
  }else if(f==1||f==3||f==6){
   float2 plank=p*float2(.37,4.35);
   plank.x+=hash21(floor(plank.yy));
   float2 g=abs(frac(plank)-.5);
   c=oak*float3(.91,.958,.97)*(.848+.186*hash21(floor(plank))-.27*smoothstep(.466,.499,max(g.x,g.y)));
   if(f==1)c=lerp(c,float3(.956,.89,.72),.41);
   if(f==6&&lane<1.31)c=abs(lane-1.14)<.045?float3(.88,.68,.31):base*(.73+.24*pores);
   if(f==3&&abs(abs(q.x)-3.79)<2.66&&min(abs(abs(q.y)-4.26),abs(abs(q.y)-14.476))<2.14)c=float3(.62,.293,.153)*(.75+.28*warm+.121*pores);
  }else if(f==2){
   c=lerp(float3(.835,.657,.597),base,.24+.086*warm)*(.87+.19*pores);
   if(lane<1.31)c=float3(.91,.826,.68)*(.946+.05*warm);
  }else if(f==4){
   c=float3(.22,.279,.326)*(.85+.18*warm-.23*seam);
   if(abs(lane-1.43)<.034)c=float3(.42,.793,.88);
  }else if(f==5){
   c=lerp(float3(.92,.78,.472),float3(.85,.42,.272),step(.5,hash21(floor(q*.625))))*(1-.12*seam);
   if(lane<1.25)c=abs(lane-.97)<.045?float3(.979,.796,.362):float3(.216,.51,.52);
  }else{
   float2 dia=abs(frac(float2(q.x+q.y,q.x-q.y)*.54)-.5);
   c=float3(.156,.127,.24)*(.86+.28*pores);
   if(min(dia.x,dia.y)<.023)c=float3(.343,.205,.375);
   if(abs(lane-1.26)<.07)c=float3(.19,.717,.664);
   if(abs(lane-1.43)<.025)c=float3(1,.617,.236);
  }
  float2 pool=abs(frac(float2((q.x+6.29)/4.27,q.y/4.08)+.5)-.5);
  c*=.829+.227*exp(-dot(pool,pool)*8);
  c*=1-.48*exp(-max(0,min(9-q.x,19-abs(q.y)))*2.8);
  if(f!=4&&f!=7&&f!=5)c+=float3(.215,.191,.146)*smoothstep(3.1,8,q.x)*smoothstep(.017,.058,abs(frac((q.y-.47*q.x)/2)-.5));
  float4 clipPos=mul(_FloorVP,float4(i.w,1));
  float2 uvR=clipPos.xy/max(.001,clipPos.w)*.5+.5;
  c=lerp(c,tex2Dlod(_Polish,float4(uvR,0,2.28)).rgb,(f==2||f==7)?.039:.12+.12*fr);
  float ambient=tex2D(_MainTex,(q+float2(9,19))/float2(18,38)).r;
  c*=1-.64*ambient;
  float2 spot=frac((q+float2(6.29,0))/float2(4.27,4.08)+.5)-.5;
  c*=.869+.388*exp(-10*dot(spot,spot));
  c+=grit;
 }
 if(_Kind==89||_Kind==47)return float4(RiverView(-v),1);
 if(_Kind>=81&&_Kind<=88){
  float idx=fmod(_Kind-81,4);
  float2 st=(float2(fmod(idx,2),1-floor(idx*.5))+.007+.986*i.uv)*.5;
  float3 shop=tex2D(_MainTex,st).rgb;
  if(_Kind>=85)return float4(shop*(1-_RoofAge*.2)+spec*.07,1);
  return float4(PeriodLight(shop,i.w,i.uv,nv),1);
 }
 if(_Kind==26)return float4(RiverView(-v),1);
 if(_Kind==62){c=float3(.46,.67,.72)+spec*.7+fr*.4; a=.097+.39*fr+.15*spots;}
 if(_Kind==27){
  c=lerp(float3(.38,.63,.65),float3(.91,.98,1),nv)+spec*.92;
  a=saturate(.083+.64*fr+.5*spots+.42*pow(abs(sin(i.uv.x*51)),28));
 }
 if(_Kind==28){
  float curd=grain(surf*83+wear*2);
  c=_Tint.rgb*(.46+.57*l)*(.95+.12*curd+.067*grit)+.075*spec;
  c.gb*=.87+.19*curd+.055*pores;
 }
 if(_Kind==29){
  float2 cell=i.uv*float2(63,33);
  float bub=(1-smoothstep(.038,.112,length(frac(cell)-.5)))*step(.73,hash21(floor(cell)));
  c=lerp(float3(.005,.22,.095),float3(.24,.84,.28),nv*nv)*(.62+.45*i.uv.y)+.26*spec+.19*fr+.25*bub;
 }
 if(_Kind==46){
  float rib=abs(i.uv.x-.5);
  float vein=pow(abs(sin(73*i.uv.y-13*rib)),17);
  c=_Tint.rgb*(.53+.51*l+.13*vein+.13*wear)+float3(.18,.19,.069)*(1-smoothstep(.002,.019,rib))+.09*spec;
 }
 if(_Kind>=30&&_Kind<46){
  float idx=_Kind-30;
  float2 at=float2(fmod(idx,4),3-floor(idx*.25));
  float2 coords=idx>=12?frac(i.uv*float2(2,3)):i.uv;
  float3 print=tex2D(_MainTex,(at+.021+.958*coords)*.25).rgb;
  float textile=step(12,idx);
  float3 result=print*lerp(.82+.18*l,.52+.55*l,textile)+spec*(.12-.10*textile)+grit;if(_Era>1.5)result=Torn67(result,i.uv,i.w);
  return float4(PeriodLight(result,i.w,i.uv,nv),1);
 }
 if(_Kind==25){
  float2 q=i.uv*2-1;
  float frame=smoothstep(.76,.997,pow(pow(abs(q.x),6)+pow(abs(q.y),6),.16667));
  float3 refl=room(normalize(r+float3(.22*q.x,.24*q.y,0)),2.6);
  c=lerp(float3(.117,.167,.167)+refl*.313+float3(.095,.126,.142)*smoothstep(.38,.54,i.uv.y),float3(.045,.042,.039),frame);
 }
 if(_Kind==22){
  float2 q=i.w.xz;
  float2 st=abs(frac((q+.305)/float2(1.19,1.0575))-.5);
  float grout=smoothstep(.481,.499,max(st.x,st.y))*(1-smoothstep(9,22,dist));
  float2 panel=abs(frac(float2(q.x/4.76,(q.y-11)/4.23)+.5)-.5);
  float pool=exp(-dot(panel*float2(3,5),panel*float2(3,5)));
  c=_Tint.rgb*(.68+.33*pool-.17*grout+.07*pores+grit);
 }
 if(_Kind==23){
  float2 axis=float2(dot(i.w.xz,float2(1,1)),i.w.y);
  float stripes=grain(axis*float2(5,92)+wear*2);
  float2 cutUV=abs(frac(float2((i.w.x+i.w.z)*.223,i.w.y*.623+.093*(i.w.z-i.w.x)))*2-1);
  float3 veneer=tex2Dlod(_Surfaces,float4(float2(.508,.508)+cutUV*.482,0,clamp(log2(max(.01,dist*.42)),0,5))).rgb;
  c=lerp(_Tint.rgb,veneer*float3(.71,.795,1.12),.62)*key*(.87+.25*stripes)+spec*.117;
 }
 if(_Kind==24){
  float2 yarn=i.uv*float2(145,132);
  float weave=sin(yarn.x*6.28)*sin(yarn.y*6.28);
  c=_Tint.rgb*(.36+.69*l)*(.87+.17*pores+.085*wear+.038*weave)+.12*fr+grit;
  c*=.42+.714*tex2Dlod(_Surfaces,float4(float2(.508,.008)+abs(frac(surf*.82)*2-1)*.478,0,clamp(log2(max(.01,dist*.61)),0,5))).rgb;
 }
 if(_Kind>=14&&_Kind<22){
  float id=_Kind-14;
  float2 at=float2(fmod(id,2),3-floor(id*.5));
  float3 photo=tex2D(_MainTex,(at+.02+.96*i.uv)*float2(.5,.25)).rgb;
  if(id>6.5){
   float2 pano=float2(abs(2*frac(.25+.061*i.w.z+.043*i.w.x+.021*(v.z+v.x))-1),i.uv.y*.94+.025);
   photo=tex2D(_MainTex,float2(.516+.468*pano.x,.006+.237*pano.y)).rgb;
   photo=lerp(photo,float3(.89,.956,1),.28)+.077*sky;
  }else photo*=.82+.12*smoothstep(.01,.27,i.uv.y)+.11*smoothstep(.7,1,i.uv.y);
  return float4(PeriodLight(photo+spec*.075,i.w,i.uv,nv),1);
 }
 if(_Kind==7){
  float2 q=i.w.xz,grid=q*1.22,uv=frac(grid);
  float2 grout=min(uv,1-uv);
  float groutMask=smoothstep(.001,.006,min(grout.x,grout.y));
  float odd=fmod(abs(floor(grid.x)+floor(grid.y)),2);
  float shade=hash21(floor(grid));
  float marble=grain(q*3+grain(q*21)*.26);
  float polish=grain(q*27);
  float3 stone=lerp(float3(.96,.945,.88),float3(.75,.822,.81),odd);
  float border=max(abs(q.x),abs(q.y-11));
  if(border<9.58 && border>7.12)stone=_Tint.rgb*1.04;
  if(abs(border-9.24)<.045||abs(border-7.67)<.034)stone=float3(1,.83,.46);
  if(border<5.7){
   float2 centered=q-float2(0,11);
   float radius=length(centered);
   float petals=cos(8*atan2(centered.y,centered.x+.0001));
   float petal=radius-(2.24+.93*petals);
   float3 jade=float3(.126,.361,.32),ochre=float3(.94,.689,.315);
   if(radius<3.85)stone=jade;
   if(petal<.0)stone=float3(.91,.825,.665);
   if(abs(petal)<.108||abs(radius-3.56)<.038||abs(radius-3.97)<.076||abs(radius-4.22)<.035)stone=ochre;
   if(radius<1.12)stone=ochre;
   if(radius<.917)stone=float3(.632,.221,.153);
   if(radius<.45+.189*petals)stone=ochre;
  }
  float3 stonegrain=tex2Dlod(_Surfaces,float4(float2(.008,.508)+abs(frac(q*.39)*2-1)*.478,0,clamp(log2(max(.01,dist*.64)),0,5))).rgb;
  stone*=.673+.467*stonegrain;
  stone*=.65+shade*.11+marble*.15+grit+polish*.1;
  stone*=.77+.23*saturate(1-abs(q.x)/31);
  float4 screenPos=mul(_FloorVP,float4(i.w,1));
  float2 proj=screenPos.xy/max(.001,screenPos.w)*.5+.5;
  proj+=float2(marble-.5,polish-.5)*.008;
  float3 mirror=tex2Dlod(_Polish,float4(proj,0,1.1+polish*.82)).rgb;
  float carpet=step(7.12,border)*(1-step(9.58,border));
  float2 cover=abs(frac(q*2.35)-.5);
  stone*=1-carpet*(.146+.085*step(.39,max(cover.x,cover.y))-.145*pores);
  float gleam67=_SummerDeck<.5?_Shine67.x*(1-mend)+_Shine67.y*mend:0;stone=lerp(stone,stone*1.12+.03,gleam67*(1-carpet));
  c=lerp(stone,mirror,saturate((.21+fr*.2+.04*wear)*(1+.75*gleam67)*(1-.87*_Patina*lerp(_Shine67.z,1,mend))*(1-.91*carpet)))+spec*.072;
  c*=1-.30*(1-groutMask)*(1-carpet);
  float2 loc=q;loc.y-=_Annex>0&&loc.y>11?21.5:0;
  float counter=length(max(abs(loc-float2(.67,.61))-float2(1.56,.60),0));
  float vendor=length(max(abs(q-float2(5.4,-2.1))-float2(.82,.68),0));
  float cabinet=length(max(abs(q-float2(-2.6,.22))-float2(.74,.51),0));
  if(_Tour<.5&&abs(i.w.y)<.031)c*=1-.63*exp(-min(cabinet,min(counter,vendor))*3);
  float2 pier=abs(q-float2(0,11));
  float2 column=float2(pier.x-12,min(pier.y,abs(pier.y-10)));
  c*=1-.53*exp(-3*length(max(abs(column)-.43,0)));
  c*=1-.43*exp(-max(0,min(17.75-pier.x,18.75-pier.y))*2.3)*(1-step(14,q.x)*step(6,pier.y));
  float sunbeam=smoothstep(10,15,-q.x)*smoothstep(.06,.18,abs(frac((q.y+.28*q.x)/1.79)-.5));
  c+=float3(.235,.211,.163)*sunbeam;
  float2 pool=abs(frac(float2(q.x/4.76,(q.y-11)/4.23)+.5)-.5);
  c*=.905+.116*exp(-dot(pool*2.8,pool*2.8));
  c*=1-.252*exp(-abs(border-7.29)*5)*carpet;
  c*=1-.24*exp(-abs(pier.y-17.94)*3)*step(pier.x,3.1);
  c*=1-.43*saturate((max(abs(q.x),abs(q.y-20))-29)*.6);
 }
 if(_Kind!=3&&_Kind!=4&&_Kind!=7){
  c=lerp(c,float3(.74,.82,.87),.28*smoothstep(9,52,dist));
 }
 // Sun-bleached paint, iron oxide and weathered paving on the roof.
 float3 tended=c;
 if(_RoofAge>0 && _Kind!=4 && _Kind!=3 && i.w.y>5.95){
  float2 q=surf;
  float h=i.w.y-6;
  float2 wall=float2(i.w.x+i.w.z,h);
  float nearDetail=1-smoothstep(2,9,dist);
  pores=lerp(.5,pores,nearDetail*.75);
  float field=grain(q*1.8)*.46+grain(q*7)*.29+lerp(.5,grain(q*31),.46+.54*nearDetail)*.16+pores*.09;
  float stain=grain(wall*float2(9,.74)+grain(q*6)*.27);
  float rust=smoothstep(.53,.67,field+.16*(stain-.5));
  float3 oxide=lerp(float3(.24,.108,.057),float3(.76,.38,.145),wear*.67+pores*.33);
  float3 bleached=lerp(c,float3(.84,.786,.676),.19+.25*field);
  if(h<.021 && n.y>.7){
   float2 tile=abs(frac(i.w.xz*.5+.5)-.5);
   float seam=1-smoothstep(.002,.027,min(tile.x,tile.y));
   float crack=abs(grain(q*1.5+grain(q*11)*.074+pores*.014)-.51);
   float chip=(1-smoothstep(.002,.022,crack))*smoothstep(.38,.56,grain(q*1.83+3));
   float moss=smoothstep(.56,.76,field+seam*.19);
   c=lerp(c,float3(.231,.246,.137),.76*moss);
   c*=.57+.36*wear+.22*pores-.44*seam-.48*chip-.18*rust;
   c*=1-.31*saturate(1-abs(i.w.x+6)/3.9)*smoothstep(2.8,5,i.w.z)*(1-smoothstep(9,10,i.w.z));
  }else if(_Kind==48){
   c=lerp(float3(.185,.252,.247),float3(.5,.592,.607),nv*.33+stain*.26+field*.27)+.12*fr;
   c*=1-.36*rust;
  }else if(_Kind!=49){
   float strength=smoothstep(.04,.23,max(_Tint.r,max(_Tint.g,_Tint.b))-min(_Tint.r,min(_Tint.g,_Tint.b)));
   float3 base=lerp(float3(.46,.395,.31),oxide,strength);
   float wood=grain(float2((i.w.x+i.w.z)*3,h*124+wear*2));
   if(_Kind==50)base=float3(.46,.269,.132)*(.6+wood*.8);
   float scab=smoothstep(.535,.628,field+.14*(stain-.5)+.09*saturate(1-h));
   c=lerp(bleached,base,scab*.82);
   c*=.78+.23*pores+.11*wear-.23*rust-.17*stain;
   c+=.033*(fleck-.5)*nearDetail;
   if(_Kind==51)c=lerp(_Tint.rgb*key,float3(.83,.72,.54),.21+.17*wear+.32*scab)*(.92+.08*stain);
   if(_Kind==52)c=lerp(_Tint.rgb*key,oxide,.42*scab)*(.84+.135*wear);
   if(_Kind==50){
    float paintLoss=smoothstep(.46,.64,field+.18*(wood-.5));
    c=lerp(_Tint.rgb*key*.88+.076,base,paintLoss)*(.75+.29*wood);
   }
  }
 }
 c=lerp(c,tended,max(_Care,_RoofAge>0?1-mend:0));float roofAge70=_RoofAge*mend;
 if(_Kind==53)c=_Tint.rgb*(.54+.55*grain(float2((i.w.x+i.w.z)*27,i.w.y*3)+wear)+.25*grain(surf*89))*key;
 if(_Kind==54)c=lerp(float3(.046,.148,.069),float3(.63,.8,.16),saturate(.48*l+grain(surf*2)*.57+.085*(i.w.y-10)))*(_RoofAge>.5?float3(.87,.77,.71):1);
 if(_Kind==55)c*=.87+.13*sin(1280*i.w.y)+.065*cos(580*surf.x);
 if(_Kind==56)c=lerp(float3(.076,.371,.43),float3(.77,.96,1),nv)+.6*spec+.36*fr;
 if(_Kind==50 && roofAge70<.5)c*=.68+.43*grain(float2(i.w.x*7,(i.w.y+i.w.z*.19)*148)+wear*.8);
 if(_SummerDeck>.5 && _Kind!=4 && i.w.y>5.95){
   float2 pt=i.w.xz;
   float3 sunDir=normalize(float3(-.81,1,-.46));
   float nd=saturate(dot(n,sunDir));
   float3 coord=mul(_SunLocal,float4(i.w+n*.011,1)).xyz;
   float2 st=coord.xy/56+.5;
   float reach=coord.z-.014-.025*(1-nd);
   float3 sn=mul((float3x3)_SunLocal,n);
   float2 slope=-sn.xy*sign(sn.z)/max(abs(sn.z),.34);
   float shadow=0;
   [unroll]for(int k=-2;k<=2;k++){
    [unroll]for(int j=-2;j<=2;j++){
     float sampleDepth=tex2Dlod(_DeckMap,float4(st+float2(k,j)/4096,0,0)).r;
     shadow+=step(reach+dot(slope,float2(k,j))*(56./4096.),sampleDepth)*.04;
    }
   }
   float2 planar=abs(n.y)>.65?pt:float2(i.w.x+i.w.z,i.w.y);
   float2 repeatUV=abs(frac(planar*.287)*2-1);
   float3 detail=tex2Dlod(_Surfaces,float4(.009+repeatUV*.48,0,clamp(log2(max(.01,dist*.36)),0,5))).rgb;
   float3 materialColor=c;
   if(i.w.y<6.003 && n.y>.8){
    float2 uvDeck=abs(frac(pt*.25)*2-1);
    float3 stone=tex2Dlod(_Surfaces,float4(.007+uvDeck*.483+float2(0,.502),0,clamp(log2(max(.01,dist*.59)),0,5))).rgb;
    float2 grout=abs(frac(pt*.5+.5)-.5);
    float seam=1-smoothstep(.002,.009,min(grout.x,grout.y));
    float3 modern=lerp(c,c*stone*1.49,.76);
    c=lerp(stone*(.865+.144*grain(pt*1.6)+.055*hash21(floor(pt*.5))-.39*seam),modern,roofAge70);
    c*=1-.38*exp(-4*max(0,min(max(abs(pt.x+6)-3,abs(pt.y-7)-2),max(abs(pt.x-6.5)-3,abs(pt.y-10)-2))));
   }else if(_Kind==50){
    float2 woodUV=float2(.509,.51)+.48*float2(saturate(i.uv.x),frac(i.uv.y*.93));
    float3 oak=tex2D(_Surfaces,woodUV).rgb;
    c=lerp(oak*float3(.91,.96,1.08)+.026,c,.06+.65*roofAge70);
   }else if(_Kind==51){
    c*=.35+.82*tex2Dlod(_Surfaces,float4(float2(.509,.009)+repeatUV*.48,0,1)).rgb;
   }else if(_Kind==0||_Kind==52||_Kind==10){
    c*=.45+.72*detail;
   }
   float3 cool=float3(.633,.71,.819)*(.91+.09*n.y);
   float direct=shadow*saturate(nd*1.52);
   c*=cool+direct*float3(.524,.446,.243);
   float3 h=normalize(sunDir+v);
   float polish=pow(saturate(dot(h,n)),max(8,112*_Gloss));
   c+=direct*polish*(.032+.49*_Gloss*_Gloss);
   if(_Kind==61){
    float ray=pow(abs(cos(i.uv.x*15.708)),28);
    c=lerp(float3(1,.95,.839),_Tint.rgb,smoothstep(.12,.78,i.uv.y-.16*ray))*(.71+.38*shadow);
   }
   if(_Kind==54)c=materialColor*(.61+.47*shadow+.14*abs(dot(n,sunDir)));
   if(_Kind==54)c*=.68+.33*grain(i.uv*float2(6,8))+.28*smoothstep(.44,.49,.5-abs(i.uv.y-.5));
   if(_Kind>=57 && _Kind<=60){
    float2 wuv=i.uv;
    if(_Kind==59||_Kind==60)wuv.x=.21+wuv.x*.29+step(59.5,_Kind)*.29;
    wuv.y=(_Kind==57?.51:.009)+.48*wuv.y;
    float3 interior=tex2D(_MainTex,wuv).rgb;
    float2 skyUV=float2(.5+atan2(-r.x,r.z)*.31831,clamp(.54+.84*asin(clamp(r.y,-1,1)),.01,.995));
    float3 reflection=RiverView(r);
    c=lerp(interior*(1-.57*roofAge70),reflection,.105+.3*fr+.08*roofAge70)+.028*wear;
   }
   c=lerp(c,float3(.768,.846,.907),smoothstep(11,48,dist)*.18);
 }
 return float4(PeriodLight(c,i.w,i.uv,nv),a);
 }
 ENDCG
 }
 // only how far away things are, for the shade where they meet
 Pass { Tags{"LightMode"="ShadowCaster"} Cull [_Sides] ZWrite On
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 struct vin { float4 v:POSITION; float2 motion:TEXCOORD1; float2 uv:TEXCOORD0; };
 struct vout { float4 p:SV_POSITION; float2 uv:TEXCOORD0; float3 w:TEXCOORD1; };
 float _Kind,_MovingPile,_SummerDeck,_Depth;sampler2D _MainTex;
 vout vert(vin i){if(_Kind==6 && i.uv.y>-2 && _MovingPile>.5)i.v.xyz+=tex2Dlod(_MainTex,float4(i.motion,0,0)).xyz;
  vout o;o.p=UnityObjectToClipPos(i.v);o.w=mul(unity_ObjectToWorld,i.v).xyz;o.uv=i.uv;return o;}
 float4 frag(vout i):SV_Target{
  if(_Depth<.5)discard;if(_Kind==6&&i.uv.y< -2)discard;if(_Kind==4)discard;
  if(_SummerDeck>.5 && _Kind!=47 && _Kind!=90 && i.w.y < -15 && (abs(i.w.x)>32 || abs(i.w.z-11)>32))discard;
  return 0;}
 ENDCG
 }
}
}


