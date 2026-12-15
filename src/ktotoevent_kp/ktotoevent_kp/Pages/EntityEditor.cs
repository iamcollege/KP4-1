using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public class EntityEditor : Window
    {
        private readonly Dictionary<Control, PropertyInfo> controls = new Dictionary<Control, PropertyInfo>();

        public EntityEditor(object item)
        {
            Title = "Редактирование записи";
            Width = 420;
            Height = 500;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;

            var panel = new StackPanel { Margin = new Thickness(15) };
            var fields = item.GetType().GetProperties()
                .Where(p => p.CanWrite && (p.PropertyType == typeof(string) ||
                    p.PropertyType == typeof(int) || p.PropertyType == typeof(decimal) ||
                    p.PropertyType == typeof(DateTime)))
                .ToList();

            foreach (var property in fields)
            {
                if (property.Name.StartsWith("ID_") &&
                    !(item is Artist && property.Name == "ID_Genre"))
                    continue;

                panel.Children.Add(new TextBlock
                {
                    Text = FieldName(property.Name),
                    Margin = new Thickness(0, 0, 0, 3)
                });

                Control control;
                if (item is Artist && property.Name == "ID_Genre")
                {
                    var genres = new List<Genre>();
                    using (var db = new KtotoContext())
                        genres = db.Genres.OrderBy(g => g.GenreName).ToList();

                    var combo = new ComboBox
                    {
                        Height = 28,
                        Margin = new Thickness(0, 0, 0, 8),
                        ItemsSource = genres,
                        DisplayMemberPath = "GenreName",
                        SelectedValuePath = "ID_Genre",
                        SelectedValue = property.GetValue(item)
                    };
                    control = combo;
                }
                else
                {
                    control = new TextBox
                    {
                        Text = property.GetValue(item)?.ToString() ?? "",
                        Margin = new Thickness(0, 0, 0, 8)
                    };
                }

                controls[control] = property;
                panel.Children.Add(control);
            }

            var save = new Button { Content = "Сохранить", Height = 32 };
            save.Click += (sender, args) => SaveValues(item, controls);
            panel.Children.Add(save);
            Content = panel;
        }

        private void SaveValues(object item, Dictionary<Control, PropertyInfo> fields)
        {
            foreach (var pair in fields)
            {
                try
                {
                    object value;
                    var combo = pair.Key as ComboBox;
                    if (combo != null)
                    {
                        if (combo.SelectedValue == null)
                        {
                            MessageBox.Show("Выберите жанр.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        value = Convert.ChangeType(combo.SelectedValue, pair.Value.PropertyType);
                    }
                    else
                    {
                        value = Convert.ChangeType(((TextBox)pair.Key).Text, pair.Value.PropertyType);
                    }
                    pair.Value.SetValue(item, value);
                }
                catch
                {
                    MessageBox.Show("Проверьте значения полей.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            DialogResult = true;
        }

        private static string FieldName(string name)
        {
            var names = new Dictionary<string, string>
            {
                { "StageName", "Название артиста" }, { "ID_Genre", "Жанр" }, { "Fee", "Гонорар" },
                { "Phone", "Телефон" }, { "VenueName", "Название площадки" }, { "Address", "Адрес" },
                { "Capacity", "Вместимость" }, { "RentalCost", "Стоимость аренды" }, { "ClientName", "Клиент" },
                { "Email", "Электронная почта" }, { "GenreName", "Название жанра" }, { "StatusName", "Название статуса" },
                { "FullName", "ФИО" }, { "Position", "Должность" }, { "Login", "Логин" },
                { "Password", "Пароль" }, { "Role", "Роль" }, { "Title", "Название концерта" },
                { "EventDate", "Дата мероприятия" }, { "TicketPrice", "Цена билета" },
                { "ID_Status", "Статус" }, { "ID_Artist", "Артист" }, { "ID_Venue", "Площадка" },
                { "ID_Client", "Клиент" }, { "ID_Employee", "Сотрудник" }
            };
            return names.ContainsKey(name) ? names[name] : name;
        }
    }

    public class ArtistEditor : EntityEditor
    {
        public ArtistEditor(object item) : base(item) { }
    }
}
