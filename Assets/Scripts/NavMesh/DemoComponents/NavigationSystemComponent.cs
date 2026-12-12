using System.Collections.Generic;
using UnityEngine;
using GenericCode;

namespace TriangulationNavigation
{
    public class NavigationSystemComponent : MonoBehaviour
    {
        public static NavigationSystemComponent active;

        public NavigationSystem navigationSystem;

        public Material navMeshSurfaceMaterial;
        public List<Transform> obstacleTransforms;
        public List<AgentType> agentTypes;
        public float worldSize;

        GizmoDrawer gizmoDrawer;
        NavMeshDrawer navMeshDrawer;

        public bool displayNavmeshGizmos;
        public bool displayFunnelGizmos;
        public bool displayFunnelPointNumbers;
        public bool displayUnwalkableEdges;
        public bool debugObstacles;

        public List<Transform> agentTransforms;

        public bool shouldFollowPath;
        public bool showPaths;
        public int maxRepathsCount;
        public float velocitySmoothingMin;
        public float velocitySmoothingMax;
        public int localAvoidancePowerFactor;
        public int maxLocalAvoidanceNeighbours;
        public bool useDebugAgentsMover;
        public bool drawPointNumbers;
        public bool drawTriangleNumbers;

        public bool drawPushDirections;
        List<Float2> pushDirectionsDisplayPosition;
        float pushDirectionsDisplaySize;
        [HideInInspector] public float cameraScaleMultiplier = 1.0f;
        float fUpdates;

        void Awake()
        {
            active = this;
            GenericCode.Debug.logCallback = UnityEngine.Debug.Log;

            navigationSystem = new NavigationSystem(agentTypes);
            navigationSystem.useDebugAgentsMover = useDebugAgentsMover;
            if (useDebugAgentsMover)
            {
                navigationSystem.debugAgentsMover.Ready();
            }

            gizmoDrawer = new GizmoDrawer();
            navMeshDrawer = new NavMeshDrawer();

            List<Obstacle> obstacles = GetObstacles(worldSize);
            AddRandomObstacles(obstacles);
            AddChainedObstacles(obstacles);

            navigationSystem.obstacles = obstacles;
            navigationSystem.CreateNavMesh(obstacles, worldSize, "NavigationSystemComponent.Awake");
            UpdateNavMeshDrawer();

            navigationSystem.pathfinding.CreateNodes(navigationSystem.navMesh);

            navigationSystem.agentsMover.maxRepathsCount = maxRepathsCount;
            navigationSystem.agentsMover.localAvoidancePowerFactor = localAvoidancePowerFactor;
            navigationSystem.agentsMover.SetVelocitySmoothing(velocitySmoothingMin, velocitySmoothingMax);

            agentTransforms = new List<Transform>();
            pushDirectionsDisplayPosition = new List<Float2>();

            int nPushDirectionsDisplayPosition = 40;
            float step = worldSize / nPushDirectionsDisplayPosition;
            pushDirectionsDisplaySize = 0.5f * step;

            for (int i = 0; i < nPushDirectionsDisplayPosition; i++)
            {
                for (int j = 0; j < nPushDirectionsDisplayPosition; j++)
                {
                    pushDirectionsDisplayPosition.Add(new Float2(-0.5f * worldSize + (i + 0.5f) * step, -0.5f * worldSize + (j + 0.5f) * step));
                }
            }
        }

        void Start()
        {

        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.P))
            {
                shouldFollowPath = !shouldFollowPath;
            }

            if (shouldFollowPath)
            {
                fUpdates += RuntimeConstants.updatesPerFrame;
                if (fUpdates > 1.0f)
                {
                    int iUpdates = (int)fUpdates;

                    for (int i = 0; i < iUpdates; i++)
                    {
                        navigationSystem.Update(RuntimeConstants.deltaTime);
                    }

                    ApplyAgentPositions();
                    fUpdates -= iUpdates;
                }
            }

