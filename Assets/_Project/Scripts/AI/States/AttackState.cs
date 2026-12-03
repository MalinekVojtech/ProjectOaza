using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Warns the player, attacks once and rests for a moment.</summary>
    public sealed class AttackState : IState
    {
        private readonly Enemy enemy;
        private float timer;
        private bool hasAttacked;

        public AttackState(Enemy enemy)
        {
            this.enemy = enemy;
        }

        public void Enter()
        {
            timer = 0f;
            hasAttacked = false;
            enemy.Animator.PlayAttack(enemy.Data.AttackWindup);
            enemy.Attack.BeginWindup();
        }

        public void Tick()
        {
            timer += Time.deltaTime;

            if (!hasAttacked)
            {
                enemy.FaceTarget();
                if (timer >= enemy.Data.AttackWindup)
                {
                    hasAttacked = true;
                    enemy.Attack.Execute();
                }
            }
            else if (timer >= enemy.Data.AttackDuration)
            {
                enemy.ChangeState(enemy.ChaseState);
            }
        }

        public void Exit()
        {
            enemy.Attack.EndWindup();
        }
    }
}
