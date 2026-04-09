using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GruzBormash.AppData;
using GruzBormash.Helpers;
using GruzBormash.Models;

namespace GruzBormash.Pages
{
    public partial class TripsPage : Page
    {
        private List<Trip> _all = new List<Trip>();
        private bool _isLoaded = false;

        public TripsPage()
        {
            InitializeComponent();
            this.Loaded += TripsPage_Loaded;
        }

        private void TripsPage_Loaded(object sender, RoutedEventArgs e)
        {
            _isLoaded = true;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var db = new GruzContext())
                {
                    _all = db.Trips
                             .Include(t => t.Request)
                             .Include(t => t.Vehicle)
                             .Include(t => t.Driver)
                             .Include(t => t.CreatedByUser)
                             .OrderByDescending(t => t.DepartureDate)
                             .ToList();
                }

                ApplyFilter();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке рейсов: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilter()
        {
            // ВАЖНО: Проверяем, что Grid инициализирован
            if (Grid == null)
            {
                System.Diagnostics.Debug.WriteLine("Grid is null in ApplyFilter");
                return;
            }

            if (_all == null || _all.Count == 0)
            {
                Grid.ItemsSource = null;
                if (CountText != null)
                    CountText.Text = "Показано: 0";
                return;
            }

            try
            {
                var q = _all.AsEnumerable();

                // Проверяем SearchBox
                if (SearchBox != null)
                {
                    var s = SearchBox.Text.Trim().ToLower();
                    if (!string.IsNullOrEmpty(s))
                    {
                        q = q.Where(t =>
                            (t.TripNumber?.ToLower().Contains(s) ?? false) ||
                            (t.Driver?.FullName?.ToLower().Contains(s) ?? false) ||
                            (t.Vehicle?.RegNumber?.ToLower().Contains(s) ?? false) ||
                            (t.Request?.RequestNumber?.ToLower().Contains(s) ?? false));
                    }
                }

                // Проверяем StatusFilter
                if (StatusFilter != null && StatusFilter.SelectedItem is ComboBoxItem ci && ci.Content?.ToString() != "Все")
                {
                    switch (ci.Content?.ToString())
                    {
                        case "Запланирован":
                            q = q.Where(t => t.Status == TripStatus.Запланирован);
                            break;
                        case "В пути":
                            q = q.Where(t => t.Status == TripStatus.ВПути);
                            break;
                        case "Завершён":
                            q = q.Where(t => t.Status == TripStatus.Завершён);
                            break;
                        case "Отменён":
                            q = q.Where(t => t.Status == TripStatus.Отменён);
                            break;
                    }
                }

                var list = q.ToList();
                Grid.ItemsSource = list;

                if (CountText != null)
                    CountText.Text = $"Показано: {list.Count}";
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка в ApplyFilter: {ex.Message}");
            }
        }

        private void Filter_Changed(object sender, object e)
        {
            if (_isLoaded)
                ApplyFilter();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            if (SearchBox != null)
                SearchBox.Text = "";

            if (StatusFilter != null)
                StatusFilter.SelectedIndex = 0;

            if (_isLoaded)
                ApplyFilter();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            Nav.Go(new AddTripPage());
        }

        private void Grid_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (Grid != null && Grid.SelectedItem is Trip t)
                Nav.Go(new AddTripPage(t.TripId));
        }
    }
}