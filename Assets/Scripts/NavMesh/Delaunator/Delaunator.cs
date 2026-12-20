using System;
using System.Collections.Generic;

namespace Rts
{
    // Based on https://github.com/nol1fe/delaunator-sharp
    public class Delaunator
    {
        double EPSILON;
        List<int> EDGE_STACK;

        /// <summary>
        /// One value per half-edge, containing the point index of where a given half edge starts.
        /// </summary>
        public List<int> triangles;

        /// <summary>
        /// One value per half-edge, containing the opposite half-edge in the adjacent triangle, or -1 if there is no adjacent triangle
        /// </summary>
        public List<int> halfedges;

        /// <summary>
        /// A list of point indices that traverses the hull of the points.
        /// </summary>
        // public int[] Hull;

        int hashSize;

        List<int> hullPrev;
        List<int> hullNext;
        List<int> hullTri;
        List<int> hullHash;

        List<int> ids;
        List<double> dists;

        double cxFinal;
        double cyFinal;

        public int trianglesLen;
        public List<double> coords;
        int hullStart;
        int hullSize;

        public Delaunator()
        {
            EPSILON = MathUtils.Pow(2.0f, -52.0f);
            EDGE_STACK = new List<int>();
            EDGE_STACK.Resize(512);

            triangles = new List<int>();
            halfedges = new List<int>();

            coords = new List<double>();

            hullPrev = new List<int>();
            hullNext = new List<int>();
            hullTri = new List<int>();
            hullHash = new List<int>();

            ids = new List<int>();
            dists = new List<double>();
        }

        public void ShiftOrigin(Float2 delta)
        {
            if (delta.x == 0.0f && delta.y == 0.0f)
            {
                return;
            }
            double dx = (double)delta.x;
            double dy = (double)delta.y;
            int coordsCount = coords.Count;
            for (int i = 0; i + 1 < coordsCount; i += 2)
            {
                coords[i] += dx;
                coords[i + 1] += dy;
            }
            cxFinal += dx;
            cyFinal += dy;
        }

