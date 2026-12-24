using UnityEngine;
using UnityEngine.InputSystem;

namespace Daybreak
{
    // Standalone review scene. Each loop includes idle, walk, attack and collapse.
    public sealed class PairReview : MonoBehaviour
    {
        public ActorSkin pod, gardener;
        float clock;
        int phase = -1;
        bool paused;

        void Update()
        {
            var k = Keyboard.current;
            if (k != null && k.spaceKey.wasPressedThisFrame) paused = !paused;
            if (k != null && k.rKey.wasPressedThisFrame) { clock = 0; phase = -1; paused = false; }
            pod.animator.speed = gardener.animator.speed = paused ? 0 : 1;
            if (paused) return;
            clock = (clock + Time.deltaTime) % 12;
            int next = clock < 3 ? 0 : clock < 7 ? 1 : clock < 8 ? 2 : clock < 9 ? 3 : clock < 10.8f ? 4 : 5;
            if (phase != next)
            {
                phase = next;
                pod.Play(phase == 5 ? ActorSkin.Death : phase is 2 or 3 ? ActorSkin.Attack : ActorSkin.Idle, true);
                gardener.Play(phase == 5 ? ActorSkin.Death : phase == 1 ? ActorSkin.Walk :
                    phase is 2 or 3 ? ActorSkin.Attack : ActorSkin.Idle, true);
            }
            float angle = 360 * Mathf.SmoothStep(0, 1, (clock - 3) / 4);
            pod.transform.rotation = Quaternion.Euler(0, 152 + angle, 0);
            gardener.transform.rotation = Quaternion.Euler(0, 198 + angle, 0);
        }
    }
}
