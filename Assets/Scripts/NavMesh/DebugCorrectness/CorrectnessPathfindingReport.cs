namespace Rts
{
    public class CorrectnessPathfindingReport
    {
        public int staticProbesTotal;
        public int staticProbesReachable;
        public int staticProbesSucceeded;
        public int staticProbesFailedReachable;

        public int livePathsChecked;
        public int totalPathsEvaluated;
        public int unwalkableSegmentViolationsCount;
        public int boundaryDetourWaypointsCount;

        public float suboptimalityRatioMean;
        public float suboptimalityRatioP95;
        public float suboptimalityRatioMax;
        public int pathsOver5PercentSuboptimal;
        public int pathsOver15PercentSuboptimal;

        public float midpointBloatRatioMean;
        public float midpointBloatRatioP95;
        public float midpointBloatRatioMax;

        public CorrectnessPathfindingReport()
        {
            staticProbesTotal = 0;
            staticProbesReachable = 0;
            staticProbesSucceeded = 0;
            staticProbesFailedReachable = 0;
            livePathsChecked = 0;
            totalPathsEvaluated = 0;
            unwalkableSegmentViolationsCount = 0;
            boundaryDetourWaypointsCount = 0;
            suboptimalityRatioMean = 1.0f;
            suboptimalityRatioP95 = 1.0f;
            suboptimalityRatioMax = 1.0f;
            pathsOver5PercentSuboptimal = 0;
            pathsOver15PercentSuboptimal = 0;
            midpointBloatRatioMean = 1.0f;
            midpointBloatRatioP95 = 1.0f;
            midpointBloatRatioMax = 1.0f;
        }
    }
}
