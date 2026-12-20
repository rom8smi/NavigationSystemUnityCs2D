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
        public const int BUTTON_CROWD_SOLVER_TOGGLE = -16;
        public const int BUTTON_NAVMESH_BUILDER_TOGGLE = -17;
        public const int BUTTON_OBSTACLES_TOGGLE = -18;
        public const int BUTTON_STEP_ONCE = -19;
        public const int BUTTON_RESET_SCENE = -20;

        public readonly SteppedMultiplierSliderUI gameSpeedSlider = new SteppedMultiplierSliderUI("GameSpeedSliderPanel", "SpeedLabel", "SpeedSlider", "Speed: ");
        public readonly SteppedMultiplierSliderUI sceneScaleSlider = new SteppedMultiplierSliderUI("SceneScaleSliderPanel", "ScaleLabel", "ScaleSlider", "Scale: ");

        readonly List<GameObject> buttonObjects = new List<GameObject>();
        readonly List<RectTransform> buttonRectTransforms = new List<RectTransform>();
        readonly List<Image> buttonImages = new List<Image>();
        readonly List<Text> buttonTexts = new List<Text>();
        readonly List<int> buttonSceneIds = new List<int>();
        readonly List<string> buttonDefaultNames = new List<string>();

        int controlsStartIndex;
        int sliderAfterButtonIndex;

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
        int lastHighlightedCrowdSolverMode;
        int lastHighlightedNavMeshBuilderMode;
        bool highlightsInitialized;
        int pendingActionId;

        public void Create(Transform canvasTransform, Font uiFont)
        {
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
            lastHighlightedCrowdSolverMode = -1;
            lastHighlightedNavMeshBuilderMode = -1;
            highlightsInitialized = false;
            pendingActionId = ACTION_NONE;

            gameSpeedSlider.InitDefaults();
            sceneScaleSlider.InitDefaults();

            // Legacy scenes (top of left column)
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
            AddMenuButtonDefinition("Maze", NavigationTestsSceneIndices.MAZE);
            AddMenuButtonDefinition("ManualAgentController", NavigationTestsSceneIndices.MANUAL_AGENT_CONTROLLER);
            AddMenuButtonDefinition("PathsRendering", NavigationTestsSceneIndices.PATHS_RENDERING);
            AddMenuButtonDefinition("HeadOnPair", NavigationTestsSceneIndices.HEAD_ON_PAIR);
            AddMenuButtonDefinition("OpposingCorridor", NavigationTestsSceneIndices.OPPOSING_CORRIDOR);
            AddMenuButtonDefinition("BuildingDetour", NavigationTestsSceneIndices.BUILDING_DETOUR);
            AddMenuButtonDefinition("DenseCrowdCrossing", NavigationTestsSceneIndices.DENSE_CROWD_CROSSING);

            // New showcase scenes (bottom of left column)
            AddMenuButtonDefinition("MultiPassBattlefield", NavigationTestsSceneIndices.MULTI_PASS_BATTLEFIELD);
            AddMenuButtonDefinition("DynamicTownAndGates", NavigationTestsSceneIndices.DYNAMIC_TOWN_AND_GATES);
            AddMenuButtonDefinition("MixedRadiusRally", NavigationTestsSceneIndices.MIXED_RADIUS_RALLY);
            AddMenuButtonDefinition("StreamingTerrainWindow", NavigationTestsSceneIndices.STREAMING_TERRAIN);
            AddMenuButtonDefinition("LargeScaleBattlefield", NavigationTestsSceneIndices.LARGE_SCALE_BATTLEFIELD);

            // Controls section (right column)
            controlsStartIndex = buttonSceneIds.Count;
            AddMenuButtonDefinition("Pause", BUTTON_PAUSE_TOGGLE);
            AddMenuButtonDefinition("Step 1 Frame", BUTTON_STEP_ONCE);
            AddMenuButtonDefinition("Reset Scene", BUTTON_RESET_SCENE);
            sliderAfterButtonIndex = buttonSceneIds.Count - 1;
            AddMenuButtonDefinition("Control: Camera", BUTTON_CONTROL_MODE_TOGGLE);
            AddMenuButtonDefinition("Solver: Groups", BUTTON_CROWD_SOLVER_TOGGLE);
            AddMenuButtonDefinition("NavMesh: Tiled", BUTTON_NAVMESH_BUILDER_TOGGLE);
            AddMenuButtonDefinition("Show Paths", BUTTON_PATHS_TOGGLE);
            AddMenuButtonDefinition("Hide NavMesh", BUTTON_NAVMESH_TOGGLE);
            AddMenuButtonDefinition("Hide Obstacles", BUTTON_OBSTACLES_TOGGLE);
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

                buttonObjects.Add(btnGo);
                buttonRectTransforms.Add(rect);
                buttonImages.Add(img);
                buttonTexts.Add(txt);
            }

            CreateTelemetryHud(canvasTransform, uiFont);
            sceneScaleSlider.Create(canvasTransform, uiFont);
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
            bgRect.anchoredPosition = new Vector2(8.0f, -8.0f);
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
            string solverCountLabel = "Flow Fields: " + activeFlowFields.ToString();
            if (navigationSystem.agentsMover.crowdSolverMode == CrowdSolverMode.HIERARCHICAL_GROUPS)
            {
                solverName = "Groups";
                solverCountLabel = "Active Groups: " + navigationSystem.agentsMover.hierarchicalGroupCrowdSolver.GetActiveGroupsCount().ToString();
            }
            else if (navigationSystem.agentsMover.crowdSolverMode == CrowdSolverMode.HIERARCHICAL_FLOW)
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
                "NavMesh Tris: " + activeTris.ToString() + " | " + solverCountLabel + "\n" +
                tileLine + "\n" +
                "Tint: Amber=Dirty  Cyan=Walk  Green=Reused";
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

            sceneScaleSlider.ProcessScrollWheel(screenPos, uiCamera, scrollDeltaY);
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
            int totalButtonsCount = buttonRectTransforms.Count;

            // Left column: scene scale slider + flat scenes list below telemetry HUD
            int leftButtonsCount = controlsStartIndex;
            float leftTopY = 122.0f;
            float leftBottomMargin = 8.0f;
            float leftAvailableHeight = MathUtils.Max(1.0f, lastScreenHeight - leftTopY - leftBottomMargin);

            float leftButtonHeight = lastScreenHeight * 0.028f;
            float leftButtonGap = lastScreenHeight * 0.003f;
            float leftSliderHeight = lastScreenHeight * 0.046f;
            float leftTotalHeight =
                leftSliderHeight +
                leftButtonGap +
                leftButtonsCount * leftButtonHeight +
                leftButtonsCount * leftButtonGap;

            if (leftTotalHeight > leftAvailableHeight && leftTotalHeight > 0.0f)
            {
                float scale = leftAvailableHeight / leftTotalHeight;
                leftButtonHeight *= scale;
                leftButtonGap *= scale;
                leftSliderHeight *= scale;
            }

            int leftFontSize = MathUtils.Max(9, MathUtils.RoundToInt(leftButtonHeight * 0.52f));
            float leftBeginX = 0.0f;
            float leftCursorYTopDown = leftTopY;

            sceneScaleSlider.UpdateLayout(leftBeginX, leftCursorYTopDown, width, leftSliderHeight, leftFontSize);
            leftCursorYTopDown += leftSliderHeight + leftButtonGap;

            for (int i = 0; i < leftButtonsCount; i++)
            {
                buttonObjects[i].SetActive(true);
                RectTransform rect = buttonRectTransforms[i];
                rect.anchoredPosition = new Vector2(leftBeginX, -leftCursorYTopDown);
                rect.sizeDelta = new Vector2(width, leftButtonHeight);
                buttonTexts[i].fontSize = leftFontSize;
                leftCursorYTopDown += leftButtonHeight + leftButtonGap;
            }

            // Right column: controls & settings + game speed slider (vertically centered)
            int rightButtonsCount = totalButtonsCount - controlsStartIndex;
            float rightButtonHeight = lastScreenHeight * 0.032f;
            float rightButtonGap = lastScreenHeight * 0.004f;
            float rightSliderHeight = lastScreenHeight * 0.048f;
            float rightTotalHeight =
                rightButtonsCount * rightButtonHeight +
                rightButtonsCount * rightButtonGap +
                rightSliderHeight;

            float rightMaxAllowedHeight = lastScreenHeight * 0.88f;
            if (rightTotalHeight > rightMaxAllowedHeight && rightTotalHeight > 0.0f)
            {
                float scale = rightMaxAllowedHeight / rightTotalHeight;
                rightButtonHeight *= scale;
                rightButtonGap *= scale;
                rightSliderHeight *= scale;
                rightTotalHeight = rightMaxAllowedHeight;
            }

            int rightFontSize = MathUtils.Max(9, MathUtils.RoundToInt(rightButtonHeight * 0.52f));
            float rightBeginX = lastScreenWidth - width;
            float rightCursorYTopDown = 0.5f * lastScreenHeight - 0.5f * rightTotalHeight;

            for (int i = controlsStartIndex; i < totalButtonsCount; i++)
            {
                buttonObjects[i].SetActive(true);
                RectTransform rect = buttonRectTransforms[i];
                rect.anchoredPosition = new Vector2(rightBeginX, -rightCursorYTopDown);
                rect.sizeDelta = new Vector2(width, rightButtonHeight);
                buttonTexts[i].fontSize = rightFontSize;
                rightCursorYTopDown += rightButtonHeight + rightButtonGap;

                if (i == sliderAfterButtonIndex)
                {
                    gameSpeedSlider.UpdateLayout(rightBeginX, rightCursorYTopDown, width, rightSliderHeight, rightFontSize);
                    rightCursorYTopDown += rightSliderHeight + rightButtonGap;
                }
            }
        }

        public void UpdateVisuals(
            int currentScene,
            DemoInteractionSystem interactionSystem,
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
            Color solverGroupsColor = new Color(0.58f, 0.92f, 0.80f, 1.0f);
            Color pathsOnColor = new Color(0.62f, 0.9f, 0.72f, 1.0f);
            Color navMeshOnColor = new Color(0.62f, 0.88f, 0.92f, 1.0f);
            Color obstaclesOnColor = new Color(0.88f, 0.78f, 0.62f, 1.0f);

            int count = buttonSceneIds.Count;
            for (int i = 0; i < count; i++)
            {
                int id = buttonSceneIds[i];
                if (id == BUTTON_PAUSE_TOGGLE)
                {
                    buttonImages[i].color = interactionSystem.isPaused ? pausedColor : defaultColor;
                    buttonTexts[i].text = interactionSystem.isPaused ? "Resume" : "Pause";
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
                    if (crowdSolverMode == CrowdSolverMode.HIERARCHICAL_GROUPS)
                    {
                        buttonImages[i].color = solverGroupsColor;
                        buttonTexts[i].text = "Solver: Groups";
                    }
                    else if (crowdSolverMode == CrowdSolverMode.HIERARCHICAL_FLOW)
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
            if (sceneScaleSlider.IsPointerOver(screenPos, uiCamera))
            {
                return true;
            }
            return false;
        }

        public void Dispose()
        {
            sceneScaleSlider.Dispose();
            gameSpeedSlider.Dispose();
        }
    }
}
