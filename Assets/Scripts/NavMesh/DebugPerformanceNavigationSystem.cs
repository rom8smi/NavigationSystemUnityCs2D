using System.Collections.Generic;

namespace Rts
{
    public class DebugPerformanceNavigationSystem
    {
        public DebugAgentsMover debugAgentsMover;
        public DebugNavMesh debugNavMesh;
        public NavMesh scratchNavMesh;
        public bool enableAgentsMover;
        public bool enableNavMesh;
        public int lastObservedNavMeshBuildCount;

        public DebugPerformanceNavigationSystem()
        {
            debugAgentsMover = new DebugAgentsMover();
            debugNavMesh = new DebugNavMesh();
            scratchNavMesh = new NavMesh();
            enableAgentsMover = false;
            enableNavMesh = false;
            lastObservedNavMeshBuildCount = 0;
        }

        public void Start(
            bool p_enableAgentsMover,
            int p_agentsMoverInterval,
            int p_maxSamples,
            bool p_enableNavMesh,
            int p_initialNavMeshBuildCount)
        {
            enableAgentsMover = p_enableAgentsMover;
            enableNavMesh = p_enableNavMesh;
            lastObservedNavMeshBuildCount = p_initialNavMeshBuildCount;

            if (enableAgentsMover)
            {
                debugAgentsMover.Start(p_agentsMoverInterval, p_maxSamples);
            }

            if (enableNavMesh)
            {
                debugNavMesh.Start(false);
            }
        }

        public void CreateNavMesh(
            NavigationSystem navigationSystem,
            List<Obstacle> p_obstacles,
            AABB p_bounds,
            string p_reason)
        {
            navigationSystem.paddedWorldBounds = p_bounds;
            if (enableNavMesh)
            {
                debugNavMesh.Create(navigationSystem.navMesh, p_obstacles, p_bounds, p_reason);
            }
            else
            {
                navigationSystem.navMesh.Create(p_obstacles, p_bounds, p_reason);
            }
            navigationSystem.navMeshUpdated = true;
            navigationSystem.navMeshBuildCount++;
            lastObservedNavMeshBuildCount = navigationSystem.navMeshBuildCount;
            navigationSystem.navMeshRebuildNeeded = false;
            navigationSystem.navMeshRebuildReason = "";
            navigationSystem.navMeshWalkabilityUpdateNeeded = false;
            navigationSystem.navMeshWalkabilityUpdateReason = "";
            navigationSystem.agentsMover.forceWalkableCheckNextStep = true;
        }

        public void UpdateNavMeshWalkability(
            NavigationSystem navigationSystem,
            List<Obstacle> p_obstacles,
            string p_reason)
        {
            if (enableNavMesh)
            {
                debugNavMesh.UpdateWalkabilityOnly(navigationSystem.navMesh, p_obstacles, p_reason);
            }
            else
            {
                navigationSystem.navMesh.UpdateWalkabilityOnly(p_obstacles, p_reason);
            }
            navigationSystem.navMeshUpdated = true;
            navigationSystem.navMeshBuildCount++;
            lastObservedNavMeshBuildCount = navigationSystem.navMeshBuildCount;
            navigationSystem.navMeshWalkabilityUpdateNeeded = false;
            navigationSystem.navMeshWalkabilityUpdateReason = "";
            navigationSystem.agentsMover.forceWalkableCheckNextStep = true;
        }

        public void RebuildNavMeshIfNeeded(NavigationSystem navigationSystem)
        {
            if (navigationSystem.navMeshRebuildNeeded)
            {
                string reason = navigationSystem.navMeshRebuildReason;
                int prevBuildVersion = navigationSystem.navMesh.buildVersion;
                CreateNavMesh(navigationSystem, navigationSystem.obstacles, navigationSystem.paddedWorldBounds, reason);
                if (navigationSystem.navMesh.buildVersion != prevBuildVersion)
                {
                    navigationSystem.pathfinding.CreateNodes(navigationSystem.navMesh);
                }
            }
            else if (navigationSystem.navMeshWalkabilityUpdateNeeded)
            {
                string reason = navigationSystem.navMeshWalkabilityUpdateReason;
                int prevBuildVersion = navigationSystem.navMesh.buildVersion;
                UpdateNavMeshWalkability(navigationSystem, navigationSystem.obstacles, reason);
                if (navigationSystem.navMesh.buildVersion != prevBuildVersion)
                {
                    navigationSystem.pathfinding.CreateNodes(navigationSystem.navMesh);
                }
            }
        }

