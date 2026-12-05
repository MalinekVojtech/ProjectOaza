using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Warns the player, attacks once and rests for a moment.</summary>
    public sealed class AttackState : IState
    {
        private readonly Enemy enemy;
        private float windup;
        private float aimTime;
        private float duration;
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
            windup = enemy.Attack.Windup;
            aimTime = enemy.Attack.AimTime;
            duration = enemy.Attack.Duration;
            enemy.Attack.BeginWindup();
            GameAudio.Play(enemy.Attack.WindupSound, enemy.transform.position);
        }

        public void Tick()
        {
            timer += Time.deltaTime;

            if (!hasAttacked)
            {
                if (timer <= aimTime)
                {
                    enemy.FaceTarget();
                }

                if (timer >= windup)
                {
                    hasAttacked = true;
                    enemy.Attack.Execute();
                    GameAudio.Play(enemy.Attack.ExecuteSound, enemy.transform.position);
                }
            }
            else if (timer >= duration)
            {
                enemy.ChangeState(enemy.ChaseState);
            }
            else
            {
                enemy.Attack.Continue();
            }
        }

        public void Exit()
        {
            enemy.Attack.EndWindup();
        }
    }
}
