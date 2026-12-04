using ProjectOaza.AI;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>Large health bar at the top of the screen. Part of the boss, visible only during the fight.</summary>
    public sealed class BossHealthBar : MonoBehaviour
    {
        private const float TrailSpeed = 0.2f;

        [SerializeField] private Enemy boss;
        [SerializeField] private GameObject panel;
        [SerializeField] private Image bar;
        [SerializeField] private Image trail;

        private void Update()
        {
            panel.SetActive(boss.IsFighting);
            bar.fillAmount = boss.Health.Current / boss.Health.Max;
            trail.fillAmount = Mathf.Max(
                bar.fillAmount, Mathf.MoveTowards(trail.fillAmount, bar.fillAmount, TrailSpeed * Time.deltaTime));
        }
    }
}
