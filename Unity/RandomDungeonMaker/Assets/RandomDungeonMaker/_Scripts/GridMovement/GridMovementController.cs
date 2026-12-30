using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GridMovement
{
    /// <summary>
    /// Controlador principal del movimiento basado en cuadrículas para Dungeon Crawler
    /// </summary>
    public class GridMovementController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private bool allowCardinalMovement = true;
        [SerializeField] private bool allowDiagonalMovement = true;
        [SerializeField] private bool allowDiagonalThroughBlockedSides = true;

        [Header("Grid Settings")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float rotationSpeed = 10f;
        [SerializeField] private bool rotateToMoveDirection = true;

        [Header("References")]
        [SerializeField] private GridManager gridManager;

        [Header("Input Settings")]
        [SerializeField] private bool useInputSystem = true;
        [SerializeField] private float actionDelay = 0.1f;

#if ENABLE_INPUT_SYSTEM
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private string actionMapName = "Player";
        [SerializeField] private string moveActionName = "Move";
        [SerializeField] private string crabWalkActionName = "CrabWalk";

        private InputAction moveAction;
        private InputAction crabWalkAction;
#endif

        [Header("Camera Shake")]
        [SerializeField] private CameraShake cameraShake;

        private Vector3 targetPosition;
        private Quaternion targetRotation;
        private bool isMoving = false;
        private bool isRotating = false;
        private bool hasHeldInput;
        private Vector2Int heldInput;

        private Vector2Int currentGridCell;
        private float nextActionTime = 0f;

#if ENABLE_INPUT_SYSTEM
        private Vector2 cachedMoveInput;
#endif

        private void Awake()
        {
            if (gridManager == null)
            {
                gridManager = Object.FindFirstObjectByType<GridManager>();
            }

            if (gridManager == null)
            {
                Debug.LogWarning("GridMovementController: no se encontró GridManager en la escena.");
            }

#if ENABLE_INPUT_SYSTEM
            InitializeInputSystem();
#endif
        }

#if ENABLE_INPUT_SYSTEM
        private void OnEnable()
        {
            moveAction?.Enable();
            crabWalkAction?.Enable();
        }

        private void OnDisable()
        {
            if (moveAction != null)
            {
                moveAction.started -= OnMoveInputChanged;
                moveAction.performed -= OnMoveInputChanged;
                moveAction.canceled -= OnMoveInputChanged;
            }

            moveAction?.Disable();
            crabWalkAction?.Disable();
        }

        private void InitializeInputSystem()
        {
            if (!useInputSystem || inputActions == null)
            {
                return;
            }

            InputActionMap map = inputActions.FindActionMap(actionMapName);
            if (map == null)
            {
                Debug.LogWarning($"GridMovementController: ActionMap '{actionMapName}' no encontrado.");
                return;
            }

            moveAction = map.FindAction(moveActionName);
            if (moveAction == null)
            {
                Debug.LogWarning($"GridMovementController: Action '{moveActionName}' no encontrada en '{actionMapName}'.");
            }
            else
            {
                moveAction.started += OnMoveInputChanged;
                moveAction.performed += OnMoveInputChanged;
                moveAction.canceled += OnMoveInputChanged;
            }

            crabWalkAction = map.FindAction(crabWalkActionName);
        }

        private void OnMoveInputChanged(InputAction.CallbackContext ctx)
        {
            cachedMoveInput = ctx.ReadValue<Vector2>();
        }
#endif

        private void Start()
        {
            SnapToCurrentCell();

            if (cameraShake == null)
            {
                cameraShake = GetComponentInChildren<CameraShake>();
                if (cameraShake == null)
                {
                    Debug.LogWarning("No se encontró CameraShake component. El efecto de colisión con pared no funcionará.");
                }
            }
        }

        private void Update()
        {
            if (gridManager != null)
            {
                Vector2Int moveDelta = ReadMoveInput();

                if (moveDelta != Vector2Int.zero)
                {
                    heldInput = moveDelta;
                    if (!hasHeldInput)
                    {
                        hasHeldInput = true;
                        nextActionTime = Time.time;
                    }
                }
                else
                {
                    hasHeldInput = false;
                    heldInput = Vector2Int.zero;
                }

                if (hasHeldInput && !isMoving && !isRotating && Time.time >= nextActionTime)
                {
                    if (IsCrabWalkPressed())
                    {
                        ProcessMoveCrabWalk(heldInput);
                    }
                    else
                    {
                        ProcessMove(heldInput);
                    }
                    nextActionTime = Time.time + actionDelay;
                }
            }

            if (isMoving)
            {
                transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * moveSpeed);
                if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
                {
                    transform.position = targetPosition;
                    isMoving = false;
                }
            }

            if (isRotating)
            {
                transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
                if (Quaternion.Angle(transform.rotation, targetRotation) < 0.1f)
                {
                    transform.rotation = targetRotation;
                    isRotating = false;
                }
            }
        }

        public void SetGridManager(GridManager manager)
        {
            gridManager = manager;
        }

        public void SnapToCurrentCell()
        {
            if (gridManager == null)
            {
                return;
            }

            if (!gridManager.TryGetCellFromWorld(transform.position, out currentGridCell))
            {
                currentGridCell = gridManager.GetClosestCellFromWorld(transform.position);
            }

            targetPosition = gridManager.GetWorldFromCell(currentGridCell, transform.position.y);
            transform.position = targetPosition;
            targetRotation = transform.rotation;
        }

        private Vector2Int ReadMoveInput()
        {
            float h;
            float v;

            if (TryReadInputSystem(out Vector2 input))
            {
                h = input.x;
                v = input.y;
            }
            else
            {
                h = Input.GetAxisRaw("Horizontal");
                v = Input.GetAxisRaw("Vertical");
            }

            int x = 0;
            int y = 0;

            if (h > 0.1f)
            {
                x = 1;
            }
            else if (h < -0.1f)
            {
                x = -1;
            }

            if (v > 0.1f)
            {
                y = 1;
            }
            else if (v < -0.1f)
            {
                y = -1;
            }

            return new Vector2Int(x, y);
        }

        private void ProcessMove(Vector2Int rawInput)
        {
            if (rawInput.y < 0 && rawInput.x == 0)
            {
                Rotate(180f);
                return;
            }

            if (rawInput.y == 0 && rawInput.x != 0)
            {
                Rotate(rawInput.x > 0 ? 45f : -45f);
                return;
            }

            Vector2Int delta = GetRelativeDelta(rawInput, false);
            if (delta != Vector2Int.zero)
            {
                TryMove(delta, true);
            }
        }

        private void ProcessMoveCrabWalk(Vector2Int rawInput)
        {
            Vector2Int delta = GetRelativeDelta(rawInput, true);
            if (delta != Vector2Int.zero)
            {
                TryMove(delta, false);
            }
        }

        private Vector2Int GetRelativeDelta(Vector2Int rawInput, bool crabWalkMode)
        {
            Vector3 forward = transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f)
            {
                return Vector2Int.zero;
            }

            forward.Normalize();
            Vector3 right = new Vector3(forward.z, 0f, -forward.x);

            Vector3 worldDir;
            if (crabWalkMode)
            {
                worldDir = (right * rawInput.x) + (forward * rawInput.y);
            }
            else
            {
                worldDir = forward * rawInput.y;
                if (rawInput.y != 0)
                {
                    worldDir += right * rawInput.x;
                }
            }

            if (worldDir.sqrMagnitude < 0.0001f)
            {
                return Vector2Int.zero;
            }

            worldDir.Normalize();
            return new Vector2Int(Mathf.RoundToInt(worldDir.x), Mathf.RoundToInt(worldDir.z));
        }

        private void Rotate(float angle)
        {
            targetRotation = transform.rotation * Quaternion.Euler(0f, angle, 0f);
            isRotating = true;
        }

        private bool IsCrabWalkPressed()
        {
#if ENABLE_INPUT_SYSTEM
            if (useInputSystem && crabWalkAction != null)
            {
                return crabWalkAction.ReadValue<float>() > 0.5f;
            }
#endif
            return Input.GetKey(KeyCode.Space);
        }

        private bool TryReadInputSystem(out Vector2 input)
        {
            input = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
            if (useInputSystem && moveAction != null)
            {
                input = cachedMoveInput;
                return true;
            }
#endif

            return false;
        }

        private void TryMove(Vector2Int delta, bool allowRotate)
        {
            if (gridManager == null)
            {
                return;
            }

            bool isDiagonal = Mathf.Abs(delta.x) == 1 && Mathf.Abs(delta.y) == 1;
            bool isCardinal = (Mathf.Abs(delta.x) == 1 && delta.y == 0) || (Mathf.Abs(delta.y) == 1 && delta.x == 0);

            if (isDiagonal && !allowDiagonalMovement)
            {
                return;
            }

            if (isCardinal && !allowCardinalMovement)
            {
                return;
            }

            if (!gridManager.CanMove(currentGridCell, delta, out Vector2Int targetCell, allowDiagonalThroughBlockedSides))
            {
                if (cameraShake != null)
                {
                    cameraShake.Shake();
                }
                return;
            }

            currentGridCell = targetCell;
            targetPosition = gridManager.GetWorldFromCell(currentGridCell, transform.position.y);
            isMoving = true;

            if (allowRotate && rotateToMoveDirection)
            {
                Vector3 look = new Vector3(delta.x, 0f, delta.y);
                if (look.sqrMagnitude > 0.001f)
                {
                    targetRotation = Quaternion.LookRotation(look, Vector3.up);
                    isRotating = true;
                }
            }
        }

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying) return;

            // Dibujar cuadrícula actual
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(targetPosition + Vector3.up * 0.1f, new Vector3(0.35f, 0.2f, 0.35f));

            // Dibujar posición objetivo
            if (isMoving)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireCube(targetPosition + Vector3.up * 0.1f, new Vector3(0.5f, 0.2f, 0.5f));
            }
        }
    }
}
