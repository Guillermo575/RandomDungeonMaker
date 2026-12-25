using UnityEngine;
using System.Collections.Generic;
namespace GridMovement
{
    /// <summary>
    /// Gestor del sistema de cuadrículas del dungeon
    /// Mantiene registro de todas las casillas y su estado
    /// </summary>
    public class GridManager : MonoBehaviour
    {
        [Header("Grid Configuration")]
        [SerializeField] private float gridSize = 2f;
        [SerializeField] private Vector2Int gridDimensions = new Vector2Int(20, 20);

        [Header("Visualization")]
        [SerializeField] private bool showGrid = true;
        [SerializeField] private Color gridColor = Color.white;

        private Dictionary<Vector2Int, GridCell> gridCells = new Dictionary<Vector2Int, GridCell>();

        public float GridSize => gridSize;

        private void Start()
        {
            InitializeGrid();
        }

        /// <summary>
        /// Inicializa el sistema de cuadrículas
        /// Detecta todas las GridCell existentes en la escena
        /// </summary>
        private void InitializeGrid()
        {
            GridCell[] cells = FindObjectsOfType<GridCell>();

            foreach (GridCell cell in cells)
            {
                Vector2Int gridPos = GridCell.WorldToGrid(cell.transform.position, gridSize);
                cell.GridPosition = gridPos;

                if (!gridCells.ContainsKey(gridPos))
                {
                    gridCells.Add(gridPos, cell);
                }
            }

            Debug.Log($"Grid initialized with {gridCells.Count} cells");
        }

        /// <summary>
        /// Verifica si una posición de cuadrícula es caminable
        /// </summary>
        public bool IsCellWalkable(Vector2Int gridPosition)
        {
            if (gridCells.TryGetValue(gridPosition, out GridCell cell))
            {
                return cell.IsWalkable;
            }

            // Si no hay celda registrada, asumimos que es caminable
            return true;
        }

        /// <summary>
        /// Verifica si una posición mundial es caminable
        /// </summary>
        public bool IsPositionWalkable(Vector3 worldPosition)
        {
            Vector2Int gridPos = GridCell.WorldToGrid(worldPosition, gridSize);
            return IsCellWalkable(gridPos);
        }

        /// <summary>
        /// Obtiene la celda en una posición de cuadrícula
        /// </summary>
        public GridCell GetCell(Vector2Int gridPosition)
        {
            gridCells.TryGetValue(gridPosition, out GridCell cell);
            return cell;
        }

        /// <summary>
        /// Registra una nueva celda en el grid
        /// </summary>
        public void RegisterCell(GridCell cell)
        {
            Vector2Int gridPos = cell.GridPosition;

            if (!gridCells.ContainsKey(gridPos))
            {
                gridCells.Add(gridPos, cell);
            }
            else
            {
                gridCells[gridPos] = cell;
            }
        }

        /// <summary>
        /// Elimina una celda del grid
        /// </summary>
        public void UnregisterCell(Vector2Int gridPosition)
        {
            gridCells.Remove(gridPosition);
        }

        private void OnDrawGizmos()
        {
            if (!showGrid) return;

            Gizmos.color = gridColor;

            // Dibujar cuadrícula visual
            for (int x = -gridDimensions.x / 2; x <= gridDimensions.x / 2; x++)
            {
                Vector3 start = new Vector3(x * gridSize, 0, -gridDimensions.y / 2 * gridSize);
                Vector3 end = new Vector3(x * gridSize, 0, gridDimensions.y / 2 * gridSize);
                Gizmos.DrawLine(start, end);
            }

            for (int z = -gridDimensions.y / 2; z <= gridDimensions.y / 2; z++)
            {
                Vector3 start = new Vector3(-gridDimensions.x / 2 * gridSize, 0, z * gridSize);
                Vector3 end = new Vector3(gridDimensions.x / 2 * gridSize, 0, z * gridSize);
                Gizmos.DrawLine(start, end);
            }
        }
    }
}
