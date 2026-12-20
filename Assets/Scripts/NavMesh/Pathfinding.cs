using System.Collections.Generic;

namespace Rts
{
    public class Pathfinding
    {
        public Heap openSet;
        public List<int> closedSet;
        public List<PathfindingNode> nodes;
        public List<Float2> nodePositions;
        public int edgeNodeNeighbourStride;
        public List<int> edgeNodeNeighbours;
        public List<int> edgeNodeNeighbourCounts;
        public List<int> nodeEdgeRefs;
        List<int> nodeEdgeRefsInverted;
        List<Float2> edgeNodePointA;
        List<Float2> edgeNodePointB;
        List<PathfindingNode> edgeSearchNodes;
        List<Float2> edgeSearchEntries;
        List<int> edgeSearchTouchedStates;
        List<int> reusableWalkableIndices;
        List<bool> reusableRepetitive;
        List<int> reusableNodeIndicesInTriangle;
        List<int> reusableWaypointIndices;
        List<int> reusableLeftPortals;
        List<int> reusableRightPortals;
        List<Float2> reusableSimplifiedWaypoints;
        public int nodesCount;
        public bool hasSyncedNavMesh;
        public List<int> freeEdgeNodeSlots;
        public List<int> nodeHeA;
        public List<int> nodeHeB;
        public List<int> tempDirtyTriMarks;
        public List<int> tempDirtyTris;
        public int currentDirtyTriMark;

        public Pathfinding()
        {
            openSet = new Heap();
            closedSet = new List<int>();
            nodes = new List<PathfindingNode>();
            nodePositions = new List<Float2>();
            edgeNodeNeighbourStride = 6;
            edgeNodeNeighbours = new List<int>();
            edgeNodeNeighbourCounts = new List<int>();
            nodeEdgeRefs = new List<int>();
            nodeEdgeRefsInverted = new List<int>();
            edgeNodePointA = new List<Float2>();
            edgeNodePointB = new List<Float2>();
            edgeSearchNodes = new List<PathfindingNode>();
            edgeSearchEntries = new List<Float2>();
            edgeSearchTouchedStates = new List<int>();
            reusableWalkableIndices = new List<int>();
            reusableRepetitive = new List<bool>();
            reusableNodeIndicesInTriangle = new List<int>();
            reusableWaypointIndices = new List<int>();
            reusableLeftPortals = new List<int>();
            reusableRightPortals = new List<int>();
            reusableSimplifiedWaypoints = new List<Float2>();

            hasSyncedNavMesh = false;
            freeEdgeNodeSlots = new List<int>();
            nodeHeA = new List<int>();
            nodeHeB = new List<int>();
            tempDirtyTriMarks = new List<int>();
            tempDirtyTris = new List<int>();
            currentDirtyTriMark = 0;
        }

        public void ShiftOrigin(Float2 delta)
        {
            if (delta.x == 0.0f && delta.y == 0.0f)
            {
                return;
            }

            int nodePositionsCount = nodePositions.Count;
            for (int i = 0; i < nodePositionsCount; i++)
            {
                nodePositions[i] += delta;
            }

            int edgeACount = edgeNodePointA.Count;
            for (int i = 0; i < edgeACount; i++)
            {
                edgeNodePointA[i] += delta;
            }

            int edgeBCount = edgeNodePointB.Count;
            for (int i = 0; i < edgeBCount; i++)
            {
                edgeNodePointB[i] += delta;
            }
        }

        public void CreateNodes(NavMesh navMesh)
        {
            if (hasSyncedNavMesh &&
                navMesh.useHalfedgeHullStorage &&
                navMesh.lastUpdateWasIncremental &&
                navMesh.pathfindingNeedsSync &&
                navMesh.pathfindingCanIncrementalSync &&
                nodesCount >= 0 &&
                nodeHeA.Count == nodesCount + 2)
            {
                UpdateNodesEdgesIncremental(navMesh);
                navMesh.pathfindingNeedsSync = false;
                navMesh.pathfindingCanIncrementalSync = false;
                return;
            }
            CreateNodesEdges(navMesh);
        }

