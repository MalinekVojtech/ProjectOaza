using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Marks the dangerous area on the ground. It fills up until the attack lands.</summary>
    public sealed class AttackTelegraph : MonoBehaviour
    {
        [SerializeField] private Transform fill;
        [Tooltip("Scale of the fill at the start. (0, 0, 1) grows from the center, (1, 0, 1) from one side.")]
        [SerializeField] private Vector3 emptyScale = new Vector3(0f, 0f, 1f);

        private float duration;
        private float timer;

        private void Update()
        {
            timer += Time.deltaTime;
            fill.localScale = Vector3.Lerp(emptyScale, Vector3.one, timer / duration);
        }

        public void Show(float width, float length, float time)
        {
            transform.localScale = new Vector3(width, length, 1f);
            fill.localScale = emptyScale;
            duration = time;
            timer = 0f;
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
