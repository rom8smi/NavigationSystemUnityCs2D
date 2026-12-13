using UnityEngine;
using UnityEngine.Rendering;

namespace Rts
{
    public class PlaneNavMeshDrawer
    {
        Mesh navMeshWalkableEdgesMesh;
        Mesh navMeshUnwalkableEdgesMesh;
        Material walkableEdgesMaterial;
        Material unwalkableEdgesMaterial;

        public void Start(Material walkableMaterial, Material unwalkableMaterial)
        {
            walkableEdgesMaterial = walkableMaterial;
            unwalkableEdgesMaterial = unwalkableMaterial;
            navMeshWalkableEdgesMesh = DemoMeshBuilder.CreateDynamicMesh("NavMeshWalkableEdgesMesh");
            navMeshUnwalkableEdgesMesh = DemoMeshBuilder.CreateDynamicMesh("NavMeshUnwalkableEdgesMesh");
        }

        public void Rebuild(NavMesh navMesh, DemoMeshBuilder meshBuilder)
        {
            BuildEdgeRibbonMesh(navMesh, true, 0.05f, 0.2f, navMeshWalkableEdgesMesh, meshBuilder);
            BuildEdgeRibbonMesh(navMesh, false, 0.10f, 0.2f, navMeshUnwalkableEdgesMesh, meshBuilder);
        }

        public void Draw(bool showNavMesh)
        {
            if (showNavMesh)
            {
                if (navMeshWalkableEdgesMesh != null && navMeshWalkableEdgesMesh.vertexCount > 0)
                {
                    Graphics.DrawMesh(navMeshWalkableEdgesMesh, Matrix4x4.identity, walkableEdgesMaterial, 0, null, 0, null, ShadowCastingMode.Off, false);
                }
                if (navMeshUnwalkableEdgesMesh != null && navMeshUnwalkableEdgesMesh.vertexCount > 0)
                {
                    Graphics.DrawMesh(navMeshUnwalkableEdgesMesh, Matrix4x4.identity, unwalkableEdgesMaterial, 0, null, 0, null, ShadowCastingMode.Off, false);
                }
            }
        }

        public void Dispose()
        {
            if (navMeshWalkableEdgesMesh != null)
            {
                UnityEngine.Object.Destroy(navMeshWalkableEdgesMesh);
                navMeshWalkableEdgesMesh = null;
            }
            if (navMeshUnwalkableEdgesMesh != null)
            {
                UnityEngine.Object.Destroy(navMeshUnwalkableEdgesMesh);
                navMeshUnwalkableEdgesMesh = null;
            }
        }

        void BuildEdgeRibbonMesh(
            NavMesh navMesh,
            bool wantWalkable,
            float yOffset,
            float width,
            Mesh targetMesh,
            DemoMeshBuilder meshBuilder)
        {
            meshBuilder.ClearBuffers();

            int edgesCount = navMesh.allEdges.Count;
            for (int i = 0; i < edgesCount; i++)
            {
                DelaunatorEdge edge = navMesh.allEdges[i];
                if (navMesh.edgesWalkability[edge.index] == wantWalkable)
                {
                    meshBuilder.AppendRibbonQuad(
                        DemoCoordinateUtils.SimToWorld(navMesh.allPoints[edge.p], yOffset),
                        DemoCoordinateUtils.SimToWorld(navMesh.allPoints[edge.q], yOffset),
                        width);
                }
            }

            meshBuilder.ApplyToMesh(targetMesh);
        }
    }
}
