using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public class ConcertsPage : Page
    {
        public ConcertsPage()
        {
            Title = "Концерты";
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
                    dataGrid.ItemsSource = db.Concerts
                        .Select(c => new
                        {
                            c.ID_Concert,
                            Название = c.Title,
                            Дата = c.EventDate,
                            ЦенаБилета = c.TicketPrice,
                            Статус = c.Status.StatusName,
                            Артист = c.Artist.StageName,
                            Площадка = c.Venue.VenueName,
                            Клиент = c.Client.ClientName
                        })
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки концертов", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            grid.Children.Add(dataGrid);
            return grid;
        }
    }
}
