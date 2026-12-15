using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public class ReferenceCrudController<T> where T : class, new()
    {
        private readonly Page page;
        private readonly DataGrid grid;
        private readonly Func<KtotoContext, List<T>> load;
        private readonly Func<T, Window> editor;

        public ReferenceCrudController(Page page, DataGrid grid, Func<KtotoContext, List<T>> loader, Func<T, Window> editWindow)
        {
            this.page = page;
            this.grid = grid;
            load = loader;
            editor = editWindow;
            Reload();
        }

        public void Add()
        {
            Save(new T());
        }

        public void Edit()
        {
            var item = grid.SelectedItem as T;
            if (item != null)
                Save(item);
        }

        public void Delete()
        {
            var item = grid.SelectedItem as T;
            if (item == null || MessageBox.Show("Удалить запись?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            try
            {
                using (var db = new KtotoContext())
                {
                    db.Entry(item).State = EntityState.Deleted;
                    db.SaveChanges();
                }
                Reload();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить запись: " + ex.Message, "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Reload()
        {
            try
            {
                using (var db = new KtotoContext())
                    grid.ItemsSource = load(db);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить справочник: " + ex.Message, "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Save(T item)
        {
            var window = editor(item);
            window.Owner = Window.GetWindow(page);
            if (window.ShowDialog() != true)
                return;

            try
            {
                using (var db = new KtotoContext())
                {
                    if (IsNew(item))
                        db.Set<T>().Add(item);
                    else
                        db.Entry(item).State = EntityState.Modified;
                    db.SaveChanges();
                }
                Reload();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить запись: " + ex.Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static bool IsNew(T item)
        {
            var key = typeof(T).GetProperties()
                .FirstOrDefault(p => p.Name.StartsWith("ID_") && p.PropertyType == typeof(int));
            return key != null && (int)key.GetValue(item) == 0;
        }
    }
}
