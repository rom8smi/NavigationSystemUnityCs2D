using System.Collections.Generic;
using UnityEngine;

namespace Rts
{
    public class MainComponent : MonoBehaviour
    {
        NavigationSystem navigationSystem;
        NavigationTestsSystem navigationTestsSystem;
        DemoCameraController demoCameraController;
        DemoInteractionSystem demoInteractionSystem;
        DemoWorldRenderer demoWorldRenderer;
        UISystem uiSystem;

        void Awake()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;

            Rts.Debug.logCallback = UnityEngine.Debug.Log;
            Rts.Debug.Clear();

            demoCameraController = new DemoCameraController();
            demoCameraController.Start();

            demoWorldRenderer = new DemoWorldRenderer();
            demoWorldRenderer.Start();

            SetupNavigation();

            demoInteractionSystem = new DemoInteractionSystem();
            demoInteractionSystem.Start();

            uiSystem = new UISystem();
            uiSystem.Create(demoCameraController.mainCamera);

            LoadScene(NavigationTestsSceneIndices.BLOCKED_DESTINATION);
        }

        void OnDestroy()
        {
            if (uiSystem != null)
            {
                uiSystem.Dispose();
            }
            if (demoWorldRenderer != null)
            {
                demoWorldRenderer.Dispose();
            }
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
            navigationSystem.Start(agentTypes, false);

            navigationTestsSystem = new NavigationTestsSystem();
            navigationTestsSystem.Start();
            navigationTestsSystem.runNavigationTests = true;
        }

        void HandleMenuAction(int actionId)
        {
            if (actionId == NavigationTestsSceneIndices.FILE_SAVE)
            {
                NavigationFileExport.Save(navigationSystem.obstacles, navigationSystem.paddedWorldBounds);
            }
            else if (actionId == NavigationTestsUISystem.BUTTON_PAUSE_TOGGLE)
            {
                demoInteractionSystem.isPaused = !demoInteractionSystem.isPaused;
                SyncUIVisuals();
            }
            else if (actionId == NavigationTestsUISystem.BUTTON_STEP_ONCE)
            {
                demoInteractionSystem.isPaused = true;
                demoInteractionSystem.stepOnceRequested = true;
                SyncUIVisuals();
            }
            else if (actionId == NavigationTestsUISystem.BUTTON_RESET_SCENE)
            {
                LoadScene(navigationTestsSystem.currentSceneIndex);
            }
            else if (actionId == NavigationTestsUISystem.BUTTON_CONTROL_MODE_TOGGLE)
            {
                demoInteractionSystem.controlSelectedAgents = !demoInteractionSystem.controlSelectedAgents;
                SyncUIVisuals();
            }
            else if (actionId == NavigationTestsUISystem.BUTTON_CROWD_SOLVER_TOGGLE)
            {
                navigationSystem.agentsMover.crowdSolverMode =
                    (navigationSystem.agentsMover.crowdSolverMode + 1) % CrowdSolverMode.COUNT;
                SyncUIVisuals();
                uiSystem.navigationTestsUISystem.UpdateTelemetry(0.0f, navigationSystem, true);
            }
            else if (actionId == NavigationTestsUISystem.BUTTON_NAVMESH_BUILDER_TOGGLE)
            {
                navigationSystem.navMesh.builderMode =
                    (navigationSystem.navMesh.builderMode + 1) % NavMeshBuilderMode.COUNT;
                navigationTestsSystem.RefreshNavMesh(navigationSystem);
                if (navigationSystem.navMeshUpdated)
                {
                    demoWorldRenderer.RebuildNavMesh(navigationSystem.navMesh, navigationSystem.worldBounds);
                    navigationSystem.navMeshUpdated = false;
                }
                navigationSystem.agentsMover.forceWalkableCheckNextStep = true;
                SyncUIVisuals();
                uiSystem.navigationTestsUISystem.UpdateTelemetry(0.0f, navigationSystem, true);
            }
            else if (actionId == NavigationTestsUISystem.BUTTON_PATHS_TOGGLE)
            {
                demoInteractionSystem.showPaths = !demoInteractionSystem.showPaths;
                SyncUIVisuals();
            }
            else if (actionId == NavigationTestsUISystem.BUTTON_NAVMESH_TOGGLE)
            {
                demoInteractionSystem.showNavMesh = !demoInteractionSystem.showNavMesh;
                SyncUIVisuals();
            }
            else if (actionId == NavigationTestsUISystem.BUTTON_OBSTACLES_TOGGLE)
            {
                demoInteractionSystem.showObstacles = !demoInteractionSystem.showObstacles;
                navigationTestsSystem.SetObstaclesVisible(demoInteractionSystem.showObstacles);
                SyncUIVisuals();
            }
            else
            {
                LoadScene(actionId);
            }
        }

        void SyncUIVisuals()
        {
            uiSystem.navigationTestsUISystem.UpdateVisuals(
                navigationTestsSystem.currentSceneIndex,
                demoInteractionSystem,
                navigationSystem.agentsMover.crowdSolverMode,
                navigationSystem.navMesh.builderMode);
        }

