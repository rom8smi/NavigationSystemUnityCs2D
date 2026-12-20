using System.Collections.Generic;

namespace Rts
{
    public class ObstaclesKdTree
    {
        public KdTree kdTree;
        public List<Float2> centers;
        public List<int> centerNeighbours;
        float largestCornersDistance;

        public ObstaclesKdTree()
        {
            kdTree = new KdTree();
            centers = new List<Float2>();
            centerNeighbours = new List<int>();
        }

        public void Build(List<Obstacle> obstacles)
        {
            int obstaclesCount = obstacles.Count;
            centers.Resize(obstaclesCount);

            largestCornersDistance = 0.0f;

            for (int i = 0; i < obstaclesCount; i++)
            {
                Float2 center = obstacles[i].center;
                centers[i] = center;
                largestCornersDistance = MathUtils.Max(largestCornersDistance, obstacles[i].largestCornerDistance);
            }

            kdTree.MakeFromPoints2D(centers);
        }

        public void ShiftOrigin(Float2 delta)
        {
            int centersCount = centers.Count;
            for (int i = 0; i < centersCount; i++)
            {
                centers[i] += delta;
            }
            kdTree.ShiftOrigin2D(delta);
        }

        public bool Intersects(Obstacle obstacle, List<Obstacle> obstacles)
        {
            int cornersCount = obstacle.obstacleCorners.Count;
            int obstaclesCount = obstacles.Count;

            if (obstaclesCount == 0 || cornersCount == 0)
            {
                return false;
            }

            Float2 center = obstacle.center;
            float obstacleLargestCornerDistance = obstacle.largestCornerDistance;
            float distanceToSearch = largestCornersDistance + obstacleLargestCornerDistance + 0.1f;

            centerNeighbours.Clear();
            kdTree.FindNearestsBall(center, distanceToSearch, centerNeighbours);

            int centerNeighboursCount = centerNeighbours.Count;
            for (int i = 0; i < centerNeighboursCount; i++)
            {
                int neighbourIndex = centerNeighbours[i];

                Float2 neighbourCenter = obstacles[neighbourIndex].center;
                float combinedRadius = obstacleLargestCornerDistance + obstacles[neighbourIndex].largestCornerDistance + 0.1f;
                float centersDistanceSq = (center - neighbourCenter).LengthSquared();

                if (centersDistanceSq < combinedRadius * combinedRadius)
                {
                    if (ObstacleUtils.AreObstaclesIntersecting(obstacle.obstacleCorners, obstacles[neighbourIndex].obstacleCorners))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public bool IntersectsLinear(Obstacle obstacle, List<Obstacle> obstacles)
        {
            Float2 centerA = obstacle.center;
            float ra = obstacle.largestCornerDistance;

            for (int i = 0; i < obstacles.Count; i++)
            {
                Float2 centerB = obstacles[i].center;
                float rb = obstacles[i].largestCornerDistance;

                float centersDistance = (centerA - centerB).Length();
                float largestCenterDistance = ra + rb + 0.1f;

                if (centersDistance < largestCenterDistance)
                {
                    if (ObstacleUtils.AreObstaclesIntersecting(obstacle.obstacleCorners, obstacles[i].obstacleCorners))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
