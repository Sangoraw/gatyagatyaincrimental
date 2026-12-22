Shader "Capsule/Focus" {
Properties { _MainTex("Backdrop",2D)="white"{} _Radius("Blur",Float)=0 }
SubShader { Pass { Cull Off ZWrite Off ZTest LEqual
CGPROGRAM
#pragma vertex vert_img
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"
sampler2D _MainTex;
float4 _MainTex_TexelSize;float _Radius;
float4 _Beat,_Glow;
half4 frag(v2f_img i):SV_Target{
 float2 b=abs(_MainTex_TexelSize.xy)*_Radius;
 half4 color=tex2D(_MainTex,i.uv);
 for(int j=1;j<=24;j++){float phi=2.4*j;color+=tex2D(_MainTex,i.uv+float2(cos(phi),sin(phi))*sqrt((float)j/24)*b);}
 color/=25;
 float2 q=(i.uv-.5)*float2(_ScreenParams.x/_ScreenParams.y,1);
 float r=length(q);
 float edge=smoothstep(.08,.88,r);
 float rays=pow(saturate(.5+.5*cos(18*atan2(q.y,q.x+.00001)-_Beat.w*1.84)),3);
 float beam=_Beat.z;
 color.rgb*=.86-edge*(.36*_Beat.x+.39*beam)-.27*beam;
 color.rgb+=_Beat.y*float3(1,.84,.59)*.58*exp(-r*r*5);
 color.rgb+=_Glow.rgb*beam*(.62*exp(-r*r*9)+.26*rays*smoothstep(.12,.31,r)*(1-smoothstep(.4,.87,r)));
 return color;
}
ENDCG
} } }

