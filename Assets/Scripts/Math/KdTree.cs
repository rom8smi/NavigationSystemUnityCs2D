using System.Collections.Generic;

namespace Rts
{
    public class KdTree
    {
        public int dimensions;
        public int size;
        public int leafSize;

        public List<KdTreeNode> nodes;
        public List<float> leafCoordinates;
        public List<int> leafIndices;

        public List<int> workIndices;
        public List<float> inputCoordinates;
        public List<float> minBoundsBuffer;
        public List<float> maxBoundsBuffer;

        readonly int[] stackNodes = new int[64];
        readonly float[] stackSquaredPlaneDistances = new float[64];
        readonly List<float> bestSquaredDistances = new List<float>();
        readonly List<int> bestIndices = new List<int>();
        readonly List<float> ballSquaredDistances = new List<float>();
        readonly List<float> queryBuffer2 = new List<float>(2);

        public KdTree()
        {
            dimensions = 0;
            size = 0;
            leafSize = 16;

            nodes = new List<KdTreeNode>();
            leafCoordinates = new List<float>();
            leafIndices = new List<int>();
            workIndices = new List<int>();
            inputCoordinates = new List<float>();
            minBoundsBuffer = new List<float>();
            maxBoundsBuffer = new List<float>();
            queryBuffer2.Add(0.0f);
            queryBuffer2.Add(0.0f);
        }

        public void MakeFromPoints2D(List<Float2> points)
        {
            int pointsCount = points.Count;
            inputCoordinates.Resize(pointsCount * 2);

            for (int i = 0; i < pointsCount; i++)
            {
                int coordinateOffset = i * 2;
                inputCoordinates[coordinateOffset] = points[i].x;
                inputCoordinates[coordinateOffset + 1] = points[i].y;
            }

            MakeFromCoordinates(inputCoordinates, 2);
        }

        public void MakeFromPoints2D(Float2[] points)
        {
            int pointsCount = points.Length;
            inputCoordinates.Resize(pointsCount * 2);

            for (int i = 0; i < pointsCount; i++)
            {
                int coordinateOffset = i * 2;
                inputCoordinates[coordinateOffset] = points[i].x;
                inputCoordinates[coordinateOffset + 1] = points[i].y;
            }

            MakeFromCoordinates(inputCoordinates, 2);
        }

        public void MakeFromCoordinates(List<float> coordinates, int pointDimensions)
        {
            dimensions = pointDimensions;
            nodes.Clear();
            leafCoordinates.Clear();
            leafIndices.Clear();

            if (pointDimensions <= 0 || coordinates.Count == 0)
            {
                size = 0;
                return;
            }

            int coordinatesCount = coordinates.Count;
            size = coordinatesCount / pointDimensions;
            if (size == 0)
            {
                return;
            }

            workIndices.Resize(size);
            for (int i = 0; i < size; i++)
            {
                workIndices[i] = i;
            }

            minBoundsBuffer.Resize(dimensions);
            maxBoundsBuffer.Resize(dimensions);

            if (leafIndices.Capacity < size)
            {
                leafIndices.Capacity = size;
            }
            int requiredCoordinatesCapacity = size * dimensions;
            if (leafCoordinates.Capacity < requiredCoordinatesCapacity)
            {
                leafCoordinates.Capacity = requiredCoordinatesCapacity;
            }
            int requiredNodesCapacity = (size / leafSize) * 4 + 8;
            if (nodes.Capacity < requiredNodesCapacity)
            {
                nodes.Capacity = requiredNodesCapacity;
            }

            BuildNode(coordinates, 0, size - 1, 0);
        }

