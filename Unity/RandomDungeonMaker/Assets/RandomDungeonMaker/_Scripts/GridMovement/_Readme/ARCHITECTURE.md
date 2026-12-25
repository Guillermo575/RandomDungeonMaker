# Arquitectura del Sistema de Movimiento

## Visión General

El sistema de movimiento Grid-Based está diseñado con una arquitectura modular y desacoplada que facilita la extensión y personalización.

## Estructura de Componentes

### 1. Capa de Control (Input)
```
Input System ? GridMovementController ? Procesamiento de Movimiento
```

**Responsabilidades:**
- Capturar input del jugador
- Traducir input a comandos de movimiento
- Gestionar estados de movimiento/rotación

**Componentes:**
- `GridMovementController.cs` - Versión basada en Input Action Asset
- `GridMovementControllerSimple.cs` - Versión con input en código

### 2. Capa de Lógica de Movimiento
```
Procesamiento ? Validación ? Ejecución
```

**Responsabilidades:**
- Determinar tipo de movimiento (normal, cangrejo, rotación)
- Validar movimiento con raycast
- Calcular posiciones objetivo
- Interpolar movimiento suave

**Métodos Clave:**
- `ProcessMovement()` - Determina el tipo de movimiento
- `TryMoveToDirection()` - Valida y ejecuta movimiento
- `SnapToGrid()` - Alinea posiciones al grid

### 3. Capa de Presentación (Visual)
```
Movimiento ? Cámara ? Feedback Visual
```

**Responsabilidades:**
- Seguir al jugador
- Ocultar modelo del jugador
- Efectos visuales (shake)

**Componentes:**
- `FirstPersonCamera.cs` - Configuración de cámara
- `CameraShake.cs` - Efectos de colisión

### 4. Capa de Datos (Grid)
```
GridManager ? GridCell ? Datos de Terreno
```

**Responsabilidades:**
- Mantener estado del mundo
- Gestionar casillas especiales
- Proveer información de navegación

**Componentes:**
- `GridManager.cs` - Gestor del sistema de grid
- `GridCell.cs` - Representación de casilla individual

### 5. Capa de Utilidades
```
Herramientas de Editor ? Debugging ? Helpers
```

**Componentes:**
- `SnapToGrid.cs` - Alineación en editor
- `MovementSetupWizard.cs` - Automatización de setup

## Flujo de Datos

### Movimiento Normal

```
1. Input System detecta tecla (W)
   ?
2. GridMovementController.OnMove()
   ?
3. ProcessMovement(Vector2)
   ?
4. HandleForwardMovement()
   ?
5. TryMoveToDirection()
   ?
6a. [Raycast] ? Pared detectada ? CameraShake
   ?
6b. [Raycast] ? Sin pared ? Actualizar targetPosition
   ?
7. Update() interpola posición
```

### Movimiento Cangrejo

```
1. Input System detecta Space + W
   ?
2. GridMovementController.OnMove()
   ?
3. ProcessMovement(Vector2) detecta isCrabWalking=true
   ?
4. HandleCrabWalkMovement()
   ?
5. Calcula dirección relativa sin rotar
   ?
6. TryMoveToDirection()
```

### Rotación

```
1. Input System detecta A/D solo
   ?
2. ProcessMovement() detecta isLateralOnly=true
   ?
3. HandleRotation(±90°)
   ?
4. Actualiza targetRotation
   ?
5. Update() interpola rotación
```

## Patrones de Diseño Utilizados

### 1. State Pattern (Implícito)
El controlador mantiene estados internos:
- `isMoving` - Estado de movimiento
- `isRotating` - Estado de rotación
- `isCrabWalking` - Modo de movimiento

### 2. Component Pattern
Separación de responsabilidades en componentes:
- Movimiento
- Cámara
- Shake
- Grid

### 3. Observer Pattern (Unity Events)
Input System usa callbacks:
- `moveAction.performed += OnMove`

### 4. Singleton-like (GridManager)
Un gestor central de grid (opcional):
- `FindObjectOfType<GridManager>()`

## Extensibilidad

### Agregar Nuevos Tipos de Movimiento

```csharp
private void ProcessMovement(Vector2 input)
{
    // ... código existente ...

    else if (MyCustomCondition())
    {
        HandleCustomMovement(input);
    }
}

private void HandleCustomMovement(Vector2 input)
{
    // Tu lógica personalizada
    Vector3 customDirection = CalculateCustomDirection(input);
    TryMoveToDirection(customDirection);
}
```

### Agregar Validaciones Personalizadas

```csharp
private bool TryMoveToDirection(Vector3 direction)
{
    // Validación de pared (existente)
    if (Physics.Raycast(...)) return false;

    // Agregar validación personalizada
    if (!MyCustomValidation(targetPosition)) return false;

    // Ejecutar movimiento
    targetPosition = snappedPosition;
    isMoving = true;
    return true;
}
```

