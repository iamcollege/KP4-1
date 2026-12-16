using System;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using ktotoevent_kp.Entity;
using ktotoevent_kp.Views;

namespace ktotoevent_kp
{
    public partial class App : Application
    {
        public static Employee CurrentUser { get; set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            DispatcherUnhandledException += OnDispatcherUnhandledException;

            try
            {
                // Запускаем окно авторизации.
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                // Ошибка может возникнуть ещё до обработки события окна.
                HandleUnhandledException(ex);
            }
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            HandleUnhandledException(e.Exception);
            e.Handled = true;
        }

        private static void HandleUnhandledException(Exception exception)
        {
            if (IsDatabaseConnectionError(exception))
            {
                MessageBox.Show(
                    "Нет подключения к базе данных. Проверьте, запущен ли сервер базы данных и доступна ли сеть.",
                    "База данных недоступна",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            MessageBox.Show(
                "Произошла непредвиденная ошибка: " + exception.Message,
                "Ошибка приложения",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }

        public static bool IsDatabaseConnectionError(Exception exception)
        {
            if (exception == null)
                return false;

            if (exception is AggregateException aggregateException)
            {
                foreach (Exception innerException in aggregateException.Flatten().InnerExceptions)
                {
                    if (IsDatabaseConnectionError(innerException))
                        return true;
                }

                return false;
            }

            if (exception is System.Data.Entity.Core.EntityException ||
                exception is System.Data.SqlClient.SqlException ||
                exception is System.Net.Sockets.SocketException)
            {
                return true;
            }

            return IsDatabaseConnectionError(exception.InnerException);
        }
    }
}