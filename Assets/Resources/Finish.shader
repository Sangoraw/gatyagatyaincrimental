Shader "Capsule/Finish" {
Properties { _MainTex("",2D)="white"{} }
CGINCLUDE
#include "UnityCG.cginc"
sampler2D _MainTex,_CameraDepthTexture,_Shade,_Glow;float4 _MainTex_TexelSize,_Shade_TexelSize;float4 _Lens;float _Amount,_Bloom,_Look,_Recall;float2 _Way;
struct v2f{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float2 d:TEXCOORD1;};
v2f vert(appdata_img v){v2f o;o.p=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord;o.d=v.texcoord;
#if UNITY_UV_STARTS_AT_TOP
 if(_MainTex_TexelSize.y<0)o.d.y=1-o.d.y;
#endif
 return o;}
float eyeDepth(float2 uv){return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_LOD(_CameraDepthTexture,float4(uv,0,0)));}
float3 place(float2 uv){uv=(floor(uv/_Lens.zw)+.5)*_Lens.zw;float z=eyeDepth(uv);return float3((uv*2-1)*_Lens.xy*z,z);}
float hash(float2 p){return frac(52.9829189*frac(dot(p,float2(.06711056,.00583715))));}
ENDCG
SubShader { Cull Off ZWrite Off ZTest Always
 Pass { // how closed in every spot is
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 float4 frag(v2f i):SV_Target{
  float3 p=place(i.d);if(p.z>60)return float4(1,p.z,0,1);
  float2 t=_Lens.zw;
  float3 l=p-place(i.d-float2(t.x,0)),r=place(i.d+float2(t.x,0))-p,b=p-place(i.d-float2(0,t.y)),u=place(i.d+float2(0,t.y))-p;
  float3 dx=abs(l.z)<abs(r.z)?l:r,dy=abs(b.z)<abs(u.z)?b:u;float3 n=normalize(cross(dy,dx));if(n.z>0)n=-n;
  float2 cell=fmod(floor(i.p.xy),4);float spin=(cell.x*4+fmod(cell.y*3+cell.x*2,4))/16*6.2832,sum=0;float reach=.55;
  float2 size=reach/(p.z*_Lens.xy)*.5;size*=min(1,.13/size.y);
  [unroll]for(int k=0;k<14;k++){
   float q=(k+.5)/14,a=spin+k*2.39996;float2 at=i.d+float2(cos(a),sin(a))*size*sqrt(q)*q+float2(0,0);
   float3 to=place(at)-p;float len=length(to)+.0001;
   sum+=saturate(dot(to/len,n)-.12)*smoothstep(reach*1.1,reach*.1,len);
  }
  return float4(1-.92*(1-exp(-sum/14*9)),p.z,0,1);
 } ENDCG }
 Pass { // smooth it, but not across edges
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 float4 frag(v2f i):SV_Target{
  float4 c=tex2D(_MainTex,i.uv);float s=c.r*1.2,w=1.2;
  [unroll]for(int k=-3;k<=3;k++){if(k==0)continue;float4 q=tex2D(_MainTex,i.uv+_Way*k);float a=exp(-abs(q.g-c.g)*6/max(.6,c.g*.12))*(abs(k)==3?.35:1);s+=q.r*a;w+=a;}
  return float4(s/w,c.g,0,1);
 } ENDCG }
 Pass { // what shines
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 float4 frag(v2f i):SV_Target{float2 t=_MainTex_TexelSize.xy;float3 c=(tex2D(_MainTex,i.uv+t).rgb+tex2D(_MainTex,i.uv-t).rgb+tex2D(_MainTex,i.uv+t*float2(1,-1)).rgb+tex2D(_MainTex,i.uv+t*float2(-1,1)).rgb)*.25;float m=max(c.r,max(c.g,c.b));float near=eyeDepth(i.d)<70;float warm=saturate((m-min(c.r,min(c.g,c.b)))*1.6);return float4(c*smoothstep(.84,1.0,m)*near*(.35+.65*warm),1);} ENDCG }
 Pass { // spread the shine
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 float4 frag(v2f i):SV_Target{float3 s=0;float w=0;[unroll]for(int k=-6;k<=6;k++){float a=exp(-k*k*.055);s+=tex2D(_MainTex,i.uv+_Way*k).rgb*a;w+=a;}return float4(s/w,1);} ENDCG }
 Pass { // put it together
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 float4 frag(v2f i):SV_Target{
  float3 c=tex2D(_MainTex,i.uv).rgb;float ao=saturate(lerp(1,tex2D(_Shade,i.d).r,_Amount));
  if(_Look>5)return float4(ao.xxx,1);
  float bright=dot(c,float3(.3,.59,.11));ao=lerp(ao,1,smoothstep(.86,1.0,bright)*.7);
  c*=lerp(float3(.30,.20,.17),1,ao);
  c+=tex2D(_Glow,i.d).rgb*_Bloom*(1-c);
  float3 s=c*c*(3-2*c);c=lerp(c,s,.26*_Look);float g=dot(c,float3(.3,.59,.11));c=lerp(g.xxx,c,1-.05*_Look);c*=lerp(1,float3(1.025,1.0,.965),_Look);
  float2 q=i.uv-.5;c*=1-_Look*.34*smoothstep(.22,.78,dot(q,q)*1.75);
  if(_Recall>0){ // how one remembers it: warm, a little too bright, soft at the edge
   float r=dot(q,q)*2;float3 soft=0;float2 px=_MainTex_TexelSize.xy*(1.5+16*r);
   [unroll]for(int k=0;k<12;k++){float a=k*2.39996;soft+=tex2D(_MainTex,i.uv+float2(cos(a),sin(a))*sqrt((k+.5)/12)*px).rgb;}soft/=12;
   float3 m=lerp(c,soft,saturate(.35+r*1.6))+tex2D(_Glow,i.d).rgb*.75;float l=dot(m,float3(.3,.59,.11));
   m=lerp(l*float3(1.16,.98,.70),m*float3(1.10,1.0,.80),.52);m=.075*float3(1,.80,.52)+m*.98;m=lerp(m,float3(1,.95,.82),smoothstep(.30,1.0,r)*.62);
   m+=(hash(i.p.xy+frac(_Time.y*7.3)*61)-.5)*.045;c=lerp(c,m,_Recall);}
  return float4(c,1);
 } ENDCG }
}
}
