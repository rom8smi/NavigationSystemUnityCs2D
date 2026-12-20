using System.Collections.Generic;
using System.Globalization;

namespace Rts
{
    public class DebugCorrectnessPathfinding
    {
        public Pathfinding scratchPathfinding;
        public Heap thetaOpenSet;
        public List<PathfindingNode> thetaNodes;
        public List<int> thetaClosedSet;
        public List<int> thetaTouchedNodes;
        public List<Float2> thetaNodePositions;
        public List<List<int>> thetaNeighbours;
        public int thetaBaseNodesCount;
        public int builtForNavMeshBuildCount;

        public List<float> suboptimalitySamples;
        public List<float> bloatSamples;

        public int[] addedTargetCorners;

        public DebugCorrectnessPathfinding()
        {
            scratchPathfinding = new Pathfinding();
            thetaOpenSet = new Heap();
            thetaNodes = new List<PathfindingNode>();
            thetaClosedSet = new List<int>();
            thetaTouchedNodes = new List<int>();
            thetaNodePositions = new List<Float2>();
            thetaNeighbours = new List<List<int>>();
            thetaBaseNodesCount = 0;
            builtForNavMeshBuildCount = -1;

            suboptimalitySamples = new List<float>();
            bloatSamples = new List<float>();
            addedTargetCorners = new int[3];
        }

        public void ResetSceneSamples()
        {
            suboptimalitySamples.Clear();
            bloatSamples.Clear();
            builtForNavMeshBuildCount = -1;
        }

        public void BuildForNavMesh(NavMesh navMesh, int navMeshBuildCount)
        {
            navMesh.EnsureLegacyDerivedArrays();
            builtForNavMeshBuildCount = navMeshBuildCount;
            scratchPathfinding.CreateNodes(navMesh);

            thetaOpenSet.Clear(thetaNodes);
            thetaNodes.Clear();
            thetaClosedSet.Clear();
            thetaTouchedNodes.Clear();
            thetaNodePositions.Clear();
            thetaNeighbours.Clear();

            int pointsCount = navMesh.allPoints.Count;
            thetaBaseNodesCount = pointsCount;

            for (int i = 0; i < pointsCount; i++)
            {
                thetaNodes.Add(new PathfindingNode
                {
                    gCost = 0.0f,
                    hCost = 0.0f,
                    parent = -1,
                    heapIndex = -1,
                    isInClosedSet = false
                });
                thetaNodePositions.Add(navMesh.allPoints[i]);
                thetaNeighbours.Add(new List<int>());
            }

            int edgesCount = navMesh.allEdges.Count;
            for (int i = 0; i < edgesCount; i++)
            {
                int e = navMesh.allEdges[i].index;
                if (navMesh.edgesWalkability[e])
                {
                    int p = navMesh.allEdges[i].p;
                    int q = navMesh.allEdges[i].q;
                    thetaNeighbours[p].Add(q);
                    thetaNeighbours[q].Add(p);
                }
            }

            for (int i = 0; i < 2; i++)
            {
                thetaNodes.Add(new PathfindingNode
                {
                    gCost = 0.0f,
                    hCost = 0.0f,
                    parent = -1,
                    heapIndex = -1,
                    isInClosedSet = false
                });
                thetaNodePositions.Add(Float2.Zero());
                thetaNeighbours.Add(new List<int>());
            }
        }

