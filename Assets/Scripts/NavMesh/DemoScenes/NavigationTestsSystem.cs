using System.Collections.Generic;

namespace Rts
{
    public class NavigationTestsSystem
    {
        public bool runNavigationTests;
        public ManualRandom random;
        public NavigationTestsScene navigationTestsScene;
        public List<VisibleObstacleData> visibleObstacles;
        public List<DynamicGateState> dynamicGates;
        public List<Float3Data> agentColors;
        public bool hadAgentRemovals;
        public List<int> lastAgentRemovalsNewIndices;
        public int currentSceneIndex;
        public int numberOfAgents;
        public int staticObstaclesOffset;
        public int staticObstacleMeshesOffset;
        public Float2 streamingCameraCenter;

        public NavigationTestsSystem()
        {
            runNavigationTests = false;
            random = new ManualRandom();
            navigationTestsScene = new NavigationTestsScene();
            visibleObstacles = new List<VisibleObstacleData>();
            dynamicGates = new List<DynamicGateState>();
            agentColors = new List<Float3Data>();
            hadAgentRemovals = false;
            lastAgentRemovalsNewIndices = new List<int>();
            currentSceneIndex = -1;
            numberOfAgents = 0;
            staticObstaclesOffset = 0;
            staticObstacleMeshesOffset = 0;
            streamingCameraCenter = Float2.Zero();
        }

