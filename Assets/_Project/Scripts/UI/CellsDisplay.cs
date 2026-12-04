using TMPro;
using UnityEngine;

namespace ProjectOaza.UI
{
    /// <summary>Number of Mutated Cells. Jumps a little when it changes.</summary>
    public sealed class CellsDisplay : HudElement
    {
        private const float PopScale = 1.3f;
        private const float PopSpeed = 1.5f;

        [SerializeField] private TMP_Text text;

        private void Start()
        {
            Player.CellsChanged += OnCellsChanged;
            text.text = Player.Cells.ToString();
        }

        private void OnDestroy()
        {
            Player.CellsChanged -= OnCellsChanged;
        }

        private void Update()
        {
            text.transform.localScale = Vector3.MoveTowards(
                text.transform.localScale, Vector3.one, PopSpeed * Time.deltaTime);
        }

        private void OnCellsChanged(int cells)
        {
            text.text = cells.ToString();
            text.transform.localScale = Vector3.one * PopScale;
        }
    }
}
