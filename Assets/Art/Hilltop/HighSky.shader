Shader "Daybreak/HighSky"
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
            #include "../GardenNoise.hlsl"
            struct View { float4 clipPos:SV_POSITION; float3 ray:TEXCOORD0; };
            View vert(float3 p:POSITION)
            {
                View o;
                o.clipPos=TransformObjectToHClip(p);
                o.ray=p;
                return o;
            }
            float4 frag(View i):SV_Target
            {
                float3 d=normalize(i.ray);
                float y=saturate(d.y);
                float glow=saturate(dot(d,normalize(float3(-.72,.38,.72))));
                float3 sky=lerp(float3(.71,.91,1),float3(.025,.305,.98),smoothstep(0,.39,y));
                sky=lerp(sky,float3(.02,.135,.71),smoothstep(.38,1,y));
                float2 uv=d.xz/(y+.148)*.88+float2(_Time.y*.003,0);
                float n=wisp(uv)+.078*gardenNoise(uv*16);
                float3 cloud=lerp(float3(.54,.668,.88),float3(1,.992,.976),smoothstep(.32,.68,n+.1*y));
                sky=lerp(sky,cloud,smoothstep(.538,.588,n)*smoothstep(.015,.088,y));
                sky+=float3(1,.723,.39)*(.26*pow(glow,12)+.35*pow(glow,133)+smoothstep(.997,.998,glow));
                return float4(sky,1);
            }
            ENDHLSL
        }
    }
}
