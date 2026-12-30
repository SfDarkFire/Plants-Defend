Shader "Daybreak/DaylightStudio"
{
    Properties
    {
        _Backdrop("Horizon", Color)=(.76,.827,.85,1)
        _Aisle("Half aisle", Float)=4
        _Spacing("Spacing", Float)=2.25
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
            CBUFFER_START(UnityPerMaterial)
                float4 _Backdrop;
                float _Aisle, _Spacing;
            CBUFFER_END
            struct Varyings { float4 pos:SV_POSITION; float3 ws:TEXCOORD0; };
            Varyings vert(float3 p:POSITION)
            {
                Varyings o;
                o.ws=TransformObjectToWorld(p);
                o.pos=TransformWorldToHClip(o.ws);
                return o;
            }
            half4 frag(Varyings i):SV_Target
            {
                float2 p=i.ws.xz;
                float row=p.y>0 ? 3 : 2;
                float2 d=float2(p.x-clamp(round(p.x/_Spacing),-row,row)*_Spacing,abs(p.y)-_Aisle);
                float r2=dot(d,d);
                float ao=.33*exp2(-r2*16)+.14*exp2(-r2*3.1);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.ws));
                float3 base=lerp(float3(.29,.386,.402),float3(.56,.59,.56),exp2(-r2*.75));
                base*=lerp(float3(.58,.68,.77),1,sun.shadowAttenuation)*(1-ao);
                float haze=smoothstep(4,21,distance(i.ws,_WorldSpaceCameraPos));
                return half4(lerp(base,_Backdrop.rgb,haze),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }
}