        public float FindThetaStarLength(
            Float2 startPos,
            Float2 targetPos,
            NavMesh navMesh,
            out bool outSuccess)
        {
            outSuccess = false;
            if (thetaBaseNodesCount == 0)
            {
                return 0.0f;
            }

            int startTri = navMesh.FindWalkableTriangleForPoint(startPos);
            int targetTri = navMesh.FindWalkableTriangleForPoint(targetPos);
            if (startTri == -1 || targetTri == -1 ||
                navMesh.trianglesWalkability[startTri] != -1 ||
                navMesh.trianglesWalkability[targetTri] != -1)
            {
                return 0.0f;
            }

            float directDistSqr = (targetPos - startPos).LengthSquared();
            if (directDistSqr < 1e-6f)
            {
                outSuccess = true;
                return 0.0f;
            }

            if (startTri == targetTri || navMesh.CanPointsBeReachedInStraightLine(startPos, targetPos))
            {
                outSuccess = true;
                return MathUtils.Sqrt(directDistSqr);
            }

            int startNode = thetaBaseNodesCount;
            int targetNode = thetaBaseNodesCount + 1;

            thetaNodePositions[startNode] = startPos;
            thetaNodePositions[targetNode] = targetPos;
            thetaNeighbours[startNode].Clear();
            thetaNeighbours[targetNode].Clear();

            addedTargetCorners[0] = -1;
            addedTargetCorners[1] = -1;
            addedTargetCorners[2] = -1;
            int startE0 = 3 * startTri;
            int targetE0 = 3 * targetTri;
            for (int k = 0; k < 3; k++)
            {
                int ps = navMesh.delaunator.triangles[startE0 + k];
                if (ps >= 0 && ps < thetaBaseNodesCount)
                {
                    thetaNeighbours[startNode].Add(ps);
                }

                int pt = navMesh.delaunator.triangles[targetE0 + k];
                if (pt >= 0 && pt < thetaBaseNodesCount)
                {
                    thetaNeighbours[pt].Add(targetNode);
                    addedTargetCorners[k] = pt;
                }
            }

            thetaClosedSet.Clear();
            thetaTouchedNodes.Clear();

            PathfindingNode startPathNode = thetaNodes[startNode];
            startPathNode.gCost = 0.0f;
            startPathNode.hCost = MathUtils.Sqrt(directDistSqr);
            startPathNode.parent = startNode;
            startPathNode.isInClosedSet = false;
            thetaNodes[startNode] = startPathNode;
            thetaTouchedNodes.Add(startNode);
            thetaOpenSet.Add(startNode, thetaNodes);

            int maxThetaIterations = thetaNodes.Count * 4 + 64;
            int thetaIterations = 0;

            while (thetaOpenSet.count > 0)
            {
                if (thetaIterations >= maxThetaIterations)
                {
                    Debug.Log("DebugCorrectnessPathfinding theta* loop limit reached");
                    break;
                }
                thetaIterations++;

                int current = thetaOpenSet.RemoveFirst(thetaNodes);
                PathfindingNode currentPathNode = thetaNodes[current];
                currentPathNode.isInClosedSet = true;
                thetaNodes[current] = currentPathNode;
                thetaClosedSet.Add(current);

                if (current == targetNode)
                {
                    outSuccess = true;
                    break;
                }

                int nbrsCount = thetaNeighbours[current].Count;
                for (int i = 0; i < nbrsCount; i++)
                {
                    int neighbour = thetaNeighbours[current][i];
                    if (!thetaNodes[neighbour].isInClosedSet)
                    {
                        int candidateParent = current;
                        int grandParent = thetaNodes[current].parent;
                        if (grandParent != -1 && grandParent != current)
                        {
                            Float2 grandPos = thetaNodePositions[grandParent];
                            Float2 nbrPos = thetaNodePositions[neighbour];
                            if ((nbrPos - grandPos).LengthSquared() < 1e-8f ||
                                navMesh.CanPointsBeReachedInStraightLine(grandPos, nbrPos))
                            {
                                candidateParent = grandParent;
                            }
                        }

                        float edgeLen = (thetaNodePositions[neighbour] - thetaNodePositions[candidateParent]).Length();
                        float newG = thetaNodes[candidateParent].gCost + edgeLen;

                        if (thetaNodes[neighbour].heapIndex == -1 || newG < thetaNodes[neighbour].gCost)
                        {
                            bool wasNotInHeap = (thetaNodes[neighbour].heapIndex == -1);
                            if (wasNotInHeap)
                            {
                                thetaTouchedNodes.Add(neighbour);
                            }
                            PathfindingNode nbrPathNode = thetaNodes[neighbour];
                            nbrPathNode.gCost = newG;
                            nbrPathNode.hCost = (thetaNodePositions[targetNode] - thetaNodePositions[neighbour]).Length();
                            nbrPathNode.parent = candidateParent;
                            thetaNodes[neighbour] = nbrPathNode;

                            if (wasNotInHeap)
                            {
                                thetaOpenSet.Add(neighbour, thetaNodes);
                            }
                            else
                            {
                                thetaOpenSet.UpdateItem(neighbour, thetaNodes);
                            }
                        }
                    }
                }
            }

            float totalLength = outSuccess ? thetaNodes[targetNode].gCost : 0.0f;

            // Clean up dynamic target node links on target triangle corners
            for (int k = 0; k < 3; k++)
            {
                int pt = addedTargetCorners[k];
                if (pt >= 0 && thetaNeighbours[pt].Count > 0)
                {
                    thetaNeighbours[pt].RemoveAt(thetaNeighbours[pt].Count - 1);
                }
            }
            thetaNeighbours[startNode].Clear();
            thetaNeighbours[targetNode].Clear();

            thetaOpenSet.Clear(thetaNodes);
            int touchedCount = thetaTouchedNodes.Count;
            for (int i = 0; i < touchedCount; i++)
            {
                int nodeIdx = thetaTouchedNodes[i];
                PathfindingNode resetNode = thetaNodes[nodeIdx];
                resetNode.gCost = 0.0f;
                resetNode.hCost = 0.0f;
                resetNode.parent = -1;
                resetNode.heapIndex = -1;
                resetNode.isInClosedSet = false;
                thetaNodes[nodeIdx] = resetNode;
            }
            thetaClosedSet.Clear();
            thetaTouchedNodes.Clear();

            return totalLength;
        }

