using ShoppingList.ViewModels;

namespace ShoppingList;

public partial class StoreListPage : ContentPage
{
	public StoreListPage()
	{
		InitializeComponent();
		BindingContext = AllProducts.Instance;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();

		List<string> stores = AllProducts.Instance.GetStoreName();
		stores.Insert(0, "Wszystkie sklepy");

		StorePicker.ItemsSource = stores;
		StorePicker.SelectedIndex = 0;
		ProductSortPicker.SelectedIndex = 0;

		RefreshStoreProducts();
	}

    private void OnStoreChanged(object sender, EventArgs e)
    {
        RefreshStoreProducts();
    }

    private void OnProductSortChanged(object sender, EventArgs e)
    {
        RefreshStoreProducts();
    }

	private void RefreshStoreProducts()
	{
        if (StorePicker.SelectedIndex == -1 || ProductSortPicker.SelectedIndex == -1)
        {
            return;
        }

        string? storeName = null;

        if (StorePicker.SelectedIndex != 0)
        {
            storeName = StorePicker.SelectedItem.ToString();
        }
        
        AllProducts.Instance.LoadStoreProducts(storeName, ProductSortPicker.SelectedIndex);
    }
}