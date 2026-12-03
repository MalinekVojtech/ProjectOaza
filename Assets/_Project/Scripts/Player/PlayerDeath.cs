using System.Collections;
using ProjectOaza.Combat;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectOaza.Player
{
    /// <summary>Stops the controls after death and restarts the scene. Checkpoints come with the save system.</summary>
    [RequireComponent(typeof(HealthSystem))]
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
            StartCoroutine(Restart());
        }

        private IEnumerator Restart()
        {
            yield return new WaitForSeconds(restartDelay);
            SceneManager.LoadScene(SceneManager.GetActiveScene().path);
        }
    }
}
