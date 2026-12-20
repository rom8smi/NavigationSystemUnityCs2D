using System.Collections.Generic;

namespace Rts
{
    public static class SpatialParticleUtils
    {
        public static uint SpreadBits16(uint value)
        {
            value = value & 0x0000ffffu;
            value = (value | (value << 8)) & 0x00ff00ffu;
            value = (value | (value << 4)) & 0x0f0f0f0fu;
            value = (value | (value << 2)) & 0x33333333u;
            value = (value | (value << 1)) & 0x55555555u;
            return value;
        }

        public static uint ComputeMortonCode2D(uint quantizedX, uint quantizedY)
        {
            return SpreadBits16(quantizedX) | (SpreadBits16(quantizedY) << 1);
        }

        public static void SortIndicesByMorton2D(List<Float2> positions, List<int> indices)
        {
            int count = indices.Count;
            if (count <= 1)
            {
                return;
            }

            int firstIndex = indices[0];
            float minX = positions[firstIndex].x;
            float maxX = minX;
            float minY = positions[firstIndex].y;
            float maxY = minY;

            for (int i = 1; i < count; i++)
            {
                Float2 pos = positions[indices[i]];
                minX = MathUtils.Min(minX, pos.x);
                maxX = MathUtils.Max(maxX, pos.x);
                minY = MathUtils.Min(minY, pos.y);
                maxY = MathUtils.Max(maxY, pos.y);
            }

            float spanX = MathUtils.Max(0.0001f, maxX - minX);
            float spanY = MathUtils.Max(0.0001f, maxY - minY);

            List<double> mortonKeys = new List<double>();
            mortonKeys.Resize(count);
            for (int i = 0; i < count; i++)
            {
                Float2 pos = positions[indices[i]];
                float normX = MathUtils.Clamp01((pos.x - minX) / spanX);
                float normY = MathUtils.Clamp01((pos.y - minY) / spanY);
                uint qx = (uint)MathUtils.Clamp(MathUtils.RoundToInt(normX * 65535.0f), 0, 65535);
                uint qy = (uint)MathUtils.Clamp(MathUtils.RoundToInt(normY * 65535.0f), 0, 65535);
                mortonKeys[i] = (double)ComputeMortonCode2D(qx, qy);
            }

            HeapSort.Sort(indices, mortonKeys, count);
        }

        public static void BuildCountMergeClusters(
            List<Float2> positions,
            List<int> indices,
            int targetCount,
            List<SpatialParticleCluster> outClusters)
        {
            outClusters.Clear();
            int currentCount = indices.Count;
            if (currentCount == 0 || targetCount <= 0)
            {
                return;
            }

            int clampedTarget = MathUtils.Min(targetCount, currentCount);
            SortIndicesByMorton2D(positions, indices);

            int baseChunk = currentCount / clampedTarget;
            int extraChunk = currentCount % clampedTarget;
            int extraAccum = 0;
            int cursor = 0;

            if (outClusters.Capacity < clampedTarget)
            {
                outClusters.Capacity = clampedTarget;
            }
            for (int m = 0; m < clampedTarget; m++)
            {
                int chunkSize = baseChunk;
                extraAccum += extraChunk;
                if (extraAccum >= clampedTarget)
                {
                    chunkSize++;
                    extraAccum -= clampedTarget;
                }
                if (cursor + chunkSize > currentCount)
                {
                    chunkSize = currentCount - cursor;
                }

                if (chunkSize > 0)
                {
                    Float2 sumPos = new Float2(0.0f, 0.0f);
                    for (int c = 0; c < chunkSize; c++)
                    {
                        sumPos = sumPos + positions[indices[cursor + c]];
                    }
                    Float2 centroid = sumPos * (1.0f / (float)chunkSize);
                    float maxDistSqr = 0.0f;
                    for (int c = 0; c < chunkSize; c++)
                    {
                        float distSqr = (positions[indices[cursor + c]] - centroid).LengthSquared();
                        if (distSqr > maxDistSqr)
                        {
                            maxDistSqr = distSqr;
                        }
                    }

                    outClusters.Add(new SpatialParticleCluster
                    {
                        memberStart = cursor,
                        memberCount = chunkSize,
                        centroid = centroid,
                        boundingRadius = MathUtils.Sqrt(maxDistSqr)
                    });
                    cursor += chunkSize;
                }
            }
        }

