using System.IO;

namespace Testing1314Practice
{
    public class DataExport
    {
        public void ExportDataToFile(string data, string filePath)
        {
            File.WriteAllText(filePath, data);
        }
    }
}