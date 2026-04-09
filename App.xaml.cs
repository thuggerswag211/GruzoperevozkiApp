using GruzBormash.AppData;
using GruzBormash.Models;
using GruzBormash.Pages;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;


namespace GruzBormash
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // Устанавливаем DataDirectory
            string dataDir = AppDomain.CurrentDomain.BaseDirectory;
            AppDomain.CurrentDomain.SetData("DataDirectory", dataDir);

            // Инициализируем базу
            Database.SetInitializer(new CreateDatabaseIfNotExists<GruzContext>());

            using (var db = new GruzContext())
            {
                db.Database.Initialize(false);

                // ДОБАВЛЯЕМ ПОЛЬЗОВАТЕЛЕЙ ЗДЕСЬ
                if (!db.Users.Any())
                {
                    var admin = new User
                    {
                        FullName = "Главный администратор",
                        Login = "admin",
                        PasswordHash = GruzBormash.Helpers.PasswordHelper.Hash("admin"),
                        Role = UserRole.Администратор,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    };
                    db.Users.Add(admin);

                    var dispatcher = new User
                    {
                        FullName = "Иванов Иван (диспетчер)",
                        Login = "dispatcher",
                        PasswordHash = GruzBormash.Helpers.PasswordHelper.Hash("123"),
                        Role = UserRole.Диспетчер,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    };
                    db.Users.Add(dispatcher);

                    var logist = new User
                    {
                        FullName = "Петров Пётр (логист)",
                        Login = "logist",
                        PasswordHash = GruzBormash.Helpers.PasswordHelper.Hash("123"),
                        Role = UserRole.Логист,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    };
                    db.Users.Add(logist);

                    db.SaveChanges();

                    
                }
            }

            new LoginWindow().Show();
        }

    }
}
