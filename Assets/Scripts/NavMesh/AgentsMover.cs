using System.Collections.Generic;

namespace Rts
{
    public class AgentsMover
    {
        public int findPathsIndex;
        public int maxRepathsCount;
        public int crowdSolverMode;
        public int lastCrowdSolverMode;
        public bool forceWalkableCheckNextStep;
        public int lastNavMeshTopologyVersion;
        public int lastNavMeshIncrementalEpoch;

        public CrowdSpatialGrid spatialGrid;
        public LegacyCrowdSolver legacyCrowdSolver;
        public DampedCrowdSolver dampedCrowdSolver;
        public PbdCrowdSolver pbdCrowdSolver;
        public HierarchicalCrowdSolver hierarchicalCrowdSolver;

        public AgentsMover()
        {
            findPathsIndex = 0;
            maxRepathsCount = 40;
            crowdSolverMode = CrowdSolverMode.HIERARCHICAL_FLOW;
            lastCrowdSolverMode = crowdSolverMode;
            forceWalkableCheckNextStep = true;
            lastNavMeshTopologyVersion = -1;
            lastNavMeshIncrementalEpoch = -1;

            spatialGrid = new CrowdSpatialGrid();
            legacyCrowdSolver = new LegacyCrowdSolver();
            dampedCrowdSolver = new DampedCrowdSolver();
            pbdCrowdSolver = new PbdCrowdSolver();
            hierarchicalCrowdSolver = new HierarchicalCrowdSolver();
        }

        public void SyncAgentTriangleCacheWithNavMesh(
            List<Agent> agents,
            NavMesh navMesh)
        {
            if (lastNavMeshIncrementalEpoch != navMesh.incrementalEpoch ||
                (!navMesh.lastUpdateWasIncremental && lastNavMeshTopologyVersion != navMesh.topologyVersion))
            {
                int agentsCount = agents.Count;
                for (int i = 0; i < agentsCount; i++)
                {
                    agents[i].currentTriangle = -1;
                }
                lastNavMeshIncrementalEpoch = navMesh.incrementalEpoch;
                lastNavMeshTopologyVersion = navMesh.topologyVersion;
            }
            else if (lastNavMeshTopologyVersion != navMesh.topologyVersion)
            {
                lastNavMeshTopologyVersion = navMesh.topologyVersion;
            }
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
                BuildSpatialGrid(agents, agentPositions, agentTypes, largestAgentRadius);
                CalculateVelocitiesWithSpatialGrid(agents, agentPositions, agentTypes, navMesh, deltaTime);
            }
        }

        public void CalculatePathVelocities(
            List<Agent> agents,
            List<Float2> agentPositions,
            NavMesh navMesh)
        {
            int agentsCount = agents.Count;
            bool useHierarchical = (crowdSolverMode == CrowdSolverMode.HIERARCHICAL_FLOW);
            for (int i = 0; i < agentsCount; i++)
            {
                if (!useHierarchical ||
                    !hierarchicalCrowdSolver.CalculateFlowFieldPathVelocity(i, agentPositions[i], agents[i], navMesh))
                {
                    agents[i].pathVelocity = FollowPath(agentPositions[i], agents[i], navMesh);
                }
            }
        }

        public void BuildSpatialGrid(
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            float largestAgentRadius)
        {
            spatialGrid.BuildSpatialGrid(agents, agentPositions, agentTypes, largestAgentRadius);
        }

