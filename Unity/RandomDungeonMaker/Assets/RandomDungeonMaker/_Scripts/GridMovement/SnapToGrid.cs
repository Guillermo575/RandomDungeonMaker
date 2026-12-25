using UnityEngine;

namespace GridMovement
{
    /// <summary>
    /// Script de ayuda para el editor que facilita la alineación de objetos a la cuadrícula
    /// Adjúntalo a objetos que quieras que se alineen automáticamente al grid
    /// </summary>
    [ExecuteInEditMode]
    public class SnapToGrid : MonoBehaviour
    {
        [Header("Grid Settings")]
        [SerializeField] private float gridSize = 2f;
        [SerializeField] private bool snapOnStart = true;
        [SerializeField] private bool continuousSnap = false;

        [Header("Snap Options")]
        [SerializeField] private bool snapX = true;
        [SerializeField] private bool snapY = false;
        [SerializeField] private bool snapZ = true;

        private Vector3 lastPosition;

        private void Start()
        {
            if (snapOnStart)
            {
                SnapPosition();
            }
        }

        private void Update()
        {
            if (!Application.isPlaying && continuousSnap)
            {
                if (transform.position != lastPosition)
                {
                    SnapPosition();
                    lastPosition = transform.position;
                }
            }
        }

        /// <summary>
        /// Ajusta la posición del objeto al grid más cercano
        /// </summary>
        [ContextMenu("Snap to Grid")]
        public void SnapPosition()
        {
            Vector3 position = transform.position;

            if (snapX)
            {
                position.x = Mathf.Round(position.x / gridSize) * gridSize;
            }

            if (snapY)
            {
                position.y = Mathf.Round(position.y / gridSize) * gridSize;
            }

            if (snapZ)
            {
                position.z = Mathf.Round(position.z / gridSize) * gridSize;
            }

            transform.position = position;
            lastPosition = position;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Vector3 snappedPos = transform.position;

            if (snapX)
            {
                snappedPos.x = Mathf.Round(snappedPos.x / gridSize) * gridSize;
            }

            if (snapZ)
            {
                snappedPos.z = Mathf.Round(snappedPos.z / gridSize) * gridSize;
            }

            Gizmos.DrawWireCube(snappedPos, new Vector3(gridSize, 0.1f, gridSize));
        }
    }
}
