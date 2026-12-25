using UnityEngine;
using UnityEditor;
namespace GridMovement.Editor
{
    /// <summary>
    /// Herramienta de editor para facilitar la creación del setup del sistema de movimiento
    /// </summary>
    public static class MovementSetupWizard
    {
        [MenuItem("GameObject/RDM/Create Grid Player", false, 0)]
        public static void CreateGridPlayer()
        {
            // Buscar el Input Actions asset
            string[] guids = AssetDatabase.FindAssets("DungeonInputActions t:InputActionAsset");
            Object inputActionsAsset = null;

            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                inputActionsAsset = AssetDatabase.LoadAssetAtPath<Object>(path);
            }

            // Crear el objeto Player
            GameObject player = new GameObject("Player");
            player.transform.position = Vector3.zero;

            // Agregar Collider
            CapsuleCollider collider = player.AddComponent<CapsuleCollider>();
            collider.center = new Vector3(0, 1, 0);
            collider.radius = 0.4f;
            collider.height = 2f;

            // Agregar GridMovementController
            GridMovementController controller = player.AddComponent<GridMovementController>();

            // Configurar valores por defecto con reflection
            SerializedObject so = new SerializedObject(controller);
            so.FindProperty("gridSize").floatValue = 2f;
            so.FindProperty("moveSpeed").floatValue = 5f;
            so.FindProperty("rotationSpeed").floatValue = 10f;
            so.FindProperty("raycastDistance").floatValue = 1.5f;
            so.FindProperty("shakeIntensity").floatValue = 0.1f;
            so.FindProperty("shakeDuration").floatValue = 0.2f;

            if (inputActionsAsset != null)
            {
                so.FindProperty("inputActions").objectReferenceValue = inputActionsAsset;
            }

            // Configurar Wall Layer
            int wallLayer = LayerMask.NameToLayer("Wall");
            if (wallLayer != -1)
            {
                so.FindProperty("wallLayer").intValue = 1 << wallLayer;
            }

            so.ApplyModifiedProperties();

            // Crear CameraHolder
            GameObject cameraHolder = new GameObject("FirstPersonCamera");
            cameraHolder.transform.SetParent(player.transform);
            cameraHolder.transform.localPosition = new Vector3(0, 1.6f, 0);

            // Agregar Camera
            Camera cam = cameraHolder.AddComponent<Camera>();

            // Agregar CameraShake
            CameraShake shake = cameraHolder.AddComponent<CameraShake>();

            // Agregar FirstPersonCamera
            FirstPersonCamera fpCam = cameraHolder.AddComponent<FirstPersonCamera>();
            SerializedObject fpso = new SerializedObject(fpCam);
            fpso.FindProperty("firstPersonCamera").objectReferenceValue = cam;
            fpso.FindProperty("playerLayer").stringValue = "Player";
            fpso.ApplyModifiedProperties();

            // Asignar CameraShake al controller
            so = new SerializedObject(controller);
            so.FindProperty("cameraShake").objectReferenceValue = shake;
            so.ApplyModifiedProperties();

            // Seleccionar el objeto creado
            Selection.activeGameObject = player;

            // Enfocar en Scene View
            SceneView.FrameLastActiveSceneView();

            Debug.Log("? Grid Player creado exitosamente. Verifica la configuración en el Inspector.");

            if (inputActionsAsset == null)
            {
                Debug.LogWarning("? No se encontró el archivo DungeonInputActions. Asígnalo manualmente en GridMovementController.");
            }

            if (wallLayer == -1)
            {
                Debug.LogWarning("? El Layer 'Wall' no existe. Créalo en Edit > Project Settings > Tags and Layers");
            }
        }

        [MenuItem("GameObject/RDM/Create Grid Wall", false, 1)]
        public static void CreateGridWall()
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Wall";
            wall.transform.localScale = new Vector3(2f, 3f, 0.2f);

            // Posicionar en la cuadrícula
            if (Selection.activeTransform != null)
            {
                wall.transform.position = SnapToGrid(Selection.activeTransform.position + Vector3.forward * 2f, 2f);
            }
            else
            {
                wall.transform.position = Vector3.zero;
            }

            // Configurar Layer
            int wallLayer = LayerMask.NameToLayer("Wall");
            if (wallLayer != -1)
            {
                wall.layer = wallLayer;
            }
            else
            {
                Debug.LogWarning("? El Layer 'Wall' no existe. Créalo en Edit > Project Settings > Tags and Layers");
            }