        public bool ComputeRawMidpointLength(
            Float2 startPos,
            Float2 targetPos,
            NavMesh navMesh,
            out float outRawLength)
        {
            outRawLength = 0.0f;
            if (scratchPathfinding.nodesCount == 0 ||
                scratchPathfinding.nodeEdgeRefs.Count != navMesh.delaunator.trianglesLen)
            {
                return false;
            }

            int startNode = scratchPathfinding.nodesCount;
            int targetNode = scratchPathfinding.nodesCount + 1;

            int startTri = scratchPathfinding.UpdatePositionNodeEdges(startPos, navMesh, startNode);
            int targetTri = scratchPathfinding.UpdatePositionNodeEdges(targetPos, navMesh, targetNode);

            if (startTri == -1 || targetTri == -1)
            {
                scratchPathfinding.ClearPathSearch();
                return false;
            }

            if (startTri == targetTri)
            {
                scratchPathfinding.ClearPathSearch();
                outRawLength = (targetPos - startPos).Length();
                return true;
            }

            bool found = false;
            scratchPathfinding.openSet.Add(startNode, scratchPathfinding.nodes);

            int maxRawIterations = scratchPathfinding.nodes.Count * 4 + 64;
            int rawIterations = 0;

            while (scratchPathfinding.openSet.count > 0)
            {
                if (rawIterations >= maxRawIterations)
                {
                    Debug.Log("DebugCorrectnessPathfinding raw midpoint loop limit reached");
                    break;
                }
                rawIterations++;

                int currentNode = scratchPathfinding.openSet.RemoveFirst(scratchPathfinding.nodes);
                PathfindingNode currentPathNode = scratchPathfinding.nodes[currentNode];
                currentPathNode.isInClosedSet = true;
                scratchPathfinding.nodes[currentNode] = currentPathNode;
                scratchPathfinding.closedSet.Add(currentNode);

                if (currentNode == targetNode)
                {
                    found = true;
                    break;
                }

                int nbrsCount = scratchPathfinding.edgeNodeNeighbourCounts[currentNode];
                int offset = currentNode * scratchPathfinding.edgeNodeNeighbourStride;
                for (int i = 0; i < nbrsCount; i++)
                {
                    int neighbour = scratchPathfinding.edgeNodeNeighbours[offset + i];
                    if (!scratchPathfinding.nodes[neighbour].isInClosedSet)
                    {
                        float newG = scratchPathfinding.nodes[currentNode].gCost +
                                     scratchPathfinding.GetDistance(currentNode, neighbour);
                        if (newG < scratchPathfinding.nodes[neighbour].gCost ||
                            scratchPathfinding.nodes[neighbour].heapIndex == -1)
                        {
                            bool wasNotInHeap = (scratchPathfinding.nodes[neighbour].heapIndex == -1);
                            PathfindingNode nbrPathNode = scratchPathfinding.nodes[neighbour];
                            nbrPathNode.gCost = newG;
                            nbrPathNode.hCost = scratchPathfinding.GetDistance(neighbour, targetNode);
                            nbrPathNode.parent = currentNode;
                            scratchPathfinding.nodes[neighbour] = nbrPathNode;

                            if (wasNotInHeap)
                            {
                                scratchPathfinding.openSet.Add(neighbour, scratchPathfinding.nodes);
                            }
                            else
                            {
                                scratchPathfinding.openSet.UpdateItem(neighbour, scratchPathfinding.nodes);
                            }
                        }
                    }
                }
            }

            if (found)
            {
                float rawLen = 0.0f;
                int curNode = targetNode;
                int totalNodes = scratchPathfinding.nodes.Count;
                int maxSteps = totalNodes + 1;
                int steps = 0;
                Float2 prevPos = scratchPathfinding.nodePositions[curNode];
                while (curNode != startNode)
                {
                    if (curNode < 0 || curNode >= totalNodes || steps >= maxSteps)
                    {
                        break;
                    }
                    steps++;
                    int parentNode = scratchPathfinding.nodes[curNode].parent;
                    if (parentNode < 0 || parentNode >= totalNodes)
                    {
                        break;
                    }
                    Float2 curPos = scratchPathfinding.nodePositions[parentNode];
                    rawLen += (prevPos - curPos).Length();
                    prevPos = curPos;
                    curNode = parentNode;
                }
                outRawLength = rawLen;
            }

            int rawClosedCount = scratchPathfinding.closedSet.Count;
            for (int i = 0; i < rawClosedCount; i++)
            {
                int nodeIdx = scratchPathfinding.closedSet[i];
                PathfindingNode node = scratchPathfinding.nodes[nodeIdx];
                node.gCost = 0.0f;
                node.hCost = 0.0f;
                node.parent = -1;
                node.heapIndex = -1;
                node.isInClosedSet = false;
                scratchPathfinding.nodes[nodeIdx] = node;
            }
            scratchPathfinding.openSet.Clear(scratchPathfinding.nodes);
            scratchPathfinding.closedSet.Clear();
            scratchPathfinding.ClearPathSearch();
            return found;
        }

