using System.Collections.Generic;
using UnityEngine;

namespace Rts
{
    public class GizmoDrawer
    {
        public void DrawDelaunator(List<Float2> allPoints, List<DelaunatorTriangle> triangles)
        {
            int pointsCount = allPoints.Count;
            for (int i = 0; i < pointsCount; i++)
            {
                Gizmos.color = Color.black;
                Vector3 point = ToVector3(allPoints[i]);
                Gizmos.DrawCube(point, Vector3.one * 0.5f);
            }

            int trianglesCount = triangles.Count;
            for (int i = 0; i < trianglesCount; i++)
            {
                DelaunatorTriangle triangle = triangles[i];
                DrawGizmosLine(allPoints[triangle.p0], allPoints[triangle.p1]);
                DrawGizmosLine(allPoints[triangle.p1], allPoints[triangle.p2]);
                DrawGizmosLine(allPoints[triangle.p2], allPoints[triangle.p0]);
            }
        }

        public void DrawAgentsGizmos(bool showPaths, List<Transform> agentTransforms, List<Agent> agents)
        {
            if (showPaths)
            {
                int transformsCount = agentTransforms.Count;
                for (int i = 0; i < transformsCount; i++)
                {
                    DrawAgentGizmos(agents[i], agentTransforms[i].position);
                }
            }
        }

        void DrawAgentGizmos(Agent agent, Vector3 position)
        {
            if (agent.followingPath)
            {
                DrawPath(agent.currentWaypointIndex, position, agent.waypoints, agent.waypoints.Count, Color.black);
            }
        }

        void DrawPath(int startIndex, Vector3 position, List<Float2> waypoints, int count, Color color)
        {
            for (int i = startIndex; i < count; i++)
            {
                Gizmos.color = color;
                Vector3 currentWaypoint = new Vector3(waypoints[i].x, 0.0f, waypoints[i].y);
                Gizmos.DrawCube(currentWaypoint, Vector3.one * 0.8f);

                if (i == startIndex)
                {
                    Gizmos.DrawLine(position, currentWaypoint);
                }
                else
                {
                    Vector3 previousWaypoint = new Vector3(waypoints[i - 1].x, 0.0f, waypoints[i - 1].y);
                    Gizmos.DrawLine(previousWaypoint, currentWaypoint);
                }
            }
        }

        public static Vector3 ToVector3(Float2 p)
        {
            return new Vector3(p.x, 0.0f, p.y);
        }

        public static void DrawGizmosLine(Float2 start, Float2 end)
        {
            Gizmos.DrawLine(ToVector3(start), ToVector3(end));
        }
    }
}
