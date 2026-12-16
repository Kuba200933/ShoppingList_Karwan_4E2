using ShoppingList.ViewModels;

namespace ShoppingList;

public partial class ShoppingListPage : ContentPage
{
	public ShoppingListPage()
	{
		InitializeComponent();
        BindingContext = AllProducts.Instance;
	}

    private async void OnAddProductClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AddProductPage));
    }

    private void OnAddCategoryClicked(object sender, EventArgs e)
    {
        string categoryName = CategoryNameEntry.Text ?? "";

        if (AllProducts.Instance.AddCategory(categoryName))
        {
            CategoryNameEntry.Text = "";
            CategoryErrorLabel.Text = "";
        }
        else
        {
            CategoryErrorLabel.Text = "Błąd! Nazwa jest pusta lub kategoria już istnieje.";
        }
    }
}