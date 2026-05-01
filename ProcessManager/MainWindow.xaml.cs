using System;
using System.Diagnostics;
using System.Windows;

namespace ProcessManager
{
    public partial class MainWindow : Window
    {
        private Process targetProcess = null;
        private string targetAppPath = null;

        public MainWindow()
        {
            InitializeComponent();
            FindTargetAppPath();
        }

        private void FindTargetAppPath()
        {

            try
            {
                string currentDir = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                string possiblePath = System.IO.Path.Combine(currentDir, "TargetApp.exe");

                if (System.IO.File.Exists(possiblePath))
                {
                    targetAppPath = possiblePath;
                }
                else
                {

                    targetAppPath = possiblePath; 
                }

                StatusText.Text = $"Готов. Путь: {System.IO.Path.GetFileName(targetAppPath)}";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (targetProcess != null && !targetProcess.HasExited)
                {
                    MessageBox.Show("Приложение уже запущено!", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!System.IO.File.Exists(targetAppPath))
                {
                    MessageBox.Show($"Файл TargetApp.exe не найден по пути:\n{targetAppPath}\n\n" +
                        "Убедитесь, что TargetApp.exe находится в той же папке, что и ProcessManager.exe",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = targetAppPath,
                    UseShellExecute = true
                };

                targetProcess = Process.Start(startInfo);

                if (targetProcess != null)
                {
                    StartButton.IsEnabled = false;
                    KillButton.IsEnabled = true;
                    StatusText.Text = "Приложение запущено и активно!";
                    StatusText.Foreground = System.Windows.Media.Brushes.Green;
                    UpdateProcessInfo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при запуске: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void KillButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (targetProcess != null && !targetProcess.HasExited)
                {
                    // Убиваем процесс
                    targetProcess.Kill();
                    targetProcess.WaitForExit(2000);
                    targetProcess.Dispose();
                    targetProcess = null;

                    StartButton.IsEnabled = true;
                    KillButton.IsEnabled = false;
                    StatusText.Text = "Приложение остановлено (убито)";
                    StatusText.Foreground = System.Windows.Media.Brushes.Red;
                    ProcessInfoText.Text = "-";

                    MessageBox.Show("Приложение успешно остановлено!", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Приложение не запущено!", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при остановке: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            UpdateProcessInfo();
        }

        private void UpdateProcessInfo()
        {
            try
            {
                if (targetProcess != null && !targetProcess.HasExited)
                {
                    targetProcess.Refresh();
                    ProcessInfoText.Text = $"ID процесса: {targetProcess.Id}\n" +
                                          $"Время запуска: {targetProcess.StartTime.ToString("HH:mm:ss")}\n" +
                                          $"Использует памяти: {targetProcess.WorkingSet64 / 1024 / 1024} МБ";

                    StatusText.Text = "Приложение запущено и активно!";
                    StatusText.Foreground = System.Windows.Media.Brushes.Green;
                }
                else
                {
                    ProcessInfoText.Text = "Процесс не найден или остановлен";
                    StartButton.IsEnabled = true;
                    KillButton.IsEnabled = false;
                    StatusText.Text = "Приложение не запущено";
                    StatusText.Foreground = System.Windows.Media.Brushes.Red;
                    targetProcess = null;
                }
            }
            catch (Exception ex)
            {
                ProcessInfoText.Text = $"Ошибка: {ex.Message}";
                targetProcess = null;
            }
        }
    }
}