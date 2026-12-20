using System.Collections.Generic;
using System.Globalization;

namespace Rts
{
    public class DebugNavMesh
    {
        public bool runEdgesConstrainedTest;
        public int failedEdgesConstrainedTestsCount;

        public DebugNavMesh()
        {
            runEdgesConstrainedTest = false;
            failedEdgesConstrainedTestsCount = 0;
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

        public void WriteTimings(
            int allPointsCount,
            double getSubdividedWorldBoundEdgesMs,
            double pointsClearMs,
            double addObstaclesWithConstraintsMs,
            double delaunatorMs,
            double constrainautorMs,
            double allTriangleBoundsMs,
            double calculateTriangleCentroidsMs,
            double calculateEdgesAroundPointsMapMs,
            double findWalkableEdgesMs,
            double findWalkableTrianglesMs,
            double resolveObstacleHullEdgesMs,
            double calculateHullEdgeIndicesMs,
            double calculateSmallestHullEdgeMs,
            double createTriangulationSearchMs,
            double createVisitedTrianglesMs,
            double totalMs)
        {
            File fileCreate = new File();
            fileCreate.OpenAppend("DebugNavMeshCreate.dat");
            fileCreate.Write(
                allPointsCount.ToString(CultureInfo.InvariantCulture) + " " +
                getSubdividedWorldBoundEdgesMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                pointsClearMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                addObstaclesWithConstraintsMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                delaunatorMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                constrainautorMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                allTriangleBoundsMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                calculateTriangleCentroidsMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                calculateEdgesAroundPointsMapMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                findWalkableEdgesMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                findWalkableTrianglesMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                resolveObstacleHullEdgesMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                calculateHullEdgeIndicesMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                calculateSmallestHullEdgeMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                createTriangulationSearchMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                createVisitedTrianglesMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                totalMs.ToString("F6", CultureInfo.InvariantCulture) + "\n");
            fileCreate.Close();
        }

        public void Create(
            NavMesh navMesh,
            List<Obstacle> obstacles,
            AABB bounds,
            string reason)
        {
            double getSubdividedWorldBoundEdgesMs = 0.0;
            double pointsClearMs = 0.0;
            double addObstaclesWithConstraintsMs = 0.0;
            double delaunatorMs = 0.0;
            double constrainautorMs = 0.0;
            double allTriangleBoundsMs = 0.0;
            double calculateTriangleCentroidsMs = 0.0;
            double calculateEdgesAroundPointsMapMs = 0.0;
            double findWalkableEdgesMs = 0.0;
            double findWalkableTrianglesMs = 0.0;
            double resolveObstacleHullEdgesMs = 0.0;
            double calculateHullEdgeIndicesMs = 0.0;
            double calculateSmallestHullEdgeMs = 0.0;
            double createTriangulationSearchMs = 0.0;
            double createVisitedTrianglesMs = 0.0;
            double totalMs = 0.0;

            navMesh.worldBounds = bounds;
            ProfileTimer profileTimer = new ProfileTimer();
            profileTimer.Begin(true);

            if (navMesh.builderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
            {
                navMesh.totalNumberOfWorldBoundCorners = 0;
                int builtUnwalkableComponentsCount = 0;
                int buildResult = navMesh.tiledFixedPointBuilder.BuildSlotted(
                    obstacles,
                    bounds,
                    navMesh.staticObstaclesCount,
                    reason,
                    navMesh.delaunator,
                    navMesh.allPoints,
                    navMesh.trianglesWalkability,
                    navMesh.edgesWalkability,
                    navMesh.triangleWalkableRegionIds,
                    navMesh.triangleCoords,
                    navMesh.allTriangleCentroids,
                    out builtUnwalkableComponentsCount);

                if (buildResult == 0)
                {
                    navMesh.builtObstaclesCount = obstacles.Count;
                    navMesh.lastBuildChanged = false;
                    return;
                }

                navMesh.unwalkableComponentsCount = builtUnwalkableComponentsCount;
                profileTimer.RecordLapDouble(ref addObstaclesWithConstraintsMs);

                navMesh.FinalizeTiledBuild();
                navMesh.builtObstaclesCount = obstacles.Count;

                profileTimer.RecordLapDouble(ref resolveObstacleHullEdgesMs);
                profileTimer.RecordTotalDouble(ref totalMs);
                WriteTimings(
                    navMesh.GetActivePointsCount(),
                    getSubdividedWorldBoundEdgesMs,
                    pointsClearMs,
                    addObstaclesWithConstraintsMs,
                    delaunatorMs,
                    constrainautorMs,
                    allTriangleBoundsMs,
                    calculateTriangleCentroidsMs,
                    calculateEdgesAroundPointsMapMs,
                    findWalkableEdgesMs,
                    findWalkableTrianglesMs,
                    resolveObstacleHullEdgesMs,
                    calculateHullEdgeIndicesMs,
                    calculateSmallestHullEdgeMs,
                    createTriangulationSearchMs,
                    createVisitedTrianglesMs,
                    totalMs);
                return;
            }

            if (navMesh.builderMode == NavMeshBuilderMode.FIXED_POINT_GRID)
            {
                navMesh.tiledFixedPointBuilder.ClearSlottedState();
                navMesh.useHalfedgeHullStorage = false;
                navMesh.legacyDerivedArraysDirty = false;
                navMesh.lastUpdateWasIncremental = false;
                navMesh.totalNumberOfWorldBoundCorners = 0;
                navMesh.fixedPointBuilder.BuildArrangement(
                    obstacles,
                    bounds,
                    navMesh.staticObstaclesCount,
                    navMesh.allPoints,
                    navMesh.lastConstraintEdges,
                    out navMesh.totalNumberOfWorldBoundCorners);
                profileTimer.RecordLapDouble(ref addObstaclesWithConstraintsMs);

                navMesh.delaunator.Create(navMesh.allPoints);
                navMesh.delaunator.ClearTemporaryLists();
                profileTimer.RecordLapDouble(ref delaunatorMs);

                navMesh.constrainautor.Create(navMesh.delaunator, navMesh.lastConstraintEdges, reason);
                profileTimer.RecordLapDouble(ref constrainautorMs);

                if (runEdgesConstrainedTest)
                {
                    failedEdgesConstrainedTestsCount += ConstrainautorEdgeValidator.EdgesConstrainedTest(
                        "edges_constrained_test",
                        navMesh.delaunator,
                        navMesh.lastConstraintEdges);
                }

                navMesh.delaunator.GetTriangles(navMesh.allTriangles);
                navMesh.delaunator.GetEdges(navMesh.allEdges);

                navMesh.CalculateTriangleCoords();
                profileTimer.RecordLapDouble(ref allTriangleBoundsMs);
                navMesh.CalculateTriangleCentroidsArrayOnly();
                profileTimer.RecordLapDouble(ref calculateTriangleCentroidsMs);
                navMesh.CalculateEdgesAroundPointsMap();
                profileTimer.RecordLapDouble(ref calculateEdgesAroundPointsMapMs);

                navMesh.unwalkableComponentsCount = navMesh.fixedPointBuilder.ResolveWalkabilityAndComponents(
                    navMesh.delaunator,
                    navMesh.constrainautor.consd,
                    navMesh.allPoints,
                    navMesh.trianglesWalkability,
                    navMesh.edgesWalkability,
                    navMesh.triangleWalkableRegionIds);
                navMesh.constrainautor.ClearTemporaryListsKeepConstrainedEdges();
                profileTimer.RecordLapDouble(ref findWalkableEdgesMs);

                navMesh.EnsureObstacleIntersectionsSize(navMesh.unwalkableComponentsCount);

                navMesh.FindWalkableTriangles(obstacles);
                profileTimer.RecordLapDouble(ref findWalkableTrianglesMs);
                navMesh.ResolveObstacleHullEdgesForComponentCount(navMesh.unwalkableComponentsCount);
                profileTimer.RecordLapDouble(ref resolveObstacleHullEdgesMs);
                navMesh.CalculateHullEdgeTriangulationEdgeToObstacleIndices();
                profileTimer.RecordLapDouble(ref calculateHullEdgeIndicesMs);
                navMesh.CalculateSizeOfSmallestHullEdge();
                profileTimer.RecordLapDouble(ref calculateSmallestHullEdgeMs);
                navMesh.CreateTriangulationSearch();
                profileTimer.RecordLapDouble(ref createTriangulationSearchMs);
                navMesh.CreateVisitedTriangles();
                profileTimer.RecordLapDouble(ref createVisitedTrianglesMs);
                navMesh.builtObstaclesCount = obstacles.Count;
                navMesh.MarkFullBuildCompleted(true);
                profileTimer.RecordTotalDouble(ref totalMs);

                WriteTimings(
                    navMesh.GetActivePointsCount(),
                    getSubdividedWorldBoundEdgesMs,
                    pointsClearMs,
                    addObstaclesWithConstraintsMs,
                    delaunatorMs,
                    constrainautorMs,
                    allTriangleBoundsMs,
                    calculateTriangleCentroidsMs,
                    calculateEdgesAroundPointsMapMs,
                    findWalkableEdgesMs,
                    findWalkableTrianglesMs,
                    resolveObstacleHullEdgesMs,
                    calculateHullEdgeIndicesMs,
                    calculateSmallestHullEdgeMs,
                    createTriangulationSearchMs,
                    createVisitedTrianglesMs,
                    totalMs);
                return;
            }

            navMesh.tiledFixedPointBuilder.ClearSlottedState();
            navMesh.useHalfedgeHullStorage = false;
            navMesh.legacyDerivedArraysDirty = false;
            navMesh.lastUpdateWasIncremental = false;
            navMesh.triangleWalkableRegionIds.Clear();
            navMesh.unwalkableComponentsCount = obstacles.Count;
            navMesh.lastConstraintEdges.Clear();
            navMesh.legacyBuilder.BuildArrangement(
                obstacles,
                bounds,
                navMesh.allPoints,
                navMesh.lastConstraintEdges,
                navMesh.obstacleIntersections,
                out navMesh.totalNumberOfWorldBoundCorners);
            profileTimer.RecordLapDouble(ref addObstaclesWithConstraintsMs);

            navMesh.delaunator.Create(navMesh.allPoints);
            navMesh.delaunator.ClearTemporaryLists();
            profileTimer.RecordLapDouble(ref delaunatorMs);

            navMesh.constrainautor.Create(navMesh.delaunator, navMesh.lastConstraintEdges, reason);
            navMesh.constrainautor.ClearTemporaryLists();
            profileTimer.RecordLapDouble(ref constrainautorMs);

            if (runEdgesConstrainedTest)
            {
                failedEdgesConstrainedTestsCount += ConstrainautorEdgeValidator.EdgesConstrainedTest(
                    "edges_constrained_test",
                    navMesh.delaunator,
                    navMesh.lastConstraintEdges);
            }

            navMesh.delaunator.GetTriangles(navMesh.allTriangles);
            navMesh.delaunator.GetEdges(navMesh.allEdges);

            navMesh.CalculateTriangleCoords();
            profileTimer.RecordLapDouble(ref allTriangleBoundsMs);

            navMesh.legacyBuilder.CalculateTriangleCentroids(
                navMesh.delaunator,
                navMesh.allPoints,
                navMesh.allTriangles,
                navMesh.allTriangleCentroids);
            profileTimer.RecordLapDouble(ref calculateTriangleCentroidsMs);
            navMesh.CalculateEdgesAroundPointsMap();
            profileTimer.RecordLapDouble(ref calculateEdgesAroundPointsMapMs);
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
            profileTimer.RecordLapDouble(ref findWalkableEdgesMs);

            navMesh.FindWalkableTriangles(obstacles);
            profileTimer.RecordLapDouble(ref findWalkableTrianglesMs);
            navMesh.ResolveObstacleHullEdgesForComponentCount(navMesh.unwalkableComponentsCount);
            profileTimer.RecordLapDouble(ref resolveObstacleHullEdgesMs);
            navMesh.CalculateHullEdgeTriangulationEdgeToObstacleIndices();
            profileTimer.RecordLapDouble(ref calculateHullEdgeIndicesMs);
            navMesh.CalculateSizeOfSmallestHullEdge();
            profileTimer.RecordLapDouble(ref calculateSmallestHullEdgeMs);
            navMesh.CreateTriangulationSearch();
            profileTimer.RecordLapDouble(ref createTriangulationSearchMs);
            navMesh.CreateVisitedTriangles();
            profileTimer.RecordLapDouble(ref createVisitedTrianglesMs);
            navMesh.builtObstaclesCount = obstacles.Count;
            navMesh.MarkFullBuildCompleted(true);
            profileTimer.RecordTotalDouble(ref totalMs);

            WriteTimings(
                navMesh.GetActivePointsCount(),
                getSubdividedWorldBoundEdgesMs,
                pointsClearMs,
                addObstaclesWithConstraintsMs,
                delaunatorMs,
                constrainautorMs,
                allTriangleBoundsMs,
                calculateTriangleCentroidsMs,
                calculateEdgesAroundPointsMapMs,
                findWalkableEdgesMs,
                findWalkableTrianglesMs,
                resolveObstacleHullEdgesMs,
                calculateHullEdgeIndicesMs,
                calculateSmallestHullEdgeMs,
                createTriangulationSearchMs,
                createVisitedTrianglesMs,
                totalMs);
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
                Create(navMesh, obstacles, navMesh.worldBounds, reason);
                return;
            }

            double getSubdividedWorldBoundEdgesMs = 0.0;
            double pointsClearMs = 0.0;
            double addObstaclesWithConstraintsMs = 0.0;
            double delaunatorMs = 0.0;
            double constrainautorMs = 0.0;
            double allTriangleBoundsMs = 0.0;
            double calculateTriangleCentroidsMs = 0.0;
            double calculateEdgesAroundPointsMapMs = 0.0;
            double findWalkableEdgesMs = 0.0;
            double findWalkableTrianglesMs = 0.0;
            double resolveObstacleHullEdgesMs = 0.0;
            double calculateHullEdgeIndicesMs = 0.0;
            double calculateSmallestHullEdgeMs = 0.0;
            double createTriangulationSearchMs = 0.0;
            double createVisitedTrianglesMs = 0.0;
            double totalMs = 0.0;

            ProfileTimer profileTimer = new ProfileTimer();
            profileTimer.Begin(true);

            if (navMesh.builderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
            {
                int builtUnwalkableComponentsCount = 0;
                int buildResult = navMesh.tiledFixedPointBuilder.UpdateWalkabilityOnlySlotted(
                    obstacles,
                    navMesh.staticObstaclesCount,
                    reason,
                    navMesh.delaunator,
                    navMesh.allPoints,
                    navMesh.trianglesWalkability,
                    navMesh.edgesWalkability,
                    navMesh.triangleWalkableRegionIds,
                    navMesh.triangleCoords,
                    navMesh.allTriangleCentroids,
                    out builtUnwalkableComponentsCount);

                if (buildResult == 0)
                {
                    navMesh.lastBuildChanged = false;
                    return;
                }

                navMesh.unwalkableComponentsCount = builtUnwalkableComponentsCount;
                profileTimer.RecordLapDouble(ref findWalkableEdgesMs);

                navMesh.FinalizeTiledBuild();
                profileTimer.RecordLapDouble(ref resolveObstacleHullEdgesMs);
                profileTimer.RecordTotalDouble(ref totalMs);
                WriteTimings(
                    navMesh.GetActivePointsCount(),
                    getSubdividedWorldBoundEdgesMs,
                    pointsClearMs,
                    addObstaclesWithConstraintsMs,
                    delaunatorMs,
                    constrainautorMs,
                    allTriangleBoundsMs,
                    calculateTriangleCentroidsMs,
                    calculateEdgesAroundPointsMapMs,
                    findWalkableEdgesMs,
                    findWalkableTrianglesMs,
                    resolveObstacleHullEdgesMs,
                    calculateHullEdgeIndicesMs,
                    calculateSmallestHullEdgeMs,
                    createTriangulationSearchMs,
                    createVisitedTrianglesMs,
                    totalMs);
                return;
            }

            if (navMesh.builderMode == NavMeshBuilderMode.FIXED_POINT_GRID)
            {
                navMesh.fixedPointBuilder.ApplyDynamicObstacleStates(obstacles);
                navMesh.unwalkableComponentsCount = navMesh.fixedPointBuilder.ResolveWalkabilityAndComponents(
                    navMesh.delaunator,
                    navMesh.constrainautor.consd,
                    navMesh.allPoints,
                    navMesh.trianglesWalkability,
                    navMesh.edgesWalkability,
                    navMesh.triangleWalkableRegionIds);
                profileTimer.RecordLapDouble(ref findWalkableEdgesMs);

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
                profileTimer.RecordLapDouble(ref findWalkableEdgesMs);
            }

            navMesh.FindWalkableTriangles(obstacles);
            profileTimer.RecordLapDouble(ref findWalkableTrianglesMs);
            navMesh.ResolveObstacleHullEdgesForComponentCount(navMesh.unwalkableComponentsCount);
            profileTimer.RecordLapDouble(ref resolveObstacleHullEdgesMs);
            navMesh.CalculateHullEdgeTriangulationEdgeToObstacleIndices();
            profileTimer.RecordLapDouble(ref calculateHullEdgeIndicesMs);
            navMesh.CalculateSizeOfSmallestHullEdge();
            profileTimer.RecordLapDouble(ref calculateSmallestHullEdgeMs);
            navMesh.MarkFullBuildCompleted(false);
            profileTimer.RecordTotalDouble(ref totalMs);

            WriteTimings(
                navMesh.GetActivePointsCount(),
                getSubdividedWorldBoundEdgesMs,
                pointsClearMs,
                addObstaclesWithConstraintsMs,
                delaunatorMs,
                constrainautorMs,
                allTriangleBoundsMs,
                calculateTriangleCentroidsMs,
                calculateEdgesAroundPointsMapMs,
                findWalkableEdgesMs,
                findWalkableTrianglesMs,
                resolveObstacleHullEdgesMs,
                calculateHullEdgeIndicesMs,
                calculateSmallestHullEdgeMs,
                createTriangulationSearchMs,
                createVisitedTrianglesMs,
                totalMs);
        }
    }
}
