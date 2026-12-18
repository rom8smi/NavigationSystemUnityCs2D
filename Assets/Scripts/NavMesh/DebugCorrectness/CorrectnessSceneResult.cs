namespace Rts
{
    public class CorrectnessSceneResult
    {
        public string sceneName;
        public int sceneIndex;
        public CorrectnessNavMeshReport navMesh;
        public CorrectnessPathfindingReport pathfinding;
        public CorrectnessAgentsReport agents;

        public CorrectnessSceneResult()
        {
            sceneName = "";
            sceneIndex = -1;
            navMesh = new CorrectnessNavMeshReport();
            pathfinding = new CorrectnessPathfindingReport();
            agents = new CorrectnessAgentsReport();
        }
    }
}
