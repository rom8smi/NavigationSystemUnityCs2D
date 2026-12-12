using System.Collections.Generic;

namespace GenericCode
{
    public static class QuickSelect
    {
        public static void NthElementByAxis(
            List<int> indices,
            List<float> coordinates,
            int dimensions,
            int axis,
            int startIndex,
            int nthIndex,
            int endIndex)
        {
            if (startIndex >= endIndex || nthIndex < startIndex || nthIndex > endIndex)
            {
                return;
            }

            int rangeSize = endIndex - startIndex + 1;
            int logSize = 0;
            int tempSize = rangeSize;
            while (tempSize > 1)
            {
                tempSize = tempSize >> 1;
                logSize++;
            }

            int depthLimit = 2 * logSize + 2;
            int left = startIndex;
            int right = endIndex;

            while (left < right)
            {
                if (right - left <= 16)
                {
                    InsertionSortByAxis(indices, coordinates, dimensions, axis, left, right);
                    return;
                }

                if (depthLimit == 0)
                {
                    HeapSortByAxis(indices, coordinates, dimensions, axis, left, right);
                    return;
                }

                depthLimit--;

                int mid = left + (right - left) / 2;
                int pivotSlot = MedianOfThreeIndex(indices, coordinates, dimensions, axis, left, mid, right);
                float pivotValue = coordinates[indices[pivotSlot] * dimensions + axis];

                int lowerBound = left;
                int scanIndex = left;
                int upperBound = right;

                while (scanIndex <= upperBound)
                {
                    float currentValue = coordinates[indices[scanIndex] * dimensions + axis];
                    if (currentValue < pivotValue)
                    {
                        int tempIndex = indices[lowerBound];
                        indices[lowerBound] = indices[scanIndex];
                        indices[scanIndex] = tempIndex;
                        lowerBound++;
                        scanIndex++;
                    }
                    else if (currentValue > pivotValue)
                    {
                        int tempIndex = indices[scanIndex];
                        indices[scanIndex] = indices[upperBound];
                        indices[upperBound] = tempIndex;
                        upperBound--;
                    }
                    else
                    {
                        scanIndex++;
                    }
                }

                if (nthIndex < lowerBound)
                {
                    right = lowerBound - 1;
                }
                else if (nthIndex > upperBound)
                {
                    left = upperBound + 1;
                }
                else
                {
                    return;
                }
            }
        }

        public static void InsertionSortByAxis(
            List<int> indices,
            List<float> coordinates,
            int dimensions,
            int axis,
            int startIndex,
            int endIndex)
        {
            for (int i = startIndex + 1; i <= endIndex; i++)
            {
                int keyIndex = indices[i];
                float keyValue = coordinates[keyIndex * dimensions + axis];
                int j = i - 1;

                while (j >= startIndex && coordinates[indices[j] * dimensions + axis] > keyValue)
                {
                    indices[j + 1] = indices[j];
                    j--;
                }

                indices[j + 1] = keyIndex;
            }
        }

        public static void HeapSortByAxis(
            List<int> indices,
            List<float> coordinates,
            int dimensions,
            int axis,
            int startIndex,
            int endIndex)
        {
            int count = endIndex - startIndex + 1;
            if (count <= 1)
            {
                return;
            }

            for (int offset = count / 2 - 1; offset >= 0; offset--)
            {
                SiftDownByAxis(indices, coordinates, dimensions, axis, startIndex, count, offset);
            }

            for (int currentSize = count - 1; currentSize > 0; currentSize--)
            {
                int tempIndex = indices[startIndex];
                indices[startIndex] = indices[startIndex + currentSize];
                indices[startIndex + currentSize] = tempIndex;
                SiftDownByAxis(indices, coordinates, dimensions, axis, startIndex, currentSize, 0);
            }
        }

        public static void SiftDownByAxis(
            List<int> indices,
            List<float> coordinates,
            int dimensions,
            int axis,
            int baseIndex,
            int heapSize,
            int rootOffset)
        {
            if (rootOffset < 0 || heapSize <= 1)
            {
                return;
            }

            int currentOffset = rootOffset;
            int maxParentOffset = (heapSize - 2) / 2;

            while (currentOffset <= maxParentOffset)
            {
                int leftOffset = 2 * currentOffset + 1;

                int largestOffset = currentOffset;
                float largestValue = coordinates[indices[baseIndex + largestOffset] * dimensions + axis];

                float leftValue = coordinates[indices[baseIndex + leftOffset] * dimensions + axis];
                if (leftValue > largestValue)
                {
                    largestOffset = leftOffset;
                    largestValue = leftValue;
                }

                int rightOffset = leftOffset + 1;
                if (rightOffset < heapSize)
                {
                    float rightValue = coordinates[indices[baseIndex + rightOffset] * dimensions + axis];
                    if (rightValue > largestValue)
                    {
                        largestOffset = rightOffset;
                    }
                }

                if (largestOffset == currentOffset)
                {
                    return;
                }

                int tempIndex = indices[baseIndex + currentOffset];
                indices[baseIndex + currentOffset] = indices[baseIndex + largestOffset];
                indices[baseIndex + largestOffset] = tempIndex;
                currentOffset = largestOffset;
            }
        }

        public static int MedianOfThreeIndex(
            List<int> indices,
            List<float> coordinates,
            int dimensions,
            int axis,
            int leftIndex,
            int midIndex,
            int rightIndex)
        {
            float leftValue = coordinates[indices[leftIndex] * dimensions + axis];
            float midValue = coordinates[indices[midIndex] * dimensions + axis];
            float rightValue = coordinates[indices[rightIndex] * dimensions + axis];

            if (leftValue > midValue)
            {
                if (midValue > rightValue)
                {
                    return midIndex;
                }

                if (leftValue > rightValue)
                {
                    return rightIndex;
                }

                return leftIndex;
            }
            else
            {
                if (leftValue > rightValue)
                {
                    return leftIndex;
                }

                if (midValue > rightValue)
                {
                    return rightIndex;
                }

                return midIndex;
            }
        }
    }
}
