using System;
using System.Collections.Generic;

namespace Rts
{
    public class TiledFixedPointNavMeshBuilder
    {
        public bool hasGrid;
        public AABB cachedWorldBounds;
        public double originX;
        public double originY;
        public double coordinateScale;
        public double inverseCoordinateScale;
        public long boundsWidthFixed;
        public long boundsHeightFixed;
        public int tileCols;
        public int tileRows;
        public List<long> tileXFixed;
        public List<long> tileYFixed;
        public List<float> tileXWorld;
        public List<float> tileYWorld;

        public bool hasStaticCache;
        public int cachedStaticCount;
        public int cachedStaticVersion;
        public List<AABB> cachedStaticAabbs;
        public List<ulong> cachedStaticGeomHashes;

        public List<NavMeshTile> tiles;

        List<AABB> obsAabbs;
        List<ulong> obsGeomHashes;
        List<byte> obsWalkStates;
        List<byte> obsIsIncluded;
        List<int> obsTileMinX;
        List<int> obsTileMaxX;
        List<int> obsTileMinY;
        List<int> obsTileMaxY;

        List<int> tileObsCounts;
        List<int> tileObsStarts;
        List<int> tileObsIndices;
        List<Obstacle> tempTileObstacles;
        List<ulong> tempTileHashes;
        List<byte> tempTileWalkStates;

        List<long> globalVertexFixedX;
        List<long> globalVertexFixedY;
        List<int> borderVertexHashTable;
        List<int> tileVertexMap;
        List<int> tileTriangleBases;
        List<int> tileUnwalkableBases;
        List<int> tileWalkableBases;

        List<NavMeshTileBorderEdge> stitchBorderEntries;
        List<int> tileLeftEntryStarts;
        List<int> tileLeftEntryCounts;
        List<int> tileRightEntryStarts;
        List<int> tileRightEntryCounts;
        List<int> tileBottomEntryStarts;
        List<int> tileBottomEntryCounts;
        List<int> tileTopEntryStarts;
        List<int> tileTopEntryCounts;
        List<int> heToBorderEntry;

        List<int> ufUnwalkableParent;
        List<int> ufWalkableParent;
        List<int> unwalkableRemap;
        List<int> walkableRemap;

        public int lastDirtyTilesCount;
        public int lastWalkabilityOnlyTilesCount;
        public int lastReusedTilesCount;

        public bool streamingEnabled;
        public float streamingTileSize;
        public int streamingTileCols;
        public int streamingTileRows;
        public int streamingWorldTileOriginX;
        public int streamingWorldTileOriginY;

        bool hasStaticTileCache;
        int cachedStaticTileCount;
        int cachedStaticTileVersion;
        List<int> cachedStaticTileOffsets;
        List<int> cachedStaticTileIndices;

        List<int> tileOriginalTriangleCounts;
        List<int> splitNextTriangle;
        List<int> stitchedBorderHeA;
        List<int> stitchedBorderHeB;

        List<int> tempDynamicTileCounts;
        List<int> tempDynamicTileOffsets;
        List<int> tempDynamicTileIndices;
        List<int> tempTileWriteCursor;
        List<int> tempSortIndices;
        List<ulong> tempSortedGeomHashes;
        List<byte> tempSortedWalkStates;

        public TiledFixedPointNavMeshBuilder()
        {
            hasGrid = false;
            cachedWorldBounds = new AABB
            {
                minX = 0.0f,
                maxX = 0.0f,
                minY = 0.0f,
                maxY = 0.0f
            };
            originX = 0.0;
            originY = 0.0;
            coordinateScale = 1.0;
            inverseCoordinateScale = 1.0;
            boundsWidthFixed = 1;
            boundsHeightFixed = 1;
            tileCols = 0;
            tileRows = 0;
            tileXFixed = new List<long>();
            tileYFixed = new List<long>();
            tileXWorld = new List<float>();
            tileYWorld = new List<float>();

            hasStaticCache = false;
            cachedStaticCount = -1;
            cachedStaticVersion = -1;
            cachedStaticAabbs = new List<AABB>();
            cachedStaticGeomHashes = new List<ulong>();

            tiles = new List<NavMeshTile>();

            obsAabbs = new List<AABB>();
            obsGeomHashes = new List<ulong>();
            obsWalkStates = new List<byte>();
            obsIsIncluded = new List<byte>();
            obsTileMinX = new List<int>();
            obsTileMaxX = new List<int>();
            obsTileMinY = new List<int>();
            obsTileMaxY = new List<int>();

            tileObsCounts = new List<int>();
            tileObsStarts = new List<int>();
            tileObsIndices = new List<int>();
            tempTileObstacles = new List<Obstacle>();
            tempTileHashes = new List<ulong>();
            tempTileWalkStates = new List<byte>();

            globalVertexFixedX = new List<long>();
            globalVertexFixedY = new List<long>();
            borderVertexHashTable = new List<int>();
            tileVertexMap = new List<int>();
            tileTriangleBases = new List<int>();
            tileUnwalkableBases = new List<int>();
            tileWalkableBases = new List<int>();

            stitchBorderEntries = new List<NavMeshTileBorderEdge>();
            tileLeftEntryStarts = new List<int>();
            tileLeftEntryCounts = new List<int>();
            tileRightEntryStarts = new List<int>();
            tileRightEntryCounts = new List<int>();
            tileBottomEntryStarts = new List<int>();
            tileBottomEntryCounts = new List<int>();
            tileTopEntryStarts = new List<int>();
            tileTopEntryCounts = new List<int>();
            heToBorderEntry = new List<int>();

            ufUnwalkableParent = new List<int>();
            ufWalkableParent = new List<int>();
            unwalkableRemap = new List<int>();
            walkableRemap = new List<int>();

            lastDirtyTilesCount = 0;
            lastWalkabilityOnlyTilesCount = 0;
            lastReusedTilesCount = 0;

            streamingEnabled = false;
            streamingTileSize = 0.0f;
            streamingTileCols = 0;
            streamingTileRows = 0;
            streamingWorldTileOriginX = 0;
            streamingWorldTileOriginY = 0;

            hasStaticTileCache = false;
            cachedStaticTileCount = 0;
            cachedStaticTileVersion = -1;
            cachedStaticTileOffsets = new List<int>();
            cachedStaticTileIndices = new List<int>();

            tileOriginalTriangleCounts = new List<int>();
            splitNextTriangle = new List<int>();
            stitchedBorderHeA = new List<int>();
            stitchedBorderHeB = new List<int>();

            tempDynamicTileCounts = new List<int>();
            tempDynamicTileOffsets = new List<int>();
            tempDynamicTileIndices = new List<int>();
            tempTileWriteCursor = new List<int>();
            tempSortIndices = new List<int>();
            tempSortedGeomHashes = new List<ulong>();
            tempSortedWalkStates = new List<byte>();
        }

        public void InvalidateStaticObstacleCache()
        {
            hasStaticCache = false;
            cachedStaticCount = -1;
            cachedStaticAabbs.Clear();
            cachedStaticGeomHashes.Clear();
            hasStaticTileCache = false;
            cachedStaticTileCount = -1;
            cachedStaticTileVersion = -1;
            cachedStaticTileOffsets.Clear();
            cachedStaticTileIndices.Clear();
            int tilesCount = tiles.Count;
            for (int t = 0; t < tilesCount; t++)
            {
                tiles[t].builder.InvalidateStaticObstacleCache();
            }
        }

        public void Reset()
        {
            hasGrid = false;
            tileCols = 0;
            tileRows = 0;
            tiles.Clear();
            tileXFixed.Clear();
            tileYFixed.Clear();
            tileXWorld.Clear();
            tileYWorld.Clear();
            lastDirtyTilesCount = 0;
            lastWalkabilityOnlyTilesCount = 0;
            lastReusedTilesCount = 0;
            streamingEnabled = false;
            streamingTileSize = 0.0f;
            streamingTileCols = 0;
            streamingTileRows = 0;
            streamingWorldTileOriginX = 0;
            streamingWorldTileOriginY = 0;
            InvalidateStaticObstacleCache();
        }

        public static ulong HashFloatBits(float value)
        {
            if (value == 0.0f)
            {
                value = 0.0f;
            }
            uint bits = unchecked((uint)BitConverter.SingleToInt32Bits(value));
            return (ulong)bits;
        }

        public static ulong ComputeObstacleGeometryHash(Obstacle obstacle)
        {
            ulong hash = 14695981039346656037UL;
            hash ^= obstacle.isWalkable ? 1UL : 0UL;
            hash *= 1099511628211UL;
            hash ^= obstacle.isDynamicWalkability ? 1UL : 0UL;
            hash *= 1099511628211UL;
            if (!obstacle.isDynamicWalkability)
            {
                hash ^= obstacle.isWalkabilityEnabled ? 1UL : 0UL;
                hash *= 1099511628211UL;
            }

            int cornersCount = obstacle.obstacleCorners.Count;
            hash ^= (ulong)cornersCount;
            hash *= 1099511628211UL;

            for (int c = 0; c < cornersCount; c++)
            {
                hash ^= HashFloatBits(obstacle.obstacleCorners[c].x);
                hash *= 1099511628211UL;
                hash ^= HashFloatBits(obstacle.obstacleCorners[c].y);
                hash *= 1099511628211UL;
            }
            return hash;
        }

        public static AABB ComputeObstacleAabb(Obstacle obstacle)
        {
            int cornersCount = obstacle.obstacleCorners.Count;
            if (cornersCount == 0)
            {
                return new AABB
                {
                    minX = 0.0f,
                    maxX = 0.0f,
                    minY = 0.0f,
                    maxY = 0.0f
                };
            }

            Float2 first = obstacle.obstacleCorners[0];
            float minX = first.x;
            float maxX = first.x;
            float minY = first.y;
            float maxY = first.y;

            for (int c = 1; c < cornersCount; c++)
            {
                Float2 corner = obstacle.obstacleCorners[c];
                minX = MathUtils.Min(minX, corner.x);
                maxX = MathUtils.Max(maxX, corner.x);
                minY = MathUtils.Min(minY, corner.y);
                maxY = MathUtils.Max(maxY, corner.y);
            }

            return new AABB
            {
                minX = minX,
                maxX = maxX,
                minY = minY,
                maxY = maxY
            };
        }

        public static void SortBorderEdges(List<NavMeshTileBorderEdge> edges)
        {
            int count = edges.Count;
            for (int i = 1; i < count; i++)
            {
                NavMeshTileBorderEdge key = edges[i];
                int j = i - 1;
                int steps = 0;
                while (j >= 0 && edges[j].lowCoord > key.lowCoord && steps < count)
                {
                    edges[j + 1] = edges[j];
                    j--;
                    steps++;
                }
                if (steps >= count)
                {
                    Debug.Log("TiledFixedPointNavMeshBuilder SortBorderEdges step limit reached");
                }
                edges[j + 1] = key;
            }
        }

        public static void ExtractAndSortTileBorderEdges(NavMeshTile tile)
        {
            tile.borderLeft.Clear();
            tile.borderRight.Clear();
            tile.borderBottom.Clear();
            tile.borderTop.Clear();

            int halfedgesCount = tile.delaunator.trianglesLen;
            for (int e = 0; e < halfedgesCount; e++)
            {
                if (tile.delaunator.halfedges[e] == -1)
                {
                    int p = tile.delaunator.triangles[e];
                    int q = tile.delaunator.triangles[Delaunator.NextHalfedge(e)];
                    long px = tile.fixedX[p];
                    long py = tile.fixedY[p];
                    long qx = tile.fixedX[q];
                    long qy = tile.fixedY[q];

                    if (px == 0 && qx == 0 && py != qy)
                    {
                        NavMeshTileBorderEdge edge = new NavMeshTileBorderEdge
                        {
                            halfedge = e,
                            lowCoord = py < qy ? py : qy,
                            highCoord = py < qy ? qy : py,
                            startIsLow = py < qy ? (byte)1 : (byte)0
                        };
                        tile.borderLeft.Add(edge);
                    }
                    else if (px == tile.fixedWidth && qx == tile.fixedWidth && py != qy)
                    {
                        NavMeshTileBorderEdge edge = new NavMeshTileBorderEdge
                        {
                            halfedge = e,
                            lowCoord = py < qy ? py : qy,
                            highCoord = py < qy ? qy : py,
                            startIsLow = py < qy ? (byte)1 : (byte)0
                        };
                        tile.borderRight.Add(edge);
                    }
                    else if (py == 0 && qy == 0 && px != qx)
                    {
                        NavMeshTileBorderEdge edge = new NavMeshTileBorderEdge
                        {
                            halfedge = e,
                            lowCoord = px < qx ? px : qx,
                            highCoord = px < qx ? qx : px,
                            startIsLow = px < qx ? (byte)1 : (byte)0
                        };
                        tile.borderBottom.Add(edge);
                    }
                    else if (py == tile.fixedHeight && qy == tile.fixedHeight && px != qx)
                    {
                        NavMeshTileBorderEdge edge = new NavMeshTileBorderEdge
                        {
                            halfedge = e,
                            lowCoord = px < qx ? px : qx,
                            highCoord = px < qx ? qx : px,
                            startIsLow = px < qx ? (byte)1 : (byte)0
                        };
                        tile.borderTop.Add(edge);
                    }
                }
            }

            SortBorderEdges(tile.borderLeft);
            SortBorderEdges(tile.borderRight);
            SortBorderEdges(tile.borderBottom);
            SortBorderEdges(tile.borderTop);
        }

