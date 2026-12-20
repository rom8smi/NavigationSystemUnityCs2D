using System.Collections.Generic;
using UnityEngine;

namespace Rts
{
    public class DemoInteractionSystem
    {
        public readonly List<int> selectedAgents = new List<int>();
        readonly List<int> tempTargetIndices = new List<int>();
        public readonly List<Float2> renderPathPoints = new List<Float2>();
        public readonly List<int> renderPathStarts = new List<int>();
        public readonly List<int> renderPathCounts = new List<int>();
        public readonly List<Float2> traceWaypointBuffer = new List<Float2>();
        public readonly List<Float2> cachedPathPoints = new List<Float2>();
        public readonly List<int> cachedPathStarts = new List<int>();
        public readonly List<int> cachedPathCounts = new List<int>();
        public readonly List<Float2> cachedPathDestinations = new List<Float2>();
        public int cachedPathSolverMode;

        bool isSelecting;
        bool isBoxSelecting;
        Vector3 selectDragStartScreen;

        public bool isPaused;
        public bool stepOnceRequested;
        public bool controlSelectedAgents;
        public bool showPaths;
        public bool showNavMesh;
        public bool showObstacles;
        public bool hasManualTarget;
        public Float2 manualTargetPosition;
        float manualControlSpeed;

        public void Start()
        {
            manualControlSpeed = 10.0f;
            isPaused = false;
            stepOnceRequested = false;
            controlSelectedAgents = false;
            cachedPathSolverMode = -1;
            showPaths = false;
            showNavMesh = true;
            showObstacles = true;
            hasManualTarget = false;
            manualTargetPosition = new Float2(0.0f, 0.0f);
            isSelecting = false;
            isBoxSelecting = false;
            selectedAgents.Clear();
        }

        public void OnSceneLoaded(int sceneIndex, NavigationTestsScene scene, UISystem uiSystem)
        {
            selectedAgents.Clear();
            renderPathPoints.Clear();
            renderPathStarts.Clear();
            renderPathCounts.Clear();
            traceWaypointBuffer.Clear();
            cachedPathPoints.Clear();
            cachedPathStarts.Clear();
            cachedPathCounts.Clear();
            cachedPathDestinations.Clear();
            isSelecting = false;
            isBoxSelecting = false;
            uiSystem.SetSelectionBox(Vector3.zero, Vector3.zero, false);

            isPaused = scene.startsPaused;
            stepOnceRequested = false;
            controlSelectedAgents = sceneIndex == NavigationTestsSceneIndices.MANUAL_AGENT_CONTROLLER;
            showPaths = scene.defaultShowPaths;
            showObstacles = scene.defaultShowObstacles;
            hasManualTarget = scene.hasManualTarget;
            manualTargetPosition = scene.manualTargetPosition;
        }

        public void OnSceneRescaled(float linearRatio)
        {
            cachedPathPoints.Clear();
            cachedPathStarts.Clear();
            cachedPathCounts.Clear();
            cachedPathDestinations.Clear();

            if (hasManualTarget)
            {
                manualTargetPosition = manualTargetPosition * linearRatio;
            }
        }

        public void Update(
            NavigationSystem navigationSystem,
            DemoCameraController cameraController,
            UISystem uiSystem,
            bool pointerOverUI,
            float dt)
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
                float threshold = cameraController.panDragThresholdPx;
                if (!isBoxSelecting && dx * dx + dy * dy > threshold * threshold)
                {
                    isBoxSelecting = true;
                }

                if (isBoxSelecting)
                {
                    uiSystem.SetSelectionBox(selectDragStartScreen, Input.mousePosition, true);
                }
            }
            if (Input.GetMouseButtonUp(0) && isSelecting)
            {
                if (isBoxSelecting)
                {
                    SelectAgentsByBox(navigationSystem, cameraController.mainCamera, selectDragStartScreen, Input.mousePosition);
                    uiSystem.SetSelectionBox(Vector3.zero, Vector3.zero, false);
                }
                else if (!pointerOverUI)
                {
                    SelectAgentByClick(navigationSystem, cameraController.mainCamera, Input.mousePosition);
                }

                isSelecting = false;
                isBoxSelecting = false;
            }

            if (Input.GetMouseButtonUp(1))
            {
                if (!cameraController.rightStartedOverUI &&
                    !pointerOverUI &&
                    !cameraController.rmbDraggedThisPress &&
                    selectedAgents.Count > 0)
                {
                    Float2 worldDest = DemoCoordinateUtils.ScreenToSimXz(cameraController.mainCamera, Input.mousePosition);
                    MoveSelectedAgents(navigationSystem, worldDest);
                }
            }

            if (controlSelectedAgents)
            {
                UpdateManualAgentControls(navigationSystem, dt);
            }
        }

        public void RemapSelectedAgents(List<int> newIndices)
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

            int maxNewIdx = -1;
            for (int i = 0; i < newIndicesCount; i++)
            {
                if (newIndices[i] > maxNewIdx)
                {
                    maxNewIdx = newIndices[i];
                }
            }
            int prevCachedCount = cachedPathStarts.Count;
            if (maxNewIdx < 0 || prevCachedCount == 0)
            {
                cachedPathPoints.Clear();
                cachedPathStarts.Clear();
                cachedPathCounts.Clear();
                cachedPathDestinations.Clear();
            }
            else
            {
                int newSize = maxNewIdx + 1;
                List<int> newCachedStarts = new List<int>(newSize);
                List<int> newCachedCounts = new List<int>(newSize);
                List<Float2> newCachedDestinations = new List<Float2>(newSize);
                for (int i = 0; i < newSize; i++)
                {
                    newCachedStarts.Add(-1);
                    newCachedCounts.Add(0);
                    newCachedDestinations.Add(Float2.Zero());
                }
                for (int i = 0; i < newIndicesCount; i++)
                {
                    int mapped = newIndices[i];
                    if (mapped >= 0 && i < prevCachedCount)
                    {
                        newCachedStarts[mapped] = cachedPathStarts[i];
                        newCachedCounts[mapped] = cachedPathCounts[i];
                        newCachedDestinations[mapped] = cachedPathDestinations[i];
                    }
                }
                CollectionsUtils.CopyFrom(cachedPathStarts, newCachedStarts);
                CollectionsUtils.CopyFrom(cachedPathCounts, newCachedCounts);
                CollectionsUtils.CopyFrom(cachedPathDestinations, newCachedDestinations);
            }
        }

        void SelectAgentByClick(NavigationSystem navigationSystem, Camera mainCamera, Vector3 screenPos)
        {
            selectedAgents.Clear();
            Float2 worldClick = DemoCoordinateUtils.ScreenToSimXz(mainCamera, screenPos);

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

        void SelectAgentsByBox(NavigationSystem navigationSystem, Camera mainCamera, Vector3 a, Vector3 b)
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
                    Vector3 screenPos = mainCamera.WorldToScreenPoint(DemoCoordinateUtils.SimToWorld(pos, 0.0f));
                    if (screenPos.x >= minX && screenPos.x <= maxX &&
                        screenPos.y >= minY && screenPos.y <= maxY)
                    {
                        selectedAgents.Add(i);
                    }
                }
            }
        }

        void MoveSelectedAgents(NavigationSystem navigationSystem, Float2 worldDestination)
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
            while (gridCols < selectedCount && (long)gridCols * (long)gridCols < (long)selectedCount)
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

        void UpdateManualAgentControls(NavigationSystem navigationSystem, float dt)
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
    }
}
