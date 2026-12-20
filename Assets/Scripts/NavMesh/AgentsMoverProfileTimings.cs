namespace Rts
{
    public struct AgentsMoverProfileTimings
    {
        public float repathMs;
        public float calculatePathVelocitiesMs;
        public float findNeighboursMs;
        public float calculateVelocitiesFromNeighboursMs;

        public void Clear()
        {
            repathMs = 0.0f;
            calculatePathVelocitiesMs = 0.0f;
            findNeighboursMs = 0.0f;
            calculateVelocitiesFromNeighboursMs = 0.0f;
        }
    }
}
