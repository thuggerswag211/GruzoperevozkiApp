using System.Windows;
using GruzBormash.Helpers;

namespace GruzBormash.Pages
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Nav.MainFrame = MainFrame;

            TxtUserName.Text = Session.CurrentUser?.FullName;
            TxtUserRole.Text = Session.CurrentUser?.Role switch
            {
                GruzBormash.Models.UserRole.Диспетчер    => "Диспетчер",
                GruzBormash.Models.UserRole.Логист       => "Логист",
                GruzBormash.Models.UserRole.Администратор=> "Администратор",
                _ => ""
            };

            if (Session.IsAdmin)
            {
                NavDicts.Visibility = Visibility.Visible;
                NavUsers.Visibility = Visibility.Visible;
            }

            Nav.Go(new RequestsPage());
        }

        private void Nav_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button btn)
            {
                switch (btn.Tag?.ToString())
                {
                    case "Requests": Nav.Go(new RequestsPage());    break;
                    case "Trips":    Nav.Go(new TripsPage());       break;
                    case "Waybills": Nav.Go(new WaybillsPage());    break;
                    case "Reports":  Nav.Go(new ReportsPage());     break;
                    case "Dicts":    Nav.Go(new DictionariesPage());break;
                    case "Users":    Nav.Go(new UsersPage());       break;
                }
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            Session.CurrentUser = null;
            new LoginWindow().Show();
            Close();
        }
    }
}
