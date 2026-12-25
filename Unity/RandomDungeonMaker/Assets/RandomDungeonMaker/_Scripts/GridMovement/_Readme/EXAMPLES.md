# Ejemplos de Uso - Sistema de Movimiento

## Ejemplo 1: Setup Básico desde Código

```csharp
using UnityEngine;
using RDM.Movement;

public class SetupExample : MonoBehaviour
{
    void Start()
    {
        CreateGridPlayer();
        CreateSimpleWall();
    }

    void CreateGridPlayer()
    {
        // Crear objeto jugador
        GameObject player = new GameObject("Player");
        player.transform.position = Vector3.zero;

        // Agregar controlador de movimiento
        var controller = player.AddComponent<GridMovementControllerSimple>();

        // Configurar
        // (Los valores se configuran en el Inspector)

        // Crear cámara
        GameObject cam = new GameObject("Camera");
        cam.transform.SetParent(player.transform);
        cam.transform.localPosition = new Vector3(0, 1.6f, 0);

        var camera = cam.AddComponent<Camera>();
        var shake = cam.AddComponent<CameraShake>();
        var fpCam = cam.AddComponent<FirstPersonCamera>();
    }

    void CreateSimpleWall()
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "Wall";
        wall.transform.position = new Vector3(0, 1.5f, 2);
        wall.transform.localScale = new Vector3(2, 3, 0.2f);
        wall.layer = LayerMask.NameToLayer("Wall");
    }
}
```

## Ejemplo 2: Extender el Sistema de Movimiento

### A. Agregar Stamina/Energía

```csharp
using UnityEngine;
using RDM.Movement;

public class StaminaMovement : GridMovementController
{
    [Header("Stamina")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float currentStamina = 100f;
    [SerializeField] private float staminaCostPerMove = 5f;
    [SerializeField] private float staminaRegenPerSecond = 10f;

    private new void Update()
    {
        // Regenerar stamina
        if (!isMoving && currentStamina < maxStamina)
        {
            currentStamina = Mathf.Min(currentStamina + staminaRegenPerSecond * Time.deltaTime, maxStamina);
        }

        // Llamar al Update original
        base.Update();
    }

    // Override del método de movimiento
    private new void TryMoveToDirection(Vector3 direction)
    {
        // Verificar stamina
        if (currentStamina < staminaCostPerMove)
        {
            Debug.Log("Sin suficiente stamina!");
            return;
        }

        // Consumir stamina
        currentStamina -= staminaCostPerMove;

        // Ejecutar movimiento original
        base.TryMoveToDirection(direction);
    }

    public float GetStaminaPercentage()
    {
        return currentStamina / maxStamina;
    }
}
```

### B. Agregar Sistema de Pasos con Sonido

```csharp
using UnityEngine;
using RDM.Movement;

[RequireComponent(typeof(GridMovementController))]
public class FootstepSounds : MonoBehaviour
{
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private AudioSource audioSource;

    private GridMovementController movement;
    private Vector3 lastPosition;

    void Start()
    {
        movement = GetComponent<GridMovementController>();
        lastPosition = transform.position;

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Update()
    {
        // Detectar cuando se completa un movimiento
        if (Vector3.Distance(transform.position, lastPosition) > 0.1f)
        {
            if (!movement.IsMoving) // Movimiento completado
            {
                PlayFootstep();
                lastPosition = transform.position;
            }
        }
    }

    void PlayFootstep()
    {
        if (footstepClips.Length > 0)
        {
            AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
            audioSource.PlayOneShot(clip);
        }
    }
}
```

## Ejemplo 3: Integrar con Sistema de Combate

```csharp
using UnityEngine;
using RDM.Movement;

public class CombatManager : MonoBehaviour
{
    [SerializeField] private GridMovementController playerMovement;
    [SerializeField] private GameObject combatUI;

    private bool isInCombat = false;

    public void StartCombat()
    {
        isInCombat = true;

        // Desactivar movimiento
        playerMovement.enabled = false;

        // Mostrar UI de combate
        combatUI.SetActive(true);

        Debug.Log("Combate iniciado - Movimiento desactivado");
    }

    public void EndCombat()
    {
        isInCombat = false;

        // Reactivar movimiento
        playerMovement.enabled = true;

        // Ocultar UI de combate
        combatUI.SetActive(false);

        Debug.Log("Combate terminado - Movimiento reactivado");
    }

    // Detectar enemigo en casilla adyacente
    void Update()
    {
        if (!isInCombat)
        {
            if (IsEnemyNearby())
            {
                StartCombat();
            }
        }
    }

    bool IsEnemyNearby()
    {
        Collider[] nearby = Physics.OverlapSphere(transform.position, 2.5f);
        foreach (var col in nearby)
        {
            if (col.CompareTag("Enemy"))
                return true;
        }
        return false;
    }
}
```

