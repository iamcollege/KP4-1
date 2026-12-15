using System;
using System.Linq;
using System.Windows;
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

            // Запускаем окно авторизации
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.ShowDialog();
        }
    }
}