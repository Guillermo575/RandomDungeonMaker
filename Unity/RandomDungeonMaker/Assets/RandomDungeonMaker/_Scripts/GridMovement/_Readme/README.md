# Sistema de Movimiento por Cuadrículas - Dungeon Crawler

Este sistema proporciona un movimiento estilo tablero de ajedrez para juegos Dungeon Crawler con cámara en primera persona.

## Características

- ? Movimiento basado en cuadrículas/casillas
- ? 8 direcciones de movimiento (4 cardinales + 4 diagonales)
- ? Cámara en primera persona que no muestra el modelo del jugador
- ? Rotación con teclas izquierda/derecha
- ? Movimiento cangrejo (strafe) con tecla espaciadora
- ? Detección de paredes con raycast
- ? Efecto de vibración de cámara al chocar con paredes
- ? Compatible con Unity Input System

## Requisitos Previos

1. **Unity Input System** debe estar instalado en tu proyecto:
   - Ve a `Window > Package Manager`
   - Busca "Input System"
   - Click en "Install"
   - Cuando se te pida, permite que Unity reinicie para activar el nuevo sistema de input

2. **Assembly Definition**: El sistema incluye un archivo `RDM.Movement.asmdef` que ya está configurado con las referencias necesarias al Input System. No necesitas hacer nada adicional.

## Configuración del Proyecto

### Paso 1: Configurar Capas (Layers)

1. Ve a `Edit > Project Settings > Tags and Layers`
2. Crea las siguientes capas en los slots disponibles:
   - **Player** (para el modelo del jugador)
   - **Wall** (para las paredes del dungeon)

### Paso 2: Crear el Input Action Asset

1. Click derecho en la carpeta `Assets/RandomDungeonMaker/Movimiento/`
2. Selecciona `Create > Input Actions`
3. Nombra el archivo como `PlayerInputActions`
4. Abre el archivo haciendo doble click
5. Configura las siguientes acciones:

#### Action Map: "Player"

**Acción 1: Move**
- Nombre: `Move`
- Action Type: `Value`
- Control Type: `Vector2`
- Binding: `Keyboard > WASD` o `Arrow Keys`
  - Composite: `2D Vector`
  - Up: `W` o `Up Arrow`
  - Down: `S` o `Down Arrow`
  - Left: `A` o `Left Arrow`
  - Right: `D` o `Right Arrow`

**Acción 2: CrabWalk**
- Nombre: `CrabWalk`
- Action Type: `Button`
- Control Type: `Button`
- Binding: `Keyboard > Space`

6. Click en "Save Asset" en la parte superior
7. Marca la casilla "Generate C# Class" (opcional pero recomendado)

### Paso 3: Configurar la Escena

#### A. Crear el Jugador (Player)

1. Crea un GameObject vacío: `GameObject > Create Empty`
2. Nómbralo: **"Player"**
3. Establece su posición en una casilla del grid (ej: `0, 0, 0`)
4. Añade el componente `GridMovementController`:
   - Click en "Add Component"
   - Busca "Grid Movement Controller"
   - Selecciónalo

5. Configura los parámetros del `GridMovementController`:
   - **Grid Size**: `2` (tamaño de cada casilla)
   - **Move Speed**: `5` (velocidad de transición)
   - **Rotation Speed**: `10` (velocidad de rotación)
   - **Raycast Distance**: `1.5` (distancia de detección de paredes)
   - **Wall Layer**: Selecciona la capa "Wall"
   - **Input Actions**: Arrastra el asset `PlayerInputActions` que creaste

#### B. Crear la Cámara

1. Dentro del objeto **Player**, crea un hijo: Click derecho en Player > `Create Empty`
2. Nómbralo: **"CameraHolder"**
3. Establece su posición local: `(0, 1.6, 0)` (altura de los ojos)
4. Dentro de **CameraHolder**, crea otro hijo: `GameObject > Camera`
5. Nómbralo: **"FirstPersonCamera"**
6. Establece su posición local: `(0, 0, 0)`

