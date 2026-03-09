using Microsoft.Maui.Controls;

namespace BuyalotAppNew
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnSearchClicked(object sender, EventArgs e)
        {
            if (SearchEntry != null)
            {
                DisplayAlert("Search", $"Searching for: {SearchEntry.Text}", "OK");
            }
        }

        private void OnElectronicsTapped(object sender, EventArgs e)
        {
            DisplayAlert("Category", "Electronics category selected", "OK");
        }

        private void OnFashionTapped(object sender, EventArgs e)
        {
            DisplayAlert("Category", "Fashion category selected", "OK");
        }

        private void OnHomeTapped(object sender, EventArgs e)
        {
            DisplayAlert("Category", "Home category selected", "OK");
        }

        private void OnViewAllTapped(object sender, EventArgs e)
        {
            DisplayAlert("Category", "View all categories", "OK");
        }

        private void OnAddToCartClicked(object sender, EventArgs e)
        {
            DisplayAlert("Cart", "Product added to cart!", "OK");
        }

        private void OnViewProductsClicked(object sender, EventArgs e)
        {
            DisplayAlert("Navigation", "Navigating to Products page", "OK");
        }

        private void OnViewCartClicked(object sender, EventArgs e)
        {
            DisplayAlert("Navigation", "Navigating to Cart page", "OK");
        }
    }
}