        public static int FindRoot(List<int> parent, int x)
        {
            int maxSteps = parent.Count + 4;
            int root = x;
            int steps = 0;
            while (parent[root] != root && steps < maxSteps)
            {
                root = parent[root];
                steps++;
            }
            if (steps >= maxSteps)
            {
                Debug.Log("TiledFixedPointNavMeshBuilder Union-Find root loop limit reached");
                return root;
            }

            int cur = x;
            int compressSteps = 0;
            while (cur != root && compressSteps < maxSteps)
            {
                int next = parent[cur];
                parent[cur] = root;
                cur = next;
                compressSteps++;
            }
            if (compressSteps >= maxSteps)
            {
                Debug.Log("TiledFixedPointNavMeshBuilder Union-Find path compress loop limit reached");
            }
            return root;
        }

        public static void UnionSets(List<int> parent, int a, int b)
        {
            int ra = FindRoot(parent, a);
            int rb = FindRoot(parent, b);
            if (ra != rb)
            {
                if (ra < rb)
                {
                    parent[rb] = ra;
                }
                else
                {
                    parent[ra] = rb;
                }
            }
        }

        public int FindOrInsertBorderVertex(
            long gfx,
            long gfy,
            List<Float2> outPoints)
        {
            int tableSize = borderVertexHashTable.Count;
            int tableMask = tableSize - 1;
            int slot = (int)(FixedPointGridNavMeshBuilder.HashVertexKey(gfx, gfy) & (ulong)tableMask);
            int probeSteps = 0;

            while (probeSteps < tableSize)
            {
                int existing = borderVertexHashTable[slot];
                if (existing == -1)
                {
                    int newIndex = outPoints.Count;
                    globalVertexFixedX.Add(gfx);
                    globalVertexFixedY.Add(gfy);
                    float wx = (float)(originX + (double)gfx * inverseCoordinateScale);
                    float wy = (float)(originY + (double)gfy * inverseCoordinateScale);
                    outPoints.Add(new Float2(wx, wy));
                    borderVertexHashTable[slot] = newIndex;
                    return newIndex;
                }
                if (globalVertexFixedX[existing] == gfx && globalVertexFixedY[existing] == gfy)
                {
                    return existing;
                }
                slot = (slot + 1) & tableMask;
                probeSteps++;
            }

            Debug.Log("TiledFixedPointNavMeshBuilder border vertex hash table probe limit reached");
            int fallbackIndex = outPoints.Count;
            globalVertexFixedX.Add(gfx);
            globalVertexFixedY.Add(gfy);
            float fallbackWx = (float)(originX + (double)gfx * inverseCoordinateScale);
            float fallbackWy = (float)(originY + (double)gfy * inverseCoordinateScale);
            outPoints.Add(new Float2(fallbackWx, fallbackWy));
            return fallbackIndex;
        }

        public void SplitBorderTriangleAtVertex(
            int borderHe,
            int vSplit,
            Delaunator outDelaunator,
            List<int> outTrianglesWalkability,
            List<int> outTriangleWalkableRegionIds,
            out int outHeUVsplit,
            out int outHeVsplitW)
        {
            int t = borderHe / 3;
            int e0 = borderHe;
            int e1 = (e0 % 3 == 2) ? (e0 - 2) : (e0 + 1);
            int e2 = (e0 % 3 == 0) ? (e0 + 2) : (e0 - 1);

            int w = outDelaunator.triangles[e1];
            int r = outDelaunator.triangles[e2];
            int opp1 = outDelaunator.halfedges[e1];

            int baseNew = outDelaunator.triangles.Count;
            outDelaunator.triangles.Add(vSplit);
            outDelaunator.triangles.Add(w);
            outDelaunator.triangles.Add(r);
            outDelaunator.halfedges.Add(-1);
            outDelaunator.halfedges.Add(opp1);
            outDelaunator.halfedges.Add(e1);
            heToBorderEntry.Add(-1);
            heToBorderEntry.Add(-1);
            heToBorderEntry.Add(-1);

            int n0 = baseNew;
            int n1 = baseNew + 1;
            int n2 = baseNew + 2;

            outDelaunator.triangles[e1] = vSplit;
            outDelaunator.halfedges[e0] = -1;
            outDelaunator.halfedges[e1] = n2;

            if (opp1 >= 0)
            {
                outDelaunator.halfedges[opp1] = n1;
            }

            int oldE1Entry = heToBorderEntry[e1];
            if (oldE1Entry != -1)
            {
                NavMeshTileBorderEdge updatedEntry = stitchBorderEntries[oldE1Entry];
                updatedEntry.halfedge = n1;
                stitchBorderEntries[oldE1Entry] = updatedEntry;
                heToBorderEntry[n1] = oldE1Entry;
                heToBorderEntry[e1] = -1;
            }

            int newTri = baseNew / 3;
            if (splitNextTriangle.Count <= newTri)
            {
                splitNextTriangle.Resize(newTri + 1, -1);
            }
            splitNextTriangle[newTri] = splitNextTriangle[t];
            splitNextTriangle[t] = newTri;

            outTrianglesWalkability.Add(outTrianglesWalkability[t]);
            outTriangleWalkableRegionIds.Add(outTriangleWalkableRegionIds[t]);
            outDelaunator.trianglesLen = outDelaunator.triangles.Count;

            outHeUVsplit = e0;
            outHeVsplitW = n0;
        }

        public void StitchSharedBorder(
            int aStart,
            int aCount,
            int bStart,
            int bCount,
            Delaunator outDelaunator,
            List<ConstraintEdge> outConstraintEdges,
            List<int> outTrianglesWalkability,
            List<int> outTriangleWalkableRegionIds)
        {
            if (aCount == 0 || bCount == 0)
            {
                return;
            }

            int ia = 0;
            int ib = 0;
            int maxSteps = (aCount + bCount) * 4 + 64;
            int steps = 0;

            while (ia < aCount && ib < bCount)
            {
                if (steps >= maxSteps)
                {
                    Debug.Log("TiledFixedPointNavMeshBuilder StitchSharedBorder step limit reached");
                    break;
                }
                steps++;

                int entryA = aStart + ia;
                int entryB = bStart + ib;
                NavMeshTileBorderEdge ea = stitchBorderEntries[entryA];
                NavMeshTileBorderEdge eb = stitchBorderEntries[entryB];

                if (ea.highCoord == eb.highCoord)
                {
                    int heA = ea.halfedge;
                    int heB = eb.halfedge;
                    int pa = outDelaunator.triangles[heA];
                    int qa = outDelaunator.triangles[Delaunator.NextHalfedge(heA)];
                    int pb = outDelaunator.triangles[heB];
                    int qb = outDelaunator.triangles[Delaunator.NextHalfedge(heB)];

                    if (pa == qb && qa == pb)
                    {
                        outDelaunator.halfedges[heA] = heB;
                        outDelaunator.halfedges[heB] = heA;
                        stitchedBorderHeA.Add(heA);
                        stitchedBorderHeB.Add(heB);
                        outConstraintEdges.Add(new ConstraintEdge
                        {
                            p = pa,
                            q = qa
                        });
                    }
                    else
                    {
                        Debug.Log("TiledFixedPointNavMeshBuilder border vertex mismatch during exact stitch");
                    }

                    heToBorderEntry[heA] = -1;
                    heToBorderEntry[heB] = -1;
                    ia++;
                    ib++;
                }
                else if (ea.highCoord < eb.highCoord)
                {
                    int heA = ea.halfedge;
                    int heB = eb.halfedge;
                    int pa = outDelaunator.triangles[heA];
                    int qa = outDelaunator.triangles[Delaunator.NextHalfedge(heA)];
                    int vSplit = ea.startIsLow != 0 ? qa : pa;

                    int outFirst;
                    int outSecond;
                    SplitBorderTriangleAtVertex(
                        heB,
                        vSplit,
                        outDelaunator,
                        outTrianglesWalkability,
                        outTriangleWalkableRegionIds,
                        out outFirst,
                        out outSecond);

                    int heBMatch = eb.startIsLow != 0 ? outFirst : outSecond;
                    int heBRem = eb.startIsLow != 0 ? outSecond : outFirst;

                    outDelaunator.halfedges[heA] = heBMatch;
                    outDelaunator.halfedges[heBMatch] = heA;
                    stitchedBorderHeA.Add(heA);
                    stitchedBorderHeB.Add(heBMatch);
                    outConstraintEdges.Add(new ConstraintEdge
                    {
                        p = pa,
                        q = qa
                    });

                    heToBorderEntry[heA] = -1;
                    heToBorderEntry[heBMatch] = -1;
                    NavMeshTileBorderEdge updatedB = stitchBorderEntries[entryB];
                    updatedB.halfedge = heBRem;
                    updatedB.lowCoord = ea.highCoord;
                    stitchBorderEntries[entryB] = updatedB;
                    heToBorderEntry[heBRem] = entryB;

                    ia++;
                }
                else
                {
                    int heA = ea.halfedge;
                    int heB = eb.halfedge;
                    int pb = outDelaunator.triangles[heB];
                    int qb = outDelaunator.triangles[Delaunator.NextHalfedge(heB)];
                    int vSplit = eb.startIsLow != 0 ? qb : pb;

                    int outFirst;
                    int outSecond;
                    SplitBorderTriangleAtVertex(
                        heA,
                        vSplit,
                        outDelaunator,
                        outTrianglesWalkability,
                        outTriangleWalkableRegionIds,
                        out outFirst,
                        out outSecond);

                    int heAMatch = ea.startIsLow != 0 ? outFirst : outSecond;
                    int heARem = ea.startIsLow != 0 ? outSecond : outFirst;

                    outDelaunator.halfedges[heAMatch] = heB;
                    outDelaunator.halfedges[heB] = heAMatch;
                    stitchedBorderHeA.Add(heAMatch);
                    stitchedBorderHeB.Add(heB);
                    outConstraintEdges.Add(new ConstraintEdge
                    {
                        p = pb,
                        q = qb
                    });

                    heToBorderEntry[heB] = -1;
                    heToBorderEntry[heAMatch] = -1;
                    NavMeshTileBorderEdge updatedA = stitchBorderEntries[entryA];
                    updatedA.halfedge = heARem;
                    updatedA.lowCoord = eb.highCoord;
                    stitchBorderEntries[entryA] = updatedA;
                    heToBorderEntry[heARem] = entryA;

                    ib++;
                }
            }
        }

        public void ConfigureStreamingTileGrid(
            float tileSize,
            int tileColsCount,
            int tileRowsCount,
            Float2 worldCenter)
        {
            streamingEnabled = true;
            streamingTileSize = tileSize > 1.0f ? tileSize : 1.0f;
            streamingTileCols = tileColsCount > 1 ? tileColsCount : 1;
            streamingTileRows = tileRowsCount > 1 ? tileRowsCount : 1;
            int centerTx = MathUtils.Floor(worldCenter.x / streamingTileSize);
            int centerTy = MathUtils.Floor(worldCenter.y / streamingTileSize);
            streamingWorldTileOriginX = centerTx - (streamingTileCols / 2);
            streamingWorldTileOriginY = centerTy - (streamingTileRows / 2);
            hasGrid = false;
            InvalidateStaticObstacleCache();
        }

        public void DisableStreamingTileGrid()
        {
            if (streamingEnabled)
            {
                streamingEnabled = false;
                hasGrid = false;
                InvalidateStaticObstacleCache();
            }
        }

        public bool UpdateStreamingWorldBounds(Float2 worldCenter, out AABB outBounds)
        {
            if (!streamingEnabled)
            {
                outBounds = new AABB
                {
                    minX = 0.0f,
                    maxX = 0.0f,
                    minY = 0.0f,
                    maxY = 0.0f
                };
                return false;
            }
            int centerTx = MathUtils.Floor(worldCenter.x / streamingTileSize);
            int centerTy = MathUtils.Floor(worldCenter.y / streamingTileSize);
            int newOriginX = centerTx - (streamingTileCols / 2);
            int newOriginY = centerTy - (streamingTileRows / 2);
            outBounds = new AABB
            {
                minX = (float)newOriginX * streamingTileSize,
                minY = (float)newOriginY * streamingTileSize,
                maxX = (float)(newOriginX + streamingTileCols) * streamingTileSize,
                maxY = (float)(newOriginY + streamingTileRows) * streamingTileSize
            };
            bool changed = !hasGrid ||
                newOriginX != streamingWorldTileOriginX ||
                newOriginY != streamingWorldTileOriginY ||
                tileCols != streamingTileCols ||
                tileRows != streamingTileRows;
            return changed;
        }

