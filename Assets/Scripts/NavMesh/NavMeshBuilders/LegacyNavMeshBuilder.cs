using System.Collections.Generic;

namespace Rts
{
    public class LegacyNavMeshBuilder
    {
        int centroidGridResolution;
        float centroidGridMinimumX;
        float centroidGridMaximumX;
        float centroidGridMinimumY;
        float centroidGridMaximumY;
        float centroidGridInverseCellX;
        float centroidGridInverseCellY;
        List<int> centroidGridCellStarts;
        List<int> centroidGridCellCounts;
        List<int> centroidGridWriteOffsets;
        List<int> centroidGridTriangles;
        List<int> centroidGridTriangleCells;

        List<Float2> segmentStarts;
        List<Float2> segmentEnds;
        List<float> segmentMinimumX;
        List<float> segmentMaximumX;
        List<float> segmentMinimumY;
        List<float> segmentMaximumY;
        List<int> segmentObstacleIndices;
        List<int> segmentCellMinimumX;
        List<int> segmentCellMaximumX;
        List<int> segmentCellMinimumY;
        List<int> segmentCellMaximumY;
        List<int> obstacleCornerOffsets;

        List<int> segmentGridCellStarts;
        List<int> segmentGridCellCounts;
        List<int> segmentGridWriteOffsets;
        List<int> segmentGridEntries;
        List<int> segmentGridTemporaryCells;
        List<int> segmentGridTemporarySegments;
        List<int> segmentVisitedStamps;
        List<int> segmentCandidates;

        List<int> cornerIntersectionHeads;
        List<int> cornerIntersectionCounts;
        List<Float2> intersectionPointsPool;
        List<int> intersectionPartnerRecords;
        List<int> intersectionNewPointIndices;
        List<int> intersectionNextRecords;

        List<int> constraintSegmentsBegin;
        List<int> constraintSegmentsEnd;
        List<int> cornerIntersectionRecords;
        List<int> sortedIntersectionIndices;
        List<float> squareDistancesFromInitialPoint;

        List<int> polygonRowEdgeCounts;
        List<int> polygonRowEdgeStarts;
        List<int> polygonRowEdgeWriteOffsets;
        List<float> polygonRowMinimumX;
        List<float> polygonRowMaximumX;
        List<int> polygonRowTemporaryRows;
        List<int> polygonRowTemporaryEdges;
        List<int> polygonRowEdges;
        List<float> polygonEdgeX0;
        List<float> polygonEdgeY0;
        List<float> polygonEdgeX1;
        List<float> polygonEdgeY1;

        public List<int> obstacleWalkabilityIndices;
        public List<bool> isObstacleCornerIntersectingWithWorldBounds;

        public LegacyNavMeshBuilder()
        {
            centroidGridResolution = 0;
            centroidGridMinimumX = 0.0f;
            centroidGridMaximumX = 0.0f;
            centroidGridMinimumY = 0.0f;
            centroidGridMaximumY = 0.0f;
            centroidGridInverseCellX = 1.0f;
            centroidGridInverseCellY = 1.0f;

            centroidGridCellStarts = new List<int>();
            centroidGridCellCounts = new List<int>();
            centroidGridWriteOffsets = new List<int>();
            centroidGridTriangles = new List<int>();
            centroidGridTriangleCells = new List<int>();

            segmentStarts = new List<Float2>();
            segmentEnds = new List<Float2>();
            segmentMinimumX = new List<float>();
            segmentMaximumX = new List<float>();
            segmentMinimumY = new List<float>();
            segmentMaximumY = new List<float>();
            segmentObstacleIndices = new List<int>();
            segmentCellMinimumX = new List<int>();
            segmentCellMaximumX = new List<int>();
            segmentCellMinimumY = new List<int>();
            segmentCellMaximumY = new List<int>();
            obstacleCornerOffsets = new List<int>();

            segmentGridCellStarts = new List<int>();
            segmentGridCellCounts = new List<int>();
            segmentGridWriteOffsets = new List<int>();
            segmentGridEntries = new List<int>();
            segmentGridTemporaryCells = new List<int>();
            segmentGridTemporarySegments = new List<int>();
            segmentVisitedStamps = new List<int>();
            segmentCandidates = new List<int>();

            cornerIntersectionHeads = new List<int>();
            cornerIntersectionCounts = new List<int>();
            intersectionPointsPool = new List<Float2>();
            intersectionPartnerRecords = new List<int>();
            intersectionNewPointIndices = new List<int>();
            intersectionNextRecords = new List<int>();

            constraintSegmentsBegin = new List<int>();
            constraintSegmentsEnd = new List<int>();
            cornerIntersectionRecords = new List<int>();
            sortedIntersectionIndices = new List<int>();
            squareDistancesFromInitialPoint = new List<float>();

            polygonRowEdgeCounts = new List<int>();
            polygonRowEdgeStarts = new List<int>();
            polygonRowEdgeWriteOffsets = new List<int>();
            polygonRowMinimumX = new List<float>();
            polygonRowMaximumX = new List<float>();
            polygonRowTemporaryRows = new List<int>();
            polygonRowTemporaryEdges = new List<int>();
            polygonRowEdges = new List<int>();
            polygonEdgeX0 = new List<float>();
            polygonEdgeY0 = new List<float>();
            polygonEdgeX1 = new List<float>();
            polygonEdgeY1 = new List<float>();

            obstacleWalkabilityIndices = new List<int>();
            isObstacleCornerIntersectingWithWorldBounds = new List<bool>();
        }

        public List<Float2> GetDefaultWorldBounds(AABB worldBounds)
        {
            List<Float2> points = new List<Float2>();
            points.Add(new Float2(worldBounds.minX, worldBounds.minY));
            points.Add(new Float2(worldBounds.maxX, worldBounds.minY));
            points.Add(new Float2(worldBounds.maxX, worldBounds.maxY));
            points.Add(new Float2(worldBounds.minX, worldBounds.maxY));

            return points;
        }