## Ejemplo 4: Sistema de Puertas

```csharp
using UnityEngine;
using RDM.Movement;

public class GridDoor : MonoBehaviour
{
    [SerializeField] private bool isLocked = true;
    [SerializeField] private string requiredKey = "RedKey";
    [SerializeField] private GameObject doorVisual;

    private BoxCollider doorCollider;

    void Start()
    {
        doorCollider = GetComponent<BoxCollider>();
        gameObject.layer = LayerMask.NameToLayer("Wall");
    }

    public void TryOpen(PlayerInventory inventory)
    {
        if (isLocked)
        {
            if (inventory.HasItem(requiredKey))
            {
                Open();
                inventory.RemoveItem(requiredKey);
                Debug.Log($"Puerta abierta con {requiredKey}");
            }
            else
            {
                Debug.Log($"Necesitas {requiredKey} para abrir esta puerta");
            }
        }
        else
        {
            Open();
        }
    }

    void Open()
    {
        isLocked = false;
        doorCollider.enabled = false;
        doorVisual.SetActive(false);
        Debug.Log("Puerta abierta");
    }

    // Detectar cuando el jugador intenta atravesar
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && isLocked)
        {
            var inventory = other.GetComponent<PlayerInventory>();
            if (inventory != null)
            {
                TryOpen(inventory);
            }
        }
    }
}
```

## Ejemplo 5: Casillas Especiales (Trampas, Teletransporte)

```csharp
using UnityEngine;
using RDM.Movement;

public class GridCellTrigger : GridCell
{
    public enum CellType
    {
        Normal,
        Trap,
        Teleport,
        Heal,
        Damage
    }

    [SerializeField] private CellType cellType = CellType.Normal;
    [SerializeField] private int damageAmount = 10;
    [SerializeField] private int healAmount = 20;
    [SerializeField] private Transform teleportDestination;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            HandleCellEffect(other.gameObject);
        }
    }

    void HandleCellEffect(GameObject player)
    {
        switch (cellType)
        {
            case CellType.Trap:
                var health = player.GetComponent<PlayerHealth>();
                if (health != null)
                {
                    health.TakeDamage(damageAmount);
                    Debug.Log($"¡Trampa! -{damageAmount} HP");
                }
                break;

            case CellType.Teleport:
                if (teleportDestination != null)
                {
                    player.transform.position = teleportDestination.position;
                    Debug.Log("¡Teletransportado!");
                }
                break;

            case CellType.Heal:
                var health2 = player.GetComponent<PlayerHealth>();
                if (health2 != null)
                {
                    health2.Heal(healAmount);
                    Debug.Log($"¡Sanado! +{healAmount} HP");
                }
                break;

            case CellType.Damage:
                var health3 = player.GetComponent<PlayerHealth>();
                if (health3 != null)
                {
                    health3.TakeDamage(damageAmount);
                    Debug.Log($"¡Daño! -{damageAmount} HP");
                }
                break;
        }
    }
}
```

## Ejemplo 6: Minimap/Radar

```csharp
using UnityEngine;
using RDM.Movement;

public class Minimap : MonoBehaviour
{
    [SerializeField] private GridMovementController player;
    [SerializeField] private Camera minimapCamera;
    [SerializeField] private float cameraHeight = 20f;
    [SerializeField] private float cameraSize = 10f;

    void Start()
    {
        if (minimapCamera == null)
        {
            GameObject camObj = new GameObject("MinimapCamera");
            minimapCamera = camObj.AddComponent<Camera>();
            minimapCamera.orthographic = true;
            minimapCamera.orthographicSize = cameraSize;
            minimapCamera.transform.rotation = Quaternion.Euler(90, 0, 0);
        }
    }

    void LateUpdate()
    {
        // Seguir al jugador desde arriba
        Vector3 newPos = player.transform.position;
        newPos.y = cameraHeight;
        minimapCamera.transform.position = newPos;
    }
}
```

