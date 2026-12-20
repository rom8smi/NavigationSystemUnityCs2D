using System.Collections.Generic;

namespace Rts
{
    // Ported and based on https://github.com/kninnug/Constrainautor
    public class Constrainautor
    {
        private List<int> vertMap;
        List<int> dirtyEdges;
        List<bool> dirtyEdgeQueued;
        int inCircleComparisonMismatchCount;
        int inCircleComparisonLoggedCount;
        private BoolSet flips;
        public BoolSet consd;
        private int loopMax;
        bool debugInCircleToleranceErrors;

        public Constrainautor()
        {
            vertMap = new List<int>();
            dirtyEdges = new List<int>();
            dirtyEdgeQueued = new List<bool>();
            flips = new BoolSet();
            consd = new BoolSet();
            debugInCircleToleranceErrors = false;
        }

        public void Create(Delaunator del, List<ConstraintEdge> edges)
        {
            Create(del, edges, "");
        }

        public void Create(Delaunator del, List<ConstraintEdge> edges, string reason)
        {
            int coordsCount = del.coords.Count;
            int numPoints = coordsCount / 2;
            int numEdges = del.triangles.Count;
            loopMax = coordsCount * 3;

            // Map every vertex id to the right-most edge that points to that vertex
            vertMap.Resize(numPoints);
            for (int i = 0; i < numPoints; i++)
            {
                vertMap[i] = -1;
            }

            // Keep track of edges flipped while constraining
            flips.Create(numEdges);
            // Keep track of constrained edges
            consd.Create(numEdges);
            dirtyEdges.Clear();
            dirtyEdgeQueued.Resize(numEdges);
            inCircleComparisonMismatchCount = 0;
            inCircleComparisonLoggedCount = 0;
            for (int i = 0; i < numEdges; i++)
            {
                dirtyEdgeQueued[i] = false;
            }

            for (int e = 0; e < numEdges; e++)
            {
                int v = del.triangles[e];
                if (vertMap[v] == -1)
                {
                    UpdateVert(e, del);
                }
            }

            ConstrainAll(edges, del, reason);
        }

        public void ClearTemporaryLists()
        {
            if (inCircleComparisonMismatchCount > 0)
            {
                Debug.Log("Constrainautor InCircle comparison mismatches " + inCircleComparisonMismatchCount.ToString());
            }

            vertMap.Clear();
            dirtyEdges.Clear();
            dirtyEdgeQueued.Clear();
            flips.Clear();
            consd.Clear();
        }

        public void ClearTemporaryListsKeepConstrainedEdges()
        {
            if (inCircleComparisonMismatchCount > 0)
            {
                Debug.Log("Constrainautor InCircle comparison mismatches " + inCircleComparisonMismatchCount.ToString());
            }

            vertMap.Clear();
            dirtyEdges.Clear();
            dirtyEdgeQueued.Clear();
            flips.Clear();
        }

        public void ConstrainOne(int segP1, int segP2, Delaunator del)
        {
            ConstrainOne(segP1, segP2, del, "");
        }

