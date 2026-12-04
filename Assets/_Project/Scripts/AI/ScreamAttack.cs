using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Does not hurt, but calls all enemies in the area.</summary>
    public sealed class ScreamAttack : SpecialAttack
    {
        public override void BeginWindup()
        {
            Enemy.Animator.PlayRoar();
        }

        public override void Execute()
        {
            foreach (Collider other in Physics.OverlapSphere(transform.position, Data.Radius, 1 << gameObject.layer))
            {
                if (other.TryGetComponent(out Enemy ally))
                {
                    ally.Alert();
                }
            }
        }
    }
}
