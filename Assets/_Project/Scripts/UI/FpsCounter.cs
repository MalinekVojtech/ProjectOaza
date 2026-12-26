using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.UI
{
    /// <summary>Frames per second in the screen corner, when turned on in the settings. For checking performance.</summary>
    public sealed class FpsCounter : MonoBehaviour
    {
        private const float RefreshInterval = 0.5f;

        [SerializeField, Min(8)] private int fontSize = 22;
        [SerializeField] private Vector2 margin = new Vector2(12f, 8f);

        private GUIStyle style;
        private GUIContent content;
        private float elapsed;
        private int frames;
        private float slowestFrame;

        private void Update()
        {
            if (!GameSettings.ShowFps)
            {
                return;
            }

            float delta = Time.unscaledDeltaTime;
            elapsed += delta;
            frames++;
            slowestFrame = Mathf.Max(slowestFrame, delta);
            if (elapsed < RefreshInterval)
            {
                return;
            }

            content ??= new GUIContent();
            // The slowest frame shows stutters that the average hides.
            content.text = $"{Mathf.RoundToInt(frames / elapsed)} FPS  (max {slowestFrame * 1000f:0} ms)";
            elapsed = 0f;
            frames = 0;
            slowestFrame = 0f;
        }

        private void OnGUI()
        {
            if (!GameSettings.ShowFps || content == null)
            {
                return;
            }

            style ??= new GUIStyle(GUI.skin.label) { fontSize = fontSize, normal = { textColor = Color.yellow } };
            Vector2 size = style.CalcSize(content);
            GUI.Label(new Rect(margin.x, margin.y, size.x, size.y), content, style);
        }
    }
}
