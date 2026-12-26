using UnityEngine;

namespace Daybreak
{
    // One world-space path shared by the authored crossing rig and the live battle.
    public static class FenceRoute
    {
        public const float FenceZ=25.6f, Height=2.7f, Summit=4, Down=4.91f, Ground=8.91f;
        public const float Spawn=FenceZ+3, Landing=FenceZ-3;
        public static Vector3 Position(float x,float t)
        {
            float rise=Mathf.Clamp01(t/Summit);
            float cross=Mathf.Clamp01((t-Summit)/(Down-Summit));
            float lower=Mathf.Clamp01((t-Down)/(Ground-Down));
            // The stance foot spends half a stride on its rung. Offset the hips by half
            // a step, easing back to level ground at either end of the ladder.
            float progress=rise+lower;
            float offset=.5f*Mathf.Min(1,20*Mathf.Min(progress,2-progress));
            float y=Height*(Mathf.Clamp01(rise+offset*.1f)-Mathf.Clamp01(lower+offset*.1f*(cross>=1?1:0)));
            float z=FenceZ+3-2.4f*progress-1.2f*cross-.24f*offset;
            return new Vector3(x,y,z);
        }
    }
}