        public void Create(List<Float2> p_points)
        {
            int n = p_points.Count;

            if (n < 3)
            {
                Rts.Debug.Log("Need at least 3 points");
                return;
            }

            coords.Resize(n * 2);

            for (int i = 0; i < n; i++)
            {
                Float2 p = p_points[i];
                coords[2 * i] = p.x;
                coords[2 * i + 1] = p.y;
            }

            int maxTriangles = 2 * n - 5;

            int trianglesHalfedgesCount = maxTriangles * 3;

            triangles.Resize(trianglesHalfedgesCount);
            halfedges.Resize(trianglesHalfedgesCount);

            for (int i = 0; i < trianglesHalfedgesCount; i++)
            {
                halfedges[i] = -1;
            }

            hashSize = MathUtils.Ceil(MathUtils.Sqrt((double)n));

            hullPrev.Resize(n);
            hullNext.Resize(n);
            hullTri.Resize(n);
            hullHash.Resize(hashSize);

            for (int i = 0; i < n; i++)
            {
                hullPrev[i] = 0;
                hullNext[i] = 0;
                hullTri[i] = 0;
            }

            for (int i = 0; i < hashSize; i++)
            {
                hullHash[i] = 0;
            }

            ids.Resize(n);

            double minX = MathUtils.DOUBLE_MAX_VALUE;
            double minY = MathUtils.DOUBLE_MAX_VALUE;
            double maxX = -MathUtils.DOUBLE_MAX_VALUE;
            double maxY = -MathUtils.DOUBLE_MAX_VALUE;

            for (int i = 0; i < n; i++)
            {
                double x = coords[2 * i];
                double y = coords[2 * i + 1];
                if (x < minX) minX = x;
                if (y < minY) minY = y;
                if (x > maxX) maxX = x;
                if (y > maxY) maxY = y;
                ids[i] = i;
            }

            double cx = (minX + maxX) / 2;
            double cy = (minY + maxY) / 2;

            double minDist = MathUtils.DOUBLE_MAX_VALUE;
            int i0 = 0;
            int i1 = 0;
            int i2 = 0;

            // pick a seed point close to the center
            for (int i = 0; i < n; i++)
            {
                double d = Dist(cx, cy, coords[2 * i], coords[2 * i + 1]);
                if (d < minDist)
                {
                    i0 = i;
                    minDist = d;
                }
            }
            double i0x = coords[2 * i0];
            double i0y = coords[2 * i0 + 1];

            minDist = MathUtils.DOUBLE_MAX_VALUE;

            // find the point closest to the seed
            for (int i = 0; i < n; i++)
            {
                if (i != i0)
                {
                    double d = Dist(i0x, i0y, coords[2 * i], coords[2 * i + 1]);
                    if (d < minDist && d > 0)
                    {
                        i1 = i;
                        minDist = d;
                    }
                }
            }

            double i1x = coords[2 * i1];
            double i1y = coords[2 * i1 + 1];

            double minRadius = MathUtils.DOUBLE_MAX_VALUE;

            // find the third point which forms the smallest circumcircle with the first two
            for (int i = 0; i < n; i++)
            {
                if (i != i0 && i != i1)
                {
                    double r = Circumradius(i0x, i0y, i1x, i1y, coords[2 * i], coords[2 * i + 1]);
                    if (r < minRadius)
                    {
                        i2 = i;
                        minRadius = r;
                    }
                }
            }
            double i2x = coords[2 * i2];
            double i2y = coords[2 * i2 + 1];

            if (minRadius == MathUtils.DOUBLE_MAX_VALUE)
            {
                Rts.Debug.Log("No Delaunay triangulation exists for this input.");
                return;
            }

            if (Orient(i0x, i0y, i1x, i1y, i2x, i2y))
            {
                int i = i1;
                double x = i1x;
                double y = i1y;
                i1 = i2;
                i1x = i2x;
                i1y = i2y;
                i2 = i;
                i2x = x;
                i2y = y;
            }

            double centerX;
            double centerY;
            Circumcenter(i0x, i0y, i1x, i1y, i2x, i2y, out centerX, out centerY);
            cxFinal = centerX;
            cyFinal = centerY;

            dists.Resize(n);

            for (int i = 0; i < n; i++)
            {
                dists[i] = Dist(coords[2 * i], coords[2 * i + 1], centerX, centerY);
            }

            // sort the points by distance from the seed triangle circumcenter
            HeapSort.Sort(ids, dists, n);

            // set up the seed triangle as the starting hull
            hullStart = i0;
            hullSize = 3;

            hullNext[i0] = hullPrev[i2] = i1;
            hullNext[i1] = hullPrev[i0] = i2;
            hullNext[i2] = hullPrev[i1] = i0;

            hullTri[i0] = 0;
            hullTri[i1] = 1;
            hullTri[i2] = 2;

            hullHash[HashKey(i0x, i0y)] = i0;
            hullHash[HashKey(i1x, i1y)] = i1;
            hullHash[HashKey(i2x, i2y)] = i2;

            trianglesLen = 0;
            AddTriangle(i0, i1, i2, -1, -1, -1);

            double xp = 0;
            double yp = 0;

            for (int k = 0; k < n; k++)
            {
                int i = ids[k];
                double x = coords[2 * i];
                double y = coords[2 * i + 1];

                // skip near-duplicate points
                bool isDuplicatePoint = (k > 0 && MathUtils.Abs(x - xp) <= EPSILON && MathUtils.Abs(y - yp) <= EPSILON);
                if (!isDuplicatePoint)
                {
                    xp = x;
                    yp = y;

                    // skip seed triangle points
                    if (i != i0 && i != i1 && i != i2)
                    {
                        // find a visible edge on the convex hull using edge hash
                        int start = 0;
                        for (int j = 0; j < hashSize; j++)
                        {
                            int key = HashKey(x, y);
                            start = hullHash[(key + j) % hashSize];
                            if (start != -1 && start != hullNext[start]) break;
                        }

                        start = hullPrev[start];
                        int e = start;
                        int q = hullNext[e];

                        int hullSteps = 0;
                        int maxHullSteps = n + 1;

                        while (!Orient(x, y, coords[2 * e], coords[2 * e + 1], coords[2 * q], coords[2 * q + 1]))
                        {
                            if (hullSteps >= maxHullSteps)
                            {
                                Debug.Log("Delaunator hull search loop limit reached");
                                e = int.MaxValue;
                                break;
                            }
                            hullSteps++;
                            e = q;
                            if (e == start)
                            {
                                e = int.MaxValue;
                                break;
                            }

                            q = hullNext[e];
                        }

                        if (e != int.MaxValue)
                        {
                            // add the first triangle from the point
                            int t = AddTriangle(e, i, hullNext[e], -1, -1, hullTri[e]);

                            // recursively flip triangles from the point until they satisfy the Delaunay condition
                            hullTri[i] = Legalize(t + 2);
                            hullTri[e] = t; // keep track of boundary triangles on the hull
                            hullSize++;

                            // walk forward through the hull, adding more triangles and flipping recursively
                            int next = hullNext[e];
                            q = hullNext[next];
                            int forwardSteps = 0;
                            int maxForwardSteps = n + 1;

                            while (Orient(x, y, coords[2 * next], coords[2 * next + 1], coords[2 * q], coords[2 * q + 1]))
                            {
                                if (forwardSteps >= maxForwardSteps || q == next)
                                {
                                    if (forwardSteps >= maxForwardSteps)
                                    {
                                        Debug.Log("Delaunator forward hull walk loop limit reached");
                                    }
                                    break;
                                }
                                forwardSteps++;
                                t = AddTriangle(next, i, q, hullTri[i], -1, hullTri[next]);
                                hullTri[i] = Legalize(t + 2);
                                hullNext[next] = next; // mark as removed
                                hullSize--;
                                next = q;

                                q = hullNext[next];
                            }

                            // walk backward from the other side, adding more triangles and flipping
                            if (e == start)
                            {
                                q = hullPrev[e];
                                int backwardSteps = 0;
                                int maxBackwardSteps = n + 1;

                                while (Orient(x, y, coords[2 * q], coords[2 * q + 1], coords[2 * e], coords[2 * e + 1]))
                                {
                                    if (backwardSteps >= maxBackwardSteps || q == e)
                                    {
                                        if (backwardSteps >= maxBackwardSteps)
                                        {
                                            Debug.Log("Delaunator backward hull walk loop limit reached");
                                        }
                                        break;
                                    }
                                    backwardSteps++;
                                    t = AddTriangle(q, i, e, -1, hullTri[e], hullTri[q]);
                                    Legalize(t + 2);
                                    hullTri[q] = t;
                                    hullNext[e] = e; // mark as removed
                                    hullSize--;
                                    e = q;

                                    q = hullPrev[e];
                                }
                            }

                            // update the hull indices
                            hullStart = hullPrev[i] = e;
                            hullNext[e] = hullPrev[next] = i;
                            hullNext[i] = next;

                            // save the two new edges in the hash table
                            hullHash[HashKey(x, y)] = i;
                            hullHash[HashKey(coords[2 * e], coords[2 * e + 1])] = e;
                        }
                    }
                }
            }
        }

