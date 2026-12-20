using System.Collections.Generic;

namespace Rts
{
    public class HierarchicalCrowdSolver
    {
        public NavMeshFlowFieldManager flowFieldManager;

        public int pbdIterations;
        public float pbdHardStiffness;
        public float pbdSoftStiffness;
        public float pbdOpposingSlip;
        public float pbdLastDeltaTime;

        public List<float> pbdPredX;
        public List<float> pbdPredY;
        public List<float> pbdSortedPredX;
        public List<float> pbdSortedPredY;
        public List<float> pbdCorrX;
        public List<float> pbdCorrY;
        public List<int> pbdOverlapCount;
        public List<int> pbdLastOverlapCount;
        public List<PbdContactPair> pbdPairs;
        public List<int> pbdTouchedAgents;
        public List<float> pbdBlockNx;
        public List<float> pbdBlockNy;
        public List<float> pbdBlockStrength;
        public List<float> pbdBlockAccumX;
        public List<float> pbdBlockAccumY;
        public List<float> pbdCrowdArriveTime;
        public List<byte> pbdBlockedByArrived;
        public List<float> pbdMaxCorr;
        public List<float> pbdPathVelX;
        public List<float> pbdPathVelY;
        public List<byte> pbdAgentFlags;
        public List<byte> pbdAgentIsMoving;
        public List<byte> pbdWallContact;

        public int[] nbStart;
        public int[] nbEnd;
        public int[] nbCx;
        public int[] nbCy;
        public byte[] nbSingle;
        public ushort[] nbDirMask;

        public int[] fwdStart;
        public int[] fwdEnd;
        public int[] fwdCx;
        public int[] fwdCy;
        public byte[] fwdSingle;
        public byte[] fwdHasActive;

        public HierarchicalCrowdSolver()
        {
            flowFieldManager = new NavMeshFlowFieldManager();

            pbdIterations = 3;
            pbdHardStiffness = 0.92f;
            pbdSoftStiffness = 0.20f;
            pbdOpposingSlip = 0.28f;
            pbdLastDeltaTime = 0.0f;

            pbdPredX = new List<float>();
            pbdPredY = new List<float>();
            pbdSortedPredX = new List<float>();
            pbdSortedPredY = new List<float>();
            pbdCorrX = new List<float>();
            pbdCorrY = new List<float>();
            pbdOverlapCount = new List<int>();
            pbdLastOverlapCount = new List<int>();
            pbdPairs = new List<PbdContactPair>();
            pbdTouchedAgents = new List<int>();
            pbdBlockNx = new List<float>();
            pbdBlockNy = new List<float>();
            pbdBlockStrength = new List<float>();
            pbdBlockAccumX = new List<float>();
            pbdBlockAccumY = new List<float>();
            pbdCrowdArriveTime = new List<float>();
            pbdBlockedByArrived = new List<byte>();
            pbdMaxCorr = new List<float>();
            pbdPathVelX = new List<float>();
            pbdPathVelY = new List<float>();
            pbdAgentFlags = new List<byte>();
            pbdAgentIsMoving = new List<byte>();
            pbdWallContact = new List<byte>();

            nbStart = new int[9];
            nbEnd = new int[9];
            nbCx = new int[9];
            nbCy = new int[9];
            nbSingle = new byte[9];
            nbDirMask = new ushort[9];

            fwdStart = new int[4];
            fwdEnd = new int[4];
            fwdCx = new int[4];
            fwdCy = new int[4];
            fwdSingle = new byte[4];
            fwdHasActive = new byte[4];
        }

        public void Reset()
        {
            flowFieldManager.Reset();
            pbdLastDeltaTime = 0.0f;
            pbdCrowdArriveTime.Clear();
            pbdBlockNx.Clear();
            pbdBlockNy.Clear();
            pbdBlockStrength.Clear();
        }

        public static bool IsMonotonicCompactionMask(List<int> newIndices)
        {
            int count = newIndices.Count;
            int expectedNext = 0;
            for (int i = 0; i < count; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    if (mapped != expectedNext)
                    {
                        return false;
                    }
                    expectedNext++;
                }
            }
            return true;
        }

        public void OnAgentsRemoved()
        {
            flowFieldManager.OnAgentsRemoved();
            pbdCrowdArriveTime.Clear();
            pbdBlockedByArrived.Clear();
            pbdBlockStrength.Clear();
            pbdBlockNx.Clear();
            pbdBlockNy.Clear();
            pbdLastOverlapCount.Clear();
        }

        public void OnAgentsRemoved(List<int> newIndices)
        {
            flowFieldManager.OnAgentsRemoved();
            if (!IsMonotonicCompactionMask(newIndices))
            {
                pbdCrowdArriveTime.Clear();
                pbdBlockedByArrived.Clear();
                pbdBlockStrength.Clear();
                pbdBlockNx.Clear();
                pbdBlockNy.Clear();
                pbdLastOverlapCount.Clear();
                return;
            }

            int oldCount = newIndices.Count;

            int arriveSize = pbdCrowdArriveTime.Count;
            int arriveLimit = arriveSize < oldCount ? arriveSize : oldCount;
            int arriveNewSize = 0;
            for (int i = 0; i < arriveLimit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    pbdCrowdArriveTime[mapped] = pbdCrowdArriveTime[i];
                    arriveNewSize = mapped + 1;
                }
            }
            pbdCrowdArriveTime.Resize(arriveNewSize);

