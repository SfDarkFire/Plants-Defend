Shader "Daybreak/Flywheel"
{
    Properties
    {
        _Power("Lamp intensity",Float)=1
        _Heat("Engine heat",Float)=1
        _Hit("Impact",Range(0,1))=0
        _CarVisibility("Camera clearance",Range(0,1))=1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Foundry"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vertexMain
            #pragma fragment fragmentMain
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "GardenNoise.hlsl"
            struct App {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                half4 color : COLOR;
                float2 surface : TEXCOORD0;
                float2 patina : TEXCOORD1;
            };
            struct Data {
                float4 pos : SV_POSITION;
                float3 ws : TEXCOORD0;
                float3 normal : TEXCOORD1;
                half3 paint : TEXCOORD2;
                float2 surface : TEXCOORD3;
                float2 uv : TEXCOORD4;
            };
            CBUFFER_START(UnityPerMaterial)
                float _Power,_Heat,_Hit,_CarVisibility;
            CBUFFER_END
            Data vertexMain(App v)
            {
                Data o;
                o.ws=TransformObjectToWorld(v.vertex.xyz);
                o.pos=TransformWorldToHClip(o.ws);
                o.normal=TransformObjectToWorldNormal(v.normal);
                o.paint=SRGBToLinear(v.color.rgb);
                o.surface=v.surface;
                o.uv=v.patina;
                return o;
            }
            float glint(float3 ray,float3 source,float focus)
            {
                return pow(saturate(dot(ray,normalize(source))),focus);
            }
            half4 fragmentMain(Data i):SV_Target
            {
                float3 n=normalize(i.normal);
                float3 V=GetWorldSpaceNormalizeViewDir(i.ws);
                float3 R=reflect(-V,n);
                float facing=saturate(dot(n,V));
                float edge=pow(1-facing,3);
                float2 p=i.uv;
                float fine=1-smoothstep(.008,.066,max(fwidth(p.x),fwidth(p.y)));
                float grain=lerp(.5,gardenNoise(p*91),fine);
                float patina=wisp(p*4.75);
                float scuff=lerp(.5,gardenNoise(p*float2(7,128)+float2(0,p.x*23)),fine);
                float cargo=step(1.45,i.surface.x);
                float gloss=i.surface.x-2*cargo;
                float rubber=step(gloss,-.01);
                float type=i.surface.y;
                float alloy=smoothstep(.42,.85,gloss);
                float3 base=i.paint*(.91+.18*patina+.086*(grain-.5));
                float chips=smoothstep(.673,.742,.785*patina+.149*grain+.066*scuff);
                float wear=saturate(chips+.63*smoothstep(.807,.974,scuff)*step(.52,patina));
                base=lerp(base,float3(.55,.306,.139),wear*(1-alloy)*(1-rubber));

                Light key=GetMainLight(TransformWorldToShadowCoord(i.ws));
                float3 sun=normalize(float3(-.44,.74,-.64));
                float soft=smoothstep(-.48,1,dot(n,sun))*lerp(.43,1,key.shadowAttenuation);
                float rim=saturate(dot(n,normalize(float3(.82,.55,.72))));
                float3 rise=float3(.92,.56,.27)*saturate(dot(n,normalize(float3(.68,-.58,-.32))));
                float3 light=float3(.089,.12,.199)+float3(.884,.807,.791)*soft
                    +float3(.076,.302,.916)*rim+.29*rise;
                float3 c=base*light*(1-.23*alloy);
                float3 reflectance=lerp(float3(.049,.061,.084),sqrt(max(base,0))*.724,alloy);
                float3 sky=lerp(float3(.124,.044,.022),float3(.219,.394,.682),smoothstep(-.44,.51,R.y));
                sky+=float3(.251,.138,.074)*exp(-9*abs(R.y+.17));
                sky+=float3(.65,.97,1.56)*glint(R,float3(.84,.34,.44),12);
                sky+=float3(1.48,1.318,.985)*glint(R,float3(-.615,.79,-.425),15);
                float sparkle=glint(R,sun,lerp(64,184,gloss));
                float strip=exp(-196*pow(abs(R.y-.55*R.x-.178),2))*smoothstep(-.31,.45,-R.z);
                float roughness=.83+.19*scuff+.126*grain;
                c+=(reflectance*(sky+.49*strip)+sparkle*float3(.78,.68,.542))
                    *roughness*(1-.91*rubber);
                c+=edge*float3(.21,.56,1.0)*(.082+1.18*rim+.183*saturate(n.y));
                if(type>.5 && type<3.5)
                {
                    float energy=type<1.5?_Power:(type<2.5?_Heat:_Power);
                    c=lerp(base*.106,c*.141+base*(1.13+.41*facing)+float3(.069,.018,.002),
                        energy);
                }
                if(type>3.5)
                {
                    float reflection=smoothstep(.22,.69,R.y);
                    float band=1-smoothstep(.045,.1,abs(.265-R.y-.72*R.x));
                    c=base*float3(.245,.355,.56)+sky*.143+float3(.13,.25,.42)*edge;
                    c+=float3(.078,.181,.283)*reflection+float3(.137,.219,.31)*band;
                }
                c+=_Hit*float3(.55,.179,.037)*(.47+edge);
                // The landing zone remains walkable even during the throw.
                if(cargo>.5)clip(_CarVisibility*smoothstep(.49,1.91,distance(i.ws,_WorldSpaceCameraPos))-.001-frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711056,.00583715)))));
                return half4(c,1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
