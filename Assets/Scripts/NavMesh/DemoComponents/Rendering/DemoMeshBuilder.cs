using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Rts
{
    public class DemoMeshBuilder
    {
        public readonly List<Vector3> tempVertices = new List<Vector3>();
        public readonly List<int> tempTriangles = new List<int>();
        public readonly List<Vector3> tempNormals = new List<Vector3>();

        public static Mesh CreateDynamicMesh(string meshName)
        {
            Mesh mesh = new Mesh();
            mesh.name = meshName;
            mesh.indexFormat = IndexFormat.UInt32;
            mesh.MarkDynamic();
            return mesh;
        }

        public static Mesh CreateXzUnitQuadMesh()
        {
            Mesh mesh = new Mesh();
            mesh.name = "XzUnitQuad";
            mesh.vertices = new Vector3[]
            {
                new Vector3(-0.5f, 0.0f, -0.5f),
                new Vector3(-0.5f, 0.0f, 0.5f),
                new Vector3(0.5f, 0.0f, 0.5f),
                new Vector3(0.5f, 0.0f, -0.5f)
            };
            mesh.triangles = new int[] { 0, 1, 2, 0, 2, 3 };
            mesh.normals = new Vector3[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            return mesh;
        }

        public void ClearBuffers()
        {
            tempVertices.Clear();
            tempTriangles.Clear();
            tempNormals.Clear();
        }

        public void AppendRibbonQuad(Vector3 a, Vector3 b, float width)
        {
            float dx = b.x - a.x;
            float dz = b.z - a.z;
            float len = MathUtils.Sqrt(dx * dx + dz * dz);
            if (len < 0.0001f)
            {
                return;
            }

            Vector3 perp = new Vector3(-dz, 0.0f, dx) * (0.5f * width / len);
            int vBase = tempVertices.Count;

            tempVertices.Add(a - perp);
            tempVertices.Add(a + perp);
            tempVertices.Add(b + perp);
            tempVertices.Add(b - perp);

            tempTriangles.Add(vBase);
            tempTriangles.Add(vBase + 1);
            tempTriangles.Add(vBase + 2);
            tempTriangles.Add(vBase);
            tempTriangles.Add(vBase + 2);
            tempTriangles.Add(vBase + 3);

            tempNormals.Add(Vector3.up);
            tempNormals.Add(Vector3.up);
            tempNormals.Add(Vector3.up);
            tempNormals.Add(Vector3.up);
        }

        public void AppendSquareQuad(Vector3 center, float size)
        {
            float half = 0.5f * size;
            int vBase = tempVertices.Count;

            tempVertices.Add(new Vector3(center.x - half, center.y, center.z - half));
            tempVertices.Add(new Vector3(center.x - half, center.y, center.z + half));
            tempVertices.Add(new Vector3(center.x + half, center.y, center.z + half));
            tempVertices.Add(new Vector3(center.x + half, center.y, center.z - half));

            tempTriangles.Add(vBase);
            tempTriangles.Add(vBase + 1);
            tempTriangles.Add(vBase + 2);
            tempTriangles.Add(vBase);
            tempTriangles.Add(vBase + 2);
            tempTriangles.Add(vBase + 3);

            tempNormals.Add(Vector3.up);
            tempNormals.Add(Vector3.up);
            tempNormals.Add(Vector3.up);
            tempNormals.Add(Vector3.up);
        }

        public void AppendRectQuad(Vector3 minCorner, Vector3 maxCorner, float yOffset)
        {
            if (maxCorner.x <= minCorner.x || maxCorner.z <= minCorner.z)
            {
                return;
            }
            int vBase = tempVertices.Count;

            tempVertices.Add(new Vector3(minCorner.x, yOffset, minCorner.z));
            tempVertices.Add(new Vector3(minCorner.x, yOffset, maxCorner.z));
            tempVertices.Add(new Vector3(maxCorner.x, yOffset, maxCorner.z));
            tempVertices.Add(new Vector3(maxCorner.x, yOffset, minCorner.z));

            tempTriangles.Add(vBase);
            tempTriangles.Add(vBase + 1);
            tempTriangles.Add(vBase + 2);
            tempTriangles.Add(vBase);
            tempTriangles.Add(vBase + 2);
            tempTriangles.Add(vBase + 3);

            tempNormals.Add(Vector3.up);
            tempNormals.Add(Vector3.up);
            tempNormals.Add(Vector3.up);
            tempNormals.Add(Vector3.up);
        }

        public void AppendCircleDisc(Vector3 center, float diameter, int segments)
        {
            float radius = 0.5f * diameter;
            int vCenter = tempVertices.Count;

            tempVertices.Add(center);
            tempNormals.Add(Vector3.up);

            for (int i = 0; i < segments; i++)
            {
                float angle = 2.0f * MathUtils.PI * (float)i / (float)segments;
                tempVertices.Add(new Vector3(
                    center.x + radius * MathUtils.Cos(angle),
                    center.y,
                    center.z + radius * MathUtils.Sin(angle)));
                tempNormals.Add(Vector3.up);
            }

            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                tempTriangles.Add(vCenter);
                tempTriangles.Add(vCenter + 1 + next);
                tempTriangles.Add(vCenter + 1 + i);
            }
        }

        public void ApplyToMesh(Mesh targetMesh)
        {
            targetMesh.Clear();
            targetMesh.SetVertices(tempVertices);
            targetMesh.SetTriangles(tempTriangles, 0);
            targetMesh.SetNormals(tempNormals);
        }
    }
}
