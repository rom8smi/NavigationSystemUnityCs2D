using System.Collections.Generic;

namespace Rts
{
    public static class ObstacleUtils
    {
        public static Obstacle Create(
            List<Float2> p_obstacleCorners,
            bool p_isWalkable)
        {
            Obstacle obstacle = new Obstacle();
            obstacle.obstacleCorners = new List<Float2>(p_obstacleCorners);
            obstacle.isWalkable = p_isWalkable;
            obstacle.isWalkabilityEnabled = true;
            obstacle.isDynamicWalkability = false;
            int minSplits = 0;

            obstacle.isCornerIntersectingWithWorldBounds = new List<bool>();
            obstacle.nSplits = new List<int>();

            int obstacleCornersCount = obstacle.obstacleCorners.Count;
            for (int i = 0; i < obstacleCornersCount; i++)
            {
                obstacle.isCornerIntersectingWithWorldBounds.Add(false);
                obstacle.nSplits.Add(minSplits);
            }

            obstacle.center = new Float2(0.0f, 0.0f);
            for (int i = 0; i < obstacleCornersCount; i++)
            {
                obstacle.center += obstacle.obstacleCorners[i];
            }
            if (obstacleCornersCount > 0)
            {
                obstacle.center = obstacle.center / obstacleCornersCount;
            }

            float largestCornerDistanceSqr = 0.0f;
            for (int i = 0; i < obstacleCornersCount; i++)
            {
                float cornerDistanceSqr = (obstacle.obstacleCorners[i] - obstacle.center).LengthSquared();
                if (cornerDistanceSqr > largestCornerDistanceSqr)
                {
                    largestCornerDistanceSqr = cornerDistanceSqr;
                }
            }
            obstacle.largestCornerDistance = MathUtils.Sqrt(largestCornerDistanceSqr);

            return obstacle;
        }

        public static Obstacle Create(
            List<Float2> p_obstacleCorners,
            AABB p_worldBounds,
            float clipLineLength,
            bool p_isWalkable)
        {
            Obstacle obstacle = new Obstacle();
            obstacle.obstacleCorners = new List<Float2>(p_obstacleCorners);
            obstacle.isWalkable = p_isWalkable;
            obstacle.isWalkabilityEnabled = true;
            obstacle.isDynamicWalkability = false;
            int minSplits = 0;

            obstacle.isCornerIntersectingWithWorldBounds = new List<bool>();
            obstacle.nSplits = new List<int>();

            int initialObstacleCornersCount = obstacle.obstacleCorners.Count;
            for (int i = 0; i < initialObstacleCornersCount; i++)
            {
                obstacle.isCornerIntersectingWithWorldBounds.Add(false);
            }

            Clip(obstacle.obstacleCorners, obstacle.isCornerIntersectingWithWorldBounds, p_worldBounds.minX, 0.0f, clipLineLength);
            Clip(obstacle.obstacleCorners, obstacle.isCornerIntersectingWithWorldBounds, -p_worldBounds.maxX, MathUtils.PI, clipLineLength);
            Clip(obstacle.obstacleCorners, obstacle.isCornerIntersectingWithWorldBounds, p_worldBounds.minY, -0.5f * MathUtils.PI, clipLineLength);
            Clip(obstacle.obstacleCorners, obstacle.isCornerIntersectingWithWorldBounds, -p_worldBounds.maxY, 0.5f * MathUtils.PI, clipLineLength);

            int obstacleCornersCount = obstacle.obstacleCorners.Count;

            for (int i = 0; i < obstacleCornersCount; i++)
            {
                obstacle.nSplits.Add(minSplits);
            }

            obstacle.center = new Float2(0.0f, 0.0f);
            for (int i = 0; i < obstacleCornersCount; i++)
            {
                obstacle.center += obstacle.obstacleCorners[i];
            }
            if (obstacleCornersCount > 0)
            {
                obstacle.center = obstacle.center / obstacleCornersCount;
            }

            float largestCornerDistanceSqr = 0.0f;
            for (int i = 0; i < obstacleCornersCount; i++)
            {
                float cornerDistanceSqr = (obstacle.obstacleCorners[i] - obstacle.center).LengthSquared();
                if (cornerDistanceSqr > largestCornerDistanceSqr)
                {
                    largestCornerDistanceSqr = cornerDistanceSqr;
                }
            }
            obstacle.largestCornerDistance = MathUtils.Sqrt(largestCornerDistanceSqr);

            return obstacle;
        }

