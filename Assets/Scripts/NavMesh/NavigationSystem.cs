using System.Collections.Generic;
using GenericCode;

namespace TriangulationNavigation
{
    public class NavigationSystem
    {
        public NavMesh navMesh;
        public DebugNavMesh debugNavMesh;
        public Pathfinding pathfinding;
        public AgentsMover agentsMover;
        public DebugAgentsMover debugAgentsMover;
        public bool useDebugAgentsMover;
        public bool useDebugNavMesh;
        public bool navMeshUpdated;
        public bool navMeshRebuildNeeded;
        public string navMeshRebuildReason;

        public List<Agent> agents;
        public List<Float2> agentPositions;
        public List<AgentType> agentTypes;

        public List<Obstacle> obstacles;
        public List<Obstacle> unextendedObstacles;

        public AABB worldBounds;
        public AABB paddedWorldBounds;

        public float largestAgentRadius;

        public NavigationSystem()
        {
            navMesh = new NavMesh();
            debugNavMesh = new DebugNavMesh();
            pathfinding = new Pathfinding();
            agentsMover = new AgentsMover();
            debugAgentsMover = new DebugAgentsMover();

            useDebugAgentsMover = false;
            useDebugNavMesh = false;
            navMeshUpdated = false;
            navMeshRebuildNeeded = false;
            navMeshRebuildReason = "";

            agents = new List<Agent>();
            agentPositions = new List<Float2>();
            agentTypes = new List<AgentType>();
            obstacles = new List<Obstacle>();
            unextendedObstacles = new List<Obstacle>();
            largestAgentRadius = 0.0f;
        }

        public NavigationSystem(List<AgentType> p_agentTypes)
        {
            navMesh = new NavMesh();
            debugNavMesh = new DebugNavMesh();
            pathfinding = new Pathfinding();
            agentsMover = new AgentsMover();
            debugAgentsMover = new DebugAgentsMover();

            agents = new List<Agent>();
            agentPositions = new List<Float2>();
            obstacles = new List<Obstacle>();
            unextendedObstacles = new List<Obstacle>();

            Ready(p_agentTypes, false);
        }

        public void Ready(List<AgentType> p_agentTypes, bool p_runTests)
        {
            useDebugAgentsMover = false;
            useDebugNavMesh = false;
            navMeshUpdated = false;
            navMeshRebuildNeeded = false;
            navMeshRebuildReason = "";

            agentTypes = p_agentTypes;

            largestAgentRadius = 0.0f;
            int agentTypesCount = agentTypes.Count;
            for (int i = 0; i < agentTypesCount; i++)
            {
                largestAgentRadius = MathUtils.Max(largestAgentRadius, agentTypes[i].radius);
            }

            if (useDebugAgentsMover)
            {
                debugAgentsMover.Ready();
            }

            if (useDebugNavMesh)
            {
                debugNavMesh.Ready(p_runTests);
            }
        }

        public void CreateNavMesh(List<Obstacle> p_obstacles, float worldSize)
        {
            CreateNavMesh(p_obstacles, worldSize, "");
        }

        public void CreateNavMesh(List<Obstacle> p_obstacles, float worldSize, string reason)
        {
            worldBounds = new AABB
            {
                minX = -0.5f * worldSize,
                maxX = 0.5f * worldSize,
                minY = -0.5f * worldSize,
                maxY = 0.5f * worldSize
            };
            paddedWorldBounds = worldBounds;
            CreateNavMesh(p_obstacles, paddedWorldBounds, reason);
        }

        public void CreateNavMesh(List<Obstacle> p_obstacles, AABB p_bounds)
        {
            CreateNavMesh(p_obstacles, p_bounds, "");
        }

        public void CreateNavMesh(List<Obstacle> p_obstacles, AABB p_bounds, string reason)
        {
            paddedWorldBounds = p_bounds;
            if (useDebugNavMesh)
            {
                debugNavMesh.Create(navMesh, p_obstacles, p_bounds, reason);
            }
            else
            {
                navMesh.Create(p_obstacles, p_bounds, reason);
            }
            navMeshUpdated = true;
            navMeshRebuildNeeded = false;
            navMeshRebuildReason = "";
            agentsMover.forceWalkableCheckNextStep = true;
        }

        public void RequestNavMeshRebuild()
        {
            RequestNavMeshRebuild("");
        }

        public void RequestNavMeshRebuild(string reason)
        {
            navMeshRebuildNeeded = true;
            navMeshRebuildReason = reason;
        }

        public void RebuildNavMeshIfNeeded()
        {
            if (navMeshRebuildNeeded)
            {
                string reason = navMeshRebuildReason;
                CreateNavMesh(obstacles, paddedWorldBounds, reason);
                pathfinding.CreateNodes(navMesh);
            }
        }

        public void Update(float deltaTime)
        {
            RebuildNavMeshIfNeeded();

            if (useDebugAgentsMover)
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
            AddAgent(position, agentTypeIndex, -1, speed);
        }

        public void AddAgent(Float2 position, int agentTypeIndex, int unitIndex, float speed)
        {
            Agent agent = new Agent
            {
                unitIndex = unitIndex,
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

        public bool HasPath(int agentIndex)
        {
            return agents[agentIndex].followingPath ||
                   agents[agentIndex].destinationUpdateNeeded ||
                   agents[agentIndex].searchPathLater;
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

        public void Stop(int agentIndex)
        {
            agents[agentIndex].followingPath = false;
            agents[agentIndex].searchPathLater = false;
            agents[agentIndex].destinationUpdateNeeded = false;
            agents[agentIndex].currentWaypointIndex = 0;
            agents[agentIndex].destination = agentPositions[agentIndex];
            agents[agentIndex].pathMovementFailuresCount = 0;
            agents[agentIndex].remainingPathDistance = 0.0f;
            agents[agentIndex].waypoints.Clear();
        }

        public bool HasPathOrDestinationUpdateNeeded(int agentIndex)
        {
            return agents[agentIndex].followingPath || agents[agentIndex].destinationUpdateNeeded;
        }

        public bool IsObstaclePartInUnwalkableNavMesh(Obstacle obstacle)
        {
            RebuildNavMeshIfNeeded();

            int cornersCount = obstacle.obstacleCorners.Count;

            for (int i = 0; i < cornersCount; i++)
            {
                if (navMesh.FindUnwalkableTriangleForPoint(obstacle.obstacleCorners[i]) != -1)
                {
                    return true;
                }
            }

            for (int i = 0; i < cornersCount; i++)
            {
                int iNext = i + 1;
                if (iNext == cornersCount)
                {
                    iNext = 0;
                }

                if (!navMesh.CanPointsBeReachedInStraightLine(obstacle.obstacleCorners[i], obstacle.obstacleCorners[iNext]))
                {
                    return true;
                }
            }

            return false;
        }

        public void Reset()
        {
            navMeshUpdated = false;
            navMeshRebuildNeeded = false;
            navMeshRebuildReason = "";
            agents.Clear();
            agentPositions.Clear();
            obstacles.Clear();
            unextendedObstacles.Clear();
            agentsMover.forceWalkableCheckNextStep = true;
        }
    }
}
