using GenericCode;

namespace TriangulationNavigation
{
    public struct ChainedObstacleSpawner
    {
        public Float2 start;
        public int numberToSpawn;
        public float obstacleSize;
        public Float2 chainDirection;
        public bool isVisible;
        public bool useAdditionalOffset;
    }
}
