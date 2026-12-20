using System.Collections.Generic;
using System.Globalization;

namespace Rts
{
    public class DebugCorrectnessAgents
    {
        public List<CorrectnessAgentTracker> trackers;
        public Dictionary<ulong, byte> activePairs;
        public List<ulong> expiredPairKeys;
        public List<ulong> retainedPairKeys;
        public List<byte> retainedPairStates;

        public float spatialCellSize;
        public float spatialInverseCellSize;
        public int spatialBucketMask;
        public List<int> spatialCellHeads;
        public List<int> spatialTouchedBuckets;
        public List<int> spatialAgentNext;
        public List<int> spatialAgentCellX;
        public List<int> spatialAgentCellY;

        public List<byte> stepAgentOverlapped;
        public List<byte> stepAgentSevereOverlapped;

        public int maxReservoirSamples;
        public List<float> penetrationSamples;
        public long penetrationSamplesSeen;
        public double penetrationSum;
        public float penetrationMax;

        public List<float> closingSpeedSamples;
        public long closingSpeedSamplesSeen;
        public double closingSpeedSum;
        public float closingSpeedMax;

        public List<float> angularJitterSamples;
        public long angularJitterSamplesSeen;
        public double angularJitterSum;

        public List<float> dispEfficiencySamples;
        public long dispEfficiencySamplesSeen;
        public double dispEfficiencySum;

        public long totalAgentStepSamples;
        public long overlappingAgentSteps;
        public long severeOverlappingAgentSteps;
        public long overlappingPairSteps;
        public long severeOverlapPairSteps;
        public long contactOnsetEvents;
        public long highSpeedImpactEvents;
        public long nearFieldEncounters;
        public long nearFieldCleanPasses;

        public long directionMotionSamples;
        public long directionReversalEvents;
        public long forwardMotionSamples;
        public long lateralWobbleEvents;
        public long windowActiveSamples;
        public long shakingAgentSteps;
        public long frozenAgentSteps;
        public long denseCrowdSamples;
        public double denseCrowdProgressSum;
        public long repathFailureTriggers;

        public int lastSampledNavMeshBuildCount;
        public long agentsInUnwalkableTriangleSteps;
        public long agentsInUnwalkableOnSpawnSteps;
        public long agentsInUnwalkableAfterNavMeshChangeSteps;
        public long agentsInUnwalkableWallSqueezeSteps;
        public long agentsOutsideWorldBoundsSteps;

        public long cornerStuckAgentSteps;
        public long cornerStuckEpisodes;
        public long cornerStuckDurationSumSteps;
        public int cornerStuckDurationMaxSteps;
        public long cornerStuckResolvedByRepath;

        public long prematurePathCancellationEvents;
        public long searchPathLaterReachableSteps;
        public long searchPathLaterStuckEpisodes;

        public int stepsObserved;
        public int maxDynamicAgents;
        public int finalDynamicAgents;
        public int stepsTo50PercentArrived;
        public int stepsTo90PercentArrived;
        public int livePathsCheckedThisScene;

        public DebugCorrectnessAgents()
        {
            trackers = new List<CorrectnessAgentTracker>();
            activePairs = new Dictionary<ulong, byte>();
            expiredPairKeys = new List<ulong>();
            retainedPairKeys = new List<ulong>();
            retainedPairStates = new List<byte>();

            spatialCellSize = 4.0f;
            spatialInverseCellSize = 0.25f;
            spatialBucketMask = 0;
            spatialCellHeads = new List<int>();
            spatialTouchedBuckets = new List<int>();
            spatialAgentNext = new List<int>();
            spatialAgentCellX = new List<int>();
            spatialAgentCellY = new List<int>();

            stepAgentOverlapped = new List<byte>();
            stepAgentSevereOverlapped = new List<byte>();

            maxReservoirSamples = 50000;
            penetrationSamples = new List<float>();
            closingSpeedSamples = new List<float>();
            angularJitterSamples = new List<float>();
            dispEfficiencySamples = new List<float>();

            ResetScene();
        }

        public void ResetScene()
        {
            trackers.Clear();
            activePairs.Clear();
            expiredPairKeys.Clear();
            retainedPairKeys.Clear();
            retainedPairStates.Clear();
            stepAgentOverlapped.Clear();
            stepAgentSevereOverlapped.Clear();

            penetrationSamples.Clear();
            penetrationSamplesSeen = 0;
            penetrationSum = 0.0;
            penetrationMax = 0.0f;

            closingSpeedSamples.Clear();
            closingSpeedSamplesSeen = 0;
            closingSpeedSum = 0.0;
            closingSpeedMax = 0.0f;

            angularJitterSamples.Clear();
            angularJitterSamplesSeen = 0;
            angularJitterSum = 0.0;

            dispEfficiencySamples.Clear();
            dispEfficiencySamplesSeen = 0;
            dispEfficiencySum = 0.0;

            totalAgentStepSamples = 0;
            overlappingAgentSteps = 0;
            severeOverlappingAgentSteps = 0;
            overlappingPairSteps = 0;
            severeOverlapPairSteps = 0;
            contactOnsetEvents = 0;
            highSpeedImpactEvents = 0;
            nearFieldEncounters = 0;
            nearFieldCleanPasses = 0;

            directionMotionSamples = 0;
            directionReversalEvents = 0;
            forwardMotionSamples = 0;
            lateralWobbleEvents = 0;
            windowActiveSamples = 0;
            shakingAgentSteps = 0;
            frozenAgentSteps = 0;
            denseCrowdSamples = 0;
            denseCrowdProgressSum = 0.0;
            repathFailureTriggers = 0;

            lastSampledNavMeshBuildCount = -1;
            agentsInUnwalkableTriangleSteps = 0;
            agentsInUnwalkableOnSpawnSteps = 0;
            agentsInUnwalkableAfterNavMeshChangeSteps = 0;
            agentsInUnwalkableWallSqueezeSteps = 0;
            agentsOutsideWorldBoundsSteps = 0;

            cornerStuckAgentSteps = 0;
            cornerStuckEpisodes = 0;
            cornerStuckDurationSumSteps = 0;
            cornerStuckDurationMaxSteps = 0;
            cornerStuckResolvedByRepath = 0;

            prematurePathCancellationEvents = 0;
            searchPathLaterReachableSteps = 0;
            searchPathLaterStuckEpisodes = 0;

            stepsObserved = 0;
            maxDynamicAgents = 0;
            finalDynamicAgents = 0;
            stepsTo50PercentArrived = -1;
            stepsTo90PercentArrived = -1;
            livePathsCheckedThisScene = 0;
        }

        public static void AddReservoirSample(
            List<float> samples,
            ref long seenCount,
            int maxSamples,
            float value)
        {
            if (samples.Count < maxSamples)
            {
                samples.Add(value);
            }
            else if (maxSamples > 0)
            {
                int slot = (int)(seenCount % (long)maxSamples);
                samples[slot] = value;
            }
            seenCount++;
        }

        public static int HashCell(int cellX, int cellY, int bucketMask)
        {
            uint h = ((uint)cellX * 73856093u) ^ ((uint)cellY * 19349663u);
            return (int)(h & (uint)bucketMask);
        }

