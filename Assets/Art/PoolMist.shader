Shader "Daybreak/PoolMist"
{
    Properties { _Curtain("Lane density",2D)="black" {} }
    SubShader
    {
        Tags { "Queue"="Transparent+50" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "GardenNoise.hlsl"
            TEXTURE2D(_Curtain);
            SAMPLER(sampler_Curtain);
            CBUFFER_START(UnityPerMaterial)
                float4 _Field;
            CBUFFER_END
            float4 vert(float3 v:POSITION):SV_POSITION
            {
                return float4(v.xy*2,UNITY_NEAR_CLIP_VALUE,1);
            }
            float4 fog(float3 p)
            {
                float2 st=float2(p.x/_Field.x+.5,p.z/_Field.y);
                float4 mask=SAMPLE_TEXTURE2D_LOD(_Curtain,sampler_Curtain,st,0);
                mask.rg*=saturate((.54-abs(st.x-.5))*15)*saturate((1.02-st.y)*22)*saturate(st.y*10);
                return mask;
            }
            half4 frag(float4 clip:SV_POSITION):SV_Target
            {
                float2 uv=clip.xy/_ScaledScreenParams.xy;
                float depth=SampleSceneDepth(uv);
                #if !UNITY_REVERSED_Z
                    depth=lerp(UNITY_NEAR_CLIP_VALUE,1,depth);
                #endif
                float3 from=_WorldSpaceCameraPos;
                float3 end=ComputeWorldSpacePosition(uv,depth,UNITY_MATRIX_I_VP);
                float3 delta=end-from;
                float len=min(34,length(delta));
                float3 ray=normalize(delta);
                float3 dir=ray*(len/16);
                float4 endpoint=fog(end);
                float t=_Field.z;
                float dither=frac(52.982*frac(dot(floor(clip.xy),float2(.06711056,.00583715))));
                float3 p=from+dir*(.36+.28*dither);
                float2 density=0;
                float3 focus=0;
                [unroll] for(int i=0;i<16;++i)
                {
                    float2 field=fog(p).rg;
                    float crest=.19*sin(p.x*1.35+t*.7)+.21*cos(p.z*1.27-t*.5);
                    float2 mass=field*(1-smoothstep(float2(.38,.62),float2(3.4,2.52)+crest,p.y));
                    density+=mass;
                    focus+=p*(mass.x+mass.y);
                    p+=dir;
                }
                float total=density.x+density.y;
                if(total<.001)return 0;
                float3 mid=focus/total;
                float2 q=mid.xz*float2(.34,.31)+float2(mid.y*.13,mid.y*.58);
                float n=wisp(q+float2(-t*.125,.05*t)+gardenNoise(q*1.72+t*.096)*.89);
                float curl=wisp(q*2.35+float2(t*.06,-t*.113)+n);
                float air=(density.x*.43+density.y*.93)*len/16;
                float a=1-exp(-air*(.51+.91*n+.38*curl));
                // Leave marked silhouettes and illuminated objects legible through intervening banks.
                float cut=max(endpoint.b,endpoint.a)*step(end.z,_Field.y);
                a*=1-.88*cut;
                float lighting=saturate(.27+1.36*(n-.38)+.58*(curl-.39)+mid.y*.07);
                float3 c=lerp(float3(.061,.053,.212),float3(.456,.332,.841),lighting);
                c+=float3(.037,.018,.062)*sin(3*mid.y+6*n-.5*t);
                c+=float3(.11,.014,.085)*density.y/total;
                return float4(c,min(.972,a));
            }
            ENDHLSL
        }
    }
}
