using System.Linq;
using System.Windows;
using chitaigorod.Models; // Ensure this is the namespace where the User class is defined
using chitaigorod.Repositories; // Ensure this is where UsersRepository is defined
using chitaigorod.Statics;

namespace chitaigorod
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Search for the user
            var user = UsersRepository.Users.FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user != null)
            {
                // Save user to static class
                CurrentUser.Login(user.Id, user.FullName, user.Role);

                // Open Main Window
                var mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка авторизации",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            // Clear current user
            CurrentUser.Logout();

            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}