        public int FindWidestAxis(List<float> coordinates, int startIndex, int endIndex)
        {
            if (dimensions == 2)
            {
                int firstOffset = workIndices[startIndex] * 2;
                float minX = coordinates[firstOffset];
                float maxX = minX;
                float minY = coordinates[firstOffset + 1];
                float maxY = minY;

                for (int i = startIndex + 1; i <= endIndex; i++)
                {
                    int offset = workIndices[i] * 2;
                    float x = coordinates[offset];
                    float y = coordinates[offset + 1];

                    if (x < minX)
                    {
                        minX = x;
                    }
                    else if (x > maxX)
                    {
                        maxX = x;
                    }

                    if (y < minY)
                    {
                        minY = y;
                    }
                    else if (y > maxY)
                    {
                        maxY = y;
                    }
                }

                return (maxY - minY) > (maxX - minX) ? 1 : 0;
            }
            else if (dimensions == 3)
            {
                int firstOffset = workIndices[startIndex] * 3;
                float minX = coordinates[firstOffset];
                float maxX = minX;
                float minY = coordinates[firstOffset + 1];
                float maxY = minY;
                float minZ = coordinates[firstOffset + 2];
                float maxZ = minZ;

                for (int i = startIndex + 1; i <= endIndex; i++)
                {
                    int offset = workIndices[i] * 3;
                    float x = coordinates[offset];
                    float y = coordinates[offset + 1];
                    float z = coordinates[offset + 2];

                    if (x < minX)
                    {
                        minX = x;
                    }
                    else if (x > maxX)
                    {
                        maxX = x;
                    }

                    if (y < minY)
                    {
                        minY = y;
                    }
                    else if (y > maxY)
                    {
                        maxY = y;
                    }

                    if (z < minZ)
                    {
                        minZ = z;
                    }
                    else if (z > maxZ)
                    {
                        maxZ = z;
                    }
                }

                float spanX = maxX - minX;
                float spanY = maxY - minY;
                float spanZ = maxZ - minZ;

                int bestAxis = 0;
                float bestSpan = spanX;
                if (spanY > bestSpan)
                {
                    bestAxis = 1;
                    bestSpan = spanY;
                }
                if (spanZ > bestSpan)
                {
                    bestAxis = 2;
                }
                return bestAxis;
            }
            else
            {
                int firstOffset = workIndices[startIndex] * dimensions;
                for (int dimensionIndex = 0; dimensionIndex < dimensions; dimensionIndex++)
                {
                    float value = coordinates[firstOffset + dimensionIndex];
                    minBoundsBuffer[dimensionIndex] = value;
                    maxBoundsBuffer[dimensionIndex] = value;
                }

                for (int i = startIndex + 1; i <= endIndex; i++)
                {
                    int offset = workIndices[i] * dimensions;
                    for (int dimensionIndex = 0; dimensionIndex < dimensions; dimensionIndex++)
                    {
                        float value = coordinates[offset + dimensionIndex];
                        if (value < minBoundsBuffer[dimensionIndex])
                        {
                            minBoundsBuffer[dimensionIndex] = value;
                        }
                        else if (value > maxBoundsBuffer[dimensionIndex])
                        {
                            maxBoundsBuffer[dimensionIndex] = value;
                        }
                    }
                }

                int bestAxis = 0;
                float bestSpan = maxBoundsBuffer[0] - minBoundsBuffer[0];
                for (int dimensionIndex = 1; dimensionIndex < dimensions; dimensionIndex++)
                {
                    float span = maxBoundsBuffer[dimensionIndex] - minBoundsBuffer[dimensionIndex];
                    if (span > bestSpan)
                    {
                        bestSpan = span;
                        bestAxis = dimensionIndex;
                    }
                }
                return bestAxis;
            }
        }

