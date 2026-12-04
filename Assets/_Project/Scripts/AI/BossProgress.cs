using ProjectOaza.Combat;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Remembers in the save that this boss was defeated, so it never returns.</summary>
    [RequireComponent(typeof(Enemy), typeof(HealthSystem))]
    public sealed class BossProgress : MonoBehaviour
    {
        private HealthSystem health;
        private string id;

        private void Awake()
        {
            health = GetComponent<HealthSystem>();
            id = GetComponent<Enemy>().Data.name;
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
        }
    }
}
