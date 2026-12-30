using UnityEngine;

namespace Daybreak
{
    // The front garden shares its geometry between day and night. Load the pool only on demand.
    public sealed class YardLighting : MonoBehaviour
    {
        public Light sun;
        public Material roofSky;
        public Material moonSky, moonGrass, moonTown, windows;
        public Transform garden;
        public GameObject poolPrefab;
        public GameObject roofPrefab;
        GameObject pool, roof;
        Vector3 gardenPosition;
        Quaternion gardenRotation;
        public Renderer Water { get; private set; }
        MeshRenderer[] poolSurfaces;
        Material[] poolDay,poolNight;
        GameObject lanterns;
        bool moonlit;
        void PreparePool()
        {
            poolSurfaces=pool.GetComponentsInChildren<MeshRenderer>(true);
            poolDay=System.Array.ConvertAll(poolSurfaces,r=>r.sharedMaterial);
            poolNight=System.Array.ConvertAll(poolSurfaces,r=>r.name switch
            {
                "Swimming pool"=>r.sharedMaterial,
                "Hearth" or "Cottage" or "Villa" or "PoolLamp"=>windows,
                "Meadow" or "Stripe" or "Lawn" or "Turf"=>moonGrass,
                _=>r.sharedMaterial.name=="Turf"?moonGrass:moonTown
            });
            lanterns=new GameObject("Garden lanterns");
            lanterns.transform.SetParent(pool.transform,false);
            foreach(float x in new[]{-10.55f,10.55f})
                foreach(float z in new[]{.38f,9.43f,20.36f})
                {
                    var lamp=new GameObject("Lantern").AddComponent<Light>();
                    lamp.transform.SetParent(lanterns.transform,false);
                    lamp.transform.position=new Vector3(x,2.87f,z);
                    lamp.range=5;
                    lamp.color=new Color(1,.55f,.21f);
                    lamp.intensity=3;
                }
            lanterns.SetActive(false);
        }

        public void SetYard(bool backyard,bool night,bool rooftop=false,bool final=false)
        {
            if(dayPaint==null)
            {
                gardenPosition=garden.position;
                gardenRotation=garden.rotation;
            }
            SetNight(night);
            if(rooftop && !roof)roof=Instantiate(roofPrefab);
            if(roof)roof.SetActive(rooftop && !final);
            if(night)RenderSettings.skybox=rooftop && roofSky?roofSky:moonSky;
            if(rooftop)garden.SetPositionAndRotation(new Vector3(0,-10.678f,-4.74f),Quaternion.Euler(0,180,0));
            else garden.SetPositionAndRotation(gardenPosition,gardenRotation);
            if(backyard && !pool)
            {
                pool=Instantiate(poolPrefab);
                Water=pool.transform.Find("Pool/Swimming pool").GetComponent<Renderer>();
                PreparePool();
            }
            if(pool) pool.SetActive(backyard);
            if(backyard && moonlit!=night)
            {
                moonlit=night;
                lanterns.SetActive(night);
                for(int i=0;i<poolSurfaces.Length;i++)
                    poolSurfaces[i].sharedMaterial=night?poolNight[i]:poolDay[i];
            }
            if(backyard)
            {
                var block=new MaterialPropertyBlock();
                block.SetFloat("_Night",night?1:0);
                Water.SetPropertyBlock(block);
            }
            garden.gameObject.SetActive(!backyard);
        }
        MeshRenderer[] surfaces;
        Material[] nightPaint;
        Material[] dayPaint;
        Color daylight, ambient;
        float intensity, shadow;
        Quaternion angle;
        Material daySky;
        public bool Night { get; private set; }

        public void SetNight(bool night)
        {
            if(dayPaint==null)
            {
                surfaces=garden.GetComponentsInChildren<MeshRenderer>(true);
                dayPaint=System.Array.ConvertAll(surfaces,r=>r.sharedMaterial);
                nightPaint=System.Array.ConvertAll(surfaces,r=>r.name switch
                {
                    "Violet haze" => r.sharedMaterial,
                    "Gatepost" or "Chapel" or "Villa" or "Porch" or "Cottage" or "Hearth" or "StreetLamp" => windows,
                    _ => r.sharedMaterial.name=="Turf" ? moonGrass : moonTown
                });
                daylight=sun.color;
                intensity=sun.intensity;
                shadow=sun.shadowStrength;
                angle=sun.transform.rotation;
                ambient=RenderSettings.ambientLight;
                daySky=RenderSettings.skybox;
            }
            if(Night==night) return;
            Night=night;
            for(int i=0;i<surfaces.Length;i++)
                surfaces[i].sharedMaterial=night ? nightPaint[i] : dayPaint[i];
            RenderSettings.skybox=night ? moonSky : daySky;
            RenderSettings.ambientLight=night ? new Color(.27f,.36f,.56f) : ambient;
            sun.transform.rotation=night ? Quaternion.Euler(47,32,0) : angle;
            sun.color=night ? new Color(.68f,.84f,1) : daylight;
            sun.intensity=night ? 1.27f : intensity;
            sun.shadowStrength=night ? .83f : shadow;
        }
    }
}
