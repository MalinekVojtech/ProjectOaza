using UnityEngine;

namespace ProjectOaza.UI
{
    /// <summary>Fades in after the player dies.</summary>
    public sealed class DeathScreen : HudElement
    {
        private const float FadeSpeed = 0.8f;

        [SerializeField] private CanvasGroup group;

        private void Update()
        {
            float target = Player.Health.IsDead ? 1f : 0f;
            group.alpha = Mathf.MoveTowards(group.alpha, target, FadeSpeed * Time.deltaTime);
        }
    }
}
