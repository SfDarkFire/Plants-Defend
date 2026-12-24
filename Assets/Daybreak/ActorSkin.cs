using UnityEngine;

namespace Daybreak
{
    // One instance per pooled character. The actor owns its timing and world movement.
    public sealed class ActorSkin : MonoBehaviour
    {
        public Animator animator;
        public SkinnedMeshRenderer plates;
        public SkinnedMeshRenderer lantern;
        MaterialPropertyBlock paint;
        SkinnedMeshRenderer[] pieces;
        float visibility = 1;
        static readonly int Arrival = Shader.PropertyToID("_Arrival");
        public void Emerge(float progress)
        {
            progress = Mathf.Clamp01(progress);
            if (progress == visibility) return;
            visibility = progress;
            pieces ??= GetComponentsInChildren<SkinnedMeshRenderer>(true);
            paint ??= new MaterialPropertyBlock();
            paint.SetFloat(Arrival, progress);
            foreach (var piece in pieces)
            {
                piece.SetPropertyBlock(progress == 1 ? null : paint);
                piece.shadowCastingMode = progress < .5f ? UnityEngine.Rendering.ShadowCastingMode.Off :
                    UnityEngine.Rendering.ShadowCastingMode.On;
            }
        }
        static readonly int Glow = Shader.PropertyToID("_Harvest");

        public void Charge(float value)
        {
            if (!lantern) return;
            paint ??= new MaterialPropertyBlock();
            paint.SetFloat(Glow, Mathf.Clamp01(value));
            lantern.SetPropertyBlock(paint);
        }
        public float deathDuration;
        public float AttackDuration { get; private set; }
        int current;
        public static readonly int Idle = Animator.StringToHash("Base Layer.Idle");
        public static readonly int Attack = Animator.StringToHash("Base Layer.Attack");
        public static readonly int Walk = Animator.StringToHash("Base Layer.Walk");
        public static readonly int Death = Animator.StringToHash("Base Layer.Death");

        void Awake()
        {
            foreach (var clip in animator.runtimeAnimatorController.animationClips)
                if (clip.name == "Attack") AttackDuration = clip.length;
        }

        void OnEnable()
        {
            current = 0;
            animator.speed = 1;
            if (plates) plates.enabled = true;
            Emerge(1);
            Charge(0);
        }

        public void Play(int state, bool restart = false)
        {
            if (state == current && !restart) return;
            current = state;
            animator.Play(state, 0, 0);
        }
    }
}
