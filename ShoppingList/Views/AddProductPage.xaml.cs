using ShoppingList.Models;
using ShoppingList.ViewModels;

namespace ShoppingList;

public partial class AddProductPage : ContentPage
{
	public AddProductPage()
	{
		InitializeComponent();
        BindingContext = AllProducts.Instance;
	}

    private void OnAddProductClicked(object sender, EventArgs e)
    {
        Category? category = ProductCategoryPicker.SelectedItem as Category;

		string name = ProductNameEntry.Text ?? "";
		string quantity = ProductQuantityEntry.Text ?? "";
		string quantityUnit = ProductQuantityUnitEntry.Text ?? "";
        bool isOptional = IsOptionalCheckBox.IsChecked;
        string isOptionalText = "";
        string storeName = StoreNameEntry.Text ?? "";

        if (isOptional)
        {
            isOptionalText = "Opcjonalne";
        } 
        else
        {
            isOptionalText = "Wymagane";
        }

        if (string.IsNullOrWhiteSpace(storeName))
        {
            storeName = "Nieprzypisany";
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            ErrorLabel.Text = "Błąd! Nazwa nie może być pusta.";
        }
        else if (string.IsNullOrWhiteSpace(quantity))
        {
            ErrorLabel.Text = "Błąd! Ilość nie może być pusta.";
        }
        else if (!double.TryParse(quantity, out double value))
        {
            ErrorLabel.Text = "Błąd! Ilość musi być liczbą całkowitą lub zmiennoprzecionkową.";
        }
        else if (value <= 0)
        {
            ErrorLabel.Text = "Błąd! Ilość musi być większa od zera.";
        }
        else if (string.IsNullOrWhiteSpace(quantityUnit))
        {
            ErrorLabel.Text = "Błąd! Jednostka nie może być pusta.";
        }
        else if (category == null)
        {
            ErrorLabel.Text = "Błąd! Wybierz kategorię.";
        }
        else
        {
            Product data = new Product()
            {
                ProductName = name,
                ProductQuantity = value,
                ProductQuantityUnit = quantityUnit,
                IsPurchased = false,
                IsOptional = isOptionalText,
                CategoryName = category.CategoryName,
                StoreName = storeName
            };

            if (BindingContext is AllProducts allProducts)
            {
                allProducts.AddProduct(data);
            }

            ProductNameEntry.Text = "";
            ProductQuantityEntry.Text = "1";
            ProductQuantityUnitEntry.Text = "szt";
            IsOptionalCheckBox.IsChecked = false;
            StoreNameEntry.Text = "";
            ErrorLabel.Text = "";
        }
    }
}