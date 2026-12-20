using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Rts
{
    public class DebugCorrectnessNavigationSystem
    {
        public CorrectnessConfig config;
        public DebugCorrectnessPathfinding pathfindingAnalyzer;
        public DebugCorrectnessAgents agentsAnalyzer;
        public CorrectnessSceneResult currentSceneResult;
        public List<CorrectnessSceneResult> sceneResults;
        public List<CorrectnessAnomaly> sceneAnomalies;
        public List<CorrectnessAnomaly> allTopAnomalies;
        public int lastObservedNavMeshBuildCount;
        public int lastAnalyzedNavMeshStep;
        public int lastStepNumber;
        public File timeSeriesFile;
        public bool isTimeSeriesOpen;

        public DebugCorrectnessNavigationSystem()
        {
            config = CorrectnessConfig.CreateDefault();
            pathfindingAnalyzer = new DebugCorrectnessPathfinding();
            agentsAnalyzer = new DebugCorrectnessAgents();
            currentSceneResult = new CorrectnessSceneResult();
            sceneResults = new List<CorrectnessSceneResult>();
            sceneAnomalies = new List<CorrectnessAnomaly>();
            allTopAnomalies = new List<CorrectnessAnomaly>();
            lastObservedNavMeshBuildCount = 0;
            lastAnalyzedNavMeshStep = 0;
            lastStepNumber = 0;
            timeSeriesFile = new File();
            isTimeSeriesOpen = false;
        }

        public void Start(
            CorrectnessConfig p_config,
            int p_initialNavMeshBuildCount)
        {
            config = p_config;
            if (config.agentAnalysisStepInterval <= 0)
            {
                config.agentAnalysisStepInterval = 1;
            }
            if (config.navMeshReanalysisMinSteps <= 0)
            {
                config.navMeshReanalysisMinSteps = 1;
            }
            if (config.livePathCheckStepInterval <= 0)
            {
                config.livePathCheckStepInterval = 1;
            }
            if (config.timeSeriesSampleInterval <= 0)
            {
                config.timeSeriesSampleInterval = 10;
            }
            if (config.maxAnomaliesPerCategory <= 0)
            {
                config.maxAnomaliesPerCategory = 20;
            }

            sceneResults.Clear();
            sceneAnomalies.Clear();
            allTopAnomalies.Clear();
            lastObservedNavMeshBuildCount = p_initialNavMeshBuildCount;

            timeSeriesFile.Open(config.timeSeriesFileName);
            timeSeriesFile.Write("# scene_index scene_name step sim_time dynamic_agents overlap_frac severe_overlap_frac mean_pen_ratio mean_closing_ratio shaking_frac frozen_frac arrival_frac unwalkable_agents\n");
            isTimeSeriesOpen = true;
        }

        public void OnSceneStarted(
            string sceneName,
            int sceneIndex,
            NavigationSystem navigationSystem)
        {
            currentSceneResult = new CorrectnessSceneResult();
            currentSceneResult.sceneName = sceneName;
            currentSceneResult.sceneIndex = sceneIndex;
            sceneAnomalies.Clear();

            pathfindingAnalyzer.ResetSceneSamples();
            agentsAnalyzer.ResetScene();
            lastObservedNavMeshBuildCount = navigationSystem.navMeshBuildCount;
            lastAnalyzedNavMeshStep = 0;
            lastStepNumber = 0;

            DebugCorrectnessNavMesh.Analyze(
                navigationSystem.navMesh,
                navigationSystem.obstacles,
                navigationSystem.agents,
                navigationSystem.agentPositions,
                navigationSystem.agentTypes,
                config,
                sceneName,
                0,
                false,
                ref currentSceneResult.navMesh,
                sceneAnomalies);

            pathfindingAnalyzer.BuildForNavMesh(navigationSystem.navMesh, navigationSystem.navMeshBuildCount);
            pathfindingAnalyzer.RunStaticProbes(
                navigationSystem.navMesh,
                navigationSystem.navMeshBuildCount,
                currentSceneResult.navMesh,
                config,
                sceneName,
                0,
                currentSceneResult.pathfinding,
                sceneAnomalies);
        }

        public void AfterStep(
            NavigationSystem navigationSystem,
            int step,
            float delta)
        {
            lastStepNumber = step;
            if (navigationSystem.navMeshBuildCount != lastObservedNavMeshBuildCount &&
                (step - lastAnalyzedNavMeshStep) >= config.navMeshReanalysisMinSteps)
            {
                lastObservedNavMeshBuildCount = navigationSystem.navMeshBuildCount;
                lastAnalyzedNavMeshStep = step;
                DebugCorrectnessNavMesh.Analyze(
                    navigationSystem.navMesh,
                    navigationSystem.obstacles,
                    navigationSystem.agents,
                    navigationSystem.agentPositions,
                    navigationSystem.agentTypes,
                    config,
                    currentSceneResult.sceneName,
                    step,
                    true,
                    ref currentSceneResult.navMesh,
                    sceneAnomalies);
                pathfindingAnalyzer.BuildForNavMesh(navigationSystem.navMesh, navigationSystem.navMeshBuildCount);
                if (config.staticProbesOnRebuild > 0)
                {
                    CorrectnessConfig probeConfig = new CorrectnessConfig();
                    probeConfig.timeSeriesSampleInterval = config.timeSeriesSampleInterval;
                    probeConfig.agentAnalysisStepInterval = config.agentAnalysisStepInterval;
                    probeConfig.navMeshReanalysisMinSteps = config.navMeshReanalysisMinSteps;
                    probeConfig.livePathCheckStepInterval = config.livePathCheckStepInterval;
                    probeConfig.staticProbesOnRebuild = config.staticProbesOnRebuild;
                    probeConfig.maxAnomaliesPerCategory = config.maxAnomaliesPerCategory;
                    probeConfig.maxStaticPathProbes = config.staticProbesOnRebuild;
                    probeConfig.maxLivePathChecksPerScene = config.maxLivePathChecksPerScene;
                    probeConfig.slidingWindowSteps = config.slidingWindowSteps;
                    probeConfig.sliverMinAngleDegrees = config.sliverMinAngleDegrees;
                    probeConfig.duplicateVertexEpsilon = config.duplicateVertexEpsilon;
                    probeConfig.degenerateAreaEpsilon = config.degenerateAreaEpsilon;
                    probeConfig.arrivalDistanceTolerance = config.arrivalDistanceTolerance;
                    probeConfig.denseCrowdDensityThreshold = config.denseCrowdDensityThreshold;
                    probeConfig.summaryFileName = config.summaryFileName;
                    probeConfig.timeSeriesFileName = config.timeSeriesFileName;
                    probeConfig.anomaliesFileName = config.anomaliesFileName;

                    pathfindingAnalyzer.RunStaticProbes(
                        navigationSystem.navMesh,
                        navigationSystem.navMeshBuildCount,
                        currentSceneResult.navMesh,
                        probeConfig,
                        currentSceneResult.sceneName,
                        step,
                        currentSceneResult.pathfinding,
                        sceneAnomalies);
                }
            }

            int stepStride = config.agentAnalysisStepInterval > 0 ? config.agentAnalysisStepInterval : 1;
            bool shouldSampleAgents = (step == 1 || (step % stepStride) == 0);
            if (!shouldSampleAgents)
            {
                return;
            }

            CorrectnessStepSnapshot snapshot = new CorrectnessStepSnapshot();
            agentsAnalyzer.SampleStep(
                navigationSystem,
                pathfindingAnalyzer,
                config,
                currentSceneResult.sceneName,
                step,
                stepStride,
                delta,
                currentSceneResult.pathfinding,
                sceneAnomalies,
                snapshot);

            int compactionThreshold = config.maxAnomaliesPerCategory * 40;
            if (sceneAnomalies.Count > compactionThreshold)
            {
                List<CorrectnessAnomaly> compacted = new List<CorrectnessAnomaly>();
                TrimTopAnomaliesByCategory(sceneAnomalies, config.maxAnomaliesPerCategory, compacted);
                sceneAnomalies = compacted;
            }

            if (isTimeSeriesOpen &&
                (step == 1 || (step % config.timeSeriesSampleInterval) == 0))
            {
                string line =
                    currentSceneResult.sceneIndex.ToString(CultureInfo.InvariantCulture) + " " +
                    currentSceneResult.sceneName + " " +
                    step.ToString(CultureInfo.InvariantCulture) + " " +
                    ((float)(step * delta)).ToString("F4", CultureInfo.InvariantCulture) + " " +
                    snapshot.dynamicAgents.ToString(CultureInfo.InvariantCulture) + " " +
                    snapshot.overlapAgentFraction.ToString("F4", CultureInfo.InvariantCulture) + " " +
                    snapshot.severeOverlapAgentFraction.ToString("F4", CultureInfo.InvariantCulture) + " " +
                    snapshot.meanPenetrationRatio.ToString("F4", CultureInfo.InvariantCulture) + " " +
                    snapshot.meanClosingSpeedRatio.ToString("F4", CultureInfo.InvariantCulture) + " " +
                    snapshot.shakingFraction.ToString("F4", CultureInfo.InvariantCulture) + " " +
                    snapshot.frozenFraction.ToString("F4", CultureInfo.InvariantCulture) + " " +
                    snapshot.arrivalFraction.ToString("F4", CultureInfo.InvariantCulture) + " " +
                    snapshot.unwalkableAgents.ToString(CultureInfo.InvariantCulture) + "\n";
                timeSeriesFile.Write(line);
            }
        }

        public void OnSceneFinished(NavigationSystem navigationSystem)
        {
            if (navigationSystem.navMeshBuildCount != lastObservedNavMeshBuildCount)
            {
                lastObservedNavMeshBuildCount = navigationSystem.navMeshBuildCount;
                DebugCorrectnessNavMesh.Analyze(
                    navigationSystem.navMesh,
                    navigationSystem.obstacles,
                    navigationSystem.agents,
                    navigationSystem.agentPositions,
                    navigationSystem.agentTypes,
                    config,
                    currentSceneResult.sceneName,
                    lastStepNumber,
                    true,
                    ref currentSceneResult.navMesh,
                    sceneAnomalies);
                pathfindingAnalyzer.BuildForNavMesh(navigationSystem.navMesh, navigationSystem.navMeshBuildCount);
                if (config.staticProbesOnRebuild > 0)
                {
                    CorrectnessConfig probeConfig = new CorrectnessConfig();
                    probeConfig.timeSeriesSampleInterval = config.timeSeriesSampleInterval;
                    probeConfig.agentAnalysisStepInterval = config.agentAnalysisStepInterval;
                    probeConfig.navMeshReanalysisMinSteps = config.navMeshReanalysisMinSteps;
                    probeConfig.livePathCheckStepInterval = config.livePathCheckStepInterval;
                    probeConfig.staticProbesOnRebuild = config.staticProbesOnRebuild;
                    probeConfig.maxAnomaliesPerCategory = config.maxAnomaliesPerCategory;
                    probeConfig.maxStaticPathProbes = config.staticProbesOnRebuild;
                    probeConfig.maxLivePathChecksPerScene = config.maxLivePathChecksPerScene;
                    probeConfig.slidingWindowSteps = config.slidingWindowSteps;
                    probeConfig.sliverMinAngleDegrees = config.sliverMinAngleDegrees;
                    probeConfig.duplicateVertexEpsilon = config.duplicateVertexEpsilon;
                    probeConfig.degenerateAreaEpsilon = config.degenerateAreaEpsilon;
                    probeConfig.arrivalDistanceTolerance = config.arrivalDistanceTolerance;
                    probeConfig.denseCrowdDensityThreshold = config.denseCrowdDensityThreshold;
                    probeConfig.summaryFileName = config.summaryFileName;
                    probeConfig.timeSeriesFileName = config.timeSeriesFileName;
                    probeConfig.anomaliesFileName = config.anomaliesFileName;

                    pathfindingAnalyzer.RunStaticProbes(
                        navigationSystem.navMesh,
                        navigationSystem.navMeshBuildCount,
                        currentSceneResult.navMesh,
                        probeConfig,
                        currentSceneResult.sceneName,
                        lastStepNumber,
                        currentSceneResult.pathfinding,
                        sceneAnomalies);
                }
            }

            int stepStride = config.agentAnalysisStepInterval > 0 ? config.agentAnalysisStepInterval : 1;
            pathfindingAnalyzer.FinalizeReport(currentSceneResult.pathfinding);
            agentsAnalyzer.FinalizeReport(
                navigationSystem,
                config,
                currentSceneResult.sceneName,
                lastStepNumber,
                stepStride,
                sceneAnomalies,
                ref currentSceneResult.agents);

            List<CorrectnessAnomaly> trimmed = new List<CorrectnessAnomaly>();
            TrimTopAnomaliesByCategory(sceneAnomalies, config.maxAnomaliesPerCategory, trimmed);
            int trimmedCount = trimmed.Count;
            for (int i = 0; i < trimmedCount; i++)
            {
                allTopAnomalies.Add(trimmed[i]);
            }
            sceneAnomalies.Clear();

            sceneResults.Add(currentSceneResult);
        }

        public static bool CompareAnomalyBefore(CorrectnessAnomaly a, CorrectnessAnomaly b)
        {
            int categoryCmp = string.CompareOrdinal(a.category, b.category);
            if (categoryCmp != 0)
            {
                return categoryCmp < 0;
            }
            if (a.severity != b.severity)
            {
                return a.severity > b.severity;
            }
            return a.step <= b.step;
        }

        public static void SortAnomalies(List<CorrectnessAnomaly> list)
        {
            int count = list.Count;
            if (count <= 1)
            {
                return;
            }

            List<CorrectnessAnomaly> scratch = new List<CorrectnessAnomaly>(count);
            for (int i = 0; i < count; i++)
            {
                scratch.Add(list[i]);
            }

            for (int width = 1; width < count; width = width * 2)
            {
                for (int left = 0; left < count; left += 2 * width)
                {
                    int mid = MathUtils.Min(left + width, count);
                    int right = MathUtils.Min(left + 2 * width, count);
                    int i = left;
                    int j = mid;
                    int k = left;

                    while (k < right)
                    {
                        if (i < mid && (j >= right || CompareAnomalyBefore(list[i], list[j])))
                        {
                            scratch[k] = list[i];
                            i++;
                        }
                        else
                        {
                            scratch[k] = list[j];
                            j++;
                        }
                        k++;
                    }
                }

                for (int idx = 0; idx < count; idx++)
                {
                    list[idx] = scratch[idx];
                }
            }
        }

        public static void TrimTopAnomaliesByCategory(
            List<CorrectnessAnomaly> source,
            int maxPerCategory,
            List<CorrectnessAnomaly> destination)
        {
            destination.Clear();
            if (source.Count == 0 || maxPerCategory <= 0)
            {
                return;
            }

            List<CorrectnessAnomaly> sortedCopy = new List<CorrectnessAnomaly>(source);
            SortAnomalies(sortedCopy);

            Dictionary<string, int> countsByCategory = new Dictionary<string, int>();
            int sortedCount = sortedCopy.Count;
            for (int i = 0; i < sortedCount; i++)
            {
                int cur = 0;
                countsByCategory.TryGetValue(sortedCopy[i].category, out cur);
                if (cur < maxPerCategory)
                {
                    countsByCategory[sortedCopy[i].category] = cur + 1;
                    destination.Add(sortedCopy[i]);
                }
            }
        }

        public static string EscapeJsonString(string input)
        {
            StringBuilder outBuilder = new StringBuilder();
            int count = input.Length;
            for (int i = 0; i < count; i++)
            {
                char c = input[i];
                if (c == '\\')
                {
                    outBuilder.Append("\\\\");
                }
                else if (c == '\"')
                {
                    outBuilder.Append("\\\"");
                }
                else if (c == '\n')
                {
                    outBuilder.Append("\\n");
                }
                else if (c == '\r')
                {
                    outBuilder.Append("\\r");
                }
                else if (c == '\t')
                {
                    outBuilder.Append("\\t");
                }
                else
                {
                    outBuilder.Append(c);
                }
            }
            return outBuilder.ToString();
        }

        public void WriteSummaryJson()
        {
            CultureInfo inv = CultureInfo.InvariantCulture;
            StringBuilder json = new StringBuilder();
            json.Append("{\n");
            json.Append("  \"scenes_count\": " + sceneResults.Count.ToString(inv) + ",\n");
            json.Append("  \"scenes\": [\n");

            int scenesCount = sceneResults.Count;
            for (int i = 0; i < scenesCount; i++)
            {
                if (i > 0)
                {
                    json.Append(",\n");
                }
                CorrectnessSceneResult scene = sceneResults[i];
                json.Append("    {\n");
                json.Append("      \"scene\": \"" + EscapeJsonString(scene.sceneName) + "\",\n");
                json.Append("      \"scene_index\": " + scene.sceneIndex.ToString(inv) + ",\n");

                json.Append("      \"nav_mesh\": {\n");
                json.Append("        \"builds_analyzed\": " + scene.navMesh.navMeshBuildsAnalyzed.ToString(inv) + ",\n");
                json.Append("        \"all_points_count\": " + scene.navMesh.allPointsCount.ToString(inv) + ",\n");
                json.Append("        \"all_triangles_count\": " + scene.navMesh.allTrianglesCount.ToString(inv) + ",\n");
                json.Append("        \"walkable_triangles_count\": " + scene.navMesh.walkableTrianglesCount.ToString(inv) + ",\n");
                json.Append("        \"unwalkable_triangles_count\": " + scene.navMesh.unwalkableTrianglesCount.ToString(inv) + ",\n");
                json.Append("        \"obstacles_count\": " + scene.navMesh.obstaclesCount.ToString(inv) + ",\n");
                json.Append("        \"failed_constrained_edges_count\": " + scene.navMesh.failedConstrainedEdgesCount.ToString(inv) + ",\n");
                json.Append("        \"total_failed_constrained_edges_across_builds\": " + scene.navMesh.totalFailedConstrainedEdgesAcrossBuilds.ToString(inv) + ",\n");
                json.Append("        \"duplicate_vertices_count\": " + scene.navMesh.duplicateVerticesCount.ToString(inv) + ",\n");
                json.Append("        \"degenerate_triangles_count\": " + scene.navMesh.degenerateTrianglesCount.ToString(inv) + ",\n");
                json.Append("        \"sliver_triangles_count\": " + scene.navMesh.sliverTrianglesCount.ToString(inv) + ",\n");
                json.Append("        \"min_triangle_angle_degrees\": " + scene.navMesh.minTriangleAngleDegrees.ToString("F6", inv) + ",\n");
                json.Append("        \"overlapping_obstacle_pairs_count\": " + scene.navMesh.overlappingObstaclePairsCount.ToString(inv) + ",\n");
                json.Append("        \"interior_obstacle_edges_count\": " + scene.navMesh.interiorObstacleEdgesCount.ToString(inv) + ",\n");
                json.Append("        \"centroid_walkability_mismatches_count\": " + scene.navMesh.centroidWalkabilityMismatchesCount.ToString(inv) + ",\n");
                json.Append("        \"hull_boundary_mismatches_count\": " + scene.navMesh.hullBoundaryMismatchesCount.ToString(inv) + ",\n");
                json.Append("        \"walkable_components_count\": " + scene.navMesh.walkableComponentsCount.ToString(inv) + ",\n");
                json.Append("        \"enclosed_pockets_count\": " + scene.navMesh.enclosedPocketsCount.ToString(inv) + ",\n");
                json.Append("        \"enclosed_pockets_triangle_count\": " + scene.navMesh.enclosedPocketsTriangleCount.ToString(inv) + ",\n");
                json.Append("        \"enclosed_pockets_area\": " + scene.navMesh.enclosedPocketsArea.ToString("F6", inv) + ",\n");
                json.Append("        \"largest_component_area_fraction\": " + scene.navMesh.largestComponentAreaFraction.ToString("F6", inv) + ",\n");
                json.Append("        \"trapped_agents_in_pockets_count\": " + scene.navMesh.trappedAgentsInPocketsCount.ToString(inv) + ",\n");
                json.Append("        \"unreachable_destinations_count\": " + scene.navMesh.unreachableDestinationsCount.ToString(inv) + ",\n");
                json.Append("        \"agents_spawned_in_unwalkable_count\": " + scene.navMesh.agentsSpawnedInUnwalkableCount.ToString(inv) + "\n");
                json.Append("      },\n");

                json.Append("      \"pathfinding\": {\n");
                json.Append("        \"static_probes_total\": " + scene.pathfinding.staticProbesTotal.ToString(inv) + ",\n");
                json.Append("        \"static_probes_reachable\": " + scene.pathfinding.staticProbesReachable.ToString(inv) + ",\n");
                json.Append("        \"static_probes_succeeded\": " + scene.pathfinding.staticProbesSucceeded.ToString(inv) + ",\n");
                json.Append("        \"static_probes_failed_reachable\": " + scene.pathfinding.staticProbesFailedReachable.ToString(inv) + ",\n");
                json.Append("        \"live_paths_checked\": " + scene.pathfinding.livePathsChecked.ToString(inv) + ",\n");
                json.Append("        \"total_paths_evaluated\": " + scene.pathfinding.totalPathsEvaluated.ToString(inv) + ",\n");
                json.Append("        \"unwalkable_segment_violations_count\": " + scene.pathfinding.unwalkableSegmentViolationsCount.ToString(inv) + ",\n");
                json.Append("        \"boundary_detour_waypoints_count\": " + scene.pathfinding.boundaryDetourWaypointsCount.ToString(inv) + ",\n");
                json.Append("        \"suboptimality_ratio_mean\": " + scene.pathfinding.suboptimalityRatioMean.ToString("F6", inv) + ",\n");
                json.Append("        \"suboptimality_ratio_p95\": " + scene.pathfinding.suboptimalityRatioP95.ToString("F6", inv) + ",\n");
                json.Append("        \"suboptimality_ratio_max\": " + scene.pathfinding.suboptimalityRatioMax.ToString("F6", inv) + ",\n");
                json.Append("        \"paths_over_5_percent_suboptimal\": " + scene.pathfinding.pathsOver5PercentSuboptimal.ToString(inv) + ",\n");
                json.Append("        \"paths_over_15_percent_suboptimal\": " + scene.pathfinding.pathsOver15PercentSuboptimal.ToString(inv) + ",\n");
                json.Append("        \"midpoint_bloat_ratio_mean\": " + scene.pathfinding.midpointBloatRatioMean.ToString("F6", inv) + ",\n");
                json.Append("        \"midpoint_bloat_ratio_p95\": " + scene.pathfinding.midpointBloatRatioP95.ToString("F6", inv) + ",\n");
                json.Append("        \"midpoint_bloat_ratio_max\": " + scene.pathfinding.midpointBloatRatioMax.ToString("F6", inv) + "\n");
                json.Append("      },\n");

                json.Append("      \"agents\": {\n");
                json.Append("        \"steps_observed\": " + scene.agents.stepsObserved.ToString(inv) + ",\n");
                json.Append("        \"max_dynamic_agents\": " + scene.agents.maxDynamicAgents.ToString(inv) + ",\n");
                json.Append("        \"final_dynamic_agents\": " + scene.agents.finalDynamicAgents.ToString(inv) + ",\n");
                json.Append("        \"total_agent_step_samples\": " + scene.agents.totalAgentStepSamples.ToString(inv) + ",\n");
                json.Append("        \"overlapping_pair_steps\": " + scene.agents.overlappingPairSteps.ToString(inv) + ",\n");
                json.Append("        \"severe_overlap_pair_steps\": " + scene.agents.severeOverlapPairSteps.ToString(inv) + ",\n");
                json.Append("        \"contact_onset_events\": " + scene.agents.contactOnsetEvents.ToString(inv) + ",\n");
                json.Append("        \"high_speed_impact_events\": " + scene.agents.highSpeedImpactEvents.ToString(inv) + ",\n");
                json.Append("        \"near_field_encounters\": " + scene.agents.nearFieldEncounters.ToString(inv) + ",\n");
                json.Append("        \"near_field_clean_passes\": " + scene.agents.nearFieldCleanPasses.ToString(inv) + ",\n");
                json.Append("        \"penetration_ratio_mean\": " + scene.agents.penetrationRatioMean.ToString("F6", inv) + ",\n");
                json.Append("        \"penetration_ratio_p95\": " + scene.agents.penetrationRatioP95.ToString("F6", inv) + ",\n");
                json.Append("        \"penetration_ratio_max\": " + scene.agents.penetrationRatioMax.ToString("F6", inv) + ",\n");
                json.Append("        \"closing_speed_ratio_mean\": " + scene.agents.closingSpeedRatioMean.ToString("F6", inv) + ",\n");
                json.Append("        \"closing_speed_ratio_p95\": " + scene.agents.closingSpeedRatioP95.ToString("F6", inv) + ",\n");
                json.Append("        \"closing_speed_ratio_max\": " + scene.agents.closingSpeedRatioMax.ToString("F6", inv) + ",\n");
                json.Append("        \"overlap_agent_step_fraction\": " + scene.agents.overlapAgentStepFraction.ToString("F6", inv) + ",\n");
                json.Append("        \"severe_overlap_agent_step_fraction\": " + scene.agents.severeOverlapAgentStepFraction.ToString("F6", inv) + ",\n");
                json.Append("        \"near_field_clean_pass_ratio\": " + scene.agents.nearFieldCleanPassRatio.ToString("F6", inv) + ",\n");
                json.Append("        \"direction_reversal_rate\": " + scene.agents.directionReversalRate.ToString("F6", inv) + ",\n");
                json.Append("        \"forward_motion_samples\": " + scene.agents.forwardMotionSamples.ToString(inv) + ",\n");
                json.Append("        \"lateral_wobble_events\": " + scene.agents.lateralWobbleEvents.ToString(inv) + ",\n");
                json.Append("        \"lateral_wobble_rate\": " + scene.agents.lateralWobbleRate.ToString("F6", inv) + ",\n");
                json.Append("        \"angular_jitter_deg_mean\": " + scene.agents.angularJitterDegMean.ToString("F6", inv) + ",\n");
                json.Append("        \"angular_jitter_deg_p95\": " + scene.agents.angularJitterDegP95.ToString("F6", inv) + ",\n");
                json.Append("        \"displacement_efficiency_mean\": " + scene.agents.displacementEfficiencyMean.ToString("F6", inv) + ",\n");
                json.Append("        \"displacement_efficiency_p10\": " + scene.agents.displacementEfficiencyP10.ToString("F6", inv) + ",\n");
                json.Append("        \"shaking_agent_step_fraction\": " + scene.agents.shakingAgentStepFraction.ToString("F6", inv) + ",\n");
                json.Append("        \"frozen_agent_step_fraction\": " + scene.agents.frozenAgentStepFraction.ToString("F6", inv) + ",\n");
                json.Append("        \"dense_crowd_forward_progress_ratio\": " + scene.agents.denseCrowdForwardProgressRatio.ToString("F6", inv) + ",\n");
                json.Append("        \"arrival_fraction\": " + scene.agents.arrivalFraction.ToString("F6", inv) + ",\n");
                json.Append("        \"settled_fraction\": " + scene.agents.settledFraction.ToString("F6", inv) + ",\n");
                json.Append("        \"steps_to_50_percent_arrived\": " + scene.agents.stepsTo50PercentArrived.ToString(inv) + ",\n");
                json.Append("        \"steps_to_90_percent_arrived\": " + scene.agents.stepsTo90PercentArrived.ToString(inv) + ",\n");
                json.Append("        \"repath_failure_triggers\": " + scene.agents.repathFailureTriggers.ToString(inv) + ",\n");
                json.Append("        \"agents_in_unwalkable_triangle_steps\": " + scene.agents.agentsInUnwalkableTriangleSteps.ToString(inv) + ",\n");
                json.Append("        \"agents_in_unwalkable_on_spawn_steps\": " + scene.agents.agentsInUnwalkableOnSpawnSteps.ToString(inv) + ",\n");
                json.Append("        \"agents_in_unwalkable_after_nav_mesh_change_steps\": " + scene.agents.agentsInUnwalkableAfterNavMeshChangeSteps.ToString(inv) + ",\n");
                json.Append("        \"agents_in_unwalkable_wall_squeeze_steps\": " + scene.agents.agentsInUnwalkableWallSqueezeSteps.ToString(inv) + ",\n");
                json.Append("        \"agents_outside_world_bounds_steps\": " + scene.agents.agentsOutsideWorldBoundsSteps.ToString(inv) + ",\n");
                json.Append("        \"corner_stuck_agent_steps\": " + scene.agents.cornerStuckAgentSteps.ToString(inv) + ",\n");
                json.Append("        \"corner_stuck_agent_step_fraction\": " + scene.agents.cornerStuckAgentStepFraction.ToString("F6", inv) + ",\n");
                json.Append("        \"corner_stuck_episodes\": " + scene.agents.cornerStuckEpisodes.ToString(inv) + ",\n");
                json.Append("        \"corner_stuck_duration_mean_steps\": " + scene.agents.cornerStuckDurationMeanSteps.ToString("F6", inv) + ",\n");
                json.Append("        \"corner_stuck_duration_max_steps\": " + scene.agents.cornerStuckDurationMaxSteps.ToString(inv) + ",\n");
                json.Append("        \"corner_stuck_resolved_by_repath\": " + scene.agents.cornerStuckResolvedByRepath.ToString(inv) + ",\n");
                json.Append("        \"premature_path_cancellation_events\": " + scene.agents.prematurePathCancellationEvents.ToString(inv) + ",\n");
                json.Append("        \"search_path_later_reachable_steps\": " + scene.agents.searchPathLaterReachableSteps.ToString(inv) + ",\n");
                json.Append("        \"search_path_later_stuck_episodes\": " + scene.agents.searchPathLaterStuckEpisodes.ToString(inv) + "\n");
                json.Append("      }\n");
                json.Append("    }");
            }

            json.Append("\n  ]\n");
            json.Append("}\n");

            File summaryFile = new File();
            summaryFile.Open(config.summaryFileName);
            summaryFile.Write(json.ToString());
            summaryFile.Close();
        }

        public void WriteAnomaliesLog()
        {
            File logFile = new File();
            logFile.Open(config.anomaliesFileName);
            logFile.Write("# Navigation Correctness Top Anomalies (capped per category per scene)\n");

            int count = allTopAnomalies.Count;
            for (int i = 0; i < count; i++)
            {
                string line =
                    "[" + allTopAnomalies[i].sceneName +
                    "][step=" + allTopAnomalies[i].step.ToString(CultureInfo.InvariantCulture) +
                    "][" + allTopAnomalies[i].category +
                    "][severity=" + allTopAnomalies[i].severity.ToString("F4", CultureInfo.InvariantCulture) +
                    "] " + allTopAnomalies[i].detail + "\n";
                logFile.Write(line);
            }
            logFile.Close();
        }

        public void PrintSummaryTable()
        {
            CultureInfo inv = CultureInfo.InvariantCulture;
            Console.WriteLine();
            Console.WriteLine("=== Navigation Correctness Summary ===");
            Console.WriteLine(string.Format(
                inv,
                "{0,-35} {1,5} {2,5} {3,6} {4,7} {5,6} {6,7} {7,7} {8,7} {9,7} {10,7} {11,7} {12,7} {13,7} {14,7} {15,6} {16,6} {17,6}",
                "Scene", "EdgeE", "Pockt", "SubMax", "BloatMn", "BndDet", "OvlpFr", "SevOvlp", "PenP95", "ClsSpd", "WoblFr", "ShakeFr", "FrozeFr", "ArrivFr", "Unwlk", "CrnrSt", "Cancel", "SplStk"));
            Console.WriteLine("-------------------------------------------------------------------------------------------------------------------------------------------------------------------------");

            int scenesCount = sceneResults.Count;
            for (int i = 0; i < scenesCount; i++)
            {
                CorrectnessSceneResult scene = sceneResults[i];
                Console.WriteLine(string.Format(
                    inv,
                    "{0,-35} {1,5} {2,5} {3,6:F2} {4,7:F2} {5,6} {6,7:F3} {7,7:F3} {8,7:F3} {9,7:F3} {10,7:F3} {11,7:F3} {12,7:F3} {13,7:F3} {14,7} {15,6} {16,6} {17,6}",
                    scene.sceneName,
                    scene.navMesh.failedConstrainedEdgesCount,
                    scene.navMesh.enclosedPocketsCount,
                    scene.pathfinding.suboptimalityRatioMax,
                    scene.pathfinding.midpointBloatRatioMean,
                    scene.pathfinding.boundaryDetourWaypointsCount,
                    scene.agents.overlapAgentStepFraction,
                    scene.agents.severeOverlapAgentStepFraction,
                    scene.agents.penetrationRatioP95,
                    scene.agents.closingSpeedRatioMean,
                    scene.agents.lateralWobbleRate,
                    scene.agents.shakingAgentStepFraction,
                    scene.agents.frozenAgentStepFraction,
                    scene.agents.arrivalFraction,
                    scene.agents.agentsInUnwalkableTriangleSteps,
                    scene.agents.cornerStuckEpisodes,
                    scene.agents.prematurePathCancellationEvents,
                    scene.agents.searchPathLaterStuckEpisodes));
            }
            Console.Out.Flush();
        }

        public void Finish()
        {
            if (isTimeSeriesOpen)
            {
                timeSeriesFile.Close();
                isTimeSeriesOpen = false;
            }
            WriteSummaryJson();
            WriteAnomaliesLog();
            PrintSummaryTable();
        }
    }
}