        public static bool HasUnwalkableSegment(
            Float2 startPos,
            List<Float2> waypoints,
            NavMesh navMesh)
        {
            Float2 prev = startPos;
            int waypointsCount = waypoints.Count;
            for (int i = 0; i < waypointsCount; i++)
            {
                Float2 cur = waypoints[i];
                if ((cur - prev).LengthSquared() > 1e-6f)
                {
                    Float2 s1 = prev + (cur - prev) * 0.25f;
                    Float2 s2 = prev + (cur - prev) * 0.50f;
                    Float2 s3 = prev + (cur - prev) * 0.75f;
                    if (navMesh.FindUnwalkableTriangleForPoint(s1) != -1 ||
                        navMesh.FindUnwalkableTriangleForPoint(s2) != -1 ||
                        navMesh.FindUnwalkableTriangleForPoint(s3) != -1)
                    {
                        return true;
                    }
                }
                prev = cur;
            }
            return false;
        }

        public static bool HasBoundaryDetourWaypoint(
            Float2 startPos,
            Float2 targetPos,
            List<Float2> waypoints,
            NavMesh navMesh)
        {
            int wpCount = waypoints.Count;
            int boundCount = navMesh.totalNumberOfWorldBoundCorners;
            if (wpCount < 2 || boundCount <= 0)
            {
                return false;
            }

            float minX = navMesh.worldBounds.minX;
            float maxX = navMesh.worldBounds.maxX;
            float minY = navMesh.worldBounds.minY;
            float maxY = navMesh.worldBounds.maxY;
            float borderEps = 0.05f;

            int interiorCount = wpCount - 1;
            for (int i = 0; i < interiorCount; i++)
            {
                Float2 wp = waypoints[i];
                if ((wp - startPos).LengthSquared() > 0.0025f &&
                    (wp - targetPos).LengthSquared() > 0.0025f)
                {
                    for (int b = 0; b < boundCount; b++)
                    {
                        if ((wp - navMesh.allPoints[b]).LengthSquared() <= 1e-6f)
                        {
                            bool sameBorderEdge = false;
                            if (MathUtils.Abs(wp.x - minX) <= borderEps &&
                                (MathUtils.Abs(startPos.x - minX) <= borderEps || MathUtils.Abs(targetPos.x - minX) <= borderEps))
                            {
                                sameBorderEdge = true;
                            }
                            if (MathUtils.Abs(wp.x - maxX) <= borderEps &&
                                (MathUtils.Abs(startPos.x - maxX) <= borderEps || MathUtils.Abs(targetPos.x - maxX) <= borderEps))
                            {
                                sameBorderEdge = true;
                            }
                            if (MathUtils.Abs(wp.y - minY) <= borderEps &&
                                (MathUtils.Abs(startPos.y - minY) <= borderEps || MathUtils.Abs(targetPos.y - minY) <= borderEps))
                            {
                                sameBorderEdge = true;
                            }
                            if (MathUtils.Abs(wp.y - maxY) <= borderEps &&
                                (MathUtils.Abs(startPos.y - maxY) <= borderEps || MathUtils.Abs(targetPos.y - maxY) <= borderEps))
                            {
                                sameBorderEdge = true;
                            }
                            if (!sameBorderEdge)
                            {
                                return true;
                            }
                        }
                    }
                }
            }

            return false;
        }

