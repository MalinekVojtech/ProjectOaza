using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Hits a circle in front of the boss.</summary>
    public sealed class SlamAttack : TelegraphedAttack
    {
        [SerializeField] private ParticleSystem impactPrefab;

        public override void BeginWindup()
        {
            base.BeginWindup();
            Telegraph.Show(Data.Radius * 2f, Data.Radius * 2f, Windup);
        }

        public override void Execute()
        {
            Telegraph.Hide();

            // The warning is already at the right place, so what the player sees is exactly what hits.
            Vector3 center = Telegraph.transform.position;
            Instantiate(impactPrefab, center, Quaternion.identity);
            HitCircle(center);
        }
    }
}
