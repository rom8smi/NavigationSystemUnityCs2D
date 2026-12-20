using System.Collections.Generic;
using System.Globalization;

namespace Rts
{
    public static class DebugCorrectnessNavMesh
    {
        public static void ReconstructConstraintEdges(
            NavMesh navMesh,
            List<Obstacle> obstacles,
            List<ConstraintEdge> outConstraintEdges,
            List<List<int>> outObstacleIntersections)
        {
            outConstraintEdges.Clear();
            outObstacleIntersections.Clear();

            LegacyNavMeshBuilder scratchBuilder = new LegacyNavMeshBuilder();
            List<Obstacle> obstaclesCopy = new List<Obstacle>();
            NavigationFileExport.DeepCopyObstacles(obstacles, obstaclesCopy);
            List<Float2> scratchPoints = new List<Float2>();
            int scratchWorldBoundCorners = 0;
            scratchBuilder.BuildArrangement(
                obstaclesCopy,
                navMesh.worldBounds,
                scratchPoints,
                outConstraintEdges,
                outObstacleIntersections,
                out scratchWorldBoundCorners);
        }

        public static int CountFailedConstrainedEdges(
            NavMesh navMesh,
            List<Obstacle> obstacles)
        {
            if (navMesh.builderMode == NavMeshBuilderMode.FIXED_POINT_GRID ||
                navMesh.builderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
            {
                navMesh.EnsureLegacyDerivedArrays();
                return ConstrainautorEdgeValidator.EdgesConstrainedTest(
                    "edges_constrained_test",
                    navMesh.delaunator,
                    navMesh.lastConstraintEdges);
            }

            List<ConstraintEdge> constraintEdges = new List<ConstraintEdge>();
            List<List<int>> obstacleIntersections = new List<List<int>>();
            ReconstructConstraintEdges(navMesh, obstacles, constraintEdges, obstacleIntersections);
            return ConstrainautorEdgeValidator.EdgesConstrainedTest(
                "edges_constrained_test",
                navMesh.delaunator,
                constraintEdges);
        }

        public static int CountFailedConstrainedEdgesForIncrementalBuilds(
            NavMesh finalNavMesh,
            List<Obstacle> obstacles,
            AABB bounds,
            int buildsDelta)
        {
            int finalFailed = CountFailedConstrainedEdges(finalNavMesh, obstacles);
            int obstaclesCount = obstacles.Count;
            int finalRepeatCount = 1;
            if (buildsDelta > obstaclesCount && obstaclesCount > 0)
            {
                finalRepeatCount = 1 + (buildsDelta - obstaclesCount);
            }
            int totalFailed = finalFailed * finalRepeatCount;

            if (buildsDelta > 1 && obstaclesCount > 1)
            {
                int startPrefix = MathUtils.Max(1, obstaclesCount - (buildsDelta - 1));
                for (int k = startPrefix; k < obstaclesCount; k++)
                {
                    List<Obstacle> prefixObstacles = new List<Obstacle>(k);
                    for (int i = 0; i < k; i++)
                    {
                        prefixObstacles.Add(obstacles[i]);
                    }
                    NavMesh scratch = new NavMesh();
                    scratch.builderMode = finalNavMesh.builderMode;
                    scratch.Create(prefixObstacles, bounds, "parity_prefix");
                    totalFailed += CountFailedConstrainedEdges(scratch, prefixObstacles);
                }
            }
            return totalFailed;
        }

        public static bool IsPointStrictlyInsideObstacle(
            Float2 point,
            List<Float2> corners,
            float boundaryEpsilon)
        {
            int cornersCount = corners.Count;
            if (cornersCount < 3)
            {
                return false;
            }

            if (!VectorUtils.IsPointInPolygon(point, corners))
            {
                return false;
            }

            float epsSqr = boundaryEpsilon * boundaryEpsilon;
            int prev = cornersCount - 1;
            for (int i = 0; i < cornersCount; i++)
            {
                Float2 nearest = VectorUtils.FindNearestPointOnLineSegment(corners[prev], corners[i], point);
                if ((nearest - point).LengthSquared() <= epsSqr)
                {
                    return false;
                }
                prev = i;
            }

            return true;
        }

        public static bool IsPointGroundTruthWalkable(
            Float2 point,
            List<Obstacle> obstacles,
            List<AABB> obstacleAabbs,
            float boundaryEpsilon,
            out bool outNearBoundary)
        {
            outNearBoundary = false;
            float epsSqr = boundaryEpsilon * boundaryEpsilon;
            bool insideAnyObstacle = false;
            bool insideWalkableObstacle = false;

            int obstaclesCount = obstacles.Count;
            for (int i = 0; i < obstaclesCount; i++)
            {
                if (obstacles[i].isWalkabilityEnabled &&
                    point.x >= obstacleAabbs[i].minX - boundaryEpsilon &&
                    point.x <= obstacleAabbs[i].maxX + boundaryEpsilon &&
                    point.y >= obstacleAabbs[i].minY - boundaryEpsilon &&
                    point.y <= obstacleAabbs[i].maxY + boundaryEpsilon)
                {
                    int cornersCount = obstacles[i].obstacleCorners.Count;
                    if (cornersCount >= 3)
                    {
                        int prev = cornersCount - 1;
                        for (int c = 0; c < cornersCount; c++)
                        {
                            Float2 nearest = VectorUtils.FindNearestPointOnLineSegment(
                                obstacles[i].obstacleCorners[prev],
                                obstacles[i].obstacleCorners[c],
                                point);
                            if ((nearest - point).LengthSquared() <= epsSqr)
                            {
                                outNearBoundary = true;
                            }
                            prev = c;
                        }

                        if (VectorUtils.IsPointInPolygonWithAabb(
                                point,
                                obstacles[i].obstacleCorners,
                                obstacleAabbs[i].minX,
                                obstacleAabbs[i].maxX,
                                obstacleAabbs[i].minY,
                                obstacleAabbs[i].maxY))
                        {
                            insideAnyObstacle = true;
                            if (obstacles[i].isWalkable)
                            {
                                insideWalkableObstacle = true;
                            }
                        }
                    }
                }
            }

            if (!insideAnyObstacle)
            {
                return true;
            }

            return insideWalkableObstacle;
        }

        public static void SortPointIndicesByX(List<int> indices, List<Float2> points)
        {
            int count = indices.Count;
            if (count <= 1)
            {
                return;
            }

            List<int> scratch = new List<int>(count);
            scratch.Resize(count);

            for (int width = 1; width < count; width = width * 2)
            {
                for (int left = 0; left < count; left += 2 * width)
                {
                    int mid = MathUtils.Min(left + width, count);
                    int right = MathUtils.Min(left + 2 * width, count);
                    int i = left;
                    int j = mid;
                    int k = left;

                    while (k < right)
                    {
                        if (i < mid && (j >= right || points[indices[i]].x <= points[indices[j]].x))
                        {
                            scratch[k] = indices[i];
                            i++;
                        }
                        else
                        {
                            scratch[k] = indices[j];
                            j++;
                        }
                        k++;
                    }
                }

                for (int idx = 0; idx < count; idx++)
                {
                    indices[idx] = scratch[idx];
                }
            }
        }

        public static void Analyze(
            NavMesh navMesh,
            List<Obstacle> obstacles,
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            CorrectnessConfig config,
            string sceneName,
            int step,
            bool accumulateAcrossBuilds,
            ref CorrectnessNavMeshReport report,
            List<CorrectnessAnomaly> anomalies)
        {
            if (!accumulateAcrossBuilds)
            {
                report = new CorrectnessNavMeshReport();
            }
            else
            {
                report.triangleComponentIds.Clear();
            }

            navMesh.EnsureLegacyDerivedArrays();
            report.navMeshBuildsAnalyzed++;
            report.allPointsCount = navMesh.GetActivePointsCount();
            report.allTrianglesCount = navMesh.GetActiveTrianglesCount();
            report.walkableTrianglesCount = navMesh.GetActiveWalkableTrianglesCount();
            report.unwalkableTrianglesCount = navMesh.unwalkableTriangles.Count;
            report.obstaclesCount = obstacles.Count;

            List<ConstraintEdge> constraintEdges = new List<ConstraintEdge>();
            List<List<int>> reconstructedIntersections = new List<List<int>>();
            if (navMesh.builderMode == NavMeshBuilderMode.FIXED_POINT_GRID ||
                navMesh.builderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
            {
                int edgesCopyCount = navMesh.lastConstraintEdges.Count;
                for (int i = 0; i < edgesCopyCount; i++)
                {
                    constraintEdges.Add(navMesh.lastConstraintEdges[i]);
                }
            }
            else
            {
                ReconstructConstraintEdges(navMesh, obstacles, constraintEdges, reconstructedIntersections);
            }

            int failedConstrained = ConstrainautorEdgeValidator.EdgesConstrainedTest(
                "edges_constrained_test",
                navMesh.delaunator,
                constraintEdges);
            report.failedConstrainedEdgesCount = failedConstrained;
            report.totalFailedConstrainedEdgesAcrossBuilds += failedConstrained;

            int delaunatorPointsCount = navMesh.delaunator.coords.Count / 2;
            if (failedConstrained > 0)
            {
                List<List<int>> connections = new List<List<int>>(delaunatorPointsCount);
                for (int i = 0; i < delaunatorPointsCount; i++)
                {
                    connections.Add(new List<int>());
                }
                int halfedgesCount = navMesh.delaunator.triangles.Count;
                for (int e = 0; e < halfedgesCount; e++)
                {
                    int nextE = Delaunator.NextHalfedge(e);
                    int p = navMesh.delaunator.triangles[e];
                    int q = navMesh.delaunator.triangles[nextE];
                    if (p >= 0 && q >= 0 && p < delaunatorPointsCount && q < delaunatorPointsCount)
                    {
                        connections[p].Add(q);
                        connections[q].Add(p);
                    }
                }

                int constraintEdgesTotal = constraintEdges.Count;
                int loggedEdges = 0;
                for (int i = 0; i < constraintEdgesTotal; i++)
                {
                    int p = constraintEdges[i].p;
                    int q = constraintEdges[i].q;
                    bool found = false;
                    if (p >= 0 && p < delaunatorPointsCount && q >= 0 && q < delaunatorPointsCount)
                    {
                        int connCount = connections[p].Count;
                        for (int j = 0; j < connCount; j++)
                        {
                            if (connections[p][j] == q)
                            {
                                found = true;
                                break;
                            }
                        }
                        if (!found && loggedEdges < config.maxAnomaliesPerCategory)
                        {
                            loggedEdges++;
                            Float2 a = navMesh.allPoints[p];
                            Float2 b = navMesh.allPoints[q];
                            CorrectnessAnomaly anomaly = new CorrectnessAnomaly();
                            anomaly.category = "missing_constrained_edge";
                            anomaly.sceneName = sceneName;
                            anomaly.step = step;
                            anomaly.severity = (a - b).Length();
                            anomaly.detail = "edge=(" + p.ToString(CultureInfo.InvariantCulture) + "," + q.ToString(CultureInfo.InvariantCulture) +
                                             ") p=(" + a.x.ToString(CultureInfo.InvariantCulture) + "," + a.y.ToString(CultureInfo.InvariantCulture) +
                                             ") q=(" + b.x.ToString(CultureInfo.InvariantCulture) + "," + b.y.ToString(CultureInfo.InvariantCulture) +
                                             ") total_missing=" + failedConstrained.ToString(CultureInfo.InvariantCulture);
                            anomalies.Add(anomaly);
                        }
                    }
                }
            }

            // Duplicate vertices check via sorted x-coordinate sweep
            int pointsCount = navMesh.allPoints.Count;
            bool filterActiveVertices =
                navMesh.useHalfedgeHullStorage &&
                navMesh.builderMode == NavMeshBuilderMode.TILED_FIXED_POINT &&
                navMesh.tiledFixedPointBuilder.slottedMeshValid;
            int duplicateVertices = 0;
            if (pointsCount > 1)
            {
                List<int> sortedPointIndices = new List<int>(pointsCount);
                for (int i = 0; i < pointsCount; i++)
                {
                    if (!filterActiveVertices || navMesh.tiledFixedPointBuilder.vertexIsActive[i] != 0)
                    {
                        sortedPointIndices.Add(i);
                    }
                }
                int activeIndicesCount = sortedPointIndices.Count;
                SortPointIndicesByX(sortedPointIndices, navMesh.allPoints);

                float eps = config.duplicateVertexEpsilon;
                float epsSqr = eps * eps;
                for (int i = 0; i < activeIndicesCount; i++)
                {
                    int idxA = sortedPointIndices[i];
                    Float2 pa = navMesh.allPoints[idxA];
                    for (int j = i + 1; j < activeIndicesCount; j++)
                    {
                        int idxB = sortedPointIndices[j];
                        Float2 pb = navMesh.allPoints[idxB];
                        if (pb.x - pa.x > eps)
                        {
                            break;
                        }
                        if ((pb - pa).LengthSquared() <= epsSqr)
                        {
                            duplicateVertices++;
                        }
                    }
                }
            }
            report.duplicateVerticesCount = duplicateVertices;

            // Triangle quality: degenerate & sliver check
            int trianglesCount = navMesh.trianglesWalkability.Count;
            int degenerateTriangles = 0;
            int sliverTriangles = 0;
            float minAngleDeg = 180.0f;
            float radToDeg = 180.0f / MathUtils.PI;

            for (int t = 0; t < trianglesCount; t++)
            {
                if (navMesh.trianglesWalkability[t] != -2)
                {
                    int e0 = 3 * t;
                    Float2 p0 = navMesh.allPoints[navMesh.delaunator.triangles[e0]];
                    Float2 p1 = navMesh.allPoints[navMesh.delaunator.triangles[e0 + 1]];
                    Float2 p2 = navMesh.allPoints[navMesh.delaunator.triangles[e0 + 2]];

                    Float2 d01 = p1 - p0;
                    Float2 d02 = p2 - p0;
                    Float2 d12 = p2 - p1;
                    float twiceArea = MathUtils.Abs(d01.Cross(d02));
                    float area = 0.5f * twiceArea;

                    if (area <= config.degenerateAreaEpsilon)
                    {
                        degenerateTriangles++;
                        if (navMesh.trianglesWalkability[t] == -1)
                        {
                            sliverTriangles++;
                            minAngleDeg = 0.0f;
                        }
                    }
                    else if (navMesh.trianglesWalkability[t] == -1)
                    {
                        Float2 eA = p1 - p0;
                        Float2 eB = p2 - p0;
                        float a0 = MathUtils.Atan2(MathUtils.Abs(eA.Cross(eB)), Float2.Dot(eA, eB)) * radToDeg;

                        Float2 eC = p0 - p1;
                        Float2 eD = d12;
                        float a1 = MathUtils.Atan2(MathUtils.Abs(eC.Cross(eD)), Float2.Dot(eC, eD)) * radToDeg;

                        Float2 eE = p0 - p2;
                        Float2 eF = p1 - p2;
                        float a2 = MathUtils.Atan2(MathUtils.Abs(eE.Cross(eF)), Float2.Dot(eE, eF)) * radToDeg;

                        float triMin = MathUtils.Min(a0, MathUtils.Min(a1, a2));
                        if (triMin < minAngleDeg)
                        {
                            minAngleDeg = triMin;
                        }
                        if (triMin < config.sliverMinAngleDegrees)
                        {
                            sliverTriangles++;
                        }
                    }
                }
            }
            report.degenerateTrianglesCount = degenerateTriangles;
            report.sliverTrianglesCount = sliverTriangles;
            report.minTriangleAngleDegrees = minAngleDeg;

            // Precompute obstacle AABBs once for overlap, interior edge, and walkability queries
            int obstaclesCount = obstacles.Count;
            List<AABB> obstacleAabbs = new List<AABB>(obstaclesCount);
            obstacleAabbs.Resize(obstaclesCount);
            for (int i = 0; i < obstaclesCount; i++)
            {
                int cCount = obstacles[i].obstacleCorners.Count;
                if (cCount > 0)
                {
                    float minX = obstacles[i].obstacleCorners[0].x;
                    float maxX = minX;
                    float minY = obstacles[i].obstacleCorners[0].y;
                    float maxY = minY;
                    for (int c = 1; c < cCount; c++)
                    {
                        Float2 pt = obstacles[i].obstacleCorners[c];
                        minX = MathUtils.Min(minX, pt.x);
                        maxX = MathUtils.Max(maxX, pt.x);
                        minY = MathUtils.Min(minY, pt.y);
                        maxY = MathUtils.Max(maxY, pt.y);
                    }
                    obstacleAabbs[i] = new AABB { minX = minX, maxX = maxX, minY = minY, maxY = maxY };
                }
                else
                {
                    obstacleAabbs[i] = new AABB { minX = 0.0f, maxX = -1.0f, minY = 0.0f, maxY = -1.0f };
                }
            }

            // Overlapping obstacle pairs (unordered i < j)
            int overlappingPairs = 0;
            if (obstaclesCount > 1)
            {
                List<byte> pairMarked = new List<byte>(obstaclesCount * obstaclesCount);
                pairMarked.Resize(obstaclesCount * obstaclesCount, (byte)0);

                int interCount = reconstructedIntersections.Count;
                for (int i = 0; i < interCount; i++)
                {
                    int listCount = reconstructedIntersections[i].Count;
                    for (int k = 0; k < listCount; k++)
                    {
                        int j = reconstructedIntersections[i][k];
                        if (j >= 0 && j < obstaclesCount && i != j)
                        {
                            int a = i < j ? i : j;
                            int b = i < j ? j : i;
                            int key = a * obstaclesCount + b;
                            if (pairMarked[key] == 0)
                            {
                                pairMarked[key] = 1;
                                overlappingPairs++;
                            }
                        }
                    }
                }

                // Containment check (one obstacle strictly inside another without edge intersection)
                for (int i = 0; i < obstaclesCount; i++)
                {
                    if (obstacles[i].obstacleCorners.Count >= 3)
                    {
                        for (int j = i + 1; j < obstaclesCount; j++)
                        {
                            int key = i * obstaclesCount + j;
                            if (pairMarked[key] == 0 && obstacles[j].obstacleCorners.Count >= 3)
                            {
                                if (obstacleAabbs[i].maxX >= obstacleAabbs[j].minX &&
                                    obstacleAabbs[i].minX <= obstacleAabbs[j].maxX &&
                                    obstacleAabbs[i].maxY >= obstacleAabbs[j].minY &&
                                    obstacleAabbs[i].minY <= obstacleAabbs[j].maxY)
                                {
                                    bool contains = VectorUtils.IsPointInPolygon(obstacles[i].obstacleCorners[0], obstacles[j].obstacleCorners) ||
                                                    VectorUtils.IsPointInPolygon(obstacles[j].obstacleCorners[0], obstacles[i].obstacleCorners);
                                    if (contains)
                                    {
                                        pairMarked[key] = 1;
                                        overlappingPairs++;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            report.overlappingObstaclePairsCount = overlappingPairs;

            // Interior constrained edges inside unwalkable obstacles (un-unioned overlap artifact)
            int interiorObstacleEdges = 0;
            int constraintEdgesCount = constraintEdges.Count;
            for (int i = 0; i < constraintEdgesCount; i++)
            {
                int p = constraintEdges[i].p;
                int q = constraintEdges[i].q;
                if (p >= 0 && p < pointsCount && q >= 0 && q < pointsCount)
                {
                    Float2 mid = (navMesh.allPoints[p] + navMesh.allPoints[q]) * 0.5f;
                    bool insideWalkableBridge = false;
                    for (int o = 0; o < obstaclesCount; o++)
                    {
                        if (obstacles[o].isWalkabilityEnabled &&
                            obstacles[o].isWalkable &&
                            obstacles[o].obstacleCorners.Count >= 3 &&
                            mid.x >= obstacleAabbs[o].minX &&
                            mid.x <= obstacleAabbs[o].maxX &&
                            mid.y >= obstacleAabbs[o].minY &&
                            mid.y <= obstacleAabbs[o].maxY)
                        {
                            if (VectorUtils.IsPointInPolygonWithAabb(
                                    mid,
                                    obstacles[o].obstacleCorners,
                                    obstacleAabbs[o].minX,
                                    obstacleAabbs[o].maxX,
                                    obstacleAabbs[o].minY,
                                    obstacleAabbs[o].maxY))
                            {
                                insideWalkableBridge = true;
                                break;
                            }
                        }
                    }
                    if (!insideWalkableBridge)
                    {
                        for (int o = 0; o < obstaclesCount; o++)
                        {
                            if (obstacles[o].isWalkabilityEnabled &&
                                !obstacles[o].isWalkable &&
                                mid.x >= obstacleAabbs[o].minX &&
                                mid.x <= obstacleAabbs[o].maxX &&
                                mid.y >= obstacleAabbs[o].minY &&
                                mid.y <= obstacleAabbs[o].maxY &&
                                IsPointStrictlyInsideObstacle(mid, obstacles[o].obstacleCorners, 1e-3f))
                            {
                                interiorObstacleEdges++;
                                break;
                            }
                        }
                    }
                }
            }
            report.interiorObstacleEdgesCount = interiorObstacleEdges;

            // Centroid walkability verification vs ground-truth obstacle geometry
            int centroidMismatches = 0;
            for (int t = 0; t < trianglesCount; t++)
            {
                if (navMesh.trianglesWalkability[t] != -2)
                {
                    Float2 centroid = navMesh.allTriangleCentroids[t];
                    bool nearBoundary = false;
                    bool gtWalkable = navMesh.worldBounds.IsInside(centroid) &&
                                      IsPointGroundTruthWalkable(centroid, obstacles, obstacleAabbs, 1e-4f, out nearBoundary);
                    bool navWalkable = (navMesh.trianglesWalkability[t] == -1);
                    if (!nearBoundary && gtWalkable != navWalkable)
                    {
                        centroidMismatches++;
                        if (centroidMismatches <= config.maxAnomaliesPerCategory)
                        {
                            CorrectnessAnomaly anomaly = new CorrectnessAnomaly();
                            anomaly.category = "walkability_mismatch";
                            anomaly.sceneName = sceneName;
                            anomaly.step = step;
                            anomaly.severity = 1.0f;
                            anomaly.detail = "triangle=" + t.ToString(CultureInfo.InvariantCulture) +
                                             " centroid=(" + centroid.x.ToString(CultureInfo.InvariantCulture) + "," + centroid.y.ToString(CultureInfo.InvariantCulture) +
                                             ") nav_walkable=" + (navWalkable ? "1" : "0") +
                                             " ground_truth_walkable=" + (gtWalkable ? "1" : "0");
                            anomalies.Add(anomaly);
                        }
                    }
                }
            }
            report.centroidWalkabilityMismatchesCount = centroidMismatches;

            // Hull boundary consistency across allEdges
            int hullMismatches = 0;
            int allEdgesCount = navMesh.allEdges.Count;
            int hullRefsCount = navMesh.hullEdgeTriangulationEdgeToObstacleIndices.Count;
            for (int i = 0; i < allEdgesCount; i++)
            {
                int e = navMesh.allEdges[i].index;
                if (e >= 0 && e < hullRefsCount)
                {
                    int opposite = navMesh.delaunator.halfedges[e];
                    bool expectedHull = false;
                    if (opposite >= 0)
                    {
                        int t0 = Delaunator.TriangleOfEdge(e);
                        int t1 = Delaunator.TriangleOfEdge(opposite);
                        bool w0 = (navMesh.trianglesWalkability[t0] == -1);
                        bool w1 = (navMesh.trianglesWalkability[t1] == -1);
                        bool o0 = (navMesh.trianglesWalkability[t0] >= 0);
                        bool o1 = (navMesh.trianglesWalkability[t1] >= 0);
                        expectedHull = (w0 && o1) || (w1 && o0);
                    }
                    bool recordedHull = (navMesh.hullEdgeTriangulationEdgeToObstacleIndices[e] != -1);
                    if (navMesh.useHalfedgeHullStorage && !recordedHull && opposite >= 0 && opposite < hullRefsCount)
                    {
                        recordedHull = (navMesh.hullEdgeTriangulationEdgeToObstacleIndices[opposite] != -1);
                    }
                    if (expectedHull != recordedHull)
                    {
                        hullMismatches++;
                    }
                }
            }
            report.hullBoundaryMismatchesCount = hullMismatches;

            // Connected components & enclosed walkable pockets (BFS over walkable triangles)
            report.triangleComponentIds.Resize(trianglesCount, -1);
            List<float> componentAreas = new List<float>();
            List<int> componentTriangleCounts = new List<int>();
            List<bool> componentTouchesBounds = new List<bool>();
            List<Float2> componentSamplePoints = new List<Float2>();
            List<int> bfsQueue = new List<int>();
            float boundEps = 0.05f;
            float totalWalkableArea = 0.0f;

            Float2[] pts = new Float2[3];
            for (int t = 0; t < trianglesCount; t++)
            {
                if (navMesh.trianglesWalkability[t] == -1 && report.triangleComponentIds[t] == -1)
                {
                    int compId = componentAreas.Count;
                    float compArea = 0.0f;
                    int compTris = 0;
                    bool touchesBounds = false;
                    Float2 samplePoint = navMesh.allTriangleCentroids[t];

                    report.triangleComponentIds[t] = compId;
                    bfsQueue.Clear();
                    bfsQueue.Add(t);
                    int qHead = 0;
                    int queueCount = bfsQueue.Count;
                    int maxBfsSteps = navMesh.trianglesWalkability.Count + 1;

                    while (qHead < queueCount)
                    {
                        if (qHead >= maxBfsSteps)
                        {
                            Debug.Log("DebugCorrectnessNavMesh BFS loop limit reached");
                            break;
                        }
                        int cur = bfsQueue[qHead];
                        qHead++;
                        compTris++;

                        int e0 = 3 * cur;
                        Float2 p0 = navMesh.allPoints[navMesh.delaunator.triangles[e0]];
                        Float2 p1 = navMesh.allPoints[navMesh.delaunator.triangles[e0 + 1]];
                        Float2 p2 = navMesh.allPoints[navMesh.delaunator.triangles[e0 + 2]];
                        float triArea = 0.5f * MathUtils.Abs((p1 - p0).Cross(p2 - p0));
                        compArea += triArea;

                        pts[0] = p0;
                        pts[1] = p1;
                        pts[2] = p2;
                        for (int k = 0; k < 3; k++)
                        {
                            if (MathUtils.Abs(pts[k].x - navMesh.worldBounds.minX) <= boundEps ||
                                MathUtils.Abs(pts[k].x - navMesh.worldBounds.maxX) <= boundEps ||
                                MathUtils.Abs(pts[k].y - navMesh.worldBounds.minY) <= boundEps ||
                                MathUtils.Abs(pts[k].y - navMesh.worldBounds.maxY) <= boundEps)
                            {
                                touchesBounds = true;
                            }

                            int e = e0 + k;
                            int opposite = navMesh.delaunator.halfedges[e];
                            if (opposite == -1)
                            {
                                touchesBounds = true;
                            }
                            else
                            {
                                int oppT = Delaunator.TriangleOfEdge(opposite);
                                if (navMesh.trianglesWalkability[oppT] == -1 &&
                                    report.triangleComponentIds[oppT] == -1)
                                {
                                    report.triangleComponentIds[oppT] = compId;
                                    bfsQueue.Add(oppT);
                                    queueCount++;
                                }
                            }
                        }
                    }

                    totalWalkableArea += compArea;
                    componentAreas.Add(compArea);
                    componentTriangleCounts.Add(compTris);
                    componentTouchesBounds.Add(touchesBounds);
                    componentSamplePoints.Add(samplePoint);
                }
            }

            int componentsCount = componentAreas.Count;
            report.walkableComponentsCount = componentsCount;

            int mainComp = -1;
            float mainArea = -1.0f;
            for (int c = 0; c < componentsCount; c++)
            {
                if (componentTouchesBounds[c] && componentAreas[c] > mainArea)
                {
                    mainArea = componentAreas[c];
                    mainComp = c;
                }
            }
            if (mainComp == -1)
            {
                for (int c = 0; c < componentsCount; c++)
                {
                    if (componentAreas[c] > mainArea)
                    {
                        mainArea = componentAreas[c];
                        mainComp = c;
                    }
                }
            }
            report.mainComponentId = mainComp;

            if (totalWalkableArea > 0.0f && mainComp != -1)
            {
                report.largestComponentAreaFraction = componentAreas[mainComp] / totalWalkableArea;
            }
            else
            {
                report.largestComponentAreaFraction = 1.0f;
            }

            int pocketsCount = 0;
            int pocketsTris = 0;
            float pocketsArea = 0.0f;
            for (int c = 0; c < componentsCount; c++)
            {
                if (c != mainComp && !componentTouchesBounds[c])
                {
                    pocketsCount++;
                    pocketsTris += componentTriangleCounts[c];
                    pocketsArea += componentAreas[c];
                    CorrectnessAnomaly anomaly = new CorrectnessAnomaly();
                    anomaly.category = "enclosed_pocket";
                    anomaly.sceneName = sceneName;
                    anomaly.step = step;
                    anomaly.severity = componentAreas[c];
                    anomaly.detail = "component_id=" + c.ToString(CultureInfo.InvariantCulture) +
                                     " triangles=" + componentTriangleCounts[c].ToString(CultureInfo.InvariantCulture) +
                                     " area=" + componentAreas[c].ToString(CultureInfo.InvariantCulture) +
                                     " sample=(" + componentSamplePoints[c].x.ToString(CultureInfo.InvariantCulture) + "," +
                                     componentSamplePoints[c].y.ToString(CultureInfo.InvariantCulture) + ")";
                    anomalies.Add(anomaly);
                }
            }
            report.enclosedPocketsCount = pocketsCount;
            report.enclosedPocketsTriangleCount = pocketsTris;
            report.enclosedPocketsArea = pocketsArea;

            // Initial agent placement vs pockets & reachability
            if (report.navMeshBuildsAnalyzed == 1)
            {
                int agentsCount = agents.Count;
                int agentTypesCount = agentTypes.Count;
                int spawnedUnwalkable = 0;
                int trappedInPockets = 0;
                int unreachableDests = 0;
                for (int i = 0; i < agentsCount; i++)
                {
                    int typeIdx = agents[i].agentTypeIndex;
                    if (typeIdx >= 0 && typeIdx < agentTypesCount && !agentTypes[typeIdx].isStatic)
                    {
                        Float2 pos = agentPositions[i];
                        int triStart = navMesh.FindWalkableTriangleForPoint(pos);
                        if (triStart == -1 || navMesh.trianglesWalkability[triStart] != -1)
                        {
                            spawnedUnwalkable++;
                        }
                        else
                        {
                            int compStart = report.triangleComponentIds[triStart];
                            if (compStart != -1 && compStart != mainComp && !componentTouchesBounds[compStart])
                            {
                                trappedInPockets++;
                            }

                            if (agents[i].followingPath || agents[i].destinationUpdateNeeded || agents[i].searchPathLater)
                            {
                                int triDest = navMesh.FindWalkableTriangleForPoint(agents[i].destination);
                                if (triDest == -1 || navMesh.trianglesWalkability[triDest] != -1)
                                {
                                    unreachableDests++;
                                }
                                else if (report.triangleComponentIds[triDest] != compStart)
                                {
                                    unreachableDests++;
                                }
                            }
                        }
                    }
                }
                report.agentsSpawnedInUnwalkableCount = spawnedUnwalkable;
                report.trappedAgentsInPocketsCount = trappedInPockets;
                report.unreachableDestinationsCount = unreachableDests;
            }
        }
    }
}