        public List<Float2> GetSubdividedWorldBoundEdges(List<Obstacle> obstacles, AABB worldBounds)
        {
            List<Float2> worldBoundCorners = GetDefaultWorldBounds(worldBounds);
            List<Float2> subdividedWorldBoundCorners = new List<Float2>();

            int worldBoundCornersCount = worldBoundCorners.Count;
            int obstaclesCount = obstacles.Count;

            List<float> obstacleMinimumX = new List<float>();
            List<float> obstacleMaximumX = new List<float>();
            List<float> obstacleMinimumY = new List<float>();
            List<float> obstacleMaximumY = new List<float>();
            obstacleMinimumX.Resize(obstaclesCount);
            obstacleMaximumX.Resize(obstaclesCount);
            obstacleMinimumY.Resize(obstaclesCount);
            obstacleMaximumY.Resize(obstaclesCount);

            for (int j = 0; j < obstaclesCount; j++)
            {
                int obstacleCornersCount = obstacles[j].obstacleCorners.Count;
                if (obstacleCornersCount > 0)
                {
                    float minX = obstacles[j].obstacleCorners[0].x;
                    float maxX = minX;
                    float minY = obstacles[j].obstacleCorners[0].y;
                    float maxY = minY;

                    for (int k = 1; k < obstacleCornersCount; k++)
                    {
                        Float2 obstacleCorner = obstacles[j].obstacleCorners[k];
                        minX = MathUtils.Min(minX, obstacleCorner.x);
                        maxX = MathUtils.Max(maxX, obstacleCorner.x);
                        minY = MathUtils.Min(minY, obstacleCorner.y);
                        maxY = MathUtils.Max(maxY, obstacleCorner.y);
                    }

                    obstacleMinimumX[j] = minX;
                    obstacleMaximumX[j] = maxX;
                    obstacleMinimumY[j] = minY;
                    obstacleMaximumY[j] = maxY;
                }
                else
                {
                    obstacleMinimumX[j] = 0.0f;
                    obstacleMaximumX[j] = -1.0f;
                    obstacleMinimumY[j] = 0.0f;
                    obstacleMaximumY[j] = -1.0f;
                }
            }

            for (int i = 0; i < worldBoundCornersCount; i++)
            {
                int iNext = i + 1;
                if (iNext == worldBoundCornersCount)
                {
                    iNext = 0;
                }

                Float2 p1 = worldBoundCorners[i];
                Float2 p2 = worldBoundCorners[iNext];
                float minDistanceSqr = MathUtils.FLOAT_MAX_VALUE;

                for (int j = 0; j < obstaclesCount; j++)
                {
                    int obstacleCornersCount = obstacles[j].obstacleCorners.Count;
                    for (int k = 0; k < obstacleCornersCount; k++)
                    {
                        Float2 obstacleCorner = obstacles[j].obstacleCorners[k];
                        if (worldBounds.IsInside(obstacleCorner))
                        {
                            Float2 projectedPoint = VectorUtils.FindNearestPointOnLineSegment(p1, p2, obstacleCorner);
                            float distanceSqr = (obstacleCorner - projectedPoint).LengthSquared();

                            if (distanceSqr > 0.0f && distanceSqr < minDistanceSqr)
                            {
                                minDistanceSqr = distanceSqr;
                            }
                        }
                    }
                }

                int nSubdivides = (int)(0.5f * (p2 - p1).Length() / MathUtils.Sqrt(minDistanceSqr));
                if (nSubdivides > 5)
                {
                    nSubdivides = 5;
                }

                Float2 diffP2P1 = p2 - p1;
                Float2 normal = VectorUtils.PerpendicularCounterClockwise(diffP2P1).Normalized() * 0.001f;

                for (int j = 0; j < nSubdivides; j++)
                {
                    float f1 = 1.0f * (j + 1) / (nSubdivides + 1);
                    float f2 = 1.0f - f1;

                    Float2 subdividedCorner = p1 * f1 + p2 * f2;
                    bool isInsideObstacle = false;

                    for (int k = 0; k < obstaclesCount; k++)
                    {
                        if (!isInsideObstacle)
                        {
                            Float2 subdividedCornerWithOffset = subdividedCorner + normal;

                            if (subdividedCornerWithOffset.x >= obstacleMinimumX[k] &&
                                subdividedCornerWithOffset.x <= obstacleMaximumX[k] &&
                                subdividedCornerWithOffset.y >= obstacleMinimumY[k] &&
                                subdividedCornerWithOffset.y <= obstacleMaximumY[k] &&
                                VectorUtils.IsPointInPolygonWithAabb(
                                    subdividedCornerWithOffset,
                                    obstacles[k].obstacleCorners,
                                    obstacleMinimumX[k],
                                    obstacleMaximumX[k],
                                    obstacleMinimumY[k],
                                    obstacleMaximumY[k]))
                            {
                                isInsideObstacle = true;
                            }
                        }
                    }

                    if (!isInsideObstacle)
                    {
                        subdividedWorldBoundCorners.Add(p1 * f1 + p2 * f2);
                    }
                }
            }

            int subdividedWorldBoundCornersCount = subdividedWorldBoundCorners.Count;
            for (int i = 0; i < subdividedWorldBoundCornersCount; i++)
            {
                worldBoundCorners.Add(subdividedWorldBoundCorners[i]);
            }

            return worldBoundCorners;
        }

        public void BuildArrangement(
            List<Obstacle> obstacles,
            AABB worldBounds,
            List<Float2> outPoints,
            List<ConstraintEdge> outConstraintEdges,
            List<List<int>> outObstacleIntersections,
            out int outWorldBoundCornersCount)
        {
            List<Float2> worldBoundCorners = GetSubdividedWorldBoundEdges(obstacles, worldBounds);
            outWorldBoundCornersCount = worldBoundCorners.Count;

            outPoints.Clear();
            obstacleWalkabilityIndices.Clear();
            isObstacleCornerIntersectingWithWorldBounds.Clear();

            for (int i = 0; i < outWorldBoundCornersCount; i++)
            {
                outPoints.Add(worldBoundCorners[i]);
                obstacleWalkabilityIndices.Add(-1);
                isObstacleCornerIntersectingWithWorldBounds.Add(false);
            }

            outConstraintEdges.Clear();
            if (obstacles.Count > 0)
            {
                AddObstaclesWithConstraints(
                    obstacles,
                    outConstraintEdges,
                    outPoints,
                    obstacleWalkabilityIndices,
                    outObstacleIntersections,
                    isObstacleCornerIntersectingWithWorldBounds);
            }
            else
            {
                outObstacleIntersections.Clear();
            }
        }