        public void BuildSpatialHash(
            List<Float2> agentPositions,
            List<Agent> agents,
            List<AgentType> agentTypes,
            float cellSize)
        {
            int count = agentPositions.Count;
            int typesCount = agentTypes.Count;
            spatialCellSize = cellSize > 0.5f ? cellSize : 1.0f;
            spatialInverseCellSize = 1.0f / spatialCellSize;

            if (count < 2)
            {
                return;
            }

            const int maxBuckets = 1 << 24;
            int targetMinimumBuckets = count > (maxBuckets / 2) ? maxBuckets : count * 2;
            int targetBuckets = 256;
            int powerSteps = 0;
            while (targetBuckets < targetMinimumBuckets && targetBuckets < maxBuckets && powerSteps < 32)
            {
                targetBuckets = targetBuckets * 2;
                powerSteps++;
            }

            if (spatialCellHeads.Count < targetBuckets)
            {
                spatialCellHeads.Resize(targetBuckets);
                for (int i = 0; i < targetBuckets; i++)
                {
                    spatialCellHeads[i] = -1;
                }
                spatialTouchedBuckets.Clear();
            }
            else
            {
                int touchedCount = spatialTouchedBuckets.Count;
                for (int i = 0; i < touchedCount; i++)
                {
                    spatialCellHeads[spatialTouchedBuckets[i]] = -1;
                }
                spatialTouchedBuckets.Clear();
            }

            spatialBucketMask = spatialCellHeads.Count - 1;
            spatialAgentNext.Resize(count);
            spatialAgentCellX.Resize(count);
            spatialAgentCellY.Resize(count);

            for (int i = 0; i < count; i++)
            {
                int typeI = agents[i].agentTypeIndex;
                bool skipSoftStatic = (typeI >= 0 && typeI < typesCount) &&
                                      agentTypes[typeI].isStatic &&
                                      agentTypes[typeI].softLocalAvoidance;
                if (!skipSoftStatic)
                {
                    int cellX = MathUtils.Floor(agentPositions[i].x * spatialInverseCellSize);
                    int cellY = MathUtils.Floor(agentPositions[i].y * spatialInverseCellSize);
                    spatialAgentCellX[i] = cellX;
                    spatialAgentCellY[i] = cellY;

                    int bucket = HashCell(cellX, cellY, spatialBucketMask);
                    if (spatialCellHeads[bucket] == -1)
                    {
                        spatialTouchedBuckets.Add(bucket);
                    }
                    spatialAgentNext[i] = spatialCellHeads[bucket];
                    spatialCellHeads[bucket] = i;
                }
                else
                {
                    spatialAgentNext[i] = -1;
                    spatialAgentCellX[i] = 0;
                    spatialAgentCellY[i] = 0;
                }
            }
        }

        public bool HasSettledSameDestinationNeighbor(
            int agentIndex,
            float agentRadius,
            Float2 position,
            Float2 destination,
            NavigationSystem navigationSystem)
        {
            int agentsCount = navigationSystem.agents.Count;
            if (agentsCount < 2 || spatialCellHeads.Count == 0)
            {
                return false;
            }
            if (agentIndex < 0 || agentIndex >= spatialAgentCellX.Count || agentIndex >= spatialAgentCellY.Count)
            {
                return false;
            }

            int typesCount = navigationSystem.agentTypes.Count;
            int cellX = spatialAgentCellX[agentIndex];
            int cellY = spatialAgentCellY[agentIndex];

            for (int dx = -1; dx <= 1; dx++)
            {
                int targetCx = cellX + dx;
                for (int dy = -1; dy <= 1; dy++)
                {
                    int targetCy = cellY + dy;
                    int bucket = HashCell(targetCx, targetCy, spatialBucketMask);
                    int j = spatialCellHeads[bucket];
                    int chainSteps = 0;

                    while (j != -1)
                    {
                        if (chainSteps >= agentsCount || j < 0 || j >= agentsCount)
                        {
                            Debug.Log("DebugCorrectnessAgents settled neighbor spatial grid chain limit reached");
                            break;
                        }
                        chainSteps++;
                        if (j != agentIndex &&
                            spatialAgentCellX[j] == targetCx &&
                            spatialAgentCellY[j] == targetCy)
                        {
                            int typeJ = navigationSystem.agents[j].agentTypeIndex;
                            bool staticJ = (typeJ >= 0 && typeJ < typesCount) ? navigationSystem.agentTypes[typeJ].isStatic : true;
                            if (!staticJ && !navigationSystem.HasPath(j))
                            {
                                if ((navigationSystem.agents[j].destination - destination).LengthSquared() <= 1.0f)
                                {
                                    float radiusJ = (typeJ >= 0 && typeJ < typesCount) ? navigationSystem.agentTypes[typeJ].radius : 0.5f;
                                    float maxNeighborDist = 3.0f * (agentRadius + radiusJ);
                                    if ((navigationSystem.agentPositions[j] - position).LengthSquared() <= maxNeighborDist * maxNeighborDist)
                                    {
                                        return true;
                                    }
                                }
                            }
                        }
                        j = spatialAgentNext[j];
                    }
                }
            }

            return false;
        }

        public void CloseCornerStuckEpisode(
            int agentIndex,
            Agent agent,
            Float2 pos,
            Float2 wp,
            int curRepathFailures,
            int step,
            int stepStride,
            string sceneName,
            List<CorrectnessAnomaly> anomalies)
        {
            if (!trackers[agentIndex].inCornerStuck)
            {
                return;
            }

            int stride = stepStride > 0 ? stepStride : 1;
            int durSteps = trackers[agentIndex].cornerStuckStreak * stride;
            if (durSteps >= 5)
            {
                cornerStuckEpisodes++;
                cornerStuckDurationSumSteps += durSteps;
                if (durSteps > cornerStuckDurationMaxSteps)
                {
                    cornerStuckDurationMaxSteps = durSteps;
                }

                bool repathResolved = trackers[agentIndex].cornerStuckRepathObserved ||
                                      (trackers[agentIndex].previousRepathFailures >= 10 && curRepathFailures == 0) ||
                                      (agent.currentWaypointIndex == 0 &&
                                       (wp - trackers[agentIndex].cornerStuckWaypoint).LengthSquared() > 0.25f);
                if (repathResolved)
                {
                    cornerStuckResolvedByRepath++;
                }

                CorrectnessAnomaly anomaly = new CorrectnessAnomaly();
                anomaly.category = "agent_corner_stuck";
                anomaly.sceneName = sceneName;
                anomaly.step = step;
                anomaly.severity = (float)durSteps;
                anomaly.detail = "agent=" + agentIndex.ToString(CultureInfo.InvariantCulture) +
                                 " unit=" + agent.unitIndex.ToString(CultureInfo.InvariantCulture) +
                                 " duration_steps=" + durSteps.ToString(CultureInfo.InvariantCulture) +
                                 " repath_resolved=" + (repathResolved ? "1" : "0") +
                                 " repath_failures=" + curRepathFailures.ToString(CultureInfo.InvariantCulture) +
                                 " density=" + agent.density.ToString(CultureInfo.InvariantCulture) +
                                 " pos=(" + pos.x.ToString(CultureInfo.InvariantCulture) + "," + pos.y.ToString(CultureInfo.InvariantCulture) +
                                 ") wp=(" + trackers[agentIndex].cornerStuckWaypoint.x.ToString(CultureInfo.InvariantCulture) + "," +
                                 trackers[agentIndex].cornerStuckWaypoint.y.ToString(CultureInfo.InvariantCulture) + ")";
                anomalies.Add(anomaly);
            }

            trackers[agentIndex].inCornerStuck = false;
            trackers[agentIndex].cornerStuckStreak = 0;
            trackers[agentIndex].cornerStuckStartStep = -1;
            trackers[agentIndex].cornerStuckRepathObserved = false;
        }

