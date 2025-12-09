using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace Rabota
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            this.ShutdownMode = ShutdownMode.OnMainWindowClose;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        private void Application_Exit(object sender, ExitEventArgs e)
        {
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            try
            {
                string msg = $"Произошла непредвиденная ошибка: {e.Exception.Message}\n\nСохранить детали в лог?";
                var result = MessageBox.Show(msg, "Ошибка", MessageBoxButton.YesNo, MessageBoxImage.Error);
                if (result == MessageBoxResult.Yes)
                {
                    LogException(e.Exception);
                    MessageBox.Show("Детали ошибки сохранены в файл логов.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch { }
            e.Handled = true;
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                if (e.ExceptionObject is Exception ex)
                    LogException(ex);
            }
            catch { }
        }

        private void LogException(Exception ex)
        {
            try
            {
                var folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
                Directory.CreateDirectory(folder);
                var file = Path.Combine(folder, $"error_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
                File.WriteAllText(file, ex.ToString());
            }
            catch { }
        }
    }
}