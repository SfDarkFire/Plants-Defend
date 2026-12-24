Shader "Daybreak/Veil"
{
    Properties { _Density("Density",Range(0,1))=1 }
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
            struct Varyings { float4 positionCS:SV_POSITION; float3 world:TEXCOORD0; };
            float _Density;
            Varyings vert(float3 positionOS:POSITION)
            {
                Varyings o;
                o.world = TransformObjectToWorld(positionOS);
                o.positionCS = TransformWorldToHClip(o.world);
                return o;
            }
            float hash(float2 p)
            {
                float3 t=frac(float3(p.xyx)*float3(.1031,.11369,.13787));
                t+=dot(t,t.yzx+19.19);
                return frac((t.x+t.y)*t.z);
            }
            float noise(float2 p)
            {
                float2 i=floor(p), f=frac(p);
                f=f*f*(3-2*f);
                return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),
                    lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
            }
            float4 frag(Varyings i):SV_Target
            {
                float2 uv=i.world.xy*float2(.33,.6);
                float t=_Time.y*.17;
                uv.x+=i.world.z;
                float n=noise(uv+float2(t,0))*.58 + noise(uv*2.35-float2(t,.35*t))*.29 + noise(uv*5+t)*.13;
                float h=i.world.y;
                float alpha=1-smoothstep(2.6,6.4,h+1.6-3.2*n)*smoothstep(2.5,3.8,h);
                float rim=saturate(n*1.35+h*.11-.35);
                float3 c=lerp(float3(.106,.021,.245),float3(.62,.226,.92),rim);
                return float4(c,alpha*_Density*(1-smoothstep(12,21,abs(i.world.x))));
            }
            ENDHLSL
        }
    }
}
