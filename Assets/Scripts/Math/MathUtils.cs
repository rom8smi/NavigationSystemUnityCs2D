namespace Rts
{
    public static class MathUtils
    {
        public const float PI = 3.14159265f;
        public const float TAU = 6.28318531f;
        public const int INT_MIN_VALUE = int.MinValue;
        public const int INT_MAX_VALUE = int.MaxValue;
        public const float FLOAT_MIN_VALUE = float.MinValue;
        public const float FLOAT_MAX_VALUE = float.MaxValue;
        public const float FLOAT_EPSILON = 1.192092896e-07f;
        public const double DOUBLE_MIN_VALUE = double.MinValue;
        public const double DOUBLE_MAX_VALUE = double.MaxValue;
        public const double DOUBLE_EPSILON = 2.220446049250313081e-16;

        public static float Interpolate(float x, float x0, float x1, float y0, float y1)
        {
            return y0 + (y1 - y0) * (x - x0) / (x1 - x0);
        }

        public static float InterpolateClamped(float x, float x0, float x1, float y0, float y1)
        {
            float y = y0 + (y1 - y0) * (x - x0) / (x1 - x0);

            if (y0 < y1)
            {
                if (y < y0)
                {
                    y = y0;
                }
                if (y > y1)
                {
                    y = y1;
                }
            }
            else if (y0 > y1)
            {
                if (y > y0)
                {
                    y = y0;
                }
                if (y < y1)
                {
                    y = y1;
                }
            }

            return y;
        }

        public static int Clamp(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }
            if (value > max)
            {
                return max;
            }
            return value;
        }

        public static float Clamp(float value, float min, float max)
        {
            if (value < min)
            {
                return min;
            }
            if (value > max)
            {
                return max;
            }
            return value;
        }

        public static float Clamp01(float value)
        {
            return Clamp(value, 0.0f, 1.0f);
        }

        public static int RoundToInt(float f)
        {
            if (f >= 0.0f)
            {
                return (int)(f + 0.5f);
            }
            return (int)(f - 0.5f);
        }

        public static int Abs(int value)
        {
            return System.Math.Abs(value);
        }

        public static float Abs(float f)
        {
            return System.Math.Abs(f);
        }

        public static double Abs(double d)
        {
            return System.Math.Abs(d);
        }

        public static int Min(int a, int b)
        {
            return a < b ? a : b;
        }

        public static int Min(params int[] values)
        {
            int result = INT_MAX_VALUE;
            int valuesCount = values.Length;

            for (int i = 0; i < valuesCount; i++)
            {
                int currentResult = values[i];
                if (currentResult < result)
                {
                    result = currentResult;
                }
            }

            return result;
        }

        public static float Min(float a, float b)
        {
            return a < b ? a : b;
        }

        public static float Min(params float[] values)
        {
            float result = FLOAT_MAX_VALUE;
            int valuesCount = values.Length;

            for (int i = 0; i < valuesCount; i++)
            {
                float currentResult = values[i];
                if (currentResult < result)
                {
                    result = currentResult;
                }
            }

            return result;
        }

        public static double Min(double a, double b)
        {
            return a < b ? a : b;
        }

        public static double Min(params double[] values)
        {
            double result = DOUBLE_MAX_VALUE;
            int valuesCount = values.Length;

            for (int i = 0; i < valuesCount; i++)
            {
                double currentResult = values[i];
                if (currentResult < result)
                {
                    result = currentResult;
                }
            }

            return result;
        }

        public static int Max(int a, int b)
        {
            return a > b ? a : b;
        }

        public static int Max(params int[] values)
        {
            int result = INT_MIN_VALUE;
            int valuesCount = values.Length;

            for (int i = 0; i < valuesCount; i++)
            {
                int currentResult = values[i];
                if (currentResult > result)
                {
                    result = currentResult;
                }
            }

            return result;
        }

        public static float Max(float a, float b)
        {
            return a > b ? a : b;
        }

        public static float Max(params float[] values)
        {
            float result = FLOAT_MIN_VALUE;
            int valuesCount = values.Length;

            for (int i = 0; i < valuesCount; i++)
            {
                float currentResult = values[i];
                if (currentResult > result)
                {
                    result = currentResult;
                }
            }

            return result;
        }

        public static double Max(double a, double b)
        {
            return a > b ? a : b;
        }

        public static double Max(params double[] values)
        {
            double result = DOUBLE_MIN_VALUE;
            int valuesCount = values.Length;

            for (int i = 0; i < valuesCount; i++)
            {
                double currentResult = values[i];
                if (currentResult > result)
                {
                    result = currentResult;
                }
            }

            return result;
        }

        public static int Floor(float f)
        {
            int i = (int)f;
            if (f < (float)i)
            {
                return i - 1;
            }

            return i;
        }

        public static int Floor(double d)
        {
            int i = (int)d;
            if (d < (double)i)
            {
                return i - 1;
            }

            return i;
        }

        public static int Ceil(double d)
        {
            int i = (int)d;
            if (d > (double)i)
            {
                return i + 1;
            }

            return i;
        }

        public static float Sqrt(float f)
        {
            return (float)System.Math.Sqrt(f);
        }

        public static double Sqrt(double d)
        {
            return System.Math.Sqrt(d);
        }

        public static float Pow(float f, float p)
        {
            return (float)System.Math.Pow(f, p);
        }

        public static float Sin(float f)
        {
            return (float)System.Math.Sin(f);
        }

        public static float Cos(float f)
        {
            return (float)System.Math.Cos(f);
        }

        public static float Atan2(float y, float x)
        {
            return (float)System.Math.Atan2(y, x);
        }

        public static float Fmod(float x, float y)
        {
            return x % y;
        }

        public static bool FilterCondition(bool failCondition, bool filter)
        {
            if (!filter)
            {
                return true;
            }
            if (failCondition)
            {
                return false;
            }
            return true;
        }

        public static float Deg2Rad()
        {
            return PI / 180.0f;
        }

        public static float Rad2Deg()
        {
            return 180.0f / PI;
        }
    }
}
