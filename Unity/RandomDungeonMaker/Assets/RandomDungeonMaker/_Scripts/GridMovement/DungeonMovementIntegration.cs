using UnityEngine;
using RDM;
using static RDM.RandomDungeonMaker;

namespace GridMovement
{
    /// <summary>
    /// Ejemplo de integración del sistema de movimiento con RandomDungeonMaker
    /// Genera paredes automáticamente basadas en el dungeon generado
    /// </summary>
    public class DungeonMovementIntegration : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GridManager gridManager;
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private GameObject wallPrefab;
        [SerializeField] private GameObject floorPrefab;

        [Header("Dungeon Settings")]
        [SerializeField] private float gridSize = 2f;
        [SerializeField] private float wallHeight = 3f;

        [Header("Spawn Settings")]
        [SerializeField] private Vector3 dungeonOffset = Vector3.zero;
        [SerializeField] private LayerMask wallLayer;

        private GameObject playerInstance;
        private Transform wallsContainer;
        private Transform floorsContainer;

        /// <summary>
        /// Genera el dungeon físico basado en los datos de RandomDungeonMaker
        /// </summary>
        /// <param name="dungeonData">Datos del dungeon generado</param>
        public void GenerateDungeon(RandomDungeonMaker dungeonData)
        {
            if (dungeonData == null || dungeonData.DungeonBlocks == null)
            {
                Debug.LogError("DungeonData es nulo o no tiene bloques");
                return;
            }

            // Limpiar dungeon anterior
            ClearDungeon();

            // Crear contenedores
            wallsContainer = new GameObject("Walls").transform;
            wallsContainer.SetParent(transform);

            floorsContainer = new GameObject("Floors").transform;
            floorsContainer.SetParent(transform);

            // Generar el dungeon
            int width = dungeonData.DungeonBlocks.Length;

            for (int x = 0; x < width; x++)
            {
                int height = dungeonData.DungeonBlocks[x].Length;

                for (int y = 0; y < height; y++)
                {
                    Block block = dungeonData.DungeonBlocks[x][y];
                    Vector3 position = new Vector3(x * gridSize, 0, y * gridSize) + dungeonOffset;

                    // Si el bloque tiene Id > 0, es parte del dungeon (piso/camino)
                    // Si tiene Id == 0, es pared
                    if (block.Id == 0)
                    {
                        CreateWall(position);
                    }
                    else
                    {
                        CreateFloor(position);

                        // Crear paredes en los bordes del bloque según las propiedades
                        if (block.hasWallTop)
                        {
                            CreateWallSegment(position, Vector3.forward * gridSize / 2f, new Vector3(gridSize, wallHeight, 0.2f));
                        }
                        if (block.hasWallBottom)
                        {
                            CreateWallSegment(position, Vector3.back * gridSize / 2f, new Vector3(gridSize, wallHeight, 0.2f));
                        }
                        if (block.hasWallLeft)
                        {
                            CreateWallSegment(position, Vector3.left * gridSize / 2f, new Vector3(0.2f, wallHeight, gridSize));
                        }
                        if (block.hasWallRight)
                        {
                            CreateWallSegment(position, Vector3.right * gridSize / 2f, new Vector3(0.2f, wallHeight, gridSize));
                        }
                    }
                }
            }

            // Spawn del jugador en la posición inicial
            SpawnPlayer(dungeonData);

            Debug.Log($"Dungeon generado: {width}x{dungeonData.DungeonBlocks[0].Length}");
        }

        private void CreateWall(Vector3 position)
        {
            if (wallPrefab == null)
            {
                // Crear pared por defecto
                GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = "Wall";
                wall.transform.position = position + Vector3.up * (wallHeight / 2f);
                wall.transform.localScale = new Vector3(gridSize, wallHeight, gridSize);
                wall.layer = LayerMask.NameToLayer("Wall");
                wall.transform.SetParent(wallsContainer);
            }
            else
            {
                GameObject wall = Instantiate(wallPrefab, position, Quaternion.identity, wallsContainer);
                wall.layer = LayerMask.NameToLayer("Wall");
            }
        }

        private void CreateWallSegment(Vector3 basePosition, Vector3 offset, Vector3 scale)
        {
            GameObject wallSegment = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wallSegment.name = "WallSegment";
            wallSegment.transform.position = basePosition + offset + Vector3.up * (wallHeight / 2f);
            wallSegment.transform.localScale = scale;
            wallSegment.layer = LayerMask.NameToLayer("Wall");
            wallSegment.transform.SetParent(wallsContainer);
        }

        private void CreateFloor(Vector3 position)
        {
            if (floorPrefab == null)
            {
                // Crear suelo por defecto
                GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
                floor.name = "Floor";
                floor.transform.position = position + Vector3.down * 0.5f;
                floor.transform.localScale = new Vector3(gridSize, 0.1f, gridSize);
                floor.transform.SetParent(floorsContainer);
            }
            else
            {
                Instantiate(floorPrefab, position, Quaternion.identity, floorsContainer);
            }
        }

        private void SpawnPlayer(RandomDungeonMaker dungeonData)
        {
            // Buscar la primera casilla libre para spawnear al jugador
            Vector3 spawnPosition = FindSpawnPosition(dungeonData);

            if (playerPrefab != null)
            {
                playerInstance = Instantiate(playerPrefab, spawnPosition, Quaternion.identity);
            }
            else
            {
                Debug.LogWarning("No hay PlayerPrefab asignado. Debes crear el jugador manualmente.");
            }
        }

        private Vector3 FindSpawnPosition(RandomDungeonMaker dungeonData)
        {
            // Buscar el primer bloque con Id > 0 (parte del dungeon)
            int width = dungeonData.DungeonBlocks.Length;

            for (int x = 0; x < width; x++)
            {
                int height = dungeonData.DungeonBlocks[x].Length;

                for (int y = 0; y < height; y++)
                {
                    Block block = dungeonData.DungeonBlocks[x][y];

                    if (block.Id > 0)
                    {
                        return new Vector3(x * gridSize, 0, y * gridSize) + dungeonOffset;
                    }
                }
            }

            // Si no se encuentra, usar posición por defecto
            return dungeonOffset;
        }

        private void ClearDungeon()
        {
            if (wallsContainer != null)
            {
                Destroy(wallsContainer.gameObject);
            }

            if (floorsContainer != null)
            {
                Destroy(floorsContainer.gameObject);
            }

            if (playerInstance != null)
            {
                Destroy(playerInstance);
            }
        }

        private void OnValidate()
        {
            // Encontrar GridManager automáticamente si no está asignado
            if (gridManager == null)
            {
                gridManager = FindObjectOfType<GridManager>();
            }
        }

        // Método de ejemplo para generar un dungeon de prueba
        [ContextMenu("Generate Test Dungeon")]
        private void GenerateTestDungeon()
        {
            RandomDungeonMaker rdm = new RandomDungeonMaker
            {
                DungeonWidth = 10,
                DungeonHeight = 10,
                RNGSeed = Random.Range(1, 10000)
            };

            rdm.makeDungeon();
            GenerateDungeon(rdm);
        }
    }
}
