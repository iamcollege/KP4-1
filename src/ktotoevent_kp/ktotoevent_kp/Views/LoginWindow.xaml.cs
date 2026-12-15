using System;
using System.Linq;
using System.Windows;
using ktotoevent_kp.Models;

namespace ktotoevent_kp.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new KtotoContext())
            {
                var user = db.Employees.FirstOrDefault(u => u.Login == login && u.Password == password);

                if (user != null)
                {
                    var captchaWindow = new CaptchaWindow
                    {
                        Owner = this
                    };

                    if (captchaWindow.ShowDialog() == true)
                    {
                        App.CurrentUser = user;
                        MainWindow main = new MainWindow(user.FullName);
                        main.Show();
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            RegistrationWindow reg = new RegistrationWindow();
            reg.ShowDialog();
        }
    }
}