using System.Collections.Generic;

namespace Rts
{
    public class NavigationTestsSystem
    {
        public bool runNavigationTests;
        public ManualRandom random;
        public ManualRandom dynamicAgentRandom;
        public NavigationTestsScene navigationTestsScene;
        public List<VisibleObstacleData> visibleObstacles;
        public List<DynamicGateState> dynamicGates;
        public List<DynamicAgentState> dynamicAgentStates;
        public List<DynamicAgentPendingRespawn> dynamicAgentPendingRespawns;
        public List<Float3Data> agentColors;
        public List<int> agentGroupIds;
        public List<int> groupBaseCounts;
        public bool hadAgentRemovals;
        public List<int> lastAgentRemovalsNewIndices;
        public bool isObstaclesVisible;
        public int currentSceneIndex;
        public int numberOfAgents;
        public float sceneScale;
        public bool sceneJustLoaded;
        public bool sceneJustRescaled;
        public float lastRescaleLinearRatio;
        public int staticObstaclesOffset;
        public int staticObstacleMeshesOffset;
        public Float2 streamingCameraCenter;

        public NavigationTestsSystem()
        {
            runNavigationTests = false;
            random = new ManualRandom();
            dynamicAgentRandom = new ManualRandom();
            navigationTestsScene = new NavigationTestsScene();
            visibleObstacles = new List<VisibleObstacleData>();
            dynamicGates = new List<DynamicGateState>();
            dynamicAgentStates = new List<DynamicAgentState>();
            dynamicAgentPendingRespawns = new List<DynamicAgentPendingRespawn>();
            agentColors = new List<Float3Data>();
            agentGroupIds = new List<int>();
            groupBaseCounts = new List<int>();
            hadAgentRemovals = false;
            lastAgentRemovalsNewIndices = new List<int>();
            isObstaclesVisible = true;
            currentSceneIndex = -1;
            numberOfAgents = 0;
            sceneScale = 1.0f;
            sceneJustLoaded = false;
            sceneJustRescaled = false;
            lastRescaleLinearRatio = 1.0f;
            staticObstaclesOffset = 0;
            staticObstacleMeshesOffset = 0;
            streamingCameraCenter = Float2.Zero();
        }

        public void Start()
        {
            runNavigationTests = false;
            isObstaclesVisible = true;
            currentSceneIndex = -1;
            numberOfAgents = 0;
            sceneScale = 1.0f;
            sceneJustLoaded = false;
            sceneJustRescaled = false;
            lastRescaleLinearRatio = 1.0f;
            staticObstaclesOffset = 0;
            staticObstacleMeshesOffset = 0;
            streamingCameraCenter = Float2.Zero();
            hadAgentRemovals = false;
            dynamicAgentStates.Clear();
            dynamicAgentPendingRespawns.Clear();
            agentGroupIds.Clear();
            groupBaseCounts.Clear();
        }

        public void Update(NavigationSystem navigationSystem, float delta)
        {
            hadAgentRemovals = false;
            if (!runNavigationTests)
            {
                return;
            }

            UpdateDynamicGates(navigationSystem, delta);
            UpdateRandomDynamicObstacles(navigationSystem, delta);
            UpdateDynamicAgents(navigationSystem, delta);

            if (navigationTestsScene.streamingEnabled)
            {
                streamingCameraCenter += navigationTestsScene.streamingPanVelocity * delta;
                if (navigationSystem.UpdateStreamingWorldBounds(streamingCameraCenter))
                {
                    SyncStreamingTileObstacles(navigationSystem);
                    RefreshNavMesh(navigationSystem);
                }
            }
        }

        public void UpdateRandomDynamicObstacles(NavigationSystem navigationSystem, float delta)
        {
            int randomDynamicObstacleSpawnersCount = navigationTestsScene.randomDynamicObstacleSpawners.Count;

            if (randomDynamicObstacleSpawnersCount > 0)
            {
                for (int i = 0; i < randomDynamicObstacleSpawnersCount; i++)
                {
                    RandomDynamicObstaclesSpawnerData spawner = navigationTestsScene.randomDynamicObstacleSpawners[i];
                    spawner.creationTimePassed += delta;
                    float creationTimeInterval = spawner.creationTimeInterval;

                    if (spawner.creationTimePassed > creationTimeInterval)
                    {
                        Float2 obsCenter;
                        Float3Data obsSize;
                        float obsRotation;
                        if (TryCreateRandomObstacle(
                                spawner.min,
                                spawner.max,
                                spawner.minSize,
                                spawner.maxSize,
                                spawner.randomizeRotation,
                                true,
                                navigationSystem,
                                out obsCenter,
                                out obsSize,
                                out obsRotation))
                        {
                            spawner.creationTimePassed = 0.0f;

                            navigationTestsScene.randomDynamicObstacles.Add(new RandomDynamicObstacleData
                            {
                                remainingTime = random.NextFloat(spawner.remainingTimeMin, spawner.remainingTimeMax),
                                center = obsCenter,
                                size = obsSize,
                                rotation = obsRotation
                            });
                        }
                    }

                    navigationTestsScene.randomDynamicObstacleSpawners[i] = spawner;
                }

                int iNew = 0;
                bool removalsNeeded = false;
                int randomDynamicObstaclesCount = navigationTestsScene.randomDynamicObstacles.Count;

                List<int> newIndices = new List<int>();
                newIndices.Resize(randomDynamicObstaclesCount);

                for (int i = 0; i < randomDynamicObstaclesCount; i++)
                {
                    RandomDynamicObstacleData obstacleData = navigationTestsScene.randomDynamicObstacles[i];
                    obstacleData.remainingTime -= delta;
                    navigationTestsScene.randomDynamicObstacles[i] = obstacleData;

                    if (obstacleData.remainingTime < 0.0f)
                    {
                        newIndices[i] = -1;
                        removalsNeeded = true;
                    }
                    else
                    {
                        newIndices[i] = iNew;
                        iNew++;
                    }
                }

                if (removalsNeeded)
                {
                    int totalMeshCount = visibleObstacles.Count;
                    for (int i = 0; i < randomDynamicObstaclesCount; i++)
                    {
                        int newIndex = newIndices[i];
                        if (newIndex != -1 && (staticObstacleMeshesOffset + i) < totalMeshCount)
                        {
                            visibleObstacles[staticObstacleMeshesOffset + newIndex] = visibleObstacles[staticObstacleMeshesOffset + i];
                        }
                    }
                    int targetMeshCount = staticObstacleMeshesOffset + iNew;
                    if (targetMeshCount < visibleObstacles.Count)
                    {
                        visibleObstacles.RemoveRange(targetMeshCount, visibleObstacles.Count - targetMeshCount);
                    }

                    int remainingObstaclesCount = navigationTestsScene.randomDynamicObstacles.Count;
                    for (int i = 0; i < remainingObstaclesCount; i++)
                    {
                        int newIndex = newIndices[i];
                        if (newIndex != -1)
                        {
                            navigationTestsScene.randomDynamicObstacles[newIndex] = navigationTestsScene.randomDynamicObstacles[i];
                            navigationSystem.obstacles[staticObstaclesOffset + newIndex] = navigationSystem.obstacles[staticObstaclesOffset + i];
                            navigationSystem.unextendedObstacles[staticObstaclesOffset + newIndex] = navigationSystem.unextendedObstacles[staticObstaclesOffset + i];
                        }
                    }

                    navigationTestsScene.randomDynamicObstacles.RemoveRange(
                        iNew,
                        navigationTestsScene.randomDynamicObstacles.Count - iNew);

                    navigationSystem.obstacles.RemoveRange(
                        staticObstaclesOffset + iNew,
                        navigationSystem.obstacles.Count - (staticObstaclesOffset + iNew));

                    navigationSystem.unextendedObstacles.RemoveRange(
                        staticObstaclesOffset + iNew,
                        navigationSystem.unextendedObstacles.Count - (staticObstaclesOffset + iNew));

                    RefreshNavMesh(navigationSystem);
                }
            }
        }

        public bool TryCreateRandomObstacle(
            Float2 min,
            Float2 max,
            Float2 minSize,
            Float2 maxSize,
            bool randomizeRotation,
            bool considerIntersection,
            NavigationSystem navigationSystem,
            out Float2 outCenter,
            out Float3Data outSize,
            out float outRotation)
        {
            outCenter = Float2.Zero();
            outSize = new Float3Data(0.0f, 0.0f, 0.0f);
            outRotation = 0.0f;

            float x = random.NextFloat(min.x, max.x);
            float y = random.NextFloat(min.y, max.y);

            float dx = random.NextFloat(minSize.x, maxSize.x);
            float dy = random.NextFloat(minSize.y, maxSize.y);

            float rotation = 0.0f;
            if (randomizeRotation)
            {
                rotation = random.NextFloat(-180.0f, 180.0f) * 0.01745329238f;
            }

            Float2 center = new Float2(x, y);
            Float3Data scale = new Float3Data(dx, 1.0f, dy);

            if (TryAddObstacle(
                    center,
                    scale,
                    0.5f,
                    -rotation,
                    false,
                    considerIntersection,
                    navigationSystem))
            {
                visibleObstacles.Add(new VisibleObstacleData
                {
                    center = center,
                    size = scale,
                    rotation = rotation
                });

                RefreshNavMesh(navigationSystem);

                outCenter = center;
                outSize = scale;
                outRotation = rotation;
                return true;
            }

            return false;
        }

        public void UpdateDynamicGates(NavigationSystem navigationSystem, float delta)
        {
            int gatesCount = dynamicGates.Count;
            if (gatesCount == 0)
            {
                return;
            }

            bool anyToggled = false;
            int obstaclesCount = navigationSystem.obstacles.Count;
            int unextendedCount = navigationSystem.unextendedObstacles.Count;
            int visibleObstaclesCount = visibleObstacles.Count;

            for (int i = 0; i < gatesCount; i++)
            {
                DynamicGateState gate = dynamicGates[i];
                if (gate.toggleInterval > 0.0f)
                {
                    gate.timePassed += delta;
                    int toggleSteps = 0;
                    int maxToggleSteps = 16;
                    while (gate.timePassed >= gate.toggleInterval && toggleSteps < maxToggleSteps)
                    {
                        gate.timePassed -= gate.toggleInterval;
                        gate.isOpen = !gate.isOpen;
                        int obsIdx = gate.obstacleIndex;
                        if (obsIdx >= 0 && obsIdx < obstaclesCount)
                        {
                            Obstacle obs = navigationSystem.obstacles[obsIdx];
                            obs.isWalkabilityEnabled = !gate.isOpen;
                            navigationSystem.obstacles[obsIdx] = obs;
                        }
                        if (obsIdx >= 0 && obsIdx < unextendedCount)
                        {
                            Obstacle unext = navigationSystem.unextendedObstacles[obsIdx];
                            unext.isWalkabilityEnabled = !gate.isOpen;
                            navigationSystem.unextendedObstacles[obsIdx] = unext;
                        }
                        if (gate.visibleMeshIndex >= 0 && gate.visibleMeshIndex < visibleObstaclesCount)
                        {
                            VisibleObstacleData vis = visibleObstacles[gate.visibleMeshIndex];
                            vis.isGate = true;
                            vis.isGateOpen = gate.isOpen;
                            visibleObstacles[gate.visibleMeshIndex] = vis;
                        }
                        anyToggled = true;
                        toggleSteps++;
                    }
                    if (toggleSteps >= maxToggleSteps)
                    {
                        gate.timePassed = 0.0f;
                    }
                    dynamicGates[i] = gate;
                }
            }

            if (anyToggled)
            {
                RefreshNavMeshWalkability(navigationSystem);
            }
        }