            int blockedSize = pbdBlockedByArrived.Count;
            int blockedLimit = blockedSize < oldCount ? blockedSize : oldCount;
            int blockedNewSize = 0;
            for (int i = 0; i < blockedLimit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    pbdBlockedByArrived[mapped] = pbdBlockedByArrived[i];
                    blockedNewSize = mapped + 1;
                }
            }
            pbdBlockedByArrived.Resize(blockedNewSize);

            int strengthSize = pbdBlockStrength.Count;
            int strengthLimit = strengthSize < oldCount ? strengthSize : oldCount;
            int strengthNewSize = 0;
            for (int i = 0; i < strengthLimit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    pbdBlockStrength[mapped] = pbdBlockStrength[i];
                    strengthNewSize = mapped + 1;
                }
            }
            pbdBlockStrength.Resize(strengthNewSize);

            int nxSize = pbdBlockNx.Count;
            int nxLimit = nxSize < oldCount ? nxSize : oldCount;
            int nxNewSize = 0;
            for (int i = 0; i < nxLimit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    pbdBlockNx[mapped] = pbdBlockNx[i];
                    nxNewSize = mapped + 1;
                }
            }
            pbdBlockNx.Resize(nxNewSize);

            int nySize = pbdBlockNy.Count;
            int nyLimit = nySize < oldCount ? nySize : oldCount;
            int nyNewSize = 0;
            for (int i = 0; i < nyLimit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    pbdBlockNy[mapped] = pbdBlockNy[i];
                    nyNewSize = mapped + 1;
                }
            }
            pbdBlockNy.Resize(nyNewSize);

            int overlapSize = pbdLastOverlapCount.Count;
            int overlapLimit = overlapSize < oldCount ? overlapSize : oldCount;
            int overlapNewSize = 0;
            for (int i = 0; i < overlapLimit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    pbdLastOverlapCount[mapped] = pbdLastOverlapCount[i];
                    overlapNewSize = mapped + 1;
                }
            }
            pbdLastOverlapCount.Resize(overlapNewSize);
        }

        public void PrepareMacroFlowFields(
            List<Agent> agents,
            List<Float2> agentPositions,
            NavMesh navMesh)
        {
            flowFieldManager.PrepareFlowFields(agents, agentPositions, navMesh);
        }

        public bool IsFlowFieldAgent(int agentIndex)
        {
            int slotsCount = flowFieldManager.goalSlotByAgent.Count;
            if (agentIndex >= 0 && agentIndex < slotsCount)
            {
                return flowFieldManager.goalSlotByAgent[agentIndex] != -1;
            }
            return false;
        }

        public bool IsFlowFieldSyncedWithNavMesh(NavMesh navMesh)
        {
            return flowFieldManager.IsFlowFieldSyncedWithNavMesh(navMesh);
        }

        public bool TraceFlowFieldPath(
            int agentIndex,
            Float2 position,
            Agent agent,
            NavMesh navMesh,
            List<Float2> outWaypoints)
        {
            return flowFieldManager.TraceFlowFieldPath(agentIndex, position, agent, navMesh, outWaypoints);
        }

        public bool CalculateFlowFieldPathVelocity(
            int agentIndex,
            Float2 position,
            Agent agent,
            NavMesh navMesh)
        {
            if (!IsFlowFieldAgent(agentIndex))
            {
                return false;
            }

            bool reachedGoal = false;
            bool requestAstarFallback = false;
            Float2 steerTarget = flowFieldManager.ComputeMesoSteerTarget(
                agentIndex,
                position,
                agent,
                navMesh,
                out reachedGoal,
                out requestAstarFallback);

            if (requestAstarFallback)
            {
                flowFieldManager.goalSlotByAgent[agentIndex] = -1;
                agent.destinationUpdateNeeded = true;
                int wpCount = agent.waypoints.Count;
                if (wpCount == 0 || agent.currentWaypointIndex < 0 || agent.currentWaypointIndex >= wpCount)
                {
                    agent.followingPath = false;
                }
                return false;
            }

            if (reachedGoal)
            {
                float stopDistanceSqr = MathUtils.InterpolateClamped(agent.density, 0.0f, 1.0f, 0.01f, 1.5f);
                float ownDestDistSqr = (agent.destination - position).LengthSquared();
                bool destUnwalkable = navMesh.IsDestinationUnreachableOrUnwalkable(position, agent.destination);
                bool reachedOwnDest = (ownDestDistSqr < stopDistanceSqr);
                if (reachedOwnDest && ownDestDistSqr > 0.01f && !destUnwalkable)
                {
                    Float2 toDest = agent.destination - position;
                    float toDestLen = MathUtils.Sqrt(ownDestDistSqr);
                    float pullDistance = MathUtils.Min(0.05f, toDestLen * 0.25f);
                    Float2 pulledDest = agent.destination - toDest * (pullDistance / toDestLen);
                    reachedOwnDest = navMesh.CanPointsBeReachedInStraightLine(position, pulledDest);
                }

                if (reachedOwnDest || destUnwalkable)
                {
                    if (agent.waypoints.Count == 0)
                    {
                        agent.waypoints.Add(steerTarget);
                    }
                    agent.followingPath = false;
                    agent.destinationUpdateNeeded = false;
                    agent.searchPathLater = false;
                    agent.pathMovementFailuresCount = 0;
                    agent.currentWaypointIndex = agent.waypoints.Count;
                    agent.pathVelocity = Float2.Zero();
                    return true;
                }

                flowFieldManager.goalSlotByAgent[agentIndex] = -1;
                agent.destinationUpdateNeeded = true;
                agent.followingPath = true;
                agent.searchPathLater = false;
                return false;
            }

            if (agent.waypoints.Count != 1)
            {
                agent.waypoints.Resize(1);
            }
            agent.waypoints[0] = steerTarget;
            agent.currentWaypointIndex = 0;

            Float2 relative = steerTarget - position;
            Float2 desiredDir = relative.Normalized();
            if (agent.wallContactSteps == 0 &&
                desiredDir.LengthSquared() > 0.5f &&
                agent.pathVelocity.LengthSquared() > 0.5f)
            {
                float alignDot = desiredDir.x * agent.pathVelocity.x + desiredDir.y * agent.pathVelocity.y;
                if (alignDot > 0.55f)
                {
                    Float2 blended = new Float2(
                        agent.pathVelocity.x * 0.35f + desiredDir.x * 0.65f,
                        agent.pathVelocity.y * 0.35f + desiredDir.y * 0.65f);
                    desiredDir = blended.Normalized();
                }
            }
            agent.pathVelocity = desiredDir;
            return true;
        }

        public static bool ProjectAgentAgainstNavMeshWalls(
            ref float px,
            ref float py,
            ref int cachedTriangle,
            NavMesh navMesh,
            bool accumulateBlock,
            ref float outBlockX,
            ref float outBlockY)
        {
            Float2 currentPos = new Float2(px, py);
            GetNearestWalkablePositionResult res = navMesh.TryMoveToWalkableAreaCached(currentPos, ref cachedTriangle);
            if (res.wasMoved)
            {
                if (accumulateBlock)
                {
                    outBlockX += res.position.x - px;
                    outBlockY += res.position.y - py;
                }
                px = res.position.x;
                py = res.position.y;
                return true;
            }

            return false;
        }

        public static void ComputePredictedPosition(
            Float2 agentPosition,
            Float2 pathDir,
            Float2 avoidanceVelocity,
            Float2 prevFinalVelocity,
            float powerFactorSum,
            float blockStrength,
            float blockNx,
            float blockNy,
            float speedDeltaTime,
            float prevDtRatio,
            float intentSmoothDt,
            float idleCoastDt,
            out float outPredX,
            out float outPredY)
        {
            Float2 steerDir = pathDir + avoidanceVelocity;
            Float2 targetStep = Float2.Zero();
            if (steerDir.LengthSquared() > 1e-8f)
            {
                targetStep = steerDir.Normalized() * speedDeltaTime;
            }

            if (powerFactorSum > 0.0f &&
                blockStrength > 0.0f &&
                targetStep.LengthSquared() > 1e-12f)
            {
                float inward = -(targetStep.x * blockNx + targetStep.y * blockNy);
                if (inward > 0.0f)
                {
                    float blockDamp = MathUtils.Clamp(blockStrength * 0.35f, 0.0f, 0.35f);
                    targetStep.x += blockNx * (inward * blockDamp);
                    targetStep.y += blockNy * (inward * blockDamp);
                }
            }

            Float2 prevStep = prevFinalVelocity * prevDtRatio;
            Float2 predictedStep = Float2.Zero();
            if (targetStep.LengthSquared() > 1e-12f)
            {
                float prevLenSqr = prevStep.LengthSquared();
                float speedRatio = 0.0f;
                if (prevLenSqr > 1e-12f && speedDeltaTime > 1e-6f)
                {
                    speedRatio = MathUtils.Clamp01(MathUtils.Sqrt(prevLenSqr) / speedDeltaTime);
                }
                predictedStep = prevStep * intentSmoothDt + targetStep * (1.0f - speedRatio * intentSmoothDt);
            }
            else
            {
                predictedStep = prevStep * idleCoastDt;
                if (predictedStep.LengthSquared() < 1e-8f)
                {
                    predictedStep = Float2.Zero();
                }
            }
            if (predictedStep.LengthSquared() > speedDeltaTime * speedDeltaTime && speedDeltaTime > 0.0f)
            {
                predictedStep = predictedStep.Normalized() * speedDeltaTime;
            }

            outPredX = agentPosition.x + predictedStep.x;
            outPredY = agentPosition.y + predictedStep.y;
        }

        public void ResolvePbdPair(
            int i,
            int j,
            float diffX,
            float diffY,
            float distSqr,
            float radiiSum,
            float dtScale,
            float softStiffnessDt,
            float hardMinStiffnessDt,
            float hardMaxStiffnessDt,
            List<Agent> agents)
        {
            byte fi = pbdAgentFlags[i];
            byte fj = pbdAgentFlags[j];
            bool isStaticI = (fi & 1) != 0;
            bool isStaticJ = (fj & 1) != 0;
            if (isStaticI && isStaticJ)
            {
                return;
            }

            bool softPair = ((fi | fj) & 2) != 0;
            bool movingI = !isStaticI && ((fi & 4) != 0);
            bool movingJ = !isStaticJ && ((fj & 4) != 0);
            float radiiSumSqr = radiiSum * radiiSum;
            if (!isStaticI && !isStaticJ && !movingI && !movingJ)
            {
                float sleepRadii = radiiSum * 0.98f;
                if (distSqr >= sleepRadii * sleepRadii)
                {
                    return;
                }
            }
            float invRadiiSum = radiiSum > 1e-6f ? (1.0f / radiiSum) : 0.0f;

            bool movingVsArrivedSameGoal = false;
            if (!isStaticI && !isStaticJ && !softPair && movingI != movingJ)
            {
                int arriveM = movingI ? i : j;
                int arriveIdle = movingI ? j : i;
                int mWaypointsCount = agents[arriveM].waypoints.Count;
                int idleWaypointsCount = agents[arriveIdle].waypoints.Count;
                bool idleIsArrivedSameGoal =
                    idleWaypointsCount > 0 &&
                    !agents[arriveIdle].destinationUpdateNeeded &&
                    !agents[arriveIdle].searchPathLater &&
                    (agents[arriveM].destination - agents[arriveIdle].destination).LengthSquared() <= 0.0625f;
                bool movingToFinalGoal = false;
                if (!agents[arriveM].destinationUpdateNeeded &&
                    mWaypointsCount > 0 &&
                    agents[arriveM].currentWaypointIndex + 1 >= mWaypointsCount)
                {
                    if (IsFlowFieldAgent(arriveM))
                    {
                        int slot = flowFieldManager.goalSlotByAgent[arriveM];
                        Float2 resolvedGoal = flowFieldManager.agentResolvedGoal[arriveM];
                        Float2 curWp = agents[arriveM].waypoints[agents[arriveM].currentWaypointIndex];
                        if ((curWp - resolvedGoal).LengthSquared() <= 0.25f)
                        {
                            movingToFinalGoal = true;
                        }
                        else if (idleIsArrivedSameGoal)
                        {
                            int curTri = agents[arriveM].currentTriangle;
                            int costCount = flowFieldManager.flowFields[slot].triangleCost.Count;
                            if (curTri >= 0 &&
                                curTri < costCount &&
                                flowFieldManager.flowFields[slot].IsTriangleCovered(curTri) &&
                                flowFieldManager.flowFields[slot].triangleCost[curTri] <= 40.0f)
                            {
                                movingToFinalGoal = true;
                            }
                        }
                    }
                    else
                    {
                        movingToFinalGoal = true;
                    }
                }
                movingVsArrivedSameGoal = movingToFinalGoal && idleIsArrivedSameGoal;
            }

            byte pairFlags = 0;
            if (isStaticI)
            {
                pairFlags |= 1;
            }
            if (isStaticJ)
            {
                pairFlags |= 2;
            }
            if (softPair)
            {
                pairFlags |= 4;
            }
            if (movingVsArrivedSameGoal)
            {
                pairFlags |= movingI ? (byte)32 : (byte)64;
            }
            else if (movingI && !isStaticJ && !movingJ)
            {
                pairFlags |= 8;
            }
            else if (movingJ && !isStaticI && !movingI)
            {
                pairFlags |= 16;
            }
            pbdPairs.Add(new PbdContactPair
            {
                agentA = i,
                agentB = j,
                radiiSum = radiiSum,
                invRadiiSum = invRadiiSum,
                radiiSumSqr = radiiSumSqr,
                flags = pairFlags
            });

            if (distSqr < radiiSumSqr)
            {
                float nx = 0.0f;
                float ny = 0.0f;
                float dist = 0.0f;
                if (distSqr < 1e-8f)
                {
                    nx = 1.0f;
                    ny = 0.0f;
                }
                else
                {
                    dist = MathUtils.Sqrt(distSqr);
                    float invDist = 1.0f / dist;
                    nx = diffX * invDist;
                    ny = diffY * invDist;
                }

                float pen = radiiSum - dist;
                float overlapRatio = pen * invRadiiSum;
                float shareI = 0.5f;
                float shareJ = 0.5f;
                if ((pairFlags & 123) != 0)
                {
                    float wI = isStaticI ? 0.0f : 1.0f;
                    float wJ = isStaticJ ? 0.0f : 1.0f;
                    if ((pairFlags & 32) != 0)
                    {
                        wI = 1.50f;
                        wJ = 0.50f;
                    }
                    else if ((pairFlags & 64) != 0)
                    {
                        wI = 0.50f;
                        wJ = 1.50f;
                    }
                    else if ((pairFlags & 8) != 0)
                    {
                        float yieldWeight = MathUtils.InterpolateClamped(overlapRatio, 0.08f, 0.18f, 0.60f, 1.00f);
                        wI = yieldWeight;
                        wJ = 2.00f - yieldWeight;
                    }
                    else if ((pairFlags & 16) != 0)
                    {
                        float yieldWeight = MathUtils.InterpolateClamped(overlapRatio, 0.08f, 0.18f, 0.60f, 1.00f);
                        wI = 2.00f - yieldWeight;
                        wJ = yieldWeight;
                    }
                    float wSum = wI + wJ;
                    shareI = wI / wSum;
                    shareJ = wJ / wSum;
                }

                float stiffness = softPair
                    ? softStiffnessDt
                    : MathUtils.InterpolateClamped(overlapRatio, 0.06f, 0.24f, hardMinStiffnessDt, hardMaxStiffnessDt);
                float push = pen * stiffness;

                bool hasPathDot = movingI && movingJ;
                float pathDot = 0.0f;
                if (hasPathDot)
                {
                    pathDot = pbdPathVelX[i] * pbdPathVelX[j] +
                              pbdPathVelY[i] * pbdPathVelY[j];
                }
                bool sameDirectionMoving = hasPathDot && pathDot >= 0.2f;

                if (!isStaticI)
                {
                    float pushI = push * shareI;
                    pbdCorrX[i] += nx * pushI;
                    pbdCorrY[i] += ny * pushI;
                    pbdOverlapCount[i]++;
                    if (isStaticJ || movingJ)
                    {
                        float blockWeightI = 1.0f;
                        if (sameDirectionMoving && (fj & 16) == 0)
                        {
                            blockWeightI = 0.30f;
                        }
                        pbdBlockAccumX[i] += nx * (pushI * blockWeightI);
                        pbdBlockAccumY[i] += ny * (pushI * blockWeightI);
                    }
                    else if (movingI && overlapRatio > 0.12f)
                    {
                        float idleBlockWeight = MathUtils.InterpolateClamped(overlapRatio, 0.12f, 0.22f, 0.0f, 1.0f);
                        pbdBlockAccumX[i] += nx * (pushI * idleBlockWeight);
                        pbdBlockAccumY[i] += ny * (pushI * idleBlockWeight);
                    }
                }
                if (!isStaticJ)
                {
                    float pushJ = push * shareJ;
                    pbdCorrX[j] -= nx * pushJ;
                    pbdCorrY[j] -= ny * pushJ;
                    pbdOverlapCount[j]++;
                    if (isStaticI || movingI)
                    {
                        float blockWeightJ = 1.0f;
                        if (sameDirectionMoving && (fi & 16) == 0)
                        {
                            blockWeightJ = 0.30f;
                        }
                        pbdBlockAccumX[j] -= nx * (pushJ * blockWeightJ);
                        pbdBlockAccumY[j] -= ny * (pushJ * blockWeightJ);
                    }
                    else if (movingJ && overlapRatio > 0.12f)
                    {
                        float idleBlockWeight = MathUtils.InterpolateClamped(overlapRatio, 0.12f, 0.22f, 0.0f, 1.0f);
                        pbdBlockAccumX[j] -= nx * (pushJ * idleBlockWeight);
                        pbdBlockAccumY[j] -= ny * (pushJ * idleBlockWeight);
                    }
                }

                if (!softPair && !isStaticI && !isStaticJ)
                {
                    float slipDtRatio = dtScale;
                    if (hasPathDot)
                    {
                        float pathDirIX = pbdPathVelX[i];
                        float pathDirIY = pbdPathVelY[i];
                        if (pathDot < -0.2f)
                        {
                            float rightIX = pathDirIY;
                            float rightIY = -pathDirIX;
                            float lateral = diffX * rightIX + diffY * rightIY;
                            float sideSign = 0.0f;
                            if (lateral > 0.05f * radiiSum)
                            {
                                sideSign = 1.0f;
                            }
                            else if (lateral < -0.05f * radiiSum)
                            {
                                sideSign = -1.0f;
                            }
                            else
                            {
                                sideSign = (((i + j) & 1) == 0) ? 1.0f : -1.0f;
                            }
                            float slip = pen * pbdOpposingSlip * slipDtRatio * sideSign;
                            pbdCorrX[i] += rightIX * (slip * shareI);
                            pbdCorrY[i] += rightIY * (slip * shareI);
                            pbdCorrX[j] -= rightIX * (slip * shareJ);
                            pbdCorrY[j] -= rightIY * (slip * shareJ);
                        }
                        else if (pathDot >= 0.2f && ((fi | fj) & 8) != 0)
                        {
                            float rightIX = pathDirIY;
                            float rightIY = -pathDirIX;
                            float lateral = diffX * rightIX + diffY * rightIY;
                            float sideSign = 0.0f;
                            if (lateral > 0.05f * radiiSum)
                            {
                                sideSign = 1.0f;
                            }
                            else if (lateral < -0.05f * radiiSum)
                            {
                                sideSign = -1.0f;
                            }
                            else
                            {
                                sideSign = (((i + j) & 1) == 0) ? 1.0f : -1.0f;
                            }
                            float slip = pen * (pbdOpposingSlip * 0.85f) * slipDtRatio * sideSign;
                            pbdCorrX[i] += rightIX * (slip * shareI);
                            pbdCorrY[i] += rightIY * (slip * shareI);
                            pbdCorrX[j] -= rightIX * (slip * shareJ);
                            pbdCorrY[j] -= rightIY * (slip * shareJ);
                        }
                    }
                    else if (movingI != movingJ)
                    {
                        int m = movingI ? i : j;
                        int idle = movingI ? j : i;
                        float diffMX = movingI ? diffX : -diffX;
                        float diffMY = movingI ? diffY : -diffY;
                        float shareM = movingI ? shareI : shareJ;
                        float shareIdle = movingI ? shareJ : shareI;

                        float pathMX = pbdPathVelX[m];
                        float pathMY = pbdPathVelY[m];

                        if (movingVsArrivedSameGoal)
                        {
                            float forwardDot = -(diffMX * pathMX + diffMY * pathMY);
                            if (forwardDot > 0.35f * dist)
                            {
                                pbdBlockedByArrived[m] = 1;
                            }
                        }

                        float rightMX = pathMY;
                        float rightMY = -pathMX;
                        float lateral = diffMX * rightMX + diffMY * rightMY;
                        float sideSign = 0.0f;
                        if (lateral > 0.05f * radiiSum)
                        {
                            sideSign = 1.0f;
                        }
                        else if (lateral < -0.05f * radiiSum)
                        {
                            sideSign = -1.0f;
                        }
                        else
                        {
                            sideSign = (((i + j) & 1) == 0) ? 1.0f : -1.0f;
                        }
                        if (movingVsArrivedSameGoal)
                        {
                            float slip = pen * (pbdOpposingSlip * 0.50f) * slipDtRatio * sideSign;
                            pbdCorrX[m] += rightMX * (slip * 0.85f);
                            pbdCorrY[m] += rightMY * (slip * 0.85f);
                            pbdCorrX[idle] -= rightMX * (slip * 0.15f);
                            pbdCorrY[idle] -= rightMY * (slip * 0.15f);
                        }
                        else
                        {
                            float slip = pen * (pbdOpposingSlip * 0.90f) * slipDtRatio * sideSign;
                            pbdCorrX[m] += rightMX * (slip * shareM);
                            pbdCorrY[m] += rightMY * (slip * shareM);
                            pbdCorrX[idle] -= rightMX * (slip * shareIdle);
                            pbdCorrY[idle] -= rightMY * (slip * shareIdle);
                        }
                    }
                }
            }
        }

        public void CalculateVelocities(
            CrowdSpatialGrid spatialGrid,
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            NavMesh navMesh,
            float deltaTime,
            bool useSpatialGrid,
            bool forceWalkableCheck)
        {
            int substeps = 1;
            if (deltaTime > 0.022f)
            {
                int agentsCount = agents.Count;
                int agentTypesCount = agentTypes.Count;
                float maxMovingStepRatio = 0.0f;
                for (int i = 0; i < agentsCount; i++)
                {
                    if (agents[i].followingPath && agents[i].speed > 0.001f)
                    {
                        int typeIdx = agents[i].agentTypeIndex;
                        if (typeIdx >= 0 && typeIdx < agentTypesCount && !agentTypes[typeIdx].isStatic)
                        {
                            float r = agentTypes[typeIdx].radius;
                            if (r > 1e-4f)
                            {
                                float ratio = (agents[i].speed * deltaTime) / r;
                                if (ratio > maxMovingStepRatio)
                                {
                                    maxMovingStepRatio = ratio;
                                }
                            }
                        }
                    }
                }
                if (maxMovingStepRatio > 0.35f)
                {
                    float exactSubsteps = maxMovingStepRatio / 0.35f;
                    substeps = MathUtils.Floor(exactSubsteps);
                    if (exactSubsteps > (float)substeps + 0.05f)
                    {
                        substeps++;
                    }
                    substeps = MathUtils.Clamp(substeps, 2, 4);
                }
            }

            float subDeltaTime = deltaTime / (float)substeps;
            for (int step = 0; step < substeps; step++)
            {
                bool stepForceWalkableCheck = (step == 0 && forceWalkableCheck);
                CalculateVelocitiesStep(
                    spatialGrid,
                    agents,
                    agentPositions,
                    agentTypes,
                    navMesh,
                    subDeltaTime,
                    useSpatialGrid,
                    stepForceWalkableCheck);
            }
        }

        public void CalculateVelocitiesStep(
            CrowdSpatialGrid spatialGrid,
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            NavMesh navMesh,
            float deltaTime,
            bool useSpatialGrid,
            bool forceWalkableCheck)
        {
            int agentsCount = agents.Count;
            float inverseDeltaTime = deltaTime > 1e-6f ? (1.0f / deltaTime) : 0.0f;
            float prevInverseDeltaTime = pbdLastDeltaTime > 1e-6f ? (1.0f / pbdLastDeltaTime) : inverseDeltaTime;
            spatialGrid.PopulateAgentGridCache(agents, agentPositions, agentTypes, prevInverseDeltaTime);
            float prevDtRatio = pbdLastDeltaTime > 1e-6f ? MathUtils.Clamp(deltaTime / pbdLastDeltaTime, 0.25f, 4.0f) : 1.0f;

            float dtScale = MathUtils.Clamp(deltaTime * 60.0f, 0.20f, 1.40f);
            bool isUnitDt = MathUtils.Abs(dtScale - 1.0f) < 1e-4f;
            float softStiffnessDt = MathUtils.Clamp(pbdSoftStiffness * dtScale, 0.04f, 0.90f);
            float hardMinStiffnessDt = MathUtils.Clamp(0.24f * dtScale, 0.05f, 0.85f);
            float hardMaxStiffnessDt = MathUtils.Clamp(pbdHardStiffness * dtScale, 0.18f, 0.95f);
            float intentSmoothDt = isUnitDt ? 0.45f : MathUtils.Pow(0.45f, dtScale);
            float idleCoastDt = isUnitDt ? 0.65f : MathUtils.Pow(0.65f, dtScale);
            float velFeedbackDt = isUnitDt ? 0.50f : MathUtils.Pow(0.50f, dtScale);
            float densityDecayDt = isUnitDt ? 0.90f : MathUtils.Pow(0.90f, dtScale);

            pbdPredX.Resize(agentsCount);
            pbdPredY.Resize(agentsCount);
            pbdSortedPredX.Resize(agentsCount);
            pbdSortedPredY.Resize(agentsCount);
            pbdCorrX.Resize(agentsCount);
            pbdCorrY.Resize(agentsCount);
            pbdOverlapCount.Resize(agentsCount);
            pbdLastOverlapCount.Resize(agentsCount);
            pbdBlockAccumX.Resize(agentsCount);
            pbdBlockAccumY.Resize(agentsCount);

            int prevBlockCount = pbdBlockStrength.Count;
            pbdBlockNx.Resize(agentsCount);
            pbdBlockNy.Resize(agentsCount);
            pbdBlockStrength.Resize(agentsCount);
            for (int b = prevBlockCount; b < agentsCount; b++)
            {
                pbdBlockNx[b] = 0.0f;
                pbdBlockNy[b] = 0.0f;
                pbdBlockStrength[b] = 0.0f;
            }

            pbdBlockedByArrived.Resize(agentsCount);
            pbdMaxCorr.Resize(agentsCount);
            pbdPathVelX.Resize(agentsCount);
            pbdPathVelY.Resize(agentsCount);
            pbdAgentFlags.Resize(agentsCount);
            pbdAgentIsMoving.Resize(agentsCount);
            pbdWallContact.Resize(agentsCount);

            int prevArriveCount = pbdCrowdArriveTime.Count;
            pbdCrowdArriveTime.Resize(agentsCount);
            for (int a = prevArriveCount; a < agentsCount; a++)
            {
                pbdCrowdArriveTime[a] = 0.0f;
            }

            for (int i = 0; i < agentsCount; i++)
            {
                pbdCorrX[i] = 0.0f;
                pbdCorrY[i] = 0.0f;
                pbdOverlapCount[i] = 0;
                pbdBlockAccumX[i] = 0.0f;
                pbdBlockAccumY[i] = 0.0f;
                pbdBlockedByArrived[i] = 0;
                pbdLastOverlapCount[i] = 0;

                byte softFlag = (spatialGrid.gridAgentIsSoft[i] != 0) ? (byte)2 : (byte)0;

                if (spatialGrid.gridAgentIsStatic[i] != 0)
                {
                    pbdAgentFlags[i] = (byte)(1 | softFlag);
                    pbdAgentIsMoving[i] = 0;
                    pbdWallContact[i] = 0;
                    pbdMaxCorr[i] = 0.0f;
                    pbdPredX[i] = agentPositions[i].x;
                    pbdPredY[i] = agentPositions[i].y;
                }
                else
                {
                    bool isMoving = agents[i].followingPath;
                    byte wallFlag = (agents[i].wallContactSteps > 0) ? (byte)16 : (byte)0;
                    byte movingFlag = isMoving ? (byte)4 : (byte)0;
                    byte stalledFlag = 0;
                    float agentSpeed = agents[i].speed;
                    if (isMoving)
                    {
                        float velX = spatialGrid.gridAgentVelX[i];
                        float velY = spatialGrid.gridAgentVelY[i];
                        if (velX * velX + velY * velY < 0.09f * agentSpeed * agentSpeed)
                        {
                            stalledFlag = 8;
                        }
                        pbdPathVelX[i] = agents[i].pathVelocity.x;
                        pbdPathVelY[i] = agents[i].pathVelocity.y;
                    }
                    pbdAgentIsMoving[i] = isMoving ? (byte)1 : (byte)0;
                    pbdWallContact[i] = wallFlag != 0 ? (byte)1 : (byte)0;

                    float radius = spatialGrid.gridAgentRadius[i];
                    float speedDeltaTime = agentSpeed * deltaTime;
                    pbdMaxCorr[i] = MathUtils.Min(
                        0.25f * radius,
                        MathUtils.Max(speedDeltaTime * 1.45f, 1e-4f));

                    if (!isMoving)
                    {
                        pbdAgentFlags[i] = (byte)(softFlag | movingFlag | stalledFlag | wallFlag);
                        agents[i].localAvoidanceVelocity = Float2.Zero();
                        Float2 predictedStep = (agents[i].finalVelocity * prevDtRatio) * idleCoastDt;
                        if (predictedStep.LengthSquared() < 1e-8f)
                        {
                            predictedStep = Float2.Zero();
                        }
                        if (predictedStep.LengthSquared() > speedDeltaTime * speedDeltaTime && speedDeltaTime > 0.0f)
                        {
                            predictedStep = predictedStep.Normalized() * speedDeltaTime;
                        }
                        pbdPredX[i] = agentPositions[i].x + predictedStep.x;
                        pbdPredY[i] = agentPositions[i].y + predictedStep.y;
                    }
                    else
                    {
                        Float2 agentPosition = agentPositions[i];
                        Float2 pathDir = agents[i].pathVelocity;
                        Float2 toDestination = agents[i].destination - agentPosition;
                        float distToDestSqr = toDestination.LengthSquared();
                        float destinationMinSqr = 4.0f * radius * radius;
                        bool canPredictAvoidance =
                            agents[i].powerFactorSum == 0.0f &&
                            agents[i].density < 0.15f &&
                            agents[i].wallContactSteps == 0 &&
                            agentSpeed > 0.001f &&
                            pathDir.LengthSquared() > 0.5f &&
                            distToDestSqr > destinationMinSqr;

                        Float2 avoidanceVelocity = Float2.Zero();
                        byte predictFlag = 0;

                        if (useSpatialGrid)
                        {
                            if (canPredictAvoidance)
                            {
                                predictFlag = 32;
                            }
                        }
                        else if (canPredictAvoidance)
                        {
                            bool hasOverlap = false;
                            float predictiveLateralSteer = 0.0f;
                            Float2 rightDir = new Float2(pathDir.y, -pathDir.x);
                            float myVx = pathDir.x * agentSpeed;
                            float myVy = pathDir.y * agentSpeed;
                            float densityFactor = MathUtils.Clamp01(1.0f - (agents[i].density / 0.15f));
                            float destinationFactor = 1.0f;
                            float destinationFullSqr = 25.0f * radius * radius;
                            if (distToDestSqr < destinationFullSqr)
                            {
                                float distToDest = MathUtils.Sqrt(distToDestSqr);
                                destinationFactor = MathUtils.Clamp01((distToDest - 2.0f * radius) / (3.0f * radius));
                            }
                            float agentPredictScale = densityFactor * destinationFactor;
                            float agentSpeedSqr = agentSpeed * agentSpeed;
                            float minClosingSqr = 0.04f * agentSpeedSqr;
                            float minOtherApproachSqr = 0.01f * agentSpeedSqr;

                            for (int j = 0; j < agentsCount; j++)
                            {
                                if (j != i)
                                {
                                    Float2 relative = agentPosition - agentPositions[j];
                                    float distanceSquare = relative.LengthSquared();
                                    float radiiSum = radius + spatialGrid.gridAgentRadius[j];
                                    float radiiSumSquare = radiiSum * radiiSum;

                                    if (distanceSquare < radiiSumSquare)
                                    {
                                        hasOverlap = true;
                                    }
                                    else if (!hasOverlap &&
                                             distanceSquare < 12.25f * radiiSumSquare &&
                                             spatialGrid.gridAgentIsSoft[j] == 0)
                                    {
                                        float otherVx = spatialGrid.gridAgentVelX[j];
                                        float otherVy = spatialGrid.gridAgentVelY[j];
                                        float otherSpeedSqr = otherVx * otherVx + otherVy * otherVy;
                                        if (otherSpeedSqr > 1e-8f)
                                        {
                                            float velocityAlignment = myVx * otherVx + myVy * otherVy;
                                            if (velocityAlignment <= 0.0f ||
                                                (velocityAlignment * velocityAlignment < 0.01f * agentSpeedSqr * otherSpeedSqr))
                                            {
                                                float otherApproachDot = otherVx * relative.x + otherVy * relative.y;
                                                if (otherApproachDot > 0.0f &&
                                                    otherApproachDot * otherApproachDot > minOtherApproachSqr * distanceSquare)
                                                {
                                                    float forwardDot = -(relative.x * pathDir.x + relative.y * pathDir.y);
                                                    if (forwardDot > 0.0f && forwardDot * forwardDot > 0.01f * distanceSquare)
                                                    {
                                                        float relVx = myVx - otherVx;
                                                        float relVy = myVy - otherVy;
                                                        float relDotToNeighbour = -(relVx * relative.x + relVy * relative.y);
                                                        if (relDotToNeighbour > 0.0f &&
                                                            relDotToNeighbour * relDotToNeighbour > minClosingSqr * distanceSquare)
                                                        {
                                                            CrowdSpatialGrid.AccumulatePredictiveAvoidanceFromCpa(
                                                                relative,
                                                                distanceSquare,
                                                                radiiSum,
                                                                rightDir,
                                                                agentSpeed,
                                                                velocityAlignment,
                                                                otherSpeedSqr,
                                                                otherApproachDot,
                                                                forwardDot,
                                                                relVx,
                                                                relVy,
                                                                relDotToNeighbour,
                                                                ref predictiveLateralSteer);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                            if (!hasOverlap && predictiveLateralSteer != 0.0f)
                            {
                                float clampedSteer = MathUtils.Clamp(predictiveLateralSteer * agentPredictScale, -1.0f, 1.0f);
                                avoidanceVelocity = rightDir * clampedSteer;
                            }
                        }

                        pbdAgentFlags[i] = (byte)(softFlag | movingFlag | stalledFlag | wallFlag | predictFlag);
                        agents[i].localAvoidanceVelocity = avoidanceVelocity;
                        float predX;
                        float predY;
                        ComputePredictedPosition(
                            agentPosition,
                            pathDir,
                            avoidanceVelocity,
                            agents[i].finalVelocity,
                            agents[i].powerFactorSum,
                            pbdBlockStrength[i],
                            pbdBlockNx[i],
                            pbdBlockNy[i],
                            speedDeltaTime,
                            prevDtRatio,
                            intentSmoothDt,
                            idleCoastDt,
                            out predX,
                            out predY);
                        pbdPredX[i] = predX;
                        pbdPredY[i] = predY;
                    }
                }
            }

            if (useSpatialGrid)
            {
                int nonEmptyCount = spatialGrid.gridNonEmptyBuckets.Count;
                for (int nbIdx = 0; nbIdx < nonEmptyCount; nbIdx++)
                {
                    int b = spatialGrid.gridNonEmptyBuckets[nbIdx];
                    int bStart = spatialGrid.gridBucketStarts[b];
                    int bEnd = spatialGrid.gridBucketStarts[b + 1];

                    bool anyCanPredict = false;
                    for (int slotI = bStart; slotI < bEnd; slotI++)
                    {
                        int agentIdx = spatialGrid.gridSortedAgents[slotI];
                        if ((pbdAgentFlags[agentIdx] & 32) != 0)
                        {
                            anyCanPredict = true;
                            break;
                        }
                    }

                    if (anyCanPredict)
                    {
                        ushort combinedDirMask = 0;
                        byte anyActive = 0;
                        int nbCount = 0;
                        bool isSingleCell = spatialGrid.gridBucketSingleCell[b] != 0;

                        if (isSingleCell)
                        {
                            nbCount = spatialGrid.GatherNineNeighborBuckets(
                                spatialGrid.gridSortedCellX[bStart],
                                spatialGrid.gridSortedCellY[bStart],
                                nbStart,
                                nbEnd,
                                nbCx,
                                nbCy,
                                nbSingle,
                                nbDirMask,
                                out combinedDirMask,
                                out anyActive);
                        }

                        for (int slotI = bStart; slotI < bEnd; slotI++)
                        {
                            int i = spatialGrid.gridSortedAgents[slotI];
                            if ((pbdAgentFlags[i] & 32) != 0)
                            {
                                if (!isSingleCell)
                                {
                                    nbCount = spatialGrid.GatherNineNeighborBuckets(
                                        spatialGrid.gridSortedCellX[slotI],
                                        spatialGrid.gridSortedCellY[slotI],
                                        nbStart,
                                        nbEnd,
                                        nbCx,
                                        nbCy,
                                        nbSingle,
                                        nbDirMask,
                                        out combinedDirMask,
                                        out anyActive);
                                }

                                Float2 pathDir = new Float2(pbdPathVelX[i], pbdPathVelY[i]);
                                float agentSpeed = agents[i].speed;
                                float myVx = pathDir.x * agentSpeed;
                                float myVy = pathDir.y * agentSpeed;
                                int sector = CrowdSpatialGrid.ComputeVelocitySector16(myVx, myVy);
                                ushort opposingMask = CrowdSpatialGrid.ComputeOpposingSectorMask16(sector);

                                if ((combinedDirMask & opposingMask) != 0)
                                {
                                    Float2 agentPosition = new Float2(spatialGrid.gridSortedPosX[slotI], spatialGrid.gridSortedPosY[slotI]);
                                    float radius = spatialGrid.gridSortedRadius[slotI];
                                    Float2 rightDir = new Float2(pathDir.y, -pathDir.x);
                                    float agentSpeedSqr = agentSpeed * agentSpeed;
                                    float minClosingSqr = 0.04f * agentSpeedSqr;
                                    float minOtherApproachSqr = 0.01f * agentSpeedSqr;
                                    float predictiveLateralSteer = 0.0f;

                                    bool hasOverlap = spatialGrid.EvaluateHoistedCpaAvoidance(
                                        i,
                                        agentPosition,
                                        radius,
                                        pathDir,
                                        rightDir,
                                        agentSpeed,
                                        agentSpeedSqr,
                                        myVx,
                                        myVy,
                                        minOtherApproachSqr,
                                        minClosingSqr,
                                        opposingMask,
                                        nbStart,
                                        nbEnd,
                                        nbCx,
                                        nbCy,
                                        nbSingle,
                                        nbDirMask,
                                        nbCount,
                                        combinedDirMask,
                                        true,
                                        out predictiveLateralSteer);

                                    if (!hasOverlap && predictiveLateralSteer != 0.0f)
                                    {
                                        float densityFactor = MathUtils.Clamp01(1.0f - (agents[i].density / 0.15f));
                                        Float2 toDestination = agents[i].destination - agentPosition;
                                        float distToDestSqr = toDestination.LengthSquared();
                                        float destinationFactor = 1.0f;
                                        float destinationFullSqr = 25.0f * radius * radius;
                                        if (distToDestSqr < destinationFullSqr)
                                        {
                                            float distToDest = MathUtils.Sqrt(distToDestSqr);
                                            destinationFactor = MathUtils.Clamp01((distToDest - 2.0f * radius) / (3.0f * radius));
                                        }
                                        float agentPredictScale = densityFactor * destinationFactor;
                                        float clampedSteer = MathUtils.Clamp(predictiveLateralSteer * agentPredictScale, -1.0f, 1.0f);
                                        Float2 avoidanceVelocity = rightDir * clampedSteer;

                                        agents[i].localAvoidanceVelocity = avoidanceVelocity;
                                        float predX;
                                        float predY;
                                        ComputePredictedPosition(
                                            agentPosition,
                                            pathDir,
                                            avoidanceVelocity,
                                            agents[i].finalVelocity,
                                            agents[i].powerFactorSum,
                                            pbdBlockStrength[i],
                                            pbdBlockNx[i],
                                            pbdBlockNy[i],
                                            agentSpeed * deltaTime,
                                            prevDtRatio,
                                            intentSmoothDt,
                                            idleCoastDt,
                                            out predX,
                                            out predY);
                                        pbdPredX[i] = predX;
                                        pbdPredY[i] = predY;
                                    }
                                }
                            }
                        }
                    }

                    if (pbdIterations > 0)
                    {
                        for (int slotI = bStart; slotI < bEnd; slotI++)
                        {
                            int agentIdx = spatialGrid.gridSortedAgents[slotI];
                            pbdSortedPredX[slotI] = pbdPredX[agentIdx];
                            pbdSortedPredY[slotI] = pbdPredY[agentIdx];
                        }
                    }
                }
            }

            pbdPairs.Clear();
            if (pbdPairs.Capacity < agentsCount * 2)
            {
                pbdPairs.Capacity = agentsCount * 2;
            }

            if (pbdIterations > 0)
            {
                if (useSpatialGrid)
                {
                    int nonEmptyCount = spatialGrid.gridNonEmptyBuckets.Count;
                    for (int nbIdx = 0; nbIdx < nonEmptyCount; nbIdx++)
                    {
                        int b = spatialGrid.gridNonEmptyBuckets[nbIdx];
                        int bStart = spatialGrid.gridBucketStarts[b];
                        int bEnd = spatialGrid.gridBucketStarts[b + 1];
                        bool bucketHasActive = spatialGrid.gridBucketHasActive[b] != 0;

                        if (spatialGrid.gridBucketSingleCell[b] != 0)
                        {
                            int fwdCount = spatialGrid.GatherFourForwardNeighborBuckets(
                                spatialGrid.gridSortedCellX[bStart],
                                spatialGrid.gridSortedCellY[bStart],
                                fwdStart,
                                fwdEnd,
                                fwdCx,
                                fwdCy,
                                fwdSingle,
                                fwdHasActive);

                            bool anyFwdActive = false;
                            for (int d = 0; d < fwdCount; d++)
                            {
                                if (fwdHasActive[d] != 0)
                                {
                                    anyFwdActive = true;
                                }
                            }

                            if (forceWalkableCheck || bucketHasActive || anyFwdActive)
                            {
                            for (int slotI = bStart; slotI < bEnd; slotI++)
                            {
                                int i = spatialGrid.gridSortedAgents[slotI];
                                float pxI = pbdSortedPredX[slotI];
                                float pyI = pbdSortedPredY[slotI];
                                float radI = spatialGrid.gridSortedRadius[slotI];
                                float maxCollectRad = 1.12f * (radI + spatialGrid.gridMaxRadius);
                                float maxCollectSqr = maxCollectRad * maxCollectRad;
                                bool scanAllBuckets = forceWalkableCheck || spatialGrid.gridAgentIsActive[i] != 0;

                                if (scanAllBuckets || bucketHasActive)
                                {
                                    for (int slotJ = slotI + 1; slotJ < bEnd; slotJ++)
                                    {
                                        float diffX = pxI - pbdSortedPredX[slotJ];
                                        float diffY = pyI - pbdSortedPredY[slotJ];
                                        float distSqr = diffX * diffX + diffY * diffY;
                                        if (distSqr < maxCollectSqr)
                                        {
                                            float radiiSum = radI + spatialGrid.gridSortedRadius[slotJ];
                                            float collectDist = 1.12f * radiiSum;
                                            if (distSqr < collectDist * collectDist)
                                            {
                                                int j = spatialGrid.gridSortedAgents[slotJ];
                                                if (i < j)
                                                {
                                                    ResolvePbdPair(
                                                        i,
                                                        j,
                                                        diffX,
                                                        diffY,
                                                        distSqr,
                                                        radiiSum,
                                                        dtScale,
                                                        softStiffnessDt,
                                                        hardMinStiffnessDt,
                                                        hardMaxStiffnessDt,
                                                        agents);
                                                }
                                                else
                                                {
                                                    ResolvePbdPair(
                                                        j,
                                                        i,
                                                        -diffX,
                                                        -diffY,
                                                        distSqr,
                                                        radiiSum,
                                                        dtScale,
                                                        softStiffnessDt,
                                                        hardMinStiffnessDt,
                                                        hardMaxStiffnessDt,
                                                        agents);
                                                }
                                            }
                                        }
                                    }
                                }

                                for (int d = 0; d < fwdCount; d++)
                                {
                                    if (scanAllBuckets || fwdHasActive[d] != 0)
                                    {
                                        int slotStart = fwdStart[d];
                                        int slotEnd = fwdEnd[d];
                                        if (fwdSingle[d] != 0)
                                        {
                                            for (int slotJ = slotStart; slotJ < slotEnd; slotJ++)
                                            {
                                                float diffX = pxI - pbdSortedPredX[slotJ];
                                                float diffY = pyI - pbdSortedPredY[slotJ];
                                                float distSqr = diffX * diffX + diffY * diffY;
                                                if (distSqr < maxCollectSqr)
                                                {
                                                    float radiiSum = radI + spatialGrid.gridSortedRadius[slotJ];
                                                    float collectDist = 1.12f * radiiSum;
                                                    if (distSqr < collectDist * collectDist)
                                                    {
                                                        int j = spatialGrid.gridSortedAgents[slotJ];
                                                        ResolvePbdPair(
                                                            i,
                                                            j,
                                                            diffX,
                                                            diffY,
                                                            distSqr,
                                                            radiiSum,
                                                            dtScale,
                                                            softStiffnessDt,
                                                            hardMinStiffnessDt,
                                                            hardMaxStiffnessDt,
                                                            agents);
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            int targetCellX = fwdCx[d];
                                            int targetCellY = fwdCy[d];
                                            for (int slotJ = slotStart; slotJ < slotEnd; slotJ++)
                                            {
                                                if (spatialGrid.gridSortedCellX[slotJ] == targetCellX &&
                                                    spatialGrid.gridSortedCellY[slotJ] == targetCellY)
                                                {
                                                    float diffX = pxI - pbdSortedPredX[slotJ];
                                                    float diffY = pyI - pbdSortedPredY[slotJ];
                                                    float distSqr = diffX * diffX + diffY * diffY;
                                                    if (distSqr < maxCollectSqr)
                                                    {
                                                        float radiiSum = radI + spatialGrid.gridSortedRadius[slotJ];
                                                        float collectDist = 1.12f * radiiSum;
                                                        if (distSqr < collectDist * collectDist)
                                                        {
                                                            int j = spatialGrid.gridSortedAgents[slotJ];
                                                            ResolvePbdPair(
                                                                i,
                                                                j,
                                                                diffX,
                                                                diffY,
                                                                distSqr,
                                                                radiiSum,
                                                                dtScale,
                                                                softStiffnessDt,
                                                                hardMinStiffnessDt,
                                                                hardMaxStiffnessDt,
                                                                agents);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            }
                        }
                        else
                        {
                            for (int slotI = bStart; slotI < bEnd; slotI++)
                            {
                                int i = spatialGrid.gridSortedAgents[slotI];
                                int cellX = spatialGrid.gridSortedCellX[slotI];
                                int cellY = spatialGrid.gridSortedCellY[slotI];
                                float pxI = pbdSortedPredX[slotI];
                                float pyI = pbdSortedPredY[slotI];
                                float radI = spatialGrid.gridSortedRadius[slotI];
                                float maxCollectRad = 1.12f * (radI + spatialGrid.gridMaxRadius);
                                float maxCollectSqr = maxCollectRad * maxCollectRad;
                                bool scanAllBuckets = forceWalkableCheck || spatialGrid.gridAgentIsActive[i] != 0;

                                if (scanAllBuckets || bucketHasActive)
                                {
                                    for (int slotJ = slotI + 1; slotJ < bEnd; slotJ++)
                                    {
                                        if (spatialGrid.gridSortedCellX[slotJ] == cellX &&
                                            spatialGrid.gridSortedCellY[slotJ] == cellY)
                                        {
                                            float diffX = pxI - pbdSortedPredX[slotJ];
                                            float diffY = pyI - pbdSortedPredY[slotJ];
                                            float distSqr = diffX * diffX + diffY * diffY;
                                            if (distSqr < maxCollectSqr)
                                            {
                                                float radiiSum = radI + spatialGrid.gridSortedRadius[slotJ];
                                                float collectDist = 1.12f * radiiSum;
                                                if (distSqr < collectDist * collectDist)
                                                {
                                                    int j = spatialGrid.gridSortedAgents[slotJ];
                                                    if (i < j)
                                                    {
                                                        ResolvePbdPair(
                                                            i,
                                                            j,
                                                            diffX,
                                                            diffY,
                                                            distSqr,
                                                            radiiSum,
                                                            dtScale,
                                                            softStiffnessDt,
                                                            hardMinStiffnessDt,
                                                            hardMaxStiffnessDt,
                                                            agents);
                                                    }
                                                    else
                                                    {
                                                        ResolvePbdPair(
                                                            j,
                                                            i,
                                                            -diffX,
                                                            -diffY,
                                                            distSqr,
                                                            radiiSum,
                                                            dtScale,
                                                            softStiffnessDt,
                                                            hardMinStiffnessDt,
                                                            hardMaxStiffnessDt,
                                                            agents);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                                int fwdCount = spatialGrid.GatherFourForwardNeighborBuckets(
                                    cellX,
                                    cellY,
                                    fwdStart,
                                    fwdEnd,
                                    fwdCx,
                                    fwdCy,
                                    fwdSingle,
                                    fwdHasActive);

                                for (int d = 0; d < fwdCount; d++)
                                {
                                    if (scanAllBuckets || fwdHasActive[d] != 0)
                                    {
                                        int slotStart = fwdStart[d];
                                        int slotEnd = fwdEnd[d];
                                        if (fwdSingle[d] != 0)
                                        {
                                            for (int slotJ = slotStart; slotJ < slotEnd; slotJ++)
                                            {
                                                float diffX = pxI - pbdSortedPredX[slotJ];
                                                float diffY = pyI - pbdSortedPredY[slotJ];
                                                float distSqr = diffX * diffX + diffY * diffY;
                                                if (distSqr < maxCollectSqr)
                                                {
                                                    float radiiSum = radI + spatialGrid.gridSortedRadius[slotJ];
                                                    float collectDist = 1.12f * radiiSum;
                                                    if (distSqr < collectDist * collectDist)
                                                    {
                                                        int j = spatialGrid.gridSortedAgents[slotJ];
                                                        ResolvePbdPair(
                                                            i,
                                                            j,
                                                            diffX,
                                                            diffY,
                                                            distSqr,
                                                            radiiSum,
                                                            dtScale,
                                                            softStiffnessDt,
                                                            hardMinStiffnessDt,
                                                            hardMaxStiffnessDt,
                                                            agents);
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            int targetCellX = fwdCx[d];
                                            int targetCellY = fwdCy[d];
                                            for (int slotJ = slotStart; slotJ < slotEnd; slotJ++)
                                            {
                                                if (spatialGrid.gridSortedCellX[slotJ] == targetCellX &&
                                                    spatialGrid.gridSortedCellY[slotJ] == targetCellY)
                                                {
                                                    float diffX = pxI - pbdSortedPredX[slotJ];
                                                    float diffY = pyI - pbdSortedPredY[slotJ];
                                                    float distSqr = diffX * diffX + diffY * diffY;
                                                    if (distSqr < maxCollectSqr)
                                                    {
                                                        float radiiSum = radI + spatialGrid.gridSortedRadius[slotJ];
                                                        float collectDist = 1.12f * radiiSum;
                                                        if (distSqr < collectDist * collectDist)
                                                        {
                                                            int j = spatialGrid.gridSortedAgents[slotJ];
                                                            ResolvePbdPair(
                                                                i,
                                                                j,
                                                                diffX,
                                                                diffY,
                                                                distSqr,
                                                                radiiSum,
                                                                dtScale,
                                                                softStiffnessDt,
                                                                hardMinStiffnessDt,
                                                                hardMaxStiffnessDt,
                                                                agents);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < agentsCount; i++)
                    {
                        float pxI = pbdPredX[i];
                        float pyI = pbdPredY[i];
                        float radI = spatialGrid.gridAgentRadius[i];
                        for (int j = i + 1; j < agentsCount; j++)
                        {
                            float diffX = pxI - pbdPredX[j];
                            float diffY = pyI - pbdPredY[j];
                            float distSqr = diffX * diffX + diffY * diffY;
                            float radiiSum = radI + spatialGrid.gridAgentRadius[j];
                            float collectDist = 1.12f * radiiSum;
                            if (distSqr < collectDist * collectDist)
                            {
                                ResolvePbdPair(
                                    i,
                                    j,
                                    diffX,
                                    diffY,
                                    distSqr,
                                    radiiSum,
                                    dtScale,
                                    softStiffnessDt,
                                    hardMinStiffnessDt,
                                    hardMaxStiffnessDt,
                                    agents);
                            }
                        }
                    }
                }

                for (int i = 0; i < agentsCount; i++)
                {
                    if ((pbdAgentFlags[i] & 1) == 0)
                    {
                        int overlapCount = pbdOverlapCount[i];
                        if (overlapCount > 0)
                        {
                            float divisor = 1.0f + 0.30f * (float)(overlapCount - 1);
                            float cx = pbdCorrX[i] / divisor;
                            float cy = pbdCorrY[i] / divisor;
                            float maxCorr = pbdMaxCorr[i];
                            float corrSqr = cx * cx + cy * cy;
                            if (corrSqr > maxCorr * maxCorr && corrSqr > 1e-12f)
                            {
                                float scale = maxCorr / MathUtils.Sqrt(corrSqr);
                                cx *= scale;
                                cy *= scale;
                            }
                            pbdPredX[i] += cx;
                            pbdPredY[i] += cy;
                            pbdLastOverlapCount[i] = MathUtils.Max(pbdLastOverlapCount[i], overlapCount);
                        }

                        if (overlapCount > 0 || pbdWallContact[i] != 0)
                        {
                            float wallBlockX = 0.0f;
                            float wallBlockY = 0.0f;
                            float predX = pbdPredX[i];
                            float predY = pbdPredY[i];
                            if (ProjectAgentAgainstNavMeshWalls(
                                    ref predX,
                                    ref predY,
                                    ref agents[i].currentTriangle,
                                    navMesh,
                                    true,
                                    ref wallBlockX,
                                    ref wallBlockY))
                            {
                                pbdPredX[i] = predX;
                                pbdPredY[i] = predY;
                                pbdWallContact[i] = 1;
                                pbdBlockAccumX[i] += wallBlockX;
                                pbdBlockAccumY[i] += wallBlockY;
                            }
                        }

                        float sepSqr = pbdBlockAccumX[i] * pbdBlockAccumX[i] +
                                       pbdBlockAccumY[i] * pbdBlockAccumY[i];
                        if (sepSqr > 1e-12f)
                        {
                            float sepLen = MathUtils.Sqrt(sepSqr);
                            pbdBlockNx[i] = pbdBlockAccumX[i] / sepLen;
                            pbdBlockNy[i] = pbdBlockAccumY[i] / sepLen;
                            float blockRef = 0.15f * spatialGrid.gridAgentRadius[i] * dtScale;
                            pbdBlockStrength[i] = blockRef > 1e-6f ? MathUtils.Clamp01(sepLen / blockRef) : 0.0f;
                        }
                        else
                        {
                            pbdBlockStrength[i] = 0.0f;
                        }
                    }

                    pbdCorrX[i] = 0.0f;
                    pbdCorrY[i] = 0.0f;
                    pbdOverlapCount[i] = 0;
                }

                int pairsCount = pbdPairs.Count;
                if (pairsCount > 0)
                {
                    if (pbdTouchedAgents.Capacity < agentsCount)
                    {
                        pbdTouchedAgents.Capacity = agentsCount;
                    }

                    for (int iter = 1; iter < pbdIterations; iter++)
                    {
                        pbdTouchedAgents.Clear();

                        for (int p = 0; p < pairsCount; p++)
                        {
                            PbdContactPair pair = pbdPairs[p];
                            int i = pair.agentA;
                            int j = pair.agentB;
                            float diffX = pbdPredX[i] - pbdPredX[j];
                            float diffY = pbdPredY[i] - pbdPredY[j];
                            float distSqr = diffX * diffX + diffY * diffY;

                            if (distSqr < pair.radiiSumSqr)
                            {
                                float nx = 0.0f;
                                float ny = 0.0f;
                                float dist = 0.0f;
                                if (distSqr < 1e-8f)
                                {
                                    nx = 1.0f;
                                    ny = 0.0f;
                                }
                                else
                                {
                                    dist = MathUtils.Sqrt(distSqr);
                                    float invDist = 1.0f / dist;
                                    nx = diffX * invDist;
                                    ny = diffY * invDist;
                                }

                                float pen = pair.radiiSum - dist;
                                float overlapRatio = pen * pair.invRadiiSum;
                                byte pairFlags = pair.flags;

                                if ((pairFlags & 127) == 0)
                                {
                                    if (pbdAgentIsMoving[i] != 0 || pbdAgentIsMoving[j] != 0 || overlapRatio > 0.02f)
                                    {
                                        float stiffness = MathUtils.InterpolateClamped(overlapRatio, 0.06f, 0.24f, hardMinStiffnessDt, hardMaxStiffnessDt);
                                        float pushHalf = (pen * stiffness) * 0.5f;
                                        float pushX = nx * pushHalf;
                                        float pushY = ny * pushHalf;

                                        if (pbdOverlapCount[i] == 0)
                                        {
                                            pbdTouchedAgents.Add(i);
                                        }
                                        pbdCorrX[i] += pushX;
                                        pbdCorrY[i] += pushY;
                                        pbdOverlapCount[i]++;

                                        if (pbdOverlapCount[j] == 0)
                                        {
                                            pbdTouchedAgents.Add(j);
                                        }
                                        pbdCorrX[j] -= pushX;
                                        pbdCorrY[j] -= pushY;
                                        pbdOverlapCount[j]++;
                                    }
                                }
                                else
                                {
                                    bool isStaticI = (pairFlags & 1) != 0;
                                    bool isStaticJ = (pairFlags & 2) != 0;
                                    bool softPair = (pairFlags & 4) != 0;

                                    float shareI = 0.5f;
                                    float shareJ = 0.5f;
                                    if ((pairFlags & 123) != 0)
                                    {
                                        float wI = isStaticI ? 0.0f : 1.0f;
                                        float wJ = isStaticJ ? 0.0f : 1.0f;
                                        if ((pairFlags & 32) != 0)
                                        {
                                            wI = 1.50f;
                                            wJ = 0.50f;
                                        }
                                        else if ((pairFlags & 64) != 0)
                                        {
                                            wI = 0.50f;
                                            wJ = 1.50f;
                                        }
                                        else if ((pairFlags & 8) != 0)
                                        {
                                            float yieldWeight = MathUtils.InterpolateClamped(overlapRatio, 0.08f, 0.18f, 0.60f, 1.00f);
                                            wI = yieldWeight;
                                            wJ = 2.00f - yieldWeight;
                                        }
                                        else if ((pairFlags & 16) != 0)
                                        {
                                            float yieldWeight = MathUtils.InterpolateClamped(overlapRatio, 0.08f, 0.18f, 0.60f, 1.00f);
                                            wI = 2.00f - yieldWeight;
                                            wJ = yieldWeight;
                                        }
                                        float wSum = wI + wJ;
                                        shareI = wI / wSum;
                                        shareJ = wJ / wSum;
                                    }

                                    float stiffness = softPair
                                        ? softStiffnessDt
                                        : MathUtils.InterpolateClamped(overlapRatio, 0.06f, 0.24f, hardMinStiffnessDt, hardMaxStiffnessDt);
                                    float push = pen * stiffness;

                                    if (!isStaticI)
                                    {
                                        float pushI = push * shareI;
                                        if (pbdOverlapCount[i] == 0)
                                        {
                                            pbdTouchedAgents.Add(i);
                                        }
                                        pbdCorrX[i] += nx * pushI;
                                        pbdCorrY[i] += ny * pushI;
                                        pbdOverlapCount[i]++;
                                    }
                                    if (!isStaticJ)
                                    {
                                        float pushJ = push * shareJ;
                                        if (pbdOverlapCount[j] == 0)
                                        {
                                            pbdTouchedAgents.Add(j);
                                        }
                                        pbdCorrX[j] -= nx * pushJ;
                                        pbdCorrY[j] -= ny * pushJ;
                                        pbdOverlapCount[j]++;
                                    }
                                }
                            }
                        }

                        int touchedCount = pbdTouchedAgents.Count;
                        if (touchedCount == 0)
                        {
                            break;
                        }

                        bool checkWallClamp = iter + 1 < pbdIterations;
                        for (int t = 0; t < touchedCount; t++)
                        {
                            int idx = pbdTouchedAgents[t];
                            int overlapCount = pbdOverlapCount[idx];
                            if (overlapCount > 0)
                            {
                                float divisor = 1.0f + 0.30f * (float)(overlapCount - 1);
                                float cx = pbdCorrX[idx] / divisor;
                                float cy = pbdCorrY[idx] / divisor;
                                float maxCorr = pbdMaxCorr[idx];
                                float corrSqr = cx * cx + cy * cy;
                                if (corrSqr > maxCorr * maxCorr && corrSqr > 1e-12f)
                                {
                                    float scale = maxCorr / MathUtils.Sqrt(corrSqr);
                                    cx *= scale;
                                    cy *= scale;
                                }
                                pbdPredX[idx] += cx;
                                pbdPredY[idx] += cy;
                                pbdLastOverlapCount[idx] = MathUtils.Max(pbdLastOverlapCount[idx], overlapCount);

                                if (checkWallClamp && pbdWallContact[idx] != 0)
                                {
                                    float dummyBx = 0.0f;
                                    float dummyBy = 0.0f;
                                    float predX = pbdPredX[idx];
                                    float predY = pbdPredY[idx];
                                    if (ProjectAgentAgainstNavMeshWalls(
                                            ref predX,
                                            ref predY,
                                            ref agents[idx].currentTriangle,
                                            navMesh,
                                            false,
                                            ref dummyBx,
                                            ref dummyBy))
                                    {
                                        pbdPredX[idx] = predX;
                                        pbdPredY[idx] = predY;
                                        pbdWallContact[idx] = 1;
                                    }
                                }
                            }

                            pbdCorrX[idx] = 0.0f;
                            pbdCorrY[idx] = 0.0f;
                            pbdOverlapCount[idx] = 0;
                        }
                    }
                }
            }

            for (int i = 0; i < agentsCount; i++)
            {
                if (spatialGrid.gridAgentIsStatic[i] == 0)
                {
                    float rawDensity = MathUtils.Clamp01((float)pbdLastOverlapCount[i] / 3.0f);
                    agents[i].density = densityDecayDt * agents[i].density + (1.0f - densityDecayDt) * rawDensity;
                    agents[i].powerFactorSum = (float)pbdLastOverlapCount[i];

                    Float2 currentPosition = agentPositions[i];
                    Float2 newPosition = new Float2(pbdPredX[i], pbdPredY[i]);
                    Float2 disp = newPosition - currentPosition;
                    float speedDeltaTime = agents[i].speed * deltaTime;
                    Float2 realized = Float2.Zero();

                    float sleepDispSqr = (!agents[i].followingPath && pbdLastOverlapCount[i] == 0) ? 1e-6f : 1e-10f;
                    if (disp.LengthSquared() < sleepDispSqr && !forceWalkableCheck && agents[i].wallContactSteps == 0)
                    {
                        agents[i].finalVelocity = Float2.Zero();
                        if (pbdWallContact[i] != 0)
                        {
                            agents[i].wallContactSteps++;
                        }
                        else
                        {
                            agents[i].wallContactSteps = 0;
                        }
                    }
                    else
                    {
                        if (speedDeltaTime > 0.0f && disp.LengthSquared() > speedDeltaTime * speedDeltaTime)
                        {
                            disp = disp.Normalized() * speedDeltaTime;
                            newPosition = currentPosition + disp;
                        }

                        GetNearestWalkablePositionResult res = navMesh.TryMoveToWalkableAreaCached(newPosition, ref agents[i].currentTriangle);
                        if (res.wasMoved)
                        {
                            newPosition = res.position;
                            agents[i].wallContactSteps++;
                        }
                        else if (pbdWallContact[i] != 0)
                        {
                            agents[i].wallContactSteps++;
                        }
                        else
                        {
                            agents[i].wallContactSteps = 0;
                        }

                        realized = newPosition - currentPosition;
                        Float2 velocitySample = realized;
                        if (velocitySample.LengthSquared() > speedDeltaTime * speedDeltaTime && speedDeltaTime > 0.0f)
                        {
                            velocitySample = velocitySample.Normalized() * speedDeltaTime;
                        }

                        if (res.wasMoved && speedDeltaTime > 0.0f && realized.LengthSquared() > speedDeltaTime * speedDeltaTime)
                        {
                            Float2 clampedStep = realized.Normalized() * speedDeltaTime;
                            Float2 clampedPos = currentPosition + clampedStep;
                            bool clampedWalkable = navMesh.worldBounds.IsInside(clampedPos) &&
                                                   navMesh.FindUnwalkableTriangleForPoint(clampedPos) == -1;
                            if (clampedWalkable)
                            {
                                realized = clampedStep;
                                agents[i].currentTriangle = navMesh.FindWalkableTriangleForPoint(clampedPos);
                            }
                            else
                            {
                                bool currentWalkable = navMesh.worldBounds.IsInside(currentPosition) &&
                                                       navMesh.FindUnwalkableTriangleForPoint(currentPosition) == -1;
                                if (!currentWalkable)
                                {
                                    realized = clampedStep;
                                    agents[i].currentTriangle = -1;
                                }
                                else
                                {
                                    Float2 slideProbe = currentPosition + clampedStep * 0.45f;
                                    GetNearestWalkablePositionResult slideRes = navMesh.TryMoveToWalkableAreaCached(slideProbe, ref agents[i].currentTriangle);
                                    Float2 slideStep = slideRes.position - currentPosition;
                                    bool slideValid =
                                        slideStep.LengthSquared() <= speedDeltaTime * speedDeltaTime &&
                                        navMesh.worldBounds.IsInside(slideRes.position) &&
                                        navMesh.FindUnwalkableTriangleForPoint(slideRes.position) == -1;
                                    if (slideValid)
                                    {
                                        realized = slideStep;
                                        velocitySample = slideStep;
                                    }
                                    else
                                    {
                                        realized = Float2.Zero();
                                        velocitySample = Float2.Zero();
                                        agents[i].currentTriangle = navMesh.FindWalkableTriangleForPoint(currentPosition);
                                    }
                                }
                            }
                        }

                        agents[i].finalVelocity = (agents[i].finalVelocity * prevDtRatio) * velFeedbackDt + velocitySample * (1.0f - velFeedbackDt);
                        agentPositions[i] = currentPosition + realized;
                    }

                    if (agents[i].followingPath && !agents[i].destinationUpdateNeeded)
                    {
                        float forwardDisp = realized.x * agents[i].pathVelocity.x + realized.y * agents[i].pathVelocity.y;
                        if (pbdBlockedByArrived[i] != 0 && forwardDisp < 0.35f * speedDeltaTime)
                        {
                            pbdCrowdArriveTime[i] += deltaTime;
                            if (pbdCrowdArriveTime[i] >= 0.22f)
                            {
                                int wpCount = agents[i].waypoints.Count;
                                Float2 lastWp = (wpCount > 0) ? agents[i].waypoints[wpCount - 1] : agents[i].destination;
                                bool destUnwalkable = navMesh.IsDestinationUnreachableOrUnwalkable(agentPositions[i], agents[i].destination);
                                bool lastWpIsGoal =
                                    (wpCount > 0) &&
                                    (((lastWp - agents[i].destination).LengthSquared() <= 1.0f) || destUnwalkable);
                                bool flowGoalDirect = false;
                                if (!lastWpIsGoal && IsFlowFieldAgent(i))
                                {
                                    int slot = flowFieldManager.goalSlotByAgent[i];
                                    Float2 resolvedGoal = flowFieldManager.agentResolvedGoal[i];
                                    int curTri = agents[i].currentTriangle;
                                    int costCount = flowFieldManager.flowFields[slot].triangleCost.Count;
                                    if (curTri >= 0 &&
                                        curTri < costCount &&
                                        flowFieldManager.flowFields[slot].IsTriangleCovered(curTri) &&
                                        flowFieldManager.flowFields[slot].triangleCost[curTri] <= 40.0f)
                                    {
                                        Float2 toGoal = resolvedGoal - agentPositions[i];
                                        float toGoalLenSqr = toGoal.LengthSquared();
                                        Float2 pulledGoal = resolvedGoal;
                                        if (toGoalLenSqr > 0.01f)
                                        {
                                            float toGoalLen = MathUtils.Sqrt(toGoalLenSqr);
                                            float pullDistance = MathUtils.Min(0.05f, toGoalLen * 0.25f);
                                            pulledGoal = resolvedGoal - toGoal * (pullDistance / toGoalLen);
                                        }
                                        flowGoalDirect = navMesh.CanPointsBeReachedInStraightLine(agentPositions[i], pulledGoal);
                                    }
                                }

                                bool canReachLastWp = false;
                                if (lastWpIsGoal)
                                {
                                    Float2 toTarget = lastWp - agentPositions[i];
                                    float toTargetLenSqr = toTarget.LengthSquared();
                                    Float2 pulledTarget = lastWp;
                                    if (toTargetLenSqr > 0.01f)
                                    {
                                        float toTargetLen = MathUtils.Sqrt(toTargetLenSqr);
                                        float pullDistance = MathUtils.Min(0.05f, toTargetLen * 0.25f);
                                        pulledTarget = lastWp - toTarget * (pullDistance / toTargetLen);
                                    }
                                    canReachLastWp = navMesh.CanPointsBeReachedInStraightLine(agentPositions[i], pulledTarget);
                                }

                                if ((lastWpIsGoal && canReachLastWp) || flowGoalDirect)
                                {
                                    agents[i].followingPath = false;
                                    agents[i].destinationUpdateNeeded = false;
                                    agents[i].searchPathLater = false;
                                    agents[i].currentWaypointIndex = wpCount;
                                    agents[i].pathVelocity = Float2.Zero();
                                    agents[i].pathMovementFailuresCount = 0;
                                    if (i < flowFieldManager.goalSlotByAgent.Count)
                                    {
                                        flowFieldManager.goalSlotByAgent[i] = -1;
                                    }
                                }
                                else if (!lastWpIsGoal && !flowGoalDirect)
                                {
                                    agents[i].destinationUpdateNeeded = true;
                                }
                                pbdCrowdArriveTime[i] = 0.0f;
                            }
                        }
                        else
                        {
                            pbdCrowdArriveTime[i] = MathUtils.Max(0.0f, pbdCrowdArriveTime[i] - 2.0f * deltaTime);
                        }
                    }
                    else
                    {
                        pbdCrowdArriveTime[i] = 0.0f;
                    }
                }
            }

            pbdLastDeltaTime = deltaTime;
        }
    }
}
