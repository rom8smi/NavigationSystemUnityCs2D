using System.Collections.Generic;

namespace Rts
{
    public class Path
    {
        public List<Float2> waypoints;
        public bool success;
        public int lowestHCostNode;
    }
}
