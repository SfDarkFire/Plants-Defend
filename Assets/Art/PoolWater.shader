Shader "Daybreak/PoolWater"
{
    Properties
    {
        _PoolTime("Seconds",Float)=0
        _Night("Moonlight",Range(0,1))=0
        _Boat("Hull X Z and wake",Vector)=(0,0,0,0)
        _Plant("Plant X Z and ripple",Vector)=(0,0,0,0)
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
            struct App { float4 position : POSITION; };
            struct Data { float4 pos : SV_POSITION; float3 ws : TEXCOORD0; };
            CBUFFER_START(UnityPerMaterial)
            float _PoolTime, _Night;
            float4 _Boat, _Plant;
            CBUFFER_END
            Data vert(App v)
            {
                Data o;
                o.ws = TransformObjectToWorld(v.position.xyz);
                o.pos = TransformWorldToHClip(o.ws);
                return o;
            }

            float meshLine(float v)
            {
                float width = max(.01,fwidth(v));
                return 1-smoothstep(.008,.015+width,abs(frac(v+.5)-.5));
            }
            half4 frag(Data i) : SV_Target
            {
                float t = _PoolTime;
                float2 p = i.ws.xz;
                float2 a = p-_Boat.xy, b = p-_Plant.xy;
                float ra = length(a*float2(1.48,.93));
                float rb = length(b);
                float ripple = sin(ra*26-t*8)*_Boat.z*exp(-abs(ra-.76)*3)
                             + sin(rb*27-t*5)*_Plant.z*exp(-abs(rb-.79)*3.2);
                float2 u = p + .034*sin(6.3*p.yx+t*1.05) + .018*sin(10*p-t*.74) + ripple*.065;
                float border = min(2.64-abs(u.x),9.638-abs(u.y-11.175));
                float2 tile = lerp(p,u,.33)*4;
                float grout = max(meshLine(tile.x),meshLine(tile.y));
                float lap = smoothstep(.105,.129,abs(abs(u.x)-1.4));
                float3 base = lerp(float3(.003,.118,.334),float3(.006,.507,.598),lap);
                base *= .93+.07*sin(dot(floor(tile),float2(5.1,7.23)));
                base += grout*.078;
                float row = meshLine((p.y-1.375)/2.45);
                base += row*.042;
                // Warped light bands converging into animated caustics.
                float2 q = u*8.15 + 1.45*sin(u.yx*4.4+t*.6);
                float f = sin(q.x+t*.56)+cos(q.y-t*.48)+.72*sin(q.x*.77-q.y*.68-t*.41);
                float caustic = pow(saturate(1-abs(f)*.96),8);
                float fleck = sin(q.x*.64+q.y*1.43+t*.27)*cos(q.y*1.4-t*.36);
                caustic *= .65+.62*fleck;
                float light = .86+.12*f+.13*fleck+.82*caustic;
                float3 col = base*light + float3(.095,.33,.32)*caustic;
                float3 eye = normalize(GetWorldSpaceViewDir(i.ws));
                float sky = pow(saturate(1-eye.y),4);
                col = lerp(col,float3(.48,.863,1),sky*(.28+sin(q.y)*.105));
                float shade = GetMainLight(TransformWorldToShadowCoord(i.ws)).shadowAttenuation;
                col *= (.74+.26*shade)*(.70+.30*smoothstep(-.02,.52,border));
                float wake = abs(abs(a.x)-(.435+.32*a.y+.04*sin(a.y*11-t*5)));
                float foam = (1-smoothstep(.008,.078,wake))*smoothstep(-.42,.23,a.y)*(1-smoothstep(.25,1.92,a.y))*_Boat.z;
                col += float3(.75,1,1)*(foam*.83+smoothstep(.48,.87,ripple)*(.71+.36*fleck));
                col *= 1-.41*(_Plant.z*(1-smoothstep(.39,.91,rb)) + _Boat.z*(1-smoothstep(.58,.93,ra)));
                float streak=exp(-abs(p.x+.21*sin(2.16*p.y)+.08*sin(4*t+12*p.y))*2.45);
                float3 moon=col*float3(.12,.22,.46)+float3(.006,.018,.062);
                moon+=float3(.22,.58,.67)*(caustic*.33+streak*(.13+.67*caustic+.22*fleck));
                moon+=float3(.06,.42,.45)*foam+float3(.07,.38,.39)*smoothstep(.41,.84,ripple);
                return half4(lerp(col,moon,_Night),1);
            }
            ENDHLSL
        }
    }
}
