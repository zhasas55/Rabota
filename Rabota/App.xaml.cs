using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace Rabota
{
    public partial class App : Application
    {
        // При старте приложения — можно выполнить глобальную инициализацию
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // Убедимся, что приложение закроется при закрытии главного окна
            this.ShutdownMode = ShutdownMode.OnMainWindowClose;

            // Подписка на необработанные исключения в других потоках
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        // При выходе — освободить ресурсы, если нужно
        private void Application_Exit(object sender, ExitEventArgs e)
        {
            // Здесь можно добавить очистку/логирование при завершении
        }

        // Обработчик необработанных исключений в UI-потоке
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
            catch { /* игнорируем любые ошибки в обработчике */ }

            // Предотвратить падение приложения (если хотите завершать приложение — поменяйте на false)
            e.Handled = true;
        }

        // Обработчик необработанных исключений в не-UI потоках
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
            catch { /* не ломаем приложение из-за ошибки логирования */ }
        }
    }
}