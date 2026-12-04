using ProjectOaza.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>Blood on the screen edges. Flashes after a hit and pulses while health is low.</summary>
    public sealed class DamageVignette : HudElement
    {
        private const float FlashAlpha = 0.7f;
        private const float FadeSpeed = 1.4f;
        private const float PulseSpeed = 4f;

        [SerializeField] private Image image;
        [SerializeField, Range(0f, 1f)] private float lowHealth = 0.35f;

        private float flash;

        private void Start()
        {
            Player.Health.Damaged += OnDamaged;
        }

        private void OnDestroy()
        {
            Player.Health.Damaged -= OnDamaged;
        }

        private void Update()
        {
            flash = Mathf.MoveTowards(flash, 0f, FadeSpeed * Time.deltaTime);

            float danger = Mathf.Clamp01(1f - Player.Health.Current / Player.Health.Max / lowHealth);
            float pulse = danger * Mathf.Lerp(0.4f, 0.8f, Mathf.Sin(Time.time * PulseSpeed) * 0.5f + 0.5f);

            Color color = image.color;
            color.a = Mathf.Max(flash, pulse);
            image.color = color;
        }

        private void OnDamaged(DamageInfo damage)
        {
            flash = FlashAlpha;
        }
    }
}
