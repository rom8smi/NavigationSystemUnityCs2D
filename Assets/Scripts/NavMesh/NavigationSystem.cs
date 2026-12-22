using System.Collections.Generic;

namespace Rts
{
    public class NavigationSystem
    {
        public NavMesh navMesh;
        public Pathfinding pathfinding;
        public AgentsMover agentsMover;
        public bool navMeshUpdated;
        public bool navMeshRebuildNeeded;
        public string navMeshRebuildReason;
        public bool navMeshWalkabilityUpdateNeeded;
        public string navMeshWalkabilityUpdateReason;
        public int navMeshBuildCount;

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
            pathfinding = new Pathfinding();
            agentsMover = new AgentsMover();

            navMeshUpdated = false;
            navMeshRebuildNeeded = false;
            navMeshRebuildReason = "";
            navMeshWalkabilityUpdateNeeded = false;
            navMeshWalkabilityUpdateReason = "";
            navMeshBuildCount = 0;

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
            pathfinding = new Pathfinding();
            agentsMover = new AgentsMover();

            agents = new List<Agent>();
            agentPositions = new List<Float2>();
            obstacles = new List<Obstacle>();
            unextendedObstacles = new List<Obstacle>();

            Start(p_agentTypes, false);
        }

        public void Start(List<AgentType> p_agentTypes, bool p_runTests)
        {
            navMeshUpdated = false;
            navMeshRebuildNeeded = false;
            navMeshRebuildReason = "";
            navMeshWalkabilityUpdateNeeded = false;
            navMeshWalkabilityUpdateReason = "";
            navMeshBuildCount = 0;

            agentTypes = p_agentTypes;

            largestAgentRadius = 0.0f;
            int agentTypesCount = agentTypes.Count;
            for (int i = 0; i < agentTypesCount; i++)
            {
                largestAgentRadius = MathUtils.Max(largestAgentRadius, agentTypes[i].radius);
            }
        }

        public void ShiftOrigin(Float2 delta)
        {
            if (delta.x == 0.0f && delta.y == 0.0f)
            {
                return;
            }

            worldBounds.minX += delta.x;
            worldBounds.maxX += delta.x;
            worldBounds.minY += delta.y;
            worldBounds.maxY += delta.y;

            paddedWorldBounds.minX += delta.x;
            paddedWorldBounds.maxX += delta.x;
            paddedWorldBounds.minY += delta.y;
            paddedWorldBounds.maxY += delta.y;

            int obstaclesCount = obstacles.Count;
            for (int i = 0; i < obstaclesCount; i++)
            {
                Obstacle obstacle = obstacles[i];
                obstacle.center += delta;
                int cornersCount = obstacle.obstacleCorners.Count;
                for (int c = 0; c < cornersCount; c++)
                {
                    obstacle.obstacleCorners[c] += delta;
                }
                obstacles[i] = obstacle;
            }

            int unextendedObstaclesCount = unextendedObstacles.Count;
            for (int i = 0; i < unextendedObstaclesCount; i++)
            {
                Obstacle obstacle = unextendedObstacles[i];
                obstacle.center += delta;
                int cornersCount = obstacle.obstacleCorners.Count;
                for (int c = 0; c < cornersCount; c++)
                {
                    obstacle.obstacleCorners[c] += delta;
                }
                unextendedObstacles[i] = obstacle;
            }

            int agentPositionsCount = agentPositions.Count;
            for (int i = 0; i < agentPositionsCount; i++)
            {
                agentPositions[i] += delta;
            }

            int agentsCount = agents.Count;
            for (int i = 0; i < agentsCount; i++)
            {
                agents[i].destination += delta;
                int waypointsCount = agents[i].waypoints.Count;
                for (int w = 0; w < waypointsCount; w++)
                {
                    agents[i].waypoints[w] += delta;
                }
            }

            navMesh.ShiftOrigin(delta, obstacles);
            pathfinding.ShiftOrigin(delta);
            agentsMover.ShiftOrigin(delta);
        }

