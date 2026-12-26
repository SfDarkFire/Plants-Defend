Shader "Daybreak/DewBubble"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct App { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct Data { float4 pos : SV_POSITION; float3 ws : TEXCOORD0; half3 n : TEXCOORD1; };
            Data vert(App v)
            {
                Data o;
                o.ws=TransformObjectToWorld(v.vertex.xyz);
                o.pos=TransformWorldToHClip(o.ws);
                o.n=TransformObjectToWorldNormal(v.normal);
                return o;
            }
            half4 frag(Data i) : SV_Target
            {
                float3 n=normalize(i.n);
                float3 v=normalize(GetWorldSpaceViewDir(i.ws));
                float rim=1-saturate(dot(n,v));
                float3 sheen=.66+.32*cos(6.283*(rim*1.6+n.y*.33+float3(.44,.67,.87)));
                float3 refl=reflect(-v,n);
                float glint=pow(saturate(dot(refl,normalize(float3(-.6,.79,.29)))),19);
                float3 tint=lerp(float3(.16,.76,.98),sheen,saturate(.31+rim));
                return half4(tint+glint*1.26+rim*rim*.23,saturate(.32+.68*rim+glint));
            }
            ENDHLSL
        }
    }
}
