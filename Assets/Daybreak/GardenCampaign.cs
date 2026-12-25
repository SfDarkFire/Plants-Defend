using UnityEngine;

namespace Daybreak
{
    [CreateAssetMenu(menuName="Daybreak/Campaign")]
    public sealed class GardenCampaign : ScriptableObject
    {
        public string saveKey;
        public YardLevel[] levels;
        public EnemyType[] enemies;
        public PlantType[] starters;
        public PlantType[] catalog;
    }

    // One bit per completed garden. Plant access is derived from rewards, including replays.
    public sealed class GardenProgress
    {
        readonly GardenCampaign campaign;
        readonly string key;
        int cleared;

        public GardenProgress(GardenCampaign campaign, string key=null)
        {
            this.campaign=campaign;
            this.key=key;
            if(!string.IsNullOrEmpty(key)) cleared=PlayerPrefs.GetInt(key,0);
        }

        public bool Cleared(int index) => index>=0 && index<campaign.levels.Length && (cleared & (1<<index))!=0;
        public bool Available(int index) => index>=0 && index<campaign.levels.Length && (index==0 || Cleared(index-1));
        public int Current
        {
            get
            {
                int i=0;
                while(i<campaign.levels.Length-1 && Cleared(i)) i++;
                return i;
            }
        }

        public bool Has(PlantType kind)
        {
            if(!kind) return false;
            if(System.Array.IndexOf(campaign.starters,kind)>=0) return true;
            for(int i=0;i<campaign.levels.Length;i++)
                if(Cleared(i) && campaign.levels[i].reward==kind) return true;
            return false;
        }

        public bool Complete(int index)
        {
            if(!Available(index) || Cleared(index)) return false;
            cleared|=1<<index;
            if(!string.IsNullOrEmpty(key))
            {
                PlayerPrefs.SetInt(key,cleared);
                PlayerPrefs.Save();
            }
            return true;
        }
    }
}
