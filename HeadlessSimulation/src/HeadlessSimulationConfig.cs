using System;
using System.Globalization;

namespace Rts
{
    public class HeadlessSimulationConfig
    {
        public string configFilePath;
        public string outputDirectory;
        public string sceneName;
        public int totalSteps;
        public float delta;
        public bool useFixedSeed;
        public ulong seed;
        public bool exportDebugAgentsMover;
        public int debugAgentsMoverInterval;
        public bool exportDebugNavMesh;
        public string measurementMode;
        public string crowdSolver;
        public string navMeshBuilder;
        public int correctnessSampleInterval;
        public float reportIntervalSeconds;
        public float cpuBudget;
        public float maxWallSeconds;
        public bool verbosePrints;
        public bool failOnConstrainedEdgeErrors;
        public string paritySummaryPath;

        public static HeadlessSimulationConfig CreateDefault()
        {
            HeadlessSimulationConfig config = new HeadlessSimulationConfig();
            config.configFilePath = "";
            config.outputDirectory = "outputs/latest";
            config.sceneName = "random_dynamic_obstacles";
            config.totalSteps = 1000;
            config.delta = 1.0f / 60.0f;
            config.useFixedSeed = true;
            config.seed = 12345;
            config.exportDebugAgentsMover = true;
            config.debugAgentsMoverInterval = 3;
            config.exportDebugNavMesh = true;
            config.measurementMode = "performance";
            config.crowdSolver = "hierarchical_groups";
            config.navMeshBuilder = "tiled_fixed_point";
            config.correctnessSampleInterval = 10;
            config.reportIntervalSeconds = 1.0f;
            config.cpuBudget = 1.0f;
            config.maxWallSeconds = 0.0f;
            config.verbosePrints = false;
            config.failOnConstrainedEdgeErrors = false;
            config.paritySummaryPath = "";
            return config;
        }

        public static bool TryParseInt(string text, out int outValue)
        {
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out outValue);
        }