            // Agregar SnapToGrid helper
            SnapToGrid snapScript = wall.AddComponent<SnapToGrid>();
            SerializedObject so = new SerializedObject(snapScript);
            so.FindProperty("gridSize").floatValue = 2f;
            so.FindProperty("snapOnStart").boolValue = true;
            so.ApplyModifiedProperties();

            Selection.activeGameObject = wall;
            SceneView.FrameLastActiveSceneView();

            Debug.Log("? Wall creada. Usa el componente SnapToGrid para alinearla al grid.");
        }

        [MenuItem("GameObject/RDM/Create Grid Floor", false, 2)]
        public static void CreateGridFloor()
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Floor";
            floor.transform.localScale = Vector3.one;
            floor.transform.position = Vector3.zero;

            Selection.activeGameObject = floor;
            SceneView.FrameLastActiveSceneView();

            Debug.Log("? Floor creado.");
        }

        [MenuItem("GameObject/RDM/Create Grid Manager", false, 3)]
        public static void CreateGridManager()
        {
            // Verificar si ya existe
            GridManager existing = Object.FindObjectOfType<GridManager>();
            if (existing != null)
            {
                Debug.LogWarning("? Ya existe un GridManager en la escena.");
                Selection.activeGameObject = existing.gameObject;
                return;
            }

            GameObject manager = new GameObject("GridManager");
            GridManager gridManager = manager.AddComponent<GridManager>();

            SerializedObject so = new SerializedObject(gridManager);
            so.FindProperty("gridSize").floatValue = 2f;
            so.FindProperty("gridDimensions").vector2IntValue = new Vector2Int(20, 20);
            so.FindProperty("showGrid").boolValue = true;
            so.ApplyModifiedProperties();

            Selection.activeGameObject = manager;

            Debug.Log("? GridManager creado.");
        }

        private static Vector3 SnapToGrid(Vector3 position, float gridSize)
        {
            float x = Mathf.Round(position.x / gridSize) * gridSize;
            float z = Mathf.Round(position.z / gridSize) * gridSize;
            return new Vector3(x, position.y, z);
        }

        [MenuItem("RDM/Movement System/Setup Scene Layers")]
        public static void SetupLayers()
        {
            SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layersProp = tagManager.FindProperty("layers");

            bool hasPlayer = false;
            bool hasWall = false;

            // Verificar capas existentes
            for (int i = 0; i < layersProp.arraySize; i++)
            {
                SerializedProperty layerProp = layersProp.GetArrayElementAtIndex(i);
                string layerName = layerProp.stringValue;

                if (layerName == "Player") hasPlayer = true;
                if (layerName == "Wall") hasWall = true;
            }

            // Agregar capas faltantes
            if (!hasPlayer)
            {
                for (int i = 8; i < layersProp.arraySize; i++)
                {
                    SerializedProperty layerProp = layersProp.GetArrayElementAtIndex(i);
                    if (string.IsNullOrEmpty(layerProp.stringValue))
                    {
                        layerProp.stringValue = "Player";
                        Debug.Log("? Layer 'Player' creada en Layer " + i);
                        break;
                    }
                }
            }

            if (!hasWall)
            {
                for (int i = 8; i < layersProp.arraySize; i++)
                {
                    SerializedProperty layerProp = layersProp.GetArrayElementAtIndex(i);
                    if (string.IsNullOrEmpty(layerProp.stringValue))
                    {
                        layerProp.stringValue = "Wall";
                        Debug.Log("? Layer 'Wall' creada en Layer " + i);
                        break;
                    }
                }
            }

            tagManager.ApplyModifiedProperties();

            if (hasPlayer && hasWall)
            {
                Debug.Log("? Las capas Player y Wall ya existen.");
            }
        }

        [MenuItem("RDM/Movement System/Documentation")]
        public static void OpenDocumentation()
        {
            string[] guids = AssetDatabase.FindAssets("README t:TextAsset", new[] { "Assets/Movimiento" });

            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                Object readme = AssetDatabase.LoadAssetAtPath<Object>(path);
                Selection.activeObject = readme;
                EditorGUIUtility.PingObject(readme);
            }
            else
            {
                Debug.LogWarning("No se encontró el archivo README.md");
            }
        }
    }
}
