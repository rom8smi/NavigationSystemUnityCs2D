using System.Collections.Generic;

namespace Rts
{
    public static class MazeGenerator
    {
        public const int SIDE_LEFT = 0;
        public const int SIDE_RIGHT = 1;
        public const int SIDE_BOTTOM = 2;
        public const int SIDE_TOP = 3;

        public static void GenerateRandomizedDfs(
            int cols,
            int rows,
            ulong seed,
            int startCol,
            int startRow,
            MazeGrid outGrid)
        {
            outGrid.Initialize(cols, rows);
            if (cols <= 0 || rows <= 0)
            {
                return;
            }

            int cellCount = cols * rows;
            List<byte> visited = new List<byte>();
            visited.Resize(cellCount);
            for (int i = 0; i < cellCount; i++)
            {
                visited[i] = 0;
            }

            ManualRandom mazeRandom = new ManualRandom();
            mazeRandom.SetSeed(seed);

            int clampedStartCol = MathUtils.Clamp(startCol, 0, cols - 1);
            int clampedStartRow = MathUtils.Clamp(startRow, 0, rows - 1);

            List<int> stackCol = new List<int>();
            List<int> stackRow = new List<int>();
            visited[clampedStartRow * cols + clampedStartCol] = 1;
            stackCol.Add(clampedStartCol);
            stackRow.Add(clampedStartRow);

            int dfsSteps = 0;
            int maxDfsSteps = cellCount * 4 + 64;
            int[] neighborCol = new int[4];
            int[] neighborRow = new int[4];
            int[] neighborDir = new int[4];

            while (stackCol.Count > 0 && dfsSteps < maxDfsSteps)
            {
                dfsSteps++;
                int topIndex = stackCol.Count - 1;
                int c = stackCol[topIndex];
                int r = stackRow[topIndex];

                int neighborCount = 0;

                if (c > 0 && visited[r * cols + (c - 1)] == 0)
                {
                    neighborCol[neighborCount] = c - 1;
                    neighborRow[neighborCount] = r;
                    neighborDir[neighborCount] = 0;
                    neighborCount++;
                }
                if (c + 1 < cols && visited[r * cols + (c + 1)] == 0)
                {
                    neighborCol[neighborCount] = c + 1;
                    neighborRow[neighborCount] = r;
                    neighborDir[neighborCount] = 1;
                    neighborCount++;
                }
                if (r > 0 && visited[(r - 1) * cols + c] == 0)
                {
                    neighborCol[neighborCount] = c;
                    neighborRow[neighborCount] = r - 1;
                    neighborDir[neighborCount] = 2;
                    neighborCount++;
                }
                if (r + 1 < rows && visited[(r + 1) * cols + c] == 0)
                {
                    neighborCol[neighborCount] = c;
                    neighborRow[neighborCount] = r + 1;
                    neighborDir[neighborCount] = 3;
                    neighborCount++;
                }

                if (neighborCount > 0)
                {
                    int pick = mazeRandom.NextInt(0, neighborCount - 1);
                    int nextCol = neighborCol[pick];
                    int nextRow = neighborRow[pick];
                    int dir = neighborDir[pick];

                    if (dir == 0)
                    {
                        outGrid.SetVerticalWall(c, r, false);
                    }
                    else if (dir == 1)
                    {
                        outGrid.SetVerticalWall(c + 1, r, false);
                    }
                    else if (dir == 2)
                    {
                        outGrid.SetHorizontalWall(c, r, false);
                    }
                    else
                    {
                        outGrid.SetHorizontalWall(c, r + 1, false);
                    }

                    visited[nextRow * cols + nextCol] = 1;
                    stackCol.Add(nextCol);
                    stackRow.Add(nextRow);
                }
                else
                {
                    stackCol.RemoveAt(stackCol.Count - 1);
                    stackRow.RemoveAt(stackRow.Count - 1);
                }
            }

            if (dfsSteps >= maxDfsSteps)
            {
                Debug.Log("MazeGenerator::GenerateRandomizedDfs DFS step limit reached");
            }
        }

