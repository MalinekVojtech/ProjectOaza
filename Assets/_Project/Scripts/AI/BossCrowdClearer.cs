using System.Collections;
using System.Collections.Generic;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>
    /// When the boss fight begins, everyone who followed the player or wandered around the boss disappears.
    /// Only the boss and the enemies it calls itself stay. Not used in the arena, where the crowd is a part of the wave.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public sealed class BossCrowdClearer : MonoBehaviour
    {
        [Tooltip("Enemies who do not know about the player disappear only this close to the boss.")]
        [SerializeField, Min(0f)] private float calmRadius = 22f;
        [Tooltip("Real seconds before they disappear: by then the intro camera looks away from them.")]
        [SerializeField, Min(0f)] private float delay = 0.8f;

        private Enemy boss;
        private bool wasFighting;

        private void Awake()
        {
            boss = GetComponent<Enemy>();
        }

        private void Update()
        {
            bool isFighting = boss.IsFighting;
            if (isFighting && !wasFighting && !GameManager.Instance.IsArena)
            {
                StartCoroutine(Clear());
            }

            wasFighting = isFighting;
        }

        private IEnumerator Clear()
        {
            // Chosen now: during the delay the boss wakes up enemies nearby and may call its own.
            List<Enemy> crowd = new List<Enemy>();
            foreach (Enemy enemy in Enemy.Active)
            {
                if (!enemy.Data.IsBoss && !enemy.IsBossMinion && !enemy.Health.IsDead && IsInTheWay(enemy))
                {
                    crowd.Add(enemy);
                }
            }

            // The intro stops the game time.
            yield return new WaitForSecondsRealtime(delay);
            foreach (Enemy enemy in crowd)
            {
                // Those killed in the meantime keep their corpse and loot.
                if (enemy != null && !enemy.Health.IsDead)
                {
                    Destroy(enemy.gameObject);
                }
            }
        }

        private bool IsInTheWay(Enemy enemy)
        {
            bool isIdle = enemy.IsCalm && !enemy.IsSearching;
            float distanceSqr = (enemy.transform.position - transform.position).sqrMagnitude;
            return !isIdle || distanceSqr <= calmRadius * calmRadius;
        }
    }
}
