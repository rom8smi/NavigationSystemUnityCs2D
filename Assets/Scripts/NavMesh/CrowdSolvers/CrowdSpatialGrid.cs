using System.Collections.Generic;

namespace Rts
{
    public class CrowdSpatialGrid
    {
        public float gridCellSize;
        public float gridInverseCellSize;
        public float gridMaxRadius;
        public int gridBucketMask;
        public int gridActiveBuckets;
        public List<int> gridBucketStarts;
        public List<int> gridBucketCursors;
        public List<int> gridNonEmptyBuckets;
        public List<byte> gridBucketSingleCell;
        public List<ushort> gridBucketDirMask;
        public List<int> gridAgentBuckets;
        public List<int> gridSortedAgents;
        public List<int> gridSortedCellX;
        public List<int> gridSortedCellY;
        public List<float> gridSortedPosX;
        public List<float> gridSortedPosY;
        public List<float> gridSortedVelX;
        public List<float> gridSortedVelY;
        public List<float> gridSortedRadius;
        public List<byte> gridSortedIsSoft;
        public List<byte> gridBucketHasActive;
        public List<int> gridAgentCellX;
        public List<int> gridAgentCellY;
        public List<float> gridAgentVelX;
        public List<float> gridAgentVelY;
        public List<float> gridAgentRadius;
        public List<byte> gridAgentIsSoft;
        public List<byte> gridAgentIsStatic;
        public List<byte> gridAgentIsActive;

        int[] cpaDx;
        int[] cpaDy;
        int[] forwardDx;
        int[] forwardDy;

        public CrowdSpatialGrid()
        {
            gridCellSize = 1.0f;
            gridInverseCellSize = 1.0f;
            gridMaxRadius = 0.0f;
            gridBucketMask = 0;
            gridActiveBuckets = 0;
            gridBucketStarts = new List<int>();
            gridBucketCursors = new List<int>();
            gridNonEmptyBuckets = new List<int>();
            gridBucketSingleCell = new List<byte>();
            gridBucketDirMask = new List<ushort>();
            gridAgentBuckets = new List<int>();
            gridSortedAgents = new List<int>();
            gridSortedCellX = new List<int>();
            gridSortedCellY = new List<int>();
            gridSortedPosX = new List<float>();
            gridSortedPosY = new List<float>();
            gridSortedVelX = new List<float>();
            gridSortedVelY = new List<float>();
            gridSortedRadius = new List<float>();
            gridSortedIsSoft = new List<byte>();
            gridBucketHasActive = new List<byte>();
            gridAgentCellX = new List<int>();
            gridAgentCellY = new List<int>();
            gridAgentVelX = new List<float>();
            gridAgentVelY = new List<float>();
            gridAgentRadius = new List<float>();
            gridAgentIsSoft = new List<byte>();
            gridAgentIsStatic = new List<byte>();
            gridAgentIsActive = new List<byte>();

            cpaDx = new int[] { 0, -1, 0, 1, -1, 1, -1, 0, 1 };
            cpaDy = new int[] { 0, -1, -1, -1, 0, 0, 1, 1, 1 };
            forwardDx = new int[] { 1, -1, 0, 1 };
            forwardDy = new int[] { 0, 1, 1, 1 };
        }

        public static int HashGridCell(int cellX, int cellY, int bucketMask)
        {
            uint h = ((uint)cellX * 73856093u) ^ ((uint)cellY * 19349663u);
            return (int)(h & (uint)bucketMask);
        }

        public static int ComputeVelocitySector16(float vx, float vy)
        {
            float ax = MathUtils.Abs(vx);
            float ay = MathUtils.Abs(vy);
            float tan225 = 0.41421356f;

            if (vx >= 0.0f)
            {
                if (vy >= 0.0f)
                {
                    if (ay <= ax * tan225)
                    {
                        return 0;
                    }
                    if (ay <= ax)
                    {
                        return 1;
                    }
                    if (ax > ay * tan225)
                    {
                        return 2;
                    }
                    return 3;
                }
                else
                {
                    if (ax <= ay * tan225)
                    {
                        return 12;
                    }
                    if (ax <= ay)
                    {
                        return 13;
                    }
                    if (ay > ax * tan225)
                    {
                        return 14;
                    }
                    return 15;
                }
            }
            else
            {
                if (vy >= 0.0f)
                {
                    if (ax <= ay * tan225)
                    {
                        return 4;
                    }
                    if (ax <= ay)
                    {
                        return 5;
                    }
                    if (ay > ax * tan225)
                    {
                        return 6;
                    }
                    return 7;
                }
                else
                {
                    if (ay <= ax * tan225)
                    {
                        return 8;
                    }
                    if (ay <= ax)
                    {
                        return 9;
                    }
                    if (ax > ay * tan225)
                    {
                        return 10;
                    }
                    return 11;
                }
            }
        }

