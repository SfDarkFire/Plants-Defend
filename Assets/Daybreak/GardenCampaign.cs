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
        ulong cleared;

        public GardenProgress(GardenCampaign campaign, string key=null)
        {
            this.campaign=campaign;
            this.key=key;
            // The original key is the low word, including its sign bit at level 32.
            if(!string.IsNullOrEmpty(key))
                cleared=(uint)PlayerPrefs.GetInt(key,0) | ((ulong)(uint)PlayerPrefs.GetInt(key+".high",0)<<32);
        }

        public bool Cleared(int index) => index>=0 && index<campaign.levels.Length && (cleared & (1UL<<index))!=0;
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
            cleared|=1UL<<index;
            if(!string.IsNullOrEmpty(key))
            {
                PlayerPrefs.SetInt(key,unchecked((int)cleared));
                PlayerPrefs.SetInt(key+".high",unchecked((int)(cleared>>32)));
                PlayerPrefs.Save();
            }
            return true;
        }
    }
}
