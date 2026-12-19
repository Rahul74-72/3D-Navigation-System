Shader "Campus/Twin Finish" {
Properties {
 baseColorFactor ("Tint", Color) = (1,1,1,1)
 _Finish ("0 plaster, 1 stone, 2 brick, 3 glass, 4 metal",Float) = 0
 _Cull ("Cull", Float) = 0
}
SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
 Pass {
 Tags { "LightMode"="UniversalForwardOnly" }
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #pragma multi_compile_fog
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 baseColorFactor;
 float _Finish;
 CBUFFER_END
 float _CampusNight;
 struct V {float4 pos:SV_POSITION; float3 p:TEXCOORD0; float3 n:TEXCOORD1; half fog:TEXCOORD2; half3 tint:TEXCOORD3;};
 V vert(float3 p:POSITION,float3 n:NORMAL,half4 col:COLOR){
 V o; o.p=TransformObjectToWorld(p);if(_Finish>6.5 && _Finish<7.5)o.p.x+=.012*sin(_Time.y*1.8+o.p.z*2.4+o.p.y)*sin(_Time.y+o.p.x);
 o.pos=TransformWorldToHClip(o.p);
 o.tint=col.rgb;o.n=TransformObjectToWorldNormal(n);o.fog=ComputeFogFactor(o.pos.z);return o;
 }
 float hash21(float2 p){
 float3 q=frac(p.xyx*float3(.1031,.1030,.0973));
 q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);
 }
 float noise2(float2 p){
 float2 b=floor(p),f=frac(p); f=f*f*(3-2*f);
 return lerp(lerp(hash21(b),hash21(b+float2(1,0)),f.x),lerp(hash21(b+float2(0,1)),hash21(b+1),f.x),f.y);
 }
 half4 frag(V i):SV_Target {
 float3 v=GetWorldSpaceNormalizeViewDir(i.p),n=normalize(i.n);
 if(dot(n,v)<0)n=-n;
 float3 a=abs(n);
 float2 uv=a.y>.65?i.p.xz:(a.x>a.z?i.p.zy:i.p.xy);
 float px=max(length(ddx(uv)),length(ddy(uv)));
 float grain=(hash21(floor(uv*260))-.5)*saturate(1-px*60);
 half3 c=baseColorFactor.rgb;
 float spec=.025;
 float mottling=noise2(uv*1.4)*.5+noise2(uv*6.8)*.28+noise2(uv*21)*.22;
 float fleck=(noise2(uv*92)-.5)*saturate(1-px*17);
 float2 ripple=float2(fleck,grain);
 n=normalize(n+float3(ripple.x,ripple.y,ripple.y)*.085);
 if(_Finish<.5) {
 c*=.84+.28*mottling+.16*grain+.18*fleck;
 float foot=frac((i.p.y-.045)/3.3)*3.3;
 c*=1-.20*exp(-foot*6)*(.66+noise2(uv*float2(7,.6)));
 c*=1-.13*smoothstep(2.65,3.25,foot);
 }
 else if(_Finish<2.5){
 bool brick=_Finish>1.5;
 float2 size=brick?float2(.24,.083):float2(.6,.6);
 float2 cell=uv/size;
 if(brick)cell.x+=.5*floor(cell.y);
 float2 edges=(.5-abs(frac(cell)-.5))*size;
 float grout=1-smoothstep(.001,.003+px,min(edges.x,edges.y));
 grout*=saturate(1-px*6);
 c*=1+(hash21(floor(cell))-.5)*(brick ? .23 : .07)+grain*.16;
 c=lerp(c,brick?half3(.37,.32,.26):c*.52,grout);
 spec=brick ? .015 : .14*(1-grout);
 } else if(_Finish<3.5){
 float3 r=reflect(-v,n);
 float fres=pow(1-saturate(dot(n,v)),4);
 float3 sky=lerp(float3(.045,.09,.105),float3(.56,.78,.95),smoothstep(-.16,.4,r.y));
 float skyline=smoothstep(.05,.07,r.y+.12*noise2(r.xz*11));
 c=lerp(c*.28,sky*(.45+.55*skyline),.41+.55*fres);
 c*=.96+.08*mottling;
 spec=.8;
 } else if(_Finish<4.5) spec=.32;
 else if(_Finish<5.5){
 float2 joints=(.5-abs(frac(uv/float2(.75,1.5))-.5))*float2(.75,1.5);
 float gap=1-smoothstep(.001,.005+px,min(joints.x,joints.y));
 c*=1+.20*grain-.26*gap*saturate(1-px*5);
 spec=.05;
 } else if(_Finish<6.5){
 float bands=(mottling-.5)*4;
 c*=float3(.92,.85,1.28)*(.95+.34*bands+.48*grain+.42*fleck);
 spec=.008;
 } else if(_Finish<7.5){
 c*=.98+.19*sin(i.p.y*4+i.p.z*2)+.16*grain;
 spec=.04;
 } else if(_Finish<9.5) {
 c=i.tint*(.86+.27*mottling+.15*fleck);spec=.033;
 if(_Finish<8.5 && i.tint.r>i.tint.g*1.3)c*=.93+.12*sin(uv.x*145+9*mottling);
 } else {
 float bark=noise2(uv*float2(45,4)+mottling);
 c*=.52+.78*bark+.18*grain+.15*fleck;
 if(a.y<.3)c*=.92+.08*sin(i.p.y*56+2*mottling);
 }
 if(_Finish<2.5||(_Finish>4.5&&_Finish<5.5))c*=.91+.16*mottling+.11*fleck;
 Light sun=GetMainLight(TransformWorldToShadowCoord(i.p));
 float ndl=saturate(dot(n,sun.direction));
 float shine=pow(saturate(dot(n,SafeNormalize(v+sun.direction))),48)*spec;
 half3 lit=c*max(SampleSH(n),half3(.08,.09,.12))+(c+shine)*sun.color*ndl*sun.shadowAttenuation;
 if(_Finish>2.5 && _Finish<3.5)lit+=half3(.37,.205,.075)*_CampusNight;
 if(_Finish>6.5 && _Finish<7.5)lit+=c*.22*saturate(-dot(n,sun.direction))*sun.color*sun.shadowAttenuation;
 if(_Finish>8.5 && _Finish<9.5)lit+=c*.18*sun.color;
 return half4(MixFog(lit,i.fog),1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 UsePass "Universal Render Pipeline/Lit/DepthOnly"
}
Fallback "Universal Render Pipeline/Lit"
}