7. Añade componentes a **FirstPersonCamera**:

   **a) Componente CameraShake:**
   - Click en "Add Component"
   - Busca "Camera Shake"
   - Selecciónalo

   **b) Componente FirstPersonCamera:**
   - Click en "Add Component"
   - Busca "First Person Camera"
   - Configura:
     - **First Person Camera**: Arrastra la cámara (mismo objeto)
     - **Player Model**: Arrastra el objeto que representa visualmente al jugador (si tienes uno)
     - **Player Layer**: Escribe "Player"

8. Vuelve al objeto **Player** y en el componente `GridMovementController`:
   - **Camera Shake**: Arrastra el objeto **FirstPersonCamera**
   - **Shake Intensity**: `0.1`
   - **Shake Duration**: `0.2`

#### C. Crear el Modelo del Jugador (Opcional)

Si quieres un modelo visible del jugador (aunque la cámara no lo verá):

1. Dentro de **Player**, crea un cubo: Click derecho > `3D Object > Cube`
2. Nómbralo: **"PlayerModel"**
3. Escala: `(0.5, 1.8, 0.5)` (para simular un personaje)
4. Cambia su Layer a **"Player"**
5. En el componente `FirstPersonCamera` de la cámara, asigna este objeto en **Player Model**

#### D. Crear las Paredes

Para cada pared en tu dungeon:

1. Crea un cubo: `GameObject > 3D Object > Cube`
2. Nómbralo: **"Wall"**
3. Posiciónalo en una casilla del grid
4. Escala según tus necesidades (ej: `(2, 3, 2)` para una pared de una casilla)
5. **IMPORTANTE**: Cambia su Layer a **"Wall"**
6. Asegúrate de que tenga un Collider (el cubo ya viene con Box Collider)

#### E. Crear el Grid Manager (Opcional pero Recomendado)

1. Crea un GameObject vacío: `GameObject > Create Empty`
2. Nómbralo: **"GridManager"**
3. Añade el componente `GridManager`:
   - **Grid Size**: `2` (debe coincidir con el del Player)
   - **Grid Dimensions**: `(20, 20)` (tamaño del área de juego)
   - **Show Grid**: `true` (para visualizar la cuadrícula en el editor)

### Paso 4: Configurar el Suelo (Piso del Dungeon)

1. Crea un plano: `GameObject > 3D Object > Plane`
2. Nómbralo: **"Floor"**
3. Posiciónalo en `(0, 0, 0)`
4. Escálalo según tu dungeon
5. Déjalo en la capa **"Default"**

## Controles

### Modo Normal (sin Espacio)

- **W / Flecha Arriba**: Avanzar hacia adelante
- **S / Flecha Abajo**: Girar 180 grados
- **A / Flecha Izquierda**: Rotar 90° a la izquierda
- **D / Flecha Derecha**: Rotar 90° a la derecha
- **W+A / W+D**: Moverse en diagonal (adelante-izquierda / adelante-derecha)

### Modo Cangrejo (manteniendo Espacio)

- **Espacio + W**: Moverse hacia adelante sin rotar
- **Espacio + S**: Moverse hacia atrás sin rotar
- **Espacio + A**: Moverse a la izquierda sin rotar (strafe left)
- **Espacio + D**: Moverse a la derecha sin rotar (strafe right)
- **Espacio + Diagonales**: Movimiento diagonal sin cambiar orientación

## Estructura del Sistema

```
Assets/RandomDungeonMaker/Movimiento/
??? GridMovementController.cs    # Controlador principal del movimiento
??? CameraShake.cs               # Efecto de vibración de cámara
??? FirstPersonCamera.cs         # Configuración de cámara FPS
??? GridCell.cs                  # Representa una casilla individual
??? GridManager.cs               # Gestor del sistema de cuadrículas
??? README.md                    # Este archivo
```

## Jerarquía de la Escena

