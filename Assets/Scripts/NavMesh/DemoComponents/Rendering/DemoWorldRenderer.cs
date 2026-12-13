using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Rts
{
    public class DemoWorldRenderer
    {
        readonly DemoMeshBuilder meshBuilder = new DemoMeshBuilder();
        readonly PlaneNavMeshDrawer planeNavMeshDrawer = new PlaneNavMeshDrawer();

        GameObject groundPlaneObject;
        GameObject manualTargetObject;

        Mesh capsuleMesh;
        Mesh boxMesh;
        Mesh xzQuadMesh;

        Mesh selectionMarksMesh;
        Mesh pathLinesMesh;
        Mesh pathWaypointsMesh;

        Material groundMaterial;
        Material walkableEdgesMaterial;
        Material unwalkableEdgesMaterial;
        Material selectionMarksMaterial;
        Material pathLinesMaterial;
        Material pathWaypointsMaterial;
        Material manualTargetMaterial;
        Material defaultObstacleMaterial;

        Dictionary<int, Material> colorInstancedMaterials;
        Dictionary<int, List<Matrix4x4>> agentBatchesByColorKey;
        List<int> activeColorKeys;
        Matrix4x4[] instancedMatrixBuffer;
        List<Material> createdMaterials;
        readonly List<int> tempPathAgentIndices = new List<int>();

        public void Start()
        {
            colorInstancedMaterials = new Dictionary<int, Material>();
            agentBatchesByColorKey = new Dictionary<int, List<Matrix4x4>>();
            activeColorKeys = new List<int>();
            instancedMatrixBuffer = new Matrix4x4[1023];
            createdMaterials = new List<Material>();

            GameObject tempCapsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsuleMesh = tempCapsule.GetComponent<MeshFilter>().sharedMesh;
            UnityEngine.Object.DestroyImmediate(tempCapsule);

            GameObject tempCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            boxMesh = tempCube.GetComponent<MeshFilter>().sharedMesh;
            UnityEngine.Object.DestroyImmediate(tempCube);

            xzQuadMesh = DemoMeshBuilder.CreateXzUnitQuadMesh();

            selectionMarksMesh = DemoMeshBuilder.CreateDynamicMesh("SelectionMarksMesh");
            pathLinesMesh = DemoMeshBuilder.CreateDynamicMesh("PathLinesMesh");
            pathWaypointsMesh = DemoMeshBuilder.CreateDynamicMesh("PathWaypointsMesh");

            groundMaterial = CreateLitMaterial(new Color(0.5f, 0.6f, 0.2f, 1.0f), false);
            walkableEdgesMaterial = CreateUnlitMaterial(new Color(0.0f, 0.4f, 0.8f, 1.0f));
            unwalkableEdgesMaterial = CreateUnlitMaterial(new Color(0.8f, 0.4f, 0.0f, 1.0f));
            selectionMarksMaterial = CreateUnlitMaterial(new Color(1.0f, 0.95f, 0.1f, 1.0f));
            pathLinesMaterial = CreateUnlitMaterial(new Color(0.05f, 0.05f, 0.05f, 1.0f));
            pathWaypointsMaterial = CreateUnlitMaterial(new Color(0.95f, 0.15f, 0.15f, 1.0f));
            manualTargetMaterial = CreateUnlitMaterial(new Color(1.0f, 0.1f, 0.8f, 1.0f));
            defaultObstacleMaterial = GetOrCreateInstancedMaterial(new Float3Data(0.53f, 0.42f, 0.235f));

            planeNavMeshDrawer.Start(walkableEdgesMaterial, unwalkableEdgesMaterial);

            groundPlaneObject = new GameObject("GroundPlane");
            MeshFilter groundFilter = groundPlaneObject.AddComponent<MeshFilter>();
            groundFilter.sharedMesh = xzQuadMesh;
            MeshRenderer groundRenderer = groundPlaneObject.AddComponent<MeshRenderer>();
            groundRenderer.sharedMaterial = groundMaterial;
            groundRenderer.shadowCastingMode = ShadowCastingMode.Off;
            groundRenderer.receiveShadows = false;
            groundPlaneObject.transform.position = Vector3.zero;
            groundPlaneObject.transform.localScale = new Vector3(100.0f, 1.0f, 100.0f);

            manualTargetObject = new GameObject("ManualTarget");
            MeshFilter targetFilter = manualTargetObject.AddComponent<MeshFilter>();
            targetFilter.sharedMesh = capsuleMesh;
            MeshRenderer targetRenderer = manualTargetObject.AddComponent<MeshRenderer>();
            targetRenderer.sharedMaterial = manualTargetMaterial;
            targetRenderer.shadowCastingMode = ShadowCastingMode.Off;
            targetRenderer.receiveShadows = false;
            manualTargetObject.transform.localScale = new Vector3(1.2f, 1.0f, 1.2f);
            manualTargetObject.SetActive(false);
        }

        public void SyncManualTarget(bool hasManualTarget, Float2 manualTargetPosition)
        {
            if (manualTargetObject != null)
            {
                manualTargetObject.SetActive(hasManualTarget);
                if (hasManualTarget)
                {
                    manualTargetObject.transform.position = DemoCoordinateUtils.SimToWorld(manualTargetPosition, 1.0f);
                }
            }
        }

        public void RebuildNavMesh(NavMesh navMesh)
        {
            planeNavMeshDrawer.Rebuild(navMesh, meshBuilder);
        }

        public void Render(
            NavigationSystem navigationSystem,
            NavigationTestsSystem navigationTestsSystem,
            DemoInteractionSystem interactionSystem)
        {
            if (manualTargetObject != null && interactionSystem.hasManualTarget)
            {
                manualTargetObject.transform.position = DemoCoordinateUtils.SimToWorld(interactionSystem.manualTargetPosition, 1.0f);
            }

            planeNavMeshDrawer.Draw(interactionSystem.showNavMesh);

            // Draw Obstacles (GPU-instanced batches)
            List<VisibleObstacleData> visibleObstacles = navigationTestsSystem.visibleObstacles;
            int obstaclesCount = visibleObstacles.Count;
            if (obstaclesCount > 0)
            {
                int batchCount = 0;
                for (int i = 0; i < obstaclesCount; i++)
                {
                    VisibleObstacleData obs = visibleObstacles[i];
                    Quaternion rot = Quaternion.Euler(0.0f, -obs.rotation * MathUtils.Rad2Deg(), 0.0f);
                    instancedMatrixBuffer[batchCount] = Matrix4x4.TRS(
                        DemoCoordinateUtils.SimToWorld(obs.center, 1.0f),
                        rot,
                        new Vector3(obs.size.x, obs.size.y, obs.size.z));
                    batchCount++;

                    if (batchCount == 1023 || i == obstaclesCount - 1)
                    {
                        Graphics.DrawMeshInstanced(boxMesh, 0, defaultObstacleMaterial, instancedMatrixBuffer, batchCount, null, ShadowCastingMode.Off, false);
                        batchCount = 0;
                    }
                }
            }

            // Draw Agents (GPU-instanced batches grouped by color key)
            int activeKeyCount = activeColorKeys.Count;
            for (int k = 0; k < activeKeyCount; k++)
            {
                agentBatchesByColorKey[activeColorKeys[k]].Clear();
            }

            int agentsCount = navigationSystem.agents.Count;
            int agentColorsCount = navigationTestsSystem.agentColors.Count;
            for (int i = 0; i < agentsCount; i++)
            {
                int typeIdx = navigationSystem.agents[i].agentTypeIndex;
                Float3Data col = i < agentColorsCount ? navigationTestsSystem.agentColors[i] : new Float3Data(0.0f, 0.0f, 1.0f);
                int key = GetColorKey(col);

                List<Matrix4x4> list;
                if (!agentBatchesByColorKey.TryGetValue(key, out list))
                {
                    list = new List<Matrix4x4>();
                    agentBatchesByColorKey[key] = list;
                    activeColorKeys.Add(key);
                    GetOrCreateInstancedMaterial(col);
                }

                float diameter = 2.0f * navigationSystem.agentTypes[typeIdx].radius;
                Vector3 scale = navigationSystem.agentTypes[typeIdx].isStatic
                    ? new Vector3(diameter, diameter, diameter)
                    : new Vector3(diameter, 1.0f, diameter);

                Float2 pos = navigationSystem.agentPositions[i];
                list.Add(Matrix4x4.TRS(DemoCoordinateUtils.SimToWorld(pos, 1.0f), Quaternion.identity, scale));
            }

            activeKeyCount = activeColorKeys.Count;
            for (int k = 0; k < activeKeyCount; k++)
            {
                int key = activeColorKeys[k];
                List<Matrix4x4> list = agentBatchesByColorKey[key];
                int total = list.Count;
                if (total > 0)
                {
                    Material mat = colorInstancedMaterials[key];
                    int offset = 0;
                    while (offset < total)
                    {
                        int chunk = total - offset;
                        if (chunk > 1023)
                        {
                            chunk = 1023;
                        }
                        for (int j = 0; j < chunk; j++)
                        {
                            instancedMatrixBuffer[j] = list[offset + j];
                        }
                        Graphics.DrawMeshInstanced(capsuleMesh, 0, mat, instancedMatrixBuffer, chunk, null, ShadowCastingMode.Off, false);
                        offset += chunk;
                    }
                }
            }

            // Draw selection marks
            meshBuilder.ClearBuffers();
            int selectedCount = interactionSystem.selectedAgents.Count;
            for (int i = 0; i < selectedCount; i++)
            {
                int idx = interactionSystem.selectedAgents[i];
                if (idx >= 0 && idx < agentsCount)
                {
                    int typeIdx = navigationSystem.agents[idx].agentTypeIndex;
                    float diameter = navigationSystem.agentTypes[typeIdx].radius * 2.8f;
                    meshBuilder.AppendCircleDisc(DemoCoordinateUtils.SimToWorld(navigationSystem.agentPositions[idx], 0.25f), diameter, 24);
                }
            }
            selectionMarksMesh.Clear();
            if (meshBuilder.tempVertices.Count > 0)
            {
                meshBuilder.ApplyToMesh(selectionMarksMesh);
                Graphics.DrawMesh(selectionMarksMesh, Matrix4x4.identity, selectionMarksMaterial, 0, null, 0, null, ShadowCastingMode.Off, false);
            }

            // Draw agent paths + waypoints
            tempPathAgentIndices.Clear();
            if (interactionSystem.showPaths)
            {
                for (int i = 0; i < agentsCount; i++)
                {
                    if (navigationSystem.agents[i].followingPath)
                    {
                        tempPathAgentIndices.Add(i);
                    }
                }
            }
            else if (selectedCount > 0)
            {
                for (int i = 0; i < selectedCount; i++)
                {
                    int idx = interactionSystem.selectedAgents[i];
                    if (idx >= 0 && idx < agentsCount && navigationSystem.agents[idx].followingPath)
                    {
                        tempPathAgentIndices.Add(idx);
                    }
                }
            }

            int pathAgentsCount = tempPathAgentIndices.Count;
            pathLinesMesh.Clear();
            pathWaypointsMesh.Clear();
            if (pathAgentsCount > 0)
            {
                meshBuilder.ClearBuffers();
                for (int i = 0; i < pathAgentsCount; i++)
                {
                    int idx = tempPathAgentIndices[i];
                    Agent agent = navigationSystem.agents[idx];
                    int wpCount = agent.waypoints.Count;
                    Vector3 prev = DemoCoordinateUtils.SimToWorld(navigationSystem.agentPositions[idx], 0.30f);
                    for (int w = agent.currentWaypointIndex; w < wpCount; w++)
                    {
                        Vector3 cur = DemoCoordinateUtils.SimToWorld(agent.waypoints[w], 0.30f);
                        meshBuilder.AppendRibbonQuad(prev, cur, 0.25f);
                        prev = cur;
                    }
                }
                if (meshBuilder.tempVertices.Count > 0)
                {
                    meshBuilder.ApplyToMesh(pathLinesMesh);
                    Graphics.DrawMesh(pathLinesMesh, Matrix4x4.identity, pathLinesMaterial, 0, null, 0, null, ShadowCastingMode.Off, false);
                }

                meshBuilder.ClearBuffers();
                for (int i = 0; i < pathAgentsCount; i++)
                {
                    int idx = tempPathAgentIndices[i];
                    Agent agent = navigationSystem.agents[idx];
                    int wpCount = agent.waypoints.Count;
                    for (int w = agent.currentWaypointIndex; w < wpCount; w++)
                    {
                        meshBuilder.AppendSquareQuad(DemoCoordinateUtils.SimToWorld(agent.waypoints[w], 0.32f), 0.65f);
                    }
                }
                if (meshBuilder.tempVertices.Count > 0)
                {
                    meshBuilder.ApplyToMesh(pathWaypointsMesh);
                    Graphics.DrawMesh(pathWaypointsMesh, Matrix4x4.identity, pathWaypointsMaterial, 0, null, 0, null, ShadowCastingMode.Off, false);
                }
            }
        }

        public void Dispose()
        {
            if (groundPlaneObject != null)
            {
                UnityEngine.Object.Destroy(groundPlaneObject);
                groundPlaneObject = null;
            }
            if (manualTargetObject != null)
            {
                UnityEngine.Object.Destroy(manualTargetObject);
                manualTargetObject = null;
            }

            planeNavMeshDrawer.Dispose();
            DestroyMeshIfAlive(ref xzQuadMesh);
            DestroyMeshIfAlive(ref selectionMarksMesh);
            DestroyMeshIfAlive(ref pathLinesMesh);
            DestroyMeshIfAlive(ref pathWaypointsMesh);

            if (createdMaterials != null)
            {
                int matCount = createdMaterials.Count;
                for (int i = 0; i < matCount; i++)
                {
                    if (createdMaterials[i] != null)
                    {
                        UnityEngine.Object.Destroy(createdMaterials[i]);
                    }
                }
                createdMaterials.Clear();
            }
        }

        void DestroyMeshIfAlive(ref Mesh mesh)
        {
            if (mesh != null)
            {
                UnityEngine.Object.Destroy(mesh);
                mesh = null;
            }
        }

        Material CreateLitMaterial(Color color, bool instanced)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }
            Material mat = new Material(shader);
            mat.color = color;
            mat.enableInstancing = instanced;
            mat.SetFloat("_Glossiness", 0.0f);
            mat.SetFloat("_Metallic", 0.0f);
            mat.SetFloat("_SpecularHighlights", 0.0f);
            mat.SetFloat("_GlossyReflections", 0.0f);
            mat.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            mat.EnableKeyword("_GLOSSYREFLECTIONS_OFF");
            createdMaterials.Add(mat);
            return mat;
        }

        Material CreateUnlitMaterial(Color color)
        {
            Shader shader = Shader.Find("Unlit/Color");
            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }
            Material mat = new Material(shader);
            mat.color = color;
            createdMaterials.Add(mat);
            return mat;
        }

        Material GetOrCreateInstancedMaterial(Float3Data color)
        {
            int key = GetColorKey(color);

            Material existing;
            if (colorInstancedMaterials.TryGetValue(key, out existing))
            {
                return existing;
            }

            Material mat = CreateLitMaterial(new Color(color.x, color.y, color.z, 1.0f), true);
            colorInstancedMaterials[key] = mat;
            return mat;
        }

        int GetColorKey(Float3Data color)
        {
            int r = MathUtils.Clamp(MathUtils.RoundToInt(color.x * 255.0f), 0, 255);
            int g = MathUtils.Clamp(MathUtils.RoundToInt(color.y * 255.0f), 0, 255);
            int b = MathUtils.Clamp(MathUtils.RoundToInt(color.z * 255.0f), 0, 255);
            return (r << 16) | (g << 8) | b;
        }
    }
}
