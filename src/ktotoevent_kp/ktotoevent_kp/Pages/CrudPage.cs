using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public class CrudPage<T> : Page where T : class, new()
    {
        private readonly Func<KtotoContext, List<T>> load;
        private readonly DataGrid grid = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false };
        private readonly Func<T, Window> editor;
        public CrudPage(string title, Func<KtotoContext, List<T>> loader, Func<T, Window> editWindow)
        {
            Title = title; load = loader; editor = editWindow;
            ConfigureColumns();
            var panel = new DockPanel { Margin = new Thickness(20) };
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 12) };
            foreach (var pair in new[] { new { Text = "Добавить", Handler = new RoutedEventHandler(Add) }, new { Text = "Изменить", Handler = new RoutedEventHandler(Edit) }, new { Text = "Удалить", Handler = new RoutedEventHandler(Delete) } })
            { var b = new Button { Content = pair.Text, Width = 120, Height = 34, Margin = new Thickness(0, 0, 8, 0) }; b.Click += pair.Handler; buttons.Children.Add(b); }
            DockPanel.SetDock(buttons, Dock.Top); panel.Children.Add(buttons); panel.Children.Add(grid); Content = panel; Reload();
        }
        private void ConfigureColumns()
        {
            foreach (var property in typeof(T).GetProperties().Where(p =>
                p.PropertyType == typeof(string) ||
                p.PropertyType == typeof(int) ||
                p.PropertyType == typeof(decimal) ||
                p.PropertyType == typeof(DateTime))
                .Where(p => !(typeof(T) == typeof(Artist) && p.Name == "ID_Genre"))
                .Where(p => !(typeof(T) == typeof(Employee) && p.Name == "Password"))
                .Where(p => p.Name != "Photo"))
            {
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = GetColumnName(property.Name),
                    Binding = new System.Windows.Data.Binding(property.Name)
                });
            }
        }
        private static string GetColumnName(string name)
        {
            var names = new Dictionary<string, string>
            {
                { "ID_Artist", "Код артиста" }, { "ID_Genre", "Код жанра" },
                { "ID_Venue", "Код площадки" }, { "ID_Client", "Код клиента" },
                { "ID_Employee", "Код сотрудника" }, { "ID_Status", "Код статуса" },
                { "GenreName", "Жанр" }, { "GenreDisplay", "Жанр" }, { "StageName", "Сценическое имя" },
                { "Fee", "Гонорар" }, { "Phone", "Телефон" },
                { "VenueName", "Площадка" }, { "Address", "Адрес" },
                { "Capacity", "Вместимость" }, { "RentalCost", "Стоимость аренды" },
                { "ClientName", "Клиент" }, { "Email", "Электронная почта" },
                { "FullName", "ФИО" }, { "Position", "Должность" },
                { "Login", "Логин" }, { "Password", "Пароль" }, { "Role", "Роль" },
                { "StatusName", "Статус" }, { "Title", "Название" },
                { "EventDate", "Дата мероприятия" }, { "TicketPrice", "Цена билета" }
            };
            return names.ContainsKey(name) ? names[name] : name;
        }
        private void Reload() { using (var db = new KtotoContext()) grid.ItemsSource = load(db); }
        private void Add(object s, RoutedEventArgs e) { Save(new T()); }
        private void Edit(object s, RoutedEventArgs e) { var item = grid.SelectedItem as T; if (item == null) return; Save(item); }
        private void Save(T item)
        {
            var w = editor(item);
            if (w.ShowDialog() != true) return;
            try
            {
                using (var db = new KtotoContext())
                {
                    if (item.GetType().GetProperties().Any(p => p.Name.StartsWith("ID_") && p.Name != "ID_Genre" && (int)p.GetValue(item) == 0)) db.Set<T>().Add(item);
                    else db.Entry(item).State = item.GetType() == typeof(Artist) && ((Artist)(object)item).ID_Artist == 0 ? EntityState.Added : EntityState.Modified;
                    db.SaveChanges();
                }
                Reload();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить запись: " + ex.Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Delete(object s, RoutedEventArgs e) { var item = grid.SelectedItem as T; if (item == null || MessageBox.Show("Удалить запись?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return; try { using (var db = new KtotoContext()) { db.Entry(item).State = EntityState.Deleted; db.SaveChanges(); } Reload(); } catch (Exception ex) { MessageBox.Show("Не удалось удалить запись: " + ex.Message, "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error); } }
    }
}
