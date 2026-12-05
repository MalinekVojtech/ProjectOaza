using ProjectOaza.AI;
using ProjectOaza.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectOaza.Systems
{
    /// <summary>
    /// Picks the music from what is happening: a boss fight, a fight, the night or a calm moment.
    /// A fight keeps its music for a few seconds after the last enemy, so it does not flicker.
    /// </summary>
    public sealed class MusicDirector : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        [SerializeField] private string menuScene = "MainMenu";
        [Tooltip("Fighting enemies further than this from the player do not count.")]
        [SerializeField, Min(1f)] private float fightDistance = 28f;
        [Tooltip("Seconds the fight music keeps playing after the fight.")]
        [SerializeField, Min(0f)] private float fightHold = 6f;
        [SerializeField, Min(0.1f)] private float checkInterval = 0.5f;

        private Transform player;
        private float checkTimer;
        private float fightEndTime;
        private float bossEndTime;

        private void Update()
        {
            checkTimer -= Time.unscaledDeltaTime;
            if (checkTimer > 0f)
            {
                return;
            }

            checkTimer = checkInterval;
            GameAudio.SetMusic(PickMood());
        }

        private MusicMood PickMood()
        {
            if (SceneManager.GetActiveScene().name == menuScene)
            {
                return MusicMood.Calm;
            }

            if (player == null)
            {
                GameObject found = GameObject.FindGameObjectWithTag(PlayerTag);
                player = found != null && found.activeInHierarchy ? found.transform : null;
            }

            if (player != null)
            {
                FindFights();
            }

            if (Time.time < bossEndTime)
            {
                return MusicMood.Boss;
            }

            if (Time.time < fightEndTime)
            {
                return MusicMood.Combat;
            }

            return WorldClock.IsNightHere ? MusicMood.Night : MusicMood.Calm;
        }

        private void FindFights()
        {
            float range = fightDistance * fightDistance;
            foreach (Enemy enemy in Enemy.Active)
            {
                if (!enemy.IsFighting)
                {
                    continue;
                }

                if (enemy.Data.IsBoss)
                {
                    bossEndTime = Time.time + fightHold;
                }
                else if ((enemy.transform.position - player.position).sqrMagnitude < range)
                {
                    fightEndTime = Time.time + fightHold;
                }
            }
        }
    }
}