        public static float CalculatePolylineLengthFromStart(
            Float2 startPos,
            List<Float2> waypoints)
        {
            int waypointsCount = waypoints.Count;
            if (waypointsCount == 0)
            {
                return 0.0f;
            }

            float length = (waypoints[0] - startPos).Length();
            for (int i = 1; i < waypointsCount; i++)
            {
                length += (waypoints[i] - waypoints[i - 1]).Length();
            }
            return length;
        }

        public void EvaluateQuery(
            Float2 startPos,
            Float2 targetPos,
            bool isLiveAgent,
            int agentIndex,
            List<Float2> providedWaypoints,
            NavMesh navMesh,
            int navMeshBuildCount,
            CorrectnessConfig config,
            string sceneName,
            int step,
            CorrectnessPathfindingReport report,
            List<CorrectnessAnomaly> anomalies)
        {
            if (builtForNavMeshBuildCount != navMeshBuildCount)
            {
                BuildForNavMesh(navMesh, navMeshBuildCount);
            }

            ulong savedRandomSeed = navMesh.random.seed;

            bool actualSuccess = false;
            List<Float2> actualWaypoints = new List<Float2>();
            Float2 resolvedTarget = targetPos;

            if (providedWaypoints != null && providedWaypoints.Count > 0)
            {
                actualSuccess = true;
                int providedCount = providedWaypoints.Count;
                for (int i = 0; i < providedCount; i++)
                {
                    actualWaypoints.Add(providedWaypoints[i]);
                }
                resolvedTarget = actualWaypoints[providedCount - 1];
            }
            else if (providedWaypoints == null)
            {
                Path p = scratchPathfinding.FindPath(startPos, targetPos, navMesh);
                actualSuccess = p.success;
                actualWaypoints = p.waypoints;
                if (actualSuccess && actualWaypoints.Count > 0)
                {
                    resolvedTarget = actualWaypoints[actualWaypoints.Count - 1];
                }
            }

            if (isLiveAgent)
            {
                report.livePathsChecked++;
            }

            if (actualSuccess && actualWaypoints.Count > 0)
            {
                if (HasUnwalkableSegment(startPos, actualWaypoints, navMesh))
                {
                    report.unwalkableSegmentViolationsCount++;
                    if (anomalies.Count < 2000)
                    {
                        CorrectnessAnomaly anomaly = new CorrectnessAnomaly();
                        anomaly.category = "path_unwalkable_segment";
                        anomaly.sceneName = sceneName;
                        anomaly.step = step;
                        anomaly.severity = 10.0f;
                        anomaly.detail = (isLiveAgent ? ("live agent=" + agentIndex.ToString(CultureInfo.InvariantCulture)) : "static_probe") +
                                         " start=(" + startPos.x.ToString(CultureInfo.InvariantCulture) + "," + startPos.y.ToString(CultureInfo.InvariantCulture) +
                                         ") target=(" + resolvedTarget.x.ToString(CultureInfo.InvariantCulture) + "," + resolvedTarget.y.ToString(CultureInfo.InvariantCulture) + ")";
                        anomalies.Add(anomaly);
                    }
                }

                if (HasBoundaryDetourWaypoint(startPos, resolvedTarget, actualWaypoints, navMesh))
                {
                    report.boundaryDetourWaypointsCount++;
                    if (anomalies.Count < 2000)
                    {
                        CorrectnessAnomaly anomaly = new CorrectnessAnomaly();
                        anomaly.category = "path_boundary_detour";
                        anomaly.sceneName = sceneName;
                        anomaly.step = step;
                        anomaly.severity = 8.0f;
                        anomaly.detail = (isLiveAgent ? ("live agent=" + agentIndex.ToString(CultureInfo.InvariantCulture)) : "static_probe") +
                                         " start=(" + startPos.x.ToString(CultureInfo.InvariantCulture) + "," + startPos.y.ToString(CultureInfo.InvariantCulture) +
                                         ") target=(" + resolvedTarget.x.ToString(CultureInfo.InvariantCulture) + "," + resolvedTarget.y.ToString(CultureInfo.InvariantCulture) + ")";
                        anomalies.Add(anomaly);
                    }
                }

                float actualLength = CalculatePolylineLengthFromStart(startPos, actualWaypoints);
                bool thetaSuccess = false;
                float thetaLength = FindThetaStarLength(startPos, resolvedTarget, navMesh, out thetaSuccess);

                float computedRawLength = actualLength;
                float tempRawLength;
                if (ComputeRawMidpointLength(startPos, resolvedTarget, navMesh, out tempRawLength))
                {
                    computedRawLength = tempRawLength;
                }
                float rawLength = computedRawLength;

                if (thetaSuccess && actualLength > 1e-4f && thetaLength > 1e-4f)
                {
                    report.totalPathsEvaluated++;
                    float lOpt = MathUtils.Min(actualLength, thetaLength);
                    float suboptimalityRatio = actualLength / lOpt;
                    suboptimalitySamples.Add(suboptimalityRatio);

                    float bloatRatio = rawLength / actualLength;
                    if (bloatRatio < 1.0f)
                    {
                        bloatRatio = 1.0f;
                    }
                    bloatSamples.Add(bloatRatio);

                    if (suboptimalityRatio > 1.05f)
                    {
                        report.pathsOver5PercentSuboptimal++;
                    }
                    if (suboptimalityRatio > 1.15f)
                    {
                        report.pathsOver15PercentSuboptimal++;
                    }

                    if (suboptimalityRatio > 1.05f)
                    {
                        CorrectnessAnomaly anomaly = new CorrectnessAnomaly();
                        anomaly.category = "path_suboptimal";
                        anomaly.sceneName = sceneName;
                        anomaly.step = step;
                        anomaly.severity = suboptimalityRatio;
                        anomaly.detail = (isLiveAgent ? ("agent=" + agentIndex.ToString(CultureInfo.InvariantCulture)) : "static_probe") +
                                         " ratio=" + suboptimalityRatio.ToString(CultureInfo.InvariantCulture) +
                                         " L_actual=" + actualLength.ToString(CultureInfo.InvariantCulture) +
                                         " L_theta=" + thetaLength.ToString(CultureInfo.InvariantCulture) +
                                         " L_raw=" + rawLength.ToString(CultureInfo.InvariantCulture) +
                                         " bloat=" + bloatRatio.ToString(CultureInfo.InvariantCulture) +
                                         " start=(" + startPos.x.ToString(CultureInfo.InvariantCulture) + "," + startPos.y.ToString(CultureInfo.InvariantCulture) +
                                         ") target=(" + resolvedTarget.x.ToString(CultureInfo.InvariantCulture) + "," + resolvedTarget.y.ToString(CultureInfo.InvariantCulture) +
                                         ") waypoints=" + actualWaypoints.Count.ToString(CultureInfo.InvariantCulture);
                        anomalies.Add(anomaly);
                    }
                }
            }

            navMesh.random.seed = savedRandomSeed;
        }