        public void SampleStep(
            NavigationSystem navigationSystem,
            DebugCorrectnessPathfinding pathfindingAnalyzer,
            CorrectnessConfig config,
            string sceneName,
            int step,
            int stepStride,
            float delta,
            CorrectnessPathfindingReport pathfindingReport,
            List<CorrectnessAnomaly> anomalies,
            CorrectnessStepSnapshot outSnapshot)
        {
            stepsObserved++;
            bool navMeshChangedThisSample =
                (lastSampledNavMeshBuildCount != -1 &&
                 navigationSystem.navMeshBuildCount != lastSampledNavMeshBuildCount);
            int agentsCount = navigationSystem.agents.Count;
            int typesCount = navigationSystem.agentTypes.Count;
            int windowCap = config.slidingWindowSteps > 2 ? config.slidingWindowSteps : 2;

            if (trackers.Count != agentsCount)
            {
                int previousCount = trackers.Count;
                if (agentsCount < previousCount)
                {
                    trackers.RemoveRange(agentsCount, previousCount - agentsCount);
                }
                else
                {
                    for (int i = previousCount; i < agentsCount; i++)
                    {
                        trackers.Add(new CorrectnessAgentTracker());
                    }
                }
                activePairs.Clear();
                if (agentsCount > previousCount)
                {
                    for (int i = previousCount; i < agentsCount; i++)
                    {
                        trackers[i] = new CorrectnessAgentTracker();
                        trackers[i].trackedUnitIndex = navigationSystem.agents[i].unitIndex;
                        trackers[i].trackedDestination = navigationSystem.agents[i].destination;
                        trackers[i].hasTrackedDestination = true;
                        trackers[i].windowPositions.Resize(windowCap, Float2.Zero());
                        trackers[i].windowVelocities.Resize(windowCap, Float2.Zero());
                    }
                }
                else if (agentsCount < previousCount)
                {
                    for (int i = 0; i < agentsCount; i++)
                    {
                        trackers[i].previousHadPath = false;
                        trackers[i].prematureCancelReported = false;
                        trackers[i].searchPathLaterReachableStreak = 0;
                    }
                }
            }
            else
            {
                for (int i = 0; i < agentsCount; i++)
                {
                    if (trackers[i].windowPositions.Count != windowCap)
                    {
                        trackers[i].windowPositions.Resize(windowCap, Float2.Zero());
                        trackers[i].windowVelocities.Resize(windowCap, Float2.Zero());
                        trackers[i].windowHead = 0;
                        trackers[i].windowCount = 0;
                    }
                }
            }

            for (int i = 0; i < agentsCount; i++)
            {
                int curUnitIdx = navigationSystem.agents[i].unitIndex;
                if (trackers[i].hasPrevious &&
                    curUnitIdx != -1 &&
                    trackers[i].trackedUnitIndex != -1 &&
                    trackers[i].trackedUnitIndex != curUnitIdx)
                {
                    CloseCornerStuckEpisode(
                        i,
                        navigationSystem.agents[i],
                        navigationSystem.agentPositions[i],
                        trackers[i].cornerStuckWaypoint,
                        navigationSystem.agents[i].pathMovementFailuresCount,
                        step,
                        stepStride,
                        sceneName,
                        anomalies);
                    trackers[i] = new CorrectnessAgentTracker();
                    trackers[i].trackedUnitIndex = curUnitIdx;
                    trackers[i].trackedDestination = navigationSystem.agents[i].destination;
                    trackers[i].hasTrackedDestination = true;
                    trackers[i].windowPositions.Resize(windowCap, Float2.Zero());
                    trackers[i].windowVelocities.Resize(windowCap, Float2.Zero());
                }
                else if (trackers[i].hasTrackedDestination &&
                         (navigationSystem.agents[i].destination - trackers[i].trackedDestination).LengthSquared() > 0.25f)
                {
                    if (navigationSystem.agents[i].followingPath || navigationSystem.agents[i].destinationUpdateNeeded)
                    {
                        CloseCornerStuckEpisode(
                            i,
                            navigationSystem.agents[i],
                            navigationSystem.agentPositions[i],
                            trackers[i].cornerStuckWaypoint,
                            navigationSystem.agents[i].pathMovementFailuresCount,
                            step,
                            stepStride,
                            sceneName,
                            anomalies);
                        trackers[i].arrived = false;
                        trackers[i].hasPreviousForwardMotion = false;
                        trackers[i].lateralWobbleSteps = 0;
                        trackers[i].windowHead = 0;
                        trackers[i].windowCount = 0;
                    }
                    trackers[i].previousHadPath = false;
                    trackers[i].prematureCancelReported = false;
                    trackers[i].searchPathLaterReachableStreak = 0;
                    trackers[i].trackedDestination = navigationSystem.agents[i].destination;
                }
            }

            stepAgentOverlapped.Resize(agentsCount);
            stepAgentSevereOverlapped.Resize(agentsCount);
            for (int i = 0; i < agentsCount; i++)
            {
                stepAgentOverlapped[i] = 0;
                stepAgentSevereOverlapped[i] = 0;
            }

            float maxAnyRadius = navigationSystem.largestAgentRadius;
            for (int t = 0; t < typesCount; t++)
            {
                if (navigationSystem.agentTypes[t].radius > maxAnyRadius)
                {
                    maxAnyRadius = navigationSystem.agentTypes[t].radius;
                }
            }

            // Pairwise collision & near-field interaction analysis using 3x3 spatial hash
            double stepPenetrationSum = 0.0;
            int stepOverlapPairs = 0;
            double stepClosingSpeedSum = 0.0;
            int stepClosingEvents = 0;

            if (agentsCount >= 2)
            {
                float cellSize = MathUtils.Max(1.0f, 3.0f * (navigationSystem.largestAgentRadius + maxAnyRadius));
                BuildSpatialHash(navigationSystem.agentPositions, navigationSystem.agents, navigationSystem.agentTypes, cellSize);

                for (int i = 0; i < agentsCount; i++)
                {
                    int typeI = navigationSystem.agents[i].agentTypeIndex;
                    bool staticI = (typeI >= 0 && typeI < typesCount) ? navigationSystem.agentTypes[typeI].isStatic : true;
                    bool softI = (typeI >= 0 && typeI < typesCount) ? navigationSystem.agentTypes[typeI].softLocalAvoidance : false;
                    if (!(staticI && softI))
                    {
                        float radiusI = (typeI >= 0 && typeI < typesCount) ? navigationSystem.agentTypes[typeI].radius : 0.5f;
                        Float2 posI = navigationSystem.agentPositions[i];
                        Float2 velI = navigationSystem.agents[i].finalVelocity;
                        float speedI = staticI ? 0.0f : navigationSystem.agents[i].speed;

                        int cellX = spatialAgentCellX[i];
                        int cellY = spatialAgentCellY[i];

                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int targetCx = cellX + dx;
                            for (int dy = -1; dy <= 1; dy++)
                            {
                                int targetCy = cellY + dy;
                                int bucket = HashCell(targetCx, targetCy, spatialBucketMask);
                                int j = spatialCellHeads[bucket];
                                int chainSteps = 0;

                                while (j != -1)
                                {
                                    if (chainSteps >= agentsCount || j < 0 || j >= agentsCount)
                                    {
                                        Debug.Log("DebugCorrectnessAgents spatial grid chain limit reached");
                                        break;
                                    }
                                    chainSteps++;
                                    if (j > i &&
                                        spatialAgentCellX[j] == targetCx &&
                                        spatialAgentCellY[j] == targetCy)
                                    {
                                        int typeJ = navigationSystem.agents[j].agentTypeIndex;
                                        bool staticJ = (typeJ >= 0 && typeJ < typesCount) ? navigationSystem.agentTypes[typeJ].isStatic : true;
                                        bool softJ = (typeJ >= 0 && typeJ < typesCount) ? navigationSystem.agentTypes[typeJ].softLocalAvoidance : false;
                                        if ((!staticI || !staticJ) && !(staticJ && softJ))
                                        {
                                            float radiusJ = (typeJ >= 0 && typeJ < typesCount) ? navigationSystem.agentTypes[typeJ].radius : 0.5f;
                                            float radiiSum = radiusI + radiusJ;
                                            float nearFieldDist = 3.0f * radiiSum;
                                            Float2 rel = posI - navigationSystem.agentPositions[j];
                                            float distSqr = rel.LengthSquared();

                                            if (distSqr < nearFieldDist * nearFieldDist)
                                            {
                                                float dist = MathUtils.Sqrt(distSqr);
                                                Float2 normal = dist > 1e-5f ? new Float2(rel.x / dist, rel.y / dist) : new Float2(1.0f, 0.0f);
                                                Float2 velJ = navigationSystem.agents[j].finalVelocity;
                                                float speedJ = staticJ ? 0.0f : navigationSystem.agents[j].speed;
                                                float maxClosingStep = (speedI + speedJ) * delta;
                                                float closingStep = Float2.Dot(velJ - velI, normal);
                                                float closingRatio = maxClosingStep > 1e-6f
                                                    ? MathUtils.Clamp(closingStep / maxClosingStep, 0.0f, 1.5f)
                                                    : 0.0f;

                                                ulong pairKey = ((ulong)i << 32) | (ulong)(uint)j;
                                                byte prevState = 0;
                                                byte foundState;
                                                if (activePairs.TryGetValue(pairKey, out foundState))
                                                {
                                                    prevState = foundState;
                                                }

                                                bool isOverlapping = (dist < radiiSum);
                                                bool wasOverlapping = (prevState & 1) != 0;
                                                bool inNearField = (prevState & 2) != 0;
                                                bool hadOverlapInNearField = (prevState & 4) != 0;

                                                if (!inNearField && closingRatio > 0.1f)
                                                {
                                                    inNearField = true;
                                                    nearFieldEncounters++;
                                                }

                                                if (isOverlapping)
                                                {
                                                    if (inNearField)
                                                    {
                                                        hadOverlapInNearField = true;
                                                    }
                                                    float penRatio = (radiiSum - dist) / (radiiSum > 1e-5f ? radiiSum : 1.0f);
                                                    overlappingPairSteps++;
                                                    stepOverlapPairs++;
                                                    stepPenetrationSum += penRatio;
                                                    penetrationSum += penRatio;
                                                    penetrationMax = MathUtils.Max(penetrationMax, penRatio);
                                                    AddReservoirSample(penetrationSamples, ref penetrationSamplesSeen, maxReservoirSamples, penRatio);

                                                    if (!staticI)
                                                    {
                                                        stepAgentOverlapped[i] = 1;
                                                    }
                                                    if (!staticJ)
                                                    {
                                                        stepAgentOverlapped[j] = 1;
                                                    }

                                                    if (penRatio > 0.25f)
                                                    {
                                                        severeOverlapPairSteps++;
                                                        if (!staticI)
                                                        {
                                                            stepAgentSevereOverlapped[i] = 1;
                                                        }
                                                        if (!staticJ)
                                                        {
                                                            stepAgentSevereOverlapped[j] = 1;
                                                        }
                                                    }

                                                    if (!wasOverlapping)
                                                    {
                                                        contactOnsetEvents++;
                                                        stepClosingEvents++;
                                                        stepClosingSpeedSum += closingRatio;
                                                        closingSpeedSum += closingRatio;
                                                        closingSpeedMax = MathUtils.Max(closingSpeedMax, closingRatio);
                                                        AddReservoirSample(closingSpeedSamples, ref closingSpeedSamplesSeen, maxReservoirSamples, closingRatio);

                                                        if (closingRatio >= 0.70f)
                                                        {
                                                            highSpeedImpactEvents++;
                                                            CorrectnessAnomaly anomaly = new CorrectnessAnomaly();
                                                            anomaly.category = "high_speed_collision";
                                                            anomaly.sceneName = sceneName;
                                                            anomaly.step = step;
                                                            anomaly.severity = closingRatio + penRatio;
                                                            anomaly.detail = "agents=(" + i.ToString(CultureInfo.InvariantCulture) + "," + j.ToString(CultureInfo.InvariantCulture) +
                                                                             ") closing_ratio=" + closingRatio.ToString(CultureInfo.InvariantCulture) +
                                                                             " pen_ratio=" + penRatio.ToString(CultureInfo.InvariantCulture) +
                                                                             " pos=(" + posI.x.ToString(CultureInfo.InvariantCulture) + "," + posI.y.ToString(CultureInfo.InvariantCulture) + ")";
                                                            anomalies.Add(anomaly);
                                                        }
                                                    }
                                                }

                                                byte newState = 8;
                                                if (isOverlapping)
                                                {
                                                    newState |= 1;
                                                }
                                                if (inNearField)
                                                {
                                                    newState |= 2;
                                                }
                                                if (hadOverlapInNearField)
                                                {
                                                    newState |= 4;
                                                }
                                                activePairs[pairKey] = newState;
                                            }
                                        }
                                    }
                                    j = spatialAgentNext[j];
                                }
                            }
                        }
                    }
                }

                // Expire pairs no longer within 3 * (r_a + r_b)
                expiredPairKeys.Clear();
                retainedPairKeys.Clear();
                retainedPairStates.Clear();
                foreach (KeyValuePair<ulong, byte> kvp in activePairs)
                {
                    if ((kvp.Value & 8) == 0)
                    {
                        if ((kvp.Value & 2) != 0 && (kvp.Value & 4) == 0)
                        {
                            nearFieldCleanPasses++;
                        }
                        expiredPairKeys.Add(kvp.Key);
                    }
                    else
                    {
                        retainedPairKeys.Add(kvp.Key);
                        retainedPairStates.Add((byte)(kvp.Value & ~8));
                    }
                }
                int expiredCount = expiredPairKeys.Count;
                for (int e = 0; e < expiredCount; e++)
                {
                    activePairs.Remove(expiredPairKeys[e]);
                }
                int retainedCount = retainedPairKeys.Count;
                for (int r = 0; r < retainedCount; r++)
                {
                    activePairs[retainedPairKeys[r]] = retainedPairStates[r];
                }
            }

