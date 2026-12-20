using System.Collections.Generic;

namespace Rts
{
    public class HierarchicalCrowdSolver
    {
        public NavMeshFlowFieldManager flowFieldManager;

        public HierarchicalCrowdSolver()
        {
            flowFieldManager = new NavMeshFlowFieldManager();
        }

        public void Reset()
        {
            flowFieldManager.Reset();
        }

        public void ShiftOrigin(Float2 delta)
        {
            flowFieldManager.ShiftOrigin(delta);
        }

        public void OnAgentsRemoved()
        {
            flowFieldManager.OnAgentsRemoved();
        }

        public void OnAgentsRemoved(List<int> newIndices)
        {
            flowFieldManager.OnAgentsRemoved();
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
                    reachedOwnDest = CrowdSolverUtils.CanReachPointCleanly(position, agent.destination, navMesh);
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

        public void CalculateVelocities(
            PbdCrowdSolver pbdSolver,
            CrowdSpatialGrid spatialGrid,
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            NavMesh navMesh,
            float deltaTime,
            bool useSpatialGrid,
            bool forceWalkableCheck)
        {
            pbdSolver.CalculateVelocities(
                spatialGrid,
                agents,
                agentPositions,
                agentTypes,
                navMesh,
                deltaTime,
                useSpatialGrid,
                forceWalkableCheck,
                true,
                flowFieldManager);
        }
    }
}