        public void ConstrainOne(int segP1, int segP2, Delaunator del, string reason)
        {
            int start = vertMap[segP1];
            int edg = start;

            int iLoop = 0;
            // Loop over edges touching segP1
            do
            {
                iLoop++;
                if (iLoop > loopMax)
                {
                    Debug.Log("Constrainautor 1 loopMax " + loopMax.ToString());
                    return;
                }
                if (edg == -1)
                {
                    return;
                }

                int p4 = del.triangles[edg];
                int nxt = NextEdge(edg);

                // Already constrained in reverse order
                if (p4 == segP2)
                {
                    Protect(edg, del);
                    return;
                }

                int opp = PrevEdge(edg);
                int p3 = del.triangles[opp];

                // Already constrained
                if (p3 == segP2)
                {
                    Protect(nxt, del);
                    return;
                }

                // Edge opposite segP1 intersects constraint
                if (IntersectSegments(segP1, segP2, p3, p4, del))
                {
                    edg = opp;
                    break;
                }

                int adj = del.halfedges[nxt];
                edg = adj;
            } while (edg != -1 && edg != start);

            int conEdge = edg;
            int rescan = -1;
            iLoop = 0;

            while (edg != -1)
            {
                iLoop++;
                if (iLoop > loopMax)
                {
                    Debug.Log("Constrainautor 2 loopMax " + loopMax.ToString());
                    return;
                }

                Debug.IndexAssert(edg, del.halfedges.Count, "bbb6");
                if (edg < 0)
                {
                    return;
                }

                int adj = del.halfedges[edg];
                Debug.IndexAssert(adj, del.triangles.Count, "bbb7 " + reason);

                if (adj < 0)
                {
                    return;
                }

                int bot = PrevEdge(edg);
                int top = PrevEdge(adj);
                int rgt = NextEdge(adj);

                Debug.IndexAssert(edg, del.triangles.Count, "bbb8");
                Debug.IndexAssert(bot, del.triangles.Count, "bbb9");

                if (bot < 0)
                {
                    return;
                }

                Debug.IndexAssert(top, del.triangles.Count, "bbb10");

                if (top < 0)
                {
                    return;
                }

                bool convex = IntersectSegments(
                    del.triangles[edg],
                    del.triangles[adj],
                    del.triangles[bot],
                    del.triangles[top],
                    del
                );

                if (!convex)
                {
                    if (rescan == -1)
                    {
                        rescan = edg;
                    }

                    if (del.triangles[top] == segP2)
                    {
                        if (edg == rescan)
                        {
                            return;
                        }
                        edg = rescan;
                        rescan = -1;
                    }
                    else
                    {
                        if (IntersectSegments(segP1, segP2, del.triangles[top], del.triangles[adj], del))
                        {
                            edg = top;
                        }
                        else if (IntersectSegments(segP1, segP2, del.triangles[rgt], del.triangles[top], del))
                        {
                            edg = rgt;
                        }
                        else if (rescan == edg)
                        {
                            // Debug.Log("Infinite loop: no further intersect after non-convex");
                            return;
                        }
                    }
                }
                else
                {
                    FlipDiagonal(edg, del);

                    if (IntersectSegments(segP1, segP2, del.triangles[bot], del.triangles[top], del))
                    {
                        if (rescan == -1)
                        {
                            rescan = bot;
                        }
                        if (rescan == bot)
                        {
                            // Debug.Log("Infinite loop: flipped diagonal still intersects");
                            return;
                        }
                    }

                    if (del.triangles[top] == segP2)
                    {
                        conEdge = top;
                        edg = rescan;
                        rescan = -1;
                    }
                    else if (IntersectSegments(segP1, segP2, del.triangles[rgt], del.triangles[top], del))
                    {
                        edg = rgt;
                    }
                }
            }

            int halfedgesCount = del.halfedges.Count;
            if (conEdge <= -1 || conEdge >= halfedgesCount)
            {
                return;
            }

            Protect(conEdge, del);

            Delaunify(false, del);
        }

        public void ConstrainAll(List<ConstraintEdge> edges, Delaunator del)
        {
            ConstrainAll(edges, del, "");
        }

        public void ConstrainAll(List<ConstraintEdge> edges, Delaunator del, string reason)
        {
            int edgesCount = edges.Count;
            for (int i = 0; i < edgesCount; i++)
            {
                ConstrainOne(edges[i].p, edges[i].q, del, reason);
            }
        }

        public void Delaunify(bool deep, Delaunator del)
        {
            int flipped;
            int iLoop = 0;

            do
            {
                iLoop++;
                if (iLoop > loopMax)
                {
                    Debug.Log("Constrainautor 3 loopMax " + loopMax.ToString());
                    return;
                }

                flipped = 0;
                int dirtyEdgeLoopMax = del.halfedges.Count * 4;
                int edgeChecks = 0;
                while (dirtyEdges.Count > 0)
                {
                    edgeChecks++;
                    if (edgeChecks > dirtyEdgeLoopMax)
                    {
                        Debug.Log("Constrainautor dirty edge loopMax " + dirtyEdgeLoopMax.ToString());
                        dirtyEdges.Clear();
                        int dirtyEdgeQueuedCount = dirtyEdgeQueued.Count;
                        for (int i = 0; i < dirtyEdgeQueuedCount; i++)
                        {
                            dirtyEdgeQueued[i] = false;
                        }
                        return;
                    }

                    int dirtyEdgeIndex = dirtyEdges.Count - 1;
                    int edg = dirtyEdges[dirtyEdgeIndex];
                    dirtyEdges.RemoveAt(dirtyEdgeIndex);
                    dirtyEdgeQueued[edg] = false;

                    if (!consd.Has(edg))
                    {
                        flips.Remove(edg);
                        Debug.IndexAssert(edg, del.halfedges.Count, "bbb19");
                        int adj = del.halfedges[edg];
                        if (adj != -1)
                        {
                            flips.Remove(adj);
                            if (!IsDelaunay(edg, del))
                            {
                                FlipDiagonal(edg, del);
                                flipped++;
                            }
                        }
                    }
                }
            } while (deep && flipped > 0 && dirtyEdges.Count > 0);
        }

