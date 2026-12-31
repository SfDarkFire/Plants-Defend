using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

namespace Daybreak
{
    public sealed class HilltopMenu : MonoBehaviour
    {
        public Camera eye;
        public Transform stone;
        public Renderer adventure, exit, vase, plaque;
        public HilltopSettings settings;
        public GameObject hint, confirmation, reticle;
        public TMP_Text action;
        public Renderer Hovered { get; private set; }

        const float Reach = 6.4f;
        const float Speed = 3.2f;
        bool loading;
        int acceptLookAfter;
        MaterialPropertyBlock highlight;

        void Awake()
        {
            highlight = new MaterialPropertyBlock();
            highlight.SetColor("_BaseColor", new Color(1.48f,1.3f,.82f));
            Lock(true);
        }

        void Lock(bool walking)
        {
            // The editor can report the cursor warp as movement when Game View gains focus.
            if (walking) acceptLookAfter = Time.frameCount + 3;
            Cursor.lockState = walking ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !walking;
        }

        void OnDisable() => Lock(false);

        void OnApplicationFocus(bool focused)
        {
            if (focused && !loading && isActiveAndEnabled) Lock(!settings.gameObject.activeSelf);
        }

        public void Walk(Vector2 motion, float distance)
        {
            Vector2 v = Vector2.ClampMagnitude(motion,1);
            Vector3 position = eye.transform.position +
                Quaternion.Euler(0,eye.transform.eulerAngles.y,0) * new Vector3(v.x,0,v.y) * distance;
            position.x = Mathf.Clamp(position.x,-2.5f,2.65f);
            position.z = Mathf.Clamp(position.z,-3f,2.65f);

            // The only edge of the plinth inside the walkable area is its front.
            Vector3 local = stone.InverseTransformPoint(position);
            if (local.z < 1.52f)
            {
                local.z = 1.52f;
                position = stone.TransformPoint(local);
            }
            eye.transform.position = position;
        }

        Renderer Target()
        {
            var origin = stone.InverseTransformPoint(eye.transform.position);
            var dir = stone.InverseTransformDirection(eye.transform.forward);
            if (dir.z >= 0 || origin.z <= .4f) return null;
            var ray = new Ray(origin,dir);
            bool Hit(Renderer button)
            {
                Bounds bounds = button.localBounds;
                if (!bounds.IntersectRay(ray,out float distance) || distance > Reach) return false;
                Vector3 p = ray.GetPoint(distance)-bounds.center;
                return Mathf.Abs(p.x)+Mathf.Abs(p.y) < bounds.extents.x+bounds.extents.y-.15f;
            }
            var vaseArea=vase.localBounds;
            vaseArea.Encapsulate(plaque.localBounds);
            if(vaseArea.IntersectRay(ray,out float distance) && distance<=Reach)return plaque;
            return Hit(adventure) ? adventure : Hit(exit) ? exit : null;
        }

        void Focus(Renderer button)
        {
            if (Hovered == button) return;
            if (Hovered) Hovered.SetPropertyBlock(null);
            Hovered = button;
            hint.SetActive(button);
            if (!button) return;
            action.text = button == adventure ? "Выбрать уровень" :
                button == plaque ? "Настройки" : "Выйти из игры";
            button.SetPropertyBlock(highlight);
        }

        public void OpenSettings()
        {
            Focus(null);
            reticle.SetActive(false);
            Lock(false);
            settings.Open();
        }

        public void CloseSettings()
        {
            settings.gameObject.SetActive(false);
            reticle.SetActive(true);
            Lock(true);
        }

        void Update()
        {
            if (loading) return;
            var keys = Keyboard.current;
            if(settings.gameObject.activeSelf)
            {
                settings.Input(keys);
                return;
            }
            bool use = keys != null && keys.eKey.wasPressedThisFrame;
            if (confirmation.activeSelf)
            {
                if (keys != null && keys.escapeKey.wasPressedThisFrame)
                {
                    confirmation.SetActive(false);
                    reticle.SetActive(true);
                    Lock(true);
                }
                else if (use)
                {
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#else
                    Application.Quit();
#endif
                }
                return;
            }

            var mouse = Mouse.current;
            if (mouse != null && Application.isFocused)
            {
                if (mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked) Lock(true);
                var delta = mouse.delta.ReadValue();
                bool warp = Mathf.Abs(delta.x) >= Screen.width*.5f || Mathf.Abs(delta.y) >= Screen.height*.5f;
                var turn = Time.frameCount > acceptLookAfter && !warp ? delta*.125f : Vector2.zero;
                if (turn != Vector2.zero)
                {
                    var angles = eye.transform.eulerAngles;
                    float pitch = Mathf.Clamp(Mathf.DeltaAngle(0,angles.x)-turn.y,-74,74);
                    eye.transform.rotation = Quaternion.Euler(pitch,angles.y+turn.x,0);
                }
            }
            if (keys != null)
            {
                var move = new Vector2(keys.dKey.ReadValue()-keys.aKey.ReadValue(),
                                       keys.wKey.ReadValue()-keys.sKey.ReadValue());
                Walk(move,Speed*Mathf.Min(Time.unscaledDeltaTime,.1f));
            }
            Focus(Target());
            if (!use || !Hovered) return;
            if(Hovered==plaque)
            {
                OpenSettings();
                return;
            }
            bool play = Hovered == adventure;
            Focus(null);
            reticle.SetActive(false);
            if (play)
            {
                loading = true;
                Lock(false);
                SceneManager.LoadSceneAsync("FrontYardDay");
            }
            else confirmation.SetActive(true);
        }
    }
}
