using System.Collections.Generic;

namespace Rts
{
    public class FixedPointGridNavMeshBuilder
    {
        public double originX;
        public double originY;
        public double coordinateScale;
        public double inverseCoordinateScale;
        public long boundsWidthFixed;
        public long boundsHeightFixed;

        List<double> clipInputX;
        List<double> clipInputY;
        List<double> clipOutputX;
        List<double> clipOutputY;
        List<long> polygonX;
        List<long> polygonY;

        List<long> segmentAx;
        List<long> segmentAy;
        List<long> segmentBx;
        List<long> segmentBy;
        List<int> segmentUnwalkableDelta;
        List<int> segmentWalkableDelta;
        List<byte> segmentIsWorldBound;
        List<byte> segmentIsLong;
        List<byte> segmentIsDirty;
        List<int> segmentObstacleId;
        List<int> segmentDynamicObstacleIndex;
        List<int> segmentDynamicDirection;
        List<int> segmentChunkId;
        List<long> segmentMinX;
        List<long> segmentMaxX;
        List<long> segmentMinY;
        List<long> segmentMaxY;

        List<int> gridBucketStarts;
        List<int> gridBucketCursors;
        List<int> gridEntryCells;
        List<int> gridEntrySegment;
        List<int> gridSortedSegment;
        List<int> segmentCellOffsets;
        List<int> segmentCellCounts;
        List<int> segmentVisitedStamps;
        List<int> longSegments;
        List<int> dirtySegmentsList;
        List<int> probeCells;

        List<long> obsPolyX;
        List<long> obsPolyY;
        List<int> obsPolyStarts;
        List<int> obsPolyCounts;
        List<long> obsMinX;
        List<long> obsMaxX;
        List<long> obsMinY;
        List<long> obsMaxY;
        List<byte> obsIsConvex;
        List<byte> obsIsSelfSimple;
        List<byte> obsTouchesBounds;
        List<byte> obsIsIsolated;

        List<int> chunkObsId;
        List<long> chunkMinX;
        List<long> chunkMaxX;
        List<long> chunkMinY;
        List<long> chunkMaxY;
        List<byte> chunkIsLong;
        List<int> chunkCellOffsets;
        List<int> chunkCellCounts;
        List<int> chunkVisitedStamps;
        List<int> longChunks;
        List<int> obsChunkStarts;
        List<int> obsChunkCounts;
        List<int> chunkOverlapA;
        List<int> chunkOverlapB;
        List<int> chunkSegStarts;
        List<int> chunkSegEnds;
        List<int> chunkEdgeCounts;
        List<int> chunkEdgeStarts;
        List<int> chunkSortedEdges;
        List<byte> chunkHasDirtyEdge;

        bool hasStaticCache;
        int cachedStaticObstaclesCount;
        int cachedStaticObstaclesVersion;
        AABB cachedStaticBounds;
        long cachedStaticMinDistBottom;
        long cachedStaticMinDistRight;
        long cachedStaticMinDistTop;
        long cachedStaticMinDistLeft;
        bool cachedStaticTouchesWorldBounds;
        List<long> cachedStaticPolyX;
        List<long> cachedStaticPolyY;
        List<int> cachedStaticPolyStarts;
        List<int> cachedStaticPolyCounts;
        List<long> cachedStaticMinX;
        List<long> cachedStaticMinY;
        List<long> cachedStaticMaxX;
        List<long> cachedStaticMaxY;
        List<byte> cachedStaticIsConvex;
        List<byte> cachedStaticIsSelfSimple;
        List<byte> cachedStaticTouchesBounds;
        List<long> cachedStaticChunkMinX;
        List<long> cachedStaticChunkMinY;
        List<long> cachedStaticChunkMaxX;
        List<long> cachedStaticChunkMaxY;
        List<int> cachedStaticChunkStarts;
        List<int> cachedStaticChunkCounts;

        List<int> segmentSplitHeads;
        List<int> segmentSplitCounts;
        List<long> splitPointX;
        List<long> splitPointY;
        List<int> splitPointNext;
        List<long> temporarySplitX;
        List<long> temporarySplitY;
        List<long> temporarySplitProjection;
        List<int> temporarySplitOrder;

        List<long> vertexX;
        List<long> vertexY;
        List<int> vertexHashTable;

        List<int> canonicalEdgeU;
        List<int> canonicalEdgeV;
        List<int> canonicalEdgeUnwalkableDelta;
        List<int> canonicalEdgeWalkableDelta;
        List<int> canonicalEdgeBaseUnwalkableDelta;
        List<int> canonicalEdgeBaseWalkableDelta;
        List<byte> canonicalEdgeIsWorldBound;
        List<byte> canonicalEdgeIsDirty;
        List<byte> canonicalEdgeIsDynamicConstraint;
        List<int> canonicalEdgeChunkId;
        List<int> edgeHashTable;

        List<int> dynamicEdgeContribEdge;
        List<int> dynamicEdgeContribObstacle;
        List<int> dynamicEdgeContribSign;
        List<int> compactedEdgeMap;
        List<byte> compactedEdgeSwapped;

        public List<int> compactedVertexMap;
        public List<long> compactedVertexX;
        public List<long> compactedVertexY;
        List<byte> vertexOnObstacle;

        List<int> triangleUnwalkableWinding;
        List<int> triangleWalkableWinding;
        List<int> bfsQueue;

        long[] boundaryStartX;
        long[] boundaryStartY;
        long[] boundaryEndX;
        long[] boundaryEndY;
        long[] boundarySpan;
        long[] boundaryMinDist;
        int[] boundarySubdivides;

        public FixedPointGridNavMeshBuilder()
        {
            originX = 0.0;
            originY = 0.0;
            coordinateScale = 1.0;
            inverseCoordinateScale = 1.0;
            boundsWidthFixed = 1;
            boundsHeightFixed = 1;
            hasStaticCache = false;
            cachedStaticObstaclesCount = 0;
            cachedStaticObstaclesVersion = -1;
            cachedStaticBounds = new AABB
            {
                minX = 0.0f,
                maxX = 0.0f,
                minY = 0.0f,
                maxY = 0.0f
            };
            cachedStaticMinDistBottom = 1;
            cachedStaticMinDistRight = 1;
            cachedStaticMinDistTop = 1;
            cachedStaticMinDistLeft = 1;
            cachedStaticTouchesWorldBounds = false;

            clipInputX = new List<double>();
            clipInputY = new List<double>();
            clipOutputX = new List<double>();
            clipOutputY = new List<double>();
            polygonX = new List<long>();
            polygonY = new List<long>();

            segmentAx = new List<long>();
            segmentAy = new List<long>();
            segmentBx = new List<long>();
            segmentBy = new List<long>();
            segmentUnwalkableDelta = new List<int>();
            segmentWalkableDelta = new List<int>();
            segmentIsWorldBound = new List<byte>();
            segmentIsLong = new List<byte>();
            segmentIsDirty = new List<byte>();
            segmentObstacleId = new List<int>();
            segmentDynamicObstacleIndex = new List<int>();
            segmentDynamicDirection = new List<int>();
            segmentChunkId = new List<int>();
            segmentMinX = new List<long>();
            segmentMaxX = new List<long>();
            segmentMinY = new List<long>();
            segmentMaxY = new List<long>();

            gridBucketStarts = new List<int>();
            gridBucketCursors = new List<int>();
            gridEntryCells = new List<int>();
            gridEntrySegment = new List<int>();
            gridSortedSegment = new List<int>();
            segmentCellOffsets = new List<int>();
            segmentCellCounts = new List<int>();
            segmentVisitedStamps = new List<int>();
            longSegments = new List<int>();
            dirtySegmentsList = new List<int>();
            probeCells = new List<int>();

            obsPolyX = new List<long>();
            obsPolyY = new List<long>();
            obsPolyStarts = new List<int>();
            obsPolyCounts = new List<int>();
            obsMinX = new List<long>();
            obsMaxX = new List<long>();
            obsMinY = new List<long>();
            obsMaxY = new List<long>();
            obsIsConvex = new List<byte>();
            obsIsSelfSimple = new List<byte>();
            obsTouchesBounds = new List<byte>();
            obsIsIsolated = new List<byte>();

            chunkObsId = new List<int>();
            chunkMinX = new List<long>();
            chunkMaxX = new List<long>();
            chunkMinY = new List<long>();
            chunkMaxY = new List<long>();
            chunkIsLong = new List<byte>();
            chunkCellOffsets = new List<int>();
            chunkCellCounts = new List<int>();
            chunkVisitedStamps = new List<int>();
            longChunks = new List<int>();
            obsChunkStarts = new List<int>();
            obsChunkCounts = new List<int>();
            chunkOverlapA = new List<int>();
            chunkOverlapB = new List<int>();
            chunkSegStarts = new List<int>();
            chunkSegEnds = new List<int>();
            chunkEdgeCounts = new List<int>();
            chunkEdgeStarts = new List<int>();
            chunkSortedEdges = new List<int>();
            chunkHasDirtyEdge = new List<byte>();

            cachedStaticPolyX = new List<long>();
            cachedStaticPolyY = new List<long>();
            cachedStaticPolyStarts = new List<int>();
            cachedStaticPolyCounts = new List<int>();
            cachedStaticMinX = new List<long>();
            cachedStaticMinY = new List<long>();
            cachedStaticMaxX = new List<long>();
            cachedStaticMaxY = new List<long>();
            cachedStaticIsConvex = new List<byte>();
            cachedStaticIsSelfSimple = new List<byte>();
            cachedStaticTouchesBounds = new List<byte>();
            cachedStaticChunkMinX = new List<long>();
            cachedStaticChunkMinY = new List<long>();
            cachedStaticChunkMaxX = new List<long>();
            cachedStaticChunkMaxY = new List<long>();
            cachedStaticChunkStarts = new List<int>();
            cachedStaticChunkCounts = new List<int>();

            segmentSplitHeads = new List<int>();
            segmentSplitCounts = new List<int>();
            splitPointX = new List<long>();
            splitPointY = new List<long>();
            splitPointNext = new List<int>();
            temporarySplitX = new List<long>();
            temporarySplitY = new List<long>();
            temporarySplitProjection = new List<long>();
            temporarySplitOrder = new List<int>();

            vertexX = new List<long>();
            vertexY = new List<long>();
            vertexHashTable = new List<int>();

            canonicalEdgeU = new List<int>();
            canonicalEdgeV = new List<int>();
            canonicalEdgeUnwalkableDelta = new List<int>();
            canonicalEdgeWalkableDelta = new List<int>();
            canonicalEdgeBaseUnwalkableDelta = new List<int>();
            canonicalEdgeBaseWalkableDelta = new List<int>();
            canonicalEdgeIsWorldBound = new List<byte>();
            canonicalEdgeIsDirty = new List<byte>();
            canonicalEdgeIsDynamicConstraint = new List<byte>();
            canonicalEdgeChunkId = new List<int>();
            edgeHashTable = new List<int>();

            dynamicEdgeContribEdge = new List<int>();
            dynamicEdgeContribObstacle = new List<int>();
            dynamicEdgeContribSign = new List<int>();
            compactedEdgeMap = new List<int>();
            compactedEdgeSwapped = new List<byte>();

            compactedVertexMap = new List<int>();
            compactedVertexX = new List<long>();
            compactedVertexY = new List<long>();
            vertexOnObstacle = new List<byte>();

            triangleUnwalkableWinding = new List<int>();
            triangleWalkableWinding = new List<int>();
            bfsQueue = new List<int>();

            boundaryStartX = new long[4];
            boundaryStartY = new long[4];
            boundaryEndX = new long[4];
            boundaryEndY = new long[4];
            boundarySpan = new long[4];
            boundaryMinDist = new long[4];
            boundarySubdivides = new int[4];
        }

        public static long AbsInt64(long value)
        {
            return value < 0 ? -value : value;
        }

        public static long MinInt64(long a, long b)
        {
            return a < b ? a : b;
        }

        public static long MaxInt64(long a, long b)
        {
            return a > b ? a : b;
        }

        public static long ClampInt64(long value, long minValue, long maxValue)
        {
            if (value < minValue)
            {
                return minValue;
            }
            if (value > maxValue)
            {
                return maxValue;
            }
            return value;
        }

        public static int ClampInt(int value, int minValue, int maxValue)
        {
            if (value < minValue)
            {
                return minValue;
            }
            if (value > maxValue)
            {
                return maxValue;
            }
            return value;
        }

        public static double ClampDouble(double value, double minValue, double maxValue)
        {
            if (value < minValue)
            {
                return minValue;
            }
            if (value > maxValue)
            {
                return maxValue;
            }
            return value;
        }

        public static long RoundDoubleToInt64(double value)
        {
            if (value >= 0.0)
            {
                return (long)(value + 0.5);
            }
            return (long)(value - 0.5);
        }

        public static long OrientCrossProduct(
            long ax,
            long ay,
            long bx,
            long by,
            long cx,
            long cy)
        {
            return (bx - ax) * (cy - ay) - (by - ay) * (cx - ax);
        }

        public static bool IsPolygonStrictlyConvex(
            List<long> xs,
            List<long> ys,
            int start,
            int count,
            long area2,
            long polyWidth,
            long polyHeight)
        {
            if (count < 3)
            {
                return false;
            }
            if (area2 <= 4 * MaxInt64(polyWidth, polyHeight))
            {
                return false;
            }

            int localMinimaCount = 0;
            for (int c = 0; c < count; c++)
            {
                int prevIdx = c == 0 ? (count - 1) : (c - 1);
                int nextIdx = (c + 1 == count) ? 0 : (c + 1);

                long px = xs[start + prevIdx];
                long py = ys[start + prevIdx];
                long cx = xs[start + c];
                long cy = ys[start + c];
                long nx = xs[start + nextIdx];
                long ny = ys[start + nextIdx];

                if (OrientCrossProduct(px, py, cx, cy, nx, ny) <= 0)
                {
                    return false;
                }

                bool lessThanPrev = (cy < py) || (cy == py && cx < px);
                bool lessThanNext = (cy < ny) || (cy == ny && cx < nx);
                if (lessThanPrev && lessThanNext)
                {
                    localMinimaCount++;
                }
            }

            return localMinimaCount == 1;
        }

