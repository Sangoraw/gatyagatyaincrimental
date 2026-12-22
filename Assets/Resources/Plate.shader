Shader "Capsule/Plate"{
 Properties{_MainTex("Image",2D)="white" {} _Tint("Tint",Color)=(1,1,1,1) _Rect("Rect",Vector)=(1,1,0,0)}
 SubShader{Tags{"Queue"="Transparent" "RenderType"="Transparent"}
 ZWrite Off ZTest Always Cull Off Blend SrcAlpha OneMinusSrcAlpha
 Pass{
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float4 _Rect,_Tint;
 struct vo{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 vo vert(appdata_base v){vo o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord;return o;}
 fixed4 frag(vo i):SV_Target{
 float2 d=(abs(i.uv-.5)-.5)*_Rect.xy+_Rect.z;
 float a=1-smoothstep(-.6,.6,length(max(d,0))+min(max(d.x,d.y),0)-_Rect.z);
 return tex2D(_MainTex,i.uv)*float4(_Tint.rgb,_Tint.a*a);}
 ENDCG
 }
 }
}
