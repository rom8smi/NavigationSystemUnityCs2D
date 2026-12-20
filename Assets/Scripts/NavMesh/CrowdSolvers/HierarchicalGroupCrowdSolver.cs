using System.Collections.Generic;

namespace Rts
{
    public class HierarchicalGroupCrowdSolver
    {
        public int branchingFactor;
        public int maxHierarchyLevels;
        public int minGroupSize;
        public int rebuildIntervalSteps;
        public int maxGroupRepathsPerStep;
        public int detourLockDurationSteps;
        public int maxYieldSteps;

        public int currentStep;
        public int lastRebuildStep;
        public int nextPersistentId;
        public bool hasSyncedNavMesh;
        public bool agentsReindexed;
        public int lastAgentsCount;
        public int lastMovingAgentsCount;
        public int activeGroupsCount;

        public List<HierarchicalGroupNode> nodes = new List<HierarchicalGroupNode>();
        public List<int> levelStarts = new List<int>();
        public List<int> levelCounts = new List<int>();
        public List<int> activeGroupIndices = new List<int>();
        public List<int> sortedAgentIndices = new List<int>();
        public List<int> agentToActiveGroup = new List<int>();
        public List<int> childNodeIndices = new List<int>();
        public List<HierarchicalGroupPersistence> previousGroups = new List<HierarchicalGroupPersistence>();

        public List<Float2> tempPositions = new List<Float2>();
        public List<Float2> tempHeadings = new List<Float2>();
        public List<Float2> tempDestinations = new List<Float2>();
        public List<int> tempIndices = new List<int>();
        public List<int> tempNextSortedAgents = new List<int>();
        public List<int> tempStack = new List<int>();
        public List<float> tempRemainingLengths = new List<float>();
        public List<int> tempMovingIndices = new List<int>();
        public List<SpatialParticleCluster> tempBaseClusters = new List<SpatialParticleCluster>();
        public List<SpatialParticleCluster> tempParentClusters = new List<SpatialParticleCluster>();
        public List<int> tempRebaseStack = new List<int>();
        public List<int> tempMatchedPrev = new List<int>();
        public List<int> tempBestPrev = new List<int>();
        public List<float> tempBestDist = new List<float>();
        public List<Float2> tempTailWaypoints = new List<Float2>();
        public List<float> tempOppMin = new List<float>();
        public List<float> tempOppMax = new List<float>();
        public List<float> tempBlockMin = new List<float>();
        public List<float> tempBlockMax = new List<float>();
        public List<float> tempGapCenters = new List<float>();
        public List<Float2> tempGroupPlannedVel = new List<Float2>();
        public List<Float2> tempGroupPlannedDir = new List<Float2>();
        public List<float> tempGroupPlannedSpeed = new List<float>();
        public List<int> ungroupedMovingIndices = new List<int>();
        public bool ungroupedSyncFullNeeded;

        public List<Float2> agentCachedSteerTarget = new List<Float2>();
        public List<int> agentCachedSteerGroup = new List<int>();
        public List<int> agentCachedSteerWp = new List<int>();
        public List<int> agentCachedSteerStep = new List<int>();
        public List<int> agentCachedLosBlockedCount = new List<int>();
        public List<byte> agentCachedSteerMode = new List<byte>();
        public List<int> agentIndividualUntilStep = new List<int>();

        public HierarchicalGroupCrowdSolver()
        {
            branchingFactor = 8;
            maxHierarchyLevels = 6;
            minGroupSize = 4;
            rebuildIntervalSteps = 30;
            maxGroupRepathsPerStep = 24;
            detourLockDurationSteps = 120;
            maxYieldSteps = 150;
    
            currentStep = 0;
            lastRebuildStep = -1000;
            nextPersistentId = 1;
            hasSyncedNavMesh = false;
            agentsReindexed = false;
            lastAgentsCount = 0;
            lastMovingAgentsCount = 0;
            activeGroupsCount = 0;
            ungroupedSyncFullNeeded = true;
        }
    
        public void ShiftOrigin(Float2 delta)
        {
            if (delta.x == 0.0f && delta.y == 0.0f)
            {
                return;
            }

            int nodesCount = nodes.Count;
            for (int i = 0; i < nodesCount; i++)
            {
                HierarchicalGroupNode node = nodes[i];
                node.centroid += delta;
                node.destination += delta;
                node.resolvedDestination += delta;
                node.lockedDetourPoint += delta;
                node.activeDetourPoint += delta;
                node.yieldHoldTarget += delta;
                node.lastStringPullDetour += delta;

                int staticWaypointsCount = node.staticWaypoints.Count;
                for (int w = 0; w < staticWaypointsCount; w++)
                {
                    node.staticWaypoints[w] += delta;
                }

                int activeWaypointsCount = node.activeWaypoints.Count;
                for (int w = 0; w < activeWaypointsCount; w++)
                {
                    node.activeWaypoints[w] += delta;
                }
            }

            int previousGroupsCount = previousGroups.Count;
            for (int i = 0; i < previousGroupsCount; i++)
            {
                HierarchicalGroupPersistence previousGroup = previousGroups[i];
                previousGroup.centroid += delta;
                previousGroup.destination += delta;
                previousGroup.resolvedDestination += delta;
                previousGroup.lockedDetourPoint += delta;
                previousGroup.activeDetourPoint += delta;
                previousGroup.yieldHoldTarget += delta;

                int staticWaypointsCount = previousGroup.staticWaypoints.Count;
                for (int w = 0; w < staticWaypointsCount; w++)
                {
                    previousGroup.staticWaypoints[w] += delta;
                }
            }

            int cachedSteerCount = agentCachedSteerTarget.Count;
            for (int i = 0; i < cachedSteerCount; i++)
            {
                agentCachedSteerTarget[i] += delta;
            }
        }

        public void Reset()
        {
            currentStep = 0;
            lastRebuildStep = -1000;
            nextPersistentId = 1;
            hasSyncedNavMesh = false;
            agentsReindexed = false;
            lastAgentsCount = 0;
            lastMovingAgentsCount = 0;
            activeGroupsCount = 0;
    
            nodes.Clear();
            levelStarts.Clear();
            levelCounts.Clear();
            activeGroupIndices.Clear();
            sortedAgentIndices.Clear();
            agentToActiveGroup.Clear();
            childNodeIndices.Clear();
            previousGroups.Clear();
            tempPositions.Clear();
            tempHeadings.Clear();
            tempDestinations.Clear();
            tempIndices.Clear();
            tempNextSortedAgents.Clear();
            tempStack.Clear();
            tempRemainingLengths.Clear();
            tempMovingIndices.Clear();
            tempBaseClusters.Clear();
            tempParentClusters.Clear();
            tempRebaseStack.Clear();
            tempMatchedPrev.Clear();
            tempBestPrev.Clear();
            tempBestDist.Clear();
            tempTailWaypoints.Clear();
            tempOppMin.Clear();
            tempOppMax.Clear();
            tempBlockMin.Clear();
            tempBlockMax.Clear();
            tempGroupPlannedVel.Clear();
            tempGroupPlannedDir.Clear();
            tempGroupPlannedSpeed.Clear();
            ungroupedMovingIndices.Clear();
            ungroupedSyncFullNeeded = true;
            agentCachedSteerTarget.Clear();
            agentCachedSteerGroup.Clear();
            agentCachedSteerWp.Clear();
            agentCachedSteerStep.Clear();
            agentCachedLosBlockedCount.Clear();
            agentCachedSteerMode.Clear();
            agentIndividualUntilStep.Clear();
        }
    
        public void OnAgentsRemoved()
        {
            if (activeGroupIndices.Count > 0)
            {
                SnapshotPreviousActiveGroups();
            }
            agentsReindexed = true;
            ungroupedSyncFullNeeded = true;
            activeGroupsCount = 0;
            nodes.Clear();
            activeGroupIndices.Clear();
            sortedAgentIndices.Clear();
            agentToActiveGroup.Clear();
            ungroupedMovingIndices.Clear();
            agentCachedSteerTarget.Clear();
            agentCachedSteerGroup.Clear();
            agentCachedSteerWp.Clear();
            agentCachedSteerStep.Clear();
            agentCachedLosBlockedCount.Clear();
            agentCachedSteerMode.Clear();
            agentIndividualUntilStep.Clear();
        }
    
        public void OnAgentsRemoved(List<int> newIndices)
        {
            if (!CrowdSolverUtils.IsMonotonicCompactionMask(newIndices))
            {
                OnAgentsRemoved();
                return;
            }
    
            int oldCount = newIndices.Count;
    
            int sortedCount = sortedAgentIndices.Count;
            for (int i = 0; i < sortedCount; i++)
            {
                int oldA = sortedAgentIndices[i];
                if (oldA >= 0 && oldA < oldCount)
                {
                    sortedAgentIndices[i] = newIndices[oldA];
                }
                else
                {
                    sortedAgentIndices[i] = -1;
                }
            }
    
            int ungroupedCount = ungroupedMovingIndices.Count;
            int ungroupedWrite = 0;
            for (int i = 0; i < ungroupedCount; i++)
            {
                int oldA = ungroupedMovingIndices[i];
                if (oldA >= 0 && oldA < oldCount)
                {
                    int mappedA = newIndices[oldA];
                    if (mappedA >= 0)
                    {
                        ungroupedMovingIndices[ungroupedWrite] = mappedA;
                        ungroupedWrite++;
                    }
                }
            }
            ungroupedMovingIndices.Resize(ungroupedWrite);
    
            int mapSize = agentToActiveGroup.Count;
            int mapLimit = mapSize < oldCount ? mapSize : oldCount;
            int mapNewSize = 0;
            for (int i = 0; i < mapLimit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    agentToActiveGroup[mapped] = agentToActiveGroup[i];
                    mapNewSize = mapped + 1;
                }
            }
            agentToActiveGroup.Resize(mapNewSize);
    
            int targetSize = agentCachedSteerTarget.Count;
            int targetLimit = targetSize < oldCount ? targetSize : oldCount;
            int targetNewSize = 0;
            for (int i = 0; i < targetLimit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    agentCachedSteerTarget[mapped] = agentCachedSteerTarget[i];
                    targetNewSize = mapped + 1;
                }
            }
            agentCachedSteerTarget.Resize(targetNewSize);
    
