Shader "Capsule/Showers62"{
SubShader{Tags{"Queue"="Transparent+56" "RenderType"="Transparent"} Pass{
ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float _RiverTime;
struct vary { float4 pos:SV_POSITION; float3 w:TEXCOORD0; };
vary vert(float4 p:POSITION){vary o;o.pos=UnityObjectToClipPos(p);o.w=mul(unity_ObjectToWorld,p).xyz;return o;}
float hash62(float p){return frac(sin(p*21.745)*8651.394);}
float4 frag(vary i):SV_Target{
 float2 p=i.w.zy;
 float2 wind=float2(p.x+.144*p.y,p.y)*float2(14,1.42);
 float seed=hash62(floor(wind.x));
 wind.y+=_RiverTime*(6.6+seed*3.6)+seed*51;
 float stroke=(1-smoothstep(.012,.046,abs(frac(wind.x)-.5)))*smoothstep(.6,1,frac(wind.y))*step(.41,seed);
 float2 grid=p*float2(21,8);
 float rnd=hash62(floor(grid.x)+116);
 grid.y+=rnd*111+_RiverTime*(.06+.34*pow(rnd,8));
 float2 offset=frac(grid)-float2(.5+.11*sin(grid.y*3+rnd),.46);
 offset.y*=1.92;
 float r=length(offset);
 float bead=(1-smoothstep(.101,.159,r))*step(.53,hash62(floor(grid.y)+982*rnd));
 float tail=step(0,offset.y)*(1-smoothstep(.014,.051,abs(offset.x)))*(1-smoothstep(.15,.81,offset.y));
 float fade=1-smoothstep(3,11,distance(_WorldSpaceCameraPos,i.w));
 return float4(lerp(float3(.84,.92,1),float3(.121,.192,.26),bead*step(0,offset.y)),fade*(.44*stroke+.58*bead+.145*tail+.035));
}
ENDCG
}}}