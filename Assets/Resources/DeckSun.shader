Shader "Capsule/DeckSun" {
Properties { _Kind("Kind",Float)=0 _Sides("Sides",Float)=2 }
SubShader { Pass {
Cull Off ZWrite On
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float _Kind;
struct outp {float4 pos:SV_POSITION; float d:TEXCOORD0;};
outp vert(float4 p:POSITION){
 outp o;o.pos=UnityObjectToClipPos(p);o.d=-UnityObjectToViewPos(p).z;return o;
}
float frag(outp o):SV_Target{
 if(_Kind==47||_Kind==4||_Kind==27)discard;
 return o.d;
}
ENDCG
} }
}