        public bool EnsureTileGrid(AABB bounds)
        {
            if (streamingEnabled)
            {
                int newOriginX = MathUtils.RoundToInt(bounds.minX / streamingTileSize);
                int newOriginY = MathUtils.RoundToInt(bounds.minY / streamingTileSize);
                bool streamingMatch =
                    hasGrid &&
                    tileCols == streamingTileCols &&
                    tileRows == streamingTileRows &&
                    streamingWorldTileOriginX == newOriginX &&
                    streamingWorldTileOriginY == newOriginY &&
                    cachedWorldBounds.minX == bounds.minX &&
                    cachedWorldBounds.maxX == bounds.maxX &&
                    cachedWorldBounds.minY == bounds.minY &&
                    cachedWorldBounds.maxY == bounds.maxY;

                if (streamingMatch)
                {
                    return false;
                }

                bool canReuse =
                    hasGrid &&
                    tileCols > 0 &&
                    tileRows > 0 &&
                    tiles.Count == tileCols * tileRows;
                int oldCols = tileCols;
                int oldRows = tileRows;
                int oldOriginX = streamingWorldTileOriginX;
                int oldOriginY = streamingWorldTileOriginY;
                double oldScale = coordinateScale;

                double spanX = (double)streamingTileCols * (double)streamingTileSize;
                double spanY = (double)streamingTileRows * (double)streamingTileSize;
                double maxSpan = spanX > spanY ? spanX : spanY;
                if (maxSpan < 1.0)
                {
                    maxSpan = 1.0;
                }

                double scaleFromSpan = 1048576.0 / maxSpan;
                double targetScale = 256.0;
                int scaleSteps = 0;
                while (targetScale > scaleFromSpan && targetScale > 1.0 && scaleSteps < 16)
                {
                    targetScale = targetScale * 0.5;
                    scaleSteps++;
                }
                if (scaleSteps >= 16)
                {
                    Debug.Log("TiledFixedPointNavMeshBuilder streaming scale step limit reached");
                }
                if (targetScale < 1.0)
                {
                    targetScale = 1.0;
                }

                coordinateScale = targetScale;
                inverseCoordinateScale = 1.0 / coordinateScale;

                long tileFixedW = FixedPointGridNavMeshBuilder.MaxInt64(
                    1,
                    FixedPointGridNavMeshBuilder.RoundDoubleToInt64((double)streamingTileSize * coordinateScale));
                long tileFixedH = tileFixedW;

                tileCols = streamingTileCols;
                tileRows = streamingTileRows;
                boundsWidthFixed = tileFixedW * (long)tileCols;
                boundsHeightFixed = tileFixedH * (long)tileRows;

                originX = (double)newOriginX * (double)streamingTileSize;
                originY = (double)newOriginY * (double)streamingTileSize;
                cachedWorldBounds = bounds;

                tileXFixed.Resize(tileCols + 1);
                tileXWorld.Resize(tileCols + 1);
                for (int tx = 0; tx <= tileCols; tx++)
                {
                    tileXFixed[tx] = tileFixedW * (long)tx;
                    tileXWorld[tx] = (float)(originX + (double)tileXFixed[tx] * inverseCoordinateScale);
                }
                tileXWorld[0] = bounds.minX;
                tileXWorld[tileCols] = bounds.maxX;

                tileYFixed.Resize(tileRows + 1);
                tileYWorld.Resize(tileRows + 1);
                for (int ty = 0; ty <= tileRows; ty++)
                {
                    tileYFixed[ty] = tileFixedH * (long)ty;
                    tileYWorld[ty] = (float)(originY + (double)tileYFixed[ty] * inverseCoordinateScale);
                }
                tileYWorld[0] = bounds.minY;
                tileYWorld[tileRows] = bounds.maxY;

                List<NavMeshTile> oldTiles = new List<NavMeshTile>();
                if (canReuse && oldScale == coordinateScale)
                {
                    List<NavMeshTile> swappedList = tiles;
                    tiles = oldTiles;
                    oldTiles = swappedList;
                }
                else
                {
                    tiles.Clear();
                }

                int totalTiles = tileCols * tileRows;
                if (tiles.Capacity < totalTiles)
                {
                    tiles.Capacity = totalTiles;
                }
                for (int i = 0; i < totalTiles; i++)
                {
                    tiles.Add(new NavMeshTile());
                }
                lastReusedTilesCount = 0;

                for (int ty = 0; ty < tileRows; ty++)
                {
                    for (int tx = 0; tx < tileCols; tx++)
                    {
                        int t = ty * tileCols + tx;
                        int wtx = newOriginX + tx;
                        int wty = newOriginY + ty;
                        bool reused = false;

                        if (canReuse && oldScale == coordinateScale)
                        {
                            int oldTx = wtx - oldOriginX;
                            int oldTy = wty - oldOriginY;
                            if (oldTx >= 0 && oldTx < oldCols && oldTy >= 0 && oldTy < oldRows)
                            {
                                int oldIdx = oldTy * oldCols + oldTx;
                                if (oldTiles[oldIdx].hasBuilt &&
                                    oldTiles[oldIdx].worldTileX == wtx &&
                                    oldTiles[oldIdx].worldTileY == wty &&
                                    oldTiles[oldIdx].fixedWidth == tileFixedW &&
                                    oldTiles[oldIdx].fixedHeight == tileFixedH)
                                {
                                    NavMeshTile swappedTile = oldTiles[oldIdx];
                                    oldTiles[oldIdx] = tiles[t];
                                    tiles[t] = swappedTile;
                                    tiles[t].tileX = tx;
                                    tiles[t].tileY = ty;
                                    tiles[t].fixedOriginX = tileXFixed[tx];
                                    tiles[t].fixedOriginY = tileYFixed[ty];
                                    tiles[t].bounds = new AABB
                                    {
                                        minX = tileXWorld[tx],
                                        maxX = tileXWorld[tx + 1],
                                        minY = tileYWorld[ty],
                                        maxY = tileYWorld[ty + 1]
                                    };
                                    lastReusedTilesCount++;
                                    reused = true;
                                }
                            }
                        }

                        if (!reused)
                        {
                            tiles[t].tileX = tx;
                            tiles[t].tileY = ty;
                            tiles[t].worldTileX = wtx;
                            tiles[t].worldTileY = wty;
                            tiles[t].bounds = new AABB
                            {
                                minX = tileXWorld[tx],
                                maxX = tileXWorld[tx + 1],
                                minY = tileYWorld[ty],
                                maxY = tileYWorld[ty + 1]
                            };
                            tiles[t].fixedOriginX = tileXFixed[tx];
                            tiles[t].fixedOriginY = tileYFixed[ty];
                            tiles[t].fixedWidth = tileFixedW;
                            tiles[t].fixedHeight = tileFixedH;
                            tiles[t].hasBuilt = false;
                        }
                    }
                }

                streamingWorldTileOriginX = newOriginX;
                streamingWorldTileOriginY = newOriginY;
                hasStaticTileCache = false;
                cachedStaticTileCount = -1;
                cachedStaticTileVersion = -1;
                hasGrid = true;
                return true;
            }

            bool boundsMatch =
                hasGrid &&
                cachedWorldBounds.minX == bounds.minX &&
                cachedWorldBounds.maxX == bounds.maxX &&
                cachedWorldBounds.minY == bounds.minY &&
                cachedWorldBounds.maxY == bounds.maxY;

            if (boundsMatch)
            {
                return false;
            }

            lastReusedTilesCount = 0;
            hasStaticTileCache = false;
            cachedStaticTileCount = -1;
            cachedStaticTileVersion = -1;

            cachedWorldBounds = bounds;
            originX = (double)bounds.minX;
            originY = (double)bounds.minY;
            double nonStreamSpanX = (double)bounds.maxX - originX;
            double nonStreamSpanY = (double)bounds.maxY - originY;
            double nonStreamMaxSpan = nonStreamSpanX > nonStreamSpanY ? nonStreamSpanX : nonStreamSpanY;
            if (nonStreamMaxSpan < 1.0)
            {
                nonStreamMaxSpan = 1.0;
            }

            double maxAbsX = MathUtils.Max(MathUtils.Abs((double)bounds.minX), MathUtils.Abs((double)bounds.maxX));
            double maxAbsY = MathUtils.Max(MathUtils.Abs((double)bounds.minY), MathUtils.Abs((double)bounds.maxY));
            double maxAbsCoord = MathUtils.Max(MathUtils.Max(maxAbsX, maxAbsY), 1.0);

            double nonStreamScaleFromSpan = 1048576.0 / nonStreamMaxSpan;
            double scaleFromFloatUlp = 1.0 / (maxAbsCoord * 1.0e-6);
            coordinateScale = nonStreamScaleFromSpan < scaleFromFloatUlp ? nonStreamScaleFromSpan : scaleFromFloatUlp;
            if (coordinateScale < 1.0)
            {
                coordinateScale = 1.0;
            }
            inverseCoordinateScale = 1.0 / coordinateScale;

            boundsWidthFixed = FixedPointGridNavMeshBuilder.MaxInt64(
                1,
                FixedPointGridNavMeshBuilder.RoundDoubleToInt64(nonStreamSpanX * coordinateScale));
            boundsHeightFixed = FixedPointGridNavMeshBuilder.MaxInt64(
                1,
                FixedPointGridNavMeshBuilder.RoundDoubleToInt64(nonStreamSpanY * coordinateScale));

            if (nonStreamMaxSpan >= 500.0)
            {
                tileCols = FixedPointGridNavMeshBuilder.ClampInt(MathUtils.RoundToInt((float)(nonStreamSpanX / 250.0)), 2, 16);
                tileRows = FixedPointGridNavMeshBuilder.ClampInt(MathUtils.RoundToInt((float)(nonStreamSpanY / 250.0)), 2, 16);
            }
            else if (nonStreamSpanX >= 1.0 && nonStreamSpanY >= 1.0)
            {
                tileCols = 4;
                tileRows = 4;
            }
            else
            {
                tileCols = 1;
                tileRows = 1;
            }

            tileXFixed.Resize(tileCols + 1);
            tileXWorld.Resize(tileCols + 1);
            for (int tx = 0; tx <= tileCols; tx++)
            {
                tileXFixed[tx] = (boundsWidthFixed * (long)tx) / (long)tileCols;
                tileXWorld[tx] = (float)(originX + (double)tileXFixed[tx] * inverseCoordinateScale);
            }
            tileXWorld[0] = bounds.minX;
            tileXWorld[tileCols] = bounds.maxX;

            tileYFixed.Resize(tileRows + 1);
            tileYWorld.Resize(tileRows + 1);
            for (int ty = 0; ty <= tileRows; ty++)
            {
                tileYFixed[ty] = (boundsHeightFixed * (long)ty) / (long)tileRows;
                tileYWorld[ty] = (float)(originY + (double)tileYFixed[ty] * inverseCoordinateScale);
            }
            tileYWorld[0] = bounds.minY;
            tileYWorld[tileRows] = bounds.maxY;

            int nonStreamTotalTiles = tileCols * tileRows;
            tiles.Clear();
            if (tiles.Capacity < nonStreamTotalTiles)
            {
                tiles.Capacity = nonStreamTotalTiles;
            }
            for (int i = 0; i < nonStreamTotalTiles; i++)
            {
                tiles.Add(new NavMeshTile());
            }

            for (int ty = 0; ty < tileRows; ty++)
            {
                for (int tx = 0; tx < tileCols; tx++)
                {
                    int t = ty * tileCols + tx;
                    tiles[t].tileX = tx;
                    tiles[t].tileY = ty;
                    tiles[t].worldTileX = tx;
                    tiles[t].worldTileY = ty;
                    tiles[t].bounds = new AABB
                    {
                        minX = tileXWorld[tx],
                        maxX = tileXWorld[tx + 1],
                        minY = tileYWorld[ty],
                        maxY = tileYWorld[ty + 1]
                    };
                    tiles[t].fixedOriginX = tileXFixed[tx];
                    tiles[t].fixedOriginY = tileYFixed[ty];
                    tiles[t].fixedWidth = tileXFixed[tx + 1] - tileXFixed[tx];
                    tiles[t].fixedHeight = tileYFixed[ty + 1] - tileYFixed[ty];
                    tiles[t].hasBuilt = false;
                }
            }

            hasGrid = true;
            return true;
        }