            // Per-agent motion, shaking, freeze, navmesh invariant, and live path checks
            int stepDynamicAgents = 0;
            int stepOverlappedAgents = 0;
            int stepSevereOverlappedAgents = 0;
            int stepShakingAgents = 0;
            int stepFrozenAgents = 0;
            int stepActiveWindowAgents = 0;
            int stepArrivedAgents = 0;
            int stepUnwalkableAgents = 0;
            int liveChecksThisStep = 0;
            float radToDeg = 180.0f / MathUtils.PI;

            for (int i = 0; i < agentsCount; i++)
            {
                int typeI = navigationSystem.agents[i].agentTypeIndex;
                bool isStatic = (typeI >= 0 && typeI < typesCount) ? navigationSystem.agentTypes[typeI].isStatic : true;

                if (!isStatic)
                {
                    stepDynamicAgents++;
                    totalAgentStepSamples++;

                    if (stepAgentOverlapped[i] != 0)
                    {
                        overlappingAgentSteps++;
                        stepOverlappedAgents++;
                    }
                    if (stepAgentSevereOverlapped[i] != 0)
                    {
                        severeOverlappingAgentSteps++;
                        stepSevereOverlappedAgents++;
                    }

                    Float2 pos = navigationSystem.agentPositions[i];
                    Float2 vel = navigationSystem.agents[i].finalVelocity;
                    float expectedStepDist = navigationSystem.agents[i].speed * delta;

                    if (!navigationSystem.navMesh.worldBounds.IsInside(pos))
                    {
                        agentsOutsideWorldBoundsSteps++;
                    }
                    if (navigationSystem.navMesh.FindUnwalkableTriangleForPoint(pos) != -1)
                    {
                        agentsInUnwalkableTriangleSteps++;
                        stepUnwalkableAgents++;
                        if (trackers[i].unwalkableCause == 0)
                        {
                            if (!trackers[i].hasPrevious)
                            {
                                trackers[i].unwalkableCause = 1;
                            }
                            else if (navMeshChangedThisSample)
                            {
                                trackers[i].unwalkableCause = 2;
                            }
                            else
                            {
                                trackers[i].unwalkableCause = 3;
                            }
                        }

                        if (trackers[i].unwalkableCause == 1)
                        {
                            agentsInUnwalkableOnSpawnSteps++;
                        }
                        else if (trackers[i].unwalkableCause == 2)
                        {
                            agentsInUnwalkableAfterNavMeshChangeSteps++;
                        }
                        else
                        {
                            agentsInUnwalkableWallSqueezeSteps++;
                            CorrectnessAnomaly anomaly = new CorrectnessAnomaly();
                            anomaly.category = "unwalkable_wall_squeeze";
                            anomaly.sceneName = sceneName;
                            anomaly.step = step;
                            anomaly.severity = 1.0f;
                            anomaly.detail = "agent=" + i.ToString(CultureInfo.InvariantCulture) +
                                             " following=" + (navigationSystem.agents[i].followingPath ? "1" : "0") +
                                             " wall_steps=" + navigationSystem.agents[i].wallContactSteps.ToString(CultureInfo.InvariantCulture) +
                                             " pos=(" + pos.x.ToString(CultureInfo.InvariantCulture) + "," + pos.y.ToString(CultureInfo.InvariantCulture) + ")";
                            anomalies.Add(anomaly);
                        }
                    }
                    else
                    {
                        trackers[i].unwalkableCause = 0;
                    }

                    // Arrival detection
                    Float2 toDest = navigationSystem.agents[i].destination - pos;
                    float distToDest = toDest.Length();
                    if (!trackers[i].arrived)
                    {
                        if (distToDest <= config.arrivalDistanceTolerance ||
                            (!navigationSystem.agents[i].followingPath &&
                             !navigationSystem.agents[i].destinationUpdateNeeded &&
                             !navigationSystem.agents[i].searchPathLater &&
                             distToDest <= config.arrivalDistanceTolerance * 1.5f))
                        {
                            trackers[i].arrived = true;
                            trackers[i].arrivalStep = step;
                        }
                    }
                    if (trackers[i].arrived)
                    {
                        stepArrivedAgents++;
                    }

                    bool hasPathNow = navigationSystem.HasPath(i);
                    Float2 dest = navigationSystem.agents[i].destination;
                    float agentRadius = (typeI >= 0 && typeI < typesCount) ? navigationSystem.agentTypes[typeI].radius : 0.5f;
                    float cancelDistThresh = MathUtils.Max(config.arrivalDistanceTolerance * 1.5f, 2.0f);
                    float strideF = (float)(stepStride > 0 ? stepStride : 1);
                    float jumpLimit = MathUtils.Max(2.0f, expectedStepDist * strideF * 3.0f);
                    bool slotJumped = trackers[i].hasPrevious &&
                                      ((pos - trackers[i].previousPosition).LengthSquared() > jumpLimit * jumpLimit);

                    if (trackers[i].hasPrevious &&
                        trackers[i].previousHadPath &&
                        !hasPathNow &&
                        !trackers[i].prematureCancelReported &&
                        !trackers[i].arrived &&
                        !slotJumped &&
                        distToDest > cancelDistThresh)
                    {
                        if (!navigationSystem.navMesh.IsDestinationUnreachableOrUnwalkable(pos, dest))
                        {
                            Float2 pulledDest = dest;
                            if (distToDest > 1e-4f)
                            {
                                float pullDist = MathUtils.Min(0.05f, distToDest * 0.25f);
                                pulledDest = dest - new Float2(toDest.x / distToDest, toDest.y / distToDest) * pullDist;
                            }
                            bool hasLosToDest = navigationSystem.navMesh.CanPointsBeReachedInStraightLine(pos, pulledDest);
                            bool isCrowdSettled = hasLosToDest &&
                                                  HasSettledSameDestinationNeighbor(i, agentRadius, pos, dest, navigationSystem);
                            if (!isCrowdSettled)
                            {
                                prematurePathCancellationEvents++;
                                trackers[i].prematureCancelReported = true;
                                if (anomalies.Count < 2000)
                                {
                                    CorrectnessAnomaly anomaly = new CorrectnessAnomaly();
                                    anomaly.category = "agent_premature_path_cancel";
                                    anomaly.sceneName = sceneName;
                                    anomaly.step = step;
                                    anomaly.severity = distToDest;
                                    anomaly.detail = "agent=" + i.ToString(CultureInfo.InvariantCulture) +
                                                     " unit=" + navigationSystem.agents[i].unitIndex.ToString(CultureInfo.InvariantCulture) +
                                                     " dist=" + distToDest.ToString(CultureInfo.InvariantCulture) +
                                                     " pos=(" + pos.x.ToString(CultureInfo.InvariantCulture) + "," + pos.y.ToString(CultureInfo.InvariantCulture) +
                                                     ") dest=(" + dest.x.ToString(CultureInfo.InvariantCulture) + "," + dest.y.ToString(CultureInfo.InvariantCulture) + ")";
                                    anomalies.Add(anomaly);
                                }
                            }
                        }
                    }

                    if (navigationSystem.agents[i].searchPathLater &&
                        !trackers[i].arrived &&
                        distToDest > config.arrivalDistanceTolerance)
                    {
                        if (!navigationSystem.navMesh.IsDestinationUnreachableOrUnwalkable(pos, dest))
                        {
                            searchPathLaterReachableSteps++;
                            trackers[i].searchPathLaterReachableStreak++;
                            if (trackers[i].searchPathLaterReachableStreak == 5)
                            {
                                searchPathLaterStuckEpisodes++;
                                if (anomalies.Count < 2000)
                                {
                                    CorrectnessAnomaly anomaly = new CorrectnessAnomaly();
                                    anomaly.category = "agent_search_path_later_stuck";
                                    anomaly.sceneName = sceneName;
                                    anomaly.step = step;
                                    anomaly.severity = distToDest;
                                    anomaly.detail = "agent=" + i.ToString(CultureInfo.InvariantCulture) +
                                                     " unit=" + navigationSystem.agents[i].unitIndex.ToString(CultureInfo.InvariantCulture) +
                                                     " dist=" + distToDest.ToString(CultureInfo.InvariantCulture) +
                                                     " pos=(" + pos.x.ToString(CultureInfo.InvariantCulture) + "," + pos.y.ToString(CultureInfo.InvariantCulture) +
                                                     ") dest=(" + dest.x.ToString(CultureInfo.InvariantCulture) + "," + dest.y.ToString(CultureInfo.InvariantCulture) + ")";
                                    anomalies.Add(anomaly);
                                }
                            }
                        }
                        else
                        {
                            trackers[i].searchPathLaterReachableStreak = 0;
                        }
                    }
                    else
                    {
                        trackers[i].searchPathLaterReachableStreak = 0;
                    }

                    trackers[i].previousHadPath = hasPathNow;
                    if (hasPathNow)
                    {
                        trackers[i].prematureCancelReported = false;
                    }

                    // Repath failure counter delta
                    int curRepathFailures = navigationSystem.agents[i].pathMovementFailuresCount;
                    if (curRepathFailures > trackers[i].previousRepathFailures)
                    {
                        repathFailureTriggers += (curRepathFailures - trackers[i].previousRepathFailures);
                    }

                    // Area 5: Obstacle-corner snagging check (current waypoint LOS blocked + low forward progress)
                    if (navigationSystem.navMesh.worldBounds.IsInside(pos) &&
                        navigationSystem.agents[i].followingPath &&
                        !trackers[i].arrived &&
                        navigationSystem.agents[i].currentWaypointIndex >= 0 &&
                        navigationSystem.agents[i].currentWaypointIndex < navigationSystem.agents[i].waypoints.Count)
                    {
                        Float2 wp = navigationSystem.agents[i].waypoints[navigationSystem.agents[i].currentWaypointIndex];
                        Float2 toWp = wp - pos;
                        float distToWp = toWp.Length();
                        float forwardTowardWp = distToWp > 1e-4f
                            ? Float2.Dot(vel, new Float2(toWp.x / distToWp, toWp.y / distToWp))
                            : expectedStepDist;

                        if (trackers[i].inCornerStuck &&
                            ((curRepathFailures < trackers[i].previousRepathFailures && trackers[i].previousRepathFailures >= 5) ||
                             (wp - trackers[i].cornerStuckWaypoint).LengthSquared() > 0.25f))
                        {
                            trackers[i].cornerStuckRepathObserved = true;
                        }

                        bool candidateForLos = distToWp > 1.0f &&
                                               (forwardTowardWp < 0.35f * expectedStepDist ||
                                                curRepathFailures > 0 ||
                                                trackers[i].inCornerStuck);
                        bool currentlySnagged = false;
                        if (candidateForLos)
                        {
                            Float2 dirToWp = new Float2(toWp.x / distToWp, toWp.y / distToWp);
                            Float2 wpPulled = wp - dirToWp * 0.05f;
                            bool losBlocked = !navigationSystem.navMesh.CanPointsBeReachedInStraightLine(pos, wpPulled);
                            if (losBlocked && (forwardTowardWp < 0.45f * expectedStepDist || curRepathFailures > 0))
                            {
                                currentlySnagged = true;
                            }
                        }

                        if (currentlySnagged)
                        {
                            cornerStuckAgentSteps++;
                            if (!trackers[i].inCornerStuck)
                            {
                                trackers[i].inCornerStuck = true;
                                trackers[i].cornerStuckStartStep = step;
                                trackers[i].cornerStuckWaypoint = wp;
                                trackers[i].cornerStuckRepathObserved = false;
                            }
                            trackers[i].cornerStuckStreak++;
                        }
                        else if (trackers[i].inCornerStuck)
                        {
                            CloseCornerStuckEpisode(
                                i,
                                navigationSystem.agents[i],
                                pos,
                                wp,
                                curRepathFailures,
                                step,
                                stepStride,
                                sceneName,
                                anomalies);
                        }
                    }
                    else if (trackers[i].inCornerStuck)
                    {
                        CloseCornerStuckEpisode(
                            i,
                            navigationSystem.agents[i],
                            pos,
                            navigationSystem.agents[i].destination,
                            curRepathFailures,
                            step,
                            stepStride,
                            sceneName,
                            anomalies);
                    }

                    trackers[i].previousRepathFailures = curRepathFailures;

                    // Live path suboptimality & boundary-detour check when path updates
                    int liveInterval = config.livePathCheckStepInterval > 0 ? config.livePathCheckStepInterval : 1;
                    int wpCount = navigationSystem.agents[i].waypoints.Count;
                    int currentWpIdx = navigationSystem.agents[i].currentWaypointIndex;
                    if (navigationSystem.agents[i].followingPath &&
                        wpCount > 0 &&
                        currentWpIdx >= 0 &&
                        currentWpIdx < wpCount)
                    {
                        Float2 firstWp = navigationSystem.agents[i].waypoints[0];
                        bool changed = !trackers[i].hasCheckedPath ||
                                       trackers[i].lastCheckedWaypointCount != wpCount ||
                                       (trackers[i].lastCheckedDestination - navigationSystem.agents[i].destination).LengthSquared() > 1e-4f ||
                                       (trackers[i].lastCheckedFirstWaypoint - firstWp).LengthSquared() > 1e-4f;
                        if (changed)
                        {
                            trackers[i].hasCheckedPath = true;
                            trackers[i].lastCheckedWaypointCount = wpCount;
                            trackers[i].lastCheckedDestination = navigationSystem.agents[i].destination;
                            trackers[i].lastCheckedFirstWaypoint = firstWp;

                            List<Float2> remainingWaypoints = new List<Float2>(wpCount - currentWpIdx);
                            for (int k = currentWpIdx; k < wpCount; k++)
                            {
                                remainingWaypoints.Add(navigationSystem.agents[i].waypoints[k]);
                            }

                            if ((step == 1 || (step % liveInterval) == 0) &&
                                liveChecksThisStep < 4 &&
                                livePathsCheckedThisScene < config.maxLivePathChecksPerScene)
                            {
                                liveChecksThisStep++;
                                livePathsCheckedThisScene++;

                                pathfindingAnalyzer.EvaluateQuery(
                                    pos,
                                    navigationSystem.agents[i].destination,
                                    true,
                                    i,
                                    remainingWaypoints,
                                    navigationSystem.navMesh,
                                    navigationSystem.navMeshBuildCount,
                                    config,
                                    sceneName,
                                    step,
                                    pathfindingReport,
                                    anomalies);
                            }
                            else
                            {
                                if (DebugCorrectnessPathfinding.HasBoundaryDetourWaypoint(
                                        pos,
                                        navigationSystem.agents[i].destination,
                                        remainingWaypoints,
                                        navigationSystem.navMesh))
                                {
                                    pathfindingReport.boundaryDetourWaypointsCount++;
                                    if (anomalies.Count < 2000)
                                    {
                                        CorrectnessAnomaly anomaly = new CorrectnessAnomaly();
                                        anomaly.category = "path_boundary_detour";
                                        anomaly.sceneName = sceneName;
                                        anomaly.step = step;
                                        anomaly.severity = 8.0f;
                                        anomaly.detail = "live agent=" + i.ToString(CultureInfo.InvariantCulture) +
                                                         " start=(" + pos.x.ToString(CultureInfo.InvariantCulture) + "," + pos.y.ToString(CultureInfo.InvariantCulture) +
                                                         ") target=(" + navigationSystem.agents[i].destination.x.ToString(CultureInfo.InvariantCulture) + "," + navigationSystem.agents[i].destination.y.ToString(CultureInfo.InvariantCulture) + ")";
                                        anomalies.Add(anomaly);
                                    }
                                }
                            }
                        }
                    }

                    // Step-to-step direction reversal & angular jitter (only while actively trying to move)
                    if (navigationSystem.agents[i].followingPath && !trackers[i].arrived && trackers[i].hasPrevious)
                    {
                        float minVel = 0.15f * expectedStepDist;
                        float curLen = vel.Length();
                        float prevLen = trackers[i].previousVelocity.Length();
                        if (curLen > minVel && prevLen > minVel)
                        {
                            directionMotionSamples++;
                            float dotV = Float2.Dot(vel, trackers[i].previousVelocity);
                            if (dotV < 0.0f)
                            {
                                directionReversalEvents++;
                            }
                            float crossV = MathUtils.Abs(vel.Cross(trackers[i].previousVelocity));
                            float angleDeg = MathUtils.Atan2(crossV, dotV) * radToDeg;
                            angularJitterSum += angleDeg;
                            AddReservoirSample(angularJitterSamples, ref angularJitterSamplesSeen, maxReservoirSamples, angleDeg);
                        }

                        if (navigationSystem.agents[i].density > config.denseCrowdDensityThreshold &&
                            expectedStepDist > 1e-6f)
                        {
                            Float2 desiredDir = navigationSystem.agents[i].pathVelocity;
                            if (desiredDir.LengthSquared() > 1e-6f)
                            {
                                denseCrowdSamples++;
                                float forwardProgress = Float2.Dot(vel, desiredDir.Normalized()) / expectedStepDist;
                                denseCrowdProgressSum += forwardProgress;
                            }
                        }

                        bool recordedForwardMotion = false;
                        if (stepAgentOverlapped[i] == 0 &&
                            wpCount > 0 &&
                            currentWpIdx >= 0 &&
                            currentWpIdx < wpCount &&
                            expectedStepDist > 1e-6f)
                        {
                            Float2 toWp = navigationSystem.agents[i].waypoints[currentWpIdx] - pos;
                            float toWpLen = toWp.Length();
                            if (toWpLen > 0.25f)
                            {
                                Float2 pathDir = toWp / toWpLen;
                                float forwardSpeed = Float2.Dot(vel, pathDir);
                                if (forwardSpeed > 0.35f * expectedStepDist)
                                {
                                    float lateralSpeed = vel.Cross(pathDir);
                                    if (trackers[i].hasPreviousForwardMotion &&
                                        Float2.Dot(trackers[i].previousPathDirection, pathDir) > 0.95f)
                                    {
                                        forwardMotionSamples++;
                                        float latThresh = 0.15f * expectedStepDist;
                                        if (MathUtils.Abs(lateralSpeed) > latThresh &&
                                            MathUtils.Abs(trackers[i].previousLateralSpeed) > latThresh &&
                                            (lateralSpeed * trackers[i].previousLateralSpeed) < 0.0f)
                                        {
                                            lateralWobbleEvents++;
                                            trackers[i].lateralWobbleSteps++;
                                            if (trackers[i].lateralWobbleSteps == 3 && anomalies.Count < 2000)
                                            {
                                                CorrectnessAnomaly anomaly = new CorrectnessAnomaly();
                                                anomaly.category = "agent_lateral_wobble";
                                                anomaly.sceneName = sceneName;
                                                anomaly.step = step;
                                                anomaly.severity = MathUtils.Abs(lateralSpeed) / expectedStepDist;
                                                anomaly.detail = "agent=" + i.ToString(CultureInfo.InvariantCulture) +
                                                                 " lat=" + lateralSpeed.ToString(CultureInfo.InvariantCulture) +
                                                                 " prev_lat=" + trackers[i].previousLateralSpeed.ToString(CultureInfo.InvariantCulture) +
                                                                 " pos=(" + pos.x.ToString(CultureInfo.InvariantCulture) + "," + pos.y.ToString(CultureInfo.InvariantCulture) + ")";
                                                anomalies.Add(anomaly);
                                            }
                                        }
                                    }
                                    trackers[i].previousPathDirection = pathDir;
                                    trackers[i].previousLateralSpeed = lateralSpeed;
                                    trackers[i].hasPreviousForwardMotion = true;
                                    recordedForwardMotion = true;
                                }
                            }
                        }
                        if (!recordedForwardMotion)
                        {
                            trackers[i].hasPreviousForwardMotion = false;
                        }
                    }
                    else
                    {
                        trackers[i].hasPreviousForwardMotion = false;
                    }

                    trackers[i].previousPosition = pos;
                    trackers[i].previousVelocity = vel;
                    trackers[i].hasPrevious = true;
                    trackers[i].stepsTracked++;

                    // Sliding window shaking vs frozen check
                    int head = trackers[i].windowHead;
                    trackers[i].windowPositions[head] = pos;
                    trackers[i].windowVelocities[head] = vel;
                    trackers[i].windowHead = (head + 1) % windowCap;
                    if (trackers[i].windowCount < windowCap)
                    {
                        trackers[i].windowCount++;
                    }

                    if (navigationSystem.agents[i].followingPath &&
                        !trackers[i].arrived &&
                        trackers[i].windowCount >= windowCap &&
                        expectedStepDist > 1e-6f)
                    {
                        windowActiveSamples++;
                        stepActiveWindowAgents++;

                        int oldest = trackers[i].windowHead;
                        Float2 prevWPos = trackers[i].windowPositions[oldest];
                        Float2 newestWPos = trackers[i].windowPositions[(trackers[i].windowHead + windowCap - 1) % windowCap];
                        float netDisp = (newestWPos - prevWPos).Length();

                        float pathLen = 0.0f;
                        int reversalsInWindow = 0;
                        int reversalPairsInWindow = 0;
                        float minVel = 0.15f * expectedStepDist;

                        for (int k = 1; k < windowCap; k++)
                        {
                            int idxPrev = (oldest + k - 1) % windowCap;
                            int idxCurr = (oldest + k) % windowCap;
                            pathLen += (trackers[i].windowPositions[idxCurr] - trackers[i].windowPositions[idxPrev]).Length();

                            Float2 va = trackers[i].windowVelocities[idxPrev];
                            Float2 vb = trackers[i].windowVelocities[idxCurr];
                            if (va.Length() > minVel && vb.Length() > minVel)
                            {
                                reversalPairsInWindow++;
                                if (Float2.Dot(va, vb) < 0.0f)
                                {
                                    reversalsInWindow++;
                                }
                            }
                        }

                        int stride = stepStride > 0 ? stepStride : 1;
                        float expectedWindowDisp = (float)(windowCap - 1) * expectedStepDist * (float)stride;
                        float dispEff = pathLen > 1e-4f ? MathUtils.Clamp(netDisp / pathLen, 0.0f, 1.0f) : 1.0f;
                        if (pathLen > 0.1f * expectedWindowDisp)
                        {
                            dispEfficiencySum += dispEff;
                            AddReservoirSample(dispEfficiencySamples, ref dispEfficiencySamplesSeen, maxReservoirSamples, dispEff);
                        }

                        float revFrac = reversalPairsInWindow > 0
                            ? (float)reversalsInWindow / (float)reversalPairsInWindow
                            : 0.0f;

                        bool isShaking = (pathLen > 0.25f * expectedWindowDisp) &&
                                         (dispEff < 0.35f || revFrac > 0.25f);
                        bool isFrozen = (!isShaking) &&
                                        (netDisp < 0.10f * expectedWindowDisp) &&
                                        (pathLen < 0.25f * expectedWindowDisp);

                        if (isShaking)
                        {
                            shakingAgentSteps++;
                            stepShakingAgents++;
                            trackers[i].shakingSteps++;
                            if (trackers[i].shakingSteps == windowCap)
                            {
                                CorrectnessAnomaly anomaly = new CorrectnessAnomaly();
                                anomaly.category = "agent_shaking";
                                anomaly.sceneName = sceneName;
                                anomaly.step = step;
                                anomaly.severity = (1.0f - dispEff) + revFrac;
                                anomaly.detail = "agent=" + i.ToString(CultureInfo.InvariantCulture) +
                                                 " disp_eff=" + dispEff.ToString(CultureInfo.InvariantCulture) +
                                                 " rev_frac=" + revFrac.ToString(CultureInfo.InvariantCulture) +
                                                 " density=" + navigationSystem.agents[i].density.ToString(CultureInfo.InvariantCulture) +
                                                 " pos=(" + pos.x.ToString(CultureInfo.InvariantCulture) + "," + pos.y.ToString(CultureInfo.InvariantCulture) + ")";
                                anomalies.Add(anomaly);
                            }
                        }
                        else if (isFrozen)
                        {
                            frozenAgentSteps++;
                            stepFrozenAgents++;
                            trackers[i].frozenSteps++;
                            if (trackers[i].frozenSteps == 2 * windowCap)
                            {
                                CorrectnessAnomaly anomaly = new CorrectnessAnomaly();
                                anomaly.category = "agent_frozen";
                                anomaly.sceneName = sceneName;
                                anomaly.step = step;
                                anomaly.severity = 1.0f - (netDisp / (expectedWindowDisp > 1e-5f ? expectedWindowDisp : 1.0f));
                                anomaly.detail = "agent=" + i.ToString(CultureInfo.InvariantCulture) +
                                                 " net_disp=" + netDisp.ToString(CultureInfo.InvariantCulture) +
                                                 " expected=" + expectedWindowDisp.ToString(CultureInfo.InvariantCulture) +
                                                 " density=" + navigationSystem.agents[i].density.ToString(CultureInfo.InvariantCulture) +
                                                 " pos=(" + pos.x.ToString(CultureInfo.InvariantCulture) + "," + pos.y.ToString(CultureInfo.InvariantCulture) + ")";
                                anomalies.Add(anomaly);
                            }
                        }
                    }
                }
            }

