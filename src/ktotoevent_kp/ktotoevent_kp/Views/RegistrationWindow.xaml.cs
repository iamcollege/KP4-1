using System;
using System.Linq;
using System.Windows;
using ktotoevent_kp.Models;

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

            using (var db = new KtotoContext())
            {
                // Проверка на существование логина
                if (db.Employees.Any(u => u.Login == login))
                {
                    MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Создание пользователя (Администратор по умолчанию для первого пользователя, иначе Менеджер)
                var newUser = new Employee
                {
                    FIO = fio,
                    Email = email,
                    Login = login,
                    Password = password, // В реальном проекте нужно хеширование!
                    Role = db.Employees.Any() ? "Менеджер" : "Администратор"
                };

                db.Employees.Add(newUser);
                db.SaveChanges();

                MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}