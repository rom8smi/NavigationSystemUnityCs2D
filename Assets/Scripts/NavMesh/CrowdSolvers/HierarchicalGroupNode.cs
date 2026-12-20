using System.Collections.Generic;

namespace Rts
{
    public class HierarchicalGroupNode
    {
        public int level;
        public int persistentId;
        public int parentNodeIndex;
        public int childStart;
        public int childCount;
        public int agentStart;
        public int agentCount;

        public Float2 centroid;
        public float effectiveRadius;
        public float boundingRadius;
        public Float2 averageVelocity;
        public Float2 desiredHeading;
        public Float2 destination;
        public Float2 resolvedDestination;
        public bool destinationSnapped;
        public int walkableRegionId;

        public bool isActiveSteeringGroup;
        public bool hasValidPath;
        public bool pathFailed;
        public List<Float2> staticWaypoints;
        public int currentStaticWaypoint;
        public List<Float2> activeWaypoints;
        public int currentActiveWaypoint;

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
        public Float2 yieldRightDir;
        public float yieldPullOffset;
        public int lastPathBuildStep;
        public int inheritedFromPersistentId;
        public int centroidTriangle;
        public int activeWpTriangle;
        public int activeNextWpTriangle;
        public Float2 lastStringPullDetour;
        public int lastStringPullWpStart;
        public bool lastStringPullHadDetour;

        public HierarchicalGroupNode()
        {
            staticWaypoints = new List<Float2>();
            activeWaypoints = new List<Float2>();
        }
    }
}