        public void RebuildDirtyTiles(
            List<Obstacle> obstacles,
            AABB bounds,
            int staticObstaclesCount,
            int staticObstaclesVersion,
            string reason)
        {
            EnsureTileGrid(bounds);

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
                if (!hasStaticCache ||
                    cachedStaticCount != clampedStaticCount ||
                    cachedStaticVersion != staticObstaclesVersion)
                {
                    cachedStaticAabbs.Resize(clampedStaticCount);
                    cachedStaticGeomHashes.Resize(clampedStaticCount);
                    for (int i = 0; i < clampedStaticCount; i++)
                    {
                        cachedStaticAabbs[i] = ComputeObstacleAabb(obstacles[i]);
                        cachedStaticGeomHashes[i] = ComputeObstacleGeometryHash(obstacles[i]);
                    }
                    hasStaticCache = true;
                    cachedStaticCount = clampedStaticCount;
                    cachedStaticVersion = staticObstaclesVersion;
                    hasStaticTileCache = false;
                }
            }
            else if (cachedStaticCount != 0 || cachedStaticVersion != staticObstaclesVersion)
            {
                hasStaticCache = false;
                cachedStaticCount = 0;
                cachedStaticVersion = staticObstaclesVersion;
                hasStaticTileCache = false;
            }

            obsAabbs.Resize(obstaclesCount);
            obsGeomHashes.Resize(obstaclesCount);
            obsWalkStates.Resize(obstaclesCount);
            obsIsIncluded.Resize(obstaclesCount);
            obsTileMinX.Resize(obstaclesCount);
            obsTileMaxX.Resize(obstaclesCount);
            obsTileMinY.Resize(obstaclesCount);
            obsTileMaxY.Resize(obstaclesCount);

            int totalTiles = tiles.Count;
            float tileWWorld = (float)(((double)boundsWidthFixed * inverseCoordinateScale) / (double)tileCols);
            float tileHWorld = (float)(((double)boundsHeightFixed * inverseCoordinateScale) / (double)tileRows);
            float invTileW = tileWWorld > 0.0f ? (1.0f / tileWWorld) : 0.0f;
            float invTileH = tileHWorld > 0.0f ? (1.0f / tileHWorld) : 0.0f;
            float overlapEps = 1.0e-3f;

            if (!hasStaticTileCache ||
                cachedStaticTileCount != clampedStaticCount ||
                cachedStaticTileVersion != staticObstaclesVersion ||
                cachedStaticTileOffsets.Count != totalTiles + 1)
            {
                tileObsCounts.Resize(totalTiles);
                for (int t = 0; t < totalTiles; t++)
                {
                    tileObsCounts[t] = 0;
                }

                for (int i = 0; i < clampedStaticCount; i++)
                {
                    bool includeObstacle =
                        obstacles[i].obstacleCorners.Count >= 3 &&
                        (obstacles[i].isWalkabilityEnabled || obstacles[i].isDynamicWalkability);
                    if (includeObstacle)
                    {
                        AABB ob = cachedStaticAabbs[i];
                        if (ob.maxX + overlapEps < bounds.minX ||
                            ob.minX - overlapEps > bounds.maxX ||
                            ob.maxY + overlapEps < bounds.minY ||
                            ob.minY - overlapEps > bounds.maxY)
                        {
                            includeObstacle = false;
                        }
                        else
                        {
                            int tx0 = FixedPointGridNavMeshBuilder.ClampInt(
                                MathUtils.Floor((ob.minX - overlapEps - bounds.minX) * invTileW),
                                0,
                                tileCols - 1);
                            int tx1 = FixedPointGridNavMeshBuilder.ClampInt(
                                MathUtils.Floor((ob.maxX + overlapEps - bounds.minX) * invTileW),
                                0,
                                tileCols - 1);
                            int ty0 = FixedPointGridNavMeshBuilder.ClampInt(
                                MathUtils.Floor((ob.minY - overlapEps - bounds.minY) * invTileH),
                                0,
                                tileRows - 1);
                            int ty1 = FixedPointGridNavMeshBuilder.ClampInt(
                                MathUtils.Floor((ob.maxY + overlapEps - bounds.minY) * invTileH),
                                0,
                                tileRows - 1);

                            int stepsX0 = 0;
                            int maxTileXSteps = tileCols + 4;
                            while (tx0 > 0 && ob.minX - overlapEps < tileXWorld[tx0] && stepsX0 < maxTileXSteps)
                            {
                                tx0--;
                                stepsX0++;
                            }
                            if (stepsX0 >= maxTileXSteps)
                            {
                                Debug.Log("TiledFixedPointNavMeshBuilder static tx0 adjust step limit reached");
                            }

                            int stepsX1 = 0;
                            while (tx1 + 1 < tileCols && ob.maxX + overlapEps > tileXWorld[tx1 + 1] && stepsX1 < maxTileXSteps)
                            {
                                tx1++;
                                stepsX1++;
                            }
                            if (stepsX1 >= maxTileXSteps)
                            {
                                Debug.Log("TiledFixedPointNavMeshBuilder static tx1 adjust step limit reached");
                            }

                            int stepsY0 = 0;
                            int maxTileYSteps = tileRows + 4;
                            while (ty0 > 0 && ob.minY - overlapEps < tileYWorld[ty0] && stepsY0 < maxTileYSteps)
                            {
                                ty0--;
                                stepsY0++;
                            }
                            if (stepsY0 >= maxTileYSteps)
                            {
                                Debug.Log("TiledFixedPointNavMeshBuilder static ty0 adjust step limit reached");
                            }

                            int stepsY1 = 0;
                            while (ty1 + 1 < tileRows && ob.maxY + overlapEps > tileYWorld[ty1 + 1] && stepsY1 < maxTileYSteps)
                            {
                                ty1++;
                                stepsY1++;
                            }
                            if (stepsY1 >= maxTileYSteps)
                            {
                                Debug.Log("TiledFixedPointNavMeshBuilder static ty1 adjust step limit reached");
                            }

                            obsTileMinX[i] = tx0;
                            obsTileMaxX[i] = tx1;
                            obsTileMinY[i] = ty0;
                            obsTileMaxY[i] = ty1;

                            for (int ty = ty0; ty <= ty1; ty++)
                            {
                                int rowBase = ty * tileCols;
                                for (int tx = tx0; tx <= tx1; tx++)
                                {
                                    tileObsCounts[rowBase + tx]++;
                                }
                            }
                        }
                    }
                    obsIsIncluded[i] = includeObstacle ? (byte)1 : (byte)0;
                }

                cachedStaticTileOffsets.Resize(totalTiles + 1);
                tempTileWriteCursor.Resize(totalTiles);
                int staticRunning = 0;
                for (int t = 0; t < totalTiles; t++)
                {
                    cachedStaticTileOffsets[t] = staticRunning;
                    tempTileWriteCursor[t] = staticRunning;
                    staticRunning += tileObsCounts[t];
                }
                cachedStaticTileOffsets[totalTiles] = staticRunning;
                cachedStaticTileIndices.Resize(staticRunning);

                for (int i = 0; i < clampedStaticCount; i++)
                {
                    if (obsIsIncluded[i] != 0)
                    {
                        int tx0 = obsTileMinX[i];
                        int tx1 = obsTileMaxX[i];
                        int ty0 = obsTileMinY[i];
                        int ty1 = obsTileMaxY[i];
                        for (int ty = ty0; ty <= ty1; ty++)
                        {
                            int rowBase = ty * tileCols;
                            for (int tx = tx0; tx <= tx1; tx++)
                            {
                                int t = rowBase + tx;
                                int slot = tempTileWriteCursor[t];
                                tempTileWriteCursor[t] = slot + 1;
                                cachedStaticTileIndices[slot] = i;
                            }
                        }
                    }
                }

                hasStaticTileCache = true;
                cachedStaticTileCount = clampedStaticCount;
                cachedStaticTileVersion = staticObstaclesVersion;
            }

            tempDynamicTileCounts.Resize(totalTiles);
            tempDynamicTileOffsets.Resize(totalTiles + 1);
            for (int t = 0; t < totalTiles; t++)
            {
                tempDynamicTileCounts[t] = 0;
            }

            for (int i = clampedStaticCount; i < obstaclesCount; i++)
            {
                bool includeObstacle =
                    obstacles[i].obstacleCorners.Count >= 3 &&
                    (obstacles[i].isWalkabilityEnabled || obstacles[i].isDynamicWalkability);
                if (includeObstacle)
                {
                    AABB ob = ComputeObstacleAabb(obstacles[i]);
                    if (ob.maxX + overlapEps < bounds.minX ||
                        ob.minX - overlapEps > bounds.maxX ||
                        ob.maxY + overlapEps < bounds.minY ||
                        ob.minY - overlapEps > bounds.maxY)
                    {
                        includeObstacle = false;
                    }
                    else
                    {
                        obsAabbs[i] = ob;
                        obsGeomHashes[i] = ComputeObstacleGeometryHash(obstacles[i]);
                        obsWalkStates[i] = obstacles[i].isWalkabilityEnabled ? (byte)1 : (byte)0;

                        int tx0 = FixedPointGridNavMeshBuilder.ClampInt(
                            MathUtils.Floor((ob.minX - overlapEps - bounds.minX) * invTileW),
                            0,
                            tileCols - 1);
                        int tx1 = FixedPointGridNavMeshBuilder.ClampInt(
                            MathUtils.Floor((ob.maxX + overlapEps - bounds.minX) * invTileW),
                            0,
                            tileCols - 1);
                        int ty0 = FixedPointGridNavMeshBuilder.ClampInt(
                            MathUtils.Floor((ob.minY - overlapEps - bounds.minY) * invTileH),
                            0,
                            tileRows - 1);
                        int ty1 = FixedPointGridNavMeshBuilder.ClampInt(
                            MathUtils.Floor((ob.maxY + overlapEps - bounds.minY) * invTileH),
                            0,
                            tileRows - 1);

                        int stepsX0 = 0;
                        int maxTileXSteps = tileCols + 4;
                        while (tx0 > 0 && ob.minX - overlapEps < tileXWorld[tx0] && stepsX0 < maxTileXSteps)
                        {
                            tx0--;
                            stepsX0++;
                        }
                        if (stepsX0 >= maxTileXSteps)
                        {
                            Debug.Log("TiledFixedPointNavMeshBuilder dynamic tx0 adjust step limit reached");
                        }

                        int stepsX1 = 0;
                        while (tx1 + 1 < tileCols && ob.maxX + overlapEps > tileXWorld[tx1 + 1] && stepsX1 < maxTileXSteps)
                        {
                            tx1++;
                            stepsX1++;
                        }
                        if (stepsX1 >= maxTileXSteps)
                        {
                            Debug.Log("TiledFixedPointNavMeshBuilder dynamic tx1 adjust step limit reached");
                        }

                        int stepsY0 = 0;
                        int maxTileYSteps = tileRows + 4;
                        while (ty0 > 0 && ob.minY - overlapEps < tileYWorld[ty0] && stepsY0 < maxTileYSteps)
                        {
                            ty0--;
                            stepsY0++;
                        }
                        if (stepsY0 >= maxTileYSteps)
                        {
                            Debug.Log("TiledFixedPointNavMeshBuilder dynamic ty0 adjust step limit reached");
                        }

                        int stepsY1 = 0;
                        while (ty1 + 1 < tileRows && ob.maxY + overlapEps > tileYWorld[ty1 + 1] && stepsY1 < maxTileYSteps)
                        {
                            ty1++;
                            stepsY1++;
                        }
                        if (stepsY1 >= maxTileYSteps)
                        {
                            Debug.Log("TiledFixedPointNavMeshBuilder dynamic ty1 adjust step limit reached");
                        }

                        obsTileMinX[i] = tx0;
                        obsTileMaxX[i] = tx1;
                        obsTileMinY[i] = ty0;
                        obsTileMaxY[i] = ty1;

                        for (int ty = ty0; ty <= ty1; ty++)
                        {
                            int rowBase = ty * tileCols;
                            for (int tx = tx0; tx <= tx1; tx++)
                            {
                                tempDynamicTileCounts[rowBase + tx]++;
                            }
                        }
                    }
                }
                obsIsIncluded[i] = includeObstacle ? (byte)1 : (byte)0;
            }

            int dynamicRunning = 0;
            tempTileWriteCursor.Resize(totalTiles);
            for (int t = 0; t < totalTiles; t++)
            {
                tempDynamicTileOffsets[t] = dynamicRunning;
                tempTileWriteCursor[t] = dynamicRunning;
                dynamicRunning += tempDynamicTileCounts[t];
            }
            tempDynamicTileOffsets[totalTiles] = dynamicRunning;

            tempDynamicTileIndices.Resize(dynamicRunning);
            for (int i = clampedStaticCount; i < obstaclesCount; i++)
            {
                if (obsIsIncluded[i] != 0)
                {
                    int tx0 = obsTileMinX[i];
                    int tx1 = obsTileMaxX[i];
                    int ty0 = obsTileMinY[i];
                    int ty1 = obsTileMaxY[i];
                    for (int ty = ty0; ty <= ty1; ty++)
                    {
                        int rowBase = ty * tileCols;
                        for (int tx = tx0; tx <= tx1; tx++)
                        {
                            int t = rowBase + tx;
                            int slot = tempTileWriteCursor[t];
                            tempTileWriteCursor[t] = slot + 1;
                            tempDynamicTileIndices[slot] = i;
                        }
                    }
                }
            }

