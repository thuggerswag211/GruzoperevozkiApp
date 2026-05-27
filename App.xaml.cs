using GruzBormash.AppData;
using GruzBormash.Helpers;
using GruzBormash.Models;
using GruzBormash.Pages;
using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows;

namespace GruzBormash
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {

            string dataDir = AppDomain.CurrentDomain.BaseDirectory;
            AppDomain.CurrentDomain.SetData("DataDirectory", dataDir);

            string appDataPath = Path.Combine(dataDir, "AppData");
            if (!Directory.Exists(appDataPath))
            {
                Directory.CreateDirectory(appDataPath);
            }

            Database.SetInitializer(new CreateDatabaseIfNotExists<GruzContext>());

            try
            {
                using (var db = new GruzContext())
                {
                    db.Database.Initialize(false);

                    if (!db.Users.Any())
                    {
                        var admin = new User
                        {
                            FullName = "Главный администратор",
                            Login = "admin",
                            PasswordHash = PasswordHelper.Hash("admin"),
                            Role = UserRole.Администратор,
                            IsActive = true,
                            CreatedAt = DateTime.Now
                        };
                        db.Users.Add(admin);

                        var dispatcher = new User
                        {
                            FullName = "Иванов Иван (диспетчер)",
                            Login = "dispatcher",
                            PasswordHash = PasswordHelper.Hash("123"),
                            Role = UserRole.Диспетчер,
                            IsActive = true,
                            CreatedAt = DateTime.Now
                        };
                        db.Users.Add(dispatcher);

                        var logist = new User
                        {
                            FullName = "Петров Пётр (логист)",
                            Login = "logist",
                            PasswordHash = PasswordHelper.Hash("123"),
                            Role = UserRole.Логист,
                            IsActive = true,
                            CreatedAt = DateTime.Now
                        };
                        db.Users.Add(logist);

                        db.SaveChanges();
                    }


                    SeedTestData(db);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при работе с базой данных:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
                return;
            }

            // 5. Запускаем окно авторизации
            new LoginWindow().Show();
        }

        private void SeedTestData(GruzContext db)
        {

            if (!db.CargoTypes.Any())
            {
                var cargoTypes = new[]
                {
                    new CargoType { Name = "Сыпучие грузы", Unit = "т", Notes = "Песок, щебень, зерно" },
                    new CargoType { Name = "Тарно-штучные", Unit = "т", Notes = "Паллеты, коробки, мешки" },
                    new CargoType { Name = "Негабарит", Unit = "т", Notes = "Крупногабаритные грузы" },
                    new CargoType { Name = "Жидкие грузы", Unit = "л", Notes = "Топливо, масла, химия" },
                    new CargoType { Name = "Скоропорт", Unit = "т", Notes = "Продукты питания, медикаменты" }
                };
                db.CargoTypes.AddRange(cargoTypes);
                db.SaveChanges();
            }

            if (!db.Counterparties.Any())
            {
                var counterparties = new[]
                {
                    new Counterparty { Name = "ООО «ВоронежЛогистик»", Address = "г. Воронеж, ул. Транспортная, 15", INN = "3664067890", Phone = "+7-473-123-45-67", Contact = "Иванов А.А.", IsActive = true },
                    new Counterparty { Name = "ИП Петров С.С.", Address = "г. Борисоглебск, ул. Ленина, 10", INN = "3612345678", Phone = "+7-905-123-45-67", Contact = "Петров С.С.", IsActive = true },
                    new Counterparty { Name = "АО «Черноземье Транс»", Address = "г. Воронеж, ул. 9 Января, 200", INN = "3665987654", Phone = "+7-473-987-65-43", Contact = "Сидоров К.К.", IsActive = true },
                    new Counterparty { Name = "ООО «БелгородЛогист»", Address = "г. Белгород, пр. Славы, 50", INN = "3123456789", Phone = "+7-472-123-45-67", Contact = "Козлов Д.Д.", IsActive = true },
                    new Counterparty { Name = "АО «ЛипецкТранс»", Address = "г. Липецк, ул. Гагарина, 30", INN = "4834567890", Phone = "+7-474-234-56-78", Contact = "Морозов Е.Е.", IsActive = true }
                };
                db.Counterparties.AddRange(counterparties);
                db.SaveChanges();
            }


            if (!db.Vehicles.Any())
            {
                var vehicles = new[]
                {

            new Vehicle { RegNumber = "А001ВН136", Brand = "КАМАЗ 5490", VehicleType = "Седельный тягач", LoadCapacity = 20.00m, FuelNorm = 35.5m, IsActive = true, Notes = "Основной тягач, 2019 г.в." },
            new Vehicle { RegNumber = "А002ВН136", Brand = "МАЗ 6430", VehicleType = "Седельный тягач", LoadCapacity = 20.00m, FuelNorm = 36.0m, IsActive = true, Notes = "Резервный тягач, 2020 г.в." },
            new Vehicle { RegNumber = "М777ММ77", Brand = "Mercedes-Benz Actros", VehicleType = "Седельный тягач", LoadCapacity = 22.00m, FuelNorm = 32.0m, IsActive = true, Notes = "Импортный тягач, Евро-6" },
            new Vehicle { RegNumber = "О888ОО136", Brand = "Volvo FH16", VehicleType = "Седельный тягач", LoadCapacity = 21.00m, FuelNorm = 33.5m, IsActive = true, Notes = "Евро-5, 2021 г.в." },
            new Vehicle { RegNumber = "Н666НН136", Brand = "Scania R440", VehicleType = "Седельный тягач", LoadCapacity = 20.50m, FuelNorm = 34.0m, IsActive = true, Notes = "Тягач для дальних рейсов" },

            new Vehicle { RegNumber = "А003ВН136", Brand = "ГАЗель NEXT", VehicleType = "Фургон", LoadCapacity = 1.50m, FuelNorm = 12.0m, IsActive = true, Notes = "Городские перевозки, до 1.5 т" },
            new Vehicle { RegNumber = "В111ВС136", Brand = "Ford Transit", VehicleType = "Фургон", LoadCapacity = 1.80m, FuelNorm = 11.5m, IsActive = true, Notes = "Доставка по городу и области" },
            new Vehicle { RegNumber = "К222КК136", Brand = "Peugeot Boxer", VehicleType = "Фургон", LoadCapacity = 2.00m, FuelNorm = 12.5m, IsActive = true, Notes = "Большой фургон, 2022 г.в." },

            new Vehicle { RegNumber = "С444СС136", Brand = "КАМАЗ 6520", VehicleType = "Самосвал", LoadCapacity = 25.00m, FuelNorm = 40.0m, IsActive = true, Notes = "Для сыпучих грузов" },

            new Vehicle { RegNumber = "Р555РР136", Brand = "Hyundai HD78", VehicleType = "Рефрижератор", LoadCapacity = 5.00m, FuelNorm = 18.0m, IsActive = true, Notes = "Для скоропорта" }
        };
                db.Vehicles.AddRange(vehicles);
                db.SaveChanges();
                System.Diagnostics.Debug.WriteLine("Добавлено 10 транспортных средств");
            }

            if (!db.Drivers.Any())
            {
                var drivers = new[]
                {
                    new Driver { FullName = "Сидоров Василий Петрович", LicenseNum = "36 01 123456", Phone = "+7-920-111-22-33", IsActive = true, HiredDate = new DateTime(2020, 1, 15) },
                    new Driver { FullName = "Кузнецов Алексей Иванович", LicenseNum = "36 02 654321", Phone = "+7-920-444-55-66", IsActive = true, HiredDate = new DateTime(2021, 3, 20) },
                    new Driver { FullName = "Морозов Дмитрий Сергеевич", LicenseNum = "36 03 789012", Phone = "+7-920-777-88-99", IsActive = true, HiredDate = new DateTime(2022, 6, 10) },
                    new Driver { FullName = "Новиков Олег Владимирович", LicenseNum = "36 04 345678", Phone = "+7-920-123-45-67", IsActive = true, HiredDate = new DateTime(2023, 2, 14) },
                    new Driver { FullName = "Зайцев Андрей Петрович", LicenseNum = "36 05 901234", Phone = "+7-920-987-65-43", IsActive = true, HiredDate = new DateTime(2023, 9, 1) }
                };
                db.Drivers.AddRange(drivers);
                db.SaveChanges();
            }


            if (!db.Requests.Any())
            {
                var counterparties = db.Counterparties.ToList();
                var cargoTypes = db.CargoTypes.ToList();
                var adminUser = db.Users.FirstOrDefault(u => u.Login == "admin");

                for (int i = 1; i <= 10; i++)
                {
                    var request = new TransportRequest
                    {
                        RequestNumber = $"З-2026-{i:D4}",
                        CounterpartyId = counterparties[i % counterparties.Count].CounterpartyId,
                        CargoTypeId = cargoTypes[i % cargoTypes.Count].CargoTypeId,
                        LoadAddress = $"г. Воронеж, склад №{i}",
                        UnloadAddress = $"г. Москва, терминал №{i}",
                        CargoWeight = (decimal)(10 + i * 5) / 2,
                        Distance = 50 + i * 30,
                        RequestDate = DateTime.Now.AddDays(-i),
                        RequiredDate = DateTime.Now.AddDays(1 + i),
                        Status = i <= 3 ? RequestStatus.Новая : (i <= 7 ? RequestStatus.Назначена : RequestStatus.Выполнена),
                        Notes = $"Тестовая заявка №{i}",
                        CreatedByUserId = adminUser.UserId
                    };
                    db.Requests.Add(request);
                }
                db.SaveChanges();
            }


            if (!db.Trips.Any())
            {
                var requests = db.Requests.Where(r => r.Status != RequestStatus.Отменена).ToList();
                var vehicles = db.Vehicles.ToList();
                var drivers = db.Drivers.ToList();
                var adminUser = db.Users.FirstOrDefault(u => u.Login == "admin");

                for (int i = 0; i < 7 && i < requests.Count; i++)
                {
                    var request = requests[i];
                    var vehicle = vehicles[i % vehicles.Count];
                    var trip = new Trip
                    {
                        TripNumber = $"Р-2026-{i + 1:D4}",
                        RequestId = request.RequestId,
                        VehicleId = vehicle.VehicleId,
                        DriverId = drivers[i % drivers.Count].DriverId,
                        DepartureDate = DateTime.Now.AddDays(-(i + 5)),
                        ArrivalDate = i < 5 ? (DateTime?)DateTime.Now.AddDays(-(i + 3)) : null,
                        DistanceFact = (50 + i * 30),
                        FuelFact = (50 + i * 30) / 100 * vehicle.FuelNorm,
                        TripCost = (50 + i * 30) * 35,
                        Status = i < 3 ? TripStatus.Завершён : (i < 6 ? TripStatus.ВПути : TripStatus.Запланирован),
                        Notes = $"Тестовый рейс №{i + 1}",
                        CreatedByUserId = adminUser.UserId
                    };
                    db.Trips.Add(trip);

                    // Обновляем статус заявки
                    if (request.Status == RequestStatus.Новая)
                        request.Status = RequestStatus.Назначена;
                }
                db.SaveChanges();
            }

            if (!db.Waybills.Any())
            {
                var tripsWithWaybill = db.Trips.Where(t => t.Status == TripStatus.ВПути || t.Status == TripStatus.Завершён).ToList();
                var adminUser = db.Users.FirstOrDefault(u => u.Login == "admin");

                for (int i = 0; i < 5 && i < tripsWithWaybill.Count; i++)
                {
                    var trip = tripsWithWaybill[i];
                    var waybill = new Waybill
                    {
                        WaybillNumber = $"ПЛ-2026-{i + 1:D4}",
                        TripId = trip.TripId,
                        IssueDate = trip.DepartureDate,
                        ReturnDate = trip.ArrivalDate,
                        OdometerStart = 10000 + i * 500,
                        OdometerEnd = trip.ArrivalDate.HasValue ? (10000 + i * 500 + trip.DistanceFact) : (decimal?)null,
                        FuelIssued = trip.FuelFact ?? 50,
                        FuelReturn = trip.ArrivalDate.HasValue ? (trip.FuelFact - 10) : (decimal?)null,
                        IssuedBy = adminUser.FullName,
                        Notes = $"Тестовый ПЛ №{i + 1}",
                        CreatedByUserId = adminUser.UserId
                    };
                    db.Waybills.Add(waybill);

                    // Обновляем статус рейса
                    if (trip.Status == TripStatus.Запланирован)
                        trip.Status = TripStatus.ВПути;
                }
                db.SaveChanges();
            }
        }
    }
}
