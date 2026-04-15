using System;
using System.IO;
using Xunit;
using Testing1314Practice;

namespace Testing1314Practice.Tests
{
    public class IntegrationTests
    {
        private readonly string _testFilePath;
        private readonly string _testData;

        public IntegrationTests()
        {
            _testFilePath = Path.Combine(Path.GetTempPath(), "test_content.txt");
            _testData = "Фамилия:Иванов;Имя:Петр;Отчество:Сергеевич";
        }

        [Fact]
        public void TestExportDataToFile()
        {
            var dataExport = new DataExport();

            dataExport.ExportDataToFile(_testData, _testFilePath);

            Assert.True(File.Exists(_testFilePath), "Файл должен быть создан");
            Assert.Equal(_testData, File.ReadAllText(_testFilePath));

            File.Delete(_testFilePath);
        }

        [Fact]
        public void TestFileImport()
        {
            File.WriteAllText(_testFilePath, _testData);
            var dataImporter = new DataImporter();

            dataImporter.Import(out string importedData, _testFilePath);

            Assert.Equal(_testData, importedData);

            File.Delete(_testFilePath);
        }

        [Fact]
        public void TestExportAndImport_Integration()
        {
            var dataExport = new DataExport();
            var dataImporter = new DataImporter();
            string testData = "Тестовые данные для интеграционного теста";

            dataExport.ExportDataToFile(testData, _testFilePath);

            dataImporter.Import(out string importedData, _testFilePath);

            Assert.True(File.Exists(_testFilePath), "Файл должен существовать");
            Assert.Equal(testData, importedData, ignoreCase: false, ignoreLineEndingDifferences: false);

            File.Delete(_testFilePath);
        }

        [Fact]
        public void TestExportEmptyData()
        {
            var dataExport = new DataExport();
            string emptyData = "";


            dataExport.ExportDataToFile(emptyData, _testFilePath);


            Assert.True(File.Exists(_testFilePath));
            Assert.Equal(emptyData, File.ReadAllText(_testFilePath));

            File.Delete(_testFilePath);
        }


        [Fact]
        public void TestImportFromNonExistentFile()
        {

            var dataImporter = new DataImporter();
            string nonExistentPath = Path.Combine(Path.GetTempPath(), "non_existent_file.txt");

            Assert.Throws<FileNotFoundException>(() =>
            {
                dataImporter.Import(out string _, nonExistentPath);
            });
        }

        [Fact]
        public void TestExportImportWithSpecialCharacters()
        {

            var dataExport = new DataExport();
            var dataImporter = new DataImporter();
            string specialData = "Спецсимволы: !@#$%^&*()_+-=[]{}|;':\",./<>?";

            dataExport.ExportDataToFile(specialData, _testFilePath);

            dataImporter.Import(out string importedData, _testFilePath);

            Assert.Equal(specialData, importedData);
            File.Delete(_testFilePath);
        }

        [Fact]
        public void TestExportImportMultilineData()
        {
            var dataExport = new DataExport();
            var dataImporter = new DataImporter();
            string multilineData = "Строка 1\nСтрока 2\r\nСтрока 3";
            dataExport.ExportDataToFile(multilineData, _testFilePath);
            dataImporter.Import(out string importedData, _testFilePath);
            Assert.Equal(multilineData, importedData);
            File.Delete(_testFilePath);
        }
    }
}