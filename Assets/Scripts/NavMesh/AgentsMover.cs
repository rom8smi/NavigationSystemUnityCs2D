using System.Collections.Generic;
using System.Diagnostics;

namespace Rts
{
    public class AgentsMover
    {
        public int findPathsIndex;
        public int maxRepathsCount;
        public int crowdSolverMode;
        public int lastCrowdSolverMode;
        public bool forceWalkableCheckNextStep;
        public bool hasSyncedNavMesh;
        public bool collectProfileTimings;
        public AgentsMoverProfileTimings lastProfileTimings;

        public CrowdSpatialGrid spatialGrid;
        public LegacyCrowdSolver legacyCrowdSolver;
        public DampedCrowdSolver dampedCrowdSolver;
        public PbdCrowdSolver pbdCrowdSolver;
        public HierarchicalCrowdSolver hierarchicalCrowdSolver;
        public HierarchicalGroupCrowdSolver hierarchicalGroupCrowdSolver;

        public AgentsMover()
        {
            findPathsIndex = 0;
            maxRepathsCount = 40;
            crowdSolverMode = CrowdSolverMode.HIERARCHICAL_GROUPS;
            lastCrowdSolverMode = crowdSolverMode;
            forceWalkableCheckNextStep = true;
            hasSyncedNavMesh = false;
            collectProfileTimings = false;
            lastProfileTimings = new AgentsMoverProfileTimings();

            spatialGrid = new CrowdSpatialGrid();
            legacyCrowdSolver = new LegacyCrowdSolver();
            dampedCrowdSolver = new DampedCrowdSolver();
            pbdCrowdSolver = new PbdCrowdSolver();
            hierarchicalCrowdSolver = new HierarchicalCrowdSolver();
            hierarchicalGroupCrowdSolver = new HierarchicalGroupCrowdSolver();
        }

        public void SyncAgentTriangleCacheWithNavMesh(
            List<Agent> agents,
            NavMesh navMesh)
        {
            if (!hasSyncedNavMesh || navMesh.agentsMoverTriangleCacheDirty)
            {
                int agentsCount = agents.Count;
                for (int i = 0; i < agentsCount; i++)
                {
                    agents[i].currentTriangle = -1;
                    if (agents[i].searchPathLater)
                    {
                        agents[i].searchPathLater = false;
                        agents[i].destinationUpdateNeeded = true;
                        agents[i].pathMovementFailuresCount = 0;
                    }
                }
                hasSyncedNavMesh = true;
                navMesh.agentsMoverTriangleCacheDirty = false;
            }
        }

