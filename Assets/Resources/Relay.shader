Shader "Capsule/Relay" {
Properties { _MainTex("Picture",2D)="black"{} _Lines("Lines",Float)=190 }
SubShader { Tags{"RenderType"="Opaque"} Pass { Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;float _Lines;
struct v2f{float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
v2f vert(appdata_base v){v2f o;o.p=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;return o;}
float4 frag(v2f i):SV_Target{
 float2 c=i.uv*2-1;float2 uv=(c*(1+.045*c.yx*c.yx))*.5+.5;
 float3 a=float3(tex2D(_MainTex,uv+float2(.0016,0)).r,tex2D(_MainTex,uv).g,tex2D(_MainTex,uv-float2(.0016,0)).b);
 float edge=smoothstep(0,.02,uv.x)*smoothstep(0,.02,1-uv.x)*smoothstep(0,.025,uv.y)*smoothstep(0,.025,1-uv.y);
 float line1=.90+.10*sin(uv.y*_Lines*6.2832);
 return float4((a*1.12+.02)*line1*edge*(1-.28*dot(c,c)*.5),1);
}
ENDCG } } }
