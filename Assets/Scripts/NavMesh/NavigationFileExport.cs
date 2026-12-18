using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Rts
{
    public static class NavigationFileExport
    {
        public static void Save(List<Obstacle> obstacles, AABB bounds, AABB targetBounds)
        {
            Save(obstacles, bounds, targetBounds, "navigation_mesh_export_data.txt");
        }

        public static void Save(List<Obstacle> obstacles, AABB bounds, AABB targetBounds, string filename)
        {
            float srcWidth = bounds.maxX - bounds.minX;
            float srcHeight = bounds.maxY - bounds.minY;
            float dstWidth = targetBounds.maxX - targetBounds.minX;
            float dstHeight = targetBounds.maxY - targetBounds.minY;

            float scaleX = (srcWidth > 0.0f) ? (dstWidth / srcWidth) : 1.0f;
            float scaleY = (srcHeight > 0.0f) ? (dstHeight / srcHeight) : 1.0f;
            float maxScale = MathUtils.Max(scaleX, scaleY);

            List<Obstacle> scaledObstacles = new List<Obstacle>();
            DeepCopyObstacles(obstacles, scaledObstacles);

            int scaledObstaclesCount = scaledObstacles.Count;
            for (int i = 0; i < scaledObstaclesCount; i++)
            {
                Obstacle obstacle = scaledObstacles[i];
                obstacle.center.x = Remap(obstacle.center.x, bounds.minX, scaleX, targetBounds.minX);
                obstacle.center.y = Remap(obstacle.center.y, bounds.minY, scaleY, targetBounds.minY);
                obstacle.largestCornerDistance *= maxScale;

                int cornersCount = obstacle.obstacleCorners.Count;
                for (int j = 0; j < cornersCount; j++)
                {
                    Float2 corner = obstacle.obstacleCorners[j];
                    corner.x = Remap(corner.x, bounds.minX, scaleX, targetBounds.minX);
                    corner.y = Remap(corner.y, bounds.minY, scaleY, targetBounds.minY);
                    obstacle.obstacleCorners[j] = corner;
                }

                scaledObstacles[i] = obstacle;
            }

            Save(scaledObstacles, targetBounds, filename);
        }

        public static void DeepCopyObstacles(List<Obstacle> original, List<Obstacle> copy)
        {
            int originalCount = original.Count;
            copy.Clear();

            for (int i = 0; i < originalCount; i++)
            {
                Obstacle obstacle = new Obstacle();
                obstacle.pointsIndexStart = original[i].pointsIndexStart;
                obstacle.pointsCount = original[i].pointsCount;
                obstacle.center = original[i].center;
                obstacle.largestCornerDistance = original[i].largestCornerDistance;
                obstacle.isWalkable = original[i].isWalkable;
                obstacle.isWalkabilityEnabled = original[i].isWalkabilityEnabled;
                obstacle.isDynamicWalkability = original[i].isDynamicWalkability;

                int cornersCount = original[i].obstacleCorners.Count;
                obstacle.obstacleCorners = new List<Float2>(cornersCount);
                for (int j = 0; j < cornersCount; j++)
                {
                    obstacle.obstacleCorners.Add(original[i].obstacleCorners[j]);
                }

                int intersectionsCount = original[i].isCornerIntersectingWithWorldBounds.Count;
                obstacle.isCornerIntersectingWithWorldBounds = new List<bool>(intersectionsCount);
                for (int j = 0; j < intersectionsCount; j++)
                {
                    obstacle.isCornerIntersectingWithWorldBounds.Add(original[i].isCornerIntersectingWithWorldBounds[j]);
                }

                int splitsCount = original[i].nSplits.Count;
                obstacle.nSplits = new List<int>(splitsCount);
                for (int j = 0; j < splitsCount; j++)
                {
                    obstacle.nSplits.Add(original[i].nSplits[j]);
                }

                copy.Add(obstacle);
            }
        }

        public static float Remap(float x, float boundsMin, float scale, float targetBoundsMin)
        {
            return targetBoundsMin + (x - boundsMin) * scale;
        }

        public static void Save(List<Obstacle> obstacles, AABB bounds)
        {
            Save(obstacles, bounds, "navigation_mesh_export_data.txt");
        }

        public static void Save(List<Obstacle> obstacles, AABB bounds, string filename)
        {
            using (StreamWriter writer = new StreamWriter(filename, false))
            {
                writer.WriteLine(
                    bounds.minX.ToString("R", CultureInfo.InvariantCulture) + " " +
                    bounds.maxX.ToString("R", CultureInfo.InvariantCulture) + " " +
                    bounds.minY.ToString("R", CultureInfo.InvariantCulture) + " " +
                    bounds.maxY.ToString("R", CultureInfo.InvariantCulture));

                int obstaclesCount = obstacles.Count;
                writer.WriteLine(obstaclesCount.ToString(CultureInfo.InvariantCulture));

                for (int i = 0; i < obstaclesCount; i++)
                {
                    writer.WriteLine(
                        obstacles[i].pointsIndexStart.ToString(CultureInfo.InvariantCulture) + " " +
                        obstacles[i].pointsCount.ToString(CultureInfo.InvariantCulture) + " " +
                        obstacles[i].center.x.ToString("R", CultureInfo.InvariantCulture) + " " +
                        obstacles[i].center.y.ToString("R", CultureInfo.InvariantCulture) + " " +
                        obstacles[i].largestCornerDistance.ToString("R", CultureInfo.InvariantCulture) + " " +
                        (obstacles[i].isWalkable ? "1" : "0"));

                    StringBuilder line = new StringBuilder();
                    int cornersCount = obstacles[i].obstacleCorners.Count;
                    line.Append(cornersCount.ToString(CultureInfo.InvariantCulture));
                    for (int j = 0; j < cornersCount; j++)
                    {
                        line.Append(" ");
                        line.Append(obstacles[i].obstacleCorners[j].x.ToString("R", CultureInfo.InvariantCulture));
                        line.Append(" ");
                        line.Append(obstacles[i].obstacleCorners[j].y.ToString("R", CultureInfo.InvariantCulture));
                    }
                    writer.WriteLine(line.ToString());

                    line.Clear();
                    int intersectionsCount = obstacles[i].isCornerIntersectingWithWorldBounds.Count;
                    line.Append(intersectionsCount.ToString(CultureInfo.InvariantCulture));
                    for (int j = 0; j < intersectionsCount; j++)
                    {
                        line.Append(obstacles[i].isCornerIntersectingWithWorldBounds[j] ? " 1" : " 0");
                    }
                    writer.WriteLine(line.ToString());

                    line.Clear();
                    int splitsCount = obstacles[i].nSplits.Count;
                    line.Append(splitsCount.ToString(CultureInfo.InvariantCulture));
                    for (int j = 0; j < splitsCount; j++)
                    {
                        line.Append(" ");
                        line.Append(obstacles[i].nSplits[j].ToString(CultureInfo.InvariantCulture));
                    }
                    writer.WriteLine(line.ToString());
                }
            }
        }

        public static void Load(List<Obstacle> obstacles, ref AABB bounds)
        {
            Load(obstacles, ref bounds, "navigation_mesh_export_data.txt");
        }

        public static void Load(List<Obstacle> obstacles, ref AABB bounds, string filename)
        {
            if (!System.IO.File.Exists(filename))
            {
                return;
            }

            string content = System.IO.File.ReadAllText(filename);
            string[] tokens = content.Split(new char[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            int tokenIndex = 0;

            if (tokens.Length < 5)
            {
                return;
            }

            obstacles.Clear();

            bounds.minX = float.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);
            bounds.maxX = float.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);
            bounds.minY = float.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);
            bounds.maxY = float.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);

            int obstacleCount = int.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);
            for (int i = 0; i < obstacleCount; i++)
            {
                Obstacle obstacle = new Obstacle();
                obstacle.pointsIndexStart = int.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);
                obstacle.pointsCount = int.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);
                float cx = float.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);
                float cy = float.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);
                obstacle.center = new Float2(cx, cy);
                obstacle.largestCornerDistance = float.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);
                int walkableInt = int.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);
                obstacle.isWalkable = (walkableInt != 0);
                obstacle.isWalkabilityEnabled = true;
                obstacle.isDynamicWalkability = false;

                int cornersCount = int.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);
                obstacle.obstacleCorners = new List<Float2>(cornersCount);
                for (int j = 0; j < cornersCount; j++)
                {
                    float x = float.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);
                    float y = float.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);
                    obstacle.obstacleCorners.Add(new Float2(x, y));
                }

                int boundsIntersectionCount = int.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);
                obstacle.isCornerIntersectingWithWorldBounds = new List<bool>(boundsIntersectionCount);
                for (int j = 0; j < boundsIntersectionCount; j++)
                {
                    int isIntersecting = int.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);
                    obstacle.isCornerIntersectingWithWorldBounds.Add(isIntersecting != 0);
                }

                int splitsCount = int.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture);
                obstacle.nSplits = new List<int>(splitsCount);
                for (int j = 0; j < splitsCount; j++)
                {
                    obstacle.nSplits.Add(int.Parse(tokens[tokenIndex++], CultureInfo.InvariantCulture));
                }

                obstacles.Add(obstacle);
            }
        }
    }
}
