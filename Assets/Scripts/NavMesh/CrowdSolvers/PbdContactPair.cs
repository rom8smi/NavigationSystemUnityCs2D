namespace Rts
{
    public struct PbdContactPair
    {
        public int agentA;
        public int agentB;
        public float radiiSum;
        public float invRadiiSum;
        public float radiiSumSqr;
        public byte flags;
    }
}