        public int BuildNode(List<float> coordinates, int startIndex, int endIndex, int depth)
        {
            int count = endIndex - startIndex + 1;

            if (count <= leafSize || depth >= 63)
            {
                int leafStart = leafIndices.Count;

                if (dimensions == 2)
                {
                    for (int i = startIndex; i <= endIndex; i++)
                    {
                        int originalIndex = workIndices[i];
                        int sourceOffset = originalIndex * 2;
                        leafIndices.Add(originalIndex);
                        leafCoordinates.Add(coordinates[sourceOffset]);
                        leafCoordinates.Add(coordinates[sourceOffset + 1]);
                    }
                }
                else if (dimensions == 3)
                {
                    for (int i = startIndex; i <= endIndex; i++)
                    {
                        int originalIndex = workIndices[i];
                        int sourceOffset = originalIndex * 3;
                        leafIndices.Add(originalIndex);
                        leafCoordinates.Add(coordinates[sourceOffset]);
                        leafCoordinates.Add(coordinates[sourceOffset + 1]);
                        leafCoordinates.Add(coordinates[sourceOffset + 2]);
                    }
                }
                else
                {
                    for (int i = startIndex; i <= endIndex; i++)
                    {
                        int originalIndex = workIndices[i];
                        int sourceOffset = originalIndex * dimensions;
                        leafIndices.Add(originalIndex);
                        for (int dimensionIndex = 0; dimensionIndex < dimensions; dimensionIndex++)
                        {
                            leafCoordinates.Add(coordinates[sourceOffset + dimensionIndex]);
                        }
                    }
                }

                int leafNodeIndex = nodes.Count;
                nodes.Add(new KdTreeNode
                {
                    splitValue = 0.0f,
                    axis = -1,
                    startOrRightChild = leafStart,
                    count = count
                });
                return leafNodeIndex;
            }

            int bestAxis = FindWidestAxis(coordinates, startIndex, endIndex);
            int mid = startIndex + (endIndex - startIndex) / 2;
            QuickSelect.NthElementByAxis(workIndices, coordinates, dimensions, bestAxis, startIndex, mid, endIndex);

            float splitValue = coordinates[workIndices[mid] * dimensions + bestAxis];
            int nodeIndex = nodes.Count;
            nodes.Add(new KdTreeNode
            {
                splitValue = splitValue,
                axis = bestAxis,
                startOrRightChild = -1,
                count = 0
            });

            BuildNode(coordinates, startIndex, mid, depth + 1);
            int rightChildIndex = BuildNode(coordinates, mid + 1, endIndex, depth + 1);
            KdTreeNode node = nodes[nodeIndex];
            node.startOrRightChild = rightChildIndex;
            nodes[nodeIndex] = node;

            return nodeIndex;
        }

        public bool TryFindNearest(Float2 query, out int neighbourIndex)
        {
            float squaredDistance;
            return TryFindNearest(query, out neighbourIndex, out squaredDistance);
        }

        public bool TryFindNearest(Float2 query, out int neighbourIndex, out float squaredDistance)
        {
            queryBuffer2[0] = query.x;
            queryBuffer2[1] = query.y;
            return TryFindNearestWithMaxIndex(queryBuffer2, size, out neighbourIndex, out squaredDistance);
        }

        public bool TryFindNearest(List<float> queryCoordinates, out int neighbourIndex)
        {
            float squaredDistance;
            return TryFindNearest(queryCoordinates, out neighbourIndex, out squaredDistance);
        }

        public bool TryFindNearest(List<float> queryCoordinates, out int neighbourIndex, out float squaredDistance)
        {
            return TryFindNearestWithMaxIndex(queryCoordinates, size, out neighbourIndex, out squaredDistance);
        }

        public bool TryFindNearestWithMaxIndex(Float2 query, int maxIndex, out int neighbourIndex)
        {
            float squaredDistance;
            return TryFindNearestWithMaxIndex(query, maxIndex, out neighbourIndex, out squaredDistance);
        }

        public bool TryFindNearestWithMaxIndex(Float2 query, int maxIndex, out int neighbourIndex, out float squaredDistance)
        {
            queryBuffer2[0] = query.x;
            queryBuffer2[1] = query.y;
            return TryFindNearestWithMaxIndex(queryBuffer2, maxIndex, out neighbourIndex, out squaredDistance);
        }

        public bool TryFindNearestWithMaxIndex(List<float> queryCoordinates, int maxIndex, out int neighbourIndex)
        {
            float squaredDistance;
            return TryFindNearestWithMaxIndex(queryCoordinates, maxIndex, out neighbourIndex, out squaredDistance);
        }