        public void RunStaticProbes(
            NavMesh navMesh,
            int navMeshBuildCount,
            CorrectnessNavMeshReport navMeshReport,
            CorrectnessConfig config,
            string sceneName,
            int step,
            CorrectnessPathfindingReport report,
            List<CorrectnessAnomaly> anomalies)
        {
            if (builtForNavMeshBuildCount != navMeshBuildCount)
            {
                BuildForNavMesh(navMesh, navMeshBuildCount);
            }

            int walkableTrisCount = navMesh.walkableTriangles.Count;
            if (walkableTrisCount < 2 || config.maxStaticPathProbes <= 0)
            {
                return;
            }

            ManualRandom probeRng = new ManualRandom(987654321UL);

            int probesTarget = MathUtils.Min(config.maxStaticPathProbes, walkableTrisCount);
            int componentIdsCount = navMeshReport.triangleComponentIds.Count;
            for (int p = 0; p < probesTarget; p++)
            {
                int idxA = probeRng.NextInt(0, walkableTrisCount - 1);
                int idxB = probeRng.NextInt(0, walkableTrisCount - 1);
                if (idxA == idxB)
                {
                    idxB = (idxA + 1) % walkableTrisCount;
                }

                int triA = navMesh.walkableTriangles[idxA];
                int triB = navMesh.walkableTriangles[idxB];
                Float2 posA = navMesh.allTriangleCentroids[triA];
                Float2 posB = navMesh.allTriangleCentroids[triB];

                int compA = triA < componentIdsCount
                    ? navMeshReport.triangleComponentIds[triA]
                    : -1;
                int compB = triB < componentIdsCount
                    ? navMeshReport.triangleComponentIds[triB]
                    : -1;
                bool sameComponent = (compA != -1 && compA == compB);

                if (sameComponent)
                {
                    report.staticProbesTotal++;
                    report.staticProbesReachable++;

                    ulong savedSeed = navMesh.random.seed;
                    Path path = scratchPathfinding.FindPath(posA, posB, navMesh);
                    navMesh.random.seed = savedSeed;

                    if (path.success)
                    {
                        report.staticProbesSucceeded++;
                        EvaluateQuery(
                            posA,
                            posB,
                            false,
                            -1,
                            path.waypoints,
                            navMesh,
                            navMeshBuildCount,
                            config,
                            sceneName,
                            step,
                            report,
                            anomalies);
                    }
                    else
                    {
                        report.staticProbesFailedReachable++;
                        CorrectnessAnomaly anomaly = new CorrectnessAnomaly();
                        anomaly.category = "path_reachable_failed";
                        anomaly.sceneName = sceneName;
                        anomaly.step = step;
                        anomaly.severity = (posB - posA).Length();
                        anomaly.detail = "same_component=" + compA.ToString(CultureInfo.InvariantCulture) +
                                         " start=(" + posA.x.ToString(CultureInfo.InvariantCulture) + "," + posA.y.ToString(CultureInfo.InvariantCulture) +
                                         ") target=(" + posB.x.ToString(CultureInfo.InvariantCulture) + "," + posB.y.ToString(CultureInfo.InvariantCulture) + ")";
                        anomalies.Add(anomaly);
                    }
                }
            }
        }

