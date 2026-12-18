using System.Collections.Generic;

namespace Rts
{
    public class NavMeshTileSeam
    {
        public int tileA;
        public int tileB;
        public bool isVertical;
        public List<int> heA;
        public List<int> heB;

        public NavMeshTileSeam()
        {
            tileA = -1;
            tileB = -1;
            isVertical = false;
            heA = new List<int>();
            heB = new List<int>();
        }
    }
}
