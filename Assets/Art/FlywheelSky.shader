Shader "Daybreak/FlywheelSky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "GardenNoise.hlsl"
            struct View { float4 pos:SV_POSITION; float3 ray:TEXCOORD0; };
            View Vert(float3 p:POSITION)
            {
                View o;
                o.pos=TransformObjectToHClip(p);
                o.ray=p;
                return o;
            }
            float starfield(float2 p,float cut)
            {
                float2 cell=floor(p);
                float2 delta=frac(p)-.25-.5*float2(seed(cell+712),seed(cell-59));
                float a=seed(cell);
                float r=dot(delta,delta);
                float size=clamp(dot(fwidth(p),float2(.35,.35)),.025,.165);
                float starlight=exp(-r/(size*size))*.052/size+.125*exp(-r*24);
                return smoothstep(cut,1,a)*starlight;
            }
            half4 Frag(View i):SV_Target
            {
                float3 d=normalize(i.ray);
                float2 dome=d.xz/(1.04+max(-.75,d.y));
                float3 moon=normalize(float3(-.36,.253,1));
                float h=length(d-moon);
                float3 sky=lerp(float3(.047,.119,.326),float3(.002,.005,.054),smoothstep(-.125,.34,d.y));
                float dust=wisp(dome*8);
                sky+=float3(.014,.019,.082)*dust;
                sky+=(starfield(dome*65,.919)+starfield(dome*151,.957)*.416)*
                    float3(.7,.82,1.3)*smoothstep(.028,.197,d.y);
                // Spread cold light through the high haze around the satellite.
                sky+=float3(.106,.4,1.08)*(.91*exp(-h*12)+.053*exp(-h*3.37));
                float3 n=(d-moon)/.055;
                float lapse=saturate(dot(n,n));
                float2 p=float2(n.x,n.y);
                float highlands=wisp(2.31*p+4.22)*.59+wisp(6.6*p)*.41;
                float rock=.3+.65*smoothstep(.33,.633,highlands)+.22*lapse;
                float3 disc=float3(.86,1.04,1.33)*rock+.1;
                sky=lerp(sky,disc,1-smoothstep(.054,.0554,h));
                float2 cirrus=dome*float2(6.2,21.5);
                cirrus.y+=1.2*wisp(cirrus*.67)+.49*sin(cirrus.x*2.7);
                float clouds=wisp(cirrus)*.754+.246*wisp(cirrus*3.14);
                float veil=smoothstep(.57,.823,clouds)*(1-smoothstep(.07,.44,d.y));
                float3 silver=lerp(float3(.078,.145,.414),float3(.55,.853,1.22),exp(-h*6.23));
                sky=lerp(sky,silver,veil*(.21+.53*dust));
                return half4(sky,1);
            }
            ENDHLSL
        }
    }
}
