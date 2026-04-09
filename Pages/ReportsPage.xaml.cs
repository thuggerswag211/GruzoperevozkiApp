using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using GruzBormash.AppData;

namespace GruzBormash.Pages
{
    public partial class ReportsPage : Page
    {
        public ReportsPage()
        {
            InitializeComponent();
            DateFrom.SelectedDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTo.SelectedDate   = DateTime.Today;
            Generate();
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e) => Generate();

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            DateFrom.SelectedDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTo.SelectedDate   = DateTime.Today;
            Generate();
        }

        private void Generate()
        {
            var from = DateFrom.SelectedDate ?? DateTime.MinValue;
            var to   = (DateTo.SelectedDate ?? DateTime.Today).AddDays(1);

            using (var db = new GruzContext())
            {
                // ── Рейсы в периоде
                var trips = db.Trips
                    .Include(t => t.Request)
                    .Include(t => t.Vehicle)
                    .Include(t => t.Driver)
                    .Where(t => t.DepartureDate >= from && t.DepartureDate < to)
                    .ToList();

                // Сводные метрики
                SumTrips.Text    = trips.Count.ToString();
                SumRequests.Text = trips.Select(t => t.RequestId).Distinct().Count().ToString();
                SumDist.Text     = trips.Sum(t => t.DistanceFact ?? 0).ToString("N1");
                SumFuel.Text     = trips.Sum(t => t.FuelFact ?? 0).ToString("N1");
                SumCost.Text     = trips.Sum(t => t.TripCost ?? 0).ToString("N2");

                // Реестр рейсов
                GridTrips.ItemsSource = trips.OrderByDescending(t => t.DepartureDate).ToList();

                // Выработка водителей
                GridDrivers.ItemsSource = trips
                    .GroupBy(t => t.Driver.FullName)
                    .Select(g => new
                    {
                        DriverName = g.Key,
                        TripCount  = g.Count(),
                        TotalDist  = g.Sum(t => t.DistanceFact ?? 0),
                        TotalFuel  = g.Sum(t => t.FuelFact ?? 0),
                        TotalCost  = g.Sum(t => t.TripCost ?? 0)
                    })
                    .OrderByDescending(x => x.TripCount)
                    .ToList();

                // Обороты по маршрутам
                GridRoutes.ItemsSource = trips
                    .GroupBy(t => new
                    {
                        LoadAddr   = t.Request.LoadAddress   ?? "",
                        UnloadAddr = t.Request.UnloadAddress ?? ""
                    })
                    .Select(g => new
                    {
                        g.Key.LoadAddr,
                        g.Key.UnloadAddr,
                        Count       = g.Count(),
                        TotalWeight = g.Sum(t => t.Request.CargoWeight),
                        TotalDist   = g.Sum(t => t.DistanceFact ?? 0)
                    })
                    .OrderByDescending(x => x.Count)
                    .ToList();
            }
        }
    }
}
