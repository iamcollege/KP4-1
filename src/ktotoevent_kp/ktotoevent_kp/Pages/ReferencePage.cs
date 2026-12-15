using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public class ReferencePage : Page
    {
        public ReferencePage(string title, Func<KtotoContext, IEnumerable<object>> loadItems)
        {
            Title = title;
            Content = CreateContent(title, loadItems);
        }

        private UIElement CreateContent(string title, Func<KtotoContext, IEnumerable<object>> loadItems)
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
                    dataGrid.ItemsSource = loadItems(db);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки справочника", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            grid.Children.Add(dataGrid);
            return grid;
        }
    }
}
