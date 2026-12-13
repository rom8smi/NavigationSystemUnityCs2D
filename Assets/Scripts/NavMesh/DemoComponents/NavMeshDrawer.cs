using System.Collections.Generic;
using UnityEngine;
using GenericCode;
using DelaunatorSharp;

namespace TriangulationNavigation
{
    public class NavMeshDrawer
    {
        Mesh navMeshSurface;

        public NavMeshDrawer()
        {
        }

        public void CreateNavMeshSurfaceDrawer(NavMesh navMesh)
        {
            if (navMeshSurface != null)
            {
                Object.Destroy(navMeshSurface);
                navMeshSurface = null;
            }

            List<DelaunatorTriangle> triangles = navMesh.delaunator.GetTriangles();

            List<Vector3> meshVertices = new List<Vector3>();
            List<int> meshTriangles = new List<int>();
            List<Vector3> meshNormals = new List<Vector3>();

            int trianglesCount = triangles.Count;
            for (int i = 0; i < trianglesCount; i++)
            {
                if (navMesh.trianglesWalkability[i] == -1)
                {
                    DelaunatorTriangle triangle = triangles[i];

                    meshVertices.Add(ToVector3(navMesh.allPoints[triangle.p0]));
                    meshTriangles.Add(meshVertices.Count - 1);
                    meshNormals.Add(new Vector3(0.0f, 0.0f, 1.0f));

                    meshVertices.Add(ToVector3(navMesh.allPoints[triangle.p1]));
                    meshTriangles.Add(meshVertices.Count - 1);
                    meshNormals.Add(new Vector3(0.0f, 0.0f, 1.0f));

                    meshVertices.Add(ToVector3(navMesh.allPoints[triangle.p2]));
                    meshTriangles.Add(meshVertices.Count - 1);
                    meshNormals.Add(new Vector3(0.0f, 0.0f, 1.0f));
                }
            }

            navMeshSurface = new Mesh();
            navMeshSurface.vertices = meshVertices.ToArray();
            navMeshSurface.triangles = meshTriangles.ToArray();
            navMeshSurface.normals = meshNormals.ToArray();
        }

        Vector3 ToVector3(Float2 p)
        {
            return new Vector3(p.x, 0.0f, p.y);
        }

        public void DrawSurface(Material navMeshSurfaceMaterial, bool displayNavmeshGizmos)
        {
            if (displayNavmeshGizmos && navMeshSurface != null && navMeshSurface.vertexCount > 0)
            {
                Graphics.DrawMesh(navMeshSurface, Vector3.zero, Quaternion.identity, navMeshSurfaceMaterial, 0);
            }
        }

        public void DrawNavMesh(NavMesh navMesh, bool displayNavmeshGizmos, bool displayUnwalkableEdges, float cubeSizeMultiplier)
        {
            if (displayNavmeshGizmos)
            {
                Gizmos.color = new Color(0.05f, 0.05f, 0.05f, 1.0f);

                int allPointsCount = navMesh.allPoints.Count;
                for (int i = 0; i < allPointsCount; i++)
                {
                    Vector3 point = ToVector3(navMesh.allPoints[i]);
                    Gizmos.DrawCube(point, Vector3.one * 0.5f * cubeSizeMultiplier);
                }

                List<DelaunatorEdge> edges = navMesh.delaunator.GetEdges();
                int edgesCount = edges.Count;
                for (int i = 0; i < edgesCount; i++)
                {
                    int edgeIndex = edges[i].index;

                    Color c = Color.blue;
                    bool displayEdge = true;

                    if (!navMesh.edgesWalkability[edgeIndex])
                    {
                        c = Color.red;
                        if (!displayUnwalkableEdges)
                        {
                            displayEdge = false;
                        }
                    }

                    if (displayEdge)
                    {
                        Gizmos.color = c;

                        int p = edges[i].p;
                        int q = edges[i].q;

                        GizmoDrawer.DrawGizmosLine(navMesh.allPoints[p], navMesh.allPoints[q]);
                    }
                }
            }
        }

