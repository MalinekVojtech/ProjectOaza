using ProjectOaza.Combat;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Attack with its own balance and cooldown. One enemy can have several.</summary>
    public abstract class SpecialAttack : EnemyAttack
    {
        [SerializeField] private SpecialAttackData data;

        private float readyTime;

        public override float Windup => data.Windup * TimeMultiplier;
        public override float AimTime => Windup * data.AimPart;
        public override float Duration => Windup + Rest;

        public override SoundData WindupSound => data.WindupSound;
        public override SoundData ExecuteSound => data.ExecuteSound;

        protected SpecialAttackData Data => data;
        protected float Rest => data.Rest * TimeMultiplier;

        private float TimeMultiplier =>
            Enemy.Health.Current < Enemy.Health.Max * data.EnragedHealth ? data.EnragedTime : 1f;

        public override bool CanReachTarget()
        {
            float distance = Enemy.ToTarget.magnitude;
            return Time.time >= readyTime && distance >= data.MinRange && distance <= data.MaxRange;
        }

        public override void EndWindup()
        {
            readyTime = Time.time + data.Cooldown * TimeMultiplier;
        }

        protected void HitTarget()
        {
            Enemy.Target.TakeDamage(
                new DamageInfo(Enemy.ScaleDamage(data.Damage), Enemy.ToTarget.normalized, data.Knockback));
        }
    }
}