        public void ClearTemporaryLists()
        {
            triangles.Resize(trianglesLen);
            halfedges.Resize(trianglesLen);

            hullPrev.Clear();
            hullNext.Clear();
            hullTri.Clear();

            ids.Clear();
            dists.Clear();
        }

        int Legalize(int a)
        {
            int i = 0;
            int ar = a - a % 3 + (a + 2) % 3;
            int legalizeSteps = 0;
            int maxLegalizeSteps = halfedges.Count * 4 + 64;

            // recursion eliminated with a fixed-size stack
            while (true)
            {
                if (legalizeSteps >= maxLegalizeSteps)
                {
                    Debug.Log("Delaunator Legalize loop limit reached");
                    break;
                }
                legalizeSteps++;

                int b = halfedges[a];

                /* if the pair of triangles doesn't satisfy the Delaunay condition
                 * (p1 is inside the circumcircle of [p0, pl, pr]), flip them,
                 * then do the same check/flip recursively for the new pair of triangles
                 *
                 *           pl                    pl
                 *          /||\                  /  \
                 *       al/ || \bl            al/    \a
                 *        /  ||  \              /      \
                 *       /  a||b  \    flip    /___ar___\
                 *     p0\   ||   /p1   =>   p0\---bl---/p1
                 *        \  ||  /              \      /
                 *       ar\ || /br             b\    /br
                 *          \||/                  \  /
                 *           pr                    pr
                 */
                int a0 = a - a % 3;
                ar = a0 + (a + 2) % 3;

                if (b == -1)
                { // convex hull edge
                    if (i == 0) break;
                    a = EDGE_STACK[--i];
                }
                else
                {
                    int b0 = b - b % 3;
                    int al = a0 + (a + 1) % 3;
                    int bl = b0 + (b + 2) % 3;

                    int p0 = triangles[ar];
                    int pr = triangles[a];
                    int pl = triangles[al];
                    int p1 = triangles[bl];

                    bool illegal = InCircle(
                        coords[2 * p0], coords[2 * p0 + 1],
                        coords[2 * pr], coords[2 * pr + 1],
                        coords[2 * pl], coords[2 * pl + 1],
                        coords[2 * p1], coords[2 * p1 + 1]);

                    if (illegal)
                    {
                        triangles[a] = p1;
                        triangles[b] = p0;

                        int hbl = halfedges[bl];

                        // edge swapped on the other side of the hull (rare); fix the halfedge reference
                        if (hbl == -1)
                        {
                            int e = hullStart;
                            int hullFixSteps = 0;
                            int maxHullFixSteps = hullPrev.Count + 1;
                            do
                            {
                                if (hullFixSteps >= maxHullFixSteps)
                                {
                                    Debug.Log("Delaunator Legalize hull fix loop limit reached");
                                    break;
                                }
                                hullFixSteps++;
                                if (hullTri[e] == bl)
                                {
                                    hullTri[e] = a;
                                    break;
                                }
                                e = hullPrev[e];
                            } while (e != hullStart);
                        }
                        Link(a, hbl);
                        Link(b, halfedges[ar]);
                        Link(ar, bl);

                        int br = b0 + (b + 1) % 3;

                        // don't worry about hitting the cap: it can only happen on extremely degenerate input
                        if (i < EDGE_STACK.Count)
                        {
                            EDGE_STACK[i++] = br;
                        }
                    }
                    else
                    {
                        if (i == 0) break;
                        a = EDGE_STACK[--i];
                    }
                }
            }

            return ar;
        }