        public void CalculateTriangleCentroids(
            Delaunator delaunator,
            List<Float2> allPoints,
            List<DelaunatorTriangle> allTriangles,
            List<Float2> outAllTriangleCentroids)
        {
            int allTrianglesCount = allTriangles.Count;
            outAllTriangleCentroids.Resize(allTrianglesCount);

            if (allTrianglesCount == 0)
            {
                centroidGridResolution = 0;
                return;
            }

            float oneThird = 1.0f / 3.0f;
            float minimumX = MathUtils.FLOAT_MAX_VALUE;
            float maximumX = -MathUtils.FLOAT_MAX_VALUE;
            float minimumY = MathUtils.FLOAT_MAX_VALUE;
            float maximumY = -MathUtils.FLOAT_MAX_VALUE;

            for (int i = 0; i < allTrianglesCount; i++)
            {
                int e0 = 3 * i;
                Float2 p1 = allPoints[delaunator.triangles[e0]];
                Float2 p2 = allPoints[delaunator.triangles[e0 + 1]];
                Float2 p3 = allPoints[delaunator.triangles[e0 + 2]];

                Float2 centroid = (p1 + p2 + p3) * oneThird;
                outAllTriangleCentroids[i] = centroid;

                minimumX = MathUtils.Min(minimumX, centroid.x);
                maximumX = MathUtils.Max(maximumX, centroid.x);
                minimumY = MathUtils.Min(minimumY, centroid.y);
                maximumY = MathUtils.Max(maximumY, centroid.y);
            }

            centroidGridMinimumX = minimumX;
            centroidGridMaximumX = maximumX;
            centroidGridMinimumY = minimumY;
            centroidGridMaximumY = maximumY;

            centroidGridResolution = MathUtils.Clamp((int)MathUtils.Sqrt((float)allTrianglesCount), 16, 128);

            float spanX = maximumX - minimumX;
            if (spanX < 0.001f)
            {
                spanX = 1.0f;
            }
            float spanY = maximumY - minimumY;
            if (spanY < 0.001f)
            {
                spanY = 1.0f;
            }

            centroidGridInverseCellX = (float)centroidGridResolution / spanX;
            centroidGridInverseCellY = (float)centroidGridResolution / spanY;

            int totalCells = centroidGridResolution * centroidGridResolution;
            centroidGridCellCounts.Resize(totalCells);
            centroidGridCellStarts.Resize(totalCells);
            centroidGridWriteOffsets.Resize(totalCells);

            for (int i = 0; i < totalCells; i++)
            {
                centroidGridCellCounts[i] = 0;
            }

            centroidGridTriangleCells.Resize(allTrianglesCount);
            centroidGridTriangles.Resize(allTrianglesCount);

            int maximumCellIndex = centroidGridResolution - 1;
            for (int i = 0; i < allTrianglesCount; i++)
            {
                Float2 centroid = outAllTriangleCentroids[i];
                int cx = MathUtils.Clamp(
                    MathUtils.Floor((centroid.x - minimumX) * centroidGridInverseCellX),
                    0,
                    maximumCellIndex);
                int cy = MathUtils.Clamp(
                    MathUtils.Floor((centroid.y - minimumY) * centroidGridInverseCellY),
                    0,
                    maximumCellIndex);
                int cellIndex = cx * centroidGridResolution + cy;
                centroidGridTriangleCells[i] = cellIndex;
                centroidGridCellCounts[cellIndex]++;
            }

            int runningStart = 0;
            for (int i = 0; i < totalCells; i++)
            {
                centroidGridCellStarts[i] = runningStart;
                centroidGridWriteOffsets[i] = runningStart;
                runningStart += centroidGridCellCounts[i];
            }

            for (int i = 0; i < allTrianglesCount; i++)
            {
                int cellIndex = centroidGridTriangleCells[i];
                int writeIndex = centroidGridWriteOffsets[cellIndex];
                centroidGridWriteOffsets[cellIndex] = writeIndex + 1;
                centroidGridTriangles[writeIndex] = i;
            }
        }

