using System;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using chitaigorod.Helpers;
using chitaigorod.Models;

namespace chitaigorod
{
    public partial class CreateAndEditWindow : Window
    {
        private int? _productId;

        public CreateAndEditWindow(int? productId = null)
        {
            InitializeComponent();
            _productId = productId;

            if (_productId.HasValue)
            {
                LoadProduct(_productId.Value);
                Title = "Редактирование товара";
            }
            else
            {
                Title = "Добавление товара";
            }
        }

        private void LoadProduct(int productId)
        {
            var product = ProductWindow.StaticProducts.FirstOrDefault(p => p.Id == productId);
            if (product != null)
            {
                txtId.Text = product.Id.ToString();
                txtTitle.Text = product.Name;
                txtAuthor.Text = product.Author;
                txtGenre.Text = product.Category;
                txtPrice.Text = product.Price.ToString();
                txtQuantity.Text = product.AmountInStock.ToString();
                txtDiscount.Text = product.Discount.ToString();
                txtDescription.Text = product.Description;
                txtCoverImage.Text = product.Photo;
            }
        }

        private void BtnBrowse_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp|All Files|*.*",
                Title = "Выберите изображение обложки"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                txtCoverImage.Text = openFileDialog.FileName;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageHelpers.ShowError("Введите название товара");
                return;
            }

            decimal price;
            if (!decimal.TryParse(txtPrice.Text, out price) || price <= 0)
            {
                MessageHelpers.ShowError("Введите корректную цену");
                return;
            }

            int quantity;
            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity < 0)
            {
                MessageHelpers.ShowError("Введите корректное количество");
                return;
            }

            int discount;
            if (!int.TryParse(txtDiscount.Text, out discount) || discount < 0 || discount > 100)
            {
                MessageHelpers.ShowError("Введите корректный процент скидки (0-100)");
                return;
            }

            try
            {
                if (_productId.HasValue)
                {
                    var product = ProductWindow.StaticProducts.FirstOrDefault(p => p.Id == _productId.Value);
                    if (product != null)
                    {
                        product.Name = txtTitle.Text;
                        product.Author = txtAuthor.Text;
                        product.Category = txtGenre.Text;
                        product.Price = price;
                        product.AmountInStock = quantity;
                        product.Discount = discount;
                        product.Description = txtDescription.Text;
                        product.Photo = txtCoverImage.Text;
                    }
                    MessageHelpers.ShowSuccess("Товар успешно обновлен");
                }
                else
                {
                    int newId = ProductWindow.StaticProducts.Count > 0
                        ? ProductWindow.StaticProducts.Max(p => p.Id) + 1
                        : 1;

                    ProductWindow.StaticProducts.Add(new ProductViewModel
                    {
                        Id = newId,
                        Name = txtTitle.Text,
                        Author = txtAuthor.Text,
                        Category = txtGenre.Text,
                        Price = price,
                        AmountInStock = quantity,
                        Discount = discount,
                        Description = txtDescription.Text,
                        Photo = txtCoverImage.Text
                    });
                    MessageHelpers.ShowSuccess("Товар успешно добавлен");
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageHelpers.ShowError("Ошибка при сохранении: " + ex.Message);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}