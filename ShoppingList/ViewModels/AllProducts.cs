using ShoppingList.Models;
using System.Collections.ObjectModel;

namespace ShoppingList.ViewModels
{
    internal class AllProducts
    {
        public static AllProducts Instance { get; } = new();

        public ObservableCollection<Category> Categories { get; set; } = new();
        public ObservableCollection<Product> StoreProducts { get; set; } = new();

        private int currentProductSortIndex = 0;

        private AllProducts() 
        {
            LoadProducts();
        }

        public void LoadProducts()
        {
            Categories.Clear();

            foreach (Category category in CategoryStorage.GetCategories())
            {
                Categories.Add(category);
            }

            foreach (Product product in ProductStorage.GetProducts().OrderBy(p => p.IsPurchased))
            {
                Category category = FindCategory(product.CategoryName) ?? Categories[0];
                product.CategoryName = category.CategoryName;
                category.Products.Add(product);
            }
        }

        private Category? FindCategory(string categoryName)
        {
            return Categories.FirstOrDefault(c => c.CategoryName == categoryName);
        }

        public bool AddCategory(string categoryName)
        {
            categoryName = categoryName.Trim();

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                return false;
            }

            if (Categories.Any(c => c.CategoryName.Equals(categoryName)))
            {
                return false;
            }

            CategoryStorage.AddCategory(categoryName);
            Categories.Add(new Category(categoryName));

            return true;
        }

        public void AddProduct(Product product)
        {
            Category? category = FindCategory(product.CategoryName);

            if (category != null)
            {
                ProductStorage.AddProduct(product);
                category.Products.Insert(0, product);
            }
        }

        public void DeleteProduct(Product product)
        {
            Category? category = FindCategory(product.CategoryName);

            if (category != null)
            {
                ProductStorage.DeleteProduct(product.Id);
                category.Products.Remove(product);
                StoreProducts.Remove(product);
            }
        }

        public void SetQuantity(Product product, double quantity)
        {
            if (quantity >= 0 && product.ProductQuantity != quantity)
            {
                product.ProductQuantity = quantity;
                ProductStorage.UpdateProduct(product);

                if (currentProductSortIndex == 2 && StoreProducts.Contains(product))
                {
                    SortStoreProducts();
                }
            }
        }

        public void ChangeQuantity(Product product, double change)
        {
            SetQuantity(product, product.ProductQuantity + change);
        }

        public void ChangePurchased(Product product, bool isPurchased)
        {
            if (product.IsPurchased == isPurchased)
            {
                return;
            }

            Category? category = FindCategory(product.CategoryName);

            if (category == null)
            {
                return;
            }

            int index = category.Products.IndexOf(product);

            if (index == -1)
            {
                return;
            }

            product.IsPurchased = isPurchased;
            ProductStorage.UpdateProduct(product);

            if (product.IsPurchased)
            {
                category.Products.Move(index, category.Products.Count - 1);
                StoreProducts.Remove(product);
            }
            else
            {
                category.Products.Move(index, 0);
            }
        }

        public void LoadStoreProducts(string? storeName = null, int productSortIndex = 0)
        {
            currentProductSortIndex = productSortIndex;

            StoreProducts.Clear();

            foreach (Category category in Categories)
            {
                foreach (Product product in category.Products)
                {
                    if (!product.IsPurchased && (storeName == null || product.StoreName.Equals(storeName)))
                    {
                        StoreProducts.Add(product);
                    }
                }
            }

            SortStoreProducts();
        }

        public List<string> GetStoreName()
        {
            List<string> stores = new();

            foreach (Category category in Categories)
            {
                foreach (Product product in category.Products)
                {
                    if (!stores.Any(s => s.Equals(product.StoreName)))
                    {
                        stores.Add(product.StoreName);
                    }
                }
            }

            return stores;
        }

        public void SortStoreProducts()
        {
            List<Product> sortedProducts;

            if (currentProductSortIndex == 1)
            {
                sortedProducts = StoreProducts.OrderBy(p => p.ProductName).ToList();
            }
            else if (currentProductSortIndex == 2)
            {
                sortedProducts = StoreProducts.OrderBy(p => p.ProductQuantity).ToList();
            }
            else
            {
                sortedProducts = StoreProducts.OrderBy(p => p.CategoryName).ToList();
            }

            for (int i = 0; i < sortedProducts.Count; i++)
            {
                int index = StoreProducts.IndexOf(sortedProducts[i]);

                if (index != i)
                {
                    StoreProducts.Move(index, i);
                }
            }
        }
    }
}