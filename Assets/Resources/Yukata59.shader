Shader "Capsule/Yukata59" {
SubShader { Pass { Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct Out { float4 pos:SV_POSITION; fixed4 c:COLOR; };
Out vert(float4 vertex:POSITION, fixed4 color:COLOR){ Out o; o.pos=UnityObjectToClipPos(vertex); o.c=color; return o; }
fixed4 frag(Out i):SV_Target{return i.c;}
ENDCG
} }
}