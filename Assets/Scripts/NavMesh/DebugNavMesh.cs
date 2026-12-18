using System.Collections.Generic;
using System.Globalization;

namespace Rts
{
    public class DebugNavMesh
    {
        public bool runEdgesConstrainedTest;
        public int failedEdgesConstrainedTestsCount;
        System.Diagnostics.Stopwatch stopwatch;

        public DebugNavMesh()
        {
            runEdgesConstrainedTest = false;
            failedEdgesConstrainedTestsCount = 0;
            stopwatch = new System.Diagnostics.Stopwatch();
        }

        public void Start(bool p_runTests)
        {
            runEdgesConstrainedTest = p_runTests;
            failedEdgesConstrainedTestsCount = 0;

            File fileCreate = new File();
            fileCreate.Open("DebugNavMeshCreate.dat");
            fileCreate.Write("# allPointsCount GetSubdividedWorldBoundEdges PointsClear AddObstaclesWithConstraints Delaunator Constrainautor allTriangleBounds CalculateTriangleCentroids CalculateEdgesAroundPointsMap FindWalkableEdges FindWalkableTriangles ResolveObstacleHullEdges CalculateHullEdgeTriangulationEdgeToObstacleIndices CalculateSizeOfSmallestHullEdge CreateTriangulationSearch CreateVisitedTriangles Total\n");
            fileCreate.Close();
        }

