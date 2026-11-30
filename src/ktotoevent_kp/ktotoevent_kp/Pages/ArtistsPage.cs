using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ktotoevent_kp.Models;

namespace ktotoevent_kp.Pages
{
    public class ArtistsPage : Page
    {
        public ArtistsPage()
        {
            Title = "Артисты";
            Content = CreateContent();
        }

        private UIElement CreateContent()
        {
            var grid = new Grid { Margin = new Thickness(20) };
            var dataGrid = new DataGrid
            {
                AutoGenerateColumns = true,
                IsReadOnly = true,
                CanUserAddRows = false
            };

            try
            {
                using (var db = new KtotoContext())
                {
                    dataGrid.ItemsSource = db.Artists
                        .Select(a => new
                        {
                            a.ID_Artist,
                            Артист = a.StageName,
                            Жанр = a.Genre.GenreName,
                            Гонорар = a.Fee,
                            Телефон = a.Phone
                        })
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки артистов", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            grid.Children.Add(dataGrid);
            return grid;
        }
    }
}
