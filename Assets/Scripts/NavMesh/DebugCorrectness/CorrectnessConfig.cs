namespace Rts
{
    public class CorrectnessConfig
    {
        public int timeSeriesSampleInterval;
        public int agentAnalysisStepInterval;
        public int navMeshReanalysisMinSteps;
        public int livePathCheckStepInterval;
        public int staticProbesOnRebuild;
        public int maxAnomaliesPerCategory;
        public int maxStaticPathProbes;
        public int maxLivePathChecksPerScene;
        public int slidingWindowSteps;
        public float sliverMinAngleDegrees;
        public float duplicateVertexEpsilon;
        public float degenerateAreaEpsilon;
        public float arrivalDistanceTolerance;
        public float denseCrowdDensityThreshold;
        public string summaryFileName;
        public string timeSeriesFileName;
        public string anomaliesFileName;

        public CorrectnessConfig()
        {
            timeSeriesSampleInterval = 10;
            agentAnalysisStepInterval = 1;
            navMeshReanalysisMinSteps = 1;
            livePathCheckStepInterval = 15;
            staticProbesOnRebuild = 0;
            maxAnomaliesPerCategory = 20;
            maxStaticPathProbes = 64;
            maxLivePathChecksPerScene = 200;
            slidingWindowSteps = 20;
            sliverMinAngleDegrees = 5.0f;
            duplicateVertexEpsilon = 1e-4f;
            degenerateAreaEpsilon = 1e-5f;
            arrivalDistanceTolerance = 1.5f;
            denseCrowdDensityThreshold = 0.35f;
            summaryFileName = "DebugNavigationCorrectnessSummary.json";
            timeSeriesFileName = "DebugNavigationCorrectnessTimeSeries.dat";
            anomaliesFileName = "DebugNavigationCorrectnessAnomalies.log";
        }

        public static CorrectnessConfig CreateDefault()
        {
            return new CorrectnessConfig();
        }
    }
}
