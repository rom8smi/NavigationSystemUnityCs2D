namespace Rts
{
    public struct DynamicGateState
    {
        public int obstacleIndex;
        public int visibleMeshIndex;
        public Float2 center;
        public Float3Data size;
        public float toggleInterval;
        public float timePassed;
        public bool isOpen;
    }
}
