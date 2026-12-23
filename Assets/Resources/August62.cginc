// Shared August sky and lighting. UVs stay fixed to the modern city, even when the weather changes.
float _Summer62, _Cross62, _Flash62;
sampler2D _Matsuri62;
float Tower62(float2 p,float mid,float halfWidth,float top){
 return (1-smoothstep(halfWidth-.0008,halfWidth+.0008,abs(p.x-mid)))*(1-smoothstep(top-.003,top+.003,p.y))*smoothstep(.642,.663,p.y);
}
float3 Sky62(float3 day,float2 uv,float3 ray){
 float f=_Summer62;
 if(f<0||f>=7)return day;
 float lum=dot(day,float3(.26,.64,.10));
 float clouds=smoothstep(.54,.94,day.r);
 float horizon=smoothstep(.595,.754,uv.y);
 float air=saturate(horizon+smoothstep(.035,.26,day.b-day.r)*smoothstep(.59,.76,uv.y));
 // The tall landmarks follow the actual skyline silhouette of Bridge2026.
 float towers=Tower62(uv,.506,.0102,.925+1.6*(uv.x-.506))
   +Tower62(uv,.467,.011,.782)+Tower62(uv,.429,.014,.763)
   +Tower62(uv,.678,.015,.837)+Tower62(uv,.636,.009,.779)
   +Tower62(uv,.335,.013,.788)+Tower62(uv,.82,.01,.79)
   +Tower62(uv,.207,.014,.805)+Tower62(uv,.145,.014,.812);
 air*=1-saturate(towers)*.97;
 float2 tile=uv*float2(480,172);
 float lit=step(.68,hash21(floor(tile)))*step(.27,frac(tile.x))*step(.42,frac(tile.y));
 lit*=smoothstep(.09,.34,lum)*(1-smoothstep(.72,.94,lum))*(1-smoothstep(.65,.76,uv.y));
 float2 offices=uv*float2(790,232);
 float office=towers*step(.59,hash21(floor(offices)))*step(.32,frac(offices.x))*step(.51,frac(offices.y));
 lit=lit*.53+office*.82;
 float3 city=day*float3(.14,.18,.30)+float3(.025,.033,.073);
 city+=lit*float3(.92,.62,.24);
 float2 screenPos=float2((uv.x-.5)*2.85,uv.y-.68);
 float h=saturate((uv.y-.65)*3);
 if(f==6){
  float storm=grain(uv*float2(16,6)+_RiverTime*float2(.022,0));
  float3 bank=lerp(float3(.53,.62,.66),float3(.14,.19,.285),saturate(h*.86+storm*.71-.25));
  bank+=.15*clouds+.055*grain(uv*float2(38,22));
  float3 blocks=lerp(day,lum.xxx,.68)*float3(.49,.59,.69)+float3(.10,.14,.17)+lit*float3(.32,.18,.08);
  float bolt=abs(uv.x-.446+.041*(uv.y-.66)+.012*(grain(float2(uv.y*61,9))-.5)+.003*sin(uv.y*408));
  return lerp(blocks,bank,air)+_Flash62*(.18+air*(.29+.47*exp(-bolt*910)));
 }
 if(f==3||f==4){
  float3 indigo=lerp(float3(.284,.217,.355),float3(.024,.044,.116),sqrt(h))+.037*clouds;
  float neon=step(.947,hash21(floor(uv*float2(163,84))))*(1-smoothstep(.56,.69,uv.y));
  city+=neon*lerp(float3(.84,.17,.19),float3(.06,.65,.83),step(.5,frac(uv.x*87)))*lum;
  return lerp(city,indigo,air);
 }
 if(f==2){
  float mist=saturate(.33+.46*grain(uv*float2(9,34)-_RiverTime*.007)-.86*abs(uv.y-.6));
  float3 early=lerp(float3(1,.587,.58),float3(.265,.283,.553),sqrt(h))+.09*clouds;
  return lerp(lerp(city+.25*day,float3(.58,.58,.75),mist),early,air);
 }
 if(f==0)return day*float3(1.025,1,.977);
 bool evening=f==5;
 float2 sun=screenPos-float2(evening?.337:-.212,evening?.077:.052);
 float d=length(sun);
 float haze=exp(-5*d);
 float3 upper=evening?float3(.385,.365,.622):float3(.376,.681,.935);
 float3 glow=evening?float3(1,.479,.166):float3(1,.747,.443);
 float3 sky=lerp(glow,upper,sqrt(h))+.21*clouds+float3(.52,.32,.095)*haze;
 sky+=float3(.69,.68,.46)*(1-smoothstep(.021,.026,d));
 float3 town=day*(evening?float3(.91,.585,.427):float3(1,.787,.61))+.19*haze+float3(.08,.035,.048);
 town+=lit*float3(.44,.26,.11);
 float r=abs(uv.x-.5);
 float wet=(1-smoothstep(.044,.063,r))*smoothstep(.485,.503,uv.y)*(1-smoothstep(.54,.57,uv.y));
 town+=wet*float3(.77,.38,.077)*(.23+.7*grain(uv*float2(70,980)+_RiverTime*.4));
 float3 color=lerp(town,sky,air);
 if(evening){
  float dist=length(screenPos-float2(-.108,-.172));
  float t=(dist-.32)/.044;
  float3 arc=.5+.5*cos(6.28318*(.77*t+float3(.27,.52,.78)));
  color+=arc*.32*smoothstep(0,.19,t)*(1-smoothstep(.8,1,t))*smoothstep(.614,.73,uv.y);
 }
 return color;
}
float _Lamp63;
// in the trial every floor is lit as the 8th; only the town beyond the windows keeps its own hour
float3 Light62(float3 color,float3 w,float outside,float kind){
 float real=_Summer62,f=_Lamp63>.5&&outside<.5&&_SummerDeck<.5&&real>=0?7:real;
 if(f<0)return color;
 float west=1-smoothstep(-18,2,w.x);
 float3 tint=1;
 if(f==8)tint=float3(1.045,1.034,1.02);
 if(f==7)tint=float3(1.015,.996,.985);
 if(f==6)tint=float3(.741,.824,.938)+.25*_Flash62;
 if(f==5)tint=float3(1.13,.797,.619);
 if(f==4)tint=float3(.92,.819,.935);
 if(f==3)tint=float3(.465,.57,.773);
 if(f==2)tint=float3(.625,.637,.84);
 if(f==1)tint=float3(1.07,.927,.807);
 if(f==0)tint=float3(1.038,1.025,.996);
 if(kind==3||kind==9){
   if(f==3||f==4||f==2)color=lerp(color,float3(1,.822,.529),.36);
 }else{
   color*=lerp(1,tint,(kind==6?.36:.88)+.12*west);
   if(f==2)color+=float3(.078,.063,.108)*west;
   if(f==5)color+=float3(.145,.048,.006)*west;
   if(f==4)color+=west*_Flash62*float3(.146,.063,.025);
   if(f==3&&outside>.5)color*=float3(.44,.54,.67);
   if(f==2&&outside>.5)color=lerp(color,float3(.584,.58,.74),.28);
   if(outside<.5 && w.y>=0 && w.y<3.8 && (f==1||f==5||f==7) && (real==1||real==5||real==7||real==0)){
    float slope=f==7?.48:f==5?.142:.208;
    float z=w.z+(w.x+18)*(f==1?-.42:.28);
    float height=w.y+(w.x+18)*slope;
    float frame=smoothstep(.018,.067,abs(frac(z/3.82+.5)-.5))*
                smoothstep(.51,.81,height)*(1-smoothstep(2.75,3.23,height));
    float3 sun=f==5?float3(1,.405,.092):float3(1,.741,.423);
    color+=frame*west*sun*(f==7?.125:.295);
   }
   if(outside>.5&&w.y<.1&&f==5)color+=float3(.49,.19,.045)*smoothstep(.45,.66,grain(w.xz*.39));
 }
 return color*(1-.22*_Cross62);
}