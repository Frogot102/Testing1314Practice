using System.IO;

namespace Testing1314Practice
{
    public class DataImporter
    {
        public void Import(out string line, string filePath)
        {
            line = File.ReadAllText(filePath);
        }
    }
}