        private void EnqueueDirtyEdge(int edg, Delaunator del)
        {
            if (edg < 0 || edg >= del.halfedges.Count || dirtyEdgeQueued[edg])
            {
                return;
            }

            dirtyEdgeQueued[edg] = true;
            dirtyEdges.Add(edg);
        }

        private int Protect(int edg, Delaunator del)
        {
            int adj = del.halfedges[edg];
            flips.Remove(edg);
            consd.Add(edg);

            if (adj != -1)
            {
                flips.Remove(adj);
                consd.Add(adj);
                return adj;
            }

            return -edg;
        }

        private bool MarkFlip(int edg, Delaunator del)
        {
            if (consd.Has(edg))
            {
                return false;
            }

            int adj = del.halfedges[edg];
            if (adj != -1)
            {
                flips.Add(edg);
                flips.Add(adj);
            }
            return true;
        }

        private void FlipDiagonal(int edg, Delaunator del)
        {
            int adj = del.halfedges[edg];
            int bot = PrevEdge(edg);
            int lft = NextEdge(edg);
            int top = PrevEdge(adj);
            int rgt = NextEdge(adj);
            int adjBot = del.halfedges[bot];
            int adjTop = del.halfedges[top];

            if (consd.Has(edg))
            {
                // Debug.Log("Trying to flip a constrained edge");
                return;
            }

            // Move edg to top
            del.triangles[edg] = del.triangles[top];
            del.halfedges[edg] = adjTop;
            if (!flips.Set(edg, flips.Has(top)))
            {
                consd.Set(edg, consd.Has(top));
            }
            if (adjTop != -1)
            {
                del.halfedges[adjTop] = edg;
            }
            del.halfedges[bot] = top;

            // Move adj to bot
            del.triangles[adj] = del.triangles[bot];
            del.halfedges[adj] = adjBot;
            if (!flips.Set(adj, flips.Has(bot)))
            {
                consd.Set(adj, consd.Has(bot));
            }
            if (adjBot != -1)
            {
                del.halfedges[adjBot] = adj;
            }
            del.halfedges[top] = bot;

            MarkFlip(edg, del);
            MarkFlip(lft, del);
            MarkFlip(adj, del);
            MarkFlip(rgt, del);

            flips.Add(bot);
            consd.Remove(bot);
            flips.Add(top);
            consd.Remove(top);

            EnqueueDirtyEdge(bot, del);
            EnqueueDirtyEdge(top, del);
            EnqueueDirtyEdge(lft, del);
            EnqueueDirtyEdge(rgt, del);
            EnqueueDirtyEdge(adjTop, del);
            EnqueueDirtyEdge(adjBot, del);

            UpdateVert(edg, del);
            UpdateVert(lft, del);
            UpdateVert(adj, del);
            UpdateVert(rgt, del);
        }

        private bool IsDelaunay(int edg, Delaunator del)
        {
            int adj = del.halfedges[edg];

            if (adj == -1)
            {
                return true;
            }

            int p1 = del.triangles[PrevEdge(edg)];
            int p2 = del.triangles[edg];
            int p3 = del.triangles[NextEdge(edg)];
            int px = del.triangles[PrevEdge(adj)];

            return !InCircle(p1, p2, p3, px, del);
        }

        private int UpdateVert(int start, Delaunator del)
        {
            int v = del.triangles[start];
            int inc = PrevEdge(start);
            int adj = del.halfedges[inc];
            int maxSteps = del.halfedges.Count + 1;
            int steps = 0;

            while (adj != -1 && adj != start)
            {
                if (steps >= maxSteps)
                {
                    Debug.Log("Constrainautor UpdateVert loop limit reached");
                    break;
                }
                steps++;
                inc = PrevEdge(adj);
                adj = del.halfedges[inc];
            }

            vertMap[v] = inc;
            return inc;
        }

        // Geometric predicates
        private bool IntersectSegments(int p1, int p2, int p3, int p4, Delaunator del)
        {
            if (p1 == p3 || p1 == p4 || p2 == p3 || p2 == p4)
            {
                return false;
            }

            return IntersectSegments(
                del.coords[p1 * 2], del.coords[p1 * 2 + 1],
                del.coords[p2 * 2], del.coords[p2 * 2 + 1],
                del.coords[p3 * 2], del.coords[p3 * 2 + 1],
                del.coords[p4 * 2], del.coords[p4 * 2 + 1]
            );
        }

