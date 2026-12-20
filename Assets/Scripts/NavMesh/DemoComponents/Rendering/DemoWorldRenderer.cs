using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Rts
{
    public class DemoWorldRenderer
    {
        readonly DemoMeshBuilder meshBuilder = new DemoMeshBuilder();
        readonly PlaneNavMeshDrawer planeNavMeshDrawer = new PlaneNavMeshDrawer();

        GameObject groundPlaneObject;
        GameObject manualTargetObject;

        Mesh capsuleMesh;
        Mesh boxMesh;
        Mesh xzQuadMesh;

        Mesh selectionMarksMesh;
        Mesh pathLinesMesh;
        Mesh pathWaypointsMesh;
        Mesh groupPathLinesMesh;
        Mesh groupYieldPathLinesMesh;
        Mesh groupPathWaypointsMesh;

        Material groundMaterial;
        Material walkableEdgesMaterial;
        Material unwalkableEdgesMaterial;
        Material selectionMarksMaterial;
        Material pathLinesMaterial;
        Material pathWaypointsMaterial;
        Material groupPathLinesMaterial;
        Material groupYieldPathLinesMaterial;
        Material groupPathWaypointsMaterial;
        Material manualTargetMaterial;
        Material defaultObstacleMaterial;
        Material gateClosedMaterial;
        Material gateOpenMaterial;
        Material dirtyFillMaterial;
        Material walkFillMaterial;
        Material reusedFillMaterial;
        Material dirtyBorderMaterial;
        Material walkBorderMaterial;
        Material reusedBorderMaterial;
        Matrix4x4[] gateClosedMatrixBuffer;
        Matrix4x4[] gateOpenMatrixBuffer;

        Dictionary<int, Material> colorInstancedMaterials;
        Dictionary<int, List<Matrix4x4>> agentBatchesByColorKey;
        List<int> activeColorKeys;
        Matrix4x4[] instancedMatrixBuffer;
        List<Material> createdMaterials;
        readonly List<int> tempPathAgentIndices = new List<int>();

        public void Start()
        {
            colorInstancedMaterials = new Dictionary<int, Material>();
            agentBatchesByColorKey = new Dictionary<int, List<Matrix4x4>>();
            activeColorKeys = new List<int>();
            instancedMatrixBuffer = new Matrix4x4[1023];
            gateClosedMatrixBuffer = new Matrix4x4[1023];
            gateOpenMatrixBuffer = new Matrix4x4[1023];
            createdMaterials = new List<Material>();

            GameObject tempCapsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsuleMesh = tempCapsule.GetComponent<MeshFilter>().sharedMesh;
            UnityEngine.Object.DestroyImmediate(tempCapsule);

            GameObject tempCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            boxMesh = tempCube.GetComponent<MeshFilter>().sharedMesh;
            UnityEngine.Object.DestroyImmediate(tempCube);

            xzQuadMesh = DemoMeshBuilder.CreateXzUnitQuadMesh();

            selectionMarksMesh = DemoMeshBuilder.CreateDynamicMesh("SelectionMarksMesh");
            pathLinesMesh = DemoMeshBuilder.CreateDynamicMesh("PathLinesMesh");
            pathWaypointsMesh = DemoMeshBuilder.CreateDynamicMesh("PathWaypointsMesh");
            groupPathLinesMesh = DemoMeshBuilder.CreateDynamicMesh("GroupPathLinesMesh");
            groupYieldPathLinesMesh = DemoMeshBuilder.CreateDynamicMesh("GroupYieldPathLinesMesh");
            groupPathWaypointsMesh = DemoMeshBuilder.CreateDynamicMesh("GroupPathWaypointsMesh");

            groundMaterial = CreateLitMaterial(new Color(0.5f, 0.6f, 0.2f, 1.0f), false);
            walkableEdgesMaterial = CreateUnlitMaterial(new Color(0.0f, 0.4f, 0.8f, 1.0f));
            unwalkableEdgesMaterial = CreateUnlitMaterial(new Color(0.8f, 0.4f, 0.0f, 1.0f));
            selectionMarksMaterial = CreateUnlitMaterial(new Color(1.0f, 0.95f, 0.1f, 1.0f));
            pathLinesMaterial = CreateUnlitMaterial(new Color(0.05f, 0.05f, 0.05f, 1.0f));
            pathWaypointsMaterial = CreateUnlitMaterial(new Color(0.95f, 0.15f, 0.15f, 1.0f));
            groupPathLinesMaterial = CreateUnlitMaterial(new Color(0.05f, 0.78f, 0.95f, 1.0f));
            groupYieldPathLinesMaterial = CreateUnlitMaterial(new Color(1.0f, 0.55f, 0.10f, 1.0f));
            groupPathWaypointsMaterial = CreateUnlitMaterial(new Color(1.0f, 0.85f, 0.10f, 1.0f));
            manualTargetMaterial = CreateUnlitMaterial(new Color(1.0f, 0.1f, 0.8f, 1.0f));
            defaultObstacleMaterial = GetOrCreateInstancedMaterial(new Float3Data(0.53f, 0.42f, 0.235f));
            gateClosedMaterial = GetOrCreateInstancedMaterial(new Float3Data(0.32f, 0.28f, 0.34f));
            gateOpenMaterial = GetOrCreateInstancedMaterial(new Float3Data(0.20f, 0.62f, 0.36f));
            dirtyFillMaterial = CreateTransparentUnlitMaterial(new Color(1.0f, 0.58f, 0.08f, 0.24f));
            walkFillMaterial = CreateTransparentUnlitMaterial(new Color(0.08f, 0.85f, 0.98f, 0.24f));
            reusedFillMaterial = CreateTransparentUnlitMaterial(new Color(0.15f, 0.82f, 0.35f, 0.09f));
            dirtyBorderMaterial = CreateTransparentUnlitMaterial(new Color(1.0f, 0.65f, 0.08f, 0.90f));
            walkBorderMaterial = CreateTransparentUnlitMaterial(new Color(0.10f, 0.90f, 1.0f, 0.92f));
            reusedBorderMaterial = CreateTransparentUnlitMaterial(new Color(0.22f, 0.78f, 0.38f, 0.55f));

            planeNavMeshDrawer.Start(
                walkableEdgesMaterial,
                unwalkableEdgesMaterial,
                dirtyFillMaterial,
                walkFillMaterial,
                reusedFillMaterial,
                dirtyBorderMaterial,
                walkBorderMaterial,
                reusedBorderMaterial);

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

        public void SyncManualTarget(bool hasManualTarget, Float2 manualTargetPosition)
        {
            if (manualTargetObject != null)
            {
                manualTargetObject.SetActive(hasManualTarget);
                if (hasManualTarget)
                {
                    manualTargetObject.transform.position = DemoCoordinateUtils.SimToWorld(manualTargetPosition, 1.0f);
                }
            }
        }

        public void SyncGroundPlane(AABB worldBounds)
        {
            if (groundPlaneObject != null)
            {
                float spanX = MathUtils.Max(100.0f, worldBounds.maxX - worldBounds.minX);
                float spanY = MathUtils.Max(100.0f, worldBounds.maxY - worldBounds.minY);
                float centerX = 0.5f * (worldBounds.minX + worldBounds.maxX);
                float centerY = 0.5f * (worldBounds.minY + worldBounds.maxY);
                groundPlaneObject.transform.position = DemoCoordinateUtils.SimToWorld(new Float2(centerX, centerY), 0.0f);
                groundPlaneObject.transform.localScale = new Vector3(spanX, 1.0f, spanY);
            }
        }

        public void RebuildNavMesh(NavMesh navMesh, AABB worldBounds)
        {
            float worldSpan = MathUtils.Max(100.0f, MathUtils.Max(worldBounds.maxX - worldBounds.minX, worldBounds.maxY - worldBounds.minY));
            planeNavMeshDrawer.Rebuild(navMesh, meshBuilder, worldSpan);
        }

        public void Render(
            NavigationSystem navigationSystem,
            NavigationTestsSystem navigationTestsSystem,
            DemoInteractionSystem interactionSystem)
        {
            if (manualTargetObject != null && interactionSystem.hasManualTarget)
            {
                manualTargetObject.transform.position = DemoCoordinateUtils.SimToWorld(interactionSystem.manualTargetPosition, 1.0f);
            }

            planeNavMeshDrawer.Draw(interactionSystem.showNavMesh);

            // Draw Obstacles & Gates (GPU-instanced batches)
            List<VisibleObstacleData> visibleObstacles = navigationTestsSystem.visibleObstacles;
            int obstaclesCount = visibleObstacles.Count;
            if (interactionSystem.showObstacles && obstaclesCount > 0)
            {
                int batchCount = 0;
                int closedGateCount = 0;
                int openGateCount = 0;
                for (int i = 0; i < obstaclesCount; i++)
                {
                    VisibleObstacleData obs = visibleObstacles[i];
                    Quaternion rot = Quaternion.Euler(0.0f, -obs.rotation * MathUtils.Rad2Deg(), 0.0f);
                    if (obs.isGate)
                    {
                        if (obs.isGateOpen)
                        {
                            gateOpenMatrixBuffer[openGateCount] = Matrix4x4.TRS(
                                DemoCoordinateUtils.SimToWorld(obs.center, 0.04f),
                                rot,
                                new Vector3(obs.size.x, 0.08f, obs.size.z));
                            openGateCount++;
                            if (openGateCount == 1023)
                            {
                                Graphics.DrawMeshInstanced(boxMesh, 0, gateOpenMaterial, gateOpenMatrixBuffer, openGateCount, null, ShadowCastingMode.Off, false);
                                openGateCount = 0;
                            }
                        }
                        else
                        {
                            gateClosedMatrixBuffer[closedGateCount] = Matrix4x4.TRS(
                                DemoCoordinateUtils.SimToWorld(obs.center, obs.size.y * 0.5f),
                                rot,
                                new Vector3(obs.size.x, obs.size.y, obs.size.z));
                            closedGateCount++;
                            if (closedGateCount == 1023)
                            {
                                Graphics.DrawMeshInstanced(boxMesh, 0, gateClosedMaterial, gateClosedMatrixBuffer, closedGateCount, null, ShadowCastingMode.Off, false);
                                closedGateCount = 0;
                            }
                        }
                    }
                    else
                    {
                        instancedMatrixBuffer[batchCount] = Matrix4x4.TRS(
                            DemoCoordinateUtils.SimToWorld(obs.center, 1.0f),
                            rot,
                            new Vector3(obs.size.x, obs.size.y, obs.size.z));
                        batchCount++;

                        if (batchCount == 1023)
                        {
                            Graphics.DrawMeshInstanced(boxMesh, 0, defaultObstacleMaterial, instancedMatrixBuffer, batchCount, null, ShadowCastingMode.Off, false);
                            batchCount = 0;
                        }
                    }
                }
                if (batchCount > 0)
                {
                    Graphics.DrawMeshInstanced(boxMesh, 0, defaultObstacleMaterial, instancedMatrixBuffer, batchCount, null, ShadowCastingMode.Off, false);
                }
                if (closedGateCount > 0)
                {
                    Graphics.DrawMeshInstanced(boxMesh, 0, gateClosedMaterial, gateClosedMatrixBuffer, closedGateCount, null, ShadowCastingMode.Off, false);
                }
                if (openGateCount > 0)
                {
                    Graphics.DrawMeshInstanced(boxMesh, 0, gateOpenMaterial, gateOpenMatrixBuffer, openGateCount, null, ShadowCastingMode.Off, false);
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
                float yOffset = 1.0f + (float)(i & 31) * 0.001f;
                list.Add(Matrix4x4.TRS(DemoCoordinateUtils.SimToWorld(pos, yOffset), Quaternion.identity, scale));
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
            meshBuilder.ClearBuffers();
            int selectedCount = interactionSystem.selectedAgents.Count;
            for (int i = 0; i < selectedCount; i++)
            {
                int idx = interactionSystem.selectedAgents[i];
                if (idx >= 0 && idx < agentsCount)
                {
                    int typeIdx = navigationSystem.agents[idx].agentTypeIndex;
                    float diameter = navigationSystem.agentTypes[typeIdx].radius * 2.8f;
                    meshBuilder.AppendCircleDisc(DemoCoordinateUtils.SimToWorld(navigationSystem.agentPositions[idx], 0.25f), diameter, 24);
                }
            }
            selectionMarksMesh.Clear();
            if (meshBuilder.tempVertices.Count > 0)
            {
                meshBuilder.ApplyToMesh(selectionMarksMesh);
                Graphics.DrawMesh(selectionMarksMesh, Matrix4x4.identity, selectionMarksMaterial, 0, null, 0, null, ShadowCastingMode.Off, false);
            }

            // Draw agent paths + waypoints
            int currentSolverMode = navigationSystem.agentsMover.crowdSolverMode;
            bool useGroupPaths = (currentSolverMode == CrowdSolverMode.HIERARCHICAL_GROUPS);
            tempPathAgentIndices.Clear();
            if (interactionSystem.showPaths)
            {
                for (int i = 0; i < agentsCount; i++)
                {
                    if (navigationSystem.agents[i].followingPath)
                    {
                        if (!useGroupPaths || !navigationSystem.agentsMover.hierarchicalGroupCrowdSolver.IsGroupSteeredAgent(i))
                        {
                            tempPathAgentIndices.Add(i);
                        }
                    }
                }
            }
            else if (selectedCount > 0)
            {
                for (int i = 0; i < selectedCount; i++)
                {
                    int idx = interactionSystem.selectedAgents[i];
                    if (idx >= 0 && idx < agentsCount && navigationSystem.agents[idx].followingPath)
                    {
                        tempPathAgentIndices.Add(idx);
                    }
                }
            }

            int pathAgentsCount = tempPathAgentIndices.Count;
            interactionSystem.renderPathPoints.Clear();
            interactionSystem.renderPathStarts.Resize(pathAgentsCount);
            interactionSystem.renderPathCounts.Resize(pathAgentsCount);
            if (interactionSystem.cachedPathSolverMode != currentSolverMode)
            {
                interactionSystem.cachedPathPoints.Clear();
                interactionSystem.cachedPathStarts.Clear();
                interactionSystem.cachedPathCounts.Clear();
                interactionSystem.cachedPathDestinations.Clear();
                interactionSystem.cachedPathSolverMode = currentSolverMode;
            }
            bool useHierarchicalTrace = (currentSolverMode == CrowdSolverMode.HIERARCHICAL_FLOW);
            int cachedSlotsCount = interactionSystem.cachedPathStarts.Count;
            int cachedPointsCount = interactionSystem.cachedPathPoints.Count;

            for (int i = 0; i < pathAgentsCount; i++)
            {
                int idx = tempPathAgentIndices[i];
                int start = interactionSystem.renderPathPoints.Count;
                interactionSystem.renderPathStarts[i] = start;

                if (useHierarchicalTrace)
                {
                    bool traced =
                        navigationSystem.agentsMover.hierarchicalCrowdSolver.IsFlowFieldAgent(idx) &&
                        navigationSystem.agentsMover.hierarchicalCrowdSolver.TraceFlowFieldPath(
                            idx,
                            navigationSystem.agentPositions[idx],
                            navigationSystem.agents[idx],
                            navigationSystem.navMesh,
                            interactionSystem.traceWaypointBuffer);
                    if (traced)
                    {
                        int traceCount = interactionSystem.traceWaypointBuffer.Count;
                        for (int w = 0; w < traceCount; w++)
                        {
                            interactionSystem.renderPathPoints.Add(interactionSystem.traceWaypointBuffer[w]);
                        }
                    }
                    else
                    {
                        int wpCount = navigationSystem.agents[idx].waypoints.Count;
                        bool usedCachedHold = false;
                        if (idx >= 0 &&
                            idx < cachedSlotsCount &&
                            interactionSystem.cachedPathStarts[idx] >= 0 &&
                            interactionSystem.cachedPathCounts[idx] > 0 &&
                            interactionSystem.cachedPathStarts[idx] + interactionSystem.cachedPathCounts[idx] <= cachedPointsCount &&
                            interactionSystem.cachedPathDestinations[idx].x == navigationSystem.agents[idx].destination.x &&
                            interactionSystem.cachedPathDestinations[idx].y == navigationSystem.agents[idx].destination.y &&
                            wpCount <= 1)
                        {
                            int cStart = interactionSystem.cachedPathStarts[idx];
                            int cCount = interactionSystem.cachedPathCounts[idx];
                            for (int w = 0; w < cCount; w++)
                            {
                                interactionSystem.renderPathPoints.Add(interactionSystem.cachedPathPoints[cStart + w]);
                            }
                            usedCachedHold = true;
                        }
                        if (!usedCachedHold)
                        {
                            int startWp = MathUtils.Max(0, navigationSystem.agents[idx].currentWaypointIndex);
                            for (int w = startWp; w < wpCount; w++)
                            {
                                interactionSystem.renderPathPoints.Add(navigationSystem.agents[idx].waypoints[w]);
                            }
                        }
                    }
                }
                else if (useGroupPaths)
                {
                    bool usedGroupPath = false;
                    if (navigationSystem.agentsMover.hierarchicalGroupCrowdSolver.IsGroupSteeredAgent(idx))
                    {
                        int gIdx = navigationSystem.agentsMover.hierarchicalGroupCrowdSolver.agentToActiveGroup[idx];
                        if (gIdx >= 0 &&
                            gIdx < navigationSystem.agentsMover.hierarchicalGroupCrowdSolver.nodes.Count &&
                            navigationSystem.agentsMover.hierarchicalGroupCrowdSolver.nodes[gIdx].hasValidPath)
                        {
                            HierarchicalGroupNode node = navigationSystem.agentsMover.hierarchicalGroupCrowdSolver.nodes[gIdx];
                            int wpC = node.activeWaypoints.Count;
                            int wpS = node.currentActiveWaypoint;
                            if (wpS >= 0 && wpS < wpC)
                            {
                                for (int w = wpS; w < wpC; w++)
                                {
                                    interactionSystem.renderPathPoints.Add(node.activeWaypoints[w]);
                                }
                                usedGroupPath = true;
                            }
                        }
                    }
                    if (!usedGroupPath)
                    {
                        int wpCount = navigationSystem.agents[idx].waypoints.Count;
                        int startWp = MathUtils.Max(0, navigationSystem.agents[idx].currentWaypointIndex);
                        for (int w = startWp; w < wpCount; w++)
                        {
                            interactionSystem.renderPathPoints.Add(navigationSystem.agents[idx].waypoints[w]);
                        }
                    }
                }
                else
                {
                    int wpCount = navigationSystem.agents[idx].waypoints.Count;
                    int startWp = MathUtils.Max(0, navigationSystem.agents[idx].currentWaypointIndex);
                    for (int w = startWp; w < wpCount; w++)
                    {
                        interactionSystem.renderPathPoints.Add(navigationSystem.agents[idx].waypoints[w]);
                    }
                }

                interactionSystem.renderPathCounts[i] = interactionSystem.renderPathPoints.Count - start;
            }

            if (useHierarchicalTrace)
            {
                CollectionsUtils.CopyFrom(interactionSystem.cachedPathPoints, interactionSystem.renderPathPoints);
                interactionSystem.cachedPathStarts.Resize(agentsCount);
                interactionSystem.cachedPathCounts.Resize(agentsCount);
                interactionSystem.cachedPathDestinations.Resize(agentsCount);
                for (int a = 0; a < agentsCount; a++)
                {
                    interactionSystem.cachedPathStarts[a] = -1;
                    interactionSystem.cachedPathCounts[a] = 0;
                    interactionSystem.cachedPathDestinations[a] = Float2.Zero();
                }
                for (int i = 0; i < pathAgentsCount; i++)
                {
                    int idx = tempPathAgentIndices[i];
                    if (idx >= 0 && idx < agentsCount)
                    {
                        interactionSystem.cachedPathStarts[idx] = interactionSystem.renderPathStarts[i];
                        interactionSystem.cachedPathCounts[idx] = interactionSystem.renderPathCounts[i];
                        interactionSystem.cachedPathDestinations[idx] = navigationSystem.agents[idx].destination;
                    }
                }
            }

            pathLinesMesh.Clear();
            pathWaypointsMesh.Clear();
            if (pathAgentsCount > 0)
            {
                meshBuilder.ClearBuffers();
                for (int i = 0; i < pathAgentsCount; i++)
                {
                    int idx = tempPathAgentIndices[i];
                    int start = interactionSystem.renderPathStarts[i];
                    int count = interactionSystem.renderPathCounts[i];
                    Vector3 prev = DemoCoordinateUtils.SimToWorld(navigationSystem.agentPositions[idx], 0.30f);
                    for (int w = 0; w < count; w++)
                    {
                        Vector3 cur = DemoCoordinateUtils.SimToWorld(interactionSystem.renderPathPoints[start + w], 0.30f);
                        meshBuilder.AppendRibbonQuad(prev, cur, 0.25f);
                        prev = cur;
                    }
                }
                if (meshBuilder.tempVertices.Count > 0)
                {
                    meshBuilder.ApplyToMesh(pathLinesMesh);
                    Graphics.DrawMesh(pathLinesMesh, Matrix4x4.identity, pathLinesMaterial, 0, null, 0, null, ShadowCastingMode.Off, false);
                }

                meshBuilder.ClearBuffers();
                for (int i = 0; i < pathAgentsCount; i++)
                {
                    int start = interactionSystem.renderPathStarts[i];
                    int count = interactionSystem.renderPathCounts[i];
                    for (int w = 0; w < count; w++)
                    {
                        meshBuilder.AppendSquareQuad(DemoCoordinateUtils.SimToWorld(interactionSystem.renderPathPoints[start + w], 0.32f), 0.65f);
                    }
                }
                if (meshBuilder.tempVertices.Count > 0)
                {
                    meshBuilder.ApplyToMesh(pathWaypointsMesh);
                    Graphics.DrawMesh(pathWaypointsMesh, Matrix4x4.identity, pathWaypointsMaterial, 0, null, 0, null, ShadowCastingMode.Off, false);
                }
            }

            groupPathLinesMesh.Clear();
            groupYieldPathLinesMesh.Clear();
            groupPathWaypointsMesh.Clear();
            if (useGroupPaths && interactionSystem.showPaths)
            {
                HierarchicalGroupCrowdSolver groupSolver = navigationSystem.agentsMover.hierarchicalGroupCrowdSolver;
                int activeGroupsCount = groupSolver.activeGroupIndices.Count;
                int nodesCount = groupSolver.nodes.Count;
                if (activeGroupsCount > 0)
                {
                    float spanX = navigationSystem.worldBounds.maxX - navigationSystem.worldBounds.minX;
                    float spanY = navigationSystem.worldBounds.maxY - navigationSystem.worldBounds.minY;
                    float worldSpan = MathUtils.Max(100.0f, MathUtils.Max(spanX, spanY));
                    float groupLineWidth = MathUtils.Max(0.55f, worldSpan * 0.0045f);
                    float groupWpSize = MathUtils.Max(1.25f, worldSpan * 0.010f);

                    // Non-yielding group paths (cyan)
                    meshBuilder.ClearBuffers();
                    for (int g = 0; g < activeGroupsCount; g++)
                    {
                        int nodeIdx = groupSolver.activeGroupIndices[g];
                        if (nodeIdx >= 0 && nodeIdx < nodesCount)
                        {
                            HierarchicalGroupNode node = groupSolver.nodes[nodeIdx];
                            if (node.hasValidPath && !node.isYielding)
                            {
                                int wpC = node.activeWaypoints.Count;
                                int wpS = node.currentActiveWaypoint;
                                if (wpS >= 0 && wpS < wpC)
                                {
                                    Vector3 prev = DemoCoordinateUtils.SimToWorld(node.centroid, 0.45f);
                                    for (int w = wpS; w < wpC; w++)
                                    {
                                        Vector3 cur = DemoCoordinateUtils.SimToWorld(node.activeWaypoints[w], 0.45f);
                                        meshBuilder.AppendRibbonQuad(prev, cur, groupLineWidth);
                                        prev = cur;
                                    }
                                }
                            }
                        }
                    }
                    if (meshBuilder.tempVertices.Count > 0)
                    {
                        meshBuilder.ApplyToMesh(groupPathLinesMesh);
                        Graphics.DrawMesh(groupPathLinesMesh, Matrix4x4.identity, groupPathLinesMaterial, 0, null, 0, null, ShadowCastingMode.Off, false);
                    }

                    // Yielding group paths (orange)
                    meshBuilder.ClearBuffers();
                    for (int g = 0; g < activeGroupsCount; g++)
                    {
                        int nodeIdx = groupSolver.activeGroupIndices[g];
                        if (nodeIdx >= 0 && nodeIdx < nodesCount)
                        {
                            HierarchicalGroupNode node = groupSolver.nodes[nodeIdx];
                            if (node.hasValidPath && node.isYielding)
                            {
                                int wpC = node.activeWaypoints.Count;
                                int wpS = node.currentActiveWaypoint;
                                if (wpS >= 0 && wpS < wpC)
                                {
                                    Vector3 prev = DemoCoordinateUtils.SimToWorld(node.centroid, 0.45f);
                                    for (int w = wpS; w < wpC; w++)
                                    {
                                        Vector3 cur = DemoCoordinateUtils.SimToWorld(node.activeWaypoints[w], 0.45f);
                                        meshBuilder.AppendRibbonQuad(prev, cur, groupLineWidth);
                                        prev = cur;
                                    }
                                }
                            }
                        }
                    }
                    if (meshBuilder.tempVertices.Count > 0)
                    {
                        meshBuilder.ApplyToMesh(groupYieldPathLinesMesh);
                        Graphics.DrawMesh(groupYieldPathLinesMesh, Matrix4x4.identity, groupYieldPathLinesMaterial, 0, null, 0, null, ShadowCastingMode.Off, false);
                    }

                    // Group path waypoints (yellow)
                    meshBuilder.ClearBuffers();
                    for (int g = 0; g < activeGroupsCount; g++)
                    {
                        int nodeIdx = groupSolver.activeGroupIndices[g];
                        if (nodeIdx >= 0 && nodeIdx < nodesCount)
                        {
                            HierarchicalGroupNode node = groupSolver.nodes[nodeIdx];
                            if (node.hasValidPath)
                            {
                                int wpC = node.activeWaypoints.Count;
                                int wpS = node.currentActiveWaypoint;
                                if (wpS >= 0 && wpS < wpC)
                                {
                                    for (int w = wpS; w < wpC; w++)
                                    {
                                        meshBuilder.AppendSquareQuad(DemoCoordinateUtils.SimToWorld(node.activeWaypoints[w], 0.48f), groupWpSize);
                                    }
                                }
                            }
                        }
                    }
                    if (meshBuilder.tempVertices.Count > 0)
                    {
                        meshBuilder.ApplyToMesh(groupPathWaypointsMesh);
                        Graphics.DrawMesh(groupPathWaypointsMesh, Matrix4x4.identity, groupPathWaypointsMaterial, 0, null, 0, null, ShadowCastingMode.Off, false);
                    }
                }
            }
        }

        public void Dispose()
        {
            if (groundPlaneObject != null)
            {
                UnityEngine.Object.Destroy(groundPlaneObject);
                groundPlaneObject = null;
            }
            if (manualTargetObject != null)
            {
                UnityEngine.Object.Destroy(manualTargetObject);
                manualTargetObject = null;
            }

            planeNavMeshDrawer.Dispose();
            DestroyMeshIfAlive(ref xzQuadMesh);
            DestroyMeshIfAlive(ref selectionMarksMesh);
            DestroyMeshIfAlive(ref pathLinesMesh);
            DestroyMeshIfAlive(ref pathWaypointsMesh);
            DestroyMeshIfAlive(ref groupPathLinesMesh);
            DestroyMeshIfAlive(ref groupYieldPathLinesMesh);
            DestroyMeshIfAlive(ref groupPathWaypointsMesh);

            if (createdMaterials != null)
            {
                int matCount = createdMaterials.Count;
                for (int i = 0; i < matCount; i++)
                {
                    if (createdMaterials[i] != null)
                    {
                        UnityEngine.Object.Destroy(createdMaterials[i]);
                    }
                }
                createdMaterials.Clear();
            }
        }

        void DestroyMeshIfAlive(ref Mesh mesh)
        {
            if (mesh != null)
            {
                UnityEngine.Object.Destroy(mesh);
                mesh = null;
            }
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

        Material CreateTransparentUnlitMaterial(Color color)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                shader = Shader.Find("Unlit/Color");
            }
            Material mat = new Material(shader);
            mat.color = color;
            createdMaterials.Add(mat);
            return mat;
        }

        Material GetOrCreateInstancedMaterial(Float3Data color)
        {
            int key = GetColorKey(color);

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
    }
}
