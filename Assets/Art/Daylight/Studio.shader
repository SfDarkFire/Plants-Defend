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
                float pool=smoothstep(3*_Spacing,4*_Spacing,-p.x);
                float night=smoothstep(3*_Spacing,4*_Spacing,p.x);
                float row=p.y>0 ? 3 : 2;
                float mist=smoothstep(8.5*_Spacing,9.5*_Spacing,p.x);
                float roof=smoothstep(8.5*_Spacing,9.5*_Spacing,-p.x);
                float stars=smoothstep(14.5*_Spacing,15.5*_Spacing,p.x);
                float stepX=_Spacing;
                if(p.x < -9*_Spacing){p.x+=12*_Spacing;row-=1;if(p.y<0)stepX*=1.5;}
                else if(p.x>15*_Spacing)
                {
                    p.x-=18*_Spacing;
                    row-=1;
                    // The two night roof workers straddle the centre of their row.
                    if(p.y<0){stepX*=1.5;p.x=abs(p.x)-.5*stepX;row=0;}
                }
                else if(p.x>9*_Spacing){p.x-=12*_Spacing;row-=1;}
                else if(abs(p.x)>3.5*_Spacing){p.x-=sign(p.x)*6*_Spacing;row-=1;}
                float2 d=float2(p.x-clamp(round(p.x/stepX),-row,row)*stepX,abs(p.y)-_Aisle);
                float r2=dot(d,d);
                float ao=.33*exp2(-r2*16)+.14*exp2(-r2*3.1);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.ws));
                float3 base=lerp(float3(.29,.386,.402),float3(.56,.59,.56),exp2(-r2*.75));
                float3 slate=lerp(float3(.077,.116,.19),float3(.209,.262,.315),exp2(-r2*.75));
                base=lerp(base,slate,night);
                base=lerp(base,float3(.104,.105,.198)+float3(.136,.16,.22)*exp2(-r2*.75),mist);
                base=lerp(base,base*float3(.65,1.1,1.16),pool);
                base=lerp(base,lerp(float3(.39,.267,.233),float3(.71,.55,.42),exp2(-r2*.75)),roof);
                base=lerp(base,lerp(float3(.063,.086,.18),float3(.188,.245,.391),exp2(-r2*.75)),stars);
                // The bright blue floor needs a deeper contact shadow under the night cast.
                float2 foot=float2(abs(d.x)-.15,d.y+.075);
                ao+=stars*(p.y<0 ? .43*exp2(-dot(foot,foot)*13) : .24*exp2(-r2*7));
                base*=lerp(float3(.58,.68,.77),1,sun.shadowAttenuation)*(1-ao);
                float haze=smoothstep(4,21,distance(i.ws,_WorldSpaceCameraPos));
                haze*=1-smoothstep(5,10,_WorldSpaceCameraPos.y);
                return half4(lerp(base,_Backdrop.rgb,haze),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }
}
