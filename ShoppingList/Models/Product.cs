using System.ComponentModel;

namespace ShoppingList.Models
{
    internal class Product : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ProductName { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public string ProductQuantityUnit { get; set; } = "";
        public string IsOptional { get; set; } = "Wymagane";
        public string StoreName { get; set; } = "Nieprzypisany";

        private double productQunatity;
        public double ProductQuantity {
            get
            {
                return productQunatity;
            }
            set
            {
                productQunatity = value;

                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(nameof(ProductQuantity))
                );
            }
        }

        private bool isPurchased;
        public bool IsPurchased {
            get => isPurchased;

            set
            {
                if (isPurchased == value)
                {
                    return;
                }

                isPurchased = value;

                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(nameof(IsPurchased))
                );
            }
        }

        public Product() {}
        public Product(Guid id, string productName, double productQuantity, string productQuantityUnit, bool isPurchased, string isOptional, string storeName)
        {
            Id = id;
            ProductName = productName;
            ProductQuantity = productQuantity;
            ProductQuantityUnit = productQuantityUnit;
            IsPurchased = isPurchased;
            IsOptional = isOptional;
            StoreName = storeName;
        }
    }
}
