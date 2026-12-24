Shader "Daybreak/ReviewStage"
{
    Properties { _BaseColor("Tint",Color)=(1,1,1,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct Data {float4 pos:SV_POSITION; float3 ws:TEXCOORD0;};
            Data vert(float3 p:POSITION)
            {
                Data o;
                o.ws=TransformObjectToWorld(p);
                o.pos=TransformWorldToHClip(o.ws);
                return o;
            }
            half4 frag(Data i):SV_Target
            {
                Light l=GetMainLight(TransformWorldToShadowCoord(i.ws));
                float2 left=(i.ws.xz-float2(-.88,0))*float2(1.7,2);
                float2 right=(i.ws.xz-float2(.87,0))*float2(2.5,3);
                float ao=.4*exp(-dot(left,left)*1.5)+.39*exp(-dot(right,right)*1.32);
                float3 backdrop=lerp(float3(1,.896,.706),float3(.68,.852,.798),smoothstep(0,12,i.ws.z));
                return half4(backdrop*(1-ao)*lerp(float3(.65,.72,.78),1,l.shadowAttenuation),1);
            }
            ENDHLSL
        }
    }
}
