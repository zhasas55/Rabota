using System.Windows;
using System.Windows.Media;

namespace Rabota
{
    public partial class LoginWindow : Window
    {
        // After successful login these are set for MainWindow
        public bool IsAdmin { get; private set; }
        public string Username { get; private set; }

        // Mode selected by the two buttons: true = admin mode selected, false = user mode selected.
        private bool _adminModeSelected = false;

        public LoginWindow()
        {
            InitializeComponent();
            // default to user mode
            SelectUserMode();
            // small visual nicety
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
            TxtHelp.Text = "Админ режимі таңдалды. Құпия сөз енгізу қажет (демо: admin/admin123).";
        }

        private void SelectUserMode()
        {
            _adminModeSelected = false;
            BtnAsAdmin.IsEnabled = true;
            BtnAsUser.IsEnabled = true;
            // Hide password controls entirely for user mode (көрінбесін, жазылмайды)
            PbPassword.IsEnabled = false;
            PbPassword.Password = "";
            PbPassword.Visibility = Visibility.Collapsed;
            TbPasswordLabel.Visibility = Visibility.Collapsed;
            TxtHelp.Text = "Қолданушы режимі таңдалды. Қолданушы аты енгізіңіз (құпия сөз талап етілмейді).";
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var user = (TbUsername.Text ?? "").Trim();
            var pass = PbPassword.Password ?? "";

            if (_adminModeSelected)
            {
                // Admin mode: require correct admin credentials (demo)
                if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
                {
                    MessageBox.Show("Админ ретінде кіру үшін логин мен құпия сөзді енгізіңіз.", "Кіру", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Demo admin check - replace with secure check in production
                if (user.Equals("admin", System.StringComparison.OrdinalIgnoreCase) && pass == "admin123")
                {
                    IsAdmin = true;
                    Username = "admin";
                    DialogResult = true;
                    Close();
                    return;
                }

                MessageBox.Show("Кіру сәтсіз: логин немесе құпия сөз дұрыс емес.", "Кіру", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
            {
                // User mode: accept any username (must not be empty)
                if (string.IsNullOrEmpty(user))
                {
                    MessageBox.Show("Пайдаланушы аты енгізіңіз.", "Кіру", MessageBoxButton.OK, MessageBoxImage.Warning);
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