        public static void Clip(
            List<Float2> p_obstacleCorners,
            List<bool> p_isCornerIntersectingWithWorldBounds,
            float minX,
            float rotation,
            float clipLineLength)
        {
            List<Float2> potentialCorners = new List<Float2>();
            List<bool> potentialIntersectionPoints = new List<bool>();
            List<bool> potentialOldIntersectionPoints = new List<bool>();

            int obstacleCornersCount = p_obstacleCorners.Count;

            for (int i = 0; i < obstacleCornersCount; i++)
            {
                int i1 = i;
                int i2 = i + 1;
                if (i2 >= obstacleCornersCount)
                {
                    i2 -= obstacleCornersCount;
                }

                Float2 p1 = p_obstacleCorners[i1];
                Float2 p2 = p_obstacleCorners[i2];

                Float2 p1rotated = p1.Rotated(rotation);
                Float2 p2rotated = p2.Rotated(rotation);

                bool isIntersecting = p_isCornerIntersectingWithWorldBounds[i1];

                float midY = 0.5f * (p1rotated.y + p2rotated.y);
                Float2 left = new Float2(minX, midY - clipLineLength);
                Float2 right = new Float2(minX, midY + clipLineLength);

                LineSegmentsIntersectionResult lineSegmentsIntersectionResult = VectorUtils.LineSegmentsIntersection(
                    p1rotated,
                    p2rotated,
                    left,
                    right
                );

                if (lineSegmentsIntersectionResult.intersects)
                {
                    if (p1rotated.x > minX)
                    {
                        potentialCorners.Add(p1rotated);
                        potentialIntersectionPoints.Add(isIntersecting);
                        potentialOldIntersectionPoints.Add(true);

                        potentialCorners.Add(lineSegmentsIntersectionResult.intersection);
                        potentialIntersectionPoints.Add(true);
                        potentialOldIntersectionPoints.Add(false);
                    }
                    else if (p1rotated.x < minX)
                    {
                        potentialCorners.Add(lineSegmentsIntersectionResult.intersection);
                        potentialIntersectionPoints.Add(true);
                        potentialOldIntersectionPoints.Add(false);

                        potentialCorners.Add(p1rotated);
                        potentialIntersectionPoints.Add(isIntersecting);
                        potentialOldIntersectionPoints.Add(true);
                    }
                    else
                    {
                        potentialCorners.Add(p1rotated);
                        potentialIntersectionPoints.Add(isIntersecting);
                        potentialOldIntersectionPoints.Add(true);
                    }
                }
                else
                {
                    potentialCorners.Add(p1rotated);
                    potentialIntersectionPoints.Add(isIntersecting);
                    potentialOldIntersectionPoints.Add(true);
                }
            }

            p_obstacleCorners.Clear();
            p_isCornerIntersectingWithWorldBounds.Clear();

            int potentialCornersCount = potentialCorners.Count;
            for (int i = 0; i < potentialCornersCount; i++)
            {
                if (potentialCorners[i].x > minX || (potentialIntersectionPoints[i] && !potentialOldIntersectionPoints[i]))
                {
                    Float2 corner = potentialCorners[i].Rotated(-rotation);
                    p_obstacleCorners.Add(corner);
                    p_isCornerIntersectingWithWorldBounds.Add(potentialIntersectionPoints[i]);
                }
            }
        }

        public static void RectangleWithOffsetAndRotation(
            float width,
            float height,
            Float2 offsetBeforeRotation,
            Float2 offsetAfterRotation,
            float rotation,
            List<Float2> rectangle)
        {
            rectangle.Resize(4);

            rectangle[0] = offsetAfterRotation + (new Float2(-width, -height) + offsetBeforeRotation).Rotated(rotation);
            rectangle[1] = offsetAfterRotation + (new Float2(width, -height) + offsetBeforeRotation).Rotated(rotation);
            rectangle[2] = offsetAfterRotation + (new Float2(width, height) + offsetBeforeRotation).Rotated(rotation);
            rectangle[3] = offsetAfterRotation + (new Float2(-width, height) + offsetBeforeRotation).Rotated(rotation);
        }

        public static void RectangleWithOffset(
            float width,
            float height,
            Float2 offset,
            List<Float2> rectangle)
        {
            rectangle.Resize(4);

            rectangle[0] = offset + new Float2(-width, -height);
            rectangle[1] = offset + new Float2(width, -height);
            rectangle[2] = offset + new Float2(width, height);
            rectangle[3] = offset + new Float2(-width, height);
        }

        public static List<Float2> RectangleWithCutCorners(float width, float height, float gap, Float2 offset)
        {
            return new List<Float2>
            {
                new Float2(-width + gap, -height) + offset,
                new Float2(width - gap, -height) + offset,
                new Float2(width, -height + gap) + offset,
                new Float2(width, height - gap) + offset,
                new Float2(width - gap, height) + offset,
                new Float2(-width + gap, height) + offset,
                new Float2(-width, height - gap) + offset,
                new Float2(-width, -height + gap) + offset
            };
        }

        public static bool AreAllCornersInsideBounds(List<Float2> corners, AABB bounds)
        {
            int cornersCount = corners.Count;
            for (int i = 0; i < cornersCount; i++)
            {
                if (!bounds.IsInside(corners[i]))
                {
                    return false;
                }
            }
            return true;
        }

        public static bool AreObstaclesIntersecting(List<Float2> cornersA, List<Float2> cornersB)
        {
            int cornersACount = cornersA.Count;

            for (int i = 0; i < cornersACount; i++)
            {
                if (VectorUtils.IsPointInPolygon(cornersA[i], cornersB))
                {
                    return true;
                }
            }

            int cornersBCount = cornersB.Count;

            for (int i = 0; i < cornersBCount; i++)
            {
                if (VectorUtils.IsPointInPolygon(cornersB[i], cornersA))
                {
                    return true;
                }
            }

            for (int i = 0; i < cornersACount; i++)
            {
                int iNext = i + 1;
                if (iNext == cornersACount)
                {
                    iNext = 0;
                }
                Float2 pa = cornersA[i];
                Float2 qa = cornersA[iNext];

                for (int j = 0; j < cornersBCount; j++)
                {
                    int jNext = j + 1;
                    if (jNext == cornersBCount)
                    {
                        jNext = 0;
                    }
                    Float2 pb = cornersB[j];
                    Float2 qb = cornersB[jNext];

                    if (VectorUtils.AreLineSegmentsIntersecting(pa, qa, pb, qb))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static bool TryGetRandomPointInsideObstacle(Obstacle obstacle, ManualRandom random, out Float2 pointInsideObstacle)
        {
            Float2 point = VectorUtils.RandomInsideUnitCircle(random) * obstacle.largestCornerDistance + obstacle.center;
            if (VectorUtils.IsPointInPolygon(point, obstacle.obstacleCorners))
            {
                pointInsideObstacle = point;
                return true;
            }

            pointInsideObstacle = Float2.Zero();
            return false;
        }
    }
}