            int groupSize = agentCachedSteerGroup.Count;
            int groupLimit = groupSize < oldCount ? groupSize : oldCount;
            int groupNewSize = 0;
            for (int i = 0; i < groupLimit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    agentCachedSteerGroup[mapped] = agentCachedSteerGroup[i];
                    groupNewSize = mapped + 1;
                }
            }
            agentCachedSteerGroup.Resize(groupNewSize);
    
            int wpSize = agentCachedSteerWp.Count;
            int wpLimit = wpSize < oldCount ? wpSize : oldCount;
            int wpNewSize = 0;
            for (int i = 0; i < wpLimit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    agentCachedSteerWp[mapped] = agentCachedSteerWp[i];
                    wpNewSize = mapped + 1;
                }
            }
            agentCachedSteerWp.Resize(wpNewSize);
    
            int stepSize = agentCachedSteerStep.Count;
            int stepLimit = stepSize < oldCount ? stepSize : oldCount;
            int stepNewSize = 0;
            for (int i = 0; i < stepLimit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    agentCachedSteerStep[mapped] = agentCachedSteerStep[i];
                    stepNewSize = mapped + 1;
                }
            }
            agentCachedSteerStep.Resize(stepNewSize);
    
            int losSize = agentCachedLosBlockedCount.Count;
            int losLimit = losSize < oldCount ? losSize : oldCount;
            int losNewSize = 0;
            for (int i = 0; i < losLimit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    agentCachedLosBlockedCount[mapped] = agentCachedLosBlockedCount[i];
                    losNewSize = mapped + 1;
                }
            }
            agentCachedLosBlockedCount.Resize(losNewSize);
    
            int modeSize = agentCachedSteerMode.Count;
            int modeLimit = modeSize < oldCount ? modeSize : oldCount;
            int modeNewSize = 0;
            for (int i = 0; i < modeLimit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    agentCachedSteerMode[mapped] = agentCachedSteerMode[i];
                    modeNewSize = mapped + 1;
                }
            }
            agentCachedSteerMode.Resize(modeNewSize);
    
            int indSize = agentIndividualUntilStep.Count;
            int indLimit = indSize < oldCount ? indSize : oldCount;
            int indNewSize = 0;
            for (int i = 0; i < indLimit; i++)
            {
                int mapped = newIndices[i];
                if (mapped != -1)
                {
                    agentIndividualUntilStep[mapped] = agentIndividualUntilStep[i];
                    indNewSize = mapped + 1;
                }
            }
            agentIndividualUntilStep.Resize(indNewSize);
    
            lastAgentsCount = (int)agentToActiveGroup.Count;
        }
    
        public bool IsGroupSteeredAgent(int agentIndex)
        {
            if (agentIndex < 0 || agentIndex >= (int)agentToActiveGroup.Count)
            {
                return false;
            }
            int groupNode = agentToActiveGroup[agentIndex];
            if (groupNode < 0 || groupNode >= (int)nodes.Count)
            {
                return false;
            }
            return nodes[groupNode].isActiveSteeringGroup &&
                   (nodes[groupNode].hasValidPath || !nodes[groupNode].pathFailed);
        }
    
        public int GetActiveGroupsCount()
        {
            return activeGroupsCount;
        }
    
        public static Float2 SafeNormalize(Float2 v)
        {
            float lenSqr = v.LengthSquared();
            if (lenSqr <= 1e-8f)
            {
                return new Float2(0.0f, 0.0f);
            }
            return v * (1.0f / MathUtils.Sqrt(lenSqr));
        }
    
        public static Float2 GetPlannedGroupVelocity(HierarchicalGroupNode node)
        {
            float curSpeedSqr = node.averageVelocity.LengthSquared();
            float speed = (curSpeedSqr >= 1.0f) ? MathUtils.Sqrt(curSpeedSqr) : 5.0f;
    
            Float2 planDir = node.desiredHeading;
            if (node.hasLockedDetour)
            {
                Float2 toDetour = SafeNormalize(node.lockedDetourPoint - node.centroid);
                if (toDetour.LengthSquared() > 0.25f)
                {
                    planDir = toDetour;
                }
            }
            else if (node.hasValidPath &&
                     node.currentStaticWaypoint >= 0 &&
                     node.currentStaticWaypoint < (int)node.staticWaypoints.Count)
            {
                Float2 toWp = SafeNormalize(node.staticWaypoints[node.currentStaticWaypoint] - node.centroid);
                if (toWp.LengthSquared() > 0.25f)
                {
                    planDir = toWp;
                }
            }
    
            if (curSpeedSqr >= 1.0f)
            {
                Float2 curDir = node.averageVelocity * (1.0f / speed);
                if (node.hasLockedDetour)
                {
                    return SafeNormalize(curDir * 0.25f + planDir * 0.75f) * speed;
                }
                return SafeNormalize(curDir * 0.5f + planDir * 0.5f) * speed;
            }
            return planDir * speed;
        }
    
        public static Float2 ProjectPointOnSegmentClamped(
            Float2 origin,
            Float2 end,
            Float2 point,
            float minT,
            float maxT)
        {
            Float2 seg = end - origin;
            float segLenSqr = seg.LengthSquared();
            if (segLenSqr <= 1e-6f)
            {
                return origin;
            }
            float t = MathUtils.Clamp(Float2.Dot((point - origin), seg) / segLenSqr, minT, maxT);
            return origin + seg * t;
        }
    
        public static Float2 SmoothPathDirection(
            Float2 prevDir,
            Float2 desiredDir,
            int wallContactSteps)
        {
            if (wallContactSteps == 0 &&
                desiredDir.LengthSquared() > 0.5f &&
                prevDir.LengthSquared() > 0.5f)
            {
                float alignDot = desiredDir.x * prevDir.x + desiredDir.y * prevDir.y;
                if (alignDot > -0.25f)
                {
                    return SafeNormalize(prevDir * 0.78f + desiredDir * 0.22f);
                }
            }
            return desiredDir;
        }
    
        public static bool CanReachTargetCleanly(
            Float2 origin,
            Float2 target,
            NavMesh navMesh)
        {
            return CanReachTargetCleanly(origin, target, -1, -1, navMesh);
        }
    
        public static bool CanReachTargetCleanly(
            Float2 origin,
            Float2 target,
            int startTriangleHint,
            int targetTriangleHint,
            NavMesh navMesh)
        {
            Float2 toTarget = target - origin;
            float lenSqr = toTarget.LengthSquared();
            Float2 pulled = target;
            if (lenSqr > 0.01f)
            {
                float len = MathUtils.Sqrt(lenSqr);
                float pullDist = MathUtils.Min(0.05f, len * 0.25f);
                pulled = target - toTarget * (pullDist / len);
            }
            return navMesh.CanPointsBeReachedInStraightLine(origin, pulled, startTriangleHint, targetTriangleHint);
        }
    
        public static int FindWalkableTriangleWithHint(
            Float2 point,
            int hintTriangle,
            NavMesh navMesh)
        {
            int walkCount = navMesh.trianglesWalkability.Count;
            if (hintTriangle >= 0 && hintTriangle < walkCount && navMesh.trianglesWalkability[hintTriangle] == -1)
            {
                int triBase = 3 * hintTriangle;
                Float2 p0 = navMesh.allPoints[navMesh.delaunator.triangles[triBase]];
                Float2 p1 = navMesh.allPoints[navMesh.delaunator.triangles[triBase + 1]];
                Float2 p2 = navMesh.allPoints[navMesh.delaunator.triangles[triBase + 2]];
                Float2 pointCopy = point;
                if (VectorUtils.PointInTriangle(pointCopy, p0, p1, p2))
                {
                    return hintTriangle;
                }
            }
            return navMesh.FindWalkableTriangleForPoint(point);
        }
    
        public static Float2 SnapPointToWalkableAgentPosition(
            Float2 point,
            List<Agent> agents,
            List<Float2> agentPositions,
            List<int> sortedIndices,
            int start,
            int count,
            int hintTriangle,
            NavMesh navMesh,
            out int outTriangle)
        {
            int directTri = FindWalkableTriangleWithHint(point, hintTriangle, navMesh);
            if (directTri != -1)
            {
                outTriangle = directTri;
                return point;
            }
    
            int agentsCount = agents.Count;
            int positionsCount = agentPositions.Count;
            int indicesCount = sortedIndices.Count;
            int walkCount = navMesh.trianglesWalkability.Count;
            int end = start + count;
            float bestDistSqr = MathUtils.FLOAT_MAX_VALUE;
            Float2 bestPoint = point;
            int bestTri = -1;
            bool found = false;
    
            for (int k = start; k < end; k++)
            {
                if (k >= 0 && k < indicesCount)
                {
                    int a = sortedIndices[k];
                    if (a >= 0 && a < positionsCount && a < agentsCount)
                    {
                        Float2 cand = agentPositions[a];
                        float distSqr = (cand - point).LengthSquared();
                        if (distSqr < bestDistSqr)
                        {
                            int aTri = agents[a].currentTriangle;
                            if (aTri >= 0 && aTri < walkCount && navMesh.trianglesWalkability[aTri] == -1)
                            {
                                bestDistSqr = distSqr;
                                bestPoint = cand;
                                bestTri = aTri;
                                found = true;
                            }
                            else
                            {
                                int foundTri = navMesh.FindWalkableTriangleForPoint(cand);
                                if (foundTri != -1)
                                {
                                    bestDistSqr = distSqr;
                                    bestPoint = cand;
                                    bestTri = foundTri;
                                    found = true;
                                }
                            }
                        }
                    }
                }
            }
    
            if (found)
            {
                outTriangle = bestTri;
                return bestPoint;
            }
            Float2 moved = navMesh.TryMoveToWalkableArea(point).position;
            outTriangle = navMesh.FindWalkableTriangleForPoint(moved);
            return moved;
        }
    
        public static Float2 SnapPointToWalkableAgentDestination(
            Float2 point,
            List<Agent> agents,
            List<int> sortedIndices,
            int start,
            int count,
            NavMesh navMesh,
            out bool outSnapped)
        {
            if (navMesh.FindWalkableTriangleForPoint(point) != -1)
            {
                outSnapped = false;
                return point;
            }
    
            outSnapped = true;
            int agentsCount = agents.Count;
            int indicesCount = sortedIndices.Count;
            int end = start + count;
            float bestDistSqr = MathUtils.FLOAT_MAX_VALUE;
            Float2 bestPoint = point;
            bool found = false;
            int probesUsed = 0;
    
            for (int k = start; k < end; k++)
            {
                if (probesUsed >= 4)
                {
                    break;
                }
                if (k >= 0 && k < indicesCount)
                {
                    int a = sortedIndices[k];
                    if (a >= 0 && a < agentsCount)
                    {
                        Float2 cand = agents[a].destination;
                        float distSqr = (cand - point).LengthSquared();
                        if (distSqr > 0.25f && distSqr < bestDistSqr)
                        {
                            probesUsed++;
                            if (navMesh.FindWalkableTriangleForPoint(cand) != -1)
                            {
                                bestDistSqr = distSqr;
                                bestPoint = cand;
                                found = true;
                            }
                        }
                    }
                }
            }
    
            if (found)
            {
                return bestPoint;
            }
            return navMesh.TryMoveToWalkableArea(point).position;
        }
    
        public static int GetWalkableRegionForPoint(Float2 point, NavMesh navMesh)
        {
            int tri = navMesh.FindWalkableTriangleForPoint(point);
            if (tri < 0)
            {
                return -1;
            }
            int regionsCount = navMesh.triangleWalkableRegionIds.Count;
            if (tri < regionsCount)
            {
                return navMesh.triangleWalkableRegionIds[tri];
            }
            return -1;
        }
    
        public static int GetWalkableRegionForAgent(Agent agent, Float2 point, NavMesh navMesh)
        {
            int tri = agent.currentTriangle;
            int walkCount = navMesh.trianglesWalkability.Count;
            int regionsCount = navMesh.triangleWalkableRegionIds.Count;
            if (tri >= 0 && tri < walkCount && navMesh.trianglesWalkability[tri] == -1 && tri < regionsCount)
            {
                return navMesh.triangleWalkableRegionIds[tri];
            }
            return GetWalkableRegionForPoint(point, navMesh);
        }
    
        public static float ComputeEffectiveRadius(
            int agentCount,
            float boundingRadius,
            float agentRadius)
        {
            float densityRadius = MathUtils.Sqrt((float)MathUtils.Max(1, agentCount)) * agentRadius * 1.35f;
            float minRadius = agentRadius * 1.5f;
            float maxRadius = boundingRadius + agentRadius;
            return MathUtils.Min(maxRadius, MathUtils.Max(minRadius, densityRadius));
        }
    
        public static float ComputeRemainingPathLength(
            Float2 origin,
            List<Float2> waypoints,
            int startIndex)
        {
            int count = waypoints.Count;
            if (count == 0 || startIndex < 0 || startIndex >= count)
            {
                return 0.0f;
            }
            float total = (waypoints[startIndex] - origin).Length();
            for (int i = startIndex; i < count - 1; i++)
            {
                total += (waypoints[i + 1] - waypoints[i]).Length();
            }
            return total;
        }
    
        public static float ProbeCorridorClearance(
            Float2 origin,
            Float2 direction,
            float maxDistance,
            NavMesh navMesh)
        {
            Float2 dir = SafeNormalize(direction);
            if (dir.x == 0.0f && dir.y == 0.0f)
            {
                return 0.0f;
            }
    
            const int steps = 6;
            float lastClear = 0.0f;
            for (int s = 1; s <= steps; s++)
            {
                float dist = maxDistance * ((float)s / (float)steps);
                Float2 sample = origin + dir * dist;
                if (navMesh.FindWalkableTriangleForPoint(sample) != -1 &&
                    CanReachTargetCleanly(origin, sample, navMesh))
                {
                    lastClear = dist;
                }
                else
                {
                    break;
                }
            }
            return lastClear;
        }
    
        public static void StringPullWaypoints(
            Float2 origin,
            List<Float2> waypoints,
            NavMesh navMesh)
        {
            int count = waypoints.Count;
            if (count <= 1)
            {
                return;
            }
    
            List<Float2> pulled = new List<Float2>();
            if (pulled.Capacity < count) { pulled.Capacity = count; }
            Float2 anchor = origin;
            int curIdx = 0;
            int safetyIters = 0;
            int maxIters = count * 2 + 8;
    
            while (curIdx < count && safetyIters < maxIters)
            {
                safetyIters++;
                int furthest = curIdx;
                for (int j = count - 1; j > curIdx; j--)
                {
                    if (CanReachTargetCleanly(anchor, waypoints[j], navMesh))
                    {
                        furthest = j;
                        break;
                    }
                }
                pulled.Add(waypoints[furthest]);
                anchor = waypoints[furthest];
                curIdx = furthest + 1;
            }
    
            if (safetyIters >= maxIters)
            {
                Debug.Log("HierarchicalGroupCrowdSolver::StringPullWaypoints exceeded max iterations.");
            }
    
            CollectionsUtils.CopyFrom(waypoints, pulled);
        }
    
        public static void InitDefaultGroupNode(
            HierarchicalGroupNode node,
            int level,
            int childStart,
            int childCount,
            int agentStart,
            int agentCount,
            Float2 centroid,
            float boundingRadius,
            float effectiveRadius,
            Float2 avgVel,
            Float2 avgHead,
            Float2 avgDest,
            bool destSnapped,
            int walkableRegionId,
            int centroidTriangle)
        {
            node.level = level;
            node.persistentId = -1;
            node.childStart = childStart;
            node.childCount = childCount;
            node.agentStart = agentStart;
            node.agentCount = agentCount;
            node.centroid = centroid;
            node.boundingRadius = boundingRadius;
            node.effectiveRadius = effectiveRadius;
            node.averageVelocity = avgVel;
            node.desiredHeading = avgHead;
            node.destination = avgDest;
            node.resolvedDestination = avgDest;
            node.destinationSnapped = destSnapped;
            node.walkableRegionId = walkableRegionId;
            node.isActiveSteeringGroup = false;
            node.hasValidPath = false;
            node.pathFailed = false;
            node.currentStaticWaypoint = 0;
            node.currentActiveWaypoint = 0;
            node.detourSide = 0;
            node.detourLockSteps = 0;
            node.hasLockedDetour = false;
            node.lockedDetourPoint = centroid;
            node.activeDetourPoint = centroid;
            node.detourBlend = 0.0f;
            node.detourReplanCooldown = 0;
            node.isYielding = false;
            node.yieldSteps = 0;
            node.yieldCooldownSteps = 0;
            node.yieldHoldTarget = centroid;
            node.yieldRightDir = new Float2(0.0f, 0.0f);
            node.yieldPullOffset = 0.0f;
            node.lastPathBuildStep = -1000;
            node.inheritedFromPersistentId = -1;
            node.centroidTriangle = centroidTriangle;
            node.activeWpTriangle = -1;
            node.activeNextWpTriangle = -1;
            node.lastStringPullDetour = centroid;
            node.lastStringPullWpStart = -1;
            node.lastStringPullHadDetour = false;
        }

        public static bool ValidateDetourWaypoint(
            Float2 origin,
            Float2 candidate,
            Float2 nextStaticWp,
            bool hasAfterWp,
            Float2 afterStaticWp,
            NavMesh navMesh)
        {
            if (!CanReachTargetCleanly(origin, candidate, navMesh))
            {
                return false;
            }
            if (CanReachTargetCleanly(candidate, nextStaticWp, navMesh))
            {
                return true;
            }
            if (hasAfterWp && CanReachTargetCleanly(candidate, afterStaticWp, navMesh))
            {
                return true;
            }
            return false;
        }
    
        public static bool TryFindDetourCandidate(
            Float2 origin,
            Float2 encounterCenter,
            Float2 sideDir,
            float fullOffset,
            Float2 nextStaticWp,
            bool hasAfterWp,
            Float2 afterStaticWp,
            NavMesh navMesh,
            out Float2 outCandidate)
        {
            outCandidate = Float2.Zero();
            if (fullOffset < 2.0f)
            {
                return false;
            }
    
            Float2 fullCand = encounterCenter + sideDir * fullOffset;
            if (ValidateDetourWaypoint(origin, fullCand, nextStaticWp, hasAfterWp, afterStaticWp, navMesh))
            {
                outCandidate = fullCand;
                return true;
            }
    
            float[] seedFractions = new float[] { 0.68f, 0.40f, 0.18f };
            float hi = fullOffset;
            float lo = 0.0f;
            bool foundValid = false;
    
            for (int f = 0; f < 3; f++)
            {
                float dist = MathUtils.Max(2.0f, fullOffset * seedFractions[f]);
                Float2 cand = encounterCenter + sideDir * dist;
                if (ValidateDetourWaypoint(origin, cand, nextStaticWp, hasAfterWp, afterStaticWp, navMesh))
                {
                    lo = dist;
                    foundValid = true;
                    break;
                }
                hi = dist;
            }
    
            if (!foundValid)
            {
                Float2 minCand = encounterCenter + sideDir * 2.0f;
                if (ValidateDetourWaypoint(origin, minCand, nextStaticWp, hasAfterWp, afterStaticWp, navMesh))
                {
                    lo = 2.0f;
                    foundValid = true;
                }
            }
    
            if (!foundValid)
            {
                return false;
            }
    
            for (int iter = 0; iter < 6; iter++)
            {
                float mid = (lo + hi) * 0.5f;
                Float2 midCand = encounterCenter + sideDir * mid;
                if (ValidateDetourWaypoint(origin, midCand, nextStaticWp, hasAfterWp, afterStaticWp, navMesh))
                {
                    lo = mid;
                }
                else
                {
                    hi = mid;
                }
            }
    
            float safeDist = MathUtils.Max(2.0f, lo - 1.0f);
            Float2 safeCand = encounterCenter + sideDir * safeDist;
            if (ValidateDetourWaypoint(origin, safeCand, nextStaticWp, hasAfterWp, afterStaticWp, navMesh))
            {
                outCandidate = safeCand;
                return true;
            }
    
            outCandidate = encounterCenter + sideDir * lo;
            return true;
        }
    
        public void SnapshotPreviousActiveGroups()
        {
            previousGroups.Clear();
            int activeCount = activeGroupIndices.Count;
            if (previousGroups.Capacity < activeCount) { previousGroups.Capacity = activeCount; }
            for (int i = 0; i < activeCount; i++)
            {
                int nodeIdx = activeGroupIndices[i];
                if (nodeIdx >= 0 && nodeIdx < (int)nodes.Count)
                {
                    HierarchicalGroupPersistence entry = new HierarchicalGroupPersistence();
                    entry.persistentId = nodes[nodeIdx].persistentId;
                    entry.centroid = nodes[nodeIdx].centroid;
                    entry.effectiveRadius = nodes[nodeIdx].effectiveRadius;
                    entry.desiredHeading = nodes[nodeIdx].desiredHeading;
                    entry.destination = nodes[nodeIdx].destination;
                    entry.resolvedDestination = nodes[nodeIdx].resolvedDestination;
                    entry.destinationSnapped = nodes[nodeIdx].destinationSnapped;
                    entry.agentCount = nodes[nodeIdx].agentCount;
                    entry.detourSide = nodes[nodeIdx].detourSide;
                    entry.detourLockSteps = nodes[nodeIdx].detourLockSteps;
                    entry.hasLockedDetour = nodes[nodeIdx].hasLockedDetour;
                    entry.lockedDetourPoint = nodes[nodeIdx].lockedDetourPoint;
                    entry.activeDetourPoint = nodes[nodeIdx].activeDetourPoint;
                    entry.detourBlend = nodes[nodeIdx].detourBlend;
                    entry.detourReplanCooldown = nodes[nodeIdx].detourReplanCooldown;
                    entry.isYielding = nodes[nodeIdx].isYielding;
                    entry.yieldSteps = nodes[nodeIdx].yieldSteps;
                    entry.yieldCooldownSteps = nodes[nodeIdx].yieldCooldownSteps;
                    entry.yieldHoldTarget = nodes[nodeIdx].yieldHoldTarget;
                    entry.hasValidPath = nodes[nodeIdx].hasValidPath;
                    CollectionsUtils.CopyFrom(entry.staticWaypoints, nodes[nodeIdx].staticWaypoints);
                    entry.currentStaticWaypoint = nodes[nodeIdx].currentStaticWaypoint;
                    entry.matched = false;
                    previousGroups.Add(entry);
                }
            }
        }
    
        public void RebuildHierarchy(
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            NavMesh navMesh,
            bool navMeshChanged)
        {
            if (activeGroupIndices.Count > 0)
            {
                SnapshotPreviousActiveGroups();
            }
    
            nodes.Clear();
            levelStarts.Clear();
            levelCounts.Clear();
            activeGroupIndices.Clear();
            sortedAgentIndices.Clear();
            childNodeIndices.Clear();
            activeGroupsCount = 0;
    
            int agentsCount = agents.Count;
            int agentTypesCount = agentTypes.Count;
            int prevCacheSize = agentCachedSteerGroup.Count;
            agentToActiveGroup.Resize(agentsCount);
            agentCachedSteerTarget.Resize(agentsCount);
            agentCachedSteerGroup.Resize(agentsCount);
            agentCachedSteerWp.Resize(agentsCount);
            agentCachedSteerStep.Resize(agentsCount);
            agentCachedLosBlockedCount.Resize(agentsCount);
            agentCachedSteerMode.Resize(agentsCount);
            agentIndividualUntilStep.Resize(agentsCount);
            for (int i = 0; i < agentsCount; i++)
            {
                agentToActiveGroup[i] = -1;
                agentCachedLosBlockedCount[i] = 0;
                if (navMeshChanged || i >= prevCacheSize)
                {
                    agentCachedSteerGroup[i] = -1;
                    agentCachedSteerWp[i] = -1;
                    agentCachedSteerStep[i] = -1000;
                    agentCachedSteerMode[i] = 0;
                    agentIndividualUntilStep[i] = 0;
                }
            }
    
            tempPositions.Resize(agentsCount);
            tempHeadings.Resize(agentsCount);
            tempDestinations.Resize(agentsCount);
            tempMovingIndices.Clear();
            if (tempMovingIndices.Capacity < agentsCount) { tempMovingIndices.Capacity = agentsCount; }
    
            float avgAgentRadius = 0.5f;
            float radiusSum = 0.0f;
            int dynamicRadiusCount = 0;
    
            for (int i = 0; i < agentsCount; i++)
            {
                int typeIdx = agents[i].agentTypeIndex;
                bool isStatic = (typeIdx < 0 || typeIdx >= agentTypesCount || agentTypes[typeIdx].isStatic);
                bool isMoving =
                    !isStatic &&
                    (agents[i].followingPath || agents[i].destinationUpdateNeeded);
                if (isMoving)
                {
                    bool keepIndividual =
                        (currentStep < agentIndividualUntilStep[i] &&
                         agents[i].followingPath &&
                         agents[i].waypoints.Count > 0);
                    if (!keepIndividual)
                    {
                        tempPositions[i] = agentPositions[i];
                        tempDestinations[i] = agents[i].destination;
                        float pvLenSqr = agents[i].pathVelocity.LengthSquared();
                        if (pvLenSqr >= 0.96f && pvLenSqr <= 1.04f)
                        {
                            tempHeadings[i] = agents[i].pathVelocity;
                        }
                        else if (pvLenSqr > 0.25f)
                        {
                            tempHeadings[i] = agents[i].pathVelocity * (1.0f / MathUtils.Sqrt(pvLenSqr));
                        }
                        else
                        {
                            tempHeadings[i] = SafeNormalize(agents[i].destination - agentPositions[i]);
                        }
                        tempMovingIndices.Add(i);
                        radiusSum += agentTypes[typeIdx].radius;
                        dynamicRadiusCount++;
                    }
                }
            }
    
            if (dynamicRadiusCount > 0)
            {
                avgAgentRadius = radiusSum / (float)dynamicRadiusCount;
            }
    
            int movingCount = tempMovingIndices.Count;
            lastMovingAgentsCount = movingCount;
            if (movingCount == 0)
            {
                ungroupedSyncFullNeeded = true;
                lastRebuildStep = currentStep;
                return;
            }
    
            // Level 1: spatial + heading + destination + wall-aware clustering of individual agents
            CollectionsUtils.CopyFrom(sortedAgentIndices, tempMovingIndices);
            tempBaseClusters.Clear();
            float baseRadius = MathUtils.Max(12.0f, avgAgentRadius * 22.0f);
            float maxDestDist = MathUtils.Max(14.0f, avgAgentRadius * 26.0f);
            int level1MaxSize = MathUtils.Clamp(movingCount / 64, branchingFactor, 36);
            SpatialParticleUtils.BuildSpatialClusters(
                tempPositions,
                tempHeadings,
                tempDestinations,
                sortedAgentIndices,
                level1MaxSize,
                baseRadius,
                0.72f,
                maxDestDist,
                tempBaseClusters);
    
            int level1Start = 0;
            int baseClustersCount = tempBaseClusters.Count;
            for (int c = 0; c < baseClustersCount; c++)
            {
                int sliceStart = tempBaseClusters[c].memberStart;
                int sliceCount = tempBaseClusters[c].memberCount;
                int subStart = sliceStart;
                int processed = 0;
                int maxSplitIters = sliceCount * 2 + 4;
                int splitIters = 0;
    
                while (subStart < sliceStart + sliceCount && splitIters < maxSplitIters)
                {
                    splitIters++;
                    int sliceEnd = sliceStart + sliceCount;
                    int seedAgent = sortedAgentIndices[subStart];
                    Float2 seedPos = agentPositions[seedAgent];
                    int seedRegion = GetWalkableRegionForAgent(agents[seedAgent], seedPos, navMesh);
    
                    // Partition matching agents to the front of [sub_start, slice_end)
                    int writePos = subStart + 1;
                    for (int r = subStart + 1; r < sliceEnd; r++)
                    {
                        int candAgent = sortedAgentIndices[r];
                        Float2 candPos = agentPositions[candAgent];
                        int candRegion = GetWalkableRegionForAgent(agents[candAgent], candPos, navMesh);
                        bool compatible = (candRegion == seedRegion);
                        if (compatible && seedRegion != -1)
                        {
                            int seedTri = agents[seedAgent].currentTriangle;
                            bool sameTri = (seedTri >= 0 && agents[candAgent].currentTriangle == seedTri);
                            if (!sameTri)
                            {
                                float distSqr = (candPos - seedPos).LengthSquared();
                                if (distSqr > 9.0f)
                                {
                                    compatible = CanReachTargetCleanly(
                                        seedPos,
                                        candPos,
                                        seedTri,
                                        agents[candAgent].currentTriangle,
                                        navMesh);
                                }
                            }
                        }
                        if (compatible)
                        {
                            int tmp = sortedAgentIndices[writePos];
                            sortedAgentIndices[writePos] = sortedAgentIndices[r];
                            sortedAgentIndices[r] = tmp;
                            writePos++;
                        }
                    }
    
                    int groupCount = writePos - subStart;
                    Float2 sumPos = new Float2(0.0f, 0.0f);
                    Float2 sumVel = new Float2(0.0f, 0.0f);
                    Float2 sumHead = new Float2(0.0f, 0.0f);
                    Float2 sumDest = new Float2(0.0f, 0.0f);
                    float groupRadiusSum = 0.0f;
    
                    for (int k = 0; k < groupCount; k++)
                    {
                        int a = sortedAgentIndices[subStart + k];
                        sumPos = sumPos + agentPositions[a];
                        sumVel = sumVel + agents[a].finalVelocity;
                        sumHead = sumHead + tempHeadings[a];
                        sumDest = sumDest + agents[a].destination;
                        int typeIdx = agents[a].agentTypeIndex;
                        if (typeIdx >= 0 && typeIdx < agentTypesCount)
                        {
                            groupRadiusSum += agentTypes[typeIdx].radius;
                        }
                        else
                        {
                            groupRadiusSum += avgAgentRadius;
                        }
                    }
    
                    float invCount = 1.0f / (float)groupCount;
                    int snappedCentroidTri = -1;
                    Float2 centroid = SnapPointToWalkableAgentPosition(
                        sumPos * invCount,
                        agents,
                        agentPositions,
                        sortedAgentIndices,
                        subStart,
                        groupCount,
                        agents[seedAgent].currentTriangle,
                        navMesh,
                        out snappedCentroidTri);
                    Float2 avgVel = sumVel * invCount;
                    Float2 avgHead = SafeNormalize(sumHead);
                    bool destSnapped = false;
                    Float2 avgDest = SnapPointToWalkableAgentDestination(
                        sumDest * invCount,
                        agents,
                        sortedAgentIndices,
                        subStart,
                        groupCount,
                        navMesh,
                        out destSnapped);
                    float groupAgentRadius = groupRadiusSum * invCount;
                    float maxDistSqr = 0.0f;
                    for (int k = 0; k < groupCount; k++)
                    {
                        int a = sortedAgentIndices[subStart + k];
                        float dSqr = (agentPositions[a] - centroid).LengthSquared();
                        if (dSqr > maxDistSqr)
                        {
                            maxDistSqr = dSqr;
                        }
                    }
                    float boundingRadius = MathUtils.Sqrt(maxDistSqr);
    
                    HierarchicalGroupNode node = new HierarchicalGroupNode();
                    InitDefaultGroupNode(
                        node,
                        1,
                        -1,
                        0,
                        subStart,
                        groupCount,
                        centroid,
                        boundingRadius,
                        ComputeEffectiveRadius(groupCount, boundingRadius, groupAgentRadius),
                        avgVel,
                        avgHead,
                        avgDest,
                        destSnapped,
                        seedRegion,
                        snappedCentroidTri);
                    nodes.Add(node);
    
                    subStart = writePos;
                    processed += groupCount;
                }
                if (splitIters >= maxSplitIters)
                {
                    Debug.Log("HierarchicalGroupCrowdSolver::RebuildHierarchy exceeded max Level 1 split iterations.");
                }
            }
    
            int level1Count = (int)nodes.Count - level1Start;
            levelStarts.Add(level1Start);
            levelCounts.Add(level1Count);
    
            // Levels 2 .. max_hierarchy_levels: dynamic bottom-up merging with contiguous agent slices
            int prevLevelStart = level1Start;
            int prevLevelCount = level1Count;
            int parentBranchingFactor = 4;
            float levelRadius = baseRadius * 1.85f;
    
            for (int lvl = 2; lvl <= maxHierarchyLevels; lvl++)
            {
                if (prevLevelCount <= 16)
                {
                    break;
                }
    
                tempPositions.Resize(prevLevelCount);
                tempHeadings.Resize(prevLevelCount);
                tempDestinations.Resize(prevLevelCount);
                tempIndices.Resize(prevLevelCount);
                for (int k = 0; k < prevLevelCount; k++)
                {
                    int nIdx = prevLevelStart + k;
                    tempPositions[k] = nodes[nIdx].centroid;
                    tempHeadings[k] = nodes[nIdx].desiredHeading;
                    tempDestinations[k] = nodes[nIdx].destination;
                    tempIndices[k] = k;
                }
    
                tempParentClusters.Clear();
                SpatialParticleUtils.BuildSpatialClusters(
                    tempPositions,
                    tempHeadings,
                    tempDestinations,
                    tempIndices,
                    parentBranchingFactor,
                    levelRadius,
                    0.78f,
                    maxDestDist * 1.4f,
                    tempParentClusters);
    
                int curLevelStart = nodes.Count;
                tempNextSortedAgents.Clear();
                if (tempNextSortedAgents.Capacity < movingCount) { tempNextSortedAgents.Capacity = movingCount; }
                int mergedNodesWithChildren = 0;
    
                int parentClustersCount = tempParentClusters.Count;
                for (int pc = 0; pc < parentClustersCount; pc++)
                {
                    int pStart = tempParentClusters[pc].memberStart;
                    int pCount = tempParentClusters[pc].memberCount;
                    int pEnd = pStart + pCount;
                    int subStart = pStart;
                    int maxSplitIters = pCount * 2 + 4;
                    int splitIters = 0;
    
                    while (subStart < pEnd && splitIters < maxSplitIters)
                    {
                        splitIters++;
                        int seedLocal = tempIndices[subStart];
                        int seedNode = prevLevelStart + seedLocal;
                        int seedRegion = nodes[seedNode].walkableRegionId;
                        Float2 seedCentroid = nodes[seedNode].centroid;
    
                        int writePos = subStart + 1;
                        for (int r = subStart + 1; r < pEnd; r++)
                        {
                            int candLocal = tempIndices[r];
                            int candNode = prevLevelStart + candLocal;
                            bool compatible = (nodes[candNode].walkableRegionId == seedRegion);
                            if (compatible && seedRegion != -1)
                            {
                                compatible = CanReachTargetCleanly(
                                    seedCentroid,
                                    nodes[candNode].centroid,
                                    nodes[seedNode].centroidTriangle,
                                    nodes[candNode].centroidTriangle,
                                    navMesh);
                            }
                            if (compatible)
                            {
                                int tmp = tempIndices[writePos];
                                tempIndices[writePos] = tempIndices[r];
                                tempIndices[r] = tmp;
                                writePos++;
                            }
                        }
    
                        int groupChildrenCount = writePos - subStart;
                        int newNodeIdx = nodes.Count;
                        int newChildStart = childNodeIndices.Count;
                        int newAgentStart = tempNextSortedAgents.Count;
                        int totalAgents = 0;
                        Float2 sumPos = new Float2(0.0f, 0.0f);
                        Float2 sumVel = new Float2(0.0f, 0.0f);
                        Float2 sumHead = new Float2(0.0f, 0.0f);
                        Float2 sumDest = new Float2(0.0f, 0.0f);
    
                        for (int k = 0; k < groupChildrenCount; k++)
                        {
                            int childIdx = prevLevelStart + tempIndices[subStart + k];
                            childNodeIndices.Add(childIdx);
    
                            int caStart = nodes[childIdx].agentStart;
                            int caCount = nodes[childIdx].agentCount;
                            for (int m = 0; m < caCount; m++)
                            {
                                tempNextSortedAgents.Add(sortedAgentIndices[caStart + m]);
                            }
                            totalAgents += caCount;
                            float weight = (float)caCount;
                            sumPos = sumPos + nodes[childIdx].centroid * weight;
                            sumVel = sumVel + nodes[childIdx].averageVelocity * weight;
                            sumHead = sumHead + nodes[childIdx].desiredHeading * weight;
                            sumDest = sumDest + nodes[childIdx].destination * weight;
                        }
    
                        float invTotal = totalAgents > 0 ? (1.0f / (float)totalAgents) : 0.0f;
                        int snappedParentTri = -1;
                        Float2 centroid = SnapPointToWalkableAgentPosition(
                            sumPos * invTotal,
                            agents,
                            agentPositions,
                            tempNextSortedAgents,
                            newAgentStart,
                            totalAgents,
                            nodes[seedNode].centroidTriangle,
                            navMesh,
                            out snappedParentTri);
                        Float2 avgVel = sumVel * invTotal;
                        Float2 avgHead = SafeNormalize(sumHead);
                        bool parentDestSnapped = false;
                        Float2 avgDest = SnapPointToWalkableAgentDestination(
                            sumDest * invTotal,
                            agents,
                            tempNextSortedAgents,
                            newAgentStart,
                            totalAgents,
                            navMesh,
                            out parentDestSnapped);
                        float maxDistSqr = 0.0f;
                        for (int k = 0; k < groupChildrenCount; k++)
                        {
                            int childIdx = childNodeIndices[newChildStart + k];
                            float childReach = (nodes[childIdx].centroid - centroid).Length() + nodes[childIdx].boundingRadius;
                            float reachSqr = childReach * childReach;
                            if (reachSqr > maxDistSqr)
                            {
                                maxDistSqr = reachSqr;
                            }
                        }
                        float boundingRadius = MathUtils.Sqrt(maxDistSqr);
    
                        HierarchicalGroupNode parentNode = new HierarchicalGroupNode();
                        InitDefaultGroupNode(
                            parentNode,
                            lvl,
                            newChildStart,
                            groupChildrenCount,
                            newAgentStart,
                            totalAgents,
                            centroid,
                            boundingRadius,
                            ComputeEffectiveRadius(totalAgents, boundingRadius, avgAgentRadius),
                            avgVel,
                            avgHead,
                            avgDest,
                            parentDestSnapped,
                            seedRegion,
                            snappedParentTri);
                        nodes.Add(parentNode);
    
                        if (groupChildrenCount > 1)
                        {
                            mergedNodesWithChildren++;
                        }
                        subStart = writePos;
                    }
                    if (splitIters >= maxSplitIters)
                    {
                        Debug.Log("HierarchicalGroupCrowdSolver::RebuildHierarchy exceeded max parent split iterations.");
                    }
                }
    
                int curLevelCount = (int)nodes.Count - curLevelStart;
                if (curLevelCount >= prevLevelCount || mergedNodesWithChildren == 0)
                {
                    // Revert ineffective level so hierarchy stays compact
                    nodes.Resize(curLevelStart);
                    break;
                }
    
                // Propagate contiguous agent_start offsets down child levels using a bounded stack
                int rebaseCursor = 0;
                int nodesCountAfterLevel = nodes.Count;
                for (int n = curLevelStart; n < nodesCountAfterLevel; n++)
                {
                    int cStart = nodes[n].childStart;
                    int cCount = nodes[n].childCount;
                    for (int k = 0; k < cCount; k++)
                    {
                        int childIdx = childNodeIndices[cStart + k];
                        nodes[childIdx].agentStart = rebaseCursor;
                        rebaseCursor += nodes[childIdx].agentCount;
                    }
                }
                int totalNodesCount = curLevelStart;
                tempRebaseStack.Clear();
                if (tempRebaseStack.Capacity < totalNodesCount) { tempRebaseStack.Capacity = totalNodesCount; }
                for (int k = 0; k < prevLevelCount; k++)
                {
                    tempRebaseStack.Add(prevLevelStart + k);
                }
                int stackIters = 0;
                int maxStackIters = totalNodesCount * 2 + 64;
                while (tempRebaseStack.Count > 0 && stackIters < maxStackIters)
                {
                    stackIters++;
                    int parentIdx = tempRebaseStack[tempRebaseStack.Count - 1];
                    tempRebaseStack.RemoveAt(tempRebaseStack.Count - 1);
                    if (nodes[parentIdx].childCount > 0 && nodes[parentIdx].childStart >= 0)
                    {
                        int curOffset = nodes[parentIdx].agentStart;
                        int cs = nodes[parentIdx].childStart;
                        int cc = nodes[parentIdx].childCount;
                        for (int k = 0; k < cc; k++)
                        {
                            int ch = childNodeIndices[cs + k];
                            nodes[ch].agentStart = curOffset;
                            curOffset += nodes[ch].agentCount;
                            if (nodes[ch].childCount > 0)
                            {
                                tempRebaseStack.Add(ch);
                            }
                        }
                    }
                }
    
                CollectionsUtils.CopyFrom(sortedAgentIndices, tempNextSortedAgents);
                levelStarts.Add(curLevelStart);
                levelCounts.Add(curLevelCount);
    
                prevLevelStart = curLevelStart;
                prevLevelCount = curLevelCount;
                levelRadius *= 1.85f;
            }
    
            SelectActiveSteeringGroups(navMesh, navMeshChanged);
            MatchTemporalPersistence(navMesh, navMeshChanged);
    
            // Preserve static waypoints when a group shrinks below min_group_size to avoid individual A* spikes;
            // otherwise ensure ungrouped moving agents with empty waypoints request an individual A* path.
            bool canInheritPrevGroup = (!navMeshChanged && previousGroups.Count > 0);
            int prevCount = previousGroups.Count;
            for (int m = 0; m < movingCount; m++)
            {
                int a = tempMovingIndices[m];
                if (agentToActiveGroup[a] == -1 &&
                    agents[a].followingPath &&
                    !agents[a].destinationUpdateNeeded &&
                    agents[a].waypoints.Count == 0)
                {
                    bool inheritedWaypoints = false;
                    if (canInheritPrevGroup)
                    {
                        int bestP = -1;
                        float bestDSqr = MathUtils.FLOAT_MAX_VALUE;
                        Float2 aPos = agentPositions[a];
                        Float2 aDest = agents[a].destination;
                        for (int p = 0; p < prevCount; p++)
                        {
                            int pWpCount = previousGroups[p].staticWaypoints.Count;
                            int pCurWp = previousGroups[p].currentStaticWaypoint;
                            if (previousGroups[p].hasValidPath &&
                                pWpCount > 0 &&
                                pCurWp >= 0 &&
                                pCurWp < pWpCount)
                            {
                                float maxR = previousGroups[p].effectiveRadius + 8.0f;
                                float posDSqr = (previousGroups[p].centroid - aPos).LengthSquared();
                                if (posDSqr <= maxR * maxR && posDSqr < bestDSqr)
                                {
                                    float destDSqr = (previousGroups[p].destination - aDest).LengthSquared();
                                    if (destDSqr <= 14.0f * 14.0f)
                                    {
                                        bestDSqr = posDSqr;
                                        bestP = p;
                                    }
                                }
                            }
                        }
    
                        if (bestP != -1)
                        {
                            int curWp = previousGroups[bestP].currentStaticWaypoint;
                            int wpCount = previousGroups[bestP].staticWaypoints.Count;
                            Float2 groupEndWp = previousGroups[bestP].staticWaypoints[wpCount - 1];
                            bool endMatchesAgentDest =
                                ((groupEndWp - aDest).LengthSquared() <= 0.04f) ||
                                navMesh.IsDestinationUnreachableOrUnwalkable(aPos, aDest);
                            if (endMatchesAgentDest &&
                                CanReachTargetCleanly(
                                    aPos,
                                    previousGroups[bestP].staticWaypoints[curWp],
                                    agents[a].currentTriangle,
                                    -1,
                                    navMesh))
                            {
                                agents[a].waypoints.Clear();
                                if (agents[a].waypoints.Capacity < wpCount - curWp) { agents[a].waypoints.Capacity = wpCount - curWp; }
                                for (int w = curWp; w < wpCount; w++)
                                {
                                    agents[a].waypoints.Add(previousGroups[bestP].staticWaypoints[w]);
                                }
                                agents[a].currentWaypointIndex = 0;
                                agents[a].remainingPathDistance = ComputeRemainingPathLength(aPos, agents[a].waypoints, 0);
                                inheritedWaypoints = true;
                            }
                        }
                    }
    
                    if (!inheritedWaypoints && !agents[a].searchPathLater)
                    {
                        agents[a].destinationUpdateNeeded = true;
                    }
                }
            }
    
            ungroupedSyncFullNeeded = true;
            lastRebuildStep = currentStep;
        }
    
        public void SelectActiveSteeringGroups(
            NavMesh navMesh,
            bool navMeshChanged)
        {
            activeGroupIndices.Clear();
            activeGroupsCount = 0;
    
            int levelsCount = levelStarts.Count;
            if (levelsCount == 0)
            {
                return;
            }
    
            int topLevelStart = levelStarts[levelsCount - 1];
            int topLevelCount = levelCounts[levelsCount - 1];
            int totalNodes = nodes.Count;
            tempStack.Clear();
            if (tempStack.Capacity < totalNodes) { tempStack.Capacity = totalNodes; }
            for (int i = 0; i < topLevelCount; i++)
            {
                tempStack.Add(topLevelStart + i);
            }
    
            int stackIters = 0;
            int maxStackIters = totalNodes * 2 + 64;
            int sortedCount = sortedAgentIndices.Count;
            int mapCount = agentToActiveGroup.Count;
            int minOpposingSplitSize = MathUtils.Clamp(lastMovingAgentsCount / 32, 24, 96);
    
            while (tempStack.Count > 0 && stackIters < maxStackIters)
            {
                stackIters++;
                int nodeIdx = tempStack[tempStack.Count - 1];
                tempStack.RemoveAt(tempStack.Count - 1);
    
                bool shouldRefine = false;
                if (nodes[nodeIdx].level >= 2 && nodes[nodeIdx].childCount > 1)
                {
                    float destDistSqr = (nodes[nodeIdx].destination - nodes[nodeIdx].centroid).LengthSquared();
                    float arriveThreshold = nodes[nodeIdx].effectiveRadius * 2.2f + 6.0f;
                    if (destDistSqr < arriveThreshold * arriveThreshold)
                    {
                        shouldRefine = true;
                    }
    
                    if (!shouldRefine && nodes[nodeIdx].centroidTriangle == -1)
                    {
                        shouldRefine = true;
                    }
    
                    if (!shouldRefine)
                    {
                        int cs = nodes[nodeIdx].childStart;
                        int cc = nodes[nodeIdx].childCount;
                        for (int k = 0; k < cc; k++)
                        {
                            int ch = childNodeIndices[cs + k];
                            if (!CanReachTargetCleanly(
                                    nodes[nodeIdx].centroid,
                                    nodes[ch].centroid,
                                    nodes[nodeIdx].centroidTriangle,
                                    nodes[ch].centroidTriangle,
                                    navMesh))
                            {
                                shouldRefine = true;
                                break;
                            }
                        }
                    }
    
                    if (!shouldRefine && nodes[nodeIdx].agentCount > minOpposingSplitSize)
                    {
                        int sameLvlIdx = nodes[nodeIdx].level - 1;
                        int topLvlIdx = levelsCount - 1;
                        int[] checkLevels = new int[] { sameLvlIdx, topLvlIdx };
                        int checkLevelsCount = (sameLvlIdx == topLvlIdx) ? 1 : 2;
    
                        for (int cl = 0; cl < checkLevelsCount; cl++)
                        {
                            if (!shouldRefine)
                            {
                                int lvlIdx = checkLevels[cl];
                                if (lvlIdx >= 0 && lvlIdx < levelsCount)
                                {
                                    int sStart = levelStarts[lvlIdx];
                                    int sCount = levelCounts[lvlIdx];
                                    for (int k = 0; k < sCount; k++)
                                    {
                                        int otherIdx = sStart + k;
                                        if (otherIdx != nodeIdx)
                                        {
                                            float destDiffSqr = (nodes[nodeIdx].destination - nodes[otherIdx].destination).LengthSquared();
                                            float headingDot =
                                                nodes[nodeIdx].desiredHeading.x * nodes[otherIdx].desiredHeading.x +
                                                nodes[nodeIdx].desiredHeading.y * nodes[otherIdx].desiredHeading.y;
                                            if (destDiffSqr > 16.0f && headingDot < -0.15f)
                                            {
                                                Float2 rel = nodes[otherIdx].centroid - nodes[nodeIdx].centroid;
                                                float rSum = nodes[nodeIdx].effectiveRadius + nodes[otherIdx].effectiveRadius;
                                                float proximity = rSum * 2.4f + 14.0f;
                                                float distSqr = rel.LengthSquared();
                                                if (distSqr < proximity * proximity &&
                                                    Float2.Dot(rel, nodes[nodeIdx].desiredHeading) > -nodes[otherIdx].effectiveRadius)
                                                {
                                                    float nearCornerProx = rSum * 1.5f + 8.0f;
                                                    if (distSqr < nearCornerProx * nearCornerProx ||
                                                        CanReachTargetCleanly(
                                                            nodes[nodeIdx].centroid,
                                                            nodes[otherIdx].centroid,
                                                            nodes[nodeIdx].centroidTriangle,
                                                            nodes[otherIdx].centroidTriangle,
                                                            navMesh))
                                                    {
                                                        shouldRefine = true;
                                                        break;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
    
                if (shouldRefine)
                {
                    int cs = nodes[nodeIdx].childStart;
                    int cc = nodes[nodeIdx].childCount;
                    for (int k = 0; k < cc; k++)
                    {
                        if ((int)tempStack.Count < totalNodes)
                        {
                            tempStack.Add(childNodeIndices[cs + k]);
                        }
                    }
                }
                else if (nodes[nodeIdx].agentCount >= minGroupSize &&
                         nodes[nodeIdx].centroidTriangle != -1)
                {
                    nodes[nodeIdx].isActiveSteeringGroup = true;
                    activeGroupIndices.Add(nodeIdx);
    
                    int aStart = nodes[nodeIdx].agentStart;
                    int aCount = nodes[nodeIdx].agentCount;
                    for (int k = 0; k < aCount; k++)
                    {
                        int sPos = aStart + k;
                        if (sPos >= 0 && sPos < sortedCount)
                        {
                            int a = sortedAgentIndices[sPos];
                            if (a >= 0 && a < mapCount)
                            {
                                agentToActiveGroup[a] = nodeIdx;
                            }
                        }
                    }
                }
            }
    
            if (stackIters >= maxStackIters)
            {
                Debug.Log("HierarchicalGroupCrowdSolver::SelectActiveSteeringGroups exceeded max stack iterations.");
            }
    
            activeGroupsCount = activeGroupIndices.Count;
        }
    
        public void MatchTemporalPersistence(NavMesh navMesh, bool navMeshChanged)
        {
            int prevCount = previousGroups.Count;
            int activeCount = activeGroupIndices.Count;
    
            tempMatchedPrev.Resize(activeCount);
            tempBestPrev.Resize(activeCount);
            tempBestDist.Resize(activeCount);
    
            for (int i = 0; i < activeCount; i++)
            {
                tempMatchedPrev[i] = -1;
                int nodeIdx = activeGroupIndices[i];
                int bestPrev = -1;
                float bestDistSqr = MathUtils.FLOAT_MAX_VALUE;
    
                for (int p = 0; p < prevCount; p++)
                {
                    if (!previousGroups[p].matched)
                    {
                        float maxShift = MathUtils.Min(
                            22.0f,
                            MathUtils.Max(previousGroups[p].effectiveRadius, nodes[nodeIdx].effectiveRadius) * 1.15f + 4.0f);
                        float distSqr = (previousGroups[p].centroid - nodes[nodeIdx].centroid).LengthSquared();
                        if (distSqr <= maxShift * maxShift && distSqr < bestDistSqr)
                        {
                            float headDot =
                                previousGroups[p].desiredHeading.x * nodes[nodeIdx].desiredHeading.x +
                                previousGroups[p].desiredHeading.y * nodes[nodeIdx].desiredHeading.y;
                            float destDistSqr = (previousGroups[p].destination - nodes[nodeIdx].destination).LengthSquared();
                            if (headDot > 0.15f && destDistSqr <= 18.0f * 18.0f)
                            {
                                bestDistSqr = distSqr;
                                bestPrev = p;
                            }
                        }
                    }
                }
    
                tempBestPrev[i] = bestPrev;
                tempBestDist[i] = bestDistSqr;
            }
    
            int matchIters = 0;
            int maxMatchIters = activeCount + 2;
            while (matchIters < maxMatchIters)
            {
                matchIters++;
                int pickI = -1;
                float pickDistSqr = MathUtils.FLOAT_MAX_VALUE;
                for (int i = 0; i < activeCount; i++)
                {
                    if (tempMatchedPrev[i] == -1 && tempBestPrev[i] != -1)
                    {
                        if (tempBestDist[i] < pickDistSqr)
                        {
                            pickDistSqr = tempBestDist[i];
                            pickI = i;
                        }
                    }
                }
                if (pickI == -1)
                {
                    break;
                }
    
                int pickP = tempBestPrev[pickI];
                tempMatchedPrev[pickI] = pickP;
                previousGroups[pickP].matched = true;
    
                for (int j = 0; j < activeCount; j++)
                {
                    if (tempMatchedPrev[j] == -1 && tempBestPrev[j] == pickP)
                    {
                        int nodeIdx = activeGroupIndices[j];
                        int bestPrev = -1;
                        float bestDistSqr = MathUtils.FLOAT_MAX_VALUE;
                        for (int p = 0; p < prevCount; p++)
                        {
                            if (!previousGroups[p].matched)
                            {
                                float maxShift = MathUtils.Min(
                                    22.0f,
                                    MathUtils.Max(previousGroups[p].effectiveRadius, nodes[nodeIdx].effectiveRadius) * 1.15f + 4.0f);
                                float distSqr = (previousGroups[p].centroid - nodes[nodeIdx].centroid).LengthSquared();
                                if (distSqr <= maxShift * maxShift && distSqr < bestDistSqr)
                                {
                                    float headDot =
                                        previousGroups[p].desiredHeading.x * nodes[nodeIdx].desiredHeading.x +
                                        previousGroups[p].desiredHeading.y * nodes[nodeIdx].desiredHeading.y;
                                    float destDistSqr = (previousGroups[p].destination - nodes[nodeIdx].destination).LengthSquared();
                                    if (headDot > 0.15f && destDistSqr <= 18.0f * 18.0f)
                                    {
                                        bestDistSqr = distSqr;
                                        bestPrev = p;
                                    }
                                }
                            }
                        }
                        tempBestPrev[j] = bestPrev;
                        tempBestDist[j] = bestDistSqr;
                    }
                }
            }
            if (matchIters >= maxMatchIters)
            {
                Debug.Log("HierarchicalGroupCrowdSolver::MatchTemporalPersistence exceeded max match iterations.");
            }
    
            for (int i = 0; i < activeCount; i++)
            {
                int nodeIdx = activeGroupIndices[i];
                int bestPrev = tempMatchedPrev[i];
                float bestDistSqr = tempBestDist[i];
    
                if (bestPrev != -1)
                {
                    nodes[nodeIdx].persistentId = previousGroups[bestPrev].persistentId;
                    nodes[nodeIdx].detourSide = previousGroups[bestPrev].detourSide;
                    nodes[nodeIdx].detourLockSteps = previousGroups[bestPrev].detourLockSteps;
                    nodes[nodeIdx].detourReplanCooldown = previousGroups[bestPrev].detourReplanCooldown;
                    nodes[nodeIdx].isYielding = previousGroups[bestPrev].isYielding;
                    nodes[nodeIdx].yieldSteps = previousGroups[bestPrev].yieldSteps;
                    nodes[nodeIdx].yieldCooldownSteps = previousGroups[bestPrev].yieldCooldownSteps;
                    nodes[nodeIdx].yieldHoldTarget = previousGroups[bestPrev].yieldHoldTarget;
    
                    bool detourInactive =
                        (!previousGroups[bestPrev].hasLockedDetour && previousGroups[bestPrev].detourBlend <= 0.01f);
                    if (detourInactive ||
                        CanReachTargetCleanly(
                            nodes[nodeIdx].centroid,
                            previousGroups[bestPrev].activeDetourPoint,
                            nodes[nodeIdx].centroidTriangle,
                            -1,
                            navMesh))
                    {
                        nodes[nodeIdx].hasLockedDetour = previousGroups[bestPrev].hasLockedDetour;
                        nodes[nodeIdx].lockedDetourPoint = previousGroups[bestPrev].lockedDetourPoint;
                        nodes[nodeIdx].activeDetourPoint = previousGroups[bestPrev].activeDetourPoint;
                        nodes[nodeIdx].detourBlend = previousGroups[bestPrev].detourBlend;
                    }
                    else
                    {
                        nodes[nodeIdx].hasLockedDetour = false;
                        nodes[nodeIdx].detourBlend = 0.0f;
                        nodes[nodeIdx].detourReplanCooldown = 18;
                    }
    
                    float maxReuseShift = MathUtils.Max(8.0f, nodes[nodeIdx].effectiveRadius * 0.85f);
                    int prevWpCount = previousGroups[bestPrev].staticWaypoints.Count;
                    int prevCurWp = previousGroups[bestPrev].currentStaticWaypoint;
                    bool destCloseEnough =
                        ((previousGroups[bestPrev].destination - nodes[nodeIdx].destination).LengthSquared() <= 8.0f * 8.0f) ||
                        ((previousGroups[bestPrev].resolvedDestination - nodes[nodeIdx].destination).LengthSquared() <= 8.0f * 8.0f);
                    bool canReusePath =
                        !navMeshChanged &&
                        previousGroups[bestPrev].hasValidPath &&
                        prevWpCount > 0 &&
                        prevCurWp >= 0 &&
                        prevCurWp < prevWpCount &&
                        bestDistSqr <= maxReuseShift * maxReuseShift &&
                        destCloseEnough &&
                        CanReachTargetCleanly(
                            nodes[nodeIdx].centroid,
                            previousGroups[bestPrev].staticWaypoints[prevCurWp],
                            nodes[nodeIdx].centroidTriangle,
                            -1,
                            navMesh);
                    if (canReusePath)
                    {
                        nodes[nodeIdx].hasValidPath = true;
                        nodes[nodeIdx].pathFailed = false;
                        nodes[nodeIdx].resolvedDestination = previousGroups[bestPrev].resolvedDestination;
                        nodes[nodeIdx].destinationSnapped = previousGroups[bestPrev].destinationSnapped;
                        CollectionsUtils.CopyFrom(nodes[nodeIdx].staticWaypoints, previousGroups[bestPrev].staticWaypoints);
                        nodes[nodeIdx].currentStaticWaypoint = prevCurWp;
                        nodes[nodeIdx].activeWaypoints.Clear();
                        nodes[nodeIdx].currentActiveWaypoint = 0;
                        nodes[nodeIdx].lastPathBuildStep = currentStep;
                    }
                }
                else
                {
                    nodes[nodeIdx].persistentId = nextPersistentId;
                    nextPersistentId++;
    
                    // Non-exclusive path inheritance when a parent group splits or refines
                    if (!navMeshChanged)
                    {
                        int bestInherit = -1;
                        float bestInheritDistSqr = MathUtils.FLOAT_MAX_VALUE;
                        for (int p = 0; p < prevCount; p++)
                        {
                            int prevWpCount = previousGroups[p].staticWaypoints.Count;
                            int prevCurWp = previousGroups[p].currentStaticWaypoint;
                            if (previousGroups[p].hasValidPath &&
                                prevWpCount > 0 &&
                                prevCurWp >= 0 &&
                                prevCurWp < prevWpCount)
                            {
                                float maxInheritShift = MathUtils.Min(
                                    24.0f,
                                    MathUtils.Max(previousGroups[p].effectiveRadius, nodes[nodeIdx].effectiveRadius) * 1.35f + 4.0f);
                                float distSqr = (previousGroups[p].centroid - nodes[nodeIdx].centroid).LengthSquared();
                                if (distSqr <= maxInheritShift * maxInheritShift && distSqr < bestInheritDistSqr)
                                {
                                    float headDot =
                                        previousGroups[p].desiredHeading.x * nodes[nodeIdx].desiredHeading.x +
                                        previousGroups[p].desiredHeading.y * nodes[nodeIdx].desiredHeading.y;
                                    float destDistSqr = (previousGroups[p].destination - nodes[nodeIdx].destination).LengthSquared();
                                    if (headDot > 0.15f &&
                                        destDistSqr <= 18.0f * 18.0f &&
                                        CanReachTargetCleanly(
                                            nodes[nodeIdx].centroid,
                                            previousGroups[p].staticWaypoints[prevCurWp],
                                            nodes[nodeIdx].centroidTriangle,
                                            -1,
                                            navMesh))
                                    {
                                        bestInheritDistSqr = distSqr;
                                        bestInherit = p;
                                    }
                                }
                            }
                        }
    
                        if (bestInherit != -1)
                        {
                            nodes[nodeIdx].inheritedFromPersistentId = previousGroups[bestInherit].persistentId;
                            nodes[nodeIdx].hasValidPath = true;
                            nodes[nodeIdx].pathFailed = false;
                            nodes[nodeIdx].detourSide = previousGroups[bestInherit].detourSide;
                            nodes[nodeIdx].detourLockSteps = previousGroups[bestInherit].detourLockSteps;
                            nodes[nodeIdx].detourReplanCooldown = previousGroups[bestInherit].detourReplanCooldown;
                            bool canInheritDetour =
                                previousGroups[bestInherit].hasLockedDetour &&
                                CanReachTargetCleanly(
                                    nodes[nodeIdx].centroid,
                                    previousGroups[bestInherit].lockedDetourPoint,
                                    nodes[nodeIdx].centroidTriangle,
                                    -1,
                                    navMesh) &&
                                Float2.Dot((previousGroups[bestInherit].lockedDetourPoint - nodes[nodeIdx].centroid), nodes[nodeIdx].desiredHeading) > 1.0f &&
                                CanReachTargetCleanly(
                                    nodes[nodeIdx].centroid,
                                    previousGroups[bestInherit].activeDetourPoint,
                                    nodes[nodeIdx].centroidTriangle,
                                    -1,
                                    navMesh);
                            if (canInheritDetour)
                            {
                                nodes[nodeIdx].hasLockedDetour = true;
                                nodes[nodeIdx].lockedDetourPoint = previousGroups[bestInherit].lockedDetourPoint;
                                nodes[nodeIdx].activeDetourPoint = previousGroups[bestInherit].activeDetourPoint;
                                nodes[nodeIdx].detourBlend = previousGroups[bestInherit].detourBlend;
                            }
                            else
                            {
                                nodes[nodeIdx].hasLockedDetour = false;
                                nodes[nodeIdx].detourBlend = 0.0f;
                            }
                            nodes[nodeIdx].resolvedDestination = previousGroups[bestInherit].resolvedDestination;
                            nodes[nodeIdx].destinationSnapped = previousGroups[bestInherit].destinationSnapped;
                            CollectionsUtils.CopyFrom(nodes[nodeIdx].staticWaypoints, previousGroups[bestInherit].staticWaypoints);
                            nodes[nodeIdx].currentStaticWaypoint = previousGroups[bestInherit].currentStaticWaypoint;
                            nodes[nodeIdx].activeWaypoints.Clear();
                            nodes[nodeIdx].currentActiveWaypoint = 0;
                            nodes[nodeIdx].lastPathBuildStep = currentStep;
                        }
                    }
                }
            }
        }
    
        public void UpdateActiveGroupsLive(
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            NavMesh navMesh)
        {
            int activeCount = activeGroupIndices.Count;
            int agentsCount = agents.Count;
            int agentTypesCount = agentTypes.Count;
            int mapCount = agentToActiveGroup.Count;
    
            for (int i = 0; i < activeCount; i++)
            {
                int nodeIdx = activeGroupIndices[i];
                int aStart = nodes[nodeIdx].agentStart;
                int aCount = nodes[nodeIdx].agentCount;
                Float2 groupDest = nodes[nodeIdx].destination;
                bool syncGroupAgentFlags = nodes[nodeIdx].hasValidPath || !nodes[nodeIdx].pathFailed;
    
                Float2 sumPos = new Float2(0.0f, 0.0f);
                Float2 sumVel = new Float2(0.0f, 0.0f);
                Float2 sumHead = new Float2(0.0f, 0.0f);
                Float2 sumDest = new Float2(0.0f, 0.0f);
                float radiusSum = 0.0f;
                int aliveCount = 0;
    
                for (int k = 0; k < aCount; k++)
                {
                    int a = sortedAgentIndices[aStart + k];
                    if (a >= 0 && a < agentsCount && a < mapCount && agentToActiveGroup[a] == nodeIdx)
                    {
                        int typeIdx = agents[a].agentTypeIndex;
                        bool isStatic = (typeIdx < 0 || typeIdx >= agentTypesCount || agentTypes[typeIdx].isStatic);
                        bool isMoving =
                            !isStatic &&
                            (agents[a].followingPath || agents[a].destinationUpdateNeeded);
                        bool destDiverged = (agents[a].destination - groupDest).LengthSquared() > 12.0f * 12.0f;
    
                        if (!isMoving)
                        {
                            agentToActiveGroup[a] = -1;
                        }
                        else if (destDiverged)
                        {
                            agentToActiveGroup[a] = -1;
                            agents[a].destinationUpdateNeeded = true;
                            ungroupedMovingIndices.Add(a);
                        }
                        else
                        {
                            if (syncGroupAgentFlags)
                            {
                                agents[a].followingPath = true;
                                agents[a].destinationUpdateNeeded = false;
                                agents[a].searchPathLater = false;
                            }
                            sumPos = sumPos + agentPositions[a];
                            sumVel = sumVel + agents[a].finalVelocity;
                            float pvLenSqr = agents[a].pathVelocity.LengthSquared();
                            Float2 liveHeading = new Float2(0.0f, 0.0f);
                            if (pvLenSqr >= 0.96f && pvLenSqr <= 1.04f)
                            {
                                liveHeading = agents[a].pathVelocity;
                            }
                            else if (pvLenSqr > 0.25f)
                            {
                                liveHeading = agents[a].pathVelocity * (1.0f / MathUtils.Sqrt(pvLenSqr));
                            }
                            else
                            {
                                liveHeading = SafeNormalize(agents[a].destination - agentPositions[a]);
                            }
                            sumHead = sumHead + liveHeading;
                            sumDest = sumDest + agents[a].destination;
                            radiusSum += agentTypes[typeIdx].radius;
                            aliveCount++;
                        }
                    }
                }
    
                if (aliveCount > 0)
                {
                    float inv = 1.0f / (float)aliveCount;
                    Float2 centroid = sumPos * inv;
                    nodes[nodeIdx].centroid = centroid;
                    nodes[nodeIdx].centroidTriangle = FindWalkableTriangleWithHint(centroid, nodes[nodeIdx].centroidTriangle, navMesh);
                    nodes[nodeIdx].averageVelocity = sumVel * inv;
                    nodes[nodeIdx].desiredHeading = SafeNormalize(sumHead);
                    nodes[nodeIdx].destination = sumDest * inv;
                    float avgR = radiusSum * inv;
                    nodes[nodeIdx].effectiveRadius = ComputeEffectiveRadius(aliveCount, nodes[nodeIdx].boundingRadius, avgR);
                }
                else
                {
                    nodes[nodeIdx].isActiveSteeringGroup = false;
                    nodes[nodeIdx].hasValidPath = false;
                }
            }
        }
    
        public void UpdateGroupPathsAndEncounters(
            List<Agent> agents,
            List<AgentType> agentTypes,
            Pathfinding pathfinding,
            NavMesh navMesh,
            bool navMeshChanged)
        {
            int activeCount = activeGroupIndices.Count;
            int repathBudget = navMeshChanged
                ? MathUtils.Max(64, activeCount)
                : MathUtils.Min(96, MathUtils.Max(maxGroupRepathsPerStep, activeCount / 3 + 24));
            int repathsUsed = 0;
    
            // 1. Unweighted static A* + exact funnel string pulling for active groups
            for (int i = 0; i < activeCount; i++)
            {
                int nodeIdx = activeGroupIndices[i];
                if (nodes[nodeIdx].isActiveSteeringGroup)
                {
                    if (nodes[nodeIdx].detourLockSteps > 0)
                    {
                        nodes[nodeIdx].detourLockSteps--;
                    }
                    if (nodes[nodeIdx].detourReplanCooldown > 0)
                    {
                        nodes[nodeIdx].detourReplanCooldown--;
                    }
                    if (nodes[nodeIdx].yieldCooldownSteps > 0)
                    {
                        nodes[nodeIdx].yieldCooldownSteps--;
                    }
    
                    // Periodically validate line of sight to current static waypoint (staggered)
                    if (!navMeshChanged &&
                        nodes[nodeIdx].hasValidPath &&
                        ((currentStep + nodeIdx) % 12) == 0)
                    {
                        int wpCount = nodes[nodeIdx].staticWaypoints.Count;
                        int curWp = nodes[nodeIdx].currentStaticWaypoint;
                        if (curWp < 0 || curWp >= wpCount ||
                            !CanReachTargetCleanly(
                                nodes[nodeIdx].centroid,
                                nodes[nodeIdx].staticWaypoints[curWp],
                                nodes[nodeIdx].centroidTriangle,
                                -1,
                                navMesh))
                        {
                            nodes[nodeIdx].hasValidPath = false;
                            nodes[nodeIdx].lastPathBuildStep = currentStep - 30;
                        }
                    }
    
                    bool needsPath = navMeshChanged || !nodes[nodeIdx].hasValidPath;
                    bool retryAllowed = navMeshChanged || (currentStep - nodes[nodeIdx].lastPathBuildStep >= 30);
                    if (needsPath && retryAllowed && repathsUsed < repathBudget)
                    {
                        Path path = pathfinding.FindPath(nodes[nodeIdx].centroid, nodes[nodeIdx].destination, navMesh);
                        repathsUsed++;
                        nodes[nodeIdx].lastPathBuildStep = currentStep;
                        if (path.success && path.waypoints.Count > 0)
                        {
                            Float2 pathEnd = path.waypoints[path.waypoints.Count - 1];
                            nodes[nodeIdx].resolvedDestination = pathEnd;
                            nodes[nodeIdx].destinationSnapped =
                                nodes[nodeIdx].destinationSnapped ||
                                ((pathEnd - nodes[nodeIdx].destination).LengthSquared() > 1.0f);
                            CollectionsUtils.CopyFrom(nodes[nodeIdx].staticWaypoints, path.waypoints);
                            nodes[nodeIdx].currentStaticWaypoint = 0;
                            nodes[nodeIdx].activeWaypoints.Clear();
                            nodes[nodeIdx].currentActiveWaypoint = 0;
                            nodes[nodeIdx].activeWpTriangle = -1;
                            nodes[nodeIdx].activeNextWpTriangle = -1;
                            nodes[nodeIdx].hasValidPath = true;
                            nodes[nodeIdx].pathFailed = false;
    
                            // Immediately mark member agents as following path
                            int aStart = nodes[nodeIdx].agentStart;
                            int aCount = nodes[nodeIdx].agentCount;
                            int agentsCount = agents.Count;
                            int mapCount = agentToActiveGroup.Count;
                            for (int k = 0; k < aCount; k++)
                            {
                                int a = sortedAgentIndices[aStart + k];
                                if (a >= 0 && a < agentsCount && a < mapCount && agentToActiveGroup[a] == nodeIdx)
                                {
                                    agents[a].followingPath = true;
                                    agents[a].destinationUpdateNeeded = false;
                                    agents[a].searchPathLater = false;
                                }
                            }
                        }
                        else
                        {
                            nodes[nodeIdx].hasValidPath = false;
                            nodes[nodeIdx].pathFailed = true;
                            nodes[nodeIdx].isActiveSteeringGroup = false;
                            ungroupedSyncFullNeeded = true;
    
                            int aStart = nodes[nodeIdx].agentStart;
                            int aCount = nodes[nodeIdx].agentCount;
                            int agentsCount = agents.Count;
                            int mapCount = agentToActiveGroup.Count;
                            for (int k = 0; k < aCount; k++)
                            {
                                int a = sortedAgentIndices[aStart + k];
                                if (a >= 0 && a < agentsCount && a < mapCount && agentToActiveGroup[a] == nodeIdx)
                                {
                                    agentToActiveGroup[a] = -1;
                                    agents[a].destinationUpdateNeeded = true;
                                    agents[a].followingPath = true;
                                    agents[a].searchPathLater = false;
                                    if (a < (int)agentIndividualUntilStep.Count)
                                    {
                                        agentIndividualUntilStep[a] = currentStep + 90;
                                    }
                                }
                            }
                        }
                    }
                    else if (nodes[nodeIdx].hasValidPath)
                    {
                        int wpCount = nodes[nodeIdx].staticWaypoints.Count;
                        int curWp = nodes[nodeIdx].currentStaticWaypoint;
                        if (curWp >= 0 && curWp < wpCount)
                        {
                            float distSqr = (nodes[nodeIdx].staticWaypoints[curWp] - nodes[nodeIdx].centroid).LengthSquared();
                            if (curWp + 1 < wpCount)
                            {
                                if (distSqr <= 1.0f ||
                                    CanReachTargetCleanly(nodes[nodeIdx].centroid, nodes[nodeIdx].staticWaypoints[curWp + 1], navMesh))
                                {
                                    nodes[nodeIdx].currentStaticWaypoint++;
                                    nodes[nodeIdx].activeWaypoints.Clear();
                                    nodes[nodeIdx].activeWpTriangle = -1;
                                    nodes[nodeIdx].activeNextWpTriangle = -1;
                                }
                            }
                        }
                    }
                }
            }
    
            // Sync moving agent states so ungrouped/detached/failed agents always request individual A*
            {
                int agentsCount = agents.Count;
                int agentTypesCount = agentTypes.Count;
                int mapCount = agentToActiveGroup.Count;
                int nodesCount = nodes.Count;
    
                if (ungroupedSyncFullNeeded)
                {
                    ungroupedMovingIndices.Clear();
                    for (int i = 0; i < agentsCount; i++)
                    {
                        int typeIdx = agents[i].agentTypeIndex;
                        bool isStatic = (typeIdx < 0 || typeIdx >= agentTypesCount || agentTypes[typeIdx].isStatic);
                        if (!isStatic &&
                            (agents[i].followingPath || agents[i].destinationUpdateNeeded))
                        {
                            if (IsGroupSteeredAgent(i))
                            {
                                agents[i].followingPath = true;
                                agents[i].destinationUpdateNeeded = false;
                                agents[i].searchPathLater = false;
                            }
                            else
                            {
                                ungroupedMovingIndices.Add(i);
                                bool isPendingGroup = false;
                                if (i < mapCount)
                                {
                                    int gIdx = agentToActiveGroup[i];
                                    if (gIdx >= 0 && gIdx < nodesCount)
                                    {
                                        isPendingGroup =
                                            nodes[gIdx].isActiveSteeringGroup &&
                                            !nodes[gIdx].hasValidPath &&
                                            !nodes[gIdx].pathFailed;
                                    }
                                }
                                if (!isPendingGroup && agents[i].followingPath && !agents[i].searchPathLater)
                                {
                                    int wpCount = agents[i].waypoints.Count;
                                    bool staleSingleWp =
                                        (wpCount == 1) &&
                                        ((agents[i].waypoints[0] - agents[i].destination).LengthSquared() > 900.0f);
                                    if (staleSingleWp)
                                    {
                                        agents[i].waypoints.Clear();
                                        agents[i].currentWaypointIndex = 0;
                                        agents[i].destinationUpdateNeeded = true;
                                    }
                                    else if (wpCount == 0 ||
                                             agents[i].currentWaypointIndex < 0 ||
                                             agents[i].currentWaypointIndex >= wpCount)
                                    {
                                        agents[i].destinationUpdateNeeded = true;
                                    }
                                }
                            }
                        }
                    }
                    ungroupedSyncFullNeeded = false;
                }
                else
                {
                    int ungroupedCount = ungroupedMovingIndices.Count;
                    int writeIdx = 0;
                    for (int u = 0; u < ungroupedCount; u++)
                    {
                        int i = ungroupedMovingIndices[u];
                        if (i >= 0 && i < agentsCount)
                        {
                            int typeIdx = agents[i].agentTypeIndex;
                            bool isStatic = (typeIdx < 0 || typeIdx >= agentTypesCount || agentTypes[typeIdx].isStatic);
                            if (!isStatic &&
                                (agents[i].followingPath || agents[i].destinationUpdateNeeded))
                            {
                                if (IsGroupSteeredAgent(i))
                                {
                                    agents[i].followingPath = true;
                                    agents[i].destinationUpdateNeeded = false;
                                    agents[i].searchPathLater = false;
                                }
                                else
                                {
                                    ungroupedMovingIndices[writeIdx] = i;
                                    writeIdx++;
                                    bool isPendingGroup = false;
                                    if (i < mapCount)
                                    {
                                        int gIdx = agentToActiveGroup[i];
                                        if (gIdx >= 0 && gIdx < nodesCount)
                                        {
                                            isPendingGroup =
                                                nodes[gIdx].isActiveSteeringGroup &&
                                                !nodes[gIdx].hasValidPath &&
                                                !nodes[gIdx].pathFailed;
                                        }
                                    }
                                    if (!isPendingGroup && agents[i].followingPath && !agents[i].searchPathLater)
                                    {
                                        int wpCount = agents[i].waypoints.Count;
                                        bool staleSingleWp =
                                            (wpCount == 1) &&
                                            ((agents[i].waypoints[0] - agents[i].destination).LengthSquared() > 900.0f);
                                        if (staleSingleWp)
                                        {
                                            agents[i].waypoints.Clear();
                                            agents[i].currentWaypointIndex = 0;
                                            agents[i].destinationUpdateNeeded = true;
                                        }
                                        else if (wpCount == 0 ||
                                                 agents[i].currentWaypointIndex < 0 ||
                                                 agents[i].currentWaypointIndex >= wpCount)
                                        {
                                            agents[i].destinationUpdateNeeded = true;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    ungroupedMovingIndices.Resize(writeIdx);
                }
            }
    
            // Lazy remaining static path lengths for corridor yielding priority + precomputed planned velocities
            tempRemainingLengths.Resize(activeCount);
            tempGroupPlannedVel.Resize(activeCount);
            tempGroupPlannedDir.Resize(activeCount);
            tempGroupPlannedSpeed.Resize(activeCount);
            for (int i = 0; i < activeCount; i++)
            {
                tempRemainingLengths[i] = -1.0f;
                int nodeIdx = activeGroupIndices[i];
                if (nodes[nodeIdx].isActiveSteeringGroup && nodes[nodeIdx].hasValidPath)
                {
                    Float2 pVel = GetPlannedGroupVelocity(nodes[nodeIdx]);
                    float pSpeedSqr = pVel.LengthSquared();
                    tempGroupPlannedVel[i] = pVel;
                    if (pSpeedSqr > 1e-8f)
                    {
                        float pSpeed = MathUtils.Sqrt(pSpeedSqr);
                        tempGroupPlannedSpeed[i] = pSpeed;
                        tempGroupPlannedDir[i] = pVel * (1.0f / pSpeed);
                    }
                    else
                    {
                        tempGroupPlannedSpeed[i] = 0.0f;
                        tempGroupPlannedDir[i] = new Float2(0.0f, 0.0f);
                    }
                }
                else
                {
                    tempGroupPlannedVel[i] = new Float2(0.0f, 0.0f);
                    tempGroupPlannedDir[i] = new Float2(0.0f, 0.0f);
                    tempGroupPlannedSpeed[i] = 0.0f;
                }
            }
    
            // 2. Predictive group-vs-group CPA encounters, smooth symmetric detours, and tight-corridor yielding
            for (int i = 0; i < activeCount; i++)
            {
                int nodeA = activeGroupIndices[i];
                bool evalEncounter =
                    navMeshChanged ||
                    nodes[nodeA].activeWaypoints.Count == 0 ||
                    ((i + currentStep) % 6) == 0;
                bool hasBlendingDetour =
                    nodes[nodeA].hasLockedDetour ||
                    nodes[nodeA].detourBlend > 0.01f;
                if (nodes[nodeA].isActiveSteeringGroup &&
                    nodes[nodeA].hasValidPath &&
                    (evalEncounter || hasBlendingDetour))
                {
                    int wpStart = nodes[nodeA].currentStaticWaypoint;
                    int wpCount = nodes[nodeA].staticWaypoints.Count;
                    if (wpStart < wpCount)
                    {
                        Float2 nextStaticWp = nodes[nodeA].staticWaypoints[wpStart];
                        Float2 fwd = SafeNormalize(nextStaticWp - nodes[nodeA].centroid);
                        if (fwd.x == 0.0f && fwd.y == 0.0f)
                        {
                            fwd = nodes[nodeA].desiredHeading;
                        }
                        Float2 velA = nodes[nodeA].averageVelocity;
                        float speedA = velA.Length();
                        if (speedA < 1.0f)
                        {
                            velA = fwd * 5.0f;
                            speedA = 5.0f;
                        }
    
                        // Validate any previously locked detour and smoothly extend active flanks instead of expiring into oscillation
                        Float2 toLock = new Float2(0.0f, 0.0f);
                        bool extendingActiveDetour = false;
                        if (nodes[nodeA].hasLockedDetour)
                        {
                            toLock = nodes[nodeA].lockedDetourPoint - nodes[nodeA].centroid;
                            bool lockLostLos = !CanReachTargetCleanly(nodes[nodeA].centroid, nodes[nodeA].lockedDetourPoint, navMesh);
                            float extendTriggerDist = MathUtils.Max(8.0f, nodes[nodeA].effectiveRadius * 1.8f + 4.0f);
                            bool lockNeedsRefresh =
                                nodes[nodeA].detourLockSteps <= 0 ||
                                Float2.Dot(toLock, fwd) <= extendTriggerDist ||
                                toLock.LengthSquared() <= extendTriggerDist * extendTriggerDist;
                            if (lockLostLos)
                            {
                                nodes[nodeA].hasLockedDetour = false;
                                nodes[nodeA].detourReplanCooldown = 12;
                            }
                            else if (lockNeedsRefresh)
                            {
                                extendingActiveDetour = true;
                            }
                        }
    
                        bool shouldEvalEncounter =
                            (evalEncounter && !nodes[nodeA].hasLockedDetour) ||
                            (evalEncounter && extendingActiveDetour) ||
                            (nodes[nodeA].hasLockedDetour && (nodes[nodeA].detourLockSteps <= 0 || Float2.Dot(toLock, fwd) <= 1.0f));
    
                        if (shouldEvalEncounter)
                        {
                            int bestOtherSlot = -1;
                            float bestTCpa = 1e20f;
                            float bestDistCpa = 1e20f;
                            float bestCurDist = 1e20f;
                            Float2 bestPredB = new Float2(0.0f, 0.0f);
                            float bestAvoidDist = 0.0f;
    
                            for (int j = 0; j < activeCount; j++)
                            {
                                if (j != i)
                                {
                                    int nodeB = activeGroupIndices[j];
                                    if (nodes[nodeB].isActiveSteeringGroup && nodes[nodeB].hasValidPath)
                                    {
                                        Float2 relPos = nodes[nodeB].centroid - nodes[nodeA].centroid;
                                        float distSqr = relPos.LengthSquared();
                                        float destDiffSqr = (nodes[nodeA].destination - nodes[nodeB].destination).LengthSquared();
                                        float quickMax = nodes[nodeA].effectiveRadius + nodes[nodeB].effectiveRadius + 120.0f;
                                        if (destDiffSqr > 16.0f && distSqr <= quickMax * quickMax)
                                        {
                                            Float2 velB = tempGroupPlannedVel[j];
    
                                            Float2 dirA = SafeNormalize(velA);
                                            Float2 dirB = tempGroupPlannedDir[j];
                                            float dirDot = dirA.x * dirB.x + dirA.y * dirB.y;
    
                                            // Focus on genuinely opposing and steep crossing encounters
                                            if (dirDot < 0.15f)
                                            {
                                                float combinedR = nodes[nodeA].effectiveRadius + nodes[nodeB].effectiveRadius;
                                                float avoidDist = combinedR + 2.0f;
                                                float tHorizon = MathUtils.Clamp(combinedR * 2.2f / speedA + 1.5f, 2.0f, 8.0f);
    
                                                float curDist = MathUtils.Sqrt(distSqr);
                                                float maxCheckDist = avoidDist + (speedA + tempGroupPlannedSpeed[j]) * tHorizon;
    
                                                // Only react to groups ahead of us
                                                if (curDist <= maxCheckDist && Float2.Dot(relPos, fwd) > -nodes[nodeB].effectiveRadius)
                                                {
                                                    Float2 relVel = velB - velA;
                                                    float relSpeedSqr = relVel.LengthSquared();
                                                    float tCpa = -1.0f;
                                                    float distCpa = curDist;
    
                                                    if (curDist < avoidDist * 0.95f && (dirDot < -0.25f || Float2.Dot(relPos, relVel) <= 0.0f))
                                                    {
                                                        tCpa = 0.0f;
                                                        distCpa = curDist;
                                                    }
                                                    else if (relSpeedSqr > 0.04f)
                                                    {
                                                        float t = Float2.Dot(-relPos, relVel) / relSpeedSqr;
                                                        if (t >= 0.0f && t <= tHorizon)
                                                        {
                                                            Float2 cpaDiff = relPos + relVel * t;
                                                            distCpa = cpaDiff.Length();
                                                            if (distCpa < avoidDist)
                                                            {
                                                                tCpa = t;
                                                            }
                                                        }
                                                    }
    
                                                    if (tCpa >= 0.0f)
                                                    {
                                                        bool isBetter = false;
                                                        if (bestOtherSlot == -1)
                                                        {
                                                            isBetter = true;
                                                        }
                                                        else if (tCpa < bestTCpa - 0.08f)
                                                        {
                                                            isBetter = true;
                                                        }
                                                        else if (MathUtils.Abs(tCpa - bestTCpa) <= 0.08f && distCpa < bestDistCpa - 0.25f)
                                                        {
                                                            isBetter = true;
                                                        }
                                                        else if (MathUtils.Abs(tCpa - bestTCpa) <= 0.08f &&
                                                                 MathUtils.Abs(distCpa - bestDistCpa) <= 0.25f &&
                                                                 curDist < bestCurDist)
                                                        {
                                                            isBetter = true;
                                                        }
    
                                                        if (isBetter && CanReachTargetCleanly(
                                                                nodes[nodeA].centroid,
                                                                nodes[nodeB].centroid,
                                                                nodes[nodeA].centroidTriangle,
                                                                nodes[nodeB].centroidTriangle,
                                                                navMesh))
                                                        {
                                                            bestTCpa = tCpa;
                                                            bestDistCpa = distCpa;
                                                            bestCurDist = curDist;
                                                            bestOtherSlot = j;
                                                            bestPredB = nodes[nodeB].centroid + velB * tCpa;
                                                            bestAvoidDist = avoidDist;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
    
                            if (bestOtherSlot == -1)
                            {
                                nodes[nodeA].isYielding = false;
                                nodes[nodeA].yieldSteps = 0;
                                if (nodes[nodeA].hasLockedDetour)
                                {
                                    nodes[nodeA].hasLockedDetour = false;
                                }
                            }
                            else
                            {
                                int nodeB = activeGroupIndices[bestOtherSlot];
                                float minInterleavedDist = (nodes[nodeA].effectiveRadius + nodes[nodeB].effectiveRadius) * 0.45f;
                                bool skipNewDetour =
                                    (!extendingActiveDetour) &&
                                    ((nodes[nodeA].detourReplanCooldown > 12) ||
                                     (nodes[nodeA].detourReplanCooldown > 0 && bestTCpa > 1.5f) ||
                                     (bestCurDist < minInterleavedDist));
    
                                if (!skipNewDetour)
                                {
                                    Float2 rightVec = new Float2(fwd.y, -fwd.x);
                                    Float2 leftVec = new Float2(-fwd.y, fwd.x);
                                    bool hasAfterWp = (wpStart + 1 < wpCount);
                                    Float2 afterStaticWp = hasAfterWp ? nodes[nodeA].staticWaypoints[wpStart + 1] : nextStaticWp;
    
                                    Float2 directVec = nextStaticWp - nodes[nodeA].centroid;
                                    float directDist = MathUtils.Max(1.0f, directVec.Length());
                                    float maxFwdDist = MathUtils.Max(4.0f, directDist - 1.5f);
    
                                    // Collect opposing lateral intervals (predicted positions + claimed detours) and forward column extent
                                    Float2 relPredB = bestPredB - nodes[nodeA].centroid;
                                    float baseFwdB = Float2.Dot(relPredB, fwd);
                                    float baseLatB = Float2.Dot(relPredB, rightVec);
                                    float maxSymReach = MathUtils.Max(36.0f, nodes[nodeA].effectiveRadius * 4.0f + 20.0f);
                                    float minPassableGap = MathUtils.Max(3.5f, nodes[nodeA].effectiveRadius * 1.05f);
                                    float oppFwdMax = baseFwdB + nodes[nodeB].effectiveRadius;
    
                                    Float2 dirBRef = tempGroupPlannedDir[bestOtherSlot];
    
                                    tempOppMin.Clear();
                                    tempOppMax.Clear();
                                    tempOppMin.Add(baseLatB - nodes[nodeB].effectiveRadius);
                                    tempOppMax.Add(baseLatB + nodes[nodeB].effectiveRadius);
                                    if (nodes[nodeB].hasLockedDetour)
                                    {
                                        Float2 relLockB = nodes[nodeB].lockedDetourPoint - nodes[nodeA].centroid;
                                        float fwdLockB = Float2.Dot(relLockB, fwd);
                                        if (fwdLockB > 0.0f && fwdLockB <= directDist + 10.0f)
                                        {
                                            float latLockB = Float2.Dot(relLockB, rightVec);
                                            tempOppMin.Add(latLockB - nodes[nodeB].effectiveRadius);
                                            tempOppMax.Add(latLockB + nodes[nodeB].effectiveRadius);
                                        }
                                    }
    
                                    for (int k = 0; k < activeCount; k++)
                                    {
                                        if (k != i && k != bestOtherSlot)
                                        {
                                            int nodeK = activeGroupIndices[k];
                                            if (nodes[nodeK].isActiveSteeringGroup && nodes[nodeK].hasValidPath)
                                            {
                                                float destDiffKSqr = (nodes[nodeA].destination - nodes[nodeK].destination).LengthSquared();
                                                if (destDiffKSqr > 16.0f)
                                                {
                                                    Float2 velK = tempGroupPlannedVel[k];
                                                    Float2 dirK = tempGroupPlannedDir[k];
                                                    float dirDotWithB = dirK.x * dirBRef.x + dirK.y * dirBRef.y;
                                                    if (dirDotWithB > 0.5f)
                                                    {
                                                        Float2 predK = nodes[nodeK].centroid + velK * bestTCpa;
                                                        float fwdK = Float2.Dot((predK - nodes[nodeA].centroid), fwd);
                                                        float latK = Float2.Dot((predK - nodes[nodeA].centroid), rightVec);
                                                        float maxFwdSep = (nodes[nodeB].effectiveRadius + nodes[nodeK].effectiveRadius) * 2.5f + 16.0f;
                                                        if (MathUtils.Abs(fwdK - baseFwdB) <= maxFwdSep)
                                                        {
                                                            tempOppMin.Add(latK - nodes[nodeK].effectiveRadius);
                                                            tempOppMax.Add(latK + nodes[nodeK].effectiveRadius);
                                                        }
                                                        if (nodes[nodeK].hasLockedDetour)
                                                        {
                                                            Float2 relLockK = nodes[nodeK].lockedDetourPoint - nodes[nodeA].centroid;
                                                            float fwdLockK = Float2.Dot(relLockK, fwd);
                                                            if (fwdLockK > 0.0f && fwdLockK <= directDist + 10.0f)
                                                            {
                                                                float latLockK = Float2.Dot(relLockK, rightVec);
                                                                tempOppMin.Add(latLockK - nodes[nodeK].effectiveRadius);
                                                                tempOppMax.Add(latLockK + nodes[nodeK].effectiveRadius);
                                                            }
                                                        }
                                                        if (fwdK > -nodes[nodeK].effectiveRadius &&
                                                            fwdK <= directDist &&
                                                            MathUtils.Abs(latK - baseLatB) <= nodes[nodeB].effectiveRadius + nodes[nodeK].effectiveRadius + 10.0f)
                                                        {
                                                            oppFwdMax = MathUtils.Max(oppFwdMax, fwdK + nodes[nodeK].effectiveRadius);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
    
                                    // Sort intervals by min_lat ascending (insertion sort, bounded)
                                    int oppCount = tempOppMin.Count;
                                    for (int m = 1; m < oppCount; m++)
                                    {
                                        float keyMin = tempOppMin[m];
                                        float keyMax = tempOppMax[m];
                                        int pos = m;
                                        int shiftIters = 0;
                                        while (pos > 0 && tempOppMin[pos - 1] > keyMin && shiftIters < oppCount + 2)
                                        {
                                            tempOppMin[pos] = tempOppMin[pos - 1];
                                            tempOppMax[pos] = tempOppMax[pos - 1];
                                            pos--;
                                            shiftIters++;
                                        }
                                        if (shiftIters >= oppCount + 2)
                                        {
                                            Debug.Log("HierarchicalGroupCrowdSolver::UpdateGroupPathsAndEncounters exceeded max interval sort shifts.");
                                        }
                                        tempOppMin[pos] = keyMin;
                                        tempOppMax[pos] = keyMax;
                                    }
    
                                    // Merge overlapping / too-narrow intervals into disjoint opposing blocks
                                    tempBlockMin.Clear();
                                    tempBlockMax.Clear();
                                    for (int m = 0; m < oppCount; m++)
                                    {
                                        float clampedMin = MathUtils.Max(-maxSymReach, tempOppMin[m]);
                                        float clampedMax = MathUtils.Min(maxSymReach, tempOppMax[m]);
                                        if (clampedMax >= -maxSymReach && clampedMin <= maxSymReach && clampedMin <= clampedMax)
                                        {
                                            int bCount = tempBlockMin.Count;
                                            if (bCount == 0)
                                            {
                                                tempBlockMin.Add(clampedMin);
                                                tempBlockMax.Add(clampedMax);
                                            }
                                            else if (clampedMin <= tempBlockMax[bCount - 1] + minPassableGap)
                                            {
                                                if (clampedMax > tempBlockMax[bCount - 1])
                                                {
                                                    tempBlockMax[bCount - 1] = clampedMax;
                                                }
                                            }
                                            else
                                            {
                                                tempBlockMin.Add(clampedMin);
                                                tempBlockMax.Add(clampedMax);
                                            }
                                        }
                                    }
    
                                    int blocksCount = tempBlockMin.Count;
                                    float overallMinLat = (blocksCount > 0) ? tempBlockMin[0] : MathUtils.Max(-maxSymReach, baseLatB - nodes[nodeB].effectiveRadius);
                                    float overallMaxLat = (blocksCount > 0) ? tempBlockMax[blocksCount - 1] : MathUtils.Min(maxSymReach, baseLatB + nodes[nodeB].effectiveRadius);
    
                                    float minOffset = nodes[nodeA].effectiveRadius + 3.0f;
                                    float rightOffset = MathUtils.Max(minOffset, overallMaxLat + nodes[nodeA].effectiveRadius + 2.5f);
                                    float leftOffset = MathUtils.Max(minOffset, (-overallMinLat) + nodes[nodeA].effectiveRadius + 2.5f);
    
                                    // Shallow approach angle past the opposing column instead of sharp front-bumper spikes
                                    float approxLatOffset = MathUtils.Min(rightOffset, leftOffset);
                                    float minShallowFwd = MathUtils.Min(maxFwdDist, MathUtils.Max(10.0f, approxLatOffset * 1.45f));
                                    float desiredFwd = MathUtils.Max(
                                        baseFwdB + nodes[nodeB].effectiveRadius * 0.5f,
                                        MathUtils.Min(oppFwdMax, baseFwdB + 32.0f));
                                    float predFwdDist = MathUtils.Clamp(MathUtils.Max(desiredFwd, minShallowFwd), 4.0f, maxFwdDist);
    
                                    Float2 encounterCenter = nodes[nodeA].centroid + fwd * predFwdDist;
                                    float maxBypassLen = 2.15f * (directDist + bestAvoidDist * 0.6f);
                                    float sameSideBias = nodes[nodeA].hasLockedDetour ? 0.62f : 0.78f;
    
                                    // Symmetric CPA separation preference relative to full opposing front & deterministic pair tie-breaker
                                    float cpaLat = -0.5f * (overallMinLat + overallMaxLat);
                                    int idA = nodes[nodeA].persistentId;
                                    int idB = nodes[nodeB].persistentId;
                                    int loId = MathUtils.Min(idA, idB);
                                    int hiId = MathUtils.Max(idA, idB);
                                    int pairTieSide = (((loId * 31 + hiId) & 1) == 0) ? 1 : -1;
    
                                    // Build up to 6 candidate lanes: outer right, outer left, and up to 4 interior gaps closest to 0
                                    Float2[] candPts = new Float2[6];
                                    int[] candSides = new int[6];
                                    bool[] candIsGap = new bool[6];
                                    float[] candScores = new float[6];
                                    int candCount = 0;
    
                                    Float2 rightCand = new Float2(0.0f, 0.0f);
                                    if (TryFindDetourCandidate(
                                            nodes[nodeA].centroid,
                                            encounterCenter,
                                            rightVec,
                                            rightOffset,
                                            nextStaticWp,
                                            hasAfterWp,
                                            afterStaticWp,
                                            navMesh,
                                            out rightCand))
                                    {
                                        float len = (rightCand - nodes[nodeA].centroid).Length() + (nextStaticWp - rightCand).Length();
                                        if (len <= maxBypassLen)
                                        {
                                            candPts[candCount] = rightCand;
                                            candSides[candCount] = 1;
                                            candIsGap[candCount] = false;
                                            candScores[candCount] = len;
                                            candCount++;
                                        }
                                    }
    
                                    Float2 leftCand = new Float2(0.0f, 0.0f);
                                    if (TryFindDetourCandidate(
                                            nodes[nodeA].centroid,
                                            encounterCenter,
                                            leftVec,
                                            leftOffset,
                                            nextStaticWp,
                                            hasAfterWp,
                                            afterStaticWp,
                                            navMesh,
                                            out leftCand))
                                    {
                                        float len = (leftCand - nodes[nodeA].centroid).Length() + (nextStaticWp - leftCand).Length();
                                        if (len <= maxBypassLen)
                                        {
                                            candPts[candCount] = leftCand;
                                            candSides[candCount] = -1;
                                            candIsGap[candCount] = false;
                                            candScores[candCount] = len;
                                            candCount++;
                                        }
                                    }
    
                                    int gapsCount = blocksCount - 1;
                                    if (gapsCount > 0)
                                    {
                                        tempGapCenters.Clear();
                                        if (tempGapCenters.Capacity < gapsCount) { tempGapCenters.Capacity = gapsCount; }
                                        for (int g = 0; g < gapsCount; g++)
                                        {
                                            tempGapCenters.Add(0.5f * (tempBlockMax[g] + tempBlockMin[g + 1]));
                                        }
                                        for (int g = 1; g < gapsCount; g++)
                                        {
                                            float keyG = tempGapCenters[g];
                                            float keyAbs = MathUtils.Abs(keyG);
                                            int pos = g;
                                            int shiftIters = 0;
                                            while (pos > 0 && MathUtils.Abs(tempGapCenters[pos - 1]) > keyAbs && shiftIters < gapsCount + 2)
                                            {
                                                tempGapCenters[pos] = tempGapCenters[pos - 1];
                                                pos--;
                                                shiftIters++;
                                            }
                                            if (shiftIters >= gapsCount + 2)
                                            {
                                                Debug.Log("HierarchicalGroupCrowdSolver::UpdateGroupPathsAndEncounters exceeded max gap sort shifts.");
                                            }
                                            tempGapCenters[pos] = keyG;
                                        }
                                        int pickGaps = MathUtils.Min(4, gapsCount);
                                        for (int g = 0; g < pickGaps; g++)
                                        {
                                            if (candCount < 6)
                                            {
                                                float gc = tempGapCenters[g];
                                                Float2 gapPt = encounterCenter + rightVec * gc;
                                                if (ValidateDetourWaypoint(
                                                        nodes[nodeA].centroid,
                                                        gapPt,
                                                        nextStaticWp,
                                                        hasAfterWp,
                                                        afterStaticWp,
                                                        navMesh))
                                                {
                                                    float len = (gapPt - nodes[nodeA].centroid).Length() + (nextStaticWp - gapPt).Length();
                                                    if (len <= maxBypassLen)
                                                    {
                                                        int gSide = 0;
                                                        if (MathUtils.Abs(gc) >= 2.0f)
                                                        {
                                                            gSide = (gc > 0.0f) ? 1 : -1;
                                                        }
                                                        candPts[candCount] = gapPt;
                                                        candSides[candCount] = gSide;
                                                        candIsGap[candCount] = true;
                                                        candScores[candCount] = len;
                                                        candCount++;
                                                    }
                                                }
                                            }
                                        }
                                    }
    
                                    // Score every valid candidate by opposing-collision clearance + commitment hysteresis + symmetric tie
                                    Float2 dirAPlan = SafeNormalize(velA);
                                    for (int c = 0; c < candCount; c++)
                                    {
                                        float penalty = 0.0f;
                                        for (int k = 0; k < activeCount; k++)
                                        {
                                            if (k != i)
                                            {
                                                int nodeK = activeGroupIndices[k];
                                                if (nodes[nodeK].isActiveSteeringGroup && nodes[nodeK].hasValidPath)
                                                {
                                                    float destDiffKSqr = (nodes[nodeA].destination - nodes[nodeK].destination).LengthSquared();
                                                    if (destDiffKSqr > 16.0f)
                                                    {
                                                        Float2 velK = tempGroupPlannedVel[k];
                                                        Float2 dirK = tempGroupPlannedDir[k];
                                                        float dirDotAk = dirK.x * dirAPlan.x + dirK.y * dirAPlan.y;
                                                        if (dirDotAk < 0.15f)
                                                        {
                                                            Float2 oppPred = nodes[nodeK].centroid + velK * bestTCpa;
                                                            float safeR = nodes[nodeA].effectiveRadius + nodes[nodeK].effectiveRadius + 1.5f;
                                                            float dPred = (candPts[c] - oppPred).Length();
                                                            float minD = dPred;
                                                            if (nodes[nodeK].hasLockedDetour)
                                                            {
                                                                float dLock = (candPts[c] - nodes[nodeK].lockedDetourPoint).Length();
                                                                if (dLock < minD)
                                                                {
                                                                    minD = dLock;
                                                                }
                                                            }
                                                            if (minD < safeR)
                                                            {
                                                                penalty += (safeR - minD) * 3.5f;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
    
                                        candScores[c] += penalty;
                                        if (candIsGap[c] && penalty <= 2.0f)
                                        {
                                            candScores[c] *= 0.94f;
                                        }
                                        if (nodes[nodeA].detourLockSteps > 0 &&
                                            candSides[c] != 0 &&
                                            candSides[c] == nodes[nodeA].detourSide)
                                        {
                                            candScores[c] *= sameSideBias;
                                        }
                                        if (!candIsGap[c])
                                        {
                                            if ((candSides[c] == 1 && cpaLat > 0.25f) ||
                                                (candSides[c] == -1 && cpaLat < -0.25f))
                                            {
                                                candScores[c] *= 0.92f;
                                            }
                                        }
                                    }
    
                                    if (candCount > 0)
                                    {
                                        nodes[nodeA].isYielding = false;
                                        nodes[nodeA].yieldSteps = 0;
    
                                        int bestIdx = 0;
                                        float bestScore = candScores[0];
                                        for (int c = 1; c < candCount; c++)
                                        {
                                            if (candScores[c] < bestScore)
                                            {
                                                bestScore = candScores[c];
                                                bestIdx = c;
                                            }
                                        }
    
                                        if (candSides[bestIdx] == -pairTieSide)
                                        {
                                            for (int c = 0; c < candCount; c++)
                                            {
                                                if (candSides[c] == pairTieSide && candScores[c] <= bestScore * 1.01f)
                                                {
                                                    bestIdx = c;
                                                    bestScore = candScores[c];
                                                    break;
                                                }
                                            }
                                        }
    
                                        int chosenSide = candSides[bestIdx];
                                        Float2 chosenCand = candPts[bestIdx];
    
                                        if (chosenSide == 0 && !nodes[nodeA].hasLockedDetour)
                                        {
                                            // Clear straight-ahead center gap: no sideways detour needed
                                            nodes[nodeA].isYielding = false;
                                            nodes[nodeA].yieldSteps = 0;
                                        }
                                        else
                                        {
                                            if (nodes[nodeA].hasLockedDetour && chosenSide == nodes[nodeA].detourSide)
                                            {
                                                Float2 smoothedLock = nodes[nodeA].lockedDetourPoint * 0.65f + chosenCand * 0.35f;
                                                if (ValidateDetourWaypoint(
                                                        nodes[nodeA].centroid,
                                                        smoothedLock,
                                                        nextStaticWp,
                                                        hasAfterWp,
                                                        afterStaticWp,
                                                        navMesh))
                                                {
                                                    chosenCand = smoothedLock;
                                                }
                                                nodes[nodeA].detourLockSteps = detourLockDurationSteps;
                                            }
                                            else if (nodes[nodeA].detourSide != chosenSide || nodes[nodeA].detourLockSteps <= 0)
                                            {
                                                nodes[nodeA].detourSide = chosenSide;
                                                nodes[nodeA].detourLockSteps = detourLockDurationSteps;
                                            }
                                            if (nodes[nodeA].detourBlend <= 0.001f)
                                            {
                                                nodes[nodeA].activeDetourPoint = ProjectPointOnSegmentClamped(
                                                    nodes[nodeA].centroid,
                                                    nextStaticWp,
                                                    chosenCand,
                                                    0.15f,
                                                    0.90f);
                                            }
                                            nodes[nodeA].hasLockedDetour = true;
                                            nodes[nodeA].lockedDetourPoint = chosenCand;
                                        }
                                    }
                                    else
                                    {
                                        if (extendingActiveDetour)
                                        {
                                            nodes[nodeA].hasLockedDetour = false;
                                        }
                                        // Tight corridor (no valid bypass): symmetric yielding toward clearer wall
                                        bool otherIsYielding = nodes[nodeB].isYielding;
                                        bool shouldYield = false;
                                        float curOtherDistSqr = (nodes[nodeB].centroid - nodes[nodeA].centroid).LengthSquared();
                                        float yieldTriggerDist = nodes[nodeA].effectiveRadius + nodes[nodeB].effectiveRadius + 10.0f;
    
                                        if (!otherIsYielding &&
                                            bestTCpa <= 2.5f &&
                                            curOtherDistSqr <= yieldTriggerDist * yieldTriggerDist &&
                                            nodes[nodeA].yieldSteps < maxYieldSteps &&
                                            nodes[nodeA].yieldCooldownSteps == 0)
                                        {
                                            if (tempRemainingLengths[i] < 0.0f)
                                            {
                                                tempRemainingLengths[i] = ComputeRemainingPathLength(
                                                    nodes[nodeA].centroid,
                                                    nodes[nodeA].staticWaypoints,
                                                    nodes[nodeA].currentStaticWaypoint);
                                            }
                                            if (tempRemainingLengths[bestOtherSlot] < 0.0f)
                                            {
                                                tempRemainingLengths[bestOtherSlot] = ComputeRemainingPathLength(
                                                    nodes[nodeB].centroid,
                                                    nodes[nodeB].staticWaypoints,
                                                    nodes[nodeB].currentStaticWaypoint);
                                            }
                                            float remA = tempRemainingLengths[i];
                                            float remB = tempRemainingLengths[bestOtherSlot];
                                            float diff = MathUtils.Abs(remA - remB);
                                            float scaleRef = MathUtils.Max(1.0f, MathUtils.Max(remA, remB));
    
                                            if (diff > 0.05f * scaleRef)
                                            {
                                                shouldYield = (remA > remB);
                                            }
                                            else if (nodes[nodeA].agentCount != nodes[nodeB].agentCount)
                                            {
                                                shouldYield = (nodes[nodeA].agentCount < nodes[nodeB].agentCount);
                                            }
                                            else
                                            {
                                                shouldYield = (nodes[nodeA].persistentId > nodes[nodeB].persistentId);
                                            }
                                        }
    
                                        if (shouldYield)
                                        {
                                            float probeDist = nodes[nodeA].effectiveRadius + 6.0f;
                                            float rightClear = ProbeCorridorClearance(nodes[nodeA].centroid, rightVec, probeDist, navMesh);
                                            float leftClear = ProbeCorridorClearance(nodes[nodeA].centroid, leftVec, probeDist, navMesh);
                                            Float2 yieldDir = rightVec;
                                            float bestClear = rightClear;
                                            if (MathUtils.Abs(rightClear - leftClear) <= 0.5f)
                                            {
                                                if (cpaLat > 0.25f)
                                                {
                                                    yieldDir = rightVec;
                                                    bestClear = rightClear;
                                                }
                                                else if (cpaLat < -0.25f)
                                                {
                                                    yieldDir = leftVec;
                                                    bestClear = leftClear;
                                                }
                                                else if (pairTieSide < 0)
                                                {
                                                    yieldDir = leftVec;
                                                    bestClear = leftClear;
                                                }
                                            }
                                            else if (leftClear > rightClear)
                                            {
                                                yieldDir = leftVec;
                                                bestClear = leftClear;
                                            }
    
                                            float pullOffset = MathUtils.Clamp(bestClear - 1.2f, 0.0f, nodes[nodeA].effectiveRadius * 0.9f);
                                            Float2 holdTarget = nodes[nodeA].centroid + yieldDir * pullOffset;
                                            if (navMesh.FindWalkableTriangleForPoint(holdTarget) == -1)
                                            {
                                                holdTarget = nodes[nodeA].centroid;
                                            }
                                            nodes[nodeA].isYielding = true;
                                            nodes[nodeA].yieldSteps++;
                                            nodes[nodeA].yieldHoldTarget = holdTarget;
                                            nodes[nodeA].yieldRightDir = yieldDir;
                                            nodes[nodeA].yieldPullOffset = pullOffset;
                                        }
                                        else
                                        {
                                            nodes[nodeA].isYielding = false;
                                            if (nodes[nodeA].yieldSteps >= maxYieldSteps)
                                            {
                                                nodes[nodeA].yieldSteps = 0;
                                                nodes[nodeA].yieldCooldownSteps = 120;
                                            }
                                        }
                                    }
                                }
                            }
                        }
    
                        // Smooth per-step detour blending & active_waypoints assembly
                        Float2 refDetour = nodes[nodeA].hasLockedDetour
                            ? nodes[nodeA].lockedDetourPoint
                            : nodes[nodeA].activeDetourPoint;
                        Float2 baseProj = ProjectPointOnSegmentClamped(
                            nodes[nodeA].centroid,
                            nextStaticWp,
                            refDetour,
                            0.15f,
                            0.90f);
    
                        if (nodes[nodeA].hasLockedDetour)
                        {
                            nodes[nodeA].isYielding = false;
                            nodes[nodeA].yieldSteps = 0;
                            if (nodes[nodeA].detourBlend <= 0.001f)
                            {
                                nodes[nodeA].activeDetourPoint = baseProj;
                            }
                            nodes[nodeA].detourBlend = MathUtils.Min(1.0f, nodes[nodeA].detourBlend + 0.05f);
                            Float2 stepVec = (nodes[nodeA].lockedDetourPoint - nodes[nodeA].activeDetourPoint) * 0.08f;
                            float stepLenSqr = stepVec.LengthSquared();
                            if (stepLenSqr > 0.5625f)
                            {
                                stepVec = stepVec * (0.75f / MathUtils.Sqrt(stepLenSqr));
                            }
                            Float2 blended = nodes[nodeA].activeDetourPoint + stepVec;
                            Float2 halfBlended = nodes[nodeA].activeDetourPoint + stepVec * 0.5f;
                            if (CanReachTargetCleanly(nodes[nodeA].centroid, blended, navMesh))
                            {
                                nodes[nodeA].activeDetourPoint = blended;
                            }
                            else if (CanReachTargetCleanly(nodes[nodeA].centroid, halfBlended, navMesh))
                            {
                                nodes[nodeA].activeDetourPoint = halfBlended;
                            }
                            else if (!CanReachTargetCleanly(nodes[nodeA].centroid, nodes[nodeA].activeDetourPoint, navMesh))
                            {
                                nodes[nodeA].hasLockedDetour = false;
                                nodes[nodeA].detourBlend = 0.0f;
                                nodes[nodeA].detourReplanCooldown = 18;
                            }
                        }
                        else if (nodes[nodeA].detourBlend > 0.01f)
                        {
                            nodes[nodeA].detourBlend = MathUtils.Max(0.0f, nodes[nodeA].detourBlend - 0.035f);
                            Float2 fadeVec = (baseProj - nodes[nodeA].activeDetourPoint) * 0.09f;
                            float fadeLenSqr = fadeVec.LengthSquared();
                            if (fadeLenSqr > 0.4225f)
                            {
                                fadeVec = fadeVec * (0.65f / MathUtils.Sqrt(fadeLenSqr));
                            }
                            Float2 blended = nodes[nodeA].activeDetourPoint + fadeVec;
                            if (nodes[nodeA].detourBlend <= 0.05f ||
                                (blended - baseProj).LengthSquared() <= 0.4225f ||
                                !CanReachTargetCleanly(nodes[nodeA].centroid, blended, navMesh))
                            {
                                nodes[nodeA].detourBlend = 0.0f;
                            }
                            else
                            {
                                nodes[nodeA].activeDetourPoint = blended;
                            }
                        }
    
                        bool hasDetourBlend = (nodes[nodeA].detourBlend > 0.01f);
                        bool needRebuildActiveWps =
                            nodes[nodeA].activeWaypoints.Count == 0 ||
                            wpStart != nodes[nodeA].lastStringPullWpStart ||
                            hasDetourBlend != nodes[nodeA].lastStringPullHadDetour ||
                            (hasDetourBlend &&
                             (nodes[nodeA].activeDetourPoint - nodes[nodeA].lastStringPullDetour).LengthSquared() > 0.0025f);
    
                        if (needRebuildActiveWps)
                        {
                            if (hasDetourBlend)
                            {
                                tempTailWaypoints.Clear();
                                if (tempTailWaypoints.Capacity < wpCount - wpStart) { tempTailWaypoints.Capacity = wpCount - wpStart; }
                                for (int w = wpStart; w < wpCount; w++)
                                {
                                    tempTailWaypoints.Add(nodes[nodeA].staticWaypoints[w]);
                                }
                                StringPullWaypoints(nodes[nodeA].activeDetourPoint, tempTailWaypoints, navMesh);
    
                                nodes[nodeA].activeWaypoints.Clear();
                                nodes[nodeA].activeWaypoints.Add(nodes[nodeA].activeDetourPoint);
                                int tailCount = tempTailWaypoints.Count;
                                for (int w = 0; w < tailCount; w++)
                                {
                                    nodes[nodeA].activeWaypoints.Add(tempTailWaypoints[w]);
                                }
                                nodes[nodeA].currentActiveWaypoint = 0;
                            }
                            else
                            {
                                nodes[nodeA].activeWaypoints.Clear();
                                for (int w = wpStart; w < wpCount; w++)
                                {
                                    nodes[nodeA].activeWaypoints.Add(nodes[nodeA].staticWaypoints[w]);
                                }
                                nodes[nodeA].currentActiveWaypoint = 0;
                            }
                            nodes[nodeA].lastStringPullDetour = nodes[nodeA].activeDetourPoint;
                            nodes[nodeA].lastStringPullWpStart = wpStart;
                            nodes[nodeA].lastStringPullHadDetour = hasDetourBlend;
                            nodes[nodeA].activeWpTriangle = -1;
                            nodes[nodeA].activeNextWpTriangle = -1;
                        }
    
                        if (nodes[nodeA].activeWpTriangle == -1 && nodes[nodeA].activeWaypoints.Count > 0)
                        {
                            nodes[nodeA].activeWpTriangle = navMesh.FindWalkableTriangleForPoint(nodes[nodeA].activeWaypoints[0]);
                            nodes[nodeA].activeNextWpTriangle = (nodes[nodeA].activeWaypoints.Count > 1)
                                ? navMesh.FindWalkableTriangleForPoint(nodes[nodeA].activeWaypoints[1])
                                : -1;
                        }
                    }
    
                    // Refresh cached planned velocity so later groups in this step see updated detours immediately
                    Float2 updatedVel = GetPlannedGroupVelocity(nodes[nodeA]);
                    float updatedSpeedSqr = updatedVel.LengthSquared();
                    tempGroupPlannedVel[i] = updatedVel;
                    if (updatedSpeedSqr > 1e-8f)
                    {
                        float updatedSpeed = MathUtils.Sqrt(updatedSpeedSqr);
                        tempGroupPlannedSpeed[i] = updatedSpeed;
                        tempGroupPlannedDir[i] = updatedVel * (1.0f / updatedSpeed);
                    }
                    else
                    {
                        tempGroupPlannedSpeed[i] = 0.0f;
                        tempGroupPlannedDir[i] = new Float2(0.0f, 0.0f);
                    }
                }
            }
        }
    
        public void PrepareGroups(
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            Pathfinding pathfinding,
            NavMesh navMesh)
        {
            currentStep++;
            if (currentStep > 1000000000)
            {
                currentStep = 0;
                lastRebuildStep = -1000;
                int indCount = agentIndividualUntilStep.Count;
                for (int i = 0; i < indCount; i++)
                {
                    agentIndividualUntilStep[i] = 0;
                }
            }
    
            bool navMeshChanged = (!hasSyncedNavMesh || navMesh.hierarchicalGroupsNeedsSync);
            if (navMeshChanged)
            {
                hasSyncedNavMesh = true;
                navMesh.hierarchicalGroupsNeedsSync = false;
            }
    
            int agentsCount = agents.Count;
            bool agentCountShrunk = (agentsCount < lastAgentsCount);
            bool agentCountGrew = (agentsCount > lastAgentsCount);
            bool intervalDue = (currentStep - lastRebuildStep >= rebuildIntervalSteps);
    
            if (navMeshChanged || agentsReindexed || agentCountShrunk || intervalDue || lastAgentsCount == 0)
            {
                RebuildHierarchy(agents, agentPositions, agentTypes, navMesh, navMeshChanged);
                agentsReindexed = false;
                lastAgentsCount = agentsCount;
            }
            else
            {
                if (agentCountGrew)
                {
                    int oldSize = agentToActiveGroup.Count;
                    agentToActiveGroup.Resize(agentsCount);
                    agentCachedSteerTarget.Resize(agentsCount);
                    agentCachedSteerGroup.Resize(agentsCount);
                    agentCachedSteerWp.Resize(agentsCount);
                    agentCachedSteerStep.Resize(agentsCount);
                    agentCachedLosBlockedCount.Resize(agentsCount);
                    agentCachedSteerMode.Resize(agentsCount);
                    agentIndividualUntilStep.Resize(agentsCount);
                    int agentTypesCount = agentTypes.Count;
                    for (int i = oldSize; i < agentsCount; i++)
                    {
                        agentToActiveGroup[i] = -1;
                        agentCachedSteerGroup[i] = -1;
                        agentCachedSteerWp[i] = -1;
                        agentCachedSteerStep[i] = -1000;
                        agentCachedLosBlockedCount[i] = 0;
                        agentCachedSteerMode[i] = 0;
                        agentIndividualUntilStep[i] = 0;
                        int typeIdx = agents[i].agentTypeIndex;
                        bool isStatic = (typeIdx < 0 || typeIdx >= agentTypesCount || agentTypes[typeIdx].isStatic);
                        if (!isStatic && (agents[i].followingPath || agents[i].destinationUpdateNeeded))
                        {
                            ungroupedMovingIndices.Add(i);
                        }
                    }
                    lastAgentsCount = agentsCount;
                }
                UpdateActiveGroupsLive(agents, agentPositions, agentTypes, navMesh);
            }
    
            UpdateGroupPathsAndEncounters(agents, agentTypes, pathfinding, navMesh, navMeshChanged);
        }
    
        public bool CalculateGroupPathVelocity(
            int agentIndex,
            Float2 position,
            Agent agent,
            NavMesh navMesh)
        {
            if (!agent.followingPath && !agent.destinationUpdateNeeded)
            {
                return false;
            }
            if (agentIndex < 0 || agentIndex >= (int)agentToActiveGroup.Count)
            {
                return false;
            }
            int nodeIdx = agentToActiveGroup[agentIndex];
            if (nodeIdx < 0 || nodeIdx >= (int)nodes.Count || !nodes[nodeIdx].isActiveSteeringGroup)
            {
                return false;
            }
    
            float stopDistanceSqr = MathUtils.InterpolateClamped(agent.density, 0.0f, 1.0f, 0.04f, 1.8f);
            Float2 effectiveGoal = nodes[nodeIdx].destinationSnapped
                ? nodes[nodeIdx].resolvedDestination
                : agent.destination;
            Float2 toOwnDest = effectiveGoal - position;
            float distToDestSqr = toOwnDest.LengthSquared();
            if (distToDestSqr <= stopDistanceSqr)
            {
                float ownDestDistSqr = (agent.destination - position).LengthSquared();
                bool destUnreachable = navMesh.IsDestinationUnreachableOrUnwalkable(position, agent.destination);
                bool reachedOwnDest =
                    (ownDestDistSqr <= stopDistanceSqr) &&
                    (ownDestDistSqr <= 0.01f ||
                     destUnreachable ||
                     CanReachTargetCleanly(position, agent.destination, agent.currentTriangle, -1, navMesh));
                bool reachedSnappedUnwalkable =
                    (!reachedOwnDest) &&
                    nodes[nodeIdx].destinationSnapped &&
                    destUnreachable &&
                    (distToDestSqr <= 0.01f ||
                     CanReachTargetCleanly(position, effectiveGoal, agent.currentTriangle, -1, navMesh));
    
                if (reachedOwnDest || reachedSnappedUnwalkable)
                {
                    if (agent.waypoints.Count == 0)
                    {
                        agent.waypoints.Add(effectiveGoal);
                    }
                    agent.followingPath = false;
                    agent.destinationUpdateNeeded = false;
                    agent.searchPathLater = false;
                    agent.pathMovementFailuresCount = 0;
                    agent.currentWaypointIndex = agent.waypoints.Count;
                    agent.pathVelocity = new Float2(0.0f, 0.0f);
                    agentToActiveGroup[agentIndex] = -1;
                    return true;
                }
    
                agentToActiveGroup[agentIndex] = -1;
                ungroupedMovingIndices.Add(agentIndex);
                if (agentIndex < (int)agentIndividualUntilStep.Count)
                {
                    agentIndividualUntilStep[agentIndex] = currentStep + 90;
                }
                agent.destinationUpdateNeeded = true;
                agent.followingPath = true;
                agent.searchPathLater = false;
                agent.waypoints.Clear();
                agent.currentWaypointIndex = 0;
                agent.pathVelocity = SafeNormalize(agent.destination - position);
                return true;
            }
    
            // Pending first path: keep agent alive without letting FollowPath clear followingPath
            if (!nodes[nodeIdx].hasValidPath)
            {
                if (nodes[nodeIdx].pathFailed)
                {
                    if (agent.followingPath &&
                        !agent.searchPathLater &&
                        (agent.waypoints.Count == 0 ||
                         agent.currentWaypointIndex < 0 ||
                         agent.currentWaypointIndex >= (int)agent.waypoints.Count))
                    {
                        agent.destinationUpdateNeeded = true;
                    }
                    return false;
                }
                agent.followingPath = true;
                if (agent.pathVelocity.LengthSquared() <= 0.04f)
                {
                    agent.pathVelocity = SafeNormalize(toOwnDest) * 0.5f;
                }
                return true;
            }
    
            int wpCount = nodes[nodeIdx].activeWaypoints.Count;
            int wpIdx = nodes[nodeIdx].currentActiveWaypoint;
            if (wpCount == 0 || wpIdx < 0 || wpIdx >= wpCount)
            {
                if (agent.followingPath &&
                    !agent.searchPathLater &&
                    (agent.waypoints.Count == 0 ||
                     agent.currentWaypointIndex < 0 ||
                     agent.currentWaypointIndex >= (int)agent.waypoints.Count))
                {
                    agent.destinationUpdateNeeded = true;
                }
                return false;
            }
    
            Float2 baseWp = nodes[nodeIdx].activeWaypoints[wpIdx];
            bool isDetourWp = (wpIdx == 0 && (nodes[nodeIdx].hasLockedDetour || nodes[nodeIdx].detourBlend > 0.01f));
            bool hasDetourActive = (nodes[nodeIdx].hasLockedDetour || nodes[nodeIdx].detourBlend > 0.01f);
    
            // Immediate close direct approach (O(1), no raycast)
            if (distToDestSqr <= 9.0f)
            {
                if ((int)agent.waypoints.Count != 1)
                {
                    agent.waypoints.Resize(1);
                }
                agent.waypoints[0] = effectiveGoal;
                agent.currentWaypointIndex = 0;
                agent.pathVelocity = SafeNormalize(toOwnDest);
                return true;
            }
    
            // Tight-corridor yielding: hug right wall lane with gentle forward creep (never full stop)
            if (nodes[nodeIdx].isYielding)
            {
                Float2 fwdDir = SafeNormalize(baseWp - position);
                Float2 rightDir = nodes[nodeIdx].yieldRightDir;
                float lat = Float2.Dot((position - nodes[nodeIdx].centroid), rightDir);
                Float2 desiredYieldDir = fwdDir * 0.55f;
                if (lat < nodes[nodeIdx].yieldPullOffset - 0.5f)
                {
                    desiredYieldDir = SafeNormalize(fwdDir * 0.35f + rightDir * 0.85f) * 0.65f;
                }
                agent.pathVelocity = SmoothPathDirection(agent.pathVelocity, desiredYieldDir, agent.wallContactSteps);
                if (agent.waypoints.Count > 0)
                {
                    agent.waypoints.Clear();
                }
                agent.currentWaypointIndex = 0;
                return true;
            }
    
            int persistentId = nodes[nodeIdx].persistentId;
            int maxSteerCacheSteps = hasDetourActive ? 6 : 14;
            int wpCacheKey =
                nodes[nodeIdx].currentStaticWaypoint * 256 +
                wpCount * 16 +
                wpIdx +
                (hasDetourActive ? 65536 : 0);
            int cacheSize = agentCachedSteerGroup.Count;
            bool cacheMatches = false;
            bool samePhaseRefresh = false;
            if (agentIndex < cacheSize)
            {
                int cachedG = agentCachedSteerGroup[agentIndex];
                bool groupMatches =
                    (cachedG == persistentId) ||
                    (!hasDetourActive &&
                     nodes[nodeIdx].inheritedFromPersistentId != -1 &&
                     cachedG == nodes[nodeIdx].inheritedFromPersistentId);
                if (groupMatches && agentCachedSteerWp[agentIndex] == wpCacheKey)
                {
                    samePhaseRefresh = true;
                    if (agent.wallContactSteps < 2 &&
                        (currentStep - agentCachedSteerStep[agentIndex]) < maxSteerCacheSteps)
                    {
                        cacheMatches = true;
                    }
                }
            }
    
            bool onFinalSharedLeg =
                (wpIdx == wpCount - 1) &&
                (nodes[nodeIdx].destinationSnapped || (agent.destination - baseWp).LengthSquared() <= 0.25f) &&
                (distToDestSqr <= 25.0f * 25.0f);
    
            // Reuse cached per-agent steering target before running any visibility raycasts
            if (cacheMatches)
            {
                byte mode = agentCachedSteerMode[agentIndex];
                Float2 cachedTarget = agentCachedSteerTarget[agentIndex];
                if (mode == 1)
                {
                    bool goalMatches = ((cachedTarget - effectiveGoal).LengthSquared() <= 0.01f);
                    if (!nodes[nodeIdx].destinationSnapped)
                    {
                        goalMatches = ((cachedTarget - agent.destination).LengthSquared() <= 0.01f);
                    }
                    if (goalMatches)
                    {
                        if ((int)agent.waypoints.Count != 1)
                        {
                            agent.waypoints.Resize(1);
                        }
                        agent.waypoints[0] = cachedTarget;
                        agent.currentWaypointIndex = 0;
                        agent.pathVelocity = SafeNormalize(cachedTarget - position);
                        return true;
                    }
                }
                else
                {
                    float distToBaseSqr = (baseWp - position).LengthSquared();
                    bool closeToDetourWp = isDetourWp && distToBaseSqr <= 4.0f;
                    bool closeToCornerWp = (mode == 0) && (wpIdx + 1 < wpCount) && distToBaseSqr <= 1.44f;
                    Float2 toCached = cachedTarget - position;
                    if (!closeToDetourWp && !closeToCornerWp && toCached.LengthSquared() > 2.25f)
                    {
                        if (onFinalSharedLeg)
                        {
                            if ((int)agent.waypoints.Count != 1)
                            {
                                agent.waypoints.Resize(1);
                            }
                            agent.waypoints[0] = effectiveGoal;
                        }
                        else
                        {
                            if (agent.waypoints.Count > 0)
                            {
                                agent.waypoints.Clear();
                            }
                        }
                        agent.currentWaypointIndex = 0;
                        agent.pathVelocity = SmoothPathDirection(agent.pathVelocity, SafeNormalize(toCached), agent.wallContactSteps);
                        return true;
                    }
                }
            }
    
            int baseWpTri = -1;
            int nextWpTri = -1;
            if (wpIdx == 0)
            {
                baseWpTri = nodes[nodeIdx].activeWpTriangle;
                nextWpTri = nodes[nodeIdx].activeNextWpTriangle;
            }
            else if (wpIdx == 1)
            {
                baseWpTri = nodes[nodeIdx].activeNextWpTriangle;
            }
    
            bool usedCornerLookahead = false;
            // Per-agent corner lookahead so front agents smoothly turn corners without waiting for centroid
            if (wpIdx + 1 < wpCount)
            {
                Float2 nextWp = nodes[nodeIdx].activeWaypoints[wpIdx + 1];
                float distToBaseSqr = (baseWp - position).LengthSquared();
                if (isDetourWp)
                {
                    Float2 segAfter = nextWp - baseWp;
                    float passed = Float2.Dot((position - baseWp), segAfter);
                    if (distToBaseSqr <= 4.0f ||
                        (passed > 0.0f && CanReachTargetCleanly(position, nextWp, agent.currentTriangle, nextWpTri, navMesh)))
                    {
                        wpIdx++;
                        baseWp = nextWp;
                        baseWpTri = nextWpTri;
                        usedCornerLookahead = true;
                    }
                }
                else if (distToBaseSqr <= 1.44f ||
                         (distToBaseSqr <= 64.0f && CanReachTargetCleanly(position, nextWp, agent.currentTriangle, nextWpTri, navMesh)))
                {
                    wpIdx++;
                    baseWp = nextWp;
                    baseWpTri = nextWpTri;
                    usedCornerLookahead = true;
                }
            }
    
            // Direct final approach when close to own destination (cached above)
            if (distToDestSqr <= 64.0f)
            {
                if (CanReachTargetCleanly(position, effectiveGoal, agent.currentTriangle, -1, navMesh))
                {
                    if ((int)agent.waypoints.Count != 1)
                    {
                        agent.waypoints.Resize(1);
                    }
                    agent.waypoints[0] = effectiveGoal;
                    agent.currentWaypointIndex = 0;
                    agent.pathVelocity = SafeNormalize(toOwnDest);
                    if (agentIndex < cacheSize)
                    {
                        agentCachedSteerTarget[agentIndex] = effectiveGoal;
                        agentCachedSteerGroup[agentIndex] = persistentId;
                        agentCachedSteerWp[agentIndex] = wpCacheKey;
                        agentCachedSteerStep[agentIndex] = samePhaseRefresh
                            ? currentStep
                            : (currentStep - (agentIndex % maxSteerCacheSteps));
                        agentCachedSteerMode[agentIndex] = 1;
                    }
                    return true;
                }
            }
    
            // Fan out to personal destination on the final group leg (cached above)
            if (wpIdx == wpCount - 1 &&
                !nodes[nodeIdx].destinationSnapped &&
                (agent.destination - baseWp).LengthSquared() > 0.25f)
            {
                if (CanReachTargetCleanly(position, agent.destination, agent.currentTriangle, -1, navMesh))
                {
                    if ((int)agent.waypoints.Count != 1)
                    {
                        agent.waypoints.Resize(1);
                    }
                    agent.waypoints[0] = agent.destination;
                    agent.currentWaypointIndex = 0;
                    agent.pathVelocity = SafeNormalize(toOwnDest);
                    if (agentIndex < cacheSize)
                    {
                        agentCachedSteerTarget[agentIndex] = agent.destination;
                        agentCachedSteerGroup[agentIndex] = persistentId;
                        agentCachedSteerWp[agentIndex] = wpCacheKey;
                        agentCachedSteerStep[agentIndex] = samePhaseRefresh
                            ? currentStep
                            : (currentStep - (agentIndex % maxSteerCacheSteps));
                        agentCachedSteerMode[agentIndex] = 1;
                    }
                    return true;
                }
                else if (navMesh.FindWalkableTriangleForPoint(agent.destination) != -1)
                {
                    agentToActiveGroup[agentIndex] = -1;
                    ungroupedMovingIndices.Add(agentIndex);
                    if (agentIndex < (int)agentIndividualUntilStep.Count)
                    {
                        agentIndividualUntilStep[agentIndex] = currentStep + 90;
                    }
                    agent.destinationUpdateNeeded = true;
                    agent.followingPath = true;
                    if (agent.waypoints.Count > 0)
                    {
                        agent.waypoints.Clear();
                    }
                    agent.currentWaypointIndex = 0;
                    agent.pathVelocity = SafeNormalize(baseWp - position);
                    return true;
                }
            }
    
            onFinalSharedLeg =
                (wpIdx == wpCount - 1) &&
                (nodes[nodeIdx].destinationSnapped || (agent.destination - baseWp).LengthSquared() <= 0.25f) &&
                (distToDestSqr <= 25.0f * 25.0f);
    
            Float2 segDir = SafeNormalize(baseWp - nodes[nodeIdx].centroid);
            if (segDir.x == 0.0f && segDir.y == 0.0f)
            {
                segDir = SafeNormalize(baseWp - position);
            }
    
            // Broad-front lateral lane offset so wide crowds do not pinch onto a single point
            Float2 steerTarget = baseWp;
            bool targetReachable = false;
            if (wpIdx < wpCount - 1)
            {
                Float2 perp = new Float2(-segDir.y, segDir.x);
                float rawLat = Float2.Dot((position - nodes[nodeIdx].centroid), perp);
                float maxLat = nodes[nodeIdx].effectiveRadius * 0.55f;
                float clampedLat = MathUtils.Clamp(rawLat, -maxLat, maxLat);
    
                if (MathUtils.Abs(clampedLat) > 1.5f)
                {
                    Float2 laneCandidate = baseWp + perp * clampedLat;
                    if (CanReachTargetCleanly(position, laneCandidate, agent.currentTriangle, baseWpTri, navMesh))
                    {
                        steerTarget = laneCandidate;
                        targetReachable = true;
                    }
                }
            }
    
            // Corner-trailing rescue before detaching stragglers to individual A*
            if (!targetReachable)
            {
                if (CanReachTargetCleanly(position, baseWp, agent.currentTriangle, baseWpTri, navMesh))
                {
                    steerTarget = baseWp;
                    targetReachable = true;
                }
            }
            if (!targetReachable && wpIdx == 0 && nodes[nodeIdx].currentStaticWaypoint > 0)
            {
                int prevIdx = nodes[nodeIdx].currentStaticWaypoint - 1;
                if (prevIdx >= 0 && prevIdx < (int)nodes[nodeIdx].staticWaypoints.Count)
                {
                    Float2 prevWp = nodes[nodeIdx].staticWaypoints[prevIdx];
                    if (CanReachTargetCleanly(position, prevWp, agent.currentTriangle, -1, navMesh))
                    {
                        steerTarget = prevWp;
                        targetReachable = true;
                    }
                }
            }
    
            if (!targetReachable)
            {
                bool shouldDetach = true;
                if (agentIndex < (int)agentCachedLosBlockedCount.Count)
                {
                    agentCachedLosBlockedCount[agentIndex]++;
                    shouldDetach = (agentCachedLosBlockedCount[agentIndex] >= 3);
                }
                if (shouldDetach)
                {
                    agentToActiveGroup[agentIndex] = -1;
                    ungroupedMovingIndices.Add(agentIndex);
                    if (agentIndex < cacheSize)
                    {
                        agentCachedSteerGroup[agentIndex] = -1;
                    }
                    if (agentIndex < (int)agentIndividualUntilStep.Count)
                    {
                        agentIndividualUntilStep[agentIndex] = currentStep + 90;
                    }
                    agent.destinationUpdateNeeded = true;
                    agent.followingPath = true;
                }
                else if (agentIndex < cacheSize)
                {
                    agentCachedSteerTarget[agentIndex] = baseWp;
                    agentCachedSteerGroup[agentIndex] = persistentId;
                    agentCachedSteerWp[agentIndex] = wpCacheKey;
                    agentCachedSteerStep[agentIndex] = currentStep - (maxSteerCacheSteps - 4);
                    agentCachedSteerMode[agentIndex] = (byte)(usedCornerLookahead ? 2 : 0);
                }
                if (agent.waypoints.Count > 0)
                {
                    agent.waypoints.Clear();
                }
                agent.currentWaypointIndex = 0;
                agent.pathVelocity = SafeNormalize(baseWp - position);
                return true;
            }
            else if (agentIndex < (int)agentCachedLosBlockedCount.Count)
            {
                agentCachedLosBlockedCount[agentIndex] = 0;
            }
    
            if (agentIndex < cacheSize)
            {
                agentCachedSteerTarget[agentIndex] = steerTarget;
                agentCachedSteerGroup[agentIndex] = persistentId;
                agentCachedSteerWp[agentIndex] = wpCacheKey;
                agentCachedSteerStep[agentIndex] = samePhaseRefresh
                    ? currentStep
                    : (currentStep - (agentIndex % maxSteerCacheSteps));
                agentCachedSteerMode[agentIndex] = (byte)(usedCornerLookahead ? 2 : 0);
            }
    
            if (onFinalSharedLeg)
            {
                if ((int)agent.waypoints.Count != 1)
                {
                    agent.waypoints.Resize(1);
                }
                agent.waypoints[0] = effectiveGoal;
            }
            else
            {
                if (agent.waypoints.Count > 0)
                {
                    agent.waypoints.Clear();
                }
            }
            agent.currentWaypointIndex = 0;
            agent.pathVelocity = SmoothPathDirection(agent.pathVelocity, SafeNormalize(steerTarget - position), agent.wallContactSteps);
            return true;
        }
    }
}
