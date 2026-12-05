using System;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>
    /// The background sound of a place, such as the sea, the wind or crickets at night.
    /// Each layer has its own loudness by day and by night and fades between them with the clock.
    /// </summary>
    public sealed class SceneAmbience : MonoBehaviour
    {
        [SerializeField] private Layer[] layers;
        [Tooltip("Steps on this ground. Empty keeps the player's own steps.")]
        [SerializeField] private SoundData footsteps;

        private LoopingSound[] players;

        private void OnEnable()
        {
            GameAudio.Footsteps = footsteps;
        }

        private void OnDisable()
        {
            GameAudio.Footsteps = null;
        }

        private void Start()
        {
            players = new LoopingSound[layers.Length];
            for (int i = 0; i < layers.Length; i++)
            {
                GameObject child = new GameObject(layers[i].Sound != null ? layers[i].Sound.name : "Layer");
                child.transform.SetParent(transform, false);
                players[i] = child.AddComponent<LoopingSound>();
                players[i].Volume = GetVolume(layers[i]);
                players[i].Sound = layers[i].Sound;
            }
        }

        private void Update()
        {
            if (players == null)
            {
                return;
            }

            for (int i = 0; i < players.Length; i++)
            {
                players[i].Volume = GetVolume(layers[i]);
            }
        }

        private static float GetVolume(Layer layer)
        {
            float night = WorldClock.HasSky ? WorldClock.Darkness : 0f;
            return Mathf.Lerp(layer.DayVolume, layer.NightVolume, night);
        }

        [Serializable]
        private sealed class Layer
        {
            [SerializeField] private SoundData sound;
            [SerializeField, Range(0f, 1f)] private float dayVolume = 1f;
            [SerializeField, Range(0f, 1f)] private float nightVolume = 1f;

            public SoundData Sound => sound;
            public float DayVolume => dayVolume;
            public float NightVolume => nightVolume;
        }
    }
}
