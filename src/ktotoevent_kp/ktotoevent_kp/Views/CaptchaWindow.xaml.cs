using System;
using System.Windows;
using System.Windows.Controls;

namespace ktotoevent_kp.Views
{
    public partial class CaptchaWindow : Window
    {
        private string _correctAnswer;

        public CaptchaWindow()
        {
            InitializeComponent();
            GenerateCaptcha();
        }

        private void GenerateCaptcha()
        {
            Random rnd = new Random();
            int num1 = rnd.Next(1, 10);
            int num2 = rnd.Next(1, 10);
            _correctAnswer = (num1 + num2).ToString();

            TxtQuestion.Text = $"Сколько будет {num1} + {num2}?";
            TxtAnswer.Clear();
        }

        private void BtnSolve_Click(object sender, RoutedEventArgs e)
        {
            if (TxtAnswer.Text.Trim() == _correctAnswer)
            {
                MessageBox.Show("Капча пройдена! Добро пожаловать в систему.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный ответ. Попробуйте еще раз.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                GenerateCaptcha();
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Доступ запрещен.", "Отмена", MessageBoxButton.OK, MessageBoxImage.Warning);
            this.DialogResult = false;
            this.Close();
        }
    }
}