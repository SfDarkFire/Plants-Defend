Shader "Daybreak/Orchard"
{
    Properties
    {
        _BaseColor("Tint",Color)=(1,1,1,1)
        _Cull("Cull",Float)=2
        _Harvest("Stored sunlight",Range(0,1))=0
        _Landscape("Outdoor haze",Range(0,1))=0
        _Stone("Stone grain",Range(0,1))=0
        _Grass("Grass texture",Range(0,1))=0
        _Arrival("Emergence from mist",Range(0,1))=1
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
            #include "GardenNoise.hlsl"
            struct App { float4 vertex : POSITION; float3 normal : NORMAL; half4 color : COLOR; };
            struct Data { float4 pos : SV_POSITION; float3 ws : TEXCOORD0; half3 n : TEXCOORD1; half3 paint : TEXCOORD2; };
            CBUFFER_START(UnityPerMaterial)
            float4 _BaseColor;
            float _Harvest;
            float _Landscape;
            float _Grass;
            float _Stone;
            float _Arrival;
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
                if (_Arrival < 1)
                    clip(_Arrival - frac(52.982 * frac(dot(floor(i.pos.xy),float2(.06711056,.00583715)))));
                float3 v = normalize(GetWorldSpaceViewDir(i.ws));
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.ws));
                float3 l = sun.direction;
                float ndl = dot(n,l);
                float facing = saturate(dot(n,v));
                float wrap = smoothstep(-.48,.96,ndl);
                float shadow = lerp(.37,1,sun.shadowAttenuation);
                float3 c = i.paint * _BaseColor.rgb;
                float3 fill = lerp(float3(.4,.42,.55),float3(.82,.93,1.05),n.y*.5+.5);
                float3 color = c*(fill + wrap*shadow*float3(.84,.72,.48));
                float gloss = pow(saturate(dot(normalize(l+v),n)),38);
                color += (.045+.09*c)*gloss*shadow;
                color += pow(1-facing,3)*saturate(.31+.62*n.y-.67*ndl)*(.11+c*.66)*float3(.94,1,1.1);
                float gold = saturate((c.r-c.b)*1.4) * smoothstep(.16,.56,c.g);
                color += gold * _Harvest * float3(.75,.49,.075);
                if (_Stone>0)
                {
                    float2 p=float2(i.ws.x+.63*i.ws.z,i.ws.y-.39*i.ws.z);
                    float fleck=gardenNoise(p*97);
                    float grain=.711+.45*wisp(p*4.4)+.132*fleck;
                    grain-=.23*smoothstep(.78,.89,fleck);
                    color*=lerp(1,grain,_Stone);
                }
                if (_Grass>.5)
                {
                    float2 p=i.ws.xz;
                    float blades=gardenNoise(float2(p.x*53,p.y*21)+1.2*sin(10*p.y));
                    float mottling=wisp(p*.917);
                    color*=.672+.254*blades+.354*mottling;
                    color*=lerp(float3(.55,.65,.82),float3(.88,.913,1),sun.shadowAttenuation);
                    color+=float3(.087,.077,.014)*smoothstep(.75,.88,blades);
                }
                if (_Landscape>.5)
                {
                    float depth=distance(i.ws,_WorldSpaceCameraPos);
                    float haze=saturate(.07*smoothstep(9,26,depth)+.39*smoothstep(27,65,depth));
                    color=lerp(color,float3(.627,.508,.835),haze);
                }
                return float4(lerp(float3(.475,.199,.791),color,_Arrival),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
