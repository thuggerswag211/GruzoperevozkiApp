using System;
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
    public partial class WaybillsPage : Page
    {
        private List<Waybill> _all = new List<Waybill>();

        public WaybillsPage() { InitializeComponent(); LoadData(); }

        private void LoadData()
        {
            using (var db = new GruzContext())
            {
                _all = db.Waybills
                         .Include(w => w.Trip)
                         .Include(w => w.Trip.Vehicle)
                         .Include(w => w.Trip.Driver)
                         .Include(w => w.CreatedByUser)
                         .OrderByDescending(w => w.IssueDate)
                         .ToList();
            }
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var q = _all.AsEnumerable();
            var s = SearchBox.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(s))
                q = q.Where(w =>
                    w.WaybillNumber.ToLower().Contains(s) ||
                    w.Trip.TripNumber.ToLower().Contains(s) ||
                    w.Trip.Driver.FullName.ToLower().Contains(s) ||
                    w.Trip.Vehicle.RegNumber.ToLower().Contains(s));

            if (DateFrom.SelectedDate.HasValue)
                q = q.Where(w => w.IssueDate >= DateFrom.SelectedDate.Value);
            if (DateTo.SelectedDate.HasValue)
                q = q.Where(w => w.IssueDate <= DateTo.SelectedDate.Value.AddDays(1));

            var list = q.ToList();
            Grid.ItemsSource = list;
            CountText.Text   = $"Показано: {list.Count}";
        }

        private void Filter_Changed(object sender, object e) => ApplyFilter();

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            DateFrom.SelectedDate = null;
            DateTo.SelectedDate   = null;
            ApplyFilter();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
            => Nav.Go(new AddWaybillPage());

        private void Grid_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (Grid.SelectedItem is Waybill w)
                Nav.Go(new AddWaybillPage(w.WaybillId));
        }
    }
}
