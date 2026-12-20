using System.Collections.Generic;

namespace Rts
{
    public class DampedCrowdSolver
    {
        public float epsilon;
        public float dampedLastDeltaTime;
        public List<float> dampedCrowdArriveTime;

        int[] nbStart;
        int[] nbEnd;
        int[] nbCx;
        int[] nbCy;
        byte[] nbSingle;
        ushort[] nbDirMask;

        public DampedCrowdSolver()
        {
            epsilon = 0.001f;
            dampedLastDeltaTime = 0.0f;
            dampedCrowdArriveTime = new List<float>();

            nbStart = new int[9];
            nbEnd = new int[9];
            nbCx = new int[9];
            nbCy = new int[9];
            nbSingle = new byte[9];
            nbDirMask = new ushort[9];
        }

        public static void AccumulateDampedOverlapAvoidance(
            Float2 relative,
            float distanceSquare,
            float radiiSum,
            bool isSoftAvoidance,
            float slipStrength,
            Float2 rightDir,
            float epsilon,
            int agentIndex,
            int neighbourIndex,
            ref Float2 avoidanceVelocity,
            ref Float2 softAvoidanceVelocity,
            ref bool hasSoftAvoidance,
            ref float powerFactorSum)
        {
            if (distanceSquare < epsilon)
            {
                distanceSquare = epsilon;
            }

            float distance = MathUtils.Sqrt(distanceSquare);
            float inverseDistance = 1.0f / distance;
            Float2 normal = new Float2(relative.x * inverseDistance, relative.y * inverseDistance);
            float overlapRatio = MathUtils.Clamp01((radiiSum - distance) / radiiSum);

            if (isSoftAvoidance)
            {
                softAvoidanceVelocity += normal * (0.35f + 0.65f * overlapRatio);
                hasSoftAvoidance = true;
            }
            else
            {
                float overlapSqr = overlapRatio * overlapRatio;
                float weight = 9.0f * overlapRatio + 55.0f * overlapSqr + 260.0f * overlapSqr * overlapRatio;
                avoidanceVelocity += normal * weight;
                powerFactorSum += weight;
                if (slipStrength > 0.0f)
                {
                    float lateral = relative.x * rightDir.x + relative.y * rightDir.y;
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
                        sideSign = (((agentIndex + neighbourIndex) & 1) == 0) ? 1.0f : -1.0f;
                    }
                    float slipMag = slipStrength * MathUtils.Min(weight, 1.8f);
                    avoidanceVelocity += rightDir * (sideSign * slipMag);
                }
            }
        }