            if (stepDynamicAgents > maxDynamicAgents)
            {
                maxDynamicAgents = stepDynamicAgents;
            }
            finalDynamicAgents = stepDynamicAgents;

            float stepArrivalFrac = stepDynamicAgents > 0
                ? (float)stepArrivedAgents / (float)stepDynamicAgents
                : 0.0f;
            if (stepsTo50PercentArrived == -1 && stepDynamicAgents > 0 && stepArrivalFrac >= 0.50f)
            {
                stepsTo50PercentArrived = step;
            }
            if (stepsTo90PercentArrived == -1 && stepDynamicAgents > 0 && stepArrivalFrac >= 0.90f)
            {
                stepsTo90PercentArrived = step;
            }

            outSnapshot.dynamicAgents = stepDynamicAgents;
            outSnapshot.overlapAgentFraction = stepDynamicAgents > 0 ? (float)stepOverlappedAgents / (float)stepDynamicAgents : 0.0f;
            outSnapshot.severeOverlapAgentFraction = stepDynamicAgents > 0 ? (float)stepSevereOverlappedAgents / (float)stepDynamicAgents : 0.0f;
            outSnapshot.meanPenetrationRatio = stepOverlapPairs > 0 ? (float)(stepPenetrationSum / (double)stepOverlapPairs) : 0.0f;
            outSnapshot.meanClosingSpeedRatio = stepClosingEvents > 0 ? (float)(stepClosingSpeedSum / (double)stepClosingEvents) : 0.0f;
            outSnapshot.shakingFraction = stepActiveWindowAgents > 0 ? (float)stepShakingAgents / (float)stepActiveWindowAgents : 0.0f;
            outSnapshot.frozenFraction = stepActiveWindowAgents > 0 ? (float)stepFrozenAgents / (float)stepActiveWindowAgents : 0.0f;
            outSnapshot.arrivalFraction = stepArrivalFrac;
            outSnapshot.unwalkableAgents = stepUnwalkableAgents;
            lastSampledNavMeshBuildCount = navigationSystem.navMeshBuildCount;
        }

