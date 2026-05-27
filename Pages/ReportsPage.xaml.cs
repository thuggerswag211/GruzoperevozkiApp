using GruzBormash.AppData;
using GruzBormash.Helpers;
using GruzBormash.Models;
using Microsoft.Win32;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Color = System.Drawing.Color;
using MessageBox = System.Windows.MessageBox;

namespace GruzBormash.Pages
{
    public partial class ReportsPage : Page
    {
        public ReportsPage()
        {
            InitializeComponent();
            DateFrom.SelectedDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTo.SelectedDate = DateTime.Today;
            Generate();
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e) => Generate();

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            DateFrom.SelectedDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTo.SelectedDate = DateTime.Today;
            Generate();
        }

        private void Generate()
        {
            var from = DateFrom.SelectedDate ?? DateTime.MinValue;
            var to = (DateTo.SelectedDate ?? DateTime.Today).AddDays(1);

            using (var db = new GruzContext())
            {
                var trips = db.Trips
                    .Include(t => t.Request)
                    .Include(t => t.Vehicle)
                    .Include(t => t.Driver)
                    .Where(t => t.DepartureDate >= from && t.DepartureDate < to)
                    .ToList();

                SumTrips.Text = trips.Count.ToString();
                SumRequests.Text = trips.Select(t => t.RequestId).Distinct().Count().ToString();
                SumDist.Text = trips.Sum(t => t.DistanceFact ?? 0).ToString("N1");
                SumFuel.Text = trips.Sum(t => t.FuelFact ?? 0).ToString("N1");
                SumCost.Text = trips.Sum(t => t.TripCost ?? 0).ToString("N2");

                GridTrips.ItemsSource = trips.OrderByDescending(t => t.DepartureDate).ToList();

                GridDrivers.ItemsSource = trips
                    .GroupBy(t => t.Driver.FullName)
                    .Select(g => new
                    {
                        DriverName = g.Key,
                        TripCount = g.Count(),
                        TotalDist = g.Sum(t => t.DistanceFact ?? 0),
                        TotalFuel = g.Sum(t => t.FuelFact ?? 0),
                        TotalCost = g.Sum(t => t.TripCost ?? 0)
                    })
                    .OrderByDescending(x => x.TripCount)
                    .ToList();

                GridRoutes.ItemsSource = trips
                    .GroupBy(t => new
                    {
                        LoadAddr = t.Request.LoadAddress ?? "",
                        UnloadAddr = t.Request.UnloadAddress ?? ""
                    })
                    .Select(g => new
                    {
                        g.Key.LoadAddr,
                        g.Key.UnloadAddr,
                        Count = g.Count(),
                        TotalWeight = g.Sum(t => t.Request.CargoWeight),
                        TotalDist = g.Sum(t => t.DistanceFact ?? 0)
                    })
                    .OrderByDescending(x => x.Count)
                    .ToList();
            }
        }

        private void BtnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var currentTab = MainTabControl.SelectedItem as TabItem;
                string reportName = currentTab?.Header?.ToString() ?? "Отчёт";

                using (var package = new ExcelPackage())
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add(reportName);

