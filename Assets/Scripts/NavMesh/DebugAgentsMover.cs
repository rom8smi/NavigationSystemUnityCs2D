using System.Collections.Generic;
using System.Globalization;

namespace Rts
{
    public class DebugAgentsMover
    {
        public int debugCount;
        public int debugCountPassed;
        public float totalTimePassed;
        public int numberOfDebugSteps;
        public int numberOfDebugStepsToFinish;
        public bool isFileOpen;
        public File file;
        System.Diagnostics.Stopwatch stopwatch;

        public DebugAgentsMover()
        {
            debugCount = 3;
            debugCountPassed = 0;
            totalTimePassed = 0.0f;
            numberOfDebugSteps = 0;
            numberOfDebugStepsToFinish = 15000;
            isFileOpen = false;
            file = new File();
            stopwatch = new System.Diagnostics.Stopwatch();
        }

        public void Start()
        {
            Start(3, 15000);
        }

        public void Start(int p_debugCount, int p_maxDebugSteps)
        {
            debugCount = p_debugCount > 0 ? p_debugCount : 1;
            debugCountPassed = 0;
            totalTimePassed = 0.0f;
            numberOfDebugSteps = 0;
            numberOfDebugStepsToFinish = p_maxDebugSteps;

            file.Open("DebugAgentsMover.dat");
            file.Write("# time repath calculate_path_velocities find_neighbours calculate_velocities_from_neighbours \n");
            isFileOpen = true;
        }

        public void MoveAgents(
            AgentsMover system,
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            float largestAgentRadius,
            NavMesh navMesh,
            Pathfinding pathfinding,
            float delta)
        {
            debugCountPassed++;
            totalTimePassed += delta;

            if (numberOfDebugSteps < numberOfDebugStepsToFinish && debugCountPassed > debugCount)
            {
                debugCountPassed -= debugCount;
                numberOfDebugSteps++;

                ProcessDebug(
                    system,
                    agents,
                    agentPositions,
                    agentTypes,
                    largestAgentRadius,
                    navMesh,
                    pathfinding,
                    delta);

                if (numberOfDebugSteps >= numberOfDebugStepsToFinish)
                {
                    Finish();
                }
            }
            else
            {
                ProcessRegular(
                    system,
                    agents,
                    agentPositions,
                    agentTypes,
                    largestAgentRadius,
                    navMesh,
                    pathfinding,
                    delta);
            }
        }

        public void ProcessDebug(
            AgentsMover system,
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            float largestAgentRadius,
            NavMesh navMesh,
            Pathfinding pathfinding,
            float delta)
        {
            stopwatch.Restart();

            system.Repath(agents, agentPositions, agentTypes, pathfinding, navMesh);

            float t1 = (float)stopwatch.Elapsed.TotalMilliseconds;

            system.CalculatePathVelocities(agents, agentPositions, navMesh);

            float t2 = (float)stopwatch.Elapsed.TotalMilliseconds;

            float tFindNeighbours = 0.0f;
            float t3 = t2;
            if (agentPositions.Count < 3)
            {
                system.CalculateVelocitiesDirect(agents, agentPositions, agentTypes, navMesh, delta);
            }
            else
            {
                system.BuildSpatialGrid(agents, agentPositions, agentTypes, largestAgentRadius);
                t3 = (float)stopwatch.Elapsed.TotalMilliseconds;
                tFindNeighbours = t3 - t2;

                system.CalculateVelocitiesWithSpatialGrid(agents, agentPositions, agentTypes, navMesh, delta);
            }

            float t4 = (float)stopwatch.Elapsed.TotalMilliseconds;

            float tRepath = t1;
            float tCalculatePathVelocities = t2 - t1;
            float tCalculateVelocitiesFromNeighbours = t4 - t3;

            file.Write(
                totalTimePassed.ToString("F6", CultureInfo.InvariantCulture) + " " +
                tRepath.ToString("F6", CultureInfo.InvariantCulture) + " " +
                tCalculatePathVelocities.ToString("F6", CultureInfo.InvariantCulture) + " " +
                tFindNeighbours.ToString("F6", CultureInfo.InvariantCulture) + " " +
                tCalculateVelocitiesFromNeighbours.ToString("F6", CultureInfo.InvariantCulture) + "\n");

            float debugStepsFraction = (100.0f * numberOfDebugSteps) / numberOfDebugStepsToFinish;
            Debug.Log(debugStepsFraction.ToString("F6", CultureInfo.InvariantCulture));
        }

        public void ProcessRegular(
            AgentsMover system,
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            float largestAgentRadius,
            NavMesh navMesh,
            Pathfinding pathfinding,
            float delta)
        {
            system.MoveAgents(
                agents,
                agentPositions,
                agentTypes,
                largestAgentRadius,
                navMesh,
                pathfinding,
                delta);
        }

        public void Finish()
        {
            if (isFileOpen)
            {
                file.Close();
                isFileOpen = false;
            }
        }
    }
}
