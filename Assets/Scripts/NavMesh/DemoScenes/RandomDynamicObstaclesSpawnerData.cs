using GenericCode;

namespace TriangulationNavigation
{
    public struct RandomDynamicObstaclesSpawnerData
    {
        public Float2 min;
        public Float2 max;
        public Float2 minSize;
        public Float2 maxSize;
        public int seed;
        public bool randomizeRotation;
        public float creationTimeInterval;
        public float remainingTimeMin;
        public float remainingTimeMax;
        public float creationTimePassed;
    }
}
