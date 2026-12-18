using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Rts
{
    public class NavigationTestsUISystem
    {
        public const int ACTION_NONE = int.MinValue;
        public const int SCENE_BUTTONS_COUNT = 18;
        public const int SLIDER_AFTER_BUTTON_INDEX = 18;
        public const int BUTTON_PAUSE_TOGGLE = -10;
        public const int BUTTON_PATHS_TOGGLE = -11;
        public const int BUTTON_CONTROL_MODE_TOGGLE = -12;
        public const int BUTTON_NAVMESH_TOGGLE = -13;
        public const int BUTTON_RECORD_SNAPSHOTS_TOGGLE = -14;
        public const int BUTTON_CLEAR_RECORDINGS = -15;
        public const int BUTTON_CROWD_SOLVER_TOGGLE = -16;
        public const int BUTTON_NAVMESH_BUILDER_TOGGLE = -17;
        public const int BUTTON_OBSTACLES_TOGGLE = -18;

        public readonly GameSpeedSliderUI gameSpeedSlider = new GameSpeedSliderUI();

        readonly List<RectTransform> buttonRectTransforms = new List<RectTransform>();
        readonly List<Image> buttonImages = new List<Image>();
        readonly List<Text> buttonTexts = new List<Text>();
        readonly List<int> buttonSceneIds = new List<int>();
        readonly List<string> buttonDefaultNames = new List<string>();

        int lastScreenWidth;
        int lastScreenHeight;
        int lastHighlightedSceneIndex;
        bool lastHighlightedPaused;
        bool lastHighlightedControlAgents;
        bool lastHighlightedShowPaths;
        bool lastHighlightedShowNavMesh;
        bool lastHighlightedShowObstacles;
        bool lastHighlightedRecording;
        int lastHighlightedCrowdSolverMode;
        int lastHighlightedNavMeshBuilderMode;
        bool highlightsInitialized;
        int pendingActionId;

        public void Create(Transform canvasTransform, Font uiFont)
        {
            lastHighlightedSceneIndex = -1;
            lastHighlightedPaused = false;
            lastHighlightedControlAgents = false;
            lastHighlightedShowPaths = false;
            lastHighlightedShowNavMesh = true;
            lastHighlightedShowObstacles = true;
            lastHighlightedRecording = false;
            lastHighlightedCrowdSolverMode = -1;
            lastHighlightedNavMeshBuilderMode = -1;
            highlightsInitialized = false;
            pendingActionId = ACTION_NONE;

            gameSpeedSlider.InitDefaults();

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
            AddMenuButtonDefinition("HeadOnPair", NavigationTestsSceneIndices.HEAD_ON_PAIR);
            AddMenuButtonDefinition("OpposingCorridor", NavigationTestsSceneIndices.OPPOSING_CORRIDOR);
            AddMenuButtonDefinition("BuildingDetour", NavigationTestsSceneIndices.BUILDING_DETOUR);
            AddMenuButtonDefinition("DenseCrowdCrossing", NavigationTestsSceneIndices.DENSE_CROWD_CROSSING);
            AddMenuButtonDefinition("Pause", BUTTON_PAUSE_TOGGLE);
            AddMenuButtonDefinition("Control: Camera", BUTTON_CONTROL_MODE_TOGGLE);
            AddMenuButtonDefinition("Solver: Flow", BUTTON_CROWD_SOLVER_TOGGLE);
            AddMenuButtonDefinition("NavMesh: Tiled", BUTTON_NAVMESH_BUILDER_TOGGLE);
            AddMenuButtonDefinition("Show Paths", BUTTON_PATHS_TOGGLE);
            AddMenuButtonDefinition("Hide NavMesh", BUTTON_NAVMESH_TOGGLE);
            AddMenuButtonDefinition("Hide Obstacles", BUTTON_OBSTACLES_TOGGLE);
            AddMenuButtonDefinition("Record", BUTTON_RECORD_SNAPSHOTS_TOGGLE);
            AddMenuButtonDefinition("Clear Recordings", BUTTON_CLEAR_RECORDINGS);
            AddMenuButtonDefinition("FileSave", NavigationTestsSceneIndices.FILE_SAVE);
            AddMenuButtonDefinition("FileLoad", NavigationTestsSceneIndices.FILE_LOAD);

            int buttonCount = buttonSceneIds.Count;
            for (int i = 0; i < buttonCount; i++)
            {
                GameObject btnGo = new GameObject("MenuButton_" + buttonDefaultNames[i]);
                btnGo.transform.SetParent(canvasTransform, false);

                RectTransform rect = btnGo.AddComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.0f, 1.0f);
                rect.anchorMax = new Vector2(0.0f, 1.0f);
                rect.pivot = new Vector2(0.0f, 1.0f);

                Image img = btnGo.AddComponent<Image>();
                img.color = new Color(0.8f, 0.8f, 0.8f, 1.0f);

                Button btn = btnGo.AddComponent<Button>();
                btn.targetGraphic = img;

                int capturedId = buttonSceneIds[i];
                btn.onClick.AddListener(delegate { pendingActionId = capturedId; });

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

            gameSpeedSlider.Create(canvasTransform, uiFont);
            UpdateLayout();
        }

        void AddMenuButtonDefinition(string label, int actionId)
        {
            buttonDefaultNames.Add(label);
            buttonSceneIds.Add(actionId);
        }

        public void Update(Vector3 screenPos, Camera uiCamera, float scrollDeltaY)
        {
            if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
            {
                UpdateLayout();
            }

            gameSpeedSlider.ProcessScrollWheel(screenPos, uiCamera, scrollDeltaY);
        }

        public int ConsumePendingAction()
        {
            int action = pendingActionId;
            pendingActionId = ACTION_NONE;
            return action;
        }

        public string GetSceneButtonLabel(int sceneIndex)
        {
            int count = buttonSceneIds.Count;
            for (int i = 0; i < count; i++)
            {
                if (buttonSceneIds[i] == sceneIndex)
                {
                    return buttonDefaultNames[i];
                }
            }
            return "scene";
        }

        public void UpdateLayout()
        {
            lastScreenWidth = Screen.width;
            lastScreenHeight = Screen.height;

            float width = lastScreenWidth * 0.2f;
            float height = lastScreenHeight * 0.028f;
            float gap = lastScreenHeight * 0.003f;
            float sectionGap = lastScreenHeight * 0.016f;
            float sliderHeight = lastScreenHeight * 0.048f;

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

                if (i == SLIDER_AFTER_BUTTON_INDEX)
                {
                    gameSpeedSlider.UpdateLayout(beginX, cursorYTopDown, width, sliderHeight, fontSize);
                    cursorYTopDown += sliderHeight + gap;
                }
            }
        }

        public void UpdateVisuals(
            int currentScene,
            DemoInteractionSystem interactionSystem,
            bool isRecording,
            int crowdSolverMode,
            int navMeshBuilderMode)
        {
            if (highlightsInitialized &&
                lastHighlightedSceneIndex == currentScene &&
                lastHighlightedPaused == interactionSystem.isPaused &&
                lastHighlightedControlAgents == interactionSystem.controlSelectedAgents &&
                lastHighlightedShowPaths == interactionSystem.showPaths &&
                lastHighlightedShowNavMesh == interactionSystem.showNavMesh &&
                lastHighlightedShowObstacles == interactionSystem.showObstacles &&
                lastHighlightedRecording == isRecording &&
                lastHighlightedCrowdSolverMode == crowdSolverMode &&
                lastHighlightedNavMeshBuilderMode == navMeshBuilderMode)
            {
                return;
            }

            Color defaultColor = new Color(0.8f, 0.8f, 0.8f, 1.0f);
            Color activeSceneColor = new Color(0.65f, 0.82f, 1.0f, 1.0f);
            Color pausedColor = new Color(0.95f, 0.72f, 0.4f, 1.0f);
            Color controlAgentsColor = new Color(0.82f, 0.72f, 0.98f, 1.0f);
            Color solverDampedColor = new Color(0.88f, 0.90f, 0.58f, 1.0f);
            Color solverPbdColor = new Color(0.55f, 0.85f, 0.98f, 1.0f);
            Color solverFlowColor = new Color(0.84f, 0.78f, 0.96f, 1.0f);
            Color pathsOnColor = new Color(0.62f, 0.9f, 0.72f, 1.0f);
            Color navMeshOnColor = new Color(0.62f, 0.88f, 0.92f, 1.0f);
            Color obstaclesOnColor = new Color(0.88f, 0.78f, 0.62f, 1.0f);
            Color recordingOnColor = new Color(0.96f, 0.52f, 0.52f, 1.0f);

            int count = buttonSceneIds.Count;
            for (int i = 0; i < count; i++)
            {
                int id = buttonSceneIds[i];
                if (id == BUTTON_PAUSE_TOGGLE)
                {
                    buttonImages[i].color = interactionSystem.isPaused ? pausedColor : defaultColor;
                    buttonTexts[i].text = interactionSystem.isPaused ? "Resume" : "Pause";
                }
                else if (id == BUTTON_CONTROL_MODE_TOGGLE)
                {
                    buttonImages[i].color = interactionSystem.controlSelectedAgents ? controlAgentsColor : defaultColor;
                    buttonTexts[i].text = interactionSystem.controlSelectedAgents ? "Control: Agents" : "Control: Camera";
                }
                else if (id == BUTTON_CROWD_SOLVER_TOGGLE)
                {
                    if (crowdSolverMode == CrowdSolverMode.HIERARCHICAL_FLOW)
                    {
                        buttonImages[i].color = solverFlowColor;
                        buttonTexts[i].text = "Solver: Flow";
                    }
                    else if (crowdSolverMode == CrowdSolverMode.PBD_CPA)
                    {
                        buttonImages[i].color = solverPbdColor;
                        buttonTexts[i].text = "Solver: PBD";
                    }
                    else if (crowdSolverMode == CrowdSolverMode.DAMPED_FORCE)
                    {
                        buttonImages[i].color = solverDampedColor;
                        buttonTexts[i].text = "Solver: Damped";
                    }
                    else
                    {
                        buttonImages[i].color = defaultColor;
                        buttonTexts[i].text = "Solver: Legacy";
                    }
                }
                else if (id == BUTTON_NAVMESH_BUILDER_TOGGLE)
                {
                    if (navMeshBuilderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
                    {
                        buttonImages[i].color = pathsOnColor;
                        buttonTexts[i].text = "NavMesh: Tiled";
                    }
                    else if (navMeshBuilderMode == NavMeshBuilderMode.FIXED_POINT_GRID)
                    {
                        buttonImages[i].color = solverPbdColor;
                        buttonTexts[i].text = "NavMesh: FixedPoint";
                    }
                    else
                    {
                        buttonImages[i].color = defaultColor;
                        buttonTexts[i].text = "NavMesh: Legacy";
                    }
                }
                else if (id == BUTTON_PATHS_TOGGLE)
                {
                    buttonImages[i].color = interactionSystem.showPaths ? pathsOnColor : defaultColor;
                    buttonTexts[i].text = interactionSystem.showPaths ? "Hide Paths" : "Show Paths";
                }
                else if (id == BUTTON_NAVMESH_TOGGLE)
                {
                    buttonImages[i].color = interactionSystem.showNavMesh ? navMeshOnColor : defaultColor;
                    buttonTexts[i].text = interactionSystem.showNavMesh ? "Hide NavMesh" : "Show NavMesh";
                }
                else if (id == BUTTON_OBSTACLES_TOGGLE)
                {
                    buttonImages[i].color = interactionSystem.showObstacles ? obstaclesOnColor : defaultColor;
                    buttonTexts[i].text = interactionSystem.showObstacles ? "Hide Obstacles" : "Show Obstacles";
                }
                else if (id == BUTTON_RECORD_SNAPSHOTS_TOGGLE)
                {
                    buttonImages[i].color = isRecording ? recordingOnColor : defaultColor;
                    buttonTexts[i].text = isRecording ? "Stop Recording" : "Record";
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
            lastHighlightedPaused = interactionSystem.isPaused;
            lastHighlightedControlAgents = interactionSystem.controlSelectedAgents;
            lastHighlightedShowPaths = interactionSystem.showPaths;
            lastHighlightedShowNavMesh = interactionSystem.showNavMesh;
            lastHighlightedShowObstacles = interactionSystem.showObstacles;
            lastHighlightedRecording = isRecording;
            lastHighlightedCrowdSolverMode = crowdSolverMode;
            lastHighlightedNavMeshBuilderMode = navMeshBuilderMode;
            highlightsInitialized = true;
        }

        public bool IsPointerOverUI(Vector3 screenPos, Camera uiCamera)
        {
            int count = buttonRectTransforms.Count;
            for (int i = 0; i < count; i++)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(buttonRectTransforms[i], screenPos, uiCamera))
                {
                    return true;
                }
            }
            if (gameSpeedSlider.IsPointerOver(screenPos, uiCamera))
            {
                return true;
            }
            return false;
        }

        public void Dispose()
        {
            gameSpeedSlider.Dispose();
        }
    }
}
