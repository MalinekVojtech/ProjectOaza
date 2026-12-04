using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Jumps to the place where the player stood and hits everything around the landing.</summary>
    public sealed class LeapAttack : TelegraphedAttack
    {
        private const float LeapTime = 0.5f;
        private const float LeapHeight = 2f;
        private const float GroundOffset = 0.06f;

        [SerializeField] private Transform body;
        [SerializeField] private ParticleSystem impactPrefab;

        private float distance;
        private float timer;

        public override float Duration => base.Duration + LeapTime;

        public override void BeginWindup()
        {
            distance = Enemy.ToTarget.magnitude;
            timer = 0f;
            Enemy.Animator.PlayRoar();
            Telegraph.Show(Data.Radius * 2f, Data.Radius * 2f, Windup + LeapTime);
            MoveTelegraph(distance);
        }

        public override void EndWindup()
        {
            base.EndWindup();
            body.localPosition = Vector3.zero;
        }

        public override void Execute()
        {
            Enemy.Animator.PlayCharge();
        }

        public override void Continue()
        {
            if (timer >= LeapTime)
            {
                return;
            }

            float step = Mathf.Min(Time.deltaTime, LeapTime - timer);
            timer += step;
            float progress = timer / LeapTime;

            Enemy.Agent.Move(transform.forward * (distance * step / LeapTime));
            body.localPosition = Vector3.up * (LeapHeight * 4f * progress * (1f - progress));
            MoveTelegraph(distance * (1f - progress));

            if (timer >= LeapTime)
            {
                Land();
            }
        }

        private void Land()
        {
            body.localPosition = Vector3.zero;
            Telegraph.Hide();
            Enemy.Animator.PlayLocomotion();
            Instantiate(impactPrefab, transform.position, Quaternion.identity);
            HitCircle(transform.position);
        }

        private void MoveTelegraph(float forward)
        {
            Telegraph.transform.localPosition = new Vector3(0f, GroundOffset, forward);
        }
    }
}