            UpdateNavMeshDrawer();
            navMeshDrawer.DrawSurface(navMeshSurfaceMaterial, displayNavmeshGizmos);
        }

        void ApplyAgentPositions()
        {
            int agentsCount = navigationSystem.agents.Count;
            for (int i = 0; i < agentsCount; i++)
            {
                int agentTypeIndex = navigationSystem.agents[i].agentTypeIndex;
                if (!navigationSystem.agentTypes[agentTypeIndex].isStatic)
                {
                    Float2 position = navigationSystem.agentPositions[i];
                    agentTransforms[i].position = new Vector3(position.x, 0f, position.y);
                }
            }
        }

        void UpdateNavMeshDrawer()
        {
            if (navigationSystem.navMeshUpdated)
            {
                navMeshDrawer.CreateNavMeshSurfaceDrawer(navigationSystem.navMesh);
                navigationSystem.navMeshUpdated = false;
            }
        }

        public void AddAgentTransform(Transform agentTransform, int agentTypeIndex, Float2 targetPosition)
        {
            agentTransforms.Add(agentTransform);

            Agent agent = new Agent();
            agent.agentTypeIndex = agentTypeIndex;
            agent.speed = agentTypes[agentTypeIndex].speed;
            navigationSystem.agents.Add(agent);

            Float2 agentPosition = new Float2(agentTransform.position.x, agentTransform.position.z);
            agentTransform.position = new Vector3(agentPosition.x, 0.0f, agentPosition.y);

            Path path = navigationSystem.pathfinding.FindPath(agentPosition, targetPosition, navigationSystem.navMesh);
            if (path.success)
            {
                agent.waypoints = path.waypoints;
                agent.followingPath = true;
                agent.destination = targetPosition;
                agent.currentWaypointIndex = 0;
            }
            else
            {
                agent.searchPathLater = true;
                agent.destination = targetPosition;
                agent.currentWaypointIndex = 0;
            }

            navigationSystem.agentPositions.Add(agentPosition);
            navigationSystem.agentsMover.forceWalkableCheckNextStep = true;
        }

        public List<Obstacle> GetObstacles(float worldSize)
        {
            int obstaclesLength = obstacleTransforms.Count;
            List<Obstacle> obstacles = new List<Obstacle>();
            List<List<Float2>> allCorners = new List<List<Float2>>();
            List<bool> isObstacleWalkable = new List<bool>();

            for (int i = 0; i < obstaclesLength; i++)
            {
                if (obstacleTransforms[i].gameObject.activeSelf)
                {
                    Vector3 position = obstacleTransforms[i].position;
                    float rotation = -obstacleTransforms[i].rotation.eulerAngles.y * MathUtils.Deg2Rad();
                    Vector3 scale = obstacleTransforms[i].lossyScale;

                    RectangularObstacle rectangularObstacle = new RectangularObstacle
                    {
                        center = new Float2(position.x, position.z),
                        size = new Float2(scale.x, scale.z),
                        rotation = rotation,
                        radius = navigationSystem.largestAgentRadius
                    };

                    List<Float2> corners = rectangularObstacle.GetCorners();
                    allCorners.Add(corners);

                    if (obstacleTransforms[i].GetComponent<WalkableObstacleMonobehaviour>() != null)
                    {
                        isObstacleWalkable.Add(true);
                    }
                    else
                    {
                        isObstacleWalkable.Add(false);
                    }
                }
            }

            // UnionPolygonFinder.FindUnionsForMultiplePolygons(allCorners);

            AABB bounds = new AABB
            {
                minX = -0.5f * worldSize,
                maxX = 0.5f * worldSize,
                minY = -0.5f * worldSize,
                maxY = 0.5f * worldSize,
            };

            int allCornersCount = allCorners.Count;
            for (int i = 0; i < allCornersCount; i++)
            {
                Obstacle obstacle = ObstacleUtils.Create(allCorners[i], bounds, 2.0f * worldSize, isObstacleWalkable[i]);
                obstacles.Add(obstacle);
            }

            // DebugObstacles(obstacles);
            return obstacles;
        }

        void AddRandomObstacles(List<Obstacle> obstacles)
        {
            RandomObstaclesSpawner obstaclesSpawner = FindAnyObjectByType<RandomObstaclesSpawner>();

            if (obstaclesSpawner != null)
            {
                List<Obstacle> additionalObstacles = obstaclesSpawner.CreateObstacles(worldSize, navigationSystem.largestAgentRadius);
                int additionalObstaclesCount = additionalObstacles.Count;
                for (int i = 0; i < additionalObstaclesCount; i++)
                {
                    obstacles.Add(additionalObstacles[i]);
                }
            }
        }

        void AddChainedObstacles(List<Obstacle> obstacles)
        {
            ChainedObstaclesSpawner obstaclesSpawner = FindAnyObjectByType<ChainedObstaclesSpawner>();

            if (obstaclesSpawner != null)
            {
                List<Obstacle> additionalObstacles = obstaclesSpawner.CreateObstacles(worldSize);
                int additionalObstaclesCount = additionalObstacles.Count;
                for (int i = 0; i < additionalObstaclesCount; i++)
                {
                    obstacles.Add(additionalObstacles[i]);
                }
            }
        }

        void OnDrawGizmos()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (navMeshDrawer != null)
            {
                navMeshDrawer.DrawNavMesh(navigationSystem.navMesh, displayNavmeshGizmos, displayUnwalkableEdges, cameraScaleMultiplier);
                navMeshDrawer.DrawNavMeshFunnelsGraph(navigationSystem.navMesh, navigationSystem.pathfinding, displayFunnelGizmos, displayFunnelPointNumbers, cameraScaleMultiplier);
                navMeshDrawer.DrawObstaclePushDirections(navigationSystem.navMesh, drawPushDirections, pushDirectionsDisplayPosition, pushDirectionsDisplaySize);
                gizmoDrawer.DrawAgentsGizmos(showPaths, agentTransforms, navigationSystem.agents);
            }

            if (drawPointNumbers)
            {
                DrawPointNumbers();
            }
            if (drawTriangleNumbers)
            {
                DrawTriangleNumbers();
            }
        }

        void DrawPointNumbers()
        {
            int allPointsCount = navigationSystem.navMesh.allPoints.Count;
            for (int i = 0; i < allPointsCount; i++)
            {
                Float2 pos2d = navigationSystem.navMesh.allPoints[i];
                navMeshDrawer.DrawNumber(pos2d, i, cameraScaleMultiplier);
            }
        }

        void DrawTriangleNumbers()
        {
            int allTriangleCentroidsCount = navigationSystem.navMesh.allTriangleCentroids.Count;
            for (int i = 0; i < allTriangleCentroidsCount; i++)
            {
                Float2 pos2d = navigationSystem.navMesh.allTriangleCentroids[i];
                navMeshDrawer.DrawNumber(pos2d, i, cameraScaleMultiplier);
            }
        }
    }
}