        public void CreateNodesEdges(NavMesh navMesh)
        {
            edgeNodeNeighbourStride = 6;
            openSet.Clear(nodes);
            nodes.Clear();
            nodePositions.Clear();
            edgeNodeNeighbours.Clear();
            edgeNodeNeighbourCounts.Clear();
            nodeEdgeRefsInverted.Clear();
            edgeNodePointA.Clear();
            edgeNodePointB.Clear();
            edgeSearchTouchedStates.Clear();
            freeEdgeNodeSlots.Clear();
            nodeHeA.Clear();
            nodeHeB.Clear();

            nodeEdgeRefs.Resize(navMesh.delaunator.trianglesLen);

            for (int i = 0; i < navMesh.delaunator.trianglesLen; i++)
            {
                nodeEdgeRefs[i] = -1;
            }

            int trianglesCount = navMesh.delaunator.trianglesLen / 3;

            for (int t = 0; t < trianglesCount; t++)
            {
                if (navMesh.trianglesWalkability[t] != -2)
                {
                    reusableWalkableIndices.Clear();
                    reusableRepetitive.Clear();

                    for (int i = 0; i < 3; i++)
                    {
                        int e = t * 3 + i;
                        int opposite = navMesh.delaunator.halfedges[e];

                        if (opposite != -1)
                        {
                            if (navMesh.trianglesWalkability[Delaunator.TriangleOfEdge(e)] == -1 &&
                                navMesh.trianglesWalkability[Delaunator.TriangleOfEdge(opposite)] == -1)
                            {
                                reusableWalkableIndices.Add(i);
                                if (e > opposite)
                                {
                                    reusableRepetitive.Add(true);
                                }
                                else
                                {
                                    reusableRepetitive.Add(false);
                                }
                            }
                        }
                    }

                    int walkableIndicesCount = reusableWalkableIndices.Count;
                    reusableNodeIndicesInTriangle.Resize(walkableIndicesCount);

                    for (int i = 0; i < walkableIndicesCount; i++)
                    {
                        if (reusableRepetitive[i])
                        {
                            int e = t * 3 + reusableWalkableIndices[i];
                            int opposite = navMesh.delaunator.halfedges[e];

                            reusableNodeIndicesInTriangle[i] = nodeEdgeRefs[opposite];
                        }
                        else
                        {
                            int e = t * 3 + reusableWalkableIndices[i];
                            int opposite = navMesh.delaunator.halfedges[e];

                            int p = navMesh.delaunator.triangles[e];
                            int q = navMesh.delaunator.triangles[Delaunator.NextHalfedge(e)];

                            Float2 pointP = navMesh.allPoints[p];
                            Float2 pointQ = navMesh.allPoints[q];
                            Float2 center = (pointP + pointQ) * 0.5f;

                            int currentNodesCount = nodes.Count;
                            reusableNodeIndicesInTriangle[i] = currentNodesCount;

                            nodes.Add(new PathfindingNode
                            {
                                gCost = 0,
                                hCost = 0,
                                parent = -1,
                                heapIndex = -1,
                                isInClosedSet = false
                            });
                            nodePositions.Add(center);
                            edgeNodePointA.Add(pointP);
                            edgeNodePointB.Add(pointQ);
                            edgeNodeNeighbourCounts.Add(0);
                            for (int s = 0; s < edgeNodeNeighbourStride; s++)
                            {
                                edgeNodeNeighbours.Add(-1);
                            }
                            nodeEdgeRefsInverted.Add(e);
                            nodeHeA.Add(e);
                            nodeHeB.Add(opposite);
                            nodeEdgeRefs[e] = currentNodesCount;
                            nodeEdgeRefs[opposite] = currentNodesCount;
                        }
                    }

                    for (int i = 0; i < walkableIndicesCount; i++)
                    {
                        for (int j = i + 1; j < walkableIndicesCount; j++)
                        {
                            int nodeA = reusableNodeIndicesInTriangle[i];
                            int nodeB = reusableNodeIndicesInTriangle[j];
                            AddEdgeNodeNeighbour(nodeA, nodeB);
                            AddEdgeNodeNeighbour(nodeB, nodeA);
                        }
                    }
                }
            }

            nodesCount = nodes.Count;

            for (int i = 0; i < 2; i++)
            {
                nodes.Add(new PathfindingNode());
                nodePositions.Add(Float2.Zero());
                edgeNodePointA.Add(Float2.Zero());
                edgeNodePointB.Add(Float2.Zero());
                edgeNodeNeighbourCounts.Add(0);
                for (int s = 0; s < edgeNodeNeighbourStride; s++)
                {
                    edgeNodeNeighbours.Add(-1);
                }
                nodeEdgeRefsInverted.Add(-1);
                nodeHeA.Add(-1);
                nodeHeB.Add(-1);
            }

            hasSyncedNavMesh = true;
            navMesh.pathfindingNeedsSync = false;
            navMesh.pathfindingCanIncrementalSync = false;
            EnsureEdgeSearchBuffers();
        }

        public void EnsureEdgeSearchBuffers()
        {
            int required = nodesCount * 2 + 2;
            int currentSize = edgeSearchNodes.Count;
            if (currentSize < required)
            {
                edgeSearchNodes.Resize(required);
                for (int i = currentSize; i < required; i++)
                {
                    edgeSearchNodes[i] = new PathfindingNode
                    {
                        gCost = 0.0f,
                        hCost = 0.0f,
                        parent = -1,
                        heapIndex = -1,
                        isInClosedSet = false
                    };
                }
                edgeSearchEntries.Resize(required, Float2.Zero());
            }
        }

        void AddEdgeNodeNeighbour(int nodeA, int nodeB)
        {
            int baseIdx = nodeA * edgeNodeNeighbourStride;
            int count = edgeNodeNeighbourCounts[nodeA];
            for (int i = 0; i < count; i++)
            {
                if (edgeNodeNeighbours[baseIdx + i] == nodeB)
                {
                    return;
                }
            }
            if (count < edgeNodeNeighbourStride)
            {
                edgeNodeNeighbours[baseIdx + count] = nodeB;
                edgeNodeNeighbourCounts[nodeA] = count + 1;
            }
        }

        void RemoveEdgeNodeNeighbour(int nodeA, int nodeB)
        {
            if (nodeA < 0 || nodeA >= nodesCount)
            {
                return;
            }
            int baseIdx = nodeA * edgeNodeNeighbourStride;
            int count = edgeNodeNeighbourCounts[nodeA];
            for (int i = 0; i < count; i++)
            {
                if (edgeNodeNeighbours[baseIdx + i] == nodeB)
                {
                    int lastIdx = count - 1;
                    if (i != lastIdx)
                    {
                        edgeNodeNeighbours[baseIdx + i] = edgeNodeNeighbours[baseIdx + lastIdx];
                    }
                    edgeNodeNeighbours[baseIdx + lastIdx] = -1;
                    edgeNodeNeighbourCounts[nodeA] = lastIdx;
                    return;
                }
            }
        }

