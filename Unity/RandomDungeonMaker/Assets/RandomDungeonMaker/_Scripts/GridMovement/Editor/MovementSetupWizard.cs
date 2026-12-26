using UnityEngine;
using UnityEditor;

namespace GridMovement.Editor
{
    /// <summary>
    /// Herramienta de editor para facilitar la creación del setup del sistema de movimiento
    /// </summary>
    public static class MovementSetupWizard
    {
        [MenuItem("Tools/GridMovement/Create Grid Player", false, 0)]
        public static void CreateGridPlayer()
        {
            GameObject player = new GameObject("Player");
            player.transform.position = Vector3.zero;

            CapsuleCollider collider = player.AddComponent<CapsuleCollider>();
            collider.center = new Vector3(0, 1, 0);
            collider.radius = 0.4f;
            collider.height = 2f;

            GridMovementController controller = player.AddComponent<GridMovementController>();

            SerializedObject so = new SerializedObject(controller);
            so.FindProperty("moveSpeed").floatValue = 15f;
            so.FindProperty("rotationSpeed").floatValue = 20f;
            so.FindProperty("shakeIntensity").floatValue = 0.1f;
            so.FindProperty("shakeDuration").floatValue = 0.2f;

            string[] inputAssetGuids = AssetDatabase.FindAssets("GridMovementInputActions t:InputActionAsset", new[] { "Assets/RandomDungeonMaker/_Scripts/GridMovement/_Input" });
            if (inputAssetGuids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(inputAssetGuids[0]);
                Object inputActionsAsset = AssetDatabase.LoadAssetAtPath<Object>(path);
                SerializedProperty useInputSystemProp = so.FindProperty("useInputSystem");
                if (useInputSystemProp != null)
                {
                    useInputSystemProp.boolValue = true;
                }

                SerializedProperty inputActionsProp = so.FindProperty("inputActions");
                if (inputActionsProp != null)
                {
                    inputActionsProp.objectReferenceValue = inputActionsAsset;
                }

                SerializedProperty crabWalkActionNameProp = so.FindProperty("crabWalkActionName");
                if (crabWalkActionNameProp != null)
                {
                    crabWalkActionNameProp.stringValue = "CrabWalk";
                }
            }

            so.ApplyModifiedProperties();

            GameObject cameraHolder = new GameObject("FirstPersonCamera");
            cameraHolder.transform.SetParent(player.transform);
            cameraHolder.transform.localPosition = new Vector3(0, 1.6f, 0);

            Camera cam = cameraHolder.AddComponent<Camera>();
            CameraShake shake = cameraHolder.AddComponent<CameraShake>();
            FirstPersonCamera fpCam = cameraHolder.AddComponent<FirstPersonCamera>();
            SerializedObject fpso = new SerializedObject(fpCam);
            fpso.FindProperty("firstPersonCamera").objectReferenceValue = cam;
            fpso.FindProperty("playerLayer").stringValue = "Player";
            fpso.ApplyModifiedProperties();

            so = new SerializedObject(controller);
            so.FindProperty("cameraShake").objectReferenceValue = shake;
            so.ApplyModifiedProperties();

            Selection.activeGameObject = player;
            SceneView.FrameLastActiveSceneView();
            Debug.Log("GridMovement: Player creado.");
        }

        [MenuItem("Tools/GridMovement/Create Grid Manager", false, 1)]
        public static void CreateGridManager()
        {
            GridManager existing = Object.FindObjectOfType<GridManager>();
            if (existing != null)
            {
                Debug.LogWarning("GridMovement: ya existe un GridManager en la escena.");
                Selection.activeGameObject = existing.gameObject;
                return;
            }

            GameObject manager = new GameObject("GridManager");
            GridManager gridManager = manager.AddComponent<GridManager>();

            SerializedObject so = new SerializedObject(gridManager);
            so.FindProperty("gridSize").floatValue = 2f;
            so.FindProperty("rebuildOnStart").boolValue = true;
            so.FindProperty("realtimeAutoRebuild").boolValue = true;
            so.FindProperty("showGrid").boolValue = true;
            int defaultLayer = LayerMask.NameToLayer("Default");
            if (defaultLayer != -1)
            {
                SerializedProperty wallLayerProp = so.FindProperty("wallLayer");
                if (wallLayerProp != null)
                {
                    wallLayerProp.intValue = 1 << defaultLayer;
                }
            }
            so.ApplyModifiedProperties();

            Selection.activeGameObject = manager;

            Debug.Log("GridMovement: GridManager creado.");
        }

        [MenuItem("Tools/GridMovement/Use Selected Object As Dungeon Root", false, 2)]
        public static void UseSelectedAsDungeonRoot()
        {
            GridManager manager = Object.FindObjectOfType<GridManager>();
            if (manager == null)
            {
                Debug.LogWarning("GridMovement: no existe GridManager en la escena.");
                return;
            }

            if (Selection.activeTransform == null)
            {
                Debug.LogWarning("GridMovement: selecciona un objeto raíz del dungeon.");
                return;
            }

            SerializedObject so = new SerializedObject(manager);
            so.FindProperty("dungeonRoot").objectReferenceValue = Selection.activeTransform;
            so.ApplyModifiedProperties();

            manager.SetDungeonRoot(Selection.activeTransform, true);
            Debug.Log("GridMovement: dungeon root asignado y grilla reconstruida.");
        }

        [MenuItem("Tools/GridMovement/Setup Scene Layers", false, 50)]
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
                        Debug.Log("GridMovement: Layer 'Player' creada en Layer " + i);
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
                        Debug.Log("GridMovement: Layer 'Wall' creada en Layer " + i);
                        break;
                    }
                }
            }

            tagManager.ApplyModifiedProperties();

            if (hasPlayer && hasWall)
            {
                Debug.Log("GridMovement: las capas Player y Wall ya existen.");
            }
        }

        [MenuItem("Tools/GridMovement/Documentation", false, 51)]
        public static void OpenDocumentation()
        {
            string[] guids = AssetDatabase.FindAssets("README t:TextAsset", new[] { "Assets/RandomDungeonMaker/_Scripts/GridMovement" });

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
