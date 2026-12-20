using System.Collections.Generic;

namespace Rts
{
    public class NavigationTestsScene
    {
        public List<ManualObstacleSpawner> manualObstacleSpawners;
        public List<DynamicGateSpawner> dynamicGateSpawners;
        public List<ChainedObstacleSpawner> chainedObstacleSpawners;
        public List<RandomDynamicObstaclesSpawnerData> randomDynamicObstacleSpawners;
        public List<RandomObstaclesSpawnerData> randomObstacleSpawners;
        public List<ManualAgentSpawner> manualAgentSpawners;
        public List<ManualAgentRectangularSpawner> manualAgentRectangularSpawners;
        public List<ManualAgentCircularSpawner> manualAgentCircularSpawners;
        public List<DynamicAgentSpawnerDefinition> dynamicAgentSpawners;
        public List<RandomDynamicObstacleData> randomDynamicObstacles;
        public List<Obstacle> manualObstacles;
        public bool randomDynamicObstaclesVisible;
        public bool hasManualWorldBounds;
        public AABB manualWorldBounds;
        public bool startsPaused;
        public bool defaultShowPaths;
        public bool defaultShowObstacles;
        public bool hasManualTarget;
        public Float2 manualTargetPosition;
        public bool streamingEnabled;
        public float streamingTileSize;
        public int streamingTileCols;
        public int streamingTileRows;
        public Float2 streamingPanVelocity;
        public Float2 streamingInitialCenter;
        public ulong streamingObstacleSeed;
        public int streamingObstaclesPerTile;
        public float streamingObstacleMinSize;
        public float streamingObstacleMaxSize;
        public Float2 streamingSpawnKeepoutCenter;
        public Float2 streamingSpawnKeepoutHalfSize;
        public Float2 streamingTargetKeepoutCenter;
        public Float2 streamingTargetKeepoutHalfSize;

        public NavigationTestsScene()
        {
            manualObstacleSpawners = new List<ManualObstacleSpawner>();
            dynamicGateSpawners = new List<DynamicGateSpawner>();
            chainedObstacleSpawners = new List<ChainedObstacleSpawner>();
            randomDynamicObstacleSpawners = new List<RandomDynamicObstaclesSpawnerData>();
            randomObstacleSpawners = new List<RandomObstaclesSpawnerData>();
            manualAgentSpawners = new List<ManualAgentSpawner>();
            manualAgentRectangularSpawners = new List<ManualAgentRectangularSpawner>();
            manualAgentCircularSpawners = new List<ManualAgentCircularSpawner>();
            dynamicAgentSpawners = new List<DynamicAgentSpawnerDefinition>();
            randomDynamicObstacles = new List<RandomDynamicObstacleData>();
            manualObstacles = new List<Obstacle>();
            randomDynamicObstaclesVisible = false;
            hasManualWorldBounds = false;
            startsPaused = false;
            defaultShowPaths = false;
            defaultShowObstacles = true;
            hasManualTarget = false;
            manualTargetPosition = new Float2(0.0f, 0.0f);
            streamingEnabled = false;
            streamingTileSize = 200.0f;
            streamingTileCols = 5;
            streamingTileRows = 5;
            streamingPanVelocity = new Float2(0.0f, 0.0f);
            streamingInitialCenter = new Float2(0.0f, 0.0f);
            streamingObstacleSeed = 99001UL;
            streamingObstaclesPerTile = 16;
            streamingObstacleMinSize = 12.0f;
            streamingObstacleMaxSize = 36.0f;
            streamingSpawnKeepoutCenter = new Float2(0.0f, 0.0f);
            streamingSpawnKeepoutHalfSize = new Float2(0.0f, 0.0f);
            streamingTargetKeepoutCenter = new Float2(0.0f, 0.0f);
            streamingTargetKeepoutHalfSize = new Float2(0.0f, 0.0f);
        }

        public void CreateSceneProperties(int currentSceneIndex)
        {
            hasManualWorldBounds = false;
            startsPaused = false;
            defaultShowPaths = false;
            defaultShowObstacles = true;
            hasManualTarget = false;
            manualTargetPosition = new Float2(0.0f, 0.0f);
            streamingEnabled = false;
            streamingTileSize = 200.0f;
            streamingTileCols = 5;
            streamingTileRows = 5;
            streamingPanVelocity = new Float2(0.0f, 0.0f);
            streamingInitialCenter = new Float2(0.0f, 0.0f);
            streamingObstacleSeed = 99001UL;
            streamingObstaclesPerTile = 16;
            streamingObstacleMinSize = 12.0f;
            streamingObstacleMaxSize = 36.0f;
            streamingSpawnKeepoutCenter = new Float2(0.0f, 0.0f);
            streamingSpawnKeepoutHalfSize = new Float2(0.0f, 0.0f);
            streamingTargetKeepoutCenter = new Float2(0.0f, 0.0f);
            streamingTargetKeepoutHalfSize = new Float2(0.0f, 0.0f);
            dynamicAgentSpawners.Clear();
            Debug.Clear();

            if (currentSceneIndex == NavigationTestsSceneIndices.BLOCKED_DESTINATION)
            {
                CreateBlockedDestinationScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.BLOCKED_DESTINATION_WITH_BRIDGE)
            {
                CreateBlockedDestinationWithBridgeScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.CENTRAL_PASSAGE)
            {
                CreateCentralPassageScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.CHAINED_OBSTACLES)
            {
                CreateChainedObstaclesScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.CIRCLES)
            {
                CreateCirclesScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.RECTANGLE_SPAWNERS)
            {
                CreateRectangleSpawnersScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.RECTANGLE_SPAWNERS_CIRCLE_OBSTACLES)
            {
                CreateRectangleSpawnersCircleObstaclesScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.RECTANGLE_SPAWNERS_WITH_OBSTACLES)
            {
                CreateRectangleSpawnersWithObstaclesScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.RANDOM_DYNAMIC_OBSTACLES)
            {
                CreateRandomDynamicObstaclesScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.RANDOM_OBSTACLES)
            {
                CreateRandomObstaclesScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.RANDOM_ROTATED_OBSTACLES)
            {
                CreateRandomRotatedObstaclesScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.SPIRAL)
            {
                CreateSpiralScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.MANUAL_AGENT_CONTROLLER)
            {
                CreateManualAgentControllerScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.PATHS_RENDERING)
            {
                CreatePathsRenderingScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.FILE_LOAD)
            {
                CreateFileLoad();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.HEAD_ON_PAIR)
            {
                CreateHeadOnPairScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.OPPOSING_CORRIDOR)
            {
                CreateOpposingCorridorScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.BUILDING_DETOUR)
            {
                CreateBuildingDetourScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.DENSE_CROWD_CROSSING)
            {
                CreateDenseCrowdCrossingScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.LARGE_SCALE_10K)
            {
                CreateLargeScale10kScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.LARGE_SCALE_20K)
            {
                CreateLargeScale20kScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.LARGE_SCALE_DYNAMIC_OBSTACLES)
            {
                CreateLargeScaleDynamicObstaclesScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.STREAMING_TERRAIN)
            {
                CreateStreamingTerrainScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.MULTI_PASS_BATTLEFIELD)
            {
                CreateMultiPassBattlefieldScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.DYNAMIC_TOWN_AND_GATES)
            {
                CreateDynamicTownAndGatesScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.MIXED_RADIUS_RALLY)
            {
                CreateMixedRadiusRallyScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.LARGE_SCALE_BATTLEFIELD)
            {
                CreateInteractiveLargeScaleBattlefieldScene();
            }
            else if (currentSceneIndex == NavigationTestsSceneIndices.MAZE)
            {
                CreateMazeScene();
            }
            else
            {
                CreateBlockedDestinationScene();
            }
        }

