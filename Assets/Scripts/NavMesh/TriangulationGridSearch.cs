using System.Collections.Generic;

namespace Rts
{
    public class TriangulationGridSearch
    {
        public AABB triangulationBounds;
        public float nodeDiameterX;
        public float nodeDiameterY;
        public float inverseNodeDiameterX;
        public float inverseNodeDiameterY;
        public int resolution;

        public List<int> trianglesStart;
        public List<int> trianglesCount;
        public List<int> trianglesByCells;

        List<int> tempCellIndices;
        List<int> tempTriangleIndices;
        List<int> tempWriteOffsets;

        public TriangulationGridSearch()
        {
            nodeDiameterX = 1.0f;
            nodeDiameterY = 1.0f;
            inverseNodeDiameterX = 1.0f;
            inverseNodeDiameterY = 1.0f;
            resolution = 0;

            trianglesStart = new List<int>();
            trianglesCount = new List<int>();
            trianglesByCells = new List<int>();
            tempCellIndices = new List<int>();
            tempTriangleIndices = new List<int>();
            tempWriteOffsets = new List<int>();
        }

        public void BeginCreate(AABB p_triangulationBounds, int p_resolution)
        {
            resolution = p_resolution;
            triangulationBounds = p_triangulationBounds;

            nodeDiameterX = (triangulationBounds.maxX - triangulationBounds.minX) / resolution;
            nodeDiameterY = (triangulationBounds.maxY - triangulationBounds.minY) / resolution;
            inverseNodeDiameterX = nodeDiameterX > 0.0f ? 1.0f / nodeDiameterX : 0.0f;
            inverseNodeDiameterY = nodeDiameterY > 0.0f ? 1.0f / nodeDiameterY : 0.0f;

            int resolutionSqr = resolution * resolution;
            trianglesCount.Resize(resolutionSqr);
            for (int i = 0; i < resolutionSqr; i++)
            {
                trianglesCount[i] = 0;
            }

            tempCellIndices.Clear();
            tempTriangleIndices.Clear();
        }

        public void AddTriangleCell(int cellIndex, int triangleIndex)
        {
            trianglesCount[cellIndex]++;
            tempCellIndices.Add(cellIndex);
            tempTriangleIndices.Add(triangleIndex);
        }

        public void FinishCreate()
        {
            int resolutionSqr = resolution * resolution;
            trianglesStart.Resize(resolutionSqr);
            tempWriteOffsets.Resize(resolutionSqr);

            int totalEntries = 0;
            for (int i = 0; i < resolutionSqr; i++)
            {
                trianglesStart[i] = totalEntries;
                tempWriteOffsets[i] = totalEntries;
                totalEntries += trianglesCount[i];
            }

            trianglesByCells.Resize(totalEntries);

            int entriesCount = tempCellIndices.Count;
            for (int k = 0; k < entriesCount; k++)
            {
                int cell = tempCellIndices[k];
                trianglesByCells[tempWriteOffsets[cell]] = tempTriangleIndices[k];
                tempWriteOffsets[cell]++;
            }
        }

        public static void ClipRowRangeForEdge(
            float colBase,
            float stepY,
            float invStepY,
            float eps,
            ref int rowMin,
            ref int rowMax)
        {
            if (stepY > 0.0f)
            {
                int minIy = -MathUtils.Floor((colBase + eps) * invStepY);
                if (minIy > rowMin)
                {
                    rowMin = minIy;
                }
            }
            else if (stepY < 0.0f)
            {
                int maxIy = MathUtils.Floor(-(colBase + eps) * invStepY);
                if (maxIy < rowMax)
                {
                    rowMax = maxIy;
                }
            }
            else if (colBase + eps < 0.0f)
            {
                rowMin = 1;
                rowMax = 0;
            }
        }

        public void RasterizeTriangle(
            int triangleIndex,
            Float2 p1,
            Float2 p2,
            Float2 p3)
        {
            int ip1x = GetGridIndexX(p1);
            int ip2x = GetGridIndexX(p2);
            int ip3x = GetGridIndexX(p3);

            int ip1y = GetGridIndexY(p1);
            int ip2y = GetGridIndexY(p2);
            int ip3y = GetGridIndexY(p3);

            int minX = MathUtils.Min(ip1x, ip2x);
            minX = MathUtils.Min(minX, ip3x);
            int maxX = MathUtils.Max(ip1x, ip2x);
            maxX = MathUtils.Max(maxX, ip3x);

            int minY = MathUtils.Min(ip1y, ip2y);
            minY = MathUtils.Min(minY, ip3y);
            int maxY = MathUtils.Max(ip1y, ip2y);
            maxY = MathUtils.Max(maxY, ip3y);

            minX = MathUtils.Clamp(minX, 0, resolution - 1);
            maxX = MathUtils.Clamp(maxX, 0, resolution - 1);
            minY = MathUtils.Clamp(minY, 0, resolution - 1);
            maxY = MathUtils.Clamp(maxY, 0, resolution - 1);

            if (minX == maxX && minY == maxY)
            {
                AddTriangleCell(minX * resolution + minY, triangleIndex);
                return;
            }

            float area2 = (p2.x - p1.x) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.x - p1.x);
            if (area2 == 0.0f)
            {
                for (int ix = minX; ix <= maxX; ix++)
                {
                    int colOffset = ix * resolution;
                    for (int iy = minY; iy <= maxY; iy++)
                    {
                        AddTriangleCell(colOffset + iy, triangleIndex);
                    }
                }
                return;
            }

