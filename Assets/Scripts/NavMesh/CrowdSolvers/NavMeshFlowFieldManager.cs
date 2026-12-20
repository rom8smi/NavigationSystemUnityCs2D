using System.Collections.Generic;

namespace Rts
{
    public class NavMeshFlowFieldManager
    {
        public int maxFlowFields;
        public int flowFieldMinGroupSize;
        public int flowFieldKeepGroupSize;
        public int congestionRefreshInterval;
        public int congestionRefreshMinGroupSize;
        public int maxNewBuildsPerStep;
        public int maxRefreshBuildsPerStep;
        public float congestionWeight;
        public float maxCongestionMultiplier;
        public float goalClusterCellSize;

        public bool hasSyncedNavMesh;
        public int currentStep;
        public int macroDiscoveryInterval;
        public int lastMacroDiscoveryStep;
        public int lastPreparedAgentsCount;
        public bool macroRegionGraphDirty;
        public bool halfedgeLengthsDirty;
        public bool vertexObstacleFlagsDirty;

        public List<NavMeshFlowField> flowFields;
        public List<int> triangleToFieldSlot;
        public List<float> triangleArea;
        public List<float> triangleOccupancy;
        public List<float> triangleCongestion;
        public List<int> touchedTriangles;

        public List<float> triangleDiffusedCongestion;
        public List<float> triangleSmoothedCongestion;
        public List<int> triangleSmoothedCongestionStep;
        public List<int> diffusedTouchedTriangles;
        public List<byte> diffusedTouchedMarks;
        public List<float> halfedgeLength;

        public List<byte> vertexIsObstacleCorner;
        public List<float> vertexCongestionSum;
        public List<int> vertexCongestionCount;
        public List<int> touchedVertices;

        public List<int> refreshPrevNextTriangle;
        public List<int> refreshPrevStamps;
        public int currentRefreshStamp;

        public int macroRegionsCount;
        public List<int> triangleMacroRegion;
        public List<Float2> macroRegionCentroid;
        public List<float> macroRegionArea;
        public List<float> macroRegionOccupancy;
        public List<float> macroRegionCongestion;
        public List<float> macroRegionSmoothedCongestion;
        public List<int> macroRegionSmoothedStep;
        public List<int> touchedMacroRegions;
        public List<int> macroEdgeStarts;
        public List<int> macroEdgeTargets;
        public List<float> macroEdgeLengths;
        public List<float> macroDist;
        public List<int> macroParent;
        public List<int> macroSourceStamps;
        public int currentMacroSourceStamp;
        public List<int> macroCorridorStamps;
        public int currentMacroCorridorStamp;
        public List<int> macroBfsQueue;
        public List<int> macroSourceRegionList;

        public List<int> goalSlotByAgent;
        public List<int> agentGoalTriangle;
        public List<int> agentOwnGoalTriangle;
        public List<Float2> agentResolvedGoal;
        public List<byte> agentGoalClamped;

        public List<float> agentCachedDestX;
        public List<float> agentCachedDestY;
        public List<byte> agentCachedGoalValid;
        public List<int> agentCachedGoalTriangle;
        public List<Float2> agentCachedResolvedGoal;
        public List<byte> agentCachedGoalClamped;
        public List<byte> agentWasFlowField;

        public List<int> rawGoalTriangleTouched;
        public List<int> rawGoalTriangleRepresentative;
        public List<int> rawGoalTriangleClusterAnchor;
        public int goalClusterBucketCount;
        public List<int> goalClusterBucketHeads;
        public List<int> goalClusterTouchedBuckets;
        public List<int> goalClusterEntryCellX;
        public List<int> goalClusterEntryCellY;
        public List<int> goalClusterEntryRegion;
        public List<int> goalClusterEntryAnchorTri;
        public List<Float2> goalClusterEntryAnchorPos;
        public List<int> goalClusterEntryNext;

        public int destCellBucketCount;
        public List<int> destCellBucketHeads;
        public List<int> destCellTouchedBuckets;
        public List<int> destCellX;
        public List<int> destCellY;
        public List<int> destCellCount;
        public List<int> destCellFirstAgent;
        public List<int> destCellNextEntry;
        public List<int> agentNextInDestCell;

        public List<int> goalTriangleAgentCounts;
        public List<int> goalTriangleTouched;
        public List<int> goalTriangleRepresentativeAgent;
        public List<int> goalTriangleFirstAgent;
        public List<int> agentNextInGoalGroup;
        public List<int> sourceTargetStamps;
        public int currentSourceStamp;

        public List<int> agentMesoCacheTri;
        public List<int> agentMesoCacheSlot;
        public List<int> agentMesoCacheRebuiltStep;
        public List<byte> agentMesoCacheValid;
        public List<int> agentMesoCacheCountdown;
        public List<Float2> agentMesoCacheTarget;

        public List<Float2> agentStuckAnchorPos;
        public List<int> agentStuckSteps;
        public List<int> agentAstarFallbackUntilStep;

        public List<int> fastAttachAgents;
        public List<int> fastAttachSlots;
        public List<int> fastDetachAgents;
        public List<byte> fastDetachNeedsRepath;

        public List<int> heapTriangles;
        public List<float> heapCosts;
        public List<int> heapPositions;
        public List<int> visitedStamps;
        public int currentStamp;
        public int heapSize;

        public NavMeshFlowFieldManager()
        {
            maxFlowFields = 64;
            flowFieldMinGroupSize = 12;
            flowFieldKeepGroupSize = 6;
            congestionRefreshInterval = 90;
            congestionRefreshMinGroupSize = 20;
            maxNewBuildsPerStep = 1;
            maxRefreshBuildsPerStep = 1;
            congestionWeight = 0.35f;
            maxCongestionMultiplier = 1.00f;
            goalClusterCellSize = 8.0f;

            hasSyncedNavMesh = false;
            currentStep = 0;
            macroDiscoveryInterval = 6;
            lastMacroDiscoveryStep = -1000;
            lastPreparedAgentsCount = -1;
            macroRegionGraphDirty = true;
            halfedgeLengthsDirty = true;
            vertexObstacleFlagsDirty = true;
            currentStamp = 0;
            currentSourceStamp = 0;
            currentRefreshStamp = 0;
            macroRegionsCount = 0;
            currentMacroSourceStamp = 0;
            currentMacroCorridorStamp = 0;
            goalClusterBucketCount = 256;
            destCellBucketCount = 512;
            heapSize = 0;

            flowFields = new List<NavMeshFlowField>();
            triangleToFieldSlot = new List<int>();
            triangleArea = new List<float>();
            triangleOccupancy = new List<float>();
            triangleCongestion = new List<float>();
            touchedTriangles = new List<int>();

            triangleDiffusedCongestion = new List<float>();
            triangleSmoothedCongestion = new List<float>();
            triangleSmoothedCongestionStep = new List<int>();
            diffusedTouchedTriangles = new List<int>();
            diffusedTouchedMarks = new List<byte>();
            halfedgeLength = new List<float>();

            vertexIsObstacleCorner = new List<byte>();
            vertexCongestionSum = new List<float>();
            vertexCongestionCount = new List<int>();
            touchedVertices = new List<int>();

            refreshPrevNextTriangle = new List<int>();
            refreshPrevStamps = new List<int>();

            triangleMacroRegion = new List<int>();
            macroRegionCentroid = new List<Float2>();
            macroRegionArea = new List<float>();
            macroRegionOccupancy = new List<float>();
            macroRegionCongestion = new List<float>();
            macroRegionSmoothedCongestion = new List<float>();
            macroRegionSmoothedStep = new List<int>();
            touchedMacroRegions = new List<int>();
            macroEdgeStarts = new List<int>();
            macroEdgeTargets = new List<int>();
            macroEdgeLengths = new List<float>();
            macroDist = new List<float>();
            macroParent = new List<int>();
            macroSourceStamps = new List<int>();
            macroCorridorStamps = new List<int>();
            macroBfsQueue = new List<int>();
            macroSourceRegionList = new List<int>();

            goalSlotByAgent = new List<int>();
            agentGoalTriangle = new List<int>();
            agentOwnGoalTriangle = new List<int>();
            agentResolvedGoal = new List<Float2>();
            agentGoalClamped = new List<byte>();

            agentCachedDestX = new List<float>();
            agentCachedDestY = new List<float>();
            agentCachedGoalValid = new List<byte>();
            agentCachedGoalTriangle = new List<int>();
            agentCachedResolvedGoal = new List<Float2>();
            agentCachedGoalClamped = new List<byte>();
            agentWasFlowField = new List<byte>();

            rawGoalTriangleTouched = new List<int>();
            rawGoalTriangleRepresentative = new List<int>();
            rawGoalTriangleClusterAnchor = new List<int>();
            goalClusterBucketHeads = new List<int>();
            goalClusterTouchedBuckets = new List<int>();
            goalClusterEntryCellX = new List<int>();
            goalClusterEntryCellY = new List<int>();
            goalClusterEntryRegion = new List<int>();
            goalClusterEntryAnchorTri = new List<int>();
            goalClusterEntryAnchorPos = new List<Float2>();
            goalClusterEntryNext = new List<int>();

            destCellBucketHeads = new List<int>();
            destCellTouchedBuckets = new List<int>();
            destCellX = new List<int>();
            destCellY = new List<int>();
            destCellCount = new List<int>();
            destCellFirstAgent = new List<int>();
            destCellNextEntry = new List<int>();
            agentNextInDestCell = new List<int>();

            goalTriangleAgentCounts = new List<int>();
            goalTriangleTouched = new List<int>();
            goalTriangleRepresentativeAgent = new List<int>();
            goalTriangleFirstAgent = new List<int>();
            agentNextInGoalGroup = new List<int>();
            sourceTargetStamps = new List<int>();

            agentMesoCacheTri = new List<int>();
            agentMesoCacheSlot = new List<int>();
            agentMesoCacheRebuiltStep = new List<int>();
            agentMesoCacheValid = new List<byte>();
            agentMesoCacheCountdown = new List<int>();
            agentMesoCacheTarget = new List<Float2>();

            agentStuckAnchorPos = new List<Float2>();
            agentStuckSteps = new List<int>();
            agentAstarFallbackUntilStep = new List<int>();

            fastAttachAgents = new List<int>();
            fastAttachSlots = new List<int>();
            fastDetachAgents = new List<int>();
            fastDetachNeedsRepath = new List<byte>();

            heapTriangles = new List<int>();
            heapCosts = new List<float>();
            heapPositions = new List<int>();
            visitedStamps = new List<int>();

            goalClusterBucketHeads.Resize(goalClusterBucketCount);
            for (int b = 0; b < goalClusterBucketCount; b++)
            {
                goalClusterBucketHeads[b] = -1;
            }
            destCellBucketHeads.Resize(destCellBucketCount);
            for (int b = 0; b < destCellBucketCount; b++)
            {
                destCellBucketHeads[b] = -1;
            }
        }

        public void EnsureFlowFieldsSize()
        {
            int curFields = flowFields.Count;
            if (maxFlowFields < curFields)
            {
                flowFields.RemoveRange(maxFlowFields, curFields - maxFlowFields);
            }
            else if (maxFlowFields > curFields)
            {
                if (flowFields.Capacity < maxFlowFields)
                {
                    flowFields.Capacity = maxFlowFields;
                }
                for (int i = curFields; i < maxFlowFields; i++)
                {
                    flowFields.Add(new NavMeshFlowField());
                }
            }
        }

        public void Reset()
        {
            hasSyncedNavMesh = false;
            currentStep = 0;
            lastMacroDiscoveryStep = -1000;
            lastPreparedAgentsCount = -1;
            macroRegionGraphDirty = true;
            halfedgeLengthsDirty = true;
            vertexObstacleFlagsDirty = true;
            currentStamp = 0;
            currentSourceStamp = 0;
            currentRefreshStamp = 0;
            macroRegionsCount = 0;
            currentMacroSourceStamp = 0;
            currentMacroCorridorStamp = 0;
            heapSize = 0;

            int fieldsCount = flowFields.Count;
            for (int i = 0; i < fieldsCount; i++)
            {
                flowFields[i].Clear();
            }

            int slotsCount = triangleToFieldSlot.Count;
            for (int i = 0; i < slotsCount; i++)
            {
                triangleToFieldSlot[i] = -1;
            }

            int firstAgentCount = goalTriangleFirstAgent.Count;
            for (int i = 0; i < firstAgentCount; i++)
            {
                goalTriangleFirstAgent[i] = -1;
            }

            int sourceStampsCount = sourceTargetStamps.Count;
            for (int i = 0; i < sourceStampsCount; i++)
            {
                sourceTargetStamps[i] = 0;
            }

            int visitedStampsCount = visitedStamps.Count;
            for (int i = 0; i < visitedStampsCount; i++)
            {
                visitedStamps[i] = 0;
            }

            int heapPositionsCount = heapPositions.Count;
            for (int i = 0; i < heapPositionsCount; i++)
            {
                heapPositions[i] = -1;
            }

            int touchedBucketsCount = goalClusterTouchedBuckets.Count;
            for (int i = 0; i < touchedBucketsCount; i++)
            {
                int b = goalClusterTouchedBuckets[i];
                if (b >= 0 && b < goalClusterBucketCount)
                {
                    goalClusterBucketHeads[b] = -1;
                }
            }
            goalClusterTouchedBuckets.Clear();
            goalClusterEntryCellX.Clear();
            goalClusterEntryCellY.Clear();
            goalClusterEntryRegion.Clear();
            goalClusterEntryAnchorTri.Clear();
            goalClusterEntryAnchorPos.Clear();
            goalClusterEntryNext.Clear();

            int destTouchedBucketsCount = destCellTouchedBuckets.Count;
            for (int i = 0; i < destTouchedBucketsCount; i++)
            {
                int b = destCellTouchedBuckets[i];
                if (b >= 0 && b < destCellBucketCount)
                {
                    destCellBucketHeads[b] = -1;
                }
            }
            destCellTouchedBuckets.Clear();
            destCellX.Clear();
            destCellY.Clear();
            destCellCount.Clear();
            destCellFirstAgent.Clear();
            destCellNextEntry.Clear();
            agentNextInDestCell.Clear();

            touchedTriangles.Clear();
            diffusedTouchedTriangles.Clear();
            diffusedTouchedMarks.Clear();
            triangleOccupancy.Clear();
            triangleDiffusedCongestion.Clear();
            triangleSmoothedCongestion.Clear();
            triangleSmoothedCongestionStep.Clear();
            refreshPrevNextTriangle.Clear();
            refreshPrevStamps.Clear();
            halfedgeLength.Clear();
            vertexIsObstacleCorner.Clear();
            vertexCongestionSum.Clear();
            vertexCongestionCount.Clear();
            touchedVertices.Clear();

            triangleMacroRegion.Clear();
            macroRegionCentroid.Clear();
            macroRegionArea.Clear();
            macroRegionOccupancy.Clear();
            macroRegionCongestion.Clear();
            macroRegionSmoothedCongestion.Clear();
            macroRegionSmoothedStep.Clear();
            touchedMacroRegions.Clear();
            macroEdgeStarts.Clear();
            macroEdgeTargets.Clear();
            macroEdgeLengths.Clear();
            macroDist.Clear();
            macroParent.Clear();
            macroSourceStamps.Clear();
            macroCorridorStamps.Clear();
            macroBfsQueue.Clear();
            macroSourceRegionList.Clear();

            rawGoalTriangleTouched.Clear();
            rawGoalTriangleRepresentative.Clear();
            rawGoalTriangleClusterAnchor.Clear();

            goalTriangleTouched.Clear();
            goalSlotByAgent.Clear();
            agentGoalTriangle.Clear();
            agentOwnGoalTriangle.Clear();
            agentResolvedGoal.Clear();
            agentGoalClamped.Clear();
            agentCachedDestX.Clear();
            agentCachedDestY.Clear();
            agentCachedGoalValid.Clear();
            agentCachedGoalTriangle.Clear();
            agentCachedResolvedGoal.Clear();
            agentCachedGoalClamped.Clear();
            agentWasFlowField.Clear();
            agentNextInGoalGroup.Clear();
            agentMesoCacheTri.Clear();
            agentMesoCacheSlot.Clear();
            agentMesoCacheRebuiltStep.Clear();
            agentMesoCacheValid.Clear();
            agentMesoCacheCountdown.Clear();
            agentMesoCacheTarget.Clear();
            agentStuckAnchorPos.Clear();
            agentStuckSteps.Clear();
            agentAstarFallbackUntilStep.Clear();
            fastAttachAgents.Clear();
            fastAttachSlots.Clear();
            fastDetachAgents.Clear();
            fastDetachNeedsRepath.Clear();
        }

        public void OnAgentsRemoved()
        {
            lastPreparedAgentsCount = -1;
            goalSlotByAgent.Clear();
            agentGoalTriangle.Clear();
            agentOwnGoalTriangle.Clear();
            agentResolvedGoal.Clear();
            agentGoalClamped.Clear();
            agentCachedGoalValid.Clear();
            agentWasFlowField.Clear();
            agentMesoCacheValid.Clear();
        }

