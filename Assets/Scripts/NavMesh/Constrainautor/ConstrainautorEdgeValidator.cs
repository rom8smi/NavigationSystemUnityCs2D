using System.Collections.Generic;

namespace Rts
{
    public static class ConstrainautorEdgeValidator
    {
        public static int EdgesConstrainedTest(string key, Delaunator delaunator, List<ConstraintEdge> constraintEdges)
        {
            int pointsCount = delaunator.coords.Count / 2;
            List<List<int>> pointsConnectionsMap = new List<List<int>>(pointsCount);
            for (int i = 0; i < pointsCount; i++)
            {
                pointsConnectionsMap.Add(new List<int>());
            }

            int trianglesCount = delaunator.triangles.Count;
            for (int e = 0; e < trianglesCount; e++)
            {
                int next = Delaunator.NextHalfedge(e);
                int p = delaunator.triangles[e];
                int q = delaunator.triangles[next];

                if (p >= 0 && q >= 0 && p < pointsCount && q < pointsCount)
                {
                    pointsConnectionsMap[p].Add(q);
                    pointsConnectionsMap[q].Add(p);
                }
            }

            int count1 = 0;
            int constraintEdgesCount = constraintEdges.Count;
            for (int i = 0; i < constraintEdgesCount; i++)
            {
                int p = constraintEdges[i].p;
                int q = constraintEdges[i].q;

                bool found = false;
                if (p >= 0 && p < pointsCount && q >= 0 && q < pointsCount)
                {
                    int pointConnectionsCount = pointsConnectionsMap[p].Count;
                    for (int j = 0; j < pointConnectionsCount; j++)
                    {
                        if (pointsConnectionsMap[p][j] == q)
                        {
                            found = true;
                            break;
                        }
                    }
                }

                if (!found)
                {
                    count1++;
                }
            }

            if (count1 > 0)
            {
                Debug.Log(key + " " + count1.ToString());
            }

            return count1;
        }
    }
}
