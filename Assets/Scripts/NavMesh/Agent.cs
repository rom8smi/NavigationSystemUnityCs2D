using System.Collections.Generic;

namespace Rts
{
    public class Agent
    {
        public int unitIndex;
        public int agentTypeIndex;
        public float speed;
        public Float2 destination;
        public List<Float2> waypoints;
        public int currentWaypointIndex;
        public bool followingPath;
        public bool searchPathLater;
        public bool destinationUpdateNeeded;
        public Float2 pathVelocity;
        public Float2 localAvoidanceVelocity;
        public float powerFactorSum;
        public Float2 finalVelocity;
        public float remainingPathDistance;
        public int pathMovementFailuresCount;
        public int wallContactSteps;
        public int cornerRepathCooldown;
        public int waypointLookaheadCooldown;
        public float density;
        public bool externalSpeedFlag;
        public int currentTriangle;
    }
}
