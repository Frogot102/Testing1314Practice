using System;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using Testing1314Practice;

namespace Testing1314Practice.WpfApp
{
    public partial class MainWindow : Window
    {
        private readonly DataExport _dataExport;
        private readonly DataImporter _dataImporter;
        private string _currentFilePath;

        public MainWindow()
        {
            InitializeComponent();
            _dataExport = new DataExport();
            _dataImporter = new DataImporter();
            _currentFilePath = Path.Combine(Environment.CurrentDirectory, "data.txt");
            txtFilePath.Text = _currentFilePath;
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string data = txtInputData.Text;

                if (string.IsNullOrWhiteSpace(data))
                {
                    MessageBox.Show("Введите данные для экспорта!", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                    DefaultExt = ".txt",
                    FileName = "data.txt"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    _currentFilePath = saveFileDialog.FileName;
                    txtFilePath.Text = _currentFilePath;

                    _dataExport.ExportDataToFile(data, _currentFilePath);

                    txtStatus.Text = $"✓ Данные успешно экспортированы в {Path.GetFileName(_currentFilePath)}";
                    txtStatus.Foreground = System.Windows.Media.Brushes.Green;

                    MessageBox.Show($"Данные успешно сохранены в файл:\n{_currentFilePath}",
                        "Экспорт завершен",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                txtStatus.Text = $"✗ Ошибка экспорта: {ex.Message}";
                txtStatus.Foreground = System.Windows.Media.Brushes.Red;
                MessageBox.Show($"Ошибка при экспорте данных:\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnImport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var openFileDialog = new OpenFileDialog
                {
                    Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                    DefaultExt = ".txt"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    _currentFilePath = openFileDialog.FileName;
                    txtFilePath.Text = _currentFilePath;

                    _dataImporter.Import(out string importedData, _currentFilePath);

                    txtImportedData.Text = importedData;

                    txtStatus.Text = $"✓ Данные успешно импортированы из {Path.GetFileName(_currentFilePath)}";
                    txtStatus.Foreground = System.Windows.Media.Brushes.Green;

                    MessageBox.Show($"Данные успешно загружены из файла:\n{_currentFilePath}\n\n" +
                        $"Содержимое:\n{importedData}",
                        "Импорт завершен",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (FileNotFoundException)
            {
                txtStatus.Text = "✗ Файл не найден";
                txtStatus.Foreground = System.Windows.Media.Brushes.Red;
                MessageBox.Show("Выбранный файл не найден!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                txtStatus.Text = $"✗ Ошибка импорта: {ex.Message}";
                txtStatus.Foreground = System.Windows.Media.Brushes.Red;
                MessageBox.Show($"Ошибка при импорте данных:\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            txtInputData.Clear();
            txtImportedData.Clear();
            txtStatus.Text = "Готов к работе";
            txtStatus.Foreground = System.Windows.Media.Brushes.Gray;
            _currentFilePath = Path.Combine(Environment.CurrentDirectory, "data.txt");
            txtFilePath.Text = _currentFilePath;
        }
    }
}