using System.Collections.Generic;
using GenericCode;

namespace TriangulationNavigation
{
    public class NavigationSystem
    {
        public NavMesh navMesh;
        public Pathfinding pathfinding;
        public AgentsMover agentsMover;
        public DebugAgentsMover debugAgentsMover;
        public bool use_debug_agents_mover;
        public bool navMeshUpdated;
        public bool navMeshRebuildNeeded;

        public List<Agent> agents;
        public List<Float2> agentPositions;
        public List<AgentType> agentTypes;

        public List<Obstacle> obstacles;
        public AABB worldBounds;
        public AABB paddedWorldBounds;

        public float largestAgentRadius;

        public NavigationSystem(List<AgentType> p_agentTypes)
        {
            agentTypes = p_agentTypes;

            navMesh = new NavMesh();
            navMeshUpdated = false;
            navMeshRebuildNeeded = false;
            debugAgentsMover = new DebugAgentsMover();

            pathfinding = new Pathfinding();
            agentsMover = new AgentsMover();

            agents = new List<Agent>();
            agentPositions = new List<Float2>();

            largestAgentRadius = 0.0f;
            int agentTypesCount = agentTypes.Count;
            for (int i = 0; i < agentTypesCount; i++)
            {
                largestAgentRadius = MathUtils.Max(largestAgentRadius, agentTypes[i].radius);
            }
        }

        public void CreateNavMesh(List<Obstacle> p_obstacles, float worldSize)
        {
            worldBounds = new AABB
            {
                minX = -0.5f * worldSize,
                maxX = 0.5f * worldSize,
                minY = -0.5f * worldSize,
                maxY = 0.5f * worldSize
            };
            paddedWorldBounds = worldBounds;
            CreateNavMesh(p_obstacles, worldBounds);
        }

        public void CreateNavMesh(List<Obstacle> p_obstacles, AABB p_bounds)
        {
            paddedWorldBounds = p_bounds;
            navMesh.Create(p_obstacles, p_bounds);
            navMeshUpdated = true;
            navMeshRebuildNeeded = false;
            agentsMover.forceWalkableCheckNextStep = true;
        }

        public void RequestNavMeshRebuild()
        {
            navMeshRebuildNeeded = true;
        }

        public void RebuildNavMeshIfNeeded()
        {
            if (navMeshRebuildNeeded)
            {
                CreateNavMesh(obstacles, paddedWorldBounds);
                pathfinding.CreateNodes(navMesh);
            }
        }

        public void Update(float deltaTime)
        {
            RebuildNavMeshIfNeeded();

            if (use_debug_agents_mover)
            {
                debugAgentsMover.MoveAgents(
                    agentsMover,
                    agents,
                    agentPositions,
                    agentTypes,
                    largestAgentRadius,
                    navMesh,
                    pathfinding,
                    deltaTime);
            }
            else
            {
                agentsMover.MoveAgents(
                    agents,
                    agentPositions,
                    agentTypes,
                    largestAgentRadius,
                    navMesh,
                    pathfinding,
                    deltaTime);
            }
        }

        public void AddAgent(Float2 position, int agentTypeIndex, float speed)
        {
            Agent agent = new Agent
            {
                agentTypeIndex = agentTypeIndex,
                speed = speed,
                destination = Float2.Zero(),
                waypoints = new List<Float2>(),
                currentWaypointIndex = 0,
                followingPath = false,
                searchPathLater = false,
                destinationUpdateNeeded = false,
                pathVelocity = Float2.Zero(),
                localAvoidanceVelocity = Float2.Zero(),
                powerFactorSum = 0.0f,
                finalVelocity = Float2.Zero(),
                remainingPathDistance = 0.0f,
                pathMovementFailuresCount = 0,
                density = 0.0f,
                externalSpeedFlag = false
            };

            agents.Add(agent);
            agentPositions.Add(position);
            agentsMover.forceWalkableCheckNextStep = true;
        }

        public void SetDestination(int agentIndex, Float2 destination)
        {
            agents[agentIndex].destinationUpdateNeeded = true;
            agents[agentIndex].destination = destination;
        }

        public void SetDestinationInstant(int agentIndex, Float2 destination)
        {
            RebuildNavMeshIfNeeded();

            agents[agentIndex].currentWaypointIndex = 0;
            agents[agentIndex].destination = destination;

            Path path = pathfinding.FindPath(agentPositions[agentIndex], destination, navMesh);
            if (path.success)
            {
                agents[agentIndex].waypoints = path.waypoints;
                agents[agentIndex].currentWaypointIndex = 0;
                agents[agentIndex].followingPath = true;
                agents[agentIndex].searchPathLater = false;
            }
            else
            {
                agents[agentIndex].searchPathLater = true;
            }

            agents[agentIndex].pathMovementFailuresCount = 0;
        }

        public bool HasPath(int agentIndex)
        {
            return agents[agentIndex].followingPath ||
                   agents[agentIndex].destinationUpdateNeeded ||
                   agents[agentIndex].searchPathLater;
        }

        public void Reset()
        {
            navMeshUpdated = false;
            navMeshRebuildNeeded = false;
            agents.Clear();
            agentPositions.Clear();
            obstacles.Clear();
            agentsMover.forceWalkableCheckNextStep = true;
        }
    }
}
