using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GruzBormash.AppData;
using GruzBormash.Helpers;
using GruzBormash.Models;

namespace GruzBormash.Pages
{
    public partial class UsersPage : Page
    {
        private int _editId = 0;

        public UsersPage() { InitializeComponent(); LoadData(); }

        private void LoadData()
        {
            using (var db = new GruzContext())
                Grid.ItemsSource = db.Users.OrderBy(u => u.FullName).ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            _editId = 0;
            EditTitle.Text = "Новый пользователь";
            ClearForm();
            BtnToggle.Visibility = Visibility.Collapsed;
            EditPanel.Visibility = Visibility.Visible;
        }

        private void Grid_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (Grid.SelectedItem is User u)
            {
                _editId = u.UserId;
                EditTitle.Text    = "Редактировать пользователя";
                FullNameBox.Text  = u.FullName;
                LoginBox.Text     = u.Login;
                PwdBox.Password   = "";
                RoleCombo.SelectedIndex = (int)u.Role - 1;
                BtnToggle.Content = u.IsActive ? "Заблокировать" : "Активировать";
                BtnToggle.Visibility = Visibility.Visible;
                EditPanel.Visibility = Visibility.Visible;
                ErrText.Visibility   = Visibility.Collapsed;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            ErrText.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(FullNameBox.Text)) { Err("Введите ФИО."); return; }
            if (string.IsNullOrWhiteSpace(LoginBox.Text))    { Err("Введите логин."); return; }
            if (_editId == 0 && string.IsNullOrEmpty(PwdBox.Password)) { Err("Введите пароль."); return; }

            using (var db = new GruzContext())
            {
                // Проверяем уникальность логина
                if (db.Users.Any(u => u.Login == LoginBox.Text.Trim() && u.UserId != _editId))
                { Err("Пользователь с таким логином уже существует."); return; }

                var role = (UserRole)(RoleCombo.SelectedIndex + 1);

                if (_editId == 0)
                {
                    db.Users.Add(new User
                    {
                        FullName     = FullNameBox.Text.Trim(),
                        Login        = LoginBox.Text.Trim(),
                        PasswordHash = PasswordHelper.Hash(PwdBox.Password),
                        Role         = role,
                        IsActive     = true
                    });
                }
                else
                {
                    var u = db.Users.Find(_editId);
                    if (u == null) return;
                    u.FullName = FullNameBox.Text.Trim();
                    u.Login    = LoginBox.Text.Trim();
                    u.Role     = role;
                    if (!string.IsNullOrEmpty(PwdBox.Password))
                        u.PasswordHash = PasswordHelper.Hash(PwdBox.Password);
                }
                db.SaveChanges();
            }
            LoadData();
            EditPanel.Visibility = Visibility.Collapsed;
        }

        private void BtnToggle_Click(object sender, RoutedEventArgs e)
        {
            if (_editId == Session.CurrentUser?.UserId)
            { Err("Нельзя заблокировать текущего пользователя."); return; }

            using (var db = new GruzContext())
            {
                var u = db.Users.Find(_editId);
                if (u != null) { u.IsActive = !u.IsActive; db.SaveChanges(); }
            }
            LoadData();
            EditPanel.Visibility = Visibility.Collapsed;
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
            => EditPanel.Visibility = Visibility.Collapsed;

        private void ClearForm()
        {
            FullNameBox.Text = ""; LoginBox.Text = ""; PwdBox.Password = "";
            RoleCombo.SelectedIndex = 0;
            ErrText.Visibility = Visibility.Collapsed;
        }

        private void Err(string msg) { ErrText.Text = msg; ErrText.Visibility = Visibility.Visible; }
    }
}
