using GenericCode;

namespace HeadlessSimulation
{
    public struct ManualAgentCircularSpawner
    {
        public Float2 center;
        public float radius;
        public int numberToSpawn;
        public bool setDestinationOppositeInCircle;
        public int agentType;
        public int seed;
    }
}
