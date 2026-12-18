using System.Collections.Generic;

namespace Rts
{
    public class NavMeshTile
    {
        public int tileX;
        public int tileY;
        public AABB bounds;
        public long fixedOriginX;
        public long fixedOriginY;
        public long fixedWidth;
        public long fixedHeight;
        public bool hasBuilt;
        public int lastStaticObstaclesCount;
        public int lastStaticObstaclesVersion;

        public List<ulong> lastGeomHashes;
        public List<byte> lastWalkStates;

        public FixedPointGridNavMeshBuilder builder;
        public Delaunator delaunator;
        public Constrainautor constrainautor;

        public List<Float2> points;
        public List<long> fixedX;
        public List<long> fixedY;
        public List<ConstraintEdge> constraintEdges;
        public int worldBoundCornersCount;

        public List<int> trianglesWalkability;
        public List<bool> edgesWalkability;
        public List<int> triangleWalkableRegionIds;
        public int unwalkableComponentsCount;
        public int walkableRegionsCount;

        public List<NavMeshTileBorderEdge> borderLeft;
        public List<NavMeshTileBorderEdge> borderRight;
        public List<NavMeshTileBorderEdge> borderBottom;
        public List<NavMeshTileBorderEdge> borderTop;

        public int worldTileX;
        public int worldTileY;
        public List<ulong> lastSortedGeomHashes;
        public List<byte> lastSortedWalkStates;
        public TriangulationGridSearch triangulationGridSearch;

        public bool isInsertedInSlots;
        public List<int> globalVertexIds;
        public List<int> globalTriangleIds;
        public List<int> extraSplitTriangleIds;
        public List<int> extraSplitLocalWalk;
        public List<int> extraSplitLocalReg;
        public List<int> mappedUnwalkableIds;
        public List<int> mappedWalkableIds;

        public NavMeshTile()
        {
            tileX = 0;
            tileY = 0;
            bounds = new AABB
            {
                minX = 0.0f,
                maxX = 0.0f,
                minY = 0.0f,
                maxY = 0.0f
            };
            fixedOriginX = 0;
            fixedOriginY = 0;
            fixedWidth = 1;
            fixedHeight = 1;
            hasBuilt = false;
            lastStaticObstaclesCount = -1;
            lastStaticObstaclesVersion = -1;

            lastGeomHashes = new List<ulong>();
            lastWalkStates = new List<byte>();

            builder = new FixedPointGridNavMeshBuilder();
            delaunator = new Delaunator();
            constrainautor = new Constrainautor();

            points = new List<Float2>();
            fixedX = new List<long>();
            fixedY = new List<long>();
            constraintEdges = new List<ConstraintEdge>();
            worldBoundCornersCount = 0;

            trianglesWalkability = new List<int>();
            edgesWalkability = new List<bool>();
            triangleWalkableRegionIds = new List<int>();
            unwalkableComponentsCount = 0;
            walkableRegionsCount = 0;

            borderLeft = new List<NavMeshTileBorderEdge>();
            borderRight = new List<NavMeshTileBorderEdge>();
            borderBottom = new List<NavMeshTileBorderEdge>();
            borderTop = new List<NavMeshTileBorderEdge>();

            worldTileX = 0;
            worldTileY = 0;
            lastSortedGeomHashes = new List<ulong>();
            lastSortedWalkStates = new List<byte>();
            triangulationGridSearch = new TriangulationGridSearch();

            isInsertedInSlots = false;
            globalVertexIds = new List<int>();
            globalTriangleIds = new List<int>();
            extraSplitTriangleIds = new List<int>();
            extraSplitLocalWalk = new List<int>();
            extraSplitLocalReg = new List<int>();
            mappedUnwalkableIds = new List<int>();
            mappedWalkableIds = new List<int>();
        }
    }
}