            lastDirtyTilesCount = 0;
            lastWalkabilityOnlyTilesCount = 0;

            for (int t = 0; t < totalTiles; t++)
            {
                int sStart = cachedStaticTileOffsets[t];
                int sEnd = cachedStaticTileOffsets[t + 1];
                int sCount = sEnd - sStart;
                int dStart = tempDynamicTileOffsets[t];
                int dEnd = tempDynamicTileOffsets[t + 1];
                int dCount = dEnd - dStart;
                int count = sCount + dCount;

                tempTileHashes.Resize(count);
                tempTileWalkStates.Resize(count);

                for (int k = 0; k < sCount; k++)
                {
                    int obsI = cachedStaticTileIndices[sStart + k];
                    tempTileHashes[k] = cachedStaticGeomHashes[obsI];
                    tempTileWalkStates[k] = obstacles[obsI].isWalkabilityEnabled ? (byte)1 : (byte)0;
                }
                for (int k = 0; k < dCount; k++)
                {
                    int obsI = tempDynamicTileIndices[dStart + k];
                    tempTileHashes[sCount + k] = obsGeomHashes[obsI];
                    tempTileWalkStates[sCount + k] = obsWalkStates[obsI];
                }

                bool rawHashesMatch =
                    tiles[t].hasBuilt &&
                    tiles[t].lastGeomHashes.Count == count &&
                    tiles[t].lastStaticObstaclesCount == sCount;
                bool rawWalkMatch =
                    rawHashesMatch &&
                    tiles[t].lastWalkStates.Count == count;

                if (rawHashesMatch)
                {
                    for (int k = 0; k < count; k++)
                    {
                        if (tiles[t].lastGeomHashes[k] != tempTileHashes[k])
                        {
                            rawHashesMatch = false;
                            rawWalkMatch = false;
                            break;
                        }
                        if (rawWalkMatch && tiles[t].lastWalkStates[k] != tempTileWalkStates[k])
                        {
                            rawWalkMatch = false;
                        }
                    }
                }

                if (!rawWalkMatch)
                {
                    tempSortIndices.Resize(count);
                    for (int k = 0; k < count; k++)
                    {
                        tempSortIndices[k] = k;
                    }
                    for (int a = 1; a < count; a++)
                    {
                        int keyIdx = tempSortIndices[a];
                        ulong keyH = tempTileHashes[keyIdx];
                        byte keyW = tempTileWalkStates[keyIdx];
                        int insertPos = a;
                        for (int b = a - 1; b >= 0; b--)
                        {
                            int cmpIdx = tempSortIndices[b];
                            ulong cmpH = tempTileHashes[cmpIdx];
                            byte cmpW = tempTileWalkStates[cmpIdx];
                            if (cmpH > keyH || (cmpH == keyH && cmpW > keyW))
                            {
                                tempSortIndices[b + 1] = cmpIdx;
                                insertPos = b;
                            }
                            else
                            {
                                break;
                            }
                        }
                        tempSortIndices[insertPos] = keyIdx;
                    }

                    tempSortedGeomHashes.Resize(count);
                    tempSortedWalkStates.Resize(count);
                    for (int k = 0; k < count; k++)
                    {
                        int srcIdx = tempSortIndices[k];
                        tempSortedGeomHashes[k] = tempTileHashes[srcIdx];
                        tempSortedWalkStates[k] = tempTileWalkStates[srcIdx];
                    }

                    bool sortedClean =
                        tiles[t].hasBuilt &&
                        tiles[t].lastSortedGeomHashes.Count == count &&
                        tiles[t].lastSortedWalkStates.Count == count;
                    if (sortedClean)
                    {
                        for (int k = 0; k < count; k++)
                        {
                            if (tiles[t].lastSortedGeomHashes[k] != tempSortedGeomHashes[k] ||
                                tiles[t].lastSortedWalkStates[k] != tempSortedWalkStates[k])
                            {
                                sortedClean = false;
                                break;
                            }
                        }
                    }

                    if (!sortedClean)
                    {
                        tempTileObstacles.Clear();
                        if (tempTileObstacles.Capacity < count)
                        {
                            tempTileObstacles.Capacity = count;
                        }
                        for (int k = 0; k < sCount; k++)
                        {
                            tempTileObstacles.Add(obstacles[cachedStaticTileIndices[sStart + k]]);
                        }
                        for (int k = 0; k < dCount; k++)
                        {
                            tempTileObstacles.Add(obstacles[tempDynamicTileIndices[dStart + k]]);
                        }

                        bool canApplyWalkabilityOnly = rawHashesMatch;
                        if (canApplyWalkabilityOnly)
                        {
                            for (int k = 0; k < count; k++)
                            {
                                if (tiles[t].lastWalkStates[k] != tempTileWalkStates[k])
                                {
                                    if (!tempTileObstacles[k].isDynamicWalkability)
                                    {
                                        canApplyWalkabilityOnly = false;
                                        break;
                                    }
                                }
                            }
                        }

                        if (canApplyWalkabilityOnly)
                        {
                            lastWalkabilityOnlyTilesCount++;
                            tiles[t].builder.ApplyDynamicObstacleStates(tempTileObstacles);
                            tiles[t].unwalkableComponentsCount = tiles[t].builder.ResolveWalkabilityAndComponents(
                                tiles[t].delaunator,
                                tiles[t].constrainautor.consd,
                                tiles[t].points,
                                tiles[t].trianglesWalkability,
                                tiles[t].edgesWalkability,
                                tiles[t].triangleWalkableRegionIds);

                            int maxRegion = -1;
                            int triCount = tiles[t].triangleWalkableRegionIds.Count;
                            for (int tri = 0; tri < triCount; tri++)
                            {
                                if (tiles[t].triangleWalkableRegionIds[tri] > maxRegion)
                                {
                                    maxRegion = tiles[t].triangleWalkableRegionIds[tri];
                                }
                            }
                            tiles[t].walkableRegionsCount = maxRegion + 1;
                            CollectionsUtils.CopyFrom(tiles[t].lastWalkStates, tempTileWalkStates);
                            CollectionsUtils.CopyFrom(tiles[t].lastSortedWalkStates, tempSortedWalkStates);
                        }
                        else
                        {
                            lastDirtyTilesCount++;
                            tiles[t].builder.BuildArrangementWithScale(
                                tempTileObstacles,
                                tiles[t].bounds,
                                (double)tiles[t].bounds.minX,
                                (double)tiles[t].bounds.minY,
                                coordinateScale,
                                tiles[t].fixedWidth,
                                tiles[t].fixedHeight,
                                false,
                                sCount,
                                staticObstaclesVersion,
                                tiles[t].points,
                                tiles[t].constraintEdges,
                                out tiles[t].worldBoundCornersCount);

                            tiles[t].delaunator.Create(tiles[t].points);
                            tiles[t].delaunator.ClearTemporaryLists();
                            tiles[t].constrainautor.Create(tiles[t].delaunator, tiles[t].constraintEdges, reason);

                            tiles[t].unwalkableComponentsCount = tiles[t].builder.ResolveWalkabilityAndComponents(
                                tiles[t].delaunator,
                                tiles[t].constrainautor.consd,
                                tiles[t].points,
                                tiles[t].trianglesWalkability,
                                tiles[t].edgesWalkability,
                                tiles[t].triangleWalkableRegionIds);
                            tiles[t].constrainautor.ClearTemporaryListsKeepConstrainedEdges();

                            CollectionsUtils.CopyFrom(tiles[t].fixedX, tiles[t].builder.compactedVertexX);
                            CollectionsUtils.CopyFrom(tiles[t].fixedY, tiles[t].builder.compactedVertexY);

                            int maxRegion = -1;
                            int triCount = tiles[t].triangleWalkableRegionIds.Count;
                            for (int tri = 0; tri < triCount; tri++)
                            {
                                if (tiles[t].triangleWalkableRegionIds[tri] > maxRegion)
                                {
                                    maxRegion = tiles[t].triangleWalkableRegionIds[tri];
                                }
                            }
                            tiles[t].walkableRegionsCount = maxRegion + 1;

                            ExtractAndSortTileBorderEdges(tiles[t]);

                            int tileTriCount = tiles[t].delaunator.trianglesLen / 3;
                            int tileRes = FixedPointGridNavMeshBuilder.ClampInt(
                                MathUtils.RoundToInt(MathUtils.Sqrt((float)(tileTriCount > 1 ? tileTriCount : 1))),
                                2,
                                32);
                            float gridPad = MathUtils.Max(1.0e-2f, (tiles[t].bounds.maxX - tiles[t].bounds.minX) * 1.0e-4f);
                            AABB tileGridBounds = new AABB
                            {
                                minX = tiles[t].bounds.minX - gridPad,
                                maxX = tiles[t].bounds.maxX + gridPad,
                                minY = tiles[t].bounds.minY - gridPad,
                                maxY = tiles[t].bounds.maxY + gridPad
                            };
                            tiles[t].triangulationGridSearch.BeginCreate(tileGridBounds, tileRes);
                            for (int tri = 0; tri < tileTriCount; tri++)
                            {
                                int baseE = tri * 3;
                                Float2 p1 = tiles[t].points[tiles[t].delaunator.triangles[baseE]];
                                Float2 p2 = tiles[t].points[tiles[t].delaunator.triangles[baseE + 1]];
                                Float2 p3 = tiles[t].points[tiles[t].delaunator.triangles[baseE + 2]];
                                tiles[t].triangulationGridSearch.RasterizeTriangle(tri, p1, p2, p3);
                            }
                            tiles[t].triangulationGridSearch.FinishCreate();

                            tiles[t].hasBuilt = true;
                            tiles[t].lastStaticObstaclesCount = sCount;
                            tiles[t].lastStaticObstaclesVersion = staticObstaclesVersion;
                            CollectionsUtils.CopyFrom(tiles[t].lastGeomHashes, tempTileHashes);
                            CollectionsUtils.CopyFrom(tiles[t].lastWalkStates, tempTileWalkStates);
                            CollectionsUtils.CopyFrom(tiles[t].lastSortedGeomHashes, tempSortedGeomHashes);
                            CollectionsUtils.CopyFrom(tiles[t].lastSortedWalkStates, tempSortedWalkStates);
                        }
                    }
                }
            }
        }

