using System.Collections.Generic;

namespace Rts
{
    public class CrowdSolverUtils
    {
        public static bool IsMonotonicCompactionMask(List<int> newIndices)
        {
            int count = newIndices.Count;
            int expectedNext = 0;
            for (int i = 0; i < count; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    if (mapped != expectedNext)
                    {
                        return false;
                    }
                    expectedNext++;
                }
            }
            return true;
        }

        public static void CompactFloatList(List<float> values, List<int> newIndices)
        {
            int oldCount = newIndices.Count;
            int valuesSize = values.Count;
            int limit = valuesSize < oldCount ? valuesSize : oldCount;
            int newSize = 0;
            for (int i = 0; i < limit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    values[mapped] = values[i];
                    newSize = mapped + 1;
                }
            }
            values.Resize(newSize);
        }

        public static void CompactIntList(List<int> values, List<int> newIndices)
        {
            int oldCount = newIndices.Count;
            int valuesSize = values.Count;
            int limit = valuesSize < oldCount ? valuesSize : oldCount;
            int newSize = 0;
            for (int i = 0; i < limit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    values[mapped] = values[i];
                    newSize = mapped + 1;
                }
            }
            values.Resize(newSize);
        }

        public static void CompactByteList(List<byte> values, List<int> newIndices)
        {
            int oldCount = newIndices.Count;
            int valuesSize = values.Count;
            int limit = valuesSize < oldCount ? valuesSize : oldCount;
            int newSize = 0;
            for (int i = 0; i < limit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    values[mapped] = values[i];
                    newSize = mapped + 1;
                }
            }
            values.Resize(newSize);
        }

        public static bool CanReachPointCleanly(Float2 position, Float2 target, NavMesh navMesh)
        {
            Float2 toTarget = target - position;
            float toTargetLenSqr = toTarget.LengthSquared();
            Float2 pulledTarget = target;
            if (toTargetLenSqr > 0.01f)
            {
                float toTargetLen = MathUtils.Sqrt(toTargetLenSqr);
                float pullDistance = MathUtils.Min(0.05f, toTargetLen * 0.25f);
                pulledTarget = target - toTarget * (pullDistance / toTargetLen);
            }
            return navMesh.CanPointsBeReachedInStraightLine(position, pulledTarget);
        }

        public static void CommitAgentStepWithWallSlide(
            Agent agent,
            Float2 currentPosition,
            Float2 newPosition,
            float speedDeltaTime,
            bool extraWallContact,
            NavMesh navMesh,
            out Float2 outRealized,
            out Float2 outVelocitySample)
        {
            GetNearestWalkablePositionResult res = navMesh.TryMoveToWalkableAreaCached(newPosition, ref agent.currentTriangle);
            if (res.wasMoved)
            {
                newPosition = res.position;
                agent.wallContactSteps++;
            }
            else if (extraWallContact)
            {
                agent.wallContactSteps++;
            }
            else
            {
                agent.wallContactSteps = 0;
            }

            Float2 realized = newPosition - currentPosition;
            Float2 velocitySample = realized;
            float maxStepSqr = speedDeltaTime * speedDeltaTime;
            if (speedDeltaTime > 0.0f && velocitySample.LengthSquared() > maxStepSqr)
            {
                velocitySample = velocitySample.Normalized() * speedDeltaTime;
            }

            if (res.wasMoved && speedDeltaTime > 0.0f && realized.LengthSquared() > maxStepSqr)
            {
                Float2 clampedStep = realized.Normalized() * speedDeltaTime;
                Float2 clampedPos = currentPosition + clampedStep;
                bool clampedWalkable = navMesh.worldBounds.IsInside(clampedPos) &&
                                       navMesh.FindUnwalkableTriangleForPoint(clampedPos) == -1;
                if (clampedWalkable)
                {
                    realized = clampedStep;
                    agent.currentTriangle = navMesh.FindWalkableTriangleForPoint(clampedPos);
                }
                else
                {
                    bool currentWalkable = navMesh.worldBounds.IsInside(currentPosition) &&
                                           navMesh.FindUnwalkableTriangleForPoint(currentPosition) == -1;
                    if (!currentWalkable)
                    {
                        realized = clampedStep;
                        agent.currentTriangle = -1;
                    }
                    else
                    {
                        Float2 slideProbe = currentPosition + clampedStep * 0.45f;
                        GetNearestWalkablePositionResult slideRes = navMesh.TryMoveToWalkableAreaCached(slideProbe, ref agent.currentTriangle);
                        Float2 slideStep = slideRes.position - currentPosition;
                        bool slideValid =
                            slideStep.LengthSquared() <= maxStepSqr &&
                            navMesh.worldBounds.IsInside(slideRes.position) &&
                            navMesh.FindUnwalkableTriangleForPoint(slideRes.position) == -1;
                        if (slideValid)
                        {
                            realized = slideStep;
                            velocitySample = slideStep;
                        }
                        else
                        {
                            realized = new Float2(0.0f, 0.0f);
                            velocitySample = new Float2(0.0f, 0.0f);
                            agent.currentTriangle = navMesh.FindWalkableTriangleForPoint(currentPosition);
                        }
                    }
                }
            }

            outRealized = realized;
            outVelocitySample = velocitySample;
        }

        public static bool UpdateCrowdArrivalTimer(
            Agent agent,
            Float2 agentPosition,
            Float2 realizedOrVelocity,
            float speedDeltaTime,
            float deltaTime,
            bool blockedByArrived,
            bool flowGoalDirect,
            NavMesh navMesh,
            ref float crowdArriveTime)
        {
            if (agent.followingPath && !agent.destinationUpdateNeeded)
            {
                float forwardDisp = realizedOrVelocity.x * agent.pathVelocity.x + realizedOrVelocity.y * agent.pathVelocity.y;
                if (blockedByArrived && forwardDisp < 0.35f * speedDeltaTime)
                {
                    crowdArriveTime += deltaTime;
                    if (crowdArriveTime >= 0.22f)
                    {
                        int wpCount = agent.waypoints.Count;
                        Float2 lastWp = (wpCount > 0) ? agent.waypoints[wpCount - 1] : agent.destination;
                        bool lastWpIsGoal =
                            (wpCount > 0) &&
                            (((lastWp - agent.destination).LengthSquared() <= 1.0f) ||
                             navMesh.IsDestinationUnreachableOrUnwalkable(agentPosition, agent.destination));
                        bool canReachLastWp = false;
                        if (lastWpIsGoal)
                        {
                            canReachLastWp = CanReachPointCleanly(agentPosition, lastWp, navMesh);
                        }

                        bool arrived = false;
                        if ((lastWpIsGoal && canReachLastWp) || flowGoalDirect)
                        {
                            agent.followingPath = false;
                            agent.destinationUpdateNeeded = false;
                            agent.searchPathLater = false;
                            agent.currentWaypointIndex = wpCount;
                            agent.pathVelocity = new Float2(0.0f, 0.0f);
                            agent.pathMovementFailuresCount = 0;
                            arrived = true;
                        }
                        else if (!lastWpIsGoal)
                        {
                            agent.destinationUpdateNeeded = true;
                        }
                        crowdArriveTime = 0.0f;
                        return arrived;
                    }
                }
                else
                {
                    crowdArriveTime = MathUtils.Max(0.0f, crowdArriveTime - 2.0f * deltaTime);
                }
            }
            else
            {
                crowdArriveTime = 0.0f;
            }
            return false;
        }
    }
}
