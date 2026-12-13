namespace DelaunatorSharp
{
    public struct DelaunatorEdge
    {
        public int p;
        public int q;
        public int index;

        public DelaunatorEdge(int p_e, int p_p, int p_q)
        {
            index = p_e;
            p = p_p;
            q = p_q;
        }
    }
}