        static bool InCircle(double ax, double ay, double bx, double by, double cx, double cy, double px, double py)
        {
            double dx = ax - px;
            double dy = ay - py;
            double ex = bx - px;
            double ey = by - py;
            double fx = cx - px;
            double fy = cy - py;

            double ap = dx * dx + dy * dy;
            double bp = ex * ex + ey * ey;
            double cp = fx * fx + fy * fy;

            return dx * (ey * cp - bp * fy) -
                   dy * (ex * cp - bp * fx) +
                   ap * (ex * fy - ey * fx) < 0;
        }

        int AddTriangle(int i0, int i1, int i2, int a, int b, int c)
        {
            int t = trianglesLen;

            triangles[t] = i0;
            triangles[t + 1] = i1;
            triangles[t + 2] = i2;

            Link(t, a);
            Link(t + 1, b);
            Link(t + 2, c);

            trianglesLen += 3;
            return t;
        }

        void Link(int a, int b)
        {
            halfedges[a] = b;
            if (b != -1) halfedges[b] = a;
        }

        int HashKey(double x, double y)
        {
            return (int)(MathUtils.Floor(PseudoAngle(x - cxFinal, y - cyFinal) * hashSize) % hashSize);
        }

        static double PseudoAngle(double dx, double dy)
        {
            double p = dx / (MathUtils.Abs(dx) + MathUtils.Abs(dy));
            return (dy > 0 ? 3 - p : 1 + p) / 4; // [0..1]
        }

