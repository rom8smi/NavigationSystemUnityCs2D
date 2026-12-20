using System.Collections.Generic;

namespace Rts
{
    public class NavMeshFlowField
    {
        public int goalTriangle;
        public Float2 goalPosition;
        public bool isBuiltForCurrentNavMesh;
        public int lastUsedStep;
        public int lastRebuiltStep;
        public int nextAllowedRefreshStep;
        public int activeAgentsCount;
        public int fieldStamp;
        public bool isComplete;
        public float lastBuildCongestionSum;
        public List<int> triangleStamp;
        public List<float> triangleBuiltCongestion;
        public List<float> triangleCost;
        public List<int> triangleNextHalfedge;
        public List<int> triangleNextTriangle;
        public List<Float2> trianglePortalPoint;

        public NavMeshFlowField()
        {
            goalTriangle = -1;
            goalPosition = Float2.Zero();
            isBuiltForCurrentNavMesh = false;
            lastUsedStep = 0;
            lastRebuiltStep = -1;
            nextAllowedRefreshStep = 0;
            activeAgentsCount = 0;
            fieldStamp = 0;
            isComplete = false;
            lastBuildCongestionSum = 0.0f;

            triangleStamp = new List<int>();
            triangleBuiltCongestion = new List<float>();
            triangleCost = new List<float>();
            triangleNextHalfedge = new List<int>();
            triangleNextTriangle = new List<int>();
            trianglePortalPoint = new List<Float2>();
        }

        public void Clear()
        {
            goalTriangle = -1;
            goalPosition = Float2.Zero();
            isBuiltForCurrentNavMesh = false;
            lastUsedStep = 0;
            lastRebuiltStep = -1;
            nextAllowedRefreshStep = 0;
            activeAgentsCount = 0;
            fieldStamp = 0;
            isComplete = false;
            lastBuildCongestionSum = 0.0f;
            int stampsCount = triangleStamp.Count;
            for (int i = 0; i < stampsCount; i++)
            {
                triangleStamp[i] = 0;
            }
        }

        public void ShiftOrigin(Float2 delta)
        {
            goalPosition += delta;
            int portalsCount = trianglePortalPoint.Count;
            for (int i = 0; i < portalsCount; i++)
            {
                trianglePortalPoint[i] += delta;
            }
        }

        public bool IsTriangleCovered(int tri)
        {
            int stampsCount = triangleStamp.Count;
            return tri >= 0 && tri < stampsCount && fieldStamp > 0 && triangleStamp[tri] == fieldStamp;
        }
    }
}
