using UnityEngine;
using UnityEngine.InputSystem;
namespace GridMovement
{
    /// <summary>
    /// Controlador principal del movimiento basado en cuadrículas para Dungeon Crawler
    /// </summary>
    public class GridMovementController : MonoBehaviour
    {
        [Header("Grid Settings")]
        [SerializeField] private float gridSize = 2f;
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float rotationSpeed = 10f;

        [Header("Input Settings")]
        [SerializeField] private float actionDelay = 0.25f;

        [Header("Wall Detection")]
        [SerializeField] private float raycastDistance = 1.5f;
        [SerializeField] private LayerMask wallLayer;

        [Header("Camera Shake")]
        [SerializeField] private CameraShake cameraShake;
        [SerializeField] private float shakeIntensity = 0.1f;
        [SerializeField] private float shakeDuration = 0.2f;

        [Header("Input")]
        [SerializeField] private InputActionAsset inputActions;

        private InputAction moveAction;
        private InputAction crabWalkAction;

        private Vector3 targetPosition;
        private Quaternion targetRotation;
        private bool isMoving = false;
        private bool isRotating = false;
        private bool isCrabWalking = false;

        private Vector2 currentInput;
        private Vector3 currentGridPosition;
        private float lastActionTime = 0f;

        private void Awake()
        {
            if (inputActions == null)
            {
                Debug.LogError("InputActionAsset no está asignado en GridMovementController");
                return;
            }

            var actionMap = inputActions.FindActionMap("Player");
            if (actionMap == null)
            {
                Debug.LogError("No se encontró el ActionMap 'Player' en el InputActionAsset");
                return;
            }

            moveAction = actionMap.FindAction("Move");
            crabWalkAction = actionMap.FindAction("CrabWalk");

            if (moveAction == null)
            {
                Debug.LogError("No se encontró la acción 'Move' en el ActionMap 'Player'");
            }

            if (crabWalkAction == null)
            {
                Debug.LogError("No se encontró la acción 'CrabWalk' en el ActionMap 'Player'");
            }
        }

        private void OnEnable()
        {
            if (moveAction != null)
            {
                moveAction.Enable();
            }

            if (crabWalkAction != null)
            {
                crabWalkAction.Enable();
            }
        }

        private void OnDisable()
        {
            if (moveAction != null)
            {
                moveAction.Disable();
            }

            if (crabWalkAction != null)
            {
                crabWalkAction.Disable();
            }
        }

        private void Start()
        {
            // Inicializar posición en la cuadrícula
            currentGridPosition = SnapToGrid(transform.position);
            targetPosition = currentGridPosition;
            targetRotation = transform.rotation;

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
            // Leer input continuo
            if (moveAction != null && moveAction.enabled)
            {
                currentInput = moveAction.ReadValue<Vector2>();
                isCrabWalking = crabWalkAction != null && crabWalkAction.ReadValue<float>() > 0.5f;

                // Procesar movimiento si hay input y ha pasado el delay
                if (currentInput.magnitude > 0.1f && Time.time >= lastActionTime + actionDelay)
                {
                    if (!isMoving && !isRotating)
                    {
                        ProcessMovement(currentInput);
                        lastActionTime = Time.time;
                    }
                }
            }

            // Interpolación suave del movimiento
            if (isMoving)
            {
                transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * moveSpeed);

                if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
                {
                    transform.position = targetPosition;
                    isMoving = false;
                }
            }

            // Interpolación suave de la rotación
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

        private void ProcessMovement(Vector2 input)
        {
            // Normalizar input para diagonales
            if (input.magnitude > 1f)
            {
                input.Normalize();
            }

            // Determinar si es movimiento lateral puro (izquierda/derecha sin Y)
            bool isLateralOnly = Mathf.Abs(input.x) > 0.1f && Mathf.Abs(input.y) < 0.1f;

            // Determinar si es movimiento hacia atrás puro
            bool isBackward = input.y < -0.1f && Mathf.Abs(input.x) < 0.1f;

            if (isCrabWalking)
            {
                // Movimiento cangrejo: moverse sin rotar
                HandleCrabWalkMovement(input);
            }
            else if (isLateralOnly)
            {
                // Rotar izquierda o derecha (45 grados)
                HandleRotation(input.x > 0 ? 45f : -45f);
            }
            else if (isBackward)
            {
                // Rotar 180 grados
                HandleRotation(180f);
            }
            else
            {
                // Movimiento hacia adelante (con posible rotación previa para diagonales)
                HandleForwardMovement(input);
            }
        }

