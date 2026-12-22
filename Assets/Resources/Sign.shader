Shader "Capsule/Sign"{
 Properties { _MainTex("Font",2D)="white"{} }
 SubShader{Tags{"Queue"="Transparent+50" "RenderType"="Transparent"}
 ZWrite Off ZTest LEqual Cull Off Blend SrcAlpha OneMinusSrcAlpha
 Pass{
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 struct vin{float4 pos:POSITION;float2 uv:TEXCOORD0;float4 col:COLOR;};
 struct vo{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 col:COLOR;};
 vo vert(vin v){vo o;o.pos=UnityObjectToClipPos(v.pos);o.uv=v.uv;o.col=v.col;return o;}
 fixed4 frag(vo i):SV_Target{return float4(i.col.rgb,i.col.a*tex2D(_MainTex,i.uv).a);}
 ENDCG
 }
 }
}