        public void SetStaticObstaclesCount(int count)
        {
            navMesh.SetStaticObstaclesCount(count);
        }

        public void ConfigureStreamingTileGrid(
            float tileSize,
            int tileColsCount,
            int tileRowsCount,
            Float2 worldCenter)
        {
            navMesh.ConfigureStreamingTileGrid(tileSize, tileColsCount, tileRowsCount, worldCenter);
            UpdateStreamingWorldBounds(worldCenter);
        }

        public void DisableStreamingTileGrid()
        {
            navMesh.DisableStreamingTileGrid();
        }

        public bool UpdateStreamingWorldBounds(Float2 worldCenter)
        {
            AABB newBounds;
            bool changed = navMesh.UpdateStreamingWorldBounds(worldCenter, out newBounds);
            if (changed)
            {
                worldBounds = newBounds;
                paddedWorldBounds = newBounds;
                RequestNavMeshRebuild("streaming_shift");
            }
            return changed;
        }

        public void InjectPrefetchedNavTiles(List<NavMeshTile> inTiles, double inScale)
        {
            navMesh.InjectPrefetchedTiles(inTiles, inScale);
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
            navMesh.Create(p_obstacles, p_bounds, reason);
            navMeshUpdated = true;
            navMeshBuildCount++;
            navMeshRebuildNeeded = false;
            navMeshRebuildReason = "";
            navMeshWalkabilityUpdateNeeded = false;
            navMeshWalkabilityUpdateReason = "";
            agentsMover.forceWalkableCheckNextStep = true;
            agentsMover.hierarchicalCrowdSolver.Reset();
        }

        public void UpdateNavMeshWalkability(List<Obstacle> p_obstacles)
        {
            UpdateNavMeshWalkability(p_obstacles, "");
        }

        public void UpdateNavMeshWalkability(List<Obstacle> p_obstacles, string reason)
        {
            navMesh.UpdateWalkabilityOnly(p_obstacles, reason);
            navMeshUpdated = true;
            navMeshBuildCount++;
            navMeshWalkabilityUpdateNeeded = false;
            navMeshWalkabilityUpdateReason = "";
            agentsMover.forceWalkableCheckNextStep = true;
            agentsMover.hierarchicalCrowdSolver.Reset();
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

        public void RequestNavMeshWalkabilityUpdate()
        {
            RequestNavMeshWalkabilityUpdate("");
        }

        public void RequestNavMeshWalkabilityUpdate(string reason)
        {
            navMeshWalkabilityUpdateNeeded = true;
            navMeshWalkabilityUpdateReason = reason;
        }

        public void RebuildNavMeshIfNeeded()
        {
            if (navMeshRebuildNeeded)
            {
                string reason = navMeshRebuildReason;
                CreateNavMesh(obstacles, paddedWorldBounds, reason);
                if (navMesh.lastBuildChanged)
                {
                    pathfinding.CreateNodes(navMesh);
                }
            }
            else if (navMeshWalkabilityUpdateNeeded)
            {
                string reason = navMeshWalkabilityUpdateReason;
                UpdateNavMeshWalkability(obstacles, reason);
                if (navMesh.lastBuildChanged)
                {
                    pathfinding.CreateNodes(navMesh);
                }
            }
        }

        public void Update(float deltaTime)
        {
            RebuildNavMeshIfNeeded();

            agentsMover.MoveAgents(
                agents,
                agentPositions,
                agentTypes,
                largestAgentRadius,
                navMesh,
                pathfinding,
                deltaTime);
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
                wallContactSteps = 0,
                cornerRepathCooldown = 0,
                waypointLookaheadCooldown = 0,
                density = 0.0f,
                externalSpeedFlag = false,
                currentTriangle = -1
            };

            agents.Add(agent);
            agentPositions.Add(position);
            agentsMover.forceWalkableCheckNextStep = true;
            agentsMover.hierarchicalCrowdSolver.Reset();
        }

