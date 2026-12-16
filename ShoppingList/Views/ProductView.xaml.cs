using ShoppingList.Models;
using ShoppingList.ViewModels;

namespace ShoppingList;

public partial class ProductView : ContentView
{
    public ProductView()
	{
		InitializeComponent();
	}

    private void OnProductCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (e.Value)
        {
            this.Opacity = 0.3;
        } 
        else 
        {
            this.Opacity = 1;
        }

        if (BindingContext is Product product)
        {
            AllProducts.Instance.ChangePurchased(product, e.Value);
        }
    }

    private void OnMinusBtnQuantityClicked(object sender, EventArgs e)
    {
        if (BindingContext is Product product)
        {
            AllProducts.Instance.ChangeQuantity(product, -1);
        }
    }

    private void OnPlusBtnQuantityClicked(object sender, EventArgs e)
    {
        if (BindingContext is Product product)
        {
            AllProducts.Instance.ChangeQuantity(product, 1);
        }
    }

    private void OnDeleteProductClicked(object sender, EventArgs e)
    {
        if (BindingContext is Product product)
        {
            AllProducts.Instance.DeleteProduct(product);
        }
    }

    private void OnQunatityUnfocused(object sender, FocusEventArgs e)
    {
        if (BindingContext is Product product && sender is Entry entry)
        {
            if (double.TryParse(entry.Text, out double value))
            {
                AllProducts.Instance.SetQuantity(product, value);
            }

            entry.Text = product.ProductQuantity.ToString();
        }
    }
}