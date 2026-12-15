using System;
using System.Linq;
using System.Windows;
using System.Data.Entity;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public partial class ConcertsPage : System.Windows.Controls.Page
    {
        public ConcertsPage()
        {
            InitializeComponent();
            Reload();
        }

        private void Reload()
        {
            try
            {
                using (var db = new KtotoContext())
                {
                    ConcertsGrid.ItemsSource = db.Concerts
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

        private Concert SelectedConcert { get { return ConcertsGrid.SelectedItem as Concert; } }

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