        public void Start()
        {
            runNavigationTests = false;
            currentSceneIndex = -1;
            numberOfAgents = 0;
            staticObstaclesOffset = 0;
            staticObstacleMeshesOffset = 0;
            streamingCameraCenter = Float2.Zero();
            hadAgentRemovals = false;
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
            UpdateRandomDynamicAgents(navigationSystem, delta);

            if (navigationTestsScene.streamingEnabled)
            {
                streamingCameraCenter += navigationTestsScene.streamingPanVelocity * delta;
                if (navigationSystem.UpdateStreamingWorldBounds(streamingCameraCenter))
                {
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
                        if (TryCreateRandomObstacle(
                                spawner.min,
                                spawner.max,
                                spawner.minSize,
                                spawner.maxSize,
                                spawner.randomizeRotation,
                                true,
                                navigationSystem))
                        {
                            spawner.creationTimePassed = 0.0f;

                            navigationTestsScene.randomDynamicObstacles.Add(new RandomDynamicObstacleData
                            {
                                remainingTime = random.NextFloat(spawner.remainingTimeMin, spawner.remainingTimeMax)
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
            NavigationSystem navigationSystem)
        {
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
                return true;
            }

            return false;
        }

        public void UpdateRandomDynamicAgents(NavigationSystem navigationSystem, float delta)
        {
            int randomDynamicAgentSpawnersCount = navigationTestsScene.randomDynamicAgentSpawners.Count;

            if (randomDynamicAgentSpawnersCount > 0)
            {
                int numberOfSpawners = 0;
                for (int i = 0; i < randomDynamicAgentSpawnersCount; i++)
                {
                    numberOfSpawners += navigationTestsScene.randomDynamicAgentSpawners[i].manualAgentRectangularSpawners.Count;
                }

                List<int> agentCountsBySpawnerType = new List<int>();
                agentCountsBySpawnerType.Resize(numberOfSpawners);

                for (int i = 0; i < numberOfSpawners; i++)
                {
                    agentCountsBySpawnerType[i] = 0;
                }

                int randomDynamicAgentsCount = navigationTestsScene.randomDynamicAgents.Count;

                for (int i = 0; i < randomDynamicAgentsCount; i++)
                {
                    int agentType = navigationTestsScene.randomDynamicAgents[i].agentType;
                    agentCountsBySpawnerType[agentType]++;
                }

                int spawnerIndex = 0;
                for (int i = 0; i < randomDynamicAgentSpawnersCount; i++)
                {
                    int rectangularSpawnersCount = navigationTestsScene.randomDynamicAgentSpawners[i].manualAgentRectangularSpawners.Count;
                    for (int j = 0; j < rectangularSpawnersCount; j++)
                    {
                        ManualAgentRectangularSpawner spawner = navigationTestsScene.randomDynamicAgentSpawners[i].manualAgentRectangularSpawners[j];
                        int numberToSpawn = spawner.numberToSpawn - agentCountsBySpawnerType[spawnerIndex];

                        CreateRectangularSpawnerAgents(
                            spawner,
                            navigationSystem,
                            numberToSpawn,
                            spawnerIndex,
                            true);
                        spawnerIndex++;
                    }
                }

                int iNew = 0;
                bool removalsNeeded = false;
                randomDynamicAgentsCount = navigationTestsScene.randomDynamicAgents.Count;

                List<int> newIndices = new List<int>();
                newIndices.Resize(randomDynamicAgentsCount);

                float removeProbability = 0.001f;

                for (int i = 0; i < randomDynamicAgentsCount; i++)
                {
                    if (!navigationSystem.HasPath(i) && random.NextFloat() < removeProbability)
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
                    hadAgentRemovals = true;
                    lastAgentRemovalsNewIndices.Clear();
                    int newIndicesCount = newIndices.Count;
                    for (int i = 0; i < newIndicesCount; i++)
                    {
                        lastAgentRemovalsNewIndices.Add(newIndices[i]);
                    }

                    int remainingAgentsCount = navigationTestsScene.randomDynamicAgents.Count;
                    for (int i = 0; i < remainingAgentsCount; i++)
                    {
                        int newIndex = newIndices[i];
                        if (newIndex != -1)
                        {
                            navigationTestsScene.randomDynamicAgents[newIndex] = navigationTestsScene.randomDynamicAgents[i];
                            navigationSystem.agents[newIndex] = navigationSystem.agents[i];
                            navigationSystem.agentPositions[newIndex] = navigationSystem.agentPositions[i];
                            agentColors[newIndex] = agentColors[i];
                        }
                    }

                    navigationTestsScene.randomDynamicAgents.RemoveRange(
                        iNew,
                        navigationTestsScene.randomDynamicAgents.Count - iNew);

                    navigationSystem.agents.RemoveRange(
                        iNew,
                        navigationSystem.agents.Count - iNew);

                    navigationSystem.agentPositions.RemoveRange(
                        iNew,
                        navigationSystem.agentPositions.Count - iNew);

                    agentColors.RemoveRange(
                        iNew,
                        agentColors.Count - iNew);

                    numberOfAgents = iNew;
                }
            }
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
                        if (gate.visibleMeshIndex >= 0 && gate.visibleMeshIndex < visibleObstacles.Count)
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

        public void ApplyInitialScene(NavigationSystem navigationSystem)
        {
            runNavigationTests = true;
            currentSceneIndex = NavigationTestsSceneIndices.MULTI_PASS_BATTLEFIELD;
            CreateAll(navigationSystem);
        }

        public void CreateAll(NavigationSystem navigationSystem)
        {
            dynamicGates.Clear();
            navigationTestsScene.CreateSceneProperties(currentSceneIndex);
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
            CreateRandomObstacles(navigationSystem);
            staticObstaclesOffset = navigationSystem.obstacles.Count;
            staticObstacleMeshesOffset = visibleObstacles.Count;
            navigationSystem.SetStaticObstaclesCount(staticObstaclesOffset);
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
                    TryCreateRandomObstacle(
                        navigationTestsScene.randomObstacleSpawners[i].min,
                        navigationTestsScene.randomObstacleSpawners[i].max,
                        navigationTestsScene.randomObstacleSpawners[i].minSize,
                        navigationTestsScene.randomObstacleSpawners[i].maxSize,
                        navigationTestsScene.randomObstacleSpawners[i].randomizeRotation,
                        false,
                        navigationSystem);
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

            Obstacle obstacle = navigationTestsScene.streamingEnabled
                ? ObstacleUtils.Create(corners, isWalkable)
                : ObstacleUtils.Create(
                    corners,
                    navigationSystem.worldBounds,
                    2.0f * 100.0f,
                    isWalkable);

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

            Obstacle unextendedObstacle = navigationTestsScene.streamingEnabled
                ? ObstacleUtils.Create(corners, isWalkable)
                : ObstacleUtils.Create(
                    corners,
                    navigationSystem.worldBounds,
                    2.0f * 100.0f,
                    isWalkable);
            navigationSystem.unextendedObstacles.Add(unextendedObstacle);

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

        public void CreateAllAgents(NavigationSystem navigationSystem)
        {
            numberOfAgents = 0;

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
                    navigationSystem);

                if (!navigationSystem.agentTypes[agentType].isStatic)
                {
                    navigationSystem.SetDestinationInstant(
                        agentInstanceIndex,
                        navigationTestsScene.manualAgentSpawners[i].destination);
                }
            }

            int manualAgentRectangularSpawnersCount = navigationTestsScene.manualAgentRectangularSpawners.Count;
            for (int i = 0; i < manualAgentRectangularSpawnersCount; i++)
            {
                random.SetSeed((ulong)navigationTestsScene.manualAgentRectangularSpawners[i].seed);
                CreateRectangularSpawnerAgents(
                    navigationTestsScene.manualAgentRectangularSpawners[i],
                    navigationSystem,
                    navigationTestsScene.manualAgentRectangularSpawners[i].numberToSpawn,
                    i,
                    false);
            }

            int manualAgentCircularSpawnersCount = navigationTestsScene.manualAgentCircularSpawners.Count;
            for (int i = 0; i < manualAgentCircularSpawnersCount; i++)
            {
                random.SetSeed((ulong)navigationTestsScene.manualAgentCircularSpawners[i].seed);
                CreateCircularSpawnerAgents(
                    navigationTestsScene.manualAgentCircularSpawners[i],
                    navigationSystem);
            }

            int agentTypeIndex = 0;
            int randomDynamicAgentSpawnersCount = navigationTestsScene.randomDynamicAgentSpawners.Count;
            for (int i = 0; i < randomDynamicAgentSpawnersCount; i++)
            {
                int innerSpawnersCount = navigationTestsScene.randomDynamicAgentSpawners[i].manualAgentRectangularSpawners.Count;
                for (int j = 0; j < innerSpawnersCount; j++)
                {
                    random.SetSeed((ulong)navigationTestsScene.randomDynamicAgentSpawners[i].manualAgentRectangularSpawners[j].seed);
                    CreateRectangularSpawnerAgents(
                        navigationTestsScene.randomDynamicAgentSpawners[i].manualAgentRectangularSpawners[j],
                        navigationSystem,
                        navigationTestsScene.randomDynamicAgentSpawners[i].manualAgentRectangularSpawners[j].numberToSpawn,
                        agentTypeIndex,
                        true);
                    agentTypeIndex++;
                }
            }
        }

        public void CreateRectangularSpawnerAgents(
            ManualAgentRectangularSpawner spawner,
            NavigationSystem navigationSystem,
            int numberToSpawn,
            int agentType,
            bool addRandomDynamicAgent)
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
                    navigationSystem);

                navigationSystem.SetDestination(agentInstanceIndex, spawner.destination);

                if (addRandomDynamicAgent)
                {
                    navigationTestsScene.randomDynamicAgents.Add(new RandomDynamicAgentData
                    {
                        agentType = agentType
                    });
                }
            }
        }

        public void CreateCircularSpawnerAgents(
            ManualAgentCircularSpawner spawner,
            NavigationSystem navigationSystem)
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
            NavigationSystem navigationSystem)
        {
            navigationSystem.AddAgent(position, agentType, -1, speed);
            agentColors.Add(color);
            numberOfAgents++;
        }

        public void SetSceneToLoad(int sceneIndex, NavigationSystem navigationSystem)
        {
            Reset(navigationSystem);
            currentSceneIndex = sceneIndex;
            CreateAll(navigationSystem);
        }

        public void Reset(NavigationSystem navigationSystem)
        {
            if (currentSceneIndex != -1)
            {
                navigationSystem.Reset();
                navigationTestsScene.Reset();
                dynamicGates.Clear();
                visibleObstacles.Clear();
                agentColors.Clear();
                lastAgentRemovalsNewIndices.Clear();
                hadAgentRemovals = false;
                currentSceneIndex = -1;
                numberOfAgents = 0;
                staticObstaclesOffset = 0;
                staticObstacleMeshesOffset = 0;
                streamingCameraCenter = Float2.Zero();
            }
        }
    }
}
