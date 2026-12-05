using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>Lies on the ground, flies to a nearby player and gives them something.</summary>
    public abstract class Pickup : MonoBehaviour
    {
        private const string PlayerTag = "Player";
        private const float CollectDistance = 0.7f;
        private const float SpinSpeed = 90f;

        [SerializeField, Min(0f)] private float magnetRadius = 3.5f;
        [SerializeField, Min(0f)] private float magnetAcceleration = 25f;
        [SerializeField] private SoundData collectSound;

        private float speed;

        protected PlayerInventory Player { get; private set; }

        protected virtual void Start()
        {
            Player = GameObject.FindGameObjectWithTag(PlayerTag).GetComponent<PlayerInventory>();
        }

        private void Update()
        {
            transform.Rotate(0f, SpinSpeed * Time.deltaTime, 0f);

            float distance = Vector3.Distance(transform.position, Player.transform.position);
            if (distance > magnetRadius || Player.Health.IsDead || !CanCollect())
            {
                speed = 0f;
                return;
            }

            speed += magnetAcceleration * Time.deltaTime;
            transform.position = Vector3.MoveTowards(
                transform.position, Player.transform.position, speed * Time.deltaTime);

            if (distance <= CollectDistance)
            {
                Collect();
                GameAudio.Play(collectSound, transform.position);
                Destroy(gameObject);
            }
        }

        protected virtual bool CanCollect()
        {
            return true;
        }

        protected abstract void Collect();
    }
}
