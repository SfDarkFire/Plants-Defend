Shader "Daybreak/Sky"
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
            struct Varyings { float4 positionCS:SV_POSITION; float3 dir:TEXCOORD0; };
            Varyings vert(float3 p:POSITION)
            {
                Varyings o;
                o.positionCS=TransformObjectToHClip(p);
                o.dir=p;
                return o;
            }
            float4 frag(Varyings i):SV_Target
            {
                float3 d=normalize(i.dir);
                float a=saturate(dot(d,normalize(float3(.52,.39,.83))));
                float3 sky=lerp(float3(.84,.966,1),float3(.046,.45,.95),saturate(d.y*1.75));
                sky+=float3(.68,.57,.27)*(pow(a,48)*.55+smoothstep(.997,.9975,a));
                return float4(sky,1);
            }
            ENDHLSL
        }
    }
}
