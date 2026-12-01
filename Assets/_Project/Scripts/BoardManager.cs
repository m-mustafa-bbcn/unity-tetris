using UnityEngine;

public class BoardManager : MonoBehaviour
{
    [Header("Grid Ayarları")]
    [SerializeField] private Transform tilePrefab;
    [SerializeField] private int width = 10;
    [SerializeField] private int height = 22;
    [SerializeField] private float cellSize = 1f;

    private void Start()
    {
        CreateEmptyGrid();
    }

    private void CreateEmptyGrid()
    {
        if (tilePrefab == null)
        {
            Debug.LogWarning($"{nameof(BoardManager)}: 'tilePrefab' Inspector'da atanmamış.", this);
            return;
        }

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector3 spawnPosition = new Vector3(x * cellSize, y * cellSize, 0f);
                Transform tile = Instantiate(tilePrefab, spawnPosition, Quaternion.identity, transform);
                tile.name = $"Tile ({x}, {y})";
            }
        }
    }
}