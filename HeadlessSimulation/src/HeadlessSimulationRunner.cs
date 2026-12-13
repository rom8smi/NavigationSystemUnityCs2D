using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using GenericCode;
using TriangulationNavigation;

namespace HeadlessSimulation
{
    public class HeadlessSimulationRunner
    {
        static volatile bool stopRequested = false;

        static readonly string[] sceneEntryNames = new string[]
        {
            "blocked_destination",
            "blocked_destination_with_bridge",
            "central_passage",
            "chained_obstacles",
            "circles",
            "rectangle_spawners",
            "rectangle_spawners_circle_obstacles",
            "rectangle_spawners_with_obstacles",
            "random_dynamic_obstacles",
            "random_obstacles",
            "random_rotated_obstacles",
            "spiral",
            "manual_agent_controller",
            "paths_rendering"
        };

        static readonly int[] sceneEntryIndices = new int[]
        {
            NavigationTestsSceneIndices.BLOCKED_DESTINATION,
            NavigationTestsSceneIndices.BLOCKED_DESTINATION_WITH_BRIDGE,
            NavigationTestsSceneIndices.CENTRAL_PASSAGE,
            NavigationTestsSceneIndices.CHAINED_OBSTACLES,
            NavigationTestsSceneIndices.CIRCLES,
            NavigationTestsSceneIndices.RECTANGLE_SPAWNERS,
            NavigationTestsSceneIndices.RECTANGLE_SPAWNERS_CIRCLE_OBSTACLES,
            NavigationTestsSceneIndices.RECTANGLE_SPAWNERS_WITH_OBSTACLES,
            NavigationTestsSceneIndices.RANDOM_DYNAMIC_OBSTACLES,
            NavigationTestsSceneIndices.RANDOM_OBSTACLES,
            NavigationTestsSceneIndices.RANDOM_ROTATED_OBSTACLES,
            NavigationTestsSceneIndices.SPIRAL,
            NavigationTestsSceneIndices.MANUAL_AGENT_CONTROLLER,
            NavigationTestsSceneIndices.PATHS_RENDERING
        };

        public static bool TryResolveSceneIndices(
            string sceneName,
            List<int> outSceneIndices,
            List<string> outSceneNames)
        {
            outSceneIndices.Clear();
            outSceneNames.Clear();

            int entryCount = sceneEntryNames.Length;
            int benchmarkCount = 12;
            if (sceneName == "all")
            {
                for (int i = 0; i < benchmarkCount; i++)
                {
                    outSceneIndices.Add(sceneEntryIndices[i]);
                    outSceneNames.Add(sceneEntryNames[i]);
                }
                return true;
            }

            for (int i = 0; i < entryCount; i++)
            {
                if (sceneName == sceneEntryNames[i])
                {
                    outSceneIndices.Add(sceneEntryIndices[i]);
                    outSceneNames.Add(sceneEntryNames[i]);
                    return true;
                }
            }

            return false;
        }