### Agregar Efectos Adicionales

```csharp
private void Update()
{
    if (isMoving)
    {
        transform.position = Vector3.Lerp(...);

        // Agregar efecto personalizado
        OnMovingUpdate?.Invoke(transform.position);

        if (Vector3.Distance(...) < 0.01f)
        {
            // ...
            OnMovementComplete?.Invoke();
        }
    }
}
```

## Integración con Otros Sistemas

### Sistema de Combate
```csharp
public class CombatIntegration : MonoBehaviour
{
    private GridMovementController movement;

    void Start()
    {
        movement = GetComponent<GridMovementController>();
    }

    public void OnCombatStart()
    {
        movement.enabled = false; // Desactivar movimiento
    }

    public void OnCombatEnd()
    {
        movement.enabled = true; // Reactivar movimiento
    }
}
```

### Sistema de Inventario/UI
```csharp
public class UIIntegration : MonoBehaviour
{
    [SerializeField] private GridMovementController movement;

    public void OnInventoryOpen()
    {
        // Pausar movimiento temporalmente
        movement.enabled = false;
    }

    public void OnInventoryClose()
    {
        movement.enabled = true;
    }
}
```

### Sistema de Dungeon Generation
Ver `DungeonMovementIntegration.cs` para ejemplo completo.

```csharp
public void GenerateDungeon(DungeonData data)
{
    // Generar geometría
    foreach (var block in data.Blocks)
    {
        if (block.isWall)
            CreateWall(block.position);
        else
            CreateFloor(block.position);
    }

    // Posicionar jugador
    SpawnPlayer(data.startPosition);
}
```

## Optimizaciones

### 1. Raycast Caching
En lugar de hacer raycast cada frame, solo cuando se intenta mover:
```csharp
// ? Bueno - Solo al intentar moverse
private void TryMoveToDirection(Vector3 direction)
{
    if (Physics.Raycast(...)) // Solo cuando se mueve
}

// ? Malo - Cada frame
private void Update()
{
    if (Physics.Raycast(...)) // Demasiado frecuente
}
```

### 2. Grid Lookup
GridManager usa Dictionary para O(1) lookups:
```csharp
private Dictionary<Vector2Int, GridCell> gridCells;

public GridCell GetCell(Vector2Int pos)
{
    return gridCells.TryGetValue(pos, out var cell) ? cell : null;
}
```

### 3. Interpolación Eficiente
Usa Lerp con Time.deltaTime para frame-rate independiente:
```csharp
transform.position = Vector3.Lerp(
    transform.position, 
    targetPosition, 
    Time.deltaTime * moveSpeed
);
```

## Debugging

### Gizmos Visuales
El sistema incluye gizmos para debugging:
- **Verde**: Posición actual en grid
- **Amarillo**: Posición objetivo
- **Rojo**: Raycast de detección de paredes

### Logs
Activar logs de debug:
```csharp
#define DEBUG_MOVEMENT

private void TryMoveToDirection(Vector3 direction)
{
    #if DEBUG_MOVEMENT
    Debug.Log($"Intentando mover hacia {direction}");
    #endif
}
```

## Consideraciones de Performance

### Colisiones
- **Raycasts**: Solo cuando se intenta mover (~1-8 por segundo)
- **Colliders**: Simples (Box/Capsule), no mesh

### Memoria
- GridManager: O(n) donde n = número de casillas especiales
- Instancias de GameObject mínimas

### CPU
- Interpolación: Smooth pero eficiente con Lerp
- Sin cálculos en FixedUpdate innecesarios

## Testing

### Unit Testing (Ejemplo)
```csharp
[Test]
public void TestSnapToGrid()
{
    Vector3 input = new Vector3(1.7f, 0, 2.3f);
    Vector3 expected = new Vector3(2f, 0, 2f);
    Vector3 result = SnapToGrid(input);
    Assert.AreEqual(expected, result);
}
```

### Scene Testing
1. Crear escena de prueba con grid 5x5
2. Colocar paredes en patrones conocidos
3. Verificar movimiento y colisiones

## Roadmap de Mejoras

### Corto Plazo
- [ ] Animaciones del modelo de jugador
- [ ] Sonidos de pasos
- [ ] Partículas al moverse

### Medio Plazo
- [ ] Movimiento automático (pathfinding)
- [ ] Múltiples velocidades (caminar/correr)
- [ ] Empujar objetos

### Largo Plazo
- [ ] Multiplayer (sincronización de grid)
- [ ] IA de enemigos con grid
- [ ] Eventos de casillas (triggers)

## Referencias

- Unity Input System: https://docs.unity3d.com/Packages/com.unity.inputsystem@latest
- Grid-Based Movement: https://www.redblobgames.com/grids/
- Dungeon Crawler Design: https://www.gamedeveloper.com/design/
