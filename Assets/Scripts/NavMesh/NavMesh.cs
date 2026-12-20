using System.Collections.Generic;
using System.Diagnostics;

namespace Rts
{
    public class NavMesh
    {
        public Delaunator delaunator;
        public Constrainautor constrainautor;

        public List<Float2> allPoints;
        public List<DelaunatorTriangle> allTriangles;
        public List<Float2> allTriangleCentroids;
        public List<DelaunatorEdge> allEdges;
        public List<float> triangleCoords;
        public List<int> triangleWalkableNeighbors;

        public List<int> edgesAroundPointsStarts;
        public List<int> edgesAroundPointsCounts;
        public List<int> edgesAroundPointsEntries;
        List<int> edgesAroundPointsWriteOffsets;

        public List<int> unwalkableTriangles;
        public List<int> unwalkableTrianglesObstacleIndices;
        public List<int> walkableTriangles;

        public List<int> trianglesWalkability;
        public List<int> allToUnwalkableTriangleIndices;
        public List<List<int>> obstacleIntersections;
        public List<int> obstacleHullEdges;
        public List<List<int>> obstacleHullEdgesByObstacles;
        public List<int> obstacleHullEdgeObstacleIndices;
        public List<int> hullEdgeTriangulationEdgeToObstacleIndices;
        public List<bool> edgesWalkability;
        List<int> reusableObstacleIndicesToConsider;
        List<int> reusableCurrentlyVisitedTriangles;
        public float smallestHullEdgeSize;
        public AABB worldBounds;
        public int totalNumberOfWorldBoundCorners;
        public int builderMode;
        public int unwalkableComponentsCount;
        public int builtObstaclesCount;
        public int staticObstaclesCount;
        public List<int> triangleWalkableRegionIds;
        public List<ConstraintEdge> lastConstraintEdges;
        public LegacyNavMeshBuilder legacyBuilder;
        public FixedPointGridNavMeshBuilder fixedPointBuilder;
        public TiledFixedPointNavMeshBuilder tiledFixedPointBuilder;
        public ManualRandom random;
        public TriangulationGridSearch allTriangulationGridSearch;
        public List<bool> visitedTriangles;
        public bool useHalfedgeHullStorage;
        public bool legacyDerivedArraysDirty;
        public bool lastUpdateWasIncremental;
        public bool lastBuildChanged;
        public bool pathfindingNeedsSync;
        public bool pathfindingCanIncrementalSync;
        public bool flowFieldNeedsSync;
        public bool flowFieldCanIncrementalSync;
        public bool hierarchicalGroupsNeedsSync;
        public bool agentsMoverTriangleCacheDirty;
        public List<int> hullHalfedgePosInComponent;
        public List<int> hullHeP;
        public List<int> hullHeQ;
        public List<List<int>> vertexHullHalfedges;
        public bool collectProfileTimings;
        public NavMeshProfileTimings lastProfileTimings;

        public NavMesh()
        {
            delaunator = new Delaunator();
            constrainautor = new Constrainautor();

            allPoints = new List<Float2>();
            allTriangles = new List<DelaunatorTriangle>();
            allTriangleCentroids = new List<Float2>();
            allEdges = new List<DelaunatorEdge>();
            triangleCoords = new List<float>();
            triangleWalkableNeighbors = new List<int>();

            edgesAroundPointsStarts = new List<int>();
            edgesAroundPointsCounts = new List<int>();
            edgesAroundPointsEntries = new List<int>();
            edgesAroundPointsWriteOffsets = new List<int>();

            unwalkableTriangles = new List<int>();
            unwalkableTrianglesObstacleIndices = new List<int>();
            walkableTriangles = new List<int>();

            trianglesWalkability = new List<int>();
            allToUnwalkableTriangleIndices = new List<int>();
            obstacleIntersections = new List<List<int>>();
            obstacleHullEdges = new List<int>();
            obstacleHullEdgesByObstacles = new List<List<int>>();
            obstacleHullEdgeObstacleIndices = new List<int>();
            hullEdgeTriangulationEdgeToObstacleIndices = new List<int>();
            edgesWalkability = new List<bool>();
            reusableObstacleIndicesToConsider = new List<int>();
            reusableCurrentlyVisitedTriangles = new List<int>();

            smallestHullEdgeSize = 0.0f;
            totalNumberOfWorldBoundCorners = 0;
            builderMode = NavMeshBuilderMode.TILED_FIXED_POINT;
            unwalkableComponentsCount = 0;
            builtObstaclesCount = -1;
            staticObstaclesCount = 0;
            triangleWalkableRegionIds = new List<int>();
            lastConstraintEdges = new List<ConstraintEdge>();

            legacyBuilder = new LegacyNavMeshBuilder();
            fixedPointBuilder = new FixedPointGridNavMeshBuilder();
            tiledFixedPointBuilder = new TiledFixedPointNavMeshBuilder();

            random = new ManualRandom(8);
            allTriangulationGridSearch = new TriangulationGridSearch();
            visitedTriangles = new List<bool>();
            useHalfedgeHullStorage = false;
            legacyDerivedArraysDirty = false;
            lastUpdateWasIncremental = false;
            lastBuildChanged = false;
            pathfindingNeedsSync = true;
            pathfindingCanIncrementalSync = false;
            flowFieldNeedsSync = true;
            flowFieldCanIncrementalSync = false;
            hierarchicalGroupsNeedsSync = true;
            agentsMoverTriangleCacheDirty = true;
            hullHalfedgePosInComponent = new List<int>();
            hullHeP = new List<int>();
            hullHeQ = new List<int>();
            vertexHullHalfedges = new List<List<int>>();
            collectProfileTimings = true;
            lastProfileTimings = new NavMeshProfileTimings();
        }

        public void InvalidateStaticObstacleCache()
        {
            fixedPointBuilder.InvalidateStaticObstacleCache();
            tiledFixedPointBuilder.InvalidateStaticObstacleCache();
        }

        public void MarkFullBuildCompleted(bool resetAgentTriangleCache)
        {
            lastBuildChanged = true;
            pathfindingNeedsSync = true;
            pathfindingCanIncrementalSync = false;
            flowFieldNeedsSync = true;
            flowFieldCanIncrementalSync = false;
            hierarchicalGroupsNeedsSync = true;
            if (resetAgentTriangleCache)
            {
                agentsMoverTriangleCacheDirty = true;
            }
        }

        public void MarkIncrementalUpdateCompleted()
        {
            lastBuildChanged = true;
            if (!pathfindingNeedsSync)
            {
                pathfindingNeedsSync = true;
                pathfindingCanIncrementalSync = true;
            }
            else
            {
                pathfindingCanIncrementalSync = false;
            }
            if (!flowFieldNeedsSync)
            {
                flowFieldNeedsSync = true;
                flowFieldCanIncrementalSync = true;
            }
            else
            {
                flowFieldCanIncrementalSync = false;
            }
            hierarchicalGroupsNeedsSync = true;
        }

        public void SetStaticObstaclesCount(int count)
        {
            if (staticObstaclesCount != count)
            {
                staticObstaclesCount = count;
                InvalidateStaticObstacleCache();
            }
        }

        public void ConfigureStreamingTileGrid(
            float tileSize,
            int tileColsCount,
            int tileRowsCount,
            Float2 worldCenter)
        {
            tiledFixedPointBuilder.ConfigureStreamingTileGrid(
                tileSize,
                tileColsCount,
                tileRowsCount,
                worldCenter);
        }

        public void DisableStreamingTileGrid()
        {
            tiledFixedPointBuilder.DisableStreamingTileGrid();
        }

        public bool UpdateStreamingWorldBounds(Float2 worldCenter, out AABB outBounds)
        {
            return tiledFixedPointBuilder.UpdateStreamingWorldBounds(worldCenter, out outBounds);
        }

        public void EnsureObstacleIntersectionsSize(int componentsCount)
        {
            int cur = obstacleIntersections.Count;
            if (componentsCount < cur)
            {
                obstacleIntersections.RemoveRange(componentsCount, cur - componentsCount);
            }
            else if (componentsCount > cur)
            {
                if (obstacleIntersections.Capacity < componentsCount)
                {
                    obstacleIntersections.Capacity = componentsCount;
                }
                for (int c = cur; c < componentsCount; c++)
                {
                    obstacleIntersections.Add(new List<int>());
                }
            }
            for (int c = 0; c < componentsCount; c++)
            {
                obstacleIntersections[c].Clear();
            }
        }

        public void Create(List<Obstacle> obstacles, float worldSize)
        {
            Create(obstacles, worldSize, "");
        }

        public void Create(List<Obstacle> obstacles, float worldSize, string reason)
        {
            float halfWorldSize = 0.5f * worldSize;
            AABB bounds = new AABB
            {
                minX = -halfWorldSize,
                maxX = halfWorldSize,
                minY = -halfWorldSize,
                maxY = halfWorldSize
            };
            Create(obstacles, bounds, reason);
        }

        public void Create(List<Obstacle> obstacles, AABB bounds)
        {
            Create(obstacles, bounds, "");
        }

