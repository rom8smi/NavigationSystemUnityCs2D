namespace Rts
{
    public struct DynamicAgentSpawnerDefinition
    {
        public Float3Data color;
        public int agentType;
        public float speed;
        public int numberToSpawn;
        public ulong seed;
        public AABB spawnBounds;
        public bool useSpawnGridCells;
        public int spawnGridCols;
        public int spawnGridRows;
        public float spawnCellWallHalfThickness;
        public bool requireWalkableSpawn;
        public AABB destinationBounds;
        public bool useRemovalZone;
        public AABB removalZoneBounds;
        public float removalArrivalDistance;
        public float removeProbability;
        public float waitMinSeconds;
        public float waitMaxSeconds;
        public float respawnDelayMinSeconds;
        public float respawnDelayMaxSeconds;
    }
}
