using System.Collections.ObjectModel;

namespace ShoppingList.Models
{
    internal class Category
    {
        public string CategoryName { get; set; } = "";
        public ObservableCollection<Product> Products { get; set; } = new();
        public Category() { }
        public Category(string categoryName)
        {
            CategoryName = categoryName;
        }
    }
}