            Float2 a = p1;
            Float2 b = p2;
            Float2 c = p3;
            if (area2 < 0.0f)
            {
                b = p3;
                c = p2;
            }

            float boundsMinX = triangulationBounds.minX;
            float boundsMinY = triangulationBounds.minY;

            float nx1 = -(b.y - a.y);
            float ny1 = b.x - a.x;
            float stepX1 = nx1 * nodeDiameterX;
            float stepY1 = ny1 * nodeDiameterY;
            float invStepY1 = stepY1 != 0.0f ? 1.0f / stepY1 : 0.0f;
            float base1 = nx1 * (boundsMinX + (nx1 >= 0.0f ? nodeDiameterX : 0.0f) - a.x) +
                          ny1 * (boundsMinY + (ny1 >= 0.0f ? nodeDiameterY : 0.0f) - a.y);
            float eps1 = 1e-5f * (MathUtils.Abs(stepX1) + MathUtils.Abs(stepY1));

            float nx2 = -(c.y - b.y);
            float ny2 = c.x - b.x;
            float stepX2 = nx2 * nodeDiameterX;
            float stepY2 = ny2 * nodeDiameterY;
            float invStepY2 = stepY2 != 0.0f ? 1.0f / stepY2 : 0.0f;
            float base2 = nx2 * (boundsMinX + (nx2 >= 0.0f ? nodeDiameterX : 0.0f) - b.x) +
                          ny2 * (boundsMinY + (ny2 >= 0.0f ? nodeDiameterY : 0.0f) - b.y);
            float eps2 = 1e-5f * (MathUtils.Abs(stepX2) + MathUtils.Abs(stepY2));

            float nx3 = -(a.y - c.y);
            float ny3 = a.x - c.x;
            float stepX3 = nx3 * nodeDiameterX;
            float stepY3 = ny3 * nodeDiameterY;
            float invStepY3 = stepY3 != 0.0f ? 1.0f / stepY3 : 0.0f;
            float base3 = nx3 * (boundsMinX + (nx3 >= 0.0f ? nodeDiameterX : 0.0f) - c.x) +
                          ny3 * (boundsMinY + (ny3 >= 0.0f ? nodeDiameterY : 0.0f) - c.y);
            float eps3 = 1e-5f * (MathUtils.Abs(stepX3) + MathUtils.Abs(stepY3));

            for (int ix = minX; ix <= maxX; ix++)
            {
                int rowMin = minY;
                int rowMax = maxY;
                float fx = (float)ix;

                ClipRowRangeForEdge(base1 + fx * stepX1, stepY1, invStepY1, eps1, ref rowMin, ref rowMax);
                if (rowMin <= rowMax)
                {
                    ClipRowRangeForEdge(base2 + fx * stepX2, stepY2, invStepY2, eps2, ref rowMin, ref rowMax);
                    if (rowMin <= rowMax)
                    {
                        ClipRowRangeForEdge(base3 + fx * stepX3, stepY3, invStepY3, eps3, ref rowMin, ref rowMax);
                        if (rowMin <= rowMax)
                        {
                            int colOffset = ix * resolution;
                            for (int iy = rowMin; iy <= rowMax; iy++)
                            {
                                AddTriangleCell(colOffset + iy, triangleIndex);
                            }
                        }
                    }
                }
            }
        }

        public static bool DoesTriangleOverlapCell(
            Float2 p1,
            Float2 p2,
            Float2 p3,
            float cellMinX,
            float cellMaxX,
            float cellMinY,
            float cellMaxY)
        {
            float area2 = (p2.x - p1.x) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.x - p1.x);
            if (area2 == 0.0f)
            {
                return true;
            }

            Float2 a = p1;
            Float2 b = p2;
            Float2 c = p3;
            if (area2 < 0.0f)
            {
                b = p3;
                c = p2;
            }

            float nx1 = -(b.y - a.y);
            float ny1 = b.x - a.x;
            float px1 = nx1 >= 0.0f ? cellMaxX : cellMinX;
            float py1 = ny1 >= 0.0f ? cellMaxY : cellMinY;
            if (nx1 * (px1 - a.x) + ny1 * (py1 - a.y) < 0.0f)
            {
                return false;
            }

