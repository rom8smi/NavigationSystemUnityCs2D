using System.Collections.Generic;
using DelaunatorSharp;
using UnityEngine;
using GenericCode;

namespace TriangulationNavigation
{
    public class TriangulationSystem : MonoBehaviour
    {
        List<Float2> delaunatorPoints;
        List<DelaunatorSharp.DelaunatorTriangle> delaunatorTriangles;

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
