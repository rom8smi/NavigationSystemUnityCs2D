using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Rts
{
    public class PlaneNavMeshDrawer
    {
        Mesh navMeshWalkableEdgesMesh;
        Mesh navMeshUnwalkableEdgesMesh;
        Mesh dirtyFillMesh;
        Mesh walkFillMesh;
        Mesh reusedFillMesh;
        Mesh dirtyBorderMesh;
        Mesh walkBorderMesh;
        Mesh reusedBorderMesh;

        Material walkableEdgesMaterial;
        Material unwalkableEdgesMaterial;
        Material dirtyFillMaterial;
        Material walkFillMaterial;
        Material reusedFillMaterial;
        Material dirtyBorderMaterial;
        Material walkBorderMaterial;
        Material reusedBorderMaterial;

        List<DelaunatorEdge> tempEdges;

        public void Start(
            Material walkableMaterial,
            Material unwalkableMaterial,
            Material inDirtyFillMaterial,
            Material inWalkFillMaterial,
            Material inReusedFillMaterial,
            Material inDirtyBorderMaterial,
            Material inWalkBorderMaterial,
            Material inReusedBorderMaterial)
        {
            walkableEdgesMaterial = walkableMaterial;
            unwalkableEdgesMaterial = unwalkableMaterial;
            dirtyFillMaterial = inDirtyFillMaterial;
            walkFillMaterial = inWalkFillMaterial;
            reusedFillMaterial = inReusedFillMaterial;
            dirtyBorderMaterial = inDirtyBorderMaterial;
            walkBorderMaterial = inWalkBorderMaterial;
            reusedBorderMaterial = inReusedBorderMaterial;

            tempEdges = new List<DelaunatorEdge>();
            navMeshWalkableEdgesMesh = DemoMeshBuilder.CreateDynamicMesh("NavMeshWalkableEdgesMesh");
            navMeshUnwalkableEdgesMesh = DemoMeshBuilder.CreateDynamicMesh("NavMeshUnwalkableEdgesMesh");
            dirtyFillMesh = DemoMeshBuilder.CreateDynamicMesh("TileDirtyFillMesh");
            walkFillMesh = DemoMeshBuilder.CreateDynamicMesh("TileWalkFillMesh");
            reusedFillMesh = DemoMeshBuilder.CreateDynamicMesh("TileReusedFillMesh");
            dirtyBorderMesh = DemoMeshBuilder.CreateDynamicMesh("TileDirtyBorderMesh");
            walkBorderMesh = DemoMeshBuilder.CreateDynamicMesh("TileWalkBorderMesh");
            reusedBorderMesh = DemoMeshBuilder.CreateDynamicMesh("TileReusedBorderMesh");
        }

        public void Rebuild(NavMesh navMesh, DemoMeshBuilder meshBuilder, float worldSpan)
        {
            float lineWidth = MathUtils.Max(0.2f, worldSpan * 0.002f);
            navMesh.delaunator.GetEdges(tempEdges);
            BuildEdgeRibbonMesh(navMesh, true, 0.05f, lineWidth, navMeshWalkableEdgesMesh, meshBuilder);
            BuildEdgeRibbonMesh(navMesh, false, 0.10f, lineWidth, navMeshUnwalkableEdgesMesh, meshBuilder);
            RebuildTileStateMeshes(navMesh, meshBuilder, worldSpan);
        }

        void RebuildTileStateMeshes(NavMesh navMesh, DemoMeshBuilder meshBuilder, float worldSpan)
        {
            dirtyFillMesh.Clear();
            walkFillMesh.Clear();
            reusedFillMesh.Clear();
            dirtyBorderMesh.Clear();
            walkBorderMesh.Clear();
            reusedBorderMesh.Clear();

            if (navMesh.builderMode != NavMeshBuilderMode.TILED_FIXED_POINT ||
                !navMesh.tiledFixedPointBuilder.hasGrid)
            {
                return;
            }

            int tilesCount = navMesh.tiledFixedPointBuilder.tiles.Count;
            if (tilesCount == 0)
            {
                return;
            }

            int geomDirtyCount = navMesh.tiledFixedPointBuilder.tileGeomDirty.Count;
            int walkDirtyCount = navMesh.tiledFixedPointBuilder.tileWalkDirty.Count;
            float borderWidth = MathUtils.Max(0.35f, worldSpan * 0.0035f);
            float halfBorder = borderWidth * 0.5f;
            float fillInset = MathUtils.Max(0.15f, borderWidth * 0.5f);

            BuildTileStateBucket(navMesh, meshBuilder, 0, tilesCount, geomDirtyCount, walkDirtyCount, fillInset, halfBorder, reusedFillMesh, reusedBorderMesh);
            BuildTileStateBucket(navMesh, meshBuilder, 1, tilesCount, geomDirtyCount, walkDirtyCount, fillInset, halfBorder, walkFillMesh, walkBorderMesh);
            BuildTileStateBucket(navMesh, meshBuilder, 2, tilesCount, geomDirtyCount, walkDirtyCount, fillInset, halfBorder, dirtyFillMesh, dirtyBorderMesh);
        }

        void BuildTileStateBucket(
            NavMesh navMesh,
            DemoMeshBuilder meshBuilder,
            int targetState,
            int tilesCount,
            int geomDirtyCount,
            int walkDirtyCount,
            float fillInset,
            float halfBorder,
            Mesh targetFillMesh,
            Mesh targetBorderMesh)
        {
            meshBuilder.ClearBuffers();
            for (int t = 0; t < tilesCount; t++)
            {
                bool isDirty = (t < geomDirtyCount && navMesh.tiledFixedPointBuilder.tileGeomDirty[t] != 0);
                bool isWalk = (!isDirty && t < walkDirtyCount && navMesh.tiledFixedPointBuilder.tileWalkDirty[t] != 0);
                int state = isDirty ? 2 : (isWalk ? 1 : 0);
                if (state == targetState)
                {
                    AABB tb = navMesh.tiledFixedPointBuilder.tiles[t].bounds;
                    Vector3 minWorld = DemoCoordinateUtils.SimToWorld(new Float2(tb.minX + fillInset, tb.maxY - fillInset), 0.02f);
                    Vector3 maxWorld = DemoCoordinateUtils.SimToWorld(new Float2(tb.maxX - fillInset, tb.minY + fillInset), 0.02f);
                    meshBuilder.AppendRectQuad(minWorld, maxWorld, 0.02f);
                }
            }
            if (meshBuilder.tempVertices.Count > 0)
            {
                meshBuilder.ApplyToMesh(targetFillMesh);
            }

            meshBuilder.ClearBuffers();
            float borderWidth = halfBorder * 2.0f;
            for (int t = 0; t < tilesCount; t++)
            {
                bool isDirty = (t < geomDirtyCount && navMesh.tiledFixedPointBuilder.tileGeomDirty[t] != 0);
                bool isWalk = (!isDirty && t < walkDirtyCount && navMesh.tiledFixedPointBuilder.tileWalkDirty[t] != 0);
                int state = isDirty ? 2 : (isWalk ? 1 : 0);
                if (state == targetState)
                {
                    AABB tb = navMesh.tiledFixedPointBuilder.tiles[t].bounds;
                    Vector3 c0 = DemoCoordinateUtils.SimToWorld(new Float2(tb.minX + halfBorder, tb.minY + halfBorder), 0.04f);
                    Vector3 c1 = DemoCoordinateUtils.SimToWorld(new Float2(tb.maxX - halfBorder, tb.minY + halfBorder), 0.04f);
                    Vector3 c2 = DemoCoordinateUtils.SimToWorld(new Float2(tb.maxX - halfBorder, tb.maxY - halfBorder), 0.04f);
                    Vector3 c3 = DemoCoordinateUtils.SimToWorld(new Float2(tb.minX + halfBorder, tb.maxY - halfBorder), 0.04f);
                    meshBuilder.AppendRibbonQuad(c0, c1, borderWidth);
                    meshBuilder.AppendRibbonQuad(c1, c2, borderWidth);
                    meshBuilder.AppendRibbonQuad(c2, c3, borderWidth);
                    meshBuilder.AppendRibbonQuad(c3, c0, borderWidth);
                }
            }
            if (meshBuilder.tempVertices.Count > 0)
            {
                meshBuilder.ApplyToMesh(targetBorderMesh);
            }
        }

        public void Draw(bool showNavMesh)
        {
            if (showNavMesh)
            {
                DrawIfNonEmpty(reusedFillMesh, reusedFillMaterial);
                DrawIfNonEmpty(walkFillMesh, walkFillMaterial);
                DrawIfNonEmpty(dirtyFillMesh, dirtyFillMaterial);
                DrawIfNonEmpty(reusedBorderMesh, reusedBorderMaterial);
                DrawIfNonEmpty(walkBorderMesh, walkBorderMaterial);
                DrawIfNonEmpty(dirtyBorderMesh, dirtyBorderMaterial);
                DrawIfNonEmpty(navMeshWalkableEdgesMesh, walkableEdgesMaterial);
                DrawIfNonEmpty(navMeshUnwalkableEdgesMesh, unwalkableEdgesMaterial);
            }
        }

        void DrawIfNonEmpty(Mesh mesh, Material material)
        {
            if (mesh != null && mesh.vertexCount > 0 && material != null)
            {
                Graphics.DrawMesh(mesh, Matrix4x4.identity, material, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        public void Dispose()
        {
            DestroyMesh(ref navMeshWalkableEdgesMesh);
            DestroyMesh(ref navMeshUnwalkableEdgesMesh);
            DestroyMesh(ref dirtyFillMesh);
            DestroyMesh(ref walkFillMesh);
            DestroyMesh(ref reusedFillMesh);
            DestroyMesh(ref dirtyBorderMesh);
            DestroyMesh(ref walkBorderMesh);
            DestroyMesh(ref reusedBorderMesh);
        }

        void DestroyMesh(ref Mesh mesh)
        {
            if (mesh != null)
            {
                UnityEngine.Object.Destroy(mesh);
                mesh = null;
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

            int edgesCount = tempEdges.Count;
            int walkabilityCount = navMesh.edgesWalkability.Count;
            for (int i = 0; i < edgesCount; i++)
            {
                DelaunatorEdge edge = tempEdges[i];
                if (edge.index >= 0 && edge.index < walkabilityCount && navMesh.edgesWalkability[edge.index] == wantWalkable)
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
