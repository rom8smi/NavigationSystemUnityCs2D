namespace Rts
{
    public class CorrectnessStepSnapshot
    {
        public int dynamicAgents;
        public float overlapAgentFraction;
        public float severeOverlapAgentFraction;
        public float meanPenetrationRatio;
        public float meanClosingSpeedRatio;
        public float shakingFraction;
        public float frozenFraction;
        public float arrivalFraction;
        public int unwalkableAgents;

        public CorrectnessStepSnapshot()
        {
            dynamicAgents = 0;
            overlapAgentFraction = 0.0f;
            severeOverlapAgentFraction = 0.0f;
            meanPenetrationRatio = 0.0f;
            meanClosingSpeedRatio = 0.0f;
            shakingFraction = 0.0f;
            frozenFraction = 0.0f;
            arrivalFraction = 0.0f;
            unwalkableAgents = 0;
        }
    }
}