        void LoadScene(int sceneIndex)
        {
            navigationTestsSystem.SetSceneToLoad(sceneIndex, navigationSystem);
            navigationTestsSystem.sceneJustLoaded = false;
            navigationTestsSystem.sceneJustRescaled = false;
            uiSystem.navigationTestsUISystem.sceneScaleSlider.SetStep(
                uiSystem.navigationTestsUISystem.sceneScaleSlider.currentStep,
                false);
            demoCameraController.FrameWorldBounds(navigationSystem.worldBounds);
            demoWorldRenderer.SyncGroundPlane(navigationSystem.worldBounds);
            demoInteractionSystem.OnSceneLoaded(sceneIndex, navigationTestsSystem.navigationTestsScene, uiSystem);
            demoWorldRenderer.SyncManualTarget(demoInteractionSystem.hasManualTarget, demoInteractionSystem.manualTargetPosition);
            demoWorldRenderer.RebuildNavMesh(navigationSystem.navMesh, navigationSystem.worldBounds);
            navigationSystem.navMeshUpdated = false;
            SyncUIVisuals();
            uiSystem.navigationTestsUISystem.UpdateTelemetry(0.0f, navigationSystem, true);
        }

        void Update()
        {
            float dt = MathUtils.Min(Time.deltaTime, 1.0f / 30.0f);
            uiSystem.Update(Time.unscaledDeltaTime, Input.mousePosition, demoCameraController.mainCamera, Input.mouseScrollDelta.y);

            int pendingAction = uiSystem.navigationTestsUISystem.ConsumePendingAction();
            if (pendingAction != NavigationTestsUISystem.ACTION_NONE)
            {
                HandleMenuAction(pendingAction);
            }

            bool telemetryForce = false;
            float pendingScale;
            if (uiSystem.navigationTestsUISystem.sceneScaleSlider.ConsumePendingChange(out pendingScale))
            {
                navigationTestsSystem.RescaleCurrentScene(
                    pendingScale,
                    navigationSystem,
                    demoInteractionSystem.selectedAgents);
                if (navigationTestsSystem.sceneJustRescaled)
                {
                    float ratio = navigationTestsSystem.lastRescaleLinearRatio;
                    demoCameraController.ScaleView(ratio);
                    demoInteractionSystem.OnSceneRescaled(ratio);
                    demoWorldRenderer.SyncGroundPlane(navigationSystem.worldBounds);
                    demoWorldRenderer.SyncManualTarget(demoInteractionSystem.hasManualTarget, demoInteractionSystem.manualTargetPosition);
                    demoWorldRenderer.RebuildNavMesh(navigationSystem.navMesh, navigationSystem.worldBounds);
                    navigationSystem.navMeshUpdated = false;
                    navigationTestsSystem.sceneJustRescaled = false;
                    telemetryForce = true;
                }
            }

            bool pointerOverUI = uiSystem.IsPointerOverUI(Input.mousePosition, demoCameraController.mainCamera);

            demoCameraController.Update(pointerOverUI, demoInteractionSystem.controlSelectedAgents, dt);

            if (!demoInteractionSystem.isPaused)
            {
                float effectiveSpeed = MathUtils.Max(
                    SteppedMultiplierSliderUI.MIN_VALUE,
                    uiSystem.navigationTestsUISystem.gameSpeedSlider.currentValue);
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
                float stepDelta = (dt * effectiveSpeed) / (float)substeps;
                for (int s = 0; s < substeps; s++)
                {
                    navigationSystem.Update(stepDelta);
                    navigationTestsSystem.Update(navigationSystem, stepDelta);
                    if (navigationTestsSystem.hadAgentRemovals)
                    {
                        demoInteractionSystem.RemapSelectedAgents(navigationTestsSystem.lastAgentRemovalsNewIndices);
                    }
                }
                if (navigationTestsSystem.navigationTestsScene.streamingEnabled)
                {
                    demoCameraController.ApplyStreamingFollow(
                        navigationTestsSystem.navigationTestsScene.streamingPanVelocity * (stepDelta * (float)substeps));
                }
            }
            else if (demoInteractionSystem.stepOnceRequested)
            {
                float stepDelta = 1.0f / 60.0f;
                demoInteractionSystem.stepOnceRequested = false;
                navigationSystem.Update(stepDelta);
                navigationTestsSystem.Update(navigationSystem, stepDelta);
                if (navigationTestsSystem.hadAgentRemovals)
                {
                    demoInteractionSystem.RemapSelectedAgents(navigationTestsSystem.lastAgentRemovalsNewIndices);
                }
                if (navigationTestsSystem.navigationTestsScene.streamingEnabled)
                {
                    demoCameraController.ApplyStreamingFollow(
                        navigationTestsSystem.navigationTestsScene.streamingPanVelocity * stepDelta);
                }
            }

            if (navigationSystem.navMeshUpdated)
            {
                demoWorldRenderer.SyncGroundPlane(navigationSystem.worldBounds);
                demoWorldRenderer.RebuildNavMesh(navigationSystem.navMesh, navigationSystem.worldBounds);
                navigationSystem.navMeshUpdated = false;
                telemetryForce = true;
            }

            demoInteractionSystem.Update(navigationSystem, demoCameraController, uiSystem, pointerOverUI, dt);
            demoWorldRenderer.Render(navigationSystem, navigationTestsSystem, demoInteractionSystem);
            uiSystem.navigationTestsUISystem.UpdateTelemetry(Time.unscaledDeltaTime, navigationSystem, telemetryForce);
        }
    }
}
