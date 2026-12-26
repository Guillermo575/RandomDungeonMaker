# GridMovement

Sistema de movimiento por casillas para dungeons hechos con `DungeonBuilder` (RDM), con soporte para:
- Movimiento a casillas adyacentes (cardinal + diagonal).
- Bloqueo por paredes y por diagonales inválidas.
- Reconstrucción del grid en runtime para generación procedural.
- Soporte de `Unity.InputSystem`.

---

## Estructura principal

- `GridManager.cs`
  - Construye la grilla leyendo tiles `pTile_*` desde el dungeon generado.
  - Expone validación de movimiento (`CanMove`) y utilidades de celda/mundo.
  - Puede detectar cambios en tiempo real (`realtimeAutoRebuild`).

- `GridMovementController.cs`
  - Mueve al jugador por casillas válidas hacia el centro de cada tile.
  - Usa `InputSystem` (`Player/Move`) y fallback a input clásico si aplica.

- `Editor/MovementSetupWizard.cs`
  - Menús para crear/ajustar setup rápido desde editor.

- `GridMovementInputActions.inputactions`
  - Mapa completo para `Player`, `UI` y `System`.
  - Compatible con teclado, gamepad, touch y joystick.

---

## Tutorial: implementación en Editor (escena ya creada)

### 1) Preparar capas
1. Ir a `GridMovement > Setup Scene Layers`.
2. Verificar que existan capas `Player` y `Wall`.

### 2) Crear componentes base
1. Ir a `Tools > GridMovement > Create Grid Manager`.
2. Ir a `Tools > GridMovement > Create Grid Player`.

### 3) Asignar dungeon existente
1. En jerarquía, seleccionar el objeto raíz del dungeon (el que contiene `pStructure` y tiles `pTile_*`).
2. Ejecutar `Tools > GridMovement > Use Selected Object As Dungeon Root`.
3. El `GridManager` reconstruirá la grilla automáticamente.

### 4) Configurar InputSystem en jugador
En `GridMovementController` del jugador:
- `useInputSystem = true`
- `inputActions = GridMovementInputActions.inputactions`
- `actionMapName = Player`
- `moveActionName = Move`

### 5) Ejecutar
Al dar Play, el jugador se mueve por casillas válidas del dungeon.

---

## Tutorial: generación procedural en runtime (roguelike)

Objetivo: cada vez que `DungeonBuilder` genere un dungeon nuevo, `GridManager` debe reconstruir el entorno de movimiento.

### Flujo recomendado
1. Generar dungeon con `DungeonBuilder.BuildDungeon(...)`.
2. Obtener el objeto raíz devuelto (`GameObject dungeonRoot`).
3. Pasar ese root al `GridManager`:
   - `gridManager.SetDungeonRoot(dungeonRoot.transform, true);`
4. (Opcional) si ya existe jugador en escena:
   - `playerController.SetGridManager(gridManager);`
   - `playerController.SnapToCurrentCell();`

### Ejemplo mínimo
```csharp
GameObject root = dungeonBuilder.BuildDungeon(rdm, true, DungeonBuilder.StretchWallType.NO);
gridManager.SetDungeonRoot(root.transform, true);

if (playerController != null)
{
    playerController.SetGridManager(gridManager);
    playerController.SnapToCurrentCell();
}
```

### Modo automático en tiempo real
En `GridManager`:
- `realtimeAutoRebuild = true`
- `realtimeRebuildInterval = 0.5` (o el valor que prefieras)

Con eso, si cambia el número de tiles (nuevo dungeon), se reconstruye el grid automáticamente.

---

## Requisitos para que funcione bien

1. Los tiles del dungeon deben llamarse `pTile_*`.
2. Las paredes deben estar en layer `Wall`.
3. El objeto raíz del dungeon debe contener la estructura completa generada por `DungeonBuilder`.
4. Si usas `InputSystem`, tener activo el paquete y `GridMovement.asmdef` con referencia a `Unity.InputSystem`.

---

## Menús disponibles

- `Tools > GridMovement > Create Grid Player`
- `Tools > GridMovement > Create Grid Manager`
- `Tools > GridMovement > Use Selected Object As Dungeon Root`
- `GridMovement > Setup Scene Layers`
- `GridMovement > Documentation`

---

## Nota de integración

El sistema está preparado para crecimiento futuro (acciones `Attack`, `Interact`, `Inventory`, `Map`, `Pause`, `UI`, `QuickSave`, `QuickLoad`) desde `GridMovementInputActions.inputactions`.
