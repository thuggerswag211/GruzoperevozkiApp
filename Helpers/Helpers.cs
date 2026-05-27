using GruzBormash.Models;
using System;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace GruzBormash.Helpers
{
    public static class Session
    {
        public static User CurrentUser { get; set; }
        public static bool IsAdmin => CurrentUser?.Role == UserRole.Администратор;
        public static bool IsDispatcher => CurrentUser?.Role == UserRole.Диспетчер;
        public static bool IsLogist => CurrentUser?.Role == UserRole.Логист;
    }

    public static class PasswordHelper
    {
        private const string Salt = "GruzSalt2026";
        public static string Hash(string password)
        {
            using (var sha = SHA256.Create())
                return Convert.ToBase64String(
                    sha.ComputeHash(Encoding.UTF8.GetBytes(password + Salt)));
        }
        public static bool Verify(string password, string hash) => Hash(password) == hash;
    }

    public static class Nav
    {
        public static Frame MainFrame { get; set; }
        public static void Go(Page page) => MainFrame?.Navigate(page);
    }

    public class RequestStatusToBrushConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            if (v is RequestStatus s)
                return s switch
                {
                    RequestStatus.Новая => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E3F2FD")),
                    RequestStatus.Назначена => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF9C4")),
                    RequestStatus.Выполнена => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E8F5E9")),
                    RequestStatus.Отменена => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFEBEE")),
                    _ => Brushes.Transparent
                };
            return Brushes.Transparent;
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => null;
    }

    public class RequestStatusToTextConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is RequestStatus s ? s switch
            {
                RequestStatus.Новая => "Новая",
                RequestStatus.Назначена => "Назначена",
                RequestStatus.Выполнена => "Выполнена",
                RequestStatus.Отменена => "Отменена",
                _ => v.ToString()
            } : "";
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => null;
    }

    public class TripStatusToBrushConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            if (v is TripStatus s)
                return s switch
                {
                    TripStatus.Запланирован => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E3F2FD")),
                    TripStatus.ВПути => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF9C4")),
                    TripStatus.Завершён => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E8F5E9")),
                    TripStatus.Отменён => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFEBEE")),
                    _ => Brushes.Transparent
                };
            return Brushes.Transparent;
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => null;
    }

    public class TripStatusToTextConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is TripStatus s ? s switch
            {
                TripStatus.Запланирован => "Запланирован",
                TripStatus.ВПути => "В пути",
                TripStatus.Завершён => "Завершён",
                TripStatus.Отменён => "Отменён",
                _ => v.ToString()
            } : "";
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => null;
    }

    public class ActiveToBgConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            if (v is bool isActive)
            {
                return isActive
                    ? new SolidColorBrush(Colors.White)
                    : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFEBEE"));
            }
            return new SolidColorBrush(Colors.White);
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => null;
    }

    public class ActiveToFgConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is bool b && !b
                ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#C62828"))
                : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#212121"));
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => null;
    }

    public class ActiveToToggleTextConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is bool b && b ? "Заблокировать" : "Активировать";
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => null;
    }

    public class RoleToTextConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is UserRole r ? r switch
            {
                UserRole.Диспетчер => "Диспетчер",
                UserRole.Логист => "Логист",
                UserRole.Администратор => "Администратор",
                _ => v.ToString()
            } : "";
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => null;
    }

    // =========================================
    // МЕТОДЫ ДЛЯ РАБОТЫ С ЧИСЛАМИ
    // =========================================

    public static class NumberHelper
    {
        public static decimal? ParseDecimal(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            string normalized = input.Replace(',', '.');

            if (decimal.TryParse(normalized,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal result))
            {
                return result;
            }

            return null;
        }

        public static decimal ParseDecimalRequired(string input, string fieldName)
        {
            var result = ParseDecimal(input);
            if (!result.HasValue)
                throw new ArgumentException($"Поле '{fieldName}' должно содержать число");
            return result.Value;
        }

        public static string FormatDecimal(decimal? value)
        {
            if (!value.HasValue) return "";

            string formatted = value.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (formatted.Contains('.'))
                formatted = formatted.TrimEnd('0').TrimEnd('.');

            return formatted;
        }
    }
}