        int AllocateEdgeNodeSlot()
        {
            if (freeEdgeNodeSlots.Count > 0)
            {
                int lastFree = freeEdgeNodeSlots.Count - 1;
                int slot = freeEdgeNodeSlots[lastFree];
                freeEdgeNodeSlots.RemoveAt(lastFree);
                nodes[slot] = new PathfindingNode
                {
                    gCost = 0,
                    hCost = 0,
                    parent = -1,
                    heapIndex = -1,
                    isInClosedSet = false
                };
                edgeNodeNeighbourCounts[slot] = 0;
                int slotBase = slot * edgeNodeNeighbourStride;
                for (int s = 0; s < edgeNodeNeighbourStride; s++)
                {
                    edgeNodeNeighbours[slotBase + s] = -1;
                }
                return slot;
            }

            // Preserve 2 sentinel slots at [nodesCount, nodesCount + 1].
            int newSlot = nodesCount;
            int oldS0 = nodesCount;
            int oldS1 = nodesCount + 1;
            nodes.Add(nodes[oldS1]);
            nodePositions.Add(nodePositions[oldS1]);
            edgeNodePointA.Add(edgeNodePointA[oldS1]);
            edgeNodePointB.Add(edgeNodePointB[oldS1]);
            edgeNodeNeighbourCounts.Add(0);
            for (int s = 0; s < edgeNodeNeighbourStride; s++)
            {
                edgeNodeNeighbours.Add(-1);
            }
            nodeEdgeRefsInverted.Add(-1);
            nodeHeA.Add(-1);
            nodeHeB.Add(-1);

            nodes[oldS1] = nodes[oldS0];
            nodePositions[oldS1] = nodePositions[oldS0];
            edgeNodePointA[oldS1] = edgeNodePointA[oldS0];
            edgeNodePointB[oldS1] = edgeNodePointB[oldS0];
            edgeNodeNeighbourCounts[oldS1] = 0;
            nodeEdgeRefsInverted[oldS1] = -1;
            nodeHeA[oldS1] = -1;
            nodeHeB[oldS1] = -1;

            nodes[newSlot] = new PathfindingNode
            {
                gCost = 0,
                hCost = 0,
                parent = -1,
                heapIndex = -1,
                isInClosedSet = false
            };
            edgeNodeNeighbourCounts[newSlot] = 0;
            int newBase = newSlot * edgeNodeNeighbourStride;
            for (int s = 0; s < edgeNodeNeighbourStride; s++)
            {
                edgeNodeNeighbours[newBase + s] = -1;
            }
            nodeEdgeRefsInverted[newSlot] = -1;
            nodeHeA[newSlot] = -1;
            nodeHeB[newSlot] = -1;

            nodesCount++;
            EnsureEdgeSearchBuffers();
            return newSlot;
        }

        void MarkDirtyTriangleForEdgeUpdate(int tri)
        {
            if (tri >= 0)
            {
                if (tri >= tempDirtyTriMarks.Count)
                {
                    tempDirtyTriMarks.Resize(tri + 1, 0);
                }
                if (tempDirtyTriMarks[tri] != currentDirtyTriMark)
                {
                    tempDirtyTriMarks[tri] = currentDirtyTriMark;
                    tempDirtyTris.Add(tri);
                }
            }
        }

        void RemoveEdgeNodeForHalfedge(int node)
        {
            if (node < 0 || node >= nodesCount)
            {
                return;
            }
            int ha = nodeHeA[node];
            int hb = nodeHeB[node];
            if (ha == -1 && hb == -1)
            {
                return;
            }
            int baseIdx = node * edgeNodeNeighbourStride;
            int count = edgeNodeNeighbourCounts[node];
            for (int i = 0; i < count; i++)
            {
                int nb = edgeNodeNeighbours[baseIdx + i];
                if (nb >= 0)
                {
                    RemoveEdgeNodeNeighbour(nb, node);
                }
                edgeNodeNeighbours[baseIdx + i] = -1;
            }
            edgeNodeNeighbourCounts[node] = 0;
            if (ha >= 0)
            {
                if (ha < nodeEdgeRefs.Count && nodeEdgeRefs[ha] == node)
                {
                    nodeEdgeRefs[ha] = -1;
                }
                MarkDirtyTriangleForEdgeUpdate(ha / 3);
            }
            if (hb >= 0)
            {
                if (hb < nodeEdgeRefs.Count && nodeEdgeRefs[hb] == node)
                {
                    nodeEdgeRefs[hb] = -1;
                }
                MarkDirtyTriangleForEdgeUpdate(hb / 3);
            }
            nodeEdgeRefsInverted[node] = -1;
            nodeHeA[node] = -1;
            nodeHeB[node] = -1;
            freeEdgeNodeSlots.Add(node);
        }

