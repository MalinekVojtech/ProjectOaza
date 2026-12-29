using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>Calls small enemies, so that there is always a full group of them.</summary>
    public sealed class SummonAttack : SpecialAttack
    {
        private const float SampleDistance = 3f;

        [SerializeField] private Enemy minionPrefab;
        [Tooltip("Calls help only below the enraged health of the attack data, as a second phase of the fight.")]
        [SerializeField] private bool onlyWhenEnraged;

        private readonly List<Enemy> minions = new List<Enemy>();

        private bool IsEnraged => Enemy.Health.Current < Enemy.Health.Max * Data.EnragedHealth;

        public override bool CanReachTarget()
        {
            if (!base.CanReachTarget() || (onlyWhenEnraged && !IsEnraged))
            {
                return false;
            }

            minions.RemoveAll(minion => minion == null || minion.Health.IsDead);
            return minions.Count < Data.Count;
        }

        public override void BeginWindup()
        {
            Enemy.Animator.PlayRoar();
        }

        public override void Execute()
        {
            for (int i = minions.Count; i < Data.Count; i++)
            {
                Vector3 offset = Quaternion.Euler(0f, 360f * i / Data.Count, 0f) * transform.forward * Data.Radius;
                if (NavMesh.SamplePosition(
                        transform.position + offset, out NavMeshHit hit, SampleDistance, NavMesh.AllAreas))
                {
                    Enemy minion = Instantiate(minionPrefab, hit.position, transform.rotation);
                    // Called to the fight, so they go for the player even when spawned far away.
                    minion.HuntOnStart();
                    minion.IsBossMinion = true;
                    minions.Add(minion);
                }
            }
        }
    }
}