        static bool Orient(double px, double py, double qx, double qy, double rx, double ry)
        {
            return (qy - py) * (rx - qx) - (qx - px) * (ry - qy) < 0;
        }

        static double Circumradius(double ax, double ay, double bx, double by, double cx, double cy)
        {
            double dx = bx - ax;
            double dy = by - ay;
            double ex = cx - ax;
            double ey = cy - ay;
            double bl = dx * dx + dy * dy;
            double cl = ex * ex + ey * ey;
            double d = 0.5f / (dx * ey - dy * ex);
            double x = (ey * bl - dy * cl) * d;
            double y = (dx * cl - ex * bl) * d;
            return x * x + y * y;
        }

        static void Circumcenter(double ax, double ay, double bx, double by, double cx, double cy, out double x, out double y)
        {
            double dx = bx - ax;
            double dy = by - ay;
            double ex = cx - ax;
            double ey = cy - ay;
            double bl = dx * dx + dy * dy;
            double cl = ex * ex + ey * ey;
            double d = 0.5f / (dx * ey - dy * ex);
            x = ax + (ey * bl - dy * cl) * d;
            y = ay + (dx * cl - ex * bl) * d;
        }

        static double Dist(double ax, double ay, double bx, double by)
        {
            double dx = ax - bx;
            double dy = ay - by;
            return dx * dx + dy * dy;
        }

        public List<DelaunatorTriangle> GetTriangles()
        {
            List<DelaunatorTriangle> resultTriangles = new List<DelaunatorTriangle>();
            GetTriangles(resultTriangles);
            return resultTriangles;
        }

        public void GetTriangles(List<DelaunatorTriangle> outTriangles)
        {
            int trianglesCount = trianglesLen / 3;
            outTriangles.Clear();
            if (outTriangles.Capacity < trianglesCount)
            {
                outTriangles.Capacity = trianglesCount;
            }
            for (int t = 0; t < trianglesCount; t++)
            {
                int e0 = 3 * t;
                int p0 = triangles[e0];
                if (p0 >= 0)
                {
                    outTriangles.Add(new DelaunatorTriangle(t, p0, triangles[e0 + 1], triangles[e0 + 2]));
                }
            }
        }

        public List<DelaunatorEdge> GetEdges()
        {
            List<DelaunatorEdge> resultEdges = new List<DelaunatorEdge>();
            GetEdges(resultEdges);
            return resultEdges;
        }

        public void GetEdges(List<DelaunatorEdge> outEdges)
        {
            outEdges.Clear();
            for (int e = 0; e < trianglesLen; e++)
            {
                if (triangles[e] >= 0)
                {
                    if (e > halfedges[e])
                    {
                        int p = triangles[e];
                        int q = triangles[NextHalfedge(e)];
                        if (q >= 0)
                        {
                            outEdges.Add(new DelaunatorEdge(e, p, q));
                        }
                    }
                }
            }
        }

        public static int NextHalfedge(int e)
        {
            return (e % 3 == 2) ? e - 2 : e + 1;
        }

        /// <summary>
        /// Returns the triangle id of a given half-edge.
        /// </summary>
        public static int TriangleOfEdge(int e)
        {
            return e / 3;
        }
    }
}