        public static float ComputePercentile(List<float> values, float percentile01)
        {
            int count = values.Count;
            if (count == 0)
            {
                return 0.0f;
            }
            List<float> sortedValues = new List<float>(values);
            sortedValues.Sort();
            int idx = MathUtils.RoundToInt(percentile01 * (float)(count - 1));
            idx = MathUtils.Clamp(idx, 0, count - 1);
            return sortedValues[idx];
        }

        public void FinalizeReport(CorrectnessPathfindingReport report)
        {
            int subCount = suboptimalitySamples.Count;
            if (subCount > 0)
            {
                double sum = 0.0;
                float maxVal = 0.0f;
                for (int i = 0; i < subCount; i++)
                {
                    sum += suboptimalitySamples[i];
                    maxVal = MathUtils.Max(maxVal, suboptimalitySamples[i]);
                }
                report.suboptimalityRatioMean = (float)(sum / (double)subCount);
                report.suboptimalityRatioP95 = ComputePercentile(suboptimalitySamples, 0.95f);
                report.suboptimalityRatioMax = maxVal;
            }

            int bloatCount = bloatSamples.Count;
            if (bloatCount > 0)
            {
                double sum = 0.0;
                float maxVal = 0.0f;
                for (int i = 0; i < bloatCount; i++)
                {
                    sum += bloatSamples[i];
                    maxVal = MathUtils.Max(maxVal, bloatSamples[i]);
                }
                report.midpointBloatRatioMean = (float)(sum / (double)bloatCount);
                report.midpointBloatRatioP95 = ComputePercentile(bloatSamples, 0.95f);
                report.midpointBloatRatioMax = maxVal;
            }
        }
    }
}