        public static void OpenPerimeterExit(
            MazeGrid grid,
            int side,
            int index)
        {
            if (side == SIDE_LEFT)
            {
                grid.SetVerticalWall(0, index, false);
            }
            else if (side == SIDE_RIGHT)
            {
                grid.SetVerticalWall(grid.cols, index, false);
            }
            else if (side == SIDE_BOTTOM)
            {
                grid.SetHorizontalWall(index, 0, false);
            }
            else if (side == SIDE_TOP)
            {
                grid.SetHorizontalWall(index, grid.rows, false);
            }
        }

        public static void BuildMergedWallRectangles(
            MazeGrid grid,
            Float2 origin,
            float cellPitch,
            float wallThickness,
            List<MazeWallRectangle> outRectangles)
        {
            outRectangles.Clear();
            int cols = grid.cols;
            int rows = grid.rows;
            if (cols <= 0 || rows <= 0)
            {
                return;
            }

            float halfThickness = 0.5f * wallThickness;

            // Merge contiguous horizontal wall runs
            int maxHSteps = cols * 2 + 16;
            for (int r = 0; r <= rows; r++)
            {
                int c = 0;
                int hSteps = 0;
                while (c < cols && hSteps < maxHSteps)
                {
                    hSteps++;
                    if (!grid.HasHorizontalWall(c, r))
                    {
                        c++;
                    }
                    else
                    {
                        int runStart = c;
                        int runSteps = 0;
                        while (c < cols && grid.HasHorizontalWall(c, r) && runSteps < maxHSteps)
                        {
                            c++;
                            runSteps++;
                        }
                        if (runSteps >= maxHSteps)
                        {
                            Debug.Log("MazeGenerator::BuildMergedWallRectangles horizontal wall run step limit reached");
                        }
                        int runEnd = c;
                        float x0 = origin.x + (float)runStart * cellPitch - halfThickness;
                        float x1 = origin.x + (float)runEnd * cellPitch + halfThickness;
                        float y = origin.y + (float)r * cellPitch;
                        outRectangles.Add(new MazeWallRectangle
                        {
                            center = new Float2(0.5f * (x0 + x1), y),
                            size = new Float2(x1 - x0, wallThickness)
                        });
                    }
                }
                if (hSteps >= maxHSteps)
                {
                    Debug.Log("MazeGenerator::BuildMergedWallRectangles horizontal wall scan step limit reached");
                }
            }

            // Merge contiguous vertical wall runs, trimming ends that meet a horizontal wall to avoid Z-fighting
            int maxVSteps = rows * 2 + 16;
            for (int c = 0; c <= cols; c++)
            {
                int r = 0;
                int vSteps = 0;
                while (r < rows && vSteps < maxVSteps)
                {
                    vSteps++;
                    if (!grid.HasVerticalWall(c, r))
                    {
                        r++;
                    }
                    else
                    {
                        int runStart = r;
                        int runSteps = 0;
                        while (r < rows && grid.HasVerticalWall(c, r) && runSteps < maxVSteps)
                        {
                            r++;
                            runSteps++;
                        }
                        if (runSteps >= maxVSteps)
                        {
                            Debug.Log("MazeGenerator::BuildMergedWallRectangles vertical wall run step limit reached");
                        }
                        int runEnd = r;

                        bool startHasHorizontal =
                            grid.HasHorizontalWall(c - 1, runStart) ||
                            grid.HasHorizontalWall(c, runStart);
                        bool endHasHorizontal =
                            grid.HasHorizontalWall(c - 1, runEnd) ||
                            grid.HasHorizontalWall(c, runEnd);

                        float y0 = origin.y + (float)runStart * cellPitch +
                                   (startHasHorizontal ? halfThickness : -halfThickness);
                        float y1 = origin.y + (float)runEnd * cellPitch -
                                   (endHasHorizontal ? halfThickness : -halfThickness);

                        if (y1 > y0 + 0.05f)
                        {
                            float x = origin.x + (float)c * cellPitch;
                            outRectangles.Add(new MazeWallRectangle
                            {
                                center = new Float2(x, 0.5f * (y0 + y1)),
                                size = new Float2(wallThickness, y1 - y0)
                            });
                        }
                    }
                }
                if (vSteps >= maxVSteps)
                {
                    Debug.Log("MazeGenerator::BuildMergedWallRectangles vertical wall scan step limit reached");
                }
            }
        }
    }
}
