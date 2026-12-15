using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public class VenuesPage : Page
    {
        private readonly DataGrid grid = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false };

        public VenuesPage()
        {
            Title = "Площадки";
            var panel = new DockPanel { Margin = new Thickness(20) };
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 12) };
            var add = new Button { Content = "Добавить", Width = 120, Height = 34, Margin = new Thickness(0, 0, 8, 0) };
            add.Click += (sender, args) => AddVenue();
            var edit = new Button { Content = "Изменить", Width = 120, Height = 34, Margin = new Thickness(0, 0, 8, 0) };
            edit.Click += (sender, args) => EditVenue();
            var delete = new Button { Content = "Удалить", Width = 120, Height = 34, Margin = new Thickness(0, 0, 8, 0) };
            delete.Click += (sender, args) => DeleteVenue();
            var view = new Button { Content = "Посмотреть", Width = 120, Height = 34 };
            view.Click += (sender, args) => ViewVenue();
            buttons.Children.Add(add); buttons.Children.Add(edit); buttons.Children.Add(delete); buttons.Children.Add(view);

            grid.Columns.Add(new DataGridTextColumn { Header = "Код площадки", Binding = new System.Windows.Data.Binding("ID_Venue") });
            grid.Columns.Add(new DataGridTextColumn { Header = "Площадка", Binding = new System.Windows.Data.Binding("VenueName") });
            grid.Columns.Add(new DataGridTextColumn { Header = "Адрес", Binding = new System.Windows.Data.Binding("Address") });
            grid.Columns.Add(new DataGridTextColumn { Header = "Вместимость", Binding = new System.Windows.Data.Binding("Capacity") });
            grid.Columns.Add(new DataGridTextColumn { Header = "Стоимость аренды", Binding = new System.Windows.Data.Binding("RentalCost") });

            DockPanel.SetDock(buttons, Dock.Top);
            panel.Children.Add(buttons); panel.Children.Add(grid); Content = panel;
            Reload();
        }

        private void Reload()
        {
            using (var db = new KtotoContext()) grid.ItemsSource = db.Venues.ToList();
        }

        private Venue SelectedVenue { get { return grid.SelectedItem as Venue; } }

        private void AddVenue() { SaveVenue(new Venue()); }
        private void EditVenue() { if (SelectedVenue != null) SaveVenue(SelectedVenue); }

        private void SaveVenue(Venue venue)
        {
            var editor = new EntityEditor(venue);
            if (editor.ShowDialog() != true) return;
            using (var db = new KtotoContext())
            {
                if (venue.ID_Venue == 0) db.Venues.Add(venue);
                else db.Entry(venue).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
            }
            Reload();
        }

        private void DeleteVenue()
        {
            var venue = SelectedVenue;
            if (venue == null || MessageBox.Show("Удалить площадку?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            using (var db = new KtotoContext())
            {
                db.Entry(venue).State = System.Data.Entity.EntityState.Deleted;
                db.SaveChanges();
            }
            Reload();
        }

        private void ViewVenue()
        {
            if (SelectedVenue == null) return;
            var card = new VenueCardWindow(SelectedVenue) { Owner = Window.GetWindow(this) };
            card.ShowDialog();
        }
    }
}
