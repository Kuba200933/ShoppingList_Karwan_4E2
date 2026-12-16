namespace ShoppingList;

public partial class CategoryView : ContentView
{
	public CategoryView()
	{
		InitializeComponent();
	}

    private void OnToggleClicked(object sender, EventArgs e)
    {
		if (ProductsLayout.IsVisible)
		{
            ProductsLayout.IsVisible = false;
			ToggleButton.Text = "Rozwiń";
		}
		else
		{
			ProductsLayout.IsVisible = true;
			ToggleButton.Text = "Zwiń";
        }
    }
}