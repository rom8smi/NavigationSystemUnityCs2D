namespace Rts
{
    public class CorrectnessAgentsReport
    {
        public int stepsObserved;
        public int maxDynamicAgents;
        public int finalDynamicAgents;

        public long totalAgentStepSamples;
        public long overlappingPairSteps;
        public long severeOverlapPairSteps;
        public long contactOnsetEvents;
        public long highSpeedImpactEvents;
        public long nearFieldEncounters;
        public long nearFieldCleanPasses;
        public float penetrationRatioMean;
        public float penetrationRatioP95;
        public float penetrationRatioMax;
        public float closingSpeedRatioMean;
        public float closingSpeedRatioP95;
        public float closingSpeedRatioMax;
        public float overlapAgentStepFraction;
        public float severeOverlapAgentStepFraction;
        public float nearFieldCleanPassRatio;

        public float directionReversalRate;
        public long forwardMotionSamples;
        public long lateralWobbleEvents;
        public float lateralWobbleRate;
        public float angularJitterDegMean;
        public float angularJitterDegP95;
        public float displacementEfficiencyMean;
        public float displacementEfficiencyP10;
        public float shakingAgentStepFraction;
        public float frozenAgentStepFraction;
        public float denseCrowdForwardProgressRatio;
        public float arrivalFraction;
        public float settledFraction;
        public int stepsTo50PercentArrived;
        public int stepsTo90PercentArrived;
        public long repathFailureTriggers;

        public long agentsInUnwalkableTriangleSteps;
        public long agentsInUnwalkableOnSpawnSteps;
        public long agentsInUnwalkableAfterNavMeshChangeSteps;
        public long agentsInUnwalkableWallSqueezeSteps;
        public long agentsOutsideWorldBoundsSteps;

        public long cornerStuckAgentSteps;
        public float cornerStuckAgentStepFraction;
        public long cornerStuckEpisodes;
        public float cornerStuckDurationMeanSteps;
        public int cornerStuckDurationMaxSteps;
        public long cornerStuckResolvedByRepath;
        public long prematurePathCancellationEvents;
        public long searchPathLaterReachableSteps;
        public long searchPathLaterStuckEpisodes;

        public CorrectnessAgentsReport()
        {
            stepsObserved = 0;
            maxDynamicAgents = 0;
            finalDynamicAgents = 0;
            totalAgentStepSamples = 0;
            overlappingPairSteps = 0;
            severeOverlapPairSteps = 0;
            contactOnsetEvents = 0;
            highSpeedImpactEvents = 0;
            nearFieldEncounters = 0;
            nearFieldCleanPasses = 0;
            penetrationRatioMean = 0.0f;
            penetrationRatioP95 = 0.0f;
            penetrationRatioMax = 0.0f;
            closingSpeedRatioMean = 0.0f;
            closingSpeedRatioP95 = 0.0f;
            closingSpeedRatioMax = 0.0f;
            overlapAgentStepFraction = 0.0f;
            severeOverlapAgentStepFraction = 0.0f;
            nearFieldCleanPassRatio = 1.0f;
            directionReversalRate = 0.0f;
            forwardMotionSamples = 0;
            lateralWobbleEvents = 0;
            lateralWobbleRate = 0.0f;
            angularJitterDegMean = 0.0f;
            angularJitterDegP95 = 0.0f;
            displacementEfficiencyMean = 1.0f;
            displacementEfficiencyP10 = 1.0f;
            shakingAgentStepFraction = 0.0f;
            frozenAgentStepFraction = 0.0f;
            denseCrowdForwardProgressRatio = 1.0f;
            arrivalFraction = 0.0f;
            settledFraction = 0.0f;
            stepsTo50PercentArrived = -1;
            stepsTo90PercentArrived = -1;
            repathFailureTriggers = 0;
            agentsInUnwalkableTriangleSteps = 0;
            agentsInUnwalkableOnSpawnSteps = 0;
            agentsInUnwalkableAfterNavMeshChangeSteps = 0;
            agentsInUnwalkableWallSqueezeSteps = 0;
            agentsOutsideWorldBoundsSteps = 0;
            cornerStuckAgentSteps = 0;
            cornerStuckAgentStepFraction = 0.0f;
            cornerStuckEpisodes = 0;
            cornerStuckDurationMeanSteps = 0.0f;
            cornerStuckDurationMaxSteps = 0;
            cornerStuckResolvedByRepath = 0;
            prematurePathCancellationEvents = 0;
            searchPathLaterReachableSteps = 0;
            searchPathLaterStuckEpisodes = 0;
        }
    }
}
