Shader "Daybreak/BlueHour"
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
                float3 sky=lerp(float3(.09,.145,.38),float3(.002,.006,.062),smoothstep(.02,.5,d.y));
                float2 p=d.xz/(1.04+d.y)*105;
                float a=seed(floor(p));
                float stars=(1-smoothstep(.01,.108,length(frac(p)-.5)))*step(.979,a);
                sky+=stars*float3(.56,.84,1)*smoothstep(.015,.26,d.y);
                float h=length(d-normalize(float3(-.278,.224,1)));
                sky+=float3(.195,.554,1)*(exp(-h*17)*.86+exp(-h*5)*.165);
                sky+=float3(.77,.94,1)*(1-smoothstep(.044,.0455,h))*(.79+.31*wisp(p*1.7));
                return float4(sky,1);
            }
            ENDHLSL
        }
    }
}
