using System.Collections.Generic;

namespace GenericCode
{
    public class KDTree2D
    {
        public List<Float2> points;
        public int size;
        public KdTree kdTree;
        public List<float> queryBuffer;

        public KDTree2D()
        {
            points = new List<Float2>();
            size = 0;
            kdTree = new KdTree();
            queryBuffer = new List<float>(2);
            queryBuffer.Add(0.0f);
            queryBuffer.Add(0.0f);
        }

        public static KDTree2D MakeFromPoints(params Float2[] p_points)
        {
            KDTree2D tree = new KDTree2D();
            tree.MakeFromPointsArray(p_points);
            return tree;
        }

        public static KDTree2D MakeFromPoints(List<Float2> p_points)
        {
            KDTree2D tree = new KDTree2D();
            tree.MakeFromPointsList(p_points);
            return tree;
        }

        public void MakeFromPointsList(List<Float2> p_points)
        {
            kdTree.MakeFromPoints2D(p_points);
            size = kdTree.size;
        }

        public void MakeFromPointsArray(Float2[] p_points)
        {
            kdTree.MakeFromPoints2D(p_points);
            size = kdTree.size;
        }

        public void MakeFromPoints()
        {
            kdTree.MakeFromPoints2D(points);
            size = kdTree.size;
        }

        public int FindNearest(Float2 query)
        {
            queryBuffer[0] = query.x;
            queryBuffer[1] = query.y;
            return kdTree.FindNearest(queryBuffer).index;
        }

        public KdTreeNeighbourResult FindNearestResult(Float2 query)
        {
            queryBuffer[0] = query.x;
            queryBuffer[1] = query.y;
            return kdTree.FindNearest(queryBuffer);
        }

        public int FindNearestWithMaxIndex(Float2 pt, int maxIndex)
        {
            queryBuffer[0] = pt.x;
            queryBuffer[1] = pt.y;
            return kdTree.FindNearestWithMaxIndex(queryBuffer, maxIndex).index;
        }

        public void FindNearestsK(Float2 pt, int k, List<int> neighbours)
        {
            queryBuffer[0] = pt.x;
            queryBuffer[1] = pt.y;
            kdTree.FindNearestsK(queryBuffer, k, neighbours);
        }

        public void FindNearestsBall(Float2 query, float r, List<int> neighbours)
        {
            queryBuffer[0] = query.x;
            queryBuffer[1] = query.y;
            kdTree.FindNearestsBall(queryBuffer, r, neighbours);
        }

        public void FindNearestsBallSort(Float2 query, float r, List<int> neighbours)
        {
            queryBuffer[0] = query.x;
            queryBuffer[1] = query.y;
            kdTree.FindNearestsBallSort(queryBuffer, r, neighbours);
        }

        public void Clear()
        {
            size = 0;
            points.Clear();
            kdTree.Clear();
        }
    }
}
