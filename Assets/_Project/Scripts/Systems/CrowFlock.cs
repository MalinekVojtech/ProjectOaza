using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>Crows that fly away when the player comes close. Needs a trigger collider.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class CrowFlock : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float maxDelay = 0.6f;
        [SerializeField, Range(0f, 90f)] private float spread = 35f;

        [Header("Sound")]
        [SerializeField] private SoundData flapSound;
        [SerializeField] private SoundData cawSound;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out PlayerInventory _))
            {
                return;
            }

            Vector3 away = transform.position - other.transform.position;
            away.y = 0f;
            foreach (Crow crow in GetComponentsInChildren<Crow>())
            {
                Quaternion turn = Quaternion.Euler(0f, Random.Range(-spread, spread), 0f);
                crow.FlyAway(turn * away.normalized, Random.value * maxDelay);
            }

            GetComponent<Collider>().enabled = false;
            GameAudio.Play(flapSound, transform.position);
            GameAudio.Play(cawSound, transform.position + Vector3.up * 2f);
        }
    }
}
