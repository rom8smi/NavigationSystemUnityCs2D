using System.Collections.Generic;
using DelaunatorSharp;
using GenericCode;

namespace TriangulationNavigation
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

        public void Ready(bool p_runTests)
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
            List<Float2> worldBoundCorners = navMesh.GetSubdividedWorldBoundEdges(obstacles);
            navMesh.totalNumberOfWorldBoundCorners = worldBoundCorners.Count;
            double tGetSubdividedWorldBoundEdges = stopwatch.Elapsed.TotalMilliseconds;

            navMesh.allPoints.Clear();
            navMesh.obstacleWalkabilityIndices.Clear();
            navMesh.isObstacleCornerIntersectingWithWorldBounds.Clear();
            int worldBoundCornersCount = worldBoundCorners.Count;
            for (int i = 0; i < worldBoundCornersCount; i++)
            {
                navMesh.allPoints.Add(worldBoundCorners[i]);
                navMesh.obstacleWalkabilityIndices.Add(-1);
                navMesh.isObstacleCornerIntersectingWithWorldBounds.Add(false);
            }
            double tPointsClear = stopwatch.Elapsed.TotalMilliseconds;

            List<ConstraintEdge> constraintEdges = new List<ConstraintEdge>();
            if (obstacles.Count > 0)
            {
                navMesh.AddObstaclesWithConstraints(
                    obstacles,
                    constraintEdges,
                    navMesh.allPoints,
                    navMesh.obstacleWalkabilityIndices,
                    navMesh.obstacleIntersections,
                    navMesh.isObstacleCornerIntersectingWithWorldBounds);
            }
            double tAddObstacles = stopwatch.Elapsed.TotalMilliseconds;

            navMesh.delaunator.Create(navMesh.allPoints);
            navMesh.delaunator.ClearTemporaryLists();
            double tDelaunator = stopwatch.Elapsed.TotalMilliseconds;
            navMesh.constrainautor.Create(navMesh.delaunator, constraintEdges, reason);
            navMesh.constrainautor.ClearTemporaryLists();
            double tConstrainautor = stopwatch.Elapsed.TotalMilliseconds;

            if (runEdgesConstrainedTest)
            {
                failedEdgesConstrainedTestsCount += ConstrainautorEdgeValidator.EdgesConstrainedTest(
                    "edges_constrained_test",
                    navMesh.delaunator,
                    constraintEdges);
            }

            navMesh.delaunator.GetTriangles(navMesh.allTriangles);
            navMesh.delaunator.GetEdges(navMesh.allEdges);
            navMesh.CalculateTriangleBounds();
            double tAllTriangleBounds = stopwatch.Elapsed.TotalMilliseconds;

            navMesh.CalculateTriangleCentroids();
            double tCalculateTriangleCentroids = stopwatch.Elapsed.TotalMilliseconds;
            navMesh.CalculateEdgesAroundPointsMap();
            double tCalculateEdgesAroundPointsMap = stopwatch.Elapsed.TotalMilliseconds;
            navMesh.FindWalkableEdges(obstacles);
            double tFindWalkableEdges = stopwatch.Elapsed.TotalMilliseconds;
            navMesh.FindWalkableTriangles(obstacles);
            double tFindWalkableTriangles = stopwatch.Elapsed.TotalMilliseconds;
            navMesh.ResolveObstacleHullEdges(obstacles);
            double tResolveObstacleHullEdges = stopwatch.Elapsed.TotalMilliseconds;
            navMesh.CalculateHullEdgeTriangulationEdgeToObstacleIndices();
            double tCalculateHullEdgeIndices = stopwatch.Elapsed.TotalMilliseconds;
            navMesh.CalculateSizeOfSmallestHullEdge();
            double tCalculateSmallestHullEdge = stopwatch.Elapsed.TotalMilliseconds;
            navMesh.CreateTriangulationSearch();
            double tCreateTriangulationSearch = stopwatch.Elapsed.TotalMilliseconds;
            navMesh.CreateVisitedTriangles();
            double tCreateVisitedTriangles = stopwatch.Elapsed.TotalMilliseconds;

            int allPointsCount = navMesh.allPoints.Count;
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
                allPointsCount.ToString() + " " +
                dtGetSubdividedWorldBoundEdges.ToString() + " " +
                dtPointsClear.ToString() + " " +
                dtAddObstaclesWithConstraints.ToString() + " " +
                dtDelaunator.ToString() + " " +
                dtConstrainautor.ToString() + " " +
                dtAllTriangleBounds.ToString() + " " +
                dtCalculateTriangleCentroids.ToString() + " " +
                dtCalculateEdgesAroundPointsMap.ToString() + " " +
                dtFindWalkableEdges.ToString() + " " +
                dtFindWalkableTriangles.ToString() + " " +
                dtResolveObstacleHullEdges.ToString() + " " +
                dtCalculateHullEdgeTriangulationEdgeToObstacleIndices.ToString() + " " +
                dtCalculateSizeOfSmallestHullEdge.ToString() + " " +
                dtCreateTriangulationSearch.ToString() + " " +
                dtCreateVisitedTriangles.ToString() + " " +
                dtTotal.ToString() + "\n");
            fileCreate.Close();
        }
    }
}