        public static bool TryParseUlong(string text, out ulong outValue)
        {
            return ulong.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out outValue);
        }

        public static bool TryParseFloat(string text, out float outValue)
        {
            return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out outValue);
        }

        public static bool TryLoadFromJsonFile(string filePath, HeadlessSimulationConfig config, out string outError)
        {
            outError = "";
            if (!System.IO.File.Exists(filePath))
            {
                outError = "Failed to open config JSON file: " + filePath;
                return false;
            }

            string jsonText = System.IO.File.ReadAllText(filePath);
            JsonDocument document = new JsonDocument();
            string parseError = "";
            if (!JsonParser.TryParse(jsonText, document, out parseError))
            {
                outError = "Failed to parse config JSON file " + filePath + ": " + parseError;
                return false;
            }

            int root = document.rootIndex;
            string stringValue = "";
            int integerValue = 0;
            float floatValue = 0.0f;
            bool booleanValue = false;

            if (document.TryGetString(root, "output_directory", out stringValue))
            {
                config.outputDirectory = stringValue;
            }
            if (document.TryGetString(root, "scene_name", out stringValue))
            {
                config.sceneName = stringValue;
            }
            if (document.TryGetInt(root, "total_steps", out integerValue))
            {
                config.totalSteps = integerValue;
            }
            if (document.TryGetFloat(root, "delta", out floatValue))
            {
                config.delta = floatValue;
            }
            if (document.TryGetBool(root, "use_fixed_seed", out booleanValue))
            {
                config.useFixedSeed = booleanValue;
            }
            if (document.TryGetInt(root, "seed", out integerValue))
            {
                config.seed = (ulong)integerValue;
            }
            if (document.TryGetBool(root, "export_debug_agents_mover", out booleanValue))
            {
                config.exportDebugAgentsMover = booleanValue;
            }
            if (document.TryGetInt(root, "debug_agents_mover_interval", out integerValue))
            {
                config.debugAgentsMoverInterval = integerValue;
            }
            if (document.TryGetBool(root, "export_debug_nav_mesh", out booleanValue))
            {
                config.exportDebugNavMesh = booleanValue;
            }
            if (document.TryGetString(root, "measurement_mode", out stringValue))
            {
                config.measurementMode = stringValue;
            }
            if (document.TryGetString(root, "crowd_solver", out stringValue))
            {
                config.crowdSolver = stringValue;
            }
            if (document.TryGetString(root, "nav_mesh_builder", out stringValue))
            {
                config.navMeshBuilder = stringValue;
            }
            if (document.TryGetInt(root, "correctness_sample_interval", out integerValue))
            {
                config.correctnessSampleInterval = integerValue;
            }
            if (document.TryGetFloat(root, "report_interval_seconds", out floatValue))
            {
                config.reportIntervalSeconds = floatValue;
            }
            if (document.TryGetFloat(root, "cpu_budget", out floatValue))
            {
                config.cpuBudget = floatValue;
            }
            if (document.TryGetFloat(root, "max_wall_seconds", out floatValue))
            {
                config.maxWallSeconds = floatValue;
            }
            if (document.TryGetBool(root, "verbose_godot_prints", out booleanValue))
            {
                config.verbosePrints = booleanValue;
            }
            if (document.TryGetBool(root, "fail_on_constrained_edge_errors", out booleanValue))
            {
                config.failOnConstrainedEdgeErrors = booleanValue;
            }
            if (document.TryGetString(root, "parity_summary_path", out stringValue))
            {
                config.paritySummaryPath = stringValue;
            }

            config.configFilePath = filePath;
            return true;
        }

        public static bool TryParseArguments(string[] args, HeadlessSimulationConfig config, out bool outShowHelp, out string outError)
        {
            outShowHelp = false;
            outError = "";

            for (int index = 0; index < args.Length; index++)
            {
                string argument = args[index];
                if (argument == "--help" || argument == "-h")
                {
                    outShowHelp = true;
                    return true;
                }
                if (argument == "--config")
                {
                    if (index + 1 >= args.Length)
                    {
                        outError = "Missing value for --config";
                        return false;
                    }
                    index++;
                    string configPath = args[index];
                    if (!TryLoadFromJsonFile(configPath, config, out outError))
                    {
                        return false;
                    }
                }
            }

            bool hasSimSecondsOverride = false;
            float simSecondsOverride = 0.0f;

            for (int index = 0; index < args.Length; index++)
            {
                string argument = args[index];
                if (argument == "--config")
                {
                    index++;
                }
                else if (argument == "--output-dir")
                {
                    if (index + 1 >= args.Length)
                    {
                        outError = "Missing value for --output-dir";
                        return false;
                    }
                    index++;
                    config.outputDirectory = args[index];
                }
                else if (argument == "--scene")
                {
                    if (index + 1 >= args.Length)
                    {
                        outError = "Missing value for --scene";
                        return false;
                    }
                    index++;
                    config.sceneName = args[index];
                }
                else if (argument == "--steps")
                {
                    if (index + 1 >= args.Length)
                    {
                        outError = "Missing value for --steps";
                        return false;
                    }
                    index++;
                    if (!TryParseInt(args[index], out config.totalSteps) || config.totalSteps <= 0)
                    {
                        outError = "Invalid positive integer for --steps";
                        return false;
                    }
                    hasSimSecondsOverride = false;
                }
                else if (argument == "--sim-seconds")
                {
                    if (index + 1 >= args.Length)
                    {
                        outError = "Missing value for --sim-seconds";
                        return false;
                    }
                    index++;
                    if (!TryParseFloat(args[index], out simSecondsOverride) || simSecondsOverride <= 0.0f)
                    {
                        outError = "Invalid positive number for --sim-seconds";
                        return false;
                    }
                    hasSimSecondsOverride = true;
                }
                else if (argument == "--delta")
                {
                    if (index + 1 >= args.Length)
                    {
                        outError = "Missing value for --delta";
                        return false;
                    }
                    index++;
                    if (!TryParseFloat(args[index], out config.delta) || config.delta <= 0.0f)
                    {
                        outError = "Invalid positive number for --delta";
                        return false;
                    }
                }
                else if (argument == "--seed")
                {
                    if (index + 1 >= args.Length)
                    {
                        outError = "Missing value for --seed";
                        return false;
                    }
                    index++;
                    if (!TryParseUlong(args[index], out config.seed))
                    {
                        outError = "Invalid non-negative integer for --seed";
                        return false;
                    }
                    config.useFixedSeed = true;
                }
                else if (argument == "--no-fixed-seed")
                {
                    config.useFixedSeed = false;
                }
                else if (argument == "--debug-agents-mover")
                {
                    config.exportDebugAgentsMover = true;
                }
                else if (argument == "--no-debug-agents-mover")
                {
                    config.exportDebugAgentsMover = false;
                }
                else if (argument == "--debug-agents-mover-interval")
                {
                    if (index + 1 >= args.Length)
                    {
                        outError = "Missing value for --debug-agents-mover-interval";
                        return false;
                    }
                    index++;
                    if (!TryParseInt(args[index], out config.debugAgentsMoverInterval) || config.debugAgentsMoverInterval <= 0)
                    {
                        outError = "Invalid positive integer for --debug-agents-mover-interval";
                        return false;
                    }
                }
                else if (argument == "--debug-nav-mesh")
                {
                    config.exportDebugNavMesh = true;
                }
                else if (argument == "--no-debug-nav-mesh")
                {
                    config.exportDebugNavMesh = false;
                }
                else if (argument == "--mode")
                {
                    if (index + 1 >= args.Length)
                    {
                        outError = "Missing value for --mode";
                        return false;
                    }
                    index++;
                    config.measurementMode = args[index];
                }
                else if (argument == "--crowd-solver")
                {
                    if (index + 1 >= args.Length)
                    {
                        outError = "Missing value for --crowd-solver";
                        return false;
                    }
                    index++;
                    config.crowdSolver = args[index];
                }
                else if (argument == "--nav-mesh-builder")
                {
                    if (index + 1 >= args.Length)
                    {
                        outError = "Missing value for --nav-mesh-builder";
                        return false;
                    }
                    index++;
                    config.navMeshBuilder = args[index];
                }
                else if (argument == "--correctness-sample-interval")
                {
                    if (index + 1 >= args.Length)
                    {
                        outError = "Missing value for --correctness-sample-interval";
                        return false;
                    }
                    index++;
                    if (!TryParseInt(args[index], out config.correctnessSampleInterval) || config.correctnessSampleInterval <= 0)
                    {
                        outError = "Invalid positive integer for --correctness-sample-interval";
                        return false;
                    }
                }
                else if (argument == "--report-interval")
                {
                    if (index + 1 >= args.Length)
                    {
                        outError = "Missing value for --report-interval";
                        return false;
                    }
                    index++;
                    if (!TryParseFloat(args[index], out config.reportIntervalSeconds) || config.reportIntervalSeconds <= 0.0f)
                    {
                        outError = "Invalid positive number for --report-interval";
                        return false;
                    }
                }
                else if (argument == "--cpu-budget")
                {
                    if (index + 1 >= args.Length)
                    {
                        outError = "Missing value for --cpu-budget";
                        return false;
                    }
                    index++;
                    if (!TryParseFloat(args[index], out config.cpuBudget) || config.cpuBudget <= 0.0f || config.cpuBudget > 1.0f)
                    {
                        outError = "Invalid --cpu-budget (expected 0.05..1.0)";
                        return false;
                    }
                }
                else if (argument == "--max-wall-seconds")
                {
                    if (index + 1 >= args.Length)
                    {
                        outError = "Missing value for --max-wall-seconds";
                        return false;
                    }
                    index++;
                    if (!TryParseFloat(args[index], out config.maxWallSeconds) || config.maxWallSeconds < 0.0f)
                    {
                        outError = "Invalid non-negative number for --max-wall-seconds";
                        return false;
                    }
                }
                else if (argument == "--verbose-godot-prints" || argument == "--verbose")
                {
                    config.verbosePrints = true;
                }
                else if (argument == "--fail-on-constrained-edge-errors")
                {
                    config.failOnConstrainedEdgeErrors = true;
                }
                else if (argument == "--parity-summary")
                {
                    if (index + 1 >= args.Length)
                    {
                        outError = "Missing value for --parity-summary";
                        return false;
                    }
                    index++;
                    config.paritySummaryPath = args[index];
                }
                else
                {
                    outError = "Unknown argument: " + argument;
                    return false;
                }
            }

            if (hasSimSecondsOverride)
            {
                config.totalSteps = MathUtils.Max(1, MathUtils.RoundToInt(simSecondsOverride / config.delta));
            }

            if (config.cpuBudget < 0.05f)
            {
                config.cpuBudget = 0.05f;
            }
            if (config.cpuBudget > 1.0f)
            {
                config.cpuBudget = 1.0f;
            }
            if (config.debugAgentsMoverInterval <= 0)
            {
                config.debugAgentsMoverInterval = 1;
            }
            if (config.totalSteps <= 0)
            {
                config.totalSteps = 1;
            }
            if (config.correctnessSampleInterval <= 0)
            {
                config.correctnessSampleInterval = 1;
            }
            if (config.measurementMode != "performance" &&
                config.measurementMode != "correctness" &&
                config.measurementMode != "none")
            {
                outError = "Invalid --mode (expected performance, correctness, or none): " + config.measurementMode;
                return false;
            }
            if (config.crowdSolver != "legacy" &&
                config.crowdSolver != "damped" &&
                config.crowdSolver != "pbd" &&
                config.crowdSolver != "hierarchical" &&
                config.crowdSolver != "hierarchical_groups" &&
                config.crowdSolver != "groups")
            {
                outError = "Invalid --crowd-solver (expected legacy, damped, pbd, hierarchical, or hierarchical_groups): " + config.crowdSolver;
                return false;
            }
            if (config.navMeshBuilder != "legacy" &&
                config.navMeshBuilder != "fixed_point" &&
                config.navMeshBuilder != "tiled_fixed_point")
            {
                outError = "Invalid --nav-mesh-builder (expected legacy, fixed_point, or tiled_fixed_point): " + config.navMeshBuilder;
                return false;
            }

            return true;
        }

        public static void PrintHelp()
        {
            Console.WriteLine("Usage: NavigationHeadless [options]");
            Console.WriteLine("Options:");
            Console.WriteLine("  --config <path>                   Load JSON settings file first");
            Console.WriteLine("  --output-dir <path>               Directory where .dat and debug.log are written");
            Console.WriteLine("  --scene <name>                    Scene name or group (default: random_dynamic_obstacles)");
            Console.WriteLine("                                    Groups: all (12 benchmark), diagnostics (4), all_with_diagnostics (16), stress (2), showcase (6)");
            Console.WriteLine("                                    Benchmark: blocked_destination, blocked_destination_with_bridge,");
            Console.WriteLine("                                      central_passage, chained_obstacles, circles,");
            Console.WriteLine("                                      rectangle_spawners, rectangle_spawners_circle_obstacles,");
            Console.WriteLine("                                      rectangle_spawners_with_obstacles, random_dynamic_obstacles,");
            Console.WriteLine("                                      random_obstacles, random_rotated_obstacles, spiral");
            Console.WriteLine("                                    Diagnostics: head_on_pair, opposing_corridor,");
            Console.WriteLine("                                      building_detour, dense_crowd_crossing");
            Console.WriteLine("                                    Showcase: streaming_terrain, multi_pass_battlefield,");
            Console.WriteLine("                                      dynamic_town_and_gates, mixed_radius_rally,");
            Console.WriteLine("                                      large_scale_battlefield, maze");
            Console.WriteLine("                                    Stress: large_scale_10k, large_scale_20k");
            Console.WriteLine("  --mode <mode>                     Measurement mode: performance | correctness | none (default: performance)");
            Console.WriteLine("  --crowd-solver <solver>           Crowd solver: legacy | damped | pbd | hierarchical | hierarchical_groups (default: hierarchical_groups)");
            Console.WriteLine("  --nav-mesh-builder <builder>      NavMesh builder: legacy | fixed_point | tiled_fixed_point (default: tiled_fixed_point)");
            Console.WriteLine("  --correctness-sample-interval <N> Sample time-series every N steps in correctness mode (default: 10)");
            Console.WriteLine("  --steps <count>                   Number of simulation steps per scene (default: 1000)");
            Console.WriteLine("  --sim-seconds <seconds>           Simulated seconds per scene (converted using delta)");
            Console.WriteLine("  --delta <seconds>                 Fixed simulation delta per step (default: 0.01666667)");
            Console.WriteLine("  --seed <number>                   Fix time-based RNG seeds for deterministic runs");
            Console.WriteLine("  --no-fixed-seed                   Use wall-clock RNG seed");
            Console.WriteLine("  --debug-agents-mover              Enable DebugAgentsMover.dat export (default: on)");
            Console.WriteLine("  --no-debug-agents-mover           Disable DebugAgentsMover.dat export");
            Console.WriteLine("  --debug-agents-mover-interval <N> Sample every N steps for DebugAgentsMover (default: 3)");
            Console.WriteLine("  --debug-nav-mesh                  Enable DebugNavMeshCreate.dat export (default: on)");
            Console.WriteLine("  --no-debug-nav-mesh               Disable DebugNavMeshCreate.dat export");
            Console.WriteLine("  --report-interval <seconds>       Terminal progress interval in wall seconds (default: 1.0)");
            Console.WriteLine("  --cpu-budget <0.05..1.0>          Duty cycle cap to keep machine responsive (default: 1.0)");
            Console.WriteLine("  --max-wall-seconds <seconds>      Safety wall-clock limit (0 = unlimited)");
            Console.WriteLine("  --verbose-godot-prints            Print logs to stdout");
            Console.WriteLine("  --fail-on-constrained-edge-errors Exit non-zero when constrained-edge errors occur");
            Console.WriteLine("  --parity-summary <path>           Write JSON parity metrics per scene");
            Console.WriteLine("  --help, -h                        Show this help");
        }
    }
}
