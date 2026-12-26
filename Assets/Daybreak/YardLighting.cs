using UnityEngine;

namespace Daybreak
{
    // The front garden shares its geometry between day and night. Load the pool only on demand.
    public sealed class YardLighting : MonoBehaviour
    {
        public Light sun;
        public Material moonSky, moonGrass, moonTown, windows;
        public Transform garden;
        public GameObject poolPrefab;
        GameObject pool;
        public Renderer Water { get; private set; }

        public void SetYard(bool backyard,bool night)
        {
            SetNight(night);
            if(backyard && !pool)
            {
                pool=Instantiate(poolPrefab);
                Water=pool.transform.Find("Pool/Swimming pool").GetComponent<Renderer>();
            }
            if(pool) pool.SetActive(backyard);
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
