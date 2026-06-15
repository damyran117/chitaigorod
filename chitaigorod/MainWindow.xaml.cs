using System.Windows;
using chitaigorod.Statics;

namespace chitaigorod
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeUI()
        {
            // Отображаем информацию о пользователе
            if (CurrentUser.IsGuest)
            {
                txtUserInfo.Text = "Гость";
            }
            else
            {
                // ✅ ИСПРАВЛЕНО: используем if-else вместо switch expression
                string roleText = "";

                if (CurrentUser.UserRole == "Admin")
                    roleText = "Администратор";
                else if (CurrentUser.UserRole == "Manager")
                    roleText = "Менеджер";
                else if (CurrentUser.UserRole == "Client")
                    roleText = "Клиент";
                else
                    roleText = CurrentUser.UserRole;

                txtUserInfo.Text = $"{CurrentUser.UserName} ({roleText})";
            }

            // Настраиваем видимость кнопок по ролям
            if (CurrentUser.IsManager || CurrentUser.IsAdmin)
            {
                btnOrders.Visibility = Visibility.Visible;
            }
            else
            {
                btnOrders.Visibility = Visibility.Collapsed;
            }

            if (CurrentUser.IsAdmin)
            {
                btnAddProduct.Visibility = Visibility.Visible;
            }
            else
            {
                btnAddProduct.Visibility = Visibility.Collapsed;
            }

            // Загружаем страницу товаров по умолчанию
            MainFrame.Navigate(new ProductWindow());
        }

        private void BtnProducts_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProductWindow());
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Страница заказов (в разработке)");
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new CreateAndEditWindow();
            if (addWindow.ShowDialog() == true)
            {
                MainFrame.Navigate(new ProductWindow());
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Выйти из системы?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                CurrentUser.Logout();
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}