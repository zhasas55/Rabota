using System.Windows;
using System.Windows.Media;

namespace Rabota
{
    public partial class LoginWindow : Window
    {
        public bool IsAdmin { get; private set; }
        public string Username { get; private set; }

        private bool _adminModeSelected = false;

        public LoginWindow()
        {
            InitializeComponent();
            SelectUserMode();
            BtnAsUser.Background = Brushes.LightGray;
            BtnAsAdmin.Background = Brushes.White;
        }

        private void BtnAsAdmin_Click(object sender, RoutedEventArgs e)
        {
            SelectAdminMode();
            BtnAsAdmin.Background = Brushes.LightGray;
            BtnAsUser.Background = Brushes.White;
        }

        private void BtnAsUser_Click(object sender, RoutedEventArgs e)
        {
            SelectUserMode();
            BtnAsUser.Background = Brushes.LightGray;
            BtnAsAdmin.Background = Brushes.White;
        }

        private void SelectAdminMode()
        {
            _adminModeSelected = true;
            BtnAsAdmin.IsEnabled = true;
            BtnAsUser.IsEnabled = true;
            PbPassword.IsEnabled = true;
            PbPassword.Visibility = Visibility.Visible;
            TbPasswordLabel.Visibility = Visibility.Visible;
            TxtHelp.Text = "Админ режимі таңдалды. Кіру үшін енгізіңіз: admin/admin123.";
        }

        private void SelectUserMode()
        {
            _adminModeSelected = false;
            BtnAsAdmin.IsEnabled = true;
            BtnAsUser.IsEnabled = true;
            PbPassword.IsEnabled = false;
            PbPassword.Password = "";
            PbPassword.Visibility = Visibility.Collapsed;
            TbPasswordLabel.Visibility = Visibility.Collapsed;
            TxtHelp.Text = "Қолданушы режимі таңдалды.";
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var user = (TbUsername.Text ?? "").Trim();
            var pass = PbPassword.Password ?? "";

            if (_adminModeSelected)
            {
                if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
                {
                    MessageBox.Show("Админ режимде кіру үшін логин/пароль енгізіңіз.", "Кіру", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (user.Equals("admin", System.StringComparison.OrdinalIgnoreCase) && pass == "admin123")
                {
                    IsAdmin = true;
                    Username = "admin";
                    DialogResult = true;
                    Close();
                    return;
                }

                MessageBox.Show("Кіру сәтсіз: логин немесе пароль дұрыс емес.", "Кіру", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
            {
                if (string.IsNullOrEmpty(user))
                {
                    MessageBox.Show("Пайдаланушы аты енгізілмеген.", "Кіру", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                IsAdmin = false;
                Username = user;
                DialogResult = true;
                Close();
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}