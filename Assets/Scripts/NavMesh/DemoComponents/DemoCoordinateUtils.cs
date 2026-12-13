using UnityEngine;

namespace Rts
{
    public static class DemoCoordinateUtils
    {
        public static Vector3 SimToWorld(Float2 simPos, float y)
        {
            return new Vector3(simPos.x, y, -simPos.y);
        }

        public static Float2 WorldToSim(Vector3 worldPos)
        {
            return new Float2(worldPos.x, -worldPos.z);
        }

        public static Vector3 ScreenToUnityWorldXz(Camera camera, Vector3 screenPos)
        {
            float distanceToPlane = camera.transform.position.y;
            Vector3 world = camera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, distanceToPlane));
            return new Vector3(world.x, 0.0f, world.z);
        }

        public static Float2 ScreenToSimXz(Camera camera, Vector3 screenPos)
        {
            return WorldToSim(ScreenToUnityWorldXz(camera, screenPos));
        }
    }
}
