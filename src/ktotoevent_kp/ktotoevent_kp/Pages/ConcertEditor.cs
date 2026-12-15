using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public class ConcertEditor : Window
    {
        private readonly Dictionary<Control, PropertyInfo> controls = new Dictionary<Control, PropertyInfo>();

        public ConcertEditor(Concert concert)
        {
            Title = "Редактирование концерта";
            Width = 480;
            Height = 620;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;

            var panel = new StackPanel { Margin = new Thickness(15) };
            AddTextBox(panel, concert, "Title", "Название концерта");
            AddTextBox(panel, concert, "EventDate", "Дата мероприятия");
            AddTextBox(panel, concert, "TicketPrice", "Цена билета");
            AddComboBox(panel, concert, "ID_Status", "Статус", LoadStatuses(), "ID_Status", "StatusName");
            AddComboBox(panel, concert, "ID_Artist", "Артист", LoadArtists(), "ID_Artist", "StageName");
            AddComboBox(panel, concert, "ID_Venue", "Площадка", LoadVenues(), "ID_Venue", "VenueName");
            AddComboBox(panel, concert, "ID_Client", "Клиент", LoadClients(), "ID_Client", "ClientName");
            AddComboBox(panel, concert, "ID_Employee", "Сотрудник", LoadEmployees(), "ID_Employee", "FullName");

            var save = new Button { Content = "Сохранить", Height = 34, Margin = new Thickness(0, 12, 0, 0) };
            save.Click += (sender, args) => SaveValues(concert);
            panel.Children.Add(save);
            Content = panel;
        }

        private void AddTextBox(StackPanel panel, Concert item, string propertyName, string labelText)
        {
            var property = typeof(Concert).GetProperty(propertyName);
            panel.Children.Add(new TextBlock { Text = labelText, Margin = new Thickness(0, 0, 0, 3) });
            var box = new TextBox { Text = property.GetValue(item)?.ToString() ?? "", Margin = new Thickness(0, 0, 0, 8) };
            controls[box] = property;
            panel.Children.Add(box);
        }

        private void AddComboBox(StackPanel panel, Concert item, string propertyName, string labelText, IEnumerable source, string selectedValuePath, string displayMemberPath)
        {
            var property = typeof(Concert).GetProperty(propertyName);
            panel.Children.Add(new TextBlock { Text = labelText, Margin = new Thickness(0, 0, 0, 3) });
            var combo = new ComboBox
            {
                ItemsSource = source,
                SelectedValuePath = selectedValuePath,
                DisplayMemberPath = displayMemberPath,
                SelectedValue = property.GetValue(item),
                Margin = new Thickness(0, 0, 0, 8)
            };
            controls[combo] = property;
            panel.Children.Add(combo);
        }

        private void SaveValues(Concert item)
        {
            try
            {
                foreach (var pair in controls)
                {
                    var combo = pair.Key as ComboBox;
                    object value;
                    if (combo != null)
                    {
                        if (combo.SelectedValue == null)
                        {
                            MessageBox.Show("Выберите значение во всех списках.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        value = Convert.ChangeType(combo.SelectedValue, pair.Value.PropertyType);
                    }
                    else
                    {
                        value = Convert.ChangeType(((TextBox)pair.Key).Text.Trim(), pair.Value.PropertyType);
                    }
                    pair.Value.SetValue(item, value);
                }
                DialogResult = true;
            }
            catch
            {
                MessageBox.Show("Проверьте название, дату и цену билета.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private static List<Status> LoadStatuses() { using (var db = new KtotoContext()) return db.Statuses.OrderBy(x => x.StatusName).ToList(); }
        private static List<Artist> LoadArtists() { using (var db = new KtotoContext()) return db.Artists.OrderBy(x => x.StageName).ToList(); }
        private static List<Venue> LoadVenues() { using (var db = new KtotoContext()) return db.Venues.OrderBy(x => x.VenueName).ToList(); }
        private static List<Client> LoadClients() { using (var db = new KtotoContext()) return db.Clients.OrderBy(x => x.ClientName).ToList(); }
        private static List<Employee> LoadEmployees() { using (var db = new KtotoContext()) return db.Employees.OrderBy(x => x.FullName).ToList(); }
    }
}