        public static bool SegmentsCanInteractSamePolygon(
            long ax,
            long ay,
            long bx,
            long by,
            long cx,
            long cy,
            long dx,
            long dy)
        {
            long minAx = MinInt64(ax, bx);
            long maxAx = MaxInt64(ax, bx);
            long minCx = MinInt64(cx, dx);
            long maxCx = MaxInt64(cx, dx);
            if (maxAx + 1 < minCx || minAx - 1 > maxCx)
            {
                return false;
            }

            long minAy = MinInt64(ay, by);
            long maxAy = MaxInt64(ay, by);
            long minCy = MinInt64(cy, dy);
            long maxCy = MaxInt64(cy, dy);
            if (maxAy + 1 < minCy || minAy - 1 > maxCy)
            {
                return false;
            }

            long dax = bx - ax;
            long day = by - ay;
            long dcx = dx - cx;
            long dcy = dy - cy;

            bool shareAc = (ax == cx && ay == cy);
            bool shareAd = (ax == dx && ay == dy);
            bool shareBc = (bx == cx && by == cy);
            bool shareBd = (bx == dx && by == dy);

            long maxAxisA = MaxInt64(AbsInt64(dax), AbsInt64(day));
            long maxAxisC = MaxInt64(AbsInt64(dcx), AbsInt64(dcy));
            long lenSqA = dax * dax + day * day;
            long lenSqC = dcx * dcx + dcy * dcy;

            if (shareAc || shareAd || shareBc || shareBd)
            {
                long crossDir = AbsInt64(dax * dcy - day * dcx);
                long maxAxisBoth = MaxInt64(maxAxisA, maxAxisC);
                if (2 * crossDir <= maxAxisBoth)
                {
                    if (!shareAc && !shareBc && cx >= minAx - 1 && cx <= maxAx + 1 && cy >= minAy - 1 && cy <= maxAy + 1)
                    {
                        long cVal = dax * (cy - ay) - day * (cx - ax);
                        if (2 * AbsInt64(cVal) <= maxAxisA)
                        {
                            long dot = dax * (cx - ax) + day * (cy - ay);
                            if (dot > 0 && dot < lenSqA)
                            {
                                return true;
                            }
                        }
                    }
                    if (!shareAd && !shareBd && dx >= minAx - 1 && dx <= maxAx + 1 && dy >= minAy - 1 && dy <= maxAy + 1)
                    {
                        long cVal = dax * (dy - ay) - day * (dx - ax);
                        if (2 * AbsInt64(cVal) <= maxAxisA)
                        {
                            long dot = dax * (dx - ax) + day * (dy - ay);
                            if (dot > 0 && dot < lenSqA)
                            {
                                return true;
                            }
                        }
                    }
                    if (!shareAc && !shareAd && ax >= minCx - 1 && ax <= maxCx + 1 && ay >= minCy - 1 && ay <= maxCy + 1)
                    {
                        long cVal = dcx * (ay - cy) - dcy * (ax - cx);
                        if (2 * AbsInt64(cVal) <= maxAxisC)
                        {
                            long dot = dcx * (ax - cx) + dcy * (ay - cy);
                            if (dot > 0 && dot < lenSqC)
                            {
                                return true;
                            }
                        }
                    }
                    if (!shareBc && !shareBd && bx >= minCx - 1 && bx <= maxCx + 1 && by >= minCy - 1 && by <= maxCy + 1)
                    {
                        long cVal = dcx * (by - cy) - dcy * (bx - cx);
                        if (2 * AbsInt64(cVal) <= maxAxisC)
                        {
                            long dot = dcx * (bx - cx) + dcy * (by - cy);
                            if (dot > 0 && dot < lenSqC)
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }

            if (cx >= minAx - 1 && cx <= maxAx + 1 && cy >= minAy - 1 && cy <= maxAy + 1)
            {
                long cVal = dax * (cy - ay) - day * (cx - ax);
                if (2 * AbsInt64(cVal) <= maxAxisA)
                {
                    long dot = dax * (cx - ax) + day * (cy - ay);
                    if (dot > 0 && dot < lenSqA)
                    {
                        return true;
                    }
                }
            }
            if (dx >= minAx - 1 && dx <= maxAx + 1 && dy >= minAy - 1 && dy <= maxAy + 1)
            {
                long cVal = dax * (dy - ay) - day * (dx - ax);
                if (2 * AbsInt64(cVal) <= maxAxisA)
                {
                    long dot = dax * (dx - ax) + day * (dy - ay);
                    if (dot > 0 && dot < lenSqA)
                    {
                        return true;
                    }
                }
            }
            if (ax >= minCx - 1 && ax <= maxCx + 1 && ay >= minCy - 1 && ay <= maxCy + 1)
            {
                long cVal = dcx * (ay - cy) - dcy * (ax - cx);
                if (2 * AbsInt64(cVal) <= maxAxisC)
                {
                    long dot = dcx * (ax - cx) + dcy * (ay - cy);
                    if (dot > 0 && dot < lenSqC)
                    {
                        return true;
                    }
                }
            }
            if (bx >= minCx - 1 && bx <= maxCx + 1 && by >= minCy - 1 && by <= maxCy + 1)
            {
                long cVal = dcx * (by - cy) - dcy * (bx - cx);
                if (2 * AbsInt64(cVal) <= maxAxisC)
                {
                    long dot = dcx * (bx - cx) + dcy * (by - cy);
                    if (dot > 0 && dot < lenSqC)
                    {
                        return true;
                    }
                }
            }

            long orientation1 = OrientCrossProduct(ax, ay, bx, by, cx, cy);
            long orientation2 = OrientCrossProduct(ax, ay, bx, by, dx, dy);
            long orientation3 = OrientCrossProduct(cx, cy, dx, dy, ax, ay);
            long orientation4 = OrientCrossProduct(cx, cy, dx, dy, bx, by);

            bool straddlesAb = (orientation1 > 0 && orientation2 < 0) || (orientation1 < 0 && orientation2 > 0);
            bool straddlesCd = (orientation3 > 0 && orientation4 < 0) || (orientation3 < 0 && orientation4 > 0);
            return straddlesAb && straddlesCd;
        }

        public static int ComputeGridShift(
            long targetCellSize,
            long widthFixed,
            long heightFixed,
            int maxTotalCells)
        {
            int shift = 4;
            for (int step = 0; step < 46; step++)
            {
                long cellSize = 1L << shift;
                long cols = (widthFixed >> shift) + 1;
                long rows = (heightFixed >> shift) + 1;
                long totalCells = cols * rows;
                if (cellSize >= targetCellSize && totalCells <= (long)maxTotalCells)
                {
                    return shift;
                }
                shift++;
            }
            return shift;
        }

        public static bool CheckPolygonSelfSimple(
            List<long> xs,
            List<long> ys,
            int start,
            int count,
            long polyMinX,
            long polyMaxX,
            long polyMinY,
            long polyMaxY)
        {
            if (count < 3)
            {
                return false;
            }

            long spanSum = 0;
            for (int e = 0; e < count; e++)
            {
                int nextE = (e + 1 == count) ? 0 : (e + 1);
                long ex = xs[start + e];
                long ey = ys[start + e];
                long nx = xs[start + nextE];
                long ny = ys[start + nextE];
                spanSum += MaxInt64(AbsInt64(nx - ex), AbsInt64(ny - ey));
            }

            long polyWidth = MaxInt64(1, polyMaxX - polyMinX);
            long polyHeight = MaxInt64(1, polyMaxY - polyMinY);
            long avgSpan = MaxInt64(16, (spanSum / count) * 2);
            int cellShift = ComputeGridShift(avgSpan, polyWidth + 2, polyHeight + 2, 4096);
            int cols = (int)((polyWidth + 2) >> cellShift) + 1;
            int rows = (int)((polyHeight + 2) >> cellShift) + 1;
            int totalCells = cols * rows;

            List<int> cellCounts = new List<int>();
            List<int> cellStarts = new List<int>();
            List<int> cellCursors = new List<int>();
            cellCounts.Resize(totalCells);
            cellStarts.Resize(totalCells + 1);
            cellCursors.Resize(totalCells);
            for (int c = 0; c < totalCells; c++)
            {
                cellCounts[c] = 0;
            }

            const int maxCellsPerEdge = 64;
            List<int> edgeCellOffsets = new List<int>();
            List<int> edgeCellCounts = new List<int>();
            List<byte> edgeIsLong = new List<byte>();
            List<int> edgeEntryCells = new List<int>();
            List<int> edgeEntryEdges = new List<int>();
            List<int> localLongEdges = new List<int>();
            edgeCellOffsets.Resize(count);
            edgeCellCounts.Resize(count);
            edgeIsLong.Resize(count);

            for (int e = 0; e < count; e++)
            {
                int nextE = (e + 1 == count) ? 0 : (e + 1);
                long ax = xs[start + e] - polyMinX + 1;
                long ay = ys[start + e] - polyMinY + 1;
                long bx = xs[start + nextE] - polyMinX + 1;
                long by = ys[start + nextE] - polyMinY + 1;

                int cx0 = (int)(ClampInt64(MinInt64(ax, bx) - 1, 0, polyWidth + 2) >> cellShift);
                int cx1 = (int)(ClampInt64(MaxInt64(ax, bx) + 1, 0, polyWidth + 2) >> cellShift);
                int cy0 = (int)(ClampInt64(MinInt64(ay, by) - 1, 0, polyHeight + 2) >> cellShift);
                int cy1 = (int)(ClampInt64(MaxInt64(ay, by) + 1, 0, polyHeight + 2) >> cellShift);

                long spanCells = (long)(cx1 - cx0 + 1) * (long)(cy1 - cy0 + 1);
                if (spanCells <= maxCellsPerEdge)
                {
                    edgeIsLong[e] = 0;
                    edgeCellOffsets[e] = edgeEntryEdges.Count;
                    edgeCellCounts[e] = (int)spanCells;
                    for (int cx = cx0; cx <= cx1; cx++)
                    {
                        int colBase = cx * rows;
                        for (int cy = cy0; cy <= cy1; cy++)
                        {
                            int cell = colBase + cy;
                            edgeEntryCells.Add(cell);
                            edgeEntryEdges.Add(e);
                            cellCounts[cell]++;
                        }
                    }
                }
                else
                {
                    edgeIsLong[e] = 1;
                    edgeCellOffsets[e] = 0;
                    edgeCellCounts[e] = 0;
                    localLongEdges.Add(e);
                }
            }

            int running = 0;
            for (int c = 0; c < totalCells; c++)
            {
                cellStarts[c] = running;
                cellCursors[c] = running;
                running += cellCounts[c];
            }
            cellStarts[totalCells] = running;

            int entriesCount = edgeEntryEdges.Count;
            List<int> sortedEdges = new List<int>();
            sortedEdges.Resize(entriesCount);
            for (int k = 0; k < entriesCount; k++)
            {
                int cell = edgeEntryCells[k];
                int slot = cellCursors[cell];
                cellCursors[cell] = slot + 1;
                sortedEdges[slot] = edgeEntryEdges[k];
            }

            List<int> stamps = new List<int>();
            stamps.Resize(count);
            for (int e = 0; e < count; e++)
            {
                stamps[e] = 0;
            }

            for (int e = 0; e < count; e++)
            {
                if (edgeIsLong[e] == 0)
                {
                    int nextE = (e + 1 == count) ? 0 : (e + 1);
                    long ax = xs[start + e];
                    long ay = ys[start + e];
                    long bx = xs[start + nextE];
                    long by = ys[start + nextE];

                    int stamp = e + 1;
                    int offset = edgeCellOffsets[e];
                    int cCount = edgeCellCounts[e];
                    for (int k = 0; k < cCount; k++)
                    {
                        int cell = edgeEntryCells[offset + k];
                        int sStart = cellStarts[cell];
                        int sEnd = cellStarts[cell + 1];
                        for (int slot = sStart; slot < sEnd; slot++)
                        {
                            int other = sortedEdges[slot];
                            if (other > e && stamps[other] != stamp)
                            {
                                stamps[other] = stamp;
                                int nextO = (other + 1 == count) ? 0 : (other + 1);
                                if (SegmentsCanInteractSamePolygon(
                                        ax,
                                        ay,
                                        bx,
                                        by,
                                        xs[start + other],
                                        ys[start + other],
                                        xs[start + nextO],
                                        ys[start + nextO]))
                                {
                                    return false;
                                }
                            }
                        }
                    }
                }
            }

            int longCount = localLongEdges.Count;
            for (int l = 0; l < longCount; l++)
            {
                int e = localLongEdges[l];
                int nextE = (e + 1 == count) ? 0 : (e + 1);
                long ax = xs[start + e];
                long ay = ys[start + e];
                long bx = xs[start + nextE];
                long by = ys[start + nextE];

                for (int other = 0; other < count; other++)
                {
                    if (other != e)
                    {
                        bool already = edgeIsLong[other] != 0 && other < e;
                        if (!already)
                        {
                            int nextO = (other + 1 == count) ? 0 : (other + 1);
                            if (SegmentsCanInteractSamePolygon(
                                    ax,
                                    ay,
                                    bx,
                                    by,
                                    xs[start + other],
                                    ys[start + other],
                                    xs[start + nextO],
                                    ys[start + nextO]))
                            {
                                return false;
                            }
                        }
                    }
                }
            }

            return true;
        }

        public static ulong HashVertexKey(long x, long y)
        {
            ulong h1 = unchecked((ulong)x * 11400714819323198485UL);
            ulong h2 = unchecked((ulong)y * 14029467366897019727UL);
            ulong h = h1 ^ (h2 >> 17) ^ (h2 << 13);
            h ^= (h >> 30);
            h = unchecked(h * 13787848793156543929UL);
            h ^= (h >> 27);
            return h;
        }

        public static ulong HashEdgeKey(int u, int v)
        {
            ulong packed = ((ulong)(uint)u << 32) | (ulong)(uint)v;
            packed ^= (packed >> 30);
            packed = unchecked(packed * 13787848793156543929UL);
            packed ^= (packed >> 27);
            return packed;
        }

        public static void ClipPolygonAgainstHalfplane(
            int planeType,
            double planeValue,
            List<double> inputX,
            List<double> inputY,
            List<double> outputX,
            List<double> outputY)
        {
            outputX.Clear();
            outputY.Clear();

            int inputCount = inputX.Count;
            if (inputCount == 0)
            {
                return;
            }

            double previousX = inputX[inputCount - 1];
            double previousY = inputY[inputCount - 1];
            bool previousInside = false;
            if (planeType == 0)
            {
                previousInside = previousX >= planeValue;
            }
            else if (planeType == 1)
            {
                previousInside = previousX <= planeValue;
            }
            else if (planeType == 2)
            {
                previousInside = previousY >= planeValue;
            }
            else
            {
                previousInside = previousY <= planeValue;
            }

            for (int i = 0; i < inputCount; i++)
            {
                double currentX = inputX[i];
                double currentY = inputY[i];
                bool currentInside = false;
                if (planeType == 0)
                {
                    currentInside = currentX >= planeValue;
                }
                else if (planeType == 1)
                {
                    currentInside = currentX <= planeValue;
                }
                else if (planeType == 2)
                {
                    currentInside = currentY >= planeValue;
                }
                else
                {
                    currentInside = currentY <= planeValue;
                }

                if (currentInside != previousInside)
                {
                    double intersectX = currentX;
                    double intersectY = currentY;
                    if (planeType == 0 || planeType == 1)
                    {
                        double deltaX = currentX - previousX;
                        double t = MathUtils.Abs(deltaX) > 1e-12 ? (planeValue - previousX) / deltaX : 0.0;
                        intersectX = planeValue;
                        intersectY = previousY + t * (currentY - previousY);
                    }
                    else
                    {
                        double deltaY = currentY - previousY;
                        double t = MathUtils.Abs(deltaY) > 1e-12 ? (planeValue - previousY) / deltaY : 0.0;
                        intersectX = previousX + t * (currentX - previousX);
                        intersectY = planeValue;
                    }
                    outputX.Add(intersectX);
                    outputY.Add(intersectY);
                }

                if (currentInside)
                {
                    outputX.Add(currentX);
                    outputY.Add(currentY);
                }

                previousX = currentX;
                previousY = currentY;
                previousInside = currentInside;
            }
        }

        public void InvalidateStaticObstacleCache()
        {
            hasStaticCache = false;
        }

        public bool CollectSegmentGridCellsFlat(
            long ax,
            long ay,
            long bx,
            long by,
            long minX,
            long maxX,
            long minY,
            long maxY,
            int cellShift,
            int gridRows,
            int maxCells,
            List<int> outCells)
        {
            int initialSize = outCells.Count;

            int cx0 = (int)(ClampInt64(minX - 1, 0, boundsWidthFixed) >> cellShift);
            int cx1 = (int)(ClampInt64(maxX + 1, 0, boundsWidthFixed) >> cellShift);
            int cy0 = (int)(ClampInt64(minY - 1, 0, boundsHeightFixed) >> cellShift);
            int cy1 = (int)(ClampInt64(maxY + 1, 0, boundsHeightFixed) >> cellShift);

            long spanCellsX = (long)(cx1 - cx0 + 1);
            long spanCellsY = (long)(cy1 - cy0 + 1);
            if (cx0 == cx1 || cy0 == cy1 || spanCellsX * spanCellsY <= 16)
            {
                if (spanCellsX * spanCellsY > (long)maxCells)
                {
                    return false;
                }
                for (int cx = cx0; cx <= cx1; cx++)
                {
                    int colBase = cx * gridRows;
                    for (int cy = cy0; cy <= cy1; cy++)
                    {
                        outCells.Add(colBase + cy);
                    }
                }
                return true;
            }

            double invCellSizeD = 1.0 / (double)(1L << cellShift);
            double cellSizeD = (double)(1L << cellShift);
            double boundsHD = (double)boundsHeightFixed;
            double boundsWD = (double)boundsWidthFixed;
            int pushed = 0;

            if (spanCellsX <= spanCellsY)
            {
                double daxD = (double)(bx - ax);
                double dayD = (double)(by - ay);
                if (MathUtils.Abs(daxD) < 1e-12)
                {
                    if (spanCellsX * spanCellsY > (long)maxCells)
                    {
                        return false;
                    }
                    for (int cx = cx0; cx <= cx1; cx++)
                    {
                        int colBase = cx * gridRows;
                        for (int cy = cy0; cy <= cy1; cy++)
                        {
                            outCells.Add(colBase + cy);
                        }
                    }
                    return true;
                }

                double invDax = 1.0 / daxD;
                double axD = (double)ax;
                double ayD = (double)ay;

                for (int cx = cx0; cx <= cx1; cx++)
                {
                    double slabX0 = (double)cx * cellSizeD - 2.0;
                    double slabX1 = (double)(cx + 1) * cellSizeD + 2.0;
                    double t0 = (slabX0 - axD) * invDax;
                    double t1 = (slabX1 - axD) * invDax;
                    double tLo = ClampDouble(MathUtils.Min(t0, t1), 0.0, 1.0);
                    double tHi = ClampDouble(MathUtils.Max(t0, t1), 0.0, 1.0);

                    if (tLo <= tHi)
                    {
                        double yA = ayD + tLo * dayD;
                        double yB = ayD + tHi * dayD;
                        double slabMinY = ClampDouble(MathUtils.Min(yA, yB) - 2.0, 0.0, boundsHD);
                        double slabMaxY = ClampDouble(MathUtils.Max(yA, yB) + 2.0, 0.0, boundsHD);
                        int rowY0 = ClampInt((int)(slabMinY * invCellSizeD), cy0, cy1);
                        int rowY1 = ClampInt((int)(slabMaxY * invCellSizeD), cy0, cy1);

                        int colBase = cx * gridRows;
                        for (int cy = rowY0; cy <= rowY1; cy++)
                        {
                            if (pushed >= maxCells)
                            {
                                outCells.Resize(initialSize);
                                return false;
                            }
                            outCells.Add(colBase + cy);
                            pushed++;
                        }
                    }
                }
                return true;
            }

            double daxD2 = (double)(bx - ax);
            double dayD2 = (double)(by - ay);
            if (MathUtils.Abs(dayD2) < 1e-12)
            {
                if (spanCellsX * spanCellsY > (long)maxCells)
                {
                    return false;
                }
                for (int cx = cx0; cx <= cx1; cx++)
                {
                    int colBase = cx * gridRows;
                    for (int cy = cy0; cy <= cy1; cy++)
                    {
                        outCells.Add(colBase + cy);
                    }
                }
                return true;
            }

            double invDay = 1.0 / dayD2;
            double axD2 = (double)ax;
            double ayD2 = (double)ay;

            for (int cy = cy0; cy <= cy1; cy++)
            {
                double slabY0 = (double)cy * cellSizeD - 2.0;
                double slabY1 = (double)(cy + 1) * cellSizeD + 2.0;
                double t0 = (slabY0 - ayD2) * invDay;
                double t1 = (slabY1 - ayD2) * invDay;
                double tLo = ClampDouble(MathUtils.Min(t0, t1), 0.0, 1.0);
                double tHi = ClampDouble(MathUtils.Max(t0, t1), 0.0, 1.0);

                if (tLo <= tHi)
                {
                    double xA = axD2 + tLo * daxD2;
                    double xB = axD2 + tHi * daxD2;
                    double slabMinX = ClampDouble(MathUtils.Min(xA, xB) - 2.0, 0.0, boundsWD);
                    double slabMaxX = ClampDouble(MathUtils.Max(xA, xB) + 2.0, 0.0, boundsWD);
                    int colX0 = ClampInt((int)(slabMinX * invCellSizeD), cx0, cx1);
                    int colX1 = ClampInt((int)(slabMaxX * invCellSizeD), cx0, cx1);

                    for (int cx = colX0; cx <= colX1; cx++)
                    {
                        if (pushed >= maxCells)
                        {
                            outCells.Resize(initialSize);
                            return false;
                        }
                        outCells.Add(cx * gridRows + cy);
                        pushed++;
                    }
                }
            }
            return true;
        }

        public void PrepareObstaclePolygon(
            Obstacle obstacle,
            AABB worldBounds,
            bool computeSelfSimple,
            ref long minDistBottom,
            ref long minDistRight,
            ref long minDistTop,
            ref long minDistLeft,
            ref bool anyObstacleTouchesWorldBounds,
            List<long> destPolyX,
            List<long> destPolyY,
            List<int> destPolyStarts,
            List<int> destPolyCounts,
            List<long> destMinX,
            List<long> destMinY,
            List<long> destMaxX,
            List<long> destMaxY,
            List<byte> destIsConvex,
            List<byte> destIsSelfSimple,
            List<byte> destTouchesBounds,
            List<long> destChunkMinX,
            List<long> destChunkMinY,
            List<long> destChunkMaxX,
            List<long> destChunkMaxY,
            List<int> destChunkStarts,
            List<int> destChunkCounts)
        {
            int polyStart = destPolyX.Count;
            int chunkStart = destChunkMinX.Count;
            int polyCountResult = 0;
            int chunkCountResult = 0;
            long obMinX = boundsWidthFixed;
            long obMaxX = 0;
            long obMinY = boundsHeightFixed;
            long obMaxY = 0;
            byte isConvex = 0;
            byte isSelfSimple = 0;
            byte touchesBounds = 0;

            int rawCornersCount = obstacle.obstacleCorners.Count;
            if (rawCornersCount >= 3)
            {
                bool allCornersInside = true;
                for (int c = 0; c < rawCornersCount; c++)
                {
                    Float2 corner = obstacle.obstacleCorners[c];
                    if (corner.x < worldBounds.minX ||
                        corner.x > worldBounds.maxX ||
                        corner.y < worldBounds.minY ||
                        corner.y > worldBounds.maxY)
                    {
                        allCornersInside = false;
                        touchesBounds = 1;
                        anyObstacleTouchesWorldBounds = true;
                        break;
                    }
                }

                polygonX.Clear();
                polygonY.Clear();

                if (allCornersInside)
                {
                    for (int c = 0; c < rawCornersCount; c++)
                    {
                        Float2 corner = obstacle.obstacleCorners[c];
                        long ix = ClampInt64(RoundDoubleToInt64(((double)corner.x - originX) * coordinateScale), 0, boundsWidthFixed);
                        long iy = ClampInt64(RoundDoubleToInt64(((double)corner.y - originY) * coordinateScale), 0, boundsHeightFixed);
                        int existingPolyCount = polygonX.Count;
                        if (existingPolyCount == 0 ||
                            ix != polygonX[existingPolyCount - 1] ||
                            iy != polygonY[existingPolyCount - 1])
                        {
                            polygonX.Add(ix);
                            polygonY.Add(iy);
                        }
                    }
                }
                else
                {
                    clipInputX.Clear();
                    clipInputY.Clear();
                    for (int c = 0; c < rawCornersCount; c++)
                    {
                        clipInputX.Add((double)obstacle.obstacleCorners[c].x);
                        clipInputY.Add((double)obstacle.obstacleCorners[c].y);
                    }

                    ClipPolygonAgainstHalfplane(0, (double)worldBounds.minX, clipInputX, clipInputY, clipOutputX, clipOutputY);
                    ClipPolygonAgainstHalfplane(1, (double)worldBounds.maxX, clipOutputX, clipOutputY, clipInputX, clipInputY);
                    ClipPolygonAgainstHalfplane(2, (double)worldBounds.minY, clipInputX, clipInputY, clipOutputX, clipOutputY);
                    ClipPolygonAgainstHalfplane(3, (double)worldBounds.maxY, clipOutputX, clipOutputY, clipInputX, clipInputY);

                    int clippedCount = clipInputX.Count;
                    if (clippedCount >= 3)
                    {
                        for (int c = 0; c < clippedCount; c++)
                        {
                            long ix = ClampInt64(RoundDoubleToInt64((clipInputX[c] - originX) * coordinateScale), 0, boundsWidthFixed);
                            long iy = ClampInt64(RoundDoubleToInt64((clipInputY[c] - originY) * coordinateScale), 0, boundsHeightFixed);
                            int existingPolyCount = polygonX.Count;
                            if (existingPolyCount == 0 ||
                                ix != polygonX[existingPolyCount - 1] ||
                                iy != polygonY[existingPolyCount - 1])
                            {
                                polygonX.Add(ix);
                                polygonY.Add(iy);
                            }
                        }
                    }
                }

                int polyCount = polygonX.Count;
                if (polyCount >= 2 &&
                    polygonX[0] == polygonX[polyCount - 1] &&
                    polygonY[0] == polygonY[polyCount - 1])
                {
                    polygonX.RemoveAt(polyCount - 1);
                    polygonY.RemoveAt(polyCount - 1);
                    polyCount--;
                }

                if (polyCount >= 3)
                {
                    long area2 = 0;
                    int prev = polyCount - 1;
                    for (int c = 0; c < polyCount; c++)
                    {
                        area2 += polygonX[prev] * polygonY[c] - polygonX[c] * polygonY[prev];
                        prev = c;

                        long vx = polygonX[c];
                        long vy = polygonY[c];
                        if (vx < obMinX)
                        {
                            obMinX = vx;
                        }
                        if (vx > obMaxX)
                        {
                            obMaxX = vx;
                        }
                        if (vy < obMinY)
                        {
                            obMinY = vy;
                        }
                        if (vy > obMaxY)
                        {
                            obMaxY = vy;
                        }
                        if (vx <= 1 || vx >= boundsWidthFixed - 1 || vy <= 1 || vy >= boundsHeightFixed - 1)
                        {
                            touchesBounds = 1;
                            anyObstacleTouchesWorldBounds = true;
                        }
                        if (vy > 0 && vy < minDistBottom)
                        {
                            minDistBottom = vy;
                        }
                        if (vy < boundsHeightFixed && (boundsHeightFixed - vy) < minDistTop)
                        {
                            minDistTop = boundsHeightFixed - vy;
                        }
                        if (vx > 0 && vx < minDistLeft)
                        {
                            minDistLeft = vx;
                        }
                        if (vx < boundsWidthFixed && (boundsWidthFixed - vx) < minDistRight)
                        {
                            minDistRight = boundsWidthFixed - vx;
                        }
                    }

                    if (area2 != 0)
                    {
                        if (area2 < 0)
                        {
                            area2 = -area2;
                            int half = polyCount / 2;
                            for (int c = 0; c < half; c++)
                            {
                                int oppositeIndex = polyCount - 1 - c;
                                long swapX = polygonX[c];
                                long swapY = polygonY[c];
                                polygonX[c] = polygonX[oppositeIndex];
                                polygonY[c] = polygonY[oppositeIndex];
                                polygonX[oppositeIndex] = swapX;
                                polygonY[oppositeIndex] = swapY;
                            }
                        }

                        for (int c = 0; c < polyCount; c++)
                        {
                            destPolyX.Add(polygonX[c]);
                            destPolyY.Add(polygonY[c]);
                        }
                        polyCountResult = polyCount;

                        if (IsPolygonStrictlyConvex(destPolyX, destPolyY, polyStart, polyCount, area2, obMaxX - obMinX, obMaxY - obMinY))
                        {
                            isConvex = 1;
                            isSelfSimple = 1;
                        }
                        else if (computeSelfSimple && CheckPolygonSelfSimple(destPolyX, destPolyY, polyStart, polyCount, obMinX, obMaxX, obMinY, obMaxY))
                        {
                            isSelfSimple = 1;
                        }

                        const int edgesPerChunk = 16;
                        if (polyCount <= edgesPerChunk)
                        {
                            destChunkMinX.Add(obMinX);
                            destChunkMinY.Add(obMinY);
                            destChunkMaxX.Add(obMaxX);
                            destChunkMaxY.Add(obMaxY);
                            chunkCountResult = 1;
                        }
                        else
                        {
                            for (int cStart = 0; cStart < polyCount; cStart += edgesPerChunk)
                            {
                                int cEnd = cStart + edgesPerChunk;
                                if (cEnd > polyCount)
                                {
                                    cEnd = polyCount;
                                }
                                long cMinX = boundsWidthFixed;
                                long cMaxX = 0;
                                long cMinY = boundsHeightFixed;
                                long cMaxY = 0;
                                for (int c = cStart; c < cEnd; c++)
                                {
                                    int prevC = c == 0 ? (polyCount - 1) : (c - 1);
                                    long ax = polygonX[prevC];
                                    long ay = polygonY[prevC];
                                    long bx = polygonX[c];
                                    long by = polygonY[c];
                                    long segMinX = MinInt64(ax, bx);
                                    long segMaxX = MaxInt64(ax, bx);
                                    long segMinY = MinInt64(ay, by);
                                    long segMaxY = MaxInt64(ay, by);
                                    if (segMinX < cMinX)
                                    {
                                        cMinX = segMinX;
                                    }
                                    if (segMaxX > cMaxX)
                                    {
                                        cMaxX = segMaxX;
                                    }
                                    if (segMinY < cMinY)
                                    {
                                        cMinY = segMinY;
                                    }
                                    if (segMaxY > cMaxY)
                                    {
                                        cMaxY = segMaxY;
                                    }
                                }
                                destChunkMinX.Add(cMinX);
                                destChunkMinY.Add(cMinY);
                                destChunkMaxX.Add(cMaxX);
                                destChunkMaxY.Add(cMaxY);
                                chunkCountResult++;
                            }
                        }
                    }
                }
            }

            destPolyStarts.Add(polyStart);
            destPolyCounts.Add(polyCountResult);
            destMinX.Add(obMinX);
            destMinY.Add(obMinY);
            destMaxX.Add(obMaxX);
            destMaxY.Add(obMaxY);
            destIsConvex.Add(isConvex);
            destIsSelfSimple.Add(isSelfSimple);
            destTouchesBounds.Add(touchesBounds);
            destChunkStarts.Add(chunkStart);
            destChunkCounts.Add(chunkCountResult);
        }

        public void MarkBroadphaseChunksOverlapping(int chunkA, int chunkB)
        {
            const long broadphaseMargin = 8;
            if (chunkMaxX[chunkA] + broadphaseMargin >= chunkMinX[chunkB] &&
                chunkMinX[chunkA] - broadphaseMargin <= chunkMaxX[chunkB] &&
                chunkMaxY[chunkA] + broadphaseMargin >= chunkMinY[chunkB] &&
                chunkMinY[chunkA] - broadphaseMargin <= chunkMaxY[chunkB])
            {
                int obsA = chunkObsId[chunkA];
                int obsB = chunkObsId[chunkB];
                if (obsA != obsB)
                {
                    obsIsIsolated[obsA] = 0;
                    obsIsIsolated[obsB] = 0;
                }
                chunkOverlapA.Add(chunkA);
                chunkOverlapB.Add(chunkB);
            }
        }

        public void PushWorkingSegment(
            long ax,
            long ay,
            long bx,
            long by,
            int unwalkableDelta,
            int walkableDelta,
            byte isWorldBound,
            byte isDirty,
            int obstacleId,
            int dynamicObstacleIndex,
            int dynamicDirection,
            int chunkId)
        {
            if (ax == bx && ay == by)
            {
                return;
            }
            segmentAx.Add(ax);
            segmentAy.Add(ay);
            segmentBx.Add(bx);
            segmentBy.Add(by);
            segmentUnwalkableDelta.Add(unwalkableDelta);
            segmentWalkableDelta.Add(walkableDelta);
            segmentIsWorldBound.Add(isWorldBound);
            segmentIsDirty.Add(isDirty);
            segmentObstacleId.Add(obstacleId);
            segmentDynamicObstacleIndex.Add(dynamicObstacleIndex);
            segmentDynamicDirection.Add(dynamicDirection);
            segmentChunkId.Add(chunkId);
        }

        public void AddSplitPointToSegment(int segmentIndex, long x, long y)
        {
            int nodeIndex = splitPointX.Count;
            splitPointX.Add(x);
            splitPointY.Add(y);
            splitPointNext.Add(segmentSplitHeads[segmentIndex]);
            segmentSplitHeads[segmentIndex] = nodeIndex;
            segmentSplitCounts[segmentIndex]++;
        }

        public void CheckPointSnappedToSegment(
            int segmentIndex,
            long px,
            long py,
            long ax,
            long ay,
            long bx,
            long by,
            long minX,
            long maxX,
            long minY,
            long maxY,
            long dax,
            long day)
        {
            if ((px == ax && py == ay) || (px == bx && py == by))
            {
                return;
            }

            if (px >= minX - 1 && px <= maxX + 1 && py >= minY - 1 && py <= maxY + 1)
            {
                long maxAxis = MaxInt64(AbsInt64(dax), AbsInt64(day));
                long cross = dax * (py - ay) - day * (px - ax);
                if (2 * AbsInt64(cross) <= maxAxis)
                {
                    long dot = dax * (px - ax) + day * (py - ay);
                    long lengthSquare = dax * dax + day * day;
                    if (dot > 0 && dot < lengthSquare)
                    {
                        AddSplitPointToSegment(segmentIndex, px, py);
                    }
                }
            }
        }

        public void TestSegmentPair(int i, int j)
        {
            long minAx = segmentMinX[i];
            long maxAx = segmentMaxX[i];
            long minCx = segmentMinX[j];
            long maxCx = segmentMaxX[j];
            if (maxAx + 1 < minCx || minAx - 1 > maxCx)
            {
                return;
            }

            long minAy = segmentMinY[i];
            long maxAy = segmentMaxY[i];
            long minCy = segmentMinY[j];
            long maxCy = segmentMaxY[j];
            if (maxAy + 1 < minCy || minAy - 1 > maxCy)
            {
                return;
            }

            long ax = segmentAx[i];
            long ay = segmentAy[i];
            long bx = segmentBx[i];
            long by = segmentBy[i];

            long cx = segmentAx[j];
            long cy = segmentAy[j];
            long dx = segmentBx[j];
            long dy = segmentBy[j];

            long dax = bx - ax;
            long day = by - ay;
            long dcx = dx - cx;
            long dcy = dy - cy;

            bool shareAc = (ax == cx && ay == cy);
            bool shareAd = (ax == dx && ay == dy);
            bool shareBc = (bx == cx && by == cy);
            bool shareBd = (bx == dx && by == dy);

            if (shareAc || shareAd || shareBc || shareBd)
            {
                long crossDir = AbsInt64(dax * dcy - day * dcx);
                long maxAxisA = MaxInt64(AbsInt64(dax), AbsInt64(day));
                long maxAxisC = MaxInt64(AbsInt64(dcx), AbsInt64(dcy));
                long maxAxisBoth = MaxInt64(maxAxisA, maxAxisC);
                if (2 * crossDir <= maxAxisBoth)
                {
                    if (!shareAc && !shareBc)
                    {
                        CheckPointSnappedToSegment(i, cx, cy, ax, ay, bx, by, minAx, maxAx, minAy, maxAy, dax, day);
                    }
                    if (!shareAd && !shareBd)
                    {
                        CheckPointSnappedToSegment(i, dx, dy, ax, ay, bx, by, minAx, maxAx, minAy, maxAy, dax, day);
                    }
                    if (!shareAc && !shareAd)
                    {
                        CheckPointSnappedToSegment(j, ax, ay, cx, cy, dx, dy, minCx, maxCx, minCy, maxCy, dcx, dcy);
                    }
                    if (!shareBc && !shareBd)
                    {
                        CheckPointSnappedToSegment(j, bx, by, cx, cy, dx, dy, minCx, maxCx, minCy, maxCy, dcx, dcy);
                    }
                }
                return;
            }

            CheckPointSnappedToSegment(i, cx, cy, ax, ay, bx, by, minAx, maxAx, minAy, maxAy, dax, day);
            CheckPointSnappedToSegment(i, dx, dy, ax, ay, bx, by, minAx, maxAx, minAy, maxAy, dax, day);
            CheckPointSnappedToSegment(j, ax, ay, cx, cy, dx, dy, minCx, maxCx, minCy, maxCy, dcx, dcy);
            CheckPointSnappedToSegment(j, bx, by, cx, cy, dx, dy, minCx, maxCx, minCy, maxCy, dcx, dcy);

            long orientation1 = OrientCrossProduct(ax, ay, bx, by, cx, cy);
            long orientation2 = OrientCrossProduct(ax, ay, bx, by, dx, dy);
            long orientation3 = OrientCrossProduct(cx, cy, dx, dy, ax, ay);
            long orientation4 = OrientCrossProduct(cx, cy, dx, dy, bx, by);

            bool straddlesAb = (orientation1 > 0 && orientation2 < 0) || (orientation1 < 0 && orientation2 > 0);
            bool straddlesCd = (orientation3 > 0 && orientation4 < 0) || (orientation3 < 0 && orientation4 > 0);

            if (straddlesAb && straddlesCd)
            {
                double denominator = (double)dax * (double)dcy - (double)day * (double)dcx;
                if (MathUtils.Abs(denominator) > 1e-12)
                {
                    double t = ((double)(cx - ax) * (double)dcy - (double)(cy - ay) * (double)dcx) / denominator;
                    long intersectionX = ClampInt64(RoundDoubleToInt64((double)ax + t * (double)dax), 0, boundsWidthFixed);
                    long intersectionY = ClampInt64(RoundDoubleToInt64((double)ay + t * (double)day), 0, boundsHeightFixed);

                    AddSplitPointToSegment(i, intersectionX, intersectionY);
                    AddSplitPointToSegment(j, intersectionX, intersectionY);
                }
            }
        }

        public static bool HasPointSnappedToSegment(
            long px,
            long py,
            long ax,
            long ay,
            long bx,
            long by,
            long minX,
            long maxX,
            long minY,
            long maxY,
            long dax,
            long day)
        {
            if ((px == ax && py == ay) || (px == bx && py == by))
            {
                return false;
            }

            if (px >= minX - 1 && px <= maxX + 1 && py >= minY - 1 && py <= maxY + 1)
            {
                long maxAxis = MaxInt64(AbsInt64(dax), AbsInt64(day));
                long cross = dax * (py - ay) - day * (px - ax);
                if (2 * AbsInt64(cross) <= maxAxis)
                {
                    long dot = dax * (px - ax) + day * (py - ay);
                    long lengthSquare = dax * dax + day * day;
                    if (dot > 0 && dot < lengthSquare)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public bool HasCanonicalEdgePairSplit(int e1, int e2)
        {
            long minAx = segmentMinX[e1];
            long maxAx = segmentMaxX[e1];
            long minCx = segmentMinX[e2];
            long maxCx = segmentMaxX[e2];
            if (maxAx + 1 < minCx || minAx - 1 > maxCx)
            {
                return false;
            }

            long minAy = segmentMinY[e1];
            long maxAy = segmentMaxY[e1];
            long minCy = segmentMinY[e2];
            long maxCy = segmentMaxY[e2];
            if (maxAy + 1 < minCy || minAy - 1 > maxCy)
            {
                return false;
            }

            int u1 = canonicalEdgeU[e1];
            int v1 = canonicalEdgeV[e1];
            int u2 = canonicalEdgeU[e2];
            int v2 = canonicalEdgeV[e2];

            long ax = vertexX[u1];
            long ay = vertexY[u1];
            long bx = vertexX[v1];
            long by = vertexY[v1];

            long cx = vertexX[u2];
            long cy = vertexY[u2];
            long dx = vertexX[v2];
            long dy = vertexY[v2];

            long dax = bx - ax;
            long day = by - ay;
            long dcx = dx - cx;
            long dcy = dy - cy;

            bool shareAc = u1 == u2;
            bool shareAd = u1 == v2;
            bool shareBc = v1 == u2;
            bool shareBd = v1 == v2;

            if (shareAc || shareAd || shareBc || shareBd)
            {
                long crossDir = AbsInt64(dax * dcy - day * dcx);
                long maxAxisA = MaxInt64(AbsInt64(dax), AbsInt64(day));
                long maxAxisC = MaxInt64(AbsInt64(dcx), AbsInt64(dcy));
                long maxAxisBoth = MaxInt64(maxAxisA, maxAxisC);
                if (2 * crossDir <= maxAxisBoth)
                {
                    if (!shareAc && !shareBc)
                    {
                        if (HasPointSnappedToSegment(cx, cy, ax, ay, bx, by, minAx, maxAx, minAy, maxAy, dax, day))
                        {
                            return true;
                        }
                    }
                    if (!shareAd && !shareBd)
                    {
                        if (HasPointSnappedToSegment(dx, dy, ax, ay, bx, by, minAx, maxAx, minAy, maxAy, dax, day))
                        {
                            return true;
                        }
                    }
                    if (!shareAc && !shareAd)
                    {
                        if (HasPointSnappedToSegment(ax, ay, cx, cy, dx, dy, minCx, maxCx, minCy, maxCy, dcx, dcy))
                        {
                            return true;
                        }
                    }
                    if (!shareBc && !shareBd)
                    {
                        if (HasPointSnappedToSegment(bx, by, cx, cy, dx, dy, minCx, maxCx, minCy, maxCy, dcx, dcy))
                        {
                            return true;
                        }
                    }
                }
                return false;
            }

            if (HasPointSnappedToSegment(cx, cy, ax, ay, bx, by, minAx, maxAx, minAy, maxAy, dax, day))
            {
                return true;
            }
            if (HasPointSnappedToSegment(dx, dy, ax, ay, bx, by, minAx, maxAx, minAy, maxAy, dax, day))
            {
                return true;
            }
            if (HasPointSnappedToSegment(ax, ay, cx, cy, dx, dy, minCx, maxCx, minCy, maxCy, dcx, dcy))
            {
                return true;
            }
            if (HasPointSnappedToSegment(bx, by, cx, cy, dx, dy, minCx, maxCx, minCy, maxCy, dcx, dcy))
            {
                return true;
            }

            long orientation1 = OrientCrossProduct(ax, ay, bx, by, cx, cy);
            long orientation2 = OrientCrossProduct(ax, ay, bx, by, dx, dy);
            long orientation3 = OrientCrossProduct(cx, cy, dx, dy, ax, ay);
            long orientation4 = OrientCrossProduct(cx, cy, dx, dy, bx, by);

            bool straddlesAb = (orientation1 > 0 && orientation2 < 0) || (orientation1 < 0 && orientation2 > 0);
            bool straddlesCd = (orientation3 > 0 && orientation4 < 0) || (orientation3 < 0 && orientation4 > 0);

            if (straddlesAb && straddlesCd)
            {
                double denominator = (double)dax * (double)dcy - (double)day * (double)dcx;
                if (MathUtils.Abs(denominator) > 1e-12)
                {
                    return true;
                }
            }

            return false;
        }

        public int FindOrInsertVertex(long x, long y)
        {
            int tableSize = vertexHashTable.Count;
            int tableMask = tableSize - 1;
            int slot = (int)(HashVertexKey(x, y) & (ulong)tableMask);
            int probeSteps = 0;

            while (probeSteps < tableSize)
            {
                int existing = vertexHashTable[slot];
                if (existing == -1)
                {
                    int newIndex = vertexX.Count;
                    vertexX.Add(x);
                    vertexY.Add(y);
                    vertexHashTable[slot] = newIndex;
                    return newIndex;
                }
                if (vertexX[existing] == x && vertexY[existing] == y)
                {
                    return existing;
                }
                slot = (slot + 1) & tableMask;
                probeSteps++;
            }

            Debug.Log("FixedPointGridNavMeshBuilder vertex hash table probe limit reached");
            int fallbackIndex = vertexX.Count;
            vertexX.Add(x);
            vertexY.Add(y);
            return fallbackIndex;
        }

        public void InsertCanonicalDirectedEdge(
            int p,
            int q,
            int unwalkableDelta,
            int walkableDelta,
            byte isWorldBound,
            byte isDirty,
            int dynamicObstacleIndex,
            int dynamicDirection,
            int chunkId)
        {
            if (p == q)
            {
                return;
            }

            int u = p;
            int v = q;
            int sign = 1;
            if (p > q)
            {
                u = q;
                v = p;
                sign = -1;
            }

            int signedUnwalkable = sign * unwalkableDelta;
            int signedWalkable = sign * walkableDelta;
            byte hasDynamic = dynamicObstacleIndex >= 0 ? (byte)1 : (byte)0;

            int tableSize = edgeHashTable.Count;
            int tableMask = tableSize - 1;
            int slot = (int)(HashEdgeKey(u, v) & (ulong)tableMask);
            int probeSteps = 0;

            while (probeSteps < tableSize)
            {
                int existing = edgeHashTable[slot];
                if (existing == -1)
                {
                    int newEdge = canonicalEdgeU.Count;
                    canonicalEdgeU.Add(u);
                    canonicalEdgeV.Add(v);
                    canonicalEdgeUnwalkableDelta.Add(signedUnwalkable);
                    canonicalEdgeWalkableDelta.Add(signedWalkable);
                    canonicalEdgeBaseUnwalkableDelta.Add(signedUnwalkable);
                    canonicalEdgeBaseWalkableDelta.Add(signedWalkable);
                    canonicalEdgeIsWorldBound.Add(isWorldBound);
                    canonicalEdgeIsDirty.Add(isDirty);
                    canonicalEdgeIsDynamicConstraint.Add(hasDynamic);
                    canonicalEdgeChunkId.Add(chunkId);
                    edgeHashTable[slot] = newEdge;

                    if (dynamicObstacleIndex >= 0)
                    {
                        dynamicEdgeContribEdge.Add(newEdge);
                        dynamicEdgeContribObstacle.Add(dynamicObstacleIndex);
                        dynamicEdgeContribSign.Add(sign * dynamicDirection);
                    }
                    return;
                }
                if (canonicalEdgeU[existing] == u && canonicalEdgeV[existing] == v)
                {
                    canonicalEdgeUnwalkableDelta[existing] += signedUnwalkable;
                    canonicalEdgeWalkableDelta[existing] += signedWalkable;
                    canonicalEdgeBaseUnwalkableDelta[existing] += signedUnwalkable;
                    canonicalEdgeBaseWalkableDelta[existing] += signedWalkable;
                    if (isWorldBound != 0)
                    {
                        canonicalEdgeIsWorldBound[existing] = 1;
                    }
                    if (isDirty != 0)
                    {
                        canonicalEdgeIsDirty[existing] = 1;
                    }
                    if (dynamicObstacleIndex >= 0)
                    {
                        canonicalEdgeIsDynamicConstraint[existing] = 1;
                        dynamicEdgeContribEdge.Add(existing);
                        dynamicEdgeContribObstacle.Add(dynamicObstacleIndex);
                        dynamicEdgeContribSign.Add(sign * dynamicDirection);
                    }
                    return;
                }
                slot = (slot + 1) & tableMask;
                probeSteps++;
            }

            Debug.Log("FixedPointGridNavMeshBuilder edge hash table probe limit reached");
        }

        public void ApplyDynamicObstacleStates(List<Obstacle> obstacles)
        {
            int contribCount = dynamicEdgeContribEdge.Count;
            if (contribCount == 0)
            {
                return;
            }

            for (int k = 0; k < contribCount; k++)
            {
                int edgeIndex = dynamicEdgeContribEdge[k];
                canonicalEdgeUnwalkableDelta[edgeIndex] = canonicalEdgeBaseUnwalkableDelta[edgeIndex];
                canonicalEdgeWalkableDelta[edgeIndex] = canonicalEdgeBaseWalkableDelta[edgeIndex];
            }

            int obstaclesCount = obstacles.Count;
            for (int k = 0; k < contribCount; k++)
            {
                int obsIndex = dynamicEdgeContribObstacle[k];
                if (obsIndex >= 0 && obsIndex < obstaclesCount)
                {
                    if (obstacles[obsIndex].isWalkabilityEnabled)
                    {
                        int edgeIndex = dynamicEdgeContribEdge[k];
                        int sign = dynamicEdgeContribSign[k];
                        if (obstacles[obsIndex].isWalkable)
                        {
                            canonicalEdgeWalkableDelta[edgeIndex] += sign;
                        }
                        else
                        {
                            canonicalEdgeUnwalkableDelta[edgeIndex] += sign;
                        }
                    }
                }
            }
        }

        public void LookupCanonicalEdgeDelta(
            int p,
            int q,
            out int outUnwalkableDelta,
            out int outWalkableDelta)
        {
            outUnwalkableDelta = 0;
            outWalkableDelta = 0;

            if (p == q || edgeHashTable.Count == 0)
            {
                return;
            }

            int u = p;
            int v = q;
            int sign = 1;
            if (p > q)
            {
                u = q;
                v = p;
                sign = -1;
            }

            int tableSize = edgeHashTable.Count;
            int tableMask = tableSize - 1;
            int slot = (int)(HashEdgeKey(u, v) & (ulong)tableMask);
            int probeSteps = 0;

            while (probeSteps < tableSize)
            {
                int existing = edgeHashTable[slot];
                if (existing == -1)
                {
                    return;
                }
                if (canonicalEdgeU[existing] == u && canonicalEdgeV[existing] == v)
                {
                    outUnwalkableDelta = sign * canonicalEdgeUnwalkableDelta[existing];
                    outWalkableDelta = sign * canonicalEdgeWalkableDelta[existing];
                    return;
                }
                slot = (slot + 1) & tableMask;
                probeSteps++;
            }
        }

        public void BuildArrangement(
            List<Obstacle> obstacles,
            AABB worldBounds,
            int staticObstaclesCount,
            int staticObstaclesVersion,
            List<Float2> outPoints,
            List<ConstraintEdge> outConstraintEdges,
            out int outWorldBoundCornersCount)
        {
            double localOriginX = (double)worldBounds.minX;
            double localOriginY = (double)worldBounds.minY;
            double spanX = (double)worldBounds.maxX - localOriginX;
            double spanY = (double)worldBounds.maxY - localOriginY;
            double maxSpan = spanX > spanY ? spanX : spanY;
            if (maxSpan < 1.0)
            {
                maxSpan = 1.0;
            }

            double maxAbsX = MathUtils.Max(MathUtils.Abs((double)worldBounds.minX), MathUtils.Abs((double)worldBounds.maxX));
            double maxAbsY = MathUtils.Max(MathUtils.Abs((double)worldBounds.minY), MathUtils.Abs((double)worldBounds.maxY));
            double maxAbsCoord = MathUtils.Max(MathUtils.Max(maxAbsX, maxAbsY), 1.0);

            double scaleFromSpan = 1048576.0 / maxSpan;
            double scaleFromFloatUlp = 1.0 / (maxAbsCoord * 1.0e-6);
            double localScale = scaleFromSpan < scaleFromFloatUlp ? scaleFromSpan : scaleFromFloatUlp;
            if (localScale < 1.0)
            {
                localScale = 1.0;
            }

            long localWidthFixed = MaxInt64(1, RoundDoubleToInt64(spanX * localScale));
            long localHeightFixed = MaxInt64(1, RoundDoubleToInt64(spanY * localScale));

            BuildArrangementWithScale(
                obstacles,
                worldBounds,
                localOriginX,
                localOriginY,
                localScale,
                localWidthFixed,
                localHeightFixed,
                true,
                staticObstaclesCount,
                staticObstaclesVersion,
                outPoints,
                outConstraintEdges,
                out outWorldBoundCornersCount);
        }

        public void BuildArrangementWithScale(
            List<Obstacle> obstacles,
            AABB worldBounds,
            double p_originX,
            double p_originY,
            double p_coordinateScale,
            long p_boundsWidthFixed,
            long p_boundsHeightFixed,
            bool subdivideWorldBounds,
            int staticObstaclesCount,
            int staticObstaclesVersion,
            List<Float2> outPoints,
            List<ConstraintEdge> outConstraintEdges,
            out int outWorldBoundCornersCount)
        {
            originX = p_originX;
            originY = p_originY;
            coordinateScale = p_coordinateScale < 1.0 ? 1.0 : p_coordinateScale;
            inverseCoordinateScale = 1.0 / coordinateScale;
            boundsWidthFixed = MaxInt64(1, p_boundsWidthFixed);
            boundsHeightFixed = MaxInt64(1, p_boundsHeightFixed);

            obsPolyX.Clear();
            obsPolyY.Clear();
            obsPolyStarts.Clear();
            obsPolyCounts.Clear();
            obsMinX.Clear();
            obsMaxX.Clear();
            obsMinY.Clear();
            obsMaxY.Clear();
            obsIsConvex.Clear();
            obsIsSelfSimple.Clear();
            obsTouchesBounds.Clear();
            obsIsIsolated.Clear();

            chunkObsId.Clear();
            chunkMinX.Clear();
            chunkMaxX.Clear();
            chunkMinY.Clear();
            chunkMaxY.Clear();
            obsChunkStarts.Clear();
            obsChunkCounts.Clear();

            long minDistBottom = boundsHeightFixed;
            long minDistRight = boundsWidthFixed;
            long minDistTop = boundsHeightFixed;
            long minDistLeft = boundsWidthFixed;
            bool anyObstacleTouchesWorldBounds = false;

            int obstaclesCount = obstacles.Count;
            int clampedStaticCount = staticObstaclesCount;
            if (clampedStaticCount < 0)
            {
                clampedStaticCount = 0;
            }
            if (clampedStaticCount > obstaclesCount)
            {
                clampedStaticCount = obstaclesCount;
            }

            if (clampedStaticCount > 0)
            {
                bool boundsMatch =
                    cachedStaticBounds.minX == worldBounds.minX &&
                    cachedStaticBounds.maxX == worldBounds.maxX &&
                    cachedStaticBounds.minY == worldBounds.minY &&
                    cachedStaticBounds.maxY == worldBounds.maxY;

                if (!hasStaticCache ||
                    cachedStaticObstaclesCount != clampedStaticCount ||
                    cachedStaticObstaclesVersion != staticObstaclesVersion ||
                    !boundsMatch)
                {
                    cachedStaticPolyX.Clear();
                    cachedStaticPolyY.Clear();
                    cachedStaticPolyStarts.Clear();
                    cachedStaticPolyCounts.Clear();
                    cachedStaticMinX.Clear();
                    cachedStaticMinY.Clear();
                    cachedStaticMaxX.Clear();
                    cachedStaticMaxY.Clear();
                    cachedStaticIsConvex.Clear();
                    cachedStaticIsSelfSimple.Clear();
                    cachedStaticTouchesBounds.Clear();
                    cachedStaticChunkMinX.Clear();
                    cachedStaticChunkMinY.Clear();
                    cachedStaticChunkMaxX.Clear();
                    cachedStaticChunkMaxY.Clear();
                    cachedStaticChunkStarts.Clear();
                    cachedStaticChunkCounts.Clear();
                    cachedStaticMinDistBottom = boundsHeightFixed;
                    cachedStaticMinDistRight = boundsWidthFixed;
                    cachedStaticMinDistTop = boundsHeightFixed;
                    cachedStaticMinDistLeft = boundsWidthFixed;
                    cachedStaticTouchesWorldBounds = false;

                    for (int i = 0; i < clampedStaticCount; i++)
                    {
                        PrepareObstaclePolygon(
                            obstacles[i],
                            worldBounds,
                            true,
                            ref cachedStaticMinDistBottom,
                            ref cachedStaticMinDistRight,
                            ref cachedStaticMinDistTop,
                            ref cachedStaticMinDistLeft,
                            ref cachedStaticTouchesWorldBounds,
                            cachedStaticPolyX,
                            cachedStaticPolyY,
                            cachedStaticPolyStarts,
                            cachedStaticPolyCounts,
                            cachedStaticMinX,
                            cachedStaticMinY,
                            cachedStaticMaxX,
                            cachedStaticMaxY,
                            cachedStaticIsConvex,
                            cachedStaticIsSelfSimple,
                            cachedStaticTouchesBounds,
                            cachedStaticChunkMinX,
                            cachedStaticChunkMinY,
                            cachedStaticChunkMaxX,
                            cachedStaticChunkMaxY,
                            cachedStaticChunkStarts,
                            cachedStaticChunkCounts);
                    }

                    hasStaticCache = true;
                    cachedStaticObstaclesCount = clampedStaticCount;
                    cachedStaticObstaclesVersion = staticObstaclesVersion;
                    cachedStaticBounds = worldBounds;
                }

                CollectionsUtils.CopyFrom(obsPolyX, cachedStaticPolyX);
                CollectionsUtils.CopyFrom(obsPolyY, cachedStaticPolyY);
                CollectionsUtils.CopyFrom(obsPolyStarts, cachedStaticPolyStarts);
                CollectionsUtils.CopyFrom(obsPolyCounts, cachedStaticPolyCounts);
                CollectionsUtils.CopyFrom(obsMinX, cachedStaticMinX);
                CollectionsUtils.CopyFrom(obsMinY, cachedStaticMinY);
                CollectionsUtils.CopyFrom(obsMaxX, cachedStaticMaxX);
                CollectionsUtils.CopyFrom(obsMaxY, cachedStaticMaxY);
                CollectionsUtils.CopyFrom(obsIsConvex, cachedStaticIsConvex);
                CollectionsUtils.CopyFrom(obsIsSelfSimple, cachedStaticIsSelfSimple);
                CollectionsUtils.CopyFrom(obsTouchesBounds, cachedStaticTouchesBounds);

                CollectionsUtils.CopyFrom(chunkMinX, cachedStaticChunkMinX);
                CollectionsUtils.CopyFrom(chunkMinY, cachedStaticChunkMinY);
                CollectionsUtils.CopyFrom(chunkMaxX, cachedStaticChunkMaxX);
                CollectionsUtils.CopyFrom(chunkMaxY, cachedStaticChunkMaxY);
                CollectionsUtils.CopyFrom(obsChunkStarts, cachedStaticChunkStarts);
                CollectionsUtils.CopyFrom(obsChunkCounts, cachedStaticChunkCounts);

                int neededChunkObsCapacity = chunkMinX.Count + (obstaclesCount - clampedStaticCount);
                if (chunkObsId.Capacity < neededChunkObsCapacity)
                {
                    chunkObsId.Capacity = neededChunkObsCapacity;
                }
                for (int i = 0; i < clampedStaticCount; i++)
                {
                    int cCount = cachedStaticChunkCounts[i];
                    for (int c = 0; c < cCount; c++)
                    {
                        chunkObsId.Add(i);
                    }
                }

                minDistBottom = cachedStaticMinDistBottom;
                minDistRight = cachedStaticMinDistRight;
                minDistTop = cachedStaticMinDistTop;
                minDistLeft = cachedStaticMinDistLeft;
                anyObstacleTouchesWorldBounds = cachedStaticTouchesWorldBounds;
            }

            for (int i = clampedStaticCount; i < obstaclesCount; i++)
            {
                int chunkBefore = chunkMinX.Count;
                PrepareObstaclePolygon(
                    obstacles[i],
                    worldBounds,
                    false,
                    ref minDistBottom,
                    ref minDistRight,
                    ref minDistTop,
                    ref minDistLeft,
                    ref anyObstacleTouchesWorldBounds,
                    obsPolyX,
                    obsPolyY,
                    obsPolyStarts,
                    obsPolyCounts,
                    obsMinX,
                    obsMinY,
                    obsMaxX,
                    obsMaxY,
                    obsIsConvex,
                    obsIsSelfSimple,
                    obsTouchesBounds,
                    chunkMinX,
                    chunkMinY,
                    chunkMaxX,
                    chunkMaxY,
                    obsChunkStarts,
                    obsChunkCounts);
                int chunkAfter = chunkMinX.Count;
                for (int c = chunkBefore; c < chunkAfter; c++)
                {
                    chunkObsId.Add(i);
                }
            }

            obsIsIsolated.Resize(obstaclesCount);
            int candidateIsolatedCount = 0;
            if (obstaclesCount >= 16)
            {
                for (int i = 0; i < obstaclesCount; i++)
                {
                    bool canIsolate =
                        obsPolyCounts[i] >= 3 &&
                        (obsIsConvex[i] != 0 || obsIsSelfSimple[i] != 0) &&
                        obsTouchesBounds[i] == 0 &&
                        !obstacles[i].isWalkable &&
                        !obstacles[i].isDynamicWalkability &&
                        obstacles[i].isWalkabilityEnabled;
                    obsIsIsolated[i] = canIsolate ? (byte)1 : (byte)0;
                    if (canIsolate)
                    {
                        candidateIsolatedCount++;
                    }
                }
            }
            else
            {
                for (int i = 0; i < obstaclesCount; i++)
                {
                    obsIsIsolated[i] = 0;
                }
            }

            chunkOverlapA.Clear();
            chunkOverlapB.Clear();
            bool broadphaseRan = false;
            int chunksCount = chunkObsId.Count;
            if (obstaclesCount >= 16 && chunksCount > 1)
            {
                broadphaseRan = true;
                long chunkSpanSum = 0;
                for (int c = 0; c < chunksCount; c++)
                {
                    long chunkSpan = MaxInt64(chunkMaxX[c] - chunkMinX[c], chunkMaxY[c] - chunkMinY[c]);
                    chunkSpanSum += chunkSpan;
                }

                const long broadphaseMargin = 8;
                long maxWorldDim = MaxInt64(boundsWidthFixed, boundsHeightFixed);
                long minChunkCell = MaxInt64(64, maxWorldDim / 128);
                long maxChunkCell = MaxInt64(128, maxWorldDim / 8);
                long avgChunkSpan = chunkSpanSum / chunksCount;
                long targetChunkCell = ClampInt64(avgChunkSpan * 2, minChunkCell, maxChunkCell);
                const int maxFlatGridCells = 16384;
                int chunkShift = ComputeGridShift(targetChunkCell, boundsWidthFixed, boundsHeightFixed, maxFlatGridCells);
                int chunkGridCols = (int)(boundsWidthFixed >> chunkShift) + 1;
                int chunkGridRows = (int)(boundsHeightFixed >> chunkShift) + 1;
                int chunkTotalCells = chunkGridCols * chunkGridRows;

                const int maxCellsPerChunk = 64;
                chunkIsLong.Resize(chunksCount);
                chunkCellOffsets.Resize(chunksCount);
                chunkCellCounts.Resize(chunksCount);
                chunkVisitedStamps.Resize(chunksCount);
                longChunks.Clear();
                gridEntryCells.Clear();
                gridEntrySegment.Clear();

                if (gridBucketStarts.Count < chunkTotalCells + 1)
                {
                    gridBucketStarts.Resize(chunkTotalCells + 1);
                }
                if (gridBucketCursors.Count < chunkTotalCells)
                {
                    gridBucketCursors.Resize(chunkTotalCells);
                }
                for (int b = 0; b < chunkTotalCells; b++)
                {
                    gridBucketCursors[b] = 0;
                }

                for (int c = 0; c < chunksCount; c++)
                {
                    chunkIsLong[c] = 0;
                    chunkCellOffsets[c] = 0;
                    chunkCellCounts[c] = 0;
                    chunkVisitedStamps[c] = 0;

                    int cx0 = (int)(ClampInt64(chunkMinX[c] - broadphaseMargin, 0, boundsWidthFixed) >> chunkShift);
                    int cx1 = (int)(ClampInt64(chunkMaxX[c] + broadphaseMargin, 0, boundsWidthFixed) >> chunkShift);
                    int cy0 = (int)(ClampInt64(chunkMinY[c] - broadphaseMargin, 0, boundsHeightFixed) >> chunkShift);
                    int cy1 = (int)(ClampInt64(chunkMaxY[c] + broadphaseMargin, 0, boundsHeightFixed) >> chunkShift);

                    long spanCx = (long)(cx1 - cx0 + 1);
                    long spanCy = (long)(cy1 - cy0 + 1);
                    if (spanCx * spanCy <= maxCellsPerChunk)
                    {
                        chunkCellOffsets[c] = gridEntrySegment.Count;
                        chunkCellCounts[c] = (int)(spanCx * spanCy);
                        for (int cx = cx0; cx <= cx1; cx++)
                        {
                            int colBase = cx * chunkGridRows;
                            for (int cy = cy0; cy <= cy1; cy++)
                            {
                                int cell = colBase + cy;
                                gridEntryCells.Add(cell);
                                gridEntrySegment.Add(c);
                                gridBucketCursors[cell]++;
                            }
                        }
                    }
                    else
                    {
                        chunkIsLong[c] = 1;
                        longChunks.Add(c);
                    }
                }

                int chunkEntriesCount = gridEntrySegment.Count;
                if (chunkEntriesCount > 0)
                {
                    int running = 0;
                    for (int b = 0; b < chunkTotalCells; b++)
                    {
                        gridBucketStarts[b] = running;
                        int count = gridBucketCursors[b];
                        gridBucketCursors[b] = running;
                        running += count;
                    }
                    gridBucketStarts[chunkTotalCells] = running;

                    gridSortedSegment.Resize(chunkEntriesCount);
                    for (int e = 0; e < chunkEntriesCount; e++)
                    {
                        int cell = gridEntryCells[e];
                        int slot = gridBucketCursors[cell];
                        gridBucketCursors[cell] = slot + 1;
                        gridSortedSegment[slot] = gridEntrySegment[e];
                    }

                    for (int c = 0; c < chunksCount; c++)
                    {
                        if (chunkIsLong[c] == 0)
                        {
                            int stamp = c + 1;
                            int offset = chunkCellOffsets[c];
                            int cellCount = chunkCellCounts[c];
                            for (int k = 0; k < cellCount; k++)
                            {
                                int cell = gridEntryCells[offset + k];
                                int slotStart = gridBucketStarts[cell];
                                int slotEnd = gridBucketStarts[cell + 1];
                                for (int slot = slotStart; slot < slotEnd; slot++)
                                {
                                    int other = gridSortedSegment[slot];
                                    if (other > c && chunkVisitedStamps[other] != stamp)
                                    {
                                        chunkVisitedStamps[other] = stamp;
                                        MarkBroadphaseChunksOverlapping(c, other);
                                    }
                                }
                            }
                        }
                    }
                }

                int longChunksCount = longChunks.Count;
                for (int l = 0; l < longChunksCount; l++)
                {
                    int longChunk = longChunks[l];
                    for (int other = 0; other < chunksCount; other++)
                    {
                        if (other != longChunk)
                        {
                            bool alreadyTested = chunkIsLong[other] != 0 && other < longChunk;
                            if (!alreadyTested)
                            {
                                MarkBroadphaseChunksOverlapping(longChunk, other);
                            }
                        }
                    }
                }

                if (anyObstacleTouchesWorldBounds)
                {
                    int worldBoundChunkIdBroadphase = chunksCount;
                    for (int c = 0; c < chunksCount; c++)
                    {
                        if (chunkMinX[c] <= broadphaseMargin ||
                            chunkMaxX[c] >= boundsWidthFixed - broadphaseMargin ||
                            chunkMinY[c] <= broadphaseMargin ||
                            chunkMaxY[c] >= boundsHeightFixed - broadphaseMargin)
                        {
                            chunkOverlapA.Add(c);
                            chunkOverlapB.Add(worldBoundChunkIdBroadphase);
                        }
                    }
                }
            }

            segmentAx.Clear();
            segmentAy.Clear();
            segmentBx.Clear();
            segmentBy.Clear();
            segmentUnwalkableDelta.Clear();
            segmentWalkableDelta.Clear();
            segmentIsWorldBound.Clear();
            segmentIsDirty.Clear();
            segmentObstacleId.Clear();
            segmentDynamicObstacleIndex.Clear();
            segmentDynamicDirection.Clear();
            segmentChunkId.Clear();

            int totalActiveChunks = chunksCount + (anyObstacleTouchesWorldBounds ? 1 : 0);
            chunkSegStarts.Resize(totalActiveChunks);
            chunkSegEnds.Resize(totalActiveChunks);
            for (int c = 0; c < totalActiveChunks; c++)
            {
                chunkSegStarts[c] = 0;
                chunkSegEnds[c] = 0;
            }

            for (int i = 0; i < obstaclesCount; i++)
            {
                int polyCount = obsPolyCounts[i];
                bool includeObstacle = obstacles[i].isWalkabilityEnabled || obstacles[i].isDynamicWalkability;
                if (polyCount >= 3 && obsIsIsolated[i] == 0 && includeObstacle)
                {
                    int polyStart = obsPolyStarts[i];
                    int segmentObsId = (obsIsConvex[i] != 0 || obsIsSelfSimple[i] != 0) ? i : -1;

                    int unwalkableDelta = 0;
                    int walkableDelta = 0;
                    int dynamicObsIdx = -1;
                    int dynamicDir = 0;

                    if (obstacles[i].isDynamicWalkability)
                    {
                        dynamicObsIdx = i;
                        dynamicDir = 1;
                    }
                    else
                    {
                        unwalkableDelta = obstacles[i].isWalkable ? 0 : 1;
                        walkableDelta = obstacles[i].isWalkable ? 1 : 0;
                    }

                    int obsCStart = obsChunkStarts[i];
                    int obsCCount = obsChunkCounts[i];
                    int prevSegChunk = -1;
                    int prevCorner = polyCount - 1;
                    for (int c = 0; c < polyCount; c++)
                    {
                        int segChunk = (obsCCount <= 1) ? obsCStart : (obsCStart + (c / 16));
                        if (segChunk != prevSegChunk)
                        {
                            chunkSegStarts[segChunk] = segmentAx.Count;
                            chunkSegEnds[segChunk] = segmentAx.Count;
                            prevSegChunk = segChunk;
                        }
                        PushWorkingSegment(
                            obsPolyX[polyStart + prevCorner],
                            obsPolyY[polyStart + prevCorner],
                            obsPolyX[polyStart + c],
                            obsPolyY[polyStart + c],
                            unwalkableDelta,
                            walkableDelta,
                            0,
                            1,
                            segmentObsId,
                            dynamicObsIdx,
                            dynamicDir,
                            segChunk);
                        chunkSegEnds[segChunk] = segmentAx.Count;
                        prevCorner = c;
                    }
                }
            }

            boundaryStartX[0] = 0;
            boundaryStartX[1] = boundsWidthFixed;
            boundaryStartX[2] = boundsWidthFixed;
            boundaryStartX[3] = 0;

            boundaryStartY[0] = 0;
            boundaryStartY[1] = 0;
            boundaryStartY[2] = boundsHeightFixed;
            boundaryStartY[3] = boundsHeightFixed;

            boundaryEndX[0] = boundsWidthFixed;
            boundaryEndX[1] = boundsWidthFixed;
            boundaryEndX[2] = 0;
            boundaryEndX[3] = 0;

            boundaryEndY[0] = 0;
            boundaryEndY[1] = boundsHeightFixed;
            boundaryEndY[2] = boundsHeightFixed;
            boundaryEndY[3] = 0;

            boundarySpan[0] = boundsWidthFixed;
            boundarySpan[1] = boundsHeightFixed;
            boundarySpan[2] = boundsWidthFixed;
            boundarySpan[3] = boundsHeightFixed;

            boundaryMinDist[0] = minDistBottom;
            boundaryMinDist[1] = minDistRight;
            boundaryMinDist[2] = minDistTop;
            boundaryMinDist[3] = minDistLeft;

            int worldBoundChunkId = chunksCount;
            if (anyObstacleTouchesWorldBounds)
            {
                chunkSegStarts[worldBoundChunkId] = segmentAx.Count;
                chunkSegEnds[worldBoundChunkId] = segmentAx.Count;
            }

            for (int b = 0; b < 4; b++)
            {
                int subdivideCount = 0;
                if (subdivideWorldBounds && obstaclesCount > 0 && boundaryMinDist[b] > 0 && boundaryMinDist[b] < boundarySpan[b])
                {
                    subdivideCount = (int)(boundarySpan[b] / (2 * boundaryMinDist[b]));
                    if (subdivideCount > 5)
                    {
                        subdivideCount = 5;
                    }
                }
                boundarySubdivides[b] = subdivideCount;

                if (anyObstacleTouchesWorldBounds)
                {
                    long previousX = boundaryStartX[b];
                    long previousY = boundaryStartY[b];
                    for (int s = 0; s < subdivideCount; s++)
                    {
                        long subX = boundaryStartX[b] + ((boundaryEndX[b] - boundaryStartX[b]) * (long)(s + 1)) / (long)(subdivideCount + 1);
                        long subY = boundaryStartY[b] + ((boundaryEndY[b] - boundaryStartY[b]) * (long)(s + 1)) / (long)(subdivideCount + 1);
                        PushWorkingSegment(previousX, previousY, subX, subY, 0, 0, 1, 1, -1, -1, 0, worldBoundChunkId);
                        previousX = subX;
                        previousY = subY;
                    }
                    PushWorkingSegment(previousX, previousY, boundaryEndX[b], boundaryEndY[b], 0, 0, 1, 1, -1, -1, 0, worldBoundChunkId);
                    chunkSegEnds[worldBoundChunkId] = segmentAx.Count;
                }
            }

            vertexX.Clear();
            vertexY.Clear();
            canonicalEdgeU.Clear();
            canonicalEdgeV.Clear();
            canonicalEdgeUnwalkableDelta.Clear();
            canonicalEdgeWalkableDelta.Clear();
            canonicalEdgeBaseUnwalkableDelta.Clear();
            canonicalEdgeBaseWalkableDelta.Clear();
            canonicalEdgeIsWorldBound.Clear();
            canonicalEdgeIsDirty.Clear();
            canonicalEdgeIsDynamicConstraint.Clear();
            canonicalEdgeChunkId.Clear();
            dynamicEdgeContribEdge.Clear();
            dynamicEdgeContribObstacle.Clear();
            dynamicEdgeContribSign.Clear();

            int overlapPairsCount = chunkOverlapA.Count;
            int initialSegmentsCount = segmentAx.Count;
            bool useChunkPairMode = broadphaseRan && initialSegmentsCount > 0 && overlapPairsCount <= initialSegmentsCount * 4;

            const int maxSnapPasses = 4;
            const int maxCellsPerSegment = 64;

            for (int pass = 0; pass < maxSnapPasses; pass++)
            {
                int segmentsCount = segmentAx.Count;
                if (segmentsCount == 0)
                {
                    break;
                }

                bool filterByDirty = pass > 0;
                dirtySegmentsList.Clear();
                long dirtyMinX = boundsWidthFixed;
                long dirtyMaxX = 0;
                long dirtyMinY = boundsHeightFixed;
                long dirtyMaxY = 0;

                if (filterByDirty)
                {
                    for (int i = 0; i < segmentsCount; i++)
                    {
                        if (segmentIsDirty[i] != 0)
                        {
                            dirtySegmentsList.Add(i);
                            long sMinX = MinInt64(segmentAx[i], segmentBx[i]);
                            long sMaxX = MaxInt64(segmentAx[i], segmentBx[i]);
                            long sMinY = MinInt64(segmentAy[i], segmentBy[i]);
                            long sMaxY = MaxInt64(segmentAy[i], segmentBy[i]);
                            if (sMinX < dirtyMinX)
                            {
                                dirtyMinX = sMinX;
                            }
                            if (sMaxX > dirtyMaxX)
                            {
                                dirtyMaxX = sMaxX;
                            }
                            if (sMinY < dirtyMinY)
                            {
                                dirtyMinY = sMinY;
                            }
                            if (sMaxY > dirtyMaxY)
                            {
                                dirtyMaxY = sMaxY;
                            }
                        }
                    }
                    if (dirtySegmentsList.Count == 0)
                    {
                        break;
                    }
                    dirtyMinX -= 1;
                    dirtyMaxX += 1;
                    dirtyMinY -= 1;
                    dirtyMaxY += 1;
                }

                splitPointX.Clear();
                splitPointY.Clear();
                splitPointNext.Clear();
                segmentSplitHeads.Resize(segmentsCount);
                segmentSplitCounts.Resize(segmentsCount);
                segmentMinX.Resize(segmentsCount);
                segmentMaxX.Resize(segmentsCount);
                segmentMinY.Resize(segmentsCount);
                segmentMaxY.Resize(segmentsCount);

                for (int i = 0; i < segmentsCount; i++)
                {
                    segmentSplitHeads[i] = -1;
                    segmentSplitCounts[i] = 0;
                    segmentMinX[i] = MinInt64(segmentAx[i], segmentBx[i]);
                    segmentMaxX[i] = MaxInt64(segmentAx[i], segmentBx[i]);
                    segmentMinY[i] = MinInt64(segmentAy[i], segmentBy[i]);
                    segmentMaxY[i] = MaxInt64(segmentAy[i], segmentBy[i]);
                }

                if (pass == 0 && useChunkPairMode)
                {
                    for (int c = 0; c < chunksCount; c++)
                    {
                        int sStart = chunkSegStarts[c];
                        int sEnd = chunkSegEnds[c];
                        if (sEnd - sStart > 1)
                        {
                            int obsC = chunkObsId[c];
                            if (obsIsConvex[obsC] == 0 && obsIsSelfSimple[obsC] == 0)
                            {
                                for (int i = sStart; i < sEnd; i++)
                                {
                                    for (int j = i + 1; j < sEnd; j++)
                                    {
                                        TestSegmentPair(i, j);
                                    }
                                }
                            }
                        }
                    }

                    for (int p = 0; p < overlapPairsCount; p++)
                    {
                        int ca = chunkOverlapA[p];
                        int cb = chunkOverlapB[p];
                        int aStart = chunkSegStarts[ca];
                        int aEnd = chunkSegEnds[ca];
                        int bStart = chunkSegStarts[cb];
                        int bEnd = chunkSegEnds[cb];
                        if (aStart < aEnd && bStart < bEnd)
                        {
                            bool skipSameSimple = false;
                            if (ca < chunksCount && cb < chunksCount)
                            {
                                int obsA = chunkObsId[ca];
                                if (obsA == chunkObsId[cb] && (obsIsConvex[obsA] != 0 || obsIsSelfSimple[obsA] != 0))
                                {
                                    skipSameSimple = true;
                                }
                            }
                            if (!skipSameSimple)
                            {
                                for (int i = aStart; i < aEnd; i++)
                                {
                                    for (int j = bStart; j < bEnd; j++)
                                    {
                                        TestSegmentPair(i, j);
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    segmentCellOffsets.Resize(segmentsCount);
                    segmentCellCounts.Resize(segmentsCount);
                    segmentIsLong.Resize(segmentsCount);
                    segmentVisitedStamps.Resize(segmentsCount);

                    for (int i = 0; i < segmentsCount; i++)
                    {
                        segmentCellOffsets[i] = 0;
                        segmentCellCounts[i] = 0;
                        segmentIsLong[i] = 0;
                        segmentVisitedStamps[i] = 0;
                    }

                    long lengthSum = 0;
                    int nonBoundSegments = 0;
                    for (int i = 0; i < segmentsCount; i++)
                    {
                        if (segmentIsWorldBound[i] == 0)
                        {
                            long span = MaxInt64(AbsInt64(segmentBx[i] - segmentAx[i]), AbsInt64(segmentBy[i] - segmentAy[i]));
                            lengthSum += span;
                            nonBoundSegments++;
                        }
                    }

                    long maxWorldDim = MaxInt64(boundsWidthFixed, boundsHeightFixed);
                    long minCellSize = MaxInt64(16, maxWorldDim / 256);
                    long maxCellSize = MaxInt64(64, maxWorldDim / 8);
                    long averageSpan = nonBoundSegments > 0 ? (lengthSum / nonBoundSegments) : minCellSize;
                    long targetCellSize = ClampInt64((averageSpan * 3) / 2, minCellSize, maxCellSize);
                    const int maxFlatGridCells = 16384;
                    int cellShift = ComputeGridShift(targetCellSize, boundsWidthFixed, boundsHeightFixed, maxFlatGridCells);
                    int gridCols = (int)(boundsWidthFixed >> cellShift) + 1;
                    int gridRows = (int)(boundsHeightFixed >> cellShift) + 1;
                    int totalCells = gridCols * gridRows;

                    gridEntryCells.Clear();
                    gridEntrySegment.Clear();
                    longSegments.Clear();

                    if (gridBucketStarts.Count < totalCells + 1)
                    {
                        gridBucketStarts.Resize(totalCells + 1);
                    }
                    if (gridBucketCursors.Count < totalCells)
                    {
                        gridBucketCursors.Resize(totalCells);
                    }
                    for (int b = 0; b < totalCells; b++)
                    {
                        gridBucketCursors[b] = 0;
                    }

                    if (!filterByDirty)
                    {
                        for (int i = 0; i < segmentsCount; i++)
                        {
                            int cellStart = gridEntryCells.Count;
                            if (CollectSegmentGridCellsFlat(
                                    segmentAx[i],
                                    segmentAy[i],
                                    segmentBx[i],
                                    segmentBy[i],
                                    segmentMinX[i],
                                    segmentMaxX[i],
                                    segmentMinY[i],
                                    segmentMaxY[i],
                                    cellShift,
                                    gridRows,
                                    maxCellsPerSegment,
                                    gridEntryCells))
                            {
                                int cellEnd = gridEntryCells.Count;
                                int addedCells = cellEnd - cellStart;
                                segmentCellOffsets[i] = cellStart;
                                segmentCellCounts[i] = addedCells;
                                for (int c = 0; c < addedCells; c++)
                                {
                                    int cell = gridEntryCells[cellStart + c];
                                    gridEntrySegment.Add(i);
                                    gridBucketCursors[cell]++;
                                }
                            }
                            else
                            {
                                segmentIsLong[i] = 1;
                                longSegments.Add(i);
                            }
                        }
                    }
                    else
                    {
                        int dirtyCount = dirtySegmentsList.Count;
                        for (int d = 0; d < dirtyCount; d++)
                        {
                            int i = dirtySegmentsList[d];
                            int cellStart = gridEntryCells.Count;
                            if (CollectSegmentGridCellsFlat(
                                    segmentAx[i],
                                    segmentAy[i],
                                    segmentBx[i],
                                    segmentBy[i],
                                    segmentMinX[i],
                                    segmentMaxX[i],
                                    segmentMinY[i],
                                    segmentMaxY[i],
                                    cellShift,
                                    gridRows,
                                    maxCellsPerSegment,
                                    gridEntryCells))
                            {
                                int cellEnd = gridEntryCells.Count;
                                int addedCells = cellEnd - cellStart;
                                segmentCellOffsets[i] = cellStart;
                                segmentCellCounts[i] = addedCells;
                                for (int c = 0; c < addedCells; c++)
                                {
                                    int cell = gridEntryCells[cellStart + c];
                                    gridEntrySegment.Add(i);
                                    gridBucketCursors[cell]++;
                                }
                            }
                            else
                            {
                                segmentIsLong[i] = 1;
                                longSegments.Add(i);
                            }
                        }
                    }

                    int entriesCount = gridEntrySegment.Count;
                    if (entriesCount > 0)
                    {
                        int running = 0;
                        for (int b = 0; b < totalCells; b++)
                        {
                            gridBucketStarts[b] = running;
                            int count = gridBucketCursors[b];
                            gridBucketCursors[b] = running;
                            running += count;
                        }
                        gridBucketStarts[totalCells] = running;

                        gridSortedSegment.Resize(entriesCount);
                        for (int e = 0; e < entriesCount; e++)
                        {
                            int cell = gridEntryCells[e];
                            int slot = gridBucketCursors[cell];
                            gridBucketCursors[cell] = slot + 1;
                            gridSortedSegment[slot] = gridEntrySegment[e];
                        }

                        if (!filterByDirty)
                        {
                            for (int i = 0; i < segmentsCount; i++)
                            {
                                if (segmentIsLong[i] == 0)
                                {
                                    int obsI = segmentObstacleId[i];
                                    int stamp = i + 1;
                                    int offset = segmentCellOffsets[i];
                                    int cellCount = segmentCellCounts[i];
                                    for (int c = 0; c < cellCount; c++)
                                    {
                                        int cell = gridEntryCells[offset + c];
                                        int slotStart = gridBucketStarts[cell];
                                        int slotEnd = gridBucketStarts[cell + 1];
                                        for (int slot = slotStart; slot < slotEnd; slot++)
                                        {
                                            int j = gridSortedSegment[slot];
                                            if (j > i &&
                                                (obsI < 0 || obsI != segmentObstacleId[j]) &&
                                                segmentVisitedStamps[j] != stamp)
                                            {
                                                segmentVisitedStamps[j] = stamp;
                                                TestSegmentPair(i, j);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            int dirtyCount = dirtySegmentsList.Count;
                            for (int d = 0; d < dirtyCount; d++)
                            {
                                int i = dirtySegmentsList[d];
                                if (segmentIsLong[i] == 0)
                                {
                                    int stamp = i + 1;
                                    int offset = segmentCellOffsets[i];
                                    int cellCount = segmentCellCounts[i];
                                    for (int c = 0; c < cellCount; c++)
                                    {
                                        int cell = gridEntryCells[offset + c];
                                        int slotStart = gridBucketStarts[cell];
                                        int slotEnd = gridBucketStarts[cell + 1];
                                        for (int slot = slotStart; slot < slotEnd; slot++)
                                        {
                                            int j = gridSortedSegment[slot];
                                            if (j > i && segmentVisitedStamps[j] != stamp)
                                            {
                                                segmentVisitedStamps[j] = stamp;
                                                TestSegmentPair(i, j);
                                            }
                                        }
                                    }
                                }
                            }

                            for (int j = 0; j < segmentsCount; j++)
                            {
                                if (segmentIsDirty[j] == 0)
                                {
                                    if (segmentMaxX[j] >= dirtyMinX &&
                                        segmentMinX[j] <= dirtyMaxX &&
                                        segmentMaxY[j] >= dirtyMinY &&
                                        segmentMinY[j] <= dirtyMaxY)
                                    {
                                        int cx0 = (int)(ClampInt64(segmentMinX[j] - 1, 0, boundsWidthFixed) >> cellShift);
                                        int cx1 = (int)(ClampInt64(segmentMaxX[j] + 1, 0, boundsWidthFixed) >> cellShift);
                                        int cy0 = (int)(ClampInt64(segmentMinY[j] - 1, 0, boundsHeightFixed) >> cellShift);
                                        int cy1 = (int)(ClampInt64(segmentMaxY[j] + 1, 0, boundsHeightFixed) >> cellShift);

                                        if (cx0 == cx1 && cy0 == cy1)
                                        {
                                            int cell = cx0 * gridRows + cy0;
                                            int slotStart = gridBucketStarts[cell];
                                            int slotEnd = gridBucketStarts[cell + 1];
                                            if (slotStart < slotEnd)
                                            {
                                                int stamp = j + 1;
                                                for (int slot = slotStart; slot < slotEnd; slot++)
                                                {
                                                    int i = gridSortedSegment[slot];
                                                    if (segmentVisitedStamps[i] != stamp)
                                                    {
                                                        segmentVisitedStamps[i] = stamp;
                                                        TestSegmentPair(j, i);
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            long spanCx = (long)(cx1 - cx0 + 1);
                                            long spanCy = (long)(cy1 - cy0 + 1);
                                            if (cx0 == cx1 || cy0 == cy1 || spanCx * spanCy <= 16)
                                            {
                                                if (spanCx * spanCy <= maxCellsPerSegment)
                                                {
                                                    int stamp = j + 1;
                                                    for (int cx = cx0; cx <= cx1; cx++)
                                                    {
                                                        int colBase = cx * gridRows;
                                                        for (int cy = cy0; cy <= cy1; cy++)
                                                        {
                                                            int cell = colBase + cy;
                                                            int slotStart = gridBucketStarts[cell];
                                                            int slotEnd = gridBucketStarts[cell + 1];
                                                            for (int slot = slotStart; slot < slotEnd; slot++)
                                                            {
                                                                int i = gridSortedSegment[slot];
                                                                if (segmentVisitedStamps[i] != stamp)
                                                                {
                                                                    segmentVisitedStamps[i] = stamp;
                                                                    TestSegmentPair(j, i);
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    for (int d = 0; d < dirtyCount; d++)
                                                    {
                                                        int i = dirtySegmentsList[d];
                                                        if (segmentIsLong[i] == 0)
                                                        {
                                                            TestSegmentPair(j, i);
                                                        }
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                probeCells.Clear();
                                                if (CollectSegmentGridCellsFlat(
                                                        segmentAx[j],
                                                        segmentAy[j],
                                                        segmentBx[j],
                                                        segmentBy[j],
                                                        segmentMinX[j],
                                                        segmentMaxX[j],
                                                        segmentMinY[j],
                                                        segmentMaxY[j],
                                                        cellShift,
                                                        gridRows,
                                                        maxCellsPerSegment,
                                                        probeCells))
                                                {
                                                    int stamp = j + 1;
                                                    int probeCellsCount = probeCells.Count;
                                                    for (int c = 0; c < probeCellsCount; c++)
                                                    {
                                                        int cell = probeCells[c];
                                                        int slotStart = gridBucketStarts[cell];
                                                        int slotEnd = gridBucketStarts[cell + 1];
                                                        for (int slot = slotStart; slot < slotEnd; slot++)
                                                        {
                                                            int i = gridSortedSegment[slot];
                                                            if (segmentVisitedStamps[i] != stamp)
                                                            {
                                                                segmentVisitedStamps[i] = stamp;
                                                                TestSegmentPair(j, i);
                                                            }
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    for (int d = 0; d < dirtyCount; d++)
                                                    {
                                                        int i = dirtySegmentsList[d];
                                                        if (segmentIsLong[i] == 0)
                                                        {
                                                            TestSegmentPair(j, i);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    int longSegmentsCount = longSegments.Count;
                    if (!filterByDirty)
                    {
                        for (int l = 0; l < longSegmentsCount; l++)
                        {
                            int longSegment = longSegments[l];
                            int obsLong = segmentObstacleId[longSegment];
                            for (int j = 0; j < segmentsCount; j++)
                            {
                                if (j != longSegment && (obsLong < 0 || obsLong != segmentObstacleId[j]))
                                {
                                    bool alreadyTestedPair = segmentIsLong[j] != 0 && j < longSegment;
                                    if (!alreadyTestedPair)
                                    {
                                        TestSegmentPair(longSegment, j);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        for (int l = 0; l < longSegmentsCount; l++)
                        {
                            int longSegment = longSegments[l];
                            for (int j = 0; j < segmentsCount; j++)
                            {
                                if (j != longSegment)
                                {
                                    bool alreadyTestedPair = segmentIsDirty[j] != 0 && segmentIsLong[j] != 0 && j < longSegment;
                                    if (!alreadyTestedPair)
                                    {
                                        TestSegmentPair(longSegment, j);
                                    }
                                }
                            }
                        }
                    }
                }

                int totalSplits = splitPointX.Count;
                if (filterByDirty && totalSplits == 0)
                {
                    break;
                }

                int maximumVertices = (segmentsCount * 3) / 2 + totalSplits + 8;
                int vertexTableSize = 64;
                const int maxHashTableSize = 1 << 23;
                int targetVertexTable = maximumVertices > (maxHashTableSize / 2) ? maxHashTableSize : maximumVertices * 2;
                int vertexPowerSteps = 0;
                while (vertexTableSize < targetVertexTable && vertexTableSize < maxHashTableSize && vertexPowerSteps < 32)
                {
                    vertexTableSize = vertexTableSize * 2;
                    vertexPowerSteps++;
                }
                if (vertexPowerSteps >= 32)
                {
                    Debug.Log("FixedPointGridNavMeshBuilder vertex hash table step limit reached");
                }

                vertexX.Clear();
                vertexY.Clear();
                vertexHashTable.Resize(vertexTableSize);
                for (int h = 0; h < vertexTableSize; h++)
                {
                    vertexHashTable[h] = -1;
                }

                int maximumEdges = segmentsCount + totalSplits + 8;
                int edgeTableSize = 64;
                int targetEdgeTable = maximumEdges > (maxHashTableSize / 2) ? maxHashTableSize : maximumEdges * 2;
                int edgePowerSteps = 0;
                while (edgeTableSize < targetEdgeTable && edgeTableSize < maxHashTableSize && edgePowerSteps < 32)
                {
                    edgeTableSize = edgeTableSize * 2;
                    edgePowerSteps++;
                }
                if (edgePowerSteps >= 32)
                {
                    Debug.Log("FixedPointGridNavMeshBuilder edge hash table step limit reached");
                }

                canonicalEdgeU.Clear();
                canonicalEdgeV.Clear();
                canonicalEdgeUnwalkableDelta.Clear();
                canonicalEdgeWalkableDelta.Clear();
                canonicalEdgeBaseUnwalkableDelta.Clear();
                canonicalEdgeBaseWalkableDelta.Clear();
                canonicalEdgeIsWorldBound.Clear();
                canonicalEdgeIsDirty.Clear();
                canonicalEdgeIsDynamicConstraint.Clear();
                canonicalEdgeChunkId.Clear();
                dynamicEdgeContribEdge.Clear();
                dynamicEdgeContribObstacle.Clear();
                dynamicEdgeContribSign.Clear();
                edgeHashTable.Resize(edgeTableSize);
                for (int h = 0; h < edgeTableSize; h++)
                {
                    edgeHashTable[h] = -1;
                }

                bool hasLastVertex = false;
                long lastVx = 0;
                long lastVy = 0;
                int lastVIndex = -1;

                for (int i = 0; i < segmentsCount; i++)
                {
                    long ax = segmentAx[i];
                    long ay = segmentAy[i];
                    long bx = segmentBx[i];
                    long by = segmentBy[i];
                    int unwalkableDelta = segmentUnwalkableDelta[i];
                    int walkableDelta = segmentWalkableDelta[i];
                    byte isWorldBound = segmentIsWorldBound[i];
                    int dynamicObsIdx = segmentDynamicObstacleIndex[i];
                    int dynamicDir = segmentDynamicDirection[i];
                    int segChunk = segmentChunkId[i];

                    int startV = -1;
                    if (hasLastVertex && ax == lastVx && ay == lastVy)
                    {
                        startV = lastVIndex;
                    }
                    else
                    {
                        startV = FindOrInsertVertex(ax, ay);
                    }

                    int endV = -1;
                    if (bx == ax && by == ay)
                    {
                        endV = startV;
                    }
                    else
                    {
                        endV = FindOrInsertVertex(bx, by);
                    }

                    hasLastVertex = true;
                    lastVx = bx;
                    lastVy = by;
                    lastVIndex = endV;

                    int splitsCount = segmentSplitCounts[i];
                    if (splitsCount == 0)
                    {
                        InsertCanonicalDirectedEdge(startV, endV, unwalkableDelta, walkableDelta, isWorldBound, 0, dynamicObsIdx, dynamicDir, segChunk);
                    }
                    else
                    {
                        temporarySplitX.Resize(splitsCount);
                        temporarySplitY.Resize(splitsCount);
                        temporarySplitProjection.Resize(splitsCount);
                        temporarySplitOrder.Resize(splitsCount);

                        long dax = bx - ax;
                        long day = by - ay;
                        int node = segmentSplitHeads[i];
                        int collected = 0;
                        int maxCollectSteps = splitsCount + 4;
                        int collectSteps = 0;
                        while (node != -1 && collected < splitsCount && collectSteps < maxCollectSteps)
                        {
                            collectSteps++;
                            long sx = splitPointX[node];
                            long sy = splitPointY[node];
                            temporarySplitX[collected] = sx;
                            temporarySplitY[collected] = sy;
                            temporarySplitProjection[collected] = dax * (sx - ax) + day * (sy - ay);
                            temporarySplitOrder[collected] = collected;
                            collected++;
                            node = splitPointNext[node];
                        }
                        if (node != -1)
                        {
                            Debug.Log("FixedPointGridNavMeshBuilder split collect step limit reached");
                        }

                        for (int a = 1; a < collected; a++)
                        {
                            int keyIndex = temporarySplitOrder[a];
                            long keyProj = temporarySplitProjection[keyIndex];
                            int b = a - 1;
                            int shiftSteps = 0;
                            while (b >= 0 && temporarySplitProjection[temporarySplitOrder[b]] > keyProj && shiftSteps < collected)
                            {
                                temporarySplitOrder[b + 1] = temporarySplitOrder[b];
                                b--;
                                shiftSteps++;
                            }
                            temporarySplitOrder[b + 1] = keyIndex;
                        }

                        int previousVertex = startV;
                        for (int s = 0; s < collected; s++)
                        {
                            int orderIndex = temporarySplitOrder[s];
                            int splitVertex = FindOrInsertVertex(temporarySplitX[orderIndex], temporarySplitY[orderIndex]);
                            if (splitVertex != previousVertex && splitVertex != endV)
                            {
                                InsertCanonicalDirectedEdge(previousVertex, splitVertex, unwalkableDelta, walkableDelta, isWorldBound, 1, dynamicObsIdx, dynamicDir, segChunk);
                                previousVertex = splitVertex;
                            }
                        }
                        InsertCanonicalDirectedEdge(previousVertex, endV, unwalkableDelta, walkableDelta, isWorldBound, 1, dynamicObsIdx, dynamicDir, segChunk);
                    }
                }

                if (totalSplits == 0)
                {
                    break;
                }

                if (pass == 0 && useChunkPairMode)
                {
                    int pass0CanonicalEdgesCount = canonicalEdgeU.Count;
                    chunkEdgeCounts.Resize(totalActiveChunks);
                    chunkHasDirtyEdge.Resize(totalActiveChunks);
                    for (int c = 0; c < totalActiveChunks; c++)
                    {
                        chunkEdgeCounts[c] = 0;
                        chunkHasDirtyEdge[c] = 0;
                    }

                    segmentMinX.Resize(pass0CanonicalEdgesCount);
                    segmentMaxX.Resize(pass0CanonicalEdgesCount);
                    segmentMinY.Resize(pass0CanonicalEdgesCount);
                    segmentMaxY.Resize(pass0CanonicalEdgesCount);

                    for (int e = 0; e < pass0CanonicalEdgesCount; e++)
                    {
                        bool isActiveEdge =
                            canonicalEdgeBaseUnwalkableDelta[e] != 0 ||
                            canonicalEdgeBaseWalkableDelta[e] != 0 ||
                            canonicalEdgeIsWorldBound[e] != 0 ||
                            canonicalEdgeIsDynamicConstraint[e] != 0;
                        if (isActiveEdge)
                        {
                            int c = canonicalEdgeChunkId[e];
                            if (c >= 0 && c < totalActiveChunks)
                            {
                                chunkEdgeCounts[c]++;
                                if (canonicalEdgeIsDirty[e] != 0)
                                {
                                    chunkHasDirtyEdge[c] = 1;
                                }
                                int u = canonicalEdgeU[e];
                                int v = canonicalEdgeV[e];
                                long ux = vertexX[u];
                                long uy = vertexY[u];
                                long vx = vertexX[v];
                                long vy = vertexY[v];
                                segmentMinX[e] = MinInt64(ux, vx);
                                segmentMaxX[e] = MaxInt64(ux, vx);
                                segmentMinY[e] = MinInt64(uy, vy);
                                segmentMaxY[e] = MaxInt64(uy, vy);
                            }
                        }
                    }

                    chunkEdgeStarts.Resize(totalActiveChunks + 1);
                    int edgeRunning = 0;
                    for (int c = 0; c < totalActiveChunks; c++)
                    {
                        chunkEdgeStarts[c] = edgeRunning;
                        int cnt = chunkEdgeCounts[c];
                        chunkEdgeCounts[c] = edgeRunning;
                        edgeRunning += cnt;
                    }
                    chunkEdgeStarts[totalActiveChunks] = edgeRunning;

                    chunkSortedEdges.Resize(edgeRunning);
                    for (int e = 0; e < pass0CanonicalEdgesCount; e++)
                    {
                        bool isActiveEdge =
                            canonicalEdgeBaseUnwalkableDelta[e] != 0 ||
                            canonicalEdgeBaseWalkableDelta[e] != 0 ||
                            canonicalEdgeIsWorldBound[e] != 0 ||
                            canonicalEdgeIsDynamicConstraint[e] != 0;
                        if (isActiveEdge)
                        {
                            int c = canonicalEdgeChunkId[e];
                            if (c >= 0 && c < totalActiveChunks)
                            {
                                int slot = chunkEdgeCounts[c];
                                chunkEdgeCounts[c] = slot + 1;
                                chunkSortedEdges[slot] = e;
                            }
                        }
                    }

                    bool anyPass1Split = false;
                    for (int c = 0; c < totalActiveChunks; c++)
                    {
                        if (anyPass1Split)
                        {
                            break;
                        }
                        if (chunkHasDirtyEdge[c] != 0)
                        {
                            int eStart = chunkEdgeStarts[c];
                            int eEnd = chunkEdgeStarts[c + 1];
                            for (int aIdx = eStart; aIdx < eEnd; aIdx++)
                            {
                                if (anyPass1Split)
                                {
                                    break;
                                }
                                int e1 = chunkSortedEdges[aIdx];
                                byte d1 = canonicalEdgeIsDirty[e1];
                                for (int bIdx = aIdx + 1; bIdx < eEnd; bIdx++)
                                {
                                    int e2 = chunkSortedEdges[bIdx];
                                    if (d1 != 0 || canonicalEdgeIsDirty[e2] != 0)
                                    {
                                        if (HasCanonicalEdgePairSplit(e1, e2))
                                        {
                                            anyPass1Split = true;
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    for (int p = 0; p < overlapPairsCount; p++)
                    {
                        if (anyPass1Split)
                        {
                            break;
                        }
                        int ca = chunkOverlapA[p];
                        int cb = chunkOverlapB[p];
                        if (chunkHasDirtyEdge[ca] != 0 || chunkHasDirtyEdge[cb] != 0)
                        {
                            int aStart = chunkEdgeStarts[ca];
                            int aEnd = chunkEdgeStarts[ca + 1];
                            int bStart = chunkEdgeStarts[cb];
                            int bEnd = chunkEdgeStarts[cb + 1];
                            for (int aIdx = aStart; aIdx < aEnd; aIdx++)
                            {
                                if (anyPass1Split)
                                {
                                    break;
                                }
                                int e1 = chunkSortedEdges[aIdx];
                                byte d1 = canonicalEdgeIsDirty[e1];
                                for (int bIdx = bStart; bIdx < bEnd; bIdx++)
                                {
                                    int e2 = chunkSortedEdges[bIdx];
                                    if (d1 != 0 || canonicalEdgeIsDirty[e2] != 0)
                                    {
                                        if (HasCanonicalEdgePairSplit(e1, e2))
                                        {
                                            anyPass1Split = true;
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (!anyPass1Split)
                    {
                        break;
                    }
                }

                if (pass + 1 < maxSnapPasses)
                {
                    segmentAx.Clear();
                    segmentAy.Clear();
                    segmentBx.Clear();
                    segmentBy.Clear();
                    segmentUnwalkableDelta.Clear();
                    segmentWalkableDelta.Clear();
                    segmentIsWorldBound.Clear();
                    segmentIsDirty.Clear();
                    segmentObstacleId.Clear();
                    segmentDynamicObstacleIndex.Clear();
                    segmentDynamicDirection.Clear();
                    segmentChunkId.Clear();

                    int nextCanonicalEdgesCount = canonicalEdgeU.Count;
                    for (int e = 0; e < nextCanonicalEdgesCount; e++)
                    {
                        if (canonicalEdgeBaseUnwalkableDelta[e] != 0 ||
                            canonicalEdgeBaseWalkableDelta[e] != 0 ||
                            canonicalEdgeIsWorldBound[e] != 0)
                        {
                            int u = canonicalEdgeU[e];
                            int v = canonicalEdgeV[e];
                            PushWorkingSegment(
                                vertexX[u],
                                vertexY[u],
                                vertexX[v],
                                vertexY[v],
                                canonicalEdgeBaseUnwalkableDelta[e],
                                canonicalEdgeBaseWalkableDelta[e],
                                canonicalEdgeIsWorldBound[e],
                                canonicalEdgeIsDirty[e],
                                -1,
                                -1,
                                0,
                                canonicalEdgeChunkId[e]);
                        }
                    }

                    int nextContribCount = dynamicEdgeContribEdge.Count;
                    for (int k = 0; k < nextContribCount; k++)
                    {
                        int e = dynamicEdgeContribEdge[k];
                        int u = canonicalEdgeU[e];
                        int v = canonicalEdgeV[e];
                        PushWorkingSegment(
                            vertexX[u],
                            vertexY[u],
                            vertexX[v],
                            vertexY[v],
                            0,
                            0,
                            0,
                            canonicalEdgeIsDirty[e],
                            -1,
                            dynamicEdgeContribObstacle[k],
                            dynamicEdgeContribSign[k],
                            canonicalEdgeChunkId[e]);
                    }
                }
            }

            int rawVerticesCount = vertexX.Count;
            int canonicalEdgesCount = canonicalEdgeU.Count;

            compactedVertexMap.Resize(rawVerticesCount);
            for (int v = 0; v < rawVerticesCount; v++)
            {
                compactedVertexMap[v] = -1;
            }

            compactedEdgeMap.Resize(canonicalEdgesCount);
            compactedEdgeSwapped.Resize(canonicalEdgesCount);
            for (int e = 0; e < canonicalEdgesCount; e++)
            {
                compactedEdgeMap[e] = -1;
                compactedEdgeSwapped[e] = 0;
            }

            compactedVertexX.Clear();
            compactedVertexY.Clear();
            outConstraintEdges.Clear();

            if (!anyObstacleTouchesWorldBounds)
            {
                for (int b = 0; b < 4; b++)
                {
                    compactedVertexX.Add(boundaryStartX[b]);
                    compactedVertexY.Add(boundaryStartY[b]);

                    int subdivideCount = boundarySubdivides[b];
                    for (int s = 0; s < subdivideCount; s++)
                    {
                        long subX = boundaryStartX[b] + ((boundaryEndX[b] - boundaryStartX[b]) * (long)(s + 1)) / (long)(subdivideCount + 1);
                        long subY = boundaryStartY[b] + ((boundaryEndY[b] - boundaryStartY[b]) * (long)(s + 1)) / (long)(subdivideCount + 1);
                        compactedVertexX.Add(subX);
                        compactedVertexY.Add(subY);
                    }
                }

                outWorldBoundCornersCount = compactedVertexX.Count;
                for (int bV = 0; bV < outWorldBoundCornersCount; bV++)
                {
                    int nextV = bV + 1;
                    if (nextV == outWorldBoundCornersCount)
                    {
                        nextV = 0;
                    }
                    outConstraintEdges.Add(new ConstraintEdge
                    {
                        p = bV,
                        q = nextV
                    });
                }
            }
            else
            {
                vertexOnObstacle.Resize(rawVerticesCount);
                for (int v = 0; v < rawVerticesCount; v++)
                {
                    vertexOnObstacle[v] = 0;
                }

                for (int e = 0; e < canonicalEdgesCount; e++)
                {
                    if (canonicalEdgeBaseUnwalkableDelta[e] != 0 ||
                        canonicalEdgeBaseWalkableDelta[e] != 0 ||
                        canonicalEdgeIsDynamicConstraint[e] != 0)
                    {
                        vertexOnObstacle[canonicalEdgeU[e]] = 1;
                        vertexOnObstacle[canonicalEdgeV[e]] = 1;
                    }
                }

                for (int e = 0; e < canonicalEdgesCount; e++)
                {
                    if (canonicalEdgeIsWorldBound[e] != 0)
                    {
                        int oldU = canonicalEdgeU[e];
                        if (vertexOnObstacle[oldU] == 0 && compactedVertexMap[oldU] == -1)
                        {
                            compactedVertexMap[oldU] = compactedVertexX.Count;
                            compactedVertexX.Add(vertexX[oldU]);
                            compactedVertexY.Add(vertexY[oldU]);
                        }

                        int oldV = canonicalEdgeV[e];
                        if (vertexOnObstacle[oldV] == 0 && compactedVertexMap[oldV] == -1)
                        {
                            compactedVertexMap[oldV] = compactedVertexX.Count;
                            compactedVertexX.Add(vertexX[oldV]);
                            compactedVertexY.Add(vertexY[oldV]);
                        }
                    }
                }
                outWorldBoundCornersCount = compactedVertexX.Count;
            }

            int keptEdgesWrite = 0;
            for (int e = 0; e < canonicalEdgesCount; e++)
            {
                bool hasBaseDelta = canonicalEdgeBaseUnwalkableDelta[e] != 0 || canonicalEdgeBaseWalkableDelta[e] != 0;
                bool isDynamic = canonicalEdgeIsDynamicConstraint[e] != 0;
                if (hasBaseDelta || isDynamic || (anyObstacleTouchesWorldBounds && canonicalEdgeIsWorldBound[e] != 0))
                {
                    int oldU = canonicalEdgeU[e];
                    int oldV = canonicalEdgeV[e];

                    int newU = compactedVertexMap[oldU];
                    if (newU == -1)
                    {
                        newU = compactedVertexX.Count;
                        compactedVertexMap[oldU] = newU;
                        compactedVertexX.Add(vertexX[oldU]);
                        compactedVertexY.Add(vertexY[oldU]);
                    }

                    int newV = compactedVertexMap[oldV];
                    if (newV == -1)
                    {
                        newV = compactedVertexX.Count;
                        compactedVertexMap[oldV] = newV;
                        compactedVertexX.Add(vertexX[oldV]);
                        compactedVertexY.Add(vertexY[oldV]);
                    }

                    if (newU > newV)
                    {
                        int swapIndex = newU;
                        newU = newV;
                        newV = swapIndex;
                        canonicalEdgeBaseUnwalkableDelta[e] = -canonicalEdgeBaseUnwalkableDelta[e];
                        canonicalEdgeBaseWalkableDelta[e] = -canonicalEdgeBaseWalkableDelta[e];
                        canonicalEdgeUnwalkableDelta[e] = -canonicalEdgeUnwalkableDelta[e];
                        canonicalEdgeWalkableDelta[e] = -canonicalEdgeWalkableDelta[e];
                        compactedEdgeSwapped[e] = 1;
                    }

                    compactedEdgeMap[e] = keptEdgesWrite;
                    canonicalEdgeU[keptEdgesWrite] = newU;
                    canonicalEdgeV[keptEdgesWrite] = newV;
                    canonicalEdgeBaseUnwalkableDelta[keptEdgesWrite] = canonicalEdgeBaseUnwalkableDelta[e];
                    canonicalEdgeBaseWalkableDelta[keptEdgesWrite] = canonicalEdgeBaseWalkableDelta[e];
                    canonicalEdgeUnwalkableDelta[keptEdgesWrite] = canonicalEdgeBaseUnwalkableDelta[e];
                    canonicalEdgeWalkableDelta[keptEdgesWrite] = canonicalEdgeBaseWalkableDelta[e];
                    canonicalEdgeIsWorldBound[keptEdgesWrite] = canonicalEdgeIsWorldBound[e];
                    canonicalEdgeIsDynamicConstraint[keptEdgesWrite] = canonicalEdgeIsDynamicConstraint[e];
                    keptEdgesWrite++;

                    outConstraintEdges.Add(new ConstraintEdge
                    {
                        p = newU,
                        q = newV
                    });
                }
            }

            int contribCount = dynamicEdgeContribEdge.Count;
            for (int k = 0; k < contribCount; k++)
            {
                int oldE = dynamicEdgeContribEdge[k];
                dynamicEdgeContribEdge[k] = compactedEdgeMap[oldE];
                if (compactedEdgeSwapped[oldE] != 0)
                {
                    dynamicEdgeContribSign[k] = -dynamicEdgeContribSign[k];
                }
            }

            canonicalEdgeU.Resize(keptEdgesWrite);
            canonicalEdgeV.Resize(keptEdgesWrite);
            canonicalEdgeUnwalkableDelta.Resize(keptEdgesWrite);
            canonicalEdgeWalkableDelta.Resize(keptEdgesWrite);
            canonicalEdgeBaseUnwalkableDelta.Resize(keptEdgesWrite);
            canonicalEdgeBaseWalkableDelta.Resize(keptEdgesWrite);
            canonicalEdgeIsWorldBound.Resize(keptEdgesWrite);
            canonicalEdgeIsDynamicConstraint.Resize(keptEdgesWrite);

            for (int i = 0; i < obstaclesCount; i++)
            {
                if (obsIsIsolated[i] != 0)
                {
                    int polyStart = obsPolyStarts[i];
                    int polyCount = obsPolyCounts[i];
                    int baseVertex = compactedVertexX.Count;

                    for (int c = 0; c < polyCount; c++)
                    {
                        compactedVertexX.Add(obsPolyX[polyStart + c]);
                        compactedVertexY.Add(obsPolyY[polyStart + c]);
                    }

                    int prevCorner = polyCount - 1;
                    for (int c = 0; c < polyCount; c++)
                    {
                        int p = baseVertex + prevCorner;
                        int q = baseVertex + c;
                        int u = p;
                        int v = q;
                        int delta = 1;
                        if (p > q)
                        {
                            u = q;
                            v = p;
                            delta = -1;
                        }

                        canonicalEdgeU.Add(u);
                        canonicalEdgeV.Add(v);
                        canonicalEdgeUnwalkableDelta.Add(delta);
                        canonicalEdgeWalkableDelta.Add(0);
                        canonicalEdgeBaseUnwalkableDelta.Add(delta);
                        canonicalEdgeBaseWalkableDelta.Add(0);
                        canonicalEdgeIsWorldBound.Add(0);
                        canonicalEdgeIsDynamicConstraint.Add(0);

                        outConstraintEdges.Add(new ConstraintEdge
                        {
                            p = u,
                            q = v
                        });

                        prevCorner = c;
                    }
                }
            }

            ApplyDynamicObstacleStates(obstacles);

            int finalVerticesCount = compactedVertexX.Count;
            outPoints.Resize(finalVerticesCount);
            for (int v = 0; v < finalVerticesCount; v++)
            {
                float px = (float)(originX + (double)compactedVertexX[v] * inverseCoordinateScale);
                float py = (float)(originY + (double)compactedVertexY[v] * inverseCoordinateScale);
                outPoints[v] = new Float2(px, py);
            }

            int finalEdgesCount = canonicalEdgeU.Count;
            int nonZeroOrDynamicEdges = 0;
            for (int e = 0; e < finalEdgesCount; e++)
            {
                if (canonicalEdgeUnwalkableDelta[e] != 0 ||
                    canonicalEdgeWalkableDelta[e] != 0 ||
                    canonicalEdgeIsDynamicConstraint[e] != 0)
                {
                    nonZeroOrDynamicEdges++;
                }
            }

            if (nonZeroOrDynamicEdges == 0)
            {
                edgeHashTable.Clear();
                return;
            }

            const int maxEdgeTableSize = 1 << 23;
            int finalEdgeTableSize = 64;
            int targetFinalEdgeTable = nonZeroOrDynamicEdges > (maxEdgeTableSize / 2) ? maxEdgeTableSize : (nonZeroOrDynamicEdges + 8) * 2;
            int finalEdgePowerSteps = 0;
            while (finalEdgeTableSize < targetFinalEdgeTable && finalEdgeTableSize < maxEdgeTableSize && finalEdgePowerSteps < 32)
            {
                finalEdgeTableSize = finalEdgeTableSize * 2;
                finalEdgePowerSteps++;
            }
            if (finalEdgePowerSteps >= 32)
            {
                Debug.Log("FixedPointGridNavMeshBuilder final edge hash table step limit reached");
            }

            edgeHashTable.Resize(finalEdgeTableSize);
            for (int h = 0; h < finalEdgeTableSize; h++)
            {
                edgeHashTable[h] = -1;
            }
            int finalEdgeMask = finalEdgeTableSize - 1;
            for (int e = 0; e < finalEdgesCount; e++)
            {
                if (canonicalEdgeUnwalkableDelta[e] != 0 ||
                    canonicalEdgeWalkableDelta[e] != 0 ||
                    canonicalEdgeIsDynamicConstraint[e] != 0)
                {
                    int slot = (int)(HashEdgeKey(canonicalEdgeU[e], canonicalEdgeV[e]) & (ulong)finalEdgeMask);
                    int probeSteps = 0;
                    while (probeSteps < finalEdgeTableSize)
                    {
                        if (edgeHashTable[slot] == -1)
                        {
                            edgeHashTable[slot] = e;
                            break;
                        }
                        slot = (slot + 1) & finalEdgeMask;
                        probeSteps++;
                    }
                    if (probeSteps >= finalEdgeTableSize)
                    {
                        Debug.Log("FixedPointGridNavMeshBuilder final edge hash table probe limit reached");
                    }
                }
            }
        }

        public int ResolveWalkabilityAndComponents(
            Delaunator delaunator,
            BoolSet constrainedEdges,
            List<Float2> allPoints,
            List<int> outTrianglesWalkability,
            List<bool> outEdgesWalkability,
            List<int> outTriangleWalkableRegionIds)
        {
            int trianglesCount = delaunator.trianglesLen / 3;
            outTrianglesWalkability.Resize(trianglesCount);
            outTriangleWalkableRegionIds.Resize(trianglesCount);
            outEdgesWalkability.Resize(delaunator.trianglesLen);

            for (int e = 0; e < delaunator.trianglesLen; e++)
            {
                outEdgesWalkability[e] = true;
            }

            if (trianglesCount == 0)
            {
                return 0;
            }

            if (edgeHashTable.Count == 0)
            {
                for (int t = 0; t < trianglesCount; t++)
                {
                    outTrianglesWalkability[t] = -1;
                    outTriangleWalkableRegionIds[t] = 0;
                }
                return 0;
            }

            int largestAreaTriangle = 0;
            double largestAbsArea2 = -1.0;
            for (int t = 0; t < trianglesCount; t++)
            {
                int e0 = 3 * t;
                Float2 p0 = allPoints[delaunator.triangles[e0]];
                Float2 p1 = allPoints[delaunator.triangles[e0 + 1]];
                Float2 p2 = allPoints[delaunator.triangles[e0 + 2]];
                double area2 = ((double)p1.x - (double)p0.x) * ((double)p2.y - (double)p0.y) -
                               ((double)p1.y - (double)p0.y) * ((double)p2.x - (double)p0.x);
                double absArea2 = MathUtils.Abs(area2);
                if (absArea2 > largestAbsArea2)
                {
                    largestAbsArea2 = absArea2;
                    largestAreaTriangle = t;
                }
                if (absArea2 > 1e-6)
                {
                    break;
                }
            }

            int bestE0 = 3 * largestAreaTriangle;
            Float2 bp0 = allPoints[delaunator.triangles[bestE0]];
            Float2 bp1 = allPoints[delaunator.triangles[bestE0 + 1]];
            Float2 bp2 = allPoints[delaunator.triangles[bestE0 + 2]];
            double bestArea2 = ((double)bp1.x - (double)bp0.x) * ((double)bp2.y - (double)bp0.y) -
                               ((double)bp1.y - (double)bp0.y) * ((double)bp2.x - (double)bp0.x);
            int triangleOrientationSign = bestArea2 < 0.0 ? 1 : -1;

            triangleUnwalkableWinding.Resize(trianglesCount);
            triangleWalkableWinding.Resize(trianglesCount);
            for (int t = 0; t < trianglesCount; t++)
            {
                outTrianglesWalkability[t] = -2;
                outTriangleWalkableRegionIds[t] = -1;
            }

            int constrainedEdgesSize = constrainedEdges.bs.Count;
            bfsQueue.Clear();
            for (int e = 0; e < delaunator.trianglesLen; e++)
            {
                if (delaunator.halfedges[e] == -1)
                {
                    int triangle = Delaunator.TriangleOfEdge(e);
                    if (outTrianglesWalkability[triangle] == -2)
                    {
                        int deltaUnwalkable = 0;
                        int deltaWalkable = 0;
                        if (e < constrainedEdgesSize && constrainedEdges.Has(e))
                        {
                            int nextE = Delaunator.NextHalfedge(e);
                            int p = delaunator.triangles[e];
                            int q = delaunator.triangles[nextE];
                            LookupCanonicalEdgeDelta(p, q, out deltaUnwalkable, out deltaWalkable);
                        }

                        int initialUnwalkable = -triangleOrientationSign * deltaUnwalkable;
                        int initialWalkable = -triangleOrientationSign * deltaWalkable;
                        triangleUnwalkableWinding[triangle] = initialUnwalkable;
                        triangleWalkableWinding[triangle] = initialWalkable;
                        outTrianglesWalkability[triangle] = (initialUnwalkable <= 0 || initialWalkable > 0) ? -1 : -3;
                        bfsQueue.Add(triangle);
                    }
                }
            }

            int queueHead = 0;
            int bfsSteps = 0;
            int maxBfsSteps = trianglesCount * 2 + 64;
            while (queueHead < bfsQueue.Count)
            {
                if (bfsSteps >= maxBfsSteps)
                {
                    Debug.Log("FixedPointGridNavMeshBuilder winding BFS step limit reached");
                    break;
                }
                bfsSteps++;

                int currentTriangle = bfsQueue[queueHead];
                queueHead++;
                int currentUnwalkable = triangleUnwalkableWinding[currentTriangle];
                int currentWalkable = triangleWalkableWinding[currentTriangle];

                for (int k = 0; k < 3; k++)
                {
                    int e = 3 * currentTriangle + k;
                    int opposite = delaunator.halfedges[e];
                    if (opposite >= 0)
                    {
                        int adjacentTriangle = Delaunator.TriangleOfEdge(opposite);
                        if (outTrianglesWalkability[adjacentTriangle] == -2)
                        {
                            int deltaUnwalkable = 0;
                            int deltaWalkable = 0;
                            if (e < constrainedEdgesSize && constrainedEdges.Has(e))
                            {
                                int nextE = Delaunator.NextHalfedge(e);
                                int p = delaunator.triangles[e];
                                int q = delaunator.triangles[nextE];
                                LookupCanonicalEdgeDelta(p, q, out deltaUnwalkable, out deltaWalkable);
                            }

                            int adjacentUnwalkable = currentUnwalkable + triangleOrientationSign * deltaUnwalkable;
                            int adjacentWalkable = currentWalkable + triangleOrientationSign * deltaWalkable;
                            triangleUnwalkableWinding[adjacentTriangle] = adjacentUnwalkable;
                            triangleWalkableWinding[adjacentTriangle] = adjacentWalkable;
                            outTrianglesWalkability[adjacentTriangle] = (adjacentUnwalkable <= 0 || adjacentWalkable > 0) ? -1 : -3;
                            bfsQueue.Add(adjacentTriangle);
                        }
                    }
                }
            }

            int unwalkableComponentsCount = 0;
            int walkableRegionsCount = 0;
            for (int t = 0; t < trianglesCount; t++)
            {
                int status = outTrianglesWalkability[t];
                if (status == -2)
                {
                    outTrianglesWalkability[t] = -1;
                    status = -1;
                }

                if (status == -3)
                {
                    int componentId = unwalkableComponentsCount;
                    unwalkableComponentsCount++;
                    outTrianglesWalkability[t] = componentId;

                    bfsQueue.Clear();
                    bfsQueue.Add(t);
                    int componentHead = 0;
                    int componentSteps = 0;
                    while (componentHead < bfsQueue.Count)
                    {
                        if (componentSteps >= maxBfsSteps)
                        {
                            Debug.Log("FixedPointGridNavMeshBuilder unwalkable component BFS limit reached");
                            break;
                        }
                        componentSteps++;

                        int currentTriangle = bfsQueue[componentHead];
                        componentHead++;

                        for (int k = 0; k < 3; k++)
                        {
                            int e = 3 * currentTriangle + k;
                            int opposite = delaunator.halfedges[e];
                            if (opposite >= 0)
                            {
                                int adjacentTriangle = Delaunator.TriangleOfEdge(opposite);
                                int adjStatus = outTrianglesWalkability[adjacentTriangle];
                                if (adjStatus != -1 && adjStatus != -2)
                                {
                                    outEdgesWalkability[e] = false;
                                    outEdgesWalkability[opposite] = false;
                                    if (adjStatus == -3)
                                    {
                                        outTrianglesWalkability[adjacentTriangle] = componentId;
                                        bfsQueue.Add(adjacentTriangle);
                                    }
                                }
                            }
                            else
                            {
                                outEdgesWalkability[e] = false;
                            }
                        }
                    }
                }
                else if (status == -1 && outTriangleWalkableRegionIds[t] == -1)
                {
                    int regionId = walkableRegionsCount;
                    walkableRegionsCount++;
                    outTriangleWalkableRegionIds[t] = regionId;

                    bfsQueue.Clear();
                    bfsQueue.Add(t);
                    int regionHead = 0;
                    int regionSteps = 0;
                    while (regionHead < bfsQueue.Count)
                    {
                        if (regionSteps >= maxBfsSteps)
                        {
                            Debug.Log("FixedPointGridNavMeshBuilder walkable region BFS limit reached");
                            break;
                        }
                        regionSteps++;

                        int currentTriangle = bfsQueue[regionHead];
                        regionHead++;

                        for (int k = 0; k < 3; k++)
                        {
                            int e = 3 * currentTriangle + k;
                            int opposite = delaunator.halfedges[e];
                            if (opposite >= 0)
                            {
                                int adjacentTriangle = Delaunator.TriangleOfEdge(opposite);
                                if (outTrianglesWalkability[adjacentTriangle] == -1 &&
                                    outTriangleWalkableRegionIds[adjacentTriangle] == -1)
                                {
                                    outTriangleWalkableRegionIds[adjacentTriangle] = regionId;
                                    bfsQueue.Add(adjacentTriangle);
                                }
                            }
                        }
                    }
                }
            }

            return unwalkableComponentsCount;
        }
    }
}
