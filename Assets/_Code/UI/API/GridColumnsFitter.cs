using UnityEngine;
using UnityEngine.UI;

namespace FattestInc.UI.API {
    // Stretches a GridLayoutGroup's cells so a fixed number of columns fills the width.
    [ExecuteAlways]
    [RequireComponent(typeof(GridLayoutGroup))]
    public class GridColumnsFitter : MonoBehaviour {
        [SerializeField] GridLayoutGroup grid;
        [SerializeField] int columns = 2;

        public int Columns {
            get => columns;
            set {
                columns = Mathf.Max(1, value);
                Fit();
            }
        }

        void OnEnable() {
            Fit();
        }

        void OnRectTransformDimensionsChange() {
            Fit();
        }

        void Fit() {
            if (grid == null)
                grid = GetComponent<GridLayoutGroup>();
            var width = ((RectTransform)transform).rect.width - grid.padding.horizontal - grid.spacing.x * (columns - 1);
            if (width <= 0)
                return;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = columns;
            grid.cellSize = new Vector2(Mathf.Floor(width / columns), grid.cellSize.y);
        }
    }
}
