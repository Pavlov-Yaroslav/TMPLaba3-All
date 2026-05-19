using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using TMPLaba3_Menu_LIb;
using TMPLaba3_Users_LIb;

namespace TMPLaba3_Front
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;

        public MainWindow()
        {
            InitializeComponent();

            InputLanguageManager.Current.InputLanguageChanged += OnInputLanguageChanged;

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(100);
            timer.Tick += Timer_Tick;
            timer.Start();

            UpdateCapsLockStatus();
            UpdateLanguageStatus();

            LoginButton.Click += LoginButton_Click;
            CancelButton.Click += CancelButton_Click;

            UsernameTextBox.KeyDown += TextBox_KeyDown;
            PasswordTextBox.KeyDown += PasswordBox_KeyDown;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateCapsLockStatus();
        }

        private void UpdateCapsLockStatus()
        {
            bool isCapsLockOn = Console.CapsLock;

            if (isCapsLockOn)
            {
                CapsLockStatus.Text = "НАЖАТА";
                CapsLockStatus.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Green);
                CapsLockStatus.FontWeight = FontWeights.Bold;
            }
            else
            {
                CapsLockStatus.Text = "НЕ НАЖАТА";
                CapsLockStatus.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Red);
                CapsLockStatus.FontWeight = FontWeights.Normal;
            }
        }

        private void UpdateLanguageStatus()
        {
            var currentLanguage = InputLanguageManager.Current.CurrentInputLanguage;

            if (currentLanguage.Name.StartsWith("ru"))
            {
                LanguageText.Text = "Русский";
                LanguageText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Green);
            }
            else if (currentLanguage.Name.StartsWith("en"))
            {
                LanguageText.Text = "English";
                LanguageText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Blue);
            }
            else
            {
                LanguageText.Text = currentLanguage.DisplayName;
                LanguageText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Gray);
            }
        }

        private void OnInputLanguageChanged(object sender, InputLanguageEventArgs e)
        {
            UpdateLanguageStatus();
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                PasswordTextBox.Focus();
            }
        }

        private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                AttemptLogin();
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            AttemptLogin();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void AttemptLogin()
        {
            string username = UsernameTextBox.Text;
            string password = PasswordTextBox.Text;

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Пожалуйста, введите имя пользователя!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                UsernameTextBox.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, введите пароль!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                PasswordTextBox.Focus();
                return;
            }

            var userController = new UserFileController("USERS.txt");
            var users = userController.LoadUsers();

            var foundUser = users.Find(u => u.Username == username);

            if (foundUser != null && foundUser.Password == password)
            {
                WorkspaceWindow workspace = new WorkspaceWindow(foundUser.Username);
                workspace.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверное имя пользователя или пароль!", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                PasswordTextBox.Clear();
                PasswordTextBox.Focus();
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            if (timer != null)
            {
                timer.Stop();
                timer = null;
            }
            InputLanguageManager.Current.InputLanguageChanged -= OnInputLanguageChanged;
        }
    }
}