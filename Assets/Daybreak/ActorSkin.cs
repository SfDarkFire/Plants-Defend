using UnityEngine;

namespace Daybreak
{
    // One instance per pooled character. The actor owns its timing and world movement.
    public sealed class ActorSkin : MonoBehaviour
    {
        public Animator animator;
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
        }

        public void Play(int state, bool restart = false)
        {
            if (state == current && !restart) return;
            current = state;
            animator.Play(state, 0, 0);
        }
    }
}