        public void FinalizeReport(
            NavigationSystem navigationSystem,
            CorrectnessConfig config,
            string sceneName,
            int finalStep,
            int stepStride,
            List<CorrectnessAnomaly> anomalies,
            ref CorrectnessAgentsReport report)
        {
            int trackersCount = trackers.Count;
            int navAgentsCount = navigationSystem.agents.Count;
            for (int i = 0; i < trackersCount; i++)
            {
                if (trackers[i].inCornerStuck && i < navAgentsCount)
                {
                    CloseCornerStuckEpisode(
                        i,
                        navigationSystem.agents[i],
                        navigationSystem.agentPositions[i],
                        trackers[i].cornerStuckWaypoint,
                        navigationSystem.agents[i].pathMovementFailuresCount,
                        finalStep,
                        stepStride,
                        sceneName,
                        anomalies);
                }
            }

            report = new CorrectnessAgentsReport();
            report.stepsObserved = stepsObserved;
            report.maxDynamicAgents = maxDynamicAgents;
            report.finalDynamicAgents = finalDynamicAgents;

            report.totalAgentStepSamples = totalAgentStepSamples;
            report.overlappingPairSteps = overlappingPairSteps;
            report.severeOverlapPairSteps = severeOverlapPairSteps;
            report.contactOnsetEvents = contactOnsetEvents;
            report.highSpeedImpactEvents = highSpeedImpactEvents;
            report.nearFieldEncounters = nearFieldEncounters;
            report.nearFieldCleanPasses = nearFieldCleanPasses;

            report.penetrationRatioMean = overlappingPairSteps > 0 ? (float)(penetrationSum / (double)overlappingPairSteps) : 0.0f;
            report.penetrationRatioP95 = DebugCorrectnessPathfinding.ComputePercentile(penetrationSamples, 0.95f);
            report.penetrationRatioMax = penetrationMax;

            report.closingSpeedRatioMean = contactOnsetEvents > 0 ? (float)(closingSpeedSum / (double)contactOnsetEvents) : 0.0f;
            report.closingSpeedRatioP95 = DebugCorrectnessPathfinding.ComputePercentile(closingSpeedSamples, 0.95f);
            report.closingSpeedRatioMax = closingSpeedMax;

            report.overlapAgentStepFraction = totalAgentStepSamples > 0
                ? (float)overlappingAgentSteps / (float)totalAgentStepSamples
                : 0.0f;
            report.severeOverlapAgentStepFraction = totalAgentStepSamples > 0
                ? (float)severeOverlappingAgentSteps / (float)totalAgentStepSamples
                : 0.0f;
            report.nearFieldCleanPassRatio = nearFieldEncounters > 0
                ? (float)nearFieldCleanPasses / (float)nearFieldEncounters
                : 1.0f;

            report.directionReversalRate = directionMotionSamples > 0
                ? (float)directionReversalEvents / (float)directionMotionSamples
                : 0.0f;
            report.forwardMotionSamples = forwardMotionSamples;
            report.lateralWobbleEvents = lateralWobbleEvents;
            report.lateralWobbleRate = forwardMotionSamples > 0
                ? (float)lateralWobbleEvents / (float)forwardMotionSamples
                : 0.0f;
            report.angularJitterDegMean = directionMotionSamples > 0
                ? (float)(angularJitterSum / (double)directionMotionSamples)
                : 0.0f;
            report.angularJitterDegP95 = DebugCorrectnessPathfinding.ComputePercentile(angularJitterSamples, 0.95f);

            report.displacementEfficiencyMean = dispEfficiencySamplesSeen > 0
                ? (float)(dispEfficiencySum / (double)dispEfficiencySamplesSeen)
                : 1.0f;
            report.displacementEfficiencyP10 = dispEfficiencySamples.Count > 0
                ? DebugCorrectnessPathfinding.ComputePercentile(dispEfficiencySamples, 0.10f)
                : 1.0f;

            report.shakingAgentStepFraction = windowActiveSamples > 0
                ? (float)shakingAgentSteps / (float)windowActiveSamples
                : 0.0f;
            report.frozenAgentStepFraction = windowActiveSamples > 0
                ? (float)frozenAgentSteps / (float)windowActiveSamples
                : 0.0f;
            report.denseCrowdForwardProgressRatio = denseCrowdSamples > 0
                ? (float)(denseCrowdProgressSum / (double)denseCrowdSamples)
                : 1.0f;

            int agentsCount = navigationSystem.agents.Count;
            int typesCount = navigationSystem.agentTypes.Count;
            int dynamicCount = 0;
            int arrivedCount = 0;
            int settledCount = 0;
            for (int i = 0; i < agentsCount; i++)
            {
                int typeI = navigationSystem.agents[i].agentTypeIndex;
                bool isStatic = (typeI >= 0 && typeI < typesCount) ? navigationSystem.agentTypes[typeI].isStatic : true;
                if (!isStatic)
                {
                    dynamicCount++;
                    bool trackerArrived = (i < trackers.Count && trackers[i].arrived);
                    float dist = (navigationSystem.agents[i].destination - navigationSystem.agentPositions[i]).Length();
                    if (trackerArrived || dist <= config.arrivalDistanceTolerance)
                    {
                        arrivedCount++;
                    }
                    if (!navigationSystem.agents[i].followingPath &&
                        !navigationSystem.agents[i].destinationUpdateNeeded &&
                        !navigationSystem.agents[i].searchPathLater)
                    {
                        settledCount++;
                    }
                }
            }

            report.arrivalFraction = dynamicCount > 0 ? (float)arrivedCount / (float)dynamicCount : 0.0f;
            report.settledFraction = dynamicCount > 0 ? (float)settledCount / (float)dynamicCount : 0.0f;
            report.stepsTo50PercentArrived = stepsTo50PercentArrived;
            report.stepsTo90PercentArrived = stepsTo90PercentArrived;
            report.repathFailureTriggers = repathFailureTriggers;
            report.agentsInUnwalkableTriangleSteps = agentsInUnwalkableTriangleSteps;
            report.agentsInUnwalkableOnSpawnSteps = agentsInUnwalkableOnSpawnSteps;
            report.agentsInUnwalkableAfterNavMeshChangeSteps = agentsInUnwalkableAfterNavMeshChangeSteps;
            report.agentsInUnwalkableWallSqueezeSteps = agentsInUnwalkableWallSqueezeSteps;
            report.agentsOutsideWorldBoundsSteps = agentsOutsideWorldBoundsSteps;

            report.cornerStuckAgentSteps = cornerStuckAgentSteps;
            report.cornerStuckAgentStepFraction = totalAgentStepSamples > 0
                ? (float)cornerStuckAgentSteps / (float)totalAgentStepSamples
                : 0.0f;
            report.cornerStuckEpisodes = cornerStuckEpisodes;
            report.cornerStuckDurationMeanSteps = cornerStuckEpisodes > 0
                ? (float)cornerStuckDurationSumSteps / (float)cornerStuckEpisodes
                : 0.0f;
            report.cornerStuckDurationMaxSteps = cornerStuckDurationMaxSteps;
            report.cornerStuckResolvedByRepath = cornerStuckResolvedByRepath;

            report.prematurePathCancellationEvents = prematurePathCancellationEvents;
            report.searchPathLaterReachableSteps = searchPathLaterReachableSteps;
            report.searchPathLaterStuckEpisodes = searchPathLaterStuckEpisodes;
        }
    }
}