        public void MarkObstacleTrianglesInGrid(
            List<Float2> obstacleCorners,
            int markValue,
            bool checkUnmarkedOnly,
            List<Float2> allTriangleCentroids,
            List<int> trianglesWalkability)
        {
            int cornersCount = obstacleCorners.Count;
            if (cornersCount == 0 || centroidGridResolution <= 0)
            {
                return;
            }

            float obstacleMinimumX = obstacleCorners[0].x;
            float obstacleMaximumX = obstacleMinimumX;
            float obstacleMinimumY = obstacleCorners[0].y;
            float obstacleMaximumY = obstacleMinimumY;

            for (int c = 1; c < cornersCount; c++)
            {
                Float2 corner = obstacleCorners[c];
                obstacleMinimumX = MathUtils.Min(obstacleMinimumX, corner.x);
                obstacleMaximumX = MathUtils.Max(obstacleMaximumX, corner.x);
                obstacleMinimumY = MathUtils.Min(obstacleMinimumY, corner.y);
                obstacleMaximumY = MathUtils.Max(obstacleMaximumY, corner.y);
            }

            float epsilon = 0.001f;
            if (obstacleMaximumX + epsilon < centroidGridMinimumX ||
                obstacleMinimumX - epsilon > centroidGridMaximumX ||
                obstacleMaximumY + epsilon < centroidGridMinimumY ||
                obstacleMinimumY - epsilon > centroidGridMaximumY)
            {
                return;
            }

            int maximumCellIndex = centroidGridResolution - 1;
            int minimumCellX = MathUtils.Clamp(
                MathUtils.Floor((obstacleMinimumX - epsilon - centroidGridMinimumX) * centroidGridInverseCellX),
                0,
                maximumCellIndex);
            int maximumCellX = MathUtils.Clamp(
                MathUtils.Floor((obstacleMaximumX + epsilon - centroidGridMinimumX) * centroidGridInverseCellX),
                0,
                maximumCellIndex);
            int minimumCellY = MathUtils.Clamp(
                MathUtils.Floor((obstacleMinimumY - epsilon - centroidGridMinimumY) * centroidGridInverseCellY),
                0,
                maximumCellIndex);
            int maximumCellY = MathUtils.Clamp(
                MathUtils.Floor((obstacleMaximumY + epsilon - centroidGridMinimumY) * centroidGridInverseCellY),
                0,
                maximumCellIndex);

            if (cornersCount < 16)
            {
                for (int cx = minimumCellX; cx <= maximumCellX; cx++)
                {
                    int rowOffset = cx * centroidGridResolution;
                    for (int cy = minimumCellY; cy <= maximumCellY; cy++)
                    {
                        int cellIndex = rowOffset + cy;
                        int start = centroidGridCellStarts[cellIndex];
                        int end = start + centroidGridCellCounts[cellIndex];

                        for (int entryIndex = start; entryIndex < end; entryIndex++)
                        {
                            int triangleIndex = centroidGridTriangles[entryIndex];
                            bool shouldTest = checkUnmarkedOnly
                                                  ? (trianglesWalkability[triangleIndex] == -1)
                                                  : (trianglesWalkability[triangleIndex] != -1);

                            if (shouldTest &&
                                VectorUtils.IsPointInPolygonWithAabb(
                                    allTriangleCentroids[triangleIndex],
                                    obstacleCorners,
                                    obstacleMinimumX,
                                    obstacleMaximumX,
                                    obstacleMinimumY,
                                    obstacleMaximumY))
                            {
                                trianglesWalkability[triangleIndex] = markValue;
                            }
                        }
                    }
                }
                return;
            }

            int rowCount = maximumCellY - minimumCellY + 1;
            polygonRowEdgeCounts.Resize(rowCount);
            polygonRowEdgeStarts.Resize(rowCount);
            polygonRowEdgeWriteOffsets.Resize(rowCount);
            polygonRowMinimumX.Resize(rowCount);
            polygonRowMaximumX.Resize(rowCount);

            for (int r = 0; r < rowCount; r++)
            {
                polygonRowEdgeCounts[r] = 0;
                polygonRowMinimumX[r] = MathUtils.FLOAT_MAX_VALUE;
                polygonRowMaximumX[r] = -MathUtils.FLOAT_MAX_VALUE;
            }

            polygonEdgeX0.Resize(cornersCount);
            polygonEdgeY0.Resize(cornersCount);
            polygonEdgeX1.Resize(cornersCount);
            polygonEdgeY1.Resize(cornersCount);
            polygonRowTemporaryRows.Clear();
            polygonRowTemporaryEdges.Clear();

            int prevCornerIndex = cornersCount - 1;
            for (int i = 0; i < cornersCount; i++)
            {
                float x0 = obstacleCorners[i].x;
                float y0 = obstacleCorners[i].y;
                float x1 = obstacleCorners[prevCornerIndex].x;
                float y1 = obstacleCorners[prevCornerIndex].y;
                polygonEdgeX0[i] = x0;
                polygonEdgeY0[i] = y0;
                polygonEdgeX1[i] = x1;
                polygonEdgeY1[i] = y1;
                prevCornerIndex = i;

                if (y0 != y1)
                {
                    float edgeMinimumY = MathUtils.Min(y0, y1);
                    float edgeMaximumY = MathUtils.Max(y0, y1);
                    float edgeMinimumX = MathUtils.Min(x0, x1);
                    float edgeMaximumX = MathUtils.Max(x0, x1);

                    int rowMinimum = MathUtils.Clamp(
                                         MathUtils.Floor((edgeMinimumY - epsilon - centroidGridMinimumY) * centroidGridInverseCellY),
                                         minimumCellY,
                                         maximumCellY) -
                                     minimumCellY;
                    int rowMaximum = MathUtils.Clamp(
                                         MathUtils.Floor((edgeMaximumY + epsilon - centroidGridMinimumY) * centroidGridInverseCellY),
                                         minimumCellY,
                                         maximumCellY) -
                                     minimumCellY;

                    for (int r = rowMinimum; r <= rowMaximum; r++)
                    {
                        polygonRowTemporaryRows.Add(r);
                        polygonRowTemporaryEdges.Add(i);
                        polygonRowEdgeCounts[r]++;
                        polygonRowMinimumX[r] = MathUtils.Min(polygonRowMinimumX[r], edgeMinimumX);
                        polygonRowMaximumX[r] = MathUtils.Max(polygonRowMaximumX[r], edgeMaximumX);
                    }
                }
            }

            int totalRowEntries = polygonRowTemporaryRows.Count;
            polygonRowEdges.Resize(totalRowEntries);

            int runningStart = 0;
            for (int r = 0; r < rowCount; r++)
            {
                polygonRowEdgeStarts[r] = runningStart;
                polygonRowEdgeWriteOffsets[r] = runningStart;
                runningStart += polygonRowEdgeCounts[r];
            }

            for (int k = 0; k < totalRowEntries; k++)
            {
                int r = polygonRowTemporaryRows[k];
                int writeIndex = polygonRowEdgeWriteOffsets[r];
                polygonRowEdgeWriteOffsets[r] = writeIndex + 1;
                polygonRowEdges[writeIndex] = polygonRowTemporaryEdges[k];
            }

            for (int cy = minimumCellY; cy <= maximumCellY; cy++)
            {
                int r = cy - minimumCellY;
                int rowEdgesCount = polygonRowEdgeCounts[r];
                if (rowEdgesCount > 0)
                {
                    float rowMinimumX = polygonRowMinimumX[r] - epsilon;
                    float rowMaximumX = polygonRowMaximumX[r] + epsilon;
                    int rowMinimumCellX = MathUtils.Clamp(
                        MathUtils.Floor((rowMinimumX - centroidGridMinimumX) * centroidGridInverseCellX),
                        minimumCellX,
                        maximumCellX);
                    int rowMaximumCellX = MathUtils.Clamp(
                        MathUtils.Floor((rowMaximumX - centroidGridMinimumX) * centroidGridInverseCellX),
                        minimumCellX,
                        maximumCellX);

                    int rowEdgeStart = polygonRowEdgeStarts[r];
                    int rowEdgeEnd = rowEdgeStart + rowEdgesCount;

                    for (int cx = rowMinimumCellX; cx <= rowMaximumCellX; cx++)
                    {
                        int cellIndex = cx * centroidGridResolution + cy;
                        int start = centroidGridCellStarts[cellIndex];
                        int end = start + centroidGridCellCounts[cellIndex];

                        for (int entryIndex = start; entryIndex < end; entryIndex++)
                        {
                            int triangleIndex = centroidGridTriangles[entryIndex];
                            bool shouldTest = checkUnmarkedOnly
                                                  ? (trianglesWalkability[triangleIndex] == -1)
                                                  : (trianglesWalkability[triangleIndex] != -1);

                            if (shouldTest)
                            {
                                float px = allTriangleCentroids[triangleIndex].x;
                                float py = allTriangleCentroids[triangleIndex].y;

                                if (px >= rowMinimumX && px <= rowMaximumX &&
                                    py >= obstacleMinimumY && py <= obstacleMaximumY)
                                {
                                    bool inside = false;
                                    for (int e = rowEdgeStart; e < rowEdgeEnd; e++)
                                    {
                                        int edgeIndex = polygonRowEdges[e];
                                        float iy = polygonEdgeY0[edgeIndex];
                                        float jy = polygonEdgeY1[edgeIndex];

                                        if ((iy > py) != (jy > py) &&
                                            px < (polygonEdgeX1[edgeIndex] - polygonEdgeX0[edgeIndex]) * (py - iy) / (jy - iy) + polygonEdgeX0[edgeIndex])
                                        {
                                            inside = !inside;
                                        }
                                    }

                                    if (inside)
                                    {
                                        trianglesWalkability[triangleIndex] = markValue;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public void FindWalkableEdges(
            List<Obstacle> obstacles,
            AABB worldBounds,
            Delaunator delaunator,
            List<Float2> allPoints,
            List<DelaunatorTriangle> allTriangles,
            List<DelaunatorEdge> allEdges,
            List<Float2> allTriangleCentroids,
            int totalNumberOfWorldBoundCorners,
            List<int> outTrianglesWalkability,
            List<bool> outEdgesWalkability)
        {
            outEdgesWalkability.Resize(delaunator.trianglesLen);

            int edgesWalkabilityCount = outEdgesWalkability.Count;
            for (int i = 0; i < edgesWalkabilityCount; i++)
            {
                outEdgesWalkability[i] = true;
            }

            int allTrianglesCount = allTriangles.Count;
            outTrianglesWalkability.Resize(allTrianglesCount);

            for (int i = 0; i < allTrianglesCount; i++)
            {
                outTrianglesWalkability[i] = -1;
            }

            int obstaclesCount = obstacles.Count;
            for (int i = 0; i < obstaclesCount; i++)
            {
                if (obstacles[i].isWalkabilityEnabled)
                {
                    MarkObstacleTrianglesInGrid(
                        obstacles[i].obstacleCorners,
                        i,
                        true,
                        allTriangleCentroids,
                        outTrianglesWalkability);
                }
            }

            for (int i = 0; i < obstaclesCount; i++)
            {
                if (obstacles[i].isWalkabilityEnabled && obstacles[i].isWalkable)
                {
                    MarkObstacleTrianglesInGrid(
                        obstacles[i].obstacleCorners,
                        -1,
                        false,
                        allTriangleCentroids,
                        outTrianglesWalkability);
                }
            }

            for (int i = 0; i < allTrianglesCount; i++)
            {
                if (!worldBounds.IsInside(allTriangleCentroids[i]))
                {
                    outTrianglesWalkability[i] = -2;
                }
            }

            for (int i = 0; i < allTrianglesCount; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    int e = 3 * i + j;
                    int opposite = delaunator.halfedges[e];

                    if (opposite >= 0)
                    {
                        int nextTriangle = Delaunator.TriangleOfEdge(opposite);
                        if (outTrianglesWalkability[i] != -1 && outTrianglesWalkability[nextTriangle] != -1)
                        {
                            outEdgesWalkability[e] = false;
                            outEdgesWalkability[opposite] = false;
                        }
                    }
                }
            }

            int allEdgesCount = allEdges.Count;
            int intersectionFlagsCount = isObstacleCornerIntersectingWithWorldBounds.Count;
            for (int i = 0; i < allEdgesCount; i++)
            {
                int p = allEdges[i].p;
                int q = allEdges[i].q;

                Float2 midPoint = (allPoints[p] + allPoints[q]) * 0.5f;

                if (!worldBounds.IsInside(midPoint) &&
                    p < intersectionFlagsCount &&
                    q < intersectionFlagsCount)
                {
                    if (isObstacleCornerIntersectingWithWorldBounds[p] && isObstacleCornerIntersectingWithWorldBounds[q])
                    {
                        int e = allEdges[i].index;
                        outEdgesWalkability[e] = false;
                    }
                    else if (
                        (isObstacleCornerIntersectingWithWorldBounds[p] && q < totalNumberOfWorldBoundCorners) ||
                        (isObstacleCornerIntersectingWithWorldBounds[q] && p < totalNumberOfWorldBoundCorners))
                    {
                        int e = allEdges[i].index;
                        outEdgesWalkability[e] = false;
                    }
                }
            }
        }

        public void AddObstacles(List<Obstacle> obstacles, List<Float2> outPoints)
        {
            int obstaclesCount = obstacles.Count;
            for (int i = 0; i < obstaclesCount; i++)
            {
                AddObstacle(obstacles, i, outPoints);
            }
        }

        public void AddObstaclesWithConstraints(
            List<Obstacle> obstacles,
            List<ConstraintEdge> constraintEdges,
            List<Float2> newPoints,
            List<int> newObstacleWalkablityIndices,
            List<List<int>> newObstacleIntersections,
            List<bool> newIsObstacleCornerIntersectingWithWorldBounds)
        {
            float intersectionSearchEpsilon = 0.001f;
            float intersectionParallelEpsilon = 0.00001f;
            float intersectionEndpointEpsilon = 0.00001f;
            float intersectionCollinearityEpsilon = 0.00001f;
            float broadphasePadding = 6.0f * intersectionSearchEpsilon;

            int obstaclesCount = obstacles.Count;
            while (newObstacleIntersections.Count < obstaclesCount)
            {
                newObstacleIntersections.Add(new List<int>());
            }
            if (newObstacleIntersections.Count > obstaclesCount)
            {
                newObstacleIntersections.RemoveRange(obstaclesCount, newObstacleIntersections.Count - obstaclesCount);
            }
            obstacleCornerOffsets.Resize(obstaclesCount);

            int totalCornersCount = 0;
            for (int i = 0; i < obstaclesCount; i++)
            {
                newObstacleIntersections[i].Clear();
                obstacleCornerOffsets[i] = totalCornersCount;
                totalCornersCount += obstacles[i].obstacleCorners.Count;
            }

            segmentStarts.Resize(totalCornersCount);
            segmentEnds.Resize(totalCornersCount);
            segmentMinimumX.Resize(totalCornersCount);
            segmentMaximumX.Resize(totalCornersCount);
            segmentMinimumY.Resize(totalCornersCount);
            segmentMaximumY.Resize(totalCornersCount);
            segmentObstacleIndices.Resize(totalCornersCount);
            segmentCellMinimumX.Resize(totalCornersCount);
            segmentCellMaximumX.Resize(totalCornersCount);
            segmentCellMinimumY.Resize(totalCornersCount);
            segmentCellMaximumY.Resize(totalCornersCount);

            cornerIntersectionHeads.Resize(totalCornersCount);
            cornerIntersectionCounts.Resize(totalCornersCount);
            for (int i = 0; i < totalCornersCount; i++)
            {
                cornerIntersectionHeads[i] = -1;
                cornerIntersectionCounts[i] = 0;
            }

            intersectionPointsPool.Clear();
            intersectionPartnerRecords.Clear();
            intersectionNewPointIndices.Clear();
            intersectionNextRecords.Clear();

            float allMinimumX = MathUtils.FLOAT_MAX_VALUE;
            float allMaximumX = -MathUtils.FLOAT_MAX_VALUE;
            float allMinimumY = MathUtils.FLOAT_MAX_VALUE;
            float allMaximumY = -MathUtils.FLOAT_MAX_VALUE;

            int totalCornerIndex = 0;
            for (int i = 0; i < obstaclesCount; i++)
            {
                int obstacleCornersCount = obstacles[i].obstacleCorners.Count;
                for (int j = 0; j < obstacleCornersCount; j++)
                {
                    int nextCornerIndex = j + 1;
                    if (nextCornerIndex >= obstacleCornersCount)
                    {
                        nextCornerIndex = 0;
                    }

                    Float2 segmentStart = obstacles[i].obstacleCorners[j];
                    Float2 segmentEnd = obstacles[i].obstacleCorners[nextCornerIndex];

                    float minX = MathUtils.Min(segmentStart.x, segmentEnd.x);
                    float maxX = MathUtils.Max(segmentStart.x, segmentEnd.x);
                    float minY = MathUtils.Min(segmentStart.y, segmentEnd.y);
                    float maxY = MathUtils.Max(segmentStart.y, segmentEnd.y);

                    allMinimumX = MathUtils.Min(allMinimumX, minX);
                    allMaximumX = MathUtils.Max(allMaximumX, maxX);
                    allMinimumY = MathUtils.Min(allMinimumY, minY);
                    allMaximumY = MathUtils.Max(allMaximumY, maxY);

                    segmentStarts[totalCornerIndex] = segmentStart;
                    segmentEnds[totalCornerIndex] = segmentEnd;
                    segmentMinimumX[totalCornerIndex] = minX;
                    segmentMaximumX[totalCornerIndex] = maxX;
                    segmentMinimumY[totalCornerIndex] = minY;
                    segmentMaximumY[totalCornerIndex] = maxY;
                    segmentObstacleIndices[totalCornerIndex] = i;

                    totalCornerIndex++;
                }
            }

            if (totalCornersCount > 0)
            {
                int gridResolution = MathUtils.Clamp((int)MathUtils.Sqrt((float)totalCornersCount), 16, 128);
                float spanX = allMaximumX - allMinimumX;
                if (spanX < 0.001f)
                {
                    spanX = 1.0f;
                }
                float spanY = allMaximumY - allMinimumY;
                if (spanY < 0.001f)
                {
                    spanY = 1.0f;
                }

                float inverseCellX = (float)gridResolution / spanX;
                float inverseCellY = (float)gridResolution / spanY;
                int totalCells = gridResolution * gridResolution;

                segmentGridCellCounts.Resize(totalCells);
                segmentGridCellStarts.Resize(totalCells);
                segmentGridWriteOffsets.Resize(totalCells);

                for (int i = 0; i < totalCells; i++)
                {
                    segmentGridCellCounts[i] = 0;
                }

                segmentGridTemporaryCells.Clear();
                segmentGridTemporarySegments.Clear();

                int maximumCellIndex = gridResolution - 1;
                for (int i = 0; i < totalCornersCount; i++)
                {
                    int cellMinX = MathUtils.Clamp(
                        MathUtils.Floor((segmentMinimumX[i] - broadphasePadding - allMinimumX) * inverseCellX),
                        0,
                        maximumCellIndex);
                    int cellMaxX = MathUtils.Clamp(
                        MathUtils.Floor((segmentMaximumX[i] + broadphasePadding - allMinimumX) * inverseCellX),
                        0,
                        maximumCellIndex);
                    int cellMinY = MathUtils.Clamp(
                        MathUtils.Floor((segmentMinimumY[i] - broadphasePadding - allMinimumY) * inverseCellY),
                        0,
                        maximumCellIndex);
                    int cellMaxY = MathUtils.Clamp(
                        MathUtils.Floor((segmentMaximumY[i] + broadphasePadding - allMinimumY) * inverseCellY),
                        0,
                        maximumCellIndex);

                    segmentCellMinimumX[i] = cellMinX;
                    segmentCellMaximumX[i] = cellMaxX;
                    segmentCellMinimumY[i] = cellMinY;
                    segmentCellMaximumY[i] = cellMaxY;

                    for (int cx = cellMinX; cx <= cellMaxX; cx++)
                    {
                        int rowOffset = cx * gridResolution;
                        for (int cy = cellMinY; cy <= cellMaxY; cy++)
                        {
                            int cellIndex = rowOffset + cy;
                            segmentGridTemporaryCells.Add(cellIndex);
                            segmentGridTemporarySegments.Add(i);
                            segmentGridCellCounts[cellIndex]++;
                        }
                    }
                }

                int totalEntries = segmentGridTemporaryCells.Count;
                segmentGridEntries.Resize(totalEntries);

                int runningStart = 0;
                for (int i = 0; i < totalCells; i++)
                {
                    segmentGridCellStarts[i] = runningStart;
                    segmentGridWriteOffsets[i] = runningStart;
                    runningStart += segmentGridCellCounts[i];
                }

                for (int i = 0; i < totalEntries; i++)
                {
                    int cellIndex = segmentGridTemporaryCells[i];
                    int writeIndex = segmentGridWriteOffsets[cellIndex];
                    segmentGridWriteOffsets[cellIndex] = writeIndex + 1;
                    segmentGridEntries[writeIndex] = segmentGridTemporarySegments[i];
                }

                segmentVisitedStamps.Resize(totalCornersCount);
                for (int i = 0; i < totalCornersCount; i++)
                {
                    segmentVisitedStamps[i] = 0;
                }

                for (int i = 0; i < totalCornersCount; i++)
                {
                    int currentStamp = i + 1;
                    segmentCandidates.Clear();

                    int iSegmentObstacleIndex = segmentObstacleIndices[i];
                    float iPaddedMinimumX = segmentMinimumX[i] - broadphasePadding;
                    float iPaddedMaximumX = segmentMaximumX[i] + broadphasePadding;
                    float iPaddedMinimumY = segmentMinimumY[i] - broadphasePadding;
                    float iPaddedMaximumY = segmentMaximumY[i] + broadphasePadding;

                    int cellMinX = segmentCellMinimumX[i];
                    int cellMaxX = segmentCellMaximumX[i];
                    int cellMinY = segmentCellMinimumY[i];
                    int cellMaxY = segmentCellMaximumY[i];

                    for (int cx = cellMinX; cx <= cellMaxX; cx++)
                    {
                        int rowOffset = cx * gridResolution;
                        for (int cy = cellMinY; cy <= cellMaxY; cy++)
                        {
                            int cellIndex = rowOffset + cy;
                            int start = segmentGridCellStarts[cellIndex];
                            int end = start + segmentGridCellCounts[cellIndex];

                            for (int entryIndex = start; entryIndex < end; entryIndex++)
                            {
                                int neighbour = segmentGridEntries[entryIndex];
                                if (neighbour > i && segmentVisitedStamps[neighbour] != currentStamp)
                                {
                                    segmentVisitedStamps[neighbour] = currentStamp;

                                    if (segmentObstacleIndices[neighbour] != iSegmentObstacleIndex &&
                                        segmentMinimumX[neighbour] <= iPaddedMaximumX &&
                                        segmentMaximumX[neighbour] >= iPaddedMinimumX &&
                                        segmentMinimumY[neighbour] <= iPaddedMaximumY &&
                                        segmentMaximumY[neighbour] >= iPaddedMinimumY)
                                    {
                                        segmentCandidates.Add(neighbour);
                                    }
                                }
                            }
                        }
                    }

                    int candidatesCount = segmentCandidates.Count;
                    if (candidatesCount > 1)
                    {
                        HeapSort.Sort(segmentCandidates, candidatesCount);
                    }

                    Float2 startPointI = segmentStarts[i];
                    Float2 endPointI = segmentEnds[i];

                    for (int j = 0; j < candidatesCount; j++)
                    {
                        int neighbour = segmentCandidates[j];
                        int neighbourSegmentObstacleIndex = segmentObstacleIndices[neighbour];

                        Float2 startPointNeighbour = segmentStarts[neighbour];
                        Float2 endPointNeighbour = segmentEnds[neighbour];

                        LineSegmentsIntersectionResult result = VectorUtils.LineSegmentsIntersection(
                            startPointI,
                            endPointI,
                            startPointNeighbour,
                            endPointNeighbour,
                            intersectionParallelEpsilon,
                            intersectionEndpointEpsilon);
                        if (result.intersects &&
                            !VectorUtils.PointOnLine2D(startPointNeighbour, startPointI, endPointI, intersectionCollinearityEpsilon) &&
                            !VectorUtils.PointOnLine2D(endPointNeighbour, startPointI, endPointI, intersectionCollinearityEpsilon) &&
                            !VectorUtils.PointOnLine2D(startPointI, startPointNeighbour, endPointNeighbour, intersectionCollinearityEpsilon) &&
                            !VectorUtils.PointOnLine2D(endPointI, startPointNeighbour, endPointNeighbour, intersectionCollinearityEpsilon))
                        {
                            int ownerRecord = intersectionPointsPool.Count;
                            intersectionPointsPool.Add(result.intersection);
                            intersectionPartnerRecords.Add(-1);
                            intersectionNewPointIndices.Add(-1);
                            intersectionNextRecords.Add(cornerIntersectionHeads[i]);
                            cornerIntersectionHeads[i] = ownerRecord;
                            cornerIntersectionCounts[i]++;

                            int partnerRecord = intersectionPointsPool.Count;
                            intersectionPointsPool.Add(result.intersection);
                            intersectionPartnerRecords.Add(ownerRecord);
                            intersectionNewPointIndices.Add(-1);
                            intersectionNextRecords.Add(cornerIntersectionHeads[neighbour]);
                            cornerIntersectionHeads[neighbour] = partnerRecord;
                            cornerIntersectionCounts[neighbour]++;

                            newObstacleIntersections[iSegmentObstacleIndex].Add(neighbourSegmentObstacleIndex);
                            newObstacleIntersections[neighbourSegmentObstacleIndex].Add(iSegmentObstacleIndex);
                        }
                    }
                }
            }

            constraintSegmentsBegin.Clear();
            constraintSegmentsEnd.Clear();

            for (int i = 0; i < obstaclesCount; i++)
            {
                int newPointsCountStart = newPoints.Count;
                int obstacleICornersSize = obstacles[i].obstacleCorners.Count;
                int obstacleCornerOffset = obstacleCornerOffsets[i];

                for (int j = 0; j < obstacleICornersSize; j++)
                {
                    int jNext = j + 1;
                    if (jNext >= obstacleICornersSize)
                    {
                        jNext = 0;
                    }

                    newPoints.Add(obstacles[i].obstacleCorners[j]);
                    newObstacleWalkablityIndices.Add(i);
                    newIsObstacleCornerIntersectingWithWorldBounds.Add(obstacles[i].isCornerIntersectingWithWorldBounds[j]);

                    int currentNewPointsCount = newPoints.Count;
                    constraintSegmentsBegin.Add(currentNewPointsCount - 1);
                    constraintSegmentsEnd.Add(currentNewPointsCount);

                    int segmentIndex = obstacleCornerOffset + j;
                    int intersectionPointsByCornersIJCount = cornerIntersectionCounts[segmentIndex];
                    if (intersectionPointsByCornersIJCount > 0)
                    {
                        cornerIntersectionRecords.Resize(intersectionPointsByCornersIJCount);
                        int record = cornerIntersectionHeads[segmentIndex];
                        for (int position = intersectionPointsByCornersIJCount - 1; position >= 0; position--)
                        {
                            cornerIntersectionRecords[position] = record;
                            record = intersectionNextRecords[record];
                        }

                        sortedIntersectionIndices.Resize(intersectionPointsByCornersIJCount);
                        squareDistancesFromInitialPoint.Resize(intersectionPointsByCornersIJCount);

                        Float2 cornerStart = obstacles[i].obstacleCorners[j];
                        for (int k = 0; k < intersectionPointsByCornersIJCount; k++)
                        {
                            sortedIntersectionIndices[k] = k;
                            int recordIndex = cornerIntersectionRecords[k];
                            squareDistancesFromInitialPoint[k] = (cornerStart - intersectionPointsPool[recordIndex]).LengthSquared();
                        }

                        HeapSort.Sort(sortedIntersectionIndices, squareDistancesFromInitialPoint, intersectionPointsByCornersIJCount);

                        for (int k = 0; k < intersectionPointsByCornersIJCount; k++)
                        {
                            int kSorted = sortedIntersectionIndices[k];
                            int recordIndex = cornerIntersectionRecords[kSorted];
                            int partnerRecord = intersectionPartnerRecords[recordIndex];

                            if (partnerRecord == -1)
                            {
                                newPoints.Add(intersectionPointsPool[recordIndex]);
                                newObstacleWalkablityIndices.Add(i);
                                newIsObstacleCornerIntersectingWithWorldBounds.Add(
                                    obstacles[i].isCornerIntersectingWithWorldBounds[j] &&
                                    obstacles[i].isCornerIntersectingWithWorldBounds[jNext]);

                                currentNewPointsCount = newPoints.Count;
                                constraintSegmentsBegin.Add(currentNewPointsCount - 1);
                                constraintSegmentsEnd.Add(currentNewPointsCount);
                                intersectionNewPointIndices[recordIndex] = currentNewPointsCount - 1;
                            }
                            else
                            {
                                int newPointsBeginIndex = intersectionNewPointIndices[partnerRecord];

                                int currentSegmentsEndCount = constraintSegmentsEnd.Count;
                                constraintSegmentsEnd[currentSegmentsEndCount - 1] = newPointsBeginIndex;
                                constraintSegmentsBegin.Add(newPointsBeginIndex);

                                currentNewPointsCount = newPoints.Count;
                                constraintSegmentsEnd.Add(currentNewPointsCount);
                            }
                        }
                    }
                }

                if (obstacleICornersSize > 0)
                {
                    int currentSegmentsEndCount = constraintSegmentsEnd.Count;
                    constraintSegmentsEnd[currentSegmentsEndCount - 1] = newPointsCountStart;
                }
            }

            int segmentsBeginCount = constraintSegmentsBegin.Count;
            constraintEdges.Resize(segmentsBeginCount);

            for (int i = 0; i < segmentsBeginCount; i++)
            {
                constraintEdges[i] = new ConstraintEdge
                {
                    p = constraintSegmentsBegin[i],
                    q = constraintSegmentsEnd[i]
                };
            }
        }

        public void SplitCollinearConstrainedEdges(
            List<ConstraintEdge> constraintEdges,
            List<Float2> newPoints,
            float epsilon)
        {
            bool anyEdgesAdded = true;
            int anyEdgesAddedCount = 0;
            int maxAnyEdgesAddedCount = constraintEdges.Count;
            int newPointsCount = newPoints.Count;
            List<List<int>> edgeConnections = new List<List<int>>();
            for (int i = 0; i < newPointsCount; i++)
            {
                edgeConnections.Add(new List<int>());
            }

            while (anyEdgesAdded && anyEdgesAddedCount < maxAnyEdgesAddedCount)
            {
                int constraintEdgesCount = constraintEdges.Count;
                anyEdgesAdded = false;
                anyEdgesAddedCount++;
                List<Float2> constrainedEdgeCenters = new List<Float2>();
                List<float> constrainedEdgeRadii = new List<float>();
                List<bool> affectedSegments = new List<bool>();
                constrainedEdgeCenters.Resize(constraintEdgesCount);
                constrainedEdgeRadii.Resize(constraintEdgesCount);
                affectedSegments.Resize(constraintEdgesCount);

                float constrainedEdgeMaxRadius = 0.0f;

                for (int i = 0; i < newPointsCount; i++)
                {
                    edgeConnections[i].Clear();
                }

                for (int i = 0; i < constraintEdgesCount; i++)
                {
                    int p = constraintEdges[i].p;
                    int q = constraintEdges[i].q;
                    Float2 center = (newPoints[p] + newPoints[q]) * 0.5f;
                    float radius = (center - newPoints[p]).Length();

                    constrainedEdgeCenters[i] = center;
                    constrainedEdgeRadii[i] = radius;
                    affectedSegments[i] = false;

                    constrainedEdgeMaxRadius = MathUtils.Max(constrainedEdgeMaxRadius, radius);

                    edgeConnections[p].Add(q);
                    edgeConnections[q].Add(p);
                }

                KdTree constrainedEdgeCentersKdTree = new KdTree();
                constrainedEdgeCentersKdTree.MakeFromPoints2D(constrainedEdgeCenters);

                List<int> neighbours = new List<int>();

                for (int i = 0; i < constraintEdgesCount; i++)
                {
                    if (!affectedSegments[i])
                    {
                        float searchDistance = constrainedEdgeMaxRadius + constrainedEdgeRadii[i] + 6.0f * epsilon;

                        neighbours.Clear();
                        constrainedEdgeCentersKdTree.FindNearestsBall(constrainedEdgeCenters[i], searchDistance, neighbours);
                        int neighboursCount = neighbours.Count;

                        for (int j = 0; j < neighboursCount; j++)
                        {
                            int neighbour = neighbours[j];
                            if (neighbour != i && !affectedSegments[neighbour])
                            {
                                int ip = constraintEdges[i].p;
                                int iq = constraintEdges[i].q;
                                int neighbourp = constraintEdges[neighbour].p;
                                int neighbourq = constraintEdges[neighbour].q;

                                Float2 ipPoint = newPoints[ip];
                                Float2 iqPoint = newPoints[iq];
                                Float2 neighbourpPoint = newPoints[neighbourp];
                                Float2 neighbourqPoint = newPoints[neighbourq];

                                if (VectorUtils.AreLineSegmentsCollinearAndOverlapping(ipPoint, iqPoint, neighbourpPoint, neighbourqPoint, epsilon))
                                {
                                    List<int> selectedPointIndices = new List<int>();
                                    List<Float2> selectedPoints = new List<Float2>();
                                    selectedPointIndices.Resize(4);
                                    selectedPoints.Resize(4);

                                    selectedPointIndices[0] = ip;
                                    selectedPointIndices[1] = iq;
                                    selectedPointIndices[2] = neighbourp;
                                    selectedPointIndices[3] = neighbourq;

                                    selectedPoints[0] = ipPoint;
                                    selectedPoints[1] = iqPoint;
                                    selectedPoints[2] = neighbourpPoint;
                                    selectedPoints[3] = neighbourqPoint;

                                    int masterStartPoint = 0;
                                    float masterEndStartDistanceSqr = 0.0f;

                                    for (int k = 1; k < 4; k++)
                                    {
                                        float distSqr = (selectedPoints[0] - selectedPoints[k]).LengthSquared();
                                        if (distSqr > masterEndStartDistanceSqr)
                                        {
                                            masterEndStartDistanceSqr = distSqr;
                                            masterStartPoint = k;
                                        }
                                    }

                                    List<float> distanceSqrFromMasterPoint = new List<float>();
                                    List<int> sortedIndicesFromMasterPoint = new List<int>();
                                    distanceSqrFromMasterPoint.Resize(4);
                                    sortedIndicesFromMasterPoint.Resize(4);

                                    for (int k = 0; k < 4; k++)
                                    {
                                        distanceSqrFromMasterPoint[k] = (selectedPoints[masterStartPoint] - selectedPoints[k]).LengthSquared();
                                        sortedIndicesFromMasterPoint[k] = k;
                                    }

                                    HeapSort.Sort(sortedIndicesFromMasterPoint, distanceSqrFromMasterPoint, 4);

                                    bool shouldSplit = true;

                                    for (int k = 1; k < 4; k++)
                                    {
                                        int kSortedPrevious = sortedIndicesFromMasterPoint[k - 1];
                                        int kSortedCurrent = sortedIndicesFromMasterPoint[k];

                                        int selectedPointIndexPrevious = selectedPointIndices[kSortedPrevious];
                                        int selectedPointIndexCurrent = selectedPointIndices[kSortedCurrent];

                                        if (selectedPointIndexPrevious == selectedPointIndexCurrent)
                                        {
                                            shouldSplit = false;
                                        }
                                        if (shouldSplit && edgeConnections[selectedPointIndexPrevious].Contains(selectedPointIndexCurrent))
                                        {
                                            shouldSplit = false;
                                        }
                                    }

                                    if (shouldSplit)
                                    {
                                        for (int k = 1; k < 4; k++)
                                        {
                                            int kSortedPrevious = sortedIndicesFromMasterPoint[k - 1];
                                            int kSortedCurrent = sortedIndicesFromMasterPoint[k];

                                            int selectedPointIndexPrevious = selectedPointIndices[kSortedPrevious];
                                            int selectedPointIndexCurrent = selectedPointIndices[kSortedCurrent];

                                            constraintEdges.Add(new ConstraintEdge
                                            {
                                                p = selectedPointIndexPrevious,
                                                q = selectedPointIndexCurrent
                                            });

                                            edgeConnections[selectedPointIndexPrevious].Add(selectedPointIndexCurrent);
                                            edgeConnections[selectedPointIndexCurrent].Add(selectedPointIndexPrevious);

                                            affectedSegments.Add(false);

                                            affectedSegments[i] = true;
                                            affectedSegments[neighbour] = true;
                                            anyEdgesAdded = true;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (anyEdgesAdded)
                {
                    int iNew = 0;
                    int updatedConstraintEdgesCount = constraintEdges.Count;
                    for (int i = 0; i < updatedConstraintEdgesCount; i++)
                    {
                        if (!affectedSegments[i])
                        {
                            constraintEdges[iNew] = constraintEdges[i];
                            iNew++;
                        }
                    }

                    constraintEdges.Resize(iNew);
                }
            }

            DuplicateLineSegmentsTest(constraintEdges);
            int duplicateCount = DuplicateUtils.FindDuplicatesCountKdTree(newPoints, epsilon);
            if (duplicateCount > 0)
            {
                Debug.Log("duplicateCount: " + duplicateCount.ToString());
            }
        }

        public void DuplicateLineSegmentsTest(List<ConstraintEdge> constraintEdges)
        {
            int constraintEdgesCount = constraintEdges.Count;
            for (int i = 0; i < constraintEdgesCount; i++)
            {
                int p = constraintEdges[i].p;
                int q = constraintEdges[i].q;
                for (int j = 0; j < constraintEdgesCount; j++)
                {
                    if (i != j)
                    {
                        if ((p == constraintEdges[j].p && q == constraintEdges[j].q) || (p == constraintEdges[j].q && q == constraintEdges[j].p))
                        {
                            Debug.Log("DuplicateLineSegmentsTest: " + i.ToString() + " " + j.ToString());
                        }
                    }
                }
            }
        }

        public void AddObstacle(List<Obstacle> obstacles, int obstacleIndex, List<Float2> outPoints)
        {
            Obstacle obstacle = obstacles[obstacleIndex];
            List<Float2> obstacleCorners = obstacle.obstacleCorners;

            obstacle.pointsIndexStart = outPoints.Count;
            obstacle.pointsCount = 0;

            int obstacleCornersCount = obstacleCorners.Count;
            for (int i = 0; i < obstacleCornersCount; i++)
            {
                outPoints.Add(obstacleCorners[i]);
                obstacleWalkabilityIndices.Add(obstacleIndex);
                isObstacleCornerIntersectingWithWorldBounds.Add(obstacle.isCornerIntersectingWithWorldBounds[i]);
                obstacle.pointsCount++;

                int nextCornerIndex = i + 1;
                if (nextCornerIndex >= obstacleCornersCount)
                {
                    nextCornerIndex = 0;
                }

                int nSplits = obstacle.nSplits[i];

                for (int j = 0; j < nSplits; j++)
                {
                    float p1 = 1.0f * (j + 1) / (nSplits + 1);
                    float p2 = 1.0f - p1;

                    outPoints.Add(obstacleCorners[i] * p2 + obstacleCorners[nextCornerIndex] * p1);
                    obstacleWalkabilityIndices.Add(obstacleIndex);
                    isObstacleCornerIntersectingWithWorldBounds.Add(
                        obstacle.isCornerIntersectingWithWorldBounds[i] &&
                        obstacle.isCornerIntersectingWithWorldBounds[nextCornerIndex]);

                    obstacle.pointsCount++;
                }
            }

            obstacles[obstacleIndex] = obstacle;
        }
    }
}
