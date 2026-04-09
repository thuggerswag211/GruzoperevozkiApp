using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using GruzBormash.AppData;
using GruzBormash.Helpers;
using GruzBormash.Models;

namespace GruzBormash.Pages
{
    public partial class AddWaybillPage : Page
    {
        private readonly int? _editId;

        public AddWaybillPage(int? editId = null)
        {
            InitializeComponent();
            _editId = editId;
            LoadCombos();

            if (editId.HasValue)
            {
                TitleText.Text = "Редактировать путевой лист";
                LoadForEdit(editId.Value);
            }
            else
            {
                TitleText.Text = "Новый путевой лист";
                IssueDatePicker.SelectedDate = DateTime.Today;
                IssuedByBox.Text = Session.CurrentUser?.FullName;
                AutoNumber();
            }
        }

        private void LoadCombos()
        {
            using (var db = new GruzContext())
            {
                // Рейсы без путевого листа (или при редактировании — включая текущий)
                var tripsWithWaybill = db.Waybills
                    .Where(w => !_editId.HasValue || w.WaybillId != _editId.Value)
                    .Select(w => w.TripId).ToList();

                TripCombo.ItemsSource = db.Trips
                    .Where(t => !tripsWithWaybill.Contains(t.TripId) &&
                                (t.Status == TripStatus.Запланирован || t.Status == TripStatus.ВПути))
                    .OrderByDescending(t => t.DepartureDate)
                    .ToList();
            }
        }

        private void AutoNumber()
        {
            using (var db = new GruzContext())
                NumBox.Text = $"ПЛ-{DateTime.Today:yyyy}-{db.Waybills.Count() + 1:D4}";
        }

        private void TripCombo_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (TripCombo.SelectedItem is Trip t)
            {
                using (var db = new GruzContext())
                {
                    var trip = db.Trips
                        .Include("Vehicle")
                        .Include("Driver")
                        .FirstOrDefault(x => x.TripId == t.TripId);
                    if (trip != null)
                    {
                        TripInfoText.Text = $"ТС: {trip.Vehicle?.RegNumber} ({trip.Vehicle?.Brand})  |  " +
                                            $"Водитель: {trip.Driver?.FullName}  |  " +
                                            $"Выезд: {trip.DepartureDate:dd.MM.yyyy}";
                        TripInfo.Visibility = Visibility.Visible;
                    }
                }
            }
        }

        private void Calc_Changed(object sender, TextChangedEventArgs e)
        {
            if (decimal.TryParse(OdoStartBox.Text.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var s) &&
                decimal.TryParse(OdoEndBox.Text.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var en) && en > s)
            {
                MileageHint.Text       = $"Пробег по путевому листу: {en - s:N1} км";
                MileageHint.Visibility = Visibility.Visible;
            }
            else
            {
                MileageHint.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadForEdit(int id)
        {
            using (var db = new GruzContext())
            {
                var w = db.Waybills.Find(id);
                if (w == null) return;
                NumBox.Text                   = w.WaybillNumber;
                IssueDatePicker.SelectedDate  = w.IssueDate;
                ReturnDatePicker.SelectedDate = w.ReturnDate;
                OdoStartBox.Text              = w.OdometerStart.ToString("N1");
                OdoEndBox.Text                = w.OdometerEnd?.ToString("N1");
                FuelIssuedBox.Text            = w.FuelIssued.ToString("N1");
                FuelReturnBox.Text            = w.FuelReturn?.ToString("N1");
                IssuedByBox.Text              = w.IssuedBy;
                NotesBox.Text                 = w.Notes;
                TripCombo.SelectedValuePath   = "TripId";
                TripCombo.SelectedValue       = w.TripId;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            ErrText.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(NumBox.Text))   { Err("Введите номер путевого листа."); return; }
            if (TripCombo.SelectedItem == null)           { Err("Выберите рейс."); return; }
            if (IssueDatePicker.SelectedDate == null)     { Err("Укажите дату выдачи."); return; }
            if (!decimal.TryParse(OdoStartBox.Text.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var odoStart) || odoStart < 0)
            { Err("Введите корректный одометр на выезде."); return; }
            if (!decimal.TryParse(FuelIssuedBox.Text.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var fuelIssued) || fuelIssued < 0)
            { Err("Введите корректное количество выданного топлива."); return; }

            decimal? odoEnd    = ParseDecimal(OdoEndBox.Text);
            decimal? fuelReturn= ParseDecimal(FuelReturnBox.Text);

            using (var db = new GruzContext())
            {
                if (!_editId.HasValue &&
                    db.Waybills.Any(w => w.WaybillNumber == NumBox.Text.Trim()))
                { Err("Путевой лист с таким номером уже существует."); return; }

                if (_editId.HasValue)
                {
                    var w = db.Waybills.Find(_editId.Value);
                    if (w == null) return;
                    Fill(w, odoStart, odoEnd, fuelIssued, fuelReturn);
                    db.SaveChanges();
                }
                else
                {
                    var w = new Waybill { CreatedByUserId = Session.CurrentUser.UserId };
                    Fill(w, odoStart, odoEnd, fuelIssued, fuelReturn);
                    w.TripId = ((Trip)TripCombo.SelectedItem).TripId;
                    db.Waybills.Add(w);

                    // Переводим рейс в статус "В пути"
                    var trip = db.Trips.Find(w.TripId);
                    if (trip != null && trip.Status == TripStatus.Запланирован)
                        trip.Status = TripStatus.ВПути;

                    db.SaveChanges();
                }
            }
            Nav.Go(new WaybillsPage());
        }

        private void Fill(Waybill w, decimal odoStart, decimal? odoEnd,
                          decimal fuelIssued, decimal? fuelReturn)
        {
            w.WaybillNumber  = NumBox.Text.Trim();
            w.IssueDate      = IssueDatePicker.SelectedDate.Value;
            w.ReturnDate     = ReturnDatePicker.SelectedDate;
            w.OdometerStart  = odoStart;
            w.OdometerEnd    = odoEnd;
            w.FuelIssued     = fuelIssued;
            w.FuelReturn     = fuelReturn;
            w.IssuedBy       = IssuedByBox.Text.Trim();
            w.Notes          = NotesBox.Text.Trim();
        }

        private decimal? ParseDecimal(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            if (decimal.TryParse(s.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var v)) return v;
            return null;
        }

        private void Err(string msg) { ErrText.Text = msg; ErrText.Visibility = Visibility.Visible; }
        private void BtnBack_Click(object sender, RoutedEventArgs e) => Nav.Go(new WaybillsPage());
    }
}