        public void BuildMacroRegionGraph(NavMesh navMesh)
        {
            int trianglesCount = navMesh.trianglesWalkability.Count;
            int halfedgesCount = navMesh.delaunator.halfedges.Count;
            int delaunatorTrianglesCount = navMesh.delaunator.triangles.Count;

            macroRegionsCount = 0;
            triangleMacroRegion.Resize(trianglesCount);
            for (int t = 0; t < trianglesCount; t++)
            {
                triangleMacroRegion[t] = -1;
            }

            macroRegionCentroid.Clear();
            macroRegionArea.Clear();
            macroRegionOccupancy.Clear();
            macroRegionCongestion.Clear();
            touchedMacroRegions.Clear();
            macroEdgeStarts.Clear();
            macroEdgeTargets.Clear();
            macroEdgeLengths.Clear();
            macroDist.Clear();
            macroParent.Clear();
            macroSourceStamps.Clear();
            macroCorridorStamps.Clear();
            currentMacroSourceStamp = 0;
            currentMacroCorridorStamp = 0;

            if (trianglesCount < 800 || delaunatorTrianglesCount < 3 * trianglesCount)
            {
                return;
            }

            int gridCols = 16;
            int gridRows = 16;
            if (navMesh.builderMode == NavMeshBuilderMode.TILED_FIXED_POINT &&
                navMesh.tiledFixedPointBuilder.hasGrid &&
                navMesh.tiledFixedPointBuilder.tileCols > 0 &&
                navMesh.tiledFixedPointBuilder.tileRows > 0)
            {
                gridCols = navMesh.tiledFixedPointBuilder.tileCols;
                gridRows = navMesh.tiledFixedPointBuilder.tileRows;
            }

            float invW = (float)gridCols / MathUtils.Max(navMesh.worldBounds.maxX - navMesh.worldBounds.minX, 1e-4f);
            float invH = (float)gridRows / MathUtils.Max(navMesh.worldBounds.maxY - navMesh.worldBounds.minY, 1e-4f);

            List<Float2> triCentroids = new List<Float2>();
            List<int> triCellId = new List<int>();
            triCentroids.Resize(trianglesCount);
            triCellId.Resize(trianglesCount);

            for (int t = 0; t < trianglesCount; t++)
            {
                if (navMesh.trianglesWalkability[t] == -1)
                {
                    int e0 = 3 * t;
                    Float2 p0 = navMesh.allPoints[navMesh.delaunator.triangles[e0]];
                    Float2 p1 = navMesh.allPoints[navMesh.delaunator.triangles[e0 + 1]];
                    Float2 p2 = navMesh.allPoints[navMesh.delaunator.triangles[e0 + 2]];
                    Float2 centroid = new Float2(
                        (p0.x + p1.x + p2.x) * (1.0f / 3.0f),
                        (p0.y + p1.y + p2.y) * (1.0f / 3.0f));
                    triCentroids[t] = centroid;

                    int tx = MathUtils.Clamp(MathUtils.Floor((centroid.x - navMesh.worldBounds.minX) * invW), 0, gridCols - 1);
                    int ty = MathUtils.Clamp(MathUtils.Floor((centroid.y - navMesh.worldBounds.minY) * invH), 0, gridRows - 1);
                    triCellId[t] = ty * gridCols + tx;
                }
                else
                {
                    triCentroids[t] = Float2.Zero();
                    triCellId[t] = -1;
                }
            }

            int maxBfsIters = trianglesCount + 1;
            for (int t = 0; t < trianglesCount; t++)
            {
                if (navMesh.trianglesWalkability[t] == -1 && triangleMacroRegion[t] == -1)
                {
                    int regionId = macroRegionsCount;
                    macroRegionsCount++;

                    triangleMacroRegion[t] = regionId;
                    macroBfsQueue.Clear();
                    macroBfsQueue.Add(t);

                    int targetCell = triCellId[t];
                    Float2 weightedPosSum = Float2.Zero();
                    float areaSum = 0.0f;
                    int head = 0;
                    int bfsIters = 0;

                    while (head < macroBfsQueue.Count)
                    {
                        if (bfsIters >= maxBfsIters)
                        {
                            Debug.Log("NavMeshFlowFieldManager::BuildMacroRegionGraph exceeded max BFS iterations.");
                            break;
                        }
                        bfsIters++;

                        int u = macroBfsQueue[head];
                        head++;

                        float aU = triangleArea[u];
                        weightedPosSum += triCentroids[u] * aU;
                        areaSum += aU;

                        for (int k = 0; k < 3; k++)
                        {
                            int e = 3 * u + k;
                            if (e < halfedgesCount)
                            {
                                int opp = navMesh.delaunator.halfedges[e];
                                if (opp >= 0)
                                {
                                    int v = Delaunator.TriangleOfEdge(opp);
                                    if (v >= 0 &&
                                        v < trianglesCount &&
                                        navMesh.trianglesWalkability[v] == -1 &&
                                        triangleMacroRegion[v] == -1 &&
                                        triCellId[v] == targetCell)
                                    {
                                        triangleMacroRegion[v] = regionId;
                                        macroBfsQueue.Add(v);
                                    }
                                }
                            }
                        }
                    }

                    float safeArea = MathUtils.Max(areaSum, 1.0f);
                    Float2 regionCentroid = areaSum > 1e-5f ? (weightedPosSum * (1.0f / areaSum)) : triCentroids[t];
                    macroRegionArea.Add(safeArea);
                    macroRegionCentroid.Add(regionCentroid);
                }
            }

            macroRegionOccupancy.Resize(macroRegionsCount);
            macroRegionCongestion.Resize(macroRegionsCount);
            macroDist.Resize(macroRegionsCount);
            macroParent.Resize(macroRegionsCount);
            macroSourceStamps.Resize(macroRegionsCount);
            macroCorridorStamps.Resize(macroRegionsCount);

            for (int r = 0; r < macroRegionsCount; r++)
            {
                macroRegionOccupancy[r] = 0.0f;
                macroRegionCongestion[r] = 0.0f;
                macroDist[r] = 1e30f;
                macroParent[r] = -1;
                macroSourceStamps[r] = 0;
                macroCorridorStamps[r] = 0;
            }

            List<int> regionTriCounts = new List<int>();
            List<int> regionTriStarts = new List<int>();
            List<int> regionTriWriteOffsets = new List<int>();
            List<int> regionTriEntries = new List<int>();
            regionTriCounts.Resize(macroRegionsCount);
            regionTriStarts.Resize(macroRegionsCount + 1);
            regionTriWriteOffsets.Resize(macroRegionsCount);

            for (int r = 0; r < macroRegionsCount; r++)
            {
                regionTriCounts[r] = 0;
            }
            for (int t = 0; t < trianglesCount; t++)
            {
                int r = triangleMacroRegion[t];
                if (r >= 0 && r < macroRegionsCount)
                {
                    regionTriCounts[r]++;
                }
            }

            int totalWalkableInRegions = 0;
            for (int r = 0; r < macroRegionsCount; r++)
            {
                regionTriStarts[r] = totalWalkableInRegions;
                regionTriWriteOffsets[r] = totalWalkableInRegions;
                totalWalkableInRegions += regionTriCounts[r];
            }
            regionTriStarts[macroRegionsCount] = totalWalkableInRegions;
            regionTriEntries.Resize(totalWalkableInRegions);

            for (int t = 0; t < trianglesCount; t++)
            {
                int r = triangleMacroRegion[t];
                if (r >= 0 && r < macroRegionsCount)
                {
                    int pos = regionTriWriteOffsets[r];
                    regionTriEntries[pos] = t;
                    regionTriWriteOffsets[r] = pos + 1;
                }
            }

            macroEdgeStarts.Resize(macroRegionsCount + 1);
            for (int ra = 0; ra < macroRegionsCount; ra++)
            {
                currentMacroSourceStamp++;
                if (currentMacroSourceStamp <= 0 || currentMacroSourceStamp > 1000000000)
                {
                    for (int r = 0; r < macroRegionsCount; r++)
                    {
                        macroSourceStamps[r] = 0;
                    }
                    currentMacroSourceStamp = 1;
                }

                macroEdgeStarts[ra] = macroEdgeTargets.Count;
                int startIdx = regionTriStarts[ra];
                int endIdx = regionTriStarts[ra + 1];
                for (int idx = startIdx; idx < endIdx; idx++)
                {
                    int u = regionTriEntries[idx];
                    for (int k = 0; k < 3; k++)
                    {
                        int e = 3 * u + k;
                        if (e < halfedgesCount)
                        {
                            int opp = navMesh.delaunator.halfedges[e];
                            if (opp >= 0)
                            {
                                int v = Delaunator.TriangleOfEdge(opp);
                                if (v >= 0 && v < trianglesCount && navMesh.trianglesWalkability[v] == -1)
                                {
                                    int rb = triangleMacroRegion[v];
                                    if (rb >= 0 && rb != ra && macroSourceStamps[rb] != currentMacroSourceStamp)
                                    {
                                        macroSourceStamps[rb] = currentMacroSourceStamp;
                                        macroEdgeTargets.Add(rb);
                                        float edgeLen = MathUtils.Max((macroRegionCentroid[rb] - macroRegionCentroid[ra]).Length(), 1.0f);
                                        macroEdgeLengths.Add(edgeLen);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            macroEdgeStarts[macroRegionsCount] = macroEdgeTargets.Count;
        }

        public void RebaseStepCounters()
        {
            int shift = currentStep - 100000;
            if (shift <= 0)
            {
                return;
            }
            currentStep -= shift;
            lastMacroDiscoveryStep -= shift;
            if (lastMacroDiscoveryStep < -1000)
            {
                lastMacroDiscoveryStep = -1000;
            }
            int triStepsCount = triangleSmoothedCongestionStep.Count;
            for (int i = 0; i < triStepsCount; i++)
            {
                int v = triangleSmoothedCongestionStep[i] - shift;
                triangleSmoothedCongestionStep[i] = v > 0 ? v : 0;
            }
            int regionStepsCount = macroRegionSmoothedStep.Count;
            for (int i = 0; i < regionStepsCount; i++)
            {
                int v = macroRegionSmoothedStep[i] - shift;
                macroRegionSmoothedStep[i] = v > 0 ? v : 0;
            }
            int mesoStepsCount = agentMesoCacheRebuiltStep.Count;
            for (int i = 0; i < mesoStepsCount; i++)
            {
                if (agentMesoCacheRebuiltStep[i] >= 0)
                {
                    int v = agentMesoCacheRebuiltStep[i] - shift;
                    agentMesoCacheRebuiltStep[i] = v > 0 ? v : 0;
                }
            }
            int cooldownCount = agentAstarFallbackUntilStep.Count;
            for (int i = 0; i < cooldownCount; i++)
            {
                int v = agentAstarFallbackUntilStep[i] - shift;
                agentAstarFallbackUntilStep[i] = v > 0 ? v : 0;
            }
            int fieldsCount = flowFields.Count;
            for (int s = 0; s < fieldsCount; s++)
            {
                int used = flowFields[s].lastUsedStep - shift;
                flowFields[s].lastUsedStep = used > 0 ? used : 0;
                if (flowFields[s].lastRebuiltStep >= 0)
                {
                    int rebuilt = flowFields[s].lastRebuiltStep - shift;
                    flowFields[s].lastRebuiltStep = rebuilt > 0 ? rebuilt : 0;
                }
                int nextRefresh = flowFields[s].nextAllowedRefreshStep - shift;
                flowFields[s].nextAllowedRefreshStep = nextRefresh > 0 ? nextRefresh : 0;
            }
        }

        public bool IsFlowFieldSyncedWithNavMesh(NavMesh navMesh)
        {
            int trianglesCount = navMesh.trianglesWalkability.Count;
            int slotMapCount = triangleToFieldSlot.Count;
            return hasSyncedNavMesh && !navMesh.flowFieldNeedsSync && slotMapCount == trianglesCount;
        }

        public void SyncWithNavMesh(NavMesh navMesh)
        {
            int trianglesCount = navMesh.trianglesWalkability.Count;
            if (!hasSyncedNavMesh ||
                navMesh.flowFieldNeedsSync ||
                triangleToFieldSlot.Count != trianglesCount)
            {
                bool canIncremental =
                    hasSyncedNavMesh &&
                    navMesh.useHalfedgeHullStorage &&
                    navMesh.lastUpdateWasIncremental &&
                    navMesh.flowFieldNeedsSync &&
                    navMesh.flowFieldCanIncrementalSync &&
                    triangleToFieldSlot.Count > 0 &&
                    triangleToFieldSlot.Count <= trianglesCount;

                EnsureFlowFieldsSize();

                if (canIncremental)
                {
                    int oldCount = triangleToFieldSlot.Count;
                    for (int i = 0; i < maxFlowFields; i++)
                    {
                        int gtri = flowFields[i].goalTriangle;
                        if (gtri >= 0 && gtri < oldCount)
                        {
                            triangleToFieldSlot[gtri] = -1;
                        }
                        flowFields[i].Clear();
                    }

                    if (oldCount < trianglesCount)
                    {
                        triangleToFieldSlot.Resize(trianglesCount, -1);
                        triangleArea.Resize(trianglesCount, 1.0f);
                        triangleOccupancy.Resize(trianglesCount, 0.0f);
                        triangleCongestion.Resize(trianglesCount, 0.0f);
                        triangleDiffusedCongestion.Resize(trianglesCount, 0.0f);
                        triangleSmoothedCongestion.Resize(trianglesCount, 0.0f);
                        triangleSmoothedCongestionStep.Resize(trianglesCount, 0);
                        diffusedTouchedMarks.Resize(trianglesCount, (byte)0);
                        refreshPrevNextTriangle.Resize(trianglesCount, -1);
                        refreshPrevStamps.Resize(trianglesCount, 0);
                        rawGoalTriangleRepresentative.Resize(trianglesCount, -1);
                        rawGoalTriangleClusterAnchor.Resize(trianglesCount, -1);
                        goalTriangleAgentCounts.Resize(trianglesCount, 0);
                        goalTriangleRepresentativeAgent.Resize(trianglesCount, -1);
                        goalTriangleFirstAgent.Resize(trianglesCount, -1);
                        sourceTargetStamps.Resize(trianglesCount, 0);
                    }

                    int delaunatorTrianglesCountInc = navMesh.delaunator.triangles.Count;
                    if (!halfedgeLengthsDirty && halfedgeLength.Count < delaunatorTrianglesCountInc)
                    {
                        halfedgeLength.Resize(delaunatorTrianglesCountInc, 0.0f);
                    }

                    int remCount = navMesh.tiledFixedPointBuilder.lastRemovedTriangles.Count;
                    for (int i = 0; i < remCount; i++)
                    {
                        int t = navMesh.tiledFixedPointBuilder.lastRemovedTriangles[i];
                        if (t >= 0 && t < trianglesCount)
                        {
                            triangleToFieldSlot[t] = -1;
                            triangleOccupancy[t] = 0.0f;
                            triangleCongestion[t] = 0.0f;
                            triangleDiffusedCongestion[t] = 0.0f;
                            triangleSmoothedCongestion[t] = 0.0f;
                            triangleSmoothedCongestionStep[t] = 0;
                            triangleArea[t] = 1.0f;
                        }
                    }

                    int addCount = navMesh.tiledFixedPointBuilder.lastAddedTriangles.Count;
                    for (int i = 0; i < addCount; i++)
                    {
                        int t = navMesh.tiledFixedPointBuilder.lastAddedTriangles[i];
                        if (t >= 0 && t < trianglesCount)
                        {
                            float area = 1.0f;
                            int e0 = 3 * t;
                            if (e0 + 2 < delaunatorTrianglesCountInc)
                            {
                                int i0 = navMesh.delaunator.triangles[e0];
                                int i1 = navMesh.delaunator.triangles[e0 + 1];
                                int i2 = navMesh.delaunator.triangles[e0 + 2];
                                if (i0 >= 0 && i1 >= 0 && i2 >= 0)
                                {
                                    Float2 p0 = navMesh.allPoints[i0];
                                    Float2 p1 = navMesh.allPoints[i1];
                                    Float2 p2 = navMesh.allPoints[i2];
                                    area = 0.5f * MathUtils.Abs((p1 - p0).Cross(p2 - p0));
                                    if (area < 1.0f)
                                    {
                                        area = 1.0f;
                                    }
                                    if (!halfedgeLengthsDirty)
                                    {
                                        halfedgeLength[e0] = (p1 - p0).Length();
                                        halfedgeLength[e0 + 1] = (p2 - p1).Length();
                                        halfedgeLength[e0 + 2] = (p0 - p2).Length();
                                    }
                                }
                            }
                            triangleArea[t] = area;
                        }
                    }

                    int ttCount = touchedTriangles.Count;
                    for (int i = 0; i < ttCount; i++)
                    {
                        int t = touchedTriangles[i];
                        if (t >= 0 && t < trianglesCount)
                        {
                            triangleOccupancy[t] = 0.0f;
                            triangleCongestion[t] = 0.0f;
                        }
                    }
                    touchedTriangles.Clear();

                    int dtCount = diffusedTouchedTriangles.Count;
                    for (int i = 0; i < dtCount; i++)
                    {
                        int t = diffusedTouchedTriangles[i];
                        if (t >= 0 && t < trianglesCount)
                        {
                            triangleDiffusedCongestion[t] = 0.0f;
                            diffusedTouchedMarks[t] = 0;
                        }
                    }
                    diffusedTouchedTriangles.Clear();

                    int rgCount = rawGoalTriangleTouched.Count;
                    for (int i = 0; i < rgCount; i++)
                    {
                        int t = rawGoalTriangleTouched[i];
                        if (t >= 0 && t < trianglesCount)
                        {
                            rawGoalTriangleRepresentative[t] = -1;
                            rawGoalTriangleClusterAnchor[t] = -1;
                        }
                    }
                    rawGoalTriangleTouched.Clear();

                    int gtCount = goalTriangleTouched.Count;
                    for (int i = 0; i < gtCount; i++)
                    {
                        int t = goalTriangleTouched[i];
                        if (t >= 0 && t < trianglesCount)
                        {
                            goalTriangleAgentCounts[t] = 0;
                            goalTriangleRepresentativeAgent[t] = -1;
                            goalTriangleFirstAgent[t] = -1;
                        }
                    }
                    goalTriangleTouched.Clear();
                    touchedVertices.Clear();

                    macroRegionsCount = 0;
                    macroRegionGraphDirty = true;
                    vertexObstacleFlagsDirty = true;

                    int cachedGoalsCountInc = agentCachedGoalValid.Count;
                    for (int i = 0; i < cachedGoalsCountInc; i++)
                    {
                        agentCachedGoalValid[i] = 0;
                    }
                    int cachedMesoCountInc = agentMesoCacheValid.Count;
                    for (int i = 0; i < cachedMesoCountInc; i++)
                    {
                        agentMesoCacheValid[i] = 0;
                    }
                    int slotByAgentCountInc = goalSlotByAgent.Count;
                    for (int i = 0; i < slotByAgentCountInc; i++)
                    {
                        goalSlotByAgent[i] = -1;
                    }

                    hasSyncedNavMesh = true;
                    navMesh.flowFieldNeedsSync = false;
                    navMesh.flowFieldCanIncrementalSync = false;
                    return;
                }

                for (int i = 0; i < maxFlowFields; i++)
                {
                    flowFields[i].Clear();
                }

                float worldSpan = MathUtils.Max(
                    navMesh.worldBounds.maxX - navMesh.worldBounds.minX,
                    navMesh.worldBounds.maxY - navMesh.worldBounds.minY);
                goalClusterCellSize = MathUtils.Clamp(worldSpan * 0.02f, 8.0f, 24.0f);

                triangleToFieldSlot.Resize(trianglesCount);
                triangleArea.Resize(trianglesCount);
                triangleOccupancy.Resize(trianglesCount);
                triangleCongestion.Resize(trianglesCount);
                triangleDiffusedCongestion.Resize(trianglesCount);
                triangleSmoothedCongestion.Resize(trianglesCount);
                triangleSmoothedCongestionStep.Resize(trianglesCount);
                diffusedTouchedMarks.Resize(trianglesCount);
                refreshPrevNextTriangle.Resize(trianglesCount);
                refreshPrevStamps.Resize(trianglesCount);
                rawGoalTriangleRepresentative.Resize(trianglesCount);
                rawGoalTriangleClusterAnchor.Resize(trianglesCount);
                goalTriangleAgentCounts.Resize(trianglesCount);
                goalTriangleRepresentativeAgent.Resize(trianglesCount);
                goalTriangleFirstAgent.Resize(trianglesCount);
                sourceTargetStamps.Resize(trianglesCount);

                int delaunatorTrianglesCount = navMesh.delaunator.triangles.Count;
                for (int t = 0; t < trianglesCount; t++)
                {
                    triangleToFieldSlot[t] = -1;
                    triangleOccupancy[t] = 0.0f;
                    triangleCongestion[t] = 0.0f;
                    triangleDiffusedCongestion[t] = 0.0f;
                    triangleSmoothedCongestion[t] = 0.0f;
                    triangleSmoothedCongestionStep[t] = 0;
                    diffusedTouchedMarks[t] = 0;
                    refreshPrevNextTriangle[t] = -1;
                    refreshPrevStamps[t] = 0;
                    rawGoalTriangleRepresentative[t] = -1;
                    rawGoalTriangleClusterAnchor[t] = -1;
                    goalTriangleAgentCounts[t] = 0;
                    goalTriangleRepresentativeAgent[t] = -1;
                    goalTriangleFirstAgent[t] = -1;
                    sourceTargetStamps[t] = 0;

                    float area = 1.0f;
                    int e0 = 3 * t;
                    if (e0 + 2 < delaunatorTrianglesCount)
                    {
                        int i0 = navMesh.delaunator.triangles[e0];
                        int i1 = navMesh.delaunator.triangles[e0 + 1];
                        int i2 = navMesh.delaunator.triangles[e0 + 2];
                        if (i0 >= 0 && i1 >= 0 && i2 >= 0)
                        {
                            Float2 p0 = navMesh.allPoints[i0];
                            Float2 p1 = navMesh.allPoints[i1];
                            Float2 p2 = navMesh.allPoints[i2];
                            area = 0.5f * MathUtils.Abs((p1 - p0).Cross(p2 - p0));
                            if (area < 1.0f)
                            {
                                area = 1.0f;
                            }
                        }
                    }
                    triangleArea[t] = area;
                }

                macroRegionsCount = 0;
                macroRegionGraphDirty = true;
                halfedgeLengthsDirty = true;
                vertexObstacleFlagsDirty = true;

                int cachedGoalsCount = agentCachedGoalValid.Count;
                for (int i = 0; i < cachedGoalsCount; i++)
                {
                    agentCachedGoalValid[i] = 0;
                }
                int cachedMesoCount = agentMesoCacheValid.Count;
                for (int i = 0; i < cachedMesoCount; i++)
                {
                    agentMesoCacheValid[i] = 0;
                }
                int slotByAgentCount = goalSlotByAgent.Count;
                for (int i = 0; i < slotByAgentCount; i++)
                {
                    goalSlotByAgent[i] = -1;
                }

                currentSourceStamp = 0;
                currentRefreshStamp = 0;
                touchedTriangles.Clear();
                diffusedTouchedTriangles.Clear();
                touchedVertices.Clear();
                rawGoalTriangleTouched.Clear();
                goalTriangleTouched.Clear();
                hasSyncedNavMesh = true;
                navMesh.flowFieldNeedsSync = false;
                navMesh.flowFieldCanIncrementalSync = false;
            }
        }

        public void EnsureHalfedgeLengths(NavMesh navMesh)
        {
            if (!halfedgeLengthsDirty)
            {
                return;
            }
            int delaunatorTrianglesCount = navMesh.delaunator.triangles.Count;
            halfedgeLength.Resize(delaunatorTrianglesCount);
            for (int e = 0; e < delaunatorTrianglesCount; e++)
            {
                int eNext = Delaunator.NextHalfedge(e);
                if (eNext < delaunatorTrianglesCount)
                {
                    int ia = navMesh.delaunator.triangles[e];
                    int ib = navMesh.delaunator.triangles[eNext];
                    if (ia >= 0 && ib >= 0)
                    {
                        Float2 pa = navMesh.allPoints[ia];
                        Float2 pb = navMesh.allPoints[ib];
                        halfedgeLength[e] = (pb - pa).Length();
                    }
                    else
                    {
                        halfedgeLength[e] = 0.0f;
                    }
                }
                else
                {
                    halfedgeLength[e] = 0.0f;
                }
            }
            halfedgeLengthsDirty = false;
        }

        public void EnsureMacroRegionGraph(NavMesh navMesh)
        {
            if (!macroRegionGraphDirty)
            {
                return;
            }
            BuildMacroRegionGraph(navMesh);
            macroRegionSmoothedCongestion.Resize(macroRegionsCount);
            macroRegionSmoothedStep.Resize(macroRegionsCount);
            for (int r = 0; r < macroRegionsCount; r++)
            {
                macroRegionSmoothedCongestion[r] = 0.0f;
                macroRegionSmoothedStep[r] = 0;
            }
            macroRegionGraphDirty = false;
        }

        public void EnsureVertexObstacleFlags(NavMesh navMesh)
        {
            if (!vertexObstacleFlagsDirty)
            {
                return;
            }

            int pointsCount = navMesh.allPoints.Count;
            vertexIsObstacleCorner.Resize(pointsCount);
            vertexCongestionSum.Resize(pointsCount);
            vertexCongestionCount.Resize(pointsCount);
            for (int v = 0; v < pointsCount; v++)
            {
                vertexIsObstacleCorner[v] = 0;
                vertexCongestionSum[v] = 0.0f;
                vertexCongestionCount[v] = 0;
            }
            touchedVertices.Clear();

            int trianglesCount = navMesh.trianglesWalkability.Count;
            int delaunatorTrianglesCount = navMesh.delaunator.triangles.Count;
            int halfedgesCount = navMesh.delaunator.halfedges.Count;

            for (int t = 0; t < trianglesCount; t++)
            {
                int e0 = 3 * t;
                if (e0 + 2 < delaunatorTrianglesCount)
                {
                    if (navMesh.trianglesWalkability[t] >= 0)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            int v = navMesh.delaunator.triangles[e0 + k];
                            if (v >= 0 && v < pointsCount)
                            {
                                vertexIsObstacleCorner[v] = 1;
                            }
                        }
                    }
                    else if (navMesh.trianglesWalkability[t] == -1)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            int e = e0 + k;
                            if (e < halfedgesCount && navMesh.delaunator.halfedges[e] == -1)
                            {
                                int va = navMesh.delaunator.triangles[e];
                                if (va >= 0 && va < pointsCount)
                                {
                                    vertexIsObstacleCorner[va] = 1;
                                }
                                int eNext = Delaunator.NextHalfedge(e);
                                if (eNext < delaunatorTrianglesCount)
                                {
                                    int vb = navMesh.delaunator.triangles[eNext];
                                    if (vb >= 0 && vb < pointsCount)
                                    {
                                        vertexIsObstacleCorner[vb] = 1;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            vertexObstacleFlagsDirty = false;
        }

        public float GetDecayedTriangleCongestion(int tri)
        {
            int size = triangleSmoothedCongestion.Count;
            if (tri < 0 || tri >= size)
            {
                return 0.0f;
            }
            float val = triangleSmoothedCongestion[tri];
            if (val <= 0.001f)
            {
                return 0.0f;
            }
            int age = currentStep - triangleSmoothedCongestionStep[tri];
            if (age > 0)
            {
                float decay = MathUtils.Clamp(1.0f - 0.006f * (float)age, 0.0f, 1.0f);
                val *= decay;
            }
            return val;
        }

        public float GetDecayedMacroCongestion(int region)
        {
            int size = macroRegionSmoothedCongestion.Count;
            if (region < 0 || region >= size)
            {
                return 0.0f;
            }
            float val = macroRegionSmoothedCongestion[region];
            if (val <= 0.001f)
            {
                return 0.0f;
            }
            int age = currentStep - macroRegionSmoothedStep[region];
            if (age > 0)
            {
                float decay = MathUtils.Clamp(1.0f - 0.006f * (float)age, 0.0f, 1.0f);
                val *= decay;
            }
            return val;
        }

        public void HeapClear(int trianglesCount)
        {
            int prevStampsCount = visitedStamps.Count;
            if (prevStampsCount < trianglesCount)
            {
                visitedStamps.Resize(trianglesCount);
                for (int i = prevStampsCount; i < trianglesCount; i++)
                {
                    visitedStamps[i] = 0;
                }
            }
            if (heapPositions.Count < trianglesCount)
            {
                heapPositions.Resize(trianglesCount);
            }
            if (heapTriangles.Count < trianglesCount)
            {
                heapTriangles.Resize(trianglesCount);
                heapCosts.Resize(trianglesCount);
            }

            currentStamp++;
            if (currentStamp <= 0 || currentStamp > 1000000000)
            {
                int stampsCount = visitedStamps.Count;
                for (int i = 0; i < stampsCount; i++)
                {
                    visitedStamps[i] = 0;
                }
                currentStamp = 1;
            }

            heapSize = 0;
        }

        public void HeapPushOrDecrease(int tri, float cost)
        {
            int idx = -1;
            if (visitedStamps[tri] != currentStamp)
            {
                visitedStamps[tri] = currentStamp;
                idx = heapSize;
                heapSize++;
                heapTriangles[idx] = tri;
                heapCosts[idx] = cost;
                heapPositions[tri] = idx;
            }
            else
            {
                idx = heapPositions[tri];
                if (idx >= 0 && idx < heapSize && cost < heapCosts[idx])
                {
                    heapCosts[idx] = cost;
                }
                else
                {
                    return;
                }
            }

            int maxIters = heapSize + 8;
            int iters = 0;
            while (idx > 0)
            {
                if (iters >= maxIters)
                {
                    Debug.Log("NavMeshFlowFieldManager::HeapPushOrDecrease exceeded max iterations.");
                    break;
                }
                iters++;

                int parent = (idx - 1) >> 1;
                if (heapCosts[idx] < heapCosts[parent])
                {
                    int triIdx = heapTriangles[idx];
                    int triParent = heapTriangles[parent];
                    float costIdx = heapCosts[idx];
                    float costParent = heapCosts[parent];

                    heapTriangles[idx] = triParent;
                    heapCosts[idx] = costParent;
                    heapPositions[triParent] = idx;

                    heapTriangles[parent] = triIdx;
                    heapCosts[parent] = costIdx;
                    heapPositions[triIdx] = parent;

                    idx = parent;
                }
                else
                {
                    break;
                }
            }
        }

        public int HeapPopMin()
        {
            if (heapSize <= 0)
            {
                return -1;
            }

            int top = heapTriangles[0];
            heapPositions[top] = -1;
            heapSize--;

            if (heapSize > 0)
            {
                int movedTri = heapTriangles[heapSize];
                float movedCost = heapCosts[heapSize];
                heapTriangles[0] = movedTri;
                heapCosts[0] = movedCost;
                heapPositions[movedTri] = 0;

                int idx = 0;
                int maxIters = heapSize + 8;
                int iters = 0;
                while (true)
                {
                    if (iters >= maxIters)
                    {
                        Debug.Log("NavMeshFlowFieldManager::HeapPopMin exceeded max iterations.");
                        break;
                    }
                    iters++;

                    int left = (idx << 1) + 1;
                    if (left >= heapSize)
                    {
                        break;
                    }

                    int smallest = left;
                    int right = left + 1;
                    if (right < heapSize && heapCosts[right] < heapCosts[left])
                    {
                        smallest = right;
                    }

                    if (heapCosts[smallest] < heapCosts[idx])
                    {
                        int triIdx = heapTriangles[idx];
                        int triSmall = heapTriangles[smallest];
                        float costIdx = heapCosts[idx];
                        float costSmall = heapCosts[smallest];

                        heapTriangles[idx] = triSmall;
                        heapCosts[idx] = costSmall;
                        heapPositions[triSmall] = idx;

                        heapTriangles[smallest] = triIdx;
                        heapCosts[smallest] = costIdx;
                        heapPositions[triIdx] = smallest;

                        idx = smallest;
                    }
                    else
                    {
                        break;
                    }
                }
            }

            return top;
        }

        public static float Orient2D(Float2 a, Float2 b, Float2 c)
        {
            Float2 ba = b - a;
            Float2 ca = c - a;
            return ba.Cross(ca);
        }

        public static Float2 ComputeInsetPortalPoint(
            Float2 a,
            Float2 b,
            float edgeLen,
            Float2 anchor,
            float insetMax)
        {
            if (edgeLen <= 1e-5f)
            {
                return a;
            }

            Float2 diff = b - a;
            Float2 dir = diff * (1.0f / edgeLen);
            float t = Float2.Dot(anchor - a, dir);
            float inset = MathUtils.Min(insetMax, 0.25f * edgeLen);
            float clampedT = MathUtils.Clamp(t, inset, edgeLen - inset);
            return a + dir * clampedT;
        }

        public static Float2 ComputeInsetCornerTarget(
            Float2 cornerPos,
            int otherVertex,
            NavMesh navMesh)
        {
            if (otherVertex >= 0 && otherVertex < navMesh.allPoints.Count)
            {
                Float2 insetDir = navMesh.allPoints[otherVertex] - cornerPos;
                float insetLenSqr = insetDir.LengthSquared();
                if (insetLenSqr > 1e-8f)
                {
                    float insetLen = MathUtils.Sqrt(insetLenSqr);
                    float inset = MathUtils.Min(0.25f, 0.20f * insetLen);
                    return cornerPos + insetDir * (inset / insetLen);
                }
            }
            return cornerPos;
        }

        public static Float2 ComputeLaneInsetCornerTarget(
            Float2 position,
            Float2 apex,
            Float2 cornerPos,
            int otherVertex,
            bool isObstacleCorner,
            bool hasOppositeRay,
            Float2 oppositeRayPos,
            bool isLeftCorner,
            NavMesh navMesh)
        {
            if (otherVertex >= 0 && otherVertex < navMesh.allPoints.Count)
            {
                Float2 edge = navMesh.allPoints[otherVertex] - cornerPos;
                float edgeLenSqr = edge.LengthSquared();
                if (edgeLenSqr > 1e-8f)
                {
                    float edgeLen = MathUtils.Sqrt(edgeLenSqr);
                    Float2 dir = edge * (1.0f / edgeLen);
                    float minInset = MathUtils.Min(0.30f, 0.20f * edgeLen);
                    float maxInset = isObstacleCorner ? MathUtils.Min(1.60f, 0.35f * edgeLen) : (0.48f * edgeLen);
                    float laneFactor = isObstacleCorner ? 0.30f : 0.85f;
                    float projT = Float2.Dot(position - cornerPos, dir);
                    float desiredT = MathUtils.Clamp(projT * laneFactor, minInset, maxInset);
                    Float2 cand = cornerPos + dir * desiredT;

                    float cornerSide = Orient2D(apex, cornerPos, cand);
                    bool behindCorner =
                        (isLeftCorner && cornerSide < 0.0f) ||
                        (!isLeftCorner && cornerSide > 0.0f);
                    if (behindCorner)
                    {
                        Float2 toCorner = cornerPos - apex;
                        float toCornerLenSqr = toCorner.LengthSquared();
                        if (toCornerLenSqr > 1e-8f)
                        {
                            float invLen = 1.0f / MathUtils.Sqrt(toCornerLenSqr);
                            Float2 tc = toCorner * invLen;
                            Float2 inward = isLeftCorner ? new Float2(-tc.y, tc.x) : new Float2(tc.y, -tc.x);
                            float safeInset = MathUtils.Min(0.25f, minInset);
                            cand = cornerPos + inward * safeInset;
                            if (hasOppositeRay)
                            {
                                float oppSide = Orient2D(apex, oppositeRayPos, cand);
                                if ((isLeftCorner && oppSide > 0.0f) || (!isLeftCorner && oppSide < 0.0f))
                                {
                                    cand = cornerPos + inward * (0.25f * safeInset);
                                }
                            }
                            return cand;
                        }
                        return cornerPos;
                    }

                    if (hasOppositeRay)
                    {
                        float side = Orient2D(apex, oppositeRayPos, cand);
                        if ((isLeftCorner && side > 0.0f) || (!isLeftCorner && side < 0.0f))
                        {
                            if (!isObstacleCorner)
                            {
                                Float2 midCand = cornerPos + dir * (0.5f * (minInset + desiredT));
                                float midSide = Orient2D(apex, oppositeRayPos, midCand);
                                if (!((isLeftCorner && midSide > 0.0f) || (!isLeftCorner && midSide < 0.0f)))
                                {
                                    return midCand;
                                }
                            }
                            return cornerPos + dir * minInset;
                        }
                    }
                    return cand;
                }
            }
            return cornerPos;
        }

        public static Float2 ComputeTriangleCentroid(int tri, NavMesh navMesh)
        {
            int delaunatorTrianglesCount = navMesh.delaunator.triangles.Count;
            int pointsCount = navMesh.allPoints.Count;
            int e0 = 3 * tri;
            if (tri >= 0 && e0 + 2 < delaunatorTrianglesCount)
            {
                int i0 = navMesh.delaunator.triangles[e0];
                int i1 = navMesh.delaunator.triangles[e0 + 1];
                int i2 = navMesh.delaunator.triangles[e0 + 2];
                if (i0 >= 0 && i0 < pointsCount &&
                    i1 >= 0 && i1 < pointsCount &&
                    i2 >= 0 && i2 < pointsCount)
                {
                    return (navMesh.allPoints[i0] + navMesh.allPoints[i1] + navMesh.allPoints[i2]) * (1.0f / 3.0f);
                }
            }
            return Float2.Zero();
        }

        public static Float2 ComputeTriangleExitMidpoint(int tri, int exitHalfedge, NavMesh navMesh)
        {
            int delaunatorTrianglesCount = navMesh.delaunator.triangles.Count;
            int pointsCount = navMesh.allPoints.Count;
            int nextHalf = Delaunator.NextHalfedge(exitHalfedge);
            if (exitHalfedge >= 0 &&
                exitHalfedge < delaunatorTrianglesCount &&
                nextHalf >= 0 &&
                nextHalf < delaunatorTrianglesCount)
            {
                int ia = navMesh.delaunator.triangles[exitHalfedge];
                int ib = navMesh.delaunator.triangles[nextHalf];
                if (ia >= 0 && ia < pointsCount && ib >= 0 && ib < pointsCount)
                {
                    return (navMesh.allPoints[ia] + navMesh.allPoints[ib]) * 0.5f;
                }
            }
            return ComputeTriangleCentroid(tri, navMesh);
        }

        public void BuildFlowField(
            int slot,
            int goalTriangle,
            Float2 goalPosition,
            bool goalIsClamped,
            int groupCount,
            bool isRefresh,
            List<Agent> agents,
            NavMesh navMesh)
        {
            int trianglesCount = navMesh.trianglesWalkability.Count;
            int halfedgesCount = navMesh.delaunator.halfedges.Count;
            int delaunatorTrianglesCount = navMesh.delaunator.triangles.Count;
            int regionsCount = navMesh.triangleWalkableRegionIds.Count;
            int goalWalkableRegion =
                (goalTriangle >= 0 && goalTriangle < regionsCount)
                    ? navMesh.triangleWalkableRegionIds[goalTriangle]
                    : -1;

            if (goalTriangle < 0 ||
                goalTriangle >= trianglesCount ||
                navMesh.trianglesWalkability[goalTriangle] != -1)
            {
                flowFields[slot].Clear();
                return;
            }

            EnsureHalfedgeLengths(navMesh);
            EnsureMacroRegionGraph(navMesh);
            EnsureVertexObstacleFlags(navMesh);

            float crowdCongestionScale = MathUtils.InterpolateClamped((float)groupCount, 12.0f, 220.0f, 0.35f, 1.30f);

            int prevStamp = 0;
            if (isRefresh &&
                flowFields[slot].goalTriangle == goalTriangle &&
                flowFields[slot].isBuiltForCurrentNavMesh)
            {
                prevStamp = flowFields[slot].fieldStamp;
            }

            int oldGoalTri = flowFields[slot].goalTriangle;
            if (oldGoalTri >= 0 &&
                oldGoalTri < trianglesCount &&
                triangleToFieldSlot[oldGoalTri] == slot)
            {
                triangleToFieldSlot[oldGoalTri] = -1;
            }

            int prevStampsCount = flowFields[slot].triangleStamp.Count;
            if (prevStampsCount < trianglesCount)
            {
                flowFields[slot].triangleStamp.Resize(trianglesCount);
                for (int t = prevStampsCount; t < trianglesCount; t++)
                {
                    flowFields[slot].triangleStamp[t] = 0;
                }
            }
            if (flowFields[slot].triangleCost.Count < trianglesCount)
            {
                flowFields[slot].triangleCost.Resize(trianglesCount);
                flowFields[slot].triangleNextHalfedge.Resize(trianglesCount);
                flowFields[slot].triangleNextTriangle.Resize(trianglesCount);
                flowFields[slot].trianglePortalPoint.Resize(trianglesCount);
                flowFields[slot].triangleBuiltCongestion.Resize(trianglesCount);
            }

            flowFields[slot].fieldStamp++;
            if (flowFields[slot].fieldStamp <= 0 || flowFields[slot].fieldStamp > 1000000000)
            {
                int stampsSize = flowFields[slot].triangleStamp.Count;
                for (int t = 0; t < stampsSize; t++)
                {
                    flowFields[slot].triangleStamp[t] = 0;
                }
                flowFields[slot].fieldStamp = 1;
            }
            int stamp = flowFields[slot].fieldStamp;

            currentSourceStamp++;
            if (currentSourceStamp <= 0 || currentSourceStamp > 1000000000)
            {
                int sourceStampsSize = sourceTargetStamps.Count;
                for (int t = 0; t < sourceStampsSize; t++)
                {
                    sourceTargetStamps[t] = 0;
                }
                currentSourceStamp = 1;
            }

            currentMacroSourceStamp++;
            if (currentMacroSourceStamp <= 0 || currentMacroSourceStamp > 1000000000)
            {
                for (int r = 0; r < macroRegionsCount; r++)
                {
                    macroSourceStamps[r] = 0;
                }
                currentMacroSourceStamp = 1;
            }
            macroSourceRegionList.Clear();

            int agentsCount = agents.Count;
            int maxListIters = agentsCount + 1;
            int listIters = 0;
            int uncoveredSources = 0;
            int uncoveredMacroSources = 0;
            int groupAgent = goalTriangleFirstAgent[goalTriangle];
            while (groupAgent != -1)
            {
                if (listIters >= maxListIters)
                {
                    Debug.Log("NavMeshFlowFieldManager::BuildFlowField exceeded max group list iterations.");
                    break;
                }
                listIters++;

                int srcTri = agents[groupAgent].currentTriangle;
                bool sameWalkableRegion =
                    (goalWalkableRegion < 0) ||
                    (srcTri >= 0 && srcTri < regionsCount && navMesh.triangleWalkableRegionIds[srcTri] == goalWalkableRegion);
                if (srcTri >= 0 &&
                    srcTri < trianglesCount &&
                    navMesh.trianglesWalkability[srcTri] == -1 &&
                    sameWalkableRegion)
                {
                    if (sourceTargetStamps[srcTri] != currentSourceStamp)
                    {
                        sourceTargetStamps[srcTri] = currentSourceStamp;
                        uncoveredSources++;
                    }

                    if (macroRegionsCount > 0)
                    {
                        int srcR = triangleMacroRegion[srcTri];
                        if (srcR >= 0 &&
                            srcR < macroRegionsCount &&
                            macroSourceStamps[srcR] != currentMacroSourceStamp)
                        {
                            macroSourceStamps[srcR] = currentMacroSourceStamp;
                            macroSourceRegionList.Add(srcR);
                            uncoveredMacroSources++;
                        }
                    }
                }
                groupAgent = agentNextInGoalGroup[groupAgent];
            }

            if (uncoveredSources == 0)
            {
                flowFields[slot].goalTriangle = goalTriangle;
                flowFields[slot].goalPosition = goalPosition;
                flowFields[slot].goalIsClamped = goalIsClamped;
                flowFields[slot].isBuiltForCurrentNavMesh = true;
                flowFields[slot].lastRebuiltStep = currentStep;
                triangleToFieldSlot[goalTriangle] = slot;

                flowFields[slot].triangleStamp[goalTriangle] = stamp;
                flowFields[slot].triangleCost[goalTriangle] = 0.0f;
                flowFields[slot].triangleNextHalfedge[goalTriangle] = -1;
                flowFields[slot].triangleNextTriangle[goalTriangle] = -1;
                flowFields[slot].trianglePortalPoint[goalTriangle] = goalPosition;
                flowFields[slot].triangleBuiltCongestion[goalTriangle] = 0.0f;
                flowFields[slot].lastBuildCongestionSum = 0.0f;
                flowFields[slot].nextAllowedRefreshStep = currentStep + 90;
                flowFields[slot].isComplete = false;
                return;
            }

            bool useCorridorPruning = false;
            if (macroRegionsCount > 0 && uncoveredMacroSources > 0)
            {
                int goalRegion = triangleMacroRegion[goalTriangle];
                if (goalRegion >= 0 && goalRegion < macroRegionsCount)
                {
                    HeapClear(macroRegionsCount);
                    macroDist[goalRegion] = 0.0f;
                    macroParent[goalRegion] = -1;
                    HeapPushOrDecrease(goalRegion, 0.0f);

                    float worldSpan = MathUtils.Max(
                        navMesh.worldBounds.maxX - navMesh.worldBounds.minX,
                        navMesh.worldBounds.maxY - navMesh.worldBounds.minY);
                    float cellDiag = MathUtils.Max(worldSpan * 0.125f, 40.0f);
                    bool hasStopMacroCost = false;
                    float stopMacroCost = 1e30f;
                    int maxMacroIters = macroRegionsCount * 4 + 64;
                    int macroIters = 0;

                    while (heapSize > 0)
                    {
                        if (macroIters >= maxMacroIters)
                        {
                            Debug.Log("NavMeshFlowFieldManager::BuildFlowField exceeded max Macro Dijkstra iterations.");
                            break;
                        }
                        macroIters++;

                        int uReg = HeapPopMin();
                        if (uReg < 0)
                        {
                            break;
                        }

                        float distU = macroDist[uReg];
                        if (hasStopMacroCost && distU > stopMacroCost)
                        {
                            break;
                        }

                        if (macroSourceStamps[uReg] == currentMacroSourceStamp)
                        {
                            macroSourceStamps[uReg] = 0;
                            uncoveredMacroSources--;
                            if (uncoveredMacroSources <= 0)
                            {
                                hasStopMacroCost = true;
                                stopMacroCost = distU * 1.20f + cellDiag * 0.75f;
                            }
                        }

                        int edgeStart = macroEdgeStarts[uReg];
                        int edgeEnd = macroEdgeStarts[uReg + 1];
                        for (int ei = edgeStart; ei < edgeEnd; ei++)
                        {
                            int vReg = macroEdgeTargets[ei];
                            bool vSettled = (visitedStamps[vReg] == currentStamp && heapPositions[vReg] == -1);
                            if (!vSettled)
                            {
                                float edgeLen = macroEdgeLengths[ei];
                                float macroCong = GetDecayedMacroCongestion(vReg) * crowdCongestionScale;
                                float candCost = distU + edgeLen * (1.0f + macroCong);
                                bool vUnvisited = (visitedStamps[vReg] != currentStamp);
                                if (vUnvisited || candCost < macroDist[vReg])
                                {
                                    macroDist[vReg] = candCost;
                                    macroParent[vReg] = uReg;
                                    HeapPushOrDecrease(vReg, candCost);
                                }
                            }
                        }
                    }

                    if (uncoveredMacroSources == 0)
                    {
                        currentMacroCorridorStamp++;
                        if (currentMacroCorridorStamp <= 0 || currentMacroCorridorStamp > 1000000000)
                        {
                            for (int r = 0; r < macroRegionsCount; r++)
                            {
                                macroCorridorStamps[r] = 0;
                            }
                            currentMacroCorridorStamp = 1;
                        }

                        macroCorridorStamps[goalRegion] = currentMacroCorridorStamp;
                        int goalEdgeStart = macroEdgeStarts[goalRegion];
                        int goalEdgeEnd = macroEdgeStarts[goalRegion + 1];
                        for (int ei = goalEdgeStart; ei < goalEdgeEnd; ei++)
                        {
                            macroCorridorStamps[macroEdgeTargets[ei]] = currentMacroCorridorStamp;
                        }

                        int sourcesListCount = macroSourceRegionList.Count;
                        int maxTraceSteps = macroRegionsCount + 1;
                        for (int s = 0; s < sourcesListCount; s++)
                        {
                            int r = macroSourceRegionList[s];
                            int traceSteps = 0;
                            while (r != -1)
                            {
                                if (traceSteps >= maxTraceSteps)
                                {
                                    Debug.Log("NavMeshFlowFieldManager::BuildFlowField exceeded max macro trace iterations.");
                                    break;
                                }
                                traceSteps++;

                                macroCorridorStamps[r] = currentMacroCorridorStamp;
                                int rStart = macroEdgeStarts[r];
                                int rEnd = macroEdgeStarts[r + 1];
                                for (int ei = rStart; ei < rEnd; ei++)
                                {
                                    macroCorridorStamps[macroEdgeTargets[ei]] = currentMacroCorridorStamp;
                                }

                                if (r == goalRegion)
                                {
                                    break;
                                }
                                r = macroParent[r];
                            }
                        }

                        useCorridorPruning = true;
                    }
                }
            }

            flowFields[slot].goalTriangle = goalTriangle;
            flowFields[slot].goalPosition = goalPosition;
            flowFields[slot].goalIsClamped = goalIsClamped;
            flowFields[slot].isBuiltForCurrentNavMesh = true;
            flowFields[slot].lastRebuiltStep = currentStep;
            triangleToFieldSlot[goalTriangle] = slot;

            bool stoppedEarly = false;
            float builtCongestionSum = 0.0f;
            int comparedTriangles = 0;
            int flippedTriangles = 0;
            if (prevStamp > 0)
            {
                currentRefreshStamp++;
                if (currentRefreshStamp <= 0 || currentRefreshStamp > 1000000000)
                {
                    int prevStampsSize = refreshPrevStamps.Count;
                    for (int t = 0; t < prevStampsSize; t++)
                    {
                        refreshPrevStamps[t] = 0;
                    }
                    currentRefreshStamp = 1;
                }
            }
            int maxAttempts = useCorridorPruning ? 2 : 1;

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                if (attempt > 0)
                {
                    useCorridorPruning = false;
                    flowFields[slot].fieldStamp++;
                    if (flowFields[slot].fieldStamp <= 0 || flowFields[slot].fieldStamp > 1000000000)
                    {
                        int stampsSize = flowFields[slot].triangleStamp.Count;
                        for (int t = 0; t < stampsSize; t++)
                        {
                            flowFields[slot].triangleStamp[t] = 0;
                        }
                        flowFields[slot].fieldStamp = 1;
                    }
                    stamp = flowFields[slot].fieldStamp;

                    currentSourceStamp++;
                    if (currentSourceStamp <= 0 || currentSourceStamp > 1000000000)
                    {
                        int sourceStampsSize = sourceTargetStamps.Count;
                        for (int t = 0; t < sourceStampsSize; t++)
                        {
                            sourceTargetStamps[t] = 0;
                        }
                        currentSourceStamp = 1;
                    }

                    uncoveredSources = 0;
                    listIters = 0;
                    groupAgent = goalTriangleFirstAgent[goalTriangle];
                    while (groupAgent != -1)
                    {
                        if (listIters >= maxListIters)
                        {
                            Debug.Log("NavMeshFlowFieldManager::BuildFlowField exceeded max retry group list iterations.");
                            break;
                        }
                        listIters++;

                        int srcTri = agents[groupAgent].currentTriangle;
                        bool sameWalkableRegion =
                            (goalWalkableRegion < 0) ||
                            (srcTri >= 0 && srcTri < regionsCount && navMesh.triangleWalkableRegionIds[srcTri] == goalWalkableRegion);
                        if (srcTri >= 0 &&
                            srcTri < trianglesCount &&
                            navMesh.trianglesWalkability[srcTri] == -1 &&
                            sameWalkableRegion &&
                            sourceTargetStamps[srcTri] != currentSourceStamp)
                        {
                            sourceTargetStamps[srcTri] = currentSourceStamp;
                            uncoveredSources++;
                        }
                        groupAgent = agentNextInGoalGroup[groupAgent];
                    }
                }

                flowFields[slot].triangleStamp[goalTriangle] = stamp;
                flowFields[slot].triangleCost[goalTriangle] = 0.0f;
                flowFields[slot].triangleNextHalfedge[goalTriangle] = -1;
                flowFields[slot].triangleNextTriangle[goalTriangle] = -1;
                flowFields[slot].trianglePortalPoint[goalTriangle] = goalPosition;
                float goalDiffCong = GetDecayedTriangleCongestion(goalTriangle);
                flowFields[slot].triangleBuiltCongestion[goalTriangle] = goalDiffCong;
                builtCongestionSum = goalDiffCong;

                HeapClear(trianglesCount);
                HeapPushOrDecrease(goalTriangle, 0.0f);

                comparedTriangles = 0;
                flippedTriangles = 0;
                bool hasStopCost = false;
                float stopCost = 1e30f;
                stoppedEarly = false;
                int maxIters = trianglesCount * 4 + 64;
                int iters = 0;
                while (heapSize > 0)
                {
                    if (iters >= maxIters)
                    {
                        Debug.Log("NavMeshFlowFieldManager::BuildFlowField exceeded max Dijkstra iterations.");
                        stoppedEarly = true;
                        break;
                    }
                    iters++;

                    int u = HeapPopMin();
                    if (u < 0)
                    {
                        break;
                    }

                    if (prevStamp > 0 && refreshPrevStamps[u] == currentRefreshStamp)
                    {
                        comparedTriangles++;
                        if (flowFields[slot].triangleNextTriangle[u] != refreshPrevNextTriangle[u])
                        {
                            flippedTriangles++;
                        }
                    }

                    float costU = flowFields[slot].triangleCost[u];
                    if (hasStopCost && costU > stopCost)
                    {
                        stoppedEarly = true;
                        break;
                    }

                    if (sourceTargetStamps[u] == currentSourceStamp)
                    {
                        sourceTargetStamps[u] = 0;
                        uncoveredSources--;
                        if (uncoveredSources <= 0)
                        {
                            hasStopCost = true;
                            stopCost = costU * 1.15f + 20.0f;
                        }
                    }

                    Float2 anchorU = flowFields[slot].trianglePortalPoint[u];

                    for (int k = 0; k < 3; k++)
                    {
                        int e = 3 * u + k;
                        if (e < halfedgesCount)
                        {
                            int opp = navMesh.delaunator.halfedges[e];
                            if (opp >= 0)
                            {
                                int v = Delaunator.TriangleOfEdge(opp);
                                if (v >= 0 && v < trianglesCount && navMesh.trianglesWalkability[v] == -1)
                                {
                                    bool allowedByCorridor = true;
                                    if (useCorridorPruning)
                                    {
                                        int vReg = triangleMacroRegion[v];
                                        if (vReg >= 0 && macroCorridorStamps[vReg] != currentMacroCorridorStamp)
                                        {
                                            allowedByCorridor = false;
                                        }
                                    }

                                    bool vSettled = (visitedStamps[v] == currentStamp && heapPositions[v] == -1);
                                    if (allowedByCorridor && !vSettled)
                                    {
                                        int oppNext = Delaunator.NextHalfedge(opp);
                                        if (opp < delaunatorTrianglesCount && oppNext < delaunatorTrianglesCount)
                                        {
                                            Float2 ptA = navMesh.allPoints[navMesh.delaunator.triangles[opp]];
                                            Float2 ptB = navMesh.allPoints[navMesh.delaunator.triangles[oppNext]];
                                            float edgeLen = halfedgeLength[opp];
                                            Float2 portalPt = ComputeInsetPortalPoint(ptA, ptB, edgeLen, anchorU, 0.25f);
                                            float stepDist = MathUtils.Max((portalPt - anchorU).Length(), 0.01f);
                                            float diffCong = GetDecayedTriangleCongestion(v);

                                            int prevParentV = -1;
                                            if (prevStamp > 0)
                                            {
                                                if (refreshPrevStamps[v] == currentRefreshStamp)
                                                {
                                                    prevParentV = refreshPrevNextTriangle[v];
                                                }
                                                else
                                                {
                                                    if (flowFields[slot].triangleStamp[v] == prevStamp)
                                                    {
                                                        prevParentV = flowFields[slot].triangleNextTriangle[v];
                                                        refreshPrevNextTriangle[v] = prevParentV;
                                                        refreshPrevStamps[v] = currentRefreshStamp;
                                                    }
                                                }
                                            }

                                            float weightedStep = stepDist * (1.0f + diffCong * crowdCongestionScale);
                                            if (prevParentV != -1 && prevParentV == u)
                                            {
                                                weightedStep *= 0.88f;
                                            }
                                            float candidateCost = costU + weightedStep;

                                            bool vUnset = (flowFields[slot].triangleStamp[v] != stamp);
                                            if (vUnset || candidateCost < flowFields[slot].triangleCost[v])
                                            {
                                                if (vUnset)
                                                {
                                                    builtCongestionSum += diffCong;
                                                }
                                                flowFields[slot].triangleStamp[v] = stamp;
                                                flowFields[slot].triangleCost[v] = candidateCost;
                                                flowFields[slot].triangleNextHalfedge[v] = opp;
                                                flowFields[slot].triangleNextTriangle[v] = u;
                                                flowFields[slot].trianglePortalPoint[v] = portalPt;
                                                flowFields[slot].triangleBuiltCongestion[v] = diffCong;
                                                HeapPushOrDecrease(v, candidateCost);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (!useCorridorPruning || uncoveredSources <= 0)
                {
                    break;
                }
            }

            flowFields[slot].lastBuildCongestionSum = builtCongestionSum;
            flowFields[slot].isComplete = (!stoppedEarly && !useCorridorPruning);

            int effectiveRefreshInterval = 90;
            if (groupCount >= 120)
            {
                effectiveRefreshInterval = 60;
            }
            else
            {
                if (groupCount < 40)
                {
                    effectiveRefreshInterval = 135;
                }
            }
            if (isRefresh && comparedTriangles > 0 && (flippedTriangles * 10 >= comparedTriangles))
            {
                flowFields[slot].nextAllowedRefreshStep = currentStep + 180;
            }
            else
            {
                flowFields[slot].nextAllowedRefreshStep = currentStep + effectiveRefreshInterval;
            }
        }

        public void ComputeDiffusedAndMacroCongestion(List<Agent> agents, NavMesh navMesh)
        {
            EnsureMacroRegionGraph(navMesh);
            EnsureVertexObstacleFlags(navMesh);

            int trianglesCount = navMesh.trianglesWalkability.Count;
            int halfedgesCount = navMesh.delaunator.halfedges.Count;

            int prevTouchedCount = touchedTriangles.Count;
            for (int k = 0; k < prevTouchedCount; k++)
            {
                int t = touchedTriangles[k];
                if (t >= 0 && t < trianglesCount)
                {
                    triangleOccupancy[t] = 0.0f;
                    triangleCongestion[t] = 0.0f;
                }
            }
            touchedTriangles.Clear();

            int agentsCount = agents.Count;
            int slotsSize = goalSlotByAgent.Count;
            for (int i = 0; i < agentsCount; i++)
            {
                if (agents[i].speed > 0.0f)
                {
                    int curTri = agents[i].currentTriangle;
                    if (curTri >= 0 &&
                        curTri < trianglesCount &&
                        navMesh.trianglesWalkability[curTri] == -1)
                    {
                        int slot = (i < slotsSize) ? goalSlotByAgent[i] : -1;
                        bool hasValidSlot =
                            agents[i].followingPath &&
                            slot >= 0 &&
                            slot < maxFlowFields &&
                            flowFields[slot].isBuiltForCurrentNavMesh &&
                            flowFields[slot].goalTriangle != -1;
                        if (hasValidSlot)
                        {
                            if (triangleOccupancy[curTri] == 0.0f)
                            {
                                touchedTriangles.Add(curTri);
                            }
                            triangleOccupancy[curTri] += 0.65f;

                            if (flowFields[slot].IsTriangleCovered(curTri))
                            {
                                int next1 = flowFields[slot].triangleNextTriangle[curTri];
                                if (next1 >= 0 && next1 < trianglesCount && navMesh.trianglesWalkability[next1] == -1)
                                {
                                    if (triangleOccupancy[next1] == 0.0f)
                                    {
                                        touchedTriangles.Add(next1);
                                    }
                                    triangleOccupancy[next1] += 0.30f;

                                    if (flowFields[slot].IsTriangleCovered(next1))
                                    {
                                        int next2 = flowFields[slot].triangleNextTriangle[next1];
                                        if (next2 >= 0 && next2 < trianglesCount && navMesh.trianglesWalkability[next2] == -1)
                                        {
                                            if (triangleOccupancy[next2] == 0.0f)
                                            {
                                                touchedTriangles.Add(next2);
                                            }
                                            triangleOccupancy[next2] += 0.15f;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (triangleOccupancy[curTri] == 0.0f)
                            {
                                touchedTriangles.Add(curTri);
                            }
                            triangleOccupancy[curTri] += 1.0f;
                        }
                    }
                }
            }

            int prevDiffusedCount = diffusedTouchedTriangles.Count;
            for (int k = 0; k < prevDiffusedCount; k++)
            {
                int t = diffusedTouchedTriangles[k];
                if (t >= 0 && t < trianglesCount)
                {
                    triangleDiffusedCongestion[t] = 0.0f;
                    diffusedTouchedMarks[t] = 0;
                }
            }
            diffusedTouchedTriangles.Clear();

            int prevMacroTouchedCount = touchedMacroRegions.Count;
            for (int k = 0; k < prevMacroTouchedCount; k++)
            {
                int r = touchedMacroRegions[k];
                if (r >= 0 && r < macroRegionsCount)
                {
                    macroRegionOccupancy[r] = 0.0f;
                    macroRegionCongestion[r] = 0.0f;
                }
            }
            touchedMacroRegions.Clear();

            int touchedCount = touchedTriangles.Count;
            for (int k = 0; k < touchedCount; k++)
            {
                int t = touchedTriangles[k];
                float rawDensity = triangleOccupancy[t] / MathUtils.Max(triangleArea[t], 1.0f);
                float cong = MathUtils.Min(
                    maxCongestionMultiplier,
                    rawDensity * congestionWeight * 2.0f);
                triangleCongestion[t] = cong;

                if (diffusedTouchedMarks[t] == 0)
                {
                    diffusedTouchedMarks[t] = 1;
                    diffusedTouchedTriangles.Add(t);
                }
                triangleDiffusedCongestion[t] = MathUtils.Min(
                    maxCongestionMultiplier,
                    triangleDiffusedCongestion[t] + 0.60f * cong);

                int edgeBase = 3 * t;
                if (edgeBase + 2 < halfedgesCount)
                {
                    for (int e = 0; e < 3; e++)
                    {
                        int opp = navMesh.delaunator.halfedges[edgeBase + e];
                        if (opp >= 0)
                        {
                            int nb1 = Delaunator.TriangleOfEdge(opp);
                            if (nb1 >= 0 && nb1 < trianglesCount && navMesh.trianglesWalkability[nb1] == -1)
                            {
                                if (diffusedTouchedMarks[nb1] == 0)
                                {
                                    diffusedTouchedMarks[nb1] = 1;
                                    diffusedTouchedTriangles.Add(nb1);
                                }
                                triangleDiffusedCongestion[nb1] = MathUtils.Min(
                                    maxCongestionMultiplier,
                                    triangleDiffusedCongestion[nb1] + 0.16f * cong);

                                if (cong > 0.25f)
                                {
                                    int nb1EdgeBase = 3 * nb1;
                                    if (nb1EdgeBase + 2 < halfedgesCount)
                                    {
                                        for (int e2 = 0; e2 < 3; e2++)
                                        {
                                            int opp2 = navMesh.delaunator.halfedges[nb1EdgeBase + e2];
                                            if (opp2 >= 0)
                                            {
                                                int nb2 = Delaunator.TriangleOfEdge(opp2);
                                                if (nb2 >= 0 &&
                                                    nb2 < trianglesCount &&
                                                    nb2 != t &&
                                                    nb2 != nb1 &&
                                                    navMesh.trianglesWalkability[nb2] == -1)
                                                {
                                                    if (diffusedTouchedMarks[nb2] == 0)
                                                    {
                                                        diffusedTouchedMarks[nb2] = 1;
                                                        diffusedTouchedTriangles.Add(nb2);
                                                    }
                                                    triangleDiffusedCongestion[nb2] = MathUtils.Min(
                                                        maxCongestionMultiplier,
                                                        triangleDiffusedCongestion[nb2] + 0.06f * cong);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (macroRegionsCount > 0)
                {
                    int r = triangleMacroRegion[t];
                    if (r >= 0 && r < macroRegionsCount)
                    {
                        if (macroRegionOccupancy[r] == 0.0f)
                        {
                            touchedMacroRegions.Add(r);
                        }
                        macroRegionOccupancy[r] += triangleOccupancy[t];
                    }
                }
            }

            int newDiffusedCount = diffusedTouchedTriangles.Count;
            int pointsCount = navMesh.allPoints.Count;
            int delaunatorTrianglesCount = navMesh.delaunator.triangles.Count;
            int vertexSumsCount = vertexCongestionSum.Count;

            for (int k = 0; k < newDiffusedCount; k++)
            {
                int t = diffusedTouchedTriangles[k];
                int e0 = 3 * t;
                if (e0 + 2 < delaunatorTrianglesCount)
                {
                    float tCong = triangleDiffusedCongestion[t];
                    for (int c = 0; c < 3; c++)
                    {
                        int v = navMesh.delaunator.triangles[e0 + c];
                        if (v >= 0 && v < pointsCount && v < vertexSumsCount)
                        {
                            if (vertexCongestionCount[v] == 0)
                            {
                                touchedVertices.Add(v);
                            }
                            vertexCongestionSum[v] += tCong;
                            vertexCongestionCount[v]++;
                        }
                    }
                }
            }

            for (int k = 0; k < newDiffusedCount; k++)
            {
                int t = diffusedTouchedTriangles[k];
                int e0 = 3 * t;
                if (e0 + 2 < delaunatorTrianglesCount)
                {
                    float vSum = 0.0f;
                    int vValid = 0;
                    for (int c = 0; c < 3; c++)
                    {
                        int v = navMesh.delaunator.triangles[e0 + c];
                        if (v >= 0 && v < pointsCount && v < vertexSumsCount && vertexCongestionCount[v] > 0)
                        {
                            vSum += vertexCongestionSum[v] / (float)vertexCongestionCount[v];
                            vValid++;
                        }
                    }
                    if (vValid > 0)
                    {
                        float vAvg = vSum / (float)vValid;
                        float blendedV = 0.55f * triangleDiffusedCongestion[t] + 0.45f * vAvg;
                        triangleDiffusedCongestion[t] = MathUtils.Min(maxCongestionMultiplier, blendedV);
                    }
                }
            }

            int touchedVerticesCount = touchedVertices.Count;
            for (int k = 0; k < touchedVerticesCount; k++)
            {
                int v = touchedVertices[k];
                if (v >= 0 && v < vertexSumsCount)
                {
                    vertexCongestionSum[v] = 0.0f;
                    vertexCongestionCount[v] = 0;
                }
            }
            touchedVertices.Clear();

            for (int k = 0; k < newDiffusedCount; k++)
            {
                int t = diffusedTouchedTriangles[k];
                float prevS = GetDecayedTriangleCongestion(t);
                float blended = prevS * 0.60f + triangleDiffusedCongestion[t] * 0.40f;
                triangleSmoothedCongestion[t] = MathUtils.Min(maxCongestionMultiplier, blended);
                triangleSmoothedCongestionStep[t] = currentStep;
            }

            int macroTouchedCount = touchedMacroRegions.Count;
            for (int k = 0; k < macroTouchedCount; k++)
            {
                int r = touchedMacroRegions[k];
                float rawRegDensity = macroRegionOccupancy[r] / MathUtils.Max(macroRegionArea[r], 1.0f);
                float rawMacroCong = MathUtils.Min(
                    maxCongestionMultiplier,
                    rawRegDensity * congestionWeight * 2.0f);
                macroRegionCongestion[r] = rawMacroCong;

                float prevMs = GetDecayedMacroCongestion(r);
                float blendedM = prevMs * 0.60f + rawMacroCong * 0.40f;
                macroRegionSmoothedCongestion[r] = MathUtils.Min(maxCongestionMultiplier, blendedM);
                macroRegionSmoothedStep[r] = currentStep;
            }
        }

        public void PrepareFlowFields(
            List<Agent> agents,
            List<Float2> agentPositions,
            NavMesh navMesh)
        {
            int trianglesCount = navMesh.trianglesWalkability.Count;
            bool navMeshChanged =
                (!hasSyncedNavMesh) ||
                navMesh.flowFieldNeedsSync ||
                (triangleToFieldSlot.Count != trianglesCount);

            SyncWithNavMesh(navMesh);

            int halfedgesCount = navMesh.delaunator.halfedges.Count;
            int delaunatorTrianglesCount = navMesh.delaunator.triangles.Count;
            int regionsCount = navMesh.triangleWalkableRegionIds.Count;
            int agentsCount = agents.Count;

            if (trianglesCount == 0 || agentsCount == 0)
            {
                goalSlotByAgent.Resize(agentsCount);
                for (int i = 0; i < agentsCount; i++)
                {
                    goalSlotByAgent[i] = -1;
                }
                return;
            }

            currentStep++;
            if (currentStep >= 1000000000)
            {
                RebaseStepCounters();
            }

            if (!navMeshChanged &&
                lastPreparedAgentsCount > 0 &&
                agentsCount > lastPreparedAgentsCount)
            {
                int prevSize = agentCachedGoalValid.Count;
                goalSlotByAgent.Resize(agentsCount);
                agentGoalTriangle.Resize(agentsCount);
                agentOwnGoalTriangle.Resize(agentsCount);
                agentResolvedGoal.Resize(agentsCount);
                agentGoalClamped.Resize(agentsCount);
                agentCachedDestX.Resize(agentsCount);
                agentCachedDestY.Resize(agentsCount);
                agentCachedGoalValid.Resize(agentsCount);
                agentCachedGoalTriangle.Resize(agentsCount);
                agentCachedResolvedGoal.Resize(agentsCount);
                agentCachedGoalClamped.Resize(agentsCount);
                agentWasFlowField.Resize(agentsCount);
                agentNextInGoalGroup.Resize(agentsCount);
                agentNextInDestCell.Resize(agentsCount);
                agentMesoCacheTri.Resize(agentsCount);
                agentMesoCacheSlot.Resize(agentsCount);
                agentMesoCacheRebuiltStep.Resize(agentsCount);
                agentMesoCacheValid.Resize(agentsCount);
                agentMesoCacheCountdown.Resize(agentsCount);
                agentMesoCacheTarget.Resize(agentsCount);
                agentStuckAnchorPos.Resize(agentsCount);
                agentStuckSteps.Resize(agentsCount);
                agentAstarFallbackUntilStep.Resize(agentsCount);

                for (int k = prevSize; k < agentsCount; k++)
                {
                    goalSlotByAgent[k] = -1;
                    agentGoalTriangle[k] = -1;
                    agentOwnGoalTriangle[k] = -1;
                    agentResolvedGoal[k] = Float2.Zero();
                    agentGoalClamped[k] = 0;
                    agentCachedDestX[k] = 0.0f;
                    agentCachedDestY[k] = 0.0f;
                    agentCachedGoalValid[k] = 0;
                    agentCachedGoalTriangle[k] = -1;
                    agentCachedResolvedGoal[k] = Float2.Zero();
                    agentCachedGoalClamped[k] = 0;
                    agentWasFlowField[k] = 0;
                    agentNextInGoalGroup[k] = -1;
                    agentNextInDestCell[k] = -1;
                    agentMesoCacheTri[k] = -1;
                    agentMesoCacheSlot[k] = -1;
                    agentMesoCacheRebuiltStep[k] = -1;
                    agentMesoCacheValid[k] = 0;
                    agentMesoCacheCountdown[k] = 0;
                    agentMesoCacheTarget[k] = Float2.Zero();
                    agentStuckAnchorPos[k] = Float2.Zero();
                    agentStuckSteps[k] = 0;
                    agentAstarFallbackUntilStep[k] = 0;
                }
                lastPreparedAgentsCount = agentsCount;
            }

            bool needFullDiscovery =
                navMeshChanged ||
                (agentsCount != lastPreparedAgentsCount) ||
                ((currentStep - lastMacroDiscoveryStep) >= macroDiscoveryInterval);

            if (!needFullDiscovery)
            {
                fastAttachAgents.Clear();
                fastAttachSlots.Clear();
                fastDetachAgents.Clear();
                fastDetachNeedsRepath.Clear();

                bool hasActiveFlowFields = false;
                for (int s = 0; s < maxFlowFields; s++)
                {
                    if (flowFields[s].goalTriangle != -1 &&
                        flowFields[s].isBuiltForCurrentNavMesh)
                    {
                        hasActiveFlowFields = true;
                        break;
                    }
                }

                int unmatchedNewOrders = 0;
                int cooldownSize = agentAstarFallbackUntilStep.Count;
                for (int i = 0; i < agentsCount; i++)
                {
                    int slot = goalSlotByAgent[i];
                    bool inAstarCooldown = (i < cooldownSize && currentStep < agentAstarFallbackUntilStep[i]);
                    if (agents[i].speed <= 0.0f ||
                        (!agents[i].followingPath && !agents[i].destinationUpdateNeeded && !agents[i].searchPathLater))
                    {
                        if (slot != -1)
                        {
                            fastDetachAgents.Add(i);
                            fastDetachNeedsRepath.Add(0);
                        }
                    }
                    else if (inAstarCooldown)
                    {
                        if (slot != -1)
                        {
                            fastDetachAgents.Add(i);
                            fastDetachNeedsRepath.Add(agents[i].followingPath ? (byte)1 : (byte)0);
                        }
                    }
                    else if (slot == -1 && !agents[i].destinationUpdateNeeded)
                    {
                    }
                    else
                    {
                        bool destChanged =
                            agents[i].destinationUpdateNeeded ||
                            (slot != -1 &&
                             (agentCachedDestX[i] != agents[i].destination.x ||
                              agentCachedDestY[i] != agents[i].destination.y));

                        if (!destChanged)
                        {
                            if (slot != -1)
                            {
                                int curTri = agents[i].currentTriangle;
                                bool covered =
                                    curTri >= 0 &&
                                    curTri < trianglesCount &&
                                    flowFields[slot].IsTriangleCovered(curTri);
                                if (!covered)
                                {
                                    int foundTri = -1;
                                    if (curTri >= 0 && curTri < trianglesCount)
                                    {
                                        int edgeBase = 3 * curTri;
                                        if (edgeBase + 2 < halfedgesCount && edgeBase + 2 < delaunatorTrianglesCount)
                                        {
                                            for (int e = 0; e < 3; e++)
                                            {
                                                int opp = navMesh.delaunator.halfedges[edgeBase + e];
                                                if (opp >= 0)
                                                {
                                                    int adjTri = Delaunator.TriangleOfEdge(opp);
                                                    if (adjTri >= 0 &&
                                                        adjTri < trianglesCount &&
                                                        navMesh.trianglesWalkability[adjTri] == -1 &&
                                                        navMesh.IsPointStrictlyInsideTriangle(agentPositions[i], adjTri))
                                                    {
                                                        foundTri = adjTri;
                                                        break;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    if (foundTri == -1)
                                    {
                                        foundTri = navMesh.FindWalkableTriangleForPoint(agentPositions[i]);
                                    }
                                    agents[i].currentTriangle = foundTri;
                                    curTri = foundTri;
                                    covered =
                                        curTri >= 0 &&
                                        curTri < trianglesCount &&
                                        flowFields[slot].IsTriangleCovered(curTri);
                                    if (!covered)
                                    {
                                        fastDetachAgents.Add(i);
                                        fastDetachNeedsRepath.Add(1);
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (!hasActiveFlowFields)
                            {
                                if (slot != -1)
                                {
                                    fastDetachAgents.Add(i);
                                    fastDetachNeedsRepath.Add(agents[i].followingPath ? (byte)1 : (byte)0);
                                }
                                unmatchedNewOrders++;
                                if (unmatchedNewOrders >= flowFieldMinGroupSize * 2)
                                {
                                    needFullDiscovery = true;
                                    break;
                                }
                            }
                            else
                            {
                                int curTri = agents[i].currentTriangle;
                                bool curTriValid =
                                    curTri >= 0 &&
                                    curTri < trianglesCount &&
                                    navMesh.trianglesWalkability[curTri] == -1 &&
                                    navMesh.IsPointStrictlyInsideTriangle(agentPositions[i], curTri);
                                if (!curTriValid)
                                {
                                    int foundTri = -1;
                                    if (curTri >= 0 && curTri < trianglesCount)
                                    {
                                        int edgeBase = 3 * curTri;
                                        if (edgeBase + 2 < halfedgesCount && edgeBase + 2 < delaunatorTrianglesCount)
                                        {
                                            for (int e = 0; e < 3; e++)
                                            {
                                                int opp = navMesh.delaunator.halfedges[edgeBase + e];
                                                if (opp >= 0)
                                                {
                                                    int adjTri = Delaunator.TriangleOfEdge(opp);
                                                    if (adjTri >= 0 &&
                                                        adjTri < trianglesCount &&
                                                        navMesh.trianglesWalkability[adjTri] == -1 &&
                                                        navMesh.IsPointStrictlyInsideTriangle(agentPositions[i], adjTri))
                                                    {
                                                        foundTri = adjTri;
                                                        break;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    if (foundTri == -1)
                                    {
                                        foundTri = navMesh.FindWalkableTriangleForPoint(agentPositions[i]);
                                    }
                                    agents[i].currentTriangle = foundTri;
                                    curTri = foundTri;
                                }

                                Float2 rawDest = agents[i].destination;
                                Float2 goalPos = rawDest;
                                bool goalClamped = false;
                                int goalTri = -1;
                                if (agentCachedGoalValid[i] != 0 &&
                                    agentCachedDestX[i] == rawDest.x &&
                                    agentCachedDestY[i] == rawDest.y)
                                {
                                    goalTri = agentCachedGoalTriangle[i];
                                    goalPos = agentCachedResolvedGoal[i];
                                    goalClamped = agentCachedGoalClamped[i] != 0;
                                }
                                else
                                {
                                    goalTri = navMesh.FindWalkableTriangleForPoint(goalPos);
                                    if (goalTri == -1)
                                    {
                                        GetNearestWalkablePositionResult moved = navMesh.TryMoveToWalkableArea(goalPos);
                                        if (moved.wasMoved)
                                        {
                                            goalPos = moved.position;
                                            goalClamped = true;
                                            goalTri = navMesh.FindWalkableTriangleForPoint(goalPos);
                                        }
                                    }
                                    agentCachedDestX[i] = rawDest.x;
                                    agentCachedDestY[i] = rawDest.y;
                                    agentCachedGoalValid[i] = 1;
                                    agentCachedGoalTriangle[i] = goalTri;
                                    agentCachedResolvedGoal[i] = goalPos;
                                    agentCachedGoalClamped[i] = goalClamped ? (byte)1 : (byte)0;
                                }

                                int matchedSlot = -1;
                                if (goalTri >= 0 && goalTri < trianglesCount && curTri >= 0 && curTri < trianglesCount)
                                {
                                    int candSlot = triangleToFieldSlot[goalTri];
                                    if (candSlot >= 0 &&
                                        candSlot < maxFlowFields &&
                                        flowFields[candSlot].goalTriangle == goalTri &&
                                        flowFields[candSlot].isBuiltForCurrentNavMesh &&
                                        flowFields[candSlot].IsTriangleCovered(curTri))
                                    {
                                        matchedSlot = candSlot;
                                    }
                                    else
                                    {
                                        int gEdgeBase = 3 * goalTri;
                                        if (gEdgeBase + 2 < halfedgesCount)
                                        {
                                            for (int e = 0; e < 3; e++)
                                            {
                                                int opp = navMesh.delaunator.halfedges[gEdgeBase + e];
                                                if (opp >= 0)
                                                {
                                                    int adjGt = Delaunator.TriangleOfEdge(opp);
                                                    if (adjGt >= 0 && adjGt < trianglesCount)
                                                    {
                                                        int adjSlot = triangleToFieldSlot[adjGt];
                                                        if (adjSlot >= 0 &&
                                                            adjSlot < maxFlowFields &&
                                                            flowFields[adjSlot].goalTriangle == adjGt &&
                                                            flowFields[adjSlot].isBuiltForCurrentNavMesh &&
                                                            flowFields[adjSlot].IsTriangleCovered(curTri))
                                                        {
                                                            matchedSlot = adjSlot;
                                                            break;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                                if (matchedSlot != -1)
                                {
                                    fastAttachAgents.Add(i);
                                    fastAttachSlots.Add(matchedSlot);
                                }
                                else
                                {
                                    if (slot != -1)
                                    {
                                        fastDetachAgents.Add(i);
                                        fastDetachNeedsRepath.Add(agents[i].followingPath ? (byte)1 : (byte)0);
                                    }
                                    unmatchedNewOrders++;
                                    if (unmatchedNewOrders >= flowFieldMinGroupSize * 2)
                                    {
                                        needFullDiscovery = true;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }

                if (!needFullDiscovery)
                {
                    int detachCount = fastDetachAgents.Count;
                    for (int k = 0; k < detachCount; k++)
                    {
                        int idx = fastDetachAgents[k];
                        goalSlotByAgent[idx] = -1;
                        agentWasFlowField[idx] = 0;
                        if (fastDetachNeedsRepath[k] != 0)
                        {
                            agents[idx].destinationUpdateNeeded = true;
                        }
                        int wpCount = agents[idx].waypoints.Count;
                        if (agents[idx].followingPath &&
                            (wpCount == 0 || agents[idx].currentWaypointIndex < 0 || agents[idx].currentWaypointIndex >= wpCount))
                        {
                            agents[idx].followingPath = false;
                        }
                    }

                    int attachCount = fastAttachAgents.Count;
                    for (int k = 0; k < attachCount; k++)
                    {
                        int idx = fastAttachAgents[k];
                        int matchedSlot = fastAttachSlots[k];
                        int prevSlot = goalSlotByAgent[idx];
                        goalSlotByAgent[idx] = matchedSlot;
                        agentOwnGoalTriangle[idx] = agentCachedGoalTriangle[idx];
                        agentGoalTriangle[idx] = flowFields[matchedSlot].goalTriangle;
                        agentResolvedGoal[idx] = agentCachedResolvedGoal[idx];
                        agentGoalClamped[idx] = agentCachedGoalClamped[idx];
                        agents[idx].followingPath = true;
                        agents[idx].destinationUpdateNeeded = false;
                        agents[idx].searchPathLater = false;
                        agents[idx].pathMovementFailuresCount = 0;
                        agentWasFlowField[idx] = 1;
                        if (prevSlot == -1)
                        {
                            agentStuckAnchorPos[idx] = agentPositions[idx];
                            agentStuckSteps[idx] = 0;
                        }
                        flowFields[matchedSlot].lastUsedStep = currentStep;
                    }
                    return;
                }
            }

            bool agentIndicesShifted = (lastPreparedAgentsCount >= 0 && agentsCount < lastPreparedAgentsCount);
            lastMacroDiscoveryStep = currentStep;
            lastPreparedAgentsCount = agentsCount;

            int prevAgentsCount = agentCachedGoalValid.Count;

            goalSlotByAgent.Resize(agentsCount);
            agentGoalTriangle.Resize(agentsCount);
            agentOwnGoalTriangle.Resize(agentsCount);
            agentResolvedGoal.Resize(agentsCount);
            agentGoalClamped.Resize(agentsCount);
            agentCachedDestX.Resize(agentsCount);
            agentCachedDestY.Resize(agentsCount);
            agentCachedGoalValid.Resize(agentsCount);
            agentCachedGoalTriangle.Resize(agentsCount);
            agentCachedResolvedGoal.Resize(agentsCount);
            agentCachedGoalClamped.Resize(agentsCount);
            agentWasFlowField.Resize(agentsCount);
            agentNextInGoalGroup.Resize(agentsCount);
            agentNextInDestCell.Resize(agentsCount);
            agentMesoCacheTri.Resize(agentsCount);
            agentMesoCacheSlot.Resize(agentsCount);
            agentMesoCacheRebuiltStep.Resize(agentsCount);
            agentMesoCacheValid.Resize(agentsCount);
            agentMesoCacheCountdown.Resize(agentsCount);
            agentMesoCacheTarget.Resize(agentsCount);
            agentStuckAnchorPos.Resize(agentsCount);
            agentStuckSteps.Resize(agentsCount);
            agentAstarFallbackUntilStep.Resize(agentsCount);

            for (int k = prevAgentsCount; k < agentsCount; k++)
            {
                goalSlotByAgent[k] = -1;
                agentCachedDestX[k] = 0.0f;
                agentCachedDestY[k] = 0.0f;
                agentCachedGoalValid[k] = 0;
                agentCachedGoalTriangle[k] = -1;
                agentCachedResolvedGoal[k] = Float2.Zero();
                agentCachedGoalClamped[k] = 0;
                agentWasFlowField[k] = 0;
                agentNextInDestCell[k] = -1;
                agentMesoCacheTri[k] = -1;
                agentMesoCacheSlot[k] = -1;
                agentMesoCacheRebuiltStep[k] = -1;
                agentMesoCacheValid[k] = 0;
                agentMesoCacheCountdown[k] = 0;
                agentMesoCacheTarget[k] = Float2.Zero();
                agentStuckAnchorPos[k] = Float2.Zero();
                agentStuckSteps[k] = 0;
                agentAstarFallbackUntilStep[k] = 0;
            }

            if (navMeshChanged || agentIndicesShifted)
            {
                for (int k = 0; k < agentsCount; k++)
                {
                    goalSlotByAgent[k] = -1;
                    if (agentIndicesShifted)
                    {
                        agentStuckSteps[k] = 0;
                        agentAstarFallbackUntilStep[k] = 0;
                    }
                }
            }

            int prevDestTouched = destCellTouchedBuckets.Count;
            for (int k = 0; k < prevDestTouched; k++)
            {
                int b = destCellTouchedBuckets[k];
                if (b >= 0 && b < destCellBucketCount)
                {
                    destCellBucketHeads[b] = -1;
                }
            }
            destCellTouchedBuckets.Clear();
            destCellX.Clear();
            destCellY.Clear();
            destCellCount.Clear();
            destCellFirstAgent.Clear();
            destCellNextEntry.Clear();

            int prevRawGoalCount = rawGoalTriangleTouched.Count;
            for (int k = 0; k < prevRawGoalCount; k++)
            {
                int rgt = rawGoalTriangleTouched[k];
                if (rgt >= 0 && rgt < trianglesCount)
                {
                    rawGoalTriangleRepresentative[rgt] = -1;
                    rawGoalTriangleClusterAnchor[rgt] = -1;
                }
            }
            rawGoalTriangleTouched.Clear();

            int prevGoalTouchedCount = goalTriangleTouched.Count;
            for (int k = 0; k < prevGoalTouchedCount; k++)
            {
                int gt = goalTriangleTouched[k];
                if (gt >= 0 && gt < trianglesCount)
                {
                    goalTriangleAgentCounts[gt] = 0;
                    goalTriangleRepresentativeAgent[gt] = -1;
                    goalTriangleFirstAgent[gt] = -1;
                }
            }
            goalTriangleTouched.Clear();

            for (int s = 0; s < maxFlowFields; s++)
            {
                flowFields[s].activeAgentsCount = 0;
            }

            float invDestCell = 1.0f / MathUtils.Max(goalClusterCellSize, 1.0f);
            int destBucketMask = destCellBucketCount - 1;
            int maxDestCellIters = agentsCount + 1;

            for (int i = 0; i < agentsCount; i++)
            {
                agentGoalTriangle[i] = -1;
                agentOwnGoalTriangle[i] = -1;
                agentGoalClamped[i] = 0;
                agentNextInGoalGroup[i] = -1;
                agentNextInDestCell[i] = -1;

                if (agents[i].speed > 0.0f &&
                    currentStep >= agentAstarFallbackUntilStep[i] &&
                    (agents[i].followingPath || agents[i].destinationUpdateNeeded || agents[i].searchPathLater))
                {
                    Float2 rawDest = agents[i].destination;
                    int matchedAnchorGt = -1;
                    int matchedOwnGt = -1;

                    if (agentCachedGoalValid[i] != 0 &&
                        agentCachedDestX[i] == rawDest.x &&
                        agentCachedDestY[i] == rawDest.y)
                    {
                        int cachedGt = agentCachedGoalTriangle[i];
                        int prevSlot = goalSlotByAgent[i];
                        if (prevSlot >= 0 &&
                            prevSlot < maxFlowFields &&
                            flowFields[prevSlot].isBuiltForCurrentNavMesh)
                        {
                            int prevGt = flowFields[prevSlot].goalTriangle;
                            if (prevGt >= 0 &&
                                prevGt < trianglesCount &&
                                triangleToFieldSlot[prevGt] == prevSlot)
                            {
                                matchedAnchorGt = prevGt;
                                matchedOwnGt = (cachedGt >= 0 && cachedGt < trianglesCount) ? cachedGt : prevGt;
                            }
                        }

                        if (matchedAnchorGt == -1 && cachedGt >= 0 && cachedGt < trianglesCount)
                        {
                            int directSlot = triangleToFieldSlot[cachedGt];
                            if (directSlot >= 0 &&
                                directSlot < maxFlowFields &&
                                flowFields[directSlot].goalTriangle == cachedGt &&
                                flowFields[directSlot].isBuiltForCurrentNavMesh)
                            {
                                matchedAnchorGt = cachedGt;
                                matchedOwnGt = cachedGt;
                            }
                        }
                    }

                    if (matchedAnchorGt != -1)
                    {
                        int curTri = agents[i].currentTriangle;
                        bool curTriValid =
                            curTri >= 0 &&
                            curTri < trianglesCount &&
                            navMesh.trianglesWalkability[curTri] == -1;
                        if (curTriValid && (agents[i].destinationUpdateNeeded || agents[i].wallContactSteps > 0))
                        {
                            curTriValid = navMesh.IsPointStrictlyInsideTriangle(agentPositions[i], curTri);
                        }

                        if (!curTriValid)
                        {
                            int foundTri = -1;
                            if (curTri >= 0 && curTri < trianglesCount)
                            {
                                int edgeBase = 3 * curTri;
                                if (edgeBase + 2 < halfedgesCount && edgeBase + 2 < delaunatorTrianglesCount)
                                {
                                    for (int k = 0; k < 3; k++)
                                    {
                                        int opp = navMesh.delaunator.halfedges[edgeBase + k];
                                        if (opp >= 0)
                                        {
                                            int adjTri = Delaunator.TriangleOfEdge(opp);
                                            if (adjTri >= 0 &&
                                                adjTri < trianglesCount &&
                                                navMesh.trianglesWalkability[adjTri] == -1 &&
                                                navMesh.IsPointStrictlyInsideTriangle(agentPositions[i], adjTri))
                                            {
                                                foundTri = adjTri;
                                                break;
                                            }
                                        }
                                    }
                                }
                            }

                            if (foundTri == -1)
                            {
                                foundTri = navMesh.FindWalkableTriangleForPoint(agentPositions[i]);
                            }
                            curTri = foundTri;
                            agents[i].currentTriangle = curTri;
                        }

                        agentOwnGoalTriangle[i] = matchedOwnGt;
                        agentGoalTriangle[i] = matchedAnchorGt;
                        agentResolvedGoal[i] = agentCachedResolvedGoal[i];
                        agentGoalClamped[i] = agentCachedGoalClamped[i];

                        if (goalTriangleAgentCounts[matchedAnchorGt] == 0)
                        {
                            goalTriangleTouched.Add(matchedAnchorGt);
                            goalTriangleRepresentativeAgent[matchedAnchorGt] = i;
                        }
                        goalTriangleAgentCounts[matchedAnchorGt]++;
                        agentNextInGoalGroup[i] = goalTriangleFirstAgent[matchedAnchorGt];
                        goalTriangleFirstAgent[matchedAnchorGt] = i;
                    }
                    else
                    {
                        int cx = MathUtils.Floor(rawDest.x * invDestCell);
                        int cy = MathUtils.Floor(rawDest.y * invDestCell);
                        int hashVal = (cx * 73856093) ^ (cy * 19349663);
                        int bucket = hashVal & destBucketMask;

                        int foundCell = -1;
                        int entryIdx = destCellBucketHeads[bucket];
                        int cellIters = 0;
                        while (entryIdx != -1)
                        {
                            if (cellIters >= maxDestCellIters)
                            {
                                Debug.Log("NavMeshFlowFieldManager::PrepareFlowFields exceeded max dest cell chain iterations.");
                                break;
                            }
                            cellIters++;

                            if (destCellX[entryIdx] == cx && destCellY[entryIdx] == cy)
                            {
                                foundCell = entryIdx;
                                break;
                            }
                            entryIdx = destCellNextEntry[entryIdx];
                        }

                        if (foundCell == -1)
                        {
                            if (destCellBucketHeads[bucket] == -1)
                            {
                                destCellTouchedBuckets.Add(bucket);
                            }
                            foundCell = destCellX.Count;
                            destCellX.Add(cx);
                            destCellY.Add(cy);
                            destCellCount.Add(0);
                            destCellFirstAgent.Add(-1);
                            destCellNextEntry.Add(destCellBucketHeads[bucket]);
                            destCellBucketHeads[bucket] = foundCell;
                        }

                        destCellCount[foundCell]++;
                        agentNextInDestCell[i] = destCellFirstAgent[foundCell];
                        destCellFirstAgent[foundCell] = i;
                    }
                }
            }

            int destCellsCount = destCellX.Count;
            int maxCellWalkIters = agentsCount + 1;
            for (int c = 0; c < destCellsCount; c++)
            {
                if (destCellCount[c] >= flowFieldMinGroupSize)
                {
                    int i = destCellFirstAgent[c];
                    int walkIters = 0;
                    while (i != -1)
                    {
                        if (walkIters >= maxCellWalkIters)
                        {
                            Debug.Log("NavMeshFlowFieldManager::PrepareFlowFields exceeded max dest cell agent iterations.");
                            break;
                        }
                        walkIters++;

                        int curTri = agents[i].currentTriangle;
                        bool curTriValid =
                            curTri >= 0 &&
                            curTri < trianglesCount &&
                            navMesh.trianglesWalkability[curTri] == -1;
                        if (curTriValid && (agents[i].destinationUpdateNeeded || agents[i].wallContactSteps > 0))
                        {
                            curTriValid = navMesh.IsPointStrictlyInsideTriangle(agentPositions[i], curTri);
                        }

                        if (!curTriValid)
                        {
                            int foundTri = -1;
                            if (curTri >= 0 && curTri < trianglesCount)
                            {
                                int edgeBase = 3 * curTri;
                                if (edgeBase + 2 < halfedgesCount && edgeBase + 2 < delaunatorTrianglesCount)
                                {
                                    for (int k = 0; k < 3; k++)
                                    {
                                        int opp = navMesh.delaunator.halfedges[edgeBase + k];
                                        if (opp >= 0)
                                        {
                                            int adjTri = Delaunator.TriangleOfEdge(opp);
                                            if (adjTri >= 0 &&
                                                adjTri < trianglesCount &&
                                                navMesh.trianglesWalkability[adjTri] == -1 &&
                                                navMesh.IsPointStrictlyInsideTriangle(agentPositions[i], adjTri))
                                            {
                                                foundTri = adjTri;
                                                break;
                                            }
                                        }
                                    }
                                }
                            }

                            if (foundTri == -1)
                            {
                                foundTri = navMesh.FindWalkableTriangleForPoint(agentPositions[i]);
                            }
                            curTri = foundTri;
                            agents[i].currentTriangle = curTri;
                        }

                        Float2 rawDest = agents[i].destination;
                        Float2 goalPos = rawDest;
                        bool goalClamped = false;
                        int goalTri = -1;

                        if (agentCachedGoalValid[i] != 0 &&
                            agentCachedDestX[i] == rawDest.x &&
                            agentCachedDestY[i] == rawDest.y)
                        {
                            goalTri = agentCachedGoalTriangle[i];
                            goalPos = agentCachedResolvedGoal[i];
                            goalClamped = agentCachedGoalClamped[i] != 0;
                        }
                        else
                        {
                            goalTri = navMesh.FindWalkableTriangleForPoint(goalPos);
                            if (goalTri == -1)
                            {
                                GetNearestWalkablePositionResult moved = navMesh.TryMoveToWalkableArea(goalPos);
                                if (moved.wasMoved)
                                {
                                    goalPos = moved.position;
                                    goalClamped = true;
                                    goalTri = navMesh.FindWalkableTriangleForPoint(goalPos);
                                }
                            }

                            agentCachedDestX[i] = rawDest.x;
                            agentCachedDestY[i] = rawDest.y;
                            agentCachedGoalValid[i] = 1;
                            agentCachedGoalTriangle[i] = goalTri;
                            agentCachedResolvedGoal[i] = goalPos;
                            agentCachedGoalClamped[i] = goalClamped ? (byte)1 : (byte)0;
                        }

                        agentOwnGoalTriangle[i] = goalTri;
                        agentResolvedGoal[i] = goalPos;
                        agentGoalClamped[i] = goalClamped ? (byte)1 : (byte)0;

                        if (goalTri >= 0 && goalTri < trianglesCount)
                        {
                            if (rawGoalTriangleRepresentative[goalTri] == -1)
                            {
                                rawGoalTriangleTouched.Add(goalTri);
                                rawGoalTriangleRepresentative[goalTri] = i;
                            }
                        }

                        i = agentNextInDestCell[i];
                    }
                }
            }

            int prevClusterTouched = goalClusterTouchedBuckets.Count;
            for (int k = 0; k < prevClusterTouched; k++)
            {
                int b = goalClusterTouchedBuckets[k];
                if (b >= 0 && b < goalClusterBucketCount)
                {
                    goalClusterBucketHeads[b] = -1;
                }
            }
            goalClusterTouchedBuckets.Clear();
            goalClusterEntryCellX.Clear();
            goalClusterEntryCellY.Clear();
            goalClusterEntryRegion.Clear();
            goalClusterEntryAnchorTri.Clear();
            goalClusterEntryAnchorPos.Clear();
            goalClusterEntryNext.Clear();

            int rawGoalsCount = rawGoalTriangleTouched.Count;
            int bucketMask = goalClusterBucketCount - 1;
            int maxClusterIters = rawGoalsCount + 1;
            float invClusterCell = 1.0f / MathUtils.Max(goalClusterCellSize, 1.0f);

            for (int k = 0; k < rawGoalsCount; k++)
            {
                int rawGt = rawGoalTriangleTouched[k];
                int rep = rawGoalTriangleRepresentative[rawGt];
                Float2 pos = agentResolvedGoal[rep];
                int regionId = (rawGt >= 0 && rawGt < regionsCount) ? navMesh.triangleWalkableRegionIds[rawGt] : 0;
                int cx = MathUtils.Floor(pos.x * invClusterCell);
                int cy = MathUtils.Floor(pos.y * invClusterCell);
                int hashVal = (cx * 73856093) ^ (cy * 19349663) ^ (regionId * 83492791);
                int bucket = hashVal & bucketMask;

                int matchedAnchor = -1;
                int entryIdx = goalClusterBucketHeads[bucket];
                int clusterIters = 0;
                while (entryIdx != -1)
                {
                    if (clusterIters >= maxClusterIters)
                    {
                        Debug.Log("NavMeshFlowFieldManager::PrepareFlowFields exceeded max cluster chain iterations.");
                        break;
                    }
                    clusterIters++;

                    if (goalClusterEntryCellX[entryIdx] == cx &&
                        goalClusterEntryCellY[entryIdx] == cy &&
                        goalClusterEntryRegion[entryIdx] == regionId)
                    {
                        int anchorTri = goalClusterEntryAnchorTri[entryIdx];
                        bool isSafe = (rawGt == anchorTri);
                        if (!isSafe)
                        {
                            int edgeBase = 3 * rawGt;
                            if (edgeBase + 2 < halfedgesCount)
                            {
                                for (int e = 0; e < 3; e++)
                                {
                                    int opp = navMesh.delaunator.halfedges[edgeBase + e];
                                    if (opp >= 0 && Delaunator.TriangleOfEdge(opp) == anchorTri)
                                    {
                                        isSafe = true;
                                        break;
                                    }
                                }
                            }
                        }
                        if (isSafe)
                        {
                            matchedAnchor = anchorTri;
                            break;
                        }
                    }
                    entryIdx = goalClusterEntryNext[entryIdx];
                }

                if (matchedAnchor != -1)
                {
                    rawGoalTriangleClusterAnchor[rawGt] = matchedAnchor;
                }
                else
                {
                    if (goalClusterBucketHeads[bucket] == -1)
                    {
                        goalClusterTouchedBuckets.Add(bucket);
                    }
                    int newIdx = goalClusterEntryAnchorTri.Count;
                    goalClusterEntryCellX.Add(cx);
                    goalClusterEntryCellY.Add(cy);
                    goalClusterEntryRegion.Add(regionId);
                    goalClusterEntryAnchorTri.Add(rawGt);
                    goalClusterEntryAnchorPos.Add(pos);
                    goalClusterEntryNext.Add(goalClusterBucketHeads[bucket]);
                    goalClusterBucketHeads[bucket] = newIdx;
                    rawGoalTriangleClusterAnchor[rawGt] = rawGt;
                }
            }

            for (int c = 0; c < destCellsCount; c++)
            {
                if (destCellCount[c] >= flowFieldMinGroupSize)
                {
                    int i = destCellFirstAgent[c];
                    int walkIters = 0;
                    while (i != -1)
                    {
                        if (walkIters >= maxCellWalkIters)
                        {
                            Debug.Log("NavMeshFlowFieldManager::PrepareFlowFields exceeded max goal group cell iterations.");
                            break;
                        }
                        walkIters++;

                        int ownGt = agentOwnGoalTriangle[i];
                        if (ownGt >= 0 && ownGt < trianglesCount)
                        {
                            int anchorGt = rawGoalTriangleClusterAnchor[ownGt];
                            if (anchorGt < 0 || anchorGt >= trianglesCount)
                            {
                                anchorGt = ownGt;
                            }
                            agentGoalTriangle[i] = anchorGt;

                            if (goalTriangleAgentCounts[anchorGt] == 0)
                            {
                                goalTriangleTouched.Add(anchorGt);
                                goalTriangleRepresentativeAgent[anchorGt] = rawGoalTriangleRepresentative[anchorGt];
                                if (goalTriangleRepresentativeAgent[anchorGt] == -1)
                                {
                                    goalTriangleRepresentativeAgent[anchorGt] = i;
                                }
                            }
                            goalTriangleAgentCounts[anchorGt]++;
                            agentNextInGoalGroup[i] = goalTriangleFirstAgent[anchorGt];
                            goalTriangleFirstAgent[anchorGt] = i;
                        }

                        i = agentNextInDestCell[i];
                    }
                }
            }

            bool congestionReady = false;
            int goalTouchedCount = goalTriangleTouched.Count;
            int newBuilds = 0;
            int newBuildLimit = maxNewBuildsPerStep;
            if (navMeshChanged)
            {
                newBuildLimit = (trianglesCount <= 1024)
                    ? MathUtils.Max(maxNewBuildsPerStep, 4)
                    : MathUtils.Max(maxNewBuildsPerStep, 2);
            }
            int refreshBuilds = 0;
            int maxGroupIters = agentsCount + 1;
            for (int k = 0; k < goalTouchedCount; k++)
            {
                int gt = goalTriangleTouched[k];
                int groupCount = goalTriangleAgentCounts[gt];
                int slot = triangleToFieldSlot[gt];
                bool hasValidSlot =
                    slot >= 0 &&
                    slot < maxFlowFields &&
                    flowFields[slot].goalTriangle == gt &&
                    flowFields[slot].isBuiltForCurrentNavMesh;

                if (hasValidSlot)
                {
                    flowFields[slot].activeAgentsCount = groupCount;
                    if (groupCount > 0)
                    {
                        flowFields[slot].lastUsedStep = currentStep;
                    }

                    if (groupCount >= flowFieldKeepGroupSize)
                    {
                        bool rebuiltForCoverage = false;
                        if (!flowFields[slot].isComplete &&
                            (currentStep - flowFields[slot].lastRebuiltStep) >= 18 &&
                            newBuilds < newBuildLimit)
                        {
                            int uncoveredAgents = 0;
                            int goalWalkableRegion =
                                (gt >= 0 && gt < regionsCount)
                                    ? navMesh.triangleWalkableRegionIds[gt]
                                    : -1;
                            int listIters = 0;
                            int groupAgent = goalTriangleFirstAgent[gt];
                            while (groupAgent != -1)
                            {
                                if (listIters >= maxGroupIters)
                                {
                                    Debug.Log("NavMeshFlowFieldManager::PrepareFlowFields exceeded max group list iterations.");
                                    break;
                                }
                                listIters++;

                                int srcTri = agents[groupAgent].currentTriangle;
                                bool sameWalkableRegion =
                                    (goalWalkableRegion < 0) ||
                                    (srcTri >= 0 && srcTri < regionsCount && navMesh.triangleWalkableRegionIds[srcTri] == goalWalkableRegion);
                                if (srcTri >= 0 &&
                                    srcTri < trianglesCount &&
                                    navMesh.trianglesWalkability[srcTri] == -1 &&
                                    sameWalkableRegion &&
                                    !flowFields[slot].IsTriangleCovered(srcTri))
                                {
                                    uncoveredAgents++;
                                    if (uncoveredAgents >= flowFieldKeepGroupSize)
                                    {
                                        break;
                                    }
                                }
                                groupAgent = agentNextInGoalGroup[groupAgent];
                            }

                            if (uncoveredAgents >= flowFieldKeepGroupSize)
                            {
                                if (!congestionReady)
                                {
                                    ComputeDiffusedAndMacroCongestion(agents, navMesh);
                                    congestionReady = true;
                                }
                                int rep = goalTriangleRepresentativeAgent[gt];
                                BuildFlowField(slot, gt, agentResolvedGoal[rep], agentGoalClamped[rep] != 0, groupCount, true, agents, navMesh);
                                flowFields[slot].lastUsedStep = currentStep;
                                flowFields[slot].activeAgentsCount = groupCount;
                                newBuilds++;
                                rebuiltForCoverage = true;
                            }
                        }

                        if (!rebuiltForCoverage &&
                            groupCount >= congestionRefreshMinGroupSize &&
                            currentStep >= flowFields[slot].nextAllowedRefreshStep &&
                            refreshBuilds < maxRefreshBuildsPerStep)
                        {
                            if (!congestionReady)
                            {
                                ComputeDiffusedAndMacroCongestion(agents, navMesh);
                                congestionReady = true;
                            }
                            int diffusedTouchedCount = diffusedTouchedTriangles.Count;
                            float curCongSum = 0.0f;
                            float maxDelta = 0.0f;
                            int builtCongSize = flowFields[slot].triangleBuiltCongestion.Count;
                            for (int dtIdx = 0; dtIdx < diffusedTouchedCount; dtIdx++)
                            {
                                int t = diffusedTouchedTriangles[dtIdx];
                                if (flowFields[slot].IsTriangleCovered(t))
                                {
                                    float curC = GetDecayedTriangleCongestion(t);
                                    curCongSum += curC;
                                    if (t < builtCongSize)
                                    {
                                        float deltaC = MathUtils.Abs(curC - flowFields[slot].triangleBuiltCongestion[t]);
                                        if (deltaC > maxDelta)
                                        {
                                            maxDelta = deltaC;
                                        }
                                    }
                                }
                            }

                            if (maxDelta < 0.14f &&
                                MathUtils.Abs(curCongSum - flowFields[slot].lastBuildCongestionSum) < 0.45f)
                            {
                                flowFields[slot].lastRebuiltStep = currentStep;
                                flowFields[slot].nextAllowedRefreshStep = currentStep + 45;
                            }
                            else
                            {
                                int rep = goalTriangleRepresentativeAgent[gt];
                                BuildFlowField(slot, gt, agentResolvedGoal[rep], agentGoalClamped[rep] != 0, groupCount, true, agents, navMesh);
                                flowFields[slot].lastUsedStep = currentStep;
                                flowFields[slot].activeAgentsCount = groupCount;
                                refreshBuilds++;
                            }
                        }
                    }
                }
                else
                {
                    if (groupCount >= flowFieldMinGroupSize && newBuilds < newBuildLimit)
                    {
                        int bestSlot = -1;
                        int oldestStep = currentStep + 1;
                        for (int s = 0; s < maxFlowFields; s++)
                        {
                            if (flowFields[s].goalTriangle == -1)
                            {
                                bestSlot = s;
                                break;
                            }
                        }
                        if (bestSlot == -1)
                        {
                            for (int s = 0; s < maxFlowFields; s++)
                            {
                                if (flowFields[s].activeAgentsCount == 0 &&
                                    flowFields[s].lastUsedStep < oldestStep)
                                {
                                    oldestStep = flowFields[s].lastUsedStep;
                                    bestSlot = s;
                                }
                            }
                        }
                        if (bestSlot == -1)
                        {
                            for (int s = 0; s < maxFlowFields; s++)
                            {
                                if (flowFields[s].lastUsedStep < oldestStep)
                                {
                                    oldestStep = flowFields[s].lastUsedStep;
                                    bestSlot = s;
                                }
                            }
                        }

                        if (bestSlot != -1)
                        {
                            if (!congestionReady)
                            {
                                ComputeDiffusedAndMacroCongestion(agents, navMesh);
                                congestionReady = true;
                            }
                            int rep = goalTriangleRepresentativeAgent[gt];
                            BuildFlowField(bestSlot, gt, agentResolvedGoal[rep], agentGoalClamped[rep] != 0, groupCount, false, agents, navMesh);
                            flowFields[bestSlot].lastUsedStep = currentStep;
                            flowFields[bestSlot].activeAgentsCount = groupCount;
                            newBuilds++;
                        }
                    }
                }
            }

            for (int i = 0; i < agentsCount; i++)
            {
                int assignedSlot = -1;
                int gt = agentGoalTriangle[i];
                if (gt >= 0 && gt < trianglesCount)
                {
                    int slot = triangleToFieldSlot[gt];
                    if (slot >= 0 &&
                        slot < maxFlowFields &&
                        flowFields[slot].goalTriangle == gt &&
                        flowFields[slot].isBuiltForCurrentNavMesh)
                    {
                        int curTri = agents[i].currentTriangle;
                        if (curTri >= 0 &&
                            curTri < trianglesCount &&
                            flowFields[slot].IsTriangleCovered(curTri))
                        {
                            assignedSlot = slot;
                            if (goalSlotByAgent[i] != assignedSlot)
                            {
                                agentStuckAnchorPos[i] = agentPositions[i];
                                agentStuckSteps[i] = 0;
                            }
                            agents[i].followingPath = true;
                            agents[i].destinationUpdateNeeded = false;
                            agents[i].searchPathLater = false;
                            agents[i].pathMovementFailuresCount = 0;
                        }
                    }
                }

                goalSlotByAgent[i] = assignedSlot;
                if (assignedSlot == -1 &&
                    agentWasFlowField[i] != 0 &&
                    agents[i].followingPath)
                {
                    agents[i].destinationUpdateNeeded = true;
                    int wpCount = agents[i].waypoints.Count;
                    if (wpCount == 0 || agents[i].currentWaypointIndex < 0 || agents[i].currentWaypointIndex >= wpCount)
                    {
                        agents[i].followingPath = false;
                    }
                }
                agentWasFlowField[i] = (assignedSlot != -1) ? (byte)1 : (byte)0;
            }
        }

        public Float2 ComputeMesoSteerTarget(
            int agentIndex,
            Float2 position,
            Agent agent,
            NavMesh navMesh,
            out bool outReachedGoal,
            out bool outRequestAstarFallback)
        {
            outReachedGoal = false;
            outRequestAstarFallback = false;
            int slot = goalSlotByAgent[agentIndex];
            Float2 finalGoal = agentResolvedGoal[agentIndex];
            int ownGoalTri = agentOwnGoalTriangle[agentIndex];

            float stopDistanceSqr = MathUtils.InterpolateClamped(agent.density, 0.0f, 1.0f, 0.01f, 1.5f);
            if ((finalGoal - position).LengthSquared() < stopDistanceSqr)
            {
                outReachedGoal = true;
                return finalGoal;
            }

            int curTri = agent.currentTriangle;
            int flowTrianglesCount = flowFields[slot].triangleNextTriangle.Count;
            int navTrianglesCount = navMesh.trianglesWalkability.Count;
            int trianglesCount = MathUtils.Min(flowTrianglesCount, navTrianglesCount);

            if (agent.wallContactSteps >= 2)
            {
                int prevCurTri = curTri;
                bool curTriValid =
                    curTri >= 0 &&
                    curTri < trianglesCount &&
                    navMesh.trianglesWalkability[curTri] == -1 &&
                    navMesh.IsPointStrictlyInsideTriangle(position, curTri);
                if (!curTriValid)
                {
                    int foundTri = navMesh.FindWalkableTriangleForPoint(position);
                    if (foundTri >= 0 && foundTri < trianglesCount)
                    {
                        curTri = foundTri;
                        agent.currentTriangle = curTri;
                    }
                    else if (prevCurTri >= 0 &&
                             prevCurTri < trianglesCount &&
                             navMesh.trianglesWalkability[prevCurTri] == -1 &&
                             flowFields[slot].IsTriangleCovered(prevCurTri))
                    {
                        agentMesoCacheCountdown[agentIndex] = 0;
                        return ComputeTriangleCentroid(prevCurTri, navMesh);
                    }
                    else
                    {
                        curTri = foundTri;
                        agent.currentTriangle = curTri;
                    }
                }
                if (curTri < 0 || curTri >= trianglesCount || !flowFields[slot].IsTriangleCovered(curTri))
                {
                    if (agentIndex >= 0 && agentIndex < agentAstarFallbackUntilStep.Count)
                    {
                        agentAstarFallbackUntilStep[agentIndex] = currentStep + 120;
                    }
                    if (agentIndex >= 0 && agentIndex < agentStuckSteps.Count)
                    {
                        agentStuckSteps[agentIndex] = 0;
                    }
                    agentMesoCacheCountdown[agentIndex] = 0;
                    outRequestAstarFallback = true;
                    return finalGoal;
                }
            }

            bool inGoalTriangle =
                (curTri == ownGoalTri) ||
                (ownGoalTri < 0 && curTri == flowFields[slot].goalTriangle);

            if (agentIndex >= 0 && agentIndex < agentStuckSteps.Count)
            {
                if (inGoalTriangle || (position - agentStuckAnchorPos[agentIndex]).LengthSquared() > 0.25f)
                {
                    agentStuckAnchorPos[agentIndex] = position;
                    agentStuckSteps[agentIndex] = 0;
                }
                else if (agent.density < 0.75f)
                {
                    agentStuckSteps[agentIndex]++;
                }
                else if (agentStuckSteps[agentIndex] > 0)
                {
                    agentStuckSteps[agentIndex]--;
                }

                int stuck = agentStuckSteps[agentIndex];
                if (!inGoalTriangle &&
                    agent.density < 0.75f &&
                    ((agent.wallContactSteps > 0 && stuck >= 90) || stuck >= 150))
                {
                    agentMesoCacheCountdown[agentIndex] = 0;
                    agentStuckSteps[agentIndex] = 0;
                    agentAstarFallbackUntilStep[agentIndex] = currentStep + 180;
                    outRequestAstarFallback = true;
                    return finalGoal;
                }

                if (!inGoalTriangle &&
                    agent.density < 0.75f &&
                    ((agent.wallContactSteps > 0 && stuck >= 30) || stuck >= 90))
                {
                    agentMesoCacheCountdown[agentIndex] = 0;
                    int prevCurTri = curTri;
                    bool triValid =
                        curTri >= 0 &&
                        curTri < trianglesCount &&
                        navMesh.trianglesWalkability[curTri] == -1 &&
                        navMesh.IsPointStrictlyInsideTriangle(position, curTri);
                    if (!triValid)
                    {
                        int foundTri = navMesh.FindWalkableTriangleForPoint(position);
                        if (foundTri >= 0 && foundTri < trianglesCount)
                        {
                            curTri = foundTri;
                            agent.currentTriangle = curTri;
                        }
                        else if (prevCurTri >= 0 &&
                                 prevCurTri < trianglesCount &&
                                 navMesh.trianglesWalkability[prevCurTri] == -1 &&
                                 flowFields[slot].IsTriangleCovered(prevCurTri))
                        {
                            return ComputeTriangleCentroid(prevCurTri, navMesh);
                        }
                        else
                        {
                            curTri = foundTri;
                            agent.currentTriangle = curTri;
                        }
                    }
                    if (curTri < 0 || curTri >= trianglesCount || !flowFields[slot].IsTriangleCovered(curTri))
                    {
                        agentStuckSteps[agentIndex] = 0;
                        agentAstarFallbackUntilStep[agentIndex] = currentStep + 180;
                        outRequestAstarFallback = true;
                        return finalGoal;
                    }

                    if (curTri != ownGoalTri &&
                        curTri != flowFields[slot].goalTriangle &&
                        flowFields[slot].triangleNextTriangle[curTri] >= 0)
                    {
                        int exitHe = flowFields[slot].triangleNextHalfedge[curTri];
                        int nextT = flowFields[slot].triangleNextTriangle[curTri];
                        Float2 exitMid = ComputeTriangleExitMidpoint(curTri, exitHe, navMesh);
                        if ((exitMid - position).LengthSquared() < 0.09f || stuck >= 50)
                        {
                            Float2 nextCentroid = ComputeTriangleCentroid(nextT, navMesh);
                            if ((nextCentroid - position).LengthSquared() > 0.01f &&
                                navMesh.CanPointsBeReachedInStraightLine(position, nextCentroid))
                            {
                                return nextCentroid;
                            }
                        }
                        if ((exitMid - position).LengthSquared() >= 0.01f)
                        {
                            return exitMid;
                        }
                        return ComputeTriangleCentroid(curTri, navMesh);
                    }
                }
            }

            if (curTri == flowFields[slot].goalTriangle &&
                ownGoalTri >= 0 &&
                curTri != ownGoalTri &&
                agent.wallContactSteps >= 3)
            {
                agentAstarFallbackUntilStep[agentIndex] = currentStep + 120;
                outRequestAstarFallback = true;
                return finalGoal;
            }

            if (curTri < 0 ||
                curTri >= trianglesCount ||
                curTri == ownGoalTri ||
                curTri == flowFields[slot].goalTriangle ||
                !flowFields[slot].IsTriangleCovered(curTri) ||
                flowFields[slot].triangleNextTriangle[curTri] == -1)
            {
                return finalGoal;
            }

            int delaunatorTrianglesCount = navMesh.delaunator.triangles.Count;

            if (ownGoalTri >= 0 &&
                flowFields[slot].triangleNextTriangle[curTri] == ownGoalTri)
            {
                int firstHalfedge = flowFields[slot].triangleNextHalfedge[curTri];
                int firstNext = Delaunator.NextHalfedge(firstHalfedge);
                int firstThird = Delaunator.NextHalfedge(firstNext);
                if (firstHalfedge >= 0 &&
                    firstHalfedge < delaunatorTrianglesCount &&
                    firstNext < delaunatorTrianglesCount &&
                    firstThird < delaunatorTrianglesCount)
                {
                    Float2 fp = navMesh.allPoints[navMesh.delaunator.triangles[firstHalfedge]];
                    Float2 fq = navMesh.allPoints[navMesh.delaunator.triangles[firstNext]];
                    Float2 ft = navMesh.allPoints[navMesh.delaunator.triangles[firstThird]];
                    float fOrient = (fp - ft).Cross(fq - ft);
                    Float2 fLeft = fOrient < 0.0f ? fq : fp;
                    Float2 fRight = fOrient < 0.0f ? fp : fq;
                    if (fOrient != 0.0f &&
                        Orient2D(position, fLeft, finalGoal) >= 0.0f &&
                        Orient2D(position, fRight, finalGoal) <= 0.0f)
                    {
                        Float2 shortcutTarget = finalGoal;
                        if (agent.wallContactSteps >= 2)
                        {
                            Float2 toTarget = shortcutTarget - position;
                            float toTargetLenSqr = toTarget.LengthSquared();
                            if (toTargetLenSqr > 0.25f)
                            {
                                float toTargetLen = MathUtils.Sqrt(toTargetLenSqr);
                                float pullDistance = MathUtils.Min(0.05f, toTargetLen * 0.25f);
                                Float2 pulledTarget = shortcutTarget - toTarget * (pullDistance / toTargetLen);
                                if (!navMesh.CanPointsBeReachedInStraightLine(position, pulledTarget))
                                {
                                    shortcutTarget = ComputeTriangleExitMidpoint(curTri, firstHalfedge, navMesh);
                                }
                            }
                        }
                        return shortcutTarget;
                    }
                }
            }

            if (agent.wallContactSteps == 0 &&
                agentMesoCacheCountdown[agentIndex] > 0 &&
                agentMesoCacheSlot[agentIndex] == slot &&
                agentMesoCacheRebuiltStep[agentIndex] == flowFields[slot].lastRebuiltStep &&
                agentMesoCacheValid[agentIndex] != 0)
            {
                int cachedTri = agentMesoCacheTri[agentIndex];
                bool triMatches = (cachedTri == curTri);
                if (!triMatches &&
                    cachedTri >= 0 &&
                    cachedTri < trianglesCount &&
                    flowFields[slot].IsTriangleCovered(cachedTri))
                {
                    int next1 = flowFields[slot].triangleNextTriangle[cachedTri];
                    if (next1 == curTri)
                    {
                        triMatches = true;
                        agentMesoCacheTri[agentIndex] = curTri;
                    }
                    else
                    {
                        if (next1 >= 0 &&
                            next1 < trianglesCount &&
                            flowFields[slot].IsTriangleCovered(next1) &&
                            flowFields[slot].triangleNextTriangle[next1] == curTri)
                        {
                            triMatches = true;
                            agentMesoCacheTri[agentIndex] = curTri;
                        }
                    }
                }

                if (triMatches)
                {
                    Float2 cachedTarget = agentMesoCacheTarget[agentIndex];
                    if ((cachedTarget - position).LengthSquared() > 9.0f)
                    {
                        agentMesoCacheCountdown[agentIndex]--;
                        return cachedTarget;
                    }
                }
            }

            Float2 apex = position;
            bool hasLeft = false;
            bool hasRight = false;
            int leftVertex = -1;
            int rightVertex = -1;
            int leftOtherVertex = -1;
            int rightOtherVertex = -1;
            int leftNextTri = -1;
            int rightNextTri = -1;
            Float2 funnelLeft = position;
            Float2 funnelRight = position;

            bool hasLastPortal = false;
            Float2 lastPortalLeft = position;
            Float2 lastPortalRight = position;
            bool reachedGoalInFunnel = false;

            int walkTri = curTri;
            Float2 endTarget = finalGoal;
            Float2 resultTarget = finalGoal;
            bool hasResult = false;
            int forwardHops = 0;
            int vertexFlagsCount = vertexIsObstacleCorner.Count;
            const int maxHops = 24;
            const int maxLoopIters = 48;

            for (int iter = 0; iter < maxLoopIters; iter++)
            {
                if (walkTri == ownGoalTri)
                {
                    endTarget = finalGoal;
                    reachedGoalInFunnel = true;
                    break;
                }

                if (forwardHops >= maxHops || !flowFields[slot].IsTriangleCovered(walkTri))
                {
                    break;
                }

                int exitHalfedge = flowFields[slot].triangleNextHalfedge[walkTri];
                int nextTri = flowFields[slot].triangleNextTriangle[walkTri];
                if (exitHalfedge < 0 || nextTri < 0)
                {
                    endTarget = finalGoal;
                    reachedGoalInFunnel = true;
                    break;
                }

                endTarget = flowFields[slot].trianglePortalPoint[walkTri];

                int nextHalf = Delaunator.NextHalfedge(exitHalfedge);
                int thirdHalf = Delaunator.NextHalfedge(nextHalf);
                if (exitHalfedge >= delaunatorTrianglesCount ||
                    nextHalf >= delaunatorTrianglesCount ||
                    thirdHalf >= delaunatorTrianglesCount)
                {
                    break;
                }

                int p = navMesh.delaunator.triangles[exitHalfedge];
                int q = navMesh.delaunator.triangles[nextHalf];
                int third = navMesh.delaunator.triangles[thirdHalf];

                Float2 pointP = navMesh.allPoints[p];
                Float2 pointQ = navMesh.allPoints[q];
                Float2 pointThird = navMesh.allPoints[third];

                float orientPq = (pointP - pointThird).Cross(pointQ - pointThird);
                if (orientPq == 0.0f)
                {
                    break;
                }

                int curLeftV = p;
                int curRightV = q;
                Float2 curLeftPos = pointP;
                Float2 curRightPos = pointQ;
                if (orientPq < 0.0f)
                {
                    curLeftV = q;
                    curRightV = p;
                    curLeftPos = pointQ;
                    curRightPos = pointP;
                }

                hasLastPortal = true;
                lastPortalLeft = curLeftPos;
                lastPortalRight = curRightPos;

                bool apexRebased = false;
                bool rightTightening = (!hasRight) || (Orient2D(apex, funnelRight, curRightPos) <= 0.0f);
                if (rightTightening)
                {
                    bool sameAsLeft = hasLeft && (curRightV == leftVertex);
                    if (!hasLeft || sameAsLeft || Orient2D(apex, funnelLeft, curRightPos) >= 0.0f)
                    {
                        hasRight = true;
                        rightVertex = curRightV;
                        rightOtherVertex = curLeftV;
                        rightNextTri = nextTri;
                        funnelRight = curRightPos;
                    }
                    else
                    {
                        bool leftIsObstacle =
                            (leftVertex < 0 || leftVertex >= vertexFlagsCount || vertexIsObstacleCorner[leftVertex] != 0);
                        Float2 cornerTarget = ComputeLaneInsetCornerTarget(
                            position,
                            apex,
                            funnelLeft,
                            leftOtherVertex,
                            leftIsObstacle,
                            hasRight,
                            funnelRight,
                            true,
                            navMesh);

                        if ((cornerTarget - position).LengthSquared() > 0.01f)
                        {
                            resultTarget = cornerTarget;
                            hasResult = true;
                            break;
                        }

                        apex = funnelLeft;
                        hasLeft = false;
                        hasRight = false;
                        walkTri = leftNextTri;
                        apexRebased = true;
                    }
                }

                if (!apexRebased)
                {
                    bool leftTightening = (!hasLeft) || (Orient2D(apex, funnelLeft, curLeftPos) >= 0.0f);
                    if (leftTightening)
                    {
                        bool sameAsRight = hasRight && (curLeftV == rightVertex);
                        if (!hasRight || sameAsRight || Orient2D(apex, funnelRight, curLeftPos) <= 0.0f)
                        {
                            hasLeft = true;
                            leftVertex = curLeftV;
                            leftOtherVertex = curRightV;
                            leftNextTri = nextTri;
                            funnelLeft = curLeftPos;
                        }
                        else
                        {
                            bool rightIsObstacle =
                                (rightVertex < 0 || rightVertex >= vertexFlagsCount || vertexIsObstacleCorner[rightVertex] != 0);
                            Float2 cornerTarget = ComputeLaneInsetCornerTarget(
                                position,
                                apex,
                                funnelRight,
                                rightOtherVertex,
                                rightIsObstacle,
                                hasLeft,
                                funnelLeft,
                                false,
                                navMesh);

                            if ((cornerTarget - position).LengthSquared() > 0.01f)
                            {
                                resultTarget = cornerTarget;
                                hasResult = true;
                                break;
                            }

                            apex = funnelRight;
                            hasLeft = false;
                            hasRight = false;
                            walkTri = rightNextTri;
                            apexRebased = true;
                        }
                    }
                }

                if (!apexRebased)
                {
                    walkTri = nextTri;
                    forwardHops++;
                }
            }

            if (!hasResult && !reachedGoalInFunnel && hasLastPortal)
            {
                Float2 portalDiff = lastPortalRight - lastPortalLeft;
                float portalLenSqr = portalDiff.LengthSquared();
                if (portalLenSqr > 1e-8f)
                {
                    float portalLen = MathUtils.Sqrt(portalLenSqr);
                    Float2 portalDir = portalDiff * (1.0f / portalLen);
                    float inset = MathUtils.Min(0.45f, 0.20f * portalLen);
                    float projT = Float2.Dot(position - lastPortalLeft, portalDir);
                    float clampedT = MathUtils.Clamp(projT, inset, portalLen - inset);
                    Float2 proj = lastPortalLeft + portalDir * clampedT;

                    bool insideLeft = !hasLeft || (Orient2D(apex, funnelLeft, proj) >= 0.0f);
                    bool insideRight = !hasRight || (Orient2D(apex, funnelRight, proj) <= 0.0f);
                    if (insideLeft && insideRight)
                    {
                        endTarget = proj;
                    }
                }
            }

            if (!hasResult)
            {
                if (hasLeft && Orient2D(apex, funnelLeft, endTarget) < 0.0f)
                {
                    bool leftIsObstacle =
                        (leftVertex < 0 || leftVertex >= vertexFlagsCount || vertexIsObstacleCorner[leftVertex] != 0);
                    Float2 cornerTarget = ComputeLaneInsetCornerTarget(
                        position,
                        apex,
                        funnelLeft,
                        leftOtherVertex,
                        leftIsObstacle,
                        hasRight,
                        funnelRight,
                        true,
                        navMesh);
                    if ((cornerTarget - position).LengthSquared() > 0.01f)
                    {
                        resultTarget = cornerTarget;
                        hasResult = true;
                    }
                }
            }

            if (!hasResult)
            {
                if (hasRight && Orient2D(apex, funnelRight, endTarget) > 0.0f)
                {
                    bool rightIsObstacle =
                        (rightVertex < 0 || rightVertex >= vertexFlagsCount || vertexIsObstacleCorner[rightVertex] != 0);
                    Float2 cornerTarget = ComputeLaneInsetCornerTarget(
                        position,
                        apex,
                        funnelRight,
                        rightOtherVertex,
                        rightIsObstacle,
                        hasLeft,
                        funnelLeft,
                        false,
                        navMesh);
                    if ((cornerTarget - position).LengthSquared() > 0.01f)
                    {
                        resultTarget = cornerTarget;
                        hasResult = true;
                    }
                }
            }

            if (!hasResult)
            {
                if ((endTarget - position).LengthSquared() <= 1e-4f)
                {
                    resultTarget = flowFields[slot].trianglePortalPoint[curTri];
                }
                else
                {
                    resultTarget = endTarget;
                }
            }

            if (agent.wallContactSteps >= 2)
            {
                Float2 toTarget = resultTarget - position;
                float toTargetLenSqr = toTarget.LengthSquared();
                if (toTargetLenSqr > 0.25f)
                {
                    float toTargetLen = MathUtils.Sqrt(toTargetLenSqr);
                    float pullDistance = MathUtils.Min(0.05f, toTargetLen * 0.25f);
                    Float2 pulledTarget = resultTarget - toTarget * (pullDistance / toTargetLen);
                    if (!navMesh.CanPointsBeReachedInStraightLine(position, pulledTarget))
                    {
                        resultTarget = ComputeTriangleExitMidpoint(
                            curTri,
                            flowFields[slot].triangleNextHalfedge[curTri],
                            navMesh);
                    }
                }
            }

            if (agent.wallContactSteps == 0)
            {
                float targetDistSqr = (resultTarget - position).LengthSquared();
                int cacheSteps = 0;
                if (targetDistSqr > 36.0f)
                {
                    cacheSteps = 8 + (agentIndex & 7);
                }
                else if (targetDistSqr > 9.0f)
                {
                    cacheSteps = 4 + (agentIndex & 3);
                }

                if (cacheSteps > 0)
                {
                    agentMesoCacheTri[agentIndex] = curTri;
                    agentMesoCacheSlot[agentIndex] = slot;
                    agentMesoCacheRebuiltStep[agentIndex] = flowFields[slot].lastRebuiltStep;
                    agentMesoCacheValid[agentIndex] = 1;
                    agentMesoCacheTarget[agentIndex] = resultTarget;
                    agentMesoCacheCountdown[agentIndex] = cacheSteps;
                }
                else
                {
                    agentMesoCacheCountdown[agentIndex] = 0;
                }
            }
            else
            {
                agentMesoCacheCountdown[agentIndex] = 0;
            }

            return resultTarget;
        }

        public bool TraceFlowFieldPath(
            int agentIndex,
            Float2 position,
            Agent agent,
            NavMesh navMesh,
            List<Float2> outWaypoints)
        {
            outWaypoints.Clear();

            int slotsCount = goalSlotByAgent.Count;
            if (agentIndex < 0 || agentIndex >= slotsCount)
            {
                return false;
            }

            int slot = goalSlotByAgent[agentIndex];
            int fieldsCount = flowFields.Count;
            if (slot < 0 || slot >= fieldsCount)
            {
                return false;
            }

            if (!hasSyncedNavMesh ||
                navMesh.flowFieldNeedsSync ||
                !flowFields[slot].isBuiltForCurrentNavMesh)
            {
                return false;
            }

            int cachedDestXCount = agentCachedDestX.Count;
            int cachedDestYCount = agentCachedDestY.Count;
            if (agentIndex >= cachedDestXCount ||
                agentIndex >= cachedDestYCount ||
                agentCachedDestX[agentIndex] != agent.destination.x ||
                agentCachedDestY[agentIndex] != agent.destination.y)
            {
                return false;
            }

            Float2 finalGoal = agentResolvedGoal[agentIndex];
            int ownGoalTri = agentOwnGoalTriangle[agentIndex];
            int curTri = agent.currentTriangle;
            int flowTrianglesCount = flowFields[slot].triangleNextTriangle.Count;
            int navTrianglesCount = navMesh.trianglesWalkability.Count;
            int trianglesCount = MathUtils.Min(flowTrianglesCount, navTrianglesCount);

            if (curTri >= 0 &&
                curTri < trianglesCount &&
                (curTri == ownGoalTri || (ownGoalTri < 0 && curTri == flowFields[slot].goalTriangle)))
            {
                outWaypoints.Add(finalGoal);
                return true;
            }

            if (curTri < 0 ||
                curTri >= trianglesCount ||
                !flowFields[slot].IsTriangleCovered(curTri) ||
                flowFields[slot].triangleNextTriangle[curTri] == -1)
            {
                return false;
            }

            int delaunatorTrianglesCount = navMesh.delaunator.triangles.Count;
            int pointsCount = navMesh.allPoints.Count;
            int vertexFlagsCount = vertexIsObstacleCorner.Count;

            Float2 apex = position;
            Float2 prevEmitted = position;
            bool hasLeft = false;
            bool hasRight = false;
            int leftVertex = -1;
            int rightVertex = -1;
            int leftOtherVertex = -1;
            int rightOtherVertex = -1;
            int leftNextTri = -1;
            int rightNextTri = -1;
            Float2 funnelLeft = position;
            Float2 funnelRight = position;

            int walkTri = curTri;
            const int maxTraceIters = 512;
            const int maxWaypoints = 64;

            for (int iter = 0; iter < maxTraceIters; iter++)
            {
                if (outWaypoints.Count >= maxWaypoints)
                {
                    break;
                }
                if (walkTri == ownGoalTri || !flowFields[slot].IsTriangleCovered(walkTri))
                {
                    break;
                }

                int exitHalfedge = flowFields[slot].triangleNextHalfedge[walkTri];
                int nextTri = flowFields[slot].triangleNextTriangle[walkTri];
                if (exitHalfedge < 0 || nextTri < 0)
                {
                    break;
                }

                int nextHalf = Delaunator.NextHalfedge(exitHalfedge);
                int thirdHalf = Delaunator.NextHalfedge(nextHalf);
                if (exitHalfedge >= delaunatorTrianglesCount ||
                    nextHalf >= delaunatorTrianglesCount ||
                    thirdHalf >= delaunatorTrianglesCount)
                {
                    break;
                }

                int p = navMesh.delaunator.triangles[exitHalfedge];
                int q = navMesh.delaunator.triangles[nextHalf];
                int third = navMesh.delaunator.triangles[thirdHalf];
                if (p < 0 || p >= pointsCount || q < 0 || q >= pointsCount || third < 0 || third >= pointsCount)
                {
                    break;
                }

                Float2 pointP = navMesh.allPoints[p];
                Float2 pointQ = navMesh.allPoints[q];
                Float2 pointThird = navMesh.allPoints[third];

                float orientPq = (pointP - pointThird).Cross(pointQ - pointThird);
                if (orientPq == 0.0f)
                {
                    break;
                }

                int curLeftV = p;
                int curRightV = q;
                Float2 curLeftPos = pointP;
                Float2 curRightPos = pointQ;
                if (orientPq < 0.0f)
                {
                    curLeftV = q;
                    curRightV = p;
                    curLeftPos = pointQ;
                    curRightPos = pointP;
                }

                bool apexRebased = false;
                bool rightTightening = (!hasRight) || (Orient2D(apex, funnelRight, curRightPos) <= 0.0f);
                if (rightTightening)
                {
                    bool sameAsLeft = hasLeft && (curRightV == leftVertex);
                    if (!hasLeft || sameAsLeft || Orient2D(apex, funnelLeft, curRightPos) >= 0.0f)
                    {
                        hasRight = true;
                        rightVertex = curRightV;
                        rightOtherVertex = curLeftV;
                        rightNextTri = nextTri;
                        funnelRight = curRightPos;
                    }
                    else
                    {
                        bool leftIsObstacle =
                            (leftVertex < 0 || leftVertex >= vertexFlagsCount || vertexIsObstacleCorner[leftVertex] != 0);
                        Float2 cornerTarget = ComputeLaneInsetCornerTarget(
                            prevEmitted,
                            apex,
                            funnelLeft,
                            leftOtherVertex,
                            leftIsObstacle,
                            hasRight,
                            funnelRight,
                            true,
                            navMesh);
                        if ((cornerTarget - prevEmitted).LengthSquared() > 0.01f)
                        {
                            outWaypoints.Add(cornerTarget);
                            prevEmitted = cornerTarget;
                        }

                        apex = funnelLeft;
                        hasLeft = false;
                        hasRight = false;
                        walkTri = leftNextTri;
                        apexRebased = true;
                    }
                }

                if (!apexRebased)
                {
                    bool leftTightening = (!hasLeft) || (Orient2D(apex, funnelLeft, curLeftPos) >= 0.0f);
                    if (leftTightening)
                    {
                        bool sameAsRight = hasRight && (curLeftV == rightVertex);
                        if (!hasRight || sameAsRight || Orient2D(apex, funnelRight, curLeftPos) <= 0.0f)
                        {
                            hasLeft = true;
                            leftVertex = curLeftV;
                            leftOtherVertex = curRightV;
                            leftNextTri = nextTri;
                            funnelLeft = curLeftPos;
                        }
                        else
                        {
                            bool rightIsObstacle =
                                (rightVertex < 0 || rightVertex >= vertexFlagsCount || vertexIsObstacleCorner[rightVertex] != 0);
                            Float2 cornerTarget = ComputeLaneInsetCornerTarget(
                                prevEmitted,
                                apex,
                                funnelRight,
                                rightOtherVertex,
                                rightIsObstacle,
                                hasLeft,
                                funnelLeft,
                                false,
                                navMesh);
                            if ((cornerTarget - prevEmitted).LengthSquared() > 0.01f)
                            {
                                outWaypoints.Add(cornerTarget);
                                prevEmitted = cornerTarget;
                            }

                            apex = funnelRight;
                            hasLeft = false;
                            hasRight = false;
                            walkTri = rightNextTri;
                            apexRebased = true;
                        }
                    }
                }

                if (!apexRebased)
                {
                    walkTri = nextTri;
                }
            }

            if (outWaypoints.Count < maxWaypoints)
            {
                if (hasLeft && Orient2D(apex, funnelLeft, finalGoal) < 0.0f)
                {
                    bool leftIsObstacle =
                        (leftVertex < 0 || leftVertex >= vertexFlagsCount || vertexIsObstacleCorner[leftVertex] != 0);
                    Float2 cornerTarget = ComputeLaneInsetCornerTarget(
                        prevEmitted,
                        apex,
                        funnelLeft,
                        leftOtherVertex,
                        leftIsObstacle,
                        hasRight,
                        funnelRight,
                        true,
                        navMesh);
                    if ((cornerTarget - prevEmitted).LengthSquared() > 0.01f)
                    {
                        outWaypoints.Add(cornerTarget);
                    }
                }
                else if (hasRight && Orient2D(apex, funnelRight, finalGoal) > 0.0f)
                {
                    bool rightIsObstacle =
                        (rightVertex < 0 || rightVertex >= vertexFlagsCount || vertexIsObstacleCorner[rightVertex] != 0);
                    Float2 cornerTarget = ComputeLaneInsetCornerTarget(
                        prevEmitted,
                        apex,
                        funnelRight,
                        rightOtherVertex,
                        rightIsObstacle,
                        hasLeft,
                        funnelLeft,
                        false,
                        navMesh);
                    if ((cornerTarget - prevEmitted).LengthSquared() > 0.01f)
                    {
                        outWaypoints.Add(cornerTarget);
                    }
                }
            }

            int wpSize = outWaypoints.Count;
            if (wpSize == 0 || (finalGoal - outWaypoints[wpSize - 1]).LengthSquared() > 0.01f)
            {
                outWaypoints.Add(finalGoal);
            }
            return true;
        }
    }
}
