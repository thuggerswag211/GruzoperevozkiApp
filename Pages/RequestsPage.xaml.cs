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
    public partial class RequestsPage : Page
    {
        private List<TransportRequest> _all = new List<TransportRequest>();
        private bool _isLoaded = false; // Флаг для отслеживания загрузки

        public RequestsPage()
        {
            InitializeComponent();
            this.Loaded += RequestsPage_Loaded;
        }

        private void RequestsPage_Loaded(object sender, RoutedEventArgs e)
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
                    _all = db.Requests
                             .Include(r => r.Counterparty)
                             .Include(r => r.CargoType)
                             .Include(r => r.CreatedByUser)
                             .OrderByDescending(r => r.RequestDate)
                             .ToList();
                }

                // Проверяем каждый элемент перед обращением
                if (MTotal != null)
                    MTotal.Text = _all.Count.ToString();

                if (MNew != null)
                    MNew.Text = _all.Count(r => r.Status == RequestStatus.Новая).ToString();

                if (MAssigned != null)
                    MAssigned.Text = _all.Count(r => r.Status == RequestStatus.Назначена).ToString();

                if (MDone != null)
                    MDone.Text = _all.Count(r => r.Status == RequestStatus.Выполнена).ToString();

                ApplyFilter();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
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
                        q = q.Where(r =>
                            (r.RequestNumber?.ToLower().Contains(s) ?? false) ||
                            (r.Counterparty?.Name?.ToLower().Contains(s) ?? false) ||
                            (r.CargoType?.Name?.ToLower().Contains(s) ?? false));
                    }
                }

                // Проверяем StatusFilter
                if (StatusFilter != null && StatusFilter.SelectedItem is ComboBoxItem ci && ci.Content?.ToString() != "Все")
                {
                    switch (ci.Content?.ToString())
                    {
                        case "Новая":
                            q = q.Where(r => r.Status == RequestStatus.Новая);
                            break;
                        case "Назначена":
                            q = q.Where(r => r.Status == RequestStatus.Назначена);
                            break;
                        case "Выполнена":
                            q = q.Where(r => r.Status == RequestStatus.Выполнена);
                            break;
                        case "Отменена":
                            q = q.Where(r => r.Status == RequestStatus.Отменена);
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
            // Вызываем ApplyFilter только если страница загружена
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
            Nav.Go(new AddRequestPage());
        }

        private void Grid_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (Grid != null && Grid.SelectedItem is TransportRequest r)
                Nav.Go(new AddRequestPage(r.RequestId));
        }
    }
}