        public static void BuildSubdivisionCounts(
            int sourceCount,
            int targetCount,
            List<int> outCopiesPerSource)
        {
            outCopiesPerSource.Clear();
            if (sourceCount <= 0 || targetCount <= 0)
            {
                return;
            }

            outCopiesPerSource.Resize(sourceCount);
            int baseCopies = targetCount / sourceCount;
            int extraCopies = targetCount % sourceCount;
            int extraAccum = 0;

            for (int i = 0; i < sourceCount; i++)
            {
                int copies = baseCopies;
                extraAccum += extraCopies;
                if (extraAccum >= sourceCount)
                {
                    copies++;
                    extraAccum -= sourceCount;
                }
                outCopiesPerSource[i] = copies;
            }
        }

        public static Float2 ComputeSubdivisionOffset(
            int sourceIndex,
            int childIndex,
            int totalChildren,
            float spacingRadius)
        {
            if (totalChildren <= 1)
            {
                return new Float2(0.0f, 0.0f);
            }

            const float goldenAngle = 2.39996323f;
            float baseAngle = (float)sourceIndex * goldenAngle;

            if (totalChildren == 2)
            {
                float sign = (childIndex == 0) ? 1.0f : -1.0f;
                return new Float2(MathUtils.Cos(baseAngle), MathUtils.Sin(baseAngle)) * (spacingRadius * 0.85f * sign);
            }

            if (childIndex == 0)
            {
                return new Float2(0.0f, 0.0f);
            }

            float angle = baseAngle + (float)childIndex * goldenAngle;
            float dist = spacingRadius * 1.1f * MathUtils.Sqrt((float)childIndex);
            return new Float2(MathUtils.Cos(angle), MathUtils.Sin(angle)) * dist;
        }

