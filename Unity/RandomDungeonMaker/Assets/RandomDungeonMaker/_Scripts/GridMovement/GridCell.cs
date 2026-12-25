using UnityEngine;

namespace GridMovement
{
    /// <summary>
    /// Representa una casilla individual en el sistema de cuadrículas
    /// Puede usarse para marcar casillas bloqueadas, especiales, etc.
    /// </summary>
    public class GridCell : MonoBehaviour
    {
        [Header("Cell Properties")]
        [SerializeField] private bool isWalkable = true;
        [SerializeField] private Vector2Int gridPosition;

        [Header("Visual Feedback")]
        [SerializeField] private bool showGizmo = true;
        [SerializeField] private Color walkableColor = Color.green;
        [SerializeField] private Color blockedColor = Color.red;

        public bool IsWalkable 
        { 
            get { return isWalkable; } 
            set { isWalkable = value; } 
        }

        public Vector2Int GridPosition 
        { 
            get { return gridPosition; } 
            set { gridPosition = value; } 
        }

        private void OnDrawGizmos()
        {
            if (!showGizmo) return;

            Gizmos.color = isWalkable ? walkableColor : blockedColor;
            Gizmos.DrawWireCube(transform.position, Vector3.one * 0.9f);
        }

        /// <summary>
        /// Convierte la posición mundial a posición de cuadrícula
        /// </summary>
        public static Vector2Int WorldToGrid(Vector3 worldPosition, float gridSize)
        {
            int x = Mathf.RoundToInt(worldPosition.x / gridSize);
            int z = Mathf.RoundToInt(worldPosition.z / gridSize);
            return new Vector2Int(x, z);
        }

        /// <summary>
        /// Convierte la posición de cuadrícula a posición mundial
        /// </summary>
        public static Vector3 GridToWorld(Vector2Int gridPosition, float gridSize, float yPosition = 0)
        {
            float x = gridPosition.x * gridSize;
            float z = gridPosition.y * gridSize;
            return new Vector3(x, yPosition, z);
        }
    }
}
