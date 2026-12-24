#ifndef GARDEN_NOISE
#define GARDEN_NOISE
float seed(float2 p)
{
    float3 t=frac(float3(p.xyx)*float3(.1031,.11369,.13787));
    t+=dot(t,t.yzx+19.19);
    return frac((t.x+t.y)*t.z);
}
float gardenNoise(float2 p)
{
    float2 i=floor(p), f=frac(p);
    f=f*f*(3-2*f);
    return lerp(lerp(seed(i),seed(i+float2(1,0)),f.x),
        lerp(seed(i+float2(0,1)),seed(i+1),f.x),f.y);
}
float wisp(float2 p)
{
    return gardenNoise(p)*.53+gardenNoise(p*2.15)*.27+gardenNoise(p*4.4)*.14+gardenNoise(p*8.9)*.06;
}
#endif
