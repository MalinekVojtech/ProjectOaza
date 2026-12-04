using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>Moves the texture of a surface, for example waves on the sea.</summary>
    [RequireComponent(typeof(Renderer))]
    public sealed class ScrollingTexture : MonoBehaviour
    {
        [SerializeField] private Vector2 speed = new Vector2(0.01f, 0.02f);

        private Material material;

        private void Awake()
        {
            material = GetComponent<Renderer>().material;
        }

        private void Update()
        {
            material.mainTextureOffset = speed * Time.time;
        }

        private void OnDestroy()
        {
            Destroy(material);
        }
    }
}