        public void AssembleAndStitch(
            Delaunator outDelaunator,
            List<Float2> outPoints,
            List<ConstraintEdge> outConstraintEdges,
            List<int> outTrianglesWalkability,
            List<bool> outEdgesWalkability,
            List<int> outTriangleWalkableRegionIds,
            out int outUnwalkableComponentsCount)
        {
            int totalTiles = tiles.Count;
            int totalBorderVertices = 0;
            int totalPointsEstimate = 0;
            int totalTrianglesEstimate = 0;
            int totalUnwalkableComponents = 0;
            int totalWalkableRegions = 0;
            int totalBorderEntriesEstimate = 0;

            tileTriangleBases.Resize(totalTiles);
            tileOriginalTriangleCounts.Resize(totalTiles);
            tileUnwalkableBases.Resize(totalTiles);
            tileWalkableBases.Resize(totalTiles);

            for (int t = 0; t < totalTiles; t++)
            {
                int ptsCount = tiles[t].points.Count;
                totalPointsEstimate += ptsCount;
                long fw = tiles[t].fixedWidth;
                long fh = tiles[t].fixedHeight;
                for (int v = 0; v < ptsCount; v++)
                {
                    long lx = tiles[t].fixedX[v];
                    long ly = tiles[t].fixedY[v];
                    if (lx == 0 || lx == fw || ly == 0 || ly == fh)
                    {
                        totalBorderVertices++;
                    }
                }

                tileTriangleBases[t] = totalTrianglesEstimate;
                int tileOrigTris = tiles[t].delaunator.trianglesLen / 3;
                tileOriginalTriangleCounts[t] = tileOrigTris;
                totalTrianglesEstimate += tileOrigTris;

                tileUnwalkableBases[t] = totalUnwalkableComponents;
                totalUnwalkableComponents += tiles[t].unwalkableComponentsCount;

                tileWalkableBases[t] = totalWalkableRegions;
                totalWalkableRegions += tiles[t].walkableRegionsCount;

                totalBorderEntriesEstimate +=
                    tiles[t].borderLeft.Count +
                    tiles[t].borderRight.Count +
                    tiles[t].borderBottom.Count +
                    tiles[t].borderTop.Count;
            }

            const int maxTableSize = 1 << 23;
            int borderTableSize = 64;
            int targetBorderTable = totalBorderVertices > (maxTableSize / 2) ? maxTableSize : (totalBorderVertices * 2 + 16);
            int tableSteps = 0;
            while (borderTableSize < targetBorderTable && borderTableSize < maxTableSize && tableSteps < 32)
            {
                borderTableSize = borderTableSize * 2;
                tableSteps++;
            }
            if (tableSteps >= 32)
            {
                Debug.Log("TiledFixedPointNavMeshBuilder border hash table step limit reached");
            }

            borderVertexHashTable.Resize(borderTableSize);
            for (int h = 0; h < borderTableSize; h++)
            {
                borderVertexHashTable[h] = -1;
            }

            outPoints.Clear();
            if (outPoints.Capacity < totalPointsEstimate)
            {
                outPoints.Capacity = totalPointsEstimate;
            }
            globalVertexFixedX.Clear();
            if (globalVertexFixedX.Capacity < totalPointsEstimate)
            {
                globalVertexFixedX.Capacity = totalPointsEstimate;
            }
            globalVertexFixedY.Clear();
            if (globalVertexFixedY.Capacity < totalPointsEstimate)
            {
                globalVertexFixedY.Capacity = totalPointsEstimate;
            }

            outDelaunator.triangles.Clear();
            if (outDelaunator.triangles.Capacity < totalTrianglesEstimate * 3 + 64)
            {
                outDelaunator.triangles.Capacity = totalTrianglesEstimate * 3 + 64;
            }
            outDelaunator.halfedges.Clear();
            if (outDelaunator.halfedges.Capacity < totalTrianglesEstimate * 3 + 64)
            {
                outDelaunator.halfedges.Capacity = totalTrianglesEstimate * 3 + 64;
            }
            outTrianglesWalkability.Clear();
            if (outTrianglesWalkability.Capacity < totalTrianglesEstimate + 32)
            {
                outTrianglesWalkability.Capacity = totalTrianglesEstimate + 32;
            }
            outTriangleWalkableRegionIds.Clear();
            if (outTriangleWalkableRegionIds.Capacity < totalTrianglesEstimate + 32)
            {
                outTriangleWalkableRegionIds.Capacity = totalTrianglesEstimate + 32;
            }
            outConstraintEdges.Clear();
            if (outConstraintEdges.Capacity < totalTrianglesEstimate * 2)
            {
                outConstraintEdges.Capacity = totalTrianglesEstimate * 2;
            }

            stitchBorderEntries.Clear();
            if (stitchBorderEntries.Capacity < totalBorderEntriesEstimate)
            {
                stitchBorderEntries.Capacity = totalBorderEntriesEstimate;
            }
            tileLeftEntryStarts.Resize(totalTiles);
            tileLeftEntryCounts.Resize(totalTiles);
            tileRightEntryStarts.Resize(totalTiles);
            tileRightEntryCounts.Resize(totalTiles);
            tileBottomEntryStarts.Resize(totalTiles);
            tileBottomEntryCounts.Resize(totalTiles);
            tileTopEntryStarts.Resize(totalTiles);
            tileTopEntryCounts.Resize(totalTiles);

            for (int t = 0; t < totalTiles; t++)
            {
                int ptsCount = tiles[t].points.Count;
                tileVertexMap.Resize(ptsCount);
                long ox = tiles[t].fixedOriginX;
                long oy = tiles[t].fixedOriginY;
                long fw = tiles[t].fixedWidth;
                long fh = tiles[t].fixedHeight;

                for (int v = 0; v < ptsCount; v++)
                {
                    long lx = tiles[t].fixedX[v];
                    long ly = tiles[t].fixedY[v];
                    long gfx = ox + lx;
                    long gfy = oy + ly;
                    if (lx > 0 && lx < fw && ly > 0 && ly < fh)
                    {
                        int newV = outPoints.Count;
                        globalVertexFixedX.Add(gfx);
                        globalVertexFixedY.Add(gfy);
                        float wx = (float)(originX + (double)gfx * inverseCoordinateScale);
                        float wy = (float)(originY + (double)gfy * inverseCoordinateScale);
                        outPoints.Add(new Float2(wx, wy));
                        tileVertexMap[v] = newV;
                    }
                    else
                    {
                        tileVertexMap[v] = FindOrInsertBorderVertex(gfx, gfy, outPoints);
                    }
                }

                int heBase = tileTriangleBases[t] * 3;
                int tileHeCount = tiles[t].delaunator.trianglesLen;
                for (int e = 0; e < tileHeCount; e++)
                {
                    outDelaunator.triangles.Add(tileVertexMap[tiles[t].delaunator.triangles[e]]);
                    int localOpp = tiles[t].delaunator.halfedges[e];
                    outDelaunator.halfedges.Add(localOpp >= 0 ? (heBase + localOpp) : -1);
                }

                int tileTriCount = tileHeCount / 3;
                int uBase = tileUnwalkableBases[t];
                int wBase = tileWalkableBases[t];
                for (int tri = 0; tri < tileTriCount; tri++)
                {
                    int localWalk = tiles[t].trianglesWalkability[tri];
                    outTrianglesWalkability.Add(localWalk >= 0 ? (uBase + localWalk) : -1);
                    int localReg = tiles[t].triangleWalkableRegionIds[tri];
                    outTriangleWalkableRegionIds.Add(localReg >= 0 ? (wBase + localReg) : -1);
                }

                int cEdgesCount = tiles[t].constraintEdges.Count;
                for (int ce = 0; ce < cEdgesCount; ce++)
                {
                    int lp = tiles[t].constraintEdges[ce].p;
                    int lq = tiles[t].constraintEdges[ce].q;
                    long lpx = tiles[t].fixedX[lp];
                    long lpy = tiles[t].fixedY[lp];
                    long lqx = tiles[t].fixedX[lq];
                    long lqy = tiles[t].fixedY[lq];

                    bool onSameTileBorder =
                        (lpx == 0 && lqx == 0) ||
                        (lpx == fw && lqx == fw) ||
                        (lpy == 0 && lqy == 0) ||
                        (lpy == fh && lqy == fh);
                    if (!onSameTileBorder)
                    {
                        outConstraintEdges.Add(new ConstraintEdge
                        {
                            p = tileVertexMap[lp],
                            q = tileVertexMap[lq]
                        });
                    }
                }

                int leftStart = stitchBorderEntries.Count;
                int leftCount = tiles[t].borderLeft.Count;
                tileLeftEntryStarts[t] = leftStart;
                tileLeftEntryCounts[t] = leftCount;
                for (int b = 0; b < leftCount; b++)
                {
                    NavMeshTileBorderEdge entry = tiles[t].borderLeft[b];
                    entry.halfedge += heBase;
                    stitchBorderEntries.Add(entry);
                }

                int rightStart = stitchBorderEntries.Count;
                int rightCount = tiles[t].borderRight.Count;
                tileRightEntryStarts[t] = rightStart;
                tileRightEntryCounts[t] = rightCount;
                for (int b = 0; b < rightCount; b++)
                {
                    NavMeshTileBorderEdge entry = tiles[t].borderRight[b];
                    entry.halfedge += heBase;
                    stitchBorderEntries.Add(entry);
                }

                int bottomStart = stitchBorderEntries.Count;
                int bottomCount = tiles[t].borderBottom.Count;
                tileBottomEntryStarts[t] = bottomStart;
                tileBottomEntryCounts[t] = bottomCount;
                for (int b = 0; b < bottomCount; b++)
                {
                    NavMeshTileBorderEdge entry = tiles[t].borderBottom[b];
                    entry.halfedge += heBase;
                    stitchBorderEntries.Add(entry);
                }

                int topStart = stitchBorderEntries.Count;
                int topCount = tiles[t].borderTop.Count;
                tileTopEntryStarts[t] = topStart;
                tileTopEntryCounts[t] = topCount;
                for (int b = 0; b < topCount; b++)
                {
                    NavMeshTileBorderEdge entry = tiles[t].borderTop[b];
                    entry.halfedge += heBase;
                    stitchBorderEntries.Add(entry);
                }
            }

            int initialHeCount = outDelaunator.triangles.Count;
            int initialTriCount = initialHeCount / 3;
            splitNextTriangle.Resize(initialTriCount);
            for (int tri = 0; tri < initialTriCount; tri++)
            {
                splitNextTriangle[tri] = -1;
            }
            stitchedBorderHeA.Clear();
            stitchedBorderHeB.Clear();

            outDelaunator.trianglesLen = initialHeCount;
            heToBorderEntry.Resize(initialHeCount);
            for (int e = 0; e < initialHeCount; e++)
            {
                heToBorderEntry[e] = -1;
            }

            int borderEntriesCount = stitchBorderEntries.Count;
            for (int b = 0; b < borderEntriesCount; b++)
            {
                heToBorderEntry[stitchBorderEntries[b].halfedge] = b;
            }

            for (int ty = 0; ty < tileRows; ty++)
            {
                for (int tx = 0; tx + 1 < tileCols; tx++)
                {
                    int ta = ty * tileCols + tx;
                    int tb = ta + 1;
                    StitchSharedBorder(
                        tileRightEntryStarts[ta],
                        tileRightEntryCounts[ta],
                        tileLeftEntryStarts[tb],
                        tileLeftEntryCounts[tb],
                        outDelaunator,
                        outConstraintEdges,
                        outTrianglesWalkability,
                        outTriangleWalkableRegionIds);
                }
            }

            for (int ty = 0; ty + 1 < tileRows; ty++)
            {
                for (int tx = 0; tx < tileCols; tx++)
                {
                    int ta = ty * tileCols + tx;
                    int tb = (ty + 1) * tileCols + tx;
                    StitchSharedBorder(
                        tileTopEntryStarts[ta],
                        tileTopEntryCounts[ta],
                        tileBottomEntryStarts[tb],
                        tileBottomEntryCounts[tb],
                        outDelaunator,
                        outConstraintEdges,
                        outTrianglesWalkability,
                        outTriangleWalkableRegionIds);
                }
            }

            for (int ty = 0; ty < tileRows; ty++)
            {
                int leftTile = ty * tileCols;
                int leftS = tileLeftEntryStarts[leftTile];
                int leftN = tileLeftEntryCounts[leftTile];
                for (int b = 0; b < leftN; b++)
                {
                    int he = stitchBorderEntries[leftS + b].halfedge;
                    outConstraintEdges.Add(new ConstraintEdge
                    {
                        p = outDelaunator.triangles[he],
                        q = outDelaunator.triangles[Delaunator.NextHalfedge(he)]
                    });
                }

                int rightTile = ty * tileCols + (tileCols - 1);
                int rightS = tileRightEntryStarts[rightTile];
                int rightN = tileRightEntryCounts[rightTile];
                for (int b = 0; b < rightN; b++)
                {
                    int he = stitchBorderEntries[rightS + b].halfedge;
                    outConstraintEdges.Add(new ConstraintEdge
                    {
                        p = outDelaunator.triangles[he],
                        q = outDelaunator.triangles[Delaunator.NextHalfedge(he)]
                    });
                }
            }

            for (int tx = 0; tx < tileCols; tx++)
            {
                int bottomTile = tx;
                int bottomS = tileBottomEntryStarts[bottomTile];
                int bottomN = tileBottomEntryCounts[bottomTile];
                for (int b = 0; b < bottomN; b++)
                {
                    int he = stitchBorderEntries[bottomS + b].halfedge;
                    outConstraintEdges.Add(new ConstraintEdge
                    {
                        p = outDelaunator.triangles[he],
                        q = outDelaunator.triangles[Delaunator.NextHalfedge(he)]
                    });
                }

                int topTile = (tileRows - 1) * tileCols + tx;
                int topS = tileTopEntryStarts[topTile];
                int topN = tileTopEntryCounts[topTile];
                for (int b = 0; b < topN; b++)
                {
                    int he = stitchBorderEntries[topS + b].halfedge;
                    outConstraintEdges.Add(new ConstraintEdge
                    {
                        p = outDelaunator.triangles[he],
                        q = outDelaunator.triangles[Delaunator.NextHalfedge(he)]
                    });
                }
            }

            ufUnwalkableParent.Resize(totalUnwalkableComponents);
            for (int i = 0; i < totalUnwalkableComponents; i++)
            {
                ufUnwalkableParent[i] = i;
            }

            ufWalkableParent.Resize(totalWalkableRegions);
            for (int i = 0; i < totalWalkableRegions; i++)
            {
                ufWalkableParent[i] = i;
            }

            int finalHeCount = outDelaunator.triangles.Count;
            outDelaunator.trianglesLen = finalHeCount;
            outEdgesWalkability.Resize(finalHeCount);

            for (int e = 0; e < finalHeCount; e++)
            {
                int opp = outDelaunator.halfedges[e];
                int ta = e / 3;
                int wa = outTrianglesWalkability[ta];

                if (opp >= 0)
                {
                    int tb = opp / 3;
                    int wb = outTrianglesWalkability[tb];
                    outEdgesWalkability[e] = !(wa >= 0 && wb >= 0);

                    if (e < opp)
                    {
                        if (wa >= 0 && wb >= 0)
                        {
                            UnionSets(ufUnwalkableParent, wa, wb);
                        }
                        else if (wa == -1 && wb == -1)
                        {
                            int ra = outTriangleWalkableRegionIds[ta];
                            int rb = outTriangleWalkableRegionIds[tb];
                            if (ra >= 0 && rb >= 0)
                            {
                                UnionSets(ufWalkableParent, ra, rb);
                            }
                        }
                    }
                }
                else
                {
                    outEdgesWalkability[e] = (wa == -1);
                }
            }

            unwalkableRemap.Resize(totalUnwalkableComponents);
            for (int i = 0; i < totalUnwalkableComponents; i++)
            {
                unwalkableRemap[i] = -1;
            }

            walkableRemap.Resize(totalWalkableRegions);
            for (int i = 0; i < totalWalkableRegions; i++)
            {
                walkableRemap[i] = -1;
            }

            int globalUnwalkableCount = 0;
            int globalWalkableCount = 0;
            int finalTriCount = finalHeCount / 3;

            for (int t = 0; t < finalTriCount; t++)
            {
                int wa = outTrianglesWalkability[t];
                if (wa >= 0)
                {
                    int root = FindRoot(ufUnwalkableParent, wa);
                    int mapped = unwalkableRemap[root];
                    if (mapped == -1)
                    {
                        mapped = globalUnwalkableCount;
                        unwalkableRemap[root] = mapped;
                        globalUnwalkableCount++;
                    }
                    outTrianglesWalkability[t] = mapped;
                }
                else
                {
                    int ra = outTriangleWalkableRegionIds[t];
                    if (ra >= 0)
                    {
                        int root = FindRoot(ufWalkableParent, ra);
                        int mapped = walkableRemap[root];
                        if (mapped == -1)
                        {
                            mapped = globalWalkableCount;
                            walkableRemap[root] = mapped;
                            globalWalkableCount++;
                        }
                        outTriangleWalkableRegionIds[t] = mapped;
                    }
                }
            }

            outUnwalkableComponentsCount = globalUnwalkableCount;

            int finalPointsCount = outPoints.Count;
            outDelaunator.coords.Resize(finalPointsCount * 2);
            for (int i = 0; i < finalPointsCount; i++)
            {
                outDelaunator.coords[2 * i] = (double)outPoints[i].x;
                outDelaunator.coords[2 * i + 1] = (double)outPoints[i].y;
            }
        }

