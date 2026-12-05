using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(GridLayoutGroup))]
public class ResponsiveGridLayout : MonoBehaviour
{
    [SerializeField, Min(1)] private int rows = 7;

    private GridLayoutGroup grid;
    private RectTransform rectTransform;
    private Vector2 lastSize;

    private void Awake()
    {
        grid = GetComponent<GridLayoutGroup>();
        rectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        Canvas.willRenderCanvases += UpdateCellSize;
    }

    private void OnDisable()
    {
        Canvas.willRenderCanvases -= UpdateCellSize;
    }

    private void UpdateCellSize()
    {
        Vector2 available = rectTransform.rect.size;
        if (available == lastSize ||
            available.x <= 0f ||
            available.y <= 0f)
        {
            return;
        }

        lastSize = available;

        float heightForCells =
            available.y
            - grid.padding.top
            - grid.padding.bottom
            - grid.spacing.y * (rows - 1);

        float cellSize = Mathf.Max(0f, heightForCells / rows);

        grid.cellSize = new Vector2(cellSize, cellSize);
    }
}