        public void Create(List<Obstacle> obstacles, AABB bounds, string reason)
        {
            worldBounds = bounds;
            if (collectProfileTimings)
            {
                lastProfileTimings.Clear();
            }
            Stopwatch stopwatch = null;
            double ticksToMs = 0.0;
            double tInitial = 0.0;
            double tAddObstacles = 0.0;
            double tDelaunator = 0.0;
            double tConstrainautor = 0.0;
            double tAllTriangleBounds = 0.0;
            double tCalculateTriangleCentroids = 0.0;
            double tCalculateEdgesAroundPointsMap = 0.0;
            double tFindWalkableEdges = 0.0;
            double tDone = 0.0;
            if (collectProfileTimings)
            {
                stopwatch = Stopwatch.StartNew();
                ticksToMs = 1000.0 / Stopwatch.Frequency;
                tInitial = stopwatch.ElapsedTicks * ticksToMs;
            }

            if (builderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
            {
                totalNumberOfWorldBoundCorners = 0;
                int builtUnwalkableComponentsCount = 0;
                int buildResult = tiledFixedPointBuilder.BuildSlotted(
                    obstacles,
                    bounds,
                    staticObstaclesCount,
                    reason,
                    delaunator,
                    allPoints,
                    trianglesWalkability,
                    edgesWalkability,
                    triangleWalkableRegionIds,
                    triangleCoords,
                    allTriangleCentroids,
                    out builtUnwalkableComponentsCount);

                if (buildResult == 0)
                {
                    builtObstaclesCount = obstacles.Count;
                    lastBuildChanged = false;
                    return;
                }

                unwalkableComponentsCount = builtUnwalkableComponentsCount;
                if (collectProfileTimings)
                {
                    tAddObstacles = stopwatch.ElapsedTicks * ticksToMs;
                }

                FinalizeTiledBuild();
                builtObstaclesCount = obstacles.Count;

                if (collectProfileTimings)
                {
                    tDone = stopwatch.ElapsedTicks * ticksToMs;
                    lastProfileTimings.hasSample = true;
                    lastProfileTimings.allPointsCount = GetActivePointsCount();
                    lastProfileTimings.addObstaclesWithConstraintsMs = tAddObstacles - tInitial;
                    lastProfileTimings.resolveObstacleHullEdgesMs = tDone - tAddObstacles;
                    lastProfileTimings.totalMs = tDone - tInitial;
                }
                return;
            }

            if (builderMode == NavMeshBuilderMode.FIXED_POINT_GRID)
            {
                tiledFixedPointBuilder.ClearSlottedState();
                useHalfedgeHullStorage = false;
                legacyDerivedArraysDirty = false;
                lastUpdateWasIncremental = false;
                totalNumberOfWorldBoundCorners = 0;
                fixedPointBuilder.BuildArrangement(
                    obstacles,
                    bounds,
                    staticObstaclesCount,
                    allPoints,
                    lastConstraintEdges,
                    out totalNumberOfWorldBoundCorners);
                if (collectProfileTimings)
                {
                    tAddObstacles = stopwatch.ElapsedTicks * ticksToMs;
                }

                delaunator.Create(allPoints);
                delaunator.ClearTemporaryLists();
                if (collectProfileTimings)
                {
                    tDelaunator = stopwatch.ElapsedTicks * ticksToMs;
                }

                constrainautor.Create(delaunator, lastConstraintEdges, reason);
                if (collectProfileTimings)
                {
                    tConstrainautor = stopwatch.ElapsedTicks * ticksToMs;
                }

                delaunator.GetTriangles(allTriangles);
                delaunator.GetEdges(allEdges);

                CalculateTriangleCoords();
                if (collectProfileTimings)
                {
                    tAllTriangleBounds = stopwatch.ElapsedTicks * ticksToMs;
                }
                CalculateTriangleCentroidsArrayOnly();
                if (collectProfileTimings)
                {
                    tCalculateTriangleCentroids = stopwatch.ElapsedTicks * ticksToMs;
                }
                CalculateEdgesAroundPointsMap();
                if (collectProfileTimings)
                {
                    tCalculateEdgesAroundPointsMap = stopwatch.ElapsedTicks * ticksToMs;
                }

                unwalkableComponentsCount = fixedPointBuilder.ResolveWalkabilityAndComponents(
                    delaunator,
                    constrainautor.consd,
                    allPoints,
                    trianglesWalkability,
                    edgesWalkability,
                    triangleWalkableRegionIds);
                constrainautor.ClearTemporaryListsKeepConstrainedEdges();
                if (collectProfileTimings)
                {
                    tFindWalkableEdges = stopwatch.ElapsedTicks * ticksToMs;
                }

                FinalizeNonTiledBuild(obstacles, true, true, true);
                if (collectProfileTimings)
                {
                    tDone = stopwatch.ElapsedTicks * ticksToMs;
                    lastProfileTimings.hasSample = true;
                    lastProfileTimings.allPointsCount = GetActivePointsCount();
                    lastProfileTimings.addObstaclesWithConstraintsMs = tAddObstacles - tInitial;
                    lastProfileTimings.delaunatorMs = tDelaunator - tAddObstacles;
                    lastProfileTimings.constrainautorMs = tConstrainautor - tDelaunator;
                    lastProfileTimings.allTriangleBoundsMs = tAllTriangleBounds - tConstrainautor;
                    lastProfileTimings.calculateTriangleCentroidsMs = tCalculateTriangleCentroids - tAllTriangleBounds;
                    lastProfileTimings.calculateEdgesAroundPointsMapMs = tCalculateEdgesAroundPointsMap - tCalculateTriangleCentroids;
                    lastProfileTimings.findWalkableEdgesMs = tFindWalkableEdges - tCalculateEdgesAroundPointsMap;
                    lastProfileTimings.resolveObstacleHullEdgesMs = tDone - tFindWalkableEdges;
                    lastProfileTimings.totalMs = tDone - tInitial;
                }
                return;
            }

            tiledFixedPointBuilder.ClearSlottedState();
            useHalfedgeHullStorage = false;
            legacyDerivedArraysDirty = false;
            lastUpdateWasIncremental = false;
            triangleWalkableRegionIds.Clear();
            unwalkableComponentsCount = obstacles.Count;
            lastConstraintEdges.Clear();
            legacyBuilder.BuildArrangement(
                obstacles,
                bounds,
                allPoints,
                lastConstraintEdges,
                obstacleIntersections,
                out totalNumberOfWorldBoundCorners);
            if (collectProfileTimings)
            {
                tAddObstacles = stopwatch.ElapsedTicks * ticksToMs;
            }

            delaunator.Create(allPoints);
            delaunator.ClearTemporaryLists();
            if (collectProfileTimings)
            {
                tDelaunator = stopwatch.ElapsedTicks * ticksToMs;
            }

            constrainautor.Create(delaunator, lastConstraintEdges, reason);
            constrainautor.ClearTemporaryLists();
            if (collectProfileTimings)
            {
                tConstrainautor = stopwatch.ElapsedTicks * ticksToMs;
            }

            delaunator.GetTriangles(allTriangles);
            delaunator.GetEdges(allEdges);

            CalculateTriangleCoords();
            if (collectProfileTimings)
            {
                tAllTriangleBounds = stopwatch.ElapsedTicks * ticksToMs;
            }

            legacyBuilder.CalculateTriangleCentroids(delaunator, allPoints, allTriangles, allTriangleCentroids);
            if (collectProfileTimings)
            {
                tCalculateTriangleCentroids = stopwatch.ElapsedTicks * ticksToMs;
            }
            CalculateEdgesAroundPointsMap();
            if (collectProfileTimings)
            {
                tCalculateEdgesAroundPointsMap = stopwatch.ElapsedTicks * ticksToMs;
            }
            legacyBuilder.FindWalkableEdges(
                obstacles,
                worldBounds,
                delaunator,
                allPoints,
                allTriangles,
                allEdges,
                allTriangleCentroids,
                totalNumberOfWorldBoundCorners,
                trianglesWalkability,
                edgesWalkability);
            if (collectProfileTimings)
            {
                tFindWalkableEdges = stopwatch.ElapsedTicks * ticksToMs;
            }
            FinalizeNonTiledBuild(obstacles, true, true, false);
            if (collectProfileTimings)
            {
                tDone = stopwatch.ElapsedTicks * ticksToMs;
                lastProfileTimings.hasSample = true;
                lastProfileTimings.allPointsCount = GetActivePointsCount();
                lastProfileTimings.addObstaclesWithConstraintsMs = tAddObstacles - tInitial;
                lastProfileTimings.delaunatorMs = tDelaunator - tAddObstacles;
                lastProfileTimings.constrainautorMs = tConstrainautor - tDelaunator;
                lastProfileTimings.allTriangleBoundsMs = tAllTriangleBounds - tConstrainautor;
                lastProfileTimings.calculateTriangleCentroidsMs = tCalculateTriangleCentroids - tAllTriangleBounds;
                lastProfileTimings.calculateEdgesAroundPointsMapMs = tCalculateEdgesAroundPointsMap - tCalculateTriangleCentroids;
                lastProfileTimings.findWalkableEdgesMs = tFindWalkableEdges - tCalculateEdgesAroundPointsMap;
                lastProfileTimings.resolveObstacleHullEdgesMs = tDone - tFindWalkableEdges;
                lastProfileTimings.totalMs = tDone - tInitial;
            }
        }

        public void FinalizeTiledBuild()
        {
            useHalfedgeHullStorage = true;
            legacyDerivedArraysDirty = true;
            int curInterCount = obstacleIntersections.Count;
            if (curInterCount < unwalkableComponentsCount)
            {
                if (obstacleIntersections.Capacity < unwalkableComponentsCount)
                {
                    obstacleIntersections.Capacity = unwalkableComponentsCount;
                }
                for (int c = curInterCount; c < unwalkableComponentsCount; c++)
                {
                    obstacleIntersections.Add(new List<int>());
                }
            }

            if (!tiledFixedPointBuilder.lastBuildWasIncremental)
            {
                lastUpdateWasIncremental = false;
                for (int c = 0; c < unwalkableComponentsCount; c++)
                {
                    obstacleIntersections[c].Clear();
                }
                RebuildHalfedgeHullStorageFull();
                int triCap = trianglesWalkability.Count;
                visitedTriangles.Resize(triCap);
                for (int i = 0; i < triCap; i++)
                {
                    visitedTriangles[i] = false;
                }
                MarkFullBuildCompleted(true);
            }
            else
            {
                lastUpdateWasIncremental = true;
                ApplyIncrementalTiledPostProcess();
                int triCap = trianglesWalkability.Count;
                if (visitedTriangles.Count < triCap)
                {
                    visitedTriangles.Resize(triCap, false);
                }
                MarkIncrementalUpdateCompleted();
            }
        }

        public void FinalizeNonTiledBuild(
            List<Obstacle> obstacles,
            bool buildSearchAndVisited,
            bool resetAgentTriangleCache,
            bool clearObstacleIntersections)
        {
            if (clearObstacleIntersections)
            {
                EnsureObstacleIntersectionsSize(unwalkableComponentsCount);
            }

            FindWalkableTriangles(obstacles);
            ResolveObstacleHullEdgesForComponentCount(unwalkableComponentsCount);
            CalculateHullEdgeTriangulationEdgeToObstacleIndices();
            CalculateSizeOfSmallestHullEdge();
            if (buildSearchAndVisited)
            {
                CreateTriangulationSearch();
                CreateVisitedTriangles();
                builtObstaclesCount = obstacles.Count;
            }
            MarkFullBuildCompleted(resetAgentTriangleCache);
        }

        public void UpdateWalkabilityOnly(List<Obstacle> obstacles)
        {
            UpdateWalkabilityOnly(obstacles, "");
        }

        public void UpdateWalkabilityOnly(List<Obstacle> obstacles, string reason)
        {
            if (obstacles.Count != builtObstaclesCount ||
                (!useHalfedgeHullStorage && allTriangles.Count == 0) ||
                (useHalfedgeHullStorage && !tiledFixedPointBuilder.slottedMeshValid))
            {
                Create(obstacles, worldBounds, reason);
                return;
            }

            if (collectProfileTimings)
            {
                lastProfileTimings.Clear();
            }
            Stopwatch stopwatch = null;
            double ticksToMs = 0.0;
            double tInitial = 0.0;
            double tFindWalkableEdges = 0.0;
            double tDone = 0.0;
            if (collectProfileTimings)
            {
                stopwatch = Stopwatch.StartNew();
                ticksToMs = 1000.0 / Stopwatch.Frequency;
                tInitial = stopwatch.ElapsedTicks * ticksToMs;
            }

            if (builderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
            {
                int builtUnwalkableComponentsCount = 0;
                int buildResult = tiledFixedPointBuilder.UpdateWalkabilityOnlySlotted(
                    obstacles,
                    staticObstaclesCount,
                    reason,
                    delaunator,
                    allPoints,
                    trianglesWalkability,
                    edgesWalkability,
                    triangleWalkableRegionIds,
                    triangleCoords,
                    allTriangleCentroids,
                    out builtUnwalkableComponentsCount);

                if (buildResult == 0)
                {
                    lastBuildChanged = false;
                    return;
                }

                unwalkableComponentsCount = builtUnwalkableComponentsCount;
                if (collectProfileTimings)
                {
                    tFindWalkableEdges = stopwatch.ElapsedTicks * ticksToMs;
                }

                FinalizeTiledBuild();
                if (collectProfileTimings)
                {
                    tDone = stopwatch.ElapsedTicks * ticksToMs;
                    lastProfileTimings.hasSample = true;
                    lastProfileTimings.allPointsCount = GetActivePointsCount();
                    lastProfileTimings.findWalkableEdgesMs = tFindWalkableEdges - tInitial;
                    lastProfileTimings.resolveObstacleHullEdgesMs = tDone - tFindWalkableEdges;
                    lastProfileTimings.totalMs = tDone - tInitial;
                }
                return;
            }

            if (builderMode == NavMeshBuilderMode.FIXED_POINT_GRID)
            {
                fixedPointBuilder.ApplyDynamicObstacleStates(obstacles);
                unwalkableComponentsCount = fixedPointBuilder.ResolveWalkabilityAndComponents(
                    delaunator,
                    constrainautor.consd,
                    allPoints,
                    trianglesWalkability,
                    edgesWalkability,
                    triangleWalkableRegionIds);
                if (collectProfileTimings)
                {
                    tFindWalkableEdges = stopwatch.ElapsedTicks * ticksToMs;
                }

                FinalizeNonTiledBuild(obstacles, false, false, true);
            }
            else
            {
                unwalkableComponentsCount = obstacles.Count;
                legacyBuilder.FindWalkableEdges(
                    obstacles,
                    worldBounds,
                    delaunator,
                    allPoints,
                    allTriangles,
                    allEdges,
                    allTriangleCentroids,
                    totalNumberOfWorldBoundCorners,
                    trianglesWalkability,
                    edgesWalkability);
                if (collectProfileTimings)
                {
                    tFindWalkableEdges = stopwatch.ElapsedTicks * ticksToMs;
                }
                FinalizeNonTiledBuild(obstacles, false, false, false);
            }

            if (collectProfileTimings)
            {
                tDone = stopwatch.ElapsedTicks * ticksToMs;
                lastProfileTimings.hasSample = true;
                lastProfileTimings.allPointsCount = GetActivePointsCount();
                lastProfileTimings.findWalkableEdgesMs = tFindWalkableEdges - tInitial;
                lastProfileTimings.resolveObstacleHullEdgesMs = tDone - tFindWalkableEdges;
                lastProfileTimings.totalMs = tDone - tInitial;
            }
        }

        public void AddObstaclesWithConstraints(
            List<Obstacle> obstacles,
            List<ConstraintEdge> constraintEdges,
            List<Float2> newPoints,
            List<int> newObstacleWalkablityIndices,
            List<List<int>> outObstacleIntersections,
            List<bool> newIsObstacleCornerIntersectingWithWorldBounds)
        {
            legacyBuilder.AddObstaclesWithConstraints(
                obstacles,
                constraintEdges,
                newPoints,
                newObstacleWalkablityIndices,
                outObstacleIntersections,
                newIsObstacleCornerIntersectingWithWorldBounds);
        }

        public void FindWalkableTriangles(List<Obstacle> obstacles)
        {
            unwalkableTriangles.Clear();
            walkableTriangles.Clear();
            unwalkableTrianglesObstacleIndices.Clear();

            int allTrianglesCount = allTriangles.Count;
            int halfedgesCount = delaunator.halfedges.Count;
            allToUnwalkableTriangleIndices.Resize(allTrianglesCount);
            triangleWalkableNeighbors.Resize(allTrianglesCount * 3);

            for (int i = 0; i < allTrianglesCount; i++)
            {
                int obstacleIndex = trianglesWalkability[i];
                int neighborBase = 3 * i;

                if (obstacleIndex != -1)
                {
                    allToUnwalkableTriangleIndices[i] = unwalkableTriangles.Count;
                    unwalkableTriangles.Add(i);
                    unwalkableTrianglesObstacleIndices.Add(obstacleIndex);
                    triangleWalkableNeighbors[neighborBase] = -1;
                    triangleWalkableNeighbors[neighborBase + 1] = -1;
                    triangleWalkableNeighbors[neighborBase + 2] = -1;
                }
                else
                {
                    allToUnwalkableTriangleIndices[i] = -1;
                    walkableTriangles.Add(i);
                    for (int k = 0; k < 3; k++)
                    {
                        int adj = -1;
                        int edgeIdx = neighborBase + k;
                        if (edgeIdx < halfedgesCount)
                        {
                            int opposite = delaunator.halfedges[edgeIdx];
                            if (opposite >= 0)
                            {
                                int candidate = Delaunator.TriangleOfEdge(opposite);
                                if (candidate >= 0 && candidate < allTrianglesCount && trianglesWalkability[candidate] == -1)
                                {
                                    adj = candidate;
                                }
                            }
                        }
                        triangleWalkableNeighbors[neighborBase + k] = adj;
                    }
                }
            }
        }

        public void CalculateSizeOfSmallestHullEdge()
        {
            smallestHullEdgeSize = worldBounds.maxX - worldBounds.minX;

            int obstacleHullEdgesCount = obstacleHullEdges.Count;
            for (int i = 0; i < obstacleHullEdgesCount; i++)
            {
                int edgeIndex = obstacleHullEdges[i];
                int p = allEdges[edgeIndex].p;
                int q = allEdges[edgeIndex].q;

                float edgeSize = (allPoints[p] - allPoints[q]).Length();

                smallestHullEdgeSize = MathUtils.Min(smallestHullEdgeSize, edgeSize);
            }
        }

        public void CalculateTriangleCoords()
        {
            int allTrianglesCount = allTriangles.Count;
            triangleCoords.Resize(allTrianglesCount * 6);

            for (int i = 0; i < allTrianglesCount; i++)
            {
                int e0 = 3 * i;
                Float2 p0 = allPoints[delaunator.triangles[e0]];
                Float2 p1 = allPoints[delaunator.triangles[e0 + 1]];
                Float2 p2 = allPoints[delaunator.triangles[e0 + 2]];

                int coordBase = 6 * i;
                triangleCoords[coordBase] = p0.x;
                triangleCoords[coordBase + 1] = p0.y;
                triangleCoords[coordBase + 2] = p1.x;
                triangleCoords[coordBase + 3] = p1.y;
                triangleCoords[coordBase + 4] = p2.x;
                triangleCoords[coordBase + 5] = p2.y;
            }
        }

        public void CalculateTriangleCentroidsArrayOnly()
        {
            int allTrianglesCount = allTriangles.Count;
            allTriangleCentroids.Resize(allTrianglesCount);
            float oneThird = 1.0f / 3.0f;
            for (int i = 0; i < allTrianglesCount; i++)
            {
                int e0 = 3 * i;
                Float2 p1 = allPoints[delaunator.triangles[e0]];
                Float2 p2 = allPoints[delaunator.triangles[e0 + 1]];
                Float2 p3 = allPoints[delaunator.triangles[e0 + 2]];
                allTriangleCentroids[i] = (p1 + p2 + p3) * oneThird;
            }
        }

        public void CreateTriangulationSearch()
        {
            int trianglesCount = allTriangles.Count;
            int resolution = MathUtils.Clamp((int)MathUtils.Sqrt((float)trianglesCount * 2.0f), 4, 40);

            AABB triangulationGridBounds = new AABB
            {
                minX = worldBounds.minX - 1.0f,
                maxX = worldBounds.maxX + 1.0f,
                minY = worldBounds.minY - 1.0f,
                maxY = worldBounds.maxY + 1.0f
            };

            allTriangulationGridSearch.BeginCreate(triangulationGridBounds, resolution);

            for (int i = 0; i < trianglesCount; i++)
            {
                int e0 = 3 * i;
                Float2 p1 = allPoints[delaunator.triangles[e0]];
                Float2 p2 = allPoints[delaunator.triangles[e0 + 1]];
                Float2 p3 = allPoints[delaunator.triangles[e0 + 2]];

                allTriangulationGridSearch.RasterizeTriangle(i, p1, p2, p3);
            }

            allTriangulationGridSearch.FinishCreate();
        }

        public void CalculateEdgesAroundPointsMap()
        {
            int allPointsCount = allPoints.Count;
            edgesAroundPointsCounts.Resize(allPointsCount);
            edgesAroundPointsStarts.Resize(allPointsCount);
            edgesAroundPointsWriteOffsets.Resize(allPointsCount);

            for (int i = 0; i < allPointsCount; i++)
            {
                edgesAroundPointsCounts[i] = 0;
            }

            int allEdgesCount = allEdges.Count;
            for (int i = 0; i < allEdgesCount; i++)
            {
                edgesAroundPointsCounts[allEdges[i].p]++;
                edgesAroundPointsCounts[allEdges[i].q]++;
            }

            int runningStart = 0;
            for (int i = 0; i < allPointsCount; i++)
            {
                edgesAroundPointsStarts[i] = runningStart;
                edgesAroundPointsWriteOffsets[i] = runningStart;
                runningStart += edgesAroundPointsCounts[i];
            }

            edgesAroundPointsEntries.Resize(runningStart);

            for (int i = 0; i < allEdgesCount; i++)
            {
                int p = allEdges[i].p;
                int q = allEdges[i].q;

                int writeP = edgesAroundPointsWriteOffsets[p];
                edgesAroundPointsWriteOffsets[p] = writeP + 1;
                edgesAroundPointsEntries[writeP] = i;

                int writeQ = edgesAroundPointsWriteOffsets[q];
                edgesAroundPointsWriteOffsets[q] = writeQ + 1;
                edgesAroundPointsEntries[writeQ] = i;
            }
        }

        public void CalculateHullEdgeTriangulationEdgeToObstacleIndices()
        {
            int edgesLength = delaunator.trianglesLen;
            hullEdgeTriangulationEdgeToObstacleIndices.Resize(edgesLength);
            for (int i = 0; i < edgesLength; i++)
            {
                hullEdgeTriangulationEdgeToObstacleIndices[i] = -1;
            }

            int obstacleHullEdgesCount = obstacleHullEdges.Count;
            for (int i = 0; i < obstacleHullEdgesCount; i++)
            {
                int edgeIndex = obstacleHullEdges[i];
                hullEdgeTriangulationEdgeToObstacleIndices[allEdges[edgeIndex].index] = obstacleHullEdgeObstacleIndices[i];
            }
        }

        public void CreateVisitedTriangles()
        {
            int allTrianglesCount = allTriangles.Count;
            visitedTriangles.Resize(allTrianglesCount);
            for (int i = 0; i < allTrianglesCount; i++)
            {
                visitedTriangles[i] = false;
            }
        }

        public void ResolveObstacleHullEdges(List<Obstacle> obstacles)
        {
            ResolveObstacleHullEdgesForComponentCount(obstacles.Count);
        }

        public void ResolveObstacleHullEdgesForComponentCount(int componentsCount)
        {
            obstacleHullEdges.Clear();
            int cur = obstacleHullEdgesByObstacles.Count;
            if (componentsCount < cur)
            {
                obstacleHullEdgesByObstacles.RemoveRange(componentsCount, cur - componentsCount);
            }
            else if (componentsCount > cur)
            {
                if (obstacleHullEdgesByObstacles.Capacity < componentsCount)
                {
                    obstacleHullEdgesByObstacles.Capacity = componentsCount;
                }
                for (int i = cur; i < componentsCount; i++)
                {
                    obstacleHullEdgesByObstacles.Add(new List<int>());
                }
            }
            obstacleHullEdgeObstacleIndices.Clear();

            for (int i = 0; i < componentsCount; i++)
            {
                obstacleHullEdgesByObstacles[i].Clear();
            }

            int allEdgesCount = allEdges.Count;
            for (int i = 0; i < allEdgesCount; i++)
            {
                int e = allEdges[i].index;
                int opposite = delaunator.halfedges[e];
                if (opposite >= 0)
                {
                    int triangle = Delaunator.TriangleOfEdge(e);
                    int nextTriangle = Delaunator.TriangleOfEdge(opposite);

                    if (trianglesWalkability[triangle] >= 0 && trianglesWalkability[nextTriangle] == -1)
                    {
                        int obstacleIndex = trianglesWalkability[triangle];
                        if (obstacleIndex < componentsCount)
                        {
                            obstacleHullEdges.Add(i);
                            obstacleHullEdgesByObstacles[obstacleIndex].Add(i);
                            obstacleHullEdgeObstacleIndices.Add(obstacleIndex);
                        }
                    }
                    else if (trianglesWalkability[triangle] == -1 && trianglesWalkability[nextTriangle] >= 0)
                    {
                        int obstacleIndex = trianglesWalkability[nextTriangle];
                        if (obstacleIndex < componentsCount)
                        {
                            obstacleHullEdges.Add(i);
                            obstacleHullEdgesByObstacles[obstacleIndex].Add(i);
                            obstacleHullEdgeObstacleIndices.Add(obstacleIndex);
                        }
                    }
                }
            }
        }

        public void EnsureHullStorageCapacity(int heCount, int pointsCount, int componentsCount)
        {
            if (hullEdgeTriangulationEdgeToObstacleIndices.Count < heCount)
            {
                hullEdgeTriangulationEdgeToObstacleIndices.Resize(heCount, -1);
            }
            if (hullHalfedgePosInComponent.Count < heCount)
            {
                hullHalfedgePosInComponent.Resize(heCount, -1);
            }
            if (hullHeP.Count < heCount)
            {
                hullHeP.Resize(heCount, -1);
            }
            if (hullHeQ.Count < heCount)
            {
                hullHeQ.Resize(heCount, -1);
            }
            int curPts = vertexHullHalfedges.Count;
            if (curPts < pointsCount)
            {
                if (vertexHullHalfedges.Capacity < pointsCount)
                {
                    vertexHullHalfedges.Capacity = pointsCount;
                }
                for (int i = curPts; i < pointsCount; i++)
                {
                    vertexHullHalfedges.Add(new List<int>());
                }
            }
            int curComps = obstacleHullEdgesByObstacles.Count;
            if (curComps < componentsCount)
            {
                if (obstacleHullEdgesByObstacles.Capacity < componentsCount)
                {
                    obstacleHullEdgesByObstacles.Capacity = componentsCount;
                }
                for (int i = curComps; i < componentsCount; i++)
                {
                    obstacleHullEdgesByObstacles.Add(new List<int>());
                }
            }
        }

        public void AddHullHalfedge(int e, int compId)
        {
            if (e < 0 || e >= delaunator.trianglesLen || compId < 0 || compId >= unwalkableComponentsCount)
            {
                return;
            }
            int existing = hullEdgeTriangulationEdgeToObstacleIndices[e];
            if (existing == compId)
            {
                return;
            }
            if (existing != -1)
            {
                RemoveHullHalfedge(e);
            }
            int p = delaunator.triangles[e];
            int q = delaunator.triangles[Delaunator.NextHalfedge(e)];
            if (p < 0 || q < 0)
            {
                return;
            }
            int pos = obstacleHullEdgesByObstacles[compId].Count;
            obstacleHullEdgesByObstacles[compId].Add(e);
            hullHalfedgePosInComponent[e] = pos;
            hullEdgeTriangulationEdgeToObstacleIndices[e] = compId;
            hullHeP[e] = p;
            hullHeQ[e] = q;
            vertexHullHalfedges[p].Add(e);
            vertexHullHalfedges[q].Add(e);
        }

        public void RemoveHullHalfedge(int e)
        {
            if (e < 0 || e >= hullEdgeTriangulationEdgeToObstacleIndices.Count)
            {
                return;
            }
            int compId = hullEdgeTriangulationEdgeToObstacleIndices[e];
            if (compId == -1)
            {
                return;
            }
            if (compId >= 0 && compId < obstacleHullEdgesByObstacles.Count)
            {
                int pos = hullHalfedgePosInComponent[e];
                int lastIdx = obstacleHullEdgesByObstacles[compId].Count - 1;
                if (pos >= 0 && pos <= lastIdx)
                {
                    if (pos != lastIdx)
                    {
                        int movedE = obstacleHullEdgesByObstacles[compId][lastIdx];
                        obstacleHullEdgesByObstacles[compId][pos] = movedE;
                        hullHalfedgePosInComponent[movedE] = pos;
                    }
                    obstacleHullEdgesByObstacles[compId].RemoveAt(lastIdx);
                }
            }
            int p = hullHeP[e];
            int q = hullHeQ[e];
            if (p >= 0 && p < vertexHullHalfedges.Count)
            {
                List<int> pList = vertexHullHalfedges[p];
                int pCount = pList.Count;
                for (int i = 0; i < pCount; i++)
                {
                    if (pList[i] == e)
                    {
                        if (i != pCount - 1)
                        {
                            pList[i] = pList[pCount - 1];
                        }
                        pList.RemoveAt(pCount - 1);
                        break;
                    }
                }
            }
            if (q >= 0 && q < vertexHullHalfedges.Count)
            {
                List<int> qList = vertexHullHalfedges[q];
                int qCount = qList.Count;
                for (int i = 0; i < qCount; i++)
                {
                    if (qList[i] == e)
                    {
                        if (i != qCount - 1)
                        {
                            qList[i] = qList[qCount - 1];
                        }
                        qList.RemoveAt(qCount - 1);
                        break;
                    }
                }
            }
            hullEdgeTriangulationEdgeToObstacleIndices[e] = -1;
            hullHalfedgePosInComponent[e] = -1;
            hullHeP[e] = -1;
            hullHeQ[e] = -1;
        }

        public void RebuildHalfedgeHullStorageFull()
        {
            int heCount = delaunator.trianglesLen;
            int pointsCount = allPoints.Count;
            int compCount = unwalkableComponentsCount;

            hullEdgeTriangulationEdgeToObstacleIndices.Resize(heCount);
            hullHalfedgePosInComponent.Resize(heCount);
            hullHeP.Resize(heCount);
            hullHeQ.Resize(heCount);
            for (int e = 0; e < heCount; e++)
            {
                hullEdgeTriangulationEdgeToObstacleIndices[e] = -1;
                hullHalfedgePosInComponent[e] = -1;
                hullHeP[e] = -1;
                hullHeQ[e] = -1;
            }
            int curPts = vertexHullHalfedges.Count;
            if (pointsCount < curPts)
            {
                vertexHullHalfedges.RemoveRange(pointsCount, curPts - pointsCount);
            }
            else if (pointsCount > curPts)
            {
                if (vertexHullHalfedges.Capacity < pointsCount)
                {
                    vertexHullHalfedges.Capacity = pointsCount;
                }
                for (int i = curPts; i < pointsCount; i++)
                {
                    vertexHullHalfedges.Add(new List<int>());
                }
            }
            for (int v = 0; v < pointsCount; v++)
            {
                vertexHullHalfedges[v].Clear();
            }
            int curComps = obstacleHullEdgesByObstacles.Count;
            if (compCount < curComps)
            {
                obstacleHullEdgesByObstacles.RemoveRange(compCount, curComps - compCount);
            }
            else if (compCount > curComps)
            {
                if (obstacleHullEdgesByObstacles.Capacity < compCount)
                {
                    obstacleHullEdgesByObstacles.Capacity = compCount;
                }
                for (int i = curComps; i < compCount; i++)
                {
                    obstacleHullEdgesByObstacles.Add(new List<int>());
                }
            }
            for (int c = 0; c < compCount; c++)
            {
                obstacleHullEdgesByObstacles[c].Clear();
            }
            obstacleHullEdges.Clear();
            obstacleHullEdgeObstacleIndices.Clear();
            triangleWalkableNeighbors.Clear();

            smallestHullEdgeSize = worldBounds.maxX - worldBounds.minX;
            int triCount = heCount / 3;
            for (int t = 0; t < triCount; t++)
            {
                int wa = trianglesWalkability[t];
                if (wa >= 0)
                {
                    int e0 = t * 3;
                    for (int k = 0; k < 3; k++)
                    {
                        int e = e0 + k;
                        int opp = delaunator.halfedges[e];
                        if (opp >= 0)
                        {
                            int wb = trianglesWalkability[opp / 3];
                            if (wb == -1)
                            {
                                AddHullHalfedge(e, wa);
                                int p = delaunator.triangles[e];
                                int q = delaunator.triangles[Delaunator.NextHalfedge(e)];
                                float edgeSize = (allPoints[p] - allPoints[q]).Length();
                                smallestHullEdgeSize = MathUtils.Min(smallestHullEdgeSize, edgeSize);
                            }
                        }
                    }
                }
            }
        }

        public void ApplyIncrementalTiledPostProcess()
        {
            EnsureHullStorageCapacity(delaunator.trianglesLen, allPoints.Count, unwalkableComponentsCount);
            triangleWalkableNeighbors.Clear();

            int remCount = tiledFixedPointBuilder.lastRemovedTriangles.Count;
            for (int i = 0; i < remCount; i++)
            {
                int tri = tiledFixedPointBuilder.lastRemovedTriangles[i];
                int e0 = tri * 3;
                RemoveHullHalfedge(e0);
                RemoveHullHalfedge(e0 + 1);
                RemoveHullHalfedge(e0 + 2);
            }

            int triCap = trianglesWalkability.Count;
            int addCount = tiledFixedPointBuilder.lastAddedTriangles.Count;
            for (int i = 0; i < addCount; i++)
            {
                int tri = tiledFixedPointBuilder.lastAddedTriangles[i];
                if (tri >= 0 && tri < triCap)
                {
                    int wa = trianglesWalkability[tri];
                    if (wa != -2)
                    {
                        int e0 = tri * 3;
                        for (int k = 0; k < 3; k++)
                        {
                            int e = e0 + k;
                            int opp = delaunator.halfedges[e];
                            if (opp >= 0)
                            {
                                int wb = trianglesWalkability[opp / 3];
                                if (wa >= 0 && wb == -1)
                                {
                                    RemoveHullHalfedge(opp);
                                    AddHullHalfedge(e, wa);
                                }
                                else if (wa == -1 && wb >= 0)
                                {
                                    RemoveHullHalfedge(e);
                                    AddHullHalfedge(opp, wb);
                                }
                                else
                                {
                                    RemoveHullHalfedge(e);
                                    RemoveHullHalfedge(opp);
                                }
                            }
                            else
                            {
                                RemoveHullHalfedge(e);
                            }
                        }
                    }
                }
            }
        }

        public void EnsureLegacyDerivedArrays()
        {
            if (!useHalfedgeHullStorage || !legacyDerivedArraysDirty)
            {
                return;
            }
            delaunator.GetTriangles(allTriangles);
            delaunator.GetEdges(allEdges);
            if (builderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
            {
                tiledFixedPointBuilder.CollectConstraintEdges(delaunator, lastConstraintEdges);
            }
            walkableTriangles.Clear();
            unwalkableTriangles.Clear();
            unwalkableTrianglesObstacleIndices.Clear();
            int triCap = trianglesWalkability.Count;
            allToUnwalkableTriangleIndices.Resize(triCap);
            for (int t = 0; t < triCap; t++)
            {
                allToUnwalkableTriangleIndices[t] = -1;
            }
            for (int t = 0; t < triCap; t++)
            {
                int w = trianglesWalkability[t];
                if (w == -1)
                {
                    walkableTriangles.Add(t);
                }
                else if (w >= 0)
                {
                    allToUnwalkableTriangleIndices[t] = unwalkableTriangles.Count;
                    unwalkableTriangles.Add(t);
                    unwalkableTrianglesObstacleIndices.Add(w);
                }
            }
            legacyDerivedArraysDirty = false;
        }

        public int GetActivePointsCount()
        {
            if (useHalfedgeHullStorage && builderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
            {
                return tiledFixedPointBuilder.activePointsCount;
            }
            return allPoints.Count;
        }

        public int GetActiveTrianglesCount()
        {
            if (useHalfedgeHullStorage && builderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
            {
                return tiledFixedPointBuilder.activeTrianglesCount;
            }
            return allTriangles.Count;
        }

        public int GetActiveWalkableTrianglesCount()
        {
            if (useHalfedgeHullStorage && builderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
            {
                return tiledFixedPointBuilder.activeWalkableTrianglesCount;
            }
            return walkableTriangles.Count;
        }

        public int GetActiveEdgesCount()
        {
            if (useHalfedgeHullStorage && builderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
            {
                return tiledFixedPointBuilder.activeEdgesCount;
            }
            return allEdges.Count;
        }

        public int FindTriangleForPoint(Float2 point)
        {
            if (builderMode == NavMeshBuilderMode.TILED_FIXED_POINT &&
                tiledFixedPointBuilder.slottedMeshValid &&
                tiledFixedPointBuilder.hasGrid &&
                tiledFixedPointBuilder.tiles.Count > 0)
            {
                return tiledFixedPointBuilder.FindTriangleForPoint(point, triangleCoords, trianglesWalkability);
            }
            return allTriangulationGridSearch.FindTriangleForPoint(point, delaunator, allPoints);
        }

        public int FindWalkableTriangleForPoint(Float2 point)
        {
            if (builderMode == NavMeshBuilderMode.TILED_FIXED_POINT &&
                tiledFixedPointBuilder.slottedMeshValid &&
                tiledFixedPointBuilder.hasGrid &&
                tiledFixedPointBuilder.tiles.Count > 0)
            {
                return tiledFixedPointBuilder.FindWalkableTriangleForPoint(point, triangleCoords, trianglesWalkability);
            }
            return allTriangulationGridSearch.FindWalkableTriangleForPoint(point, delaunator, allPoints, trianglesWalkability);
        }

        public int FindUnwalkableTriangleForPoint(Float2 point)
        {
            if (builderMode == NavMeshBuilderMode.TILED_FIXED_POINT &&
                tiledFixedPointBuilder.slottedMeshValid &&
                tiledFixedPointBuilder.hasGrid &&
                tiledFixedPointBuilder.tiles.Count > 0)
            {
                return tiledFixedPointBuilder.FindUnwalkableTriangleForPoint(point, triangleCoords, trianglesWalkability);
            }
            return allTriangulationGridSearch.FindUnwalkableTriangleForPoint(point, delaunator, allPoints, trianglesWalkability);
        }

        public bool IsPointInsidePaddedWorldBounds(Float2 point, float margin)
        {
            return point.x >= worldBounds.minX + margin &&
                   point.x <= worldBounds.maxX - margin &&
                   point.y >= worldBounds.minY + margin &&
                   point.y <= worldBounds.maxY - margin;
        }

        public bool IsPointVerifiedWalkable(Float2 point, int hintWalkableTriangle, float boundsMargin)
        {
            if (!IsPointInsidePaddedWorldBounds(point, boundsMargin))
            {
                return false;
            }
            int walkCount = trianglesWalkability.Count;
            if (hintWalkableTriangle >= 0 &&
                hintWalkableTriangle < walkCount &&
                trianglesWalkability[hintWalkableTriangle] == -1 &&
                IsPointStrictlyInsideTriangle(point, hintWalkableTriangle))
            {
                return true;
            }
            return FindUnwalkableTriangleForPoint(point) == -1 && FindWalkableTriangleForPoint(point) != -1;
        }

        public bool IsDestinationUnreachableOrUnwalkable(Float2 position, Float2 destination)
        {
            int destTri = FindWalkableTriangleForPoint(destination);
            if (destTri == -1)
            {
                return true;
            }
            int posTri = FindWalkableTriangleForPoint(position);
            int regionsCount = triangleWalkableRegionIds.Count;
            if (posTri >= 0 &&
                posTri < regionsCount &&
                destTri < regionsCount &&
                triangleWalkableRegionIds[posTri] != triangleWalkableRegionIds[destTri])
            {
                return true;
            }
            return false;
        }

        public Float2 GetTriangleCentroid(int triangle)
        {
            int centroidsCount = allTriangleCentroids.Count;
            if (triangle >= 0 && triangle < centroidsCount)
            {
                return allTriangleCentroids[triangle];
            }
            int coordBase = 6 * triangle;
            int coordsCount = triangleCoords.Count;
            if (coordBase >= 0 && coordBase + 5 < coordsCount)
            {
                return new Float2(
                    (triangleCoords[coordBase] + triangleCoords[coordBase + 2] + triangleCoords[coordBase + 4]) * (1.0f / 3.0f),
                    (triangleCoords[coordBase + 1] + triangleCoords[coordBase + 3] + triangleCoords[coordBase + 5]) * (1.0f / 3.0f));
            }
            int e0 = 3 * triangle;
            int triIndicesCount = delaunator.triangles.Count;
            int pointsCount = allPoints.Count;
            if (e0 >= 0 && e0 + 2 < triIndicesCount)
            {
                int i0 = delaunator.triangles[e0];
                int i1 = delaunator.triangles[e0 + 1];
                int i2 = delaunator.triangles[e0 + 2];
                if (i0 >= 0 && i0 < pointsCount && i1 >= 0 && i1 < pointsCount && i2 >= 0 && i2 < pointsCount)
                {
                    return (allPoints[i0] + allPoints[i1] + allPoints[i2]) * (1.0f / 3.0f);
                }
            }
            return Float2.Zero();
        }

        public GetNearestWalkablePositionResult TryMoveToWalkableArea(Float2 pPosition)
        {
            Float2 position = pPosition;
            float epsilon = 0.001f;
            bool wasAdjusted = false;
            position = VectorUtils.AdjustForBoundaries(position, worldBounds.minX, worldBounds.maxX, worldBounds.minY, worldBounds.maxY, epsilon, ref wasAdjusted);

            GetNearestWalkablePositionResult nearestWalkablePositionResult = GetNearestWalkablePosition(position, epsilon);
            if (nearestWalkablePositionResult.wasMoved)
            {
                Float2 randomInsideUnitCircle = VectorUtils.RandomInsideUnitCircle(random);
                Float2 jittered = nearestWalkablePositionResult.position + randomInsideUnitCircle * epsilon * 0.5f;
                if (IsPointInsidePaddedWorldBounds(jittered, epsilon * 0.5f) &&
                    FindUnwalkableTriangleForPoint(jittered) == -1 &&
                    FindWalkableTriangleForPoint(jittered) != -1)
                {
                    nearestWalkablePositionResult.position = jittered;
                }
            }

            if (wasAdjusted)
            {
                nearestWalkablePositionResult.wasMoved = true;
            }

            return nearestWalkablePositionResult;
        }

        public bool IsPointStrictlyInsideTriangle(Float2 p, int triangle)
        {
            if (triangle < 0 || triangle * 3 >= delaunator.trianglesLen || delaunator.triangles[3 * triangle] < 0)
            {
                return false;
            }
            float p0x = 0.0f;
            float p0y = 0.0f;
            float p1x = 0.0f;
            float p1y = 0.0f;
            float p2x = 0.0f;
            float p2y = 0.0f;

            int coordBase = 6 * triangle;
            if (coordBase >= 0 && coordBase + 5 < triangleCoords.Count)
            {
                p0x = triangleCoords[coordBase];
                p0y = triangleCoords[coordBase + 1];
                p1x = triangleCoords[coordBase + 2];
                p1y = triangleCoords[coordBase + 3];
                p2x = triangleCoords[coordBase + 4];
                p2y = triangleCoords[coordBase + 5];
            }
            else
            {
                int e0 = 3 * triangle;
                Float2 p0 = allPoints[delaunator.triangles[e0]];
                Float2 p1 = allPoints[delaunator.triangles[e0 + 1]];
                Float2 p2 = allPoints[delaunator.triangles[e0 + 2]];
                p0x = p0.x;
                p0y = p0.y;
                p1x = p1.x;
                p1y = p1.y;
                p2x = p2.x;
                p2y = p2.y;
            }

            float d0 = (p1x - p0x) * (p.y - p0y) - (p1y - p0y) * (p.x - p0x);
            float d1 = (p2x - p1x) * (p.y - p1y) - (p2y - p1y) * (p.x - p1x);
            float d2 = (p0x - p2x) * (p.y - p2y) - (p0y - p2y) * (p.x - p2x);

            return (d0 > 0.0f && d1 > 0.0f && d2 > 0.0f) || (d0 < 0.0f && d1 < 0.0f && d2 < 0.0f);
        }

        public GetNearestWalkablePositionResult TryMoveToWalkableAreaCached(Float2 pPosition, ref int cachedTriangle)
        {
            float epsilon = 0.001f;
            bool insideWorldBounds =
                pPosition.x >= worldBounds.minX + epsilon &&
                pPosition.x <= worldBounds.maxX - epsilon &&
                pPosition.y >= worldBounds.minY + epsilon &&
                pPosition.y <= worldBounds.maxY - epsilon;

            if (insideWorldBounds)
            {
                int trianglesCount = trianglesWalkability.Count;
                int halfedgesCount = delaunator.halfedges.Count;
                int delaunatorTrianglesCount = delaunator.triangles.Count;
                int walkableNeighborsCount = triangleWalkableNeighbors.Count;

                if (cachedTriangle >= 0 &&
                    cachedTriangle < trianglesCount &&
                    trianglesWalkability[cachedTriangle] == -1 &&
                    (3 * cachedTriangle + 2) < delaunatorTrianglesCount)
                {
                    if (IsPointStrictlyInsideTriangle(pPosition, cachedTriangle))
                    {
                        return new GetNearestWalkablePositionResult
                        {
                            wasMoved = false,
                            position = pPosition
                        };
                    }

                    int edgeBase = 3 * cachedTriangle;
                    if (edgeBase + 2 < walkableNeighborsCount)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            int adjacentTriangle = triangleWalkableNeighbors[edgeBase + k];
                            if (adjacentTriangle >= 0 &&
                                adjacentTriangle < trianglesCount &&
                                (3 * adjacentTriangle + 2) < delaunatorTrianglesCount &&
                                IsPointStrictlyInsideTriangle(pPosition, adjacentTriangle))
                            {
                                cachedTriangle = adjacentTriangle;
                                return new GetNearestWalkablePositionResult
                                {
                                    wasMoved = false,
                                    position = pPosition
                                };
                            }
                        }
                    }
                    else if (edgeBase + 2 < halfedgesCount)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            int opposite = delaunator.halfedges[edgeBase + k];
                            if (opposite >= 0)
                            {
                                int adjacentTriangle = Delaunator.TriangleOfEdge(opposite);
                                if (adjacentTriangle >= 0 &&
                                    adjacentTriangle < trianglesCount &&
                                    trianglesWalkability[adjacentTriangle] == -1 &&
                                    (3 * adjacentTriangle + 2) < delaunatorTrianglesCount &&
                                    IsPointStrictlyInsideTriangle(pPosition, adjacentTriangle))
                                {
                                    cachedTriangle = adjacentTriangle;
                                    return new GetNearestWalkablePositionResult
                                    {
                                        wasMoved = false,
                                        position = pPosition
                                    };
                                }
                            }
                        }
                    }
                }
            }

            GetNearestWalkablePositionResult result = TryMoveToWalkableArea(pPosition);
            cachedTriangle = FindWalkableTriangleForPoint(result.position);
            return result;
        }

        public GetNearestWalkablePositionResult GetNearestWalkablePosition(Float2 position, float epsilon)
        {
            int triangle = FindUnwalkableTriangleForPoint(position);

            if (triangle != -1)
            {
                int obstacleIndex = -1;
                if (useHalfedgeHullStorage)
                {
                    obstacleIndex = trianglesWalkability[triangle];
                }
                else
                {
                    int unwalkableTriangleIndex = allToUnwalkableTriangleIndices[triangle];
                    if (unwalkableTriangleIndex != -1)
                    {
                        obstacleIndex = unwalkableTrianglesObstacleIndices[unwalkableTriangleIndex];
                    }
                }

                if (obstacleIndex >= 0)
                {
                    int nearestHullEdge = -1;
                    float nearestHullEdgeDistanceSqr = MathUtils.FLOAT_MAX_VALUE;
                    Float2 nearestHullEdgePoint = position;

                    int obstacleIntersectionsCount = obstacleIntersections[obstacleIndex].Count;
                    int obstacleIndicesToConsiderCount = obstacleIntersectionsCount + 1;
                    reusableObstacleIndicesToConsider.Resize(obstacleIndicesToConsiderCount);
                    reusableObstacleIndicesToConsider[0] = obstacleIndex;

                    for (int i = 0; i < obstacleIntersectionsCount; i++)
                    {
                        reusableObstacleIndicesToConsider[i + 1] = obstacleIntersections[obstacleIndex][i];
                    }

                    for (int i = 0; i < obstacleIndicesToConsiderCount; i++)
                    {
                        int nextObstacleIndex = reusableObstacleIndicesToConsider[i];
                        int obstacleHullEdgesCount = obstacleHullEdgesByObstacles[nextObstacleIndex].Count;

                        for (int j = 0; j < obstacleHullEdgesCount; j++)
                        {
                            int entryIndex = obstacleHullEdgesByObstacles[nextObstacleIndex][j];
                            int halfEdgeIndex = useHalfedgeHullStorage ? entryIndex : allEdges[entryIndex].index;

                            if (edgesWalkability[halfEdgeIndex])
                            {
                                int p = useHalfedgeHullStorage ? delaunator.triangles[halfEdgeIndex] : allEdges[entryIndex].p;
                                int q = useHalfedgeHullStorage ? delaunator.triangles[Delaunator.NextHalfedge(halfEdgeIndex)] : allEdges[entryIndex].q;

                                Float2 nearestEdgePoint = VectorUtils.FindNearestPointOnLineSegment(allPoints[p], allPoints[q], position);
                                float sqrDistance = (nearestEdgePoint - position).LengthSquared();

                                if (sqrDistance < nearestHullEdgeDistanceSqr)
                                {
                                    nearestHullEdge = halfEdgeIndex;
                                    nearestHullEdgeDistanceSqr = sqrDistance;
                                    nearestHullEdgePoint = nearestEdgePoint;
                                }
                            }
                        }
                    }

                    if (nearestHullEdge != -1)
                    {
                        int walkableTriangle = -1;
                        int walkCount = trianglesWalkability.Count;
                        int t0 = Delaunator.TriangleOfEdge(nearestHullEdge);
                        if (t0 >= 0 && t0 < walkCount && trianglesWalkability[t0] == -1)
                        {
                            walkableTriangle = t0;
                        }
                        else
                        {
                            int halfedgesCount = delaunator.halfedges.Count;
                            int opp = (nearestHullEdge >= 0 && nearestHullEdge < halfedgesCount) ? delaunator.halfedges[nearestHullEdge] : -1;
                            if (opp >= 0)
                            {
                                int t1 = Delaunator.TriangleOfEdge(opp);
                                if (t1 >= 0 && t1 < walkCount && trianglesWalkability[t1] == -1)
                                {
                                    walkableTriangle = t1;
                                }
                            }
                        }

                        Float2 edgePoint = nearestHullEdgePoint;
                        Float2 candidate = edgePoint;
                        Float2 relativeDirection = edgePoint - position;
                        if (relativeDirection.LengthSquared() > 0.0f)
                        {
                            candidate = edgePoint + relativeDirection.Normalized() * epsilon;
                        }
                        else
                        {
                            Float2 centroid = allTriangleCentroids[triangle];
                            Float2 centroidDirection = (edgePoint - centroid).Normalized();

                            int p = delaunator.triangles[nearestHullEdge];
                            int q = delaunator.triangles[Delaunator.NextHalfedge(nearestHullEdge)];

                            Float2 diffPQ = allPoints[p] - allPoints[q];

                            Float2 direction = VectorUtils.PerpendicularCounterClockwise(diffPQ).Normalized();
                            if (Float2.Dot(direction, centroidDirection) < 0.0f)
                            {
                                direction = -direction;
                            }

                            candidate = edgePoint + direction * epsilon;
                        }

                        if (!IsPointVerifiedWalkable(candidate, walkableTriangle, epsilon * 0.5f) &&
                            walkableTriangle != -1)
                        {
                            Float2 walkCentroid = GetTriangleCentroid(walkableTriangle);
                            Float2 toCentroid = walkCentroid - edgePoint;
                            float toCentroidLenSqr = toCentroid.LengthSquared();
                            if (toCentroidLenSqr > 1e-12f)
                            {
                                float toCentroidLen = MathUtils.Sqrt(toCentroidLenSqr);
                                float initialStep = MathUtils.Min(epsilon, toCentroidLen * 0.25f);
                                float[] fracs = new float[5] { initialStep / toCentroidLen, 0.05f, 0.25f, 0.5f, 1.0f };
                                bool found = false;
                                for (int f = 0; f < 5; f++)
                                {
                                    if (!found)
                                    {
                                        bool dummyAdjusted = false;
                                        Float2 testPos = edgePoint + toCentroid * fracs[f];
                                        testPos = VectorUtils.AdjustForBoundaries(testPos, worldBounds.minX, worldBounds.maxX, worldBounds.minY, worldBounds.maxY, epsilon * 0.5f, ref dummyAdjusted);
                                        if (IsPointVerifiedWalkable(testPos, walkableTriangle, epsilon * 0.5f))
                                        {
                                            candidate = testPos;
                                            found = true;
                                        }
                                    }
                                }
                                if (!found)
                                {
                                    for (int f = 0; f < 5; f++)
                                    {
                                        if (!found)
                                        {
                                            bool dummyAdjusted = false;
                                            Float2 testPos = edgePoint + toCentroid * fracs[f];
                                            testPos = VectorUtils.AdjustForBoundaries(testPos, worldBounds.minX, worldBounds.maxX, worldBounds.minY, worldBounds.maxY, 0.0f, ref dummyAdjusted);
                                            if (IsPointVerifiedWalkable(testPos, walkableTriangle, 0.0f))
                                            {
                                                candidate = testPos;
                                                found = true;
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        nearestHullEdgePoint = candidate;
                    }

                    return new GetNearestWalkablePositionResult
                    {
                        wasMoved = nearestHullEdge != -1,
                        position = nearestHullEdgePoint
                    };
                }
            }

            return new GetNearestWalkablePositionResult
            {
                wasMoved = false,
                position = position
            };
        }

        public Float2 FindNearestObstacleHullEdgePointToTarget(int lowestHCostNode, Float2 lowestHCostNodePosition, Float2 target)
        {
            float smallestFinalDistanceSqr = (target - lowestHCostNodePosition).LengthSquared();
            Float2 finalPosition = lowestHCostNodePosition;

            if (useHalfedgeHullStorage)
            {
                if (lowestHCostNode >= 0 && lowestHCostNode < vertexHullHalfedges.Count)
                {
                    int count = vertexHullHalfedges[lowestHCostNode].Count;
                    for (int i = 0; i < count; i++)
                    {
                        int halfEdgeIndex = vertexHullHalfedges[lowestHCostNode][i];
                        if (hullEdgeTriangulationEdgeToObstacleIndices[halfEdgeIndex] != -1 && edgesWalkability[halfEdgeIndex])
                        {
                            int p = delaunator.triangles[halfEdgeIndex];
                            int q = delaunator.triangles[Delaunator.NextHalfedge(halfEdgeIndex)];
                            Float2 nearestEdgePoint = VectorUtils.FindNearestPointOnLineSegment(allPoints[p], allPoints[q], target);
                            float smallestDistanceSqr = (target - nearestEdgePoint).LengthSquared();
                            if (smallestDistanceSqr < smallestFinalDistanceSqr)
                            {
                                smallestFinalDistanceSqr = smallestDistanceSqr;
                                finalPosition = nearestEdgePoint;
                            }
                        }
                    }
                }
                return finalPosition;
            }

            int start = edgesAroundPointsStarts[lowestHCostNode];
            int edgesAroundPointCount = edgesAroundPointsCounts[lowestHCostNode];
            for (int i = 0; i < edgesAroundPointCount; i++)
            {
                int edgeIndex = edgesAroundPointsEntries[start + i];
                int halfEdgeIndex = allEdges[edgeIndex].index;

                if (hullEdgeTriangulationEdgeToObstacleIndices[halfEdgeIndex] != -1 && edgesWalkability[halfEdgeIndex])
                {
                    int p = allEdges[edgeIndex].p;
                    int q = allEdges[edgeIndex].q;
                    Float2 nearestEdgePoint = VectorUtils.FindNearestPointOnLineSegment(allPoints[p], allPoints[q], target);

                    float smallestDistanceSqr = (target - nearestEdgePoint).LengthSquared();

                    if (smallestDistanceSqr < smallestFinalDistanceSqr)
                    {
                        smallestFinalDistanceSqr = smallestDistanceSqr;
                        finalPosition = nearestEdgePoint;
                    }
                }
            }

            return finalPosition;
        }

        public bool CanPointsBeReachedInStraightLine(Float2 a, Float2 b)
        {
            return CanPointsBeReachedInStraightLine(a, b, -1, -1);
        }

        public bool CanPointsBeReachedInStraightLine(Float2 a, Float2 b, int startTriangleHint, int targetTriangleHint)
        {
            int walkabilityCount = trianglesWalkability.Count;
            Float2 segment = b - a;
            float segmentLengthSqr = segment.LengthSquared();
            if (segmentLengthSqr <= 1e-8f)
            {
                if (startTriangleHint >= 0 &&
                    startTriangleHint < walkabilityCount &&
                    trianglesWalkability[startTriangleHint] == -1)
                {
                    int hintBase = 3 * startTriangleHint;
                    Float2 h0 = allPoints[delaunator.triangles[hintBase]];
                    Float2 h1 = allPoints[delaunator.triangles[hintBase + 1]];
                    Float2 h2 = allPoints[delaunator.triangles[hintBase + 2]];
                    if (VectorUtils.PointInTriangle(a, h0, h1, h2))
                    {
                        return true;
                    }
                }
                return FindWalkableTriangleForPoint(a) != -1;
            }

            float segmentLength = MathUtils.Sqrt(segmentLengthSqr);
            float inset = MathUtils.Min(0.001f, 0.25f * segmentLength);
            Float2 direction = segment * (inset / segmentLength);
            Float2 a1 = a + direction;
            Float2 b1 = b - direction;

            int triangleToVisit = -1;
            if (startTriangleHint >= 0 &&
                startTriangleHint < walkabilityCount &&
                trianglesWalkability[startTriangleHint] == -1)
            {
                int hintBase = 3 * startTriangleHint;
                Float2 h0 = allPoints[delaunator.triangles[hintBase]];
                Float2 h1 = allPoints[delaunator.triangles[hintBase + 1]];
                Float2 h2 = allPoints[delaunator.triangles[hintBase + 2]];
                if (VectorUtils.PointInTriangle(a1, h0, h1, h2))
                {
                    triangleToVisit = startTriangleHint;
                }
            }
            if (triangleToVisit == -1)
            {
                triangleToVisit = FindTriangleForPoint(a1);
            }

            if (triangleToVisit == -1 || trianglesWalkability[triangleToVisit] != -1)
            {
                return false;
            }

            {
                int startBase = 3 * triangleToVisit;
                Float2 s0 = allPoints[delaunator.triangles[startBase]];
                Float2 s1 = allPoints[delaunator.triangles[startBase + 1]];
                Float2 s2 = allPoints[delaunator.triangles[startBase + 2]];
                if (VectorUtils.PointInTriangle(b1, s0, s1, s2))
                {
                    return true;
                }
            }

            int targetTriangle = -1;
            if (targetTriangleHint >= 0 &&
                targetTriangleHint < walkabilityCount &&
                trianglesWalkability[targetTriangleHint] == -1)
            {
                int hintBase = 3 * targetTriangleHint;
                Float2 h0 = allPoints[delaunator.triangles[hintBase]];
                Float2 h1 = allPoints[delaunator.triangles[hintBase + 1]];
                Float2 h2 = allPoints[delaunator.triangles[hintBase + 2]];
                if (VectorUtils.PointInTriangle(b1, h0, h1, h2))
                {
                    targetTriangle = targetTriangleHint;
                }
            }
            if (targetTriangle == -1)
            {
                targetTriangle = FindTriangleForPoint(b1);
            }

            if (targetTriangle == -1 || trianglesWalkability[targetTriangle] != -1)
            {
                return false;
            }

            reusableCurrentlyVisitedTriangles.Clear();
            Float2 lastIntersection = a1;
            bool reachedTarget = false;
            int maxSteps = trianglesWalkability.Count + 1;
            int steps = 0;

            while (triangleToVisit != -1)
            {
                if (steps >= maxSteps)
                {
                    Debug.Log("NavMesh CanPointsBeReachedInStraightLine loop limit reached");
                    break;
                }
                steps++;
                int triangle = triangleToVisit;
                visitedTriangles[triangle] = true;
                reusableCurrentlyVisitedTriangles.Add(triangle);
                triangleToVisit = -1;

                if (trianglesWalkability[triangle] != -1)
                {
                    break;
                }

                if (triangle == targetTriangle)
                {
                    reachedTarget = true;
                    break;
                }

                int triBase = 3 * triangle;
                Float2 triP0 = allPoints[delaunator.triangles[triBase]];
                Float2 triP1 = allPoints[delaunator.triangles[triBase + 1]];
                Float2 triP2 = allPoints[delaunator.triangles[triBase + 2]];
                if (VectorUtils.PointInTriangle(b1, triP0, triP1, triP2))
                {
                    reachedTarget = true;
                    break;
                }

                float shortestDistanceSqr = (lastIntersection - b1).LengthSquared();

                for (int i = 0; i < 3; i++)
                {
                    int e = triBase + i;
                    int opposite = delaunator.halfedges[e];

                    if (opposite >= 0)
                    {
                        int nextTriangle = Delaunator.TriangleOfEdge(opposite);
                        if (!visitedTriangles[nextTriangle])
                        {
                            int p = delaunator.triangles[e];
                            int q = delaunator.triangles[Delaunator.NextHalfedge(e)];
                            Float2 ptP = allPoints[p];
                            Float2 ptQ = allPoints[q];

                            LineSegmentsIntersectionResult intersectionResult = VectorUtils.LineSegmentsIntersection(
                                b1,
                                a1,
                                ptP,
                                ptQ);

                            if (intersectionResult.intersects)
                            {
                                float distanceSqr = (intersectionResult.intersection - b1).LengthSquared();

                                if (distanceSqr < shortestDistanceSqr)
                                {
                                    lastIntersection = intersectionResult.intersection;
                                    triangleToVisit = nextTriangle;
                                    shortestDistanceSqr = distanceSqr;
                                }
                            }
                        }
                    }
                }
            }

            int currentlyVisitedTrianglesCount = reusableCurrentlyVisitedTriangles.Count;
            for (int i = 0; i < currentlyVisitedTrianglesCount; i++)
            {
                visitedTriangles[reusableCurrentlyVisitedTriangles[i]] = false;
            }
            return reachedTarget;
        }
    }
}
