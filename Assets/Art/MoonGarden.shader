Shader "Daybreak/MoonGarden"
{
    Properties
    {
        _BaseColor("Tint",Color)=(1,1,1,1)
        _Arrival("Mist visibility",Range(0,1))=1
        _Actor("Character",Float)=0
        _Turf("Lawn",Float)=0
        _Windows("Window lights",Float)=0
        _Glow("Lantern charge",Float)=-1
        _Harvest("Amber dew",Range(0,1))=0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "GardenNoise.hlsl"
            struct App { float4 vertex : POSITION; float3 normal : NORMAL; half4 color : COLOR; };
            struct Data { float4 pos : SV_POSITION; float3 ws : TEXCOORD0; half3 n : TEXCOORD1; half3 paint : TEXCOORD2; };
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float _Actor, _Turf, _Glow, _Windows, _Arrival, _Harvest;
            CBUFFER_END
            Data vert(App v)
            {
                Data o;
                o.ws=TransformObjectToWorld(v.vertex.xyz);
                o.pos=TransformWorldToHClip(o.ws);
                o.n=TransformObjectToWorldNormal(v.normal);
                o.paint=SRGBToLinear(v.color.rgb);
                return o;
            }
            float4 frag(Data i) : SV_Target
            {
                if(_Arrival<1) clip(_Arrival-frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711056,.00583715)))));
                float3 n=normalize(i.n), v=normalize(GetWorldSpaceViewDir(i.ws));
                float3 c=i.paint*_BaseColor.rgb;
                float facing=saturate(dot(n,v));
                float rim=pow(1-facing,3);
                Light moon=GetMainLight(TransformWorldToShadowCoord(i.ws));
                float nd=dot(n,moon.direction);
                float soft=smoothstep(-.55,1,nd)*lerp(.24,1,moon.shadowAttenuation);
                float3 fill=SampleSH(n)+lerp(float3(.025,.034,.083),float3(.23,.275,.36),_Actor)*(.65+.38*n.y);
                float3 key=moon.color*soft*lerp(.51,.91,_Actor);
                float3 bounce=float3(.43,.285,.145)*_Actor*saturate(dot(n,normalize(float3(-.6,.64,-.91))));
                float3 color=c*(fill+key+bounce);
                color+=float3(.23,.67,1)*rim*saturate(.38+.5*n.y-.38*nd)*(.095+c*.55)*(.48+.92*_Actor);
                color+=pow(saturate(dot(normalize(moon.direction+v),n)),42)*float3(.035,.064,.091)*soft;
                if(_Turf>.5)
                {
                    float2 p=i.ws.xz;
                    float blades=gardenNoise(float2(p.x*53,p.y*21)+1.2*sin(10*p.y));
                    color=color*float3(.17,.48,1.31)*(.51+.31*blades+.47*wisp(p*.917));
                    color.b+=.31*color.g+.019*soft;
                    color+=float3(.012,.036,.044)*smoothstep(.75,.88,blades);
                }
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData=(InputData)0;
                inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.pos);
                inputData.positionWS=i.ws;
                uint count=GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light lamp=GetAdditionalLight(lightIndex,i.ws);
                    color+=(c+.066)*lamp.color*saturate(.32+.68*dot(lamp.direction,n))*min(2,lamp.distanceAttenuation);
                LIGHT_LOOP_END
                #endif
                if(_Glow>=0)
                    color=lerp(float3(.008,.04,.067)+rim*.09,float3(.006,.65,.64)+c*.24+pow(facing,9)*.26,_Glow);
                if(_Actor>.5)
                {
                    color+=_Harvest*float3(1.38,.64,.035)*(.38+.62*facing);
                    color+=smoothstep(.72,.93,c.g)*smoothstep(.4,.55,c.b)*(1-smoothstep(.15,.43,c.r))*float3(.015,.38,.34);
                    color+=smoothstep(.61,.86,c.r)*smoothstep(.38,.51,c.g)*(1-smoothstep(.02,.08,c.b))*float3(.36,.19,.01);
                }
                else
                {
                    if(_Windows>.5)
                    {
                        float pane=smoothstep(.054,.09,c.b-c.r)*step(c.r,c.g*.52)*step(c.g,c.b*.68);
                        float amber=smoothstep(.32,.54,c.r)*smoothstep(.21,.41,c.g)*step(c.b,c.g*.56);
                        color=lerp(color,float3(1.75,.71,.183),saturate(pane+amber));
                    }
                    float d=distance(i.ws,_WorldSpaceCameraPos);
                    color=lerp(color,float3(.049,.064,.194),.42*smoothstep(7,44,d));
                    color*=lerp(1,.58,smoothstep(4,26,d));
                }
                return float4(lerp(float3(.174,.04,.42),color,_Arrival),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
