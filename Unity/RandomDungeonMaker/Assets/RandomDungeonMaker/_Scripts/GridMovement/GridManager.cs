using UnityEngine;
using System.Collections.Generic;

namespace GridMovement
{
    /// <summary>
    /// Gestor del sistema de cuadrículas a partir de dungeons construidos por DungeonBuilder.
    /// </summary>
    public class GridManager : MonoBehaviour
    {
        [Header("Grid Configuration")]
        [SerializeField] private float gridSize = 2f;
        [SerializeField] private Transform dungeonRoot;

        [Header("Runtime")]
        [SerializeField] private bool rebuildOnStart = true;
        [SerializeField] private bool realtimeAutoRebuild = true;
        [SerializeField] private float realtimeRebuildInterval = 0.5f;

        [Header("Player")]
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private bool autoSpawnPlayer = true;

        [Header("Visualization")]
        [SerializeField] private bool showGrid = true;
        [SerializeField] private Color gridColor = Color.white;

        [Header("Wall Detection")]
        [SerializeField] private LayerMask wallLayer;
        [SerializeField] private string wallTag = "Wall";
        [SerializeField] private float wallCheckHeight = 0.6f;
        [SerializeField] private float wallCheckPadding = 0.05f;

        private readonly Dictionary<Vector2Int, Vector3> gridCells = new Dictionary<Vector2Int, Vector3>();
        private float lastRealtimeCheck;
        private int lastTileCount;
        private GameObject spawnedPlayer;
        private Vector3 origin;

        public float GridSize => gridSize;
        public Transform DungeonRoot => dungeonRoot;
        public int CellCount => gridCells.Count;

        private void Start()
        {
            if (rebuildOnStart)
            {
                RebuildGrid();
            }
        }

        private void Update()
        {
            if (!realtimeAutoRebuild)
            {
                return;
            }

            if (Time.time < lastRealtimeCheck + Mathf.Max(0.1f, realtimeRebuildInterval))
            {
                return;
            }

            lastRealtimeCheck = Time.time;

            Transform root = ResolveDungeonRoot();
            if (root == null)
            {
                return;
            }

            int currentTileCount = CountTiles(root);
            if (currentTileCount != lastTileCount)
            {
                RebuildGrid(root);
            }
        }

        public void RebuildGrid()
        {
            RebuildGrid(ResolveDungeonRoot());
        }

        public void RebuildGrid(Transform root)
        {
            gridCells.Clear();

            if (root == null)
            {
                Debug.LogWarning("GridManager: no se encontró dungeon root para reconstruir el grid.");
                return;
            }

            dungeonRoot = root;
            List<Transform> tiles = GetTiles(root);
            lastTileCount = tiles.Count;

            if (tiles.Count == 0)
            {
                Debug.LogWarning("GridManager: no se encontraron tiles (pTile_*) en el dungeon.");
                return;
            }

            InferGridSize(tiles);

            float minX = float.MaxValue;
            float minZ = float.MaxValue;

            for (int i = 0; i < tiles.Count; i++)
            {
                Vector3 p = tiles[i].position;
                if (p.x < minX) minX = p.x;
                if (p.z < minZ) minZ = p.z;
            }

            origin = new Vector3(minX, 0f, minZ);

            for (int i = 0; i < tiles.Count; i++)
            {
                Vector3 p = tiles[i].position;
                int x = Mathf.RoundToInt((p.x - origin.x) / gridSize);
                int z = Mathf.RoundToInt((p.z - origin.z) / gridSize);
                Vector2Int cell = new Vector2Int(x, z);

                if (!gridCells.ContainsKey(cell))
                {
                    gridCells.Add(cell, p);
                }
            }

            if (autoSpawnPlayer)
            {
                SpawnOrRelocatePlayer();
            }

            Debug.Log($"GridManager: grid reconstruido. Celdas: {gridCells.Count}, tileSize: {gridSize:0.###}");
        }

        public void SetDungeonRoot(Transform root, bool rebuild = true)
        {
            dungeonRoot = root;
            if (rebuild)
            {
                RebuildGrid(root);
            }
        }

        public bool TryGetCellFromWorld(Vector3 worldPosition, out Vector2Int gridPosition)
        {
            gridPosition = default;
            if (gridCells.Count == 0)
            {
                return false;
            }

            int x = Mathf.RoundToInt((worldPosition.x - origin.x) / gridSize);
            int z = Mathf.RoundToInt((worldPosition.z - origin.z) / gridSize);
            gridPosition = new Vector2Int(x, z);
            return gridCells.ContainsKey(gridPosition);
        }

        public Vector2Int GetClosestCellFromWorld(Vector3 worldPosition)
        {
            int x = Mathf.RoundToInt((worldPosition.x - origin.x) / gridSize);
            int z = Mathf.RoundToInt((worldPosition.z - origin.z) / gridSize);
            return new Vector2Int(x, z);
        }

        public bool IsCellWalkable(Vector2Int gridPosition)
        {
            return gridCells.ContainsKey(gridPosition);
        }

        public Vector3 GetWorldFromCell(Vector2Int gridPosition, float y)
        {
            if (gridCells.TryGetValue(gridPosition, out Vector3 world))
            {
                world.y = y;
                return world;
            }

            return new Vector3(origin.x + (gridPosition.x * gridSize), y, origin.z + (gridPosition.y * gridSize));
        }