        public static ulong HashStreamingTileSeed(
            int worldTileX,
            int worldTileY,
            ulong baseSeed)
        {
            ulong h = baseSeed;
            h ^= ((ulong)(uint)worldTileX) * 0x9e3779b97f4a7c15UL;
            h ^= ((ulong)(uint)worldTileY) * 0xbf58476d1ce4e5b9UL;
            h = (h ^ (h >> 30)) * 0xbf58476d1ce4e5b9UL;
            h = (h ^ (h >> 27)) * 0x94d049bb133111ebUL;
            h = h ^ (h >> 31);
            return h;
        }

        public void SyncStreamingTileObstacles(NavigationSystem navigationSystem)
        {
            float tileSize = navigationTestsScene.streamingTileSize;
            int cols = navigationTestsScene.streamingTileCols;
            int rows = navigationTestsScene.streamingTileRows;
            int originTx = MathUtils.RoundToInt(navigationSystem.worldBounds.minX / tileSize);
            int originTy = MathUtils.RoundToInt(navigationSystem.worldBounds.minY / tileSize);

            navigationSystem.obstacles.Clear();
            navigationSystem.unextendedObstacles.Clear();
            visibleObstacles.Clear();

            float navMargin = 1.0f;
            float maxDim = tileSize - 2.0f * navMargin;
            float linearScale = MathUtils.Sqrt(MathUtils.Clamp(sceneScale, 0.1f, 10.0f));
            float minSize = navigationTestsScene.streamingObstacleMinSize;
            float maxSize = navigationTestsScene.streamingObstacleMaxSize;
            int targetPerTile = navigationTestsScene.streamingObstaclesPerTile;
            Float2 spawnCenter = navigationTestsScene.streamingSpawnKeepoutCenter;
            Float2 spawnHalf = navigationTestsScene.streamingSpawnKeepoutHalfSize;
            Float2 targetCenter = navigationTestsScene.streamingTargetKeepoutCenter;
            Float2 targetHalf = navigationTestsScene.streamingTargetKeepoutHalfSize;
            float keepoutMargin = 4.0f * linearScale;
            float tileObsMargin = 2.0f * linearScale;
            AABB worldBounds = navigationSystem.worldBounds;

            if (maxDim > 2.0f && targetPerTile > 0)
            {
                float clampedMin = MathUtils.Clamp(minSize, 1.0f, maxDim);
                float clampedMax = MathUtils.Clamp(maxSize, clampedMin, maxDim);
                int maxAttempts = targetPerTile * 4;

                for (int localRow = -1; localRow <= rows; localRow++)
                {
                    for (int localCol = -1; localCol <= cols; localCol++)
                    {
                        int worldTx = originTx + localCol;
                        int worldTy = originTy + localRow;
                        float tileMinX = (float)worldTx * tileSize;
                        float tileMaxX = (float)(worldTx + 1) * tileSize;
                        float tileMinY = (float)worldTy * tileSize;
                        float tileMaxY = (float)(worldTy + 1) * tileSize;

                        ManualRandom tileRandom = new ManualRandom();
                        tileRandom.SetSeed(HashStreamingTileSeed(
                            worldTx,
                            worldTy,
                            navigationTestsScene.streamingObstacleSeed));

                        List<Float2> placedCenters = new List<Float2>();
                        List<float> placedHalfW = new List<float>();
                        List<float> placedHalfH = new List<float>();
                        int placed = 0;

                        for (int attempt = 0; attempt < maxAttempts; attempt++)
                        {
                            if (placed < targetPerTile)
                            {
                                float ow = tileRandom.NextFloat(clampedMin, clampedMax);
                                float oh = tileRandom.NextFloat(clampedMin, clampedMax);
                                float halfW = ow * 0.5f;
                                float halfH = oh * 0.5f;

                                float ox = tileRandom.NextFloat(tileMinX, tileMaxX);
                                float oy = tileRandom.NextFloat(tileMinY, tileMaxY);
                                Float2 candCenter = new Float2(ox, oy);

                                bool blocked =
                                    NavigationTestsScene.DoesRectOverlapWithMargin(
                                        candCenter,
                                        halfW,
                                        halfH,
                                        spawnCenter,
                                        spawnHalf.x,
                                        spawnHalf.y,
                                        keepoutMargin) ||
                                    NavigationTestsScene.DoesRectOverlapWithMargin(
                                        candCenter,
                                        halfW,
                                        halfH,
                                        targetCenter,
                                        targetHalf.x,
                                        targetHalf.y,
                                        keepoutMargin);

                                int placedCount = placedCenters.Count;
                                for (int k = 0; k < placedCount; k++)
                                {
                                    if (!blocked && NavigationTestsScene.DoesRectOverlapWithMargin(
                                                        candCenter,
                                                        halfW,
                                                        halfH,
                                                        placedCenters[k],
                                                        placedHalfW[k],
                                                        placedHalfH[k],
                                                        tileObsMargin))
                                    {
                                        blocked = true;
                                    }
                                }

                                if (!blocked)
                                {
                                    placedCenters.Add(candCenter);
                                    placedHalfW.Add(halfW);
                                    placedHalfH.Add(halfH);
                                    placed++;

                                    float paddedHalfW = halfW + navMargin;
                                    float paddedHalfH = halfH + navMargin;
                                    bool overlapsWorldBounds =
                                        candCenter.x + paddedHalfW > worldBounds.minX &&
                                        candCenter.x - paddedHalfW < worldBounds.maxX &&
                                        candCenter.y + paddedHalfH > worldBounds.minY &&
                                        candCenter.y - paddedHalfH < worldBounds.maxY;

                                    if (overlapsWorldBounds)
                                    {
                                        Float3Data candSize = new Float3Data(ow, 4.0f, oh);
                                        if (TryAddObstacle(
                                                candCenter,
                                                candSize,
                                                navMargin,
                                                0.0f,
                                                false,
                                                false,
                                                navigationSystem))
                                        {
                                            visibleObstacles.Add(new VisibleObstacleData
                                            {
                                                center = candCenter,
                                                size = candSize,
                                                rotation = 0.0f
                                            });
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            staticObstaclesOffset = 0;
            staticObstacleMeshesOffset = 0;
            navigationSystem.SetStaticObstaclesCount(0);
        }

        public Float2 SampleDynamicSpawnPosition(
            DynamicAgentSpawnerDefinition spawnerDefinition,
            float agentRadius,
            NavMesh navMesh)
        {
            if (spawnerDefinition.useSpawnGridCells &&
                spawnerDefinition.spawnGridCols > 0 &&
                spawnerDefinition.spawnGridRows > 0)
            {
                int cols = spawnerDefinition.spawnGridCols;
                int rows = spawnerDefinition.spawnGridRows;
                float originX = spawnerDefinition.spawnBounds.minX;
                float originY = spawnerDefinition.spawnBounds.minY;
                float cellWidth = (spawnerDefinition.spawnBounds.maxX - originX) / (float)cols;
                float cellHeight = (spawnerDefinition.spawnBounds.maxY - originY) / (float)rows;
                float halfWall = spawnerDefinition.spawnCellWallHalfThickness + 1.0f;
                float safeHalfX = MathUtils.Max(0.0f, 0.5f * cellWidth - halfWall - agentRadius - 0.5f);
                float safeHalfY = MathUtils.Max(0.0f, 0.5f * cellHeight - halfWall - agentRadius - 0.5f);

                int maxAttempts = spawnerDefinition.requireWalkableSpawn ? 16 : 1;
                for (int attempt = 0; attempt < maxAttempts; attempt++)
                {
                    int c = dynamicAgentRandom.NextInt(0, cols - 1);
                    int r = dynamicAgentRandom.NextInt(0, rows - 1);
                    Float2 cellCenter = new Float2(
                        originX + ((float)c + 0.5f) * cellWidth,
                        originY + ((float)r + 0.5f) * cellHeight);
                    float jx = dynamicAgentRandom.NextFloat(-safeHalfX, safeHalfX);
                    float jy = dynamicAgentRandom.NextFloat(-safeHalfY, safeHalfY);
                    Float2 candidate = new Float2(cellCenter.x + jx, cellCenter.y + jy);
                    if (!spawnerDefinition.requireWalkableSpawn ||
                        navMesh.FindWalkableTriangleForPoint(candidate) != -1)
                    {
                        return candidate;
                    }
                    if (navMesh.FindWalkableTriangleForPoint(cellCenter) != -1)
                    {
                        return cellCenter;
                    }
                }

                return new Float2(
                    originX + ((float)(cols / 2) + 0.5f) * cellWidth,
                    originY + ((float)(rows / 2) + 0.5f) * cellHeight);
            }

            int defaultMaxAttempts = spawnerDefinition.requireWalkableSpawn ? 16 : 1;
            for (int attempt = 0; attempt < defaultMaxAttempts; attempt++)
            {
                float x = dynamicAgentRandom.NextFloat(
                    spawnerDefinition.spawnBounds.minX,
                    spawnerDefinition.spawnBounds.maxX);
                float y = dynamicAgentRandom.NextFloat(
                    spawnerDefinition.spawnBounds.minY,
                    spawnerDefinition.spawnBounds.maxY);
                Float2 candidate = new Float2(x, y);
                if (!spawnerDefinition.requireWalkableSpawn ||
                    navMesh.FindWalkableTriangleForPoint(candidate) != -1)
                {
                    return candidate;
                }
            }

            return new Float2(
                0.5f * (spawnerDefinition.spawnBounds.minX + spawnerDefinition.spawnBounds.maxX),
                0.5f * (spawnerDefinition.spawnBounds.minY + spawnerDefinition.spawnBounds.maxY));
        }

        public Float2 SampleDynamicDestination(DynamicAgentSpawnerDefinition spawnerDefinition)
        {
            float minX = spawnerDefinition.destinationBounds.minX;
            float maxX = spawnerDefinition.destinationBounds.maxX;
            float minY = spawnerDefinition.destinationBounds.minY;
            float maxY = spawnerDefinition.destinationBounds.maxY;

            if (minX == maxX && minY == maxY)
            {
                return new Float2(minX, minY);
            }

            float x = (minX == maxX) ? minX : dynamicAgentRandom.NextFloat(minX, maxX);
            float y = (minY == maxY) ? minY : dynamicAgentRandom.NextFloat(minY, maxY);
            return new Float2(x, y);
        }

        public void SpawnDynamicAgent(
            int spawnerIndex,
            int groupId,
            NavigationSystem navigationSystem)
        {
            int spawnersCount = navigationTestsScene.dynamicAgentSpawners.Count;
            if (spawnerIndex < 0 || spawnerIndex >= spawnersCount)
            {
                return;
            }

            DynamicAgentSpawnerDefinition spawnerDefinition = navigationTestsScene.dynamicAgentSpawners[spawnerIndex];
            int navAgentType = spawnerDefinition.agentType;
            float agentRadius = navigationSystem.agentTypes[navAgentType].radius;

            Float2 spawnPos = SampleDynamicSpawnPosition(spawnerDefinition, agentRadius, navigationSystem.navMesh);
            Float2 destination = SampleDynamicDestination(spawnerDefinition);
            int agentInstanceIndex = numberOfAgents;

            CreateAgent(
                spawnPos,
                spawnerDefinition.color,
                navAgentType,
                spawnerDefinition.speed,
                groupId,
                navigationSystem);

            navigationSystem.SetDestination(agentInstanceIndex, destination);
            DynamicAgentState state = dynamicAgentStates[agentInstanceIndex];
            state.spawnerIndex = spawnerIndex;
            dynamicAgentStates[agentInstanceIndex] = state;
        }

        public void CreateAllDynamicAgents(
            int dynamicGroupBase,
            NavigationSystem navigationSystem)
        {
            dynamicAgentPendingRespawns.Clear();

            int spawnersCount = navigationTestsScene.dynamicAgentSpawners.Count;
            for (int s = 0; s < spawnersCount; s++)
            {
                dynamicAgentRandom.SetSeed(navigationTestsScene.dynamicAgentSpawners[s].seed);
                int count = navigationTestsScene.dynamicAgentSpawners[s].numberToSpawn;
                for (int i = 0; i < count; i++)
                {
                    SpawnDynamicAgent(s, dynamicGroupBase + s, navigationSystem);
                }
            }
        }

        public void RemoveAgentsByMask(
            List<int> newIndices,
            int newCount,
            NavigationSystem navigationSystem)
        {
            hadAgentRemovals = true;
            CollectionsUtils.CopyFrom(lastAgentRemovalsNewIndices, newIndices);

            int oldCount = newIndices.Count;
            for (int i = 0; i < oldCount; i++)
            {
                int newIndex = newIndices[i];
                if (newIndex != -1)
                {
                    navigationSystem.agents[newIndex] = navigationSystem.agents[i];
                    navigationSystem.agentPositions[newIndex] = navigationSystem.agentPositions[i];
                    agentColors[newIndex] = agentColors[i];
                    agentGroupIds[newIndex] = agentGroupIds[i];
                    dynamicAgentStates[newIndex] = dynamicAgentStates[i];
                }
            }

            navigationSystem.agents.RemoveRange(newCount, navigationSystem.agents.Count - newCount);
            navigationSystem.agentPositions.RemoveRange(newCount, navigationSystem.agentPositions.Count - newCount);
            agentColors.RemoveRange(newCount, agentColors.Count - newCount);
            agentGroupIds.RemoveRange(newCount, agentGroupIds.Count - newCount);
            dynamicAgentStates.RemoveRange(newCount, dynamicAgentStates.Count - newCount);

            navigationSystem.OnAgentsRemoved(newIndices);
            numberOfAgents = newCount;
        }

        public void UpdateDynamicAgents(NavigationSystem navigationSystem, float delta)
        {
            int spawnersCount = navigationTestsScene.dynamicAgentSpawners.Count;
            if (spawnersCount == 0)
            {
                return;
            }

            int dynamicGroupBase =
                navigationTestsScene.manualAgentRectangularSpawners.Count +
                navigationTestsScene.manualAgentCircularSpawners.Count;

            // Phase 1: Tick pending respawns and top up any deficit below target count
            int pendingCount = dynamicAgentPendingRespawns.Count;
            if (pendingCount > 0)
            {
                int writeIndex = 0;
                for (int i = 0; i < pendingCount; i++)
                {
                    DynamicAgentPendingRespawn pending = dynamicAgentPendingRespawns[i];
                    pending.delayRemaining -= delta;
                    if (pending.delayRemaining <= 0.0f)
                    {
                        int spawnerIdx = pending.spawnerIndex;
                        SpawnDynamicAgent(
                            spawnerIdx,
                            dynamicGroupBase + spawnerIdx,
                            navigationSystem);
                    }
                    else
                    {
                        dynamicAgentPendingRespawns[writeIndex] = pending;
                        writeIndex++;
                    }
                }
                if (writeIndex < pendingCount)
                {
                    dynamicAgentPendingRespawns.RemoveRange(
                        writeIndex,
                        pendingCount - writeIndex);
                }
            }

            List<int> activeCountsBySpawner = new List<int>();
            activeCountsBySpawner.Resize(spawnersCount);
            for (int s = 0; s < spawnersCount; s++)
            {
                activeCountsBySpawner[s] = 0;
            }

            int liveStatesCount = dynamicAgentStates.Count;
            for (int i = 0; i < liveStatesCount; i++)
            {
                int spawnerIdx = dynamicAgentStates[i].spawnerIndex;
                if (spawnerIdx >= 0 && spawnerIdx < spawnersCount)
                {
                    activeCountsBySpawner[spawnerIdx]++;
                }
            }

            int remainingPendingCount = dynamicAgentPendingRespawns.Count;
            for (int i = 0; i < remainingPendingCount; i++)
            {
                int spawnerIdx = dynamicAgentPendingRespawns[i].spawnerIndex;
                if (spawnerIdx >= 0 && spawnerIdx < spawnersCount)
                {
                    activeCountsBySpawner[spawnerIdx]++;
                }
            }

            for (int s = 0; s < spawnersCount; s++)
            {
                int deficit = navigationTestsScene.dynamicAgentSpawners[s].numberToSpawn - activeCountsBySpawner[s];
                for (int i = 0; i < deficit; i++)
                {
                    SpawnDynamicAgent(
                        s,
                        dynamicGroupBase + s,
                        navigationSystem);
                }
            }

            // Phase 2: Evaluate removals for dynamic agents
            int agentsCount = numberOfAgents;
            int iNew = 0;
            bool removalsNeeded = false;

            List<int> newIndices = new List<int>();
            newIndices.Resize(agentsCount);

            for (int i = 0; i < agentsCount; i++)
            {
                DynamicAgentState state = dynamicAgentStates[i];
                int spawnerIdx = state.spawnerIndex;
                if (spawnerIdx < 0 || spawnerIdx >= spawnersCount)
                {
                    newIndices[i] = iNew;
                    iNew++;
                }
                else
                {
                    DynamicAgentSpawnerDefinition spawnerDefinition = navigationTestsScene.dynamicAgentSpawners[spawnerIdx];
                    Float2 pos = navigationSystem.agentPositions[i];
                    bool inRemovalZone = !spawnerDefinition.useRemovalZone ||
                        (pos.x >= spawnerDefinition.removalZoneBounds.minX &&
                         pos.x <= spawnerDefinition.removalZoneBounds.maxX &&
                         pos.y >= spawnerDefinition.removalZoneBounds.minY &&
                         pos.y <= spawnerDefinition.removalZoneBounds.maxY);

                    float arrivalDistance = spawnerDefinition.removalArrivalDistance;
                    bool hasReachedDestination = !navigationSystem.HasPath(i);
                    if (!hasReachedDestination && arrivalDistance > 0.0f)
                    {
                        float distSqr = (navigationSystem.agents[i].destination - pos).LengthSquared();
                        if (distSqr <= arrivalDistance * arrivalDistance)
                        {
                            hasReachedDestination = true;
                        }
                    }

                    if (!inRemovalZone)
                    {
                        state.hasArrived = false;
                        state.waitTimeRemaining = 0.0f;
                        dynamicAgentStates[i] = state;
                        int typeIdx = navigationSystem.agents[i].agentTypeIndex;
                        int agentTypesCount = navigationSystem.agentTypes.Count;
                        bool isStatic = (typeIdx < 0 || typeIdx >= agentTypesCount || navigationSystem.agentTypes[typeIdx].isStatic);
                        if (!isStatic && !navigationSystem.HasPath(i))
                        {
                            Float2 targetDest = navigationSystem.agents[i].destination;
                            bool destInBounds =
                                targetDest.x >= spawnerDefinition.destinationBounds.minX &&
                                targetDest.x <= spawnerDefinition.destinationBounds.maxX &&
                                targetDest.y >= spawnerDefinition.destinationBounds.minY &&
                                targetDest.y <= spawnerDefinition.destinationBounds.maxY;
                            if (!destInBounds)
                            {
                                targetDest = SampleDynamicDestination(spawnerDefinition);
                            }
                            navigationSystem.SetDestination(i, targetDest);
                        }
                        newIndices[i] = iNew;
                        iNew++;
                    }
                    else if (spawnerDefinition.removeProbability > 0.0f)
                    {
                        if (hasReachedDestination && dynamicAgentRandom.NextFloat() < spawnerDefinition.removeProbability)
                        {
                            float delayRemaining = (spawnerDefinition.respawnDelayMaxSeconds > spawnerDefinition.respawnDelayMinSeconds)
                                ? dynamicAgentRandom.NextFloat(
                                    spawnerDefinition.respawnDelayMinSeconds,
                                    spawnerDefinition.respawnDelayMaxSeconds)
                                : spawnerDefinition.respawnDelayMinSeconds;
                            newIndices[i] = -1;
                            removalsNeeded = true;
                            dynamicAgentPendingRespawns.Add(new DynamicAgentPendingRespawn
                            {
                                spawnerIndex = spawnerIdx,
                                delayRemaining = delayRemaining
                            });
                        }
                        else
                        {
                            newIndices[i] = iNew;
                            iNew++;
                        }
                    }
                    else
                    {
                        if (!state.hasArrived)
                        {
                            if (hasReachedDestination)
                            {
                                state.hasArrived = true;
                                state.waitTimeRemaining = (spawnerDefinition.waitMaxSeconds > spawnerDefinition.waitMinSeconds)
                                    ? dynamicAgentRandom.NextFloat(
                                        spawnerDefinition.waitMinSeconds,
                                        spawnerDefinition.waitMaxSeconds)
                                    : spawnerDefinition.waitMinSeconds;
                                dynamicAgentStates[i] = state;
                            }
                            newIndices[i] = iNew;
                            iNew++;
                        }
                        else
                        {
                            state.waitTimeRemaining -= delta;
                            dynamicAgentStates[i] = state;
                            if (state.waitTimeRemaining <= 0.0f)
                            {
                                float delayRemaining = (spawnerDefinition.respawnDelayMaxSeconds > spawnerDefinition.respawnDelayMinSeconds)
                                    ? dynamicAgentRandom.NextFloat(
                                        spawnerDefinition.respawnDelayMinSeconds,
                                        spawnerDefinition.respawnDelayMaxSeconds)
                                    : spawnerDefinition.respawnDelayMinSeconds;
                                newIndices[i] = -1;
                                removalsNeeded = true;
                                dynamicAgentPendingRespawns.Add(new DynamicAgentPendingRespawn
                                {
                                    spawnerIndex = spawnerIdx,
                                    delayRemaining = delayRemaining
                                });
                            }
                            else
                            {
                                newIndices[i] = iNew;
                                iNew++;
                            }
                        }
                    }
                }
            }

            // Phase 3: Compact removed agents
            if (removalsNeeded)
            {
                RemoveAgentsByMask(newIndices, iNew, navigationSystem);
            }
        }

        public void ApplyInitialScene(NavigationSystem navigationSystem)
        {
            runNavigationTests = true;
            sceneScale = 1.0f;
            currentSceneIndex = NavigationTestsSceneIndices.BLOCKED_DESTINATION;
            CreateAll(navigationSystem);
            sceneJustLoaded = true;
        }

        public void CreateAll(NavigationSystem navigationSystem)
        {
            dynamicGates.Clear();
            dynamicAgentStates.Clear();
            dynamicAgentPendingRespawns.Clear();
            navigationTestsScene.CreateSceneProperties(currentSceneIndex);
            RecordGroupBaseCounts();
            navigationTestsScene.ApplySceneScale(sceneScale);
            if (navigationTestsScene.streamingEnabled)
            {
                streamingCameraCenter = navigationTestsScene.streamingInitialCenter;
                navigationSystem.ConfigureStreamingTileGrid(
                    navigationTestsScene.streamingTileSize,
                    navigationTestsScene.streamingTileCols,
                    navigationTestsScene.streamingTileRows,
                    streamingCameraCenter);
                navigationTestsScene.hasManualWorldBounds = true;
                navigationTestsScene.manualWorldBounds = navigationSystem.worldBounds;
            }
            else
            {
                navigationSystem.DisableStreamingTileGrid();
            }
            CreateVisibleObstacles();
            CreateNavMeshObstacles(navigationSystem);
            if (navigationTestsScene.streamingEnabled)
            {
                SyncStreamingTileObstacles(navigationSystem);
            }
            CreateRandomObstacles(navigationSystem);
            if (!navigationTestsScene.streamingEnabled)
            {
                staticObstaclesOffset = navigationSystem.obstacles.Count;
                staticObstacleMeshesOffset = visibleObstacles.Count;
                navigationSystem.SetStaticObstaclesCount(staticObstaclesOffset);
            }
            RefreshNavMesh(navigationSystem);
            CreateAllAgents(navigationSystem);
        }

        public void CreateVisibleObstacles()
        {
            visibleObstacles.Clear();

            int manualObstacleSpawnersCount = navigationTestsScene.manualObstacleSpawners.Count;
            for (int i = 0; i < manualObstacleSpawnersCount; i++)
            {
                if (!navigationTestsScene.manualObstacleSpawners[i].isWalkable)
                {
                    visibleObstacles.Add(new VisibleObstacleData
                    {
                        center = navigationTestsScene.manualObstacleSpawners[i].center,
                        size = navigationTestsScene.manualObstacleSpawners[i].size,
                        rotation = 0.0f
                    });
                }
            }

            int chainedObstacleSpawnersCount = navigationTestsScene.chainedObstacleSpawners.Count;
            for (int i = 0; i < chainedObstacleSpawnersCount; i++)
            {
                float obstacleSize = navigationTestsScene.chainedObstacleSpawners[i].obstacleSize;
                float margin = 0.1f * obstacleSize;
                float obstacleSeparation = obstacleSize - margin;
                Float3Data scale = new Float3Data(obstacleSize, obstacleSize, obstacleSize);

                Float2 chainDirection = navigationTestsScene.chainedObstacleSpawners[i].chainDirection.Normalized();

                int chainedCount = navigationTestsScene.chainedObstacleSpawners[i].numberToSpawn;
                for (int j = 0; j < chainedCount; j++)
                {
                    Float2 center = navigationTestsScene.chainedObstacleSpawners[i].start +
                                    chainDirection * j * obstacleSeparation;

                    visibleObstacles.Add(new VisibleObstacleData
                    {
                        center = center,
                        size = scale,
                        rotation = 0.0f
                    });
                }
            }

            int dynamicGateSpawnersCount = navigationTestsScene.dynamicGateSpawners.Count;
            for (int i = 0; i < dynamicGateSpawnersCount; i++)
            {
                DynamicGateSpawner spawner = navigationTestsScene.dynamicGateSpawners[i];
                int meshIdx = visibleObstacles.Count;
                visibleObstacles.Add(new VisibleObstacleData
                {
                    center = spawner.center,
                    size = spawner.size,
                    rotation = 0.0f,
                    isGate = true,
                    isGateOpen = spawner.startsOpen
                });
                dynamicGates.Add(new DynamicGateState
                {
                    obstacleIndex = -1,
                    visibleMeshIndex = meshIdx,
                    center = spawner.center,
                    size = spawner.size,
                    toggleInterval = spawner.toggleInterval,
                    timePassed = spawner.phaseOffset,
                    isOpen = spawner.startsOpen
                });
            }
        }

        public void CreateNavMeshObstacles(NavigationSystem navigationSystem)
        {
            float epsilon = 0.001f;

            navigationSystem.worldBounds = new AABB
            {
                minX = -50.0f,
                maxX = 50.0f,
                minY = -50.0f,
                maxY = 50.0f
            };

            navigationSystem.paddedWorldBounds = new AABB
            {
                minX = -50.0f + epsilon,
                maxX = 50.0f - epsilon,
                minY = -50.0f + epsilon,
                maxY = 50.0f - epsilon
            };

            navigationSystem.obstacles.Clear();
            navigationSystem.unextendedObstacles.Clear();

            if (navigationTestsScene.hasManualWorldBounds)
            {
                navigationSystem.worldBounds = navigationTestsScene.manualWorldBounds;

                navigationSystem.paddedWorldBounds = new AABB
                {
                    minX = navigationTestsScene.manualWorldBounds.minX + epsilon,
                    maxX = navigationTestsScene.manualWorldBounds.maxX - epsilon,
                    minY = navigationTestsScene.manualWorldBounds.minY + epsilon,
                    maxY = navigationTestsScene.manualWorldBounds.maxY - epsilon
                };
            }

            int manualObstacleSpawnersCount = navigationTestsScene.manualObstacleSpawners.Count;

            for (int i = 0; i < manualObstacleSpawnersCount; i++)
            {
                TryAddObstacle(
                    navigationTestsScene.manualObstacleSpawners[i].center,
                    navigationTestsScene.manualObstacleSpawners[i].size,
                    1.0f,
                    0.0f,
                    navigationTestsScene.manualObstacleSpawners[i].isWalkable,
                    false,
                    navigationSystem);
            }

            int manualObstaclesCount = navigationTestsScene.manualObstacles.Count;

            for (int i = 0; i < manualObstaclesCount; i++)
            {
                AddObstacle(
                    navigationTestsScene.manualObstacles[i],
                    navigationTestsScene.manualObstacles[i],
                    navigationSystem);
            }

            int chainedObstacleSpawnersCount = navigationTestsScene.chainedObstacleSpawners.Count;

            for (int i = 0; i < chainedObstacleSpawnersCount; i++)
            {
                float obstacleSize = navigationTestsScene.chainedObstacleSpawners[i].obstacleSize;
                float margin = 0.1f * obstacleSize;
                float obstacleSeparation = obstacleSize - margin;
                Float3Data scale = new Float3Data(obstacleSize, obstacleSize, obstacleSize);

                Float2 chainDirection = navigationTestsScene.chainedObstacleSpawners[i].chainDirection.Normalized();

                int chainedCount = navigationTestsScene.chainedObstacleSpawners[i].numberToSpawn;
                for (int j = 0; j < chainedCount; j++)
                {
                    Float2 center = navigationTestsScene.chainedObstacleSpawners[i].start +
                                    chainDirection * j * obstacleSeparation;

                    TryAddObstacle(
                        center,
                        scale,
                        margin,
                        0.0f,
                        false,
                        false,
                        navigationSystem);
                }
            }

            int dynamicGateSpawnersCount = navigationTestsScene.dynamicGateSpawners.Count;
            int dynamicGatesCount = dynamicGates.Count;
            for (int i = 0; i < dynamicGateSpawnersCount; i++)
            {
                DynamicGateSpawner spawner = navigationTestsScene.dynamicGateSpawners[i];
                if (TryAddObstacle(
                        spawner.center,
                        spawner.size,
                        1.0f,
                        0.0f,
                        false,
                        false,
                        navigationSystem))
                {
                    int obsIdx = navigationSystem.obstacles.Count - 1;
                    Obstacle obs = navigationSystem.obstacles[obsIdx];
                    obs.isDynamicWalkability = true;
                    obs.isWalkabilityEnabled = !spawner.startsOpen;
                    navigationSystem.obstacles[obsIdx] = obs;

                    Obstacle unext = navigationSystem.unextendedObstacles[obsIdx];
                    unext.isDynamicWalkability = true;
                    unext.isWalkabilityEnabled = !spawner.startsOpen;
                    navigationSystem.unextendedObstacles[obsIdx] = unext;

                    if (i < dynamicGatesCount)
                    {
                        DynamicGateState gate = dynamicGates[i];
                        gate.obstacleIndex = obsIdx;
                        dynamicGates[i] = gate;
                    }
                }
            }
        }

        public void CreateRandomObstacles(NavigationSystem navigationSystem)
        {
            int randomObstacleSpawnersCount = navigationTestsScene.randomObstacleSpawners.Count;
            for (int i = 0; i < randomObstacleSpawnersCount; i++)
            {
                random.SetSeed((ulong)navigationTestsScene.randomObstacleSpawners[i].seed);

                int spawnerNumberToSpawn = navigationTestsScene.randomObstacleSpawners[i].numberToSpawn;
                for (int j = 0; j < spawnerNumberToSpawn; j++)
                {
                    Float2 obsCenter;
                    Float3Data obsSize;
                    float obsRotation;
                    TryCreateRandomObstacle(
                        navigationTestsScene.randomObstacleSpawners[i].min,
                        navigationTestsScene.randomObstacleSpawners[i].max,
                        navigationTestsScene.randomObstacleSpawners[i].minSize,
                        navigationTestsScene.randomObstacleSpawners[i].maxSize,
                        navigationTestsScene.randomObstacleSpawners[i].randomizeRotation,
                        false,
                        navigationSystem,
                        out obsCenter,
                        out obsSize,
                        out obsRotation);
                }
            }
        }

        public bool TryAddObstacle(
            Float2 center,
            Float3Data size,
            float margin,
            float rotation,
            bool isWalkable,
            bool considerIntersection,
            NavigationSystem navigationSystem)
        {
            List<Float2> corners = new List<Float2>();

            Float2 offsetBeforeRotation = new Float2(0.0f, 0.0f);
            Float2 offsetAfterRotation = center;

            ObstacleUtils.RectangleWithOffsetAndRotation(
                size.x * 0.5f + margin,
                size.z * 0.5f + margin,
                offsetBeforeRotation,
                offsetAfterRotation,
                rotation,
                corners);

            float maxAbsBound = MathUtils.Max(
                MathUtils.Max(MathUtils.Abs(navigationSystem.worldBounds.minX), MathUtils.Abs(navigationSystem.worldBounds.maxX)),
                MathUtils.Max(MathUtils.Abs(navigationSystem.worldBounds.minY), MathUtils.Abs(navigationSystem.worldBounds.maxY)));
            float clipLineLength = 2.0f * MathUtils.Max(100.0f, maxAbsBound);

            bool clipToWorldBounds =
                !navigationTestsScene.streamingEnabled ||
                navigationSystem.navMesh.builderMode == NavMeshBuilderMode.LEGACY;
            Obstacle obstacle = clipToWorldBounds
                ? ObstacleUtils.Create(
                    corners,
                    navigationSystem.worldBounds,
                    clipLineLength,
                    isWalkable)
                : ObstacleUtils.Create(corners, isWalkable);

            if (obstacle.obstacleCorners.Count < 3)
            {
                return false;
            }

            if (considerIntersection && navigationSystem.obstacles.Count > 0)
            {
                ObstaclesKdTree obstaclesKdTree = new ObstaclesKdTree();
                obstaclesKdTree.Build(navigationSystem.obstacles);

                if (obstaclesKdTree.Intersects(obstacle, navigationSystem.obstacles))
                {
                    return false;
                }
            }

            navigationSystem.obstacles.Add(obstacle);
            navigationSystem.unextendedObstacles.Add(obstacle);

            return true;
        }

        public void AddObstacle(
            Obstacle obstacle,
            Obstacle unextendedObstacle,
            NavigationSystem navigationSystem)
        {
            navigationSystem.obstacles.Add(obstacle);
            navigationSystem.unextendedObstacles.Add(unextendedObstacle);
        }

        public void RefreshNavMesh(NavigationSystem navigationSystem)
        {
            navigationSystem.CreateNavMesh(navigationSystem.obstacles, navigationSystem.paddedWorldBounds, "navigation_tests_system");
            if (navigationSystem.navMesh.lastBuildChanged)
            {
                navigationSystem.pathfinding.CreateNodes(navigationSystem.navMesh);
            }
        }

        public void RefreshNavMeshWalkability(NavigationSystem navigationSystem)
        {
            navigationSystem.UpdateNavMeshWalkability(navigationSystem.obstacles, "dynamic_gate_toggle");
            if (navigationSystem.navMesh.lastBuildChanged)
            {
                navigationSystem.pathfinding.CreateNodes(navigationSystem.navMesh);
            }
        }

        public void SetObstaclesVisible(bool visible)
        {
            isObstaclesVisible = visible;
        }

        public void RecordGroupBaseCounts()
        {
            groupBaseCounts.Clear();

            int rectCount = navigationTestsScene.manualAgentRectangularSpawners.Count;
            for (int i = 0; i < rectCount; i++)
            {
                groupBaseCounts.Add(navigationTestsScene.manualAgentRectangularSpawners[i].numberToSpawn);
            }

            int circleCount = navigationTestsScene.manualAgentCircularSpawners.Count;
            for (int i = 0; i < circleCount; i++)
            {
                groupBaseCounts.Add(navigationTestsScene.manualAgentCircularSpawners[i].numberToSpawn);
            }

            int dynamicSpawnersCount = navigationTestsScene.dynamicAgentSpawners.Count;
            for (int i = 0; i < dynamicSpawnersCount; i++)
            {
                groupBaseCounts.Add(navigationTestsScene.dynamicAgentSpawners[i].numberToSpawn);
            }
        }

        public void CreateAllAgents(NavigationSystem navigationSystem)
        {
            numberOfAgents = 0;
            agentColors.Clear();
            agentGroupIds.Clear();
            dynamicAgentStates.Clear();

            int manualAgentSpawnersCount = navigationTestsScene.manualAgentSpawners.Count;
            for (int i = 0; i < manualAgentSpawnersCount; i++)
            {
                int agentType = navigationTestsScene.manualAgentSpawners[i].agentType;
                int agentInstanceIndex = numberOfAgents;
                CreateAgent(
                    navigationTestsScene.manualAgentSpawners[i].position,
                    navigationTestsScene.manualAgentSpawners[i].color,
                    agentType,
                    navigationSystem.agentTypes[agentType].speed,
                    -1,
                    navigationSystem);

                if (!navigationSystem.agentTypes[agentType].isStatic)
                {
                    navigationSystem.SetDestinationInstant(
                        agentInstanceIndex,
                        navigationTestsScene.manualAgentSpawners[i].destination);
                }
            }

            int nextGroupId = 0;
            int manualAgentRectangularSpawnersCount = navigationTestsScene.manualAgentRectangularSpawners.Count;
            for (int i = 0; i < manualAgentRectangularSpawnersCount; i++)
            {
                random.SetSeed((ulong)navigationTestsScene.manualAgentRectangularSpawners[i].seed);
                CreateRectangularSpawnerAgents(
                    navigationTestsScene.manualAgentRectangularSpawners[i],
                    navigationSystem,
                    navigationTestsScene.manualAgentRectangularSpawners[i].numberToSpawn,
                    nextGroupId);
                nextGroupId++;
            }

            int manualAgentCircularSpawnersCount = navigationTestsScene.manualAgentCircularSpawners.Count;
            for (int i = 0; i < manualAgentCircularSpawnersCount; i++)
            {
                random.SetSeed((ulong)navigationTestsScene.manualAgentCircularSpawners[i].seed);
                CreateCircularSpawnerAgents(
                    navigationTestsScene.manualAgentCircularSpawners[i],
                    navigationSystem,
                    nextGroupId);
                nextGroupId++;
            }

            CreateAllDynamicAgents(nextGroupId, navigationSystem);
        }

        public void CreateRectangularSpawnerAgents(
            ManualAgentRectangularSpawner spawner,
            NavigationSystem navigationSystem,
            int numberToSpawn,
            int groupId)
        {
            for (int i = 0; i < numberToSpawn; i++)
            {
                float x = random.NextFloat(
                    spawner.center.x - 0.5f * spawner.size.x,
                    spawner.center.x + 0.5f * spawner.size.x);
                float y = random.NextFloat(
                    spawner.center.y - 0.5f * spawner.size.y,
                    spawner.center.y + 0.5f * spawner.size.y);

                Float2 position = new Float2(x, y);
                int agentInstanceIndex = numberOfAgents;

                CreateAgent(
                    position,
                    spawner.color,
                    spawner.agentType,
                    5.0f,
                    groupId,
                    navigationSystem);

                navigationSystem.SetDestination(agentInstanceIndex, spawner.destination);
            }
        }

        public void CreateCircularSpawnerAgents(
            ManualAgentCircularSpawner spawner,
            NavigationSystem navigationSystem,
            int groupId)
        {
            for (int i = 0; i < spawner.numberToSpawn; i++)
            {
                Float2 position = VectorUtils.RandomInsideUnitCircle(random) * spawner.radius + spawner.center;
                int agentInstanceIndex = numberOfAgents;

                CreateAgent(
                    position,
                    spawner.color,
                    spawner.agentType,
                    5.0f,
                    groupId,
                    navigationSystem);

                if (spawner.setDestinationOppositeInCircle)
                {
                    Float2 destination = -position;
                    navigationSystem.SetDestination(agentInstanceIndex, destination);
                }
            }
        }

        public void CreateAgent(
            Float2 position,
            Float3Data color,
            int agentType,
            float speed,
            int groupId,
            NavigationSystem navigationSystem)
        {
            navigationSystem.AddAgent(position, agentType, -1, speed);
            agentColors.Add(color);
            agentGroupIds.Add(groupId);
            dynamicAgentStates.Add(new DynamicAgentState
            {
                spawnerIndex = -1,
                hasArrived = false,
                waitTimeRemaining = 0.0f
            });
            numberOfAgents++;
        }

        public static Float2 ClampPointToBounds(Float2 point, AABB bounds, float margin)
        {
            float minX = bounds.minX + margin;
            float maxX = bounds.maxX - margin;
            float minY = bounds.minY + margin;
            float maxY = bounds.maxY - margin;
            if (minX > maxX)
            {
                minX = 0.5f * (bounds.minX + bounds.maxX);
                maxX = minX;
            }
            if (minY > maxY)
            {
                minY = 0.5f * (bounds.minY + bounds.maxY);
                maxY = minY;
            }
            return new Float2(
                MathUtils.Clamp(point.x, minX, maxX),
                MathUtils.Clamp(point.y, minY, maxY));
        }

        public static Float2 PickWalkableOffsetPosition(
            Float2 basePos,
            Float2 offset,
            bool parentWalkable,
            AABB bounds,
            float margin,
            NavMesh navMesh)
        {
            if (!parentWalkable)
            {
                return ClampPointToBounds(basePos + offset, bounds, margin);
            }

            Float2 candidate = ClampPointToBounds(basePos + offset, bounds, margin);
            if (navMesh.FindWalkableTriangleForPoint(candidate) != -1)
            {
                return candidate;
            }

            candidate = ClampPointToBounds(basePos + offset * 0.5f, bounds, margin);
            if (navMesh.FindWalkableTriangleForPoint(candidate) != -1)
            {
                return candidate;
            }

            candidate = ClampPointToBounds(basePos - offset * 0.5f, bounds, margin);
            if (navMesh.FindWalkableTriangleForPoint(candidate) != -1)
            {
                return candidate;
            }

            return basePos;
        }

        public void RescaleCurrentScene(
            float newScale,
            NavigationSystem navigationSystem,
            List<int> selectedAgents)
        {
            float clampedNewScale = MathUtils.Clamp(newScale, 0.1f, 10.0f);
            if (!runNavigationTests || currentSceneIndex == -1)
            {
                sceneScale = clampedNewScale;
                return;
            }

            float oldScale = MathUtils.Clamp(sceneScale, 0.1f, 10.0f);
            if (MathUtils.Abs(clampedNewScale - oldScale) <= 0.0001f)
            {
                return;
            }

            float linearRatio = MathUtils.Sqrt(clampedNewScale) / MathUtils.Sqrt(oldScale);

            // Snapshot live state
            List<Agent> oldAgents = new List<Agent>(navigationSystem.agents);
            List<Float2> oldPositions = new List<Float2>(navigationSystem.agentPositions);
            List<Float3Data> oldColors = new List<Float3Data>(agentColors);
            List<int> oldGroupIds = new List<int>(agentGroupIds);
            List<DynamicAgentState> oldDynamicAgentStates = new List<DynamicAgentState>(dynamicAgentStates);
            List<DynamicAgentSpawnerDefinition> oldDynamicSpawners = new List<DynamicAgentSpawnerDefinition>(navigationTestsScene.dynamicAgentSpawners);
            int oldDynamicStatesCount = oldDynamicAgentStates.Count;
            int oldDynamicSpawnersCount = oldDynamicSpawners.Count;
            int oldAgentsCount = oldAgents.Count;

            List<bool> oldSelected = new List<bool>();
            oldSelected.Resize(oldAgentsCount);
            for (int i = 0; i < oldAgentsCount; i++)
            {
                oldSelected[i] = false;
            }
            int selectedCount = selectedAgents.Count;
            for (int i = 0; i < selectedCount; i++)
            {
                int idx = selectedAgents[i];
                if (idx >= 0 && idx < oldAgentsCount)
                {
                    oldSelected[idx] = true;
                }
            }

            List<DynamicGateState> savedGates = new List<DynamicGateState>(dynamicGates);

            List<RandomDynamicObstacleData> savedDynamicObstacles = new List<RandomDynamicObstacleData>(navigationTestsScene.randomDynamicObstacles);
            int savedDynamicObstaclesCount = savedDynamicObstacles.Count;
            for (int i = 0; i < savedDynamicObstaclesCount; i++)
            {
                RandomDynamicObstacleData obsData = savedDynamicObstacles[i];
                obsData.center = obsData.center * linearRatio;
                obsData.size.x *= linearRatio;
                obsData.size.z *= linearRatio;
                savedDynamicObstacles[i] = obsData;
            }

            int oldObsSpawnersCount = navigationTestsScene.randomDynamicObstacleSpawners.Count;
            List<float> savedObstacleTimers = new List<float>();
            savedObstacleTimers.Resize(oldObsSpawnersCount);
            for (int i = 0; i < oldObsSpawnersCount; i++)
            {
                savedObstacleTimers[i] = navigationTestsScene.randomDynamicObstacleSpawners[i].creationTimePassed;
            }

            Float2 savedStreamingCenter = streamingCameraCenter * linearRatio;
            List<int> savedGroupBaseCounts = new List<int>(groupBaseCounts);

            // Rebuild scaled world & obstacles cleanly from base scene properties
            sceneScale = clampedNewScale;
            navigationSystem.Reset();
            dynamicGates.Clear();
            dynamicAgentStates.Clear();
            dynamicAgentPendingRespawns.Clear();
            visibleObstacles.Clear();
            navigationTestsScene.Reset();
            navigationTestsScene.CreateSceneProperties(currentSceneIndex);
            CollectionsUtils.CopyFrom(groupBaseCounts, savedGroupBaseCounts);
            if (groupBaseCounts.Count == 0)
            {
                RecordGroupBaseCounts();
            }
            navigationTestsScene.ApplySceneScale(sceneScale);

            int newObsSpawnersCount = navigationTestsScene.randomDynamicObstacleSpawners.Count;
            for (int i = 0; i < newObsSpawnersCount; i++)
            {
                if (i < oldObsSpawnersCount)
                {
                    RandomDynamicObstaclesSpawnerData obsSpawner = navigationTestsScene.randomDynamicObstacleSpawners[i];
                    obsSpawner.creationTimePassed = savedObstacleTimers[i];
                    navigationTestsScene.randomDynamicObstacleSpawners[i] = obsSpawner;
                }
            }

            if (navigationTestsScene.streamingEnabled)
            {
                streamingCameraCenter = savedStreamingCenter;
                navigationSystem.ConfigureStreamingTileGrid(
                    navigationTestsScene.streamingTileSize,
                    navigationTestsScene.streamingTileCols,
                    navigationTestsScene.streamingTileRows,
                    streamingCameraCenter);
                navigationTestsScene.hasManualWorldBounds = true;
                navigationTestsScene.manualWorldBounds = navigationSystem.worldBounds;
            }
            else
            {
                navigationSystem.DisableStreamingTileGrid();
            }

            CreateVisibleObstacles();
            CreateNavMeshObstacles(navigationSystem);
            if (navigationTestsScene.streamingEnabled)
            {
                SyncStreamingTileObstacles(navigationSystem);
            }

            int newGatesCount = dynamicGates.Count;
            int savedGatesCount = savedGates.Count;
            int obstaclesCount = navigationSystem.obstacles.Count;
            int unextendedCount = navigationSystem.unextendedObstacles.Count;
            int visibleObstaclesCount = visibleObstacles.Count;
            for (int i = 0; i < newGatesCount; i++)
            {
                if (i < savedGatesCount)
                {
                    DynamicGateState gate = dynamicGates[i];
                    gate.isOpen = savedGates[i].isOpen;
                    gate.timePassed = savedGates[i].timePassed;
                    int obsIdx = gate.obstacleIndex;
                    if (obsIdx >= 0 && obsIdx < obstaclesCount)
                    {
                        Obstacle obs = navigationSystem.obstacles[obsIdx];
                        obs.isWalkabilityEnabled = !gate.isOpen;
                        navigationSystem.obstacles[obsIdx] = obs;
                    }
                    if (obsIdx >= 0 && obsIdx < unextendedCount)
                    {
                        Obstacle unext = navigationSystem.unextendedObstacles[obsIdx];
                        unext.isWalkabilityEnabled = !gate.isOpen;
                        navigationSystem.unextendedObstacles[obsIdx] = unext;
                    }
                    if (gate.visibleMeshIndex >= 0 && gate.visibleMeshIndex < visibleObstaclesCount)
                    {
                        VisibleObstacleData vis = visibleObstacles[gate.visibleMeshIndex];
                        vis.isGate = true;
                        vis.isGateOpen = gate.isOpen;
                        visibleObstacles[gate.visibleMeshIndex] = vis;
                    }
                    dynamicGates[i] = gate;
                }
            }

            CreateRandomObstacles(navigationSystem);
            if (!navigationTestsScene.streamingEnabled)
            {
                staticObstaclesOffset = navigationSystem.obstacles.Count;
                staticObstacleMeshesOffset = visibleObstacles.Count;
                navigationSystem.SetStaticObstaclesCount(staticObstaclesOffset);
            }

            for (int i = 0; i < savedDynamicObstaclesCount; i++)
            {
                Float2 obsCenter = savedDynamicObstacles[i].center;
                Float3Data obsSize = savedDynamicObstacles[i].size;
                float obsRotation = savedDynamicObstacles[i].rotation;
                if (TryAddObstacle(
                        obsCenter,
                        obsSize,
                        0.5f,
                        -obsRotation,
                        false,
                        false,
                        navigationSystem))
                {
                    visibleObstacles.Add(new VisibleObstacleData
                    {
                        center = obsCenter,
                        size = obsSize,
                        rotation = obsRotation
                    });
                    navigationTestsScene.randomDynamicObstacles.Add(savedDynamicObstacles[i]);
                }
            }

            RefreshNavMesh(navigationSystem);

            // Rebuild agents in-place
            numberOfAgents = 0;
            agentColors.Clear();
            agentGroupIds.Clear();
            dynamicAgentStates.Clear();
            selectedAgents.Clear();
            int oldColorsCount = oldColors.Count;
            int oldGroupIdsCount = oldGroupIds.Count;
            int agentTypesCount = navigationSystem.agentTypes.Count;
            float boundsW = MathUtils.Max(0.01f, navigationSystem.paddedWorldBounds.maxX - navigationSystem.paddedWorldBounds.minX);
            float boundsH = MathUtils.Max(0.01f, navigationSystem.paddedWorldBounds.maxY - navigationSystem.paddedWorldBounds.minY);

            // 1. Non-scalable manual agents (groupId == -1)
            for (int i = 0; i < oldAgentsCount; i++)
            {
                int gId = i < oldGroupIdsCount ? oldGroupIds[i] : -1;
                if (gId == -1)
                {
                    int typeIdx = oldAgents[i].agentTypeIndex;
                    if (typeIdx >= 0 && typeIdx < agentTypesCount)
                    {
                        bool isStatic = navigationSystem.agentTypes[typeIdx].isStatic;
                        Float3Data color = i < oldColorsCount ? oldColors[i] : new Float3Data(1.0f, 1.0f, 1.0f);
                        Float2 newPos = oldPositions[i] * linearRatio;
                        Float2 newDest = oldAgents[i].destination * linearRatio;
                        if (!isStatic && navigationSystem.navMesh.FindWalkableTriangleForPoint(newPos) == -1)
                        {
                            newPos = navigationSystem.navMesh.TryMoveToWalkableArea(newPos).position;
                        }
                        bool wasMoving =
                            oldAgents[i].followingPath ||
                            oldAgents[i].searchPathLater ||
                            oldAgents[i].destinationUpdateNeeded;

                        int newIdx = numberOfAgents;
                        CreateAgent(
                            newPos,
                            color,
                            typeIdx,
                            oldAgents[i].speed,
                            -1,
                            navigationSystem);
                        navigationSystem.agents[newIdx].finalVelocity = oldAgents[i].finalVelocity;
                        navigationSystem.agents[newIdx].destination = newDest;
                        if (i < oldDynamicStatesCount)
                        {
                            dynamicAgentStates[newIdx] = oldDynamicAgentStates[i];
                        }
                        if (!isStatic && wasMoving)
                        {
                            navigationSystem.SetDestinationInstant(newIdx, newDest);
                        }
                        if (oldSelected[i])
                        {
                            selectedAgents.Add(newIdx);
                        }
                    }
                }
            }

            // 2. Scalable crowd groups (groupId >= 0)
            int newDynamicSpawnersCount = navigationTestsScene.dynamicAgentSpawners.Count;
            int groupsCount = groupBaseCounts.Count;
            for (int g = 0; g < groupsCount; g++)
            {
                List<int> groupIndices = new List<int>();
                for (int i = 0; i < oldAgentsCount; i++)
                {
                    if (i < oldGroupIdsCount && oldGroupIds[i] == g)
                    {
                        groupIndices.Add(i);
                    }
                }

                int currentCount = groupIndices.Count;
                if (currentCount > 0)
                {
                    int targetCount = MathUtils.Max(1, MathUtils.RoundToInt((float)groupBaseCounts[g] * clampedNewScale));
                    int firstOld = groupIndices[0];
                    int repTypeIdx = oldAgents[firstOld].agentTypeIndex;
                    if (repTypeIdx >= 0 && repTypeIdx < agentTypesCount)
                    {
                        float repRadius = navigationSystem.agentTypes[repTypeIdx].radius;
                        float clampMargin = MathUtils.Min(repRadius, 0.25f * MathUtils.Min(boundsW, boundsH));

                        if (targetCount >= currentCount)
                        {
                            // Subdivide (or 1-to-1 copy)
                            List<int> copiesPerSource = new List<int>();
                            SpatialParticleUtils.BuildSubdivisionCounts(currentCount, targetCount, copiesPerSource);

                            for (int k = 0; k < currentCount; k++)
                            {
                                int oldI = groupIndices[k];
                                int copies = copiesPerSource[k];

                                int typeIdx = oldAgents[oldI].agentTypeIndex;
                                bool isStatic = navigationSystem.agentTypes[typeIdx].isStatic;
                                float agentRadius = navigationSystem.agentTypes[typeIdx].radius;
                                Float3Data color = oldI < oldColorsCount ? oldColors[oldI] : new Float3Data(1.0f, 1.0f, 1.0f);
                                Float2 basePos = ClampPointToBounds(
                                    oldPositions[oldI] * linearRatio,
                                    navigationSystem.paddedWorldBounds,
                                    clampMargin);
                                Float2 baseDest = oldAgents[oldI].destination * linearRatio;
                                bool wasMoving =
                                    oldAgents[oldI].followingPath ||
                                    oldAgents[oldI].searchPathLater ||
                                    oldAgents[oldI].destinationUpdateNeeded;
                                int oldSpawner = oldI < oldDynamicStatesCount ? oldDynamicAgentStates[oldI].spawnerIndex : -1;
                                bool hasDynamicSpawner = (oldSpawner >= 0 && oldSpawner < newDynamicSpawnersCount);
                                if (hasDynamicSpawner)
                                {
                                    DynamicAgentSpawnerDefinition spawner = navigationTestsScene.dynamicAgentSpawners[oldSpawner];
                                    baseDest = new Float2(
                                        MathUtils.Clamp(baseDest.x, spawner.destinationBounds.minX, spawner.destinationBounds.maxX),
                                        MathUtils.Clamp(baseDest.y, spawner.destinationBounds.minY, spawner.destinationBounds.maxY));
                                    bool wasInOldSpawn = false;
                                    if (oldSpawner < oldDynamicSpawnersCount)
                                    {
                                        AABB oldSb = oldDynamicSpawners[oldSpawner].spawnBounds;
                                        wasInOldSpawn =
                                            oldPositions[oldI].x >= oldSb.minX &&
                                            oldPositions[oldI].x <= oldSb.maxX &&
                                            oldPositions[oldI].y >= oldSb.minY &&
                                            oldPositions[oldI].y <= oldSb.maxY;
                                    }
                                    if (!isStatic && navigationSystem.navMesh.FindWalkableTriangleForPoint(basePos) == -1)
                                    {
                                        Float2 snapped = navigationSystem.navMesh.TryMoveToWalkableArea(basePos).position;
                                        bool snappedInSpawn =
                                            snapped.x >= spawner.spawnBounds.minX &&
                                            snapped.x <= spawner.spawnBounds.maxX &&
                                            snapped.y >= spawner.spawnBounds.minY &&
                                            snapped.y <= spawner.spawnBounds.maxY;
                                        if (spawner.useSpawnGridCells &&
                                            spawner.spawnGridCols > 0 &&
                                            spawner.spawnGridRows > 0 &&
                                            wasInOldSpawn &&
                                            !snappedInSpawn)
                                        {
                                            float cellW = (spawner.spawnBounds.maxX - spawner.spawnBounds.minX) / (float)spawner.spawnGridCols;
                                            float cellH = (spawner.spawnBounds.maxY - spawner.spawnBounds.minY) / (float)spawner.spawnGridRows;
                                            float bestCellDistSqr = MathUtils.FLOAT_MAX_VALUE;
                                            bool foundCell = false;
                                            Float2 bestCellPos = snapped;
                                            for (int r = 0; r < spawner.spawnGridRows; r++)
                                            {
                                                for (int col = 0; col < spawner.spawnGridCols; col++)
                                                {
                                                    Float2 cellCenter = new Float2(
                                                        spawner.spawnBounds.minX + ((float)col + 0.5f) * cellW,
                                                        spawner.spawnBounds.minY + ((float)r + 0.5f) * cellH);
                                                    float dSqr = (cellCenter - basePos).LengthSquared();
                                                    if (dSqr < bestCellDistSqr &&
                                                        navigationSystem.navMesh.FindWalkableTriangleForPoint(cellCenter) != -1)
                                                    {
                                                        bestCellDistSqr = dSqr;
                                                        bestCellPos = cellCenter;
                                                        foundCell = true;
                                                    }
                                                }
                                            }
                                            basePos = foundCell
                                                ? bestCellPos
                                                : SampleDynamicSpawnPosition(spawner, agentRadius, navigationSystem.navMesh);
                                        }
                                        else
                                        {
                                            basePos = snapped;
                                        }
                                    }
                                }
                                else if (!isStatic && navigationSystem.navMesh.FindWalkableTriangleForPoint(basePos) == -1)
                                {
                                    basePos = navigationSystem.navMesh.TryMoveToWalkableArea(basePos).position;
                                }
                                bool parentWalkable =
                                    (navigationSystem.navMesh.FindWalkableTriangleForPoint(basePos) != -1);

                                for (int c = 0; c < copies; c++)
                                {
                                    Float2 spawnPos = basePos;
                                    if (copies > 1)
                                    {
                                        Float2 offset = SpatialParticleUtils.ComputeSubdivisionOffset(k, c, copies, agentRadius);
                                        if (offset.x != 0.0f || offset.y != 0.0f)
                                        {
                                            spawnPos = PickWalkableOffsetPosition(
                                                basePos,
                                                offset,
                                                parentWalkable,
                                                navigationSystem.paddedWorldBounds,
                                                clampMargin,
                                                navigationSystem.navMesh);
                                        }
                                    }

                                    Float2 childDest = baseDest;
                                    if (hasDynamicSpawner && copies > 1 && c > 0)
                                    {
                                        DynamicAgentSpawnerDefinition spawner = navigationTestsScene.dynamicAgentSpawners[oldSpawner];
                                        if (spawner.destinationBounds.minX < spawner.destinationBounds.maxX ||
                                            spawner.destinationBounds.minY < spawner.destinationBounds.maxY)
                                        {
                                            childDest = SampleDynamicDestination(spawner);
                                        }
                                    }

                                    int newIdx = numberOfAgents;
                                    CreateAgent(
                                        spawnPos,
                                        color,
                                        typeIdx,
                                        oldAgents[oldI].speed,
                                        g,
                                        navigationSystem);
                                    navigationSystem.agents[newIdx].finalVelocity = oldAgents[oldI].finalVelocity;
                                    navigationSystem.agents[newIdx].destination = childDest;
                                    if (oldI < oldDynamicStatesCount)
                                    {
                                        dynamicAgentStates[newIdx] = oldDynamicAgentStates[oldI];
                                    }
                                    if (hasDynamicSpawner)
                                    {
                                        DynamicAgentSpawnerDefinition spawner = navigationTestsScene.dynamicAgentSpawners[oldSpawner];
                                        bool inRemovalZone = !spawner.useRemovalZone ||
                                            (spawnPos.x >= spawner.removalZoneBounds.minX &&
                                             spawnPos.x <= spawner.removalZoneBounds.maxX &&
                                             spawnPos.y >= spawner.removalZoneBounds.minY &&
                                             spawnPos.y <= spawner.removalZoneBounds.maxY);
                                        if (!isStatic && (wasMoving || !inRemovalZone))
                                        {
                                            navigationSystem.SetDestination(newIdx, childDest);
                                            DynamicAgentState childState = dynamicAgentStates[newIdx];
                                            childState.hasArrived = false;
                                            childState.waitTimeRemaining = 0.0f;
                                            dynamicAgentStates[newIdx] = childState;
                                        }
                                    }
                                    else if (!isStatic && wasMoving)
                                    {
                                        navigationSystem.SetDestination(newIdx, childDest);
                                    }
                                    if (oldSelected[oldI])
                                    {
                                        selectedAgents.Add(newIdx);
                                    }
                                }
                            }
                        }
                        else
                        {
                            // Spatial merge via generalized 2D Morton clustering
                            List<SpatialParticleCluster> mergeClusters = new List<SpatialParticleCluster>();
                            SpatialParticleUtils.BuildCountMergeClusters(
                                oldPositions,
                                groupIndices,
                                targetCount,
                                mergeClusters);
                            int mergeClustersCount = mergeClusters.Count;

                            for (int m = 0; m < mergeClustersCount; m++)
                            {
                                int cursor = mergeClusters[m].memberStart;
                                int chunkSize = mergeClusters[m].memberCount;

                                if (chunkSize > 0)
                                {
                                    Float2 sumPos = Float2.Zero();
                                    Float2 sumDest = Float2.Zero();
                                    Float2 sumVel = Float2.Zero();
                                    int movingCount = 0;
                                    bool anySelected = false;

                                    for (int c = 0; c < chunkSize; c++)
                                    {
                                        int oldI = groupIndices[cursor + c];
                                        sumPos = sumPos + (oldPositions[oldI] * linearRatio);
                                        sumDest = sumDest + (oldAgents[oldI].destination * linearRatio);
                                        sumVel = sumVel + oldAgents[oldI].finalVelocity;
                                        bool wasMoving =
                                            oldAgents[oldI].followingPath ||
                                            oldAgents[oldI].searchPathLater ||
                                            oldAgents[oldI].destinationUpdateNeeded;
                                        if (wasMoving)
                                        {
                                            movingCount++;
                                        }
                                        if (oldSelected[oldI])
                                        {
                                            anySelected = true;
                                        }
                                    }

                                    float invChunk = 1.0f / (float)chunkSize;
                                    Float2 mergedPos = ClampPointToBounds(
                                        sumPos * invChunk,
                                        navigationSystem.paddedWorldBounds,
                                        clampMargin);
                                    Float2 mergedDest = sumDest * invChunk;
                                    Float2 mergedVel = sumVel * invChunk;
                                    int repIdx = groupIndices[cursor + chunkSize / 2];
                                    int repSpawner = repIdx < oldDynamicStatesCount ? oldDynamicAgentStates[repIdx].spawnerIndex : -1;
                                    bool hasDynamicSpawner = (repSpawner >= 0 && repSpawner < newDynamicSpawnersCount);
                                    bool allInOldSpawn = hasDynamicSpawner && repSpawner < oldDynamicSpawnersCount;
                                    if (allInOldSpawn)
                                    {
                                        AABB oldSb = oldDynamicSpawners[repSpawner].spawnBounds;
                                        for (int c = 0; c < chunkSize; c++)
                                        {
                                            int oldI = groupIndices[cursor + c];
                                            if (oldPositions[oldI].x < oldSb.minX ||
                                                oldPositions[oldI].x > oldSb.maxX ||
                                                oldPositions[oldI].y < oldSb.minY ||
                                                oldPositions[oldI].y > oldSb.maxY)
                                            {
                                                allInOldSpawn = false;
                                            }
                                        }
                                    }

                                    int typeIdx = oldAgents[repIdx].agentTypeIndex;
                                    bool isStatic = navigationSystem.agentTypes[typeIdx].isStatic;
                                    float repAgentRadius = navigationSystem.agentTypes[typeIdx].radius;

                                    if (navigationSystem.navMesh.FindWalkableTriangleForPoint(mergedPos) == -1)
                                    {
                                        bool foundWalkable = false;
                                        float bestDistSqr = MathUtils.FLOAT_MAX_VALUE;
                                        Float2 bestPos = ClampPointToBounds(
                                            oldPositions[repIdx] * linearRatio,
                                            navigationSystem.paddedWorldBounds,
                                            clampMargin);
                                        for (int c = 0; c < chunkSize; c++)
                                        {
                                            int oldI = groupIndices[cursor + c];
                                            Float2 cand = ClampPointToBounds(
                                                oldPositions[oldI] * linearRatio,
                                                navigationSystem.paddedWorldBounds,
                                                clampMargin);
                                            if (navigationSystem.navMesh.FindWalkableTriangleForPoint(cand) != -1)
                                            {
                                                bool candAllowed = true;
                                                if (hasDynamicSpawner && allInOldSpawn)
                                                {
                                                    AABB newSb = navigationTestsScene.dynamicAgentSpawners[repSpawner].spawnBounds;
                                                    candAllowed =
                                                        cand.x >= newSb.minX &&
                                                        cand.x <= newSb.maxX &&
                                                        cand.y >= newSb.minY &&
                                                        cand.y <= newSb.maxY;
                                                }
                                                if (candAllowed)
                                                {
                                                    float dSqr = (cand - mergedPos).LengthSquared();
                                                    if (!foundWalkable || dSqr < bestDistSqr)
                                                    {
                                                        foundWalkable = true;
                                                        bestDistSqr = dSqr;
                                                        bestPos = cand;
                                                    }
                                                }
                                            }
                                        }
                                        if (!foundWalkable && !isStatic)
                                        {
                                            Float2 snapped = navigationSystem.navMesh.TryMoveToWalkableArea(bestPos).position;
                                            if (hasDynamicSpawner)
                                            {
                                                DynamicAgentSpawnerDefinition spawner = navigationTestsScene.dynamicAgentSpawners[repSpawner];
                                                bool snappedInSpawn =
                                                    snapped.x >= spawner.spawnBounds.minX &&
                                                    snapped.x <= spawner.spawnBounds.maxX &&
                                                    snapped.y >= spawner.spawnBounds.minY &&
                                                    snapped.y <= spawner.spawnBounds.maxY;
                                                if (spawner.useSpawnGridCells &&
                                                    spawner.spawnGridCols > 0 &&
                                                    spawner.spawnGridRows > 0 &&
                                                    allInOldSpawn &&
                                                    !snappedInSpawn)
                                                {
                                                    float cellW = (spawner.spawnBounds.maxX - spawner.spawnBounds.minX) / (float)spawner.spawnGridCols;
                                                    float cellH = (spawner.spawnBounds.maxY - spawner.spawnBounds.minY) / (float)spawner.spawnGridRows;
                                                    float bestCellDistSqr = MathUtils.FLOAT_MAX_VALUE;
                                                    bool foundCell = false;
                                                    Float2 bestCellPos = snapped;
                                                    for (int r = 0; r < spawner.spawnGridRows; r++)
                                                    {
                                                        for (int col = 0; col < spawner.spawnGridCols; col++)
                                                        {
                                                            Float2 cellCenter = new Float2(
                                                                spawner.spawnBounds.minX + ((float)col + 0.5f) * cellW,
                                                                spawner.spawnBounds.minY + ((float)r + 0.5f) * cellH);
                                                            float dSqr = (cellCenter - mergedPos).LengthSquared();
                                                            if (dSqr < bestCellDistSqr &&
                                                                navigationSystem.navMesh.FindWalkableTriangleForPoint(cellCenter) != -1)
                                                            {
                                                                bestCellDistSqr = dSqr;
                                                                bestCellPos = cellCenter;
                                                                foundCell = true;
                                                            }
                                                        }
                                                    }
                                                    bestPos = foundCell
                                                        ? bestCellPos
                                                        : SampleDynamicSpawnPosition(spawner, repAgentRadius, navigationSystem.navMesh);
                                                }
                                                else
                                                {
                                                    bestPos = snapped;
                                                }
                                            }
                                            else
                                            {
                                                bestPos = snapped;
                                            }
                                        }
                                        mergedPos = bestPos;
                                    }

                                    if (hasDynamicSpawner)
                                    {
                                        DynamicAgentSpawnerDefinition spawner = navigationTestsScene.dynamicAgentSpawners[repSpawner];
                                        mergedDest = new Float2(
                                            MathUtils.Clamp(mergedDest.x, spawner.destinationBounds.minX, spawner.destinationBounds.maxX),
                                            MathUtils.Clamp(mergedDest.y, spawner.destinationBounds.minY, spawner.destinationBounds.maxY));
                                    }

                                    Float3Data color = repIdx < oldColorsCount ? oldColors[repIdx] : new Float3Data(1.0f, 1.0f, 1.0f);

                                    int newIdx = numberOfAgents;
                                    CreateAgent(
                                        mergedPos,
                                        color,
                                        typeIdx,
                                        oldAgents[repIdx].speed,
                                        g,
                                        navigationSystem);
                                    navigationSystem.agents[newIdx].finalVelocity = mergedVel;
                                    navigationSystem.agents[newIdx].destination = mergedDest;
                                    if (repIdx < oldDynamicStatesCount)
                                    {
                                        dynamicAgentStates[newIdx] = oldDynamicAgentStates[repIdx];
                                    }
                                    if (hasDynamicSpawner)
                                    {
                                        DynamicAgentSpawnerDefinition spawner = navigationTestsScene.dynamicAgentSpawners[repSpawner];
                                        bool inRemovalZone = !spawner.useRemovalZone ||
                                            (mergedPos.x >= spawner.removalZoneBounds.minX &&
                                             mergedPos.x <= spawner.removalZoneBounds.maxX &&
                                             mergedPos.y >= spawner.removalZoneBounds.minY &&
                                             mergedPos.y <= spawner.removalZoneBounds.maxY);
                                        if (!isStatic && (movingCount > 0 || !inRemovalZone))
                                        {
                                            navigationSystem.SetDestination(newIdx, mergedDest);
                                            DynamicAgentState mergedState = dynamicAgentStates[newIdx];
                                            mergedState.hasArrived = false;
                                            mergedState.waitTimeRemaining = 0.0f;
                                            dynamicAgentStates[newIdx] = mergedState;
                                        }
                                    }
                                    else if (!isStatic && movingCount > 0)
                                    {
                                        navigationSystem.SetDestination(newIdx, mergedDest);
                                    }
                                    if (anySelected)
                                    {
                                        selectedAgents.Add(newIdx);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            sceneJustRescaled = true;
            lastRescaleLinearRatio = linearRatio;
        }

        public void SetSceneToLoad(int sceneIndex, NavigationSystem navigationSystem)
        {
            Reset(navigationSystem);
            runNavigationTests = true;
            currentSceneIndex = sceneIndex;
            CreateAll(navigationSystem);
            sceneJustLoaded = true;
        }

        public void Reset(NavigationSystem navigationSystem)
        {
            if (currentSceneIndex != -1)
            {
                navigationSystem.Reset();
                navigationTestsScene.Reset();
                dynamicGates.Clear();
                dynamicAgentStates.Clear();
                dynamicAgentPendingRespawns.Clear();
                visibleObstacles.Clear();
                agentColors.Clear();
                agentGroupIds.Clear();
                groupBaseCounts.Clear();
                lastAgentRemovalsNewIndices.Clear();
                hadAgentRemovals = false;
                currentSceneIndex = -1;
                numberOfAgents = 0;
                staticObstaclesOffset = 0;
                staticObstacleMeshesOffset = 0;
                streamingCameraCenter = Float2.Zero();
                sceneJustRescaled = false;
                lastRescaleLinearRatio = 1.0f;
            }
        }
    }
}
