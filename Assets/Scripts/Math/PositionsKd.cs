using System.Collections.Generic;

namespace Rts
{
    public class PositionsKd
    {
        public List<float> coordinates;
        public int dimensions;

        public PositionsKd()
        {
            coordinates = new List<float>();
            dimensions = 0;
        }

        public PositionsKd(int pointDimensions)
        {
            coordinates = new List<float>();
            dimensions = pointDimensions;
        }

        public int Count()
        {
            if (dimensions <= 0)
            {
                return 0;
            }
            return coordinates.Count / dimensions;
        }

        public void Clear()
        {
            coordinates.Clear();
        }

        public void Reserve(int pointsCount)
        {
            if (dimensions > 0)
            {
                int requiredCapacity = pointsCount * dimensions;
                if (coordinates.Capacity < requiredCapacity)
                {
                    coordinates.Capacity = requiredCapacity;
                }
            }
        }

        public void Resize(int pointsCount)
        {
            if (dimensions > 0)
            {
                coordinates.Resize(pointsCount * dimensions);
            }
        }

        public void AddFloat2(Float2 point)
        {
            coordinates.Add(point.x);
            coordinates.Add(point.y);
        }

        public void SetFloat2(int index, Float2 point)
        {
            int offset = index * dimensions;
            coordinates[offset] = point.x;
            coordinates[offset + 1] = point.y;
        }

        public Float2 GetFloat2(int index)
        {
            int offset = index * dimensions;
            return new Float2(coordinates[offset], coordinates[offset + 1]);
        }

        public void CopyPoint(int destinationIndex, int sourceIndex)
        {
            int destinationOffset = destinationIndex * dimensions;
            int sourceOffset = sourceIndex * dimensions;
            for (int dimensionIndex = 0; dimensionIndex < dimensions; dimensionIndex++)
            {
                coordinates[destinationOffset + dimensionIndex] = coordinates[sourceOffset + dimensionIndex];
            }
        }

        public void EraseFrom(int startPointIndex)
        {
            if (dimensions <= 0 || startPointIndex < 0)
            {
                return;
            }
            int offset = startPointIndex * dimensions;
            if (offset < coordinates.Count)
            {
                coordinates.RemoveRange(offset, coordinates.Count - offset);
            }
        }
    }
}