                    var logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "ai.png");
                    if (!File.Exists(logoPath))
                    {
                        logoPath = @"C:\ДП\GruzBormash\Images\ai.png";
                    }
                    if (File.Exists(logoPath))
                    {
                        var picture = worksheet.Drawings.AddPicture("Logo", new FileInfo(logoPath));
                        picture.SetPosition(0, 0, 0, 0);
                        picture.SetSize(100, 100);
                    }

                    worksheet.Cells["B1"].Value = "ООО «Груз-Борхиммаш»";
                    worksheet.Cells["B1"].Style.Font.Size = 16;
                    worksheet.Cells["B1"].Style.Font.Bold = true;

                    worksheet.Cells["B2"].Value = $"Отчёт: {reportName}";
                    worksheet.Cells["B2"].Style.Font.Size = 14;
                    worksheet.Cells["B2"].Style.Font.Bold = true;

                    string period = $"За период: {DateFrom.SelectedDate:dd.MM.yyyy} - {DateTo.SelectedDate:dd.MM.yyyy}";
                    worksheet.Cells["B3"].Value = period;

                    worksheet.Cells["B4"].Value = $"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}";

                    int currentRow = 7;

                    switch (reportName)
                    {
                        case "Реестр рейсов":
                            ExportTripsToExcel(worksheet, ref currentRow);
                            break;
                        case "Выработка водителей":
                            ExportDriversToExcel(worksheet, ref currentRow);
                            break;
                        case "Обороты по маршрутам":
                            ExportRoutesToExcel(worksheet, ref currentRow);
                            break;
                    }

                    currentRow += 3;

                    worksheet.Cells[$"A{currentRow}"].Value = "Руководитель отдела логистики:";
                    worksheet.Cells[$"A{currentRow}"].Style.Font.Bold = true;
                    worksheet.Cells[$"C{currentRow}"].Value = "____________________";
                    worksheet.Cells[$"D{currentRow}"].Value = "Иванов И.И.";

                    currentRow += 2;

                    worksheet.Cells[$"A{currentRow}"].Value = "Диспетчер:";
                    worksheet.Cells[$"A{currentRow}"].Style.Font.Bold = true;
                    worksheet.Cells[$"C{currentRow}"].Value = "____________________";
                    worksheet.Cells[$"D{currentRow}"].Value = $"{Session.CurrentUser?.FullName}";

                    worksheet.Cells.AutoFitColumns();

                    var saveDialog = new Microsoft.Win32.SaveFileDialog
                    {
                        Filter = "Excel files (*.xlsx)|*.xlsx",
                        FileName = $"{reportName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
                        DefaultExt = "xlsx"
                    };

                    if (saveDialog.ShowDialog() == true)
                    {
                        var fileInfo = new FileInfo(saveDialog.FileName);
                        package.SaveAs(fileInfo);
                        MessageBox.Show($"Отчёт успешно сохранён:\n{saveDialog.FileName}",
                            "Экспорт завершён", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportTripsToExcel(ExcelWorksheet worksheet, ref int currentRow)
        {
            string[] headers = { "№ Рейса", "Заявка", "ТС", "Водитель", "Дата выезда",
                         "Пробег, км", "Топливо, л", "Стоимость, руб.", "Статус" };

            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cells[currentRow, i + 1].Value = headers[i];
                worksheet.Cells[currentRow, i + 1].Style.Font.Bold = true;
                worksheet.Cells[currentRow, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells[currentRow, i + 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                worksheet.Cells[currentRow, i + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }

            currentRow++;

            var trips = GridTrips.ItemsSource as System.Collections.IEnumerable;
            if (trips != null)
            {
                foreach (var trip in trips)
                {
                    var t = trip as dynamic;
                    worksheet.Cells[currentRow, 1].Value = t.TripNumber;
                    worksheet.Cells[currentRow, 2].Value = t.Request?.RequestNumber;
                    worksheet.Cells[currentRow, 3].Value = t.Vehicle?.RegNumber;
                    worksheet.Cells[currentRow, 4].Value = t.Driver?.FullName;
                    worksheet.Cells[currentRow, 5].Value = t.DepartureDate.ToString("dd.MM.yyyy");
                    worksheet.Cells[currentRow, 6].Value = t.DistanceFact ?? 0;
                    worksheet.Cells[currentRow, 7].Value = t.FuelFact ?? 0;
                    worksheet.Cells[currentRow, 8].Value = t.TripCost ?? 0;
                    worksheet.Cells[currentRow, 9].Value = GetTripStatusText(t.Status);
                    currentRow++;
                }
            }
        }

        private void ExportDriversToExcel(ExcelWorksheet worksheet, ref int currentRow)
        {
            string[] headers = { "Водитель", "Рейсов", "Пробег, км", "Топливо, л", "Стоимость, руб." };

            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cells[currentRow, i + 1].Value = headers[i];
                worksheet.Cells[currentRow, i + 1].Style.Font.Bold = true;
                worksheet.Cells[currentRow, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells[currentRow, i + 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
            }

            currentRow++;

            var drivers = GridDrivers.ItemsSource as System.Collections.IEnumerable;
            if (drivers != null)
            {
                foreach (var driver in drivers)
                {
                    var d = driver as dynamic;
                    worksheet.Cells[currentRow, 1].Value = d.DriverName;
                    worksheet.Cells[currentRow, 2].Value = d.TripCount;
                    worksheet.Cells[currentRow, 3].Value = d.TotalDist;
                    worksheet.Cells[currentRow, 4].Value = d.TotalFuel;
                    worksheet.Cells[currentRow, 5].Value = d.TotalCost;
                    currentRow++;
                }
            }
        }

        private void ExportRoutesToExcel(ExcelWorksheet worksheet, ref int currentRow)
        {
            string[] headers = { "Откуда", "Куда", "Рейсов", "Груза, т", "Пробег, км" };

            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cells[currentRow, i + 1].Value = headers[i];
                worksheet.Cells[currentRow, i + 1].Style.Font.Bold = true;
                worksheet.Cells[currentRow, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells[currentRow, i + 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
            }

            currentRow++;

            var routes = GridRoutes.ItemsSource as System.Collections.IEnumerable;
            if (routes != null)
            {
                foreach (var route in routes)
                {
                    var r = route as dynamic;
                    worksheet.Cells[currentRow, 1].Value = r.LoadAddr;
                    worksheet.Cells[currentRow, 2].Value = r.UnloadAddr;
                    worksheet.Cells[currentRow, 3].Value = r.Count;
                    worksheet.Cells[currentRow, 4].Value = r.TotalWeight;
                    worksheet.Cells[currentRow, 5].Value = r.TotalDist;
                    currentRow++;
                }
            }
        }

        private string GetTripStatusText(TripStatus status)
        {
            switch (status)
            {
                case TripStatus.Запланирован: return "Запланирован";
                case TripStatus.ВПути: return "В пути";
                case TripStatus.Завершён: return "Завершён";
                case TripStatus.Отменён: return "Отменён";
                default: return status.ToString();
            }
        }
    }
}