        public void UpdateNodesEdgesIncremental(NavMesh navMesh)
        {
            openSet.Clear(edgeSearchNodes);
            int touchedCount = edgeSearchTouchedStates.Count;
            for (int i = 0; i < touchedCount; i++)
            {
                int stateIdx = edgeSearchTouchedStates[i];
                if (stateIdx >= 0 && stateIdx < edgeSearchNodes.Count)
                {
                    edgeSearchNodes[stateIdx] = new PathfindingNode
                    {
                        gCost = 0.0f,
                        hCost = 0.0f,
                        parent = -1,
                        heapIndex = -1,
                        isInClosedSet = false
                    };
                }
            }
            edgeSearchTouchedStates.Clear();

            int heCount = navMesh.delaunator.trianglesLen;
            if (nodeEdgeRefs.Count < heCount)
            {
                nodeEdgeRefs.Resize(heCount, -1);
            }

            tempDirtyTris.Clear();
            currentDirtyTriMark++;
            if (currentDirtyTriMark <= 0 || currentDirtyTriMark > 2000000000)
            {
                currentDirtyTriMark = 1;
                int mCount = tempDirtyTriMarks.Count;
                for (int i = 0; i < mCount; i++)
                {
                    tempDirtyTriMarks[i] = 0;
                }
            }

            int remCount = navMesh.tiledFixedPointBuilder.lastRemovedTriangles.Count;
            for (int i = 0; i < remCount; i++)
            {
                MarkDirtyTriangleForEdgeUpdate(navMesh.tiledFixedPointBuilder.lastRemovedTriangles[i]);
            }
            int addCount = navMesh.tiledFixedPointBuilder.lastAddedTriangles.Count;
            for (int i = 0; i < addCount; i++)
            {
                MarkDirtyTriangleForEdgeUpdate(navMesh.tiledFixedPointBuilder.lastAddedTriangles[i]);
            }

            int iDirty = 0;
            int maxDirtySteps = navMesh.trianglesWalkability.Count + 64;
            while (iDirty < tempDirtyTris.Count)
            {
                if (iDirty >= maxDirtySteps)
                {
                    Debug.Log("Pathfinding UpdateNodesEdgesIncremental dirty loop limit reached");
                    break;
                }
                int tri = tempDirtyTris[iDirty];
                int e0 = tri * 3;
                for (int k = 0; k < 3; k++)
                {
                    int e = e0 + k;
                    if (e >= 0 && e < nodeEdgeRefs.Count)
                    {
                        int existing = nodeEdgeRefs[e];
                        if (existing != -1)
                        {
                            RemoveEdgeNodeForHalfedge(existing);
                        }
                    }
                }
                iDirty++;
            }

            int triCap = navMesh.trianglesWalkability.Count;
            int dirtyCount = tempDirtyTris.Count;
            for (int i = 0; i < dirtyCount; i++)
            {
                int tri = tempDirtyTris[i];
                if (tri >= 0 && tri < triCap && navMesh.trianglesWalkability[tri] == -1)
                {
                    reusableNodeIndicesInTriangle.Clear();
                    int e0 = tri * 3;
                    for (int k = 0; k < 3; k++)
                    {
                        int e = e0 + k;
                        int opp = navMesh.delaunator.halfedges[e];
                        if (opp >= 0 && navMesh.trianglesWalkability[opp / 3] == -1)
                        {
                            int node = nodeEdgeRefs[e];
                            if (node == -1)
                            {
                                int p = navMesh.delaunator.triangles[e];
                                int q = navMesh.delaunator.triangles[Delaunator.NextHalfedge(e)];
                                Float2 pointP = navMesh.allPoints[p];
                                Float2 pointQ = navMesh.allPoints[q];
                                Float2 center = (pointP + pointQ) * 0.5f;
                                node = AllocateEdgeNodeSlot();
                                nodePositions[node] = center;
                                edgeNodePointA[node] = pointP;
                                edgeNodePointB[node] = pointQ;
                                nodeEdgeRefsInverted[node] = e;
                                nodeHeA[node] = e;
                                nodeHeB[node] = opp;
                                nodeEdgeRefs[e] = node;
                                nodeEdgeRefs[opp] = node;
                            }
                            reusableNodeIndicesInTriangle.Add(node);
                        }
                    }

                    int nodesInTri = reusableNodeIndicesInTriangle.Count;
                    for (int a = 0; a < nodesInTri; a++)
                    {
                        for (int b = a + 1; b < nodesInTri; b++)
                        {
                            int nodeA = reusableNodeIndicesInTriangle[a];
                            int nodeB = reusableNodeIndicesInTriangle[b];
                            AddEdgeNodeNeighbour(nodeA, nodeB);
                            AddEdgeNodeNeighbour(nodeB, nodeA);
                        }
                    }
                }
            }

            hasSyncedNavMesh = true;
            navMesh.pathfindingNeedsSync = false;
            navMesh.pathfindingCanIncrementalSync = false;
            EnsureEdgeSearchBuffers();
        }

        public Path FindPath(Float2 startPos, Float2 targetPos, NavMesh navMesh)
        {
            Path path = FindPathWithoutIterations(startPos, targetPos, navMesh);

            if (!path.success && path.lowestHCostNode < nodesCount)
            {
                int lowestCostNode = path.lowestHCostNode;
                Float2 newTargetPos = nodePositions[lowestCostNode];

                int e = nodeEdgeRefsInverted[lowestCostNode];
                if (e != -1)
                {
                    int p = navMesh.delaunator.triangles[e];
                    int q = navMesh.delaunator.triangles[Delaunator.NextHalfedge(e)];

                    Float2 newTargetPosP = navMesh.FindNearestObstacleHullEdgePointToTarget(p, newTargetPos, targetPos);
                    Float2 newTargetPosQ = navMesh.FindNearestObstacleHullEdgePointToTarget(q, newTargetPos, targetPos);

                    float distanceSqrP = (newTargetPosP - targetPos).LengthSquared();
                    float distanceSqrQ = (newTargetPosQ - targetPos).LengthSquared();

                    if (distanceSqrP < distanceSqrQ)
                    {
                        newTargetPos = newTargetPosP;
                        lowestCostNode = p;
                    }
                    else
                    {
                        newTargetPos = newTargetPosQ;
                        lowestCostNode = q;
                    }
                }

                newTargetPos = navMesh.FindNearestObstacleHullEdgePointToTarget(lowestCostNode, newTargetPos, targetPos);
                if (navMesh.FindWalkableTriangleForPoint(newTargetPos) == -1)
                {
                    Float2 inwardReference = nodePositions[path.lowestHCostNode];
                    Float2 toInward = inwardReference - newTargetPos;
                    float toInwardLength = toInward.Length();
                    if (toInwardLength > 1e-5f)
                    {
                        float nudge = MathUtils.Min(0.05f, toInwardLength * 0.5f);
                        newTargetPos = newTargetPos + toInward * (nudge / toInwardLength);
                    }
                }
                path = FindPathWithoutIterations(startPos, newTargetPos, navMesh);
            }

            return path;
        }

