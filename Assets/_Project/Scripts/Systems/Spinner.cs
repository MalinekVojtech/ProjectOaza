using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>Turns around the vertical axis all the time, like the lamp of a lighthouse.</summary>
    public sealed class Spinner : MonoBehaviour
    {
        [SerializeField] private float degreesPerSecond = 25f;

        private void Update()
        {
            transform.Rotate(Vector3.up, degreesPerSecond * Time.deltaTime, Space.World);
        }
    }
}