        private bool InCircle(int p1, int p2, int p3, int px, Delaunator del)
        {
            double ax = del.coords[p1 * 2];
            double ay = del.coords[p1 * 2 + 1];
            double bx = del.coords[p2 * 2];
            double by = del.coords[p2 * 2 + 1];
            double cx = del.coords[p3 * 2];
            double cy = del.coords[p3 * 2 + 1];
            double dx = del.coords[px * 2];
            double dy = del.coords[px * 2 + 1];

            double scale = MathUtils.Abs(ax - dx);
            scale = MathUtils.Max(scale, MathUtils.Abs(ay - dy));
            scale = MathUtils.Max(scale, MathUtils.Abs(bx - dx));
            scale = MathUtils.Max(scale, MathUtils.Abs(by - dy));
            scale = MathUtils.Max(scale, MathUtils.Abs(cx - dx));
            scale = MathUtils.Max(scale, MathUtils.Abs(cy - dy));

            double determinant = InCircle(ax, ay, bx, by, cx, cy, dx, dy);
            double tolerance = 64.0 * MathUtils.DOUBLE_EPSILON * scale * scale * scale * scale;
            bool result = determinant < -tolerance;

            if (debugInCircleToleranceErrors)
            {
                bool resultWithoutTolerance = determinant < 0.0f;
                if (resultWithoutTolerance != result)
                {
                    inCircleComparisonMismatchCount++;
                    if (inCircleComparisonLoggedCount < 32)
                    {
                        Debug.Log(
                            "Constrainautor InCircle mismatch without tolerance " + resultWithoutTolerance.ToString() +
                            " new " + result.ToString() +
                            " points " + p1.ToString() + " " + p2.ToString() + " " + p3.ToString() + " " + px.ToString() +
                            " determinant " + determinant.ToString() +
                            " tolerance " + tolerance.ToString() +
                            " scale " + scale.ToString());
                        inCircleComparisonLoggedCount++;
                    }
                }
            }

            return result;
        }

        private int NextEdge(int e)
        {
            return (e % 3 == 2) ? e - 2 : e + 1;
        }

        private int PrevEdge(int e)
        {
            return (e % 3 == 0) ? e + 2 : e - 1;
        }

        public double Orient2D(double ax, double ay, double bx, double by, double cx, double cy)
        {
            double acx = ax - cx;
            double bcx = bx - cx;
            double acy = ay - cy;
            double bcy = by - cy;
            return acx * bcy - acy * bcx;
        }

        public double InCircle(double ax, double ay, double bx, double by, double cx, double cy, double dx, double dy)
        {
            double adx = ax - dx;
            double ady = ay - dy;
            double bdx = bx - dx;
            double bdy = by - dy;
            double cdx = cx - dx;
            double cdy = cy - dy;

            double abdet = adx * bdy - bdx * ady;
            double bcdet = bdx * cdy - cdx * bdy;
            double cadet = cdx * ady - adx * cdy;
            double alift = adx * adx + ady * ady;
            double blift = bdx * bdx + bdy * bdy;
            double clift = cdx * cdx + cdy * cdy;

            return alift * bcdet + blift * cadet + clift * abdet;
        }

        public bool IntersectSegments(double p1x, double p1y, double p2x, double p2y, double p3x, double p3y, double p4x, double p4y)
        {
            double x0 = Orient2D(p1x, p1y, p3x, p3y, p4x, p4y);
            double y0 = Orient2D(p2x, p2y, p3x, p3y, p4x, p4y);

            if ((x0 > 0 && y0 > 0) || (x0 < 0 && y0 < 0))
            {
                return false;
            }

            double x1 = Orient2D(p3x, p3y, p1x, p1y, p2x, p2y);
            double y1 = Orient2D(p4x, p4y, p1x, p1y, p2x, p2y);

            if ((x1 > 0 && y1 > 0) || (x1 < 0 && y1 < 0))
                return false;

            double epsilon = 0.00000001;
            // Check for degenerate collinear case
            // if (x0 == 0 && y0 == 0 && x1 == 0 && y1 == 0)
            if (x0 < epsilon && x0 > -epsilon &&
                y0 < epsilon && y0 > -epsilon &&
                x1 < epsilon && x1 > -epsilon &&
                y1 < epsilon && y1 > -epsilon)
            {
                return !(MathUtils.Max(p3x, p4x) < MathUtils.Min(p1x, p2x) ||
                        MathUtils.Max(p1x, p2x) < MathUtils.Min(p3x, p4x) ||
                        MathUtils.Max(p3y, p4y) < MathUtils.Min(p1y, p2y) ||
                        MathUtils.Max(p1y, p2y) < MathUtils.Min(p3y, p4y));
            }

            return true;
        }
    }
}