        public bool CanMove(Vector2Int fromCell, Vector2Int delta, out Vector2Int toCell, bool allowDiagonalThroughBlockedSides = false)
        {
            toCell = fromCell + delta;

            if (!IsCellWalkable(fromCell) || !IsCellWalkable(toCell))
            {
                return false;
            }

            if (Mathf.Abs(delta.x) > 1 || Mathf.Abs(delta.y) > 1 || (delta.x == 0 && delta.y == 0))
            {
                return false;
            }

            bool isDiagonal = Mathf.Abs(delta.x) == 1 && Mathf.Abs(delta.y) == 1;

            if (isDiagonal)
            {
                Vector2Int stepX = new Vector2Int(fromCell.x + delta.x, fromCell.y);
                Vector2Int stepY = new Vector2Int(fromCell.x, fromCell.y + delta.y);

                bool canUseXPath = IsCellWalkable(stepX) && !HasWallBetween(fromCell, stepX) && !HasWallBetween(stepX, toCell);
                bool canUseYPath = IsCellWalkable(stepY) && !HasWallBetween(fromCell, stepY) && !HasWallBetween(stepY, toCell);

                if (!allowDiagonalThroughBlockedSides)
                {
                    if (!canUseXPath || !canUseYPath)
                    {
                        return false;
                    }
                }
                else
                {
                    if (!canUseXPath && !canUseYPath)
                    {
                        return false;
                    }

                    return true;
                }
            }

            if (HasWallBetween(fromCell, toCell))
            {
                return false;
            }

            return true;
        }

        private void OnDrawGizmos()
        {
            if (!showGrid) return;

            Gizmos.color = gridColor;
            foreach (var kv in gridCells)
            {
                Vector3 p = kv.Value;
                Gizmos.DrawWireCube(new Vector3(p.x, p.y + 0.05f, p.z), new Vector3(gridSize * 0.9f, 0.1f, gridSize * 0.9f));
            }
        }

        private bool HasWallBetween(Vector2Int fromCell, Vector2Int toCell)
        {
            Vector3 from = GetWorldFromCell(fromCell, wallCheckHeight);
            Vector3 to = GetWorldFromCell(toCell, wallCheckHeight);
            Vector3 dir = to - from;
            float distance = dir.magnitude;

            if (distance <= 0.0001f)
            {
                return false;
            }

            dir /= distance;
            int allMask = Physics.DefaultRaycastLayers;
            RaycastHit[] hits = Physics.RaycastAll(from, dir, distance + wallCheckPadding, allMask, QueryTriggerInteraction.Ignore);
            int configuredWallMask = wallLayer.value;

            for (int i = 0; i < hits.Length; i++)
            {
                Collider col = hits[i].collider;
                if (col == null)
                {
                    continue;
                }

                bool matchesLayer = configuredWallMask != 0 && ((configuredWallMask & (1 << col.gameObject.layer)) != 0);
                if (matchesLayer)
                {
                    return true;
                }

                if (MatchesWallTag(col.gameObject))
                {
                    return true;
                }
            }

            return false;
        }

        private bool MatchesWallTag(GameObject obj)
        {
            if (obj == null || string.IsNullOrEmpty(wallTag))
            {
                return false;
            }

            try
            {
                return obj.CompareTag(wallTag);
            }
            catch
            {
                return false;
            }
        }

        private Transform ResolveDungeonRoot()
        {
            if (dungeonRoot != null)
            {
                return dungeonRoot;
            }

            GameObject structure = GameObject.Find("pStructure");
            if (structure != null)
            {
                return structure.transform.parent != null ? structure.transform.parent : structure.transform;
            }

            return null;
        }

        private List<Transform> GetTiles(Transform root)
        {
            var tiles = new List<Transform>();
            Transform[] all = root.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].name.StartsWith("pTile_"))
                {
                    tiles.Add(all[i]);
                }
            }
            return tiles;
        }

        private int CountTiles(Transform root)
        {
            return GetTiles(root).Count;
        }

        private void InferGridSize(List<Transform> tiles)
        {
            float minDistance = float.MaxValue;
            for (int i = 0; i < tiles.Count; i++)
            {
                Vector3 a = tiles[i].position;
                for (int j = i + 1; j < tiles.Count; j++)
                {
                    Vector3 b = tiles[j].position;
                    float dx = Mathf.Abs(a.x - b.x);
                    float dz = Mathf.Abs(a.z - b.z);

                    if (dx > 0.001f && dx < minDistance)
                    {
                        minDistance = dx;
                    }

                    if (dz > 0.001f && dz < minDistance)
                    {
                        minDistance = dz;
                    }
                }
            }

            if (minDistance < float.MaxValue)
            {
                gridSize = minDistance;
            }
        }

        private void SpawnOrRelocatePlayer()
        {
            if (gridCells.Count == 0)
            {
                return;
            }

            Vector3 spawnPosition = GetSpawnPosition();
            GridMovementController sceneController = FindObjectOfType<GridMovementController>();

            if (sceneController != null)
            {
                sceneController.SetGridManager(this);
                sceneController.transform.position = spawnPosition;
                sceneController.SnapToCurrentCell();
                return;
            }

            if (playerPrefab == null)
            {
                return;
            }

            if (spawnedPlayer == null)
            {
                spawnedPlayer = Instantiate(playerPrefab, spawnPosition, Quaternion.identity);
            }
            else
            {
                spawnedPlayer.transform.position = spawnPosition;
            }

            GridMovementController controller = spawnedPlayer.GetComponent<GridMovementController>();
            if (controller != null)
            {
                controller.SetGridManager(this);
                controller.SnapToCurrentCell();
            }
        }

        private Vector3 GetSpawnPosition()
        {
            if (dungeonRoot != null)
            {
                Transform startPivot = dungeonRoot.Find("pStartPivot");
                if (startPivot != null)
                {
                    return startPivot.position;
                }
            }

            foreach (var kv in gridCells)
            {
                return kv.Value;
            }

            return transform.position;
        }
    }
}
