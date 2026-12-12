using System;

namespace HeadlessSimulation
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            HeadlessSimulationConfig config = HeadlessSimulationConfig.CreateDefault();
            bool showHelp = false;
            string parseError = "";

            if (!HeadlessSimulationConfig.TryParseArguments(args, config, out showHelp, out parseError))
            {
                Console.Error.WriteLine($"Error: {parseError}");
                HeadlessSimulationConfig.PrintHelp();
                return 1;
            }

            if (showHelp)
            {
                HeadlessSimulationConfig.PrintHelp();
                return 0;
            }

            HeadlessSimulationRunner runner = new HeadlessSimulationRunner();
            return runner.Run(config);
        }
    }
}