        public void UpdateWalkabilityInPlace(
            Delaunator outDelaunator,
            List<int> outTrianglesWalkability,
            List<bool> outEdgesWalkability,
            List<int> outTriangleWalkableRegionIds,
            out int outUnwalkableComponentsCount)
        {
            int totalTiles = tiles.Count;
            int finalHeCount = outDelaunator.trianglesLen;
            int finalTriCount = finalHeCount / 3;
            if (totalTiles == 0 || finalTriCount == 0)
            {
                outUnwalkableComponentsCount = 0;
                return;
            }

            tileUnwalkableBases.Resize(totalTiles);
            tileWalkableBases.Resize(totalTiles);
            int totalUnwalkableComponents = 0;
            int totalWalkableRegions = 0;
            for (int t = 0; t < totalTiles; t++)
            {
                tileUnwalkableBases[t] = totalUnwalkableComponents;
                totalUnwalkableComponents += tiles[t].unwalkableComponentsCount;
                tileWalkableBases[t] = totalWalkableRegions;
                totalWalkableRegions += tiles[t].walkableRegionsCount;
            }

            int splitSize = splitNextTriangle.Count;
            int maxChainSteps = finalTriCount + 4;
            for (int t = 0; t < totalTiles; t++)
            {
                int triBase = tileTriangleBases[t];
                int origTris = tileOriginalTriangleCounts[t];
                int uBase = tileUnwalkableBases[t];
                int wBase = tileWalkableBases[t];

                for (int localTri = 0; localTri < origTris; localTri++)
                {
                    int localWalk = tiles[t].trianglesWalkability[localTri];
                    int localReg = tiles[t].triangleWalkableRegionIds[localTri];
                    int globalWalk = localWalk >= 0 ? (uBase + localWalk) : -1;
                    int globalReg = localReg >= 0 ? (wBase + localReg) : -1;

                    int cur = triBase + localTri;
                    int chainSteps = 0;
                    while (cur >= 0 && cur < finalTriCount && chainSteps < maxChainSteps)
                    {
                        outTrianglesWalkability[cur] = globalWalk;
                        outTriangleWalkableRegionIds[cur] = globalReg;
                        cur = cur < splitSize ? splitNextTriangle[cur] : -1;
                        chainSteps++;
                    }
                    if (chainSteps >= maxChainSteps)
                    {
                        Debug.Log("TiledFixedPointNavMeshBuilder UpdateWalkabilityInPlace split chain step limit reached");
                    }
                }
            }

            ufUnwalkableParent.Resize(totalUnwalkableComponents);
            for (int i = 0; i < totalUnwalkableComponents; i++)
            {
                ufUnwalkableParent[i] = i;
            }

            ufWalkableParent.Resize(totalWalkableRegions);
            for (int i = 0; i < totalWalkableRegions; i++)
            {
                ufWalkableParent[i] = i;
            }

            int seamCount = stitchedBorderHeA.Count;
            for (int s = 0; s < seamCount; s++)
            {
                int heA = stitchedBorderHeA[s];
                int heB = stitchedBorderHeB[s];
                int ta = heA / 3;
                int tb = heB / 3;
                int wa = outTrianglesWalkability[ta];
                int wb = outTrianglesWalkability[tb];

                if (wa >= 0 && wb >= 0)
                {
                    UnionSets(ufUnwalkableParent, wa, wb);
                }
                else if (wa == -1 && wb == -1)
                {
                    int ra = outTriangleWalkableRegionIds[ta];
                    int rb = outTriangleWalkableRegionIds[tb];
                    if (ra >= 0 && rb >= 0)
                    {
                        UnionSets(ufWalkableParent, ra, rb);
                    }
                }
            }

            unwalkableRemap.Resize(totalUnwalkableComponents);
            for (int i = 0; i < totalUnwalkableComponents; i++)
            {
                unwalkableRemap[i] = -1;
            }

            walkableRemap.Resize(totalWalkableRegions);
            for (int i = 0; i < totalWalkableRegions; i++)
            {
                walkableRemap[i] = -1;
            }

            int globalUnwalkableCount = 0;
            int globalWalkableCount = 0;

            for (int t = 0; t < finalTriCount; t++)
            {
                int wa = outTrianglesWalkability[t];
                if (wa >= 0)
                {
                    int root = FindRoot(ufUnwalkableParent, wa);
                    int mapped = unwalkableRemap[root];
                    if (mapped == -1)
                    {
                        mapped = globalUnwalkableCount;
                        unwalkableRemap[root] = mapped;
                        globalUnwalkableCount++;
                    }
                    outTrianglesWalkability[t] = mapped;
                }
                else
                {
                    int ra = outTriangleWalkableRegionIds[t];
                    if (ra >= 0)
                    {
                        int root = FindRoot(ufWalkableParent, ra);
                        int mapped = walkableRemap[root];
                        if (mapped == -1)
                        {
                            mapped = globalWalkableCount;
                            walkableRemap[root] = mapped;
                            globalWalkableCount++;
                        }
                        outTriangleWalkableRegionIds[t] = mapped;
                    }
                }
            }

            outUnwalkableComponentsCount = globalUnwalkableCount;

            outEdgesWalkability.Resize(finalHeCount);
            for (int e = 0; e < finalHeCount; e++)
            {
                int opp = outDelaunator.halfedges[e];
                int ta = e / 3;
                int wa = outTrianglesWalkability[ta];
                if (opp >= 0)
                {
                    int tb = opp / 3;
                    int wb = outTrianglesWalkability[tb];
                    outEdgesWalkability[e] = !(wa >= 0 && wb >= 0);
                }
                else
                {
                    outEdgesWalkability[e] = (wa == -1);
                }
            }
        }

        public int FindTriangleInTile(
            int tileIndex,
            Float2 position,
            List<float> triangleCoords,
            List<int> trianglesWalkability,
            bool filterWalkability,
            int requiredWalkability)
        {
            if (tileIndex < 0 || tileIndex >= tiles.Count)
            {
                return -1;
            }
            if (!tiles[tileIndex].hasBuilt || tiles[tileIndex].triangulationGridSearch.resolution <= 0)
            {
                return -1;
            }

            float overlapEps = 1.0e-3f;
            AABB tb = tiles[tileIndex].bounds;
            if (position.x + overlapEps < tb.minX ||
                position.x - overlapEps > tb.maxX ||
                position.y + overlapEps < tb.minY ||
                position.y - overlapEps > tb.maxY)
            {
                return -1;
            }

            int res = tiles[tileIndex].triangulationGridSearch.resolution;
            int ix = FixedPointGridNavMeshBuilder.ClampInt(
                tiles[tileIndex].triangulationGridSearch.GetGridIndexX(position),
                0,
                res - 1);
            int iy = FixedPointGridNavMeshBuilder.ClampInt(
                tiles[tileIndex].triangulationGridSearch.GetGridIndexY(position),
                0,
                res - 1);

            int cell = ix * res + iy;
            if (cell < 0 || cell >= tiles[tileIndex].triangulationGridSearch.trianglesStart.Count)
            {
                return -1;
            }

            int start = tiles[tileIndex].triangulationGridSearch.trianglesStart[cell];
            int count = tiles[tileIndex].triangulationGridSearch.trianglesCount[cell];
            int triBase = tileTriangleBases[tileIndex];
            int coordsCount = triangleCoords.Count;
            int walkCount = trianglesWalkability.Count;
            int splitSize = splitNextTriangle.Count;
            int maxChainSteps = walkCount + 4;

            for (int i = 0; i < count; i++)
            {
                int localTri = tiles[tileIndex].triangulationGridSearch.trianglesByCells[start + i];
                int cur = triBase + localTri;
                int chainSteps = 0;
                while (cur >= 0 && cur < walkCount && chainSteps < maxChainSteps)
                {
                    bool walkOk = true;
                    if (filterWalkability)
                    {
                        int w = trianglesWalkability[cur];
                        walkOk = requiredWalkability == -1 ? (w == -1) : (w >= 0);
                    }

                    if (walkOk)
                    {
                        int coordBase = cur * 6;
                        if (coordBase + 5 < coordsCount)
                        {
                            Float2 p0 = new Float2(triangleCoords[coordBase], triangleCoords[coordBase + 1]);
                            Float2 p1 = new Float2(triangleCoords[coordBase + 2], triangleCoords[coordBase + 3]);
                            Float2 p2 = new Float2(triangleCoords[coordBase + 4], triangleCoords[coordBase + 5]);
                            if (VectorUtils.PointInTriangle(position, p0, p1, p2))
                            {
                                return cur;
                            }
                        }
                    }

                    cur = cur < splitSize ? splitNextTriangle[cur] : -1;
                    chainSteps++;
                }
                if (chainSteps >= maxChainSteps)
                {
                    Debug.Log("TiledFixedPointNavMeshBuilder FindTriangleInTile split chain step limit reached");
                }
            }

            return -1;
        }