        public void Create(
            NavMesh navMesh,
            List<Obstacle> obstacles,
            AABB bounds,
            string reason)
        {
            stopwatch.Restart();
            double tInitial = stopwatch.Elapsed.TotalMilliseconds;
            navMesh.worldBounds = bounds;
            double tGetSubdividedWorldBoundEdges = tInitial;
            double tPointsClear = tInitial;
            double tAddObstacles = tInitial;
            double tDelaunator = tInitial;
            double tConstrainautor = tInitial;
            double tAllTriangleBounds = tInitial;
            double tCalculateTriangleCentroids = tInitial;
            double tCalculateEdgesAroundPointsMap = tInitial;
            double tFindWalkableEdges = tInitial;
            double tFindWalkableTriangles = tInitial;
            double tResolveObstacleHullEdges = tInitial;
            double tCalculateHullEdgeIndices = tInitial;
            double tCalculateSmallestHullEdge = tInitial;
            double tCreateTriangulationSearch = tInitial;
            double tCreateVisitedTriangles = tInitial;

            if (navMesh.builderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
            {
                navMesh.totalNumberOfWorldBoundCorners = 0;
                tGetSubdividedWorldBoundEdges = stopwatch.Elapsed.TotalMilliseconds;
                tPointsClear = tGetSubdividedWorldBoundEdges;

                int builtUnwalkableComponentsCount = 0;
                int buildResult = navMesh.tiledFixedPointBuilder.BuildSlotted(
                    obstacles,
                    bounds,
                    navMesh.staticObstaclesCount,
                    navMesh.staticObstaclesVersion,
                    reason,
                    navMesh.delaunator,
                    navMesh.allPoints,
                    navMesh.trianglesWalkability,
                    navMesh.edgesWalkability,
                    navMesh.triangleWalkableRegionIds,
                    navMesh.triangleCoords,
                    navMesh.allTriangleCentroids,
                    out builtUnwalkableComponentsCount);
                tAddObstacles = stopwatch.Elapsed.TotalMilliseconds;

                if (buildResult == 0)
                {
                    navMesh.builtObstaclesCount = obstacles.Count;
                    return;
                }

                tDelaunator = tAddObstacles;
                tConstrainautor = tAddObstacles;
                tAllTriangleBounds = tAddObstacles;
                tCalculateTriangleCentroids = tAddObstacles;
                tCalculateEdgesAroundPointsMap = tAddObstacles;

                navMesh.unwalkableComponentsCount = builtUnwalkableComponentsCount;
                navMesh.useHalfedgeHullStorage = true;
                navMesh.legacyDerivedArraysDirty = true;
                int curInterCount = navMesh.obstacleIntersections.Count;
                if (curInterCount < navMesh.unwalkableComponentsCount)
                {
                    if (navMesh.obstacleIntersections.Capacity < navMesh.unwalkableComponentsCount)
                    {
                        navMesh.obstacleIntersections.Capacity = navMesh.unwalkableComponentsCount;
                    }
                    for (int c = curInterCount; c < navMesh.unwalkableComponentsCount; c++)
                    {
                        navMesh.obstacleIntersections.Add(new List<int>());
                    }
                }
                tFindWalkableEdges = stopwatch.Elapsed.TotalMilliseconds;
                tFindWalkableTriangles = tFindWalkableEdges;

                if (!navMesh.tiledFixedPointBuilder.lastBuildWasIncremental)
                {
                    navMesh.incrementalEpoch = navMesh.tiledFixedPointBuilder.incrementalEpoch;
                    navMesh.lastUpdateWasIncremental = false;
                    for (int c = 0; c < navMesh.unwalkableComponentsCount; c++)
                    {
                        navMesh.obstacleIntersections[c].Clear();
                    }
                    navMesh.RebuildHalfedgeHullStorageFull();
                    int triCap = navMesh.trianglesWalkability.Count;
                    navMesh.visitedTriangles.Resize(triCap);
                    for (int i = 0; i < triCap; i++)
                    {
                        navMesh.visitedTriangles[i] = false;
                    }
                    navMesh.topologyVersion++;
                }
                else
                {
                    navMesh.lastUpdateWasIncremental = true;
                    navMesh.ApplyIncrementalTiledPostProcess();
                    int triCap = navMesh.trianglesWalkability.Count;
                    if (navMesh.visitedTriangles.Count < triCap)
                    {
                        navMesh.visitedTriangles.Resize(triCap, false);
                    }
                    if (buildResult == 2)
                    {
                        navMesh.topologyVersion++;
                    }
                }
                tResolveObstacleHullEdges = stopwatch.Elapsed.TotalMilliseconds;
                tCalculateHullEdgeIndices = tResolveObstacleHullEdges;
                tCalculateSmallestHullEdge = tResolveObstacleHullEdges;
                tCreateTriangulationSearch = tResolveObstacleHullEdges;
                tCreateVisitedTriangles = tResolveObstacleHullEdges;
                navMesh.builtObstaclesCount = obstacles.Count;
                navMesh.buildVersion++;
            }
            else if (navMesh.builderMode == NavMeshBuilderMode.FIXED_POINT_GRID)
            {
                navMesh.useHalfedgeHullStorage = false;
                navMesh.legacyDerivedArraysDirty = false;
                navMesh.lastUpdateWasIncremental = false;
                navMesh.incrementalEpoch++;
                navMesh.totalNumberOfWorldBoundCorners = 0;
                tGetSubdividedWorldBoundEdges = stopwatch.Elapsed.TotalMilliseconds;
                tPointsClear = tGetSubdividedWorldBoundEdges;

                navMesh.fixedPointBuilder.BuildArrangement(
                    obstacles,
                    bounds,
                    navMesh.staticObstaclesCount,
                    navMesh.staticObstaclesVersion,
                    navMesh.allPoints,
                    navMesh.lastConstraintEdges,
                    out navMesh.totalNumberOfWorldBoundCorners);
                tAddObstacles = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.delaunator.Create(navMesh.allPoints);
                navMesh.delaunator.ClearTemporaryLists();
                tDelaunator = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.constrainautor.Create(navMesh.delaunator, navMesh.lastConstraintEdges, reason);
                tConstrainautor = stopwatch.Elapsed.TotalMilliseconds;

                if (runEdgesConstrainedTest)
                {
                    failedEdgesConstrainedTestsCount += ConstrainautorEdgeValidator.EdgesConstrainedTest(
                        "edges_constrained_test",
                        navMesh.delaunator,
                        navMesh.lastConstraintEdges);
                }

                navMesh.delaunator.GetTriangles(navMesh.allTriangles);
                navMesh.delaunator.GetEdges(navMesh.allEdges);
                navMesh.CalculateTriangleBounds();
                tAllTriangleBounds = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.CalculateTriangleCentroidsArrayOnly();
                tCalculateTriangleCentroids = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.CalculateEdgesAroundPointsMap();
                tCalculateEdgesAroundPointsMap = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.unwalkableComponentsCount = navMesh.fixedPointBuilder.ResolveWalkabilityAndComponents(
                    navMesh.delaunator,
                    navMesh.constrainautor.consd,
                    navMesh.allPoints,
                    navMesh.trianglesWalkability,
                    navMesh.edgesWalkability,
                    navMesh.triangleWalkableRegionIds);
                navMesh.constrainautor.ClearTemporaryListsKeepConstrainedEdges();
                navMesh.EnsureObstacleIntersectionsSize(navMesh.unwalkableComponentsCount);
                tFindWalkableEdges = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.FindWalkableTriangles(obstacles);
                tFindWalkableTriangles = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.ResolveObstacleHullEdgesForComponentCount(navMesh.unwalkableComponentsCount);
                tResolveObstacleHullEdges = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.CalculateHullEdgeTriangulationEdgeToObstacleIndices();
                tCalculateHullEdgeIndices = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.CalculateSizeOfSmallestHullEdge();
                tCalculateSmallestHullEdge = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.CreateTriangulationSearch();
                tCreateTriangulationSearch = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.CreateVisitedTriangles();
                tCreateVisitedTriangles = stopwatch.Elapsed.TotalMilliseconds;
                navMesh.builtObstaclesCount = obstacles.Count;
                navMesh.buildVersion++;
                navMesh.topologyVersion++;
            }
            else
            {
                navMesh.useHalfedgeHullStorage = false;
                navMesh.legacyDerivedArraysDirty = false;
                navMesh.lastUpdateWasIncremental = false;
                navMesh.incrementalEpoch++;
                navMesh.triangleWalkableRegionIds.Clear();
                navMesh.unwalkableComponentsCount = obstacles.Count;

                List<Float2> worldBoundCorners = navMesh.legacyBuilder.GetSubdividedWorldBoundEdges(obstacles, bounds);
                navMesh.totalNumberOfWorldBoundCorners = worldBoundCorners.Count;
                tGetSubdividedWorldBoundEdges = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.allPoints.Clear();
                navMesh.legacyBuilder.obstacleWalkabilityIndices.Clear();
                navMesh.legacyBuilder.isObstacleCornerIntersectingWithWorldBounds.Clear();
                int worldBoundCornersCount = worldBoundCorners.Count;
                for (int i = 0; i < worldBoundCornersCount; i++)
                {
                    navMesh.allPoints.Add(worldBoundCorners[i]);
                    navMesh.legacyBuilder.obstacleWalkabilityIndices.Add(-1);
                    navMesh.legacyBuilder.isObstacleCornerIntersectingWithWorldBounds.Add(false);
                }
                tPointsClear = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.lastConstraintEdges.Clear();
                if (obstacles.Count > 0)
                {
                    navMesh.legacyBuilder.AddObstaclesWithConstraints(
                        obstacles,
                        navMesh.lastConstraintEdges,
                        navMesh.allPoints,
                        navMesh.legacyBuilder.obstacleWalkabilityIndices,
                        navMesh.obstacleIntersections,
                        navMesh.legacyBuilder.isObstacleCornerIntersectingWithWorldBounds);
                }
                else
                {
                    navMesh.obstacleIntersections.Clear();
                }
                tAddObstacles = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.delaunator.Create(navMesh.allPoints);
                navMesh.delaunator.ClearTemporaryLists();
                tDelaunator = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.constrainautor.Create(navMesh.delaunator, navMesh.lastConstraintEdges, reason);
                navMesh.constrainautor.ClearTemporaryLists();
                tConstrainautor = stopwatch.Elapsed.TotalMilliseconds;

                if (runEdgesConstrainedTest)
                {
                    failedEdgesConstrainedTestsCount += ConstrainautorEdgeValidator.EdgesConstrainedTest(
                        "edges_constrained_test",
                        navMesh.delaunator,
                        navMesh.lastConstraintEdges);
                }

                navMesh.delaunator.GetTriangles(navMesh.allTriangles);
                navMesh.delaunator.GetEdges(navMesh.allEdges);
                navMesh.CalculateTriangleBounds();
                tAllTriangleBounds = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.legacyBuilder.CalculateTriangleCentroids(
                    navMesh.delaunator,
                    navMesh.allPoints,
                    navMesh.allTriangles,
                    navMesh.allTriangleCentroids);
                tCalculateTriangleCentroids = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.CalculateEdgesAroundPointsMap();
                tCalculateEdgesAroundPointsMap = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.legacyBuilder.FindWalkableEdges(
                    obstacles,
                    navMesh.worldBounds,
                    navMesh.delaunator,
                    navMesh.allPoints,
                    navMesh.allTriangles,
                    navMesh.allEdges,
                    navMesh.allTriangleCentroids,
                    navMesh.totalNumberOfWorldBoundCorners,
                    navMesh.trianglesWalkability,
                    navMesh.edgesWalkability);
                tFindWalkableEdges = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.FindWalkableTriangles(obstacles);
                tFindWalkableTriangles = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.ResolveObstacleHullEdges(obstacles);
                tResolveObstacleHullEdges = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.CalculateHullEdgeTriangulationEdgeToObstacleIndices();
                tCalculateHullEdgeIndices = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.CalculateSizeOfSmallestHullEdge();
                tCalculateSmallestHullEdge = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.CreateTriangulationSearch();
                tCreateTriangulationSearch = stopwatch.Elapsed.TotalMilliseconds;

                navMesh.CreateVisitedTriangles();
                tCreateVisitedTriangles = stopwatch.Elapsed.TotalMilliseconds;
                navMesh.builtObstaclesCount = obstacles.Count;
                navMesh.buildVersion++;
                navMesh.topologyVersion++;
            }

            int allPointsCount = navMesh.GetActivePointsCount();
            double dtGetSubdividedWorldBoundEdges = tGetSubdividedWorldBoundEdges - tInitial;
            double dtPointsClear = tPointsClear - tGetSubdividedWorldBoundEdges;
            double dtAddObstaclesWithConstraints = tAddObstacles - tPointsClear;
            double dtDelaunator = tDelaunator - tAddObstacles;
            double dtConstrainautor = tConstrainautor - tDelaunator;
            double dtAllTriangleBounds = tAllTriangleBounds - tConstrainautor;
            double dtCalculateTriangleCentroids = tCalculateTriangleCentroids - tAllTriangleBounds;
            double dtCalculateEdgesAroundPointsMap = tCalculateEdgesAroundPointsMap - tCalculateTriangleCentroids;
            double dtFindWalkableEdges = tFindWalkableEdges - tCalculateEdgesAroundPointsMap;
            double dtFindWalkableTriangles = tFindWalkableTriangles - tFindWalkableEdges;
            double dtResolveObstacleHullEdges = tResolveObstacleHullEdges - tFindWalkableTriangles;
            double dtCalculateHullEdgeTriangulationEdgeToObstacleIndices = tCalculateHullEdgeIndices - tResolveObstacleHullEdges;
            double dtCalculateSizeOfSmallestHullEdge = tCalculateSmallestHullEdge - tCalculateHullEdgeIndices;
            double dtCreateTriangulationSearch = tCreateTriangulationSearch - tCalculateSmallestHullEdge;
            double dtCreateVisitedTriangles = tCreateVisitedTriangles - tCreateTriangulationSearch;
            double dtTotal = tCreateVisitedTriangles - tInitial;

            File fileCreate = new File();
            fileCreate.OpenAppend("DebugNavMeshCreate.dat");
            fileCreate.Write(
                allPointsCount.ToString(CultureInfo.InvariantCulture) + " " +
                dtGetSubdividedWorldBoundEdges.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtPointsClear.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtAddObstaclesWithConstraints.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtDelaunator.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtConstrainautor.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtAllTriangleBounds.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtCalculateTriangleCentroids.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtCalculateEdgesAroundPointsMap.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtFindWalkableEdges.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtFindWalkableTriangles.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtResolveObstacleHullEdges.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtCalculateHullEdgeTriangulationEdgeToObstacleIndices.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtCalculateSizeOfSmallestHullEdge.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtCreateTriangulationSearch.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtCreateVisitedTriangles.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtTotal.ToString("F6", CultureInfo.InvariantCulture) + "\n");
            fileCreate.Close();
        }

        public void UpdateWalkabilityOnly(
            NavMesh navMesh,
            List<Obstacle> obstacles,
            string reason)
        {
            if (obstacles.Count != navMesh.builtObstaclesCount ||
                (!navMesh.useHalfedgeHullStorage && navMesh.allTriangles.Count == 0) ||
                (navMesh.useHalfedgeHullStorage && !navMesh.tiledFixedPointBuilder.slottedMeshValid))
            {
                AABB boundsCopy = navMesh.worldBounds;
                Create(navMesh, obstacles, boundsCopy, reason);
                return;
            }

            stopwatch.Restart();
            double tInitial = stopwatch.Elapsed.TotalMilliseconds;

            if (navMesh.builderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
            {
                int builtUnwalkableComponentsCount = 0;
                int buildResult = navMesh.tiledFixedPointBuilder.UpdateWalkabilityOnlySlotted(
                    obstacles,
                    navMesh.staticObstaclesCount,
                    navMesh.staticObstaclesVersion,
                    reason,
                    navMesh.delaunator,
                    navMesh.allPoints,
                    navMesh.trianglesWalkability,
                    navMesh.edgesWalkability,
                    navMesh.triangleWalkableRegionIds,
                    navMesh.triangleCoords,
                    navMesh.allTriangleCentroids,
                    out builtUnwalkableComponentsCount);
                double tFindWalkableEdgesTiled = stopwatch.Elapsed.TotalMilliseconds;

                if (buildResult == 0)
                {
                    return;
                }

                navMesh.unwalkableComponentsCount = builtUnwalkableComponentsCount;
                navMesh.useHalfedgeHullStorage = true;
                navMesh.legacyDerivedArraysDirty = true;
                int curInterCount = navMesh.obstacleIntersections.Count;
                if (curInterCount < navMesh.unwalkableComponentsCount)
                {
                    if (navMesh.obstacleIntersections.Capacity < navMesh.unwalkableComponentsCount)
                    {
                        navMesh.obstacleIntersections.Capacity = navMesh.unwalkableComponentsCount;
                    }
                    for (int c = curInterCount; c < navMesh.unwalkableComponentsCount; c++)
                    {
                        navMesh.obstacleIntersections.Add(new List<int>());
                    }
                }

                if (!navMesh.tiledFixedPointBuilder.lastBuildWasIncremental)
                {
                    navMesh.incrementalEpoch = navMesh.tiledFixedPointBuilder.incrementalEpoch;
                    navMesh.lastUpdateWasIncremental = false;
                    for (int c = 0; c < navMesh.unwalkableComponentsCount; c++)
                    {
                        navMesh.obstacleIntersections[c].Clear();
                    }
                    navMesh.RebuildHalfedgeHullStorageFull();
                    int triCap = navMesh.trianglesWalkability.Count;
                    navMesh.visitedTriangles.Resize(triCap);
                    for (int i = 0; i < triCap; i++)
                    {
                        navMesh.visitedTriangles[i] = false;
                    }
                    navMesh.topologyVersion++;
                }
                else
                {
                    navMesh.lastUpdateWasIncremental = true;
                    navMesh.ApplyIncrementalTiledPostProcess();
                    int triCap = navMesh.trianglesWalkability.Count;
                    if (navMesh.visitedTriangles.Count < triCap)
                    {
                        navMesh.visitedTriangles.Resize(triCap, false);
                    }
                    if (buildResult == 2)
                    {
                        navMesh.topologyVersion++;
                    }
                }
                double tDoneTiled = stopwatch.Elapsed.TotalMilliseconds;
                navMesh.buildVersion++;
                int allPointsCountTiled = navMesh.GetActivePointsCount();
                double dtFindWalkableEdgesTiled = tFindWalkableEdgesTiled - tInitial;
                double dtResolveTiled = tDoneTiled - tFindWalkableEdgesTiled;
                double dtTotalTiled = tDoneTiled - tInitial;

                File fileCreateTiled = new File();
                fileCreateTiled.OpenAppend("DebugNavMeshCreate.dat");
                fileCreateTiled.Write(
                    allPointsCountTiled.ToString(CultureInfo.InvariantCulture) + " 0.000000 0.000000 0.000000 0.000000 0.000000 0.000000 0.000000 0.000000 " +
                    dtFindWalkableEdgesTiled.ToString("F6", CultureInfo.InvariantCulture) + " 0.000000 " +
                    dtResolveTiled.ToString("F6", CultureInfo.InvariantCulture) + " 0.000000 0.000000 0.000000 0.000000 " +
                    dtTotalTiled.ToString("F6", CultureInfo.InvariantCulture) + "\n");
                fileCreateTiled.Close();
                return;
            }
            else if (navMesh.builderMode == NavMeshBuilderMode.FIXED_POINT_GRID)
            {
                navMesh.fixedPointBuilder.ApplyDynamicObstacleStates(obstacles);
                navMesh.unwalkableComponentsCount = navMesh.fixedPointBuilder.ResolveWalkabilityAndComponents(
                    navMesh.delaunator,
                    navMesh.constrainautor.consd,
                    navMesh.allPoints,
                    navMesh.trianglesWalkability,
                    navMesh.edgesWalkability,
                    navMesh.triangleWalkableRegionIds);
                navMesh.EnsureObstacleIntersectionsSize(navMesh.unwalkableComponentsCount);
            }
            else
            {
                navMesh.unwalkableComponentsCount = obstacles.Count;
                navMesh.legacyBuilder.FindWalkableEdges(
                    obstacles,
                    navMesh.worldBounds,
                    navMesh.delaunator,
                    navMesh.allPoints,
                    navMesh.allTriangles,
                    navMesh.allEdges,
                    navMesh.allTriangleCentroids,
                    navMesh.totalNumberOfWorldBoundCorners,
                    navMesh.trianglesWalkability,
                    navMesh.edgesWalkability);
            }
            double tFindWalkableEdges = stopwatch.Elapsed.TotalMilliseconds;

            navMesh.FindWalkableTriangles(obstacles);
            double tFindWalkableTriangles = stopwatch.Elapsed.TotalMilliseconds;

            navMesh.ResolveObstacleHullEdgesForComponentCount(navMesh.unwalkableComponentsCount);
            double tResolveObstacleHullEdges = stopwatch.Elapsed.TotalMilliseconds;

            navMesh.CalculateHullEdgeTriangulationEdgeToObstacleIndices();
            double tCalculateHullEdgeIndices = stopwatch.Elapsed.TotalMilliseconds;

            navMesh.CalculateSizeOfSmallestHullEdge();
            double tCalculateSmallestHullEdge = stopwatch.Elapsed.TotalMilliseconds;

            navMesh.buildVersion++;

            int allPointsCount = navMesh.GetActivePointsCount();
            double dtFindWalkableEdges = tFindWalkableEdges - tInitial;
            double dtFindWalkableTriangles = tFindWalkableTriangles - tFindWalkableEdges;
            double dtResolveObstacleHullEdges = tResolveObstacleHullEdges - tFindWalkableTriangles;
            double dtCalculateHullEdgeTriangulationEdgeToObstacleIndices = tCalculateHullEdgeIndices - tResolveObstacleHullEdges;
            double dtCalculateSizeOfSmallestHullEdge = tCalculateSmallestHullEdge - tCalculateHullEdgeIndices;
            double dtTotal = tCalculateSmallestHullEdge - tInitial;

            File fileCreate = new File();
            fileCreate.OpenAppend("DebugNavMeshCreate.dat");
            fileCreate.Write(
                allPointsCount.ToString(CultureInfo.InvariantCulture) + " 0.000000 0.000000 0.000000 0.000000 0.000000 0.000000 0.000000 0.000000 " +
                dtFindWalkableEdges.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtFindWalkableTriangles.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtResolveObstacleHullEdges.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtCalculateHullEdgeTriangulationEdgeToObstacleIndices.ToString("F6", CultureInfo.InvariantCulture) + " " +
                dtCalculateSizeOfSmallestHullEdge.ToString("F6", CultureInfo.InvariantCulture) + " 0.000000 0.000000 " +
                dtTotal.ToString("F6", CultureInfo.InvariantCulture) + "\n");
            fileCreate.Close();
        }
    }
}