        Path FindPathWithoutIterations(Float2 startPos, Float2 targetPos, NavMesh navMesh)
        {
            if (navMesh.FindWalkableTriangleForPoint(startPos) == -1)
            {
                startPos = navMesh.TryMoveToWalkableArea(startPos).position;
            }
            for (int i = 0; i < 2; i++)
            {
                targetPos = navMesh.TryMoveToWalkableArea(targetPos).position;
            }

            Path path = FindPathToExactTarget(startPos, targetPos, navMesh);
            ClearPathSearch();
            return path;
        }

        Path FindPathToExactTarget(Float2 startPos, Float2 targetPos, NavMesh navMesh)
        {
            int startNode = nodesCount;
            int targetNode = nodesCount + 1;

            int startTriangle = UpdatePositionNodeEdges(startPos, navMesh, startNode);
            int targetTriangle = UpdatePositionNodeEdges(targetPos, navMesh, targetNode);

            bool pathSuccess = false;
            float lowestHCost = float.MaxValue;

            int lowestHCostNode = startNode;

            if (startTriangle != -1 && targetTriangle != -1)
            {
                if (startTriangle == targetTriangle || navMesh.CanPointsBeReachedInStraightLine(startPos, targetPos))
                {
                    openSet.Clear(edgeSearchNodes);
                    closedSet.Clear();

                    return new Path
                    {
                        waypoints = new List<Float2> { targetPos },
                        success = true,
                        lowestHCostNode = lowestHCostNode
                    };
                }

                {
                    EnsureEdgeSearchBuffers();
                    int startState = nodesCount * 2;
                    int targetState = nodesCount * 2 + 1;
                    edgeSearchTouchedStates.Clear();

                    edgeSearchNodes[startState] = new PathfindingNode
                    {
                        gCost = 0.0f,
                        hCost = 0.0f,
                        parent = -1,
                        heapIndex = -1,
                        isInClosedSet = false
                    };
                    edgeSearchEntries[startState] = startPos;
                    edgeSearchEntries[targetState] = targetPos;
                    edgeSearchTouchedStates.Add(startState);
                    openSet.Add(startState, edgeSearchNodes);

                    int maxAstarIterations = (nodesCount * 2 + 2) * 4 + 64;
                    int astarIterations = 0;

                    while (openSet.count > 0)
                    {
                        if (astarIterations >= maxAstarIterations)
                        {
                            Debug.Log("Pathfinding A* loop limit reached");
                            break;
                        }
                        astarIterations++;

                        int curState = openSet.RemoveFirst(edgeSearchNodes);
                        PathfindingNode curNode = edgeSearchNodes[curState];
                        curNode.isInClosedSet = true;
                        edgeSearchNodes[curState] = curNode;

                        if (curState == targetState)
                        {
                            pathSuccess = true;
                            break;
                        }

                        int curEdge = (curState == startState) ? startNode : (curState >> 1);
                        Float2 curEntry = edgeSearchEntries[curState];
                        if (curEdge < nodesCount)
                        {
                            closedSet.Add(curEdge);
                        }

                        int parentEdge = -1;
                        if (curState != startState)
                        {
                            int curParent = edgeSearchNodes[curState].parent;
                            if (curParent >= 0 && curParent != startState)
                            {
                                parentEdge = curParent >> 1;
                            }
                        }

                        int neighboursCount = edgeNodeNeighbourCounts[curEdge];
                        int edgeNeighboursOffset = curEdge * edgeNodeNeighbourStride;

                        for (int i = 0; i < neighboursCount; i++)
                        {
                            int nbEdge = edgeNodeNeighbours[edgeNeighboursOffset + i];
                            if (nbEdge != startNode && nbEdge != parentEdge)
                            {
                                if (nbEdge == targetNode)
                                {
                                    if (!edgeSearchNodes[targetState].isInClosedSet)
                                    {
                                        float newG = edgeSearchNodes[curState].gCost + (targetPos - curEntry).Length();
                                        if (edgeSearchNodes[targetState].heapIndex == -1 ||
                                            newG < edgeSearchNodes[targetState].gCost)
                                        {
                                            PathfindingNode tgtNode = edgeSearchNodes[targetState];
                                            bool wasUnseen = (tgtNode.heapIndex == -1);
                                            if (wasUnseen)
                                            {
                                                edgeSearchTouchedStates.Add(targetState);
                                            }
                                            tgtNode.gCost = newG;
                                            tgtNode.hCost = 0.0f;
                                            tgtNode.parent = curState;
                                            edgeSearchNodes[targetState] = tgtNode;

                                            if (wasUnseen)
                                            {
                                                openSet.Add(targetState, edgeSearchNodes);
                                            }
                                            else
                                            {
                                                openSet.UpdateItem(targetState, edgeSearchNodes);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    Float2 segA = edgeNodePointA[nbEdge];
                                    Float2 segB = edgeNodePointB[nbEdge];
                                    Float2 cand0 = segA;
                                    Float2 cand1 = segB;
                                    if ((targetPos - curEntry).LengthSquared() > 1e-8f)
                                    {
                                        LineSegmentsIntersectionResult intersectionResult = VectorUtils.LineSegmentsIntersection(
                                            curEntry,
                                            targetPos,
                                            segA,
                                            segB);
                                        if (intersectionResult.intersects)
                                        {
                                            float distSqrA = (intersectionResult.intersection - segA).LengthSquared();
                                            float distSqrB = (intersectionResult.intersection - segB).LengthSquared();
                                            if (distSqrA <= distSqrB)
                                            {
                                                cand0 = intersectionResult.intersection;
                                            }
                                            else
                                            {
                                                cand1 = intersectionResult.intersection;
                                            }
                                        }
                                    }

                                    for (int side = 0; side < 2; side++)
                                    {
                                        Float2 cand = (side == 0) ? cand0 : cand1;
                                        int nbState = (nbEdge << 1) | side;
                                        if (!edgeSearchNodes[nbState].isInClosedSet)
                                        {
                                            float stepCost = (cand - curEntry).Length() + 1e-4f;
                                            float newG = edgeSearchNodes[curState].gCost + stepCost;
                                            float newH = (targetPos - cand).Length();
                                            float newF = newG + newH;
                                            float oldF = edgeSearchNodes[nbState].gCost + edgeSearchNodes[nbState].hCost;

                                            if (edgeSearchNodes[nbState].heapIndex == -1 ||
                                                newF < oldF)
                                            {
                                                PathfindingNode nbNode = edgeSearchNodes[nbState];
                                                bool wasUnseen = (nbNode.heapIndex == -1);
                                                if (wasUnseen)
                                                {
                                                    edgeSearchTouchedStates.Add(nbState);
                                                }
                                                nbNode.gCost = newG;
                                                nbNode.hCost = newH;
                                                nbNode.parent = curState;
                                                edgeSearchNodes[nbState] = nbNode;
                                                edgeSearchEntries[nbState] = cand;

                                                if (newH < lowestHCost)
                                                {
                                                    lowestHCost = newH;
                                                    lowestHCostNode = nbEdge;
                                                }

                                                if (wasUnseen)
                                                {
                                                    openSet.Add(nbState, edgeSearchNodes);
                                                }
                                                else
                                                {
                                                    openSet.UpdateItem(nbState, edgeSearchNodes);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            List<Float2> waypoints = new List<Float2>();

            if (pathSuccess)
            {
                reusableWaypointIndices.Clear();
                RetraceEdgeStatePath(
                    waypoints,
                    reusableWaypointIndices,
                    nodesCount * 2,
                    nodesCount * 2 + 1,
                    startNode,
                    targetNode);
                SimplifyPathEdges(waypoints, reusableWaypointIndices, targetTriangle, navMesh);

                waypoints.RemoveAt(waypoints.Count - 1);
                ReversePathInPlace(waypoints);
            }

            return new Path
            {
                waypoints = waypoints,
                success = pathSuccess,
                lowestHCostNode = lowestHCostNode
            };
        }

        public void ClearPathSearch()
        {
            openSet.Clear(edgeSearchNodes);
            int touchedCount = edgeSearchTouchedStates.Count;
            for (int i = 0; i < touchedCount; i++)
            {
                int stateIdx = edgeSearchTouchedStates[i];
                if (stateIdx >= 0 && stateIdx < edgeSearchNodes.Count)
                {
                    edgeSearchNodes[stateIdx] = new PathfindingNode
                    {
                        gCost = 0.0f,
                        hCost = 0.0f,
                        parent = -1,
                        heapIndex = -1,
                        isInClosedSet = false
                    };
                }
            }
            edgeSearchTouchedStates.Clear();
            closedSet.Clear();

            for (int i = nodesCount; i < nodesCount + 2; i++)
            {
                int offset = i * edgeNodeNeighbourStride;
                int currentNodeNeighboursCount = edgeNodeNeighbourCounts[i];
                for (int j = 0; j < currentNodeNeighboursCount; j++)
                {
                    int p = edgeNodeNeighbours[offset + j];
                    if (edgeNodeNeighbourCounts[p] > 0)
                    {
                        edgeNodeNeighbourCounts[p]--;
                    }
                }
                edgeNodeNeighbourCounts[i] = 0;
            }
        }

        public void RetraceEdgeStatePath(
            List<Float2> waypoints,
            List<int> waypointIndices,
            int startState,
            int endState,
            int startNode,
            int targetNode)
        {
            int currentState = endState;
            int statesCount = edgeSearchNodes.Count;
            int maxSteps = statesCount + 1;
            int steps = 0;
            int lastEdgeNode = -1;

            while (currentState != startState)
            {
                if (currentState < 0 || currentState >= statesCount || steps >= maxSteps)
                {
                    Debug.Log("Pathfinding RetraceEdgeStatePath loop limit or invalid parent reached");
                    break;
                }
                steps++;
                int edgeNode = (currentState == endState) ? targetNode : (currentState >> 1);
                if (edgeNode != lastEdgeNode)
                {
                    waypoints.Add(nodePositions[edgeNode]);
                    waypointIndices.Add(edgeNode);
                    lastEdgeNode = edgeNode;
                }
                currentState = edgeSearchNodes[currentState].parent;
            }

            waypoints.Add(nodePositions[startNode]);
            waypointIndices.Add(startNode);
        }

        void SimplifyPathEdges(
            List<Float2> waypoints,
            List<int> waypointIndices,
            int targetTriangle,
            NavMesh navMesh)
        {
            int waypointIndicesCount = waypointIndices.Count;
            if (waypointIndicesCount < 3)
            {
                return;
            }

            reusableLeftPortals.Resize(waypointIndicesCount);
            reusableRightPortals.Resize(waypointIndicesCount);

            reusableLeftPortals[0] = -1;
            reusableRightPortals[0] = -1;

            reusableLeftPortals[waypointIndicesCount - 1] = -1;
            reusableRightPortals[waypointIndicesCount - 1] = -1;

            int currentTriangle = targetTriangle;

            for (int i = 0; i < waypointIndicesCount - 2; i++)
            {
                int previousWaypointIndex = waypointIndices[i];
                int currentWaypointIndex = waypointIndices[i + 1];
                int nextWaypointIndex = waypointIndices[i + 2];

                int edgeIndex = nodeEdgeRefsInverted[currentWaypointIndex];
                int oppositeIndex = navMesh.delaunator.halfedges[edgeIndex];
                int triEdge = Delaunator.TriangleOfEdge(edgeIndex);
                int triOpp = oppositeIndex >= 0 ? Delaunator.TriangleOfEdge(oppositeIndex) : -1;

                int exitHalfedge = -1;
                if (triEdge == currentTriangle)
                {
                    exitHalfedge = edgeIndex;
                }
                else if (triOpp == currentTriangle)
                {
                    exitHalfedge = oppositeIndex;
                }

                if (exitHalfedge != -1)
                {
                    int nextHalf = Delaunator.NextHalfedge(exitHalfedge);
                    int thirdHalf = Delaunator.NextHalfedge(nextHalf);
                    int p = navMesh.delaunator.triangles[exitHalfedge];
                    int q = navMesh.delaunator.triangles[nextHalf];
                    int third = navMesh.delaunator.triangles[thirdHalf];

                    Float2 pointP = navMesh.allPoints[p];
                    Float2 pointQ = navMesh.allPoints[q];
                    Float2 pointThird = navMesh.allPoints[third];

                    if ((pointP - pointThird).Cross(pointQ - pointThird) > 0.0f)
                    {
                        reusableLeftPortals[i + 1] = p;
                        reusableRightPortals[i + 1] = q;
                    }
                    else
                    {
                        reusableLeftPortals[i + 1] = q;
                        reusableRightPortals[i + 1] = p;
                    }

                    int nextOppositeHalf = navMesh.delaunator.halfedges[exitHalfedge];
                    currentTriangle = nextOppositeHalf >= 0 ? Delaunator.TriangleOfEdge(nextOppositeHalf) : -1;
                }
                else
                {
                    Float2 pathDirectionA = (nodePositions[currentWaypointIndex] - nodePositions[previousWaypointIndex]).Normalized();
                    Float2 pathDirectionB = (nodePositions[nextWaypointIndex] - nodePositions[currentWaypointIndex]).Normalized();

                    Float2 pathDirection = (pathDirectionA + pathDirectionB) * 0.5f;

                    int p = navMesh.delaunator.triangles[edgeIndex];
                    int q = navMesh.delaunator.triangles[Delaunator.NextHalfedge(edgeIndex)];

                    Float2 perpendicularDirection = navMesh.allPoints[p] - nodePositions[currentWaypointIndex];

                    if (pathDirection.Cross(perpendicularDirection) < 0.0f)
                    {
                        reusableLeftPortals[i + 1] = p;
                        reusableRightPortals[i + 1] = q;
                    }
                    else
                    {
                        reusableLeftPortals[i + 1] = q;
                        reusableRightPortals[i + 1] = p;
                    }

                    currentTriangle = -1;
                }
            }

            reusableSimplifiedWaypoints.Clear();

            SimplifyPathEdgesInner(
                waypoints,
                reusableLeftPortals,
                reusableRightPortals,
                navMesh,
                reusableSimplifiedWaypoints);

            waypoints.Clear();
            int simplifiedWaypointsCount = reusableSimplifiedWaypoints.Count;
            for (int i = 0; i < simplifiedWaypointsCount; i++)
            {
                waypoints.Add(reusableSimplifiedWaypoints[i]);
            }
        }

        void SimplifyPathEdgesInner(
            List<Float2> waypoints,
            List<int> leftPortalsEdgeIndices,
            List<int> rightPortalsEdgeIndices,
            NavMesh navMesh,
            List<Float2> simplifiedWaypoints)
        {
            int totalPoints = waypoints.Count;
            Float2 apexPosition = waypoints[0];

            simplifiedWaypoints.Add(apexPosition);

            int apexIndex = 0;
            int leftIndex = 0;
            int rightIndex = 0;

            int apexCornerIndex = -1;
            int lastAddedCornerIndex = -1;

            for (int i = 1; i < totalPoints; i++)
            {
                bool apexUpdated = false;
                int currentLeftCornerIndex = leftPortalsEdgeIndices[i];
                int currentRightCornerIndex = rightPortalsEdgeIndices[i];

                int activeLeftCornerIndex = leftPortalsEdgeIndices[leftIndex];
                int activeRightCornerIndex = rightPortalsEdgeIndices[rightIndex];

                Float2 currentRightPosition;
                GetPortalPosition(i, currentRightCornerIndex, waypoints, navMesh, out currentRightPosition);

                Float2 activeRightPosition;
                GetPortalPosition(rightIndex, activeRightCornerIndex, waypoints, navMesh, out activeRightPosition);

                bool isRightTightening = (rightIndex == apexIndex) ||
                                         (Orient2D(apexPosition, activeRightPosition, currentRightPosition) <= 0.0f);

                if (isRightTightening)
                {
                    bool sameAsLeft = (currentRightCornerIndex != -1 && currentRightCornerIndex == activeLeftCornerIndex);
                    bool sameAsApex = (currentRightCornerIndex != -1 && apexCornerIndex != -1 && currentRightCornerIndex == apexCornerIndex);

                    Float2 activeLeftPosition;
                    GetPortalPosition(leftIndex, activeLeftCornerIndex, waypoints, navMesh, out activeLeftPosition);

                    if (rightIndex == apexIndex || sameAsLeft || sameAsApex ||
                        Orient2D(apexPosition, activeLeftPosition, currentRightPosition) >= 0.0f)
                    {
                        rightIndex = i;
                    }
                    else
                    {
                        int leftCornerIndex = activeLeftCornerIndex;

                        if (leftCornerIndex < 0 || leftCornerIndex != lastAddedCornerIndex)
                        {
                            simplifiedWaypoints.Add(activeLeftPosition);
                            lastAddedCornerIndex = leftCornerIndex;
                        }

                        apexPosition = activeLeftPosition;
                        apexIndex = leftIndex;
                        apexCornerIndex = leftCornerIndex;

                        leftIndex = apexIndex;
                        rightIndex = apexIndex;

                        i = apexIndex;
                        apexUpdated = true;
                    }
                }

                if (!apexUpdated)
                {
                    Float2 currentLeftPosition;
                    GetPortalPosition(i, currentLeftCornerIndex, waypoints, navMesh, out currentLeftPosition);

                    Float2 activeLeftPositionCurrent;
                    GetPortalPosition(leftIndex, activeLeftCornerIndex, waypoints, navMesh, out activeLeftPositionCurrent);

                    bool isLeftTightening = (leftIndex == apexIndex) ||
                                            (Orient2D(apexPosition, activeLeftPositionCurrent, currentLeftPosition) >= 0.0f);

                    if (isLeftTightening)
                    {
                        bool sameAsRight = (currentLeftCornerIndex != -1 && currentLeftCornerIndex == activeRightCornerIndex);
                        bool sameAsApex = (currentLeftCornerIndex != -1 && apexCornerIndex != -1 && currentLeftCornerIndex == apexCornerIndex);

                        Float2 activeRightPositionCurrent;
                        GetPortalPosition(rightIndex, activeRightCornerIndex, waypoints, navMesh, out activeRightPositionCurrent);

                        if (leftIndex == apexIndex || sameAsRight || sameAsApex ||
                            Orient2D(apexPosition, activeRightPositionCurrent, currentLeftPosition) <= 0.0f)
                        {
                            leftIndex = i;
                        }
                        else
                        {
                            int rightCornerIndex = activeRightCornerIndex;

                            if (rightCornerIndex < 0 || rightCornerIndex != lastAddedCornerIndex)
                            {
                                simplifiedWaypoints.Add(activeRightPositionCurrent);
                                lastAddedCornerIndex = rightCornerIndex;
                            }

                            apexPosition = activeRightPositionCurrent;
                            apexIndex = rightIndex;
                            apexCornerIndex = rightCornerIndex;

                            leftIndex = apexIndex;
                            rightIndex = apexIndex;

                            i = apexIndex;
                        }
                    }
                }
            }

            if (apexIndex < totalPoints - 1)
            {
                simplifiedWaypoints.Add(waypoints[totalPoints - 1]);
            }
        }

        void GetPortalPosition(
            int index,
            int cornerIndex,
            List<Float2> waypoints,
            NavMesh navMesh,
            out Float2 position)
        {
            position = cornerIndex >= 0 ? navMesh.allPoints[cornerIndex] : waypoints[index];
        }

        float Orient2D(Float2 a, Float2 b, Float2 c)
        {
            Float2 ba = b - a;
            Float2 ca = c - a;
            return ba.Cross(ca);
        }

        void ReversePathInPlace(List<Float2> waypoints)
        {
            int left = 0;
            int right = waypoints.Count - 1;
            while (left < right)
            {
                Float2 temp = waypoints[left];
                waypoints[left] = waypoints[right];
                waypoints[right] = temp;
                left++;
                right--;
            }
        }

        public int UpdatePositionNodeEdges(Float2 position, NavMesh navMesh, int nodeIndex)
        {
            int triangle = navMesh.FindWalkableTriangleForPoint(position);

            if (triangle != -1 && navMesh.trianglesWalkability[triangle] != -1)
            {
                triangle = -1;
            }

            PathfindingNode node = new PathfindingNode
            {
                gCost = 0,
                hCost = 0,
                parent = -1,
                heapIndex = -1,
                isInClosedSet = false
            };

            nodes[nodeIndex] = node;
            nodePositions[nodeIndex] = position;
            edgeNodeNeighbourCounts[nodeIndex] = 0;

            if (triangle != -1)
            {
                for (int i = 0; i < 3; i++)
                {
                    int e = 3 * triangle + i;
                    int opposite = navMesh.delaunator.halfedges[e];

                    if (opposite != -1)
                    {
                        if (navMesh.trianglesWalkability[Delaunator.TriangleOfEdge(e)] == -1 &&
                            navMesh.trianglesWalkability[Delaunator.TriangleOfEdge(opposite)] == -1)
                        {
                            int edgeNode = nodeEdgeRefs[e];
                            AddEdgeNodeNeighbour(nodeIndex, edgeNode);
                            AddEdgeNodeNeighbour(edgeNode, nodeIndex);
                        }
                    }
                }
            }

            return triangle;
        }

        public float GetDistance(int nodeA, int nodeB)
        {
            Float2 centerA = nodePositions[nodeA];
            Float2 centerB = nodePositions[nodeB];

            return (centerA - centerB).Length();
        }
    }
}
