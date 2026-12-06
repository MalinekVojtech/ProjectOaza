using ProjectOaza.Combat;
using ProjectOaza.Core;
using ProjectOaza.Player;
using ProjectOaza.Systems;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Remembers in the save that this boss was defeated, so it never returns.</summary>
    [RequireComponent(typeof(Enemy), typeof(HealthSystem))]
    public sealed class BossProgress : MonoBehaviour
    {
        [SerializeField] private DialogueData defeatDialogue;
        [Tooltip("Off for the last boss: the game ends right after it.")]
        [SerializeField] private bool givesPerk = true;

        private Enemy enemy;
        private HealthSystem health;
        private string id;

        private void Awake()
        {
            health = GetComponent<HealthSystem>();
            enemy = GetComponent<Enemy>();
            id = enemy.Data.name;
        }

        private void OnEnable()
        {
            health.Died += OnDied;
        }

        private void OnDisable()
        {
            health.Died -= OnDied;
        }

        private void Start()
        {
            if (GameManager.Instance.IsBossDefeated(id))
            {
                Destroy(gameObject);
            }
        }

        private void OnDied()
        {
            GameManager.Instance.MarkBossDefeated(id);
            enemy.Target.GetComponent<PlayerDialogue>().Add(defeatDialogue);
            if (givesPerk)
            {
                enemy.Target.GetComponent<PlayerPerks>().Earn();
            }
        }
    }
}