        public void CalculateVelocitiesDirect(
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            NavMesh navMesh,
            float deltaTime)
        {
            SyncAgentTriangleCacheWithNavMesh(agents, navMesh);
            if (crowdSolverMode == CrowdSolverMode.HIERARCHICAL_FLOW)
            {
                hierarchicalCrowdSolver.CalculateVelocities(
                    spatialGrid,
                    agents,
                    agentPositions,
                    agentTypes,
                    navMesh,
                    deltaTime,
                    false,
                    forceWalkableCheckNextStep);
            }
            else if (crowdSolverMode == CrowdSolverMode.PBD_CPA)
            {
                pbdCrowdSolver.CalculateVelocities(
                    spatialGrid,
                    agents,
                    agentPositions,
                    agentTypes,
                    navMesh,
                    deltaTime,
                    false,
                    forceWalkableCheckNextStep);
            }
            else if (crowdSolverMode == CrowdSolverMode.DAMPED_FORCE)
            {
                dampedCrowdSolver.CalculateVelocitiesDirect(
                    spatialGrid,
                    agents,
                    agentPositions,
                    agentTypes,
                    navMesh,
                    deltaTime,
                    forceWalkableCheckNextStep);
            }
            else
            {
                legacyCrowdSolver.CalculateVelocitiesDirect(
                    spatialGrid,
                    agents,
                    agentPositions,
                    agentTypes,
                    navMesh,
                    deltaTime,
                    forceWalkableCheckNextStep);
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
            SyncAgentTriangleCacheWithNavMesh(agents, navMesh);
            if (crowdSolverMode == CrowdSolverMode.HIERARCHICAL_FLOW)
            {
                hierarchicalCrowdSolver.CalculateVelocities(
                    spatialGrid,
                    agents,
                    agentPositions,
                    agentTypes,
                    navMesh,
                    deltaTime,
                    true,
                    forceWalkableCheckNextStep);
            }
            else if (crowdSolverMode == CrowdSolverMode.PBD_CPA)
            {
                pbdCrowdSolver.CalculateVelocities(
                    spatialGrid,
                    agents,
                    agentPositions,
                    agentTypes,
                    navMesh,
                    deltaTime,
                    true,
                    forceWalkableCheckNextStep);
            }
            else if (crowdSolverMode == CrowdSolverMode.DAMPED_FORCE)
            {
                dampedCrowdSolver.CalculateVelocitiesWithSpatialGrid(
                    spatialGrid,
                    agents,
                    agentPositions,
                    agentTypes,
                    navMesh,
                    deltaTime,
                    forceWalkableCheckNextStep);
            }
            else
            {
                legacyCrowdSolver.CalculateVelocitiesWithSpatialGrid(
                    spatialGrid,
                    agents,
                    agentPositions,
                    agentTypes,
                    navMesh,
                    deltaTime,
                    forceWalkableCheckNextStep);
            }

            forceWalkableCheckNextStep = false;
        }

        public void Repath(List<Agent> agents, List<Float2> agentPositions, Pathfinding pathfinding, NavMesh navMesh)
        {
            int repathsCount = 0;
            int agentsCount = agents.Count;
            int effectiveMaxRepaths = MathUtils.Max(maxRepathsCount, agentsCount / 60);

            if (lastCrowdSolverMode == CrowdSolverMode.HIERARCHICAL_FLOW &&
                crowdSolverMode != CrowdSolverMode.HIERARCHICAL_FLOW)
            {
                for (int i = 0; i < agentsCount; i++)
                {
                    if (agents[i].followingPath)
                    {
                        agents[i].destinationUpdateNeeded = true;
                    }
                }
            }
            lastCrowdSolverMode = crowdSolverMode;

            if (crowdSolverMode == CrowdSolverMode.HIERARCHICAL_FLOW)
            {
                SyncAgentTriangleCacheWithNavMesh(agents, navMesh);
                hierarchicalCrowdSolver.PrepareMacroFlowFields(agents, agentPositions, navMesh);
            }

            for (int i = 0; i < agentsCount; i++)
            {
                findPathsIndex++;
                if (findPathsIndex >= agentsCount)
                {
                    findPathsIndex = 0;
                }

                if (agents[findPathsIndex].cornerRepathCooldown > 0)
                {
                    agents[findPathsIndex].cornerRepathCooldown--;
                }

                bool skipAstarForFlowAgent =
                    (crowdSolverMode == CrowdSolverMode.HIERARCHICAL_FLOW) &&
                    hierarchicalCrowdSolver.IsFlowFieldAgent(findPathsIndex);

                if (!skipAstarForFlowAgent)
                {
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
                        agents[findPathsIndex].pathMovementFailuresCount = 0;
                        agents[findPathsIndex].wallContactSteps = 0;
                        agents[findPathsIndex].cornerRepathCooldown = 0;
                        agents[findPathsIndex].waypointLookaheadCooldown = 0;
                        repathsCount++;

                        if (repathsCount >= effectiveMaxRepaths)
                        {
                            return;
                        }
                    }
                    else
                    {
                        int waypointsCount = agents[findPathsIndex].waypoints.Count;
                        int currentWaypointIndex = agents[findPathsIndex].currentWaypointIndex;
                        if (agents[findPathsIndex].followingPath &&
                            currentWaypointIndex >= 0 &&
                            currentWaypointIndex < waypointsCount)
                        {
                            Float2 currentPos = agentPositions[findPathsIndex];
                            float remainingPathDistance = (agents[findPathsIndex].waypoints[currentWaypointIndex] - currentPos).Length() +
                                                          PathUtils.CalculatePathLength(agents[findPathsIndex].waypoints, currentWaypointIndex);

                            if (remainingPathDistance >= agents[findPathsIndex].remainingPathDistance)
                            {
                                agents[findPathsIndex].pathMovementFailuresCount++;
                            }

                            bool shouldCheckCornerLos = false;
                            if (agents[findPathsIndex].cornerRepathCooldown == 0 &&
                                navMesh.worldBounds.IsInside(currentPos))
                            {
                                if (agents[findPathsIndex].wallContactSteps >= 3 &&
                                    (agents[findPathsIndex].wallContactSteps == 3 ||
                                     (agents[findPathsIndex].wallContactSteps % 10) == 0))
                                {
                                    shouldCheckCornerLos = true;
                                }
                                else if (agents[findPathsIndex].pathMovementFailuresCount > 0 &&
                                         (agents[findPathsIndex].pathMovementFailuresCount % 8) == 0)
                                {
                                    shouldCheckCornerLos = true;
                                }
                            }

                            bool waypointBlocked = false;
                            if (shouldCheckCornerLos)
                            {
                                if (currentWaypointIndex >= 0 && currentWaypointIndex < waypointsCount)
                                {
                                    Float2 targetWaypoint = agents[findPathsIndex].waypoints[currentWaypointIndex];
                                    Float2 toWaypoint = targetWaypoint - currentPos;
                                    float distToWaypointSqr = toWaypoint.LengthSquared();
                                    if (distToWaypointSqr > 0.25f)
                                    {
                                        if (!CanReachWaypointInStraightLine(currentPos, targetWaypoint, navMesh))
                                        {
                                            waypointBlocked = true;
                                        }
                                    }
                                }
                            }

                            if (waypointBlocked || agents[findPathsIndex].pathMovementFailuresCount > 50)
                            {
                                Float2 targetPosition = agents[findPathsIndex].destination;
                                Path path = pathfinding.FindPath(currentPos, targetPosition, navMesh);

                                if (path.success)
                                {
                                    agents[findPathsIndex].waypoints = path.waypoints;
                                    agents[findPathsIndex].currentWaypointIndex = 0;
                                    remainingPathDistance = (agents[findPathsIndex].waypoints[0] - currentPos).Length() +
                                                            PathUtils.CalculatePathLength(agents[findPathsIndex].waypoints, 0);
                                }

                                agents[findPathsIndex].pathMovementFailuresCount = 0;
                                agents[findPathsIndex].wallContactSteps = 0;
                                agents[findPathsIndex].waypointLookaheadCooldown = 0;
                                if (waypointBlocked)
                                {
                                    agents[findPathsIndex].cornerRepathCooldown = 15;
                                }

                                agents[findPathsIndex].remainingPathDistance = remainingPathDistance;
                                repathsCount++;

                                if (repathsCount >= effectiveMaxRepaths)
                                {
                                    return;
                                }
                            }
                            else
                            {
                                agents[findPathsIndex].remainingPathDistance = remainingPathDistance;
                            }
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
                                    agents[findPathsIndex].waypointLookaheadCooldown = 0;
                                }

                                agents[findPathsIndex].pathMovementFailuresCount = 0;
                                repathsCount++;

                                if (repathsCount >= effectiveMaxRepaths)
                                {
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }

        public static bool CanReachWaypointInStraightLine(Float2 position, Float2 targetWaypoint, NavMesh navMesh)
        {
            Float2 toTarget = targetWaypoint - position;
            float toTargetLenSqr = toTarget.LengthSquared();
            Float2 pulledTarget = targetWaypoint;
            if (toTargetLenSqr > 0.01f)
            {
                float toTargetLen = MathUtils.Sqrt(toTargetLenSqr);
                float pullDistance = MathUtils.Min(0.05f, toTargetLen * 0.25f);
                pulledTarget = targetWaypoint - toTarget * (pullDistance / toTargetLen);
            }
            return navMesh.CanPointsBeReachedInStraightLine(position, pulledTarget);
        }

        public Float2 FollowPath(Float2 position, Agent agent, NavMesh navMesh)
        {
            if (!agent.followingPath)
            {
                return Float2.Zero();
            }

            if (agent.waypointLookaheadCooldown > 0)
            {
                agent.waypointLookaheadCooldown--;
            }

            int waypointsCount = agent.waypoints.Count;
            if (waypointsCount == 0 || agent.currentWaypointIndex < 0 || agent.currentWaypointIndex >= waypointsCount)
            {
                agent.followingPath = false;
                return Float2.Zero();
            }
            Float2 currentWaypoint = agent.waypoints[agent.currentWaypointIndex];
            Float2 relative = currentWaypoint - position;
            float stopDistanceSquare = MathUtils.InterpolateClamped(agent.density, 0.0f, 1.0f, 0.01f, 1.5f);
            float currentDistanceSqr = relative.LengthSquared();
            int nextWaypoint = agent.currentWaypointIndex + 1;
            bool advancedWaypoint = false;

            if (currentDistanceSqr < stopDistanceSquare)
            {
                bool canNextWaypointBeReached = true;

                if (nextWaypoint < waypointsCount &&
                    currentDistanceSqr > 0.01f)
                {
                    if (!CanReachWaypointInStraightLine(position, agent.waypoints[nextWaypoint], navMesh))
                    {
                        canNextWaypointBeReached = false;
                    }
                }

                if (canNextWaypointBeReached)
                {
                    agent.currentWaypointIndex++;
                    agent.waypointLookaheadCooldown = 0;
                    agent.pathMovementFailuresCount = 0;
                    advancedWaypoint = true;
                    if (agent.currentWaypointIndex >= waypointsCount)
                    {
                        agent.followingPath = false;
                        return Float2.Zero();
                    }
                }
            }
            else if (nextWaypoint < waypointsCount &&
                     agent.waypointLookaheadCooldown == 0 &&
                     navMesh.worldBounds.IsInside(position))
            {
                Float2 nextTarget = agent.waypoints[nextWaypoint];
                Float2 curToNext = nextTarget - currentWaypoint;
                Float2 curToPos = position - currentWaypoint;
                float passedProjection = curToPos.x * curToNext.x + curToPos.y * curToNext.y;

                bool shouldCheckLookahead = false;
                if (passedProjection > 0.0f)
                {
                    shouldCheckLookahead = true;
                }
                else if (currentDistanceSqr < 144.0f)
                {
                    Float2 toNext = nextTarget - position;
                    float toNextLenSqr = toNext.LengthSquared();
                    if (toNextLenSqr > 0.01f)
                    {
                        float cross = relative.x * toNext.y - relative.y * toNext.x;
                        if (cross * cross >= 0.09f * toNextLenSqr)
                        {
                            shouldCheckLookahead = true;
                        }
                    }
                }

                if (shouldCheckLookahead)
                {
                    if (CanReachWaypointInStraightLine(position, nextTarget, navMesh))
                    {
                        agent.currentWaypointIndex++;
                        agent.waypointLookaheadCooldown = 0;
                        agent.pathMovementFailuresCount = 0;
                        advancedWaypoint = true;
                    }
                    else
                    {
                        agent.waypointLookaheadCooldown = 10;
                    }
                }
            }

            if (advancedWaypoint)
            {
                relative = agent.waypoints[agent.currentWaypointIndex] - position;
            }

            return relative.Normalized();
        }
    }
}
