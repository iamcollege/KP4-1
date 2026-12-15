using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public partial class VenueCardWindow : Window
    {
        private readonly Venue venue;

        public VenueCardWindow(Venue selectedVenue)
        {
            InitializeComponent();
            venue = selectedVenue;
            VenueNameTextBlock.Text = venue.VenueName;
            AddressTextBlock.Text = "Адрес: " + venue.Address;
            CapacityTextBlock.Text = "Вместимость: " + venue.Capacity;
            RentalCostTextBlock.Text = "Стоимость аренды: " + venue.RentalCost.ToString("N2") + " руб.";
            ShowPhoto();
        }

        private void ShowPhoto()
        {
            if (venue.Photo == null || venue.Photo.Length == 0)
            {
                VenueImage.Source = null;
                return;
            }

            using (var stream = new MemoryStream(venue.Photo))
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = stream;
                bitmap.EndInit();
                bitmap.Freeze();
                VenueImage.Source = bitmap;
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
                VenueImage.Source = null;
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

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
