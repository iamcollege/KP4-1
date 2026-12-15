using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public class VenueCardWindow : Window
    {
        private readonly Venue venue;
        private readonly Image image = new Image { Width = 420, Height = 250, Stretch = System.Windows.Media.Stretch.Uniform };

        public VenueCardWindow(Venue selectedVenue)
        {
            venue = selectedVenue;
            Title = "Карточка площадки";
            Width = 560;
            Height = 620;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;

            var panel = new StackPanel { Margin = new Thickness(20) };
            panel.Children.Add(new TextBlock { Text = venue.VenueName, FontSize = 24, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 12) });
            panel.Children.Add(new TextBlock { Text = "Адрес: " + venue.Address, FontSize = 16, Margin = new Thickness(0, 0, 0, 6) });
            panel.Children.Add(new TextBlock { Text = "Вместимость: " + venue.Capacity, FontSize = 16, Margin = new Thickness(0, 0, 0, 6) });
            panel.Children.Add(new TextBlock { Text = "Стоимость аренды: " + venue.RentalCost.ToString("N2") + " руб.", FontSize = 16, Margin = new Thickness(0, 0, 0, 15) });

            var imageBorder = new Border { BorderBrush = System.Windows.Media.Brushes.Gray, BorderThickness = new Thickness(1), Padding = new Thickness(5), Child = image };
            panel.Children.Add(imageBorder);

            var chooseButton = new Button { Content = "Выбрать фото", Height = 34, Margin = new Thickness(0, 15, 0, 0) };
            chooseButton.Click += ChoosePhoto_Click;
            panel.Children.Add(chooseButton);

            var deletePhotoButton = new Button { Content = "Удалить фото", Height = 34, Margin = new Thickness(0, 8, 0, 0) };
            deletePhotoButton.Click += DeletePhoto_Click;
            panel.Children.Add(deletePhotoButton);

            var closeButton = new Button { Content = "Закрыть", Height = 34, Margin = new Thickness(0, 8, 0, 0) };
            closeButton.Click += (sender, args) => Close();
            panel.Children.Add(closeButton);

            Content = panel;
            ShowPhoto();
        }

        private void ShowPhoto()
        {
            if (venue.Photo == null || venue.Photo.Length == 0)
                return;

            using (var stream = new MemoryStream(venue.Photo))
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = stream;
                bitmap.EndInit();
                bitmap.Freeze();
                image.Source = bitmap;
            }
        }

        private void DeletePhoto_Click(object sender, RoutedEventArgs e)
        {
            if (venue.Photo == null || venue.Photo.Length == 0)
            {
                MessageBox.Show("У этой площадки нет фотографии.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show("Удалить фотографию площадки?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            try
            {
                venue.Photo = null;
                using (var db = new KtotoContext())
                {
                    db.Entry(venue).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                }
                image.Source = null;
                MessageBox.Show("Фотография удалена из базы данных.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить фотографию: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ChoosePhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите фотографию площадки",
                Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp"
            };
            if (dialog.ShowDialog() != true)
                return;

            try
            {
                venue.Photo = File.ReadAllBytes(dialog.FileName);
                using (var db = new KtotoContext())
                {
                    db.Entry(venue).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                }
                ShowPhoto();
                MessageBox.Show("Фотография сохранена в базе данных.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить фотографию: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
