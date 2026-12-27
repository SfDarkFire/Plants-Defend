Shader "Daybreak/DewVapour"
{
    Properties { _Mist("Opacity, phase, seconds, kind",Vector)=(0,0,0,0) }
    SubShader
    {
        Tags { "Queue"="Transparent+10" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "GardenNoise.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Mist;
            CBUFFER_END
            struct Varyings { float4 position:SV_POSITION; float2 uv:TEXCOORD0; float height:TEXCOORD1; };
            Varyings vert(float3 p:POSITION,float2 uv:TEXCOORD0)
            {
                Varyings o;
                o.position=TransformObjectToHClip(p);
                o.uv=uv*2-1;
                o.height=TransformObjectToWorld(p).y;
                return o;
            }
            half4 frag(Varyings i):SV_Target
            {
                float2 p=i.uv;
                float r=length(p);
                if(_Mist.w>3.5)
                    return half4(.003,.004,.021,_Mist.x*(1-smoothstep(.15,.98,r)));
                if(_Mist.w>.5)
                {
                    float a=pow(saturate(1-r),2.6);
                    float3 c=float3(.012,1.12,.92);
                    if(_Mist.w>1.5)
                    {
                        // A glass bead and a reflected highlight. Pointed top for the tag.
                        if(_Mist.w>2.5) p.x*=1.32+max(0,p.y)*2.65;
                        float d=length(p)*2.23;
                        float shine=1-smoothstep(.047,.092,length(p-float2(-.106,.151)));
                        c+=shine+.42*smoothstep(.51,.91,d)+.47*saturate(-p.y*3);
                        a=max(a,1-smoothstep(.95,1,d));
                    }
                    return half4(c,a*_Mist.x);
                }
                float2 u=p*float2(2.9,1.84)+_Mist.y*8-float2(.19,.28)*_Mist.z;
                float n=wisp(u+.7*gardenNoise(u*1.6+_Mist.z*.17));
                float a=(1-smoothstep(.13+.29*n,.98,r))*saturate(.23+1.24*n);
                float3 col=lerp(float3(.105,.058,.312),float3(.721,.502,1.2),saturate(1.71*n+.26*p.y-.37));
                float fade=smoothstep(.006,.43,i.height);
                return half4(col,a*_Mist.x*fade);
            }
            ENDHLSL
        }
    }
}
