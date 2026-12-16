using System;
using System.Linq;
using System.Windows;
using System.Threading.Tasks;
using System.Data.Entity.Core;
using System.Data.SqlClient;
using ktotoevent_kp.Entity;
using ktotoevent_kp.Security;

namespace ktotoevent_kp.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            BtnLogin.IsEnabled = false;
            try
            {
                string passwordHash = PasswordHasher.Sha256(password);
                var user = await Task.Run(() =>
                {
                    using (var db = new KtotoContext())
                        return db.Employees.FirstOrDefault(u => u.Login == login && u.Password == passwordHash);
                });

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
            catch (EntityException ex)
            {
                ShowDatabaseError(ex);
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
            }
            catch (Exception ex)
            {
                // Не оставляем async void без явного сообщения пользователю.
                MessageBox.Show(
                    "Не удалось выполнить вход: " + ex.Message,
                    "Ошибка входа",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                if (IsVisible)
                    BtnLogin.IsEnabled = true;
            }
        }

        private static void ShowDatabaseError(Exception exception)
        {
            MessageBox.Show(
                "Нет подключения к базе данных. Проверьте, запущен ли SQL Server и доступна ли сеть.\n\n",
                "База данных недоступна",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            RegistrationWindow reg = new RegistrationWindow();
            reg.ShowDialog();
        }
    }
}