        public void ApplySceneScale(float sceneScale)
        {
            float areaScale = MathUtils.Clamp(sceneScale, 0.1f, 10.0f);
            if (MathUtils.Abs(areaScale - 1.0f) <= 0.0001f)
            {
                return;
            }

            float linearScale = MathUtils.Sqrt(areaScale);

            if (!hasManualWorldBounds)
            {
                hasManualWorldBounds = true;
                manualWorldBounds = new AABB
                {
                    minX = -50.0f * linearScale,
                    maxX = 50.0f * linearScale,
                    minY = -50.0f * linearScale,
                    maxY = 50.0f * linearScale
                };
            }
            else
            {
                manualWorldBounds.minX *= linearScale;
                manualWorldBounds.maxX *= linearScale;
                manualWorldBounds.minY *= linearScale;
                manualWorldBounds.maxY *= linearScale;
            }

            int manualObstacleSpawnersCount = manualObstacleSpawners.Count;
            for (int i = 0; i < manualObstacleSpawnersCount; i++)
            {
                ManualObstacleSpawner s = manualObstacleSpawners[i];
                s.center = s.center * linearScale;
                s.size.x *= linearScale;
                s.size.z *= linearScale;
                manualObstacleSpawners[i] = s;
            }

            int dynamicGateSpawnersCount = dynamicGateSpawners.Count;
            for (int i = 0; i < dynamicGateSpawnersCount; i++)
            {
                DynamicGateSpawner s = dynamicGateSpawners[i];
                s.center = s.center * linearScale;
                s.size.x *= linearScale;
                s.size.z *= linearScale;
                dynamicGateSpawners[i] = s;
            }

            int chainedObstacleSpawnersCount = chainedObstacleSpawners.Count;
            for (int i = 0; i < chainedObstacleSpawnersCount; i++)
            {
                ChainedObstacleSpawner s = chainedObstacleSpawners[i];
                s.start = s.start * linearScale;
                s.obstacleSize *= linearScale;
                chainedObstacleSpawners[i] = s;
            }

            int randomObstacleSpawnersCount = randomObstacleSpawners.Count;
            for (int i = 0; i < randomObstacleSpawnersCount; i++)
            {
                RandomObstaclesSpawnerData s = randomObstacleSpawners[i];
                s.min = s.min * linearScale;
                s.max = s.max * linearScale;
                s.minSize = s.minSize * linearScale;
                s.maxSize = s.maxSize * linearScale;
                randomObstacleSpawners[i] = s;
            }

            int randomDynamicObstacleSpawnersCount = randomDynamicObstacleSpawners.Count;
            for (int i = 0; i < randomDynamicObstacleSpawnersCount; i++)
            {
                RandomDynamicObstaclesSpawnerData s = randomDynamicObstacleSpawners[i];
                s.min = s.min * linearScale;
                s.max = s.max * linearScale;
                s.minSize = s.minSize * linearScale;
                s.maxSize = s.maxSize * linearScale;
                randomDynamicObstacleSpawners[i] = s;
            }

            int manualObstaclesCount = manualObstacles.Count;
            for (int i = 0; i < manualObstaclesCount; i++)
            {
                int cornersCount = manualObstacles[i].obstacleCorners.Count;
                List<Float2> scaledCorners = new List<Float2>();
                scaledCorners.Resize(cornersCount);
                for (int j = 0; j < cornersCount; j++)
                {
                    scaledCorners[j] = manualObstacles[i].obstacleCorners[j] * linearScale;
                }
                manualObstacles[i] = ObstacleUtils.Create(scaledCorners, manualObstacles[i].isWalkable);
            }

            int manualAgentSpawnersCount = manualAgentSpawners.Count;
            for (int i = 0; i < manualAgentSpawnersCount; i++)
            {
                ManualAgentSpawner s = manualAgentSpawners[i];
                s.position = s.position * linearScale;
                s.destination = s.destination * linearScale;
                manualAgentSpawners[i] = s;
            }

            int manualAgentRectangularSpawnersCount = manualAgentRectangularSpawners.Count;
            for (int i = 0; i < manualAgentRectangularSpawnersCount; i++)
            {
                ManualAgentRectangularSpawner s = manualAgentRectangularSpawners[i];
                s.center = s.center * linearScale;
                s.size = s.size * linearScale;
                s.destination = s.destination * linearScale;
                s.numberToSpawn = MathUtils.Max(1, MathUtils.RoundToInt((float)s.numberToSpawn * areaScale));
                manualAgentRectangularSpawners[i] = s;
            }

            int manualAgentCircularSpawnersCount = manualAgentCircularSpawners.Count;
            for (int i = 0; i < manualAgentCircularSpawnersCount; i++)
            {
                ManualAgentCircularSpawner s = manualAgentCircularSpawners[i];
                s.center = s.center * linearScale;
                s.radius *= linearScale;
                s.numberToSpawn = MathUtils.Max(1, MathUtils.RoundToInt((float)s.numberToSpawn * areaScale));
                manualAgentCircularSpawners[i] = s;
            }

            int dynamicAgentSpawnersCount = dynamicAgentSpawners.Count;
            for (int i = 0; i < dynamicAgentSpawnersCount; i++)
            {
                DynamicAgentSpawnerDefinition s = dynamicAgentSpawners[i];
                s.spawnBounds.minX *= linearScale;
                s.spawnBounds.maxX *= linearScale;
                s.spawnBounds.minY *= linearScale;
                s.spawnBounds.maxY *= linearScale;
                s.spawnCellWallHalfThickness *= linearScale;
                s.destinationBounds.minX *= linearScale;
                s.destinationBounds.maxX *= linearScale;
                s.destinationBounds.minY *= linearScale;
                s.destinationBounds.maxY *= linearScale;
                s.removalZoneBounds.minX *= linearScale;
                s.removalZoneBounds.maxX *= linearScale;
                s.removalZoneBounds.minY *= linearScale;
                s.removalZoneBounds.maxY *= linearScale;
                s.removalArrivalDistance *= linearScale;
                s.numberToSpawn = MathUtils.Max(1, MathUtils.RoundToInt((float)s.numberToSpawn * areaScale));
                dynamicAgentSpawners[i] = s;
            }

            if (hasManualTarget)
            {
                manualTargetPosition = manualTargetPosition * linearScale;
            }

            if (streamingEnabled)
            {
                streamingTileSize *= linearScale;
                streamingInitialCenter = streamingInitialCenter * linearScale;
                streamingPanVelocity = streamingPanVelocity * linearScale;
                streamingObstacleMinSize *= linearScale;
                streamingObstacleMaxSize *= linearScale;
                streamingSpawnKeepoutCenter = streamingSpawnKeepoutCenter * linearScale;
                streamingSpawnKeepoutHalfSize = streamingSpawnKeepoutHalfSize * linearScale;
                streamingTargetKeepoutCenter = streamingTargetKeepoutCenter * linearScale;
                streamingTargetKeepoutHalfSize = streamingTargetKeepoutHalfSize * linearScale;
            }
        }

        public void CreateBlockedDestinationScene()
        {
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(-4.0f, -12.0f),
                size = new Float3Data(10.0f, 10.0f, 150.0f),
                isVisible = true,
                isWalkable = false
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                center = new Float2(-40.0f, 0.0f),
                size = new Float2(40.0f, 40.0f),
                numberToSpawn = 400,
                destination = new Float2(35.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                center = new Float2(20.0f, 0.0f),
                size = new Float2(20.0f, 40.0f),
                numberToSpawn = 400,
                destination = new Float2(-34.0f, 0.0f),
                agentType = 1,
                seed = 1
            });
        }

