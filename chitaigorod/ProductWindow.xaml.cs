using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using chitaigorod.Models;
using chitaigorod.Statics;

namespace chitaigorod
{
    public partial class ProductWindow : Page
    {
        private List<ProductViewModel> _allProducts;
        private List<ProductViewModel> _filteredProducts;

        public static List<ProductViewModel> StaticProducts = new List<ProductViewModel>();

        public ProductWindow()
        {
            InitializeComponent();
            LoadProducts();

            if (CurrentUser.IsManager || CurrentUser.IsAdmin)
            {
                ControlPanel.Visibility = Visibility.Visible;
            }
            else
            {
                ControlPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadProducts()
        {
            if (StaticProducts.Count == 0)
            {
                StaticProducts = new List<ProductViewModel>
                {
                    new ProductViewModel { Id = 1, Article = "А112Т4", Name = "Прокляты и убиты", Unit = "шт.", Price = 585, Author = "Виктор Астафьев", Manufacturer = "Яуза", Category = "Художественная литература", Discount = 25, AmountInStock = 6, Description = "Роман-эпопею Виктора Астафьева", Photo = "1.jpg" },
                    new ProductViewModel { Id = 2, Article = "G843H5", Name = "Тайны и загадки отца Брауна", Unit = "шт.", Price = 193, Author = "Гилберт Кит Честертон", Manufacturer = "Яуза", Category = "Художественная литература", Discount = 30, AmountInStock = 9, Description = "Рассказы об отце Брауне", Photo = "2.jpg" },
                    new ProductViewModel { Id = 3, Article = "D325D4", Name = "Девайс", Unit = "шт.", Price = 1599, Author = "Кирилл Каланджи", Manufacturer = "Т8 Издательские технологии", Category = "Художественная литература", Discount = 5, AmountInStock = 12, Description = "Молодой фрилансер", Photo = "3.jpg" },
                    new ProductViewModel { Id = 4, Article = "S432T5", Name = "Необыкновенное обыкновенное чудо", Unit = "шт.", Price = 549, Author = "Людмила Улицкая", Manufacturer = "Т8 Издательские технологии", Category = "Художественная литература", Discount = 15, AmountInStock = 15, Description = "", Photo = "4.jpg" },
                    new ProductViewModel { Id = 5, Article = "F325D4", Name = "Чук и Гек", Unit = "шт.", Price = 209, Author = "Аркадий Гайдар", Manufacturer = "Т8 Издательские технологии", Category = "Художественная литература", Discount = 18, AmountInStock = 3, Description = "Повести и рассказы", Photo = "5.jpg" },
                    new ProductViewModel { Id = 6, Article = "G432G6", Name = "Информационная безопасность", Unit = "шт.", Price = 3899, Author = "Юрий Родичев", Manufacturer = "Прогресс книга", Category = "Учебник для вузов", Discount = 22, AmountInStock = 3, Description = "Национальные стандарты РФ", Photo = "6.jpg" },
                    new ProductViewModel { Id = 7, Article = "H542F5", Name = "Linux. Командная строка", Unit = "шт.", Price = 1799, Author = "Дэниел Джей Барретт", Manufacturer = "Прогресс книга", Category = "Учебник для вузов", Discount = 4, AmountInStock = 5, Description = "Лучшие практики Linux", Photo = "7.jpg" },
                    new ProductViewModel { Id = 8, Article = "C346F5", Name = "Квантовые миры", Unit = "шт.", Price = 1349, Author = "Шон Кэрролл", Manufacturer = "Прогресс книга", Category = "Учебник для вузов", Discount = 5, AmountInStock = 4, Description = "Возникновение пространства-времени", Photo = "8.jpg" },
                    new ProductViewModel { Id = 9, Article = "F256G6", Name = "Вселенная", Unit = "шт.", Price = 1799, Author = "Шон Кэрролл", Manufacturer = "Прогресс книга", Category = "Учебник для вузов", Discount = 6, AmountInStock = 2, Description = "Происхождение жизни", Photo = "" },
                    new ProductViewModel { Id = 10, Article = "J532V5", Name = "Пушкин. Бродский", Unit = "шт.", Price = 529, Author = "Яков Гордин", Manufacturer = "Время", Category = "Хрестоматия", Discount = 8, AmountInStock = 6, Description = "Империя и судьба", Photo = "10.jpg" },
                    new ProductViewModel { Id = 11, Article = "G643F4", Name = "Иосиф Бродский. Избранные эссе", Unit = "шт.", Price = 4925, Author = "Иосиф Бродский", Manufacturer = "Лениздат", Category = "Хрестоматия", Discount = 2, AmountInStock = 24, Description = "Комплект из 6 книг", Photo = "11.jpg" },
                    new ProductViewModel { Id = 12, Article = "J326V5", Name = "Тысячелетие императорской керамики", Unit = "шт.", Price = 2599, Author = "Янь Чуннянь", Manufacturer = "Лениздат", Category = "Хрестоматия", Discount = 5, AmountInStock = 4, Description = "Фарфор", Photo = "12.jpg" },
                    new ProductViewModel { Id = 13, Article = "J632F6", Name = "Вечные спутники", Unit = "шт.", Price = 1599, Author = "Дмитрий Мережковский", Manufacturer = "Лениздат", Category = "Хрестоматия", Discount = 0, AmountInStock = 6, Description = "Портреты из всемирной литературы", Photo = "13.jpg" },
                    new ProductViewModel { Id = 14, Article = "G632H6", Name = "Формирование литературной репутации Чернышевского", Unit = "шт.", Price = 1349, Author = "Дмитрий Щербаков", Manufacturer = "Неолит", Category = "Хрестоматия", Discount = 2, AmountInStock = 8, Description = "", Photo = "14.jpg" },
                    new ProductViewModel { Id = 15, Article = "M642E5", Name = "Теория искусства", Unit = "шт.", Price = 879, Author = "Роджер Осборн", Manufacturer = "Неолит", Category = "Хрестоматия", Discount = 3, AmountInStock = 2, Description = "", Photo = "15.jpg" },
                    new ProductViewModel { Id = 16, Article = "G543F5", Name = "Религиозные верования", Unit = "шт.", Price = 879, Author = "Дмитрий Щербаков", Manufacturer = "Амрита-Русь", Category = "Хрестоматия", Discount = 4, AmountInStock = 6, Description = "", Photo = "16.jpg" },
                    new ProductViewModel { Id = 17, Article = "B653G6", Name = "Русский язык: Первые шаги", Unit = "шт.", Price = 2699, Author = "Любовь Беликова", Manufacturer = "Златоуст", Category = "Учебное пособие", Discount = 8, AmountInStock = 9, Description = "Часть 3", Photo = "17.jpg" },
                    new ProductViewModel { Id = 18, Article = "J735J7", Name = "Синтетический образ психического мира", Unit = "шт.", Price = 1099, Author = "Сергей Моргачев", Manufacturer = "Златоуст", Category = "Хрестоматия", Discount = 9, AmountInStock = 4, Description = "", Photo = "18.jpg" },
                    new ProductViewModel { Id = 19, Article = "H436H7", Name = "Английский язык в спорте", Unit = "шт.", Price = 1999, Author = "Екатерина Габарта", Manufacturer = "Аспект Пресс", Category = "Учебное пособие", Discount = 2, AmountInStock = 0, Description = "", Photo = "19.jpg" },
                    new ProductViewModel { Id = 20, Article = "H475R5", Name = "Лексика китайского языка", Unit = "шт.", Price = 608, Author = "Татьяна Лопаткина", Manufacturer = "ВКН", Category = "Учебное пособие", Discount = 25, AmountInStock = 12, Description = "", Photo = "20.jpg" }
                };
            }

            _allProducts = StaticProducts.ToList();
            _filteredProducts = _allProducts.ToList();
            ProductsList.ItemsSource = _filteredProducts;

            // ✅ ВАЖНО: Показываем кнопки админа после загрузки
            ProductsList.Dispatcher.BeginInvoke(new Action(() =>
            {
                ShowAdminButtons();
            }));
        }

        private void ShowAdminButtons()
        {
            if (!CurrentUser.IsAdmin) return;

            foreach (var item in ProductsList.Items)
            {
                var container = ProductsList.ItemContainerGenerator.ContainerFromItem(item) as ContentPresenter;
                if (container != null)
                {
                    var adminPanel = FindVisualChild<StackPanel>(container, "AdminPanel");
                    if (adminPanel != null)
                    {
                        adminPanel.Visibility = Visibility.Visible;
                    }
                }
            }
        }

        // ✅ ОДИН метод FindVisualChild (дубликат удалён)
        private T FindVisualChild<T>(DependencyObject parent, string childName) where T : FrameworkElement
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T frameworkElement && frameworkElement.Name == childName)
                    return frameworkElement;

                var childOfChild = FindVisualChild<T>(child, childName);
                if (childOfChild != null)
                    return childOfChild;
            }
            return null;
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            string searchText = txtSearch.Text.ToLower().Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                _filteredProducts = _allProducts.ToList();
            }
            else
            {
                _filteredProducts = _allProducts.Where(p =>
                    p.Name.ToLower().Contains(searchText) ||
                    p.Author.ToLower().Contains(searchText) ||
                    p.Category.ToLower().Contains(searchText)).ToList();
            }