        private void HandleCrabWalkMovement(Vector2 input)
        {
            // Calcular dirección de movimiento relativa a la vista actual
            Vector3 forward = transform.forward;
            Vector3 right = transform.right;

            // Proyectar en el plano XZ
            forward.y = 0;
            right.y = 0;
            forward.Normalize();
            right.Normalize();

            Vector3 moveDirection = (forward * input.y + right * input.x).normalized;

            if (moveDirection.magnitude > 0.1f)
            {
                TryMoveToDirection(moveDirection);
            }
        }

        private void HandleForwardMovement(Vector2 input)
        {
            // Calcular dirección de movimiento relativa a la rotación actual
            Vector3 forward = transform.forward;
            Vector3 right = transform.right;

            // Proyectar en el plano XZ
            forward.y = 0;
            right.y = 0;
            forward.Normalize();
            right.Normalize();

            // Calcular dirección de movimiento basada en input relativo a la cámara
            Vector3 moveDirection = (forward * input.y + right * input.x).normalized;

            if (moveDirection.magnitude > 0.1f)
            {
                // Calcular el ángulo objetivo basado en la dirección de movimiento
                float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;

                // Alinear a incrementos de 45 grados
                targetAngle = Mathf.Round(targetAngle / 45f) * 45f;

                // Obtener la rotación actual en Y
                float currentYRotation = transform.eulerAngles.y;

                // Calcular la diferencia de ángulo
                float angleDifference = Mathf.DeltaAngle(currentYRotation, targetAngle);

                // Si la diferencia es significativa, rotar primero
                if (Mathf.Abs(angleDifference) > 5f)
                {
                    targetRotation = Quaternion.Euler(0, targetAngle, 0);
                    isRotating = true;
                    return;
                }

                // Si ya está alineado, moverse en esa dirección
                TryMoveToDirection(moveDirection);
            }
        }

        private void HandleRotation(float angle)
        {
            targetRotation = transform.rotation * Quaternion.Euler(0, angle, 0);
            isRotating = true;
        }

        private void TryMoveToDirection(Vector3 direction)
        {
            // Calcular posición objetivo
            Vector3 intendedPosition = currentGridPosition + direction * gridSize;
            Vector3 snappedPosition = SnapToGrid(intendedPosition);

            // Verificar colisión con pared usando raycast
            Vector3 rayOrigin = currentGridPosition + Vector3.up * 0.5f; // Raycast desde el centro del jugador
            Vector3 rayDirection = (snappedPosition - currentGridPosition).normalized;

            if (Physics.Raycast(rayOrigin, rayDirection, out RaycastHit hit, raycastDistance, wallLayer))
            {
                // Hay una pared, activar shake de cámara
                if (cameraShake != null)
                {
                    cameraShake.Shake(shakeIntensity, shakeDuration);
                }
                Debug.Log("Colisión con pared detectada");
                return;
            }

            // No hay pared, moverse
            targetPosition = snappedPosition;
            currentGridPosition = snappedPosition;
            isMoving = true;
        }

        private Vector3 SnapToGrid(Vector3 position)
        {
            float x = Mathf.Round(position.x / gridSize) * gridSize;
            float z = Mathf.Round(position.z / gridSize) * gridSize;
            return new Vector3(x, position.y, z);
        }

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying) return;

            // Dibujar cuadrícula actual
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(currentGridPosition + Vector3.up * 0.1f, new Vector3(gridSize, 0.2f, gridSize));

            // Dibujar posición objetivo
            if (isMoving)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireCube(targetPosition + Vector3.up * 0.1f, new Vector3(gridSize, 0.2f, gridSize));
            }

            // Dibujar raycast de detección de paredes
            Gizmos.color = Color.red;
            Vector3 rayOrigin = currentGridPosition + Vector3.up * 0.5f;
            Gizmos.DrawRay(rayOrigin, transform.forward * raycastDistance);
        }
    }
}
