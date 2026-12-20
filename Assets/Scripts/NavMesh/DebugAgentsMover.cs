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

        public DebugAgentsMover()
        {
            debugCount = 3;
            debugCountPassed = 0;
            totalTimePassed = 0.0f;
            numberOfDebugSteps = 0;
            numberOfDebugStepsToFinish = 15000;
            isFileOpen = false;
            file = new File();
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
            float repathMs = 0.0f;
            float calculatePathVelocitiesMs = 0.0f;
            float findNeighboursMs = 0.0f;
            float calculateVelocitiesFromNeighboursMs = 0.0f;

            ProfileTimer profileTimer = new ProfileTimer();
            profileTimer.Begin(true);

            system.Repath(agents, agentPositions, agentTypes, pathfinding, navMesh);
            profileTimer.RecordLapFloat(ref repathMs);

            if (system.forceWalkableCheckNextStep || AgentsMover.HasAnyActiveAgent(agents, agentTypes))
            {
                system.CalculatePathVelocities(agents, agentPositions, navMesh);
                profileTimer.RecordLapFloat(ref calculatePathVelocitiesMs);

                if (agents.Count < 3)
                {
                    system.CalculateVelocitiesDirect(agents, agentPositions, agentTypes, navMesh, delta);
                }
                else
                {
                    system.BuildSpatialGrid(agents, agentPositions, agentTypes, largestAgentRadius);
                    profileTimer.RecordLapFloat(ref findNeighboursMs);

                    system.CalculateVelocitiesWithSpatialGrid(agents, agentPositions, agentTypes, navMesh, delta);
                }
                profileTimer.RecordLapFloat(ref calculateVelocitiesFromNeighboursMs);
            }

            file.Write(
                totalTimePassed.ToString("F6", CultureInfo.InvariantCulture) + " " +
                repathMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                calculatePathVelocitiesMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                findNeighboursMs.ToString("F6", CultureInfo.InvariantCulture) + " " +
                calculateVelocitiesFromNeighboursMs.ToString("F6", CultureInfo.InvariantCulture) + "\n");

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
