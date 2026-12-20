namespace Rts
{
    public struct NavMeshProfileTimings
    {
        public bool hasSample;
        public int allPointsCount;
        public double getSubdividedWorldBoundEdgesMs;
        public double pointsClearMs;
        public double addObstaclesWithConstraintsMs;
        public double delaunatorMs;
        public double constrainautorMs;
        public double allTriangleBoundsMs;
        public double calculateTriangleCentroidsMs;
        public double calculateEdgesAroundPointsMapMs;
        public double findWalkableEdgesMs;
        public double findWalkableTrianglesMs;
        public double resolveObstacleHullEdgesMs;
        public double calculateHullEdgeIndicesMs;
        public double calculateSmallestHullEdgeMs;
        public double createTriangulationSearchMs;
        public double createVisitedTrianglesMs;
        public double totalMs;

        public void Clear()
        {
            hasSample = false;
            allPointsCount = 0;
            getSubdividedWorldBoundEdgesMs = 0.0;
            pointsClearMs = 0.0;
            addObstaclesWithConstraintsMs = 0.0;
            delaunatorMs = 0.0;
            constrainautorMs = 0.0;
            allTriangleBoundsMs = 0.0;
            calculateTriangleCentroidsMs = 0.0;
            calculateEdgesAroundPointsMapMs = 0.0;
            findWalkableEdgesMs = 0.0;
            findWalkableTrianglesMs = 0.0;
            resolveObstacleHullEdgesMs = 0.0;
            calculateHullEdgeIndicesMs = 0.0;
            calculateSmallestHullEdgeMs = 0.0;
            createTriangulationSearchMs = 0.0;
            createVisitedTrianglesMs = 0.0;
            totalMs = 0.0;
        }
    }
}
