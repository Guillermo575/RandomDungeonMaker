using UnityEngine;

namespace GridMovement
{
    /// <summary>
    /// Componente para configurar la cámara en primera persona
    /// Oculta el modelo del jugador de la vista de la cámara
    /// </summary>
    public class FirstPersonCamera : MonoBehaviour
    {
        [Header("Camera Settings")]
        [SerializeField] private Camera firstPersonCamera;
        [SerializeField] private LayerMask cullingMask = ~0; // Todo excepto el jugador

        [Header("Player Model")]
        [SerializeField] private GameObject playerModel;
        [SerializeField] private string playerLayer = "Player";

        private void Start()
        {
            if (firstPersonCamera == null)
            {
                firstPersonCamera = GetComponent<Camera>();
            }

            if (firstPersonCamera == null)
            {
                Debug.LogError("No se encontró Camera component en FirstPersonCamera");
                return;
            }

            ConfigureCamera();
        }

        private void ConfigureCamera()
        {
            // Crear capa para el jugador si no existe
            int playerLayerIndex = LayerMask.NameToLayer(playerLayer);

            if (playerLayerIndex == -1)
            {
                Debug.LogWarning($"La capa '{playerLayer}' no existe. Por favor créala en el Layer Manager de Unity.");
                Debug.LogWarning("Ve a Edit > Project Settings > Tags and Layers y crea una capa llamada 'Player'");
                return;
            }

            // Configurar el modelo del jugador para usar la capa Player
            if (playerModel != null)
            {
                SetLayerRecursively(playerModel, playerLayerIndex);
            }

            // Configurar la máscara de culling de la cámara para NO ver la capa Player
            firstPersonCamera.cullingMask = cullingMask & ~(1 << playerLayerIndex);
        }

        private void SetLayerRecursively(GameObject obj, int layer)
        {
            obj.layer = layer;

            foreach (Transform child in obj.transform)
            {
                SetLayerRecursively(child.gameObject, layer);
            }
        }

        /// <summary>
        /// Permite cambiar el modelo del jugador en tiempo de ejecución
        /// </summary>
        public void SetPlayerModel(GameObject model)
        {
            playerModel = model;
            ConfigureCamera();
        }
    }
}
