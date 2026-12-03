using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Final state. The body stops colliding and disappears after a while.</summary>
    public sealed class DeadState : IState
    {
        private readonly Enemy enemy;

        public DeadState(Enemy enemy)
        {
            this.enemy = enemy;
        }

        public void Enter()
        {
            enemy.Agent.enabled = false;
            enemy.GetComponent<Collider>().enabled = false;
            enemy.Animator.PlayDeath();
            Object.Destroy(enemy.gameObject, enemy.Data.CorpseDuration);
        }

        public void Tick()
        {
        }

        public void Exit()
        {
        }
    }
}