        public void CalculateDampedFinalVelocities(
            List<Agent> agents,
            List<Float2> agentPositions,
            NavMesh navMesh,
            float deltaTime,
            int i,
            bool forceWalkableCheck,
            float prevDtRatio,
            float dtScale,
            bool isUnitDt,
            float densityDecayDt,
            bool blockedByArrived)
        {
            float previousDensity = agents[i].density;
            float density = MathUtils.Clamp01(agents[i].powerFactorSum / 12.0f);
            density = densityDecayDt * previousDensity + (1.0f - densityDecayDt) * density;
            agents[i].density = density;

            Float2 finalVelocity = agents[i].finalVelocity * prevDtRatio;
            if (agents[i].powerFactorSum > 0.0f && agents[i].localAvoidanceVelocity.LengthSquared() > 1e-8f)
            {
                Float2 avoidDir = agents[i].localAvoidanceVelocity.Normalized();
                float inward = -(finalVelocity.x * avoidDir.x + finalVelocity.y * avoidDir.y);
                if (inward > 0.0f)
                {
                    float arrest = MathUtils.Clamp01(agents[i].powerFactorSum / 4.0f) * 0.45f * (1.0f - 0.5f * density);
                    finalVelocity += avoidDir * (inward * arrest);
                }
            }

            float baseSmoothing = MathUtils.InterpolateClamped(density, 0.0f, 1.0f, 0.78f, 0.93f);
            float currentVelocitySmoothingFactor = isUnitDt ? baseSmoothing : MathUtils.Pow(baseSmoothing, dtScale);

            float speedDeltaTime = agents[i].speed * deltaTime;
            Float2 desiredVelocity = agents[i].pathVelocity + agents[i].localAvoidanceVelocity;
            float desiredLenSqr = desiredVelocity.LengthSquared();

            if (desiredLenSqr <= 1e-8f)
            {
                finalVelocity = finalVelocity * currentVelocitySmoothingFactor;
                if (finalVelocity.LengthSquared() < 1e-8f)
                {
                    finalVelocity = Float2.Zero();
                    if (!forceWalkableCheck && agents[i].wallContactSteps == 0)
                    {
                        agents[i].finalVelocity = Float2.Zero();
                        dampedCrowdArriveTime[i] = 0.0f;
                        return;
                    }
                }
            }
            else
            {
                Float2 targetStep = desiredLenSqr > 1.0f
                    ? (desiredVelocity.Normalized() * speedDeltaTime)
                    : (desiredVelocity * speedDeltaTime);
                finalVelocity = finalVelocity * currentVelocitySmoothingFactor +
                                targetStep * (1.0f - currentVelocitySmoothingFactor);
            }

            Float2 currentPosition = agentPositions[i];
            Float2 newPosition = currentPosition + finalVelocity;
            GetNearestWalkablePositionResult getNearestWalkablePositionResult = navMesh.TryMoveToWalkableAreaCached(newPosition, ref agents[i].currentTriangle);

            if (getNearestWalkablePositionResult.wasMoved)
            {
                newPosition = getNearestWalkablePositionResult.position;
                agents[i].wallContactSteps++;
            }
            else
            {
                agents[i].wallContactSteps = 0;
            }

            Float2 realized = newPosition - currentPosition;
            Float2 velocitySample = realized;
            if (speedDeltaTime > 0.0f && velocitySample.LengthSquared() > speedDeltaTime * speedDeltaTime)
            {
                velocitySample = velocitySample.Normalized() * speedDeltaTime;
            }

            if (getNearestWalkablePositionResult.wasMoved &&
                speedDeltaTime > 0.0f &&
                realized.LengthSquared() > speedDeltaTime * speedDeltaTime)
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

            finalVelocity = velocitySample;
            agents[i].finalVelocity = velocitySample;
            agentPositions[i] = currentPosition + realized;

            if (agents[i].followingPath && !agents[i].destinationUpdateNeeded)
            {
                float forwardDisp = finalVelocity.x * agents[i].pathVelocity.x + finalVelocity.y * agents[i].pathVelocity.y;
                if (blockedByArrived && forwardDisp < 0.35f * speedDeltaTime)
                {
                    dampedCrowdArriveTime[i] += deltaTime;
                        if (dampedCrowdArriveTime[i] >= 0.22f)
                        {
                            int wpCount = agents[i].waypoints.Count;
                            Float2 lastWp = (wpCount > 0) ? agents[i].waypoints[wpCount - 1] : agents[i].destination;
                            bool lastWpIsGoal =
                                (wpCount > 0) &&
                                (((lastWp - agents[i].destination).LengthSquared() <= 1.0f) ||
                                 navMesh.IsDestinationUnreachableOrUnwalkable(agentPositions[i], agents[i].destination));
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

                            if (lastWpIsGoal && canReachLastWp)
                            {
                                agents[i].followingPath = false;
                                agents[i].currentWaypointIndex = wpCount;
                                agents[i].pathVelocity = Float2.Zero();
                                agents[i].pathMovementFailuresCount = 0;
                            }
                            else if (!lastWpIsGoal)
                            {
                                agents[i].destinationUpdateNeeded = true;
                            }
                            dampedCrowdArriveTime[i] = 0.0f;
                        }
                }
                else
                {
                    dampedCrowdArriveTime[i] = MathUtils.Max(0.0f, dampedCrowdArriveTime[i] - 2.0f * deltaTime);
                }
            }
            else
            {
                dampedCrowdArriveTime[i] = 0.0f;
            }
        }

