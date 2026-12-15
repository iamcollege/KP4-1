using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows;
using System.Windows.Controls;

namespace ktotoevent_kp.Views
{
    public partial class CaptchaWindow : Window
    {
        private string _correctAnswer;
        private readonly Random _random = new Random();

        public CaptchaWindow()
        {
            InitializeComponent();
            GenerateCaptcha();
        }

        private void GenerateCaptcha()
        {
            const string symbols = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            char[] code = new char[5];
            for (int i = 0; i < code.Length; i++)
                code[i] = symbols[_random.Next(symbols.Length)];

            _correctAnswer = new string(code);
            var captchaImage = (Image)FindName("CaptchaImage");
            captchaImage.Source = CreateCaptchaImage(_correctAnswer);
            TxtAnswer.Clear();
        }

        private BitmapSource CreateCaptchaImage(string code)
        {
            var drawing = new DrawingVisual();
            using (DrawingContext context = drawing.RenderOpen())
            {
                context.DrawRectangle(Brushes.WhiteSmoke, null, new Rect(0, 0, 320, 90));
                for (int i = 0; i < 12; i++)
                {
                    var color = Color.FromRgb((byte)_random.Next(120, 230), (byte)_random.Next(120, 230), (byte)_random.Next(120, 230));
                    context.DrawLine(new Pen(new SolidColorBrush(color), 1.5),
                        new Point(_random.Next(320), _random.Next(90)), new Point(_random.Next(320), _random.Next(90)));
                }

                for (int i = 0; i < code.Length; i++)
                {
                    var formatted = new FormattedText(code[i].ToString(), System.Globalization.CultureInfo.InvariantCulture,
                        FlowDirection.LeftToRight, new Typeface("Arial"), 42, Brushes.DarkSlateGray, 1.0);
                    context.PushTransform(new RotateTransform(_random.Next(-20, 21), 35 + i * 58, 48));
                    context.DrawText(formatted, new Point(15 + i * 58, 20 + _random.Next(-8, 9)));
                    context.Pop();
                }
            }

            var bitmap = new RenderTargetBitmap(320, 90, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(drawing);
            bitmap.Freeze();
            return bitmap;
        }

        private void BtnSolve_Click(object sender, RoutedEventArgs e)
        {
            if (string.Equals(TxtAnswer.Text.Trim(), _correctAnswer, StringComparison.OrdinalIgnoreCase))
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

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            GenerateCaptcha();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Доступ запрещен.", "Отмена", MessageBoxButton.OK, MessageBoxImage.Warning);
            this.DialogResult = false;
            this.Close();
        }
    }
}