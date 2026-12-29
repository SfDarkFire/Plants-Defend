Shader "Daybreak/ForgeLight"
{
    SubShader
    {
        Tags { "Queue"="Transparent+25" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Sparks"
            ZWrite Off
            Cull Off
            Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Draw
            #pragma fragment Colour
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "GardenNoise.hlsl"
            struct Vertex {
                float3 p:POSITION;
                float4 c:COLOR;
                float4 uv:TEXCOORD0;
            };
            struct Data {
                float4 p:SV_POSITION;
                float4 c:COLOR;
                float4 uv:TEXCOORD0;
            };
            Data Draw(Vertex v)
            {
                Data o;
                o.p=TransformObjectToHClip(v.p);
                o.c=v.c;
                o.uv=v.uv;
                return o;
            }
            half4 Colour(Data f):SV_Target
            {
                float2 p=f.uv.xy;
                float r2=dot(p,p);
                float soft=saturate(1-r2);
                float falloff=soft*soft;
                float mode=f.uv.z;
                if(mode<.5)falloff=soft*soft*soft/(1+5*r2);
                else if(mode<1.5)
                {
                    float haze=wisp(p*1.52+f.uv.w);
                    falloff=smoothstep(.18,.75,haze-.61*r2);
                    f.c.rgb+=float3(.058,.096,.178)*saturate(.6*p.y+.45*haze);
                }
                else if(mode<2.5)falloff=saturate(1-p.y*p.y);
                else if(mode<3.5)falloff=saturate(1-r2)*saturate(1-r2);
                else falloff=1;
                float a=f.c.a*falloff;
                return half4(f.c.rgb*a,mode<.5 || (mode>=1.5 && mode<2.5) ? 0:a);
            }
            ENDHLSL
        }
    }
}