        public int FindTriangleForPoint(
            Float2 position,
            List<float> triangleCoords,
            List<int> trianglesWalkability)
        {
            if (!hasGrid || tiles.Count == 0 || tileCols <= 0 || tileRows <= 0)
            {
                return -1;
            }

            float tileWWorld = (float)(((double)boundsWidthFixed * inverseCoordinateScale) / (double)tileCols);
            float tileHWorld = (float)(((double)boundsHeightFixed * inverseCoordinateScale) / (double)tileRows);
            float invTileW = tileWWorld > 0.0f ? (1.0f / tileWWorld) : 0.0f;
            float invTileH = tileHWorld > 0.0f ? (1.0f / tileHWorld) : 0.0f;
            float overlapEps = 1.0e-3f;

            int txPrimary = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.x - cachedWorldBounds.minX) * invTileW),
                0,
                tileCols - 1);
            int tyPrimary = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.y - cachedWorldBounds.minY) * invTileH),
                0,
                tileRows - 1);

            int found = FindTriangleInTile(
                tyPrimary * tileCols + txPrimary,
                position,
                triangleCoords,
                trianglesWalkability,
                false,
                0);
            if (found != -1)
            {
                return found;
            }

            int tx0 = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.x - overlapEps - cachedWorldBounds.minX) * invTileW),
                0,
                tileCols - 1);
            int tx1 = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.x + overlapEps - cachedWorldBounds.minX) * invTileW),
                0,
                tileCols - 1);
            int ty0 = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.y - overlapEps - cachedWorldBounds.minY) * invTileH),
                0,
                tileRows - 1);
            int ty1 = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.y + overlapEps - cachedWorldBounds.minY) * invTileH),
                0,
                tileRows - 1);

            int stepsX0 = 0;
            int maxXSteps = tileCols + 4;
            while (tx0 > 0 && position.x - overlapEps < tileXWorld[tx0] && stepsX0 < maxXSteps)
            {
                tx0--;
                stepsX0++;
            }
            if (stepsX0 >= maxXSteps)
            {
                Debug.Log("TiledFixedPointNavMeshBuilder FindTriangleForPoint tx0 step limit reached");
            }

            int stepsX1 = 0;
            while (tx1 + 1 < tileCols && position.x + overlapEps > tileXWorld[tx1 + 1] && stepsX1 < maxXSteps)
            {
                tx1++;
                stepsX1++;
            }
            if (stepsX1 >= maxXSteps)
            {
                Debug.Log("TiledFixedPointNavMeshBuilder FindTriangleForPoint tx1 step limit reached");
            }

            int stepsY0 = 0;
            int maxYSteps = tileRows + 4;
            while (ty0 > 0 && position.y - overlapEps < tileYWorld[ty0] && stepsY0 < maxYSteps)
            {
                ty0--;
                stepsY0++;
            }
            if (stepsY0 >= maxYSteps)
            {
                Debug.Log("TiledFixedPointNavMeshBuilder FindTriangleForPoint ty0 step limit reached");
            }

            int stepsY1 = 0;
            while (ty1 + 1 < tileRows && position.y + overlapEps > tileYWorld[ty1 + 1] && stepsY1 < maxYSteps)
            {
                ty1++;
                stepsY1++;
            }
            if (stepsY1 >= maxYSteps)
            {
                Debug.Log("TiledFixedPointNavMeshBuilder FindTriangleForPoint ty1 step limit reached");
            }

            for (int ty = ty0; ty <= ty1; ty++)
            {
                for (int tx = tx0; tx <= tx1; tx++)
                {
                    if (!(tx == txPrimary && ty == tyPrimary))
                    {
                        found = FindTriangleInTile(
                            ty * tileCols + tx,
                            position,
                            triangleCoords,
                            trianglesWalkability,
                            false,
                            0);
                        if (found != -1)
                        {
                            return found;
                        }
                    }
                }
            }

            return -1;
        }

        public int FindWalkableTriangleForPoint(
            Float2 position,
            List<float> triangleCoords,
            List<int> trianglesWalkability)
        {
            if (!hasGrid || tiles.Count == 0 || tileCols <= 0 || tileRows <= 0)
            {
                return -1;
            }

            float tileWWorld = (float)(((double)boundsWidthFixed * inverseCoordinateScale) / (double)tileCols);
            float tileHWorld = (float)(((double)boundsHeightFixed * inverseCoordinateScale) / (double)tileRows);
            float invTileW = tileWWorld > 0.0f ? (1.0f / tileWWorld) : 0.0f;
            float invTileH = tileHWorld > 0.0f ? (1.0f / tileHWorld) : 0.0f;
            float overlapEps = 1.0e-3f;

            int txPrimary = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.x - cachedWorldBounds.minX) * invTileW),
                0,
                tileCols - 1);
            int tyPrimary = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.y - cachedWorldBounds.minY) * invTileH),
                0,
                tileRows - 1);

            int found = FindTriangleInTile(
                tyPrimary * tileCols + txPrimary,
                position,
                triangleCoords,
                trianglesWalkability,
                true,
                -1);
            if (found != -1)
            {
                return found;
            }

            int tx0 = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.x - overlapEps - cachedWorldBounds.minX) * invTileW),
                0,
                tileCols - 1);
            int tx1 = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.x + overlapEps - cachedWorldBounds.minX) * invTileW),
                0,
                tileCols - 1);
            int ty0 = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.y - overlapEps - cachedWorldBounds.minY) * invTileH),
                0,
                tileRows - 1);
            int ty1 = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.y + overlapEps - cachedWorldBounds.minY) * invTileH),
                0,
                tileRows - 1);

            int stepsX0 = 0;
            int maxXSteps = tileCols + 4;
            while (tx0 > 0 && position.x - overlapEps < tileXWorld[tx0] && stepsX0 < maxXSteps)
            {
                tx0--;
                stepsX0++;
            }
            if (stepsX0 >= maxXSteps)
            {
                Debug.Log("TiledFixedPointNavMeshBuilder FindWalkableTriangleForPoint tx0 step limit reached");
            }

            int stepsX1 = 0;
            while (tx1 + 1 < tileCols && position.x + overlapEps > tileXWorld[tx1 + 1] && stepsX1 < maxXSteps)
            {
                tx1++;
                stepsX1++;
            }
            if (stepsX1 >= maxXSteps)
            {
                Debug.Log("TiledFixedPointNavMeshBuilder FindWalkableTriangleForPoint tx1 step limit reached");
            }

            int stepsY0 = 0;
            int maxYSteps = tileRows + 4;
            while (ty0 > 0 && position.y - overlapEps < tileYWorld[ty0] && stepsY0 < maxYSteps)
            {
                ty0--;
                stepsY0++;
            }
            if (stepsY0 >= maxYSteps)
            {
                Debug.Log("TiledFixedPointNavMeshBuilder FindWalkableTriangleForPoint ty0 step limit reached");
            }

            int stepsY1 = 0;
            while (ty1 + 1 < tileRows && position.y + overlapEps > tileYWorld[ty1 + 1] && stepsY1 < maxYSteps)
            {
                ty1++;
                stepsY1++;
            }
            if (stepsY1 >= maxYSteps)
            {
                Debug.Log("TiledFixedPointNavMeshBuilder FindWalkableTriangleForPoint ty1 step limit reached");
            }

            for (int ty = ty0; ty <= ty1; ty++)
            {
                for (int tx = tx0; tx <= tx1; tx++)
                {
                    if (!(tx == txPrimary && ty == tyPrimary))
                    {
                        found = FindTriangleInTile(
                            ty * tileCols + tx,
                            position,
                            triangleCoords,
                            trianglesWalkability,
                            true,
                            -1);
                        if (found != -1)
                        {
                            return found;
                        }
                    }
                }
            }

            return -1;
        }

        public int FindUnwalkableTriangleForPoint(
            Float2 position,
            List<float> triangleCoords,
            List<int> trianglesWalkability)
        {
            if (!hasGrid || tiles.Count == 0 || tileCols <= 0 || tileRows <= 0)
            {
                return -1;
            }

            float tileWWorld = (float)(((double)boundsWidthFixed * inverseCoordinateScale) / (double)tileCols);
            float tileHWorld = (float)(((double)boundsHeightFixed * inverseCoordinateScale) / (double)tileRows);
            float invTileW = tileWWorld > 0.0f ? (1.0f / tileWWorld) : 0.0f;
            float invTileH = tileHWorld > 0.0f ? (1.0f / tileHWorld) : 0.0f;
            float overlapEps = 1.0e-3f;

            int txPrimary = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.x - cachedWorldBounds.minX) * invTileW),
                0,
                tileCols - 1);
            int tyPrimary = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.y - cachedWorldBounds.minY) * invTileH),
                0,
                tileRows - 1);

            int found = FindTriangleInTile(
                tyPrimary * tileCols + txPrimary,
                position,
                triangleCoords,
                trianglesWalkability,
                true,
                0);
            if (found != -1)
            {
                return found;
            }

            int tx0 = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.x - overlapEps - cachedWorldBounds.minX) * invTileW),
                0,
                tileCols - 1);
            int tx1 = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.x + overlapEps - cachedWorldBounds.minX) * invTileW),
                0,
                tileCols - 1);
            int ty0 = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.y - overlapEps - cachedWorldBounds.minY) * invTileH),
                0,
                tileRows - 1);
            int ty1 = FixedPointGridNavMeshBuilder.ClampInt(
                MathUtils.Floor((position.y + overlapEps - cachedWorldBounds.minY) * invTileH),
                0,
                tileRows - 1);

            int stepsX0 = 0;
            int maxXSteps = tileCols + 4;
            while (tx0 > 0 && position.x - overlapEps < tileXWorld[tx0] && stepsX0 < maxXSteps)
            {
                tx0--;
                stepsX0++;
            }
            if (stepsX0 >= maxXSteps)
            {
                Debug.Log("TiledFixedPointNavMeshBuilder FindUnwalkableTriangleForPoint tx0 step limit reached");
            }

            int stepsX1 = 0;
            while (tx1 + 1 < tileCols && position.x + overlapEps > tileXWorld[tx1 + 1] && stepsX1 < maxXSteps)
            {
                tx1++;
                stepsX1++;
            }
            if (stepsX1 >= maxXSteps)
            {
                Debug.Log("TiledFixedPointNavMeshBuilder FindUnwalkableTriangleForPoint tx1 step limit reached");
            }

            int stepsY0 = 0;
            int maxYSteps = tileRows + 4;
            while (ty0 > 0 && position.y - overlapEps < tileYWorld[ty0] && stepsY0 < maxYSteps)
            {
                ty0--;
                stepsY0++;
            }
            if (stepsY0 >= maxYSteps)
            {
                Debug.Log("TiledFixedPointNavMeshBuilder FindUnwalkableTriangleForPoint ty0 step limit reached");
            }

            int stepsY1 = 0;
            while (ty1 + 1 < tileRows && position.y + overlapEps > tileYWorld[ty1 + 1] && stepsY1 < maxYSteps)
            {
                ty1++;
                stepsY1++;
            }
            if (stepsY1 >= maxYSteps)
            {
                Debug.Log("TiledFixedPointNavMeshBuilder FindUnwalkableTriangleForPoint ty1 step limit reached");
            }

            for (int ty = ty0; ty <= ty1; ty++)
            {
                for (int tx = tx0; tx <= tx1; tx++)
                {
                    if (!(tx == txPrimary && ty == tyPrimary))
                    {
                        found = FindTriangleInTile(
                            ty * tileCols + tx,
                            position,
                            triangleCoords,
                            trianglesWalkability,
                            true,
                            0);
                        if (found != -1)
                        {
                            return found;
                        }
                    }
                }
            }

            return -1;
        }

        public int Build(
            List<Obstacle> obstacles,
            AABB bounds,
            int staticObstaclesCount,
            int staticObstaclesVersion,
            string reason,
            Delaunator outDelaunator,
            List<Float2> outPoints,
            List<ConstraintEdge> outConstraintEdges,
            List<int> outTrianglesWalkability,
            List<bool> outEdgesWalkability,
            List<int> outTriangleWalkableRegionIds,
            out int outUnwalkableComponentsCount)
        {
            bool gridChanged = EnsureTileGrid(bounds);
            if (!gridChanged)
            {
                lastReusedTilesCount = tiles.Count;
            }
            RebuildDirtyTiles(obstacles, bounds, staticObstaclesCount, staticObstaclesVersion, reason);
            if (!gridChanged &&
                lastDirtyTilesCount == 0 &&
                lastWalkabilityOnlyTilesCount == 0 &&
                outDelaunator.trianglesLen > 0)
            {
                outUnwalkableComponentsCount = 0;
                return 0;
            }
            if (!gridChanged &&
                lastDirtyTilesCount == 0 &&
                lastWalkabilityOnlyTilesCount > 0 &&
                outDelaunator.trianglesLen > 0)
            {
                UpdateWalkabilityInPlace(
                    outDelaunator,
                    outTrianglesWalkability,
                    outEdgesWalkability,
                    outTriangleWalkableRegionIds,
                    out outUnwalkableComponentsCount);
                return 1;
            }
            AssembleAndStitch(
                outDelaunator,
                outPoints,
                outConstraintEdges,
                outTrianglesWalkability,
                outEdgesWalkability,
                outTriangleWalkableRegionIds,
                out outUnwalkableComponentsCount);
            return 2;
        }

        public int UpdateWalkabilityOnly(
            List<Obstacle> obstacles,
            int staticObstaclesCount,
            int staticObstaclesVersion,
            string reason,
            Delaunator outDelaunator,
            List<Float2> outPoints,
            List<ConstraintEdge> outConstraintEdges,
            List<int> outTrianglesWalkability,
            List<bool> outEdgesWalkability,
            List<int> outTriangleWalkableRegionIds,
            out int outUnwalkableComponentsCount)
        {
            AABB bounds = cachedWorldBounds;
            bool gridChanged = EnsureTileGrid(bounds);
            if (!gridChanged)
            {
                lastReusedTilesCount = tiles.Count;
            }
            RebuildDirtyTiles(obstacles, bounds, staticObstaclesCount, staticObstaclesVersion, reason);
            if (!gridChanged &&
                lastDirtyTilesCount == 0 &&
                lastWalkabilityOnlyTilesCount == 0 &&
                outDelaunator.trianglesLen > 0)
            {
                outUnwalkableComponentsCount = 0;
                return 0;
            }
            if (!gridChanged &&
                lastDirtyTilesCount == 0 &&
                lastWalkabilityOnlyTilesCount > 0 &&
                outDelaunator.trianglesLen > 0)
            {
                UpdateWalkabilityInPlace(
                    outDelaunator,
                    outTrianglesWalkability,
                    outEdgesWalkability,
                    outTriangleWalkableRegionIds,
                    out outUnwalkableComponentsCount);
                return 1;
            }
            AssembleAndStitch(
                outDelaunator,
                outPoints,
                outConstraintEdges,
                outTrianglesWalkability,
                outEdgesWalkability,
                outTriangleWalkableRegionIds,
                out outUnwalkableComponentsCount);
            return 2;
        }
    }
}