        public static bool HasAnyActiveAgent(List<Agent> agents, List<AgentType> agentTypes)
        {
            int agentsCount = agents.Count;
            int typesCount = agentTypes.Count;
            for (int i = 0; i < agentsCount; i++)
            {
                int typeIndex = agents[i].agentTypeIndex;
                if (typeIndex >= 0 && typeIndex < typesCount)
                {
                    if (!agentTypes[typeIndex].isStatic)
                    {
                        if (agents[i].followingPath ||
                            agents[i].destinationUpdateNeeded ||
                            agents[i].searchPathLater ||
                            agents[i].pathVelocity.LengthSquared() > 0.0f ||
                            agents[i].powerFactorSum > 0.0f ||
                            agents[i].finalVelocity.LengthSquared() > 1e-8f ||
                            agents[i].wallContactSteps > 0)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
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
            if (collectProfileTimings)
            {
                lastProfileTimings.Clear();
                Stopwatch stopwatch = Stopwatch.StartNew();
                double ticksToMs = 1000.0 / Stopwatch.Frequency;
                double t0 = stopwatch.ElapsedTicks * ticksToMs;
                Repath(agents, agentPositions, agentTypes, pathfinding, navMesh);
                double t1 = stopwatch.ElapsedTicks * ticksToMs;
                if (!forceWalkableCheckNextStep && !HasAnyActiveAgent(agents, agentTypes))
                {
                    lastProfileTimings.repathMs = (float)(t1 - t0);
                    return;
                }
                CalculatePathVelocities(agents, agentPositions, navMesh);
                double t2 = stopwatch.ElapsedTicks * ticksToMs;
                double t3 = t2;
                if (agents.Count < 3)
                {
                    CalculateVelocitiesDirect(agents, agentPositions, agentTypes, navMesh, deltaTime);
                    t3 = stopwatch.ElapsedTicks * ticksToMs;
                    lastProfileTimings.repathMs = (float)(t1 - t0);
                    lastProfileTimings.calculatePathVelocitiesMs = (float)(t2 - t1);
                    lastProfileTimings.findNeighboursMs = 0.0f;
                    lastProfileTimings.calculateVelocitiesFromNeighboursMs = (float)(t3 - t2);
                }
                else
                {
                    BuildSpatialGrid(agents, agentPositions, agentTypes, largestAgentRadius);
                    t3 = stopwatch.ElapsedTicks * ticksToMs;
                    CalculateVelocitiesWithSpatialGrid(agents, agentPositions, agentTypes, navMesh, deltaTime);
                    double t4 = stopwatch.ElapsedTicks * ticksToMs;
                    lastProfileTimings.repathMs = (float)(t1 - t0);
                    lastProfileTimings.calculatePathVelocitiesMs = (float)(t2 - t1);
                    lastProfileTimings.findNeighboursMs = (float)(t3 - t2);
                    lastProfileTimings.calculateVelocitiesFromNeighboursMs = (float)(t4 - t3);
                }
                return;
            }

            Repath(agents, agentPositions, agentTypes, pathfinding, navMesh);
            if (!forceWalkableCheckNextStep && !HasAnyActiveAgent(agents, agentTypes))
            {
                return;
            }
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
            bool useHierarchicalFlow = (crowdSolverMode == CrowdSolverMode.HIERARCHICAL_FLOW);
            bool useHierarchicalGroups = (crowdSolverMode == CrowdSolverMode.HIERARCHICAL_GROUPS);
            for (int i = 0; i < agentsCount; i++)
            {
                if (agents[i].followingPath ||
                    agents[i].destinationUpdateNeeded ||
                    agents[i].pathVelocity.LengthSquared() > 0.0f)
                {
                    bool handled = false;
                    if (useHierarchicalFlow)
                    {
                        handled = hierarchicalCrowdSolver.CalculateFlowFieldPathVelocity(i, agentPositions[i], agents[i], navMesh);
                    }
                    else if (useHierarchicalGroups)
                    {
                        handled = hierarchicalGroupCrowdSolver.CalculateGroupPathVelocity(i, agentPositions[i], agents[i], navMesh);
                    }
                    if (!handled)
                    {
                        agents[i].pathVelocity = FollowPath(agentPositions[i], agents[i], navMesh);
                    }
                }
            }
        }

        public void BuildSpatialGrid(
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            float largestAgentRadius)
        {
            if (!forceWalkableCheckNextStep && !HasAnyActiveAgent(agents, agentTypes))
            {
                return;
            }
            spatialGrid.BuildSpatialGrid(agents, agentPositions, agentTypes, largestAgentRadius);
        }

        public void CalculateVelocitiesInternal(
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            NavMesh navMesh,
            float deltaTime,
            bool useSpatialGrid)
        {
            SyncAgentTriangleCacheWithNavMesh(agents, navMesh);
            if (!forceWalkableCheckNextStep && !HasAnyActiveAgent(agents, agentTypes))
            {
                return;
            }
            if (crowdSolverMode == CrowdSolverMode.HIERARCHICAL_FLOW)
            {
                hierarchicalCrowdSolver.CalculateVelocities(
                    pbdCrowdSolver,
                    spatialGrid,
                    agents,
                    agentPositions,
                    agentTypes,
                    navMesh,
                    deltaTime,
                    useSpatialGrid,
                    forceWalkableCheckNextStep);
            }
            else if (crowdSolverMode == CrowdSolverMode.PBD_CPA ||
                     crowdSolverMode == CrowdSolverMode.HIERARCHICAL_GROUPS)
            {
                pbdCrowdSolver.CalculateVelocities(
                    spatialGrid,
                    agents,
                    agentPositions,
                    agentTypes,
                    navMesh,
                    deltaTime,
                    useSpatialGrid,
                    forceWalkableCheckNextStep,
                    false,
                    null);
            }
            else if (crowdSolverMode == CrowdSolverMode.DAMPED_FORCE)
            {
                if (useSpatialGrid)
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
                    dampedCrowdSolver.CalculateVelocitiesDirect(
                        spatialGrid,
                        agents,
                        agentPositions,
                        agentTypes,
                        navMesh,
                        deltaTime,
                        forceWalkableCheckNextStep);
                }
            }
            else
            {
                if (useSpatialGrid)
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
            }

            forceWalkableCheckNextStep = false;
        }

        public void CalculateVelocitiesDirect(
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            NavMesh navMesh,
            float deltaTime)
        {
            CalculateVelocitiesInternal(agents, agentPositions, agentTypes, navMesh, deltaTime, false);
        }

        public void CalculateVelocitiesWithSpatialGrid(
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            NavMesh navMesh,
            float deltaTime)
        {
            CalculateVelocitiesInternal(agents, agentPositions, agentTypes, navMesh, deltaTime, true);
        }

        public void Repath(
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            Pathfinding pathfinding,
            NavMesh navMesh)
        {
            int repathsCount = 0;
            int agentsCount = agents.Count;
            int effectiveMaxRepaths = MathUtils.Max(maxRepathsCount, agentsCount / 60);

            bool leavingFlow =
                (lastCrowdSolverMode == CrowdSolverMode.HIERARCHICAL_FLOW &&
                 crowdSolverMode != CrowdSolverMode.HIERARCHICAL_FLOW);
            bool leavingGroups =
                (lastCrowdSolverMode == CrowdSolverMode.HIERARCHICAL_GROUPS &&
                 crowdSolverMode != CrowdSolverMode.HIERARCHICAL_GROUPS);
            if (leavingFlow || leavingGroups)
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
            else if (crowdSolverMode == CrowdSolverMode.HIERARCHICAL_GROUPS)
            {
                SyncAgentTriangleCacheWithNavMesh(agents, navMesh);
                bool skipPrepareGroups =
                    !navMesh.hierarchicalGroupsNeedsSync &&
                    hierarchicalGroupCrowdSolver.hasSyncedNavMesh &&
                    hierarchicalGroupCrowdSolver.GetActiveGroupsCount() == 0 &&
                    !HasAnyActiveAgent(agents, agentTypes);
                if (!skipPrepareGroups)
                {
                    hierarchicalGroupCrowdSolver.PrepareGroups(agents, agentPositions, agentTypes, pathfinding, navMesh);
                }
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

                bool skipAstarForHierarchical =
                    ((crowdSolverMode == CrowdSolverMode.HIERARCHICAL_FLOW) &&
                     hierarchicalCrowdSolver.IsFlowFieldAgent(findPathsIndex)) ||
                    ((crowdSolverMode == CrowdSolverMode.HIERARCHICAL_GROUPS) &&
                     hierarchicalGroupCrowdSolver.IsGroupSteeredAgent(findPathsIndex));

                if (!skipAstarForHierarchical)
                {
                    if (agents[findPathsIndex].destinationUpdateNeeded)
                    {
                        Float2 targetPosition = agents[findPathsIndex].destination;
                        Path path = pathfinding.FindPath(agentPositions[findPathsIndex], targetPosition, navMesh);

                        if (path.success && path.waypoints.Count > 0)
                        {
                            agents[findPathsIndex].waypoints = path.waypoints;
                            agents[findPathsIndex].currentWaypointIndex = 0;
                            agents[findPathsIndex].followingPath = true;
                            agents[findPathsIndex].searchPathLater = false;
                        }
                        else
                        {
                            agents[findPathsIndex].searchPathLater = true;
                            if (agents[findPathsIndex].waypoints.Count == 0)
                            {
                                agents[findPathsIndex].followingPath = false;
                            }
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

                                if (path.success && path.waypoints.Count > 0)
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

                            if (agents[findPathsIndex].pathMovementFailuresCount > 30)
                            {
                                Float2 targetPosition = agents[findPathsIndex].destination;
                                Path path = pathfinding.FindPath(agentPositions[findPathsIndex], targetPosition, navMesh);

                                if (path.success && path.waypoints.Count > 0)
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
            return CrowdSolverUtils.CanReachPointCleanly(position, targetWaypoint, navMesh);
        }

        public static bool HasReachedGoal(
            Float2 position,
            Agent agent,
            float stopDistanceSqr,
            NavMesh navMesh)
        {
            float destDistSqr = (agent.destination - position).LengthSquared();
            if (destDistSqr <= stopDistanceSqr)
            {
                if (destDistSqr <= 0.01f ||
                    navMesh.IsDestinationUnreachableOrUnwalkable(position, agent.destination) ||
                    CanReachWaypointInStraightLine(position, agent.destination, navMesh))
                {
                    return true;
                }
            }
            else
            {
                int wpCount = agent.waypoints.Count;
                if (wpCount > 0)
                {
                    Float2 lastWp = agent.waypoints[wpCount - 1];
                    float lastWpDistSqr = (lastWp - position).LengthSquared();
                    if (lastWpDistSqr <= stopDistanceSqr &&
                        navMesh.IsDestinationUnreachableOrUnwalkable(position, agent.destination))
                    {
                        if (lastWpDistSqr <= 0.01f ||
                            CanReachWaypointInStraightLine(position, lastWp, navMesh))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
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

            float stopDistanceSquare = MathUtils.InterpolateClamped(agent.density, 0.0f, 1.0f, 0.01f, 1.5f);
            int waypointsCount = agent.waypoints.Count;
            if (waypointsCount == 0)
            {
                if (!agent.destinationUpdateNeeded && !agent.searchPathLater)
                {
                    if (HasReachedGoal(position, agent, stopDistanceSquare, navMesh))
                    {
                        agent.followingPath = false;
                    }
                    else
                    {
                        agent.destinationUpdateNeeded = true;
                    }
                }
                return Float2.Zero();
            }
            if (agent.currentWaypointIndex < 0 || agent.currentWaypointIndex >= waypointsCount)
            {
                if (!agent.destinationUpdateNeeded && !agent.searchPathLater)
                {
                    if (HasReachedGoal(position, agent, stopDistanceSquare, navMesh))
                    {
                        agent.followingPath = false;
                    }
                    else
                    {
                        agent.waypoints.Clear();
                        agent.currentWaypointIndex = 0;
                        agent.destinationUpdateNeeded = true;
                    }
                }
                return Float2.Zero();
            }
            Float2 currentWaypoint = agent.waypoints[agent.currentWaypointIndex];
            Float2 relative = currentWaypoint - position;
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
                        if (HasReachedGoal(position, agent, stopDistanceSquare, navMesh))
                        {
                            agent.followingPath = false;
                        }
                        else
                        {
                            agent.waypoints.Clear();
                            agent.currentWaypointIndex = 0;
                            agent.destinationUpdateNeeded = true;
                        }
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
