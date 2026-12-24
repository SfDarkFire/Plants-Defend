Shader "Daybreak/GardenMist"
{
    Properties { _Density("Density",Range(0,1))=.65 }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "GardenNoise.hlsl"
            struct View { float4 pos:SV_POSITION; float3 world:TEXCOORD0; float2 uv:TEXCOORD1; };
            float _Density;
            View vert(float3 p:POSITION,float2 uv:TEXCOORD0)
            {
                View o;
                o.world = TransformObjectToWorld(p);
                o.pos = TransformWorldToHClip(o.world);
                o.uv=uv;
                return o;
            }
            float4 frag(View i):SV_Target
            {
                float2 p=i.world.xy*float2(.241,.55)+i.world.z*.513;
                float t=_Time.y*.116;
                float n=wisp(p+float2(t,0)+.74*gardenNoise(p*1.72-t*.5));
                float a=1-smoothstep(.193,.88,i.uv.y+.42-.88*n);
                float band=1-smoothstep(.23,.507,abs(i.uv.x-.5));
                float3 col=lerp(float3(.148,.048,.347),float3(.767,.441,1.14),
                    saturate((n-.27)*1.62+.51*i.uv.y));
                return float4(col,band*a*_Density);
            }
            ENDHLSL
        }
    }
}
