using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using GruzBormash.AppData;
using GruzBormash.Models;

namespace GruzBormash.Pages
{
    // Режим редактирования
    enum EditMode
    {
        None, AddVehicle, EditVehicle, AddDriver, EditDriver,
        AddCp, EditCp, AddCargo, EditCargo
    }

    public partial class DictionariesPage : Page
    {
        private EditMode _mode = EditMode.None;
        private int _editId;

        // Поля формы (создаём динамически)
        private TextBox _f1, _f2, _f3, _f4, _f5, _f6;
        private CheckBox _chkActive;

        // Данные - ИСПОЛЬЗУЕМ ObservableCollection
        private ObservableCollection<Vehicle> _vehicles = new ObservableCollection<Vehicle>();
        private ObservableCollection<Driver> _drivers = new ObservableCollection<Driver>();
        private ObservableCollection<Counterparty> _cps = new ObservableCollection<Counterparty>();
        private ObservableCollection<CargoType> _cargos = new ObservableCollection<CargoType>();

        public DictionariesPage()
        {
            InitializeComponent();

            // Привязываем DataGrid к коллекциям
            VehicleGrid.ItemsSource = _vehicles;
            DriverGrid.ItemsSource = _drivers;
            CpGrid.ItemsSource = _cps;
            CargoGrid.ItemsSource = _cargos;

           
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAll();
            VehicleGrid.ItemsSource = null;
            VehicleGrid.ItemsSource = _vehicles;

            DriverGrid.ItemsSource = null;
            DriverGrid.ItemsSource = _drivers;

            CpGrid.ItemsSource = null;
            CpGrid.ItemsSource = _cps;

            CargoGrid.ItemsSource = null;
            CargoGrid.ItemsSource = _cargos;
        }
        private void LoadAll()
        {
            using (var db = new GruzContext())
            {
                var vehiclesCount = db.Vehicles.Count();
                var driversCount = db.Drivers.Count();
                var cpsCount = db.Counterparties.Count();
                var cargosCount = db.CargoTypes.Count();

                System.Diagnostics.Debug.WriteLine($"=== LoadAll: Загружено из БД ===");
                System.Diagnostics.Debug.WriteLine($"ТС: {vehiclesCount}");
                System.Diagnostics.Debug.WriteLine($"Водители: {driversCount}");
                System.Diagnostics.Debug.WriteLine($"Контрагенты: {cpsCount}");
                System.Diagnostics.Debug.WriteLine($"Типы грузов: {cargosCount}");

                _vehicles.Clear();
                foreach (var v in db.Vehicles.OrderBy(v => v.RegNumber))
                    _vehicles.Add(v);

                _drivers.Clear();
                foreach (var d in db.Drivers.OrderBy(d => d.FullName))
                    _drivers.Add(d);

                _cps.Clear();
                foreach (var c in db.Counterparties.OrderBy(c => c.Name))
                    _cps.Add(c);

                _cargos.Clear();
                foreach (var ct in db.CargoTypes.OrderBy(c => c.Name))
                    _cargos.Add(ct);
            }
        }
        

        // ── Поиск (работает с ObservableCollection) ──
        private void VehicleSearch_Changed(object s, TextChangedEventArgs e)
        {
            var q = VehicleSearch.Text.ToLower();
            if (string.IsNullOrEmpty(q))
            {
                VehicleGrid.ItemsSource = _vehicles;
            }
            else
            {
                var filtered = _vehicles.Where(v => v.RegNumber.ToLower().Contains(q) ||
                                                    v.Brand.ToLower().Contains(q)).ToList();
                VehicleGrid.ItemsSource = filtered;
            }
        }

        private void DriverSearch_Changed(object s, TextChangedEventArgs e)
        {
            var q = DriverSearch.Text.ToLower();
            if (string.IsNullOrEmpty(q))
            {
                DriverGrid.ItemsSource = _drivers;
            }
            else
            {
                var filtered = _drivers.Where(d => d.FullName.ToLower().Contains(q)).ToList();
                DriverGrid.ItemsSource = filtered;
            }
        }

        private void CpSearch_Changed(object s, TextChangedEventArgs e)
        {
            var q = CpSearch.Text.ToLower();
            if (string.IsNullOrEmpty(q))
            {
                CpGrid.ItemsSource = _cps;
            }
            else
            {
                var filtered = _cps.Where(c => c.Name.ToLower().Contains(q) ||
                                               (c.INN ?? "").ToLower().Contains(q)).ToList();
                CpGrid.ItemsSource = filtered;
            }
        }