        public static ushort ComputeOpposingSectorMask16(int sector)
        {
            ushort excluded = 0;
            for (int offset = -2; offset <= 2; offset++)
            {
                int s = (sector + offset + 16) & 15;
                excluded = (ushort)(excluded | (ushort)(1u << s));
            }
            return (ushort)(0xFFFFu ^ excluded);
        }

        public void BuildSpatialGrid(
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            float largestAgentRadius)
        {
            int agentsCount = agentPositions.Count;
            int agentTypesCount = agentTypes.Count;
            float maxPresentRadius = 0.0f;
            for (int i = 0; i < agentsCount; i++)
            {
                int typeIndex = agents[i].agentTypeIndex;
                if (typeIndex >= 0 && typeIndex < agentTypesCount)
                {
                    float r = agentTypes[typeIndex].radius;
                    if (r > maxPresentRadius)
                    {
                        maxPresentRadius = r;
                    }
                }
            }
            if (maxPresentRadius <= 0.0f)
            {
                maxPresentRadius = largestAgentRadius;
            }
            gridMaxRadius = maxPresentRadius;
            float minPbdCell = 2.25f * maxPresentRadius;
            float cpaCell = 7.0f * maxPresentRadius;
            float fallbackCap = 2.0f * largestAgentRadius;
            gridCellSize = MathUtils.Max(minPbdCell, MathUtils.Min(cpaCell, fallbackCap));
            if (gridCellSize < 0.001f)
            {
                gridCellSize = 1.0f;
            }
            gridInverseCellSize = 1.0f / gridCellSize;

            if (agentsCount < 2)
            {
                gridNonEmptyBuckets.Clear();
                gridActiveBuckets = 0;
                gridBucketMask = 0;
                return;
            }

            const int maxBuckets = 1 << 24;
            int targetMinimumBuckets = agentsCount > (maxBuckets / 2) ? maxBuckets : agentsCount * 2;
            int targetBuckets = 256;
            int powerSteps = 0;
            while (targetBuckets < targetMinimumBuckets && targetBuckets < maxBuckets && powerSteps < 32)
            {
                targetBuckets = targetBuckets * 2;
                powerSteps++;
            }
            if (powerSteps >= 32)
            {
                Debug.Log("CrowdSpatialGrid BuildSpatialGrid bucket power step limit reached");
            }

            gridActiveBuckets = targetBuckets;
            gridBucketMask = targetBuckets - 1;

            if (gridBucketStarts.Count < targetBuckets + 1)
            {
                gridBucketStarts.Resize(targetBuckets + 1);
            }
            if (gridBucketCursors.Count < targetBuckets)
            {
                gridBucketCursors.Resize(targetBuckets);
            }
            for (int b = 0; b < targetBuckets; b++)
            {
                gridBucketCursors[b] = 0;
            }

            gridAgentCellX.Resize(agentsCount);
            gridAgentCellY.Resize(agentsCount);
            gridAgentBuckets.Resize(agentsCount);
            gridSortedAgents.Resize(agentsCount);
            gridSortedCellX.Resize(agentsCount);
            gridSortedCellY.Resize(agentsCount);
            gridSortedPosX.Resize(agentsCount);
            gridSortedPosY.Resize(agentsCount);

            for (int i = 0; i < agentsCount; i++)
            {
                int cellX = MathUtils.Floor(agentPositions[i].x * gridInverseCellSize);
                int cellY = MathUtils.Floor(agentPositions[i].y * gridInverseCellSize);
                int bucket = HashGridCell(cellX, cellY, gridBucketMask);
                gridAgentCellX[i] = cellX;
                gridAgentCellY[i] = cellY;
                gridAgentBuckets[i] = bucket;
                gridBucketCursors[bucket]++;
            }

            gridNonEmptyBuckets.Clear();
            if (gridNonEmptyBuckets.Capacity < agentsCount)
            {
                gridNonEmptyBuckets.Capacity = agentsCount;
            }

            int running = 0;
            for (int b = 0; b < targetBuckets; b++)
            {
                gridBucketStarts[b] = running;
                int count = gridBucketCursors[b];
                if (count > 0)
                {
                    gridNonEmptyBuckets.Add(b);
                }
                gridBucketCursors[b] = running;
                running += count;
            }
            gridBucketStarts[targetBuckets] = running;

            for (int i = 0; i < agentsCount; i++)
            {
                int bucket = gridAgentBuckets[i];
                int slot = gridBucketCursors[bucket];
                gridBucketCursors[bucket] = slot + 1;

                gridSortedAgents[slot] = i;
                gridSortedCellX[slot] = gridAgentCellX[i];
                gridSortedCellY[slot] = gridAgentCellY[i];
                gridSortedPosX[slot] = agentPositions[i].x;
                gridSortedPosY[slot] = agentPositions[i].y;
            }
        }