        public void OnAgentsRemoved()
        {
            agentsMover.hierarchicalGroupCrowdSolver.OnAgentsRemoved();
            agentsMover.hierarchicalCrowdSolver.OnAgentsRemoved();
            agentsMover.pbdCrowdSolver.OnAgentsRemoved();
            agentsMover.dampedCrowdSolver.OnAgentsRemoved();
            agentsMover.forceWalkableCheckNextStep = true;
        }

        public void OnAgentsRemoved(List<int> newIndices)
        {
            agentsMover.hierarchicalGroupCrowdSolver.OnAgentsRemoved(newIndices);
            agentsMover.hierarchicalCrowdSolver.OnAgentsRemoved(newIndices);
            agentsMover.pbdCrowdSolver.OnAgentsRemoved(newIndices);
            agentsMover.dampedCrowdSolver.OnAgentsRemoved(newIndices);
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
            agents[agentIndex].searchPathLater = false;
            agents[agentIndex].destination = destination;
            agents[agentIndex].wallContactSteps = 0;
            agents[agentIndex].cornerRepathCooldown = 0;
            agents[agentIndex].waypointLookaheadCooldown = 0;
        }

        public void SetDestinationInstant(int agentIndex, Float2 destination)
        {
            RebuildNavMeshIfNeeded();

            agents[agentIndex].currentWaypointIndex = 0;
            agents[agentIndex].destination = destination;
            agents[agentIndex].wallContactSteps = 0;
            agents[agentIndex].cornerRepathCooldown = 0;
            agents[agentIndex].waypointLookaheadCooldown = 0;

            Path path = pathfinding.FindPath(agentPositions[agentIndex], destination, navMesh);
            if (path.success && path.waypoints.Count > 0)
            {
                agents[agentIndex].waypoints = path.waypoints;
                agents[agentIndex].currentWaypointIndex = 0;
                agents[agentIndex].followingPath = true;
                agents[agentIndex].searchPathLater = false;
                agents[agentIndex].destinationUpdateNeeded = false;
            }
            else
            {
                agents[agentIndex].waypoints.Clear();
                agents[agentIndex].currentWaypointIndex = 0;
                agents[agentIndex].followingPath = false;
                agents[agentIndex].searchPathLater = true;
                agents[agentIndex].destinationUpdateNeeded = false;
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
            agents[agentIndex].wallContactSteps = 0;
            agents[agentIndex].cornerRepathCooldown = 0;
            agents[agentIndex].waypointLookaheadCooldown = 0;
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
            return IsObstaclePartInUnwalkableNavMeshWithoutRebuild(obstacle);
        }

        public bool IsObstaclePartInUnwalkableNavMeshWithoutRebuild(Obstacle obstacle)
        {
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
            navMeshWalkabilityUpdateNeeded = false;
            navMeshWalkabilityUpdateReason = "";
            navMesh.SetStaticObstaclesCount(0);
            navMesh.tiledFixedPointBuilder.Reset();
            navMesh.lastBuildChanged = false;
            navMesh.pathfindingNeedsSync = true;
            navMesh.pathfindingCanIncrementalSync = false;
            navMesh.flowFieldNeedsSync = true;
            navMesh.flowFieldCanIncrementalSync = false;
            navMesh.hierarchicalGroupsNeedsSync = true;
            navMesh.agentsMoverTriangleCacheDirty = true;
            pathfinding.hasSyncedNavMesh = false;
            agentsMover.hasSyncedNavMesh = false;
            agents.Clear();
            agentPositions.Clear();
            obstacles.Clear();
            unextendedObstacles.Clear();
            agentsMover.forceWalkableCheckNextStep = true;
            agentsMover.dampedCrowdSolver.Reset();
            agentsMover.pbdCrowdSolver.Reset();
            agentsMover.hierarchicalCrowdSolver.Reset();
            agentsMover.hierarchicalGroupCrowdSolver.Reset();
        }
    }
}