        public void ObserveExternalNavMeshBuild(
            NavigationSystem navigationSystem,
            string p_reason)
        {
            if (navigationSystem.navMeshBuildCount != lastObservedNavMeshBuildCount)
            {
                lastObservedNavMeshBuildCount = navigationSystem.navMeshBuildCount;
                if (enableNavMesh)
                {
                    List<Obstacle> obstaclesCopy = new List<Obstacle>();
                    NavigationFileExport.DeepCopyObstacles(navigationSystem.obstacles, obstaclesCopy);
                    AABB boundsCopy = navigationSystem.paddedWorldBounds;
                    scratchNavMesh.builderMode = navigationSystem.navMesh.builderMode;
                    scratchNavMesh.SetStaticObstaclesCount(navigationSystem.navMesh.staticObstaclesCount);
                    if (navigationSystem.navMesh.tiledFixedPointBuilder.streamingEnabled)
                    {
                        if (!scratchNavMesh.tiledFixedPointBuilder.streamingEnabled ||
                            scratchNavMesh.tiledFixedPointBuilder.streamingTileSize !=
                                navigationSystem.navMesh.tiledFixedPointBuilder.streamingTileSize ||
                            scratchNavMesh.tiledFixedPointBuilder.streamingTileCols !=
                                navigationSystem.navMesh.tiledFixedPointBuilder.streamingTileCols ||
                            scratchNavMesh.tiledFixedPointBuilder.streamingTileRows !=
                                navigationSystem.navMesh.tiledFixedPointBuilder.streamingTileRows)
                        {
                            Float2 boundsCenter = new Float2(
                                0.5f * (boundsCopy.minX + boundsCopy.maxX),
                                0.5f * (boundsCopy.minY + boundsCopy.maxY));
                            scratchNavMesh.ConfigureStreamingTileGrid(
                                navigationSystem.navMesh.tiledFixedPointBuilder.streamingTileSize,
                                navigationSystem.navMesh.tiledFixedPointBuilder.streamingTileCols,
                                navigationSystem.navMesh.tiledFixedPointBuilder.streamingTileRows,
                                boundsCenter);
                        }
                    }
                    else if (scratchNavMesh.tiledFixedPointBuilder.streamingEnabled)
                    {
                        scratchNavMesh.DisableStreamingTileGrid();
                    }
                    debugNavMesh.Create(scratchNavMesh, obstaclesCopy, boundsCopy, p_reason);
                }
            }
        }

        public void Update(NavigationSystem navigationSystem, float delta)
        {
            RebuildNavMeshIfNeeded(navigationSystem);

            if (enableAgentsMover)
            {
                debugAgentsMover.MoveAgents(
                    navigationSystem.agentsMover,
                    navigationSystem.agents,
                    navigationSystem.agentPositions,
                    navigationSystem.agentTypes,
                    navigationSystem.largestAgentRadius,
                    navigationSystem.navMesh,
                    navigationSystem.pathfinding,
                    delta);
            }
            else
            {
                navigationSystem.agentsMover.MoveAgents(
                    navigationSystem.agents,
                    navigationSystem.agentPositions,
                    navigationSystem.agentTypes,
                    navigationSystem.largestAgentRadius,
                    navigationSystem.navMesh,
                    navigationSystem.pathfinding,
                    delta);
            }
        }

        public void Finish()
        {
            debugAgentsMover.Finish();
        }
    }
}