        // ── Кнопки добавить ──
        private void BtnAddVehicle_Click(object s, RoutedEventArgs e) => ShowForm(EditMode.AddVehicle, 0);
        private void BtnAddDriver_Click(object s, RoutedEventArgs e) => ShowForm(EditMode.AddDriver, 0);
        private void BtnAddCp_Click(object s, RoutedEventArgs e) => ShowForm(EditMode.AddCp, 0);
        private void BtnAddCargo_Click(object s, RoutedEventArgs e) => ShowForm(EditMode.AddCargo, 0);

        // ── Двойной клик — редактировать ──
        private void VehicleGrid_DoubleClick(object s, System.Windows.Input.MouseButtonEventArgs e)
        { if (VehicleGrid.SelectedItem is Vehicle v) ShowForm(EditMode.EditVehicle, v.VehicleId); }
        private void DriverGrid_DoubleClick(object s, System.Windows.Input.MouseButtonEventArgs e)
        { if (DriverGrid.SelectedItem is Driver d) ShowForm(EditMode.EditDriver, d.DriverId); }
        private void CpGrid_DoubleClick(object s, System.Windows.Input.MouseButtonEventArgs e)
        { if (CpGrid.SelectedItem is Counterparty c) ShowForm(EditMode.EditCp, c.CounterpartyId); }
        private void CargoGrid_DoubleClick(object s, System.Windows.Input.MouseButtonEventArgs e)
        { if (CargoGrid.SelectedItem is CargoType ct) ShowForm(EditMode.EditCargo, ct.CargoTypeId); }

        // ── Показать форму ──
        private void ShowForm(EditMode mode, int id)
        {
            _mode = mode;
            _editId = id;
            EditFields.Children.Clear();
            EditErr.Visibility = Visibility.Collapsed;
            BtnToggleActive.Visibility = (id > 0) ? Visibility.Visible : Visibility.Collapsed;

            switch (mode)
            {
                case EditMode.AddVehicle:
                case EditMode.EditVehicle:
                    EditTitle.Text = mode == EditMode.AddVehicle ? "Новое ТС" : "Редактировать ТС";
                    _f1 = Field("Рег. номер *");
                    _f2 = Field("Марка / модель *");
                    _f3 = Field("Тип (грузовик, фура…)");
                    _f4 = Field("Грузоподъёмность, т *");
                    _f5 = Field("Норма топлива, л/100 км *");
                    _f6 = Field("Примечание");
                    if (id > 0)
                    {
                        var v = _vehicles.First(x => x.VehicleId == id);
                        _f1.Text = v.RegNumber; _f2.Text = v.Brand;
                        _f3.Text = v.VehicleType;
                        _f4.Text = v.LoadCapacity.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        _f5.Text = v.FuelNorm.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        _f6.Text = v.Notes;
                        SetToggle(v.IsActive);
                    }
                    break;

                case EditMode.AddDriver:
                case EditMode.EditDriver:
                    EditTitle.Text = mode == EditMode.AddDriver ? "Новый водитель" : "Редактировать водителя";
                    _f1 = Field("ФИО *");
                    _f2 = Field("№ водительского удостоверения");
                    _f3 = Field("Телефон");
                    _f4 = Field("Дата приёма (дд.мм.гггг)");
                    if (id > 0)
                    {
                        var d = _drivers.First(x => x.DriverId == id);
                        _f1.Text = d.FullName; _f2.Text = d.LicenseNum;
                        _f3.Text = d.Phone;
                        _f4.Text = d.HiredDate?.ToString("dd.MM.yyyy");
                        SetToggle(d.IsActive);
                    }
                    break;

                case EditMode.AddCp:
                case EditMode.EditCp:
                    EditTitle.Text = mode == EditMode.AddCp ? "Новый контрагент" : "Редактировать контрагента";
                    _f1 = Field("Наименование *");
                    _f2 = Field("ИНН");
                    _f3 = Field("Телефон");
                    _f4 = Field("Контактное лицо");
                    _f5 = Field("Адрес");
                    if (id > 0)
                    {
                        var c = _cps.First(x => x.CounterpartyId == id);
                        _f1.Text = c.Name; _f2.Text = c.INN;
                        _f3.Text = c.Phone; _f4.Text = c.Contact; _f5.Text = c.Address;
                        SetToggle(c.IsActive);
                    }
                    break;

                case EditMode.AddCargo:
                case EditMode.EditCargo:
                    EditTitle.Text = mode == EditMode.AddCargo ? "Новая номенклатура" : "Редактировать номенклатуру";
                    _f1 = Field("Наименование *");
                    _f2 = Field("Единица измерения (т, м³…)");
                    _f3 = Field("Примечание");
                    if (id > 0)
                    {
                        var ct = _cargos.First(x => x.CargoTypeId == id);
                        _f1.Text = ct.Name; _f2.Text = ct.Unit; _f3.Text = ct.Notes;
                    }
                    break;
            }

            EditPanel.Visibility = Visibility.Visible;
        }

