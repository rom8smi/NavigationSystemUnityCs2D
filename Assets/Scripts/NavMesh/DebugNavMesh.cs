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

        public void WriteTimings(NavMeshProfileTimings timings)
        {
            if (!timings.hasSample)
            {
                return;
            }

            File fileCreate = new File();
            fileCreate.OpenAppend("DebugNavMeshCreate.dat");
            fileCreate.Write(
                timings.allPointsCount.ToString(CultureInfo.InvariantCulture) + " " +
                timings.getSubdividedWorldBoundEdgesMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                timings.pointsClearMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                timings.addObstaclesWithConstraintsMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                timings.delaunatorMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                timings.constrainautorMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                timings.allTriangleBoundsMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                timings.calculateTriangleCentroidsMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                timings.calculateEdgesAroundPointsMapMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                timings.findWalkableEdgesMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                timings.findWalkableTrianglesMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                timings.resolveObstacleHullEdgesMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                timings.calculateHullEdgeIndicesMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                timings.calculateSmallestHullEdgeMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                timings.createTriangulationSearchMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                timings.createVisitedTrianglesMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                timings.totalMs.ToString("F6", CultureInfo.InvariantCulture) + "\n");
            fileCreate.Close();
        }

        public void Create(
            NavMesh navMesh,
            List<Obstacle> obstacles,
            AABB bounds,
            string reason)
        {
            bool previousCollect = navMesh.collectProfileTimings;
            navMesh.collectProfileTimings = true;
            navMesh.Create(obstacles, bounds, reason);
            navMesh.collectProfileTimings = previousCollect;

            if (runEdgesConstrainedTest &&
                navMesh.builderMode != NavMeshBuilderMode.TILED_FIXED_POINT)
            {
                failedEdgesConstrainedTestsCount += ConstrainautorEdgeValidator.EdgesConstrainedTest(
                    "edges_constrained_test",
                    navMesh.delaunator,
                    navMesh.lastConstraintEdges);
            }

            WriteTimings(navMesh.lastProfileTimings);
        }

        public void UpdateWalkabilityOnly(
            NavMesh navMesh,
            List<Obstacle> obstacles,
            string reason)
        {
            bool previousCollect = navMesh.collectProfileTimings;
            navMesh.collectProfileTimings = true;
            navMesh.UpdateWalkabilityOnly(obstacles, reason);
            navMesh.collectProfileTimings = previousCollect;

            WriteTimings(navMesh.lastProfileTimings);
        }
    }
}