        public bool TryFindNearestWithMaxIndex(List<float> queryCoordinates, int maxIndex, out int neighbourIndex, out float squaredDistance)
        {
            float bestSquaredDistance = MathUtils.FLOAT_MAX_VALUE;
            int bestIndex = -1;

            if (size == 0 || nodes.Count == 0 || queryCoordinates.Count < dimensions || maxIndex <= 0)
            {
                neighbourIndex = -1;
                squaredDistance = MathUtils.FLOAT_MAX_VALUE;
                return false;
            }

            bool checkMaxIndex = maxIndex < size;
            int stackSize = 0;
            int nodeIndex = 0;
            float currentMinimumSquaredDistance = 0.0f;
            bool hasNode = true;
            int nodesCount = nodes.Count;
            int maxIterations = nodesCount * 2 + 16;
            int iterations = 0;

            while (hasNode)
            {
                if (iterations >= maxIterations || nodeIndex < 0 || nodeIndex >= nodesCount)
                {
                    Debug.Log("KdTree.TryFindNearestWithMaxIndex traversal loop limit reached");
                    break;
                }
                iterations++;

                if (currentMinimumSquaredDistance >= bestSquaredDistance)
                {
                    if (stackSize > 0)
                    {
                        stackSize--;
                        nodeIndex = stackNodes[stackSize];
                        currentMinimumSquaredDistance = stackSquaredPlaneDistances[stackSize];
                    }
                    else
                    {
                        hasNode = false;
                    }
                }
                else
                {
                    KdTreeNode node = nodes[nodeIndex];
                    if (node.count > 0)
                    {
                        int start = node.startOrRightChild;
                        int end = start + node.count;

                        if (dimensions == 2)
                        {
                            float queryX = queryCoordinates[0];
                            float queryY = queryCoordinates[1];

                            for (int i = start; i < end; i++)
                            {
                                int candidateIndex = leafIndices[i];
                                if (!checkMaxIndex || candidateIndex < maxIndex)
                                {
                                    int coordinateOffset = i * 2;
                                    float dx = leafCoordinates[coordinateOffset] - queryX;
                                    float dy = leafCoordinates[coordinateOffset + 1] - queryY;
                                    float candidateSquaredDistance = dx * dx + dy * dy;

                                    if (candidateSquaredDistance < bestSquaredDistance)
                                    {
                                        bestSquaredDistance = candidateSquaredDistance;
                                        bestIndex = candidateIndex;
                                    }
                                }
                            }
                        }
                        else if (dimensions == 3)
                        {
                            float queryX = queryCoordinates[0];
                            float queryY = queryCoordinates[1];
                            float queryZ = queryCoordinates[2];

                            for (int i = start; i < end; i++)
                            {
                                int candidateIndex = leafIndices[i];
                                if (!checkMaxIndex || candidateIndex < maxIndex)
                                {
                                    int coordinateOffset = i * 3;
                                    float dx = leafCoordinates[coordinateOffset] - queryX;
                                    float dy = leafCoordinates[coordinateOffset + 1] - queryY;
                                    float dz = leafCoordinates[coordinateOffset + 2] - queryZ;
                                    float candidateSquaredDistance = dx * dx + dy * dy + dz * dz;

                                    if (candidateSquaredDistance < bestSquaredDistance)
                                    {
                                        bestSquaredDistance = candidateSquaredDistance;
                                        bestIndex = candidateIndex;
                                    }
                                }
                            }
                        }
                        else
                        {
                            for (int i = start; i < end; i++)
                            {
                                int candidateIndex = leafIndices[i];
                                if (!checkMaxIndex || candidateIndex < maxIndex)
                                {
                                    int coordinateOffset = i * dimensions;
                                    float candidateSquaredDistance = 0.0f;

                                    for (int dimensionIndex = 0; dimensionIndex < dimensions; dimensionIndex++)
                                    {
                                        float difference = leafCoordinates[coordinateOffset + dimensionIndex] - queryCoordinates[dimensionIndex];
                                        candidateSquaredDistance += difference * difference;
                                    }

                                    if (candidateSquaredDistance < bestSquaredDistance)
                                    {
                                        bestSquaredDistance = candidateSquaredDistance;
                                        bestIndex = candidateIndex;
                                    }
                                }
                            }
                        }

                        if (stackSize > 0)
                        {
                            stackSize--;
                            nodeIndex = stackNodes[stackSize];
                            currentMinimumSquaredDistance = stackSquaredPlaneDistances[stackSize];
                        }
                        else
                        {
                            hasNode = false;
                        }
                    }
                    else
                    {
                        float planeDistance = queryCoordinates[node.axis] - node.splitValue;
                        float squaredPlaneDistance = planeDistance * planeDistance;

                        int nearChild = nodeIndex + 1;
                        int farChild = node.startOrRightChild;
                        if (planeDistance > 0.0f)
                        {
                            nearChild = node.startOrRightChild;
                            farChild = nodeIndex + 1;
                        }

                        if (squaredPlaneDistance < bestSquaredDistance)
                        {
                            if (stackSize < stackNodes.Length)
                            {
                                stackNodes[stackSize] = farChild;
                                stackSquaredPlaneDistances[stackSize] = squaredPlaneDistance;
                                stackSize++;
                            }
                            else
                            {
                                Debug.Log("KdTree.TryFindNearestWithMaxIndex traversal stack limit reached");
                            }
                        }

                        nodeIndex = nearChild;
                        currentMinimumSquaredDistance = 0.0f;
                    }
                }
            }

            neighbourIndex = bestIndex;
            squaredDistance = bestSquaredDistance;
            return bestIndex != -1;
        }

