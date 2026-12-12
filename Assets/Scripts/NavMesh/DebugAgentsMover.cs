using System.Collections.Generic;
using GenericCode;

namespace TriangulationNavigation
{
    public class DebugAgentsMover
    {
        public int debugCount;
        public int debugCountPassed;
        public float totalTimePassed;
        public int numberOfDebugSteps;
        public int numberOfDebugStepsToFinish;
        public File file;
        System.Diagnostics.Stopwatch stopwatch;

        public DebugAgentsMover()
        {
            debugCount = 3;
            debugCountPassed = 0;
            totalTimePassed = 0.0f;
            numberOfDebugSteps = 0;
            numberOfDebugStepsToFinish = 15000;
            file = new File();
            stopwatch = new System.Diagnostics.Stopwatch();
        }

        public void Ready()
        {
            debugCount = 3;
            debugCountPassed = 0;
            totalTimePassed = 0.0f;
            numberOfDebugSteps = 0;
            numberOfDebugStepsToFinish = 15000;

            file.Open("DebugAgentsMover.dat");
            file.Write("# time repath calculate_path_velocities find_neighbours calculate_velocities_from_neighbours \n");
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
                    file.Close();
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

            system.Repath(agents, agentPositions, pathfinding, navMesh);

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
                system.BuildSpatialGrid(agentPositions, largestAgentRadius);
                t3 = (float)stopwatch.Elapsed.TotalMilliseconds;
                tFindNeighbours = t3 - t2;

                system.CalculateVelocitiesWithSpatialGrid(agents, agentPositions, agentTypes, navMesh, delta);
            }

            float t4 = (float)stopwatch.Elapsed.TotalMilliseconds;

            float tRepath = t1;
            float tCalculatePathVelocities = t2 - t1;
            float tCalculateVelocitiesFromNeighbours = t4 - t3;

            file.Write(
                totalTimePassed.ToString() + " " +
                tRepath.ToString() + " " +
                tCalculatePathVelocities.ToString() + " " +
                tFindNeighbours.ToString() + " " +
                tCalculateVelocitiesFromNeighbours.ToString() + "\n");

            float debugStepsFraction = (100.0f * numberOfDebugSteps) / numberOfDebugStepsToFinish;
            Debug.Log(debugStepsFraction.ToString());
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
    }
}
