using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Daybreak
{
    // Selection is a draft until the player explicitly saves it.
    public sealed class HilltopSettings : MonoBehaviour
    {
        public HilltopMenu menu;
        public UnityEngine.UI.Button[] choices;
        public UnityEngine.UI.Button save, cancel;
        public TMP_Text[] labels, percentages;
        public UnityEngine.UI.Image[] markers;
        public Difficulty Draft {get; private set;}

        void Awake()
        {
            for(int i=0;i<choices.Length;i++)
            {
                int index=i;
                choices[index].onClick.AddListener(()=>Select((Difficulty)index));
            }
            save.onClick.AddListener(Apply);
            cancel.onClick.AddListener(menu.CloseSettings);
        }

        public void Open()
        {
            gameObject.SetActive(true);
            Select(GameDifficulty.Selected);
        }

        public void Select(Difficulty value)
        {
            Draft=value;
            for(int i=0;i<choices.Length;i++)
            {
                bool selected=i==(int)value;
                choices[i].image.color=selected ? new Color32(157,244,140,255) : new Color32(32,70,72,255);
                var ink=new Color32(11,42,45,255);
                labels[i].color=selected ? ink : new Color32(245,248,231,255);
                percentages[i].color=selected ? ink : new Color32(255,209,111,255);
                markers[i].enabled=selected;
            }
        }

        public void Apply()
        {
            GameDifficulty.Save(Draft);
            menu.CloseSettings();
        }

        public void Input(Keyboard keys)
        {
            if(keys==null)return;
            if(keys.escapeKey.wasPressedThisFrame) menu.CloseSettings();
            else if(keys.eKey.wasPressedThisFrame) Apply();
            else if(keys.upArrowKey.wasPressedThisFrame || keys.wKey.wasPressedThisFrame)
                Select((Difficulty)(((int)Draft+choices.Length-1)%choices.Length));
            else if(keys.downArrowKey.wasPressedThisFrame || keys.sKey.wasPressedThisFrame)
                Select((Difficulty)(((int)Draft+1)%choices.Length));
        }
    }
}
