Shader "Capsule/SummerStars" {
 SubShader { Tags{"Queue"="Transparent-10" "RenderType"="Transparent"}
 Pass { Blend SrcAlpha One Cull Off ZWrite Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float _RiverTime;
 struct output {float4 pos:SV_POSITION;float4 color:COLOR;float2 corner:TEXCOORD0;};
 output vert(float4 p:POSITION,float3 dir:NORMAL,float2 info:TEXCOORD0){
  output o;
  float cycle=floor((_RiverTime+1.5)/4.5);
  float a=frac((_RiverTime+1.5)/4.5)*4.5-1;
  float t=max(0,a-info.x*.65);
  float3 w=mul(unity_ObjectToWorld,float4(0,0,0,1)).xyz;
  w.z+=sin(cycle*4.1)*12-9;
  w.y+=cos(cycle*7)*1.2-1.8;
  float size=.54*(1-.74*info.x);
  float lum=saturate(1-t*.51)*(1-info.x)*step(info.x*.65,a);
  if(a<0){w.y+=a*13-info.x*1.8;lum=step(info.y,.1)*(1-info.x);size=.26;}
  else{w+=dir*8*(1-exp(-2.55*t));w.y-=2.15*t*t;}
  w.yz+=p.yx*size;
  o.pos=mul(UNITY_MATRIX_VP,float4(w,1));
  o.corner=p.xy;
  float3 col=lerp(float3(1,.23,.14),float3(1,.58,.19),step(.4,frac(cycle*.618+.6)));
  o.color=float4(col+float3(.3,.2,.18)*(1-info.x),lum);
  return o;
 }
 float4 frag(output i):SV_Target {return float4(i.color.rgb,i.color.a*saturate(1-4*dot(i.corner,i.corner)));}
 ENDCG
 }
 }
}