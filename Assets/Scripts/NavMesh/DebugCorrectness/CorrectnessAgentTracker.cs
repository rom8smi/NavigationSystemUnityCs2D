using System.Collections.Generic;

namespace Rts
{
    public class CorrectnessAgentTracker
    {
        public Float2 previousPosition;
        public Float2 previousVelocity;
        public bool hasPrevious;
        public Float2 previousPathDirection;
        public float previousLateralSpeed;
        public bool hasPreviousForwardMotion;
        public int lateralWobbleSteps;
        public bool arrived;
        public int arrivalStep;
        public int previousRepathFailures;
        public List<Float2> windowPositions;
        public List<Float2> windowVelocities;
        public int windowHead;
        public int windowCount;
        public int lastCheckedWaypointCount;
        public Float2 lastCheckedDestination;
        public Float2 lastCheckedFirstWaypoint;
        public bool hasCheckedPath;
        public int stepsTracked;
        public int shakingSteps;
        public int frozenSteps;
        public int trackedUnitIndex;
        public Float2 trackedDestination;
        public bool hasTrackedDestination;
        public bool inCornerStuck;
        public int cornerStuckStreak;
        public int cornerStuckStartStep;
        public Float2 cornerStuckWaypoint;
        public bool cornerStuckRepathObserved;
        public int unwalkableCause;
        public bool previousHadPath;
        public bool prematureCancelReported;
        public int searchPathLaterReachableStreak;

        public CorrectnessAgentTracker()
        {
            previousPosition = Float2.Zero();
            previousVelocity = Float2.Zero();
            hasPrevious = false;
            previousPathDirection = Float2.Zero();
            previousLateralSpeed = 0.0f;
            hasPreviousForwardMotion = false;
            lateralWobbleSteps = 0;
            arrived = false;
            arrivalStep = -1;
            previousRepathFailures = 0;
            windowPositions = new List<Float2>();
            windowVelocities = new List<Float2>();
            windowHead = 0;
            windowCount = 0;
            lastCheckedWaypointCount = 0;
            lastCheckedDestination = Float2.Zero();
            lastCheckedFirstWaypoint = Float2.Zero();
            hasCheckedPath = false;
            stepsTracked = 0;
            shakingSteps = 0;
            frozenSteps = 0;
            trackedUnitIndex = -1;
            trackedDestination = Float2.Zero();
            hasTrackedDestination = false;
            inCornerStuck = false;
            cornerStuckStreak = 0;
            cornerStuckStartStep = -1;
            cornerStuckWaypoint = Float2.Zero();
            cornerStuckRepathObserved = false;
            unwalkableCause = 0;
            previousHadPath = false;
            prematureCancelReported = false;
            searchPathLaterReachableStreak = 0;
        }
    }
}
