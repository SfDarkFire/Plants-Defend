Shader "Daybreak/Orchard"
{
    Properties
    {
        _BaseColor("Tint",Color)=(1,1,1,1)
        _Cull("Cull",Float)=2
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct App { float4 vertex : POSITION; float3 normal : NORMAL; half4 color : COLOR; };
            struct Data { float4 pos : SV_POSITION; float3 ws : TEXCOORD0; half3 n : TEXCOORD1; half3 paint : TEXCOORD2; };
            CBUFFER_START(UnityPerMaterial)
            float4 _BaseColor;
            CBUFFER_END
            Data vert(App v)
            {
                Data o;
                o.ws = TransformObjectToWorld(v.vertex.xyz);
                o.pos = TransformWorldToHClip(o.ws);
                o.n = TransformObjectToWorldNormal(v.normal);
                o.paint = SRGBToLinear(v.color.rgb);
                return o;
            }
            half4 frag(Data i) : SV_Target
            {
                float3 n = normalize(i.n);
                float3 v = normalize(GetWorldSpaceViewDir(i.ws));
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.ws));
                float3 l = sun.direction;
                float ndl = dot(n,l);
                float facing = saturate(dot(n,v));
                float wrap = smoothstep(-.48,.96,ndl);
                float shadow = lerp(.62,1,sun.shadowAttenuation);
                float3 c = i.paint * _BaseColor.rgb;
                float3 fill = lerp(float3(.4,.42,.55),float3(.82,.93,1.05),n.y*.5+.5);
                float3 color = c*(fill + wrap*shadow*float3(.84,.72,.48));
                float gloss = pow(saturate(dot(normalize(l+v),n)),38);
                color += (.045+.09*c)*gloss*shadow;
                color += pow(1-facing,3)*saturate(.31+.62*n.y-.67*ndl)*(.11+c*.66)*float3(.94,1,1.1);
                return float4(color,1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