        public void DrawNavMeshFunnelsGraph(NavMesh navMesh, Pathfinding pathfinding, bool displayFunnelGizmos, bool displayFunnelPointNumbers, float cameraScaleMultiplier)
        {
            if (displayFunnelGizmos)
            {
                Gizmos.color = new Color(0.5f, 0.05f, 0.05f, 1.0f);

                int nodePositionsCount = pathfinding.nodePositions.Count;
                for (int i = 0; i < nodePositionsCount; i++)
                {
                    Vector3 point = ToVector3(pathfinding.nodePositions[i]);
                    Gizmos.DrawCube(point, Vector3.one * 0.5f * cameraScaleMultiplier);

                    if(displayFunnelPointNumbers)
                    {
                        DrawNumber(pathfinding.nodePositions[i], i, cameraScaleMultiplier);
                    }
                }

                if (pathfinding.triangleEdgesMode && pathfinding.edgeNodeNeighbourCounts.Count > 0)
                {
                    int edgeNodeCount = pathfinding.edgeNodeNeighbourCounts.Count;
                    for (int i = 0; i < edgeNodeCount; i++)
                    {
                        int currentNodeNeighboursCount = pathfinding.edgeNodeNeighbourCounts[i];
                        int offset = i * pathfinding.edgeNodeNeighbourStride;
                        for (int j = 0; j < currentNodeNeighboursCount; j++)
                        {
                            int neighbourIndex = pathfinding.edgeNodeNeighbours[offset + j];

                            GizmoDrawer.DrawGizmosLine(pathfinding.nodePositions[i], pathfinding.nodePositions[neighbourIndex]);

                            Float2 parallelDirection = (pathfinding.nodePositions[neighbourIndex] - pathfinding.nodePositions[i]).Normalized() * 3.0f;
                            Float2 perpendicularDirection = VectorUtils.PerpendicularCounterClockwise(parallelDirection);

                            GizmoDrawer.DrawGizmosLine(
                                pathfinding.nodePositions[neighbourIndex] - 0.5f * (parallelDirection + perpendicularDirection),
                                pathfinding.nodePositions[neighbourIndex]);
                        }
                    }
                }
                else
                {
                    int nodeNeighboursCount = pathfinding.nodeNeighbours.Count;
                    for (int i = 0; i < nodeNeighboursCount; i++)
                    {
                        int currentNodeNeighboursCount = pathfinding.nodeNeighbours[i].Count;
                        for (int j = 0; j < currentNodeNeighboursCount; j++)
                        {
                            int neighbourIndex = pathfinding.nodeNeighbours[i][j];

                            GizmoDrawer.DrawGizmosLine(pathfinding.nodePositions[i], pathfinding.nodePositions[neighbourIndex]);

                            Float2 parallelDirection = (pathfinding.nodePositions[neighbourIndex] - pathfinding.nodePositions[i]).Normalized() * 3.0f;
                            Float2 perpendicularDirection = VectorUtils.PerpendicularCounterClockwise(parallelDirection);

                            GizmoDrawer.DrawGizmosLine(
                                pathfinding.nodePositions[neighbourIndex] - 0.5f * (parallelDirection + perpendicularDirection),
                                pathfinding.nodePositions[neighbourIndex]);
                        }
                    }
                }
            }
        }

        public void DrawObstaclePushDirections(NavMesh navMesh, bool displayPushDirections, List<Float2> positions, float size)
        {
            if (displayPushDirections)
            {
                Gizmos.color = new Color(0.05f, 0.05f, 0.05f, 1.0f);
                float epsilon = 0.001f;

                int positionsCount = positions.Count;
                for (int i = 0; i < positionsCount; i++)
                {
                    GetNearestWalkablePositionResult getNearestWalkablePositionResult = navMesh.GetNearestWalkablePosition(positions[i], epsilon);

                    if (getNearestWalkablePositionResult.wasMoved)
                    {
                        Vector3 point = ToVector3(positions[i]);
                        Gizmos.DrawCube(point, Vector3.one * 0.3f);

                        Float2 direction = (getNearestWalkablePositionResult.position - positions[i]).Normalized();
                        GizmoDrawer.DrawGizmosLine(positions[i], positions[i] + direction * size);
                    }

                }
            }
        }

        public void DrawNumber(Float2 pos2d, int number, float cameraScaleMultiplier)
        {
#if UNITY_EDITOR
            Vector3 pos = new Vector3(pos2d.x, 0.0f, pos2d.y) - new Vector3(1.5f, 0.0f, -3.5f) * cameraScaleMultiplier;
            UnityEditor.Handles.Label(pos, $"{number}");
#endif
        }
    }
}
