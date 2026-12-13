using System.IO;

namespace Rts
{
    public class File
    {
        StreamWriter writer;

        public void Open(string fileName)
        {
            string directory = System.IO.Path.GetDirectoryName(fileName);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            writer = new StreamWriter(fileName, false);
        }

        public void OpenAppend(string fileName)
        {
            string directory = System.IO.Path.GetDirectoryName(fileName);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            writer = new StreamWriter(fileName, true);
        }

        public void Write(string data)
        {
            if (writer != null)
            {
                writer.Write(data);
            }
        }

        public void Close()
        {
            if (writer != null)
            {
                writer.Close();
                writer.Dispose();
                writer = null;
            }
        }
    }
}