        public void PopulateAgentGridCache(
            List<Agent> agents,
            List<Float2> agentPositions,
            List<AgentType> agentTypes,
            float inverseDeltaTime)
        {
            int agentsCount = agents.Count;
            gridAgentVelX.Resize(agentsCount);
            gridAgentVelY.Resize(agentsCount);
            gridAgentRadius.Resize(agentsCount);
            gridAgentIsSoft.Resize(agentsCount);
            gridAgentIsStatic.Resize(agentsCount);
            gridAgentIsActive.Resize(agentsCount);

            float minMovingSpeed = 1e30f;
            for (int i = 0; i < agentsCount; i++)
            {
                int typeIndex = agents[i].agentTypeIndex;
                bool isStatic = agentTypes[typeIndex].isStatic;
                gridAgentRadius[i] = agentTypes[typeIndex].radius;
                gridAgentIsSoft[i] = agentTypes[typeIndex].softLocalAvoidance ? (byte)1 : (byte)0;
                gridAgentIsStatic[i] = isStatic ? (byte)1 : (byte)0;

                bool isActive =
                    !isStatic &&
                    (agents[i].followingPath ||
                     agents[i].pathVelocity.LengthSquared() > 0.0f ||
                     agents[i].powerFactorSum > 0.0f ||
                     agents[i].finalVelocity.LengthSquared() > 1e-8f);
                gridAgentIsActive[i] = isActive ? (byte)1 : (byte)0;

                if (isStatic)
                {
                    gridAgentVelX[i] = 0.0f;
                    gridAgentVelY[i] = 0.0f;
                }
                else
                {
                    if (agents[i].followingPath && agents[i].speed > 0.001f)
                    {
                        minMovingSpeed = MathUtils.Min(minMovingSpeed, agents[i].speed);
                    }

                    if (inverseDeltaTime > 0.0f && agents[i].finalVelocity.LengthSquared() > 1e-8f)
                    {
                        gridAgentVelX[i] = agents[i].finalVelocity.x * inverseDeltaTime;
                        gridAgentVelY[i] = agents[i].finalVelocity.y * inverseDeltaTime;
                    }
                    else if (agents[i].followingPath)
                    {
                        gridAgentVelX[i] = agents[i].pathVelocity.x * agents[i].speed;
                        gridAgentVelY[i] = agents[i].pathVelocity.y * agents[i].speed;
                    }
                    else
                    {
                        gridAgentVelX[i] = 0.0f;
                        gridAgentVelY[i] = 0.0f;
                    }
                }
            }

            float minCpaOtherSpeedSqr = (minMovingSpeed < 1e20f)
                ? MathUtils.Max(1e-8f, 0.01f * minMovingSpeed * minMovingSpeed)
                : 1e-8f;

            if (gridActiveBuckets > 0 && gridSortedAgents.Count == agentsCount)
            {
                if (gridBucketHasActive.Count < gridActiveBuckets)
                {
                    gridBucketHasActive.Resize(gridActiveBuckets);
                }
                if (gridBucketSingleCell.Count < gridActiveBuckets)
                {
                    gridBucketSingleCell.Resize(gridActiveBuckets);
                }
                if (gridBucketDirMask.Count < gridActiveBuckets)
                {
                    gridBucketDirMask.Resize(gridActiveBuckets);
                }
                for (int b = 0; b < gridActiveBuckets; b++)
                {
                    gridBucketHasActive[b] = 0;
                    gridBucketSingleCell[b] = 0;
                    gridBucketDirMask[b] = 0;
                }

                gridSortedVelX.Resize(agentsCount);
                gridSortedVelY.Resize(agentsCount);
                gridSortedRadius.Resize(agentsCount);
                gridSortedIsSoft.Resize(agentsCount);

                int nonEmptyCount = gridNonEmptyBuckets.Count;
                for (int nbIdx = 0; nbIdx < nonEmptyCount; nbIdx++)
                {
                    int b = gridNonEmptyBuckets[nbIdx];
                    int bStart = gridBucketStarts[b];
                    int bEnd = gridBucketStarts[b + 1];
                    int firstCx = gridSortedCellX[bStart];
                    int firstCy = gridSortedCellY[bStart];
                    byte singleCell = 1;
                    byte hasActive = 0;
                    ushort dirMask = 0;

                    for (int slot = bStart; slot < bEnd; slot++)
                    {
                        if (gridSortedCellX[slot] != firstCx || gridSortedCellY[slot] != firstCy)
                        {
                            singleCell = 0;
                        }

                        int agentIndex = gridSortedAgents[slot];
                        float vx = gridAgentVelX[agentIndex];
                        float vy = gridAgentVelY[agentIndex];
                        byte isSoft = gridAgentIsSoft[agentIndex];

                        gridSortedVelX[slot] = vx;
                        gridSortedVelY[slot] = vy;
                        gridSortedRadius[slot] = gridAgentRadius[agentIndex];
                        gridSortedIsSoft[slot] = isSoft;

                        if (gridAgentIsActive[agentIndex] != 0)
                        {
                            hasActive = 1;
                        }

                        if (gridAgentIsStatic[agentIndex] == 0 &&
                            isSoft == 0 &&
                            (vx * vx + vy * vy > minCpaOtherSpeedSqr))
                        {
                            int sector = ComputeVelocitySector16(vx, vy);
                            dirMask = (ushort)(dirMask | (ushort)(1u << sector));
                        }
                    }

                    gridBucketSingleCell[b] = singleCell;
                    gridBucketHasActive[b] = hasActive;
                    gridBucketDirMask[b] = dirMask;
                }
            }
        }

