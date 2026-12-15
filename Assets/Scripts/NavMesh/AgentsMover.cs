using System.Collections.Generic;

namespace Rts
{
    public class AgentsMover
    {
        const float epsilon = 0.001f;

        int findPathsIndex = 0;
        public int maxRepathsCount;
        float velocitySmoothingMin;
        float velocitySmoothingMax;
        public int localAvoidancePowerFactor;

        float gridCellSize;
        float gridInverseCellSize;
        int gridBucketMask;
        List<int> gridCellHeads;
        List<int> gridTouchedBuckets;
        List<int> gridAgentNext;
        List<int> gridAgentCellX;
        List<int> gridAgentCellY;
        public bool forceWalkableCheckNextStep;

        public AgentsMover()
        {
            maxRepathsCount = 40;
            velocitySmoothingMin = 0.8f;
            velocitySmoothingMax = 0.97f;
            localAvoidancePowerFactor = 5;
            gridCellSize = 1.0f;
            gridInverseCellSize = 1.0f;
            gridBucketMask = 0;
            gridCellHeads = new List<int>();
            gridTouchedBuckets = new List<int>();
            gridAgentNext = new List<int>();
            gridAgentCellX = new List<int>();
            gridAgentCellY = new List<int>();
            forceWalkableCheckNextStep = true;
        }

        public void SetVelocitySmoothing(float p_velocitySmoothingMin, float p_velocitySmoothingMax)
        {
            velocitySmoothingMin = p_velocitySmoothingMin;
            velocitySmoothingMax = p_velocitySmoothingMax;
        }

        public void MoveAgents(
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            float largestAgentRadius,
            NavMesh navMesh,
            Pathfinding pathfinding,
            float deltaTime)
        {
            Repath(agents, agentPositions, pathfinding, navMesh);
            CalculatePathVelocities(agents, agentPositions, navMesh);

            if (agents.Count < 3)
            {
                CalculateVelocitiesDirect(agents, agentPositions, agentTypes, navMesh, deltaTime);
            }
            else
            {
                BuildSpatialGrid(agentPositions, largestAgentRadius);
                CalculateVelocitiesWithSpatialGrid(agents, agentPositions, agentTypes, navMesh, deltaTime);
            }
        }

        public void CalculatePathVelocities(
            List<Agent> agents,
            List<Float2> agentPositions,
            NavMesh navMesh)
        {
            int agentsCount = agents.Count;
            for (int i = 0; i < agentsCount; i++)
            {
                agents[i].pathVelocity = FollowPath(agentPositions[i], agents[i], navMesh);
            }
        }

        public static int HashGridCell(int cellX, int cellY, int bucketMask)
        {
            uint h = ((uint)cellX * 73856093u) ^ ((uint)cellY * 19349663u);
            return (int)(h & (uint)bucketMask);
        }

        public void BuildSpatialGrid(
            List<Float2> agentPositions,
            float largestAgentRadius)
        {
            int agentsCount = agentPositions.Count;
            gridCellSize = 2.0f * largestAgentRadius;
            if (gridCellSize < 0.001f)
            {
                gridCellSize = 1.0f;
            }
            gridInverseCellSize = 1.0f / gridCellSize;

            if (agentsCount < 2)
            {
                return;
            }

            const int maxBuckets = 1 << 24;
            int targetMinimumBuckets = agentsCount > (maxBuckets / 2) ? maxBuckets : agentsCount * 2;
            int targetBuckets = 256;
            while (targetBuckets < targetMinimumBuckets && targetBuckets < maxBuckets)
            {
                targetBuckets = targetBuckets * 2;
            }

            if (gridCellHeads.Count < targetBuckets)
            {
                gridCellHeads.Resize(targetBuckets);
                for (int i = 0; i < targetBuckets; i++)
                {
                    gridCellHeads[i] = -1;
                }
                gridTouchedBuckets.Clear();
            }
            else
            {
                int touchedCount = gridTouchedBuckets.Count;
                for (int i = 0; i < touchedCount; i++)
                {
                    gridCellHeads[gridTouchedBuckets[i]] = -1;
                }
                gridTouchedBuckets.Clear();
            }

            gridBucketMask = gridCellHeads.Count - 1;

            gridAgentNext.Resize(agentsCount);
            gridAgentCellX.Resize(agentsCount);
            gridAgentCellY.Resize(agentsCount);

            for (int i = 0; i < agentsCount; i++)
            {
                int cellX = (int)MathUtils.Floor(agentPositions[i].x * gridInverseCellSize);
                int cellY = (int)MathUtils.Floor(agentPositions[i].y * gridInverseCellSize);
                gridAgentCellX[i] = cellX;
                gridAgentCellY[i] = cellY;

                int bucket = HashGridCell(cellX, cellY, gridBucketMask);
                if (gridCellHeads[bucket] == -1)
                {
                    gridTouchedBuckets.Add(bucket);
                }
                gridAgentNext[i] = gridCellHeads[bucket];
                gridCellHeads[bucket] = i;
            }
        }