```
Scene
??? Player                          [GridMovementController]
?   ??? CameraHolder
?   ?   ??? FirstPersonCamera      [Camera, CameraShake, FirstPersonCamera]
?   ??? PlayerModel (opcional)     [Layer: Player]
??? GridManager                    [GridManager]
??? Floor                          [Plane]
??? Walls
    ??? Wall1                      [Layer: Wall, Box Collider]
    ??? Wall2                      [Layer: Wall, Box Collider]
    ??? ...
```

## Personalización

### Ajustar el Tamaño de las Casillas

Cambia el valor de **Grid Size** en:
- `GridMovementController` (en el Player)
- `GridManager` (si lo usas)

Ambos deben tener el mismo valor.

### Ajustar la Velocidad de Movimiento

En el componente `GridMovementController`:
- **Move Speed**: Mayor = transición más rápida entre casillas
- **Rotation Speed**: Mayor = rotación más rápida

### Cambiar la Intensidad del Shake

En el componente `GridMovementController`:
- **Shake Intensity**: Mayor = vibración más fuerte
- **Shake Duration**: Mayor = vibración más duradera

### Detección de Paredes Más Precisa

- **Raycast Distance**: Ajusta según el tamaño de tus casillas
- Recomendado: `gridSize * 0.75`

## Debugging

### Visualización en el Editor

El sistema muestra información visual en la vista Scene:

- **Cuadrícula Verde**: Posición actual del jugador
- **Cuadrícula Amarilla**: Posición objetivo (al moverse)
- **Línea Roja**: Raycast de detección de paredes
- **Grid completo**: Si GridManager tiene "Show Grid" activado

### Problemas Comunes

**El jugador no se mueve:**
- Verifica que el Input Action Asset esté asignado
- Verifica que las acciones "Move" y "CrabWalk" existan
- Revisa la consola para errores

**El jugador atraviesa paredes:**
- Asegúrate de que las paredes tengan Layer "Wall"
- Verifica que las paredes tengan Collider
- Ajusta el Raycast Distance

**La cámara muestra el modelo del jugador:**
- Verifica que el modelo tenga Layer "Player"
- Asegúrate de que FirstPersonCamera esté configurado
- Revisa que la capa "Player" exista en Project Settings

**El shake no funciona:**
- Verifica que CameraShake esté en el objeto de la cámara
- Asegúrate de que esté referenciado en GridMovementController

## Opciones de Controladores

El sistema incluye dos controladores diferentes. Elige el que mejor se adapte a tus necesidades:

### Opción 1: GridMovementController (Recomendado)
**Ventajas:**
- Usa Input Action Asset (configuración visual)
- Más flexible y fácil de reconfigurar
- Soporta múltiples dispositivos (teclado, gamepad, touch)
- Mejor para proyectos que planean expandirse

**Configuración:**
- Requiere crear el Input Action Asset (ver Paso 2)
- Asignar el asset en el inspector

### Opción 2: GridMovementControllerSimple
**Ventajas:**
- Input definido en código
- Configuración inmediata (plug and play)
- Ideal para prototipos rápidos
- No requiere configuración adicional

**Configuración:**
- Solo usa este script en lugar de GridMovementController
- El resto de la configuración es idéntica
- Solo funciona con teclado

**Para usar GridMovementControllerSimple:**
En el Paso 3A, en lugar de añadir `GridMovementController`, añade `GridMovementControllerSimple`. Salta el Paso 2 (no necesitas crear el Input Action Asset).

## Extensiones Futuras

El sistema está diseñado para ser extensible. Puedes añadir:

- Sistema de combate por turnos
- Detección de enemigos
- Trampas en casillas específicas
- Puertas que bloquean casillas
- Teletransportación entre casillas
- Animaciones del modelo del jugador
- Efectos de partículas al moverse
- Sonidos de pasos

## Soporte

Para más información sobre el proyecto RandomDungeonMaker:
https://github.com/Guillermo575/RandomDungeonMaker
