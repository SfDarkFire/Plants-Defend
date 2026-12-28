using UnityEngine;
using UnityEngine.Rendering;

namespace Daybreak
{
    // One world-space density map for the entire pool. R = bank, G = kettle,
    // B = marked silhouettes, A = light or wind. Reuse it across rounds and previews.
    public sealed class PoolMist : MonoBehaviour
    {
        const int Samples=128, Width=24;
        const float End=FenceRoute.FenceZ+.6f;
        readonly Color32[] pixels=new Color32[Width*Samples];
        Texture2D curtain;
        MaterialPropertyBlock block;
        MeshRenderer sheet;
        float last=-1;

        public static PoolMist Create(Transform parent)
        {
            var obj=GameObject.CreatePrimitive(PrimitiveType.Quad);
            obj.name="Pool mist";
            obj.transform.SetParent(parent,false);
            obj.transform.position=new Vector3(0,1,12);
            obj.transform.localScale=Vector3.one*72;
            Destroy(obj.GetComponent<Collider>());
            var fog=obj.AddComponent<PoolMist>();
            fog.sheet=obj.GetComponent<MeshRenderer>();
            fog.sheet.shadowCastingMode=ShadowCastingMode.Off;
            fog.sheet.receiveShadows=false;
            // The shader draws in clip space even when the quad is behind the camera.
            fog.sheet.localBounds=new Bounds(Vector3.zero,Vector3.one*2);
            fog.curtain=new Texture2D(Width,Samples,TextureFormat.RGBA32,false,true)
                {name="Pool visibility",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
            fog.block=new MaterialPropertyBlock();
            fog.block.SetTexture("_Curtain",fog.curtain);
            return fog;
        }

        public void Prepare(YardLevel map)
        {
            gameObject.SetActive(map.Foggy && map.mist);
            if(!gameObject.activeSelf)return;
            sheet.sharedMaterial=map.mist;
            last=-1;
            Render(map,null);
        }

        void OnDestroy()
        {
            if(curtain) Destroy(curtain);
        }

        public void Render(YardLevel map,Battle battle)
        {
            float t=battle?.TimeInWave??0;
            if(last>=0 && t>=last && t-last<1f/30 && battle!=null)return;
            last=t;
            for(int lane=0;lane<map.lanes;lane++)
            for(int i=0;i<Samples;i++)
            {
                float z=(i+.5f)*End/Samples;
                float bank=Mathf.SmoothStep(0,1,(z-map.MistEdge)/map.spacing+.5f);
                var color=new Color32((byte)(bank*255),0,0,0);
                if(battle!=null && z<=map.visibleFrom && battle.ClearAt(lane,z))color=new Color32(0,0,0,255);
                int start=i*Width+lane*4;
                for(int j=0;j<4;j++)pixels[start+j]=color;
            }
            if(battle!=null)
                foreach(var e in battle.enemies)
                {
                    if(e.crossing)continue;
                    bool reveal=e.dew>0 || e.sonar>0;
                    if(!reveal && e.cloud<=0)continue;
                    for(int i=0;i<Samples;i++)
                    {
                        float dz=(i+.5f)*End/Samples-e.z;
                        if(dz< -1.6f || dz>Mathf.Max(1.6f,e.type.radius+1))continue;
                        float cloud=e.cloud<=0?0:Mathf.Min(1,e.cloud*2)*
                            Mathf.SmoothStep(0,1,dz+1.6f)*Mathf.SmoothStep(0,1,e.type.radius+1-dz);
                        int start=i*Width+4*e.lane;
                        for(int j=start;j<start+4;j++)
                        {
                            if(pixels[j].a>0)continue;
                            if(cloud>0)pixels[j].g=(byte)Mathf.Max(pixels[j].g,cloud*255);
                            if(reveal && Mathf.Abs(dz)<1.07f)pixels[j].b=255;
                        }
                    }
                }
            curtain.SetPixels32(pixels);
            curtain.Apply(false,false);
            block.SetVector("_Field",new Vector4(map.lanes*map.laneWidth,End,t,0));
            sheet.SetPropertyBlock(block);
        }
    }
}