        public void FindNearestsK(Float2 query, int k, List<int> neighbours)
        {
            queryBuffer2[0] = query.x;
            queryBuffer2[1] = query.y;
            FindNearestsK(queryBuffer2, k, neighbours);
        }

        public void FindNearestsK(List<float> queryCoordinates, int k, List<int> neighbours)
        {
            if (k <= 0 || size == 0 || nodes.Count == 0 || queryCoordinates.Count < dimensions)
            {
                return;
            }

            if (k > size)
            {
                k = size;
            }

            bestSquaredDistances.Clear();
            bestIndices.Clear();
            if (bestSquaredDistances.Capacity < k)
            {
                bestSquaredDistances.Capacity = k;
            }
            if (bestIndices.Capacity < k)
            {
                bestIndices.Capacity = k;
            }

            int stackSize = 0;
            int nodeIndex = 0;
            float currentMinimumSquaredDistance = 0.0f;
            bool hasNode = true;
            int nodesCount = nodes.Count;
            int maxIterations = nodesCount * 2 + 16;
            int iterations = 0;

            while (hasNode)
            {
                if (iterations >= maxIterations || nodeIndex < 0 || nodeIndex >= nodesCount)
                {
                    Debug.Log("KdTree.FindNearestsK traversal loop limit reached");
                    break;
                }
                iterations++;

                int currentBestCount = bestSquaredDistances.Count;
                if (currentBestCount == k && currentMinimumSquaredDistance >= bestSquaredDistances[k - 1])
                {
                    if (stackSize > 0)
                    {
                        stackSize--;
                        nodeIndex = stackNodes[stackSize];
                        currentMinimumSquaredDistance = stackSquaredPlaneDistances[stackSize];
                    }
                    else
                    {
                        hasNode = false;
                    }
                }
                else
                {
                    KdTreeNode node = nodes[nodeIndex];
                    if (node.count > 0)
                    {
                        int start = node.startOrRightChild;
                        int end = start + node.count;

                        for (int i = start; i < end; i++)
                        {
                            float squaredDistance = 0.0f;
                            if (dimensions == 2)
                            {
                                int coordinateOffset = i * 2;
                                float dx = leafCoordinates[coordinateOffset] - queryCoordinates[0];
                                float dy = leafCoordinates[coordinateOffset + 1] - queryCoordinates[1];
                                squaredDistance = dx * dx + dy * dy;
                            }
                            else if (dimensions == 3)
                            {
                                int coordinateOffset = i * 3;
                                float dx = leafCoordinates[coordinateOffset] - queryCoordinates[0];
                                float dy = leafCoordinates[coordinateOffset + 1] - queryCoordinates[1];
                                float dz = leafCoordinates[coordinateOffset + 2] - queryCoordinates[2];
                                squaredDistance = dx * dx + dy * dy + dz * dz;
                            }
                            else
                            {
                                int coordinateOffset = i * dimensions;
                                for (int dimensionIndex = 0; dimensionIndex < dimensions; dimensionIndex++)
                                {
                                    float difference = leafCoordinates[coordinateOffset + dimensionIndex] - queryCoordinates[dimensionIndex];
                                    squaredDistance += difference * difference;
                                }
                            }

                            int bestCount = bestSquaredDistances.Count;
                            int insertIndex = -1;

                            if (bestCount < k)
                            {
                                bestIndices.Add(leafIndices[i]);
                                bestSquaredDistances.Add(squaredDistance);
                                insertIndex = bestCount;
                            }
                            else if (squaredDistance < bestSquaredDistances[k - 1])
                            {
                                insertIndex = k - 1;
                            }

                            if (insertIndex > -1)
                            {
                                int candidateIndex = leafIndices[i];
                                while (insertIndex > 0 && bestSquaredDistances[insertIndex - 1] > squaredDistance)
                                {
                                    bestSquaredDistances[insertIndex] = bestSquaredDistances[insertIndex - 1];
                                    bestIndices[insertIndex] = bestIndices[insertIndex - 1];
                                    insertIndex--;
                                }

                                bestSquaredDistances[insertIndex] = squaredDistance;
                                bestIndices[insertIndex] = candidateIndex;
                            }
                        }

                        if (stackSize > 0)
                        {
                            stackSize--;
                            nodeIndex = stackNodes[stackSize];
                            currentMinimumSquaredDistance = stackSquaredPlaneDistances[stackSize];
                        }
                        else
                        {
                            hasNode = false;
                        }
                    }
                    else
                    {
                        float planeDistance = queryCoordinates[node.axis] - node.splitValue;
                        float squaredPlaneDistance = planeDistance * planeDistance;

                        int nearChild = nodeIndex + 1;
                        int farChild = node.startOrRightChild;
                        if (planeDistance > 0.0f)
                        {
                            nearChild = node.startOrRightChild;
                            farChild = nodeIndex + 1;
                        }

                        int updatedCount = bestSquaredDistances.Count;
                        if (updatedCount < k || squaredPlaneDistance < bestSquaredDistances[k - 1])
                        {
                            if (stackSize < stackNodes.Length)
                            {
                                stackNodes[stackSize] = farChild;
                                stackSquaredPlaneDistances[stackSize] = squaredPlaneDistance;
                                stackSize++;
                            }
                            else
                            {
                                Debug.Log("KdTree.FindNearestsK traversal stack limit reached");
                            }
                        }

                        nodeIndex = nearChild;
                        currentMinimumSquaredDistance = 0.0f;
                    }
                }
            }

            int finalCount = bestIndices.Count;
            for (int i = 0; i < finalCount; i++)
            {
                neighbours.Add(bestIndices[i]);
            }
        }