        public int GatherNineNeighborBuckets(
            int cellX,
            int cellY,
            int[] outStart,
            int[] outEnd,
            int[] outCx,
            int[] outCy,
            byte[] outSingle,
            ushort[] outDirMask,
            out ushort outCombinedDirMask,
            out byte outAnyActive)
        {
            int count = 0;
            outCombinedDirMask = 0;
            outAnyActive = 0;

            for (int d = 0; d < 9; d++)
            {
                int tx = cellX + cpaDx[d];
                int ty = cellY + cpaDy[d];
                int bucket = HashGridCell(tx, ty, gridBucketMask);
                int ns = gridBucketStarts[bucket];
                int ne = gridBucketStarts[bucket + 1];
                if (ns < ne)
                {
                    byte single = gridBucketSingleCell[bucket];
                    if (single == 0 ||
                        (gridSortedCellX[ns] == tx && gridSortedCellY[ns] == ty))
                    {
                        outStart[count] = ns;
                        outEnd[count] = ne;
                        outCx[count] = tx;
                        outCy[count] = ty;
                        outSingle[count] = single;
                        ushort bDir = gridBucketDirMask[bucket];
                        outDirMask[count] = bDir;
                        outCombinedDirMask = (ushort)(outCombinedDirMask | bDir);
                        if (gridBucketHasActive[bucket] != 0)
                        {
                            outAnyActive = 1;
                        }
                        count++;
                    }
                }
            }

            return count;
        }