        public void CreateBlockedDestinationWithBridgeScene()
        {
            defaultShowObstacles = false;

            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(-4.0f, -12.0f),
                size = new Float3Data(10.0f, 10.0f, 150.0f),
                isVisible = false,
                isWalkable = false
            });

            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(-4.0f, 0.0f),
                size = new Float3Data(15.0f, 10.0f, 20.0f),
                isVisible = false,
                isWalkable = true
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                center = new Float2(-40.0f, 0.0f),
                size = new Float2(40.0f, 40.0f),
                numberToSpawn = 400,
                destination = new Float2(35.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                center = new Float2(20.0f, 0.0f),
                size = new Float2(20.0f, 40.0f),
                numberToSpawn = 400,
                destination = new Float2(-34.0f, 0.0f),
                agentType = 1,
                seed = 1
            });
        }

        public void CreateCentralPassageScene()
        {
            manualAgentCircularSpawners.Add(new ManualAgentCircularSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                center = new Float2(0.0f, 0.0f),
                radius = 40.0f,
                numberToSpawn = 400,
                setDestinationOppositeInCircle = true,
                agentType = 0,
                seed = 0
            });

            manualAgentCircularSpawners.Add(new ManualAgentCircularSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                center = new Float2(0.0f, 0.0f),
                radius = 40.0f,
                numberToSpawn = 400,
                setDestinationOppositeInCircle = true,
                agentType = 0,
                seed = 1
            });
        }

        public void CreateChainedObstaclesScene()
        {
            defaultShowObstacles = false;

            chainedObstacleSpawners.Add(new ChainedObstacleSpawner
            {
                start = new Float2(0.0f, 50.0f),
                numberToSpawn = 300,
                obstacleSize = 0.3f,
                chainDirection = new Float2(0.0f, -1.0f),
                isVisible = false
            });
        }

        public void CreateCirclesScene()
        {
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.1f, -28.3f),
                size = new Float3Data(65.0f, 10.0f, 5.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(32.8f, 1.2f),
                size = new Float3Data(5.0f, 10.0f, 65.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.1f, -7.9f),
                size = new Float3Data(25.0f, 10.0f, 5.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(9.4f, 1.5f),
                size = new Float3Data(5.0f, 10.0f, 20.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(-30.0f, 1.2f),
                size = new Float3Data(5.0f, 10.0f, 65.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.1f, 30.9f),
                size = new Float3Data(65.0f, 10.0f, 5.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.1f, 11.8f),
                size = new Float3Data(25.0f, 10.0f, 5.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(-10.0f, 1.5f),
                size = new Float3Data(5.0f, 10.0f, 20.0f),
                isVisible = true,
                isWalkable = false
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                center = new Float2(0.0f, 0.0f),
                size = new Float2(10.0f, 10.0f),
                numberToSpawn = 100,
                destination = new Float2(-42.0f, 42.0f),
                agentType = 1,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                center = new Float2(-40.0f, 40.0f),
                size = new Float2(10.0f, 10.0f),
                numberToSpawn = 100,
                destination = new Float2(40.0f, -40.0f),
                agentType = 0,
                seed = 1
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.0f, 1.0f, 0.0f),
                center = new Float2(20.0f, -20.0f),
                size = new Float2(10.0f, 10.0f),
                numberToSpawn = 100,
                destination = new Float2(-40.0f, 40.0f),
                agentType = 2,
                seed = 1
            });
        }

        public void CreateRectangleSpawnersScene()
        {
            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                center = new Float2(-20.0f, 0.0f),
                size = new Float2(30.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(35.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                center = new Float2(20.0f, 0.0f),
                size = new Float2(30.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(-34.0f, 0.0f),
                agentType = 1,
                seed = 1
            });
        }

        public void CreateRectangleSpawnersCircleObstaclesScene()
        {
            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                center = new Float2(-20.0f, 0.0f),
                size = new Float2(30.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(35.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                center = new Float2(20.0f, 0.0f),
                size = new Float2(30.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(-34.0f, 0.0f),
                agentType = 1,
                seed = 1
            });

            for (int i = 0; i < 7; i++)
            {
                Float2 position = new Float2(0.0f, -24.0f + i * 8.0f);
                manualAgentSpawners.Add(new ManualAgentSpawner
                {
                    color = new Float3Data(0.53f, 0.42f, 0.235f),
                    position = position,
                    destination = position,
                    agentType = 3
                });
            }
        }

        public void CreateRectangleSpawnersWithObstaclesScene()
        {
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(-15.4f, 12.0f),
                size = new Float3Data(10.0f, 10.0f, 86.0f),
                isVisible = true,
                isWalkable = false
            });

            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(16.3f, -11.2f),
                size = new Float3Data(10.0f, 10.0f, 84.5f),
                isVisible = true,
                isWalkable = false
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                center = new Float2(-30.0f, 0.0f),
                size = new Float2(15.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(35.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                center = new Float2(30.0f, 0.0f),
                size = new Float2(15.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(-34.0f, 0.0f),
                agentType = 1,
                seed = 1
            });
        }

        public void CreateRandomDynamicObstaclesScene()
        {
            randomDynamicObstaclesVisible = true;

            randomDynamicObstacleSpawners.Add(new RandomDynamicObstaclesSpawnerData
            {
                min = new Float2(-50.0f, -50.0f),
                max = new Float2(50.0f, 50.0f),
                minSize = new Float2(0.3f, 0.3f),
                maxSize = new Float2(9.3f, 9.3f),
                seed = 2,
                randomizeRotation = true,
                creationTimeInterval = 0.1f,
                remainingTimeMin = 15.0f,
                remainingTimeMax = 20.0f,
                creationTimePassed = 0.0f
            });

            dynamicAgentSpawners.Add(new DynamicAgentSpawnerDefinition
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                agentType = 0,
                speed = 5.0f,
                numberToSpawn = 400,
                seed = 0UL,
                spawnBounds = new AABB { minX = -35.0f, maxX = -5.0f, minY = -15.0f, maxY = 15.0f },
                useSpawnGridCells = false,
                spawnGridCols = 0,
                spawnGridRows = 0,
                spawnCellWallHalfThickness = 0.0f,
                requireWalkableSpawn = false,
                destinationBounds = new AABB { minX = 35.0f, maxX = 35.0f, minY = 0.0f, maxY = 0.0f },
                useRemovalZone = false,
                removalZoneBounds = new AABB { minX = 0.0f, maxX = 0.0f, minY = 0.0f, maxY = 0.0f },
                removalArrivalDistance = 0.0f,
                removeProbability = 0.001f,
                waitMinSeconds = 0.0f,
                waitMaxSeconds = 0.0f,
                respawnDelayMinSeconds = 0.0f,
                respawnDelayMaxSeconds = 0.0f
            });

            dynamicAgentSpawners.Add(new DynamicAgentSpawnerDefinition
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                agentType = 1,
                speed = 5.0f,
                numberToSpawn = 400,
                seed = 1UL,
                spawnBounds = new AABB { minX = 5.0f, maxX = 35.0f, minY = -15.0f, maxY = 15.0f },
                useSpawnGridCells = false,
                spawnGridCols = 0,
                spawnGridRows = 0,
                spawnCellWallHalfThickness = 0.0f,
                requireWalkableSpawn = false,
                destinationBounds = new AABB { minX = -34.0f, maxX = -34.0f, minY = 0.0f, maxY = 0.0f },
                useRemovalZone = false,
                removalZoneBounds = new AABB { minX = 0.0f, maxX = 0.0f, minY = 0.0f, maxY = 0.0f },
                removalArrivalDistance = 0.0f,
                removeProbability = 0.001f,
                waitMinSeconds = 0.0f,
                waitMaxSeconds = 0.0f,
                respawnDelayMinSeconds = 0.0f,
                respawnDelayMaxSeconds = 0.0f
            });
        }

        public void CreateRandomObstaclesScene()
        {
            randomDynamicObstaclesVisible = true;

            randomObstacleSpawners.Add(new RandomObstaclesSpawnerData
            {
                numberToSpawn = 40,
                min = new Float2(-50.0f, -50.0f),
                max = new Float2(50.0f, 50.0f),
                minSize = new Float2(0.3f, 0.3f),
                maxSize = new Float2(9.3f, 9.3f),
                seed = 2,
                randomizeRotation = false
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                center = new Float2(-20.0f, 0.0f),
                size = new Float2(30.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(35.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                center = new Float2(20.0f, 0.0f),
                size = new Float2(30.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(-34.0f, 0.0f),
                agentType = 1,
                seed = 1
            });
        }

        public void CreateRandomRotatedObstaclesScene()
        {
            randomDynamicObstaclesVisible = true;

            randomObstacleSpawners.Add(new RandomObstaclesSpawnerData
            {
                numberToSpawn = 40,
                min = new Float2(-50.0f, -50.0f),
                max = new Float2(50.0f, 50.0f),
                minSize = new Float2(0.3f, 0.3f),
                maxSize = new Float2(9.3f, 9.3f),
                seed = 2,
                randomizeRotation = true
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                center = new Float2(-20.0f, 0.0f),
                size = new Float2(30.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(35.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                center = new Float2(20.0f, 0.0f),
                size = new Float2(30.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(-34.0f, 0.0f),
                agentType = 1,
                seed = 1
            });
        }

        public void CreateSpiralScene()
        {
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(-31.8f, 12.0f),
                size = new Float3Data(5.0f, 10.0f, 86.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.1f, -28.3f),
                size = new Float3Data(65.0f, 10.0f, 5.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(32.8f, 1.2f),
                size = new Float3Data(5.0f, 10.0f, 65.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(8.8f, 30.8f),
                size = new Float3Data(48.0f, 10.0f, 5.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(-12.3f, 10.8f),
                size = new Float3Data(5.0f, 10.0f, 43.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.1f, -7.9f),
                size = new Float3Data(25.0f, 10.0f, 5.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(9.4f, 1.5f),
                size = new Float3Data(5.0f, 10.0f, 20.0f),
                isVisible = true,
                isWalkable = false
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                center = new Float2(-40.0f, 40.0f),
                size = new Float2(10.0f, 10.0f),
                numberToSpawn = 400,
                destination = new Float2(0.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                center = new Float2(0.0f, 0.0f),
                size = new Float2(10.0f, 10.0f),
                numberToSpawn = 400,
                destination = new Float2(-42.0f, 42.0f),
                agentType = 1,
                seed = 1
            });
        }

        public void CreateManualAgentControllerScene()
        {
            startsPaused = true;
            defaultShowPaths = true;
            hasManualTarget = true;
            manualTargetPosition = new Float2(-34.0f, 44.2f);

            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(25.9f, -26.8f),
                size = new Float3Data(16.7f, 2.0f, 13.3f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(1.4f, -0.1f),
                size = new Float3Data(23.3f, 2.0f, 6.7f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(-11.8f, 20.0f),
                size = new Float3Data(10.0f, 2.0f, 23.3f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(28.3f, 19.2f),
                size = new Float3Data(10.0f, 2.0f, 10.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(1.2f, -24.1f),
                size = new Float3Data(10.0f, 2.0f, 23.3f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(-25.4f, -23.1f),
                size = new Float3Data(10.0f, 2.0f, 10.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(-28.13f, -12.39f),
                size = new Float3Data(10.0f, 2.0f, 10.0f),
                isVisible = true,
                isWalkable = false
            });

            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                position = new Float2(37.7f, -42.2f),
                destination = new Float2(-34.0f, 44.2f),
                agentType = 0
            });
        }

        public void CreatePathsRenderingScene()
        {
            startsPaused = true;
            defaultShowPaths = true;
            hasManualTarget = true;
            manualTargetPosition = new Float2(-34.0f, 44.2f);

            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(25.9f, -26.8f),
                size = new Float3Data(16.7f, 2.0f, 13.3f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(1.4f, -0.1f),
                size = new Float3Data(23.3f, 2.0f, 6.7f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(-11.8f, 20.0f),
                size = new Float3Data(10.0f, 2.0f, 23.3f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(28.3f, 19.2f),
                size = new Float3Data(10.0f, 2.0f, 10.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(1.2f, -24.1f),
                size = new Float3Data(10.0f, 2.0f, 23.3f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(-25.4f, -23.1f),
                size = new Float3Data(10.0f, 2.0f, 10.0f),
                isVisible = true,
                isWalkable = false
            });

            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                position = new Float2(37.7f, -42.2f),
                destination = new Float2(-34.0f, 44.2f),
                agentType = 0
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                position = new Float2(-24.4f, -42.2f),
                destination = new Float2(-34.0f, 44.2f),
                agentType = 0
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                position = new Float2(-8.9f, -10.0f),
                destination = new Float2(-34.0f, 44.2f),
                agentType = 0
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                position = new Float2(39.0f, 17.6f),
                destination = new Float2(-34.0f, 44.2f),
                agentType = 0
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                position = new Float2(17.4f, -17.6f),
                destination = new Float2(-34.0f, 44.2f),
                agentType = 0
            });
        }

        public void CreateFileLoad()
        {
            hasManualWorldBounds = true;
            NavigationFileExport.Load(manualObstacles, ref manualWorldBounds);
        }

        public void CreateHeadOnPairScene()
        {
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                position = new Float2(-20.0f, 0.0f),
                destination = new Float2(20.0f, 0.0f),
                agentType = 0
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                position = new Float2(20.0f, 0.0f),
                destination = new Float2(-20.0f, 0.0f),
                agentType = 0
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                position = new Float2(-20.0f, 10.0f),
                destination = new Float2(20.0f, 10.0f),
                agentType = 0
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                position = new Float2(20.0f, 10.2f),
                destination = new Float2(-20.0f, 10.2f),
                agentType = 0
            });
        }

        public void CreateOpposingCorridorScene()
        {
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.0f, 8.0f),
                size = new Float3Data(70.0f, 4.0f, 4.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.0f, -8.0f),
                size = new Float3Data(70.0f, 4.0f, 4.0f),
                isVisible = true,
                isWalkable = false
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                center = new Float2(-28.0f, 0.0f),
                size = new Float2(12.0f, 9.0f),
                numberToSpawn = 40,
                destination = new Float2(30.0f, 0.0f),
                agentType = 0,
                seed = 10
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                center = new Float2(28.0f, 0.0f),
                size = new Float2(12.0f, 9.0f),
                numberToSpawn = 40,
                destination = new Float2(-30.0f, 0.0f),
                agentType = 0,
                seed = 11
            });
        }

        public void CreateBuildingDetourScene()
        {
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.0f, 0.0f),
                size = new Float3Data(30.0f, 4.0f, 6.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(-18.0f, 16.0f),
                size = new Float3Data(18.0f, 4.0f, 5.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(16.0f, -15.0f),
                size = new Float3Data(20.0f, 4.0f, 5.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(22.0f, 14.0f),
                size = new Float3Data(14.0f, 4.0f, 5.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(26.0f, 18.0f),
                size = new Float3Data(5.0f, 4.0f, 14.0f),
                isVisible = true,
                isWalkable = false
            });

            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                position = new Float2(-14.0f, -5.0f),
                destination = new Float2(-14.0f, 5.0f),
                agentType = 0
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                position = new Float2(14.0f, -5.0f),
                destination = new Float2(14.0f, 5.0f),
                agentType = 0
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                position = new Float2(-6.0f, -5.0f),
                destination = new Float2(-6.0f, 5.0f),
                agentType = 0
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                position = new Float2(6.0f, -5.0f),
                destination = new Float2(6.0f, 5.0f),
                agentType = 0
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                position = new Float2(-22.0f, 11.0f),
                destination = new Float2(-22.0f, 22.0f),
                agentType = 0
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                position = new Float2(-10.0f, 22.0f),
                destination = new Float2(10.0f, -8.0f),
                agentType = 0
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                position = new Float2(14.0f, -21.0f),
                destination = new Float2(20.0f, 8.0f),
                agentType = 0
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                position = new Float2(19.0f, 19.0f),
                destination = new Float2(34.0f, 12.0f),
                agentType = 0
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                position = new Float2(-30.0f, 0.0f),
                destination = new Float2(30.0f, 0.0f),
                agentType = 0
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                position = new Float2(0.0f, -25.0f),
                destination = new Float2(0.0f, 25.0f),
                agentType = 0
            });
        }

        public void CreateDenseCrowdCrossingScene()
        {
            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(1.0f, 0.0f, 0.0f),
                center = new Float2(-32.0f, 0.0f),
                size = new Float2(18.0f, 18.0f),
                numberToSpawn = 100,
                destination = new Float2(32.0f, 0.0f),
                agentType = 0,
                seed = 20
            });
            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                center = new Float2(32.0f, 0.0f),
                size = new Float2(18.0f, 18.0f),
                numberToSpawn = 100,
                destination = new Float2(-32.0f, 0.0f),
                agentType = 0,
                seed = 21
            });
            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.0f, 0.8f, 0.0f),
                center = new Float2(0.0f, 32.0f),
                size = new Float2(18.0f, 18.0f),
                numberToSpawn = 100,
                destination = new Float2(0.0f, -32.0f),
                agentType = 0,
                seed = 22
            });
            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(1.0f, 0.8f, 0.0f),
                center = new Float2(0.0f, -32.0f),
                size = new Float2(18.0f, 18.0f),
                numberToSpawn = 100,
                destination = new Float2(0.0f, 32.0f),
                agentType = 0,
                seed = 23
            });
        }

        public static bool DoesRectOverlapWithMargin(
            Float2 centerA,
            float halfWA,
            float halfHA,
            Float2 centerB,
            float halfWB,
            float halfHB,
            float margin)
        {
            float dx = MathUtils.Abs(centerA.x - centerB.x);
            float dy = MathUtils.Abs(centerA.y - centerB.y);
            return dx < (halfWA + halfWB + margin) && dy < (halfHA + halfHB + margin);
        }

        public void CreateLargeScaleBattlefieldScene(
            float worldHalfExtent,
            int zoneGridCols,
            int zoneGridRows,
            int agentsPerArmy,
            int scatteredObstacleCount,
            ulong obstacleSeed)
        {
            hasManualWorldBounds = true;
            manualWorldBounds = new AABB
            {
                minX = -worldHalfExtent,
                maxX = worldHalfExtent,
                minY = -worldHalfExtent,
                maxY = worldHalfExtent
            };

            List<Float2> armyKeepoutCenters = new List<Float2>();
            List<float> armyKeepoutHalfW = new List<float>();
            List<float> armyKeepoutHalfH = new List<float>();

            List<Float2> wallKeepoutCenters = new List<Float2>();
            List<float> wallKeepoutHalfW = new List<float>();
            List<float> wallKeepoutHalfH = new List<float>();

            float usableSpan = worldHalfExtent * 1.6f;
            float stepX = usableSpan / (float)zoneGridCols;
            float stepY = usableSpan / (float)zoneGridRows;
            float originX = -worldHalfExtent * 0.8f;
            float originY = -worldHalfExtent * 0.8f;

            int zoneIndex = 0;
            for (int row = 0; row < zoneGridRows; row++)
            {
                for (int col = 0; col < zoneGridCols; col++)
                {
                    float cx = originX + ((float)col + 0.5f) * stepX;
                    float cy = originY + ((float)row + 0.5f) * stepY;
                    bool horizontal = ((col + row) % 2) == 0;

                    Float2 armyACenter = horizontal ? new Float2(cx - 50.0f, cy) : new Float2(cx, cy - 50.0f);
                    Float2 armyBCenter = horizontal ? new Float2(cx + 50.0f, cy) : new Float2(cx, cy + 50.0f);
                    Float2 armyADest = horizontal ? new Float2(cx + 115.0f, cy) : new Float2(cx, cy + 115.0f);
                    Float2 armyBDest = horizontal ? new Float2(cx - 115.0f, cy) : new Float2(cx, cy - 115.0f);

                    Float3Data armyAColor = horizontal ? new Float3Data(1.0f, 0.0f, 0.0f) : new Float3Data(0.0f, 0.8f, 0.0f);
                    Float3Data armyBColor = horizontal ? new Float3Data(0.0f, 0.0f, 1.0f) : new Float3Data(1.0f, 0.8f, 0.0f);

                    manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
                    {
                        color = armyAColor,
                        center = armyACenter,
                        size = new Float2(70.0f, 70.0f),
                        numberToSpawn = agentsPerArmy,
                        destination = armyADest,
                        agentType = 0,
                        seed = 1000 + zoneIndex * 2
                    });

                    manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
                    {
                        color = armyBColor,
                        center = armyBCenter,
                        size = new Float2(70.0f, 70.0f),
                        numberToSpawn = agentsPerArmy,
                        destination = armyBDest,
                        agentType = 0,
                        seed = 1000 + zoneIndex * 2 + 1
                    });

                    armyKeepoutCenters.Add(armyACenter);
                    armyKeepoutHalfW.Add(35.0f);
                    armyKeepoutHalfH.Add(35.0f);

                    armyKeepoutCenters.Add(armyBCenter);
                    armyKeepoutHalfW.Add(35.0f);
                    armyKeepoutHalfH.Add(35.0f);

                    armyKeepoutCenters.Add(armyADest);
                    armyKeepoutHalfW.Add(10.0f);
                    armyKeepoutHalfH.Add(10.0f);

                    armyKeepoutCenters.Add(armyBDest);
                    armyKeepoutHalfW.Add(10.0f);
                    armyKeepoutHalfH.Add(10.0f);

                    Float3Data centerBastionSize = horizontal ? new Float3Data(10.0f, 4.0f, 26.0f) : new Float3Data(26.0f, 4.0f, 10.0f);
                    Float3Data wingSize = horizontal ? new Float3Data(10.0f, 4.0f, 28.0f) : new Float3Data(28.0f, 4.0f, 10.0f);

                    Float2 wingPosOffset = horizontal ? new Float2(0.0f, 44.0f) : new Float2(44.0f, 0.0f);
                    Float2 centerBastionPos = new Float2(cx, cy);
                    Float2 wingAPos = centerBastionPos - wingPosOffset;
                    Float2 wingBPos = centerBastionPos + wingPosOffset;

                    manualObstacleSpawners.Add(new ManualObstacleSpawner
                    {
                        center = centerBastionPos,
                        size = centerBastionSize,
                        isVisible = true,
                        isWalkable = false
                    });
                    manualObstacleSpawners.Add(new ManualObstacleSpawner
                    {
                        center = wingAPos,
                        size = wingSize,
                        isVisible = true,
                        isWalkable = false
                    });
                    manualObstacleSpawners.Add(new ManualObstacleSpawner
                    {
                        center = wingBPos,
                        size = wingSize,
                        isVisible = true,
                        isWalkable = false
                    });

                    wallKeepoutCenters.Add(centerBastionPos);
                    wallKeepoutHalfW.Add(centerBastionSize.x * 0.5f);
                    wallKeepoutHalfH.Add(centerBastionSize.z * 0.5f);

                    wallKeepoutCenters.Add(wingAPos);
                    wallKeepoutHalfW.Add(wingSize.x * 0.5f);
                    wallKeepoutHalfH.Add(wingSize.z * 0.5f);

                    wallKeepoutCenters.Add(wingBPos);
                    wallKeepoutHalfW.Add(wingSize.x * 0.5f);
                    wallKeepoutHalfH.Add(wingSize.z * 0.5f);

                    zoneIndex++;
                }
            }

            ManualRandom obstacleRandom = new ManualRandom(obstacleSeed);

            float scatterBound = worldHalfExtent * 0.90f;
            int maxAttempts = scatteredObstacleCount * 4;
            int placed = 0;
            int armyKeepoutsCount = armyKeepoutCenters.Count;
            int wallKeepoutsCount = wallKeepoutCenters.Count;

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                if (placed < scatteredObstacleCount)
                {
                    float ox = obstacleRandom.NextFloat(-scatterBound, scatterBound);
                    float oy = obstacleRandom.NextFloat(-scatterBound, scatterBound);
                    float ow = obstacleRandom.NextFloat(10.0f, 30.0f);
                    float oh = obstacleRandom.NextFloat(10.0f, 30.0f);
                    Float2 candCenter = new Float2(ox, oy);
                    float candHalfW = ow * 0.5f;
                    float candHalfH = oh * 0.5f;

                    bool blocked = false;
                    for (int k = 0; k < armyKeepoutsCount; k++)
                    {
                        if (!blocked && DoesRectOverlapWithMargin(
                                            candCenter,
                                            candHalfW,
                                            candHalfH,
                                            armyKeepoutCenters[k],
                                            armyKeepoutHalfW[k],
                                            armyKeepoutHalfH[k],
                                            6.0f))
                        {
                            blocked = true;
                        }
                    }

                    for (int k = 0; k < wallKeepoutsCount; k++)
                    {
                        if (!blocked && DoesRectOverlapWithMargin(
                                            candCenter,
                                            candHalfW,
                                            candHalfH,
                                            wallKeepoutCenters[k],
                                            wallKeepoutHalfW[k],
                                            wallKeepoutHalfH[k],
                                            4.0f))
                        {
                            blocked = true;
                        }
                    }

                    if (!blocked)
                    {
                        manualObstacleSpawners.Add(new ManualObstacleSpawner
                        {
                            center = candCenter,
                            size = new Float3Data(ow, 4.0f, oh),
                            isVisible = true,
                            isWalkable = false
                        });
                        placed++;
                    }
                }
            }
        }

        public void CreateLargeScale10kScene()
        {
            CreateLargeScaleBattlefieldScene(500.0f, 2, 2, 1250, 120, 7001UL);
        }

        public void CreateLargeScale20kScene()
        {
            CreateLargeScaleBattlefieldScene(1000.0f, 4, 2, 1250, 240, 9001UL);
        }

        public void CreateLargeScaleDynamicObstaclesScene()
        {
            CreateLargeScaleBattlefieldScene(500.0f, 2, 2, 125, 240, 8001UL);

            randomDynamicObstacleSpawners.Add(new RandomDynamicObstaclesSpawnerData
            {
                min = new Float2(-420.0f, -420.0f),
                max = new Float2(420.0f, 420.0f),
                minSize = new Float2(8.0f, 8.0f),
                maxSize = new Float2(20.0f, 20.0f),
                seed = 0,
                randomizeRotation = false,
                creationTimeInterval = 0.15f,
                remainingTimeMin = 1.5f,
                remainingTimeMax = 3.5f,
                creationTimePassed = 0.0f
            });
        }

        public void CreateStreamingTerrainScene()
        {
            streamingEnabled = true;
            streamingTileSize = 200.0f;
            streamingTileCols = 5;
            streamingTileRows = 5;
            streamingInitialCenter = new Float2(0.0f, 0.0f);
            streamingPanVelocity = new Float2(60.0f, 35.0f);
            streamingObstacleSeed = 99001UL;
            streamingObstaclesPerTile = 16;
            streamingObstacleMinSize = 12.0f;
            streamingObstacleMaxSize = 36.0f;
            streamingSpawnKeepoutCenter = new Float2(150.0f, 60.0f);
            streamingSpawnKeepoutHalfSize = new Float2(50.0f, 50.0f);
            streamingTargetKeepoutCenter = new Float2(460.0f, 260.0f);
            streamingTargetKeepoutHalfSize = new Float2(40.0f, 40.0f);

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.0f, 0.0f, 1.0f),
                center = streamingSpawnKeepoutCenter,
                size = new Float2(60.0f, 60.0f),
                numberToSpawn = 200,
                destination = streamingTargetKeepoutCenter,
                agentType = 0,
                seed = 42
            });
        }

        public void CreateMultiPassBattlefieldScene()
        {
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.0f, 42.0f),
                size = new Float3Data(8.0f, 4.0f, 16.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.0f, 11.0f),
                size = new Float3Data(8.0f, 4.0f, 12.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.0f, -11.0f),
                size = new Float3Data(8.0f, 4.0f, 12.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.0f, -42.0f),
                size = new Float3Data(8.0f, 4.0f, 16.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(-18.0f, 16.0f),
                size = new Float3Data(6.0f, 4.0f, 6.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(18.0f, -16.0f),
                size = new Float3Data(6.0f, 4.0f, 6.0f),
                isVisible = true,
                isWalkable = false
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.95f, 0.20f, 0.15f),
                center = new Float2(-32.0f, 0.0f),
                size = new Float2(18.0f, 36.0f),
                numberToSpawn = 220,
                destination = new Float2(34.0f, 0.0f),
                agentType = 0,
                seed = 301
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.15f, 0.35f, 0.98f),
                center = new Float2(32.0f, 0.0f),
                size = new Float2(18.0f, 36.0f),
                numberToSpawn = 220,
                destination = new Float2(-34.0f, 0.0f),
                agentType = 0,
                seed = 302
            });
        }

        public void CreateDynamicTownAndGatesScene()
        {
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.0f, 38.0f),
                size = new Float3Data(6.0f, 4.0f, 24.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.0f, 0.0f),
                size = new Float3Data(6.0f, 4.0f, 22.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.0f, -38.0f),
                size = new Float3Data(6.0f, 4.0f, 24.0f),
                isVisible = true,
                isWalkable = false
            });

            dynamicGateSpawners.Add(new DynamicGateSpawner
            {
                center = new Float2(0.0f, 18.5f),
                size = new Float3Data(6.0f, 3.5f, 11.0f),
                toggleInterval = 4.0f,
                phaseOffset = 0.0f,
                startsOpen = true
            });
            dynamicGateSpawners.Add(new DynamicGateSpawner
            {
                center = new Float2(0.0f, -18.5f),
                size = new Float3Data(6.0f, 3.5f, 11.0f),
                toggleInterval = 4.0f,
                phaseOffset = 2.0f,
                startsOpen = false
            });

            randomDynamicObstacleSpawners.Add(new RandomDynamicObstaclesSpawnerData
            {
                min = new Float2(-36.0f, -28.0f),
                max = new Float2(-10.0f, 28.0f),
                minSize = new Float2(6.0f, 6.0f),
                maxSize = new Float2(10.0f, 10.0f),
                seed = 0,
                randomizeRotation = false,
                creationTimeInterval = 2.5f,
                remainingTimeMin = 4.0f,
                remainingTimeMax = 6.0f,
                creationTimePassed = 1.2f
            });
            randomDynamicObstacleSpawners.Add(new RandomDynamicObstaclesSpawnerData
            {
                min = new Float2(10.0f, -28.0f),
                max = new Float2(36.0f, 28.0f),
                minSize = new Float2(6.0f, 6.0f),
                maxSize = new Float2(10.0f, 10.0f),
                seed = 0,
                randomizeRotation = false,
                creationTimeInterval = 2.5f,
                remainingTimeMin = 4.0f,
                remainingTimeMax = 6.0f,
                creationTimePassed = 0.0f
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.95f, 0.20f, 0.15f),
                center = new Float2(-34.0f, 0.0f),
                size = new Float2(14.0f, 34.0f),
                numberToSpawn = 90,
                destination = new Float2(34.0f, 0.0f),
                agentType = 0,
                seed = 401
            });
            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.15f, 0.35f, 0.98f),
                center = new Float2(34.0f, 0.0f),
                size = new Float2(14.0f, 34.0f),
                numberToSpawn = 90,
                destination = new Float2(-34.0f, 0.0f),
                agentType = 0,
                seed = 402
            });
            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.18f, 0.82f, 0.32f),
                center = new Float2(-22.0f, 0.0f),
                size = new Float2(16.0f, 26.0f),
                numberToSpawn = 30,
                destination = new Float2(-22.0f, 0.0f),
                agentType = 0,
                seed = 403
            });
            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.96f, 0.82f, 0.15f),
                center = new Float2(22.0f, 0.0f),
                size = new Float2(16.0f, 26.0f),
                numberToSpawn = 30,
                destination = new Float2(22.0f, 0.0f),
                agentType = 0,
                seed = 404
            });
        }

        public void CreateMixedRadiusRallyScene()
        {
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.0f, 29.0f),
                size = new Float3Data(12.0f, 4.0f, 44.0f),
                isVisible = true,
                isWalkable = false
            });
            manualObstacleSpawners.Add(new ManualObstacleSpawner
            {
                center = new Float2(0.0f, -29.0f),
                size = new Float3Data(12.0f, 4.0f, 44.0f),
                isVisible = true,
                isWalkable = false
            });

            Float3Data pillarColor = new Float3Data(0.35f, 0.35f, 0.38f);
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = pillarColor,
                position = new Float2(20.0f, 10.0f),
                destination = new Float2(20.0f, 10.0f),
                agentType = 3
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = pillarColor,
                position = new Float2(20.0f, -10.0f),
                destination = new Float2(20.0f, -10.0f),
                agentType = 3
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = pillarColor,
                position = new Float2(-20.0f, 10.0f),
                destination = new Float2(-20.0f, 10.0f),
                agentType = 3
            });
            manualAgentSpawners.Add(new ManualAgentSpawner
            {
                color = pillarColor,
                position = new Float2(-20.0f, -10.0f),
                destination = new Float2(-20.0f, -10.0f),
                agentType = 3
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.15f, 0.45f, 1.0f),
                center = new Float2(-34.0f, 14.0f),
                size = new Float2(16.0f, 16.0f),
                numberToSpawn = 80,
                destination = new Float2(30.0f, 0.0f),
                agentType = 0,
                seed = 501
            });
            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.15f, 0.45f, 1.0f),
                center = new Float2(34.0f, -18.0f),
                size = new Float2(14.0f, 14.0f),
                numberToSpawn = 40,
                destination = new Float2(-30.0f, 0.0f),
                agentType = 0,
                seed = 502
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.15f, 0.80f, 0.35f),
                center = new Float2(-34.0f, -14.0f),
                size = new Float2(16.0f, 16.0f),
                numberToSpawn = 50,
                destination = new Float2(30.0f, 0.0f),
                agentType = 2,
                seed = 503
            });
            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.15f, 0.80f, 0.35f),
                center = new Float2(34.0f, 18.0f),
                size = new Float2(14.0f, 14.0f),
                numberToSpawn = 30,
                destination = new Float2(-30.0f, 0.0f),
                agentType = 2,
                seed = 504
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.95f, 0.30f, 0.15f),
                center = new Float2(-22.0f, 0.0f),
                size = new Float2(12.0f, 16.0f),
                numberToSpawn = 35,
                destination = new Float2(30.0f, 0.0f),
                agentType = 1,
                seed = 505
            });
            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                color = new Float3Data(0.95f, 0.30f, 0.15f),
                center = new Float2(22.0f, 0.0f),
                size = new Float2(12.0f, 16.0f),
                numberToSpawn = 25,
                destination = new Float2(-30.0f, 0.0f),
                agentType = 1,
                seed = 506
            });
        }

        public void CreateInteractiveLargeScaleBattlefieldScene()
        {
            float worldHalfExtent = 100.0f;
            int zoneGridCols = 2;
            int zoneGridRows = 2;
            int agentsPerArmy = 250;
            int scatteredObstacleCount = 30;
            ulong obstacleSeed = 7701UL;

            hasManualWorldBounds = true;
            manualWorldBounds = new AABB
            {
                minX = -worldHalfExtent,
                maxX = worldHalfExtent,
                minY = -worldHalfExtent,
                maxY = worldHalfExtent
            };

            List<Float2> armyKeepoutCenters = new List<Float2>();
            List<float> armyKeepoutHalfW = new List<float>();
            List<float> armyKeepoutHalfH = new List<float>();

            List<Float2> wallKeepoutCenters = new List<Float2>();
            List<float> wallKeepoutHalfW = new List<float>();
            List<float> wallKeepoutHalfH = new List<float>();

            float usableSpan = 180.0f;
            float stepX = usableSpan / (float)zoneGridCols;
            float stepY = usableSpan / (float)zoneGridRows;
            float originX = -0.5f * usableSpan;
            float originY = -0.5f * usableSpan;

            int zoneIndex = 0;
            for (int row = 0; row < zoneGridRows; row++)
            {
                for (int col = 0; col < zoneGridCols; col++)
                {
                    float cx = originX + ((float)col + 0.5f) * stepX;
                    float cy = originY + ((float)row + 0.5f) * stepY;
                    bool horizontal = ((col + row) % 2) == 0;

                    Float2 armyACenter = horizontal ? new Float2(cx - 24.0f, cy) : new Float2(cx, cy - 24.0f);
                    Float2 armyBCenter = horizontal ? new Float2(cx + 24.0f, cy) : new Float2(cx, cy + 24.0f);
                    Float2 armyADest = horizontal ? new Float2(cx + 40.0f, cy) : new Float2(cx, cy + 40.0f);
                    Float2 armyBDest = horizontal ? new Float2(cx - 40.0f, cy) : new Float2(cx, cy - 40.0f);
                    Float2 spawnSize = horizontal ? new Float2(28.0f, 36.0f) : new Float2(36.0f, 28.0f);

                    Float3Data armyAColor = horizontal ? new Float3Data(1.0f, 0.0f, 0.0f) : new Float3Data(0.0f, 0.8f, 0.0f);
                    Float3Data armyBColor = horizontal ? new Float3Data(0.0f, 0.0f, 1.0f) : new Float3Data(1.0f, 0.8f, 0.0f);

                    manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
                    {
                        color = armyAColor,
                        center = armyACenter,
                        size = spawnSize,
                        numberToSpawn = agentsPerArmy,
                        destination = armyADest,
                        agentType = 1,
                        seed = 1000 + zoneIndex * 2
                    });

                    manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
                    {
                        color = armyBColor,
                        center = armyBCenter,
                        size = spawnSize,
                        numberToSpawn = agentsPerArmy,
                        destination = armyBDest,
                        agentType = 1,
                        seed = 1000 + zoneIndex * 2 + 1
                    });

                    armyKeepoutCenters.Add(armyACenter);
                    armyKeepoutHalfW.Add(spawnSize.x * 0.5f);
                    armyKeepoutHalfH.Add(spawnSize.y * 0.5f);

                    armyKeepoutCenters.Add(armyBCenter);
                    armyKeepoutHalfW.Add(spawnSize.x * 0.5f);
                    armyKeepoutHalfH.Add(spawnSize.y * 0.5f);

                    armyKeepoutCenters.Add(armyADest);
                    armyKeepoutHalfW.Add(6.0f);
                    armyKeepoutHalfH.Add(6.0f);

                    armyKeepoutCenters.Add(armyBDest);
                    armyKeepoutHalfW.Add(6.0f);
                    armyKeepoutHalfH.Add(6.0f);

                    Float3Data centerBastionSize = horizontal ? new Float3Data(5.0f, 4.0f, 12.0f) : new Float3Data(12.0f, 4.0f, 5.0f);
                    Float3Data wingSize = horizontal ? new Float3Data(5.0f, 4.0f, 12.0f) : new Float3Data(12.0f, 4.0f, 5.0f);

                    Float2 wingPosOffset = horizontal ? new Float2(0.0f, 21.0f) : new Float2(21.0f, 0.0f);
                    Float2 centerBastionPos = new Float2(cx, cy);
                    Float2 wingAPos = centerBastionPos - wingPosOffset;
                    Float2 wingBPos = centerBastionPos + wingPosOffset;

                    manualObstacleSpawners.Add(new ManualObstacleSpawner
                    {
                        center = centerBastionPos,
                        size = centerBastionSize,
                        isVisible = true,
                        isWalkable = false
                    });
                    manualObstacleSpawners.Add(new ManualObstacleSpawner
                    {
                        center = wingAPos,
                        size = wingSize,
                        isVisible = true,
                        isWalkable = false
                    });
                    manualObstacleSpawners.Add(new ManualObstacleSpawner
                    {
                        center = wingBPos,
                        size = wingSize,
                        isVisible = true,
                        isWalkable = false
                    });

                    wallKeepoutCenters.Add(centerBastionPos);
                    wallKeepoutHalfW.Add(centerBastionSize.x * 0.5f);
                    wallKeepoutHalfH.Add(centerBastionSize.z * 0.5f);

                    wallKeepoutCenters.Add(wingAPos);
                    wallKeepoutHalfW.Add(wingSize.x * 0.5f);
                    wallKeepoutHalfH.Add(wingSize.z * 0.5f);

                    wallKeepoutCenters.Add(wingBPos);
                    wallKeepoutHalfW.Add(wingSize.x * 0.5f);
                    wallKeepoutHalfH.Add(wingSize.z * 0.5f);

                    zoneIndex++;
                }
            }

            ManualRandom obstacleRandom = new ManualRandom();
            obstacleRandom.SetSeed(obstacleSeed);

            float scatterBound = 90.0f;
            int maxAttempts = scatteredObstacleCount * 4;
            int placed = 0;
            int armyKeepoutsCount = armyKeepoutCenters.Count;
            int wallKeepoutsCount = wallKeepoutCenters.Count;

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                if (placed < scatteredObstacleCount)
                {
                    float ox = obstacleRandom.NextFloat(-scatterBound, scatterBound);
                    float oy = obstacleRandom.NextFloat(-scatterBound, scatterBound);
                    float ow = obstacleRandom.NextFloat(6.0f, 12.0f);
                    float oh = obstacleRandom.NextFloat(6.0f, 12.0f);
                    Float2 candCenter = new Float2(ox, oy);
                    float candHalfW = ow * 0.5f;
                    float candHalfH = oh * 0.5f;

                    bool blocked = false;
                    for (int k = 0; k < armyKeepoutsCount; k++)
                    {
                        if (!blocked && DoesRectOverlapWithMargin(
                                            candCenter,
                                            candHalfW,
                                            candHalfH,
                                            armyKeepoutCenters[k],
                                            armyKeepoutHalfW[k],
                                            armyKeepoutHalfH[k],
                                            4.0f))
                        {
                            blocked = true;
                        }
                    }

                    for (int k = 0; k < wallKeepoutsCount; k++)
                    {
                        if (!blocked && DoesRectOverlapWithMargin(
                                            candCenter,
                                            candHalfW,
                                            candHalfH,
                                            wallKeepoutCenters[k],
                                            wallKeepoutHalfW[k],
                                            wallKeepoutHalfH[k],
                                            3.0f))
                        {
                            blocked = true;
                        }
                    }

                    if (!blocked)
                    {
                        manualObstacleSpawners.Add(new ManualObstacleSpawner
                        {
                            center = candCenter,
                            size = new Float3Data(ow, 4.0f, oh),
                            isVisible = true,
                            isWalkable = false
                        });
                        placed++;
                    }
                }
            }
        }

        public void CreateMazeScene()
        {
            ulong mazeSeed = 424242UL;
            int mazeCols = 11;
            int mazeRows = 11;
            float mazeCellPitch = 14.0f;
            float mazeWallThickness = 2.0f;

            float mazeHalfW = 0.5f * (float)mazeCols * mazeCellPitch;
            float mazeHalfH = 0.5f * (float)mazeRows * mazeCellPitch;
            AABB mazeBounds = new AABB
            {
                minX = -mazeHalfW,
                maxX = mazeHalfW,
                minY = -mazeHalfH,
                maxY = mazeHalfH
            };

            hasManualWorldBounds = true;
            manualWorldBounds = new AABB
            {
                minX = -115.0f,
                maxX = 115.0f,
                minY = -115.0f,
                maxY = 115.0f
            };

            AABB leftEscapeBounds = new AABB
            {
                minX = -109.0f,
                maxX = -85.0f,
                minY = -70.0f,
                maxY = 70.0f
            };
            AABB rightEscapeBounds = new AABB
            {
                minX = 85.0f,
                maxX = 109.0f,
                minY = -70.0f,
                maxY = 70.0f
            };

            AABB leftRemovalZone = new AABB
            {
                minX = -125.0f,
                maxX = -mazeHalfW,
                minY = -125.0f,
                maxY = 125.0f
            };
            AABB rightRemovalZone = new AABB
            {
                minX = mazeHalfW,
                maxX = 125.0f,
                minY = -125.0f,
                maxY = 125.0f
            };

            float waitMinSeconds = 2.5f;
            float waitMaxSeconds = 5.0f;
            float respawnDelayMinSeconds = 0.4f;
            float respawnDelayMaxSeconds = 1.2f;

            MazeGrid mazeGrid = new MazeGrid();
            MazeGenerator.GenerateRandomizedDfs(
                mazeCols,
                mazeRows,
                mazeSeed,
                mazeCols / 2,
                mazeRows / 2,
                mazeGrid);

            MazeGenerator.OpenPerimeterExit(mazeGrid, MazeGenerator.SIDE_LEFT, 2);
            MazeGenerator.OpenPerimeterExit(mazeGrid, MazeGenerator.SIDE_LEFT, 8);
            MazeGenerator.OpenPerimeterExit(mazeGrid, MazeGenerator.SIDE_RIGHT, 2);
            MazeGenerator.OpenPerimeterExit(mazeGrid, MazeGenerator.SIDE_RIGHT, 8);

            Float2 origin = new Float2(mazeBounds.minX, mazeBounds.minY);
            List<MazeWallRectangle> wallRectangles = new List<MazeWallRectangle>();
            MazeGenerator.BuildMergedWallRectangles(
                mazeGrid,
                origin,
                mazeCellPitch,
                mazeWallThickness,
                wallRectangles);

            float wallHeight = 4.0f;
            int wallCount = wallRectangles.Count;
            for (int i = 0; i < wallCount; i++)
            {
                manualObstacleSpawners.Add(new ManualObstacleSpawner
                {
                    center = wallRectangles[i].center,
                    size = new Float3Data(wallRectangles[i].size.x, wallHeight, wallRectangles[i].size.y),
                    isVisible = true,
                    isWalkable = false
                });
            }

            float wallHalfThickness = 0.5f * mazeWallThickness;

            dynamicAgentSpawners.Add(new DynamicAgentSpawnerDefinition
            {
                color = new Float3Data(0.15f, 0.45f, 1.0f),
                agentType = 0,
                speed = 5.0f,
                numberToSpawn = 30,
                seed = mazeSeed + 1001UL,
                spawnBounds = mazeBounds,
                useSpawnGridCells = true,
                spawnGridCols = mazeCols,
                spawnGridRows = mazeRows,
                spawnCellWallHalfThickness = wallHalfThickness,
                requireWalkableSpawn = true,
                destinationBounds = leftEscapeBounds,
                useRemovalZone = true,
                removalZoneBounds = leftRemovalZone,
                removalArrivalDistance = 4.0f,
                removeProbability = 0.0f,
                waitMinSeconds = waitMinSeconds,
                waitMaxSeconds = waitMaxSeconds,
                respawnDelayMinSeconds = respawnDelayMinSeconds,
                respawnDelayMaxSeconds = respawnDelayMaxSeconds
            });
            dynamicAgentSpawners.Add(new DynamicAgentSpawnerDefinition
            {
                color = new Float3Data(0.12f, 0.78f, 0.85f),
                agentType = 2,
                speed = 5.0f,
                numberToSpawn = 25,
                seed = mazeSeed + 1002UL,
                spawnBounds = mazeBounds,
                useSpawnGridCells = true,
                spawnGridCols = mazeCols,
                spawnGridRows = mazeRows,
                spawnCellWallHalfThickness = wallHalfThickness,
                requireWalkableSpawn = true,
                destinationBounds = leftEscapeBounds,
                useRemovalZone = true,
                removalZoneBounds = leftRemovalZone,
                removalArrivalDistance = 4.0f,
                removeProbability = 0.0f,
                waitMinSeconds = waitMinSeconds,
                waitMaxSeconds = waitMaxSeconds,
                respawnDelayMinSeconds = respawnDelayMinSeconds,
                respawnDelayMaxSeconds = respawnDelayMaxSeconds
            });
            dynamicAgentSpawners.Add(new DynamicAgentSpawnerDefinition
            {
                color = new Float3Data(0.32f, 0.30f, 0.92f),
                agentType = 1,
                speed = 5.0f,
                numberToSpawn = 25,
                seed = mazeSeed + 1003UL,
                spawnBounds = mazeBounds,
                useSpawnGridCells = true,
                spawnGridCols = mazeCols,
                spawnGridRows = mazeRows,
                spawnCellWallHalfThickness = wallHalfThickness,
                requireWalkableSpawn = true,
                destinationBounds = leftEscapeBounds,
                useRemovalZone = true,
                removalZoneBounds = leftRemovalZone,
                removalArrivalDistance = 4.0f,
                removeProbability = 0.0f,
                waitMinSeconds = waitMinSeconds,
                waitMaxSeconds = waitMaxSeconds,
                respawnDelayMinSeconds = respawnDelayMinSeconds,
                respawnDelayMaxSeconds = respawnDelayMaxSeconds
            });

            dynamicAgentSpawners.Add(new DynamicAgentSpawnerDefinition
            {
                color = new Float3Data(1.0f, 0.50f, 0.12f),
                agentType = 0,
                speed = 5.0f,
                numberToSpawn = 30,
                seed = mazeSeed + 1004UL,
                spawnBounds = mazeBounds,
                useSpawnGridCells = true,
                spawnGridCols = mazeCols,
                spawnGridRows = mazeRows,
                spawnCellWallHalfThickness = wallHalfThickness,
                requireWalkableSpawn = true,
                destinationBounds = rightEscapeBounds,
                useRemovalZone = true,
                removalZoneBounds = rightRemovalZone,
                removalArrivalDistance = 4.0f,
                removeProbability = 0.0f,
                waitMinSeconds = waitMinSeconds,
                waitMaxSeconds = waitMaxSeconds,
                respawnDelayMinSeconds = respawnDelayMinSeconds,
                respawnDelayMaxSeconds = respawnDelayMaxSeconds
            });
            dynamicAgentSpawners.Add(new DynamicAgentSpawnerDefinition
            {
                color = new Float3Data(0.95f, 0.80f, 0.15f),
                agentType = 2,
                speed = 5.0f,
                numberToSpawn = 25,
                seed = mazeSeed + 1005UL,
                spawnBounds = mazeBounds,
                useSpawnGridCells = true,
                spawnGridCols = mazeCols,
                spawnGridRows = mazeRows,
                spawnCellWallHalfThickness = wallHalfThickness,
                requireWalkableSpawn = true,
                destinationBounds = rightEscapeBounds,
                useRemovalZone = true,
                removalZoneBounds = rightRemovalZone,
                removalArrivalDistance = 4.0f,
                removeProbability = 0.0f,
                waitMinSeconds = waitMinSeconds,
                waitMaxSeconds = waitMaxSeconds,
                respawnDelayMinSeconds = respawnDelayMinSeconds,
                respawnDelayMaxSeconds = respawnDelayMaxSeconds
            });
            dynamicAgentSpawners.Add(new DynamicAgentSpawnerDefinition
            {
                color = new Float3Data(0.92f, 0.22f, 0.18f),
                agentType = 1,
                speed = 5.0f,
                numberToSpawn = 25,
                seed = mazeSeed + 1006UL,
                spawnBounds = mazeBounds,
                useSpawnGridCells = true,
                spawnGridCols = mazeCols,
                spawnGridRows = mazeRows,
                spawnCellWallHalfThickness = wallHalfThickness,
                requireWalkableSpawn = true,
                destinationBounds = rightEscapeBounds,
                useRemovalZone = true,
                removalZoneBounds = rightRemovalZone,
                removalArrivalDistance = 4.0f,
                removeProbability = 0.0f,
                waitMinSeconds = waitMinSeconds,
                waitMaxSeconds = waitMaxSeconds,
                respawnDelayMinSeconds = respawnDelayMinSeconds,
                respawnDelayMaxSeconds = respawnDelayMaxSeconds
            });
        }

        public void Reset()
        {
            manualObstacleSpawners.Clear();
            dynamicGateSpawners.Clear();
            chainedObstacleSpawners.Clear();
            randomDynamicObstacleSpawners.Clear();
            randomObstacleSpawners.Clear();
            manualAgentSpawners.Clear();
            manualAgentRectangularSpawners.Clear();
            manualAgentCircularSpawners.Clear();
            dynamicAgentSpawners.Clear();
            randomDynamicObstacles.Clear();
            manualObstacles.Clear();
            hasManualWorldBounds = false;
            startsPaused = false;
            defaultShowPaths = false;
            defaultShowObstacles = true;
            hasManualTarget = false;
            manualTargetPosition = new Float2(0.0f, 0.0f);
            streamingEnabled = false;
            streamingTileSize = 200.0f;
            streamingTileCols = 5;
            streamingTileRows = 5;
            streamingPanVelocity = new Float2(0.0f, 0.0f);
            streamingInitialCenter = new Float2(0.0f, 0.0f);
            streamingObstacleSeed = 99001UL;
            streamingObstaclesPerTile = 16;
            streamingObstacleMinSize = 12.0f;
            streamingObstacleMaxSize = 36.0f;
            streamingSpawnKeepoutCenter = new Float2(0.0f, 0.0f);
            streamingSpawnKeepoutHalfSize = new Float2(0.0f, 0.0f);
            streamingTargetKeepoutCenter = new Float2(0.0f, 0.0f);
            streamingTargetKeepoutHalfSize = new Float2(0.0f, 0.0f);
        }
    }
}