        public void FindNearestsBall(Float2 query, float radius, List<int> neighbours)
        {
            queryBuffer2[0] = query.x;
            queryBuffer2[1] = query.y;
            FindNearestsBallInner(queryBuffer2, radius, false, neighbours, ballSquaredDistances);
        }

        public void FindNearestsBall(List<float> queryCoordinates, float radius, List<int> neighbours)
        {
            FindNearestsBallInner(queryCoordinates, radius, false, neighbours, ballSquaredDistances);
        }

        public void FindNearestsBallSort(Float2 query, float radius, List<int> neighbours)
        {
            queryBuffer2[0] = query.x;
            queryBuffer2[1] = query.y;
            FindNearestsBallSort(queryBuffer2, radius, neighbours);
        }

        public void FindNearestsBallSort(List<float> queryCoordinates, float radius, List<int> neighbours)
        {
            ballSquaredDistances.Clear();
            int startCount = neighbours.Count;
            FindNearestsBallInner(queryCoordinates, radius, true, neighbours, ballSquaredDistances);
            int addedCount = neighbours.Count - startCount;
            if (addedCount > 1 && startCount == 0)
            {
                HeapSort.Sort(neighbours, ballSquaredDistances, neighbours.Count);
            }
            else if (addedCount > 1)
            {
                bestIndices.Clear();
                for (int i = 0; i < addedCount; i++)
                {
                    bestIndices.Add(neighbours[startCount + i]);
                }
                HeapSort.Sort(bestIndices, ballSquaredDistances, addedCount);
                for (int i = 0; i < addedCount; i++)
                {
                    neighbours[startCount + i] = bestIndices[i];
                }
            }
        }

