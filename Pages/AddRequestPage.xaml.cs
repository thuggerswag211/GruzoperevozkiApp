using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using GruzBormash.AppData;
using GruzBormash.Helpers;
using GruzBormash.Models;

namespace GruzBormash.Pages
{
    public partial class AddRequestPage : Page
    {
        private readonly int? _editId;

        public AddRequestPage(int? editId = null)
        {
            InitializeComponent();
            _editId = editId;
            LoadCombos();

            if (editId.HasValue)
            {
                TitleText.Text = "Редактировать заявку";
                StatusLabel.Visibility = Visibility.Visible;
                StatusCombo.Visibility = Visibility.Visible;
                LoadForEdit(editId.Value);
            }
            else
            {
                TitleText.Text = "Новая заявка";
                ReqDatePicker.SelectedDate = DateTime.Today;
                AutoNumber();
            }
        }

        private void LoadCombos()
        {
            using (var db = new GruzContext())
            {
                CpCombo.ItemsSource    = db.Counterparties.Where(c => c.IsActive).OrderBy(c => c.Name).ToList();
                CargoCombo.ItemsSource = db.CargoTypes.OrderBy(c => c.Name).ToList();
            }
        }

        private void AutoNumber()
        {
            using (var db = new GruzContext())
            {
                var num = db.Requests.Count() + 1;
                NumBox.Text = $"З-{DateTime.Today:yyyy}-{num:D4}";
            }
        }

        private void LoadForEdit(int id)
        {
            using (var db = new GruzContext())
            {
                var r = db.Requests.Find(id);
                if (r == null) return;
                NumBox.Text                 = r.RequestNumber;
                LoadAddrBox.Text            = r.LoadAddress;
                UnloadAddrBox.Text          = r.UnloadAddress;
                WeightBox.Text              = r.CargoWeight.ToString("N3");
                DistBox.Text                = r.Distance?.ToString("N1");
                ReqDatePicker.SelectedDate  = r.RequestDate;
                ReqDeadline.SelectedDate    = r.RequiredDate;
                NotesBox.Text               = r.Notes;
                CpCombo.SelectedValue       = r.CounterpartyId;
                CargoCombo.SelectedValue    = r.CargoTypeId;

                // Bind SelectedValue
                CpCombo.DisplayMemberPath   = "Name";
                CpCombo.SelectedValuePath   = "CounterpartyId";
                CpCombo.SelectedValue       = r.CounterpartyId;
                CargoCombo.DisplayMemberPath= "Name";
                CargoCombo.SelectedValuePath= "CargoTypeId";
                CargoCombo.SelectedValue    = r.CargoTypeId;

                StatusCombo.SelectedIndex   = (int)r.Status - 1;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            ErrText.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(NumBox.Text))         { Err("Введите номер заявки."); return; }
            if (CpCombo.SelectedItem == null)                   { Err("Выберите контрагента."); return; }
            if (CargoCombo.SelectedItem == null)                { Err("Выберите номенклатуру груза."); return; }
            if (!decimal.TryParse(WeightBox.Text.Replace(',','.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var weight) || weight <= 0)
            { Err("Введите корректный вес (число > 0)."); return; }
            if (ReqDatePicker.SelectedDate == null) { Err("Укажите дату заявки."); return; }

            decimal? dist = null;
            if (!string.IsNullOrWhiteSpace(DistBox.Text))
            {
                if (!decimal.TryParse(DistBox.Text.Replace(',','.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var d) || d < 0)
                { Err("Расстояние должно быть числом >= 0."); return; }
                dist = d;
            }

            using (var db = new GruzContext())
            {
                if (!_editId.HasValue &&
                    db.Requests.Any(r => r.RequestNumber == NumBox.Text.Trim()))
                { Err("Заявка с таким номером уже существует."); return; }

                if (_editId.HasValue)
                {
                    var r = db.Requests.Find(_editId.Value);
                    if (r == null) return;
                    Fill(r, weight, dist);
                    r.Status = (RequestStatus)(StatusCombo.SelectedIndex + 1);
                    db.SaveChanges();
                }
                else
                {
                    var r = new TransportRequest { CreatedByUserId = Session.CurrentUser.UserId };
                    Fill(r, weight, dist);
                    db.Requests.Add(r);
                    db.SaveChanges();
                }
            }
            Nav.Go(new RequestsPage());
        }

        private void Fill(TransportRequest r, decimal weight, decimal? dist)
        {
            r.RequestNumber  = NumBox.Text.Trim();
            r.CounterpartyId = ((Counterparty)CpCombo.SelectedItem).CounterpartyId;
            r.CargoTypeId    = ((CargoType)CargoCombo.SelectedItem).CargoTypeId;
            r.LoadAddress    = LoadAddrBox.Text.Trim();
            r.UnloadAddress  = UnloadAddrBox.Text.Trim();
            r.CargoWeight    = weight;
            r.Distance       = dist;
            r.RequestDate    = ReqDatePicker.SelectedDate.Value;
            r.RequiredDate   = ReqDeadline.SelectedDate;
            r.Notes          = NotesBox.Text.Trim();
        }

        private void Err(string msg) { ErrText.Text = msg; ErrText.Visibility = Visibility.Visible; }
        private void BtnBack_Click(object sender, RoutedEventArgs e) => Nav.Go(new RequestsPage());
    }
}