        private TextBox Field(string label)
        {
            var sp = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
            sp.Children.Add(new TextBlock
            {
                Text = label,
                FontSize = 12,
                Foreground = System.Windows.Media.Brushes.Gray,
                Margin = new Thickness(0, 0, 0, 3)
            });
            var tb = new TextBox
            {
                FontSize = 13,
                Padding = new Thickness(8, 5, 8, 5),
                BorderBrush = System.Windows.Media.Brushes.LightGray,
                BorderThickness = new Thickness(1)
            };
            sp.Children.Add(tb);
            EditFields.Children.Add(sp);
            return tb;
        }

        private void SetToggle(bool isActive)
        {
            BtnToggleActive.Content = isActive ? "Заблокировать" : "Активировать";
        }

        private void BtnEditClose_Click(object s, RoutedEventArgs e)
        {
            EditPanel.Visibility = Visibility.Collapsed;
            _mode = EditMode.None;
        }

        private void BtnToggleActive_Click(object s, RoutedEventArgs e)
        {
            using (var db = new GruzContext())
            {
                switch (_mode)
                {
                    case EditMode.EditVehicle:
                        var v = db.Vehicles.Find(_editId);
                        if (v != null) { v.IsActive = !v.IsActive; db.SaveChanges(); }
                        break;
                    case EditMode.EditDriver:
                        var d = db.Drivers.Find(_editId);
                        if (d != null) { d.IsActive = !d.IsActive; db.SaveChanges(); }
                        break;
                    case EditMode.EditCp:
                        var c = db.Counterparties.Find(_editId);
                        if (c != null) { c.IsActive = !c.IsActive; db.SaveChanges(); }
                        break;
                }
            }
            LoadAll();
            EditPanel.Visibility = Visibility.Collapsed;
        }

