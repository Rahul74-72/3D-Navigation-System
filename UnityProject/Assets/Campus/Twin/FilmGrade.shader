Shader "Hidden/Campus06/Grade"{
Properties { _MainTex("Source",2D)="white"{} }
SubShader { Pass {
Cull Off ZTest Always ZWrite Off
CGPROGRAM
#pragma vertex vert_img
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;
float4 frag(v2f_img i):SV_Target{
float2 p=i.uv-.5;
float3 a=tex2D(_MainTex,i.uv).rgb;
float y=dot(a,float3(.2126,.7152,.0722));
float3 b=lerp(y.xxx,a,1.06);
b*=lerp(float3(.94,1.014,1.10),float3(1.09,1.015,.935),smoothstep(.03,.60,y));
b=max(b,0)*1.13;
b=(b*(2.1*b+.18))/(b*(2.04*b+.55)+.25);
b+=float3(.007,.009,.011);
return float4(saturate(b*(1-.42*dot(p,p))),1);
}
ENDCG
}}}
