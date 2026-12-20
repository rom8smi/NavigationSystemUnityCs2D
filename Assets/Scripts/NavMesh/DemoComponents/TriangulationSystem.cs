using System.Collections.Generic;
using UnityEngine;

namespace Rts
{
    public class TriangulationSystem : MonoBehaviour
    {
        List<Float2> delaunatorPoints;
        List<DelaunatorTriangle> delaunatorTriangles;

        GizmoDrawer gizmoDrawer;

        void Start()
        {
            gizmoDrawer = new GizmoDrawer();

            Delaunator();
        }

        void Delaunator()
        {
            delaunatorPoints = PointsGenerator.GetRandomPointsInsideCircle(new ManualRandom(2), 300, 40.0f);

            Delaunator delaunator = new Delaunator();
            delaunator.Create(delaunatorPoints);
            delaunatorTriangles = delaunator.GetTriangles();
        }

        void Update()
        {
        }

        void OnDrawGizmos()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (gizmoDrawer != null)
            {
                gizmoDrawer.DrawDelaunator(delaunatorPoints, delaunatorTriangles);
            }
        }
    }
}
