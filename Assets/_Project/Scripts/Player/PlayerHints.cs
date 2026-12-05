using System;
using System.Collections.Generic;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>Short tips for the player, shown one after another.</summary>
    public sealed class PlayerHints : MonoBehaviour
    {
        [SerializeField, Min(0.5f)] private float hintTime = 5f;

        private readonly Queue<string> hints = new Queue<string>();
        private float timer;

        /// <summary>The new hint, or null when there is nothing to show.</summary>
        public event Action<string> HintChanged;

        public string Current { get; private set; }

        private void Update()
        {
            if (Current == null)
            {
                return;
            }

            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                Next();
            }
        }

        public void Show(string text)
        {
            if (Current == text || hints.Contains(text))
            {
                return;
            }

            hints.Enqueue(text);
            if (Current == null)
            {
                Next();
            }
        }

        /// <summary>Shows the hint only the first time in this playthrough.</summary>
        public void ShowOnce(string id, string text)
        {
            GameManager game = GameManager.Instance;
            if (!game.IsEventTriggered(id))
            {
                game.MarkEventTriggered(id);
                Show(text);
            }
        }

        private void Next()
        {
            Current = hints.Count > 0 ? hints.Dequeue() : null;
            timer = hintTime;
            HintChanged?.Invoke(Current);
        }
    }
}