        public void CalculateVelocitiesDirect(
            CrowdSpatialGrid spatialGrid,
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            NavMesh navMesh,
            float deltaTime,
            bool forceWalkableCheck)
        {
            int agentsCount = agents.Count;
            float inverseDeltaTime = deltaTime > 1e-6f ? (1.0f / deltaTime) : 0.0f;
            float prevInverseDeltaTime = dampedLastDeltaTime > 1e-6f ? (1.0f / dampedLastDeltaTime) : inverseDeltaTime;
            spatialGrid.PopulateAgentGridCache(agents, agentPositions, agentTypes, prevInverseDeltaTime);
            float prevDtRatio = dampedLastDeltaTime > 1e-6f ? MathUtils.Clamp(deltaTime / dampedLastDeltaTime, 0.25f, 4.0f) : 1.0f;
            float dtScale = MathUtils.Clamp(deltaTime * 60.0f, 0.20f, 2.0f);
            bool isUnitDt = MathUtils.Abs(dtScale - 1.0f) < 1e-4f;
            float densityDecayDt = isUnitDt ? 0.90f : MathUtils.Pow(0.90f, dtScale);

            int prevArriveCount = dampedCrowdArriveTime.Count;
            dampedCrowdArriveTime.Resize(agentsCount);
            for (int a = prevArriveCount; a < agentsCount; a++)
            {
                dampedCrowdArriveTime[a] = 0.0f;
            }

            for (int i = 0; i < agentsCount; i++)
            {
                int agentTypeIndex = agents[i].agentTypeIndex;
                if (!agentTypes[agentTypeIndex].isStatic)
                {
                    Float2 agentPosition = agentPositions[i];
                    float radius = spatialGrid.gridAgentRadius[i];
                    Float2 pathDir = agents[i].pathVelocity;
                    Float2 rightDir = new Float2(pathDir.y, -pathDir.x);
                    float agentSpeed = agents[i].speed;
                    bool hasPathDir = agents[i].followingPath && pathDir.LengthSquared() > 0.25f;
                    float myVelSqr = spatialGrid.gridAgentVelX[i] * spatialGrid.gridAgentVelX[i] +
                                     spatialGrid.gridAgentVelY[i] * spatialGrid.gridAgentVelY[i];
                    bool isStalledI = myVelSqr < 0.09f * agentSpeed * agentSpeed;
                    int waypointsCountI = agents[i].waypoints.Count;
                    bool onFinalWaypointI =
                        agents[i].followingPath &&
                        !agents[i].destinationUpdateNeeded &&
                        waypointsCountI > 0 &&
                        agents[i].currentWaypointIndex + 1 >= waypointsCountI;
                    bool blockedByArrived = false;
                    Float2 toDestination = agents[i].destination - agentPosition;
                    float distToDestSqr = toDestination.LengthSquared();
                    float destinationMinSqr = 4.0f * radius * radius;
                    bool canPredictAvoidance =
                        agents[i].followingPath &&
                        agents[i].powerFactorSum == 0.0f &&
                        agents[i].density < 0.15f &&
                        agents[i].wallContactSteps == 0 &&
                        agentSpeed > 0.001f &&
                        pathDir.LengthSquared() > 0.5f &&
                        distToDestSqr > destinationMinSqr;

                    Float2 avoidanceVelocity = Float2.Zero();
                    Float2 softAvoidanceVelocity = Float2.Zero();
                    bool hasSoftAvoidance = false;
                    float powerFactorSum = 0.0f;

                    if (!canPredictAvoidance)
                    {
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
                                    float slipStrength = 0.0f;
                                    if (hasPathDir &&
                                        spatialGrid.gridAgentIsSoft[j] == 0 &&
                                        spatialGrid.gridAgentIsStatic[j] == 0)
                                    {
                                        if (agents[j].followingPath)
                                        {
                                            float pathDot = pathDir.x * agents[j].pathVelocity.x + pathDir.y * agents[j].pathVelocity.y;
                                            if (pathDot < -0.2f)
                                            {
                                                slipStrength = 0.30f;
                                            }
                                            else if (pathDot >= 0.2f)
                                            {
                                                float otherVelSqr = spatialGrid.gridAgentVelX[j] * spatialGrid.gridAgentVelX[j] +
                                                                    spatialGrid.gridAgentVelY[j] * spatialGrid.gridAgentVelY[j];
                                                bool isStalledOther = otherVelSqr < 0.09f * agents[j].speed * agents[j].speed;
                                                if (isStalledI || isStalledOther)
                                                {
                                                    slipStrength = 0.24f;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            slipStrength = 0.26f;
                                            if (onFinalWaypointI &&
                                                !blockedByArrived &&
                                                agents[i].waypoints.Count > 0 &&
                                                agents[j].waypoints.Count > 0 &&
                                                !agents[j].destinationUpdateNeeded &&
                                                !agents[j].searchPathLater &&
                                                (agents[i].destination - agents[j].destination).LengthSquared() <= 0.0625f &&
                                                (agents[i].waypoints[agents[i].waypoints.Count - 1] - agents[j].waypoints[agents[j].waypoints.Count - 1]).LengthSquared() <= 1.0f)
                                            {
                                                float forwardDot = -(relative.x * pathDir.x + relative.y * pathDir.y);
                                                if (forwardDot > 0.0f && forwardDot * forwardDot > 0.1225f * distanceSquare)
                                                {
                                                    blockedByArrived = true;
                                                }
                                            }
                                        }
                                    }
                                    AccumulateDampedOverlapAvoidance(
                                        relative,
                                        distanceSquare,
                                        radiiSum,
                                        spatialGrid.gridAgentIsSoft[j] != 0,
                                        slipStrength,
                                        rightDir,
                                        epsilon,
                                        i,
                                        j,
                                        ref avoidanceVelocity,
                                        ref softAvoidanceVelocity,
                                        ref hasSoftAvoidance,
                                        ref powerFactorSum);
                                }
                            }
                        }
                    }
                    else
                    {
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
                        float predictiveLateralSteer = 0.0f;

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
                                    float slipStrength = 0.0f;
                                    if (hasPathDir &&
                                        spatialGrid.gridAgentIsSoft[j] == 0 &&
                                        spatialGrid.gridAgentIsStatic[j] == 0)
                                    {
                                        if (agents[j].followingPath)
                                        {
                                            float pathDot = pathDir.x * agents[j].pathVelocity.x + pathDir.y * agents[j].pathVelocity.y;
                                            if (pathDot < -0.2f)
                                            {
                                                slipStrength = 0.30f;
                                            }
                                            else if (pathDot >= 0.2f)
                                            {
                                                float otherVelSqr = spatialGrid.gridAgentVelX[j] * spatialGrid.gridAgentVelX[j] +
                                                                    spatialGrid.gridAgentVelY[j] * spatialGrid.gridAgentVelY[j];
                                                bool isStalledOther = otherVelSqr < 0.09f * agents[j].speed * agents[j].speed;
                                                if (isStalledI || isStalledOther)
                                                {
                                                    slipStrength = 0.24f;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            slipStrength = 0.26f;
                                            if (onFinalWaypointI &&
                                                !blockedByArrived &&
                                                agents[i].waypoints.Count > 0 &&
                                                agents[j].waypoints.Count > 0 &&
                                                !agents[j].destinationUpdateNeeded &&
                                                !agents[j].searchPathLater &&
                                                (agents[i].destination - agents[j].destination).LengthSquared() <= 0.0625f &&
                                                (agents[i].waypoints[agents[i].waypoints.Count - 1] - agents[j].waypoints[agents[j].waypoints.Count - 1]).LengthSquared() <= 1.0f)
                                            {
                                                float forwardDot = -(relative.x * pathDir.x + relative.y * pathDir.y);
                                                if (forwardDot > 0.0f && forwardDot * forwardDot > 0.1225f * distanceSquare)
                                                {
                                                    blockedByArrived = true;
                                                }
                                            }
                                        }
                                    }
                                    AccumulateDampedOverlapAvoidance(
                                        relative,
                                        distanceSquare,
                                        radiiSum,
                                        spatialGrid.gridAgentIsSoft[j] != 0,
                                        slipStrength,
                                        rightDir,
                                        epsilon,
                                        i,
                                        j,
                                        ref avoidanceVelocity,
                                        ref softAvoidanceVelocity,
                                        ref hasSoftAvoidance,
                                        ref powerFactorSum);
                                }
                                else if (powerFactorSum == 0.0f &&
                                         !hasSoftAvoidance &&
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

                        if (powerFactorSum == 0.0f &&
                            !hasSoftAvoidance &&
                            predictiveLateralSteer != 0.0f)
                        {
                            float clampedSteer = MathUtils.Clamp(predictiveLateralSteer * agentPredictScale, -1.0f, 1.0f);
                            avoidanceVelocity = rightDir * clampedSteer;
                        }
                    }

                    if (hasSoftAvoidance)
                    {
                        softAvoidanceVelocity.Normalize();
                        softAvoidanceVelocity = softAvoidanceVelocity * (agents[i].pathVelocity.Length() * 0.8f);
                        avoidanceVelocity += softAvoidanceVelocity;
                    }

                    agents[i].localAvoidanceVelocity = avoidanceVelocity;
                    agents[i].powerFactorSum = powerFactorSum;
                    CalculateDampedFinalVelocities(
                        agents,
                        agentPositions,
                        navMesh,
                        deltaTime,
                        i,
                        forceWalkableCheck,
                        prevDtRatio,
                        dtScale,
                        isUnitDt,
                        densityDecayDt,
                        blockedByArrived);
                }
            }

            dampedLastDeltaTime = deltaTime;
        }

        public void CalculateVelocitiesWithSpatialGrid(
            CrowdSpatialGrid spatialGrid,
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            NavMesh navMesh,
            float deltaTime,
            bool forceWalkableCheck)
        {
            int agentsCount = agents.Count;
            float inverseDeltaTime = deltaTime > 1e-6f ? (1.0f / deltaTime) : 0.0f;
            float prevInverseDeltaTime = dampedLastDeltaTime > 1e-6f ? (1.0f / dampedLastDeltaTime) : inverseDeltaTime;
            spatialGrid.PopulateAgentGridCache(agents, agentPositions, agentTypes, prevInverseDeltaTime);
            float prevDtRatio = dampedLastDeltaTime > 1e-6f ? MathUtils.Clamp(deltaTime / dampedLastDeltaTime, 0.25f, 4.0f) : 1.0f;
            float dtScale = MathUtils.Clamp(deltaTime * 60.0f, 0.20f, 2.0f);
            bool isUnitDt = MathUtils.Abs(dtScale - 1.0f) < 1e-4f;
            float densityDecayDt = isUnitDt ? 0.90f : MathUtils.Pow(0.90f, dtScale);

            int prevArriveCount = dampedCrowdArriveTime.Count;
            dampedCrowdArriveTime.Resize(agentsCount);
            for (int a = prevArriveCount; a < agentsCount; a++)
            {
                dampedCrowdArriveTime[a] = 0.0f;
            }

            int nonEmptyCount = spatialGrid.gridNonEmptyBuckets.Count;
            for (int nbIdx = 0; nbIdx < nonEmptyCount; nbIdx++)
            {
                int b = spatialGrid.gridNonEmptyBuckets[nbIdx];
                int bStart = spatialGrid.gridBucketStarts[b];
                int bEnd = spatialGrid.gridBucketStarts[b + 1];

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
                    if (spatialGrid.gridAgentIsStatic[i] == 0)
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

                        bool skipIdle =
                            !forceWalkableCheck &&
                            agents[i].wallContactSteps == 0 &&
                            spatialGrid.gridAgentIsActive[i] == 0 &&
                            anyActive == 0;

                        if (skipIdle)
                        {
                            agents[i].localAvoidanceVelocity = Float2.Zero();
                            agents[i].powerFactorSum = 0.0f;
                            agents[i].finalVelocity = Float2.Zero();
                            if (agents[i].density > 0.0f)
                            {
                                agents[i].density = densityDecayDt * agents[i].density;
                                if (agents[i].density < 1e-6f)
                                {
                                    agents[i].density = 0.0f;
                                }
                            }
                            dampedCrowdArriveTime[i] = 0.0f;
                        }
                        else
                        {
                            Float2 agentPosition = new Float2(spatialGrid.gridSortedPosX[slotI], spatialGrid.gridSortedPosY[slotI]);
                            float radius = spatialGrid.gridSortedRadius[slotI];
                            float maxOverlapRad = radius + spatialGrid.gridMaxRadius;
                            float maxOverlapSqr = maxOverlapRad * maxOverlapRad;

                            Float2 pathDir = agents[i].pathVelocity;
                            Float2 rightDir = new Float2(pathDir.y, -pathDir.x);
                            float agentSpeed = agents[i].speed;
                            bool hasPathDir = agents[i].followingPath && pathDir.LengthSquared() > 0.25f;
                            float myVelSqr = spatialGrid.gridSortedVelX[slotI] * spatialGrid.gridSortedVelX[slotI] +
                                             spatialGrid.gridSortedVelY[slotI] * spatialGrid.gridSortedVelY[slotI];
                            bool isStalledI = myVelSqr < 0.09f * agentSpeed * agentSpeed;
                            int waypointsCountI = agents[i].waypoints.Count;
                            bool onFinalWaypointI =
                                agents[i].followingPath &&
                                !agents[i].destinationUpdateNeeded &&
                                waypointsCountI > 0 &&
                                agents[i].currentWaypointIndex + 1 >= waypointsCountI;
                            bool blockedByArrived = false;
                            Float2 toDestination = agents[i].destination - agentPosition;
                            float distToDestSqr = toDestination.LengthSquared();
                            float destinationMinSqr = 4.0f * radius * radius;
                            bool canPredictAvoidance =
                                agents[i].followingPath &&
                                agents[i].powerFactorSum == 0.0f &&
                                agents[i].density < 0.15f &&
                                agents[i].wallContactSteps == 0 &&
                                agentSpeed > 0.001f &&
                                pathDir.LengthSquared() > 0.5f &&
                                distToDestSqr > destinationMinSqr;

                            Float2 avoidanceVelocity = Float2.Zero();
                            Float2 softAvoidanceVelocity = Float2.Zero();
                            bool hasSoftAvoidance = false;
                            float powerFactorSum = 0.0f;

                            for (int n = 0; n < nbCount; n++)
                            {
                                int slotStart = nbStart[n];
                                int slotEnd = nbEnd[n];
                                int targetCellX = nbCx[n];
                                int targetCellY = nbCy[n];
                                bool nbIsSingle = nbSingle[n] != 0;

                                for (int slot = slotStart; slot < slotEnd; slot++)
                                {
                                    if (nbIsSingle ||
                                        (spatialGrid.gridSortedCellX[slot] == targetCellX &&
                                         spatialGrid.gridSortedCellY[slot] == targetCellY))
                                    {
                                        float relX = agentPosition.x - spatialGrid.gridSortedPosX[slot];
                                        float relY = agentPosition.y - spatialGrid.gridSortedPosY[slot];
                                        float distanceSquare = relX * relX + relY * relY;
                                        if (distanceSquare < maxOverlapSqr)
                                        {
                                            int neighbour = spatialGrid.gridSortedAgents[slot];
                                            if (neighbour != i)
                                            {
                                                float radiiSum = radius + spatialGrid.gridSortedRadius[slot];
                                                float radiiSumSquare = radiiSum * radiiSum;
                                                if (distanceSquare < radiiSumSquare)
                                                {
                                                    Float2 relative = new Float2(relX, relY);
                                                    byte isSoftOther = spatialGrid.gridSortedIsSoft[slot];
                                                    float slipStrength = 0.0f;
                                                    if (hasPathDir &&
                                                        isSoftOther == 0 &&
                                                        spatialGrid.gridAgentIsStatic[neighbour] == 0)
                                                    {
                                                        if (agents[neighbour].followingPath)
                                                        {
                                                            float pathDot = pathDir.x * agents[neighbour].pathVelocity.x + pathDir.y * agents[neighbour].pathVelocity.y;
                                                            if (pathDot < -0.2f)
                                                            {
                                                                slipStrength = 0.30f;
                                                            }
                                                            else if (pathDot >= 0.2f)
                                                            {
                                                                float otherVelX = spatialGrid.gridSortedVelX[slot];
                                                                float otherVelY = spatialGrid.gridSortedVelY[slot];
                                                                float otherVelSqr = otherVelX * otherVelX + otherVelY * otherVelY;
                                                                bool isStalledOther = otherVelSqr < 0.09f * agents[neighbour].speed * agents[neighbour].speed;
                                                                if (isStalledI || isStalledOther)
                                                                {
                                                                    slipStrength = 0.24f;
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            slipStrength = 0.26f;
                                                            if (onFinalWaypointI &&
                                                                !blockedByArrived &&
                                                                agents[i].waypoints.Count > 0 &&
                                                                agents[neighbour].waypoints.Count > 0 &&
                                                                !agents[neighbour].destinationUpdateNeeded &&
                                                                !agents[neighbour].searchPathLater &&
                                                                (agents[i].destination - agents[neighbour].destination).LengthSquared() <= 0.0625f &&
                                                                (agents[i].waypoints[agents[i].waypoints.Count - 1] - agents[neighbour].waypoints[agents[neighbour].waypoints.Count - 1]).LengthSquared() <= 1.0f)
                                                            {
                                                                float forwardDot = -(relative.x * pathDir.x + relative.y * pathDir.y);
                                                                if (forwardDot > 0.0f && forwardDot * forwardDot > 0.1225f * distanceSquare)
                                                                {
                                                                    blockedByArrived = true;
                                                                }
                                                            }
                                                        }
                                                    }
                                                    AccumulateDampedOverlapAvoidance(
                                                        relative,
                                                        distanceSquare,
                                                        radiiSum,
                                                        isSoftOther != 0,
                                                        slipStrength,
                                                        rightDir,
                                                        epsilon,
                                                        i,
                                                        neighbour,
                                                        ref avoidanceVelocity,
                                                        ref softAvoidanceVelocity,
                                                        ref hasSoftAvoidance,
                                                        ref powerFactorSum);
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                            if (canPredictAvoidance &&
                                powerFactorSum == 0.0f &&
                                !hasSoftAvoidance)
                            {
                                float myVx = pathDir.x * agentSpeed;
                                float myVy = pathDir.y * agentSpeed;
                                int sector = CrowdSpatialGrid.ComputeVelocitySector16(myVx, myVy);
                                ushort opposingMask = CrowdSpatialGrid.ComputeOpposingSectorMask16(sector);

                                if ((combinedDirMask & opposingMask) != 0)
                                {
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
                                    float predictiveLateralSteer = 0.0f;

                                    spatialGrid.EvaluateHoistedCpaAvoidance(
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
                                        false,
                                        out predictiveLateralSteer);

                                    if (predictiveLateralSteer != 0.0f)
                                    {
                                        float clampedSteer = MathUtils.Clamp(predictiveLateralSteer * agentPredictScale, -1.0f, 1.0f);
                                        avoidanceVelocity = rightDir * clampedSteer;
                                    }
                                }
                            }

                            if (hasSoftAvoidance)
                            {
                                softAvoidanceVelocity.Normalize();
                                softAvoidanceVelocity = softAvoidanceVelocity * (agents[i].pathVelocity.Length() * 0.8f);
                                avoidanceVelocity += softAvoidanceVelocity;
                            }

                            agents[i].localAvoidanceVelocity = avoidanceVelocity;
                            agents[i].powerFactorSum = powerFactorSum;
                            CalculateDampedFinalVelocities(
                                agents,
                                agentPositions,
                                navMesh,
                                deltaTime,
                                i,
                                forceWalkableCheck,
                                prevDtRatio,
                                dtScale,
                                isUnitDt,
                                densityDecayDt,
                                blockedByArrived);
                        }
                    }
                }
            }

            dampedLastDeltaTime = deltaTime;
        }
    }
}
