using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace chitaigorod.Models
{
    public class ProductViewModel : INotifyPropertyChanged
    {
        private int _id;
        private string _article;
        private string _name;
        private string _unit;
        private decimal _price;
        private string _author;
        private string _manufacturer;
        private string _category;
        private int _discount;
        private int _amountInStock;
        private string _description;
        private string _photo;

        public event PropertyChangedEventHandler PropertyChanged;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public string Article
        {
            get => _article;
            set { _article = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string Unit
        {
            get => _unit;
            set { _unit = value; OnPropertyChanged(); }
        }

        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); }
        }

        public string Author
        {
            get => _author;
            set { _author = value; OnPropertyChanged(); }
        }

        public string Manufacturer
        {
            get => _manufacturer;
            set { _manufacturer = value; OnPropertyChanged(); }
        }

        public string Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(); }
        }

        public int Discount
        {
            get => _discount;
            set { _discount = value; OnPropertyChanged(); }
        }

        public int AmountInStock
        {
            get => _amountInStock;
            set { _amountInStock = value; OnPropertyChanged(); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        public string Photo
        {
            get => _photo;
            set { _photo = value; OnPropertyChanged(); }
        }

        public string PhotoPath => string.IsNullOrEmpty(_photo) ? null : $"/Res/{_photo}";

        public decimal FinalPrice => Price * (1 - Discount / 100m);

        public bool HasBigDiscount => Discount > 25;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}