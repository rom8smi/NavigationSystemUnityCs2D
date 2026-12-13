using System;
using System.Collections.Generic;
using DelaunatorSharp;
using GenericCode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace TriangulationNavigation
{
    public class MainComponent : MonoBehaviour
    {
        const int SCENE_BUTTONS_COUNT = 14;
        const int MENU_BUTTON_COUNT = 20;
        const int SLIDER_AFTER_BUTTON_INDEX = 14;
        const int GAME_SPEED_MIN_STEP = 0;
        const int GAME_SPEED_MAX_STEP = 14;
        const int GAME_SPEED_DEFAULT_STEP = 7;
        const float GAME_SPEED_MIN_VALUE = 0.1f;
        const int BUTTON_PAUSE_TOGGLE = -10;
        const int BUTTON_PATHS_TOGGLE = -11;
        const int BUTTON_CONTROL_MODE_TOGGLE = -12;
        const int BUTTON_NAVMESH_TOGGLE = -13;

        NavigationSystem navigationSystem;
        NavigationTestsSystem navigationTestsSystem;

        Camera mainCamera;
        GameObject groundPlaneObject;
        GameObject manualTargetObject;

        Mesh capsuleMesh;
        Mesh boxMesh;
        Mesh xzQuadMesh;

        Mesh navMeshWalkableEdgesMesh;
        Mesh navMeshUnwalkableEdgesMesh;
        Mesh selectionMarksMesh;
        Mesh pathLinesMesh;
        Mesh pathWaypointsMesh;

        Material groundMaterial;
        Material walkableEdgesMaterial;
        Material unwalkableEdgesMaterial;
        Material selectionMarksMaterial;
        Material pathLinesMaterial;
        Material pathWaypointsMaterial;
        Material manualTargetMaterial;
        Material defaultObstacleMaterial;

        Dictionary<int, Material> colorInstancedMaterials;
        Dictionary<int, List<Matrix4x4>> agentBatchesByColorKey;
        List<int> activeColorKeys;
        Matrix4x4[] instancedMatrixBuffer;
        List<Material> createdMaterials;

        readonly List<Vector3> tempVertices = new List<Vector3>();
        readonly List<int> tempTriangles = new List<int>();
        readonly List<Vector3> tempNormals = new List<Vector3>();
        readonly List<int> tempTargetIndices = new List<int>();
        readonly List<int> tempPathAgentIndices = new List<int>();

        float defaultOrthographicSize;
        float minOrthographicSize;
        float maxOrthographicSize;
        float panDragThresholdPx;
        bool isMiddlePanning;
        bool isRightPanning;
        bool middleStartedOverUI;
        bool rightStartedOverUI;
        bool rmbDraggedThisPress;
        Vector3 middleDragStartScreen;
        Vector3 rightDragStartScreen;
        Vector3 lastPanScreen;

        readonly List<int> selectedAgents = new List<int>();
        bool isSelecting;
        bool isBoxSelecting;
        Vector3 selectDragStartScreen;
        bool isPaused;
        bool controlSelectedAgents;
        bool showPaths;
        bool showNavMesh;
        int gameSpeedStep;
        float gameSpeed;
        bool hasManualTarget;
        Float2 manualTargetPosition;
        float manualControlSpeed;

        Canvas uiCanvas;
        RectTransform selectionRectTransform;
        Image selectionRectImage;
        Text fpsText;
        float fpsTimeAccumulator;
        int fpsFrameCount;
        int lastScreenWidth;
        int lastScreenHeight;

        readonly List<RectTransform> buttonRectTransforms = new List<RectTransform>();
        readonly List<Image> buttonImages = new List<Image>();
        readonly List<Text> buttonTexts = new List<Text>();
        readonly List<int> buttonSceneIds = new List<int>();
        readonly List<string> buttonDefaultNames = new List<string>();
        RectTransform speedSliderPanelRect;
        RectTransform speedSliderTrackBgRect;
        RectTransform speedSliderFillAreaRect;
        RectTransform speedSliderHandleAreaRect;
        RectTransform speedSliderHandleRect;
        Text speedSliderLabel;
        Slider gameSpeedSlider;
        Texture2D circleKnobTexture;
        Sprite circleKnobSprite;
        int lastHighlightedSceneIndex;
        bool lastHighlightedPaused;
        bool lastHighlightedControlAgents;
        bool lastHighlightedShowPaths;
        bool lastHighlightedShowNavMesh;
        bool highlightsInitialized;

        void Awake()
        {
            GenericCode.Debug.logCallback = UnityEngine.Debug.Log;
            GenericCode.Debug.Clear();

            defaultOrthographicSize = 50.0f;
            minOrthographicSize = 5.0f;
            maxOrthographicSize = 150.0f;
            panDragThresholdPx = 6.0f;
            manualControlSpeed = 10.0f;
            controlSelectedAgents = false;
            showNavMesh = true;
            gameSpeedStep = GAME_SPEED_DEFAULT_STEP;
            gameSpeed = ComputeGameSpeedFromStep(gameSpeedStep);
            lastHighlightedSceneIndex = -1;
            lastHighlightedPaused = false;
            lastHighlightedControlAgents = false;
            lastHighlightedShowPaths = false;
            lastHighlightedShowNavMesh = true;
            highlightsInitialized = false;

            colorInstancedMaterials = new Dictionary<int, Material>();
            agentBatchesByColorKey = new Dictionary<int, List<Matrix4x4>>();
            activeColorKeys = new List<int>();
            instancedMatrixBuffer = new Matrix4x4[1023];
            createdMaterials = new List<Material>();

            SetupCameraAndLight();
            SetupMeshesAndMaterials();
            SetupNavigation();
            SetupUI();
            LoadScene(NavigationTestsSceneIndices.BLOCKED_DESTINATION);
        }

        void OnDestroy()
        {
            if (groundPlaneObject != null)
            {
                Destroy(groundPlaneObject);
            }
            if (manualTargetObject != null)
            {
                Destroy(manualTargetObject);
            }
            DestroyMeshIfAlive(ref xzQuadMesh);
            DestroyMeshIfAlive(ref navMeshWalkableEdgesMesh);
            DestroyMeshIfAlive(ref navMeshUnwalkableEdgesMesh);
            DestroyMeshIfAlive(ref selectionMarksMesh);
            DestroyMeshIfAlive(ref pathLinesMesh);
            DestroyMeshIfAlive(ref pathWaypointsMesh);

            if (circleKnobSprite != null)
            {
                Destroy(circleKnobSprite);
                circleKnobSprite = null;
            }
            if (circleKnobTexture != null)
            {
                Destroy(circleKnobTexture);
                circleKnobTexture = null;
            }

            int matCount = createdMaterials.Count;
            for (int i = 0; i < matCount; i++)
            {
                if (createdMaterials[i] != null)
                {
                    Destroy(createdMaterials[i]);
                }
            }
            createdMaterials.Clear();
        }

        void DestroyMeshIfAlive(ref Mesh mesh)
        {
            if (mesh != null)
            {
                Destroy(mesh);
                mesh = null;
            }
        }

        void SetupCameraAndLight()
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                GameObject cameraGo = new GameObject("Main Camera");
                cameraGo.tag = "MainCamera";
                mainCamera = cameraGo.AddComponent<Camera>();
                cameraGo.AddComponent<AudioListener>();
            }

            mainCamera.orthographic = true;
            mainCamera.orthographicSize = defaultOrthographicSize;
            mainCamera.nearClipPlane = 0.05f;
            mainCamera.farClipPlane = 10000.0f;
            mainCamera.transform.position = new Vector3(0.0f, 100.0f, 0.0f);
            mainCamera.transform.rotation = Quaternion.Euler(90.0f, 0.0f, 0.0f);

            Light dirLight = FindAnyObjectByType<Light>();
            if (dirLight == null)
            {
                GameObject lightGo = new GameObject("Directional Light");
                dirLight = lightGo.AddComponent<Light>();
            }
            dirLight.type = LightType.Directional;
            dirLight.shadows = LightShadows.None;
            dirLight.intensity = 1.0f;
            dirLight.color = Color.white;
            dirLight.transform.position = new Vector3(-100.0f, 3.0f, 0.0f);
            dirLight.transform.rotation = Quaternion.Euler(45.0f, 0.0f, 0.0f);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.45f, 0.45f, 1.0f);
        }

        void SetupMeshesAndMaterials()
        {
            GameObject tempCapsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsuleMesh = tempCapsule.GetComponent<MeshFilter>().sharedMesh;
            DestroyImmediate(tempCapsule);

            GameObject tempCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            boxMesh = tempCube.GetComponent<MeshFilter>().sharedMesh;
            DestroyImmediate(tempCube);

            xzQuadMesh = CreateXzUnitQuadMesh();

            navMeshWalkableEdgesMesh = CreateDynamicMesh("NavMeshWalkableEdgesMesh");
            navMeshUnwalkableEdgesMesh = CreateDynamicMesh("NavMeshUnwalkableEdgesMesh");
            selectionMarksMesh = CreateDynamicMesh("SelectionMarksMesh");
            pathLinesMesh = CreateDynamicMesh("PathLinesMesh");
            pathWaypointsMesh = CreateDynamicMesh("PathWaypointsMesh");

            groundMaterial = CreateLitMaterial(new Color(0.5f, 0.6f, 0.2f, 1.0f), false);
            walkableEdgesMaterial = CreateUnlitMaterial(new Color(0.0f, 0.4f, 0.8f, 1.0f));
            unwalkableEdgesMaterial = CreateUnlitMaterial(new Color(0.8f, 0.4f, 0.0f, 1.0f));
            selectionMarksMaterial = CreateUnlitMaterial(new Color(1.0f, 0.95f, 0.1f, 1.0f));
            pathLinesMaterial = CreateUnlitMaterial(new Color(0.05f, 0.05f, 0.05f, 1.0f));
            pathWaypointsMaterial = CreateUnlitMaterial(new Color(0.95f, 0.15f, 0.15f, 1.0f));
            manualTargetMaterial = CreateUnlitMaterial(new Color(1.0f, 0.1f, 0.8f, 1.0f));
            defaultObstacleMaterial = GetOrCreateInstancedMaterial(new Float3Data(0.53f, 0.42f, 0.235f));

            groundPlaneObject = new GameObject("GroundPlane");
            MeshFilter groundFilter = groundPlaneObject.AddComponent<MeshFilter>();
            groundFilter.sharedMesh = xzQuadMesh;
            MeshRenderer groundRenderer = groundPlaneObject.AddComponent<MeshRenderer>();
            groundRenderer.sharedMaterial = groundMaterial;
            groundRenderer.shadowCastingMode = ShadowCastingMode.Off;
            groundRenderer.receiveShadows = false;
            groundPlaneObject.transform.position = Vector3.zero;
            groundPlaneObject.transform.localScale = new Vector3(100.0f, 1.0f, 100.0f);

            manualTargetObject = new GameObject("ManualTarget");
            MeshFilter targetFilter = manualTargetObject.AddComponent<MeshFilter>();
            targetFilter.sharedMesh = capsuleMesh;
            MeshRenderer targetRenderer = manualTargetObject.AddComponent<MeshRenderer>();
            targetRenderer.sharedMaterial = manualTargetMaterial;
            targetRenderer.shadowCastingMode = ShadowCastingMode.Off;
            targetRenderer.receiveShadows = false;
            manualTargetObject.transform.localScale = new Vector3(1.2f, 1.0f, 1.2f);
            manualTargetObject.SetActive(false);
        }

        Mesh CreateDynamicMesh(string meshName)
        {
            Mesh mesh = new Mesh();
            mesh.name = meshName;
            mesh.indexFormat = IndexFormat.UInt32;
            mesh.MarkDynamic();
            return mesh;
        }

        Mesh CreateXzUnitQuadMesh()
        {
            Mesh mesh = new Mesh();
            mesh.name = "XzUnitQuad";
            mesh.vertices = new Vector3[]
            {
                new Vector3(-0.5f, 0.0f, -0.5f),
                new Vector3(-0.5f, 0.0f, 0.5f),
                new Vector3(0.5f, 0.0f, 0.5f),
                new Vector3(0.5f, 0.0f, -0.5f)
            };
            mesh.triangles = new int[] { 0, 1, 2, 0, 2, 3 };
            mesh.normals = new Vector3[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            return mesh;
        }

        Material CreateLitMaterial(Color color, bool instanced)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }
            Material mat = new Material(shader);
            mat.color = color;
            mat.enableInstancing = instanced;
            mat.SetFloat("_Glossiness", 0.0f);
            mat.SetFloat("_Metallic", 0.0f);
            mat.SetFloat("_SpecularHighlights", 0.0f);
            mat.SetFloat("_GlossyReflections", 0.0f);
            mat.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            mat.EnableKeyword("_GLOSSYREFLECTIONS_OFF");
            createdMaterials.Add(mat);
            return mat;
        }

        Material CreateUnlitMaterial(Color color)
        {
            Shader shader = Shader.Find("Unlit/Color");
            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }
            Material mat = new Material(shader);
            mat.color = color;
            createdMaterials.Add(mat);
            return mat;
        }

        Material GetOrCreateInstancedMaterial(Float3Data color)
        {
            int r = MathUtils.Clamp(MathUtils.RoundToInt(color.x * 255.0f), 0, 255);
            int g = MathUtils.Clamp(MathUtils.RoundToInt(color.y * 255.0f), 0, 255);
            int b = MathUtils.Clamp(MathUtils.RoundToInt(color.z * 255.0f), 0, 255);
            int key = (r << 16) | (g << 8) | b;

            Material existing;
            if (colorInstancedMaterials.TryGetValue(key, out existing))
            {
                return existing;
            }

            Material mat = CreateLitMaterial(new Color(color.x, color.y, color.z, 1.0f), true);
            colorInstancedMaterials[key] = mat;
            return mat;
        }

        int GetColorKey(Float3Data color)
        {
            int r = MathUtils.Clamp(MathUtils.RoundToInt(color.x * 255.0f), 0, 255);
            int g = MathUtils.Clamp(MathUtils.RoundToInt(color.y * 255.0f), 0, 255);
            int b = MathUtils.Clamp(MathUtils.RoundToInt(color.z * 255.0f), 0, 255);
            return (r << 16) | (g << 8) | b;
        }

        void SetupNavigation()
        {
            List<AgentType> agentTypes = new List<AgentType>
            {
                new AgentType { radius = 0.5f, isStatic = false, speed = 5.0f, softLocalAvoidance = false },
                new AgentType { radius = 0.7f, isStatic = false, speed = 5.0f, softLocalAvoidance = false },
                new AgentType { radius = 0.6f, isStatic = false, speed = 5.0f, softLocalAvoidance = false },
                new AgentType { radius = 2.0f, isStatic = true, speed = 0.0f, softLocalAvoidance = false }
            };

            navigationSystem = new NavigationSystem();
            navigationSystem.Ready(agentTypes, false);

            navigationTestsSystem = new NavigationTestsSystem();
            navigationTestsSystem.Ready();
            navigationTestsSystem.runNavigationTests = true;
        }

        void SetupUI()
        {
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                GameObject esGo = new GameObject("EventSystem");
                esGo.AddComponent<EventSystem>();
                esGo.AddComponent<StandaloneInputModule>();
            }

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null)
            {
                uiFont = Font.CreateDynamicFontFromOSFont("Arial", 16);
            }

            GameObject canvasGo = new GameObject("MainCanvas");
            uiCanvas = canvasGo.AddComponent<Canvas>();
            uiCanvas.renderMode = RenderMode.ScreenSpaceCamera;
            uiCanvas.worldCamera = mainCamera;
            uiCanvas.planeDistance = 1.0f;
            uiCanvas.sortingOrder = 10;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1.0f;
            canvasGo.AddComponent<GraphicRaycaster>();

            // FPS Counter (top-left)
            GameObject fpsGo = new GameObject("FpsCounter");
            fpsGo.transform.SetParent(canvasGo.transform, false);
            RectTransform fpsRect = fpsGo.AddComponent<RectTransform>();
            fpsRect.anchorMin = new Vector2(0.0f, 1.0f);
            fpsRect.anchorMax = new Vector2(0.0f, 1.0f);
            fpsRect.pivot = new Vector2(0.0f, 1.0f);
            fpsRect.anchoredPosition = new Vector2(8.0f, -8.0f);
            fpsRect.sizeDelta = new Vector2(160.0f, 50.0f);
            fpsText = fpsGo.AddComponent<Text>();
            fpsText.font = uiFont;
            fpsText.fontSize = 28;
            fpsText.color = Color.white;
            fpsText.alignment = TextAnchor.UpperLeft;
            fpsText.raycastTarget = false;
            fpsText.text = "0 FPS";

            // Translucent selection box
            GameObject selBoxGo = new GameObject("SelectionBox");
            selBoxGo.transform.SetParent(canvasGo.transform, false);
            selectionRectTransform = selBoxGo.AddComponent<RectTransform>();
            selectionRectTransform.anchorMin = Vector2.zero;
            selectionRectTransform.anchorMax = Vector2.zero;
            selectionRectTransform.pivot = Vector2.zero;
            selectionRectImage = selBoxGo.AddComponent<Image>();
            selectionRectImage.color = new Color(1.0f, 1.0f, 1.0f, 0.35f);
            selectionRectImage.raycastTarget = false;
            selBoxGo.SetActive(false);

            AddMenuButtonDefinition("BlockedDestination", NavigationTestsSceneIndices.BLOCKED_DESTINATION);
            AddMenuButtonDefinition("BlockedDestinationWithBridge", NavigationTestsSceneIndices.BLOCKED_DESTINATION_WITH_BRIDGE);
            AddMenuButtonDefinition("CentralPassage", NavigationTestsSceneIndices.CENTRAL_PASSAGE);
            AddMenuButtonDefinition("ChainedObstacles", NavigationTestsSceneIndices.CHAINED_OBSTACLES);
            AddMenuButtonDefinition("Circles", NavigationTestsSceneIndices.CIRCLES);
            AddMenuButtonDefinition("RectangleSpawners", NavigationTestsSceneIndices.RECTANGLE_SPAWNERS);
            AddMenuButtonDefinition("RectangleSpawnersCircleObstacles", NavigationTestsSceneIndices.RECTANGLE_SPAWNERS_CIRCLE_OBSTACLES);
            AddMenuButtonDefinition("RectangleSpawnersWithObstacles", NavigationTestsSceneIndices.RECTANGLE_SPAWNERS_WITH_OBSTACLES);
            AddMenuButtonDefinition("RandomDynamicObstacles", NavigationTestsSceneIndices.RANDOM_DYNAMIC_OBSTACLES);
            AddMenuButtonDefinition("RandomObstacles", NavigationTestsSceneIndices.RANDOM_OBSTACLES);
            AddMenuButtonDefinition("RandomRotatedObstacles", NavigationTestsSceneIndices.RANDOM_ROTATED_OBSTACLES);
            AddMenuButtonDefinition("Spiral", NavigationTestsSceneIndices.SPIRAL);
            AddMenuButtonDefinition("ManualAgentController", NavigationTestsSceneIndices.MANUAL_AGENT_CONTROLLER);
            AddMenuButtonDefinition("PathsRendering", NavigationTestsSceneIndices.PATHS_RENDERING);
            AddMenuButtonDefinition("Pause", BUTTON_PAUSE_TOGGLE);
            AddMenuButtonDefinition("Control: Camera", BUTTON_CONTROL_MODE_TOGGLE);
            AddMenuButtonDefinition("Show Paths", BUTTON_PATHS_TOGGLE);
            AddMenuButtonDefinition("Hide NavMesh", BUTTON_NAVMESH_TOGGLE);
            AddMenuButtonDefinition("FileSave", NavigationTestsSceneIndices.FILE_SAVE);
            AddMenuButtonDefinition("FileLoad", NavigationTestsSceneIndices.FILE_LOAD);

            int buttonCount = buttonSceneIds.Count;
            for (int i = 0; i < buttonCount; i++)
            {
                GameObject btnGo = new GameObject("MenuButton_" + buttonDefaultNames[i]);
                btnGo.transform.SetParent(canvasGo.transform, false);

                RectTransform rect = btnGo.AddComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.0f, 1.0f);
                rect.anchorMax = new Vector2(0.0f, 1.0f);
                rect.pivot = new Vector2(0.0f, 1.0f);

                Image img = btnGo.AddComponent<Image>();
                img.color = new Color(0.8f, 0.8f, 0.8f, 1.0f);

                Button btn = btnGo.AddComponent<Button>();
                btn.targetGraphic = img;

                int capturedId = buttonSceneIds[i];
                btn.onClick.AddListener(delegate { HandleMenuButtonClick(capturedId); });

                GameObject textGo = new GameObject("Text");
                textGo.transform.SetParent(btnGo.transform, false);
                RectTransform textRect = textGo.AddComponent<RectTransform>();
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.offsetMin = Vector2.zero;
                textRect.offsetMax = Vector2.zero;

                Text txt = textGo.AddComponent<Text>();
                txt.font = uiFont;
                txt.color = Color.black;
                txt.alignment = TextAnchor.MiddleCenter;
                txt.raycastTarget = false;
                txt.text = buttonDefaultNames[i];

                buttonRectTransforms.Add(rect);
                buttonImages.Add(img);
                buttonTexts.Add(txt);
            }

            CreateGameSpeedSliderUI(canvasGo.transform, uiFont);

            UpdateMenuLayout();
        }

        void CreateGameSpeedSliderUI(Transform parent, Font uiFont)
        {
            GameObject panelGo = new GameObject("GameSpeedSliderPanel");
            panelGo.transform.SetParent(parent, false);
            speedSliderPanelRect = panelGo.AddComponent<RectTransform>();
            speedSliderPanelRect.anchorMin = new Vector2(0.0f, 1.0f);
            speedSliderPanelRect.anchorMax = new Vector2(0.0f, 1.0f);
            speedSliderPanelRect.pivot = new Vector2(0.0f, 1.0f);

            Image panelBg = panelGo.AddComponent<Image>();
            panelBg.color = new Color(0.8f, 0.8f, 0.8f, 1.0f);

            GameObject labelGo = new GameObject("SpeedLabel");
            labelGo.transform.SetParent(panelGo.transform, false);
            RectTransform labelRect = labelGo.AddComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0.0f, 0.5f);
            labelRect.anchorMax = new Vector2(1.0f, 1.0f);
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            speedSliderLabel = labelGo.AddComponent<Text>();
            speedSliderLabel.font = uiFont;
            speedSliderLabel.color = Color.black;
            speedSliderLabel.alignment = TextAnchor.MiddleCenter;
            speedSliderLabel.raycastTarget = false;
            speedSliderLabel.text = FormatGameSpeedLabel(gameSpeedStep, gameSpeed);

            GameObject sliderGo = new GameObject("SpeedSlider");
            sliderGo.transform.SetParent(panelGo.transform, false);
            RectTransform sliderRect = sliderGo.AddComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0.06f, 0.0f);
            sliderRect.anchorMax = new Vector2(0.94f, 0.5f);
            sliderRect.offsetMin = Vector2.zero;
            sliderRect.offsetMax = Vector2.zero;

            GameObject trackBgGo = new GameObject("Background");
            trackBgGo.transform.SetParent(sliderGo.transform, false);
            speedSliderTrackBgRect = trackBgGo.AddComponent<RectTransform>();
            speedSliderTrackBgRect.anchorMin = new Vector2(0.0f, 0.5f);
            speedSliderTrackBgRect.anchorMax = new Vector2(1.0f, 0.5f);
            speedSliderTrackBgRect.pivot = new Vector2(0.5f, 0.5f);
            speedSliderTrackBgRect.anchoredPosition = Vector2.zero;
            speedSliderTrackBgRect.sizeDelta = new Vector2(0.0f, 4.0f);
            Image trackBgImg = trackBgGo.AddComponent<Image>();
            trackBgImg.color = new Color(0.45f, 0.45f, 0.45f, 1.0f);

            GameObject fillAreaGo = new GameObject("Fill Area");
            fillAreaGo.transform.SetParent(sliderGo.transform, false);
            speedSliderFillAreaRect = fillAreaGo.AddComponent<RectTransform>();
            speedSliderFillAreaRect.anchorMin = new Vector2(0.0f, 0.5f);
            speedSliderFillAreaRect.anchorMax = new Vector2(1.0f, 0.5f);
            speedSliderFillAreaRect.pivot = new Vector2(0.5f, 0.5f);
            speedSliderFillAreaRect.anchoredPosition = Vector2.zero;
            speedSliderFillAreaRect.sizeDelta = new Vector2(0.0f, 4.0f);

            GameObject fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(fillAreaGo.transform, false);
            RectTransform fillRect = fillGo.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(0.0f, 1.0f);
            fillRect.sizeDelta = Vector2.zero;
            Image fillImg = fillGo.AddComponent<Image>();
            fillImg.color = new Color(0.35f, 0.62f, 0.92f, 1.0f);

            GameObject handleAreaGo = new GameObject("Handle Slide Area");
            handleAreaGo.transform.SetParent(sliderGo.transform, false);
            speedSliderHandleAreaRect = handleAreaGo.AddComponent<RectTransform>();
            speedSliderHandleAreaRect.anchorMin = new Vector2(0.0f, 0.5f);
            speedSliderHandleAreaRect.anchorMax = new Vector2(1.0f, 0.5f);
            speedSliderHandleAreaRect.pivot = new Vector2(0.5f, 0.5f);
            speedSliderHandleAreaRect.anchoredPosition = Vector2.zero;
            speedSliderHandleAreaRect.sizeDelta = new Vector2(0.0f, 12.0f);

            GameObject handleGo = new GameObject("Handle");
            handleGo.transform.SetParent(handleAreaGo.transform, false);
            speedSliderHandleRect = handleGo.AddComponent<RectTransform>();
            speedSliderHandleRect.anchorMin = new Vector2(0.5f, 0.5f);
            speedSliderHandleRect.anchorMax = new Vector2(0.5f, 0.5f);
            speedSliderHandleRect.pivot = new Vector2(0.5f, 0.5f);
            speedSliderHandleRect.anchoredPosition = Vector2.zero;
            speedSliderHandleRect.sizeDelta = new Vector2(12.0f, 0.0f);
            Image handleImg = handleGo.AddComponent<Image>();
            circleKnobSprite = CreateCircleSprite(64);
            handleImg.sprite = circleKnobSprite;
            handleImg.preserveAspect = true;
            handleImg.color = new Color(0.2f, 0.35f, 0.55f, 1.0f);

            gameSpeedSlider = sliderGo.AddComponent<Slider>();
            gameSpeedSlider.fillRect = fillRect;
            gameSpeedSlider.handleRect = speedSliderHandleRect;
            gameSpeedSlider.targetGraphic = handleImg;
            gameSpeedSlider.direction = Slider.Direction.LeftToRight;
            gameSpeedSlider.minValue = GAME_SPEED_MIN_STEP;
            gameSpeedSlider.maxValue = GAME_SPEED_MAX_STEP;
            gameSpeedSlider.wholeNumbers = true;
            gameSpeedSlider.SetValueWithoutNotify(gameSpeedStep);
            gameSpeedSlider.onValueChanged.AddListener(delegate(float val)
            {
                SetGameSpeedStep(MathUtils.RoundToInt(val));
            });
        }

        Sprite CreateCircleSprite(int resolution)
        {
            circleKnobTexture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
            circleKnobTexture.wrapMode = TextureWrapMode.Clamp;
            circleKnobTexture.filterMode = FilterMode.Bilinear;

            Color[] pixels = new Color[resolution * resolution];
            float center = 0.5f * (resolution - 1);
            float radius = 0.5f * resolution - 1.5f;

            for (int y = 0; y < resolution; y++)
            {
                float dy = y - center;
                for (int x = 0; x < resolution; x++)
                {
                    float dx = x - center;
                    float dist = MathUtils.Sqrt(dx * dx + dy * dy);
                    float alpha = MathUtils.Clamp01((radius - dist) / 1.5f + 0.5f);
                    pixels[y * resolution + x] = new Color(1.0f, 1.0f, 1.0f, alpha);
                }
            }

            circleKnobTexture.SetPixels(pixels);
            circleKnobTexture.Apply(false, true);

            return Sprite.Create(
                circleKnobTexture,
                new Rect(0.0f, 0.0f, resolution, resolution),
                new Vector2(0.5f, 0.5f));
        }

        static float ComputeGameSpeedFromStep(int step)
        {
            float[] speeds = new float[]
            {
                0.1f, 0.15f, 0.2f, 0.25f, 0.35f, 0.5f, 0.75f,
                1.0f,
                1.5f, 2.0f, 3.0f, 4.0f, 5.0f, 7.5f, 10.0f
            };
            int clamped = MathUtils.Clamp(step, GAME_SPEED_MIN_STEP, GAME_SPEED_MAX_STEP);
            return speeds[clamped];
        }

        static string FormatGameSpeedLabel(int step, float speed)
        {
            string[] labels = new string[]
            {
                "Speed: 0.1x",
                "Speed: 0.15x",
                "Speed: 0.2x",
                "Speed: 0.25x",
                "Speed: 0.35x",
                "Speed: 0.5x",
                "Speed: 0.75x",
                "Speed: 1.0x",
                "Speed: 1.5x",
                "Speed: 2.0x",
                "Speed: 3.0x",
                "Speed: 4.0x",
                "Speed: 5.0x",
                "Speed: 7.5x",
                "Speed: 10.0x"
            };
            int clamped = MathUtils.Clamp(step, GAME_SPEED_MIN_STEP, GAME_SPEED_MAX_STEP);
            return labels[clamped];
        }

        void SetGameSpeedStep(int step)
        {
            int clamped = MathUtils.Clamp(step, GAME_SPEED_MIN_STEP, GAME_SPEED_MAX_STEP);
            gameSpeedStep = clamped;
            gameSpeed = ComputeGameSpeedFromStep(clamped);
            if (speedSliderLabel != null)
            {
                speedSliderLabel.text = FormatGameSpeedLabel(gameSpeedStep, gameSpeed);
            }
            if (gameSpeedSlider != null && MathUtils.RoundToInt(gameSpeedSlider.value) != gameSpeedStep)
            {
                gameSpeedSlider.SetValueWithoutNotify(gameSpeedStep);
            }
        }

        void AddMenuButtonDefinition(string label, int actionId)
        {
            buttonDefaultNames.Add(label);
            buttonSceneIds.Add(actionId);
        }

        void HandleMenuButtonClick(int actionId)
        {
            if (actionId == NavigationTestsSceneIndices.FILE_SAVE)
            {
                NavigationFileExport.Save(navigationSystem.obstacles, navigationSystem.paddedWorldBounds);
            }
            else if (actionId == BUTTON_PAUSE_TOGGLE)
            {
                isPaused = !isPaused;
                UpdateMenuVisuals();
            }
            else if (actionId == BUTTON_CONTROL_MODE_TOGGLE)
            {
                controlSelectedAgents = !controlSelectedAgents;
                UpdateMenuVisuals();
            }
            else if (actionId == BUTTON_PATHS_TOGGLE)
            {
                showPaths = !showPaths;
                UpdateMenuVisuals();
            }
            else if (actionId == BUTTON_NAVMESH_TOGGLE)
            {
                showNavMesh = !showNavMesh;
                UpdateMenuVisuals();
            }
            else
            {
                LoadScene(actionId);
            }
        }

        void LoadScene(int sceneIndex)
        {
            navigationTestsSystem.SetSceneToLoad(sceneIndex, navigationSystem);

            mainCamera.orthographicSize = defaultOrthographicSize;
            mainCamera.transform.position = new Vector3(0.0f, 100.0f, 0.0f);
            mainCamera.transform.rotation = Quaternion.Euler(90.0f, 0.0f, 0.0f);

            selectedAgents.Clear();
            isSelecting = false;
            isBoxSelecting = false;
            isMiddlePanning = false;
            isRightPanning = false;
            rmbDraggedThisPress = false;
            if (selectionRectImage != null)
            {
                selectionRectImage.gameObject.SetActive(false);
            }

            isPaused = navigationTestsSystem.navigationTestsScene.startsPaused;
            controlSelectedAgents =
                sceneIndex == NavigationTestsSceneIndices.MANUAL_AGENT_CONTROLLER;
            showPaths = navigationTestsSystem.navigationTestsScene.defaultShowPaths;
            hasManualTarget = navigationTestsSystem.navigationTestsScene.hasManualTarget;
            manualTargetPosition = navigationTestsSystem.navigationTestsScene.manualTargetPosition;

            if (manualTargetObject != null)
            {
                manualTargetObject.SetActive(hasManualTarget);
                if (hasManualTarget)
                {
                    manualTargetObject.transform.position = SimToWorld(manualTargetPosition, 1.0f);
                }
            }

            RebuildNavMeshRenderMeshes();
            navigationSystem.navMeshUpdated = false;
            UpdateMenuVisuals();
        }

        void UpdateMenuLayout()
        {
            lastScreenWidth = Screen.width;
            lastScreenHeight = Screen.height;

            float width = lastScreenWidth * 0.2f;
            float height = lastScreenHeight * 0.032f;
            float gap = lastScreenHeight * 0.004f;
            float sectionGap = lastScreenHeight * 0.020f;
            float sliderHeight = lastScreenHeight * 0.052f;

            int count = buttonRectTransforms.Count;
            float totalHeight = count * height + count * gap + sectionGap + sliderHeight;
            float beginX = lastScreenWidth - width;
            float cursorYTopDown = 0.5f * lastScreenHeight - 0.5f * totalHeight;
            int fontSize = MathUtils.Max(10, MathUtils.RoundToInt(height * 0.5f));

            for (int i = 0; i < count; i++)
            {
                if (i == SCENE_BUTTONS_COUNT)
                {
                    cursorYTopDown += sectionGap;
                }

                RectTransform rect = buttonRectTransforms[i];
                rect.anchoredPosition = new Vector2(beginX, -cursorYTopDown);
                rect.sizeDelta = new Vector2(width, height);
                buttonTexts[i].fontSize = fontSize;

                cursorYTopDown += height + gap;

                if (i == SLIDER_AFTER_BUTTON_INDEX && speedSliderPanelRect != null)
                {
                    speedSliderPanelRect.anchoredPosition = new Vector2(beginX, -cursorYTopDown);
                    speedSliderPanelRect.sizeDelta = new Vector2(width, sliderHeight);
                    if (speedSliderLabel != null)
                    {
                        speedSliderLabel.fontSize = fontSize;
                    }
                    float trackHeight = MathUtils.Max(4.0f, 0.14f * sliderHeight);
                    float knobSize = MathUtils.Max(12.0f, 0.36f * sliderHeight);
                    if (speedSliderTrackBgRect != null)
                    {
                        speedSliderTrackBgRect.sizeDelta = new Vector2(0.0f, trackHeight);
                    }
                    if (speedSliderFillAreaRect != null)
                    {
                        speedSliderFillAreaRect.sizeDelta = new Vector2(0.0f, trackHeight);
                    }
                    if (speedSliderHandleAreaRect != null)
                    {
                        speedSliderHandleAreaRect.sizeDelta = new Vector2(0.0f, knobSize);
                    }
                    if (speedSliderHandleRect != null)
                    {
                        speedSliderHandleRect.sizeDelta = new Vector2(knobSize, 0.0f);
                    }
                    cursorYTopDown += sliderHeight + gap;
                }
            }
        }

        void UpdateMenuVisuals()
        {
            int currentScene = navigationTestsSystem.currentSceneIndex;
            if (highlightsInitialized &&
                lastHighlightedSceneIndex == currentScene &&
                lastHighlightedPaused == isPaused &&
                lastHighlightedControlAgents == controlSelectedAgents &&
                lastHighlightedShowPaths == showPaths &&
                lastHighlightedShowNavMesh == showNavMesh)
            {
                return;
            }

            Color defaultColor = new Color(0.8f, 0.8f, 0.8f, 1.0f);
            Color activeSceneColor = new Color(0.65f, 0.82f, 1.0f, 1.0f);
            Color pausedColor = new Color(0.95f, 0.72f, 0.4f, 1.0f);
            Color controlAgentsColor = new Color(0.82f, 0.72f, 0.98f, 1.0f);
            Color pathsOnColor = new Color(0.62f, 0.9f, 0.72f, 1.0f);
            Color navMeshOnColor = new Color(0.62f, 0.88f, 0.92f, 1.0f);

            int count = buttonSceneIds.Count;
            for (int i = 0; i < count; i++)
            {
                int id = buttonSceneIds[i];
                if (id == BUTTON_PAUSE_TOGGLE)
                {
                    buttonImages[i].color = isPaused ? pausedColor : defaultColor;
                    buttonTexts[i].text = isPaused ? "Resume" : "Pause";
                }
                else if (id == BUTTON_CONTROL_MODE_TOGGLE)
                {
                    buttonImages[i].color = controlSelectedAgents ? controlAgentsColor : defaultColor;
                    buttonTexts[i].text = controlSelectedAgents ? "Control: Agents" : "Control: Camera";
                }
                else if (id == BUTTON_PATHS_TOGGLE)
                {
                    buttonImages[i].color = showPaths ? pathsOnColor : defaultColor;
                    buttonTexts[i].text = showPaths ? "Hide Paths" : "Show Paths";
                }
                else if (id == BUTTON_NAVMESH_TOGGLE)
                {
                    buttonImages[i].color = showNavMesh ? navMeshOnColor : defaultColor;
                    buttonTexts[i].text = showNavMesh ? "Hide NavMesh" : "Show NavMesh";
                }
                else if (id == currentScene)
                {
                    buttonImages[i].color = activeSceneColor;
                }
                else
                {
                    buttonImages[i].color = defaultColor;
                }
            }

            lastHighlightedSceneIndex = currentScene;
            lastHighlightedPaused = isPaused;
            lastHighlightedControlAgents = controlSelectedAgents;
            lastHighlightedShowPaths = showPaths;
            lastHighlightedShowNavMesh = showNavMesh;
            highlightsInitialized = true;
        }

        bool IsPointerOverMenuUI(Vector3 screenPos)
        {
            int count = buttonRectTransforms.Count;
            for (int i = 0; i < count; i++)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(buttonRectTransforms[i], screenPos, mainCamera))
                {
                    return true;
                }
            }
            if (speedSliderPanelRect != null &&
                RectTransformUtility.RectangleContainsScreenPoint(speedSliderPanelRect, screenPos, mainCamera))
            {
                return true;
            }
            return false;
        }

        Vector3 SimToWorld(Float2 simPos, float y)
        {
            return new Vector3(simPos.x, y, -simPos.y);
        }

        Float2 WorldToSim(Vector3 worldPos)
        {
            return new Float2(worldPos.x, -worldPos.z);
        }

        Vector3 ScreenToUnityWorldXz(Vector3 screenPos)
        {
            float distanceToPlane = mainCamera.transform.position.y;
            Vector3 world = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, distanceToPlane));
            return new Vector3(world.x, 0.0f, world.z);
        }

        Float2 ScreenToSimXz(Vector3 screenPos)
        {
            return WorldToSim(ScreenToUnityWorldXz(screenPos));
        }

        void Update()
        {
            if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
            {
                UpdateMenuLayout();
            }

            UpdateFps(Time.unscaledDeltaTime);

            bool pointerOverUI = IsPointerOverMenuUI(Input.mousePosition);

            if (speedSliderPanelRect != null &&
                RectTransformUtility.RectangleContainsScreenPoint(speedSliderPanelRect, Input.mousePosition, mainCamera))
            {
                float wheelDelta = Input.mouseScrollDelta.y;
                if (wheelDelta > 0.001f || wheelDelta < -0.001f)
                {
                    int deltaStep = wheelDelta > 0.0f ? 1 : -1;
                    SetGameSpeedStep(gameSpeedStep + deltaStep);
                }
            }

            UpdateCameraControls(pointerOverUI, Time.deltaTime);

            if (!isPaused)
            {
                float effectiveSpeed = MathUtils.Max(GAME_SPEED_MIN_VALUE, gameSpeed);
                int substeps = 1;
                if (effectiveSpeed > 1.0f)
                {
                    substeps = MathUtils.Floor(effectiveSpeed);
                    if (effectiveSpeed > (float)substeps)
                    {
                        substeps++;
                    }
                    if (substeps > 16)
                    {
                        substeps = 16;
                    }
                }
                float stepDelta = (Time.deltaTime * effectiveSpeed) / (float)substeps;
                for (int s = 0; s < substeps; s++)
                {
                    navigationSystem.Update(stepDelta);
                    navigationTestsSystem.Process(navigationSystem, stepDelta);
                    if (navigationTestsSystem.hadAgentRemovals)
                    {
                        RemapSelectedAgents(navigationTestsSystem.lastAgentRemovalsNewIndices);
                    }
                }
            }

            if (navigationSystem.navMeshUpdated)
            {
                RebuildNavMeshRenderMeshes();
                navigationSystem.navMeshUpdated = false;
            }

            UpdateInteractionControls(pointerOverUI, Time.deltaTime);
            RenderWorldObjects();
        }

        void UpdateFps(float dt)
        {
            fpsTimeAccumulator += dt;
            fpsFrameCount++;
            if (fpsTimeAccumulator >= 0.5f)
            {
                int fps = MathUtils.RoundToInt(fpsFrameCount / fpsTimeAccumulator);
                fpsText.text = fps.ToString() + " FPS";
                fpsTimeAccumulator = 0.0f;
                fpsFrameCount = 0;
            }
        }

        void UpdateCameraControls(bool pointerOverUI, float dt)
        {
            float scrollDelta = Input.mouseScrollDelta.y;
            if (!pointerOverUI && (scrollDelta > 0.001f || scrollDelta < -0.001f))
            {
                Vector3 worldBefore = ScreenToUnityWorldXz(Input.mousePosition);
                float factor = 1.0f - scrollDelta * 0.12f;
                float newSize = MathUtils.Clamp(mainCamera.orthographicSize * factor, minOrthographicSize, maxOrthographicSize);
                if (MathUtils.Abs(newSize - mainCamera.orthographicSize) > 0.0001f)
                {
                    mainCamera.orthographicSize = newSize;
                    Vector3 worldAfter = ScreenToUnityWorldXz(Input.mousePosition);
                    Vector3 shift = worldBefore - worldAfter;
                    Vector3 pos = mainCamera.transform.position;
                    pos.x += shift.x;
                    pos.z += shift.z;
                    mainCamera.transform.position = pos;
                }
            }

            // Middle mouse pan
            if (Input.GetMouseButtonDown(2))
            {
                middleStartedOverUI = pointerOverUI;
                isMiddlePanning = !middleStartedOverUI;
                middleDragStartScreen = Input.mousePosition;
                lastPanScreen = Input.mousePosition;
            }
            if (Input.GetMouseButton(2) && isMiddlePanning)
            {
                Vector3 prevWorld = ScreenToUnityWorldXz(lastPanScreen);
                Vector3 curWorld = ScreenToUnityWorldXz(Input.mousePosition);
                Vector3 diff = prevWorld - curWorld;
                Vector3 pos = mainCamera.transform.position;
                pos.x += diff.x;
                pos.z += diff.z;
                mainCamera.transform.position = pos;
                lastPanScreen = Input.mousePosition;
            }
            if (Input.GetMouseButtonUp(2))
            {
                isMiddlePanning = false;
                middleStartedOverUI = false;
            }

            // Right mouse drag pan (> 6px threshold)
            if (Input.GetMouseButtonDown(1))
            {
                rightStartedOverUI = pointerOverUI;
                isRightPanning = false;
                rmbDraggedThisPress = false;
                rightDragStartScreen = Input.mousePosition;
                lastPanScreen = Input.mousePosition;
            }
            if (Input.GetMouseButton(1) && !rightStartedOverUI)
            {
                if (!isRightPanning)
                {
                    float dx = Input.mousePosition.x - rightDragStartScreen.x;
                    float dy = Input.mousePosition.y - rightDragStartScreen.y;
                    if (dx * dx + dy * dy > panDragThresholdPx * panDragThresholdPx)
                    {
                        isRightPanning = true;
                        rmbDraggedThisPress = true;
                        lastPanScreen = Input.mousePosition;
                    }
                }
                else
                {
                    Vector3 prevWorld = ScreenToUnityWorldXz(lastPanScreen);
                    Vector3 curWorld = ScreenToUnityWorldXz(Input.mousePosition);
                    Vector3 diff = prevWorld - curWorld;
                    Vector3 pos = mainCamera.transform.position;
                    pos.x += diff.x;
                    pos.z += diff.z;
                    mainCamera.transform.position = pos;
                    lastPanScreen = Input.mousePosition;
                }
            }
            if (Input.GetMouseButtonUp(1))
            {
                isRightPanning = false;
            }

            // WASD / Arrow keyboard pan when controlling camera
            if (!controlSelectedAgents)
            {
                float panX = 0.0f;
                float panZ = 0.0f;
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
                {
                    panX -= 1.0f;
                }
                if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
                {
                    panX += 1.0f;
                }
                if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
                {
                    panZ += 1.0f;
                }
                if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
                {
                    panZ -= 1.0f;
                }

                if (panX != 0.0f || panZ != 0.0f)
                {
                    float panSpeed = mainCamera.orthographicSize * 2.0f * 0.7f * dt;
                    Vector3 pos = mainCamera.transform.position;
                    pos.x += panX * panSpeed;
                    pos.z += panZ * panSpeed;
                    mainCamera.transform.position = pos;
                }
            }
        }

        void UpdateInteractionControls(bool pointerOverUI, float dt)
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (!pointerOverUI)
                {
                    isSelecting = true;
                    isBoxSelecting = false;
                    selectDragStartScreen = Input.mousePosition;
                }
            }
            if (Input.GetMouseButton(0) && isSelecting)
            {
                float dx = Input.mousePosition.x - selectDragStartScreen.x;
                float dy = Input.mousePosition.y - selectDragStartScreen.y;
                if (!isBoxSelecting && dx * dx + dy * dy > panDragThresholdPx * panDragThresholdPx)
                {
                    isBoxSelecting = true;
                }

                if (isBoxSelecting)
                {
                    float minX = MathUtils.Min(selectDragStartScreen.x, Input.mousePosition.x);
                    float maxX = MathUtils.Max(selectDragStartScreen.x, Input.mousePosition.x);
                    float minY = MathUtils.Min(selectDragStartScreen.y, Input.mousePosition.y);
                    float maxY = MathUtils.Max(selectDragStartScreen.y, Input.mousePosition.y);
                    float invScale = uiCanvas.scaleFactor > 0.0001f ? (1.0f / uiCanvas.scaleFactor) : 1.0f;
                    selectionRectTransform.anchoredPosition = new Vector2(minX * invScale, minY * invScale);
                    selectionRectTransform.sizeDelta = new Vector2((maxX - minX) * invScale, (maxY - minY) * invScale);
                    selectionRectImage.gameObject.SetActive(true);
                }
            }
            if (Input.GetMouseButtonUp(0) && isSelecting)
            {
                if (isBoxSelecting)
                {
                    SelectAgentsByBox(selectDragStartScreen, Input.mousePosition);
                    selectionRectImage.gameObject.SetActive(false);
                }
                else if (!pointerOverUI)
                {
                    SelectAgentByClick(Input.mousePosition);
                }

                isSelecting = false;
                isBoxSelecting = false;
            }

            if (Input.GetMouseButtonUp(1))
            {
                if (!rightStartedOverUI && !pointerOverUI && !rmbDraggedThisPress && selectedAgents.Count > 0)
                {
                    Float2 worldDest = ScreenToSimXz(Input.mousePosition);
                    MoveSelectedAgents(worldDest);
                }
            }

            if (controlSelectedAgents)
            {
                UpdateManualAgentControls(dt);
            }
        }

        void SelectAgentByClick(Vector3 screenPos)
        {
            selectedAgents.Clear();
            Float2 worldClick = ScreenToSimXz(screenPos);

            int agentsCount = navigationSystem.agents.Count;
            int bestAgent = -1;
            float bestDistSqr = MathUtils.FLOAT_MAX_VALUE;
            float scalePad = mainCamera.orthographicSize * 2.0f * 0.015f;

            for (int i = 0; i < agentsCount; i++)
            {
                int typeIdx = navigationSystem.agents[i].agentTypeIndex;
                if (!navigationSystem.agentTypes[typeIdx].isStatic)
                {
                    float radius = navigationSystem.agentTypes[typeIdx].radius;
                    float pickRadius = MathUtils.Max(radius * 1.8f, scalePad);
                    float distSqr = (navigationSystem.agentPositions[i] - worldClick).LengthSquared();
                    if (distSqr <= pickRadius * pickRadius && distSqr < bestDistSqr)
                    {
                        bestDistSqr = distSqr;
                        bestAgent = i;
                    }
                }
            }

            if (bestAgent != -1)
            {
                selectedAgents.Add(bestAgent);
            }
        }

        void SelectAgentsByBox(Vector3 a, Vector3 b)
        {
            selectedAgents.Clear();

            float minX = MathUtils.Min(a.x, b.x);
            float maxX = MathUtils.Max(a.x, b.x);
            float minY = MathUtils.Min(a.y, b.y);
            float maxY = MathUtils.Max(a.y, b.y);

            int agentsCount = navigationSystem.agents.Count;
            for (int i = 0; i < agentsCount; i++)
            {
                int typeIdx = navigationSystem.agents[i].agentTypeIndex;
                if (!navigationSystem.agentTypes[typeIdx].isStatic)
                {
                    Float2 pos = navigationSystem.agentPositions[i];
                    Vector3 screenPos = mainCamera.WorldToScreenPoint(SimToWorld(pos, 0.0f));
                    if (screenPos.x >= minX && screenPos.x <= maxX &&
                        screenPos.y >= minY && screenPos.y <= maxY)
                    {
                        selectedAgents.Add(i);
                    }
                }
            }
        }

        void MoveSelectedAgents(Float2 worldDestination)
        {
            int selectedCount = selectedAgents.Count;
            if (selectedCount == 0)
            {
                return;
            }

            if (selectedCount == 1)
            {
                int idx = selectedAgents[0];
                if (idx >= 0 && idx < navigationSystem.agents.Count)
                {
                    navigationSystem.SetDestinationInstant(idx, worldDestination);
                    if (hasManualTarget)
                    {
                        manualTargetPosition = worldDestination;
                    }
                }
                return;
            }

            float maxRadius = 0.5f;
            for (int i = 0; i < selectedCount; i++)
            {
                int idx = selectedAgents[i];
                if (idx >= 0 && idx < navigationSystem.agents.Count)
                {
                    int typeIdx = navigationSystem.agents[idx].agentTypeIndex;
                    maxRadius = MathUtils.Max(maxRadius, navigationSystem.agentTypes[typeIdx].radius);
                }
            }

            float spacing = maxRadius * 2.4f;
            int gridCols = 1;
            while (gridCols * gridCols < selectedCount)
            {
                gridCols++;
            }
            int gridRows = (selectedCount + gridCols - 1) / gridCols;
            float offsetX = 0.5f * (gridCols - 1) * spacing;
            float offsetY = 0.5f * (gridRows - 1) * spacing;

            for (int i = 0; i < selectedCount; i++)
            {
                int idx = selectedAgents[i];
                if (idx >= 0 && idx < navigationSystem.agents.Count)
                {
                    int col = i % gridCols;
                    int row = i / gridCols;
                    Float2 dest = new Float2(
                        worldDestination.x + col * spacing - offsetX,
                        worldDestination.y + row * spacing - offsetY);
                    navigationSystem.SetDestinationInstant(idx, dest);
                }
            }

            if (hasManualTarget)
            {
                manualTargetPosition = worldDestination;
            }
        }

        void UpdateManualAgentControls(float dt)
        {
            int agentsCount = navigationSystem.agents.Count;
            if (agentsCount == 0)
            {
                return;
            }

            tempTargetIndices.Clear();
            int selectedCount = selectedAgents.Count;
            if (selectedCount > 0)
            {
                for (int i = 0; i < selectedCount; i++)
                {
                    tempTargetIndices.Add(selectedAgents[i]);
                }
            }
            else
            {
                int firstDynamic = -1;
                for (int i = 0; i < agentsCount; i++)
                {
                    int typeIdx = navigationSystem.agents[i].agentTypeIndex;
                    if (!navigationSystem.agentTypes[typeIdx].isStatic)
                    {
                        firstDynamic = i;
                        break;
                    }
                }
                if (firstDynamic == -1)
                {
                    return;
                }
                tempTargetIndices.Add(firstDynamic);
            }

            float arrowX = 0.0f;
            float arrowY = 0.0f;
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                arrowX -= 1.0f;
            }
            if (Input.GetKey(KeyCode.RightArrow))
            {
                arrowX += 1.0f;
            }
            if (Input.GetKey(KeyCode.UpArrow))
            {
                arrowY -= 1.0f;
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                arrowY += 1.0f;
            }

            float wasdX = 0.0f;
            float wasdY = 0.0f;
            if (Input.GetKey(KeyCode.A))
            {
                wasdX -= 1.0f;
            }
            if (Input.GetKey(KeyCode.D))
            {
                wasdX += 1.0f;
            }
            if (Input.GetKey(KeyCode.W))
            {
                wasdY -= 1.0f;
            }
            if (Input.GetKey(KeyCode.S))
            {
                wasdY += 1.0f;
            }

            bool shiftHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            int targetCount = tempTargetIndices.Count;

            if (!shiftHeld && (arrowX != 0.0f || arrowY != 0.0f))
            {
                Float2 moveDelta = new Float2(arrowX, arrowY) * (manualControlSpeed * dt);
                for (int i = 0; i < targetCount; i++)
                {
                    int idx = tempTargetIndices[i];
                    if (idx >= 0 && idx < agentsCount)
                    {
                        int typeIdx = navigationSystem.agents[idx].agentTypeIndex;
                        if (!navigationSystem.agentTypes[typeIdx].isStatic)
                        {
                            navigationSystem.agentPositions[idx] += moveDelta;
                            navigationSystem.SetDestinationInstant(idx, navigationSystem.agents[idx].destination);
                        }
                    }
                }
            }

            float targetX = wasdX;
            float targetY = wasdY;
            if (shiftHeld)
            {
                targetX += arrowX;
                targetY += arrowY;
            }

            if (targetX != 0.0f || targetY != 0.0f)
            {
                Float2 targetDelta = new Float2(targetX, targetY) * (manualControlSpeed * dt);
                if (hasManualTarget)
                {
                    manualTargetPosition += targetDelta;
                    for (int i = 0; i < targetCount; i++)
                    {
                        int idx = tempTargetIndices[i];
                        if (idx >= 0 && idx < agentsCount)
                        {
                            int typeIdx = navigationSystem.agents[idx].agentTypeIndex;
                            if (!navigationSystem.agentTypes[typeIdx].isStatic)
                            {
                                navigationSystem.SetDestinationInstant(idx, manualTargetPosition);
                            }
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < targetCount; i++)
                    {
                        int idx = tempTargetIndices[i];
                        if (idx >= 0 && idx < agentsCount)
                        {
                            int typeIdx = navigationSystem.agents[idx].agentTypeIndex;
                            if (!navigationSystem.agentTypes[typeIdx].isStatic)
                            {
                                Float2 newDest = navigationSystem.agents[idx].destination + targetDelta;
                                navigationSystem.SetDestinationInstant(idx, newDest);
                            }
                        }
                    }
                }
            }
        }

        void RemapSelectedAgents(List<int> newIndices)
        {
            int newIndicesCount = newIndices.Count;
            int selectedCount = selectedAgents.Count;
            List<int> remapped = new List<int>();

            for (int i = 0; i < selectedCount; i++)
            {
                int oldIdx = selectedAgents[i];
                if (oldIdx >= 0 && oldIdx < newIndicesCount)
                {
                    int mapped = newIndices[oldIdx];
                    if (mapped != -1)
                    {
                        remapped.Add(mapped);
                    }
                }
            }

            selectedAgents.Clear();
            int remappedCount = remapped.Count;
            for (int i = 0; i < remappedCount; i++)
            {
                selectedAgents.Add(remapped[i]);
            }
        }

        void RebuildNavMeshRenderMeshes()
        {
            NavMesh navMesh = navigationSystem.navMesh;

            BuildEdgeRibbonMesh(navMesh, true, 0.05f, 0.2f, navMeshWalkableEdgesMesh);
            BuildEdgeRibbonMesh(navMesh, false, 0.10f, 0.2f, navMeshUnwalkableEdgesMesh);
        }

        void BuildEdgeRibbonMesh(NavMesh navMesh, bool wantWalkable, float yOffset, float width, Mesh targetMesh)
        {
            tempVertices.Clear();
            tempTriangles.Clear();
            tempNormals.Clear();

            int edgesCount = navMesh.allEdges.Count;
            for (int i = 0; i < edgesCount; i++)
            {
                DelaunatorEdge edge = navMesh.allEdges[i];
                if (navMesh.edgesWalkability[edge.index] == wantWalkable)
                {
                    AppendRibbonQuad(
                        SimToWorld(navMesh.allPoints[edge.p], yOffset),
                        SimToWorld(navMesh.allPoints[edge.q], yOffset),
                        width);
                }
            }

            targetMesh.Clear();
            targetMesh.SetVertices(tempVertices);
            targetMesh.SetTriangles(tempTriangles, 0);
            targetMesh.SetNormals(tempNormals);
        }

        void AppendRibbonQuad(Vector3 a, Vector3 b, float width)
        {
            float dx = b.x - a.x;
            float dz = b.z - a.z;
            float len = MathUtils.Sqrt(dx * dx + dz * dz);
            if (len < 0.0001f)
            {
                return;
            }

            Vector3 perp = new Vector3(-dz, 0.0f, dx) * (0.5f * width / len);
            int vBase = tempVertices.Count;

            tempVertices.Add(a - perp);
            tempVertices.Add(a + perp);
            tempVertices.Add(b + perp);
            tempVertices.Add(b - perp);

            tempTriangles.Add(vBase);
            tempTriangles.Add(vBase + 1);
            tempTriangles.Add(vBase + 2);
            tempTriangles.Add(vBase);
            tempTriangles.Add(vBase + 2);
            tempTriangles.Add(vBase + 3);

            tempNormals.Add(Vector3.up);
            tempNormals.Add(Vector3.up);
            tempNormals.Add(Vector3.up);
            tempNormals.Add(Vector3.up);
        }

        void AppendSquareQuad(Vector3 center, float size)
        {
            float half = 0.5f * size;
            int vBase = tempVertices.Count;

            tempVertices.Add(new Vector3(center.x - half, center.y, center.z - half));
            tempVertices.Add(new Vector3(center.x - half, center.y, center.z + half));
            tempVertices.Add(new Vector3(center.x + half, center.y, center.z + half));
            tempVertices.Add(new Vector3(center.x + half, center.y, center.z - half));

            tempTriangles.Add(vBase);
            tempTriangles.Add(vBase + 1);
            tempTriangles.Add(vBase + 2);
            tempTriangles.Add(vBase);
            tempTriangles.Add(vBase + 2);
            tempTriangles.Add(vBase + 3);

            tempNormals.Add(Vector3.up);
            tempNormals.Add(Vector3.up);
            tempNormals.Add(Vector3.up);
            tempNormals.Add(Vector3.up);
        }

        void AppendCircleDisc(Vector3 center, float diameter, int segments)
        {
            float radius = 0.5f * diameter;
            int vCenter = tempVertices.Count;

            tempVertices.Add(center);
            tempNormals.Add(Vector3.up);

            for (int i = 0; i < segments; i++)
            {
                float angle = 2.0f * MathUtils.PI * (float)i / (float)segments;
                tempVertices.Add(new Vector3(
                    center.x + radius * MathUtils.Cos(angle),
                    center.y,
                    center.z + radius * MathUtils.Sin(angle)));
                tempNormals.Add(Vector3.up);
            }

            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                tempTriangles.Add(vCenter);
                tempTriangles.Add(vCenter + 1 + next);
                tempTriangles.Add(vCenter + 1 + i);
            }
        }

        void RenderWorldObjects()
        {
            if (manualTargetObject != null && hasManualTarget)
            {
                manualTargetObject.transform.position = SimToWorld(manualTargetPosition, 1.0f);
            }

            // Draw NavMesh edges
            if (showNavMesh)
            {
                if (navMeshWalkableEdgesMesh.vertexCount > 0)
                {
                    Graphics.DrawMesh(navMeshWalkableEdgesMesh, Matrix4x4.identity, walkableEdgesMaterial, 0, null, 0, null, ShadowCastingMode.Off, false);
                }
                if (navMeshUnwalkableEdgesMesh.vertexCount > 0)
                {
                    Graphics.DrawMesh(navMeshUnwalkableEdgesMesh, Matrix4x4.identity, unwalkableEdgesMaterial, 0, null, 0, null, ShadowCastingMode.Off, false);
                }
            }

            // Draw Obstacles (GPU-instanced batches)
            List<VisibleObstacleData> visibleObstacles = navigationTestsSystem.visibleObstacles;
            int obstaclesCount = visibleObstacles.Count;
            if (obstaclesCount > 0)
            {
                int batchCount = 0;
                for (int i = 0; i < obstaclesCount; i++)
                {
                    VisibleObstacleData obs = visibleObstacles[i];
                    Quaternion rot = Quaternion.Euler(0.0f, -obs.rotation * MathUtils.Rad2Deg(), 0.0f);
                    instancedMatrixBuffer[batchCount] = Matrix4x4.TRS(
                        SimToWorld(obs.center, 1.0f),
                        rot,
                        new Vector3(obs.size.x, obs.size.y, obs.size.z));
                    batchCount++;

                    if (batchCount == 1023 || i == obstaclesCount - 1)
                    {
                        Graphics.DrawMeshInstanced(boxMesh, 0, defaultObstacleMaterial, instancedMatrixBuffer, batchCount, null, ShadowCastingMode.Off, false);
                        batchCount = 0;
                    }
                }
            }

            // Draw Agents (GPU-instanced batches grouped by color key)
            int activeKeyCount = activeColorKeys.Count;
            for (int k = 0; k < activeKeyCount; k++)
            {
                agentBatchesByColorKey[activeColorKeys[k]].Clear();
            }

            int agentsCount = navigationSystem.agents.Count;
            int agentColorsCount = navigationTestsSystem.agentColors.Count;
            for (int i = 0; i < agentsCount; i++)
            {
                int typeIdx = navigationSystem.agents[i].agentTypeIndex;
                Float3Data col = i < agentColorsCount ? navigationTestsSystem.agentColors[i] : new Float3Data(0.0f, 0.0f, 1.0f);
                int key = GetColorKey(col);

                List<Matrix4x4> list;
                if (!agentBatchesByColorKey.TryGetValue(key, out list))
                {
                    list = new List<Matrix4x4>();
                    agentBatchesByColorKey[key] = list;
                    activeColorKeys.Add(key);
                    GetOrCreateInstancedMaterial(col);
                }

                float diameter = 2.0f * navigationSystem.agentTypes[typeIdx].radius;
                Vector3 scale = navigationSystem.agentTypes[typeIdx].isStatic
                    ? new Vector3(diameter, diameter, diameter)
                    : new Vector3(diameter, 1.0f, diameter);

                Float2 pos = navigationSystem.agentPositions[i];
                list.Add(Matrix4x4.TRS(SimToWorld(pos, 1.0f), Quaternion.identity, scale));
            }

            activeKeyCount = activeColorKeys.Count;
            for (int k = 0; k < activeKeyCount; k++)
            {
                int key = activeColorKeys[k];
                List<Matrix4x4> list = agentBatchesByColorKey[key];
                int total = list.Count;
                if (total > 0)
                {
                    Material mat = colorInstancedMaterials[key];
                    int offset = 0;
                    while (offset < total)
                    {
                        int chunk = total - offset;
                        if (chunk > 1023)
                        {
                            chunk = 1023;
                        }
                        for (int j = 0; j < chunk; j++)
                        {
                            instancedMatrixBuffer[j] = list[offset + j];
                        }
                        Graphics.DrawMeshInstanced(capsuleMesh, 0, mat, instancedMatrixBuffer, chunk, null, ShadowCastingMode.Off, false);
                        offset += chunk;
                    }
                }
            }

            // Draw selection marks
            tempVertices.Clear();
            tempTriangles.Clear();
            tempNormals.Clear();
            int selectedCount = selectedAgents.Count;
            for (int i = 0; i < selectedCount; i++)
            {
                int idx = selectedAgents[i];
                if (idx >= 0 && idx < agentsCount)
                {
                    int typeIdx = navigationSystem.agents[idx].agentTypeIndex;
                    float diameter = navigationSystem.agentTypes[typeIdx].radius * 2.8f;
                    AppendCircleDisc(SimToWorld(navigationSystem.agentPositions[idx], 0.25f), diameter, 24);
                }
            }
            selectionMarksMesh.Clear();
            if (tempVertices.Count > 0)
            {
                selectionMarksMesh.SetVertices(tempVertices);
                selectionMarksMesh.SetTriangles(tempTriangles, 0);
                selectionMarksMesh.SetNormals(tempNormals);
                Graphics.DrawMesh(selectionMarksMesh, Matrix4x4.identity, selectionMarksMaterial, 0, null, 0, null, ShadowCastingMode.Off, false);
            }

            // Draw agent paths + waypoints
            tempPathAgentIndices.Clear();
            if (showPaths)
            {
                for (int i = 0; i < agentsCount; i++)
                {
                    if (navigationSystem.agents[i].followingPath)
                    {
                        tempPathAgentIndices.Add(i);
                    }
                }
            }
            else if (selectedCount > 0)
            {
                for (int i = 0; i < selectedCount; i++)
                {
                    int idx = selectedAgents[i];
                    if (idx >= 0 && idx < agentsCount && navigationSystem.agents[idx].followingPath)
                    {
                        tempPathAgentIndices.Add(idx);
                    }
                }
            }

            int pathAgentsCount = tempPathAgentIndices.Count;
            pathLinesMesh.Clear();
            pathWaypointsMesh.Clear();
            if (pathAgentsCount > 0)
            {
                tempVertices.Clear();
                tempTriangles.Clear();
                tempNormals.Clear();
                for (int i = 0; i < pathAgentsCount; i++)
                {
                    int idx = tempPathAgentIndices[i];
                    Agent agent = navigationSystem.agents[idx];
                    int wpCount = agent.waypoints.Count;
                    Vector3 prev = SimToWorld(navigationSystem.agentPositions[idx], 0.30f);
                    for (int w = agent.currentWaypointIndex; w < wpCount; w++)
                    {
                        Vector3 cur = SimToWorld(agent.waypoints[w], 0.30f);
                        AppendRibbonQuad(prev, cur, 0.25f);
                        prev = cur;
                    }
                }
                if (tempVertices.Count > 0)
                {
                    pathLinesMesh.SetVertices(tempVertices);
                    pathLinesMesh.SetTriangles(tempTriangles, 0);
                    pathLinesMesh.SetNormals(tempNormals);
                    Graphics.DrawMesh(pathLinesMesh, Matrix4x4.identity, pathLinesMaterial, 0, null, 0, null, ShadowCastingMode.Off, false);
                }

                tempVertices.Clear();
                tempTriangles.Clear();
                tempNormals.Clear();
                for (int i = 0; i < pathAgentsCount; i++)
                {
                    int idx = tempPathAgentIndices[i];
                    Agent agent = navigationSystem.agents[idx];
                    int wpCount = agent.waypoints.Count;
                    for (int w = agent.currentWaypointIndex; w < wpCount; w++)
                    {
                        AppendSquareQuad(SimToWorld(agent.waypoints[w], 0.32f), 0.65f);
                    }
                }
                if (tempVertices.Count > 0)
                {
                    pathWaypointsMesh.SetVertices(tempVertices);
                    pathWaypointsMesh.SetTriangles(tempTriangles, 0);
                    pathWaypointsMesh.SetNormals(tempNormals);
                    Graphics.DrawMesh(pathWaypointsMesh, Matrix4x4.identity, pathWaypointsMaterial, 0, null, 0, null, ShadowCastingMode.Off, false);
                }
            }
        }
    }
}
