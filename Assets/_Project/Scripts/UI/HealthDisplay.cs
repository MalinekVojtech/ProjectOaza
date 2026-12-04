using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>Health bar. A second bar follows slowly, so the size of the last hit is visible.</summary>
    public sealed class HealthDisplay : HudElement
    {
        private const float TrailSpeed = 0.4f;

        [SerializeField] private Image bar;
        [SerializeField] private Image trail;
        [SerializeField] private TMP_Text text;

        private void Start()
        {
            Player.Health.HealthChanged += Show;
            Show(Player.Health.Current, Player.Health.Max);
            trail.fillAmount = bar.fillAmount;
        }

        private void OnDestroy()
        {
            Player.Health.HealthChanged -= Show;
        }

        private void Update()
        {
            trail.fillAmount = Mathf.Max(
                bar.fillAmount, Mathf.MoveTowards(trail.fillAmount, bar.fillAmount, TrailSpeed * Time.deltaTime));
        }

        private void Show(float current, float max)
        {
            bar.fillAmount = current / max;
            text.text = Mathf.CeilToInt(current).ToString();
        }
    }
}