        public void FindNearestsBallInner(
            List<float> queryCoordinates,
            float radius,
            bool collectSquaredDistances,
            List<int> neighbours,
            List<float> squaredDistances)
        {
            if (size == 0 || nodes.Count == 0 || radius < 0.0f || queryCoordinates.Count < dimensions)
            {
                return;
            }

            float radiusSquared = radius * radius;
            int stackSize = 0;
            int nodeIndex = 0;
            bool hasNode = true;
            int nodesCount = nodes.Count;
            int maxIterations = nodesCount * 2 + 16;
            int iterations = 0;

            while (hasNode)
            {
                if (iterations >= maxIterations || nodeIndex < 0 || nodeIndex >= nodesCount)
                {
                    Debug.Log("KdTree.FindNearestsBallInner traversal loop limit reached");
                    break;
                }
                iterations++;

                KdTreeNode node = nodes[nodeIndex];
                if (node.count > 0)
                {
                    int start = node.startOrRightChild;
                    int end = start + node.count;

                    if (dimensions == 2)
                    {
                        float queryX = queryCoordinates[0];
                        float queryY = queryCoordinates[1];

                        for (int i = start; i < end; i++)
                        {
                            int coordinateOffset = i * 2;
                            float dx = leafCoordinates[coordinateOffset] - queryX;
                            float dy = leafCoordinates[coordinateOffset + 1] - queryY;
                            float squaredDistance = dx * dx + dy * dy;

                            if (squaredDistance <= radiusSquared)
                            {
                                neighbours.Add(leafIndices[i]);
                                if (collectSquaredDistances)
                                {
                                    squaredDistances.Add(squaredDistance);
                                }
                            }
                        }
                    }
                    else if (dimensions == 3)
                    {
                        float queryX = queryCoordinates[0];
                        float queryY = queryCoordinates[1];
                        float queryZ = queryCoordinates[2];

                        for (int i = start; i < end; i++)
                        {
                            int coordinateOffset = i * 3;
                            float dx = leafCoordinates[coordinateOffset] - queryX;
                            float dy = leafCoordinates[coordinateOffset + 1] - queryY;
                            float dz = leafCoordinates[coordinateOffset + 2] - queryZ;
                            float squaredDistance = dx * dx + dy * dy + dz * dz;

                            if (squaredDistance <= radiusSquared)
                            {
                                neighbours.Add(leafIndices[i]);
                                if (collectSquaredDistances)
                                {
                                    squaredDistances.Add(squaredDistance);
                                }
                            }
                        }
                    }
                    else
                    {
                        for (int i = start; i < end; i++)
                        {
                            int coordinateOffset = i * dimensions;
                            float squaredDistance = 0.0f;

                            for (int dimensionIndex = 0; dimensionIndex < dimensions; dimensionIndex++)
                            {
                                float difference = leafCoordinates[coordinateOffset + dimensionIndex] - queryCoordinates[dimensionIndex];
                                squaredDistance += difference * difference;
                            }

                            if (squaredDistance <= radiusSquared)
                            {
                                neighbours.Add(leafIndices[i]);
                                if (collectSquaredDistances)
                                {
                                    squaredDistances.Add(squaredDistance);
                                }
                            }
                        }
                    }

                    if (stackSize > 0)
                    {
                        stackSize--;
                        nodeIndex = stackNodes[stackSize];
                    }
                    else
                    {
                        hasNode = false;
                    }
                }
                else
                {
                    float planeDistance = queryCoordinates[node.axis] - node.splitValue;
                    float squaredPlaneDistance = planeDistance * planeDistance;

                    int nearChild = nodeIndex + 1;
                    int farChild = node.startOrRightChild;
                    if (planeDistance > 0.0f)
                    {
                        nearChild = node.startOrRightChild;
                        farChild = nodeIndex + 1;
                    }

                    if (squaredPlaneDistance <= radiusSquared)
                    {
                        if (stackSize < stackNodes.Length)
                        {
                            stackNodes[stackSize] = farChild;
                            stackSize++;
                        }
                        else
                        {
                            Debug.Log("KdTree.FindNearestsBallInner traversal stack limit reached");
                        }
                    }

                    nodeIndex = nearChild;
                }
            }
        }

        public void Clear()
        {
            size = 0;
            nodes.Clear();
            leafCoordinates.Clear();
            leafIndices.Clear();
        }
    }
}
