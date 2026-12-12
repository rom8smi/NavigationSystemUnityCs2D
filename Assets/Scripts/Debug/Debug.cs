using System;

namespace GenericCode
{
    public static class Debug
    {
        public static Action<string> logCallback;
        public static bool writeToFile = false;
        public static string logFilePath = "debug.log";

        public static void Clear()
        {
            if (writeToFile)
            {
                File f = new File();
                f.Open(logFilePath);
                f.Write("---- Debug ----\n");
                f.Close();
            }
        }

        public static void Log(string message)
        {
            Write("Log: " + message);
        }

        public static void Error(string message)
        {
            Write("!!! Error: " + message);
        }

        public static void Assert(bool condition, string message)
        {
            if (condition)
            {
                Write("!!! Assert: " + message);
            }
        }

        public static void IndexAssert(int index, int size, string message)
        {
            if (index < 0 || index >= size)
            {
                Write("!!! Index out of range: " + index.ToString() + " | " + size.ToString() + " | " + message);
            }
        }

        public static void IndexCrashAssert(int index, int size, string message)
        {
            if (index < 0 || index >= size)
            {
                Write("!!! Index out of range: " + index.ToString() + " | " + size.ToString() + " | " + message);
                Environment.Exit(1);
            }
        }

        public static void Write(string message)
        {
            if (logCallback != null)
            {
                logCallback(message);
            }

            if (writeToFile)
            {
                File f = new File();
                f.OpenAppend(logFilePath);
                f.Write(message + "\n");
                f.Close();
            }
        }
    }
}