        void AccumulateNeighbourAvoidance(
            int neighbourIndex,
            Float2 agentPosition,
            float radius,
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            ref Float2 avoidanceVelocity,
            ref Float2 softAvoidanceVelocity,
            ref bool hasSoftAvoidance,
            ref float powerFactorSum)
        {
            int neighbourAgentType = agents[neighbourIndex].agentTypeIndex;
            float radiiSum = radius + agentTypes[neighbourAgentType].radius;
            float radiiSumSquare = radiiSum * radiiSum;

            Float2 relative = agentPosition - agentPositions[neighbourIndex];
            float distanceSquare = relative.LengthSquared();

            if (distanceSquare < epsilon)
            {
                distanceSquare = epsilon;
            }

            float normalizedDistanceSquare = distanceSquare / radiiSumSquare;
            if (normalizedDistanceSquare < 1.0f)
            {
                float inverseDistance = 1.0f / MathUtils.Sqrt(distanceSquare);
                Float2 relativeNormalized = new Float2(relative.x * inverseDistance, relative.y * inverseDistance);

                if (agentTypes[neighbourAgentType].softLocalAvoidance)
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
        }

        public void CalculateVelocitiesDirect(
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            NavMesh navMesh,
            float deltaTime)
        {
            int agentsCount = agents.Count;

            for (int i = 0; i < agentsCount; i++)
            {
                int agentTypeIndex = agents[i].agentTypeIndex;
                if (!agentTypes[agentTypeIndex].isStatic)
                {
                    Float2 agentPosition = agentPositions[i];
                    float radius = agentTypes[agentTypeIndex].radius;
                    Float2 avoidanceVelocity = Float2.Zero();
                    Float2 softAvoidanceVelocity = Float2.Zero();
                    bool hasSoftAvoidance = false;
                    float powerFactorSum = 0.0f;

                    for (int j = 0; j < agentsCount; j++)
                    {
                        if (j != i)
                        {
                            AccumulateNeighbourAvoidance(
                                j,
                                agentPosition,
                                radius,
                                agents,
                                agentPositions,
                                agentTypes,
                                ref avoidanceVelocity,
                                ref softAvoidanceVelocity,
                                ref hasSoftAvoidance,
                                ref powerFactorSum);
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
                    CalculateFinalVelocities(agents, agentPositions, navMesh, deltaTime, i);
                }
            }

            forceWalkableCheckNextStep = false;
        }

        public void CalculateVelocitiesWithSpatialGrid(
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            NavMesh navMesh,
            float deltaTime)
        {
            int agentsCount = agents.Count;

            for (int i = 0; i < agentsCount; i++)
            {
                int agentTypeIndex = agents[i].agentTypeIndex;
                if (!agentTypes[agentTypeIndex].isStatic)
                {
                    Float2 agentPosition = agentPositions[i];
                    float radius = agentTypes[agentTypeIndex].radius;
                    int cellX = gridAgentCellX[i];
                    int cellY = gridAgentCellY[i];

                    Float2 avoidanceVelocity = Float2.Zero();
                    Float2 softAvoidanceVelocity = Float2.Zero();
                    bool hasSoftAvoidance = false;
                    float powerFactorSum = 0.0f;

                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int targetCellX = cellX + dx;
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            int targetCellY = cellY + dy;
                            int bucket = HashGridCell(targetCellX, targetCellY, gridBucketMask);
                            int neighbour = gridCellHeads[bucket];
                            int chainSteps = 0;

                            while (neighbour != -1)
                            {
                                if (chainSteps >= agentsCount || neighbour < 0 || neighbour >= agentsCount)
                                {
                                    Debug.Log("AgentsMover spatial grid chain limit reached");
                                    break;
                                }
                                chainSteps++;
                                if (neighbour != i &&
                                    gridAgentCellX[neighbour] == targetCellX &&
                                    gridAgentCellY[neighbour] == targetCellY)
                                {
                                    AccumulateNeighbourAvoidance(
                                        neighbour,
                                        agentPosition,
                                        radius,
                                        agents,
                                        agentPositions,
                                        agentTypes,
                                        ref avoidanceVelocity,
                                        ref softAvoidanceVelocity,
                                        ref hasSoftAvoidance,
                                        ref powerFactorSum);
                                }

                                neighbour = gridAgentNext[neighbour];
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
                    CalculateFinalVelocities(agents, agentPositions, navMesh, deltaTime, i);
                }
            }

            forceWalkableCheckNextStep = false;
        }

        void CalculateFinalVelocities(
            List<Agent> agents,
            List<Float2> agentPositions,
            NavMesh navMesh,
            float deltaTime,
            int i)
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
                    if (!forceWalkableCheckNextStep)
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
            GetNearestWalkablePositionResult getNearestWalkablePositionResult = navMesh.TryMoveToWalkableArea(newPosition);

            if (getNearestWalkablePositionResult.wasMoved)
            {
                newPosition = getNearestWalkablePositionResult.position;
                finalVelocity = newPosition - currentPosition;

                if (finalVelocity.LengthSquared() > speedDeltaTime * speedDeltaTime)
                {
                    finalVelocity = finalVelocity.Normalized() * speedDeltaTime;
                }
            }
            agents[i].finalVelocity = finalVelocity;
            agentPositions[i] += finalVelocity;
        }

        public void Repath(List<Agent> agents, List<Float2> agentPositions, Pathfinding pathfinding, NavMesh navMesh)
        {
            int repathsCount = 0;

            int agentsCount = agents.Count;
            for (int i = 0; i < agentsCount; i++)
            {
                findPathsIndex++;
                if (findPathsIndex >= agents.Count)
                {
                    findPathsIndex = 0;
                }

                if (agents[findPathsIndex].destinationUpdateNeeded)
                {
                    Float2 targetPosition = agents[findPathsIndex].destination;
                    Path path = pathfinding.FindPath(agentPositions[findPathsIndex], targetPosition, navMesh);

                    if (path.success)
                    {
                        agents[findPathsIndex].waypoints = path.waypoints;
                        agents[findPathsIndex].currentWaypointIndex = 0;
                        agents[findPathsIndex].followingPath = true;
                        agents[findPathsIndex].searchPathLater = false;
                    }
                    else
                    {
                        agents[findPathsIndex].searchPathLater = true;
                    }

                    agents[findPathsIndex].destinationUpdateNeeded = false;
                    repathsCount++;

                    if (repathsCount >= maxRepathsCount)
                    {
                        return;
                    }
                }
                else if (agents[findPathsIndex].followingPath)
                {
                    int currentWaypointIndex = agents[findPathsIndex].currentWaypointIndex;
                    float remainingPathDistance = (agents[findPathsIndex].waypoints[currentWaypointIndex] - agentPositions[findPathsIndex]).Length() +
                        PathUtils.CalculatePathLength(agents[findPathsIndex].waypoints, currentWaypointIndex);

                    if (remainingPathDistance >= agents[findPathsIndex].remainingPathDistance)
                    {
                        agents[findPathsIndex].pathMovementFailuresCount++;

                        if (agents[findPathsIndex].pathMovementFailuresCount > 50)
                        {
                            Float2 targetPosition = agents[findPathsIndex].destination;
                            Path path = pathfinding.FindPath(agentPositions[findPathsIndex], targetPosition, navMesh);

                            if (path.success)
                            {
                                agents[findPathsIndex].waypoints = path.waypoints;
                                agents[findPathsIndex].currentWaypointIndex = 0;
                            }

                            agents[findPathsIndex].pathMovementFailuresCount = 0;
                            repathsCount++;

                            if (repathsCount >= maxRepathsCount)
                            {
                                return;
                            }
                        }
                    }

                    agents[findPathsIndex].remainingPathDistance = remainingPathDistance;
                }
                else if (agents[findPathsIndex].searchPathLater)
                {
                    agents[findPathsIndex].pathMovementFailuresCount++;

                    if (agents[findPathsIndex].pathMovementFailuresCount > 100)
                    {
                        Float2 targetPosition = agents[findPathsIndex].destination;
                        Path path = pathfinding.FindPath(agentPositions[findPathsIndex], targetPosition, navMesh);

                        if (path.success)
                        {
                            agents[findPathsIndex].waypoints = path.waypoints;
                            agents[findPathsIndex].currentWaypointIndex = 0;
                            agents[findPathsIndex].followingPath = true;
                            agents[findPathsIndex].searchPathLater = false;
                        }

                        agents[findPathsIndex].pathMovementFailuresCount = 0;
                        repathsCount++;

                        if (repathsCount >= maxRepathsCount)
                        {
                            return;
                        }
                    }
                }
            }
        }

        Float2 FollowPath(Float2 position, Agent agent, NavMesh navMesh)
        {
            if (!agent.followingPath)
            {
                return Float2.Zero();
            }

            Float2 relative = agent.waypoints[agent.currentWaypointIndex] - position;
            float stopDistanceSquare = MathUtils.InterpolateClamped(agent.density, 0.0f, 1.0f, 0.01f, 1.5f);
            float currentDistanceSqr = relative.LengthSquared();

            if (currentDistanceSqr < stopDistanceSquare)
            {
                bool canNextWaypointBeReached = true;
                int nextWaypoint = agent.currentWaypointIndex + 1;

                if (nextWaypoint < agent.waypoints.Count &&
                    currentDistanceSqr > 0.2f * stopDistanceSquare &&
                    !navMesh.CanPointsBeReachedInStraightLine(position, agent.waypoints[nextWaypoint])
                )
                {
                    canNextWaypointBeReached = false;
                }

                if (canNextWaypointBeReached)
                {
                    agent.currentWaypointIndex++;
                    if (agent.currentWaypointIndex >= agent.waypoints.Count)
                    {
                        agent.followingPath = false;
                        return new Float2(0.0f, 0.0f);
                    }
                }
            }

            return relative.Normalized();
        }
    }
}