        private void BtnEditSave_Click(object s, RoutedEventArgs e)
        {
            EditErr.Visibility = Visibility.Collapsed;

            try
            {
                using (var db = new GruzContext())
                {
                    switch (_mode)
                    {
                        case EditMode.AddVehicle:
                        case EditMode.EditVehicle:
                            if (string.IsNullOrWhiteSpace(_f1.Text)) { Err("Введите рег. номер."); return; }
                            if (string.IsNullOrWhiteSpace(_f2.Text)) { Err("Введите марку/модель."); return; }

                            if (!decimal.TryParse(_f4.Text.Replace(',', '.'),
                                System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.InvariantCulture, out var lc) || lc < 0)
                            { Err("Введите корректную грузоподъёмность."); return; }

                            if (!decimal.TryParse(_f5.Text.Replace(',', '.'),
                                System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.InvariantCulture, out var fn) || fn < 0)
                            { Err("Введите корректную норму топлива."); return; }

                            if (_mode == EditMode.AddVehicle)
                            {
                                var newVehicle = new Vehicle
                                {
                                    RegNumber = _f1.Text.Trim(),
                                    Brand = _f2.Text.Trim(),
                                    VehicleType = _f3.Text.Trim(),
                                    LoadCapacity = lc,
                                    FuelNorm = fn,
                                    Notes = _f6?.Text.Trim(),
                                    IsActive = true
                                };
                                db.Vehicles.Add(newVehicle);
                                db.SaveChanges();

                                // Добавляем в коллекцию
                                _vehicles.Add(newVehicle);
                            }
                            else
                            {
                                var v = db.Vehicles.Find(_editId);
                                if (v != null)
                                {
                                    v.RegNumber = _f1.Text.Trim();
                                    v.Brand = _f2.Text.Trim();
                                    v.VehicleType = _f3.Text.Trim();
                                    v.LoadCapacity = lc;
                                    v.FuelNorm = fn;
                                    v.Notes = _f6?.Text.Trim();
                                    db.SaveChanges();

                                    // Обновляем в коллекции
                                    var index = _vehicles.IndexOf(_vehicles.First(x => x.VehicleId == _editId));
                                    _vehicles[index] = v;
                                }
                            }
                            break;

                        case EditMode.AddDriver:
                        case EditMode.EditDriver:
                            if (string.IsNullOrWhiteSpace(_f1.Text)) { Err("Введите ФИО."); return; }
                            DateTime? hired = null;
                            if (!string.IsNullOrWhiteSpace(_f4.Text) &&
                                DateTime.TryParseExact(_f4.Text, "dd.MM.yyyy",
                                    System.Globalization.CultureInfo.InvariantCulture,
                                    System.Globalization.DateTimeStyles.None, out var hd))
                                hired = hd;

                            if (_mode == EditMode.AddDriver)
                            {
                                var newDriver = new Driver
                                {
                                    FullName = _f1.Text.Trim(),
                                    LicenseNum = _f2.Text.Trim(),
                                    Phone = _f3.Text.Trim(),
                                    HiredDate = hired,
                                    IsActive = true
                                };
                                db.Drivers.Add(newDriver);
                                db.SaveChanges();
                                _drivers.Add(newDriver);
                            }
                            else
                            {
                                var d = db.Drivers.Find(_editId);
                                if (d != null)
                                {
                                    d.FullName = _f1.Text.Trim();
                                    d.LicenseNum = _f2.Text.Trim();
                                    d.Phone = _f3.Text.Trim();
                                    d.HiredDate = hired;
                                    db.SaveChanges();

                                    var index = _drivers.IndexOf(_drivers.First(x => x.DriverId == _editId));
                                    _drivers[index] = d;
                                }
                            }
                            break;

                        case EditMode.AddCp:
                        case EditMode.EditCp:
                            if (string.IsNullOrWhiteSpace(_f1.Text)) { Err("Введите наименование."); return; }
                            if (_mode == EditMode.AddCp)
                            {
                                var newCp = new Counterparty
                                {
                                    Name = _f1.Text.Trim(),
                                    INN = _f2.Text.Trim(),
                                    Phone = _f3.Text.Trim(),
                                    Contact = _f4.Text.Trim(),
                                    Address = _f5?.Text.Trim(),
                                    IsActive = true
                                };
                                db.Counterparties.Add(newCp);
                                db.SaveChanges();
                                _cps.Add(newCp);
                            }
                            else
                            {
                                var c = db.Counterparties.Find(_editId);
                                if (c != null)
                                {
                                    c.Name = _f1.Text.Trim();
                                    c.INN = _f2.Text.Trim();
                                    c.Phone = _f3.Text.Trim();
                                    c.Contact = _f4.Text.Trim();
                                    c.Address = _f5?.Text.Trim();
                                    db.SaveChanges();

                                    var index = _cps.IndexOf(_cps.First(x => x.CounterpartyId == _editId));
                                    _cps[index] = c;
                                }
                            }
                            break;

                        case EditMode.AddCargo:
                        case EditMode.EditCargo:
                            if (string.IsNullOrWhiteSpace(_f1.Text)) { Err("Введите наименование."); return; }
                            if (_mode == EditMode.AddCargo)
                            {
                                var newCargo = new CargoType
                                {
                                    Name = _f1.Text.Trim(),
                                    Unit = string.IsNullOrWhiteSpace(_f2.Text) ? "т" : _f2.Text.Trim(),
                                    Notes = _f3?.Text.Trim()
                                };
                                db.CargoTypes.Add(newCargo);
                                db.SaveChanges();
                                _cargos.Add(newCargo);
                            }
                            else
                            {
                                var ct = db.CargoTypes.Find(_editId);
                                if (ct != null)
                                {
                                    ct.Name = _f1.Text.Trim();
                                    ct.Unit = string.IsNullOrWhiteSpace(_f2.Text) ? "т" : _f2.Text.Trim();
                                    ct.Notes = _f3?.Text.Trim();
                                    db.SaveChanges();

                                    var index = _cargos.IndexOf(_cargos.First(x => x.CargoTypeId == _editId));
                                    _cargos[index] = ct;
                                }
                            }
                            break;
                    }
                }

                // Обновляем поиск (если активен)
                VehicleSearch_Changed(null, null);
                DriverSearch_Changed(null, null);
                CpSearch_Changed(null, null);

                EditPanel.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                Err($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void Err(string msg) { EditErr.Text = msg; EditErr.Visibility = Visibility.Visible; }
    }
}