## Ejemplo 7: Grid Procedural en Runtime

```csharp
using UnityEngine;
using RDM.Movement;

public class ProceduralDungeon : MonoBehaviour
{
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private GameObject floorPrefab;
    [SerializeField] private int width = 10;
    [SerializeField] private int height = 10;
    [SerializeField] private float gridSize = 2f;

    void Start()
    {
        GenerateSimpleDungeon();
    }

    void GenerateSimpleDungeon()
    {
        // Generar suelo
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector3 pos = new Vector3(x * gridSize, 0, z * gridSize);
                Instantiate(floorPrefab, pos, Quaternion.identity, transform);
            }
        }

        // Generar paredes exteriores
        for (int x = 0; x < width; x++)
        {
            // Pared superior
            CreateWall(new Vector3(x * gridSize, 1.5f, -gridSize/2), new Vector3(gridSize, 3, 0.2f));

            // Pared inferior
            CreateWall(new Vector3(x * gridSize, 1.5f, height * gridSize - gridSize/2), new Vector3(gridSize, 3, 0.2f));
        }

        for (int z = 0; z < height; z++)
        {
            // Pared izquierda
            CreateWall(new Vector3(-gridSize/2, 1.5f, z * gridSize), new Vector3(0.2f, 3, gridSize));

            // Pared derecha
            CreateWall(new Vector3(width * gridSize - gridSize/2, 1.5f, z * gridSize), new Vector3(0.2f, 3, gridSize));
        }

        // Generar paredes interiores aleatorias
        for (int i = 0; i < 10; i++)
        {
            int x = Random.Range(1, width - 1);
            int z = Random.Range(1, height - 1);
            Vector3 pos = new Vector3(x * gridSize, 1.5f, z * gridSize);
            Vector3 scale = Random.value > 0.5f ? 
                new Vector3(gridSize, 3, 0.2f) : 
                new Vector3(0.2f, 3, gridSize);
            CreateWall(pos, scale);
        }
    }

    void CreateWall(Vector3 position, Vector3 scale)
    {
        GameObject wall = Instantiate(wallPrefab, position, Quaternion.identity, transform);
        wall.transform.localScale = scale;
        wall.layer = LayerMask.NameToLayer("Wall");
    }
}
```

## Ejemplo 8: Sistema de Inventario Integrado

```csharp
using UnityEngine;
using RDM.Movement;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private GridMovementController movement;
    [SerializeField] private GameObject inventoryUI;

    private Dictionary<string, int> items = new Dictionary<string, int>();
    private bool inventoryOpen = false;

    void Update()
    {
        // Abrir/Cerrar inventario con I
        if (Input.GetKeyDown(KeyCode.I))
        {
            ToggleInventory();
        }
    }

    void ToggleInventory()
    {
        inventoryOpen = !inventoryOpen;
        inventoryUI.SetActive(inventoryOpen);

        // Pausar/Reanudar movimiento
        movement.enabled = !inventoryOpen;
    }

    public void AddItem(string itemName, int quantity = 1)
    {
        if (items.ContainsKey(itemName))
        {
            items[itemName] += quantity;
        }
        else
        {
            items[itemName] = quantity;
        }
        Debug.Log($"Añadido: {itemName} x{quantity}");
    }

    public bool HasItem(string itemName)
    {
        return items.ContainsKey(itemName) && items[itemName] > 0;
    }

    public void RemoveItem(string itemName, int quantity = 1)
    {
        if (HasItem(itemName))
        {
            items[itemName] -= quantity;
            if (items[itemName] <= 0)
            {
                items.Remove(itemName);
            }
        }
    }
}
```

## Ejemplo 9: IA Enemiga con Grid Movement

