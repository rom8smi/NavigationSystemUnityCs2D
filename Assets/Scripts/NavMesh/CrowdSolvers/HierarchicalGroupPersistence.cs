using System.Collections.Generic;

namespace Rts
{
    public class HierarchicalGroupPersistence
    {
        public int persistentId;
        public Float2 centroid;
        public float effectiveRadius;
        public Float2 desiredHeading;
        public Float2 destination;
        public Float2 resolvedDestination;
        public bool destinationSnapped;
        public int agentCount;
        public int detourSide;
        public int detourLockSteps;
        public bool hasLockedDetour;
        public Float2 lockedDetourPoint;
        public Float2 activeDetourPoint;
        public float detourBlend;
        public int detourReplanCooldown;
        public bool isYielding;
        public int yieldSteps;
        public int yieldCooldownSteps;
        public Float2 yieldHoldTarget;
        public bool hasValidPath;
        public List<Float2> staticWaypoints;
        public int currentStaticWaypoint;
        public bool matched;

        public HierarchicalGroupPersistence()
        {
            staticWaypoints = new List<Float2>();
        }
    }
}
