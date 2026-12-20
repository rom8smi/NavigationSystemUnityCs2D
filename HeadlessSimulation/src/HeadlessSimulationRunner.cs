using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;

namespace Rts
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
            "paths_rendering",
            "head_on_pair",
            "opposing_corridor",
            "building_detour",
            "dense_crowd_crossing",
            "large_scale_10k",
            "large_scale_20k",
            "large_scale_dynamic_obstacles",
            "streaming_terrain",
            "multi_pass_battlefield",
            "dynamic_town_and_gates",
            "mixed_radius_rally",
            "large_scale_battlefield",
            "maze"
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
            NavigationTestsSceneIndices.PATHS_RENDERING,
            NavigationTestsSceneIndices.HEAD_ON_PAIR,
            NavigationTestsSceneIndices.OPPOSING_CORRIDOR,
            NavigationTestsSceneIndices.BUILDING_DETOUR,
            NavigationTestsSceneIndices.DENSE_CROWD_CROSSING,
            NavigationTestsSceneIndices.LARGE_SCALE_10K,
            NavigationTestsSceneIndices.LARGE_SCALE_20K,
            NavigationTestsSceneIndices.LARGE_SCALE_DYNAMIC_OBSTACLES,
            NavigationTestsSceneIndices.STREAMING_TERRAIN,
            NavigationTestsSceneIndices.MULTI_PASS_BATTLEFIELD,
            NavigationTestsSceneIndices.DYNAMIC_TOWN_AND_GATES,
            NavigationTestsSceneIndices.MIXED_RADIUS_RALLY,
            NavigationTestsSceneIndices.LARGE_SCALE_BATTLEFIELD,
            NavigationTestsSceneIndices.MAZE
        };

        public static double GetPeakRssMegabytes()
        {
            using (Process proc = Process.GetCurrentProcess())
            {
                long bytes = proc.PeakWorkingSet64 > 0 ? proc.PeakWorkingSet64 : proc.WorkingSet64;
                return (double)bytes / (1024.0 * 1024.0);
            }
        }

        public static bool TryResolveSceneIndices(
            string sceneName,
            List<int> outSceneIndices,
            List<string> outSceneNames)
        {
            outSceneIndices.Clear();
            outSceneNames.Clear();

            int entryCount = sceneEntryNames.Length;
            int benchmarkCount = 12;
            int diagnosticsStart = 14;
            int diagnosticsEnd = 18;
            int stressStart = 18;
            int stressEnd = 20;

            if (sceneName == "all")
            {
                for (int i = 0; i < benchmarkCount; i++)
                {
                    outSceneIndices.Add(sceneEntryIndices[i]);
                    outSceneNames.Add(sceneEntryNames[i]);
                }
                return true;
            }
            if (sceneName == "diagnostics")
            {
                for (int i = diagnosticsStart; i < diagnosticsEnd; i++)
                {
                    outSceneIndices.Add(sceneEntryIndices[i]);
                    outSceneNames.Add(sceneEntryNames[i]);
                }
                return true;
            }
            if (sceneName == "all_with_diagnostics")
            {
                for (int i = 0; i < benchmarkCount; i++)
                {
                    outSceneIndices.Add(sceneEntryIndices[i]);
                    outSceneNames.Add(sceneEntryNames[i]);
                }
                for (int i = diagnosticsStart; i < diagnosticsEnd; i++)
                {
                    outSceneIndices.Add(sceneEntryIndices[i]);
                    outSceneNames.Add(sceneEntryNames[i]);
                }
                return true;
            }
            if (sceneName == "stress")
            {
                for (int i = stressStart; i < stressEnd; i++)
                {
                    outSceneIndices.Add(sceneEntryIndices[i]);
                    outSceneNames.Add(sceneEntryNames[i]);
                }
                return true;
            }
            if (sceneName == "showcase")
            {
                for (int i = 21; i < entryCount; i++)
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
            Rts.Debug.writeToFile = true;
            Rts.Debug.logFilePath = "debug.log";
            if (config.verbosePrints)
            {
                Rts.Debug.logCallback = Console.WriteLine;
            }
            Rts.Debug.Clear();

            bool isPerformanceMode = (config.measurementMode == "performance");
            bool isCorrectnessMode = (config.measurementMode == "correctness");

            Console.WriteLine("=== NavigationSystemUnityCs2D Headless Simulation ===");
            if (config.configFilePath.Length > 0)
            {
                Console.WriteLine($"Config          : {config.configFilePath}");
            }
            Console.WriteLine($"Output dir      : {absoluteOutputDirectory}");
            Console.WriteLine($"Mode            : {config.measurementMode}");
            Console.WriteLine($"Crowd solver    : {config.crowdSolver}");
            Console.WriteLine($"NavMesh builder : {config.navMeshBuilder}");
            Console.WriteLine($"Scene           : {config.sceneName} ({sceneIndices.Count} scene{(sceneIndices.Count == 1 ? "" : "s")})");
            Console.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                "Steps / Delta   : {0} steps/scene @ {1:F6}s ({2:F2}s simulated/scene)",
                config.totalSteps,
                config.delta,
                config.totalSteps * config.delta));
            Console.WriteLine("RNG Seed        : " + (config.useFixedSeed ? config.seed.ToString(CultureInfo.InvariantCulture) : "wall-clock"));
            if (isPerformanceMode)
            {
                Console.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "Measurements    : DebugAgentsMover={0} (every {1}), DebugNavMeshCreate={2}",
                    config.exportDebugAgentsMover ? "ON" : "OFF",
                    config.debugAgentsMoverInterval,
                    config.exportDebugNavMesh ? "ON" : "OFF"));
            }
            else if (isCorrectnessMode)
            {
                Console.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "Measurements    : Correctness Diagnostics (time-series every {0} steps)",
                    config.correctnessSampleInterval));
            }
            else
            {
                Console.WriteLine("Measurements    : OFF");
            }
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
            navigationSystem.Start(agentTypes, true);

            if (config.crowdSolver == "hierarchical_groups" || config.crowdSolver == "groups")
            {
                navigationSystem.agentsMover.crowdSolverMode = CrowdSolverMode.HIERARCHICAL_GROUPS;
            }
            else if (config.crowdSolver == "hierarchical")
            {
                navigationSystem.agentsMover.crowdSolverMode = CrowdSolverMode.HIERARCHICAL_FLOW;
            }
            else if (config.crowdSolver == "damped")
            {
                navigationSystem.agentsMover.crowdSolverMode = CrowdSolverMode.DAMPED_FORCE;
            }
            else if (config.crowdSolver == "pbd")
            {
                navigationSystem.agentsMover.crowdSolverMode = CrowdSolverMode.PBD_CPA;
            }
            else
            {
                navigationSystem.agentsMover.crowdSolverMode = CrowdSolverMode.LEGACY_FORCE;
            }

            if (config.navMeshBuilder == "tiled_fixed_point")
            {
                navigationSystem.navMesh.builderMode = NavMeshBuilderMode.TILED_FIXED_POINT;
            }
            else if (config.navMeshBuilder == "fixed_point")
            {
                navigationSystem.navMesh.builderMode = NavMeshBuilderMode.FIXED_POINT_GRID;
            }
            else
            {
                navigationSystem.navMesh.builderMode = NavMeshBuilderMode.LEGACY;
            }

            NavigationTestsSystem navigationTestsSystem = new NavigationTestsSystem();
            navigationTestsSystem.Start();
            navigationTestsSystem.runNavigationTests = true;

            startupStopwatch.Stop();
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "Engine ready    : {0:F2} ms", startupStopwatch.Elapsed.TotalMilliseconds));

            int totalRequestedSteps = config.totalSteps * sceneIndices.Count;

            DebugPerformanceNavigationSystem debugPerformanceNavigationSystem = new DebugPerformanceNavigationSystem();
            if (isPerformanceMode)
            {
                debugPerformanceNavigationSystem.Start(
                    config.exportDebugAgentsMover,
                    config.debugAgentsMoverInterval,
                    (totalRequestedSteps / config.debugAgentsMoverInterval) + 2,
                    config.exportDebugNavMesh,
                    navigationSystem.navMeshBuildCount);
            }

            DebugCorrectnessNavigationSystem debugCorrectnessNavigationSystem = new DebugCorrectnessNavigationSystem();
            CorrectnessConfig correctnessConfig = CorrectnessConfig.CreateDefault();
            if (isCorrectnessMode)
            {
                correctnessConfig.timeSeriesSampleInterval = config.correctnessSampleInterval;
                debugCorrectnessNavigationSystem.Start(
                    correctnessConfig,
                    navigationSystem.navMeshBuildCount);
            }

            bool checkConstrainedEdges = config.paritySummaryPath.Length > 0 || config.failOnConstrainedEdgeErrors;
            int lastParityNavMeshBuildCount = navigationSystem.navMeshBuildCount;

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

                int sceneFailedDelta = 0;
                Stopwatch sceneLoadStopwatch = Stopwatch.StartNew();
                navigationTestsSystem.SetSceneToLoad(sceneIndices[s], navigationSystem);
                sceneLoadStopwatch.Stop();

                if (isPerformanceMode)
                {
                    debugPerformanceNavigationSystem.ObserveExternalNavMeshBuild(
                        navigationSystem,
                        "scene_load:" + sceneNames[s]);
                }
                else if (isCorrectnessMode)
                {
                    debugCorrectnessNavigationSystem.OnSceneStarted(
                        sceneNames[s],
                        sceneIndices[s],
                        navigationSystem);
                }

                if (checkConstrainedEdges &&
                    navigationSystem.navMeshBuildCount != lastParityNavMeshBuildCount)
                {
                    int buildsDelta = navigationSystem.navMeshBuildCount - lastParityNavMeshBuildCount;
                    lastParityNavMeshBuildCount = navigationSystem.navMeshBuildCount;
                    sceneFailedDelta += DebugCorrectnessNavMesh.CountFailedConstrainedEdgesForIncrementalBuilds(
                        navigationSystem.navMesh,
                        navigationSystem.obstacles,
                        navigationSystem.paddedWorldBounds,
                        buildsDelta);
                }

                Console.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "[Scene {0}/{1}: {2}] loaded in {3:F2} ms | agents={4} obstacles={5} triangles={6}",
                    s + 1,
                    sceneCount,
                    sceneNames[s],
                    sceneLoadStopwatch.Elapsed.TotalMilliseconds,
                    navigationSystem.agents.Count,
                    navigationSystem.obstacles.Count,
                    navigationSystem.navMesh.GetActiveTrianglesCount()));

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
                    if (isPerformanceMode)
                    {
                        debugPerformanceNavigationSystem.Update(navigationSystem, config.delta);
                        navigationTestsSystem.Update(navigationSystem, config.delta);
                    }
                    else
                    {
                        navigationSystem.Update(config.delta);
                        navigationTestsSystem.Update(navigationSystem, config.delta);
                    }
                    tickStopwatch.Stop();

                    double tickMs = tickStopwatch.Elapsed.TotalMilliseconds;

                    if (isPerformanceMode)
                    {
                        debugPerformanceNavigationSystem.ObserveExternalNavMeshBuild(
                            navigationSystem,
                            "dynamic_rebuild:" + sceneNames[s]);
                    }
                    else if (isCorrectnessMode)
                    {
                        debugCorrectnessNavigationSystem.AfterStep(
                            navigationSystem,
                            step + 1,
                            config.delta);
                    }

                    if (checkConstrainedEdges &&
                        navigationSystem.navMeshBuildCount != lastParityNavMeshBuildCount)
                    {
                        lastParityNavMeshBuildCount = navigationSystem.navMeshBuildCount;
                        sceneFailedDelta += DebugCorrectnessNavMesh.CountFailedConstrainedEdges(
                            navigationSystem.navMesh,
                            navigationSystem.obstacles);
                    }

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
                totalFailedEdgesConstrainedTests += sceneFailedDelta;

                if (isCorrectnessMode)
                {
                    debugCorrectnessNavigationSystem.OnSceneFinished(navigationSystem);
                }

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
                    navigationSystem.navMesh.EnsureLegacyDerivedArrays();
                    parityJson.AppendLine($"      \"all_points_count\": {navigationSystem.navMesh.GetActivePointsCount().ToString(CultureInfo.InvariantCulture)},");
                    parityJson.AppendLine($"      \"all_triangles_count\": {navigationSystem.navMesh.GetActiveTrianglesCount().ToString(CultureInfo.InvariantCulture)},");
                    parityJson.AppendLine($"      \"walkable_triangles_count\": {navigationSystem.navMesh.GetActiveWalkableTrianglesCount().ToString(CultureInfo.InvariantCulture)},");
                    parityJson.AppendLine($"      \"all_edges_count\": {navigationSystem.navMesh.GetActiveEdgesCount().ToString(CultureInfo.InvariantCulture)},");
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
                    "  -> {0} finished: {1}/{2} steps | avg_tick={3:F3}ms | final agents={4} obstacles={5} triangles={6} | peak_rss={7:F1}MB",
                    sceneNames[s],
                    sceneCompletedSteps,
                    config.totalSteps,
                    sceneAvgTickMs,
                    navigationSystem.agents.Count,
                    navigationSystem.obstacles.Count,
                    navigationSystem.navMesh.GetActiveTrianglesCount(),
                    GetPeakRssMegabytes()));

                if (navigationSystem.navMesh.builderMode == NavMeshBuilderMode.TILED_FIXED_POINT)
                {
                    Console.WriteLine(string.Format(
                        CultureInfo.InvariantCulture,
                        "     tiled stats: dirty_tiles={0} walkability_only_tiles={1} reused_tiles={2}",
                        navigationSystem.navMesh.tiledFixedPointBuilder.lastDirtyTilesCount,
                        navigationSystem.navMesh.tiledFixedPointBuilder.lastWalkabilityOnlyTilesCount,
                        navigationSystem.navMesh.tiledFixedPointBuilder.lastReusedTilesCount));
                }

                if (terminationReason != "completed")
                {
                    break;
                }
            }

            if (isPerformanceMode)
            {
                debugPerformanceNavigationSystem.Finish();
            }
            else if (isCorrectnessMode)
            {
                debugCorrectnessNavigationSystem.Finish();
            }

            double totalWallSeconds = simulationStopwatch.Elapsed.TotalSeconds;
            double totalSimulatedSeconds = completedStepsTotal * (double)config.delta;
            double averageTickMsFinal = completedStepsTotal > 0 ? (totalTickMsSum / completedStepsTotal) : 0.0;
            double overallSpeedup = totalWallSeconds > 0.0001 ? (totalSimulatedSeconds / totalWallSeconds) : 0.0;

            Console.WriteLine($"=== Simulation Finished ({terminationReason}) ===");
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "Completed steps : {0} / {1} ({2:F2}s simulated)", completedStepsTotal, totalRequestedSteps, totalSimulatedSeconds));
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "Wall time       : {0:F2}s ({1:F2}x realtime)", totalWallSeconds, overallSpeedup));
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "Tick timing     : avg={0:F3} ms | max={1:F3} ms", averageTickMsFinal, overallTickMsMax));
            Console.WriteLine($"Final state     : agents={navigationSystem.agents.Count} obstacles={navigationSystem.obstacles.Count} triangles={navigationSystem.navMesh.GetActiveTrianglesCount()}");
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "Peak RSS        : {0:F2} MB", GetPeakRssMegabytes()));
            if (isPerformanceMode && config.exportDebugAgentsMover)
            {
                Console.WriteLine($"Exported        : {System.IO.Path.Combine(absoluteOutputDirectory, "DebugAgentsMover.dat")}");
            }
            if (isPerformanceMode && config.exportDebugNavMesh)
            {
                Console.WriteLine($"Exported        : {System.IO.Path.Combine(absoluteOutputDirectory, "DebugNavMeshCreate.dat")}");
            }
            if (isCorrectnessMode)
            {
                Console.WriteLine($"Exported        : {System.IO.Path.Combine(absoluteOutputDirectory, correctnessConfig.summaryFileName)}");
                Console.WriteLine($"Exported        : {System.IO.Path.Combine(absoluteOutputDirectory, correctnessConfig.timeSeriesFileName)}");
                Console.WriteLine($"Exported        : {System.IO.Path.Combine(absoluteOutputDirectory, correctnessConfig.anomaliesFileName)}");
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
