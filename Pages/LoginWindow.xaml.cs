using System.Linq;
using System.Windows;
using System.Windows.Input;
using GruzBormash.AppData;
using GruzBormash.Helpers;

namespace GruzBormash.Pages
{
    public partial class LoginWindow : Window
    {
        public LoginWindow() => InitializeComponent();

        private void BtnLogin_Click(object sender, RoutedEventArgs e) => TryLogin();

        private void Input_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) TryLogin();
        }

        private void TryLogin()
        {
            ErrorText.Visibility = Visibility.Collapsed;
            var login = LoginBox.Text.Trim();
            var pwd   = PwdBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pwd))
            { ErrorText.Text = "Введите логин и пароль."; ErrorText.Visibility = Visibility.Visible; return; }

            using (var db = new GruzContext())
            {
                var user = db.Users.FirstOrDefault(u => u.Login == login);
                if (user == null || !PasswordHelper.Verify(pwd, user.PasswordHash))
                { ErrorText.Text = "Неверный логин или пароль."; ErrorText.Visibility = Visibility.Visible; return; }
                if (!user.IsActive)
                { ErrorText.Text = "Учётная запись заблокирована."; ErrorText.Visibility = Visibility.Visible; return; }
                Session.CurrentUser = user;
            }
            new MainWindow().Show();
            Close();
        }
    }
}
