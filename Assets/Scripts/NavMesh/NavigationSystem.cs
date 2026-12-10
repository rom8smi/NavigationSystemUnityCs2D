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

        public List<Agent> agents;
        public List<Float2> agentPositions;
        public List<List<int>> agentNeighbours;
        public List<int> agentNeighbourCounts;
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
            debugAgentsMover = new DebugAgentsMover();

            pathfinding = new Pathfinding();
            agentsMover = new AgentsMover();

            agents = new List<Agent>();
            agentPositions = new List<Float2>();
            agentNeighbours = new List<List<int>>();
            agentNeighbourCounts = new List<int>();

            largestAgentRadius = 0.0f;
            int agentTypesCount = agentTypes.Count;
            for (int i = 0; i < agentTypesCount; i++)
            {
                largestAgentRadius = MathUtils.Max(largestAgentRadius, agentTypes[i].radius);
            }
        }

        public void CreateNavMesh(List<Obstacle> p_obstacles, float worldSize)
        {
            navMesh.Create(p_obstacles, worldSize);
            navMeshUpdated = true;
        }

        public void CreateNavMesh(List<Obstacle> p_obstacles, AABB p_bounds)
        {
            navMesh.Create(p_obstacles, p_bounds);
            navMeshUpdated = true;
        }

        public void Update(float deltaTime)
        {
            if (use_debug_agents_mover)
            {
                debugAgentsMover.MoveAgents(
                    agentsMover,
                    agents,
                    agentPositions,
                    agentNeighbours,
                    agentNeighbourCounts,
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
                    agentNeighbours,
                    agentNeighbourCounts,
                    agentTypes,
                    largestAgentRadius,
                    navMesh,
                    pathfinding,
                    deltaTime);
            }
        }

        public bool HasPath(int agentIndex)
        {
            return agents[agentIndex].followingPath ||
                   agents[agentIndex].searchPathLater;
        }
    }
}