        public int GatherFourForwardNeighborBuckets(
            int cellX,
            int cellY,
            int[] outStart,
            int[] outEnd,
            int[] outCx,
            int[] outCy,
            byte[] outSingle,
            byte[] outHasActive)
        {
            int count = 0;
            for (int d = 0; d < 4; d++)
            {
                int tx = cellX + forwardDx[d];
                int ty = cellY + forwardDy[d];
                int bucket = HashGridCell(tx, ty, gridBucketMask);
                int ns = gridBucketStarts[bucket];
                int ne = gridBucketStarts[bucket + 1];
                if (ns < ne)
                {
                    byte single = gridBucketSingleCell[bucket];
                    if (single == 0 ||
                        (gridSortedCellX[ns] == tx && gridSortedCellY[ns] == ty))
                    {
                        outStart[count] = ns;
                        outEnd[count] = ne;
                        outCx[count] = tx;
                        outCy[count] = ty;
                        outSingle[count] = single;
                        outHasActive[count] = gridBucketHasActive[bucket];
                        count++;
                    }
                }
            }

            return count;
        }

        public bool EvaluateHoistedCpaAvoidance(
            int agentIndex,
            Float2 agentPosition,
            float radius,
            Float2 pathDir,
            Float2 rightDir,
            float agentSpeed,
            float agentSpeedSqr,
            float myVx,
            float myVy,
            float minOtherApproachSqr,
            float minClosingSqr,
            ushort opposingMask,
            int[] nbStart,
            int[] nbEnd,
            int[] nbCx,
            int[] nbCy,
            byte[] nbSingle,
            ushort[] nbDirMask,
            int nbCount,
            ushort combinedDirMask,
            bool checkRemainingOverlap,
            out float outPredictiveLateralSteer)
        {
            outPredictiveLateralSteer = 0.0f;
            if ((combinedDirMask & opposingMask) == 0)
            {
                return false;
            }

            for (int n = 0; n < nbCount; n++)
            {
                if ((nbDirMask[n] & opposingMask) != 0)
                {
                    int slotStart = nbStart[n];
                    int slotEnd = nbEnd[n];
                    if (nbSingle[n] != 0)
                    {
                        for (int slot = slotStart; slot < slotEnd; slot++)
                        {
                            if (gridSortedAgents[slot] != agentIndex)
                            {
                                float relX = agentPosition.x - gridSortedPosX[slot];
                                float relY = agentPosition.y - gridSortedPosY[slot];
                                float distanceSquare = relX * relX + relY * relY;
                                float radiiSum = radius + gridSortedRadius[slot];
                                float radiiSumSquare = radiiSum * radiiSum;

                                if (distanceSquare < radiiSumSquare)
                                {
                                    outPredictiveLateralSteer = 0.0f;
                                    return true;
                                }
                                else if (distanceSquare < 12.25f * radiiSumSquare &&
                                         gridSortedIsSoft[slot] == 0)
                                {
                                    float otherVx = gridSortedVelX[slot];
                                    float otherVy = gridSortedVelY[slot];
                                    float otherSpeedSqr = otherVx * otherVx + otherVy * otherVy;
                                    if (otherSpeedSqr > 1e-8f)
                                    {
                                        float velocityAlignment = myVx * otherVx + myVy * otherVy;
                                        if (velocityAlignment <= 0.0f ||
                                            (velocityAlignment * velocityAlignment < 0.01f * agentSpeedSqr * otherSpeedSqr))
                                        {
                                            float otherApproachDot = otherVx * relX + otherVy * relY;
                                            if (otherApproachDot > 0.0f &&
                                                otherApproachDot * otherApproachDot > minOtherApproachSqr * distanceSquare)
                                            {
                                                float forwardDot = -(relX * pathDir.x + relY * pathDir.y);
                                                if (forwardDot > 0.0f && forwardDot * forwardDot > 0.01f * distanceSquare)
                                                {
                                                    float relVx = myVx - otherVx;
                                                    float relVy = myVy - otherVy;
                                                    float relDotToNeighbour = -(relVx * relX + relVy * relY);
                                                    if (relDotToNeighbour > 0.0f &&
                                                        relDotToNeighbour * relDotToNeighbour > minClosingSqr * distanceSquare)
                                                    {
                                                        AccumulatePredictiveAvoidanceFromCpa(
                                                            new Float2(relX, relY),
                                                            distanceSquare,
                                                            radiiSum,
                                                            rightDir,
                                                            agentSpeed,
                                                            velocityAlignment,
                                                            otherSpeedSqr,
                                                            otherApproachDot,
                                                            forwardDot,
                                                            relVx,
                                                            relVy,
                                                            relDotToNeighbour,
                                                            ref outPredictiveLateralSteer);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        int targetX = nbCx[n];
                        int targetY = nbCy[n];
                        for (int slot = slotStart; slot < slotEnd; slot++)
                        {
                            if (gridSortedCellX[slot] == targetX &&
                                gridSortedCellY[slot] == targetY &&
                                gridSortedAgents[slot] != agentIndex)
                            {
                                float relX = agentPosition.x - gridSortedPosX[slot];
                                float relY = agentPosition.y - gridSortedPosY[slot];
                                float distanceSquare = relX * relX + relY * relY;
                                float radiiSum = radius + gridSortedRadius[slot];
                                float radiiSumSquare = radiiSum * radiiSum;

                                if (distanceSquare < radiiSumSquare)
                                {
                                    outPredictiveLateralSteer = 0.0f;
                                    return true;
                                }
                                else if (distanceSquare < 12.25f * radiiSumSquare &&
                                         gridSortedIsSoft[slot] == 0)
                                {
                                    float otherVx = gridSortedVelX[slot];
                                    float otherVy = gridSortedVelY[slot];
                                    float otherSpeedSqr = otherVx * otherVx + otherVy * otherVy;
                                    if (otherSpeedSqr > 1e-8f)
                                    {
                                        float velocityAlignment = myVx * otherVx + myVy * otherVy;
                                        if (velocityAlignment <= 0.0f ||
                                            (velocityAlignment * velocityAlignment < 0.01f * agentSpeedSqr * otherSpeedSqr))
                                        {
                                            float otherApproachDot = otherVx * relX + otherVy * relY;
                                            if (otherApproachDot > 0.0f &&
                                                otherApproachDot * otherApproachDot > minOtherApproachSqr * distanceSquare)
                                            {
                                                float forwardDot = -(relX * pathDir.x + relY * pathDir.y);
                                                if (forwardDot > 0.0f && forwardDot * forwardDot > 0.01f * distanceSquare)
                                                {
                                                    float relVx = myVx - otherVx;
                                                    float relVy = myVy - otherVy;
                                                    float relDotToNeighbour = -(relVx * relX + relVy * relY);
                                                    if (relDotToNeighbour > 0.0f &&
                                                        relDotToNeighbour * relDotToNeighbour > minClosingSqr * distanceSquare)
                                                    {
                                                        AccumulatePredictiveAvoidanceFromCpa(
                                                            new Float2(relX, relY),
                                                            distanceSquare,
                                                            radiiSum,
                                                            rightDir,
                                                            agentSpeed,
                                                            velocityAlignment,
                                                            otherSpeedSqr,
                                                            otherApproachDot,
                                                            forwardDot,
                                                            relVx,
                                                            relVy,
                                                            relDotToNeighbour,
                                                            ref outPredictiveLateralSteer);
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
            }

            if (checkRemainingOverlap && outPredictiveLateralSteer != 0.0f)
            {
                float maxOvRad = radius + gridMaxRadius;
                float maxOvSqr = maxOvRad * maxOvRad;
                for (int n = 0; n < nbCount; n++)
                {
                    if ((nbDirMask[n] & opposingMask) == 0)
                    {
                        int slotStart = nbStart[n];
                        int slotEnd = nbEnd[n];
                        if (nbSingle[n] != 0)
                        {
                            for (int slot = slotStart; slot < slotEnd; slot++)
                            {
                                float relX = agentPosition.x - gridSortedPosX[slot];
                                float relY = agentPosition.y - gridSortedPosY[slot];
                                float distanceSquare = relX * relX + relY * relY;
                                if (distanceSquare < maxOvSqr &&
                                    gridSortedAgents[slot] != agentIndex)
                                {
                                    float radiiSum = radius + gridSortedRadius[slot];
                                    if (distanceSquare < radiiSum * radiiSum)
                                    {
                                        outPredictiveLateralSteer = 0.0f;
                                        return true;
                                    }
                                }
                            }
                        }
                        else
                        {
                            int targetX = nbCx[n];
                            int targetY = nbCy[n];
                            for (int slot = slotStart; slot < slotEnd; slot++)
                            {
                                if (gridSortedCellX[slot] == targetX &&
                                    gridSortedCellY[slot] == targetY)
                                {
                                    float relX = agentPosition.x - gridSortedPosX[slot];
                                    float relY = agentPosition.y - gridSortedPosY[slot];
                                    float distanceSquare = relX * relX + relY * relY;
                                    if (distanceSquare < maxOvSqr &&
                                        gridSortedAgents[slot] != agentIndex)
                                    {
                                        float radiiSum = radius + gridSortedRadius[slot];
                                        if (distanceSquare < radiiSum * radiiSum)
                                        {
                                            outPredictiveLateralSteer = 0.0f;
                                            return true;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return false;
        }

        public static void AccumulatePredictiveAvoidanceFromCpa(
            Float2 relative,
            float distanceSquare,
            float radiiSum,
            Float2 rightDir,
            float agentSpeed,
            float velocityAlignment,
            float otherSpeedSqr,
            float otherApproachDot,
            float forwardDot,
            float relVx,
            float relVy,
            float relDotToNeighbour,
            ref float predictiveLateralSteer)
        {
            float relVelSqr = relVx * relVx + relVy * relVy;
            if (relVelSqr <= 1e-8f || otherSpeedSqr <= 1e-8f || agentSpeed <= 1e-6f)
            {
                return;
            }

            float tCpa = relDotToNeighbour / relVelSqr;
            float closestX = relative.x + relVx * tCpa;
            float closestY = relative.y + relVy * tCpa;
            float clearance = 1.35f * radiiSum;
            float closestDistSqr = closestX * closestX + closestY * closestY;
            if (closestDistSqr >= clearance * clearance)
            {
                return;
            }

            float dist = MathUtils.Sqrt(distanceSquare);
            float inverseDist = 1.0f / dist;
            float inverseAgentSpeed = 1.0f / agentSpeed;

            float otherSpeed = MathUtils.Sqrt(otherSpeedSqr);
            float cosTheta = velocityAlignment / (agentSpeed * otherSpeed);
            float opposeFactor = MathUtils.Clamp01((0.10f - cosTheta) / 0.50f);

            float otherApproachRatio = (otherApproachDot * inverseDist) * inverseAgentSpeed;
            float approachFactor = MathUtils.Clamp01((otherApproachRatio - 0.10f) / 0.40f);

            float forwardCos = forwardDot * inverseDist;
            float forwardFactor = MathUtils.Clamp01((forwardCos - 0.10f) / 0.40f);

            float closingRatio = (relDotToNeighbour * inverseDist) * inverseAgentSpeed;
            float closingFactor = MathUtils.Clamp01((closingRatio - 0.20f) / 0.50f);

            float nearFieldDist = 3.5f * radiiSum;
            float prox = MathUtils.Clamp01((nearFieldDist - dist) / (nearFieldDist - radiiSum));
            float proxRamp = MathUtils.Min(1.0f, prox * 2.5f);
            float proxSmooth = proxRamp * proxRamp * (3.0f - 2.0f * proxRamp);

            float severity = MathUtils.Clamp01((clearance - MathUtils.Sqrt(closestDistSqr)) / clearance);

            float collisionLikelihood =
                opposeFactor *
                approachFactor *
                forwardFactor *
                closingFactor *
                proxSmooth *
                severity;

            if (collisionLikelihood > 0.0f)
            {
                float lateralCpa = closestX * rightDir.x + closestY * rightDir.y;
                float sideSign = lateralCpa < (-0.1f * radiiSum) ? -1.0f : 1.0f;
                predictiveLateralSteer += sideSign * (collisionLikelihood * 1.35f);
            }
        }
    }
}
