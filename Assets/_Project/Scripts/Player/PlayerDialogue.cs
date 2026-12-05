using System;
using System.Collections.Generic;
using ProjectOaza.Core;
using ProjectOaza.Systems;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>Goes through the lines the player hears, one after another. The game keeps running.</summary>
    public sealed class PlayerDialogue : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float baseLineTime = 2f;
        [SerializeField, Min(0f)] private float timePerCharacter = 0.055f;

        private readonly Queue<DialogueLine> lines = new Queue<DialogueLine>();
        private float timer;

        /// <summary>The new line, or null when the dialogue is over.</summary>
        public event Action<DialogueLine> LineChanged;

        /// <summary>Null when nobody talks.</summary>
        public DialogueLine Current { get; private set; }

        private void Update()
        {
            timer -= Time.deltaTime;
            if (Current != null && timer <= 0f)
            {
                Next();
            }
        }

        /// <summary>Plays the dialogue after everything that is already being said.</summary>
        public void Add(DialogueData dialogue)
        {
            foreach (DialogueLine line in dialogue.Lines)
            {
                lines.Enqueue(line);
            }

            if (Current == null)
            {
                Next();
            }
        }

        public void Next()
        {
            Current = lines.Count > 0 ? lines.Dequeue() : null;
            if (Current != null && Current.Speaker != null)
            {
                Codex.Unlock(Codex.People, Current.Speaker.name);
            }

            timer = Current == null ? 0f : baseLineTime + Current.Text.Length * timePerCharacter;
            LineChanged?.Invoke(Current);
        }
    }
}
