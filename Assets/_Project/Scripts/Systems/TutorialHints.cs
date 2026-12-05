using System.Collections;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>
    /// Teaches the controls one hint after another when the player first comes to this scene.
    /// Waits while the player is hidden, for example during the intro.
    /// </summary>
    public sealed class TutorialHints : MonoBehaviour
    {
        [Tooltip("Stays the same, so each hint shows only once per playthrough.")]
        [SerializeField] private string id = "Coast";
        [SerializeField, Min(0f)] private float startDelay = 2f;
        [Tooltip("Seconds between the start of two hints.")]
        [SerializeField, Min(0.5f)] private float interval = 6f;
        [SerializeField, TextArea] private string[] hints;

        private IEnumerator Start()
        {
            PlayerHints player = FindAnyObjectByType<PlayerHints>(FindObjectsInactive.Include);
            if (player == null)
            {
                yield break;
            }

            for (int i = 0; i < hints.Length; i++)
            {
                float wait = i == 0 ? startDelay : interval;
                while (wait > 0f)
                {
                    if (player.gameObject.activeInHierarchy)
                    {
                        wait -= Time.deltaTime;
                    }

                    yield return null;
                }

                player.ShowOnce($"Hint.{id}.{i}", hints[i]);
            }
        }
    }
}
