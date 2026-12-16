using System;
using System.Linq;
using System.Windows;
using ktotoevent_kp.Entity;
using ktotoevent_kp.Security;

namespace ktotoevent_kp.Views
{
    public partial class RegistrationWindow : Window
    {
        public RegistrationWindow()
        {
            InitializeComponent();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string fio = txtFIO.Text.Trim();
            string email = txtEmail.Text.Trim();
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrEmpty(fio) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Все поля обязательны для заполнения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new KtotoContext())
                {
                    // Проверка на существование логина
                    if (db.Employees.Any(u => u.Login == login))
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // Новые пользователи регистрируются как стажёры.
                    string role = "Стажёр";
                    var newUser = new Employee
                    {
                        FIO = fio,
                        Email = email,
                        Position = "Стажёр",
                        Login = login,
                        Password = PasswordHasher.Sha256(password),
                        Role = role
                    };

                    db.Employees.Add(newUser);
                    db.SaveChanges();

                    MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    Close();
                }
            }
            catch (Exception ex)
            {
                if (App.IsDatabaseConnectionError(ex))
                {
                    MessageBox.Show(
                        "Нет подключения к базе данных. Проверьте, запущен ли сервер базы данных и доступна ли сеть.",
                        "База данных недоступна",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show("Не удалось завершить регистрацию: " + ex.Message, "Ошибка регистрации", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}