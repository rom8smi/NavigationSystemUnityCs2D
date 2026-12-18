using System.Collections.Generic;

namespace Rts
{
    public class CorrectnessNavMeshReport
    {
        public int navMeshBuildsAnalyzed;
        public int allPointsCount;
        public int allTrianglesCount;
        public int walkableTrianglesCount;
        public int unwalkableTrianglesCount;
        public int obstaclesCount;

        public int failedConstrainedEdgesCount;
        public int totalFailedConstrainedEdgesAcrossBuilds;
        public int duplicateVerticesCount;
        public int degenerateTrianglesCount;
        public int sliverTrianglesCount;
        public float minTriangleAngleDegrees;

        public int overlappingObstaclePairsCount;
        public int interiorObstacleEdgesCount;
        public int centroidWalkabilityMismatchesCount;
        public int hullBoundaryMismatchesCount;

        public int walkableComponentsCount;
        public int enclosedPocketsCount;
        public int enclosedPocketsTriangleCount;
        public float enclosedPocketsArea;
        public float largestComponentAreaFraction;
        public int mainComponentId;
        public List<int> triangleComponentIds;

        public int trappedAgentsInPocketsCount;
        public int unreachableDestinationsCount;
        public int agentsSpawnedInUnwalkableCount;

        public CorrectnessNavMeshReport()
        {
            navMeshBuildsAnalyzed = 0;
            allPointsCount = 0;
            allTrianglesCount = 0;
            walkableTrianglesCount = 0;
            unwalkableTrianglesCount = 0;
            obstaclesCount = 0;
            failedConstrainedEdgesCount = 0;
            totalFailedConstrainedEdgesAcrossBuilds = 0;
            duplicateVerticesCount = 0;
            degenerateTrianglesCount = 0;
            sliverTrianglesCount = 0;
            minTriangleAngleDegrees = 180.0f;
            overlappingObstaclePairsCount = 0;
            interiorObstacleEdgesCount = 0;
            centroidWalkabilityMismatchesCount = 0;
            hullBoundaryMismatchesCount = 0;
            walkableComponentsCount = 0;
            enclosedPocketsCount = 0;
            enclosedPocketsTriangleCount = 0;
            enclosedPocketsArea = 0.0f;
            largestComponentAreaFraction = 1.0f;
            mainComponentId = -1;
            triangleComponentIds = new List<int>();
            trappedAgentsInPocketsCount = 0;
            unreachableDestinationsCount = 0;
            agentsSpawnedInUnwalkableCount = 0;
        }
    }
}
