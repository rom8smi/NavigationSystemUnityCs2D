using System.Collections.Generic;
using GenericCode;
using TriangulationNavigation;

namespace HeadlessSimulation
{
    public class NavigationTestsScene
    {
        public List<ManualObstacleSpawner> manualObstacleSpawners;
        public List<ChainedObstacleSpawner> chainedObstacleSpawners;
        public List<RandomDynamicObstaclesSpawnerData> randomDynamicObstacleSpawners;
        public List<RandomObstaclesSpawnerData> randomObstacleSpawners;
        public List<ManualAgentSpawner> manualAgentSpawners;
        public List<ManualAgentRectangularSpawner> manualAgentRectangularSpawners;
        public List<ManualAgentCircularSpawner> manualAgentCircularSpawners;
        public List<RandomDynamicAgentsSpawnerData> randomDynamicAgentSpawners;
        public List<RandomDynamicObstacleData> randomDynamicObstacles;
        public List<RandomDynamicAgentData> randomDynamicAgents;
        public List<Obstacle> manualObstacles;
        public bool randomDynamicObstaclesVisible;
        public bool hasManualWorldBounds;
        public AABB manualWorldBounds;

        public NavigationTestsScene()
        {
            manualObstacleSpawners = new List<ManualObstacleSpawner>();
            chainedObstacleSpawners = new List<ChainedObstacleSpawner>();
            randomDynamicObstacleSpawners = new List<RandomDynamicObstaclesSpawnerData>();
            randomObstacleSpawners = new List<RandomObstaclesSpawnerData>();
            manualAgentSpawners = new List<ManualAgentSpawner>();
            manualAgentRectangularSpawners = new List<ManualAgentRectangularSpawner>();
            manualAgentCircularSpawners = new List<ManualAgentCircularSpawner>();
            randomDynamicAgentSpawners = new List<RandomDynamicAgentsSpawnerData>();
            randomDynamicObstacles = new List<RandomDynamicObstacleData>();
            randomDynamicAgents = new List<RandomDynamicAgentData>();
            manualObstacles = new List<Obstacle>();
            randomDynamicObstaclesVisible = false;
            hasManualWorldBounds = false;
        }

        public void CreateSceneProperties(int currentSceneIndex)
        {
            hasManualWorldBounds = false;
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
            else if (currentSceneIndex == NavigationTestsSceneIndices.FILE_LOAD)
            {
                CreateFileLoad();
            }
            else
            {
                CreateBlockedDestinationScene();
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
                center = new Float2(-40.0f, 0.0f),
                size = new Float2(40.0f, 40.0f),
                numberToSpawn = 400,
                destination = new Float2(35.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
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
                center = new Float2(-40.0f, 0.0f),
                size = new Float2(40.0f, 40.0f),
                numberToSpawn = 400,
                destination = new Float2(35.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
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
                center = new Float2(0.0f, 0.0f),
                radius = 40.0f,
                numberToSpawn = 400,
                setDestinationOppositeInCircle = true,
                agentType = 0,
                seed = 0
            });

            manualAgentCircularSpawners.Add(new ManualAgentCircularSpawner
            {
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
            chainedObstacleSpawners.Add(new ChainedObstacleSpawner
            {
                start = new Float2(0.0f, 50.0f),
                numberToSpawn = 300,
                obstacleSize = 0.3f,
                chainDirection = new Float2(0.0f, -1.0f),
                isVisible = false,
                useAdditionalOffset = true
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
                center = new Float2(0.0f, 0.0f),
                size = new Float2(10.0f, 10.0f),
                numberToSpawn = 100,
                destination = new Float2(-42.0f, 42.0f),
                agentType = 1,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                center = new Float2(-40.0f, 40.0f),
                size = new Float2(10.0f, 10.0f),
                numberToSpawn = 100,
                destination = new Float2(40.0f, -40.0f),
                agentType = 0,
                seed = 1
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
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
                center = new Float2(-20.0f, 0.0f),
                size = new Float2(30.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(35.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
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
                center = new Float2(-20.0f, 0.0f),
                size = new Float2(30.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(35.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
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
                center = new Float2(-30.0f, 0.0f),
                size = new Float2(15.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(35.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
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

            List<ManualAgentRectangularSpawner> innerSpawners = new List<ManualAgentRectangularSpawner>();
            innerSpawners.Add(new ManualAgentRectangularSpawner
            {
                center = new Float2(-20.0f, 0.0f),
                size = new Float2(30.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(35.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            innerSpawners.Add(new ManualAgentRectangularSpawner
            {
                center = new Float2(20.0f, 0.0f),
                size = new Float2(30.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(-34.0f, 0.0f),
                agentType = 1,
                seed = 1
            });

            randomDynamicAgentSpawners.Add(new RandomDynamicAgentsSpawnerData
            {
                manualAgentRectangularSpawners = innerSpawners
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
                center = new Float2(-20.0f, 0.0f),
                size = new Float2(30.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(35.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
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
                center = new Float2(-20.0f, 0.0f),
                size = new Float2(30.0f, 30.0f),
                numberToSpawn = 400,
                destination = new Float2(35.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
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
                center = new Float2(-40.0f, 40.0f),
                size = new Float2(10.0f, 10.0f),
                numberToSpawn = 400,
                destination = new Float2(0.0f, 0.0f),
                agentType = 0,
                seed = 0
            });

            manualAgentRectangularSpawners.Add(new ManualAgentRectangularSpawner
            {
                center = new Float2(0.0f, 0.0f),
                size = new Float2(10.0f, 10.0f),
                numberToSpawn = 400,
                destination = new Float2(-42.0f, 42.0f),
                agentType = 1,
                seed = 1
            });
        }

        public void CreateFileLoad()
        {
            hasManualWorldBounds = true;
            NavigationFileExport.Load(manualObstacles, ref manualWorldBounds);
        }

        public void Reset()
        {
            manualObstacleSpawners.Clear();
            chainedObstacleSpawners.Clear();
            randomDynamicObstacleSpawners.Clear();
            randomObstacleSpawners.Clear();
            manualAgentSpawners.Clear();
            manualAgentRectangularSpawners.Clear();
            manualAgentCircularSpawners.Clear();
            randomDynamicAgentSpawners.Clear();
            randomDynamicObstacles.Clear();
            randomDynamicAgents.Clear();
            manualObstacles.Clear();
            hasManualWorldBounds = false;
        }
    }
}
