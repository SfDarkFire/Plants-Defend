Shader "Daybreak/GardenSky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "GardenNoise.hlsl"
            struct View { float4 clipPos:SV_POSITION; float3 dir:TEXCOORD0; };
            View vert(float3 p:POSITION)
            {
                View o;
                o.clipPos=TransformObjectToHClip(p);
                o.dir=p;
                return o;
            }
            float4 frag(View i):SV_Target
            {
                float3 d=normalize(i.dir);
                float a=saturate(dot(d,normalize(float3(-.72,.63,.42))));
                float3 sky=lerp(float3(.99,.81,.74),float3(.082,.44,.98),smoothstep(-.044,.49,d.y));
                float2 p=d.xz/(max(d.y,.02)+.095)*1.212;
                float plume=wisp(p)+.1*gardenNoise(p*13);
                float3 clouds=lerp(float3(.716,.707,.831),float3(1,.981,.87),smoothstep(.415,.771,plume));
                sky=lerp(sky,clouds,smoothstep(.49,.634,plume)*smoothstep(.02,.13,d.y));
                sky+=float3(1,.727,.359)*(pow(a,9)*.44+pow(a,126)*.569+smoothstep(.996,.997,a));
                return float4(sky,1);
            }
            ENDHLSL
        }
    }
}