        public static void BuildSpatialClusters(
            List<Float2> positions,
            List<Float2> headings,
            List<Float2> destinations,
            List<int> indices,
            int maxClusterSize,
            float maxClusterRadius,
            float minHeadingDot,
            float maxDestinationDistance,
            List<SpatialParticleCluster> outClusters)
        {
            outClusters.Clear();
            int count = indices.Count;
            if (count == 0)
            {
                return;
            }

            int effectiveMaxSize = MathUtils.Max(1, maxClusterSize);
            float maxRadiusSqr = maxClusterRadius * maxClusterRadius;
            float maxDestDistSqr = maxDestinationDistance * maxDestinationDistance;
            bool checkHeadings = (headings.Count == positions.Count && minHeadingDot > -1.0f);
            bool checkDestinations = (destinations.Count == positions.Count && maxDestinationDistance > 0.0f);

            if (!checkHeadings && !checkDestinations)
            {
                SortIndicesByMorton2D(positions, indices);
            }
            else
            {
                int firstIndex = indices[0];
                float minPx = positions[firstIndex].x;
                float maxPx = minPx;
                float minPy = positions[firstIndex].y;
                float maxPy = minPy;

                float minDx = 0.0f;
                float maxDx = 0.0f;
                float minDy = 0.0f;
                float maxDy = 0.0f;
                if (checkDestinations)
                {
                    minDx = destinations[firstIndex].x;
                    maxDx = minDx;
                    minDy = destinations[firstIndex].y;
                    maxDy = minDy;
                }

                for (int i = 1; i < count; i++)
                {
                    int idx = indices[i];
                    Float2 pos = positions[idx];
                    minPx = MathUtils.Min(minPx, pos.x);
                    maxPx = MathUtils.Max(maxPx, pos.x);
                    minPy = MathUtils.Min(minPy, pos.y);
                    maxPy = MathUtils.Max(maxPy, pos.y);

                    if (checkDestinations)
                    {
                        Float2 dest = destinations[idx];
                        minDx = MathUtils.Min(minDx, dest.x);
                        maxDx = MathUtils.Max(maxDx, dest.x);
                        minDy = MathUtils.Min(minDy, dest.y);
                        maxDy = MathUtils.Max(maxDy, dest.y);
                    }
                }

                float spanPx = MathUtils.Max(0.0001f, maxPx - minPx);
                float spanPy = MathUtils.Max(0.0001f, maxPy - minPy);
                float destCell = MathUtils.Max(1.0f, maxDestinationDistance * 1.5f);
                float spanDx = MathUtils.Max(destCell * 31.0f, maxDx - minDx);
                float spanDy = MathUtils.Max(destCell * 31.0f, maxDy - minDy);

                List<double> compositeKeys = new List<double>();
                compositeKeys.Resize(count);
                for (int i = 0; i < count; i++)
                {
                    int idx = indices[i];

                    uint headingBin = 0u;
                    if (checkHeadings)
                    {
                        Float2 h = headings[idx];
                        if (h.LengthSquared() > 1e-6f)
                        {
                            float angle = MathUtils.Atan2(h.y, h.x);
                            float shifted = angle + MathUtils.PI + MathUtils.PI * 0.125f;
                            int rawBin = MathUtils.Floor(shifted / (MathUtils.PI * 0.25f));
                            headingBin = (uint)(((rawBin % 8) + 8) % 8);
                        }
                    }

                    uint destMorton = 0u;
                    if (checkDestinations)
                    {
                        Float2 dest = destinations[idx];
                        float normDx = MathUtils.Clamp01((dest.x - minDx) / spanDx);
                        float normDy = MathUtils.Clamp01((dest.y - minDy) / spanDy);
                        uint qdx = (uint)MathUtils.Clamp(MathUtils.RoundToInt(normDx * 31.0f), 0, 31);
                        uint qdy = (uint)MathUtils.Clamp(MathUtils.RoundToInt(normDy * 31.0f), 0, 31);
                        destMorton = ComputeMortonCode2D(qdx, qdy);
                    }

                    Float2 pos = positions[idx];
                    float normPx = MathUtils.Clamp01((pos.x - minPx) / spanPx);
                    float normPy = MathUtils.Clamp01((pos.y - minPy) / spanPy);
                    uint qpx = (uint)MathUtils.Clamp(MathUtils.RoundToInt(normPx * 32767.0f), 0, 32767);
                    uint qpy = (uint)MathUtils.Clamp(MathUtils.RoundToInt(normPy * 32767.0f), 0, 32767);
                    uint posMorton = ComputeMortonCode2D(qpx, qpy);

                    ulong composite =
                        ((ulong)headingBin << 40) |
                        ((ulong)destMorton << 30) |
                        (ulong)posMorton;
                    compositeKeys[i] = (double)composite;
                }

                HeapSort.Sort(indices, compositeKeys, count);
            }

            int clusterStart = 0;
            int clusterCount = 1;
            int seedIdx = indices[0];
            Float2 seedPos = positions[seedIdx];
            Float2 seedHeading = checkHeadings ? headings[seedIdx] : new Float2(0.0f, 0.0f);
            Float2 seedDest = checkDestinations ? destinations[seedIdx] : new Float2(0.0f, 0.0f);
            Float2 sumPos = seedPos;

            for (int i = 1; i < count; i++)
            {
                int curIdx = indices[i];
                Float2 curPos = positions[curIdx];
                bool breakCluster = false;

                if (clusterCount >= effectiveMaxSize)
                {
                    breakCluster = true;
                }
                if (!breakCluster && maxClusterRadius > 0.0f)
                {
                    if ((curPos - seedPos).LengthSquared() > maxRadiusSqr)
                    {
                        breakCluster = true;
                    }
                }
                if (!breakCluster && checkHeadings)
                {
                    Float2 curHeading = headings[curIdx];
                    float dot = curHeading.x * seedHeading.x + curHeading.y * seedHeading.y;
                    if (dot < minHeadingDot)
                    {
                        breakCluster = true;
                    }
                }
                if (!breakCluster && checkDestinations)
                {
                    if ((destinations[curIdx] - seedDest).LengthSquared() > maxDestDistSqr)
                    {
                        breakCluster = true;
                    }
                }

                if (breakCluster)
                {
                    Float2 centroid = sumPos * (1.0f / (float)clusterCount);
                    float maxDistSqr = 0.0f;
                    for (int k = 0; k < clusterCount; k++)
                    {
                        float dSqr = (positions[indices[clusterStart + k]] - centroid).LengthSquared();
                        if (dSqr > maxDistSqr)
                        {
                            maxDistSqr = dSqr;
                        }
                    }
                    outClusters.Add(new SpatialParticleCluster
                    {
                        memberStart = clusterStart,
                        memberCount = clusterCount,
                        centroid = centroid,
                        boundingRadius = MathUtils.Sqrt(maxDistSqr)
                    });

                    clusterStart = i;
                    clusterCount = 1;
                    seedIdx = curIdx;
                    seedPos = curPos;
                    seedHeading = checkHeadings ? headings[curIdx] : new Float2(0.0f, 0.0f);
                    seedDest = checkDestinations ? destinations[curIdx] : new Float2(0.0f, 0.0f);
                    sumPos = curPos;
                }
                else
                {
                    clusterCount++;
                    sumPos = sumPos + curPos;
                }
            }

            {
                Float2 centroid = sumPos * (1.0f / (float)clusterCount);
                float maxDistSqr = 0.0f;
                for (int k = 0; k < clusterCount; k++)
                {
                    float dSqr = (positions[indices[clusterStart + k]] - centroid).LengthSquared();
                    if (dSqr > maxDistSqr)
                    {
                        maxDistSqr = dSqr;
                    }
                }
                outClusters.Add(new SpatialParticleCluster
                {
                    memberStart = clusterStart,
                    memberCount = clusterCount,
                    centroid = centroid,
                    boundingRadius = MathUtils.Sqrt(maxDistSqr)
                });
            }
        }
    }
}