        public int Run(HeadlessSimulationConfig config)
        {
            stopRequested = false;
            Console.CancelKeyPress += (sender, eventArgs) =>
            {
                stopRequested = true;
                eventArgs.Cancel = true;
            };

            List<int> sceneIndices = new List<int>();
            List<string> sceneNames = new List<string>();
            if (!TryResolveSceneIndices(config.sceneName, sceneIndices, sceneNames))
            {
                Console.Error.WriteLine($"Unknown scene '{config.sceneName}'. Run with --help to see valid scene names.");
                return 1;
            }

            string absoluteOutputDirectory = System.IO.Path.GetFullPath(config.outputDirectory);
            string absoluteParitySummaryPath = "";
            if (config.paritySummaryPath.Length > 0)
            {
                absoluteParitySummaryPath = System.IO.Path.GetFullPath(config.paritySummaryPath);
            }

            Directory.CreateDirectory(absoluteOutputDirectory);
            Environment.CurrentDirectory = absoluteOutputDirectory;

            ManualRandom.SetFixedTimeSeed(config.useFixedSeed, config.seed);
            GenericCode.Debug.writeToFile = true;
            GenericCode.Debug.logFilePath = "debug.log";
            if (config.verbosePrints)
            {
                GenericCode.Debug.logCallback = Console.WriteLine;
            }
            GenericCode.Debug.Clear();

            Console.WriteLine("=== NavigationSystemUnityCs2D Headless Simulation ===");
            if (config.configFilePath.Length > 0)
            {
                Console.WriteLine($"Config          : {config.configFilePath}");
            }
            Console.WriteLine($"Output dir      : {absoluteOutputDirectory}");
            Console.WriteLine($"Scene           : {config.sceneName} ({sceneIndices.Count} scene{(sceneIndices.Count == 1 ? "" : "s")})");
            Console.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                "Steps / Delta   : {0} steps/scene @ {1:F6}s ({2:F2}s simulated/scene)",
                config.totalSteps,
                config.delta,
                config.totalSteps * config.delta));
            Console.WriteLine("RNG Seed        : " + (config.useFixedSeed ? config.seed.ToString(CultureInfo.InvariantCulture) : "wall-clock"));
            Console.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                "Measurements    : DebugAgentsMover={0} (every {1}), DebugNavMeshCreate={2}",
                config.exportDebugAgentsMover ? "ON" : "OFF",
                config.debugAgentsMoverInterval,
                config.exportDebugNavMesh ? "ON" : "OFF"));
            Console.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                "CPU budget      : {0:F0}% | Progress interval: {1:F2}s",
                config.cpuBudget * 100.0f,
                config.reportIntervalSeconds));

            Stopwatch startupStopwatch = Stopwatch.StartNew();

            List<AgentType> agentTypes = new List<AgentType>
            {
                // 0 Small dynamic agent
                new AgentType
                {
                    radius = 0.5f,
                    isStatic = false,
                    speed = 5.0f,
                    softLocalAvoidance = false
                },
                // 1 Large dynamic agent
                new AgentType
                {
                    radius = 0.7f,
                    isStatic = false,
                    speed = 5.0f,
                    softLocalAvoidance = false
                },
                // 2 Medium dynamic agent
                new AgentType
                {
                    radius = 0.6f,
                    isStatic = false,
                    speed = 5.0f,
                    softLocalAvoidance = false
                },
                // 3 Circular static obstacle
                new AgentType
                {
                    radius = 2.0f,
                    isStatic = true,
                    speed = 0.0f,
                    softLocalAvoidance = false
                }
            };

            NavigationSystem navigationSystem = new NavigationSystem();
            navigationSystem.Ready(agentTypes, true);

            NavigationTestsSystem navigationTestsSystem = new NavigationTestsSystem();
            navigationTestsSystem.Ready();
            navigationTestsSystem.ApplyInitialScene(navigationSystem);

            startupStopwatch.Stop();
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "Engine ready    : {0:F2} ms", startupStopwatch.Elapsed.TotalMilliseconds));

            int totalRequestedSteps = config.totalSteps * sceneIndices.Count;

            if (config.exportDebugAgentsMover)
            {
                navigationSystem.useDebugAgentsMover = true;
                navigationSystem.debugAgentsMover.Ready();
                navigationSystem.debugAgentsMover.debugCount = config.debugAgentsMoverInterval;
                navigationSystem.debugAgentsMover.numberOfDebugStepsToFinish =
                    (totalRequestedSteps / config.debugAgentsMoverInterval) + 2;
            }
            else
            {
                navigationSystem.useDebugAgentsMover = false;
            }

            bool enableDebugNavMesh = config.exportDebugNavMesh || config.paritySummaryPath.Length > 0;
            if (enableDebugNavMesh)
            {
                navigationSystem.useDebugNavMesh = true;
                navigationSystem.debugNavMesh.Ready(true);
            }
            else
            {
                navigationSystem.useDebugNavMesh = false;
            }

            StringBuilder parityJson = new StringBuilder();
            if (config.paritySummaryPath.Length > 0)
            {
                parityJson.AppendLine("{");
                parityJson.AppendLine("  \"engine\": \"csharp\",");
                parityJson.AppendLine($"  \"seed\": {config.seed.ToString(CultureInfo.InvariantCulture)},");
                parityJson.AppendLine(string.Format(CultureInfo.InvariantCulture, "  \"delta\": {0:F6},", config.delta));
                parityJson.AppendLine($"  \"steps_per_scene\": {config.totalSteps.ToString(CultureInfo.InvariantCulture)},");
                parityJson.AppendLine("  \"scenes\": [");
            }
            int totalFailedEdgesConstrainedTests = 0;

            Stopwatch simulationStopwatch = Stopwatch.StartNew();
            int completedStepsTotal = 0;
            double totalTickMsSum = 0.0;
            double overallTickMsMax = 0.0;
            string terminationReason = "completed";

            int sceneCount = sceneIndices.Count;
            for (int s = 0; s < sceneCount; s++)
            {
                if (stopRequested)
                {
                    terminationReason = "signal";
                    break;
                }

                int sceneFailedBefore = navigationSystem.debugNavMesh.failedEdgesConstrainedTestsCount;
                Stopwatch sceneLoadStopwatch = Stopwatch.StartNew();
                navigationTestsSystem.SetSceneToLoad(sceneIndices[s], navigationSystem);
                sceneLoadStopwatch.Stop();

                Console.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "[Scene {0}/{1}: {2}] loaded in {3:F2} ms | agents={4} obstacles={5} triangles={6}",
                    s + 1,
                    sceneCount,
                    sceneNames[s],
                    sceneLoadStopwatch.Elapsed.TotalMilliseconds,
                    navigationSystem.agents.Count,
                    navigationSystem.obstacles.Count,
                    navigationSystem.navMesh.allTriangles.Count));

                Stopwatch sceneSimStopwatch = Stopwatch.StartNew();
                double lastReportSeconds = 0.0;
                int sceneCompletedSteps = 0;
                int windowSteps = 0;
                double windowTickMsSum = 0.0;
                double windowTickMsMax = 0.0;
                double sceneTickMsSum = 0.0;
                double throttleWorkMs = 0.0;

                for (int step = 0; step < config.totalSteps; step++)
                {
                    if (stopRequested)
                    {
                        terminationReason = "signal";
                        break;
                    }
                    if (config.maxWallSeconds > 0.0f &&
                        simulationStopwatch.Elapsed.TotalSeconds >= config.maxWallSeconds)
                    {
                        terminationReason = "max_wall_seconds";
                        break;
                    }

                    Stopwatch tickStopwatch = Stopwatch.StartNew();
                    navigationSystem.Update(config.delta);
                    navigationTestsSystem.Process(navigationSystem, config.delta);
                    tickStopwatch.Stop();

                    double tickMs = tickStopwatch.Elapsed.TotalMilliseconds;
                    completedStepsTotal++;
                    sceneCompletedSteps++;
                    windowSteps++;
                    windowTickMsSum += tickMs;
                    sceneTickMsSum += tickMs;
                    totalTickMsSum += tickMs;
                    if (tickMs > windowTickMsMax)
                    {
                        windowTickMsMax = tickMs;
                    }
                    if (tickMs > overallTickMsMax)
                    {
                        overallTickMsMax = tickMs;
                    }

                    double elapsedWall = sceneSimStopwatch.Elapsed.TotalSeconds;
                    if (elapsedWall - lastReportSeconds >= config.reportIntervalSeconds)
                    {
                        double progressPercent = (100.0 * sceneCompletedSteps) / config.totalSteps;
                        double simulatedSeconds = sceneCompletedSteps * (double)config.delta;
                        double speedup = elapsedWall > 0.0001 ? (simulatedSeconds / elapsedWall) : 0.0;
                        double averageTickMs = windowSteps > 0 ? (windowTickMsSum / windowSteps) : 0.0;

                        Console.WriteLine(string.Format(
                            CultureInfo.InvariantCulture,
                            "  [{0,5:F1}%] step {1}/{2} | sim={3:F1}s wall={4:F1}s ({5:F2}x) | tick avg={6:F2}ms max={7:F2}ms | agents={8} obstacles={9}",
                            progressPercent,
                            sceneCompletedSteps,
                            config.totalSteps,
                            simulatedSeconds,
                            elapsedWall,
                            speedup,
                            averageTickMs,
                            windowTickMsMax,
                            navigationSystem.agents.Count,
                            navigationSystem.obstacles.Count));

                        lastReportSeconds = elapsedWall;
                        windowSteps = 0;
                        windowTickMsSum = 0.0;
                        windowTickMsMax = 0.0;
                    }

                    if (config.cpuBudget < 0.999f)
                    {
                        throttleWorkMs += tickMs;
                        if (throttleWorkMs >= 2.0)
                        {
                            double budget = config.cpuBudget;
                            double sleepMs = throttleWorkMs * ((1.0 - budget) / budget);
                            if (sleepMs < 0.5)
                            {
                                sleepMs = 0.5;
                            }
                            if (sleepMs > 50.0)
                            {
                                sleepMs = 50.0;
                            }
                            Thread.Sleep((int)sleepMs);
                            throttleWorkMs = 0.0;
                        }
                    }
                }

                double sceneAvgTickMs = sceneCompletedSteps > 0 ? (sceneTickMsSum / sceneCompletedSteps) : 0.0;
                int sceneFailedAfter = navigationSystem.debugNavMesh.failedEdgesConstrainedTestsCount;
                int sceneFailedDelta = sceneFailedAfter - sceneFailedBefore;
                totalFailedEdgesConstrainedTests = sceneFailedAfter;

                if (config.paritySummaryPath.Length > 0)
                {
                    int finalAgentsCount = navigationSystem.agents.Count;
                    double positionSumX = 0.0;
                    double positionSumY = 0.0;
                    for (int ai = 0; ai < finalAgentsCount; ai++)
                    {
                        positionSumX += navigationSystem.agentPositions[ai].x;
                        positionSumY += navigationSystem.agentPositions[ai].y;
                    }

                    if (s > 0)
                    {
                        parityJson.AppendLine(",");
                    }
                    parityJson.AppendLine("    {");
                    parityJson.AppendLine($"      \"scene\": \"{sceneNames[s]}\",");
                    parityJson.AppendLine($"      \"steps\": {sceneCompletedSteps.ToString(CultureInfo.InvariantCulture)},");
                    parityJson.AppendLine($"      \"all_points_count\": {navigationSystem.navMesh.allPoints.Count.ToString(CultureInfo.InvariantCulture)},");
                    parityJson.AppendLine($"      \"all_triangles_count\": {navigationSystem.navMesh.allTriangles.Count.ToString(CultureInfo.InvariantCulture)},");
                    parityJson.AppendLine($"      \"walkable_triangles_count\": {navigationSystem.navMesh.walkableTriangles.Count.ToString(CultureInfo.InvariantCulture)},");
                    parityJson.AppendLine($"      \"all_edges_count\": {navigationSystem.navMesh.allEdges.Count.ToString(CultureInfo.InvariantCulture)},");
                    parityJson.AppendLine($"      \"obstacles_count\": {navigationSystem.obstacles.Count.ToString(CultureInfo.InvariantCulture)},");
                    parityJson.AppendLine($"      \"agents_count\": {finalAgentsCount.ToString(CultureInfo.InvariantCulture)},");
                    parityJson.AppendLine($"      \"failed_edges_constrained_tests_count\": {sceneFailedDelta.ToString(CultureInfo.InvariantCulture)},");
                    parityJson.AppendLine(string.Format(CultureInfo.InvariantCulture, "      \"position_sum_x\": {0:F6},", positionSumX));
                    parityJson.AppendLine(string.Format(CultureInfo.InvariantCulture, "      \"position_sum_y\": {0:F6},", positionSumY));
                    parityJson.Append("      \"sample_positions\": [");
                    int sampleCount = finalAgentsCount < 10 ? finalAgentsCount : 10;
                    for (int ai = 0; ai < sampleCount; ai++)
                    {
                        if (ai > 0)
                        {
                            parityJson.Append(", ");
                        }
                        parityJson.Append(string.Format(
                            CultureInfo.InvariantCulture,
                            "[{0:F6}, {1:F6}]",
                            navigationSystem.agentPositions[ai].x,
                            navigationSystem.agentPositions[ai].y));
                    }
                    parityJson.AppendLine("]");
                    parityJson.Append("    }");
                }

                Console.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "  -> {0} finished: {1}/{2} steps | avg_tick={3:F3}ms | final agents={4} obstacles={5} triangles={6}",
                    sceneNames[s],
                    sceneCompletedSteps,
                    config.totalSteps,
                    sceneAvgTickMs,
                    navigationSystem.agents.Count,
                    navigationSystem.obstacles.Count,
                    navigationSystem.navMesh.allTriangles.Count));

                if (terminationReason != "completed")
                {
                    break;
                }
            }

            if (config.exportDebugAgentsMover)
            {
                navigationSystem.debugAgentsMover.file.Close();
            }

            double totalWallSeconds = simulationStopwatch.Elapsed.TotalSeconds;
            double totalSimulatedSeconds = completedStepsTotal * (double)config.delta;
            double averageTickMsFinal = completedStepsTotal > 0 ? (totalTickMsSum / completedStepsTotal) : 0.0;
            double overallSpeedup = totalWallSeconds > 0.0001 ? (totalSimulatedSeconds / totalWallSeconds) : 0.0;

            Console.WriteLine($"=== Simulation Finished ({terminationReason}) ===");
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "Completed steps : {0} / {1} ({2:F2}s simulated)", completedStepsTotal, totalRequestedSteps, totalSimulatedSeconds));
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "Wall time       : {0:F2}s ({1:F2}x realtime)", totalWallSeconds, overallSpeedup));
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "Tick timing     : avg={0:F3} ms | max={1:F3} ms", averageTickMsFinal, overallTickMsMax));
            Console.WriteLine($"Final state     : agents={navigationSystem.agents.Count} obstacles={navigationSystem.obstacles.Count} triangles={navigationSystem.navMesh.allTriangles.Count}");
            if (config.exportDebugAgentsMover)
            {
                Console.WriteLine($"Exported        : {System.IO.Path.Combine(absoluteOutputDirectory, "DebugAgentsMover.dat")}");
            }
            if (config.exportDebugNavMesh)
            {
                Console.WriteLine($"Exported        : {System.IO.Path.Combine(absoluteOutputDirectory, "DebugNavMeshCreate.dat")}");
            }
            Console.WriteLine($"Log             : {System.IO.Path.Combine(absoluteOutputDirectory, "debug.log")}");

            if (config.paritySummaryPath.Length > 0)
            {
                parityJson.AppendLine();
                parityJson.AppendLine("  ],");
                parityJson.AppendLine($"  \"total_failed_edges_constrained_tests_count\": {totalFailedEdgesConstrainedTests.ToString(CultureInfo.InvariantCulture)}");
                parityJson.AppendLine("}");

                string summaryDir = System.IO.Path.GetDirectoryName(absoluteParitySummaryPath);
                if (!string.IsNullOrEmpty(summaryDir))
                {
                    Directory.CreateDirectory(summaryDir);
                }
                System.IO.File.WriteAllText(absoluteParitySummaryPath, parityJson.ToString());
            }

            if (totalFailedEdgesConstrainedTests > 0)
            {
                Console.Error.WriteLine($"Constrained edge warnings: {totalFailedEdgesConstrainedTests} missing constraint edges");
                if (config.failOnConstrainedEdgeErrors)
                {
                    return 1;
                }
            }

            return 0;
        }
    }
}
