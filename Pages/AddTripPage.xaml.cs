using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using GruzBormash.AppData;
using GruzBormash.Helpers;
using GruzBormash.Models;

namespace GruzBormash.Pages
{
    public partial class AddTripPage : Page
    {
        private readonly int? _editId;
        private decimal _fuelNorm = 0;

        public AddTripPage(int? editId = null)
        {
            InitializeComponent();
            _editId = editId;
            LoadCombos();

            if (editId.HasValue)
            {
                TitleText.Text = "Редактировать рейс";
                LoadForEdit(editId.Value);
            }
            else
            {
                TitleText.Text = "Новый рейс";
                DepDatePicker.SelectedDate = DateTime.Today;
                AutoNumber();
            }
        }

        private void LoadCombos()
        {
            using (var db = new GruzContext())
            {
                ReqCombo.ItemsSource     = db.Requests
                    .Where(r => r.Status == RequestStatus.Новая || r.Status == RequestStatus.Назначена)
                    .OrderByDescending(r => r.RequestDate).ToList();
                VehicleCombo.ItemsSource = db.Vehicles.Where(v => v.IsActive).OrderBy(v => v.RegNumber).ToList();
                DriverCombo.ItemsSource  = db.Drivers.Where(d => d.IsActive).OrderBy(d => d.FullName).ToList();
            }
        }

        private void AutoNumber()
        {
            using (var db = new GruzContext())
                NumBox.Text = $"Р-{DateTime.Today:yyyy}-{db.Trips.Count() + 1:D4}";
        }

        private void VehicleCombo_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (VehicleCombo.SelectedItem is Vehicle v)
            {
                _fuelNorm = v.FuelNorm;
                VehicleInfoText.Text = $"Марка: {v.Brand}  |  Грузоподъёмность: {v.LoadCapacity} т  |  Норма топлива: {v.FuelNorm} л/100 км";
                VehicleInfo.Visibility = Visibility.Visible;
                UpdateFuelHint();
            }
        }

        private void Calc_Changed(object sender, TextChangedEventArgs e) => UpdateFuelHint();

        private void UpdateFuelHint()
        {
            if (_fuelNorm > 0 &&
                decimal.TryParse(DistBox.Text.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var dist) && dist > 0)
            {
                var calc = Math.Round(dist * _fuelNorm / 100, 1);
                FuelCalcHint.Text       = $"Расчётный расход топлива по норме: {calc} л";
                FuelCalcHint.Visibility = Visibility.Visible;
            }
            else
            {
                FuelCalcHint.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadForEdit(int id)
        {
            using (var db = new GruzContext())
            {
                var t = db.Trips.Find(id);
                if (t == null) return;
                NumBox.Text                = t.TripNumber;
                DepDatePicker.SelectedDate = t.DepartureDate;
                ArrDatePicker.SelectedDate = t.ArrivalDate;
                DistBox.Text               = t.DistanceFact?.ToString("N1");
                FuelBox.Text               = t.FuelFact?.ToString("N1");
                CostBox.Text               = t.TripCost?.ToString("N2");
                NotesBox.Text              = t.Notes;
                StatusCombo.SelectedIndex  = (int)t.Status - 1;

                ReqCombo.SelectedValuePath     = "RequestId";
                ReqCombo.SelectedValue         = t.RequestId;
                VehicleCombo.SelectedValuePath  = "VehicleId";
                VehicleCombo.SelectedValue      = t.VehicleId;
                DriverCombo.SelectedValuePath   = "DriverId";
                DriverCombo.SelectedValue       = t.DriverId;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            ErrText.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(NumBox.Text))  { Err("Введите номер рейса."); return; }
            if (ReqCombo.SelectedItem == null)           { Err("Выберите заявку."); return; }
            if (VehicleCombo.SelectedItem == null)       { Err("Выберите транспортное средство."); return; }
            if (DriverCombo.SelectedItem == null)        { Err("Выберите водителя."); return; }
            if (DepDatePicker.SelectedDate == null)      { Err("Укажите дату выезда."); return; }

            decimal? dist = ParseDecimal(DistBox.Text);
            decimal? fuel = ParseDecimal(FuelBox.Text);
            decimal? cost = ParseDecimal(CostBox.Text);

            var status = (TripStatus)(StatusCombo.SelectedIndex + 1);

            using (var db = new GruzContext())
            {
                if (!_editId.HasValue &&
                    db.Trips.Any(t => t.TripNumber == NumBox.Text.Trim()))
                { Err("Рейс с таким номером уже существует."); return; }

                if (_editId.HasValue)
                {
                    var t = db.Trips.Find(_editId.Value);
                    if (t == null) return;
                    Fill(t, dist, fuel, cost, status);
                    db.SaveChanges();
                }
                else
                {
                    var t = new Trip { CreatedByUserId = Session.CurrentUser.UserId };
                    Fill(t, dist, fuel, cost, status);
                    db.Trips.Add(t);

                    // Обновляем статус заявки → Назначена
                    var req = db.Requests.Find(t.RequestId);
                    if (req != null && req.Status == RequestStatus.Новая)
                        req.Status = RequestStatus.Назначена;

                    db.SaveChanges();
                }
            }
            Nav.Go(new TripsPage());
        }

        private void Fill(Trip t, decimal? dist, decimal? fuel, decimal? cost, TripStatus status)
        {
            t.TripNumber    = NumBox.Text.Trim();
            t.RequestId     = ((TransportRequest)ReqCombo.SelectedItem).RequestId;
            t.VehicleId     = ((Vehicle)VehicleCombo.SelectedItem).VehicleId;
            t.DriverId      = ((Driver)DriverCombo.SelectedItem).DriverId;
            t.DepartureDate = DepDatePicker.SelectedDate.Value;
            t.ArrivalDate   = ArrDatePicker.SelectedDate;
            t.DistanceFact  = dist;
            t.FuelFact      = fuel;
            t.TripCost      = cost;
            t.Status        = status;
            t.Notes         = NotesBox.Text.Trim();
        }

        private decimal? ParseDecimal(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            if (decimal.TryParse(s.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var v))
                return v;
            return null;
        }

        private void Err(string msg) { ErrText.Text = msg; ErrText.Visibility = Visibility.Visible; }
        private void BtnBack_Click(object sender, RoutedEventArgs e) => Nav.Go(new TripsPage());
    }
}