            float nx2 = -(c.y - b.y);
            float ny2 = c.x - b.x;
            float px2 = nx2 >= 0.0f ? cellMaxX : cellMinX;
            float py2 = ny2 >= 0.0f ? cellMaxY : cellMinY;
            if (nx2 * (px2 - b.x) + ny2 * (py2 - b.y) < 0.0f)
            {
                return false;
            }

            float nx3 = -(a.y - c.y);
            float ny3 = a.x - c.x;
            float px3 = nx3 >= 0.0f ? cellMaxX : cellMinX;
            float py3 = ny3 >= 0.0f ? cellMaxY : cellMinY;
            if (nx3 * (px3 - c.x) + ny3 * (py3 - c.y) < 0.0f)
            {
                return false;
            }

            return true;
        }

        public void Create(
            AABB p_triangulationBounds,
            int p_resolution,
            Delaunator p_delaunator,
            List<Float2> p_delaunatorPoints,
            int p_trianglesCount,
            List<bool> p_trianglesMask)
        {
            BeginCreate(p_triangulationBounds, p_resolution);

            for (int i = 0; i < p_trianglesCount; i++)
            {
                if (p_trianglesMask[i])
                {
                    int e0 = 3 * i;
                    int tp1 = p_delaunator.triangles[e0];
                    int tp2 = p_delaunator.triangles[e0 + 1];
                    int tp3 = p_delaunator.triangles[e0 + 2];

                    Float2 p1 = p_delaunatorPoints[tp1];
                    Float2 p2 = p_delaunatorPoints[tp2];
                    Float2 p3 = p_delaunatorPoints[tp3];

                    RasterizeTriangle(i, p1, p2, p3);
                }
            }

            FinishCreate();
        }

        public int FindTriangleForPoint(
            Float2 p_position,
            Delaunator p_delaunator,
            List<Float2> p_delaunatorPoints)
        {
            int ix = GetGridIndexX(p_position);
            int iy = GetGridIndexY(p_position);

            if (ix > -1 && ix < resolution && iy > -1 && iy < resolution)
            {
                int k = ix * resolution + iy;

                int start = trianglesStart[k];
                int count = trianglesCount[k];

                for (int i = 0; i < count; i++)
                {
                    int triangle = trianglesByCells[start + i];

                    int e0 = 3 * triangle;
                    int ip1 = p_delaunator.triangles[e0];
                    int ip2 = p_delaunator.triangles[e0 + 1];
                    int ip3 = p_delaunator.triangles[e0 + 2];

                    if (VectorUtils.PointInTriangle(p_position, p_delaunatorPoints[ip1], p_delaunatorPoints[ip2], p_delaunatorPoints[ip3]))
                    {
                        return triangle;
                    }
                }
            }

            return -1;
        }

        public int FindTriangleForPointFiltered(
            Float2 p_position,
            Delaunator p_delaunator,
            List<Float2> p_delaunatorPoints,
            List<int> p_trianglesWalkability,
            bool p_requireWalkable)
        {
            int ix = GetGridIndexX(p_position);
            int iy = GetGridIndexY(p_position);

            if (ix > -1 && ix < resolution && iy > -1 && iy < resolution)
            {
                int k = ix * resolution + iy;

                int start = trianglesStart[k];
                int count = trianglesCount[k];

                for (int i = 0; i < count; i++)
                {
                    int triangle = trianglesByCells[start + i];
                    bool isWalkable = p_trianglesWalkability[triangle] == -1;

                    if (isWalkable == p_requireWalkable)
                    {
                        int e0 = 3 * triangle;
                        int ip1 = p_delaunator.triangles[e0];
                        int ip2 = p_delaunator.triangles[e0 + 1];
                        int ip3 = p_delaunator.triangles[e0 + 2];

                        if (VectorUtils.PointInTriangle(p_position, p_delaunatorPoints[ip1], p_delaunatorPoints[ip2], p_delaunatorPoints[ip3]))
                        {
                            return triangle;
                        }
                    }
                }
            }

            return -1;
        }

        public int FindWalkableTriangleForPoint(
            Float2 p_position,
            Delaunator p_delaunator,
            List<Float2> p_delaunatorPoints,
            List<int> p_trianglesWalkability)
        {
            return FindTriangleForPointFiltered(p_position, p_delaunator, p_delaunatorPoints, p_trianglesWalkability, true);
        }

        public int FindUnwalkableTriangleForPoint(
            Float2 p_position,
            Delaunator p_delaunator,
            List<Float2> p_delaunatorPoints,
            List<int> p_trianglesWalkability)
        {
            return FindTriangleForPointFiltered(p_position, p_delaunator, p_delaunatorPoints, p_trianglesWalkability, false);
        }

        public int GetGridIndexX(Float2 position)
        {
            return (int)((position.x - triangulationBounds.minX) * inverseNodeDiameterX);
        }

        public int GetGridIndexY(Float2 position)
        {
            return (int)((position.y - triangulationBounds.minY) * inverseNodeDiameterY);
        }
    }
}
