using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Daybreak
{
    public enum ScreenState { Title, Loadout, Playing, Pause, End }

    public sealed class YardGame : MonoBehaviour
    {
        public YardLevel level;
        public Camera eye;
        public YardHud hud;
        public ScreenState State { get; private set; }
        public Battle Round { get; private set; }
        public readonly List<PlantType> hand = new();
        public int Selected { get; private set; }
        public float sensitivity = .125f;
        YardView view;
        Vector3 panorama;
        Quaternion lookAt;
        float yaw, pitch, elapsed;
        Renderer[] edges;
        static readonly Plane Soil = new(Vector3.up, Vector3.zero);

        void Awake()
        {
            panorama = eye.transform.position;
            lookAt = eye.transform.rotation;
            view = new YardView(level, transform);
            edges = view.marker.GetComponentsInChildren<Renderer>(true);
            hand.AddRange(level.plants);
            hud.Bind(this);
            Menu();
        }

        public void Menu()
        {
            view.Reset();
            Round = null;
            Change(ScreenState.Title);
        }

        public void Choose() => Change(ScreenState.Loadout);

        public void Toggle(PlantType kind)
        {
            if (!hand.Remove(kind) && hand.Count < 8) hand.Add(kind);
            hud.Options();
        }

        public void Begin()
        {
            if (hand.Count == 0) return;
            view.Reset();
            Round = new Battle(level);
            Selected = 0;
            elapsed = yaw = 0;
            pitch = 16;
            eye.fieldOfView = 71;
            eye.transform.SetPositionAndRotation(new Vector3(0, 1.82f, -.55f), Quaternion.Euler(pitch, 0, 0));
            Change(ScreenState.Playing);
            Aim(false);
        }

        public void Resume() => Change(ScreenState.Playing);

        void Change(ScreenState next)
        {
            State = next;
            if (next == ScreenState.Title || next == ScreenState.End)
            {
                eye.transform.SetPositionAndRotation(panorama, lookAt);
                eye.fieldOfView = 52;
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

        void Update()
        {
            var k = Keyboard.current;
            if (k != null && k.escapeKey.wasPressedThisFrame)
            {
                if (State == ScreenState.Playing) Change(ScreenState.Pause);
                else if (State == ScreenState.Pause) Resume();
                else if (State != ScreenState.Title) Menu();
                return;
            }
            if (State == ScreenState.End) view.FinishDeaths();
            if (State != ScreenState.Playing) return;
            if (k != null)
            {
                for (int i = 0; i < hand.Count; i++)
                    if (k[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) Selected = i;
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
                eye.transform.SetPositionAndRotation(pos, Quaternion.Euler(pitch, yaw, 0));
            }
            const float tick = 1f / 60;
            elapsed += Time.deltaTime;
            while (elapsed >= tick)
            {
                Round.Step(tick, eye.transform.position);
                elapsed -= tick;
            }
            if (Round.Outcome == Result.Playing) Aim(k != null && k.eKey.wasPressedThisFrame);
            else Change(ScreenState.End);
            view.Draw(Round);
        }

        void Aim(bool sow)
        {
            Ray ray = new(eye.transform.position, eye.transform.forward);
            var kind = hand[Selected];
            string reason = "Наведите на грядку";
            int aimLane = -1;
            view.marker.SetActive(false);
            if (Soil.Raycast(ray, out float distance) && level.Cell(ray.GetPoint(distance), out int lane, out int row))
            {
                aimLane = lane;
                if (sow) Round.Sow(kind, lane, row);
                reason = Round.Blocked(kind, lane, row);
                view.marker.transform.position = level.Position(lane, row);
                view.marker.SetActive(true);
                foreach (var edge in edges) edge.sharedMaterial = reason == null ? hud.free : hud.blocked;
            }
            hud.Refresh(reason, aimLane);
        }
    }
}
