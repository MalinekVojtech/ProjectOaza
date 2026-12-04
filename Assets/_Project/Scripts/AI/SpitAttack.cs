using ProjectOaza.Combat;
using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>Spits acid at the player and around them. The puddles stay for a while.</summary>
    public sealed class SpitAttack : SpecialAttack
    {
        [SerializeField] private AcidPuddle puddlePrefab;
        [SerializeField] private Transform mouth;

        public override void Execute()
        {
            for (int i = 0; i < Data.Count; i++)
            {
                // The first one always aims at the player, so standing still is never safe.
                Vector2 offset = i == 0 ? Vector2.zero : Random.insideUnitCircle.normalized * Data.Spread;
                Vector3 point = Enemy.Target.transform.position + new Vector3(offset.x, 0f, offset.y);

                // Keeps the puddles inside the room.
                if (NavMesh.SamplePosition(point, out NavMeshHit hit, Data.Spread, NavMesh.AllAreas))
                {
                    AcidPuddle puddle = Instantiate(puddlePrefab, hit.position, Quaternion.identity);
                    puddle.Launch(mouth.position, Enemy.ScaleDamage(Data.Damage), Data.Radius);
                }
            }
        }
    }
}
