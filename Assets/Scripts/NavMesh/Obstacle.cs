using System.Collections.Generic;

namespace Rts
{
    public struct Obstacle
    {
        public int pointsIndexStart;
        public int pointsCount;

        public List<Float2> obstacleCorners;
        public List<bool> isCornerIntersectingWithWorldBounds;
        public List<int> nSplits;

        public Float2 center;
        public float largestCornerDistance;
        public bool isWalkable;
        public bool isWalkabilityEnabled;
        public bool isDynamicWalkability;
    }
}
