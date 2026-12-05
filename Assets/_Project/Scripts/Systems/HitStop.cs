using System.Collections;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>Almost stops the game for a moment when a heavy hit lands, so the hit feels strong.</summary>
    public sealed class HitStop : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float slowTimeScale = 0.05f;

        private Coroutine running;

        private void OnEnable()
        {
            ImpactFeedback.HitStopRequested += Begin;
        }

        private void OnDisable()
        {
            ImpactFeedback.HitStopRequested -= Begin;
            if (running != null)
            {
                Time.timeScale = 1f;
                running = null;
            }
        }

        private void Begin(float duration)
        {
            // Only from normal speed: a paused game or a cutscene keeps its own time scale.
            if (running == null && Mathf.Approximately(Time.timeScale, 1f))
            {
                running = StartCoroutine(Stop(duration));
            }
        }

        private IEnumerator Stop(float duration)
        {
            Time.timeScale = slowTimeScale;
            yield return new WaitForSecondsRealtime(duration);

            // Someone else (the pause menu) may have changed the time scale in the meantime.
            if (Mathf.Approximately(Time.timeScale, slowTimeScale))
            {
                Time.timeScale = 1f;
            }

            running = null;
        }
    }
}
