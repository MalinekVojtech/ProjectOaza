using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Special attack that marks the dangerous area on the ground first.</summary>
    public abstract class TelegraphedAttack : SpecialAttack
    {
        [SerializeField] private AttackTelegraph telegraph;

        protected AttackTelegraph Telegraph => telegraph;

        public override void EndWindup()
        {
            base.EndWindup();
            telegraph.Hide();
        }

        protected void HitCircle(Vector3 center)
        {
            Vector3 offset = Enemy.Target.transform.position - center;
            offset.y = 0f;
            if (offset.magnitude <= Data.Radius)
            {
                HitTarget();
            }
        }
    }
}
