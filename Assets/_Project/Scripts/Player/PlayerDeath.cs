using System.Collections;
using ProjectOaza.Combat;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>Stops the controls after death and returns to the last save.</summary>
    [RequireComponent(typeof(HealthSystem), typeof(PlayerSave))]
    public sealed class PlayerDeath : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float restartDelay = 4f;
        [SerializeField] private Behaviour[] disabledOnDeath;
        [SerializeField] private GameObject hiddenOnDeath;

        private HealthSystem health;

        private void Awake()
        {
            health = GetComponent<HealthSystem>();
        }

        private void OnEnable()
        {
            health.Died += OnDied;
        }

        private void OnDisable()
        {
            health.Died -= OnDied;
        }

        private void OnDied()
        {
            foreach (Behaviour behaviour in disabledOnDeath)
            {
                behaviour.enabled = false;
            }

            hiddenOnDeath.SetActive(false);
            // The arena shows its own results instead of loading a save.
            if (!GameManager.Instance.IsArena)
            {
                StartCoroutine(Restart());
            }
        }

        private IEnumerator Restart()
        {
            yield return new WaitForSeconds(restartDelay);
            GetComponent<PlayerSave>().ReturnToLastSave();
        }
    }
}