```csharp
using UnityEngine;
using RDM.Movement;
using System.Collections;

public class EnemyGridAI : MonoBehaviour
{
    [SerializeField] private float gridSize = 2f;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private Transform player;
    [SerializeField] private LayerMask wallLayer;

    private Vector3 currentGridPosition;
    private Vector3 targetPosition;
    private bool isMoving = false;

    void Start()
    {
        currentGridPosition = SnapToGrid(transform.position);
        targetPosition = currentGridPosition;

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
        }

        StartCoroutine(AIThink());
    }

    IEnumerator AIThink()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);

            if (!isMoving)
            {
                float distanceToPlayer = Vector3.Distance(transform.position, player.position);

                if (distanceToPlayer < detectionRange)
                {
                    // Moverse hacia el jugador
                    MoveTowardsPlayer();
                }
                else
                {
                    // Patrullar aleatoriamente
                    PatrolRandom();
                }
            }
        }
    }

    void MoveTowardsPlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;

        // Intentar moverse en la dirección del jugador
        TryMove(direction);
    }

    void PatrolRandom()
    {
        Vector3[] directions = {
            Vector3.forward,
            Vector3.back,
            Vector3.left,
            Vector3.right
        };

        Vector3 randomDir = directions[Random.Range(0, directions.Length)];
        TryMove(randomDir);
    }

    void TryMove(Vector3 direction)
    {
        Vector3 intendedPos = currentGridPosition + direction * gridSize;

        // Verificar colisión
        if (!Physics.Raycast(currentGridPosition + Vector3.up * 0.5f, direction, gridSize * 0.75f, wallLayer))
        {
            targetPosition = SnapToGrid(intendedPos);
            isMoving = true;
        }
    }

    void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                transform.position = targetPosition;
                currentGridPosition = targetPosition;
                isMoving = false;
            }
        }

        // Mirar hacia el jugador
        Vector3 lookDir = player.position - transform.position;
        lookDir.y = 0;
        if (lookDir != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * 5f);
        }
    }

    Vector3 SnapToGrid(Vector3 position)
    {
        float x = Mathf.Round(position.x / gridSize) * gridSize;
        float z = Mathf.Round(position.z / gridSize) * gridSize;
        return new Vector3(x, position.y, z);
    }
}
```

## Ejemplo 10: Save/Load Position

```csharp
using UnityEngine;
using RDM.Movement;

public class GridSaveSystem : MonoBehaviour
{
    [SerializeField] private GridMovementController player;

    const string SAVE_KEY_X = "PlayerGridX";
    const string SAVE_KEY_Z = "PlayerGridZ";
    const string SAVE_KEY_ROT = "PlayerRotation";

    public void SavePlayerPosition()
    {
        Vector3 pos = player.transform.position;
        float rot = player.transform.eulerAngles.y;

        PlayerPrefs.SetFloat(SAVE_KEY_X, pos.x);
        PlayerPrefs.SetFloat(SAVE_KEY_Z, pos.z);
        PlayerPrefs.SetFloat(SAVE_KEY_ROT, rot);
        PlayerPrefs.Save();

        Debug.Log($"Posición guardada: ({pos.x}, {pos.z}), Rotación: {rot}°");
    }

    public void LoadPlayerPosition()
    {
        if (PlayerPrefs.HasKey(SAVE_KEY_X))
        {
            float x = PlayerPrefs.GetFloat(SAVE_KEY_X);
            float z = PlayerPrefs.GetFloat(SAVE_KEY_Z);
            float rot = PlayerPrefs.GetFloat(SAVE_KEY_ROT);

            player.transform.position = new Vector3(x, player.transform.position.y, z);
            player.transform.eulerAngles = new Vector3(0, rot, 0);

            Debug.Log($"Posición cargada: ({x}, {z}), Rotación: {rot}°");
        }
        else
        {
            Debug.Log("No hay datos de guardado");
        }
    }

    void Update()
    {
        // F5 para guardar
        if (Input.GetKeyDown(KeyCode.F5))
        {
            SavePlayerPosition();
        }

        // F9 para cargar
        if (Input.GetKeyDown(KeyCode.F9))
        {
            LoadPlayerPosition();
        }
    }
}
```

---

## Notas de Implementación

- Todos estos ejemplos son extensibles y combinables
- Recuerda ajustar los valores en el Inspector según tus necesidades
- Los scripts de ejemplo requieren componentes adicionales (PlayerHealth, etc.) que debes crear
- Usa estos ejemplos como punto de partida para tus propias mecánicas

## Más Recursos

- Ver `ARCHITECTURE.md` para entender la estructura interna
- Ver `README.md` para configuración básica
- Ver `QUICKSTART.md` para setup rápido
