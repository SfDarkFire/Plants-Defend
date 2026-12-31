using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Daybreak
{
    public enum ScreenState { Title, Loadout, Playing, Pause, End }

    public sealed class YardGame : MonoBehaviour
    {
        public Difficulty Mode {get; set;}
        public YardLevel level;
        public GardenCampaign campaign;
        public YardLighting lighting;
        public PlantType[] Roster => campaign && campaign.catalog is {Length:>0} ? campaign.catalog : level.plants;
        public GardenProgress Progress { get; private set; }
        public int LevelIndex { get; private set; }
        public PlantType Earned { get; private set; }
        public float NameTime { get; private set; }
        public Camera eye;
        public YardHud hud;
        public ScreenState State { get; private set; }
        public Battle Round { get; private set; }
        public readonly List<PlantType> hand = new();
        readonly Dictionary<YardLevel, IReadOnlyList<int>> lastLanes = new();
        public int Selected { get; private set; }
        public float sensitivity = .125f;
        YardView view;
        Vector3 panorama;
        Quaternion lookAt;
        float yaw, pitch, elapsed;
        Renderer[] edges;

        void Awake()
        {
            Mode=GameDifficulty.Selected;
            panorama = eye.transform.position;
            lookAt = eye.transform.rotation;
            view = new YardView(level, transform);
            if(campaign) eye.depthTextureMode|=DepthTextureMode.Depth;
            edges = view.marker.GetComponentsInChildren<Renderer>(true);
            if(campaign) OpenProfile(new GardenProgress(campaign,campaign.saveKey));
            else hand.AddRange(level.plants);
            hud.Bind(this);
            Menu();
        }

        public void Menu()
        {
            view.Reset();
            Round = null;
            Change(ScreenState.Title);
        }

        public void OpenProfile(GardenProgress record)
        {
            Progress=record;
            SetLevel(record.Current);
        }

        void SetLevel(int index)
        {
            LevelIndex=index;
            level=campaign.levels[index];
            Preview(level);
            hand.Clear();
            // The suggested hand may vary by chapter. The player can always
            // replace it from the campaign-wide collection.
            foreach(var kind in level.plants)
                if(Progress.Has(kind) && hand.Count<8) hand.Add(kind);
        }

        void Overview(YardLevel yard)
        {
            if(yard.roof)
            {
                Vector3 from=new(0,5.86f,-3.1f);
                eye.transform.SetPositionAndRotation(from,Quaternion.LookRotation(new Vector3(0,-.8f,12)-from));
            }
            else if(yard.backyard)
            {
                Vector3 from=new(0,5.75f,-2.61f);
                eye.transform.SetPositionAndRotation(from,Quaternion.LookRotation(new Vector3(0,0,9.46f)-from));
            }
            else eye.transform.SetPositionAndRotation(panorama,lookAt);
            eye.fieldOfView=52;
        }

        public void Preview(YardLevel yard)
        {
            if(lighting)
            {
                lighting.SetYard(yard.backyard,yard.night,yard.roof,yard.finale);
                view.water=yard.backyard?lighting.Water:null;
            }
            view.Prepare(yard);
            Overview(yard);
        }

        public void PickLevel(int index)
        {
            if(!Progress.Available(index)) return;
            view.Reset();
            Round=null;
            SetLevel(index);
            Choose();
        }

        public void Choose() => Change(ScreenState.Loadout);

        public void Toggle(PlantType kind)
        {
            if(campaign && (!Progress.Has(kind) || System.Array.IndexOf(Roster,kind)<0)) return;
            if (!hand.Remove(kind) && hand.Count < 8) hand.Add(kind);
            hud.Options();
        }

        public bool ValidHand()
        {
            if(!campaign) return hand.Count>0;
            if(hand.Count>8) return false;
            bool damage=false;
            foreach(var p in hand)
            {
                if(!Progress.Has(p) || System.Array.IndexOf(Roster,p)<0) return false;
                if(p.damage>0 && p.price<=level.startEnergy && (!p.Aquatic || level.backyard)) damage=true;
            }
            return damage;
        }

        public void Begin()
        {
            if (!ValidHand()) return;
            view.Reset(level);
            lastLanes.TryGetValue(level, out var previous);
            Round = new Battle(level, previous, level.finale || !campaign ? Difficulty.Normal : Mode);
            if(level.finale)view.BeginRobot(eye);
            if (level.schedule) lastLanes[level] = Round.LaneOrder;
            Earned=null;
            NameTime=0;
            Selected = 0;
            elapsed = yaw = 0;
            pitch = level.finale?-14:level.roof?6:16;
            eye.fieldOfView = 71;
            var start=level.roof?new Vector3(0,level.Surface(.24f)+1.82f,.24f):new Vector3(0,1.82f,-.55f);
            eye.transform.SetPositionAndRotation(start, Quaternion.Euler(pitch, 0, 0));
            Change(ScreenState.Playing);
            Aim(false);
        }

        public void Pause() => Change(ScreenState.Pause);
        public void Resume() => Change(ScreenState.Playing);

        public void SelectSlot(int slot)
        {
            if(slot<0 || slot>=hand.Count) return;
            Selected=slot;
            NameTime=1.5f;
        }

        void Change(ScreenState next)
        {
            State = next;
            if(next==ScreenState.End && campaign && Round.Outcome==Result.Victory &&
                Progress.Complete(LevelIndex)) Earned=level.reward;
            if (next == ScreenState.Title || next == ScreenState.End)
            {
                Overview(level);
            }
            bool play = next == ScreenState.Playing;
            Cursor.lockState = play ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !play;
            view.marker.SetActive(false);
            hud.RenderState(next);
            view.SetPaused(next == ScreenState.Pause);
        }

        void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void ReturnToHilltop()
        {
            if (campaign && State == ScreenState.Title && Application.CanStreamedLevelBeLoaded("Hilltop"))
                UnityEngine.SceneManagement.SceneManager.LoadScene("Hilltop");
        }

        void Update()
        {
            var k = Keyboard.current;
            if (k != null && k.escapeKey.wasPressedThisFrame)
            {
                if (State == ScreenState.Playing) Pause();
                else if (State == ScreenState.Pause) Resume();
                else if (State != ScreenState.Title) Menu();
                else if (hud.day && hud.day.controls.activeSelf) hud.day.ShowHelp(false);
                else ReturnToHilltop();
                return;
            }
            if (State == ScreenState.End) view.FinishDeaths();
            if (State != ScreenState.Playing) return;
            NameTime=Mathf.Max(0,NameTime-Time.deltaTime);
            if (k != null)
            {
                for (int i = 0; i < hand.Count; i++)
                    if (k[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) SelectSlot(i);
                Vector2 move = new((k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0),
                                   (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0));
                var delta = Application.isFocused ? Mouse.current?.delta.ReadValue() ?? Vector2.zero : Vector2.zero;
                yaw += delta.x * sensitivity;
                pitch = Mathf.Clamp(pitch - delta.y * sensitivity, -75, 86);
                var forward = Quaternion.Euler(0, yaw, 0);
                var pos = eye.transform.position + forward * new Vector3(move.x, 0, move.y).normalized * (6.2f * Time.deltaTime);
                float side = level.lanes * level.laneWidth * .5f + .8f;
                pos.x = Mathf.Clamp(pos.x, -side, side);
                pos.z = Mathf.Clamp(pos.z, -.8f, level.Z(level.cells - 1) + 1.8f);
                if(level.roof)
                {
                    float rail=level.lanes*level.laneWidth*.5f-.24f;
                    pos.x=Mathf.Clamp(pos.x,-rail,rail);
                    pos.z=Mathf.Clamp(pos.z,.16f,level.PoolEnd-.16f);
                    pos.y=level.Surface(pos.z)+1.82f;
                }
                if(level.backyard)
                {
                    pos.x=Mathf.Clamp(pos.x,-8.4f,8.4f);
                    float edge=Mathf.Min(2.63f-Mathf.Abs(pos.x),Mathf.Min(pos.z-level.PoolStart,level.PoolEnd-pos.z));
                    pos.y=1.82f-.39f*Mathf.SmoothStep(0,1,edge/.68f);
                }
                eye.transform.SetPositionAndRotation(pos, Quaternion.Euler(pitch, yaw, 0));
            }
            const float tick = 1f / 60;
            elapsed += Time.deltaTime;
            while (elapsed >= tick)
            {
                Round.Step(tick, eye.transform.position);
                elapsed -= tick;
            }
            if (Round.Outcome == Result.Playing)
                Aim(k != null && k.eKey.wasPressedThisFrame, campaign && k != null && k.fKey.wasPressedThisFrame);
            else Change(ScreenState.End);
            view.Draw(Round);
        }

        void Aim(bool sow, bool dig = false)
        {
            Ray ray = new(eye.transform.position, eye.transform.forward);
            var kind = hand[Selected];
            string reason = level.roof ? "Наведите на клетку" : "Наведите на грядку";
            int aimLane = -1;
            bool canDig = false;
            view.marker.SetActive(false);
            if (level.Aim(ray,out int lane,out int row))
            {
                aimLane = lane;
                if (dig) Round.Dig(lane, row);
                else if (sow) Round.Sow(kind, lane, row);
                reason = Round.Blocked(kind, lane, row);
                canDig = campaign && Round.grid[lane,row] != null && reason!=null;
                view.marker.transform.position = level.Position(lane, row)+
                    (level.IsWater(lane)?Vector3.up*.103f:Vector3.zero);
                view.marker.transform.rotation=level.Tilt(level.Z(row));
                view.marker.transform.localScale=new Vector3(1,1,1/Mathf.Cos(level.Pitch(level.Z(row))*Mathf.Deg2Rad));
                view.marker.SetActive(true);
                foreach (var edge in edges) edge.sharedMaterial = reason == null ? hud.free : hud.blocked;
            }
            hud.Refresh(reason, aimLane, canDig);
        }
    }
}