            ProductsList.ItemsSource = _filteredProducts;

            ProductsList.Dispatcher.BeginInvoke(new Action(() =>
            {
                ShowAdminButtons();
            }));
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            _filteredProducts = _allProducts.ToList();
            ProductsList.ItemsSource = _filteredProducts;

            ProductsList.Dispatcher.BeginInvoke(new Action(() =>
            {
                ShowAdminButtons();
            }));
        }

        private void BtnDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int productId)
            {
                var product = _allProducts.FirstOrDefault(p => p.Id == productId);
                if (product != null)
                {
                    string info = "Артикул: " + product.Article + "\n" +
                                  "Название: " + product.Name + "\n" +
                                  "Автор: " + product.Author + "\n" +
                                  "Категория: " + product.Category + "\n" +
                                  "Производитель: " + product.Manufacturer + "\n" +
                                  "Цена: " + product.Price.ToString("F2") + " руб.\n" +
                                  "Цена со скидкой: " + product.FinalPrice.ToString("F2") + " руб.\n" +
                                  "Скидка: " + product.Discount + "%\n" +
                                  "На складе: " + product.AmountInStock + " " + product.Unit + "\n" +
                                  "Описание: " + product.Description;
                    MessageBox.Show(info, "Информация о товаре", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin) return;

            if (sender is Button button && button.Tag is int productId)
            {
                var product = _allProducts.FirstOrDefault(p => p.Id == productId);
                if (product != null)
                {
                    var editWindow = new CreateAndEditWindow(product.Id);
                    if (editWindow.ShowDialog() == true)
                    {
                        LoadProducts();
                    }
                }
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin) return;

            if (sender is Button button && button.Tag is int productId)
            {
                var product = _allProducts.FirstOrDefault(p => p.Id == productId);
                if (product != null)
                {
                    var result = MessageBox.Show(
                        $"Удалить товар \"{product.Name}\"?",
                        "Подтверждение",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        StaticProducts.Remove(product);
                        LoadProducts();
                    }
                }
            }
        }
    }
}