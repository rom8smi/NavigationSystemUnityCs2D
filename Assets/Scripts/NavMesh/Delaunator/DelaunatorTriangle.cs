namespace DelaunatorSharp
{
    public struct DelaunatorTriangle
    {
        public int index;
        public int p0;
        public int p1;
        public int p2;

        public DelaunatorTriangle(int p_t, int p_p0, int p_p1, int p_p2)
        {
            index = p_t;
            p0 = p_p0;
            p1 = p_p1;
            p2 = p_p2;
        }
    }
}
