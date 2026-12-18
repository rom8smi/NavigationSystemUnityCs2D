using System.Collections.Generic;

namespace Rts
{
    public class LegacyCrowdSolver
    {
        public float epsilon;
        public float velocitySmoothingMin;
        public float velocitySmoothingMax;
        public int localAvoidancePowerFactor;

        int[] nbStart;
        int[] nbEnd;
        int[] nbCx;
        int[] nbCy;
        byte[] nbSingle;
        ushort[] nbDirMask;

        public LegacyCrowdSolver()
        {
            epsilon = 0.001f;
            velocitySmoothingMin = 0.8f;
            velocitySmoothingMax = 0.97f;
            localAvoidancePowerFactor = 5;

            nbStart = new int[9];
            nbEnd = new int[9];
            nbCx = new int[9];
            nbCy = new int[9];
            nbSingle = new byte[9];
            nbDirMask = new ushort[9];
        }

        public static void AccumulateOverlapAvoidance(
            Float2 relative,
            float distanceSquare,
            float radiiSumSquare,
            bool isSoftAvoidance,
            float epsilon,
            int localAvoidancePowerFactor,
            ref Float2 avoidanceVelocity,
            ref Float2 softAvoidanceVelocity,
            ref bool hasSoftAvoidance,
            ref float powerFactorSum)
        {
            if (distanceSquare < epsilon)
            {
                distanceSquare = epsilon;
            }

            float normalizedDistanceSquare = distanceSquare / radiiSumSquare;
            float inverseDistance = 1.0f / MathUtils.Sqrt(distanceSquare);
            Float2 relativeNormalized = new Float2(relative.x * inverseDistance, relative.y * inverseDistance);

            if (isSoftAvoidance)
            {
                softAvoidanceVelocity += relativeNormalized;
                hasSoftAvoidance = true;
            }
            else
            {
                float powerFactor = 1.0f;
                for (int l = 0; l < localAvoidancePowerFactor; l++)
                {
                    powerFactor *= normalizedDistanceSquare;
                }
                float inversePowerFactor = 1.0f / powerFactor;
                avoidanceVelocity += relativeNormalized * inversePowerFactor;
                powerFactorSum += inversePowerFactor;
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
            spatialGrid.PopulateAgentGridCache(agents, agentPositions, agentTypes, inverseDeltaTime);

            for (int i = 0; i < agentsCount; i++)
            {
                int agentTypeIndex = agents[i].agentTypeIndex;
                if (!agentTypes[agentTypeIndex].isStatic)
                {
                    Float2 agentPosition = agentPositions[i];
                    float radius = spatialGrid.gridAgentRadius[i];
                    Float2 pathDir = agents[i].pathVelocity;
                    float agentSpeed = agents[i].speed;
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
                                    AccumulateOverlapAvoidance(
                                        relative,
                                        distanceSquare,
                                        radiiSumSquare,
                                        spatialGrid.gridAgentIsSoft[j] != 0,
                                        epsilon,
                                        localAvoidancePowerFactor,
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
                                    AccumulateOverlapAvoidance(
                                        relative,
                                        distanceSquare,
                                        radiiSumSquare,
                                        spatialGrid.gridAgentIsSoft[j] != 0,
                                        epsilon,
                                        localAvoidancePowerFactor,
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
                    CalculateFinalVelocities(agents, agentPositions, navMesh, deltaTime, i, forceWalkableCheck);
                }
            }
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
            float inverseDeltaTime = deltaTime > 1e-6f ? (1.0f / deltaTime) : 0.0f;
            spatialGrid.PopulateAgentGridCache(agents, agentPositions, agentTypes, inverseDeltaTime);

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
                                agents[i].density = 0.9f * agents[i].density;
                                if (agents[i].density < 1e-6f)
                                {
                                    agents[i].density = 0.0f;
                                }
                            }
                        }
                        else
                        {
                            Float2 agentPosition = new Float2(spatialGrid.gridSortedPosX[slotI], spatialGrid.gridSortedPosY[slotI]);
                            float radius = spatialGrid.gridSortedRadius[slotI];
                            float maxOverlapRad = radius + spatialGrid.gridMaxRadius;
                            float maxOverlapSqr = maxOverlapRad * maxOverlapRad;

                            Float2 pathDir = agents[i].pathVelocity;
                            float agentSpeed = agents[i].speed;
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
                                                    AccumulateOverlapAvoidance(
                                                        new Float2(relX, relY),
                                                        distanceSquare,
                                                        radiiSumSquare,
                                                        spatialGrid.gridSortedIsSoft[slot] != 0,
                                                        epsilon,
                                                        localAvoidancePowerFactor,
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
                                Float2 rightDir = new Float2(pathDir.y, -pathDir.x);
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
                            CalculateFinalVelocities(agents, agentPositions, navMesh, deltaTime, i, forceWalkableCheck);
                        }
                    }
                }
            }
        }

        public void CalculateFinalVelocities(
            List<Agent> agents,
            List<Float2> agentPositions,
            NavMesh navMesh,
            float deltaTime,
            int i,
            bool forceWalkableCheck)
        {
            float previousDensity = agents[i].density;
            float density = 1.0f - MathUtils.Clamp01(1.0f / agents[i].powerFactorSum);
            density = 0.9f * previousDensity + 0.1f * density;
            agents[i].density = density;

            Float2 finalVelocity = agents[i].finalVelocity;
            float currentVelocitySmoothingFactor = MathUtils.InterpolateClamped(density, 0.0f, 1.0f, velocitySmoothingMin, velocitySmoothingMax);
            float speedDeltaTime = agents[i].speed * deltaTime;
            Float2 desiredVelocity = agents[i].pathVelocity + agents[i].localAvoidanceVelocity;

            if (desiredVelocity.LengthSquared() == 0.0f)
            {
                finalVelocity = finalVelocity * currentVelocitySmoothingFactor;
                if (finalVelocity.LengthSquared() < 1e-8f)
                {
                    finalVelocity = Float2.Zero();
                    if (!forceWalkableCheck && agents[i].wallContactSteps == 0)
                    {
                        agents[i].finalVelocity = Float2.Zero();
                        return;
                    }
                }
            }
            else
            {
                finalVelocity = finalVelocity * currentVelocitySmoothingFactor +
                                desiredVelocity.Normalized() * (1.0f - currentVelocitySmoothingFactor) * speedDeltaTime;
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

            agents[i].finalVelocity = velocitySample;
            agentPositions[i] = currentPosition + realized;
        }
    }
}
