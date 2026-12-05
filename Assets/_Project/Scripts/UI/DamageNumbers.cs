using System.Collections.Generic;
using ProjectOaza.AI;
using ProjectOaza.Combat;
using ProjectOaza.Core;
using TMPro;
using UnityEngine;

namespace ProjectOaza.UI
{
    /// <summary>Numbers that pop up above enemies when they are hit. Can be turned off in the settings.</summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class DamageNumbers : MonoBehaviour
    {
        [SerializeField] private TMP_FontAsset font;
        [SerializeField, Min(1)] private int maxNumbers = 30;
        [SerializeField, Min(1f)] private float fontSize = 30f;
        [SerializeField, Min(0.1f)] private float lifetime = 0.8f;
        [SerializeField, Min(0f)] private float riseSpeed = 1.5f;
        [SerializeField, Min(0f)] private float startHeight = 2.2f;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color bigHitColor = new Color(1f, 0.8f, 0.2f);
        [Tooltip("Hits that take at least this much health are shown bigger and in the big hit color.")]
        [SerializeField, Min(0f)] private float bigHit = 40f;
        [Tooltip("Hits blocked by armor are shown in this color.")]
        [SerializeField] private Color blockedColor = new Color(0.6f, 0.6f, 0.65f);

        private readonly List<Number> numbers = new List<Number>();
        private RectTransform area;
        private Canvas canvas;
        private Camera view;

        private void Awake()
        {
            area = (RectTransform)transform;
            canvas = GetComponentInParent<Canvas>();
        }

        private void OnEnable()
        {
            Enemy.AnyDamaged += OnEnemyDamaged;
        }

        private void OnDisable()
        {
            Enemy.AnyDamaged -= OnEnemyDamaged;
        }

        private void LateUpdate()
        {
            view = Camera.main;
            foreach (Number number in numbers)
            {
                if (!number.Text.enabled)
                {
                    continue;
                }

                float age = Time.time - number.BornAt;
                if (age >= lifetime || view == null)
                {
                    number.Text.enabled = false;
                    continue;
                }

                Vector3 world = number.WorldPosition + Vector3.up * (riseSpeed * age);
                Vector3 screen = view.WorldToScreenPoint(world);
                Camera canvasCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
                if (screen.z <= 0f || !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        area, screen, canvasCamera, out Vector2 local))
                {
                    number.Text.enabled = false;
                    continue;
                }

                number.Text.rectTransform.anchoredPosition = local;
                number.Text.alpha = 1f - Mathf.Clamp01((age - lifetime * 0.5f) / (lifetime * 0.5f));

                // A quick pop at the start.
                float pop = 1f + 0.4f * Mathf.Clamp01(1f - age / 0.15f);
                number.Text.rectTransform.localScale = Vector3.one * (number.Scale * pop);
            }
        }

        private void OnEnemyDamaged(Enemy enemy, DamageInfo damage, float amount)
        {
            if (!GameSettings.DamageNumbers)
            {
                return;
            }

            bool isBlocked = amount < damage.Amount * 0.5f;
            bool isBig = amount >= bigHit;

            Number number = Take();
            number.Text.text = Mathf.CeilToInt(amount).ToString();
            number.Text.color = isBlocked ? blockedColor : isBig ? bigHitColor : normalColor;
            number.Scale = isBig ? 1.35f : isBlocked ? 0.8f : 1f;
            number.WorldPosition = enemy.transform.position + Vector3.up * startHeight
                                   + new Vector3(Random.Range(-0.4f, 0.4f), 0f, Random.Range(-0.4f, 0.4f));
            number.BornAt = Time.time;
            number.Text.enabled = true;
        }

        /// <summary>A hidden number, or the oldest one when all are in use.</summary>
        private Number Take()
        {
            Number oldest = null;
            foreach (Number number in numbers)
            {
                if (!number.Text.enabled)
                {
                    return number;
                }

                if (oldest == null || number.BornAt < oldest.BornAt)
                {
                    oldest = number;
                }
            }

            if (numbers.Count >= maxNumbers)
            {
                return oldest;
            }

            GameObject textObject = new GameObject("DamageNumber", typeof(RectTransform), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(area, false);
            TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
            text.font = font;
            text.fontSize = fontSize;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            text.outlineWidth = 0.25f;
            text.outlineColor = new Color32(0, 0, 0, 220);
            text.rectTransform.sizeDelta = new Vector2(160f, 50f);
            Number created = new Number(text);
            numbers.Add(created);
            return created;
        }

        private sealed class Number
        {
            public Number(TMP_Text text)
            {
                Text = text;
            }

            public TMP_Text Text { get; }
            public Vector3 WorldPosition { get; set; }
            public float BornAt { get; set; }
            public float Scale { get; set; }
        }
    }
}
