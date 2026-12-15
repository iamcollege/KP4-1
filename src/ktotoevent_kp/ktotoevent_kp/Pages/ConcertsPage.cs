using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public class ConcertsPage : Page
    {
        private readonly DataGrid grid = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false };

        public ConcertsPage()
        {
            Title = "Концерты";
            var panel = new DockPanel { Margin = new Thickness(20) };
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 12) };
            AddButton(buttons, "Добавить", Add_Click);
            AddButton(buttons, "Изменить", Edit_Click);
            AddButton(buttons, "Удалить", Delete_Click);

            AddColumn("ID_Concert", "Код концерта");
            AddColumn("Title", "Название");
            AddColumn("EventDate", "Дата мероприятия");
            AddColumn("TicketPrice", "Цена билета");
            AddColumn("Status.StatusName", "Статус");
            AddColumn("Artist.StageName", "Артист");
            AddColumn("Venue.VenueName", "Площадка");
            AddColumn("Client.ClientName", "Клиент");
            AddColumn("Employee.FullName", "Сотрудник");

            DockPanel.SetDock(buttons, Dock.Top);
            panel.Children.Add(buttons);
            panel.Children.Add(grid);
            Content = panel;
            Reload();
        }

        private void AddButton(Panel panel, string text, RoutedEventHandler handler)
        {
            var button = new Button { Content = text, Width = 120, Height = 34, Margin = new Thickness(0, 0, 8, 0) };
            button.Click += handler;
            panel.Children.Add(button);
        }

        private void AddColumn(string binding, string header)
        {
            grid.Columns.Add(new DataGridTextColumn
            {
                Header = header,
                Binding = new System.Windows.Data.Binding(binding)
            });
        }

        private void Reload()
        {
            try
            {
                using (var db = new KtotoContext())
                {
                    grid.ItemsSource = db.Concerts
                        .Include(x => x.Status)
                        .Include(x => x.Artist)
                        .Include(x => x.Venue)
                        .Include(x => x.Client)
                        .Include(x => x.Employee)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить концерты: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private Concert SelectedConcert { get { return grid.SelectedItem as Concert; } }

        private void Add_Click(object sender, RoutedEventArgs e) { Save(new Concert()); }
        private void Edit_Click(object sender, RoutedEventArgs e) { if (SelectedConcert != null) Save(SelectedConcert); }

        private void Save(Concert concert)
        {
            var editor = new ConcertEditor(concert) { Owner = Window.GetWindow(this) };
            if (editor.ShowDialog() != true) return;
            try
            {
                using (var db = new KtotoContext())
                {
                    if (concert.ID_Concert == 0) db.Concerts.Add(concert);
                    else db.Entry(concert).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                }
                Reload();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить концерт: " + ex.Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var concert = SelectedConcert;
            if (concert == null || MessageBox.Show("Удалить концерт?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            try
            {
                using (var db = new KtotoContext())
                {
                    db.Entry(concert).State = System.Data.Entity.EntityState.Deleted;
                    db.SaveChanges();
                }
                Reload();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить концерт: " + ex.Message, "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
