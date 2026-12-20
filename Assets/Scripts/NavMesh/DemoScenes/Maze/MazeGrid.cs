using System.Collections.Generic;

namespace Rts
{
    public class MazeGrid
    {
        public int cols;
        public int rows;
        public List<byte> verticalWalls;
        public List<byte> horizontalWalls;

        public MazeGrid()
        {
            cols = 0;
            rows = 0;
            verticalWalls = new List<byte>();
            horizontalWalls = new List<byte>();
        }

        public void Initialize(int pCols, int pRows)
        {
            cols = pCols > 0 ? pCols : 0;
            rows = pRows > 0 ? pRows : 0;

            int verticalCount = (cols + 1) * rows;
            verticalWalls.Resize(verticalCount);
            for (int i = 0; i < verticalCount; i++)
            {
                verticalWalls[i] = 1;
            }

            int horizontalCount = cols * (rows + 1);
            horizontalWalls.Resize(horizontalCount);
            for (int i = 0; i < horizontalCount; i++)
            {
                horizontalWalls[i] = 1;
            }
        }

        public bool HasVerticalWall(int col, int row)
        {
            if (col < 0 || col > cols || row < 0 || row >= rows)
            {
                return false;
            }
            return verticalWalls[row * (cols + 1) + col] != 0;
        }

        public bool HasHorizontalWall(int col, int row)
        {
            if (col < 0 || col >= cols || row < 0 || row > rows)
            {
                return false;
            }
            return horizontalWalls[row * cols + col] != 0;
        }

        public void SetVerticalWall(int col, int row, bool enabled)
        {
            if (col >= 0 && col <= cols && row >= 0 && row < rows)
            {
                verticalWalls[row * (cols + 1) + col] = enabled ? (byte)1 : (byte)0;
            }
        }

        public void SetHorizontalWall(int col, int row, bool enabled)
        {
            if (col >= 0 && col < cols && row >= 0 && row <= rows)
            {
                horizontalWalls[row * cols + col] = enabled ? (byte)1 : (byte)0;
            }
        }
    }
}
