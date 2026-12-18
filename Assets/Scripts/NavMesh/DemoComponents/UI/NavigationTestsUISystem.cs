using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Rts
{
    public class NavigationTestsUISystem
    {
        public const int ACTION_NONE = int.MinValue;
        public const int BUTTON_PAUSE_TOGGLE = -10;
        public const int BUTTON_PATHS_TOGGLE = -11;
        public const int BUTTON_CONTROL_MODE_TOGGLE = -12;
        public const int BUTTON_NAVMESH_TOGGLE = -13;
        public const int BUTTON_RECORD_SNAPSHOTS_TOGGLE = -14;
        public const int BUTTON_CLEAR_RECORDINGS = -15;
        public const int BUTTON_CROWD_SOLVER_TOGGLE = -16;
        public const int BUTTON_NAVMESH_BUILDER_TOGGLE = -17;
        public const int BUTTON_OBSTACLES_TOGGLE = -18;
        public const int BUTTON_STEP_ONCE = -19;
        public const int BUTTON_RESET_SCENE = -20;
        public const int BUTTON_LEGACY_SCENES_TOGGLE = -21;

        public readonly GameSpeedSliderUI gameSpeedSlider = new GameSpeedSliderUI();

        readonly List<GameObject> buttonObjects = new List<GameObject>();
        readonly List<RectTransform> buttonRectTransforms = new List<RectTransform>();
        readonly List<Image> buttonImages = new List<Image>();
        readonly List<Text> buttonTexts = new List<Text>();
        readonly List<int> buttonSceneIds = new List<int>();
        readonly List<string> buttonDefaultNames = new List<string>();
        readonly List<bool> buttonIsLegacy = new List<bool>();

        int controlsStartIndex;
        int sliderAfterButtonIndex;
        public bool legacyScenesExpanded;

        Text telemetryText;
        float telemetryTimer;
        float telemetryFpsAccum;
        int telemetryFpsFrames;
        int telemetryLastFps;

        int lastScreenWidth;
        int lastScreenHeight;
        int lastHighlightedSceneIndex;
        bool lastHighlightedPaused;
        bool lastHighlightedControlAgents;
        bool lastHighlightedShowPaths;
        bool lastHighlightedShowNavMesh;
        bool lastHighlightedShowObstacles;
        bool lastHighlightedRecording;
        bool lastHighlightedLegacyExpanded;
        int lastHighlightedCrowdSolverMode;
        int lastHighlightedNavMeshBuilderMode;
        bool highlightsInitialized;
        int pendingActionId;

        public void Create(Transform canvasTransform, Font uiFont)
        {
            legacyScenesExpanded = false;
            telemetryTimer = 0.0f;
            telemetryFpsAccum = 0.0f;
            telemetryFpsFrames = 0;
            telemetryLastFps = 0;

            lastHighlightedSceneIndex = -1;
            lastHighlightedPaused = false;
            lastHighlightedControlAgents = false;
            lastHighlightedShowPaths = false;
            lastHighlightedShowNavMesh = true;
            lastHighlightedShowObstacles = true;
            lastHighlightedRecording = false;
            lastHighlightedLegacyExpanded = false;
            lastHighlightedCrowdSolverMode = -1;
            lastHighlightedNavMeshBuilderMode = -1;
            highlightsInitialized = false;
            pendingActionId = ACTION_NONE;

            gameSpeedSlider.InitDefaults();

            // Showcase & Interactive scenes
            AddMenuButtonDefinition("MultiPassBattlefield", NavigationTestsSceneIndices.MULTI_PASS_BATTLEFIELD, false);
            AddMenuButtonDefinition("DynamicTownAndGates", NavigationTestsSceneIndices.DYNAMIC_TOWN_AND_GATES, false);
            AddMenuButtonDefinition("MixedRadiusRally", NavigationTestsSceneIndices.MIXED_RADIUS_RALLY, false);
            AddMenuButtonDefinition("StreamingTerrainWindow", NavigationTestsSceneIndices.STREAMING_TERRAIN, false);
            AddMenuButtonDefinition("LargeScaleBattlefield", NavigationTestsSceneIndices.LARGE_SCALE_BATTLEFIELD, false);
            AddMenuButtonDefinition("ManualAgentController", NavigationTestsSceneIndices.MANUAL_AGENT_CONTROLLER, false);
            AddMenuButtonDefinition("PathsRendering", NavigationTestsSceneIndices.PATHS_RENDERING, false);

            // Collapsible Legacy Scenes section (hidden by default)
            AddMenuButtonDefinition("Legacy Scenes [>]", BUTTON_LEGACY_SCENES_TOGGLE, false);
            AddMenuButtonDefinition("BlockedDestination", NavigationTestsSceneIndices.BLOCKED_DESTINATION, true);
            AddMenuButtonDefinition("BlockedDestinationWithBridge", NavigationTestsSceneIndices.BLOCKED_DESTINATION_WITH_BRIDGE, true);
            AddMenuButtonDefinition("CentralPassage", NavigationTestsSceneIndices.CENTRAL_PASSAGE, true);
            AddMenuButtonDefinition("ChainedObstacles", NavigationTestsSceneIndices.CHAINED_OBSTACLES, true);
            AddMenuButtonDefinition("Circles", NavigationTestsSceneIndices.CIRCLES, true);
            AddMenuButtonDefinition("RectangleSpawners", NavigationTestsSceneIndices.RECTANGLE_SPAWNERS, true);
            AddMenuButtonDefinition("RectangleSpawnersCircleObstacles", NavigationTestsSceneIndices.RECTANGLE_SPAWNERS_CIRCLE_OBSTACLES, true);
            AddMenuButtonDefinition("RectangleSpawnersWithObstacles", NavigationTestsSceneIndices.RECTANGLE_SPAWNERS_WITH_OBSTACLES, true);
            AddMenuButtonDefinition("RandomDynamicObstacles", NavigationTestsSceneIndices.RANDOM_DYNAMIC_OBSTACLES, true);
            AddMenuButtonDefinition("RandomObstacles", NavigationTestsSceneIndices.RANDOM_OBSTACLES, true);
            AddMenuButtonDefinition("RandomRotatedObstacles", NavigationTestsSceneIndices.RANDOM_ROTATED_OBSTACLES, true);
            AddMenuButtonDefinition("Spiral", NavigationTestsSceneIndices.SPIRAL, true);
            AddMenuButtonDefinition("HeadOnPair", NavigationTestsSceneIndices.HEAD_ON_PAIR, true);
            AddMenuButtonDefinition("OpposingCorridor", NavigationTestsSceneIndices.OPPOSING_CORRIDOR, true);
            AddMenuButtonDefinition("BuildingDetour", NavigationTestsSceneIndices.BUILDING_DETOUR, true);
            AddMenuButtonDefinition("DenseCrowdCrossing", NavigationTestsSceneIndices.DENSE_CROWD_CROSSING, true);

            // Controls section
            controlsStartIndex = buttonSceneIds.Count;
            AddMenuButtonDefinition("Pause", BUTTON_PAUSE_TOGGLE, false);
            AddMenuButtonDefinition("Step 1 Frame", BUTTON_STEP_ONCE, false);
            AddMenuButtonDefinition("Reset Scene", BUTTON_RESET_SCENE, false);
            sliderAfterButtonIndex = buttonSceneIds.Count - 1;
            AddMenuButtonDefinition("Control: Camera", BUTTON_CONTROL_MODE_TOGGLE, false);
            AddMenuButtonDefinition("Solver: Flow", BUTTON_CROWD_SOLVER_TOGGLE, false);
            AddMenuButtonDefinition("NavMesh: Tiled", BUTTON_NAVMESH_BUILDER_TOGGLE, false);
            AddMenuButtonDefinition("Show Paths", BUTTON_PATHS_TOGGLE, false);
            AddMenuButtonDefinition("Hide NavMesh", BUTTON_NAVMESH_TOGGLE, false);
            AddMenuButtonDefinition("Hide Obstacles", BUTTON_OBSTACLES_TOGGLE, false);
            AddMenuButtonDefinition("Record", BUTTON_RECORD_SNAPSHOTS_TOGGLE, false);
            AddMenuButtonDefinition("Clear Recordings", BUTTON_CLEAR_RECORDINGS, false);
            AddMenuButtonDefinition("FileSave", NavigationTestsSceneIndices.FILE_SAVE, false);
            AddMenuButtonDefinition("FileLoad", NavigationTestsSceneIndices.FILE_LOAD, false);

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

                buttonObjects.Add(btnGo);
                buttonRectTransforms.Add(rect);
                buttonImages.Add(img);
                buttonTexts.Add(txt);
            }

            CreateTelemetryHud(canvasTransform, uiFont);
            gameSpeedSlider.Create(canvasTransform, uiFont);
            UpdateLayout();
        }

        void CreateTelemetryHud(Transform canvasTransform, Font uiFont)
        {
            GameObject bgGo = new GameObject("TelemetryHud");
            bgGo.transform.SetParent(canvasTransform, false);
            RectTransform bgRect = bgGo.AddComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0.0f, 1.0f);
            bgRect.anchorMax = new Vector2(0.0f, 1.0f);
            bgRect.pivot = new Vector2(0.0f, 1.0f);
            bgRect.anchoredPosition = new Vector2(8.0f, -46.0f);
            bgRect.sizeDelta = new Vector2(334.0f, 106.0f);

            Image bgImg = bgGo.AddComponent<Image>();
            bgImg.color = new Color(0.08f, 0.10f, 0.13f, 0.78f);
            bgImg.raycastTarget = false;

            GameObject textGo = new GameObject("TelemetryText");
            textGo.transform.SetParent(bgGo.transform, false);
            RectTransform textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(8.0f, 4.0f);
            textRect.offsetMax = new Vector2(-8.0f, -6.0f);

            telemetryText = textGo.AddComponent<Text>();
            telemetryText.font = uiFont;
            telemetryText.fontSize = 13;
            telemetryText.color = new Color(0.95f, 0.97f, 1.0f, 1.0f);
            telemetryText.alignment = TextAnchor.UpperLeft;
            telemetryText.horizontalOverflow = HorizontalWrapMode.Overflow;
            telemetryText.verticalOverflow = VerticalWrapMode.Overflow;
            telemetryText.raycastTarget = false;
            telemetryText.text = "Telemetry initializing...";
        }

        public void UpdateTelemetry(float unscaledDt, NavigationSystem navigationSystem, bool forceRefresh)
        {
            telemetryFpsAccum += unscaledDt;
            telemetryFpsFrames++;
            if (telemetryFpsAccum >= 0.5f)
            {
                telemetryLastFps = MathUtils.RoundToInt((float)telemetryFpsFrames / telemetryFpsAccum);
                telemetryFpsAccum = 0.0f;
                telemetryFpsFrames = 0;
            }

            telemetryTimer += unscaledDt;
            if (!forceRefresh && telemetryTimer < 0.2f)
            {
                return;
            }
            telemetryTimer = 0.0f;
            if (telemetryText == null)
            {
                return;
            }

            int agentsCount = navigationSystem.agents.Count;
            int agentTypesCount = navigationSystem.agentTypes.Count;
            int dynamicCount = 0;
            int settledCount = 0;
            for (int i = 0; i < agentsCount; i++)
            {
                int typeIdx = navigationSystem.agents[i].agentTypeIndex;
                if (typeIdx >= 0 && typeIdx < agentTypesCount && !navigationSystem.agentTypes[typeIdx].isStatic)
                {
                    dynamicCount++;
                    if (!navigationSystem.agents[i].followingPath &&
                        !navigationSystem.agents[i].searchPathLater &&
                        !navigationSystem.agents[i].destinationUpdateNeeded)
                    {
                        settledCount++;
                    }
                }
            }
            int settledPct = dynamicCount > 0 ? MathUtils.RoundToInt((100.0f * (float)settledCount) / (float)dynamicCount) : 0;

            int activeTris = navigationSystem.navMesh.GetActiveTrianglesCount();
            int activeFlowFields = 0;
            List<NavMeshFlowField> fields = navigationSystem.agentsMover.hierarchicalCrowdSolver.flowFieldManager.flowFields;
            int fieldsCount = fields.Count;
            for (int i = 0; i < fieldsCount; i++)
            {
                if (fields[i].activeAgentsCount > 0)
                {
                    activeFlowFields++;
                }
            }

            string solverName = "Legacy";
            if (navigationSystem.agentsMover.crowdSolverMode == CrowdSolverMode.HIERARCHICAL_FLOW)
            {
                solverName = "Flow";
            }
            else if (navigationSystem.agentsMover.crowdSolverMode == CrowdSolverMode.PBD_CPA)
            {
                solverName = "PBD";
            }
            else if (navigationSystem.agentsMover.crowdSolverMode == CrowdSolverMode.DAMPED_FORCE)
            {
                solverName = "Damped";
            }

            string builderName = "Legacy";
            if (navigationSystem.navMesh.builderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
            {
                builderName = "Tiled";
            }
            else if (navigationSystem.navMesh.builderMode == NavMeshBuilderMode.FIXED_POINT_GRID)
            {
                builderName = "FixedPt";
            }

            string tileLine = "Tiles: non-tiled";
            if (navigationSystem.navMesh.builderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
            {
                int dirtyCount = navigationSystem.navMesh.tiledFixedPointBuilder.lastDirtyTilesCount;
                int walkCount = navigationSystem.navMesh.tiledFixedPointBuilder.lastWalkabilityOnlyTilesCount;
                int reusedCount = navigationSystem.navMesh.tiledFixedPointBuilder.lastReusedTilesCount;
                tileLine =
                    "Tiles: " + dirtyCount.ToString() + " dirty | " +
                    walkCount.ToString() + " walk | " +
                    reusedCount.ToString() + " reused";
            }

            telemetryText.text =
                "FPS: " + telemetryLastFps.ToString() + " | " + solverName + " | " + builderName + "\n" +
                "Agents: " + dynamicCount.ToString() + " | Settled: " + settledCount.ToString() + " (" + settledPct.ToString() + "%)\n" +
                "NavMesh Tris: " + activeTris.ToString() + " | Flow Fields: " + activeFlowFields.ToString() + "\n" +
                tileLine + "\n" +
                "Tint: Amber=Dirty  Cyan=Walk  Green=Reused";
        }

        void AddMenuButtonDefinition(string label, int actionId, bool isLegacy)
        {
            buttonDefaultNames.Add(label);
            buttonSceneIds.Add(actionId);
            buttonIsLegacy.Add(isLegacy);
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
            float sectionGap = lastScreenHeight * 0.014f;
            float sliderHeight = lastScreenHeight * 0.046f;

            int count = buttonRectTransforms.Count;
            int visibleCount = 0;
            for (int i = 0; i < count; i++)
            {
                if (!buttonIsLegacy[i] || legacyScenesExpanded)
                {
                    visibleCount++;
                }
            }

            float totalHeight = visibleCount * height + visibleCount * gap + sectionGap + sliderHeight;
            float maxAllowedHeight = lastScreenHeight * 0.96f;
            if (totalHeight > maxAllowedHeight && totalHeight > 0.0f)
            {
                float scale = maxAllowedHeight / totalHeight;
                height *= scale;
                gap *= scale;
                sectionGap *= scale;
                sliderHeight *= scale;
                totalHeight = maxAllowedHeight;
            }

            float beginX = lastScreenWidth - width;
            float cursorYTopDown = 0.5f * lastScreenHeight - 0.5f * totalHeight;
            int fontSize = MathUtils.Max(9, MathUtils.RoundToInt(height * 0.52f));

            for (int i = 0; i < count; i++)
            {
                bool showElement = !buttonIsLegacy[i] || legacyScenesExpanded;
                buttonObjects[i].SetActive(showElement);
                if (showElement)
                {
                    if (i == controlsStartIndex)
                    {
                        cursorYTopDown += sectionGap;
                    }

                    RectTransform rect = buttonRectTransforms[i];
                    rect.anchoredPosition = new Vector2(beginX, -cursorYTopDown);
                    rect.sizeDelta = new Vector2(width, height);
                    buttonTexts[i].fontSize = fontSize;

                    cursorYTopDown += height + gap;

                    if (i == sliderAfterButtonIndex)
                    {
                        gameSpeedSlider.UpdateLayout(beginX, cursorYTopDown, width, sliderHeight, fontSize);
                        cursorYTopDown += sliderHeight + gap;
                    }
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
                lastHighlightedLegacyExpanded == legacyScenesExpanded &&
                lastHighlightedCrowdSolverMode == crowdSolverMode &&
                lastHighlightedNavMeshBuilderMode == navMeshBuilderMode)
            {
                return;
            }

            Color defaultColor = new Color(0.8f, 0.8f, 0.8f, 1.0f);
            Color activeSceneColor = new Color(0.65f, 0.82f, 1.0f, 1.0f);
            Color legacyHeaderColor = new Color(0.72f, 0.74f, 0.78f, 1.0f);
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
                else if (id == BUTTON_LEGACY_SCENES_TOGGLE)
                {
                    buttonImages[i].color = legacyHeaderColor;
                    buttonTexts[i].text = legacyScenesExpanded ? "Legacy Scenes [v]" : "Legacy Scenes [>]";
                }
                else if (id == BUTTON_STEP_ONCE || id == BUTTON_RESET_SCENE)
                {
                    buttonImages[i].color = defaultColor;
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
            lastHighlightedLegacyExpanded = legacyScenesExpanded;
            lastHighlightedCrowdSolverMode = crowdSolverMode;
            lastHighlightedNavMeshBuilderMode = navMeshBuilderMode;
            highlightsInitialized = true;
        }

        public bool IsPointerOverUI(Vector3 screenPos, Camera uiCamera)
        {
            int count = buttonRectTransforms.Count;
            for (int i = 0; i < count; i++)
            {
                if (buttonObjects[i].activeSelf &&
                    RectTransformUtility.RectangleContainsScreenPoint(buttonRectTransforms[i], screenPos, uiCamera))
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
